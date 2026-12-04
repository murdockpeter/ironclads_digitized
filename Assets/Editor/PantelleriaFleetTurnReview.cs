using System;
using System.IO;
using UnityEngine;

namespace Ironclads.Editor
{
    public static class PantelleriaFleetTurnReview
    {
        public static void Run()
        {
            int checks=0;
            void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("Fleet turn: "+why);}
            void Reject(Scenario source,int seconds,string why)
            {
                string before=JsonUtility.ToJson(source);bool rejected=false;
                try{PantelleriaFleetTurn.Advance(source,seconds);}catch(InvalidDataException){rejected=true;}
                Check(rejected&&JsonUtility.ToJson(source)==before,why+" rejects atomically");
            }
            foreach(int seconds in new[]{180,1800})
            {
                var source=PantelleriaScenario.Create();
                for(int i=0;i<42;i++)
                {
                    var ship=source.ships[i];ship.dobOrderedHeading=(i*37)%360;ship.orderedSpeed=3+i%13;ship.orderedAstern=i%7==0;ship.speed=1;ship.heading=(ship.dobOrderedHeading+90)%360;
                }
                source.ships[3].dobMovedSeconds=60;source.ships[4].orderedSpeed=0;source.ships[5].dobMovedSeconds=seconds;
                source.pantelleria.sunk[41]=true;source.pantelleria.combat.automation.vessels[40].destroyed=true;
                source.pantelleria.divisionOrders[0]="Keep formation";source.pantelleria.combat.ships[0].groups[0].roundsRemaining=17;
                string before=JsonUtility.ToJson(source);var next=PantelleriaFleetTurn.Advance(source,seconds);
                Check(JsonUtility.ToJson(source)==before,"planner does not mutate original "+seconds);
                Check(next.Date==source.Date.AddSeconds(seconds)&&next.turn==source.turn+1&&next.dobTurnSeconds==seconds,"one clock/turn advance "+seconds);
                for(int i=0;i<42;i++)
                {
                    var a=source.ships[i];var b=next.ships[i];bool inactive=i>=40;double remaining=inactive?0:seconds-a.dobMovedSeconds;
                    double metres=a.orderedSpeed*1852d*remaining/3600*(a.orderedAstern?-1:1),radians=a.dobOrderedHeading*Math.PI/180;
                    double east=a.east+Math.Sin(radians)*metres,north=a.north+Math.Cos(radians)*metres;
                    Check(Math.Abs(b.east-east)<.03&&Math.Abs(b.north-north)<.03,"distance/bearing/partial time ship "+i+" / "+seconds);
                    Check(b.heading==(remaining>0?a.dobOrderedHeading:a.heading)&&b.speed==(remaining>0?a.orderedSpeed:a.speed),"applies next orders only to remaining movement "+i);
                    Check(b.dobMovedSeconds==0&&b.orderedSpeed==a.orderedSpeed&&b.dobOrderedHeading==a.dobOrderedHeading,"ruler reset; orders retained "+i);
                }
                Check(next.pantelleria.divisionOrders[0]=="Keep formation"&&next.pantelleria.combat.ships[0].groups[0].roundsRemaining==17,"notes and ammunition preserved");
                Check(JsonUtility.ToJson(Scenario.Parse(JsonUtility.ToJson(next)))==JsonUtility.ToJson(next),"new fleet turn roundtrips");
            }
            var straight=PantelleriaScenario.Create();foreach(var ship in straight.ships){ship.dobOrderedHeading=0;ship.orderedSpeed=15;}
            var thirty=PantelleriaFleetTurn.Advance(straight,1800);Check(Math.Abs(thirty.ships[0].north-straight.ships[0].north-13890)<.01,"15 knots for 30 minutes = 7.5 nautical miles");
            var consecutive=PantelleriaFleetTurn.Advance(thirty,180);Check(consecutive.Date==straight.Date.AddMinutes(33)&&consecutive.turn==straight.turn+2,"30-minute and 3-minute buttons chain without changing settings first");
            Reject(straight,60,"unsupported interval");
            var partial=Scenario.Parse(JsonUtility.ToJson(straight));partial.ships[41].dobMovedSeconds=600;Reject(partial,180,"shorter than time already used");
            var edge=Scenario.Parse(JsonUtility.ToJson(straight));edge.ships[41].east=199999;edge.ships[41].dobOrderedHeading=90;Reject(edge,1800,"last ship outside map");
            var bad=Scenario.Parse(JsonUtility.ToJson(straight));bad.ships[41].orderedSpeed=float.NaN;Reject(bad,180,"invalid order");
            var maxTurn=Scenario.Parse(JsonUtility.ToJson(straight));maxTurn.turn=1000000;Reject(maxTurn,180,"turn limit");
            var automated=Scenario.Parse(JsonUtility.ToJson(straight));automated.pantelleria.combat.automation.enabled=true;
            var sinking=automated.pantelleria.combat.automation.vessels[41];sinking.destroyed=true;sinking.sinkUtc=automated.Date.AddSeconds(60).ToString("yyyy-MM-ddTHH:mm:ssZ");
            var timed=PantelleriaFleetTurn.Advance(automated,180);Check(timed.pantelleria.sunk[41]&&timed.ships[41].Position==automated.ships[41].Position,"existing timed sinking updates when clock advances");
            string report="PASS: "+checks+" fleet-turn checks; all 42 ships at 3/30 minutes, bearings, reverse/stopped/inactive ships, prior movement, clock, roundtrip, atomic rejection and timed effects.";
            Directory.CreateDirectory("Artifacts/Pantelleria/FleetTurns");File.WriteAllText("Artifacts/Pantelleria/FleetTurns/editor-verification.txt",report);Debug.Log(report);
        }
    }
}
