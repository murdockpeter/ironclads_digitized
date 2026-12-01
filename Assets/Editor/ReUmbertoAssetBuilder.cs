using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Ironclads.Editor
{
    public static class ReUmbertoAssetBuilder
    {
        const string Folder="Assets/Resources/PantelleriaReplacements";
        public static void RebuildAndDeliver(){ProjectBuilder.DeliverPantelleriaReUmberto();}
        public static void EnsureAsset(){if(AssetDatabase.LoadAssetAtPath<GameObject>(Folder+"/ReUmberto.prefab")==null)Rebuild();}
        [MenuItem("Ironclads/Rebuild ReUmberto replacement asset")]
        public static void Rebuild()
        {
            Directory.CreateDirectory(Folder);AssetDatabase.Refresh();
            // Delete only this generator's three named outputs, preserving the definition and other replacements.
            foreach(string file in new[]{"ReUmberto.prefab","ReUmbertoGeometry.asset","ReUmbertoMaterials.asset"})if(AssetDatabase.LoadMainAssetAtPath(Folder+"/"+file)!=null)AssetDatabase.DeleteAsset(Folder+"/"+file);
            var go=Shipwright.AuthorReUmbertoReplacement();
            try {
                // The existing marker classes are runtime types in shared source files.
                // Persist typed transform references, then restore these bindings on load.
                var bindings=go.GetComponent<ReUmbertoReplacement>();var turrets=go.GetComponentsInChildren<CruiserTurret>();var funnels=go.GetComponentsInChildren<CruiserFunnel>();
                bindings.assemblyRoots=go.GetComponentsInChildren<TurretAssembly>().Select(t=>t.transform).ToArray();bindings.turretRoots=turrets.Select(t=>t.transform).ToArray();bindings.turretGroups=turrets.Select(t=>t.group).ToArray();bindings.exhaustOutlets=funnels.Select(f=>f.transform).ToArray();
                foreach(var turret in turrets)UnityEngine.Object.DestroyImmediate(turret);foreach(var assembly in go.GetComponentsInChildren<TurretAssembly>())UnityEngine.Object.DestroyImmediate(assembly);foreach(var funnel in funnels)UnityEngine.Object.DestroyImmediate(funnel);
                var meshes=new Dictionary<Mesh,Mesh>();var materials=new Dictionary<Material,Material>();int meshIndex=0,materialIndex=0;
                foreach(var filter in go.GetComponentsInChildren<MeshFilter>()) {
                    var source=filter.sharedMesh;if(!meshes.TryGetValue(source,out var mesh)) {
                        mesh=UnityEngine.Object.Instantiate(source);mesh.name="ReUmberto "+(++meshIndex)+" "+source.name;
                        if(meshIndex==1)AssetDatabase.CreateAsset(mesh,Folder+"/ReUmbertoGeometry.asset");else AssetDatabase.AddObjectToAsset(mesh,Folder+"/ReUmbertoGeometry.asset");meshes[source]=mesh;
                    }filter.sharedMesh=mesh;
                }
                foreach(var renderer in go.GetComponentsInChildren<MeshRenderer>()) {
                    var source=renderer.sharedMaterial;if(!materials.TryGetValue(source,out var material)) {
                        material=new Material(source){name="ReUmberto "+(++materialIndex)+" "+source.name};
                        if(materialIndex==1)AssetDatabase.CreateAsset(material,Folder+"/ReUmbertoMaterials.asset");else AssetDatabase.AddObjectToAsset(material,Folder+"/ReUmbertoMaterials.asset");materials[source]=material;
                    }renderer.sharedMaterial=material;
                }
                PrefabUtility.SaveAsPrefabAsset(go,Folder+"/ReUmberto.prefab");AssetDatabase.SaveAssets();AssetDatabase.Refresh();
                Debug.Log("RE UMBERTO ASSET: saved prefab, "+meshIndex+" meshes, "+materialIndex+" materials.");
            } finally {UnityEngine.Object.DestroyImmediate(go);}
        }
        // An orthographic study, not a measured historical plan. Render target size is
        // independent of the desktop, which may clamp a requested 4K player window.
        public static void CaptureReference4K() {
            var preview=new PreviewRenderUtility();GameObject go=null,mask=null;Material maskPaint=null;Texture2D frame=null;
            bool preference=PantelleriaModels.ReUmbertoEnabled;
            try {
                PantelleriaModels.SelectReUmberto(true,false);go=Shipwright.CreatePantelleriaShip(13);
                go.GetComponent<NavalColours>().Refresh(0,0,260,20,0);go.GetComponent<NavalColours>().SetRiggingMode(0);preview.AddSingleGO(go);
                Color background=new Color(.69f,.72f,.73f);
                mask=GameObject.CreatePrimitive(PrimitiveType.Cube);mask.name="Preview waterline mask";mask.transform.position=new Vector3(35,-20,0);mask.transform.localScale=new Vector3(.1f,40,400);
                maskPaint=new Material(Shader.Find("Unlit/Color")){color=background};mask.GetComponent<Renderer>().sharedMaterial=maskPaint;preview.AddSingleGO(mask);
                preview.lights[0].intensity=1.15f;preview.lights[0].transform.rotation=Quaternion.Euler(35,-40,0);
                preview.lights[1].intensity=.65f;preview.lights[1].transform.rotation=Quaternion.Euler(15,140,0);
                preview.ambientColor=new Color(.45f,.45f,.45f);
                var camera=preview.camera;camera.orthographic=true;camera.orthographicSize=38;camera.nearClipPlane=.1f;camera.farClipPlane=1000;
                camera.transform.position=new Vector3(180,17,0);camera.transform.LookAt(new Vector3(0,17,0));camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=background;
                Directory.CreateDirectory("Artifacts/Pantelleria/ReUmberto/References");
                foreach(string angle in new[]{"broadside","bow-hull","stern-hull","plan"}) {
                    if(angle=="plan") {
                        mask.SetActive(false);camera.orthographicSize=38;camera.transform.position=new Vector3(0,180,0);camera.transform.LookAt(Vector3.zero,Vector3.left);
                    }else if(angle!="broadside") {
                        float side=angle=="bow-hull"?1:-1;camera.orthographicSize=16;
                        camera.transform.position=new Vector3(0,10,side*180);camera.transform.LookAt(new Vector3(0,10,0));
                        mask.transform.position=new Vector3(0,-20,side*80);mask.transform.localScale=new Vector3(400,40,.1f);
                    }
                    preview.BeginStaticPreview(new Rect(0,0,3840,2160));preview.Render();frame=preview.EndStaticPreview();
                    File.WriteAllBytes("Artifacts/Pantelleria/ReUmberto/References/re-umberto-"+angle+"-4k.png",frame.EncodeToPNG());
                    Debug.Log("RE UMBERTO REFERENCE: "+frame.width+" x "+frame.height+" "+angle+" interpreted model study.");
                    UnityEngine.Object.DestroyImmediate(frame);frame=null;
                }
            } finally {
                preview.Cleanup();if(frame!=null)UnityEngine.Object.DestroyImmediate(frame);if(maskPaint!=null)UnityEngine.Object.DestroyImmediate(maskPaint);PantelleriaModels.SelectReUmberto(preference,false);
            }
        }
        public static void Prepare(){Rebuild();Review();}
        public static void Review() {
            int checks=0;void Check(bool ok,string message){if(!ok)throw new Exception("Re Umberto replacement: "+message);checks++;}
            bool pref=PantelleriaModels.ReUmbertoEnabled;PantelleriaModels.SelectReUmberto(true,false);
            GameObject go=null,previous=null,sister=null;
            try {
                go=Shipwright.CreatePantelleriaShip(13);previous=Shipwright.CreatePantelleriaTemplate(13);sister=Shipwright.CreatePantelleriaShip(14);
                Check(go.GetComponent<ReUmbertoReplacement>()!=null&&sister.GetComponent<PantelleriaReplacement>()==null,"only the researched lead ship is replaced");
                var d=ReUmbertoReplacement.Definition;var hullObject=go.transform.Find("Re Umberto distinct ram hull").gameObject;var hull=hullObject.GetComponent<MeshFilter>().sharedMesh;
                Check(Mathf.Abs(hull.bounds.size.z-127.6f)<.02f&&Mathf.Abs(hull.bounds.size.x-23.4f)<.02f&&Mathf.Abs(hull.bounds.min.y+9)<.01f,"Marina Militare overall length, beam and nominal draft");
                var colours=go.GetComponent<NavalColours>();var body=go.GetComponentsInChildren<MeshFilter>(true).Where(m=>!colours.IsRigging(m.transform)).ToArray();
                var old=previous.GetComponentsInChildren<MeshFilter>(true).Where(m=>!previous.GetComponent<NavalColours>().IsRigging(m.transform)).ToArray();
                int vertices=body.Sum(m=>m.sharedMesh.vertexCount),oldVertices=old.Sum(m=>m.sharedMesh.vertexCount);
                Directory.CreateDirectory("Artifacts/Pantelleria/ReUmberto");File.WriteAllText("Artifacts/Pantelleria/ReUmberto/model-metrics.csv",$"model,vertices,mesh_components\nGenerated,{oldVertices},{old.Length}\nReplacement,{vertices},{body.Length}\n");
                Debug.Log($"RE UMBERTO MODEL: {vertices} vertices, {body.Length} meshes; previous {oldVertices}, {old.Length}.");
                Check(vertices>=oldVertices*.9f&&vertices<=oldVertices*1.15f&&body.Length>=old.Length*.85f&&body.Length<=old.Length*1.15f,"comparable vertex and render-component budgets");
                Check(go.GetComponentsInChildren<GunMount>().Length==18&&go.GetComponentsInChildren<CruiserTurret>().Length==2,"eighteen active gun slots and two trainable main mounts");
                var funnels=go.GetComponentsInChildren<CruiserFunnel>();Check(funnels.Length==3,"three operating funnel anchors");
                Check(funnels.Count(f=>f.transform.localPosition.z>0)==2&&funnels.Count(f=>f.transform.localPosition.z<0)==1,"forward abreast pair and single aft uptake");
                var highSpar=body.Where(m=>m.GetComponent<MeshRenderer>().sharedMaterial.shader.name!="Ironclads/Naval Cloth").SelectMany(m=>m.sharedMesh.vertices.Select(v=>go.transform.InverseTransformPoint(m.transform.TransformPoint(v)))).Where(v=>v.y>33).ToArray();
                Check(highSpar.Length>0&&highSpar.All(v=>Mathf.Abs(v.x)<.2f&&Mathf.Abs(v.z)<.2f),"single central topmast above the signal yards");
                Check(colours.Nation==1&&Mathf.Abs(colours.Pennant.localPosition.z)<.001f&&Mathf.Abs(colours.Ensign.localPosition.z)<.001f,"Italian colours on the single mast");
                Check(body.All(m=>m.sharedMesh.vertices.All(v=>float.IsFinite(v.x)&&float.IsFinite(v.y)&&float.IsFinite(v.z))),"finite model and flag geometry");
                Check(body.Where(m=>m.GetComponent<MeshRenderer>().sharedMaterial.shader.name!="Ironclads/Naval Cloth").All(m=>EditorUtility.IsPersistent(m.sharedMesh)),"replacement instantiates persisted geometry");
                Check(go.GetComponentsInChildren<Transform>(true).All(t=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)==0),"no missing prefab scripts");
                foreach(var gun in go.GetComponentsInChildren<GunMount>())Check(float.IsFinite(gun.Muzzle.x)&&gun.Direction.sqrMagnitude>.99f,"finite active muzzle "+gun.name);
                var collider=hullObject.AddComponent<MeshCollider>();collider.sharedMesh=hull;
                foreach(int end in new[]{-1,1})foreach(float x in new[]{-.2f,.2f})foreach(float y in new[]{.5f,2f,4f}) {
                    Check(collider.Raycast(new Ray(new Vector3(x,y,end*80),Vector3.back*end),out var hit,30)&&hit.normal.z*end>0,"closed outward stem/counter "+end+" "+y);
                }
                foreach(var gun in go.GetComponentsInChildren<GunMount>())Check(!collider.Raycast(new Ray(gun.Muzzle,gun.Direction),out var hit,3),"muzzle clears hull "+gun.name);
                UnityEngine.Object.DestroyImmediate(collider);
                foreach(var turret in go.GetComponentsInChildren<CruiserTurret>()) {
                    var tr=turret.transform;var pts=turret.GetComponentsInChildren<MeshFilter>().SelectMany(m=>m.sharedMesh.vertices.Select(v=>tr.InverseTransformPoint(m.transform.TransformPoint(v)))).ToArray();
                    Check(pts.Min(v=>v.y)<=0&&pts.Min(v=>v.y)>-.15f,"barbette reaches deck");
                    // An open annulus is explicit source geometry, not a generic closed gunhouse.
                    Check(tr.name.Contains("open twin")&&pts.Any(v=>v.y>3)&&!pts.Any(v=>v.y>3.5f&&Mathf.Abs(v.x)>4),"exposed main carriage above sloping open armor");
                }
                var binding=go.GetComponent<ReUmbertoReplacement>();binding.PushWaterline();Check(Shader.GetGlobalFloatArray("_ReUmbertoWaterlineWidths")[5]==d.waterlineWidths[5]&&binding.WashProfile==-3,"independent hull-contact profile");
                Check(d.WaterlineWidth(d.waterlineFore+1)==0&&d.WaterlineWidth(d.waterlineAft-1)==0,"no width outside waterline endpoints");
                File.WriteAllText("Artifacts/Pantelleria/ReUmberto/editor-verification.txt",$"PASS: {checks} replacement checks; dimensions, budget, open barbettes, battery count, three-funnel topology, single mast, saved geometry, hull closure, waterline and colours. Numerical sections remain interpreted.");Debug.Log($"RE UMBERTO PASS: {checks} checks.");
            }finally{if(go!=null)UnityEngine.Object.DestroyImmediate(go);if(previous!=null)UnityEngine.Object.DestroyImmediate(previous);if(sister!=null)UnityEngine.Object.DestroyImmediate(sister);PantelleriaModels.SelectReUmberto(pref,false);}
        }
    }
}
