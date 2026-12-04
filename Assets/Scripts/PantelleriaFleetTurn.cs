using System;
using System.IO;
using UnityEngine;

namespace Ironclads
{
    public static class PantelleriaFleetTurn
    {
        // Plan the complete turn on a copy. A bad order/destination rejects the
        // entire action before the live table, clock or Undo stack changes.
        public static Scenario Advance(Scenario current,int seconds)
        {
            if(current==null||!current.Pantelleria)throw new InvalidDataException("Fleet turns require Pantelleria.");
            if(seconds!=180&&seconds!=1800)throw new InvalidDataException("Choose a 3-minute or 30-minute fleet turn.");
            var next=Scenario.Parse(JsonUtility.ToJson(current));
            for(int i=0;i<next.ships.Length;i++)
            {
                var ship=next.ships[i];
                if(PantelleriaDamage.Destroyed(next,i))continue;
                if(ship.dobMovedSeconds>seconds+.01f)throw new InvalidDataException(ship.name+" has already moved longer than this interval. Choose 30 minutes or Undo the earlier movement.");
                float remaining=Mathf.Max(0,seconds-ship.dobMovedSeconds);
                if(remaining<=0)continue;
                var end=ship.Position+Quaternion.Euler(0,ship.dobOrderedHeading,0)*Vector3.forward*
                    UlsanScenario.Distance(ship.orderedSpeed*(ship.orderedAstern?-1:1),remaining);
                if(!UlsanScenario.Inside(end))throw new InvalidDataException(ship.name+" would leave the map. Adjust its course or speed.");
                ship.east=end.x;ship.north=end.z;ship.heading=ship.dobOrderedHeading;ship.speed=ship.orderedSpeed;ship.astern=ship.orderedAstern;
            }
            next.dobTurnSeconds=seconds;next.utc=next.Date.AddSeconds(seconds).ToString("yyyy-MM-ddTHH:mm:ssZ");next.turn++;
            foreach(var ship in next.ships)ship.dobMovedSeconds=0;
            PantelleriaDamage.AdvanceClock(next);
            return Scenario.Parse(JsonUtility.ToJson(next));
        }
    }
    public partial class DawnNavalTable
    {
        public bool SetFleetOrder(int ship,float course,float speed,bool astern)
        {
            if(!scene.scenario.Pantelleria||ship<0||ship>=scene.scenario.ships.Length||PantelleriaDamage.Destroyed(scene.scenario,ship)||
                !(scene.network==null||scene.network.CanManage||Own(ship))||!float.IsFinite(course)||course<0||course>=360||!float.IsFinite(speed)||speed<0||speed>35)return false;
            var state=scene.scenario.ships[ship];state.dobOrderedHeading=course;state.orderedSpeed=speed;state.orderedAstern=astern;
            scene.network?.SubmitShip(ship);return true;
        }
        public bool AdvanceFleet(int seconds)
        {
            if(scene.network!=null&&!scene.network.CanManage){scene.status="Only the host / umpire can advance the entire fleet.";return false;}
            Scenario next;
            try{next=PantelleriaFleetTurn.Advance(scene.scenario,seconds);}
            catch(Exception e){scene.status="Fleet move rejected: "+e.Message;return false;}
            GetComponent<RuleChart>().Remember();SetClickPlacement(false);scene.scenario=next;scene.UpdateWorld();
            scene.status="All afloat ships advanced using their plotted orders; clock +"+(seconds/60)+" minutes. Turn "+next.turn+". Undo restores the entire previous turn.";
            return true;
        }
    }
}
