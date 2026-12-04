using System;
using UnityEngine;

namespace Ironclads
{
    public sealed class CanopusReplacement : PantelleriaReplacement {
        public string modelId="canopus-1901-prototype",evidence="silhouette researched; underwater inferred";
        static ReplacementHullDefinition data;
        public static ReplacementHullDefinition Definition=>data??(data=JsonUtility.FromJson<ReplacementHullDefinition>(Resources.Load<TextAsset>("PantelleriaReplacements/CanopusDefinition").text));
        public override ReplacementHullDefinition Hull=>Definition;public override int ShipIndex=>0;
        public override float WashProfile=>-1;protected override string WaterlinePrefix=>"_Canopus";
    }
    public static partial class PantelleriaModels
    {
        const string PrefabPath="PantelleriaReplacements/Canopus";
        static bool? enabled;static GameObject prefab;
        public static bool CanopusEnabled=>enabled??(enabled=PlayerPrefs.GetInt("Pantelleria.CanopusReplacement",1)!=0).Value;
        public static bool CanopusAvailable=>Prefab!=null&&Resources.Load<TextAsset>("PantelleriaReplacements/CanopusDefinition")!=null;
        static GameObject Prefab=>prefab!=null?prefab:(prefab=Resources.Load<GameObject>(PrefabPath));
        public static void SelectCanopus(bool value,bool persist=true){enabled=value;if(persist){PlayerPrefs.SetInt("Pantelleria.CanopusReplacement",value?1:0);PlayerPrefs.Save();}}
        public static GameObject TryCreate(int index)
        {
            if(index==21)return TryCreateStLouis();
            if(index==13)return TryCreateReUmberto();
            if(index==24)return TryCreateBouvet();
            if(index!=0||!CanopusEnabled||!CanopusAvailable)return null;
            var go=UnityEngine.Object.Instantiate(Prefab);go.name=PantelleriaScenario.Ships[index].name;
            go.GetComponent<CanopusReplacement>().BindRuntime();
            PantelleriaAppearance.Apply(go.transform,index);var d=CanopusReplacement.Definition;
            go.AddComponent<NavalColours>().Build(0,d.loa,6.2f,index,new Vector3(0,d.mastTop,d.foreMastZ),new Vector3(0,d.mastTop-3,d.aftMastZ),new Vector2(d.deckY[20],d.deckY[0]));
            return go;
        }
    }
}
