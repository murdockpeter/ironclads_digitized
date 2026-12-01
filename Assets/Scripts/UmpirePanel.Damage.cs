using System;
using System.Linq;
using UnityEngine;

namespace Ironclads {
 public partial class UmpirePanel {
  DamageHit damageInput=new DamageHit();DamagePreview damagePreview;int damageShell,damageSeed=271828;
  bool damageOptionalPen,damageControlReviewed,damageSettings;Vector2 damageReportScroll;
  public void ShowDamagePreview(DamagePreview preview){damagePreview=preview;ShowPantelleriaTab(9);}
  void PantDamage() {
   CombatSelection();var s=scene.scenario;var fleet=s.pantelleria.combat;var auto=fleet.automation;int selected=scene.selected;
   Heading("OPTIONAL AUTOMATIC DAMAGE");
   Text("Judge desk: queue confirmed hits, preview a whole phase, then apply its damage and criticals together. To-hit rolls, firing eligibility and ammunition expenditure remain adjudicated manually. Automatic assistance starts OFF.");
   GUI.enabled=ManageTable;bool enabled=GUILayout.Toggle(auto.enabled,"Enable automatic damage assistance",toggle);
   if(enabled!=auto.enabled){chart.Remember();auto.enabled=enabled;damagePreview=null;}
   GUI.enabled=true;
   Heading("SELECTED VESSEL / EFFECTS");var v=auto.vessels[selected];
   Text($"{PantelleriaCombat.Remaining(s,selected):0.###} DP remaining; speed potential {PantelleriaDamage.SpeedCap(s,selected):0.##} kn\n"+(v.destroyed?"DESTROYED; sinks at "+v.sinkUtc:"Operational status: judge-controlled")+$"\nEngineering steps {v.engineeringLoss}; stack steps {v.nonPenEngineeringLoss}; light battery losses {v.lightLoss}/3; signaling losses {v.communicationsLoss}.");
   damageSettings=GUILayout.Toggle(damageSettings,"Show fittings / judge effect overrides",toggle);
   if(damageSettings) {
   Text("Confirm source-dependent fittings before use. Unknown rangefinder fit produces a review item. Laydown era informs severity review.");
   GUI.enabled=ManageTable;
   v.ageBand=GUILayout.SelectionGrid(v.ageBand,new[]{"Keel era unknown","Before 1895","1895–1907"},1,button);
   v.opticalFit=GUILayout.SelectionGrid(v.opticalFit,new[]{"Optical fit unknown","No working rangefinder","Working optical rangefinder"},1,button);
   Heading("JUDGE EFFECT OVERRIDES");
   v.engineeringLoss=CombatInt("Engineering steps",v.engineeringLoss,0,4096);v.nonPenEngineeringLoss=CombatInt("Stack / vent steps",v.nonPenEngineeringLoss,0,2);v.lightLoss=CombatInt("Thirds of light rating lost",v.lightLoss,0,3);v.communicationsLoss=CombatInt("Signal capacity losses",v.communicationsLoss,0,4096);
   if(v.steering!=0&&Button("Judge clears rudder jam")){chart.Remember();v.steering=0;v.steeringStep=0;}
   if(v.destroyed&&Button("Judge restores destroyed status")){chart.Remember();v.destroyed=false;v.sinkUtc="";s.pantelleria.sunk[selected]=false;scene.UpdateWorld();}
   }
   GUI.enabled=ManageTable;
   if(Button("Open casualties / manual overrides")){combatPage=2;ShowPantelleriaTab(7);}
   if(!auto.enabled){GUI.enabled=true;Text("Enable assistance to queue or resolve attacks. Existing damage and applied records remain saved.");return;}
   Heading("PHASE / CONFIRMED ATTACK");
   int phase=GUILayout.SelectionGrid(fleet.phase,ShotCheck.Phases,2,button);if(phase!=fleet.phase){chart.Remember();fleet.phase=phase;damagePreview=null;}
   GUI.enabled=true;PantTargetPicker();
   GUI.enabled=ManageTable;
   damageInput.kind=GUILayout.SelectionGrid(damageInput.kind,new[]{"Linked gun / shell","Judge surface DP","Judge underwater DP"},1,button);
   if(damageInput.kind==0) {
    CombatGroupPicker();GUI.enabled=ManageTable;
    var group=PantelleriaCombat.Catalog.ships[selected].groups[combatGroup];var weapon=PantelleriaCombat.Weapon(group);
    if(weapon!=null){damageShell=Mathf.Clamp(damageShell,0,weapon.shells.Length-1);damageShell=GUILayout.SelectionGrid(damageShell,weapon.shells.Select(a=>a.name+" "+a.variant).ToArray(),1,button);}
    else Text("No complete linked shell for this group. Use judge-confirmed DP after resolving the source gap manually.");
    damageInput.barrels=CombatInt("Barrels per successful roll",damageInput.barrels,1,10);
    damageInput.successes=CombatInt("Successful attack rolls",damageInput.successes,1,128);
    damageInput.yards=Vector3.Distance(s.ships[selected].Position,s.ships[scene.dawn.target].Position)/.9144f;
    Text($"Measured range {damageInput.yards:0.#} yd; band {ShotCheck.Band(damageInput.yards)+1}. Heavy mounts resolve independently. Successful rolls are NOT individual shells.");
    damageInput.reaction=fleet.phase==4;
   }else {
    damageInput.successes=1;damageInput.manualDamage=CombatFloat("Confirmed DP (before narrow torpedo aspect)",damageInput.manualDamage,0,10000);
    damageInput.manualCaliber=CombatFloat("Gun caliber mm (0 non-shell)",damageInput.manualCaliber,0,1000);
    damageInput.penetrating=GUILayout.Toggle(damageInput.penetrating,"Penetrating / internal damage confirmed",toggle);
    Text("Judge DP already includes armor, grouping, ship modifiers and reaction reduction. Component penetration is accepted as judged; the resolver does not infer it again.");
    if(damageInput.kind==2){damageInput.narrow=GUILayout.Toggle(damageInput.narrow,"Narrow torpedo impact: halve attack DP",toggle);damageInput.stern=GUILayout.Toggle(damageInput.stern,"Stern impact: engineering, then rudder",toggle);Text("Movement Phase only; one underwater attack per target per preview. Automatic flooding is added separately.");}
   }
   Text("Attack / ruling notes");damageInput.notes=GUILayout.TextArea(damageInput.notes,1000,notesField,GUILayout.Height(60));
   damageInput.judgeConfirmed=GUILayout.Toggle(damageInput.judgeConfirmed,"Judge confirms hit, eligibility, shell fit and modifiers",toggle);
   if(Button("Queue confirmed hit"))try {
    var hit=JsonUtility.FromJson<DamageHit>(JsonUtility.ToJson(damageInput));hit.attacker=selected;hit.target=scene.dawn.target;hit.group=combatGroup;hit.shell=damageShell;hit.label=damageInput.kind==0?"Gunfire":"Judge ruling";
    chart.Remember();PantelleriaDamage.Queue(s,hit);damageInput.judgeConfirmed=false;damagePreview=null;scene.status="Confirmed hit queued; no damage applied.";
   }catch(Exception e){Error(e);}
   Heading("PHASE QUEUE / SIMULTANEOUS FIRE");
   foreach(var h in auto.queue){Text($"{PantelleriaScenario.Ships[h.attacker].name} → {PantelleriaScenario.Ships[h.target].name}; {h.successes} successful rolls / {h.label}\n"+(h.phaseKey==PantelleriaDamage.PhaseKey(s)?"Current phase":"STALE: clear and requeue for this clock/phase"));if(Button("Remove queued hit "+h.id.Substring(0,6))){chart.Remember();auto.queue=auto.queue.Where(a=>a!=h).ToArray();damagePreview=null;}}
   if(auto.queue.Length>0&&Button("Clear phase queue")){chart.Remember();auto.queue=Array.Empty<DamageHit>();damagePreview=null;}
   damageSeed=CombatInt("Resolution seed",damageSeed,0,int.MaxValue);if(Button("New random seed")){damageSeed=PantelleriaDamage.NewSeed();damagePreview=null;}
   damageOptionalPen=GUILayout.Toggle(damageOptionalPen,"Use optional D10 penetration rule (§6.1.5)",toggle);
   if(Button("PREVIEW phase damage / criticals"))try{damagePreview=PantelleriaDamage.Preview(s,damageSeed,damageOptionalPen);scene.status="Preview generated. Review before applying.";}catch(Exception e){Error(e);}
   Heading("ONGOING FIRE / FLOODING");
   Text("In Resolution Phase: adjudicate damage control and repairs first in Ship records → Casualties. Edit severity or clear Active. Then preview due DP and its new criticals. Missed intervals are rejected.");
   damageControlReviewed=GUILayout.Toggle(damageControlReviewed,"Judge confirms due damage-control rulings completed",toggle);
   if(Button("PREVIEW due fire / flooding"))try{if(!damageControlReviewed)throw new InvalidOperationException("Confirm damage-control rulings first.");damagePreview=PantelleriaDamage.Preview(s,damageSeed,damageOptionalPen,true);}catch(Exception e){Error(e);}
   GUI.enabled=true;
   if(damagePreview!=null) {
    Heading("RESOLUTION PREVIEW");Text($"Seed {damagePreview.seed}; {damagePreview.dice.Length} recorded dice; {damagePreview.pending} pending judge items. Applying changes all affected vessels together; Undo restores the entire phase.");
    GUI.enabled=ManageTable&&auto.enabled&&PantelleriaDamage.Hash(s)==damagePreview.beforeHash;
    if(Button("APPLY reviewed resolution"))try{var next=PantelleriaDamage.Apply(s,damagePreview);chart.Remember();scene.scenario=next;scene.UpdateWorld();damagePreview=null;damageControlReviewed=false;scene.status="Automatic damage / criticals applied. Review pending casualties; Undo available.";GUI.enabled=true;return;}catch(Exception e){Error(e);}
    GUI.enabled=true;if(PantelleriaDamage.Hash(s)!=damagePreview.beforeHash)Text("Preview is stale because the table changed. Generate a fresh preview.");
    damageReportScroll=GUILayout.BeginScrollView(damageReportScroll,GUILayout.Height(280));GUILayout.TextArea(damagePreview.report+"\nDICE\n"+string.Join("\n",damagePreview.dice.Select(d=>$"D{d.sides} = {d.value}: {d.reason}")),notesField);GUILayout.EndScrollView();
    if(Button("Discard preview"))damagePreview=null;
   }
   Heading("APPLIED HISTORY");foreach(var h in auto.history.Reverse())Text($"{h.utc} / {h.phase}; seed {h.seed}; {h.dice.Length} dice; {h.pending} review items.");
   if(Button("Export fleet / resolutions / dice"))try{scene.status="Exported "+PantelleriaCombat.Export(s);}catch(Exception e){Error(e);}
   GUI.enabled=ManageTable;
   if(Button("Export then archive resolution history"))try{string path=PantelleriaCombat.Export(s);chart.Remember();auto.history=Array.Empty<DamageHistory>();scene.status="Resolution history archived to "+path+". Applied IDs retained.";}catch(Exception e){Error(e);}
   if(Button("Undo last table action")){chart.Undo();damagePreview=null;}
   GUI.enabled=true;
  }
 }
}
