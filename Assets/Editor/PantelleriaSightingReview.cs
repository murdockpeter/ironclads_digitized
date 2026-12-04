using System;
using System.IO;
using System.Linq;
using UnityEngine;

namespace Ironclads.Editor
{
    public static class PantelleriaSightingReview
    {
        public static void Run()
        {
            int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("Observability: "+why);}
            var s=PantelleriaScenario.Create();string before=JsonUtility.ToJson(s);
            var g=PantelleriaSightings.Evaluate(s,0,21,true);
            Check(g.visibility==60&&g.shipKyd.SequenceEqual(new[]{21.5f,20.5f,18.5f,16f,14.5f}),"printed B/B 60 percent probability row");
            Check(g.horizonKyd==19&&g.nationalityKyd==19&&g.classKyd==18.5f,"optional nationality/class possible boundaries, not guaranteed identification");
            Check(g.heavySmoke&&g.smokeKyd.SequenceEqual(new[]{43f,41f,37f,32f,29f}),"75-percent-speed heavy stack smoke doubles published bands");
            foreach(int i in Enumerable.Range(0,42))Check(PantelleriaSightings.Evaluate(s,0,i,true).heavySmoke,"all initial 15-knot coal-fired ships qualify "+i);
            foreach(var pair in new[]{(22000f,0),(21500f,10),(20500f,25),(19800f,25),(18500f,50),(16000f,75),(14500f,100),(299f,100)})
                Check(PantelleriaSightings.DetectionChance(pair.Item1,g.shipKyd)==pair.Item2,"detection band at "+pair.Item1);
            Check(PantelleriaSightings.ClassificationChance(25,true,false,60)==20&&PantelleriaSightings.ClassificationChance(25,true,true,60)==0,"19 kyd hull-up nationality possible; class not yet possible");
            Check(PantelleriaSightings.ClassificationChance(50,true,false,60)==30&&PantelleriaSightings.ClassificationChance(50,true,true,60)==10,"18.5 kyd optional D10 probabilities");
            Check(PantelleriaSightings.ClassificationChance(100,true,false,60)==50&&PantelleriaSightings.ClassificationChance(100,true,true,60)==30,"even 100 percent detection is not certain optional identification");
            foreach(int p in PantelleriaSightings.Tables.probabilities)Check(PantelleriaSightings.ClassificationChance(p,false,true,60)==0,"hull-down never identifies class "+p);
            Check(PantelleriaSightings.Evaluate(s,0,21,true,true).visibility==60,"20-knot wind disperses optional battle smoke");
            s.windKnots=19;Check(PantelleriaSightings.Evaluate(s,0,21,true,true).visibility==50,"optional battle smoke below 20 knots drops one table");
            s.windKnots=20;s.ships[21].speed=5;var slow=PantelleriaSightings.Evaluate(s,0,21,true);Check(slow.visibility==50&&!slow.heavySmoke,"slow target reduces table and does not automatically smoke");s.ships[21].speed=15;
            s.ships[21].boilersLit=false;Check(!PantelleriaSightings.Evaluate(s,0,21,true).heavySmoke,"cold boilers do not generate high-speed stack smoke");s.ships[21].boilersLit=true;
            for(int i=0;i<PantelleriaSightings.Tables.visibility.Length;i++)
            {s.dobVisibilityPercent=PantelleriaSightings.Tables.visibility[i];var v=PantelleriaSightings.Evaluate(s,0,21,true);Check(v.shipKyd.Max()==PantelleriaSightings.Tables.bMaximumKyd[i],"published maximum "+s.dobVisibilityPercent);Check(v.smokeKyd.Max()<=52,"smoke limit");}
            s.dobVisibilityPercent=59;Check(PantelleriaSightings.Evaluate(s,0,21,true).visibility==50,"non-table visibility uses explicitly displayed lower printed table");
            bool night=false;try{PantelleriaSightings.Evaluate(s,0,21,false);}catch(InvalidDataException){night=true;}Check(night,"daylight guide does not invent night illumination results");
            s=Scenario.Parse(before);g=PantelleriaSightings.Evaluate(s,0,21,true);Check(JsonUtility.ToJson(s)==before,"guidance leaves full scenario state unchanged");
            float nearest=Enumerable.Range(21,13).Min(i=>Vector3.Distance(s.ships[0].Position,s.ships[i].Position)/.9144f);
            Check(nearest>27820&&nearest<27840&&PantelleriaSightings.DetectionChance(nearest,g.smokeKyd)==100&&PantelleriaSightings.DetectionChance(nearest,g.shipKyd)==0,"initial Canopus/French formation: smoke at 100 percent band, no ship sighting yet");
            Directory.CreateDirectory("Artifacts/Pantelleria/Observability");string report="PASS: "+checks+" sighting checks; source tables, smoke, classification odds, horizon, all 42 ships, condition changes and read-only guidance.";
            File.WriteAllText("Artifacts/Pantelleria/Observability/editor-verification.txt",report);Debug.Log(report);
        }
    }
}
