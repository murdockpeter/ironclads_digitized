using System;
using System.IO;
using System.Linq;
using UnityEngine;

namespace Ironclads {
 [Serializable] public sealed class CombatCatalog {
  public int version;public string id,date,rules,rulesSha256,annexSha256;
  public CombatShipDefinition[] ships;public CombatWeaponDefinition[] weapons;
 }
 [Serializable] public sealed class CombatShipDefinition {
  public string id,name,className,configurationDate,source,displacement,sizeClass,commissioned,crew,propulsion,armor,annexGunneryStandard,gunneryStandard,lightBattery,searchlights,damageTrackLabel,speedTrackLabel;
  public int index,nation,division,torpedoStock;public float lightBatteryRating;
  public float[] damageThresholds,speedSteps;public CombatTrack[] allDamageTracks,allSpeedTracks;
  public CombatGroupDefinition[] groups;public string[] notes,issues;
  public CombatArmor[] componentArmor;public int specialDamageModifierPct,floodingSeverityModifierPct;public bool otherBatteriesBlockedByMain;
  public string shipType,classCount;public int laidDownYear=-1;
  public float DamageCapacity=>damageThresholds[damageThresholds.Length-1];
 }
 [Serializable] public sealed class CombatTrack {public string label;public float[] values;}
 [Serializable] public sealed class CombatArmor {public string component,rating,source;}
 [Serializable] public sealed class CombatGroupDefinition {
  public string id,kind,name,country,arcNotation,sourceRow,sourceCode,weaponId,notes,mountArmor,source;
  public int mounts,barrels,ammunitionTotal;public float caliberMm;public bool arcDistributionVerified;public string[] mountArcs;
 }
 [Serializable] public sealed class CombatWeaponDefinition {
  public string id,country,name,gunType,source;public int pdfPage;public CombatShell[] shells;public string[] incompleteShells;
 }
 [Serializable] public sealed class CombatShell {public string name,variant,source;public float[] penetration,damage;}
 [Serializable] public sealed class CombatFleetState {
  public int version=1,phase;public string catalogId;public int seaState=5;
  public int damageVersion;public DamageAutomation automation;
  public CombatShipState[] ships;public CombatAuditEntry[] ledger=new CombatAuditEntry[0];
 }
 [Serializable] public sealed class CombatShipState {
  public string id,notes="";public CombatGroupState[] groups;public CombatCasualty[] casualties=new CombatCasualty[0];
  public int torpedoesRemaining=-1;public bool illuminated,underFire,courseChanged,flagsReviewed;
 }
 [Serializable] public sealed class CombatGroupState {
  public string id,selectedShell="",notes="";public int target=-1,roundsRemaining=-1;
  public bool[] disabled;public int[] disabledBarrels,readyTurn;
  public CombatAmmoState[] ammunition;
 }
 [Serializable] public sealed class CombatAmmoState {public string id,shell,variant;public int rounds=-1;}
 [Serializable] public sealed class CombatCasualty {
  public string id,kind,component,notes,inflictedUtc,nextDueUtc;public bool active=true;public float severityPercent;
  public bool automatic;public string effectCode="",temporaryUntilUtc="";public int groupIndex=-1,mountIndex=-1,readyTurnSet;
 }
 [Serializable] public sealed class CombatAuditEntry {
  public string id,utc,phase,groupId,shell,checkReport,notes;public int turn,attacker,target,barrels,d100,manualHits;public float manualDamage;
  public bool[] acknowledged;public ShotCheckInput input;
 }
 public static class PantelleriaCombat {
  static CombatCatalog catalog;
  public static CombatCatalog Catalog {
   get {if(catalog==null){var resource=Resources.Load<TextAsset>("PantelleriaCombat/OrderOfBattle");if(resource==null)throw new InvalidDataException("Missing fleet combat catalogue.");catalog=JsonUtility.FromJson<CombatCatalog>(resource.text);ValidateCatalog(catalog);}return catalog;}
  }
  public static CombatWeaponDefinition Weapon(CombatGroupDefinition group)=>Catalog.weapons.FirstOrDefault(w=>w.id==group.weaponId);
  public static CombatGroupState NewGroup(CombatGroupDefinition group)=>new CombatGroupState{id=group.id,disabled=new bool[group.mounts],disabledBarrels=new int[group.mounts],readyTurn=new int[group.mounts],ammunition=(Weapon(group)?.shells??Array.Empty<CombatShell>()).Select((shell,i)=>new CombatAmmoState{id="a"+i.ToString("00"),shell=shell.name,variant=shell.variant??""}).ToArray()};
  public static CombatFleetState CreateState() {
   return new CombatFleetState{catalogId=Catalog.id,ships=Catalog.ships.Select(s=>new CombatShipState{id=s.id,torpedoesRemaining=s.torpedoStock,groups=s.groups.Select(NewGroup).ToArray()}).ToArray()};
  }
  public static void Ensure(Scenario s){if(!s.Pantelleria)return;if(s.pantelleria.combatDataVersion==0){s.pantelleria.combat=CreateState();s.pantelleria.combatDataVersion=1;}if(s.pantelleria.combat!=null)PantelleriaDamage.Ensure(s);}
  public static float DamageTaken(Scenario s,int ship)=>Catalog.ships[ship].DamageCapacity*s.pantelleria.damagePercent[ship]/100;
  public static float Remaining(Scenario s,int ship)=>Mathf.Max(0,Catalog.ships[ship].DamageCapacity-DamageTaken(s,ship));
  public static void RecordDamageTaken(Scenario s,int ship,float damage) {
   if(!float.IsFinite(damage)||damage<0||damage>Catalog.ships[ship].DamageCapacity)throw new InvalidDataException("Damage must be within the ship's DP capacity.");
   s.pantelleria.damagePercent[ship]=damage/Catalog.ships[ship].DamageCapacity*100;
  }
  public static float ReferenceSpeed(Scenario s,int ship) {
   var def=Catalog.ships[ship];float damage=DamageTaken(s,ship);int step=0;while(step+1<def.speedSteps.Length&&damage>=def.damageThresholds[step+1])step++;
   return s.pantelleria.sunk[ship]||damage>=def.DamageCapacity?0:def.speedSteps[step];
  }
  public static int AvailableBarrels(CombatGroupDefinition def,CombatGroupState state,int turn)=>Enumerable.Range(0,def.mounts).Where(i=>!state.disabled[i]&&state.readyTurn[i]<=turn).Sum(i=>Mathf.Max(0,def.barrels-state.disabledBarrels[i]));
  public static void Append(Scenario s,CombatAuditEntry entry) {
   if(s.pantelleria.combat.ledger.Length>=100)throw new InvalidDataException("Ledger holds 100 detailed checks. Export it before starting a new ledger.");
   var previous=s.pantelleria.combat.ledger;s.pantelleria.combat.ledger=previous.Concat(new[]{entry}).ToArray();
   if(System.Text.Encoding.UTF8.GetByteCount(JsonUtility.ToJson(s))>190000){s.pantelleria.combat.ledger=previous;throw new InvalidDataException("Snapshot budget reached. Export/archive the ledger before adding more checks.");}
  }
  public static string Export(Scenario s,bool catalogue=false) {
   string dir=Path.Combine(Application.persistentDataPath,"PantelleriaReports");Directory.CreateDirectory(dir);
   string path=Path.Combine(dir,(catalogue?"catalogue-":"combat-")+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss-fff")+".json");
   File.WriteAllText(path,catalogue?JsonUtility.ToJson(Catalog,true):JsonUtility.ToJson(s,true));
   if(!catalogue) {
    var report=new System.Text.StringBuilder();report.AppendLine("PANTELLERIA / COMBAT RECORD / "+s.utc);report.AppendLine(Catalog.rules+" / catalogue "+Catalog.id);report.AppendLine("Judge-controlled state; automatic resolutions, when applied, are listed with their dice below.");
    for(int i=0;i<42;i++) {
     var def=Catalog.ships[i];var live=s.pantelleria.combat.ships[i];report.AppendLine("\n"+def.id+" "+def.name+" / "+def.className+" / "+(s.pantelleria.sunk[i]?"SUNK":"afloat"));report.AppendLine($"{Remaining(s,i):0.##}/{def.DamageCapacity:0.##} DP; {s.ships[i].speed:0.##} kn; reference {ReferenceSpeed(s,i):0.##} kn; armor {def.armor}; GS {def.gunneryStandard}");report.AppendLine(def.source);
     for(int j=0;j<def.groups.Length;j++){var d=def.groups[j];var g=live.groups[j];report.AppendLine($"{d.id}: {d.mounts} x {d.barrels} {d.name}; arcs {d.arcNotation}; {AvailableBarrels(d,g,s.turn)} available inventory barrels/items; rounds {g.roundsRemaining} (-1 unknown); target {g.target}. {g.notes}");}
     foreach(var casualty in live.casualties)report.AppendLine($"CRITICAL {casualty.kind} / {casualty.component}; active {casualty.active}; {casualty.severityPercent}% severity; due {casualty.nextDueUtc}; {casualty.notes}");
     report.AppendLine(live.notes);
    }
    foreach(var entry in s.pantelleria.combat.ledger){report.AppendLine($"\nTURN {entry.turn} {entry.phase}; D100 {entry.d100}; manual hits {entry.manualHits}; manual DP {entry.manualDamage}");report.AppendLine(entry.checkReport);report.AppendLine(entry.notes);}
    foreach(var e in s.pantelleria.combat.automation.history){report.AppendLine("\nAUTOMATIC RESOLUTION "+e.id);report.AppendLine(e.report);foreach(var d in e.dice)report.AppendLine($"D{d.sides} = {d.value}: {d.reason}");}
    File.WriteAllText(Path.ChangeExtension(path,".txt"),report.ToString());
   }
   return path;
  }
  public static void ValidateCatalog(CombatCatalog c) {
   void Require(bool ok,string message){if(!ok)throw new InvalidDataException("Combat catalogue: "+message);}
   Require(c!=null&&c.version==1&&c.ships?.Length==42&&c.weapons!=null&&!string.IsNullOrEmpty(c.id),"version and full fleet required");
   Require(c.weapons.Select(w=>w.id).Distinct().Count()==c.weapons.Length,"duplicate weapon IDs");
   for(int i=0;i<42;i++) {
    var d=c.ships[i];Require(d!=null&&d.index==i&&d.name==PantelleriaScenario.Ships[i].name&&d.id=="PANT-"+i.ToString("00"),"roster identity "+i);
    Require(d.damageThresholds?.Length==6&&d.speedSteps?.Length==5&&d.DamageCapacity>0&&d.damageThresholds.All(float.IsFinite)&&d.speedSteps.All(float.IsFinite),"damage/speed track "+i);
    Require(d.damageThresholds[0]==0&&Enumerable.Range(1,5).All(j=>d.damageThresholds[j]>d.damageThresholds[j-1])&&d.speedSteps.All(x=>x>=0&&x<=35),"monotonic damage and bounded speeds "+i);
    Require(d.groups!=null&&d.groups.Length>0&&d.groups.Length<=32&&d.groups.Select(g=>g.id).Distinct().Count()==d.groups.Length,"equipment groups "+i);
    foreach(var g in d.groups)Require(g.mounts>0&&g.mounts<=64&&g.barrels>0&&g.barrels<=8&&g.mountArcs?.Length==g.mounts&&float.IsFinite(g.caliberMm)&&g.caliberMm>=0&&g.caliberMm<=1000&&(g.kind=="gun"||g.kind=="light"||g.kind=="torpedo")&&(g.weaponId==""||c.weapons.Any(w=>w.id==g.weaponId)),"equipment identity/bounds "+i+" "+g.id);
   }
   foreach(var w in c.weapons)Require(w.shells!=null&&w.shells.Length>0&&w.shells.All(a=>a.penetration?.Length==4&&a.damage?.Length==4&&a.penetration.All(v=>float.IsFinite(v)&&v>=0)&&a.damage.All(v=>float.IsFinite(v)&&v>=0)),"shell range cells "+w.id);
  }
  public static void Validate(Scenario s) {
   Ensure(s);var f=s.pantelleria.combat;
   void Require(bool ok,string message){if(!ok)throw new InvalidDataException("Combat state: "+message);}
   Require(s.pantelleria.combatDataVersion==1&&f!=null&&f.version==1&&f.catalogId==Catalog.id&&f.phase>=0&&f.phase<6&&f.seaState>=0&&f.seaState<=9&&f.ships?.Length==42&&f.ledger!=null&&f.ledger.Length<=100,"version, phase, fleet and ledger bounds");
   for(int i=0;i<42;i++) {
    var state=f.ships[i];var def=Catalog.ships[i];Require(state!=null&&state.id==def.id&&state.groups?.Length==def.groups.Length&&state.casualties!=null&&state.casualties.Length<=128&&Text(state.notes,2000)&&state.torpedoesRemaining>=-1&&state.torpedoesRemaining<=10000,"ship "+i);
    for(int j=0;j<def.groups.Length;j++) {
     var g=state.groups[j];var d=def.groups[j];Require(g!=null&&g.id==d.id&&g.disabled?.Length==d.mounts&&g.disabledBarrels?.Length==d.mounts&&g.readyTurn?.Length==d.mounts&&g.disabledBarrels.All(n=>n>=0&&n<=d.barrels)&&g.readyTurn.All(n=>n>=0&&n<=1000000)&&g.target>=-1&&g.target<42&&g.roundsRemaining>=-1&&g.roundsRemaining<=100000&&Text(g.notes,1000)&&Text(g.selectedShell,200)&&g.ammunition!=null&&g.ammunition.Length<=32&&g.ammunition.All(a=>a!=null&&Text(a.id,40)&&Text(a.shell,100)&&Text(a.variant,150)&&a.rounds>=-1&&a.rounds<=100000),"group "+i+" "+j);
    }
    foreach(var casualty in state.casualties)Require(casualty!=null&&Text(casualty.id,100)&&Text(casualty.kind,100)&&Text(casualty.component,200)&&Text(casualty.notes,1000)&&float.IsFinite(casualty.severityPercent)&&casualty.severityPercent>=0&&casualty.severityPercent<=100&&DateTime.TryParse(casualty.inflictedUtc,out _)&&(string.IsNullOrEmpty(casualty.nextDueUtc)||DateTime.TryParse(casualty.nextDueUtc,out _)),"casualty "+i);
   }
   foreach(var e in f.ledger)Require(e!=null&&Text(e.id,100)&&Text(e.utc,100)&&Text(e.phase,100)&&Text(e.groupId,100)&&Text(e.shell,200)&&Text(e.checkReport,6000)&&Text(e.notes,2000)&&e.attacker>=0&&e.attacker<42&&e.target>=0&&e.target<42&&e.turn>=1&&e.turn<=1000000&&e.barrels>=0&&e.barrels<=512&&e.d100>=0&&e.d100<=100&&e.manualHits>=0&&e.manualHits<=512&&float.IsFinite(e.manualDamage)&&e.manualDamage>=0&&e.manualDamage<=10000&&e.acknowledged?.Length==ShotCheck.Checklist.Length&&e.input!=null&&e.input.Valid(),"ledger entry");
   PantelleriaDamage.Validate(s);
   Require(System.Text.Encoding.UTF8.GetByteCount(JsonUtility.ToJson(s))<=190000,"snapshot budget; export and archive ledger entries");
  }
  static bool Text(string s,int max)=>s!=null&&s.Length<=max;
 }
}
