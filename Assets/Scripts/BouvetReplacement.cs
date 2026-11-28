using UnityEngine;
namespace Ironclads {
 public sealed class BouvetReplacement : PantelleriaReplacement {
  public string modelId="bouvet-1901-prototype",evidence="period silhouette and body-plan informed; offsets and fittings partly inferred";
  static ReplacementHullDefinition data;
  public static ReplacementHullDefinition Definition=>data??(data=JsonUtility.FromJson<ReplacementHullDefinition>(Resources.Load<TextAsset>("PantelleriaReplacements/BouvetDefinition").text));
  public override ReplacementHullDefinition Hull=>Definition;public override int ShipIndex=>24;
  public override float WashProfile=>-2;protected override string WaterlinePrefix=>"_Bouvet";
 }
 public static partial class PantelleriaModels {
  static bool? bouvetEnabled;static GameObject bouvetPrefab;
  public static bool BouvetEnabled=>bouvetEnabled??(bouvetEnabled=PlayerPrefs.GetInt("Pantelleria.BouvetReplacement",1)!=0).Value;
  static GameObject BouvetPrefab=>bouvetPrefab!=null?bouvetPrefab:(bouvetPrefab=Resources.Load<GameObject>("PantelleriaReplacements/Bouvet"));
  public static bool BouvetAvailable=>BouvetPrefab!=null&&Resources.Load<TextAsset>("PantelleriaReplacements/BouvetDefinition")!=null;
  public static void SelectBouvet(bool value,bool persist=true){bouvetEnabled=value;if(persist){PlayerPrefs.SetInt("Pantelleria.BouvetReplacement",value?1:0);PlayerPrefs.Save();}}
  static GameObject TryCreateBouvet(){if(!BouvetEnabled||!BouvetAvailable)return null;var go=Object.Instantiate(BouvetPrefab);go.name="Bouvet";go.GetComponent<BouvetReplacement>().BindRuntime();PantelleriaAppearance.Apply(go.transform,24);var d=BouvetReplacement.Definition;go.AddComponent<NavalColours>().Build(2,d.loa,6.8f,24,new Vector3(0,39,d.foreMastZ),new Vector3(0,29,d.aftMastZ),new Vector2(d.deckY[20],d.deckY[0]));return go;}
 }
}
