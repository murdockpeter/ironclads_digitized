using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Ironclads.Editor
{
    public static class BouvetAssetBuilder
    {
        const string Folder="Assets/Resources/PantelleriaReplacements";
        public static void RebuildAndDeliver(){Rebuild();ProjectBuilder.DeliverPantelleriaBouvet();}
        public static void EnsureAsset(){if(AssetDatabase.LoadAssetAtPath<GameObject>(Folder+"/Bouvet.prefab")==null)Rebuild();}
        [MenuItem("Ironclads/Rebuild Bouvet replacement asset")]
        public static void Rebuild()
        {
            Directory.CreateDirectory(Folder);AssetDatabase.Refresh();
            // Delete only this generator's three named outputs, preserving the definition and other replacements.
            foreach(string file in new[]{"Bouvet.prefab","BouvetGeometry.asset","BouvetMaterials.asset"})if(AssetDatabase.LoadMainAssetAtPath(Folder+"/"+file)!=null)AssetDatabase.DeleteAsset(Folder+"/"+file);
            var go=Shipwright.AuthorBouvetReplacement();
            try {
                // The existing marker classes are runtime types in shared source files.
                // Persist typed transform references, then restore these bindings on load.
                var bindings=go.GetComponent<BouvetReplacement>();var turrets=go.GetComponentsInChildren<CruiserTurret>();var funnels=go.GetComponentsInChildren<CruiserFunnel>();
                bindings.assemblyRoots=go.GetComponentsInChildren<TurretAssembly>().Select(t=>t.transform).ToArray();bindings.turretRoots=turrets.Select(t=>t.transform).ToArray();bindings.turretGroups=turrets.Select(t=>t.group).ToArray();bindings.exhaustOutlets=funnels.Select(f=>f.transform).ToArray();
                foreach(var turret in turrets)UnityEngine.Object.DestroyImmediate(turret);foreach(var assembly in go.GetComponentsInChildren<TurretAssembly>())UnityEngine.Object.DestroyImmediate(assembly);foreach(var funnel in funnels)UnityEngine.Object.DestroyImmediate(funnel);
                var meshes=new Dictionary<Mesh,Mesh>();var materials=new Dictionary<Material,Material>();int meshIndex=0,materialIndex=0;
                foreach(var filter in go.GetComponentsInChildren<MeshFilter>()) {
                    var source=filter.sharedMesh;if(!meshes.TryGetValue(source,out var mesh)) {
                        mesh=UnityEngine.Object.Instantiate(source);mesh.name="Bouvet "+(++meshIndex)+" "+source.name;
                        if(meshIndex==1)AssetDatabase.CreateAsset(mesh,Folder+"/BouvetGeometry.asset");else AssetDatabase.AddObjectToAsset(mesh,Folder+"/BouvetGeometry.asset");meshes[source]=mesh;
                    }filter.sharedMesh=mesh;
                }
                foreach(var renderer in go.GetComponentsInChildren<MeshRenderer>()) {
                    var source=renderer.sharedMaterial;if(!materials.TryGetValue(source,out var material)) {
                        material=new Material(source){name="Bouvet "+(++materialIndex)+" "+source.name};
                        if(materialIndex==1)AssetDatabase.CreateAsset(material,Folder+"/BouvetMaterials.asset");else AssetDatabase.AddObjectToAsset(material,Folder+"/BouvetMaterials.asset");materials[source]=material;
                    }renderer.sharedMaterial=material;
                }
                PrefabUtility.SaveAsPrefabAsset(go,Folder+"/Bouvet.prefab");AssetDatabase.SaveAssets();AssetDatabase.Refresh();
                Debug.Log("BOUVET ASSET: saved prefab, "+meshIndex+" meshes, "+materialIndex+" materials.");
            } finally {UnityEngine.Object.DestroyImmediate(go);}
        }
        // An orthographic study, not a measured historical plan. Render target size is
        // independent of the desktop, which may clamp a requested 4K player window.
        public static void CaptureReference4K() {
            var preview=new PreviewRenderUtility();GameObject go=null,mask=null;Material maskPaint=null;Texture2D frame=null;
            bool preference=PantelleriaModels.BouvetEnabled;
            try {
                PantelleriaModels.SelectBouvet(true,false);go=Shipwright.CreatePantelleriaShip(24);
                go.GetComponent<NavalColours>().Refresh(0,0,260,20,0);go.GetComponent<NavalColours>().SetRiggingMode(0);preview.AddSingleGO(go);
                Color background=new Color(.69f,.72f,.73f);
                mask=GameObject.CreatePrimitive(PrimitiveType.Cube);mask.name="Preview waterline mask";mask.transform.position=new Vector3(35,-20,0);mask.transform.localScale=new Vector3(.1f,40,400);
                maskPaint=new Material(Shader.Find("Unlit/Color")){color=background};mask.GetComponent<Renderer>().sharedMaterial=maskPaint;preview.AddSingleGO(mask);
                preview.lights[0].intensity=1.15f;preview.lights[0].transform.rotation=Quaternion.Euler(35,-40,0);
                preview.lights[1].intensity=.65f;preview.lights[1].transform.rotation=Quaternion.Euler(15,140,0);
                preview.ambientColor=new Color(.45f,.45f,.45f);
                var camera=preview.camera;camera.orthographic=true;camera.orthographicSize=38;camera.nearClipPlane=.1f;camera.farClipPlane=1000;
                camera.transform.position=new Vector3(180,17,0);camera.transform.LookAt(new Vector3(0,17,0));camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=background;
                Directory.CreateDirectory("Artifacts/Pantelleria/Bouvet/References");
                foreach(string angle in new[]{"broadside","bow-hull","stern-hull","plan"}) {
                    if(angle=="plan") {
                        mask.SetActive(false);camera.orthographicSize=38;camera.transform.position=new Vector3(0,180,0);camera.transform.LookAt(Vector3.zero,Vector3.left);
                    }else if(angle!="broadside") {
                        float side=angle=="bow-hull"?1:-1;camera.orthographicSize=16;
                        camera.transform.position=new Vector3(0,10,side*180);camera.transform.LookAt(new Vector3(0,10,0));
                        mask.transform.position=new Vector3(0,-20,side*80);mask.transform.localScale=new Vector3(400,40,.1f);
                    }
                    preview.BeginStaticPreview(new Rect(0,0,3840,2160));preview.Render();frame=preview.EndStaticPreview();
                    File.WriteAllBytes("Artifacts/Pantelleria/Bouvet/References/bouvet-early-"+angle+"-4k.png",frame.EncodeToPNG());
                    Debug.Log("BOUVET REFERENCE: "+frame.width+" x "+frame.height+" "+angle+" interpreted model study.");
                    UnityEngine.Object.DestroyImmediate(frame);frame=null;
                }
            } finally {
                preview.Cleanup();if(frame!=null)UnityEngine.Object.DestroyImmediate(frame);if(maskPaint!=null)UnityEngine.Object.DestroyImmediate(maskPaint);PantelleriaModels.SelectBouvet(preference,false);
            }
        }
        public static void Review() {
            int checks=0;void Check(bool ok,string message){if(!ok)throw new Exception("Bouvet replacement: "+message);checks++;}
            bool pref=PantelleriaModels.BouvetEnabled;PantelleriaModels.SelectBouvet(true,false);GameObject go=null,neighbor=null,canopus=null;
            try {
                go=Shipwright.CreatePantelleriaShip(24);neighbor=Shipwright.CreatePantelleriaShip(25);canopus=Shipwright.CreatePantelleriaShip(0);
                Check(go.GetComponent<BouvetReplacement>()!=null&&neighbor.GetComponent<PantelleriaReplacement>()==null,"only Bouvet is replaced in the French group");
                var d=BouvetReplacement.Definition;var hull=go.transform.Find("Bouvet distinct tumblehome hull").GetComponent<MeshFilter>().sharedMesh;
                Check(Mathf.Abs(hull.bounds.size.z-d.loa)<.02f&&Mathf.Abs(hull.bounds.size.x-d.beam)<.02f,"hull overall dimensions");Check(Mathf.Abs(hull.bounds.min.y+d.draft)<.001f,"nominal draft");
                var body=go.GetComponentsInChildren<MeshFilter>(true).Where(m=>!go.GetComponent<NavalColours>().IsRigging(m.transform)).ToArray();int vertices=body.Sum(m=>m.sharedMesh.vertexCount),meshes=body.Length;
                Debug.Log("BOUVET MODEL: "+vertices+" vertices, "+meshes+" mesh components including national colours; decorative hoists excluded.");
                Directory.CreateDirectory("Artifacts/Pantelleria/Bouvet");File.WriteAllText("Artifacts/Pantelleria/Bouvet/model-metrics.csv","ship,vertices,mesh_components\nBouvet,"+vertices+","+meshes+"\n");
                Check(vertices>=135000&&vertices<=170000&&meshes>=850&&meshes<=1250,"fleet-comparable geometry budget");
                Check(go.GetComponentsInChildren<GunMount>().Length==18,"four heavy, eight secondary and six representative active light slots");
                Check(go.GetComponentsInChildren<CruiserTurret>().Length==2&&go.GetComponentsInChildren<TurretAssembly>().Length==12,"trainable end mounts and restored fixed side gunhouses");Check(go.GetComponentsInChildren<CruiserFunnel>().Length==2,"two exhaust bindings");
                Check(go.GetComponentsInChildren<CruiserFunnel>().All(f=>f.transform.localPosition.y<20),"compact early funnel silhouette");
                foreach(var assembly in go.GetComponentsInChildren<TurretAssembly>().Where(a=>a.name.Contains("138 mm"))) {
                    var points=assembly.GetComponentsInChildren<MeshFilter>().SelectMany(m=>m.sharedMesh.vertices.Select(v=>assembly.transform.InverseTransformPoint(m.transform.TransformPoint(v))));
                    Check(points.Max(v=>v.y)<1.9f,"secondary gunhouse has a shallow supported roof");
                }

                foreach(var mount in go.GetComponentsInChildren<GunMount>())Check(float.IsFinite(mount.Muzzle.x)&&mount.Direction.sqrMagnitude>.99f,"valid muzzle "+mount.name);
                Check(go.GetComponentsInChildren<Transform>(true).All(t=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)==0),"saved prefab has no missing scripts");
                Check(body.All(m=>m.sharedMesh.vertices.All(v=>float.IsFinite(v.x)&&float.IsFinite(v.y)&&float.IsFinite(v.z))),"finite mesh geometry");
                Check(body.Where(m=>m.GetComponent<MeshRenderer>().sharedMaterial.shader.name!="Ironclads/Naval Cloth").All(m=>EditorUtility.IsPersistent(m.sharedMesh)),"saved mesh assets used at runtime");
                var mid=hull.vertices.Where(v=>Mathf.Abs(v.z)<.3f).ToArray();float water=mid.Where(v=>Mathf.Abs(v.y)<.01f).Max(v=>Mathf.Abs(v.x)),deck=mid.Where(v=>v.y>d.DeckHeight(0)-.1f).Max(v=>Mathf.Abs(v.x));Check(deck<water*.72f,"actual hull has pronounced tumblehome");
                var collider=go.transform.Find("Bouvet distinct tumblehome hull").gameObject.AddComponent<MeshCollider>();collider.sharedMesh=hull;
                foreach(int end in new[]{-1,1})foreach(float x in new[]{-.25f,.25f})foreach(float fraction in new[]{.10f,.25f,.5f,.75f,.9f}){float y=d.deckY[end<0?0:20]*fraction;Check(collider.Raycast(new Ray(new Vector3(x,y,end*(d.loa*.5f+10)),Vector3.back*end),out var hit,25)&&hit.normal.z*end>0,"closed outward-facing stem/counter "+end+" "+y);}
                Check(Mathf.Abs(d.waterlineFore-d.waterlineAft-397*.3048f)<.001f,"Jane 397-foot waterline span");
                var janeRows=new List<string>{"quantity,reference_m,model_m,x_m,z_m",FormattableString.Invariant($"Waterline length,{397*.3048f:F4},{d.waterlineFore-d.waterlineAft:F4},,")};
                var heavy=go.GetComponentsInChildren<TurretAssembly>().Where(a=>a.name.Contains("305 mm")||a.name.Contains("274 mm")).ToArray();
                foreach(var assembly in heavy) {
                    var gun=assembly.GetComponentInChildren<GunMount>();float expected=assembly.name.StartsWith("Forward")?28*.3048f:21*.3048f;
                    Check(Mathf.Abs(gun.Muzzle.y-expected)<.02f,"Jane heavy gun axis height "+assembly.name);
                    string label=assembly.name+(assembly.name.Contains("274 mm")?(assembly.transform.localPosition.x<0?" port":" starboard"):"");
                    janeRows.Add(FormattableString.Invariant($"{label},{expected:F4},{gun.Muzzle.y:F4},{gun.Muzzle.x:F4},{gun.Muzzle.z:F4}"));
                    Check(!collider.Raycast(new Ray(gun.Muzzle,gun.Direction),out var barrelHit,2),"heavy muzzle clears the hull "+assembly.name);
                }
                File.WriteAllLines("Artifacts/Pantelleria/Bouvet/janes-measurements.csv",janeRows);
                UnityEngine.Object.DestroyImmediate(collider);
                foreach(var turret in go.GetComponentsInChildren<CruiserTurret>()){float z=turret.transform.localPosition.z;float bottom=turret.GetComponentsInChildren<MeshFilter>().SelectMany(m=>m.sharedMesh.vertices.Select(v=>go.transform.InverseTransformPoint(m.transform.TransformPoint(v)).y)).Min();Check(bottom<=d.DeckHeight(z)+.05f&&bottom>=d.DeckHeight(z)-.2f,"main barbette meets its deck");}
                var colours=go.GetComponent<NavalColours>();Check(colours.Nation==2&&Mathf.Abs(colours.Pennant.localPosition.z-24)<.001f&&Mathf.Abs(colours.Ensign.localPosition.z+30)<.001f,"French colours and distinct mast anchors");
                go.GetComponent<BouvetReplacement>().PushWaterline();var c=canopus.GetComponent<CanopusReplacement>();if(c!=null)c.PushWaterline();Check(Shader.GetGlobalFloatArray("_BouvetWaterlineWidths")[5]==d.waterlineWidths[5],"independent Bouvet waterline survives Canopus binding");
                File.WriteAllText("Artifacts/Pantelleria/Bouvet/editor-verification.txt","PASS: "+checks+" replacement checks. Hull dimensions, closed ends, tumblehome, active mounts, prefab bindings, French colours, independent waterline and geometry budget. Offsets remain interpreted.");Debug.Log("BOUVET PASS: "+checks+" replacement checks.");
            }finally{if(go!=null)UnityEngine.Object.DestroyImmediate(go);if(neighbor!=null)UnityEngine.Object.DestroyImmediate(neighbor);if(canopus!=null)UnityEngine.Object.DestroyImmediate(canopus);PantelleriaModels.SelectBouvet(pref,false);}
        }
    }
}
