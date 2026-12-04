using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Ironclads.Editor
{
    public static class StLouisAssetBuilder
    {
        const string Folder="Assets/Resources/PantelleriaReplacements";
        public static void RebuildAndDeliver(){ProjectBuilder.DeliverPantelleriaStLouis();}
        public static void EnsureAsset(){if(AssetDatabase.LoadAssetAtPath<GameObject>(Folder+"/StLouis.prefab")==null)Rebuild();}
        [MenuItem("Ironclads/Rebuild StLouis replacement asset")]
        public static void Rebuild()
        {
            Directory.CreateDirectory(Folder);AssetDatabase.Refresh();
            // Delete only this generator's three named outputs, preserving the definition and other replacements.
            foreach(string file in new[]{"StLouis.prefab","StLouisGeometry.asset","StLouisMaterials.asset"})if(AssetDatabase.LoadMainAssetAtPath(Folder+"/"+file)!=null)AssetDatabase.DeleteAsset(Folder+"/"+file);
            var go=Shipwright.AuthorStLouisReplacement();
            try {
                // The existing marker classes are runtime types in shared source files.
                // Persist typed transform references, then restore these bindings on load.
                var bindings=go.GetComponent<StLouisReplacement>();var turrets=go.GetComponentsInChildren<CruiserTurret>();var funnels=go.GetComponentsInChildren<CruiserFunnel>();
                bindings.assemblyRoots=go.GetComponentsInChildren<TurretAssembly>().Select(t=>t.transform).ToArray();bindings.turretRoots=turrets.Select(t=>t.transform).ToArray();bindings.turretGroups=turrets.Select(t=>t.group).ToArray();bindings.exhaustOutlets=funnels.Select(f=>f.transform).ToArray();
                foreach(var turret in turrets)UnityEngine.Object.DestroyImmediate(turret);foreach(var assembly in go.GetComponentsInChildren<TurretAssembly>())UnityEngine.Object.DestroyImmediate(assembly);foreach(var funnel in funnels)UnityEngine.Object.DestroyImmediate(funnel);
                var meshes=new Dictionary<Mesh,Mesh>();var materials=new Dictionary<Material,Material>();int meshIndex=0,materialIndex=0;
                foreach(var filter in go.GetComponentsInChildren<MeshFilter>()) {
                    var source=filter.sharedMesh;if(!meshes.TryGetValue(source,out var mesh)) {
                        mesh=UnityEngine.Object.Instantiate(source);mesh.name="StLouis "+(++meshIndex)+" "+source.name;
                        if(meshIndex==1)AssetDatabase.CreateAsset(mesh,Folder+"/StLouisGeometry.asset");else AssetDatabase.AddObjectToAsset(mesh,Folder+"/StLouisGeometry.asset");meshes[source]=mesh;
                    }filter.sharedMesh=mesh;
                }
                foreach(var renderer in go.GetComponentsInChildren<MeshRenderer>()) {
                    var source=renderer.sharedMaterial;if(!materials.TryGetValue(source,out var material)) {
                        material=new Material(source){name="StLouis "+(++materialIndex)+" "+source.name};
                        if(materialIndex==1)AssetDatabase.CreateAsset(material,Folder+"/StLouisMaterials.asset");else AssetDatabase.AddObjectToAsset(material,Folder+"/StLouisMaterials.asset");materials[source]=material;
                    }renderer.sharedMaterial=material;
                }
                PrefabUtility.SaveAsPrefabAsset(go,Folder+"/StLouis.prefab");AssetDatabase.SaveAssets();AssetDatabase.Refresh();
                Debug.Log("ST LOUIS ASSET: saved prefab, "+meshIndex+" meshes, "+materialIndex+" materials.");
            } finally {UnityEngine.Object.DestroyImmediate(go);}
        }
        // An orthographic study, not a measured historical plan. Render target size is
        // independent of the desktop, which may clamp a requested 4K player window.
        public static void CaptureReference4K() {
            var preview=new PreviewRenderUtility();GameObject go=null,mask=null;Material maskPaint=null;Texture2D frame=null;
            bool preference=PantelleriaModels.StLouisEnabled;
            try {
                PantelleriaModels.SelectStLouis(true,false);go=Shipwright.CreatePantelleriaShip(21);
                go.GetComponent<NavalColours>().Refresh(0,0,260,20,0);go.GetComponent<NavalColours>().SetRiggingMode(0);preview.AddSingleGO(go);
                Color background=new Color(.69f,.72f,.73f);
                mask=GameObject.CreatePrimitive(PrimitiveType.Cube);mask.name="Preview waterline mask";mask.transform.position=new Vector3(35,-20,0);mask.transform.localScale=new Vector3(.1f,40,400);
                maskPaint=new Material(Shader.Find("Unlit/Color")){color=background};mask.GetComponent<Renderer>().sharedMaterial=maskPaint;preview.AddSingleGO(mask);
                preview.lights[0].intensity=1.15f;preview.lights[0].transform.rotation=Quaternion.Euler(35,-40,0);
                preview.lights[1].intensity=.65f;preview.lights[1].transform.rotation=Quaternion.Euler(15,140,0);
                preview.ambientColor=new Color(.45f,.45f,.45f);
                var camera=preview.camera;camera.orthographic=true;camera.orthographicSize=38;camera.nearClipPlane=.1f;camera.farClipPlane=1000;
                camera.transform.position=new Vector3(180,17,0);camera.transform.LookAt(new Vector3(0,17,0));camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=background;
                Directory.CreateDirectory("Artifacts/Pantelleria/StLouis/References");
                foreach(string angle in new[]{"broadside","bow-hull","stern-hull","plan"}) {
                    if(angle=="plan") {
                        mask.SetActive(false);camera.orthographicSize=38;camera.transform.position=new Vector3(0,180,0);camera.transform.LookAt(Vector3.zero,Vector3.left);
                    }else if(angle!="broadside") {
                        float side=angle=="bow-hull"?1:-1;camera.orthographicSize=16;
                        camera.transform.position=new Vector3(0,10,side*180);camera.transform.LookAt(new Vector3(0,10,0));
                        mask.transform.position=new Vector3(0,-20,side*80);mask.transform.localScale=new Vector3(400,40,.1f);
                    }
                    preview.BeginStaticPreview(new Rect(0,0,3840,2160));preview.Render();frame=preview.EndStaticPreview();
                    File.WriteAllBytes("Artifacts/Pantelleria/StLouis/References/st-louis-"+angle+"-4k.png",frame.EncodeToPNG());
                    Debug.Log("ST LOUIS REFERENCE: "+frame.width+" x "+frame.height+" "+angle+" interpreted model study.");
                    UnityEngine.Object.DestroyImmediate(frame);frame=null;
                }
            } finally {
                preview.Cleanup();if(frame!=null)UnityEngine.Object.DestroyImmediate(frame);if(maskPaint!=null)UnityEngine.Object.DestroyImmediate(maskPaint);PantelleriaModels.SelectStLouis(preference,false);
            }
        }
        public static void Prepare(){Rebuild();Review();CaptureReference4K();}
        public static void Review() {
            int checks=0;void Check(bool ok,string message){if(!ok)throw new Exception("St Louis replacement: "+message);checks++;}
            bool pref=PantelleriaModels.StLouisEnabled;GameObject go=null,sister=null,previous=null;
            try {
                PantelleriaModels.SelectStLouis(true,false);go=Shipwright.CreatePantelleriaShip(21);sister=Shipwright.CreatePantelleriaShip(22);
                var replacement=go.GetComponent<StLouisReplacement>();var d=StLouisReplacement.Definition;
                Check(replacement!=null&&sister.GetComponent<PantelleriaReplacement>()==null,"only St. Louis is replaced");
                var hull=go.transform.Find("St Louis distinct tumblehome hull").GetComponent<MeshFilter>().sharedMesh;
                Check(Mathf.Abs(hull.bounds.size.z-d.loa)<.03f&&Mathf.Abs(hull.bounds.size.x-d.beam)<.03f,"overall dimensions");
                Check(Mathf.Abs(hull.bounds.min.y+d.draft)<.01f,"nominal draft");
                var collider=go.transform.Find("St Louis distinct tumblehome hull").gameObject.AddComponent<MeshCollider>();collider.sharedMesh=hull;
                foreach(int end in new[]{-1,1})foreach(float x in new[]{-.2f,.2f})foreach(float y in new[]{-2f,1f,2.5f})Check(collider.Raycast(new Ray(new Vector3(x,y,end*70),Vector3.back*end),out var hit,30)&&hit.normal.z*end>0,"closed outward-facing hull ends");
                UnityEngine.Object.DestroyImmediate(collider);
                Check(d.deckWidths[10]<d.waterlineWidths[10]*.8f,"tumblehome");
                var guns=go.GetComponentsInChildren<GunMount>();Check(guns.Length==20,"four heavy ten secondary six representative light guns");
                Check(guns.Count(g=>g.batterySide==0)==2&&guns.Count(g=>g.batterySide==3)==2&&guns.Count(g=>g.batterySide==-1)==8&&guns.Count(g=>g.batterySide==1)==8,"battery mapping preserved");
                var turrets=go.GetComponentsInChildren<CruiserTurret>();Check(turrets.Length==2&&replacement.turretRoots.Length==2,"two bound main turrets");
                foreach(var turret in turrets) {
                    var gun=turret.GetComponentInChildren<GunMount>();var muzzle=gun.Muzzle;turret.transform.localRotation*=Quaternion.Euler(0,30,0);
                    Check(Vector3.Distance(muzzle,gun.Muzzle)>1,"training moves muzzle");
                }
                Check(go.GetComponentsInChildren<CruiserFunnel>().Length==2,"two exhaust outlets");
                Check(go.GetComponent<NavalColours>().Nation==2,"French colours");
                var meshes=go.GetComponentsInChildren<MeshFilter>(true);Check(meshes.All(m=>m.sharedMesh.vertices.All(v=>float.IsFinite(v.x)&&float.IsFinite(v.y)&&float.IsFinite(v.z))),"finite geometry");
                Check(go.GetComponentsInChildren<Transform>(true).All(t=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)==0),"no missing scripts");
                Check(guns.All(g=>float.IsFinite(g.Muzzle.x)&&g.Direction.sqrMagnitude>.99f),"valid muzzle bindings");
                replacement.PushWaterline();Check(Shader.GetGlobalFloatArray("_StLouisWaterlineWidths")[10]==d.waterlineWidths[10],"independent waterline");
                PantelleriaModels.SelectStLouis(false,false);previous=Shipwright.CreatePantelleriaShip(21);Check(previous.GetComponent<PantelleriaReplacement>()==null,"previous model available");
                var colours=go.GetComponent<NavalColours>();var body=meshes.Where(m=>!colours.IsRigging(m.transform)).ToArray();int vertices=body.Sum(m=>m.sharedMesh.vertexCount);
                Check(vertices<240000&&vertices>60000&&body.Length<1600,"bounded geometry budget");
                Directory.CreateDirectory("Artifacts/Pantelleria/StLouis");File.WriteAllText("Artifacts/Pantelleria/StLouis/model-metrics.csv","ship,vertices,mesh_components\nSt. Louis,"+vertices+","+body.Length+"\n");
                File.WriteAllText("Artifacts/Pantelleria/StLouis/editor-verification.txt","PASS: "+checks+" checks; dimensions, guns, turret movement, exhaust, French colours, prefab bindings, waterline, fallback and finite geometry. Historical offsets remain interpreted.");Debug.Log("ST LOUIS PASS: "+checks+" checks; "+vertices+" vertices, "+body.Length+" meshes.");
            } finally {if(go!=null)UnityEngine.Object.DestroyImmediate(go);if(sister!=null)UnityEngine.Object.DestroyImmediate(sister);if(previous!=null)UnityEngine.Object.DestroyImmediate(previous);PantelleriaModels.SelectStLouis(pref,false);}
        }
    }
}
