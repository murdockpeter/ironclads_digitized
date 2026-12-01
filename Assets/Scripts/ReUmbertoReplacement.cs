using UnityEngine;
namespace Ironclads {
 public sealed class ReUmbertoReplacement : PantelleriaReplacement {
  public string modelId="re-umberto-1901-prototype",evidence="Brassey 1896 silhouette and plan; original offsets and precise 1901 fittings unverified";
  static ReplacementHullDefinition data;
  public static ReplacementHullDefinition Definition=>data??(data=JsonUtility.FromJson<ReplacementHullDefinition>(Resources.Load<TextAsset>("PantelleriaReplacements/ReUmbertoDefinition").text));
  public override ReplacementHullDefinition Hull=>Definition;public override int ShipIndex=>13;
  public override float WashProfile=>-3;protected override string WaterlinePrefix=>"_ReUmberto";
 }
 public static partial class PantelleriaModels {
  static bool? reUmbertoEnabled;static GameObject reUmbertoPrefab;
  public static bool ReUmbertoEnabled=>reUmbertoEnabled??(reUmbertoEnabled=PlayerPrefs.GetInt("Pantelleria.ReUmbertoReplacement",1)!=0).Value;
  static GameObject ReUmbertoPrefab=>reUmbertoPrefab!=null?reUmbertoPrefab:(reUmbertoPrefab=Resources.Load<GameObject>("PantelleriaReplacements/ReUmberto"));
  public static bool ReUmbertoAvailable=>ReUmbertoPrefab!=null&&Resources.Load<TextAsset>("PantelleriaReplacements/ReUmbertoDefinition")!=null;
  public static void SelectReUmberto(bool value,bool persist=true){reUmbertoEnabled=value;if(persist){PlayerPrefs.SetInt("Pantelleria.ReUmbertoReplacement",value?1:0);PlayerPrefs.Save();}}
  static GameObject TryCreateReUmberto(){if(!ReUmbertoEnabled||!ReUmbertoAvailable)return null;var go=Object.Instantiate(ReUmbertoPrefab);go.name="Re Umberto";go.GetComponent<ReUmbertoReplacement>().BindRuntime();PantelleriaAppearance.Apply(go.transform,13);var d=ReUmbertoReplacement.Definition;go.AddComponent<NavalColours>().Build(1,d.loa,4.7f,13,new Vector3(0,d.mastTop,d.foreMastZ),new Vector3(0,d.mastTop-3,d.aftMastZ),new Vector2(d.deckY[20],d.deckY[0]));return go;}
 }
}
