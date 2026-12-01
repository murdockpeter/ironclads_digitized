using System;
using System.Globalization;
using System.Linq;
using UnityEngine;

namespace Ironclads {
 public partial class UmpirePanel {
  int combatShip=-1,combatGroup,combatPage,casualtyKind;string casualtyComponent="",casualtyNotes="",combatNotes="",combatImportPath="";
  float casualtySeverity=1,manualDamage;int manualRoll,manualHits;
  ShotCheckInput checkInput=new ShotCheckInput();bool[] acknowledged=new bool[ShotCheck.Checklist.Length];string checkedSignature="";
  static readonly string[] casualtyKinds={"Fire","Flooding","Main battery","Secondary battery","Light battery","Engineering","Rudder","Bridge","Magazine","Rangefinder","Searchlight","Torpedo tubes","Other"};
  static string Num(float value)=>value.ToString("0.##",CultureInfo.InvariantCulture);
  int CombatInt(string label,int current,int min,int max) {
   GUILayout.BeginHorizontal();GUILayout.Label(label,small,GUILayout.Width(165));string text=GUILayout.TextField(current.ToString(CultureInfo.InvariantCulture),field,GUILayout.Width(70));GUILayout.EndHorizontal();
   return int.TryParse(text,NumberStyles.Integer,CultureInfo.InvariantCulture,out int n)&&n>=min&&n<=max?n:current;
  }
  float CombatFloat(string label,float current,float min,float max) {
   string rendered=Num(current);GUILayout.BeginHorizontal();GUILayout.Label(label,small,GUILayout.Width(165));string text=GUILayout.TextField(rendered,field,GUILayout.Width(70));GUILayout.EndHorizontal();
   if(text==rendered)return current; // Formatting a displayed value is not a player edit.
   return float.TryParse(text,NumberStyles.Float,CultureInfo.InvariantCulture,out float n)&&float.IsFinite(n)&&n>=min&&n<=max?n:current;
  }
  void CombatSelection() {
   PantelleriaCombat.Ensure(scene.scenario);
   if(combatShip!=scene.selected){combatShip=scene.selected;combatGroup=0;checkInput=new ShotCheckInput();acknowledged=new bool[ShotCheck.Checklist.Length];checkedSignature="";manualDamage=0;manualHits=manualRoll=0;combatNotes="";}
  }
  void CombatGroupPicker() {
   var def=PantelleriaCombat.Catalog.ships[scene.selected];Heading("ARMAMENT GROUP");
   int chosen=GUILayout.SelectionGrid(combatGroup,def.groups.Select(g=>$"{g.mounts} × {g.barrels} {g.name}").ToArray(),1,button);
   if(chosen!=combatGroup){combatGroup=chosen;checkInput=new ShotCheckInput();acknowledged=new bool[ShotCheck.Checklist.Length];checkedSignature="";manualRoll=manualHits=0;manualDamage=0;}
  }
  void PantCombatRecords() {
   CombatSelection();var s=scene.scenario;var def=PantelleriaCombat.Catalog.ships[scene.selected];var state=s.pantelleria.combat.ships[scene.selected];
   Heading("FULL FLEET COMBAT RECORDS");Text("All 42 vessels have independent records. Game armament follows the dated annex fit; source conflicts remain visible. The 3D models still show simplified batteries.");
   combatPage=GUILayout.SelectionGrid(combatPage,new[]{"Ship data","Weapons / ammo","Casualties","Audit ledger"},2,button);
   if(combatPage==0) {
    Heading(def.name+" / "+def.className);Text(def.source+"\nConfiguration: "+def.configurationDate+"\nType "+def.shipType+"; class count "+def.classCount+"\nSize "+def.sizeClass+"; crew "+def.crew+"\nDisplacement "+def.displacement+"\n"+def.propulsion+"; commissioned "+def.commissioned+"\nKeel year: "+(def.laidDownYear<0?"not sourced":def.laidDownYear.ToString())+"\nHull/deck armor "+def.armor+"\nScenario GS "+def.gunneryStandard+"; annex prints "+def.annexGunneryStandard);
    Text("Damage thresholds: "+string.Join(" / ",def.damageThresholds.Select(Num))+"\nSpeed steps: "+string.Join(" / ",def.speedSteps.Select(Num))+" kn\n"+Num(PantelleriaCombat.Remaining(s,scene.selected))+" / "+Num(def.DamageCapacity)+" DP remaining\nReference speed at recorded damage: "+Num(PantelleriaCombat.ReferenceSpeed(s,scene.selected))+" kn");
    GUI.enabled=ManageTable;float taken=PantelleriaCombat.DamageTaken(s,scene.selected);float next=CombatFloat("Adjudicated DP taken",taken,0,def.DamageCapacity);if(Mathf.Abs(taken-next)>.001f){chart.Remember();PantelleriaCombat.RecordDamageTaken(s,scene.selected,next);}
    state.underFire=GUILayout.Toggle(state.underFire,"Under fire this turn",toggle);state.courseChanged=GUILayout.Toggle(state.courseChanged,"Course changed by more than 10°",toggle);state.illuminated=GUILayout.Toggle(state.illuminated,"Illuminated target",toggle);
    state.flagsReviewed=GUILayout.Toggle(state.flagsReviewed,"This-turn condition flags reviewed",toggle);
    state.torpedoesRemaining=CombatInt("Total torpedoes (-1 unknown)",state.torpedoesRemaining,-1,10000);
    state.notes=GUILayout.TextArea(state.notes,2000,notesField,GUILayout.Height(80));GUI.enabled=true;
    Text("Suggested speed does not move, slow or sink a ship. Record your ruling in movement/results. DP and the existing damage-percent ledger describe the same damage.");
    Heading("COMPONENT ARMOR / SPECIAL CASES");foreach(var a in def.componentArmor)Text(a.component+": "+a.rating);
    Text("Special damage modifier: "+def.specialDamageModifierPct+"%; flooding severity: +"+def.floodingSeverityModifierPct+"%. Applied manually.\nLight inventory: "+def.lightBattery+"\nAggregate light rating: "+Num(def.lightBatteryRating)+" (half per side)\nSearchlights: "+def.searchlights);
    foreach(string note in def.notes)Text(note);Heading("SOURCE / CONFIGURATION REVIEW");foreach(string issue in def.issues)Text("• "+issue);
    Heading("EXPORT / SAVE");if(Button("Export full 42-ship catalogue"))try{scene.status="Exported "+PantelleriaCombat.Export(s,true);}catch(Exception e){Error(e);}if(Button("Export fleet state and audit ledger"))try{scene.status="Exported "+PantelleriaCombat.Export(s);}catch(Exception e){Error(e);}
    Text("Import an edited combat fleet JSON (full table state)");combatImportPath=GUILayout.TextField(combatImportPath,field);GUI.enabled=ManageTable;
    if(Button("Load reviewed fleet JSON"))try{var imported=Scenario.Parse(System.IO.File.ReadAllText(combatImportPath));if(!imported.Pantelleria)throw new ArgumentException("Select a Pantelleria fleet state export.");chart.Remember();scene.scenario=imported;scene.UpdateWorld();combatShip=-1;scene.status="Reviewed fleet state imported; source catalogue retained.";}catch(Exception e){Error(e);}GUI.enabled=true;SaveLoad();
   }else if(combatPage==1) {
    CombatGroupPicker();var g=def.groups[combatGroup];var live=state.groups[combatGroup];
    Text(g.kind.ToUpperInvariant()+" / "+g.mounts+" mounts × "+g.barrels+" barrels\n"+g.arcNotation+"\n"+g.source+"\n"+g.notes);
    Heading("MANUAL WEAPON STATE");GUI.enabled=ManageTable;live.target=CombatInt("Target slot (-1 none)",live.target,-1,41);live.roundsRemaining=CombatInt("All rounds (-1 unknown)",live.roundsRemaining,-1,100000);live.notes=GUILayout.TextArea(live.notes,1000,notesField,GUILayout.Height(65));GUI.enabled=true;
    DrawShells(g,live,true);
    Heading("MOUNT STATUS");GUI.enabled=ManageTable;
    for(int i=0;i<g.mounts;i++) {
     Text($"{g.id}-{i+1:00} / {g.mountArcs[i]}");live.disabled[i]=GUILayout.Toggle(live.disabled[i],"Mount disabled / lost",toggle);live.disabledBarrels[i]=CombatInt("Disabled barrels",live.disabledBarrels[i],0,g.barrels);live.readyTurn[i]=CombatInt("Ready from turn",live.readyTurn[i],0,1000000);
    }
    GUI.enabled=true;Text("Known stocks, reload readiness and casualties are manual records. A visual salvo does not consume them or prove firing eligibility.");
   }else if(combatPage==2) {
    Heading("MANUAL CRITICAL / CASUALTY TRACKER");Text("Effects are recorded for later review. Adding a critical does not automatically disable a mount, reduce speed or apply damage.");
    GUI.enabled=ManageTable;casualtyKind=GUILayout.SelectionGrid(casualtyKind,casualtyKinds,2,button);Text("Affected component / mount ID");casualtyComponent=GUILayout.TextField(casualtyComponent,200,field);casualtySeverity=CombatFloat("Severity %",casualtySeverity,0,100);casualtyNotes=GUILayout.TextArea(casualtyNotes,1000,notesField,GUILayout.Height(65));
    if(Button("Record adjudicated casualty")) {
     if(state.casualties.Length>=128)scene.status="128 casualty records reached for this vessel; export and review before adding more.";
     else {chart.Remember();state.casualties=state.casualties.Concat(new[]{new CombatCasualty{id=Guid.NewGuid().ToString("N"),kind=casualtyKinds[casualtyKind],component=casualtyComponent,notes=casualtyNotes,severityPercent=casualtySeverity,inflictedUtc=s.utc,nextDueUtc=casualtyKind<2?s.Date.AddMinutes(9).ToString("yyyy-MM-ddTHH:mm:ssZ"):""}}).ToArray();}
    }
    foreach(var c in state.casualties) {
     Heading(c.kind+" / "+c.component);Text(c.inflictedUtc+"; "+Num(c.severityPercent)+"%\n"+c.notes);c.active=GUILayout.Toggle(c.active,"Active / unrepaired",toggle);
     c.severityPercent=CombatFloat("Judge-adjusted severity %",c.severityPercent,0,100);
     if(c.automatic)Text("Automatically determined effect. Active controls ongoing fire/flooding. Repair weapon mounts in Weapons / ammo; engineering and steering overrides are in Auto damage.");
     if(!string.IsNullOrEmpty(c.nextDueUtc)) {
      Text("Next manual review: "+c.nextDueUtc+(DateTime.Parse(c.nextDueUtc).ToUniversalTime()<=s.Date?" — DUE":""));
      if(Button("Effect due now (e.g. underwater flood)"))c.nextDueUtc=s.utc;
      if(Button("Reviewed / next 30-minute effect"))c.nextDueUtc=s.Date.AddMinutes(30).ToString("yyyy-MM-ddTHH:mm:ssZ");
     }
    }
    if(Button("Export then archive inactive casualties"))try{string path=PantelleriaCombat.Export(s);chart.Remember();state.casualties=state.casualties.Where(c=>c.active).ToArray();scene.status="Inactive casualty records archived to "+path+". Active effects retained.";}catch(Exception e){Error(e);}
    GUI.enabled=true;Text("Fire/shell-flood reminder initially uses +9 minutes (§6.2.1). Underwater flooding is immediate: mark due now. You adjudicate severity, damage, repairs and subsequent schedule.");SaveLoad();
   }else DrawCombatLedger();
  }
  void DrawShells(CombatGroupDefinition g,CombatGroupState live,bool stocks) {
   var weapon=PantelleriaCombat.Weapon(g);Heading("WEAPON / SHELL ANNEX");
   if(weapon==null){Text(g.kind=="gun"?"Unlinked weapon identity: ratings need source review. No substitution by caliber is made.":"Individual light/torpedo attack tables are not linked to this inventory item.");return;}
   Text(weapon.country+" / "+weapon.name+"\nRate "+weapon.gunType+"\n"+weapon.source);
   foreach(string gap in weapon.incompleteShells??Array.Empty<string>())Text("SOURCE REVIEW: "+gap);
   string[] labels=new[]{"Shell not recorded"}.Concat(weapon.shells.Select((a,i)=>i+": "+a.name+" "+a.variant)).ToArray();
   int chosen=Array.IndexOf(labels,live.selectedShell);GUI.enabled=ManageTable;int pick=GUILayout.SelectionGrid(Mathf.Max(0,chosen),labels,1,button);if(pick>0)live.selectedShell=labels[pick];else live.selectedShell="";GUI.enabled=true;
   for(int i=0;i<weapon.shells.Length;i++) {
    var a=weapon.shells[i];Text(a.name+" "+a.variant+"\nS/M/L/E penetration: "+string.Join(" / ",a.penetration.Select(Num))+"\nS/M/L/E raw damage: "+string.Join(" / ",a.damage.Select(Num)));
    if(stocks&&i<live.ammunition.Length){GUI.enabled=ManageTable;live.ammunition[i].rounds=CombatInt("This shell stock (-1 unknown)",live.ammunition[i].rounds,-1,100000);GUI.enabled=true;}
   }
   Text("Shell variants are separate reference rows. Confirm their availability on the scenario date. Raw damage values are not a resolved attack.");
  }
  void PantRulesCheck() {
   CombatSelection();var s=scene.scenario;var fleet=s.pantelleria.combat;var def=PantelleriaCombat.Catalog.ships[scene.selected];
   Heading("MANUAL PLAY / AUTOMATIC RULE CHECK");Text("This is a partial rules mirror. It calculates supported gunnery checks and flags missing inputs. It does not roll dice, apply damage, consume ammo or resolve criticals.");
   GUI.enabled=ManageTable;fleet.phase=GUILayout.SelectionGrid(fleet.phase,ShotCheck.Phases,2,button);fleet.seaState=CombatInt("Game sea state",fleet.seaState,0,9);GUI.enabled=true;
   CombatGroupPicker();var group=def.groups[combatGroup];var live=fleet.ships[scene.selected].groups[combatGroup];
   GUI.enabled=ManageTable;checkInput.barrels=CombatInt("Confirmed barrels firing",checkInput.barrels,0,512);checkInput.night=GUILayout.Toggle(checkInput.night,"Night conditions",toggle);checkInput.battleSmoke=GUILayout.Toggle(checkInput.battleSmoke,"Battle smoke applies",toggle);checkInput.rangefinder=GUILayout.Toggle(checkInput.rangefinder,"Applicable optical rangefinder confirmed",toggle);checkInput.reaction=GUILayout.Toggle(checkInput.reaction,"Reaction fire",toggle);checkInput.additionalSimilarShips=CombatInt("Additional similar batteries",checkInput.additionalSimilarShips,0,41);checkInput.extraModifier=CombatInt("Other rule modifier",checkInput.extraModifier,-30,30);checkInput.extraReason=GUILayout.TextField(checkInput.extraReason,500,field);
   Text("Gun-rate override (explicit test input)");checkInput.rateOverride=GUILayout.SelectionGrid(checkInput.rateOverride,new[]{"Use source","Regular","Quick","Rapid","Slow","Load 1 turn","Load 2 turns"},2,button);GUI.enabled=true;
   DrawShells(group,live,false);
   var result=ShotCheck.Evaluate(s,scene.selected,scene.dawn.target,combatGroup,checkInput);
   string signature=result.report+live.selectedShell+JsonUtility.ToJson(checkInput)+s.utc+JsonUtility.ToJson(live);
   if(signature!=checkedSignature){acknowledged=new bool[ShotCheck.Checklist.Length];checkedSignature=signature;}
   Heading("CHECK REPORT");Text(result.report);
   Heading("MANUAL RULE REVIEW");GUI.enabled=ManageTable;
   for(int i=0;i<acknowledged.Length;i++)acknowledged[i]=GUILayout.Toggle(acknowledged[i],ShotCheck.Checklist[i],toggle);
   manualRoll=CombatInt("Actual D100 (0 unrecorded)",manualRoll,0,100);manualHits=CombatInt("Adjudicated hit results",manualHits,0,512);manualDamage=CombatFloat("Adjudicated damage (DP)",manualDamage,0,10000);combatNotes=GUILayout.TextArea(combatNotes,2000,notesField,GUILayout.Height(80));
   Text(acknowledged.Count(a=>a)+" / "+acknowledged.Length+" manual review items acknowledged. Incomplete/conflicting checks can be logged for umpire review.");
   if(Button("Record this manual check / result"))try {
    chart.Remember();PantelleriaCombat.Append(s,new CombatAuditEntry{id=Guid.NewGuid().ToString("N"),utc=s.utc,turn=s.turn,phase=ShotCheck.Phases[fleet.phase],attacker=scene.selected,target=scene.dawn.target,groupId=group.id,shell=live.selectedShell,barrels=checkInput.barrels,d100=manualRoll,manualHits=manualHits,manualDamage=manualDamage,notes=combatNotes,checkReport=result.report.Length<=6000?result.report:result.report.Substring(0,5900)+"\nREPORT TRUNCATED — review complete live report.",acknowledged=(bool[])acknowledged.Clone(),input=JsonUtility.FromJson<ShotCheckInput>(JsonUtility.ToJson(checkInput))});scene.status="Manual check recorded; vessel damage and ammunition have not been changed.";
   }catch(Exception e){Error(e);}
   GUI.enabled=true;DrawCombatLedger();
  }
  void DrawCombatLedger() {
   var s=scene.scenario;Heading("COMBAT AUDIT LEDGER");Text(s.pantelleria.combat.ledger.Length+" / 100 detailed checks saved with the table.");
   if(Button("Export fleet / ledger JSON"))try{scene.status="Exported "+PantelleriaCombat.Export(s);}catch(Exception e){Error(e);}
   foreach(var e in s.pantelleria.combat.ledger.Reverse().Take(8)) {
    Text($"Turn {e.turn} / {e.phase}: {PantelleriaScenario.Ships[e.attacker].name} -> {PantelleriaScenario.Ships[e.target].name}\n{e.groupId}; {e.barrels} barrels; D100 {e.d100}; adjudicated {e.manualHits} hit results / {e.manualDamage:0.##} DP\n{e.acknowledged.Count(x=>x)} / {e.acknowledged.Length} review items; {e.notes}");
   }
   GUI.enabled=ManageTable;
   if(Button("Export, then archive this ledger"))try{string path=PantelleriaCombat.Export(s);chart.Remember();s.pantelleria.combat.ledger=Array.Empty<CombatAuditEntry>();scene.status="Ledger exported to "+path+"; table ledger cleared.";}catch(Exception e){Error(e);}
   if(Button("Clear this-turn fire / course flags")){chart.Remember();foreach(var ship in s.pantelleria.combat.ships){ship.underFire=false;ship.courseChanged=false;ship.flagsReviewed=false;}scene.status="This-turn flags cleared by umpire.";}
   GUI.enabled=true;SaveLoad();
  }
 }
}
