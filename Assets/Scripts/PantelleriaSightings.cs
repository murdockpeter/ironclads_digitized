using System;
using System.IO;
using System.Linq;
using UnityEngine;

namespace Ironclads
{
    [Serializable] public sealed class SightingRow {public float maximumKyd;public float[] rangesKyd;}
    [Serializable] public sealed class SightingTables {public string source,sourceSha256;public int[] visibility,probabilities;public float[] bMaximumKyd;public float bHorizonKyd;public SightingRow[] rows;}
    public sealed class SightingGuide
    {
        public int visibility;public float horizonKyd,nationalityKyd,classKyd;public float[] shipKyd,smokeKyd;public bool heavySmoke;public string note;
    }
    public static class PantelleriaSightings
    {
        static SightingTables tables;
        public static SightingTables Tables=>tables??(tables=JsonUtility.FromJson<SightingTables>(Resources.Load<TextAsset>("PantelleriaCombat/Observability").text));
        public static SightingGuide Evaluate(Scenario s,int observer,int target,bool daylight,bool battleSmoke=false)
        {
            if(!s.Pantelleria||observer<0||observer>=42||target<0||target>=42)throw new InvalidDataException("Select a Pantelleria observer and target.");
            if(!daylight)throw new InvalidDataException("Daylight guide unavailable at night. Apply chapter 4 night/illumination rules.");
            if(PantelleriaCombat.Catalog.ships[observer].sizeClass[0]!='B'||PantelleriaCombat.Catalog.ships[target].sizeClass[0]!='B')throw new InvalidDataException("This scenario guide requires B-to-B sighting.");
            int index=Array.FindIndex(Tables.visibility,v=>v<=s.dobVisibilityPercent+.001f);
            if(index<0)throw new InvalidDataException("Choose a printed visibility table (2% to 100%).");
            if(s.ships[target].speed<=5)index=Math.Min(index+1,Tables.visibility.Length-1);
            if(battleSmoke&&s.windKnots<20)index=Math.Min(index+1,Tables.visibility.Length-1);
            float maximum=Tables.bMaximumKyd[index];var row=Tables.rows.First(r=>r.maximumKyd==maximum);
            bool burning=s.pantelleria.combat.ships[target].casualties.Any(c=>c.active&&string.Equals(c.kind,"Fire",StringComparison.OrdinalIgnoreCase));
            bool heavy=burning||(s.ships[target].boilersLit&&s.ships[target].speed>=PantelleriaCombat.Catalog.ships[target].speedSteps[0]*.75f);
            var guide=new SightingGuide{visibility=Tables.visibility[index],horizonKyd=Tables.bHorizonKyd,shipKyd=(float[])row.rangesKyd.Clone(),heavySmoke=heavy,
                smokeKyd=heavy?row.rangesKyd.Select(r=>Mathf.Min(52,r*2)).ToArray():new float[5],note="Unmodified daylight B/B bands; D100 detection and optional D10 identification remain judge decisions."};
            for(int band=0;band<5;band++)
            {
                int probability=Tables.probabilities[band];float up=Mathf.Min(guide.horizonKyd,guide.shipKyd[band]);
                if(ClassificationChance(probability,true,false,guide.visibility)>0)guide.nationalityKyd=Mathf.Max(guide.nationalityKyd,up);
                if(ClassificationChance(probability,false,false,guide.visibility)>0&&guide.shipKyd[band]>guide.horizonKyd)guide.nationalityKyd=Mathf.Max(guide.nationalityKyd,guide.shipKyd[band]);
                if(ClassificationChance(probability,true,true,guide.visibility)>0)guide.classKyd=Mathf.Max(guide.classKyd,up);
            }
            return guide;
        }
        public static int DetectionChance(float yards,float[] bands)
        {
            if(yards<0||!float.IsFinite(yards))return 0;
            if(yards<300)return 100;
            for(int i=4;i>=0;i--)if(bands[i]>0&&yards<=bands[i]*1000+.01f)return Tables.probabilities[i];
            return 0;
        }
        public static int ClassificationChance(int detectionChance,bool hullUp,bool classResult,int visibility)
        {
            if(detectionChance<=0||classResult&&!hullUp)return 0;
            int index=Array.IndexOf(Tables.probabilities,detectionChance);if(index<0)return 0;
            int modifier=new[]{-3,-2,-1,0,1}[index]+(visibility<=20?-3:visibility<=40?-2:0),success=0;
            int threshold=classResult?9:hullUp?7:9;
            for(int die=1;die<=10;die++)if(die+modifier>=threshold)success++;
            return success*10;
        }
    }
}
