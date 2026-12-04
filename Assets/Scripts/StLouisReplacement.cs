using UnityEngine;
namespace Ironclads {
 public sealed class StLouisReplacement : PantelleriaReplacement {
  public string modelId="st-louis-1901-prototype",evidence="early-service Charlemagne class interpretation; exact 1901 sections and fittings unverified";
  static ReplacementHullDefinition data;
  public static ReplacementHullDefinition Definition=>data??(data=JsonUtility.FromJson<ReplacementHullDefinition>(Resources.Load<TextAsset>("PantelleriaReplacements/StLouisDefinition").text));
  public override ReplacementHullDefinition Hull=>Definition;public override int ShipIndex=>21;
  public override float WashProfile=>-4;protected override string WaterlinePrefix=>"_StLouis";
 }
 public static partial class PantelleriaModels {
  static bool? stLouisEnabled;static GameObject stLouisPrefab;
  public static bool StLouisEnabled=>stLouisEnabled??(stLouisEnabled=PlayerPrefs.GetInt("Pantelleria.StLouisReplacement",1)!=0).Value;
  static GameObject StLouisPrefab=>stLouisPrefab!=null?stLouisPrefab:(stLouisPrefab=Resources.Load<GameObject>("PantelleriaReplacements/StLouis"));
  public static bool StLouisAvailable=>StLouisPrefab!=null&&Resources.Load<TextAsset>("PantelleriaReplacements/StLouisDefinition")!=null;
  public static void SelectStLouis(bool value,bool persist=true){stLouisEnabled=value;if(persist){PlayerPrefs.SetInt("Pantelleria.StLouisReplacement",value?1:0);PlayerPrefs.Save();}}
  static GameObject TryCreateStLouis(){if(!StLouisEnabled||!StLouisAvailable)return null;var go=Object.Instantiate(StLouisPrefab);go.name="St. Louis";go.GetComponent<StLouisReplacement>().BindRuntime();PantelleriaAppearance.Apply(go.transform,21);var d=StLouisReplacement.Definition;go.AddComponent<NavalColours>().Build(2,d.loa,4.8f,21,new Vector3(0,d.mastTop,d.foreMastZ),new Vector3(0,d.mastTop-3,d.aftMastZ),new Vector2(d.deckY[20],d.deckY[0]));return go;}
 }
}
