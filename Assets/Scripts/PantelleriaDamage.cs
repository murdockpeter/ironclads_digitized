using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace Ironclads {
 [Serializable] public sealed class DamageAutomation {
  public bool enabled;public DamageHit[] queue=Array.Empty<DamageHit>();public DamageHistory[] history=Array.Empty<DamageHistory>();
  public string[] appliedIds=Array.Empty<string>();public DamageVessel[] vessels;
 }
 [Serializable] public sealed class DamageVessel {
  public int ageBand,opticalFit,engineeringLoss,nonPenEngineeringLoss,lightLoss,communicationsLoss;
  public bool destroyed;public string sinkUtc="";public int steering,steeringStep;public string bridgeUntil="";
 }
 [Serializable] public sealed class DamageHit {
  public string id="",phaseKey="",label="",notes="";public int attacker,target,group,shell,barrels=1,successes=1,kind;
  public float yards,manualDamage,manualPenetration,manualCaliber,armorOverride=-1;public bool hardenedOverride,reaction,judgeConfirmed,penetrating=true,narrow,stern;
  // kind 0 = linked gun; 1 = judge-confirmed surface damage; 2 = judge-confirmed underwater damage.
 }
 [Serializable] public sealed class DamageDie {public string reason;public int sides,value;}
 [Serializable] public sealed class DamageHistory {
  public string id,utc,phase,report;public int seed;public DamageDie[] dice;public DamageHit[] hits;public int pending;
 }
 public sealed class DamagePreview {
  public string id,beforeHash,afterJson,report;public int seed,pending;public DamageDie[] dice;public DamageHit[] hits;
 }
 public static class PantelleriaDamage {
  const string Rules="DoB v1.1 §§5.1.1, 6.1–6.2; expanded B/C tables printed 53–54 (PDF 54–55); underwater printed 56 (PDF 57)";
  public static string PhaseKey(Scenario s)=>s.utc+"/"+s.turn+"/"+s.pantelleria.combat.phase;
  public static void Ensure(Scenario s) {
   if(s.pantelleria.combat.damageVersion==0){s.pantelleria.combat.automation=new DamageAutomation{vessels=Enumerable.Range(0,42).Select(_=>new DamageVessel()).ToArray()};s.pantelleria.combat.damageVersion=1;}
  }
  public static void Validate(Scenario s) {
   void Require(bool ok,string why){if(!ok)throw new InvalidDataException("Damage automation: "+why);}
   bool Text(string value,int max)=>value!=null&&value.Length<=max;
   bool Date(string value)=>string.IsNullOrEmpty(value)||DateTime.TryParse(value,CultureInfo.InvariantCulture,DateTimeStyles.AdjustToUniversal,out _);
   var a=s.pantelleria.combat.automation;
   Require(s.pantelleria.combat.damageVersion==1&&a!=null&&a.vessels?.Length==42&&a.queue!=null&&a.queue.Length<=128&&a.history!=null&&a.history.Length<=20&&a.appliedIds!=null&&a.appliedIds.Length<=1024,"version, fleet, queue or history bounds");
   foreach(var v in a.vessels)Require(v!=null&&v.ageBand>=0&&v.ageBand<=2&&v.opticalFit>=0&&v.opticalFit<=2&&v.engineeringLoss>=0&&v.engineeringLoss<=4096&&v.nonPenEngineeringLoss>=0&&v.nonPenEngineeringLoss<=2&&v.lightLoss>=0&&v.lightLoss<=3&&v.communicationsLoss>=0&&v.communicationsLoss<=4096&&v.steering>=-1&&v.steering<=2&&(v.steeringStep==0||v.steeringStep==20||v.steeringStep==45)&&Date(v.sinkUtc)&&Date(v.bridgeUntil),"vessel effect bounds");
   foreach(var h in a.queue){ValidateHit(h);Require(Text(h.id,100)&&!string.IsNullOrEmpty(h.id)&&Text(h.phaseKey,150),"queued ID / phase");}
   Require(a.queue.Select(h=>h.id).Distinct().Count()==a.queue.Length&&a.appliedIds.All(id=>Text(id,100)&&!string.IsNullOrEmpty(id))&&a.appliedIds.Distinct().Count()==a.appliedIds.Length,"duplicate or invalid IDs");
   foreach(var h in a.history){Require(h!=null&&Text(h.id,100)&&Date(h.utc)&&Text(h.phase,100)&&Text(h.report,50000)&&h.pending>=0&&h.pending<=4096&&h.dice!=null&&h.dice.Length<=2048&&h.hits!=null&&h.hits.Length<=128&&a.appliedIds.Contains(h.id),"history record");foreach(var d in h.dice)Require(d!=null&&Text(d.reason,500)&&d.sides>=1&&d.sides<=10000&&d.value>=1&&d.value<=d.sides,"dice record");foreach(var hit in h.hits)ValidateHit(hit);}
   for(int i=0;i<42;i++)foreach(var c in s.pantelleria.combat.ships[i].casualties)if(c.automatic){Require(Text(c.effectCode,100)&&Date(c.temporaryUntilUtc)&&c.groupIndex>=-1&&c.groupIndex<s.pantelleria.combat.ships[i].groups.Length&&c.mountIndex>=-1&&c.readyTurnSet>=0&&c.readyTurnSet<=1000000,"automatic casualty");if(c.groupIndex>=0)Require(c.mountIndex>=0&&c.mountIndex<s.pantelleria.combat.ships[i].groups[c.groupIndex].disabled.Length,"casualty mounting");}
  }
  public static bool Destroyed(Scenario s,int ship)=>s.Pantelleria&&(s.pantelleria.sunk[ship]||s.pantelleria.combat.automation.vessels[ship].destroyed);
  public static string Hash(Scenario s) {using(var hash=SHA256.Create())return BitConverter.ToString(hash.ComputeHash(Encoding.UTF8.GetBytes(JsonUtility.ToJson(s)))).Replace("-","");}
  public static int NewSeed()=>unchecked((int)(DateTime.UtcNow.Ticks&0x7fffffff));
  sealed class Dice {
   uint state;public readonly List<DamageDie> rolls=new List<DamageDie>();
   public Dice(int seed){state=(uint)seed;if(state==0)state=0x9e3779b9;}
   uint Next(){state^=state<<13;state^=state>>17;state^=state<<5;return state;}
   public int Roll(int sides,string reason) {if(rolls.Count>=2048)throw new InvalidDataException("Resolution exceeds 2,048 dice; split the adjudication into reviewed batches.");uint limit=uint.MaxValue-(uint.MaxValue%(uint)sides),n;do{n=Next();}while(n>limit);int value=(int)((n-1)%(uint)sides)+1;rolls.Add(new DamageDie{reason=reason,sides=sides,value=value});return value;}
  }
  public static float EffectivePenetration(float penetration,string shell,bool hardened) {
   if(!hardened)return penetration;
   if(shell=="AP"||shell=="SAP")return penetration*.75f;
   if(shell=="APC"||shell=="SAPC")return penetration;
   return penetration*.5f; // Common/CP/CPC, HE and Palliser: §6.1.4.
  }
  public static int DamageMultiplier(int barrels,int band) {
   if(barrels<1||barrels>10)throw new InvalidDataException("Damage multiplier supports the printed 1–10 barrels per roll. Split larger batteries into judge-reviewed groups.");
   int row=(barrels-1)/2;return band<2?row+1:new[]{1,1,2,3,3}[row];
  }
  public static int CriticalCount(float ratio,int d6) {
   if(!float.IsFinite(ratio)||ratio<0||d6<1||d6>6)throw new ArgumentException("Invalid critical ratio or die.");
   int offset=ratio<.1f?-5:ratio<1?Mathf.FloorToInt((ratio+.000001f)*10)-5:Mathf.FloorToInt((ratio-1+.000001f)/.2f)+5;
   return Mathf.Max(0,d6+offset);
  }
  public static int OptionalPenetrationThreshold(float penetration,float armor) {
   float difference=penetration-armor;int diff=Mathf.FloorToInt(difference);int col=penetration>=20?0:penetration>=10?1:2;
   if(diff>=4)return 10;if(diff<=-4)return 0;
   int[][] table={new[]{1,0,0},new[]{2,1,0},new[]{3,3,2},new[]{5,5,5},new[]{7,7,8},new[]{8,9,10},new[]{9,10,10}};
   return table[diff+3][col];
  }
  public static string CriticalCode(int roll,bool penetrating,bool underwater=false) {
   if(roll<1||roll>100)throw new ArgumentOutOfRangeException(nameof(roll));
   if(underwater){if(roll<=6)return "main";if(roll==7)return "mainMagazine";if(roll<=13)return "secondary";if(roll==14)return "secondaryMagazine";if(roll<=19)return "tertiary";if(roll==20)return "tertiaryMagazine";if(roll<=25)return "torpedo";if(roll==26)return "torpedoMagazine";if(roll<=45)return "engineering";if(roll<=48)return "boiler";if(roll<=82)return "flood";if(roll<=97)return "fire";return roll==98?"rudderPort":roll==99?"rudderStarboard":"rudderAhead";}
   if(penetrating){if(roll<=7)return "main";if(roll==8)return "rangefinder";if(roll<=10)return "mainMagazine";if(roll<=16)return "secondary";if(roll<=18)return "secondaryMagazine";if(roll<=23)return "tertiary";if(roll<=25)return "tertiaryMagazine";if(roll<=30)return "light";if(roll<=34)return "torpedo";if(roll<=36)return "torpedoMagazine";if(roll<=66)return "engineering";if(roll<=68)return "boiler";if(roll<=80)return "flood";if(roll<=92)return "fire";if(roll==93)return "searchlight";if(roll==94)return "communications";if(roll<=97)return roll==95?"bridgePort":roll==96?"bridgeStarboard":"bridgeAhead";return roll==98?"rudderPort":roll==99?"rudderStarboard":"rudderAhead";}
   if(roll<=8||roll>=11&&roll<=16||roll>=19&&roll<=23||roll>=31&&roll<=34||roll>=37&&roll<=54||roll>=95&&roll<=99)return "none";
   if(roll<=10)return "mainTemporary";if(roll<=18)return "secondaryTemporary";if(roll<=25)return "tertiary";if(roll<=30)return "light";if(roll<=36)return "torpedoTemporary";if(roll<=68)return "stacks";if(roll<=80)return "flood";if(roll<=92)return "fire";if(roll==93)return "searchlight";if(roll==94)return "communications";return "rudderTemporary";
  }
  public static void Queue(Scenario s,DamageHit hit) {
   PantelleriaCombat.Ensure(s);Ensure(s);if(!s.pantelleria.combat.automation.enabled)throw new InvalidDataException("Enable judge-controlled damage assistance first.");
   ValidateHit(hit);if(s.pantelleria.combat.automation.queue.Length>=128)throw new InvalidDataException("Phase queue is full.");
   hit.id=Guid.NewGuid().ToString("N");hit.phaseKey=PhaseKey(s);
   var previous=s.pantelleria.combat.automation.queue;s.pantelleria.combat.automation.queue=previous.Concat(new[]{hit}).ToArray();
   try{PantelleriaCombat.Validate(s);}catch{s.pantelleria.combat.automation.queue=previous;throw;}
  }
  public static DamagePreview Preview(Scenario original,int seed,bool optionalPenetration=false,bool dueEffects=false) {
   PantelleriaCombat.Validate(original);if(!original.pantelleria.combat.automation.enabled)throw new InvalidDataException("Automatic assistance is off.");
   if(original.dobTurnSeconds!=180)throw new InvalidDataException("Resolve combat using Tactical Turns. Intermediate clocks remain manual.");
   var clone=Scenario.Parse(JsonUtility.ToJson(original));var context=new Resolution(clone,seed,optionalPenetration);
   var hits=clone.pantelleria.combat.automation.queue;
   if(dueEffects){if(hits.Length>0)throw new InvalidDataException("Resolve or clear queued attacks before resolving due fire/flood effects.");context.Due();}
   else {
    if(hits.Length==0)throw new InvalidDataException("Queue confirmed hits before requesting a damage preview.");
    foreach(var hit in hits){ValidateHit(hit);if(hit.phaseKey!=PhaseKey(original))throw new InvalidDataException("Queued hits belong to a different phase/clock. Review and requeue them.");context.Direct(hit);}
    if(hits.Any(h=>h.kind==2)&&hits.GroupBy(h=>h.target).Any(g=>g.Count()>1))throw new InvalidDataException("Resolve underwater attacks on each target separately, including their automatic flooding, to preserve stern-hit attribution.");
    context.ResolveWaves();
   }
   context.Finish();clone.pantelleria.combat.automation.queue=Array.Empty<DamageHit>();
   string id=Guid.NewGuid().ToString("N");var history=new DamageHistory{id=id,utc=clone.utc,phase=ShotCheck.Phases[clone.pantelleria.combat.phase],seed=seed,report=context.report.ToString(),dice=context.dice.rolls.ToArray(),hits=hits,pending=context.pending};
   if(clone.pantelleria.combat.automation.history.Length>=20)throw new InvalidDataException("Export/archive automatic-resolution history before adding another phase.");
   clone.pantelleria.combat.automation.history=clone.pantelleria.combat.automation.history.Concat(new[]{history}).ToArray();
   if(clone.pantelleria.combat.automation.appliedIds.Length>=1024)throw new InvalidDataException("Resolution ID limit reached; start a reviewed new battle state.");
   clone.pantelleria.combat.automation.appliedIds=clone.pantelleria.combat.automation.appliedIds.Concat(new[]{id}).ToArray();
   PantelleriaCombat.Validate(clone);
   return new DamagePreview{id=id,beforeHash=Hash(original),afterJson=JsonUtility.ToJson(clone),seed=seed,report=history.report,pending=context.pending,dice=history.dice,hits=hits};
  }
  public static Scenario Apply(Scenario current,DamagePreview preview) {
   if(preview==null||Hash(current)!=preview.beforeHash)throw new InvalidDataException("Table changed after the preview. Generate a fresh preview before applying.");
   if(current.pantelleria.combat.automation.appliedIds.Contains(preview.id))throw new InvalidDataException("This resolution has already been applied.");
   var next=Scenario.Parse(preview.afterJson);if(!next.pantelleria.combat.automation.appliedIds.Contains(preview.id))throw new InvalidDataException("Invalid resolution snapshot.");return next;
  }
  public static void ValidateHit(DamageHit h) {
   if(h==null||h.attacker<0||h.attacker>=42||h.target<0||h.target>=42||h.kind<0||h.kind>2||h.successes<1||h.successes>128||h.barrels<1||h.barrels>10||!float.IsFinite(h.yards)||h.yards<0||h.yards>50000||!float.IsFinite(h.manualDamage)||h.manualDamage<0||h.manualDamage>10000||!float.IsFinite(h.manualPenetration)||h.manualPenetration<0||h.manualPenetration>200||!float.IsFinite(h.manualCaliber)||h.manualCaliber<0||h.manualCaliber>1000||!float.IsFinite(h.armorOverride)||h.armorOverride< -1||h.armorOverride>100||h.notes==null||h.notes.Length>1000||h.label==null||h.label.Length>250||!h.judgeConfirmed)throw new InvalidDataException("Review confirmed-hit inputs and eligibility before queueing.");
   if(h.kind==0){var def=PantelleriaCombat.Catalog.ships[h.attacker];if(h.group<0||h.group>=def.groups.Length)throw new InvalidDataException("Unknown firing group.");var weapon=PantelleriaCombat.Weapon(def.groups[h.group]);if(weapon==null||h.shell<0||h.shell>=weapon.shells.Length)throw new InvalidDataException("A linked shell row or explicit judge damage packet is required.");}
  }
  public static float SpeedCap(Scenario s,int ship) {
   var def=PantelleriaCombat.Catalog.ships[ship];var state=s.pantelleria.combat.automation.vessels[ship];float taken=PantelleriaCombat.DamageTaken(s,ship);int step=0;while(step<4&&taken>=def.damageThresholds[step+1])step++;
   float cap=def.speedSteps[Mathf.Min(4,step+state.engineeringLoss+Mathf.Min(2,state.nonPenEngineeringLoss))];
   if(state.steering!=0)cap=Mathf.Min(cap,def.speedSteps[0]/3);if(state.destroyed||s.pantelleria.sunk[ship])return 0;return cap;
  }
  public static void AdvanceClock(Scenario s) {
   if(!s.Pantelleria)return;PantelleriaCombat.Ensure(s);var auto=s.pantelleria.combat.automation;if(!auto.enabled)return;
   for(int i=0;i<42;i++) {
    var v=auto.vessels[i];if(v.destroyed&&!string.IsNullOrEmpty(v.sinkUtc)&&s.Date>=Utc(v.sinkUtc))s.pantelleria.sunk[i]=true;
    // All present OOB vessels use the B damage/deceleration track: Fast B / 2 = 3 kn per tactical turn.
    float cap=SpeedCap(s,i);if(s.ships[i].speed>cap)s.ships[i].speed=Mathf.Max(cap,s.ships[i].speed-3*(s.dobTurnSeconds/180f));
    foreach(var c in s.pantelleria.combat.ships[i].casualties.Where(c=>c.automatic&&c.active&&!string.IsNullOrEmpty(c.temporaryUntilUtc)&&s.Date>=Utc(c.temporaryUntilUtc))) {
     c.active=false;if(c.effectCode=="temporaryMount"&&c.groupIndex>=0){var g=s.pantelleria.combat.ships[i].groups[c.groupIndex];if(!g.disabled[c.mountIndex]&&g.readyTurn[c.mountIndex]==c.readyTurnSet)g.readyTurn[c.mountIndex]=0;}
    }
   }
  }
  public static DateTime Utc(string value)=>DateTime.Parse(value,CultureInfo.InvariantCulture,DateTimeStyles.AdjustToUniversal|DateTimeStyles.AssumeUniversal);
  public static string WeaponArmorComponent(CombatShipDefinition definition,string category,CombatGroupDefinition g) {
   var names=definition.componentArmor.Select(a=>a.component).ToArray();
   if(category=="torpedo"){var matches=names.Where(n=>n.IndexOf("tube",StringComparison.OrdinalIgnoreCase)>=0).ToArray();bool submerged=g.name.IndexOf("subm",StringComparison.OrdinalIgnoreCase)>=0;if(submerged)return "Hull";return matches.Length==1?matches[0]:matches.Length>1?"REVIEW":"Hull";}
   string caliber=g.caliberMm.ToString("0.#",CultureInfo.InvariantCulture)+"-mm";
   var exact=names.Where(n=>!n.Contains("OPTIONAL")&&n.StartsWith(caliber,StringComparison.Ordinal)).ToArray();
   if(exact.Length==1)return exact[0];if(exact.Length>1){string tag=g.arcNotation.Contains("Casemate")?"casemate":"turret";return exact.FirstOrDefault(n=>n.Contains(tag))??"REVIEW";}
   if(g.name.StartsWith("12pdr",StringComparison.Ordinal)&&names.Contains("12-pdr"))return "12-pdr";
   if(category=="main"){var matches=names.Where(n=>n.StartsWith("Main")&&!n.Contains("magazine")).ToArray();return matches.Length==1?matches[0]:matches.Length>1?"REVIEW":"Hull";}
   if(category=="secondary"&&g.caliberMm>150&&g.caliberMm<154){var match=names.Where(n=>n.Contains("6-in")).ToArray();return match.Length==1?match[0]:match.Length>1?"REVIEW":"Hull";}
   return "Hull";
  }
  sealed class Packet {public int ship;public float damage,penetration,caliber,hitArmor=-1;public bool penetrating,underwater,overpenetration,stern,hitHardened;public string shell;}
  sealed class Resolution {
   public readonly Scenario s;public readonly Dice dice;public readonly StringBuilder report=new StringBuilder();public int pending;
   readonly bool optional;readonly List<Packet> packets=new List<Packet>();int wave;
   CombatShipDefinition Def(int i)=>PantelleriaCombat.Catalog.ships[i];CombatShipState Live(int i)=>s.pantelleria.combat.ships[i];DamageVessel Vessel(int i)=>s.pantelleria.combat.automation.vessels[i];
   public Resolution(Scenario scenario,int seed,bool optionalPen){s=scenario;dice=new Dice(seed);optional=optionalPen;report.AppendLine(Rules);report.AppendLine($"Seed {seed}; {s.utc}; phase {ShotCheck.Phases[s.pantelleria.combat.phase]}. Confirmed hits only; no to-hit rolls or ammunition consumption.");report.AppendLine("Mixed critical allocation: floor penetrating share, remainder non-penetrating; fractional damage retained. Component magazine/casemate and delayed effects are separately reported.");}
   void Say(string text)=>report.AppendLine(text);
   void Pending(int ship,string text) {pending++;Casualty(ship,"Judge review","pending",0,text);Say("JUDGE REVIEW: "+Def(ship).name+": "+text);}
   float Armor(int ship,string component,out bool hardened) {
    string rating=Def(ship).componentArmor.FirstOrDefault(a=>a.component.Equals(component,StringComparison.OrdinalIgnoreCase))?.rating;
    if(string.IsNullOrEmpty(rating))rating=Def(ship).armor.Split('/')[0];hardened=rating.Contains("F");
    string number=new string(rating.Where(c=>char.IsDigit(c)||c=='.').ToArray());if(!float.TryParse(number,NumberStyles.Float,CultureInfo.InvariantCulture,out float value))throw new InvalidDataException("Unknown armor rating for "+Def(ship).name+" / "+component);return value;
   }
   bool Penetrates(float pen,float armor,string why) {if(!optional)return pen>armor;int threshold=OptionalPenetrationThreshold(pen,armor);return threshold==10||threshold>0&&dice.Roll(10,why+" optional armor penetration")<=threshold;}
   bool ComponentPenetrated(Packet p,float armor,bool hardened,string why)=>p.hitArmor==armor&&p.hitHardened==hardened?p.penetrating:Penetrates(EffectivePenetration(p.penetration,p.shell,hardened),armor,why);
   public void Direct(DamageHit h) {
    if(s.pantelleria.sunk[h.target]||Vessel(h.target).destroyed)throw new InvalidDataException("A queued target was already destroyed before this phase.");
    if(h.kind==0) {
     if(h.attacker==h.target||Destroyed(s,h.attacker))throw new InvalidDataException("A destroyed vessel or the target itself cannot supply a linked gunfire attack.");
     if(s.pantelleria.combat.phase!=2&&s.pantelleria.combat.phase!=4)throw new InvalidDataException("Linked gunfire resolves at the end of Planned or Reaction Fire.");
     var group=Def(h.attacker).groups[h.group];var w=PantelleriaCombat.Weapon(group);var shell=w.shells[h.shell];int band=ShotCheck.Band(h.yards);
     bool hardened;float armor=Armor(h.target,"Hull",out hardened);if(h.armorOverride>=0){armor=h.armorOverride;hardened=h.hardenedOverride;}
     float pen=EffectivePenetration(shell.penetration[band],shell.name,hardened);
     if(w.gunType.StartsWith("SL")&&h.reaction)throw new InvalidDataException("Slow-loading reaction-fire damage requires a judge damage packet until the SF/SL treatment is confirmed.");
     float raw=shell.damage[band]*DamageMultiplier(h.barrels,band)*(h.reaction&&w.gunType!="SF"?.5f:1);
     if(group.caliberMm>=201&&h.barrels>group.barrels)throw new InvalidDataException("Resolve heavy mounts independently; barrels per success exceeds one mount.");
     if(h.reaction!=(s.pantelleria.combat.phase==4))throw new InvalidDataException("Reaction-fire flag must match the current fire phase.");
     for(int n=0;n<h.successes;n++) {
      bool penetrating=Penetrates(pen,armor,Def(h.target).name);bool through=penetrating&&armor<=4&&pen>=Mathf.Max(1,armor)*10;
      float dp=raw*(through?.1f:penetrating?1:.5f)*(1+Def(h.target).specialDamageModifierPct/100f);
      packets.Add(new Packet{ship=h.target,damage=dp,penetrating=penetrating,penetration=shell.penetration[band],caliber=group.caliberMm,shell=shell.name,overpenetration=through,hitArmor=armor,hitHardened=hardened});
      Say($"{Def(h.attacker).name} -> {Def(h.target).name}: {group.name} / {shell.name} {shell.variant}; {h.yards:0.#} yd; {h.barrels} barrels; raw {raw:0.###} DP, effective Pen {pen:0.###} vs {armor}{(hardened?"F":"")}; {(through?"through-shot x0.1":penetrating?"penetrating":"non-penetrating x0.5")}; special damage {Def(h.target).specialDamageModifierPct}% -> {dp:0.###} DP.");
     }
    }else {
     if(h.manualDamage<=0)throw new InvalidDataException("A confirmed damage packet must contain positive DP.");
     if(h.kind==2&&(s.pantelleria.combat.phase!=1||h.successes!=1||!h.penetrating))throw new InvalidDataException("Underwater damage requires Movement Phase, one confirmed penetrating attack per packet.");
     if(h.kind==1&&s.pantelleria.combat.phase!=2&&s.pantelleria.combat.phase!=4)throw new InvalidDataException("Confirmed surface damage resolves in a fire phase.");
     for(int n=0;n<h.successes;n++) {
      float dp=h.manualDamage*(h.kind==2&&h.narrow?.5f:1);packets.Add(new Packet{ship=h.target,damage=dp,penetrating=h.penetrating,penetration=h.manualPenetration,caliber=h.manualCaliber,shell="Judge",underwater=h.kind==2,stern=h.stern});
      if(h.kind==2){float severity=dice.Roll(6,"automatic underwater flood 1")+dice.Roll(6,"automatic underwater flood 2")+4+Def(h.target).floodingSeverityModifierPct;Casualty(h.target,"Flooding","flood",severity,"Automatic underwater flood (§6.1.2), immediate.",true);packets.Add(new Packet{ship=h.target,damage=Def(h.target).DamageCapacity*severity/100,penetrating=true,underwater=true,shell="Flooding"});}
      Say($"Judge-confirmed {h.label} -> {Def(h.target).name}: {dp:0.###} DP; {(h.penetrating?"penetrating":"non-penetrating")}; input DP already includes other judge modifiers. {h.notes}");
     }
    }
   }
   public void ResolveWaves() {
    while(packets.Count>0) {
     if(++wave>32)throw new InvalidDataException("More than 32 secondary damage waves. No state applied; resolve the chain manually.");
     var current=packets.ToArray();packets.Clear();var batches=new List<(int ship,Packet[] hits,int count,int penCount)>();
     // All direct damage in this wave is applied before any critical can suppress incoming attacks.
     foreach(var batch in current.GroupBy(p=>p.ship).OrderBy(g=>g.Key)) {
      int ship=batch.Key;if(Vessel(ship).destroyed)continue;float total=batch.Sum(p=>p.damage);if(total<=0)continue;
      float remaining=PantelleriaCombat.Remaining(s,ship);float after=Mathf.Max(0,remaining-total);float ratio=after<=0?float.PositiveInfinity:total/after;
      if(after<=0){Damage(ship,total);Destroy(ship,false,"Damage capacity exhausted");continue;}
      if(ratio>=3){float minDamage=Def(ship).DamageCapacity*.9f;Damage(ship,Mathf.Max(total,minDamage-PantelleriaCombat.DamageTaken(s,ship)));Say(Def(ship).name+": ratio >=3; massive damage leaves at most 10% original DP (§6.1.2 table note).");}
      else Damage(ship,total);
      int count=CriticalCount(Mathf.Min(ratio,3),dice.Roll(6,Def(ship).name+" phase damage-ratio critical count"));
      int penCount=Mathf.FloorToInt(count*batch.Where(p=>p.penetrating).Sum(p=>p.damage)/total+.00001f);
      Say($"{Def(ship).name}: {total:0.###} DP in wave {wave}; {remaining:0.###} -> {PantelleriaCombat.Remaining(s,ship):0.###} remaining; ratio {ratio:0.###}; {count} criticals ({penCount} penetrating, {count-penCount} non-penetrating).");
      batches.Add((ship,batch.ToArray(),count,penCount));
     }
     foreach(var batch in batches)for(int i=0;i<batch.count&&!Vessel(batch.ship).destroyed;i++) {
      bool pen=i<batch.penCount;var eligible=batch.hits.Where(p=>p.penetrating==pen).ToArray();if(eligible.Length==0)eligible=batch.hits;
      var source=eligible[0];if(eligible.Length>1){float pick=dice.Roll(10000,Def(batch.ship).name+" originating damage packet, weighted by DP")/10000f*eligible.Sum(p=>p.damage);foreach(var p in eligible){source=p;pick-=p.damage;if(pick<=0)break;}}
      int roll=dice.Roll(100,Def(batch.ship).name+" expanded critical type");string code=CriticalCode(roll,pen,source.underwater);
      if(batch.hits.Any(p=>p.underwater&&p.stern)&&i<2)code=i==0?"engineering":"rudderAhead";
      ResolveCritical(batch.ship,roll,code,pen,source);
     }
    }
   }
   void Damage(int ship,float dp){PantelleriaCombat.RecordDamageTaken(s,ship,Mathf.Min(Def(ship).DamageCapacity,PantelleriaCombat.DamageTaken(s,ship)+dp));}
   void Destroy(int ship,bool immediate,string reason) {
    Vessel(ship).destroyed=true;float delay=immediate?0:dice.Roll(10,Def(ship).name+" sinking delay")*3*180;
    Vessel(ship).sinkUtc=s.Date.AddSeconds(delay).ToString("yyyy-MM-ddTHH:mm:ssZ");if(immediate)s.pantelleria.sunk[ship]=true;
    Say(Def(ship).name+": DESTROYED — "+reason+(immediate?"; immediate sinking.":"; hulk remains until "+Vessel(ship).sinkUtc+" (§6.1.7)."));
   }
   CombatCasualty Casualty(int ship,string kind,string code,float severity,string notes,bool immediate=false) {
    if(Live(ship).casualties.Length>=128)throw new InvalidDataException(Def(ship).name+": casualty record capacity reached; export/archive before resolving.");
    var c=new CombatCasualty{id=Guid.NewGuid().ToString("N"),kind=kind,component="",notes=notes,inflictedUtc=s.utc,nextDueUtc=(code=="fire"||code=="flood")?s.Date.AddMinutes(immediate?30:9).ToString("yyyy-MM-ddTHH:mm:ssZ"):"",severityPercent=severity,automatic=true,effectCode=code,groupIndex=-1,mountIndex=-1};
    Live(ship).casualties=Live(ship).casualties.Concat(new[]{c}).ToArray();return c;
   }
   (int group,int mount)? SelectWeapon(int ship,string category) {
    bool Match(CombatGroupDefinition g)=>category=="main"?g.kind=="gun"&&g.caliberMm>=201:category=="secondary"?g.kind=="gun"&&g.caliberMm>=101&&g.caliberMm<201:category=="tertiary"?g.kind=="gun"&&g.caliberMm>=55&&g.caliberMm<=100:category=="torpedo"?g.kind=="torpedo":false;
    var groups=Def(ship).groups;var choices=new List<(int group,int mount)>();for(int i=0;i<groups.Length;i++)if(Match(groups[i]))for(int j=0;j<groups[i].mounts;j++)choices.Add((i,j));
    if(choices.Count==0)return null;return choices[dice.Roll(choices.Count,Def(ship).name+" "+category+" mount (including destroyed mounts)")-1];
   }
   string Transfer(int ship,string category) {
    string[] order={"torpedo","tertiary","secondary","main"};int start=Array.IndexOf(order,category);
    for(int i=start;i<order.Length;i++)if(Def(ship).groups.Any(g=>order[i]=="torpedo"?g.kind=="torpedo":g.kind=="gun"&&(order[i]=="main"?g.caliberMm>=201:order[i]=="secondary"?g.caliberMm>=101&&g.caliberMm<201:g.caliberMm>=55&&g.caliberMm<=100)))return order[i];return "";
   }
   string Component(int ship,string category,CombatGroupDefinition g) {
    return WeaponArmorComponent(Def(ship),category,g);
   }
   void ResolveCritical(int ship,int roll,string code,bool penetrating,Packet source) {
    Say($"{Def(ship).name}: D100 {roll:00}, {(source.underwater?"underwater":penetrating?"penetrating":"non-penetrating")} -> {code}.");
    if(code=="none")return;
    // Asterisked non-weapon components use the same D100 on failed armor penetration.
    bool shellSource=source.shell!="Judge"&&source.shell!="Magazine"&&source.shell!="Boiler"&&source.shell!="Magazine blast"&&source.shell!="Flooding"&&source.shell!="Ongoing casualty";
    if(penetrating&&!source.underwater&&shellSource&&(code=="engineering"||code=="boiler"||code=="fire"||code=="flood"||code.StartsWith("bridge")||code.StartsWith("rudder"))) {
     string component=code.StartsWith("bridge")?"Conning tower":code.StartsWith("rudder")?"Steering gear":"Hull";bool hardened;float armor=Armor(ship,component,out hardened);
     if(!ComponentPenetrated(source,armor,hardened,Def(ship).name+" "+component)){code=CriticalCode(roll,false);penetrating=false;Say("Component armor not penetrated; SAME D100 -> "+code);if(code=="none")return;}
    }
    if(code=="rangefinder") {if(Vessel(ship).opticalFit==0){Pending(ship,"D100 08: confirm optical rangefinder fit; otherwise main mounting loss.");return;}if(Vessel(ship).opticalFit==2){Vessel(ship).opticalFit=1;Casualty(ship,"Rangefinder","rangefinder",0,"Optical rangefinder destroyed.");return;}code="main";}
    string category=code.StartsWith("main")?"main":code.StartsWith("secondary")?"secondary":code.StartsWith("tertiary")?"tertiary":code.StartsWith("torpedo")?"torpedo":"";
    if(category!="") {
     string originalCategory=category;category=Transfer(ship,category);if(category==""){Pending(ship,"No applicable weapon for "+code+"; judge transfer required.");return;}
     if(category!=originalCategory)Say("Weapon result transferred to "+category+" (expanded table note).");
     var selected=SelectWeapon(ship,category).Value;var group=Def(ship).groups[selected.group];var live=Live(ship).groups[selected.group];
     string component=code.EndsWith("Magazine")?Def(ship).componentArmor.Any(a=>a.component=="Main magazine")&&category=="main"?"Main magazine":Component(ship,category,group):Component(ship,category,group);
     if(component=="REVIEW"){Pending(ship,$"{code}: component armor allocation unresolved for {group.name}, mount {selected.mount+1}. Resolve manually.");return;}
     bool hardened;float armor=Armor(ship,component,out hardened);
     if(penetrating&&!source.underwater&&shellSource&&!ComponentPenetrated(source,armor,hardened,Def(ship).name+" component "+component)) {
      string fallback=CriticalCode(roll,false);Say($"Component {component} ({armor}{(hardened?"F":"")}) not penetrated; SAME D100 {roll} -> {fallback}.");
      if(fallback=="none")return;code=fallback;penetrating=false;
     }
     if(live.disabled[selected.mount]){Say("Selected mount already permanently out of action; no additional weapon damage.");return;}
     bool temporary=code.EndsWith("Temporary");
     var c=Casualty(ship,category+" battery",temporary?"temporaryMount":"mount",0,$"D100 {roll}; {group.name}; {component} armor {armor}; "+(temporary?"temporarily disabled":"lost for battle"));c.groupIndex=selected.group;c.mountIndex=selected.mount;c.component=group.id+"-"+(selected.mount+1).ToString("00");
     if(temporary){int die=dice.Roll(6,Def(ship).name+" temporary mounting duration");c.temporaryUntilUtc=s.Date.AddSeconds(die*90).ToString("yyyy-MM-ddTHH:mm:ssZ");c.readyTurnSet=s.turn+Mathf.CeilToInt(die/2f);live.readyTurn[selected.mount]=Mathf.Max(live.readyTurn[selected.mount],c.readyTurnSet);}
     else live.disabled[selected.mount]=true;
     if(code.EndsWith("Magazine")) {
      if(category=="main"){Destroy(ship,true,"Main magazine explosion");MagazineNeighbors(ship,group);}
      else if(category=="torpedo"){Pending(ship,"Torpedo-room explosion requires confirmed hit room, loaded warheads and warhead DP; launcher loss recorded, explosion DP awaits ruling.");}
      else Magazine(ship,selected.group,selected.mount,group.arcNotation.IndexOf("casemate",StringComparison.OrdinalIgnoreCase)>=0);
     }
     return;
    }
    if(code=="light"){Vessel(ship).lightLoss=Mathf.Min(3,Vessel(ship).lightLoss+1);Casualty(ship,"Light battery","light",0,"Original light-battery rating reduced by one third; no magazine explosion.");return;}
    if(code=="engineering"||code=="boiler"||code=="stacks") {
     if(code=="stacks")Vessel(ship).nonPenEngineeringLoss=Mathf.Min(2,Vessel(ship).nonPenEngineeringLoss+1);else Vessel(ship).engineeringLoss+=code=="boiler"?2:1;
     Casualty(ship,"Engineering",code,0,"Speed potential reduced on damage/speed track.");
     if(code!="stacks") {Severity(ship,"fire",code=="boiler"?1:.5f,source,code=="boiler");if(code=="boiler")packets.Add(new Packet{ship=ship,damage=Def(ship).DamageCapacity*.15f,penetrating=true,shell="Boiler"});}
     return;
    }
    if(code=="fire"||code=="flood") {
     if(code=="fire"&&source.overpenetration){Say("Through-shot: no fire critical (§6.1.4).");return;}
     var severitySource=new Packet{penetrating=penetrating,caliber=source.caliber,underwater=source.underwater};Severity(ship,code,1,severitySource);return;
    }
    if(code.StartsWith("rudder")) {
     var c=Casualty(ship,"Rudder",code,0,"Steering casualty; jam clearance attempts are judge-controlled (§6.2.2).");
     if(code=="rudderTemporary"){int die=dice.Roll(6,Def(ship).name+" temporary steering duration");c.temporaryUntilUtc=s.Date.AddSeconds(die*90).ToString("yyyy-MM-ddTHH:mm:ssZ");c.notes="Reduced turning: 20 degrees per turn for D6/2 turns.";}
     else{Vessel(ship).steering=code=="rudderPort"?-1:code=="rudderStarboard"?1:2;Vessel(ship).steeringStep=dice.Roll(6,Def(ship).name+" rudder turn interval")<=3?20:45;c.nextDueUtc=s.Date.AddMinutes(9).ToString("yyyy-MM-ddTHH:mm:ssZ");}
     return;
    }
    if(code.StartsWith("bridge")) {var c=Casualty(ship,"Bridge",code,0,"Conning casualty. Initial forced maneuver and two-turn command delay require judge implementation (§6.2.2). Rudder takes precedence.");Vessel(ship).bridgeUntil=s.Date.AddSeconds(dice.Roll(6,Def(ship).name+" bridge remanning")*90).ToString("yyyy-MM-ddTHH:mm:ssZ");c.temporaryUntilUtc=Vessel(ship).bridgeUntil;return;}
    if(code=="communications")Vessel(ship).communicationsLoss++;
    Casualty(ship,code=="searchlight"?"Searchlight":"Communications",code,0,code=="searchlight"?"One searchlight arc lost; assign the arc manually.":"Visual signaling capacity reduced by one.");
   }
   void Severity(int ship,string kind,float factor,Packet source,bool fullBoiler=false) {
    float n=dice.Roll(6,Def(ship).name+" "+kind+" severity")+2;
    if(kind=="flood")n+=Def(ship).floodingSeverityModifierPct;
    n*=factor;if(!fullBoiler){if(!source.penetrating)n*=.5f;if(source.caliber>0&&source.caliber<=100)n*=.5f;}
    n=Mathf.Max(1,Mathf.Floor(n));var c=Casualty(ship,kind=="fire"?"Fire":"Flooding",kind,n,$"Severity {n}% original DP; due after 3 tactical turns, then 30-minute intervals. Reductions rounded down (§6.2.1).",source.underwater&&kind=="flood");
    Say(Def(ship).name+": "+c.kind+" "+n+"%; next due "+c.nextDueUtc+".");
    if(source.underwater&&kind=="flood")packets.Add(new Packet{ship=ship,damage=Def(ship).DamageCapacity*n/100,penetrating=true,underwater=true,shell="Flooding"});
   }
   void Magazine(int ship,int groupIndex,int mount,bool casemate) {
    var weapon=PantelleriaCombat.Weapon(Def(ship).groups[groupIndex]);
    if(weapon==null){Pending(ship,"Magazine explosion: most damaging short-range shell is unlinked; judge must add explosion DP.");return;}
    float extra=4*weapon.shells.Max(a=>a.damage[0]);packets.Add(new Packet{ship=ship,damage=extra,penetrating=true,shell="Magazine"});Say(Def(ship).name+": local magazine / ready-ammunition explosion adds "+extra+" DP in a separate secondary-damage wave.");
    if(casemate)Pending(ship,"Casemate explosion: adjacent positions are unverified; resolve the 2D6 chain-reaction guns and D10 detonation tests manually (§6.2.2). Initial explosion DP included.");
   }
   void MagazineNeighbors(int ship,CombatGroupDefinition main) {
    var w=PantelleriaCombat.Weapon(main);if(w==null){Pending(ship,"Main magazine blast damage to neighbors requires unlinked short-range shell DP.");return;}float raw=w.shells.Max(a=>a.damage[0]);
    for(int i=0;i<42;i++)if(i!=ship&&!Vessel(i).destroyed) {
     float range=Vector3.Distance(s.ships[i].Position,s.ships[ship].Position)/.9144f;
     if(range<=500){Pending(i,"Magazine blast: baseline one-shell DP queued. If physically in contact, add three more shell-equivalents manually; contact is not inferred from marker centers.");packets.Add(new Packet{ship=i,damage=raw,penetrating=true,shell="Magazine blast"});Say(Def(i).name+": within 500 yd of exploding magazine, "+raw+" blast DP queued.");}
    }
   }
   public void Due() {
    if(s.pantelleria.combat.phase!=5)throw new InvalidDataException("Review due fire/flood damage in the Resolution Phase after damage-control rulings.");
    int found=0;
    for(int i=0;i<42;i++)foreach(var c in Live(i).casualties.Where(c=>c.active&&(c.effectCode=="fire"||c.effectCode=="flood"||c.kind=="Fire"||c.kind=="Flooding")&&!string.IsNullOrEmpty(c.nextDueUtc)&&Utc(c.nextDueUtc)<=s.Date)) {
     if(Vessel(i).destroyed)continue;
     if((s.Date-Utc(c.nextDueUtc)).TotalMinutes>=30)throw new InvalidDataException("An effect is overdue by an Intermediate Turn. Resolve at its historical due time before advancing again.");
     float dp=Def(i).DamageCapacity*c.severityPercent/100;packets.Add(new Packet{ship=i,damage=dp,penetrating=true,shell="Ongoing casualty"});c.nextDueUtc=Utc(c.nextDueUtc).AddMinutes(30).ToString("yyyy-MM-ddTHH:mm:ssZ");found++;Say($"{Def(i).name}: due {c.kind}, {c.severityPercent}% x {Def(i).DamageCapacity} = {dp:0.###} DP; judge confirms damage control already adjudicated.");
    }
    if(found==0)throw new InvalidDataException("No active fire/flood effects are due.");ResolveWaves();
   }
   public void Finish() {
    for(int i=0;i<42;i++) {
     float remaining=PantelleriaCombat.Remaining(s,i);var def=Def(i);
     if(remaining<=def.DamageCapacity*.25f)for(int j=0;j<def.groups.Length;j++)if(remaining<=def.DamageCapacity*.1f||def.groups[j].kind=="torpedo"||def.groups[j].kind=="gun"&&def.groups[j].caliberMm>=101)for(int m=0;m<def.groups[j].mounts;m++)Live(i).groups[j].disabled[m]=true;
     float fire=Live(i).casualties.Where(c=>c.active&&c.effectCode=="fire").Sum(c=>c.severityPercent),flood=Live(i).casualties.Where(c=>c.active&&c.effectCode=="flood").Sum(c=>c.severityPercent);
     if(fire+flood>0){int era=Vessel(i).ageBand;if(era==0)Say(def.name+": fire/flood severity thresholds need confirmed laydown era; illumination/overwhelmed effects require judge review.");else {int reduction=era==1?3:2;int major=11-reduction;if(fire+flood>=major)Say(def.name+": combined fire/flood severity is at least Major. Judge: apply illumination, voluntary 15-kn slowing / damage-control penalty, and capsize/conflagration checks as applicable.");}}
     if(remaining<def.DamageCapacity)Say($"{def.name}: {remaining:0.###}/{def.DamageCapacity} DP remaining; maximum-speed potential {SpeedCap(s,i):0.###} kn. Current speed coasts down on subsequent turns.");
    }
    Say("Automatic phase determination complete. Pending judge reviews: "+pending+". No attack dice or ammunition stocks were changed. Review damage-control, forced maneuvers, adjacent casemates and unverified component/magazine data before continuing.");
   }
  }
 }
}
