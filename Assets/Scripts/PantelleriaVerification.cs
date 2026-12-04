using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace Ironclads
{
    public class PantelleriaVerification : MonoBehaviour
    {
        readonly List<string> errors=new List<string>();string output;
        void OnEnable()=>Application.logMessageReceived+=Log;
        void OnDisable()=>Application.logMessageReceived-=Log;
        void Log(string message,string trace,LogType type){if(type==LogType.Error||type==LogType.Exception||type==LogType.Assert)errors.Add(message+"\n"+trace);}
        void Check(bool ok,string message){if(!ok)errors.Add(message);}
        IEnumerator Capture(string name){yield return null;yield return new WaitForEndOfFrame();ScreenCapture.CaptureScreenshot(Path.Combine(output,name+".png"));yield return null;}
        IEnumerator ReviewWeather(MaritimeScene scene)
        {
            float rain=scene.scenario.rain;string clock=scene.scenario.utc;
            Check(Enumerable.Range(0,42).Select(PantelleriaAppearance.FinishSeed).Distinct().Count()==42,"all ships retain unique finish seeds");
            foreach(int ship in new[]{0,1}) {
                scene.scenario.rain=0;scene.Focus(ship);
                scene.target=scene.scenario.ships[ship].Position+Quaternion.Euler(0,scene.scenario.ships[ship].heading,0)*new Vector3(0,6,PantelleriaScenario.Ships[ship].model.length*.39f);
                scene.pitch=35;scene.distance=30;scene.SetCamera();scene.UpdateWorld();yield return new WaitForSeconds(.7f);yield return Capture("weathered-deck-dry-"+ship);
                var deck=scene.vessels[ship].GetComponentsInChildren<MeshRenderer>().First(r=>r.sharedMaterial.shader.name=="Ironclads/Pantelleria Teak");var properties=new MaterialPropertyBlock();deck.GetPropertyBlock(properties);
                Check(properties.GetFloat("_FinishSeed")==PantelleriaAppearance.FinishSeed(ship),"runtime deck retains stable seed "+ship);
                if(ship==0){scene.scenario.rain=1;scene.UpdateWorld();Check(Shader.GetGlobalFloat("_PantelleriaRain")==1,"rain drives exposed finish wetness");yield return new WaitForSeconds(.3f);yield return Capture("weathered-deck-wet-0");}
            }
            scene.scenario.rain=rain;scene.UpdateWorld();Check(scene.scenario.utc==clock,"finish previews do not advance game clock");
        }
        IEnumerator ReviewSeas(MaritimeScene scene)
        {
            var s=scene.scenario;float height=s.waveHeight,wind=s.windFrom;var speeds=s.ships.Select(ship=>ship.speed).ToArray();
            string clock=s.utc;scene.Focus(0);scene.pitch=12;scene.distance=190;scene.SetCamera();s.waveHeight=3;s.windFrom=s.ships[0].heading;scene.UpdateWorld();
            int before=scene.pantelleriaWash.TotalSprayEmitted;yield return new WaitForSeconds(6);yield return Capture("hull-head-sea");
            Check(scene.pantelleriaWash.TotalSprayEmitted>before&&scene.pantelleriaWash.SprayParticleCount<=500,"rough head sea produces bounded crest-impact droplets");
            Check(scene.NearOceanSurface.sharedMesh.vertexCount==769*769,"fine near-water mesh active");
            s.windFrom=s.ships[0].heading+90;scene.UpdateWorld();yield return new WaitForSeconds(1);yield return Capture("hull-beam-sea");
            s.windFrom=s.ships[0].heading+180;scene.UpdateWorld();yield return new WaitForSeconds(1);yield return Capture("hull-following-sea");
            foreach(var ship in s.ships)ship.speed=0;scene.UpdateWorld();Check(scene.pantelleriaWash.ActiveCount==0&&scene.pantelleriaWash.HullContactCount>0,"stopped hulls retain wave contact without movement wake");yield return Capture("hull-stopped-rough");
            s.waveHeight=0;scene.UpdateWorld();Check(scene.pantelleriaWash.HullContactCount==0&&scene.pantelleriaWash.SprayParticleCount==0,"calm stopped ships have no contact foam or spray");yield return Capture("hull-stopped-calm");
            for(int ship=0;ship<42;ship++)s.ships[ship].speed=speeds[ship];s.waveHeight=height;s.windFrom=wind;scene.UpdateWorld();Check(s.utc==clock,"sea effects leave operational clock unchanged");
        }
        IEnumerator ReviewCanopus(MaritimeScene scene)
        {
            bool preference=PantelleriaModels.CanopusEnabled;string state=JsonUtility.ToJson(scene.scenario);var ocean=scene.vessels[1];
            scene.SelectCanopusModel(true,false);Check(scene.vessels[0].GetComponent<CanopusReplacement>()!=null&&scene.vessels[1].GetComponent<CanopusReplacement>()==null,"Canopus replacement loads without changing Ocean");
            scene.Focus(0);scene.target=scene.scenario.ships[0].Position+Vector3.up*10;scene.yaw=scene.scenario.ships[0].heading-90;scene.pitch=7;scene.distance=180;scene.SetCamera();scene.UpdateWorld();yield return new WaitForSeconds(.4f);yield return Capture("canopus-prototype-broadside");
            scene.yaw=scene.scenario.ships[0].heading-45;scene.pitch=22;scene.distance=170;scene.SetCamera();yield return Capture("canopus-prototype-quarter");
            scene.yaw=scene.scenario.ships[0].heading;scene.pitch=12;scene.distance=160;scene.SetCamera();yield return Capture("canopus-prototype-stern");
            scene.yaw=scene.scenario.ships[0].heading+180;scene.pitch=12;scene.SetCamera();yield return Capture("canopus-prototype-bow");
            scene.pitch=78;scene.yaw=scene.scenario.ships[0].heading;scene.SetCamera();yield return Capture("canopus-prototype-plan");
            scene.pitch=20;scene.yaw=scene.scenario.ships[0].heading-65;scene.distance=185;scene.SetCamera();yield return Capture("canopus-prototype-comparison");
            scene.SelectCanopusModel(false,false);yield return new WaitForSeconds(.3f);yield return Capture("canopus-previous-comparison");
            Check(scene.vessels[0].GetComponent<CanopusReplacement>()==null,"previous model can be restored");scene.SelectCanopusModel(true,false);
            Check(scene.vessels[1]==ocean&&JsonUtility.ToJson(scene.scenario)==state,"model swap preserves Ocean, clock, orders and game state");
            var main=scene.vessels[0].GetComponentsInChildren<GunMount>().First(g=>g.GetComponentInParent<CruiserTurret>()!=null&&g.GetComponentInParent<CruiserTurret>().group==0);
            scene.target=main.Muzzle;scene.distance=18;scene.pitch=5;scene.yaw=Mathf.Atan2(main.Direction.x,main.Direction.z)*Mathf.Rad2Deg+180;scene.SetCamera();yield return Capture("canopus-prototype-muzzle");
            if(!preference)scene.SelectCanopusModel(false,false);
        }
        IEnumerator ReviewBouvet(MaritimeScene scene) {
            bool pref=PantelleriaModels.BouvetEnabled;string state=JsonUtility.ToJson(scene.scenario);var neighbor=scene.vessels[25];var canopus=scene.vessels[0];
            scene.SelectBouvetModel(true,false);Check(scene.vessels[24].GetComponent<BouvetReplacement>()!=null,"Bouvet replacement loads");
            scene.Focus(24);scene.target=scene.scenario.ships[24].Position+Vector3.up*12;scene.yaw=scene.scenario.ships[24].heading-90;scene.pitch=4;scene.distance=175;scene.SetCamera();scene.UpdateWorld();yield return new WaitForSeconds(.4f);yield return Capture("bouvet-prototype-broadside");
            int rigging=NavalColours.RiggingMode;bool overlay=scene.showOverlay;NavalColours.SelectRiggingMode(0,false);scene.showOverlay=false;scene.distance=130;scene.SetCamera();scene.UpdateWorld();yield return Capture("bouvet-early-profile-clean");scene.yaw=scene.scenario.ships[24].heading-120;scene.pitch=8;scene.SetCamera();yield return Capture("bouvet-early-bow-quarter-clean");scene.distance=175;NavalColours.SelectRiggingMode(rigging,false);scene.showOverlay=overlay;scene.UpdateWorld();
            scene.yaw=scene.scenario.ships[24].heading-45;scene.pitch=24;scene.SetCamera();yield return Capture("bouvet-prototype-quarter");
            scene.yaw=scene.scenario.ships[24].heading+180;scene.pitch=14;scene.SetCamera();yield return Capture("bouvet-prototype-bow");
            scene.yaw=scene.scenario.ships[24].heading;scene.SetCamera();yield return Capture("bouvet-prototype-stern");
            scene.pitch=78;scene.SetCamera();yield return Capture("bouvet-prototype-plan");
            scene.yaw=scene.scenario.ships[24].heading-70;scene.pitch=22;scene.SetCamera();yield return Capture("bouvet-prototype-comparison");
            scene.SelectBouvetModel(false,false);yield return new WaitForSeconds(.3f);yield return Capture("bouvet-previous-comparison");Check(scene.vessels[24].GetComponent<PantelleriaReplacement>()==null,"Bouvet previous model restores");
            scene.SelectBouvetModel(true,false);Check(scene.vessels[25]==neighbor&&scene.vessels[0]==canopus&&JsonUtility.ToJson(scene.scenario)==state,"Bouvet swap preserves Canopus, Charles Martel and operational state");
            scene.target=scene.scenario.ships[24].Position+Quaternion.Euler(0,scene.scenario.ships[24].heading,0)*new Vector3(BouvetReplacement.WingGunX,BouvetReplacement.OtherHeavyHeight,BouvetReplacement.WingGunZ);scene.distance=32;scene.pitch=18;scene.SetCamera();yield return Capture("bouvet-wing-gunhouse");
            var fx=scene.GetComponent<BatteryEffects>();int before=fx.ShotsFired;var battery=fx.Battery(24,2);Check(battery.Length>0&&fx.FireLocal(24,2),"Bouvet active battery binds and fires");float deadline=Time.realtimeSinceStartup+10;while(fx.ShotsFired<before+battery.Length&&Time.realtimeSinceStartup<deadline)yield return null;Check(fx.ShotsFired==before+battery.Length,"Bouvet salvo uses all bound battery muzzles");fx.Clear();
            if(!pref)scene.SelectBouvetModel(false,false);
        }
        IEnumerator ReviewReUmberto(MaritimeScene scene) {
            bool pref=PantelleriaModels.ReUmbertoEnabled;string state=JsonUtility.ToJson(scene.scenario);var sister=scene.vessels[14];var bouvet=scene.vessels[24];
            scene.SelectReUmbertoModel(true,false);Check(scene.vessels[13].GetComponent<ReUmbertoReplacement>()!=null,"Re Umberto replacement loads");
            int rigging=NavalColours.RiggingMode;bool overlay=scene.showOverlay;NavalColours.SelectRiggingMode(0,false);scene.showOverlay=false;
            scene.Focus(13);scene.target=scene.scenario.ships[13].Position+Vector3.up*12;scene.distance=160;
            foreach(string angle in new[]{"broadside","quarter","bow","stern","plan"}) {
                scene.yaw=scene.scenario.ships[13].heading+(angle=="broadside"?-90:angle=="quarter"?-130:angle=="bow"?180:0);scene.pitch=angle=="plan"?78:angle=="quarter"?24:8;scene.SetCamera();scene.UpdateWorld();yield return new WaitForSeconds(.2f);yield return Capture("re-umberto-"+angle);
            }
            scene.yaw=scene.scenario.ships[13].heading-120;scene.pitch=22;scene.SetCamera();yield return Capture("re-umberto-replacement-comparison");scene.SelectReUmbertoModel(false,false);yield return Capture("re-umberto-generated-comparison");Check(scene.vessels[13].GetComponent<ReUmbertoReplacement>()==null,"Re Umberto fallback restores");
            scene.SelectReUmbertoModel(true,false);Check(scene.vessels[14]==sister&&scene.vessels[24]==bouvet&&JsonUtility.ToJson(scene.scenario)==state,"Re Umberto swap preserves sister, Bouvet, clock and orders");
            var fx=scene.GetComponent<BatteryEffects>();int before=fx.ShotsFired;var battery=fx.Battery(13,2);Check(battery.Length>0&&fx.FireLocal(13,2),"replacement battery binds and fires");float deadline=Time.realtimeSinceStartup+10;while(fx.ShotsFired<before+battery.Length&&Time.realtimeSinceStartup<deadline)yield return null;Check(fx.ShotsFired==before+battery.Length,"all Re Umberto battery muzzles fire");fx.Clear();
            NavalColours.SelectRiggingMode(rigging,false);scene.showOverlay=overlay;if(!pref)scene.SelectReUmbertoModel(false,false);scene.UpdateWorld();
        }
        IEnumerator ReviewStLouis(MaritimeScene scene) {
            bool pref=PantelleriaModels.StLouisEnabled;string state=JsonUtility.ToJson(scene.scenario);var sister=scene.vessels[22];var bouvet=scene.vessels[24];
            scene.SelectStLouisModel(true,false);Check(scene.vessels[21].GetComponent<StLouisReplacement>()!=null,"St. Louis replacement loads");
            int rigging=NavalColours.RiggingMode;bool overlay=scene.showOverlay;NavalColours.SelectRiggingMode(0,false);scene.showOverlay=false;
            scene.Focus(21);scene.target=scene.scenario.ships[21].Position+Vector3.up*12;scene.distance=160;
            foreach(string angle in new[]{"broadside","quarter","bow","stern","plan"}) {
                scene.yaw=scene.scenario.ships[21].heading+(angle=="broadside"?-90:angle=="quarter"?-130:angle=="bow"?180:0);scene.pitch=angle=="plan"?78:angle=="quarter"?24:8;scene.SetCamera();scene.UpdateWorld();yield return new WaitForSeconds(.2f);yield return Capture("st-louis-"+angle);
            }
            scene.yaw=scene.scenario.ships[21].heading-120;scene.pitch=22;scene.SetCamera();yield return Capture("st-louis-replacement-comparison");scene.SelectStLouisModel(false,false);yield return Capture("st-louis-generated-comparison");Check(scene.vessels[21].GetComponent<StLouisReplacement>()==null,"St. Louis fallback restores");
            scene.SelectStLouisModel(true,false);Check(scene.vessels[22]==sister&&scene.vessels[24]==bouvet&&JsonUtility.ToJson(scene.scenario)==state,"St. Louis swap preserves sister, Bouvet, clock and orders");
            var fx=scene.GetComponent<BatteryEffects>();int before=fx.ShotsFired;var battery=fx.Battery(21,2);Check(battery.Length>0&&fx.FireLocal(21,2),"replacement battery binds and fires");float deadline=Time.realtimeSinceStartup+10;while(fx.ShotsFired<before+battery.Length&&Time.realtimeSinceStartup<deadline)yield return null;Check(fx.ShotsFired==before+battery.Length,"all St. Louis battery muzzles fire");fx.Clear();
            NavalColours.SelectRiggingMode(rigging,false);scene.showOverlay=overlay;if(!pref)scene.SelectStLouisModel(false,false);scene.UpdateWorld();
        }
        IEnumerator ReviewCombatRecords(MaritimeScene scene) {
            var initial=JsonUtility.ToJson(scene.scenario);var panel=GetComponent<UmpirePanel>();var s=scene.scenario;
            Check(s.pantelleria.combat.ships.Length==42,"combat records for every vessel");
            foreach(int ship in new[]{0,13,14,19,20,24,36,39,41}) {
                scene.selected=ship;panel.ShowPantelleriaTab(7);yield return Capture("combat-record-"+ship);
            }
            scene.selected=0;scene.dawn.target=21;s.pantelleria.combat.phase=2;
            panel.ShowPantelleriaTab(8);yield return Capture("combat-rules-check");
            string before=JsonUtility.ToJson(s);var result=ShotCheck.Evaluate(s,0,21,0,new ShotCheckInput{barrels=2});Check(before==JsonUtility.ToJson(s),"runtime rule check leaves state unchanged");
            var own=s.pantelleria.combat.ships[0];own.groups[0].disabled[0]=true;own.groups[0].roundsRemaining=14;
            own.casualties=new[]{new CombatCasualty{id="runtime-fire",kind="Fire",component="boat deck",notes="Test record",inflictedUtc=s.utc,nextDueUtc=s.Date.AddMinutes(9).ToString("yyyy-MM-ddTHH:mm:ssZ"),severityPercent=4}};
            PantelleriaCombat.RecordDamageTaken(s,0,101);Check(PantelleriaCombat.ReferenceSpeed(s,0)==14,"runtime DP track reference");
            PantelleriaCombat.RecordDamageTaken(s,0,101.1234f);panel.ShowPantelleriaTab(7);before=JsonUtility.ToJson(s);yield return Capture("combat-fractional-damage-view");Check(before==JsonUtility.ToJson(s),"viewing a rounded DP field does not change adjudicated damage");
            var restored=Scenario.Parse(JsonUtility.ToJson(s));Check(restored.pantelleria.combat.ships[0].groups[0].disabled[0]&&restored.pantelleria.combat.ships[0].groups[0].roundsRemaining==14&&restored.pantelleria.combat.ships[0].casualties[0].severityPercent==4,"runtime casualties and ammunition persist");
            File.WriteAllText(Path.Combine(output,"combat-state-roundtrip.json"),JsonUtility.ToJson(restored,true));
            File.WriteAllText(Path.Combine(output,"combat-check-report.txt"),result.report);
            scene.scenario=Scenario.Parse(initial);scene.UpdateWorld();panel.ShowPantelleriaTab(0);scene.selected=0;
        }
        IEnumerator ReviewAutoDamage(MaritimeScene scene) {
            string initial=JsonUtility.ToJson(scene.scenario);var panel=GetComponent<UmpirePanel>();var chart=GetComponent<RuleChart>();
            scene.selected=0;panel.ShowPantelleriaTab(9);yield return Capture("auto-damage-disabled");
            Check(!scene.scenario.pantelleria.combat.automation.enabled,"opening damage desk leaves optional assistance disabled");
            var s=scene.scenario;s.pantelleria.combat.automation.enabled=true;s.pantelleria.combat.phase=2;
            PantelleriaDamage.Queue(s,new DamageHit{attacker=0,target=21,kind=1,manualDamage=10,judgeConfirmed=true,label="Runtime confirmed hit"});
            string before=JsonUtility.ToJson(s);var preview=PantelleriaDamage.Preview(s,17);panel.ShowDamagePreview(preview);yield return Capture("auto-damage-preview");
            Check(before==JsonUtility.ToJson(s),"viewing preview and judge desk does not alter scenario state");
            chart.Remember();scene.scenario=PantelleriaDamage.Apply(s,preview);scene.UpdateWorld();yield return Capture("auto-damage-applied");
            Check(PantelleriaCombat.DamageTaken(scene.scenario,21)>=9.99f&&scene.scenario.pantelleria.combat.automation.history.Length==1,"standalone applies damage and dice audit");
            var restored=Scenario.Parse(JsonUtility.ToJson(scene.scenario));Check(restored.pantelleria.combat.automation.history[0].seed==17,"standalone automatic-resolution save/load");
            File.WriteAllText(Path.Combine(output,"automatic-damage-preview.txt"),preview.report+"\n"+JsonUtility.ToJson(new DamageHistory{dice=preview.dice},true));
            File.WriteAllText(Path.Combine(output,"automatic-damage-state.json"),JsonUtility.ToJson(restored,true));
            chart.Undo();Check(before==JsonUtility.ToJson(scene.scenario),"Undo restores the complete pre-resolution phase and queued hits");
            scene.scenario=Scenario.Parse(initial);scene.UpdateWorld();panel.ShowPantelleriaTab(0);
        }
        IEnumerator ReviewClickPlacement(MaritimeScene scene)
        {
            var naval=scene.dawn;var chart=GetComponent<RuleChart>();
            string original=JsonUtility.ToJson(scene.scenario);
            // Exercise every hull, including generated ships and prefab replacements.
            for(int i=0;i<42;i++)
            {
                scene.Focus(i);scene.distance=1800;scene.pitch=70;scene.SetCamera();
                naval.SetClickPlacement(true);
                var point=scene.view.WorldToScreenPoint(scene.scenario.ships[i].Position+Vector3.up*4);
                Check(naval.PlacementClick(point)&&scene.selected==i&&naval.PlacementShip==i,"click-select ship "+i);
            }
            scene.Focus(10);scene.distance=1800;scene.pitch=70;scene.SetCamera();
            naval.SetClickPlacement(true);
            var ship=scene.scenario.ships[10];Vector3 before=ship.Position,destination=before+new Vector3(320,0,220);
            Vector2 water=scene.view.WorldToScreenPoint(destination);
            Check(!naval.PlacementClick(water)&&ship.Position==before,"water click without a selected ship does not move anything");
            Check(naval.PlacementClick(scene.view.WorldToScreenPoint(before+Vector3.up*4))&&ship.Position==before,"first click arms without moving");
            Check(!naval.PlacementClick(new Vector2(50,Screen.height/2))&&naval.PlacementShip==10,"sidebar click cannot place a ship");
            bool placed=naval.PlacementClick(water);
            float pixelError=Vector2.Distance(scene.view.WorldToScreenPoint(ship.Position),water);
            File.WriteAllText(Path.Combine(output,"placement-accuracy.txt"),"World error (m): "+Vector3.Distance(ship.Position,destination)+"; screen error (pixels): "+pixelError);
            // At the fleet's 30-km coordinates, camera matrix inversion uses float
            // precision. Require subpixel agreement with the requested click.
            Check(placed&&pixelError<.5f&&naval.PlacementShip<0,"second click places Hood at the clicked pixel and clears pending move (error "+pixelError+" px)");
            var moved=Scenario.Parse(original);moved.ships[10].east=ship.east;moved.ships[10].north=ship.north;
            Check(JsonUtility.ToJson(moved)==JsonUtility.ToJson(scene.scenario),"placement changes only position, retaining clock, speed, heading, movement and combat data");
            yield return Capture("click-placement-after-move");
            chart.Undo();Check(JsonUtility.ToJson(scene.scenario)==original,"Undo restores the exact pre-placement fleet state");
            naval.SetClickPlacement(true);scene.Focus(10);scene.distance=1800;scene.pitch=70;scene.SetCamera();
            scene.showOverlay=false;
            Check(naval.PlacementClick(scene.view.WorldToScreenPoint(scene.scenario.ships[10].Position+Vector3.up*4)),"selection works with H-hidden UI");
            naval.SetClickPlacement(false);Check(naval.PlacementShip<0&&!naval.PlacementClick(water),"turning placement off cancels pending move");scene.showOverlay=true;
            naval.SetClickPlacement(true);scene.scenario.pantelleria.sunk[10]=true;
            Check(naval.PlacementPick(scene.view.WorldToScreenPoint(scene.scenario.ships[10].Position+Vector3.up*4))!=10,"sunk ships cannot be picked for placement");
            scene.scenario.pantelleria.sunk[10]=false;naval.SetClickPlacement(false);scene.Overview();
        }
        IEnumerator ReviewOverlayModes(MaritimeScene scene)
        {
            scene.Focus(10);scene.distance=2200;scene.pitch=65;scene.SetCamera();
            string before=JsonUtility.ToJson(scene.scenario);Vector3 target=scene.target;float distance=scene.distance;
            Check(scene.OverlayMode==0&&scene.showOverlay&&scene.WorldLabelsVisible,"default display includes panels and labels");
            scene.CycleOverlayMode();
            Check(scene.OverlayMode==1&&!scene.showOverlay&&scene.WorldLabelsVisible,"first H hides panels and retains ship labels");
            yield return Capture("h-1-panels-hidden-labels-visible");
            scene.CycleOverlayMode();
            Check(scene.OverlayMode==2&&!scene.showOverlay&&!scene.WorldLabelsVisible,"second H hides all text overlays");
            yield return Capture("h-2-clean-view");
            scene.CycleOverlayMode();
            Check(scene.OverlayMode==0&&scene.showOverlay&&scene.WorldLabelsVisible,"third H restores normal panels and labels");
            yield return Capture("h-3-normal-view");
            Check(before==JsonUtility.ToJson(scene.scenario)&&target==scene.target&&distance==scene.distance,"display cycle preserves the fleet, clock and camera");
            for(int i=0;i<6;i++)scene.CycleOverlayMode();
            Check(scene.OverlayMode==0&&scene.showOverlay,"repeated H cycles return to normal");
        }
        IEnumerator ReviewResume(MaritimeScene scene)
        {
            string original=JsonUtility.ToJson(scene.scenario);
            var store=new PantelleriaSaveStore(Path.Combine(output,"ResumeTestSaves"));
            string quick=Path.Combine(output,"resume-test-quick.json");
            var saved=Scenario.Parse(original);saved.turn=7;saved.ships[10].east+=357;saved.pantelleria.divisionOrders[4]="Saved deployment";
            store.Save(saved,"Runtime checkpoint");string path=store.PathFor("Runtime checkpoint"),bytes=File.ReadAllText(path);var time=File.GetLastWriteTimeUtc(path);
            Check(scene.ResumeLatestPantelleria(store,quick)&&JsonUtility.ToJson(scene.scenario)==JsonUtility.ToJson(saved),"resume restores the full newest named game");
            Check(scene.vessels.Length==42&&Vector2.Distance(new Vector2(scene.vessels[10].position.x,scene.vessels[10].position.z),new Vector2(saved.ships[10].east,saved.ships[10].north))<.01f,"resumed ship model follows saved deployment");
            Check(bytes==File.ReadAllText(path)&&time==File.GetLastWriteTimeUtc(path),"startup resume is read-only");
            yield return Capture("resumed-named-checkpoint");
            saved.turn=8;File.WriteAllText(quick,JsonUtility.ToJson(saved));File.SetLastWriteTimeUtc(quick,DateTime.UtcNow.AddMinutes(1));
            Check(scene.ResumeLatestPantelleria(store,quick)&&scene.scenario.turn==8,"startup can resume a newer original quick save");
            string before=JsonUtility.ToJson(scene.scenario);
            Check(!scene.ResumeLatestPantelleria(new PantelleriaSaveStore(Path.Combine(output,"NoSaves")),Path.Combine(output,"missing-quick.json"))&&before==JsonUtility.ToJson(scene.scenario),"no save leaves current setup intact");
            File.WriteAllText(path,"{");File.SetLastWriteTimeUtc(path,DateTime.UtcNow.AddMinutes(2));
            Check(!scene.ResumeLatestPantelleria(store,quick)&&before==JsonUtility.ToJson(scene.scenario)&&File.ReadAllText(path)=="{","invalid newest save leaves files and current table intact");
            scene.scenario=Scenario.Parse(original);scene.Overview();
        }
        IEnumerator ReviewCompass(MaritimeScene scene)
        {
            scene.Focus(0);scene.distance=4000;scene.pitch=65;scene.SetCamera();
            string state=JsonUtility.ToJson(scene.scenario);Vector3 target=scene.target;float distance=scene.distance,pitch=scene.pitch;int selected=scene.selected;
            float[] expected={0,-90,180,90};
            for(int i=0;i<4;i++)
            {
                scene.yaw=i*90;scene.SetCamera();
                Check(Mathf.Abs(Mathf.DeltaAngle(scene.NorthScreenAngle,expected[i]))<.1f,"red compass needle follows cardinal view "+i);
            }
            scene.dawn.SetClickPlacement(true);
            Check(scene.dawn.PlacementClick(scene.view.WorldToScreenPoint(scene.scenario.ships[0].Position+Vector3.up*4)),"ship can be armed before compass use");
            Check(!scene.dawn.PlacementMapPoint(new Vector2(620,Screen.height-68)),"compass header is excluded from water placement");
            scene.OrientNorth();Check(scene.dawn.PlacementShip==0,"compass does not place or cancel an armed ship");scene.dawn.SetClickPlacement(false);
            scene.yaw=137;scene.SetCamera();yield return Capture("compass-rotated-view");
            scene.OrientNorth();
            Check(scene.yaw==0&&Mathf.Abs(scene.NorthScreenAngle)<.01f,"compass click orients true north up");
            Check(scene.target==target&&scene.distance==distance&&scene.pitch==pitch&&scene.selected==selected,"north up retains location, zoom, tilt and selection");
            var centre=scene.view.WorldToScreenPoint(target);var north=scene.view.WorldToScreenPoint(target+Vector3.forward*100);
            Check(north.y>centre.y&&Mathf.Abs(north.x-centre.x)<.1f,"map north projects vertically towards the top of the screen");
            Check(state==JsonUtility.ToJson(scene.scenario),"compass leaves all ship positions, headings, orders and clock unchanged");
            scene.OrientNorth();Check(scene.yaw==0&&scene.target==target&&scene.distance==distance,"repeated north-up clicks are stable");
            yield return Capture("compass-north-up-view");
        }
        IEnumerator ReviewFleetTurns(MaritimeScene scene)
        {
            string original=JsonUtility.ToJson(scene.scenario);var naval=scene.dawn;var chart=GetComponent<RuleChart>();var panel=GetComponent<UmpirePanel>();
            Check(naval.SetFleetOrder(0,90,15,false)&&scene.scenario.ships[0].heading!=90,"fleet order entry stages without applying heading");
            for(int i=0;i<42;i++)Check(naval.SetFleetOrder(i,90,15,false),"stage fleet order "+i);
            var before=scene.scenario;string beforeJson=JsonUtility.ToJson(before);Vector3 camera=scene.target;float zoom=scene.distance;
            Check(naval.AdvanceFleet(180),"one-button tactical fleet turn");
            Check(scene.scenario.turn==before.turn+1&&scene.scenario.Date==before.Date.AddMinutes(3),"tactical button advances clock exactly once");
            for(int i=0;i<42;i++)Check(Mathf.Abs(scene.scenario.ships[i].east-before.ships[i].east-1389)<.02f&&Mathf.Abs(scene.scenario.ships[i].north-before.ships[i].north)<.02f,"all nationalities moved "+i);
            Check(scene.target==camera&&scene.distance==zoom,"fleet move retains camera framing");
            chart.Undo();Check(JsonUtility.ToJson(scene.scenario)==beforeJson,"single Undo restores whole fleet and clock, retaining staged orders");
            before=scene.scenario;Check(naval.AdvanceFleet(1800)&&scene.scenario.Date==before.Date.AddMinutes(30),"one-button intermediate fleet turn");
            Check(Mathf.Abs(scene.scenario.ships[0].east-before.ships[0].east-13890)<.02f,"intermediate movement covers 7.5 nm at 15 knots");
            chart.Undo();Check(JsonUtility.ToJson(scene.scenario)==beforeJson,"intermediate turn Undo restores the entire state");
            // A host manages all fleets even when no individual ships are assigned.
            Check(scene.network.Host(0,-1,"FLEETTEST",true),"host loopback test starts");
            Check(naval.PlotDivision(0,0,12)&&naval.SetFleetOrder(41,180,8,false)&&naval.AdvanceFleet(180),"host can stage and move unassigned opposing ships");
            int port=scene.network.Port;var host=scene.network;var guestObject=new GameObject("Fleet-turn permission test");var guest=guestObject.AddComponent<MultiplayerSession>();guest.scene=scene;
            guest.Join("127.0.0.1",port,"FLEETTEST");scene.network=guest;string guarded=JsonUtility.ToJson(scene.scenario);
            Check(!naval.AdvanceFleet(180)&&guarded==JsonUtility.ToJson(scene.scenario),"guest cannot advance the fleet");
            guest.Stop();scene.network=host;Destroy(guestObject);host.Stop();
            scene.scenario=Scenario.Parse(original);scene.Overview();panel.ShowPantelleriaTab(0);yield return Capture("fleet-turn-controls");
            naval.AdvanceFleet(1800);yield return Capture("fleet-after-30-minute-move");chart.Undo();
            scene.scenario=Scenario.Parse(original);scene.Overview();
        }
        IEnumerator ReviewObservability(MaritimeScene scene)
        {
            string original=JsonUtility.ToJson(scene.scenario);var observation=scene.observability;
            observation.OpenMenu(0,new Vector2(800,600));Check(observation.MenuOpen&&observation.PointerOverUI(new Vector2(850,550)),"right-click observer context opens and blocks camera input");
            Check(!scene.dawn.PlacementMapPoint(new Vector2(850,550)),"context menu cannot accidentally place a ship");yield return Capture("observability-context-menu");
            observation.Show(0);observation.FitRings();yield return null;Check(observation.DrawnRingCount==5,"all five observability guides draw for initial scenario");
            Check(JsonUtility.ToJson(scene.scenario)==original,"observability and fit do not adjudicate or mutate game data");yield return Capture("observability-rings-60-percent");
            scene.CycleOverlayMode();yield return null;Check(observation.DrawnRingCount==5,"H panel-hidden mode retains observability guides");yield return Capture("observability-panels-hidden");
            scene.CycleOverlayMode();yield return null;Check(observation.DrawnRingCount==0,"clean H view hides observability graphics and text");yield return Capture("observability-clean-view");
            scene.CycleOverlayMode();yield return null;Check(observation.DrawnRingCount==5,"normal H view restores rings");
            observation.Hide();Check(observation.DrawnRingCount==0,"hide observability removes rings");
            Check(JsonUtility.ToJson(scene.scenario)==original,"ring display leaves fleet, clock, detection records and ammunition unchanged");scene.Overview();
        }
        IEnumerator Start()
        {
            var args=Environment.GetCommandLineArgs();int index=Array.IndexOf(args,"-verify-pantelleria");output=args[index+1];Directory.CreateDirectory(output);yield return new WaitForSeconds(1);
            var scene=GetComponent<MaritimeScene>();scene.StartPantelleria();var naval=scene.dawn;var chart=GetComponent<RuleChart>();var fx=GetComponent<BatteryEffects>();fx.silentVerification=true;fx.ripple=.002f;
            yield return ReviewObservability(scene);
            yield return ReviewFleetTurns(scene);
            yield return ReviewResume(scene);
            var savePanel=GetComponent<UmpirePanel>();savePanel.ShowPantelleriaTab(4);yield return Capture("named-saves-panel");savePanel.ShowPantelleriaTab(0);
            yield return ReviewCompass(scene);
            yield return ReviewOverlayModes(scene);
            yield return ReviewClickPlacement(scene);
            yield return ReviewAutoDamage(scene);yield return ReviewCombatRecords(scene);
            Check(scene.vessels.Length==42&&scene.network.PlayerCapacity==32,"42 models and 32-player lobby capacity");
            Check(scene.vessels.All(v=>v.GetComponent<NavalColours>()!=null)&&scene.vessels.Sum(v=>v.GetComponent<NavalColours>().GetComponentsInChildren<Renderer>(true).Count(r=>r.sharedMaterial.shader.name=="Ironclads/Naval Cloth"&&!v.GetComponent<NavalColours>().IsRigging(r.transform)))==84,"84 national ensigns and commissioning pennants");
            int savedRigging=NavalColours.RiggingMode;
            if(PantelleriaModels.CanopusAvailable)yield return ReviewCanopus(scene);
            if(PantelleriaModels.BouvetAvailable)yield return ReviewBouvet(scene);
            if(PantelleriaModels.ReUmbertoAvailable)yield return ReviewReUmberto(scene);
            if(PantelleriaModels.StLouisAvailable)yield return ReviewStLouis(scene);
            yield return ReviewWeather(scene);
            yield return ReviewSeas(scene);
            Check(scene.vessels.All(v=>v.GetComponent<PantelleriaReplacement>()!=null?v.transform.Find("Fixed fittings")!=null&&v.transform.Find("Fixed fittings").GetComponentsInChildren<MeshFilter>().Length>0:v.transform.Find(Shipwright.PantelleriaCloseDetailsName)!=null),"close-up fittings geometry on all 42 ships including the replacement");
            scene.Focus(0);scene.target=scene.scenario.ships[0].Position+Quaternion.Euler(0,scene.scenario.ships[0].heading,0)*new Vector3(0,8,PantelleriaScenario.Ships[0].model.length*.19f);scene.distance=28;scene.pitch=32;scene.SetCamera();yield return Capture("bridge-fittings");
            scene.target=scene.scenario.ships[0].Position+Quaternion.Euler(0,scene.scenario.ships[0].heading,0)*new Vector3(0,5,PantelleriaScenario.Ships[0].model.length*.39f);scene.distance=22;scene.pitch=42;scene.SetCamera();yield return Capture("foredeck-fittings");
            scene.target=scene.scenario.ships[0].Position+Quaternion.Euler(0,scene.scenario.ships[0].heading,0)*new Vector3(1.5f,5.1f,PantelleriaScenario.Ships[0].model.length*.425f);scene.distance=6;scene.pitch=48;scene.SetCamera();yield return Capture("anchor-chain-detail");
            scene.target=scene.scenario.ships[0].Position+Quaternion.Euler(0,scene.scenario.ships[0].heading,0)*new Vector3(PantelleriaScenario.Ships[0].model.beam*.28f,8.1f,8);scene.distance=12;scene.pitch=65;scene.SetCamera();yield return Capture("boat-floorboards");
            foreach(int mode in new[]{2,1,0}) {
                NavalColours.SelectRiggingMode(mode,false);scene.Focus(0);scene.pitch=22;scene.UpdateWorld();scene.SetCamera();
                int expectedFlags=84+42*(mode==2?NavalColours.DressFlagCount:mode==1?NavalColours.SignalFlagCount:0);
                Check(scene.vessels.Sum(v=>v.GetComponentsInChildren<Renderer>().Count(r=>r.sharedMaterial.shader.name=="Ironclads/Naval Cloth"))==expectedFlags,"visible rigging flags in mode "+mode);
                yield return new WaitForSeconds(.3f);yield return Capture("rigging-mode-"+mode);
                if(mode==2){scene.yaw+=120;scene.SetCamera();yield return Capture("rigging-full-dress-reverse");}
            }
            NavalColours.SelectRiggingMode(savedRigging,false);
            scene.Focus(0);scene.SetCamera();scene.UpdateWorld();var wash=scene.pantelleriaWash;int movingWash=wash.ActiveCount;Check(movingWash>0,"nearby moving fleet has surface wash");
            var speeds=scene.scenario.ships.Select(ship=>ship.speed).ToArray();foreach(var ship in scene.scenario.ships)ship.speed=0;scene.UpdateWorld();Check(wash.ActiveCount==0,"stopped fleet hides all wash");for(int ship=0;ship<speeds.Length;ship++)scene.scenario.ships[ship].speed=speeds[ship];
            scene.scenario.pantelleria.sunk[0]=true;scene.UpdateWorld();Check(wash.ActiveCount==movingWash-1,"sunk ship hides its wash");scene.scenario.pantelleria.sunk[0]=false;scene.UpdateWorld();
            scene.pitch=38;scene.SetCamera();yield return new WaitForSeconds(.3f);yield return Capture("bow-stern-wash");
            bool wasAstern=scene.scenario.ships[0].astern;scene.scenario.ships[0].astern=true;scene.UpdateWorld();yield return Capture("astern-wash");scene.scenario.ships[0].astern=wasAstern;scene.UpdateWorld();
            var flagClock=scene.scenario.Date;
            foreach(int ship in new[]{0,13,21,34}) {
                scene.Focus(ship);scene.UpdateWorld();var colours=scene.vessels[ship].GetComponent<NavalColours>();
                scene.target=colours.Ensign.position+colours.Ensign.right*2;scene.distance=9;scene.pitch=12;scene.yaw=Mathf.Atan2(colours.Ensign.forward.x,colours.Ensign.forward.z)*Mathf.Rad2Deg;scene.SetCamera();
                yield return Capture("ensign-"+colours.Nation+"-a");yield return new WaitForSeconds(.28f);yield return Capture("ensign-"+colours.Nation+"-b");
                if(ship==0){scene.yaw+=180;scene.SetCamera();yield return Capture("ensign-reverse");}
                scene.target=colours.Pennant.position+colours.Pennant.right*3.5f;scene.distance=11;scene.SetCamera();yield return Capture("pennant-"+colours.Nation);
            }
            Check(scene.scenario.Date==flagClock,"cloth animates while operational game clock stays paused");
            Check(naval.ExhaustParticlesEmitted>0,"lit fleet produces real exhaust particles");
            var lit=scene.scenario.ships.Select(ship=>ship.boilersLit).ToArray();foreach(var ship in scene.scenario.ships)ship.boilersLit=false;
            long stoppedEmission=naval.ExhaustParticlesEmitted;yield return new WaitForSeconds(.4f);Check(naval.ExhaustParticlesEmitted==stoppedEmission,"extinguished fleet emits no new exhaust");
            for(int ship=0;ship<lit.Length;ship++)scene.scenario.ships[ship].boilersLit=lit[ship];
            var original=scene.scenario.ships.Select(v=>v.Position).ToArray();
            for(int i=0;i<42;i++){Check(naval.Move(i,30),"move slot "+i);Check(Mathf.Abs(Vector3.Distance(scene.scenario.ships[i].Position,original[i])-UlsanScenario.Distance(15,30))<.02f,"metric movement "+i);}
            for(int division=0;division<14;division++)Check(naval.MoveDivision(division,30),"division movement "+division);
            var before=scene.scenario.ships.Select(v=>v.Position).ToArray();Check(naval.PlotDivision(13,330,12),"plot final division");Check(scene.scenario.ships[41].heading==0&&scene.scenario.ships[41].dobOrderedHeading==330,"plotted course does not immediately turn ship");Check(naval.ApplyDivision(13)&&scene.scenario.ships[41].heading==330&&scene.scenario.ships[41].speed==12,"apply final division orders");
            Check(!naval.MoveDivision(0,1800)&&scene.scenario.ships.Select(v=>v.Position).SequenceEqual(before),"invalid group action is atomic");
            int turn=scene.scenario.turn;naval.EndTurn();Check(scene.scenario.turn==turn+1&&scene.scenario.ships.All(v=>v.dobMovedSeconds==0)&&scene.scenario.ships.Select(v=>v.Position).SequenceEqual(before),"clock does not move fleet");
            scene.selected=41;float heading=scene.scenario.ships[41].heading;Check(naval.AdvanceTurn(41,45,false)&&scene.scenario.ships[41].heading!=heading,"bridge turn last ship");
            var p=scene.scenario.ships[0].Position;scene.scenario.pantelleria.damagePercent[41]=51;scene.scenario.pantelleria.divisionOrders[13]="Runtime final division order";var copy=Scenario.Parse(JsonUtility.ToJson(scene.scenario));Check(copy.pantelleria.damagePercent[41]==51&&copy.pantelleria.divisionOrders[13].Length>0,"result and order persistence");
            scene.Focus(0);scene.pitch=14;scene.distance=240;scene.SetCamera();yield return new WaitForSeconds(6);yield return Capture("sustained-exhaust");
            int expected=fx.ShotsFired;foreach(int i in new[]{0,13,21,34,41}){expected+=fx.Battery(i,2).Length;Check(fx.FireLocal(i,2),"salvo "+i);}float salvoDeadline=Time.realtimeSinceStartup+15;while(fx.ShotsFired<expected&&Time.realtimeSinceStartup<salvoDeadline)yield return null;Check(fx.ShotsFired==expected,"all sampled national batteries discharge from real muzzles");
            Check(naval.ExhaustCount==PantelleriaScenario.Ships.Sum(v=>v.model.funnels),"all fleet funnels attached");fx.Clear();
            scene.scenario.pantelleria.sunk[41]=true;scene.UpdateWorld();Check(!scene.vessels[41].gameObject.activeSelf&&!naval.Move(41,1)&&fx.Battery(41,2).Length==0,"sunk status disables model, movement and fire");scene.scenario.pantelleria.sunk[41]=false;scene.UpdateWorld();
            scene.Overview();yield return Capture("fleet-overview");
            scene.pitch=12;scene.SetCamera();yield return Capture("fleet-low-angle");
            foreach(int i in new[]{0,10,16,19,24,30,33,34,38}){scene.Focus(i);scene.pitch=25;scene.distance*=.85f;scene.SetCamera();yield return Capture("ship-"+i);}
            scene.Focus(0);scene.target=scene.scenario.ships[0].Position+Quaternion.Euler(0,scene.scenario.ships[0].heading,0)*new Vector3(0,6.8f,PantelleriaScenario.Ships[0].model.length*.34f);scene.distance=24;scene.pitch=28;scene.SetCamera();yield return Capture("gunhouse-detail");
            int openShip=Array.FindIndex(PantelleriaScenario.Ships,ship=>ship.model.open);Check(openShip>=0,"open-barbette camera sample exists");scene.Focus(openShip);scene.target=scene.scenario.ships[openShip].Position+Quaternion.Euler(0,scene.scenario.ships[openShip].heading,0)*new Vector3(0,7.1f,PantelleriaScenario.Ships[openShip].model.length*.34f);scene.distance=16;scene.pitch=12;scene.SetCamera();yield return Capture("open-carriage-side");scene.yaw+=120;scene.SetCamera();yield return Capture("open-carriage-reverse");
            var panel=GetComponent<UmpirePanel>();panel.ShowPantelleriaTab(2);scene.Focus(24);yield return Capture("gunnery");panel.ShowPantelleriaTab(4);yield return Capture("result-ledger");
            File.WriteAllText(Path.Combine(output,"fleet-roundtrip.json"),JsonUtility.ToJson(scene.scenario,true));
            // Real users change one module per frame. Let deferred mesh destruction finish between large fleets.
            scene.StartUlsan();yield return null;yield return Resources.UnloadUnusedAssets();GC.Collect();Check(scene.vessels.Length==7&&naval.Move(6,30),"Ulsan switches back and moves last cruiser");Check(scene.NearOceanSurface.sharedMesh.vertexCount==257*257&&Shader.GetGlobalFloat("_PantelleriaSea")==0,"legacy water mesh and sea path restore outside Pantelleria");
            scene.StartJames();yield return null;yield return Resources.UnloadUnusedAssets();GC.Collect();Check(scene.vessels.Length==6,"Stonewall switches back");
            scene.StartScenario(false);yield return null;yield return Resources.UnloadUnusedAssets();GC.Collect();Check(scene.vessels.Length==2,"Ferrol switches back");
            scene.StartPantelleria();yield return null;Check(scene.vessels.Length==42,"Pantelleria restores after module switching");
            File.WriteAllText(Path.Combine(output,"runtime-verification.txt"),errors.Count==0?"PASS: click selection for all 42 ships; two-click placement, UI guard, hidden UI, sunk selection and exact Undo; placement preserves heading, speed, clock and movement allowance; all 42 ships and 14 divisions move; plot/apply orders; atomic group rejection; clock, bridge pivots, results and save/load; all fleet funnels; national salvos; sunk-state controls; existing scenario switching. No logged runtime errors.":"FAIL:\n"+string.Join("\n",errors));Application.Quit(errors.Count==0?0:1);
        }
    }
}
