using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Ironclads {
 [Serializable] public sealed class ShotCheckInput {
  public int barrels,rateOverride,additionalSimilarShips;public bool night,battleSmoke,rangefinder,reaction;
  public int extraModifier;public string extraReason="";
  public bool Valid()=>barrels>=0&&barrels<=512&&rateOverride>=0&&rateOverride<=6&&additionalSimilarShips>=0&&additionalSimilarShips<=41&&extraModifier>=-30&&extraModifier<=30&&extraReason!=null&&extraReason.Length<=500;
 }
 public sealed class ShotCheckResult {
  public float yards,bearing,targetRelative,baseChance,adjustedChance;public int eligibleBarrels,band,rolls,barrelsPerRoll;
  public string aspect,rate,report;public bool prohibited;public readonly List<string> warnings=new List<string>();
 }
 public static class ShotCheck {
  public static readonly string[] Phases={"Plotting","Movement","Planned fire","Detection","Reaction fire","Resolution"};
  // These acknowledgments are a manual rules mirror, never a certificate that
  // every combat rule is implemented. The immutable report saves what was checked.
  public static readonly string[] Checklist={
   "Orders, phase and simultaneous-fire sequence reviewed (§2.2)",
   "Detection and target identity confirmed (§4; reaction eligibility)",
   "Weapon arcs, casemate exceptions and deck obstructions reviewed (§2.1.1.5)",
   "Loading, ammunition, shell date and weapon casualties reviewed (§5.1)",
   "Visibility, illumination, battle smoke and sea state reviewed (§5.1.1; p5-3)",
   "Speed, course changes, rangefinder and target aspect reviewed (§2.4; §5.1.5)",
   "Other ships firing / overconcentration reviewed (§5.1.2)",
   "Line of fire and land elevation reviewed (§5.1.4)",
   "Separate heavy-mount rolls / light-battery aggregation reviewed (§5.1.1–3)",
   "Penetration, component armor, damage and special modifiers adjudicated (§6.1)",
   "Criticals, repair, fire/flooding and due effects reviewed (§6.2)",
   "Manual result entered; inventory and vessel state reconciled"
  };
  public static string Aspect(float relative) {
   float a=Mathf.Abs(Mathf.DeltaAngle(0,relative));return a<=20||a>=160?"Narrow":a<60||a>120?"Quarter":"Broad";
  }
  public static int SpeedAspect(float speed,string aspect) {
   int column=speed<=0?0:speed<=6?1:speed<=12?2:speed<=18?3:4;
   int[][] values={new[]{2,2,1,0,-1},new[]{3,2,1,-1,-2},new[]{3,2,0,-2,-3}};
   return values[aspect=="Narrow"?0:aspect=="Quarter"?1:2][column];
  }
  public static int OwnSpeed(float speed)=>speed>=24?-3:speed>=18?-2:speed>=12?-1:speed<=6?1:0;
  public static int BarrelModifier(int n)=>n>=9?4:n>=7?3:n>=5?2:n>=3?1:0;
  public static int Band(float yards)=>yards<=1000?0:yards<=2500?1:yards<=4500?2:3;
  public static int BaseChance(float caliber,float yards) {
   if(!float.IsFinite(yards)||yards<0||caliber<=0)return -1;
   int interval=Mathf.Max(0,Mathf.CeilToInt(yards/500)-1);
   int[] table=caliber>=201?new[]{30,25,20,18,16,14,12,10,8,6,4,2,1,0}:
    caliber>=101?new[]{30,25,20,18,16,12,10,8,6,4,2,1,0}:
    caliber>=55?new[]{30,20,18,16,14,10,8,6,4,2,1,0}:new[]{25,18,12,8,4,2,1,0};
   return interval<table.Length?table[interval]:0;
  }
  // +Z is the bow; positive relative bearings are starboard. Boundary rays
  // are inclusive. CM bow/quarter counts remain an explicit manual selection.
  public static bool? Bears(string code,float bearing) {
   float a=Mathf.DeltaAngle(0,bearing);
   if(code.Contains('&')) {bool unknown=false;foreach(var term in code.Split('&')){var ok=Bears(term,bearing);if(ok==true)return true;if(!ok.HasValue)unknown=true;}return unknown?(bool?)null:false;}
   switch(code) {
    case "F":return Mathf.Abs(a)<=135;case "A":return Mathf.Abs(a)>=45;
    case "SS":return a>=0;case "PS":return a<=0;
    case "S":return a>=45&&a<=135;case "P":return a<=-45&&a>=-135;
    case "SW":return a>=0&&a<=135;case "PW":return a<=0&&a>=-135;
    case "SA":return a>=45;case "PA":return a<=-45;
    case "SB":return a>=0&&a<=90;case "PB":return a<=0&&a>=-90;
    case "SQ":return a>=90;case "PQ":return a<=-90;
    case "Bow":case "B":return Mathf.Abs(a)<=20;case "Stern":case "St":return Mathf.Abs(a)>=160;
    case "PBeam":return Mathf.Abs(a+90)<.01f;case "SBeam":return Mathf.Abs(a-90)<.01f;
    default:return null;
   }
  }
  public static ShotCheckResult Evaluate(Scenario scenario,int attacker,int target,int groupIndex,ShotCheckInput input) {
   if(!input.Valid()||attacker<0||attacker>=42||target<0||target>=42||groupIndex<0||groupIndex>=PantelleriaCombat.Catalog.ships[attacker].groups.Length)throw new ArgumentException("Invalid shot check.");
   PantelleriaCombat.Ensure(scenario);var fleet=scenario.pantelleria.combat;var definition=PantelleriaCombat.Catalog.ships[attacker];var victim=PantelleriaCombat.Catalog.ships[target];
   var group=definition.groups[groupIndex];var state=fleet.ships[attacker].groups[groupIndex];var weapon=PantelleriaCombat.Weapon(group);
   var own=scenario.ships[attacker];var other=scenario.ships[target];Vector3 delta=other.Position-own.Position;
   var result=new ShotCheckResult{yards=delta.magnitude/.9144f};result.band=Band(result.yards);result.bearing=Mathf.DeltaAngle(own.heading,GunneryTools.Bearing(delta));result.targetRelative=Mathf.DeltaAngle(other.heading,GunneryTools.Bearing(-delta));result.aspect=Aspect(result.targetRelative);
   var report=new StringBuilder();report.AppendLine($"{definition.name} -> {victim.name}; {Phases[fleet.phase]}; turn {scenario.turn}");
   report.AppendLine($"{group.name}; {result.yards:0.0} yd; relative {result.bearing:0.0}°; target {result.aspect} ({result.targetRelative:0.0}°)");
   report.AppendLine(group.source+"; rules §2.1.1.5 / §2.4 / §5.1.1 (printed 5-1–3; PDF 32–34).");
   void Warn(string text)=>result.warnings.Add(text);
   void Stop(string text){result.prohibited=true;Warn(text);}
   if(attacker==target)Stop("Attacker and target are the same vessel.");
   if(PantelleriaDamage.Destroyed(scenario,attacker)||PantelleriaDamage.Destroyed(scenario,target))Stop("A selected vessel is adjudicated sunk.");
   var effects=fleet.automation.vessels[attacker];
   if(effects.lightLoss>0)Warn("Light-battery rating after recorded thirds lost: "+(definition.lightBatteryRating*(3-effects.lightLoss)/3)+"; adjudicate light attacks manually.");
   if(effects.engineeringLoss+effects.nonPenEngineeringLoss>0)Warn("Recorded engineering casualties: maximum-speed potential "+PantelleriaDamage.SpeedCap(scenario,attacker)+" kn; current speed may still be coasting down.");
   if(input.rangefinder&&effects.opticalFit==1)Stop("No working optical rangefinder is recorded; remove the rangefinder bonus or review the vessel fitting.");
   if(scenario.dobTurnSeconds!=180)Warn("Intermediate turn: switch to Tactical Turns for combat (§2.2). This check uses one tactical attack.");
   if(fleet.phase!=2&&fleet.phase!=4)Warn("Not in a fire phase. This is a planning check only.");
   if(input.reaction!=(fleet.phase==4))Warn("Reaction-fire selection differs from the recorded phase; confirm sequence.");
   foreach(int i in Enumerable.Range(0,42).Where(i=>i!=attacker&&i!=target&&!scenario.pantelleria.sunk[i])) {
    var offset=scenario.ships[i].Position-own.Position;
    if(offset.magnitude<delta.magnitude&&Mathf.Abs(Mathf.DeltaAngle(GunneryTools.Bearing(delta),GunneryTools.Bearing(offset)))<=5)Stop("Intervening ship within ±5° blocks line of fire: "+PantelleriaScenario.Ships[i].name+" (§5.1.4).");
   }
   if(group.kind!="gun") {
    if(group.kind=="light")Warn("Light guns resolve as HALF the aggregate light battery per side (§5.1.3), not per inventory item. Whole-ship rating: "+definition.lightBatteryRating+". Light attack math awaits implementation.");
    else {Warn("Torpedo attack resolution is manual (§5.2); tube/stock records are available.");if(fleet.phase==4)Stop("Torpedoes cannot fire in Reaction Fire (§5.2).");if(group.name.Contains("subm")&&own.speed>18)Stop("Submerged tubes cannot fire above 18 kn (§5.2).");}
    report.AppendLine("PARTIAL CHECK: this equipment type needs manual attack resolution.");
   }else {
    bool arcsUnknown=false;
    for(int i=0;i<group.mounts;i++) {
     if(state.disabled[i]||state.readyTurn[i]>scenario.turn)continue;
     var bears=group.arcDistributionVerified?Bears(group.mountArcs[i],result.bearing):(bool?)null;
     if(!bears.HasValue)arcsUnknown=true;
     if(bears==true)result.eligibleBarrels+=group.barrels-state.disabledBarrels[i];
    }
    if(definition.className=="Ruggiero Di Lauria"&&group.caliberMm>400&&(Mathf.Abs(result.bearing)<=20||Mathf.Abs(result.bearing)>=160)){result.eligibleBarrels=0;arcsUnknown=false;}
    int available=PantelleriaCombat.AvailableBarrels(group,state,scenario.turn);
    if(arcsUnknown)Warn("Mount-specific arcs/casemate end coverage unresolved. Enter manually confirmed barrels; automatic bearing count is incomplete.");
    int barrels=input.barrels;
    if(barrels<1)Stop("Select at least one confirmed firing barrel.");
    if(barrels>available)Stop($"Selected {barrels} barrels exceeds {available} available after casualty/reload records.");
    if(!arcsUnknown&&barrels>result.eligibleBarrels)Stop($"Only {result.eligibleBarrels} recorded barrels bear in this direction.");
    if(state.roundsRemaining==-1)Warn("Aggregate ammunition stock unknown; not treated as unlimited.");else if(state.roundsRemaining<barrels)Stop("Known ammunition stock is insufficient for this selection.");
    int shellIndex=-1;if(!string.IsNullOrEmpty(state.selectedShell)&&int.TryParse(state.selectedShell.Split(':')[0],out int parsedShell))shellIndex=parsedShell;
    if(shellIndex>=0&&shellIndex<state.ammunition.Length) {
     int stock=state.ammunition[shellIndex].rounds;if(stock<0)Warn("Selected shell stock is unknown.");else if(stock<barrels)Stop("Selected shell type has insufficient recorded ammunition.");
    }
    result.rate=weapon?.gunType;
    if(input.rateOverride>0){result.rate=new[]{"","Reg","QF","RF","SF","SL1","SL2"}[input.rateOverride];Warn("Gun-rate classification manually overridden for this check.");}
    if(string.IsNullOrEmpty(result.rate)){Warn("Weapon annex/rate identity unlinked. Enter an explicit rate classification to calculate a provisional chance.");result.baseChance=-1;}
    else {
     result.baseChance=BaseChance(group.caliberMm,result.yards);
     bool independent=group.caliberMm>=201||result.rate=="SF"||result.rate.StartsWith("SL");
     result.barrelsPerRoll=independent?Mathf.Min(group.barrels,barrels):barrels;result.rolls=independent?Mathf.CeilToInt(barrels/(float)group.barrels):1;
     int modifier=0;
     void Mod(string label,int value){modifier+=value;report.AppendLine(label+": "+value.ToString("+0;-0;0"));}
     bool illuminated=fleet.ships[target].illuminated;
     if(scenario.dobVisibilityPercent<=20)Mod("Visibility / illumination",illuminated?(input.night?-1:0):-3);
     if(input.battleSmoke)Mod("Battle smoke",-2);
     char size=definition.sizeClass[0];if(definition.className=="Hood")size='C';
     int sea=fleet.seaState;
     if(sea>=6||sea==5&&size!='B')Stop("Sea state / firing-ship size prohibits firing (p5-3); Hood uses its low-freeboard exception.");
     else if(sea>=3)Mod("Sea state",sea==5?-3:sea==4?(size=='B'?-1:size=='C'||size=='D'?-3:-4):(size=='B'?0:size=='C'||size=='D'?-1:-2));
     if(fleet.ships[attacker].flagsReviewed&&!fleet.ships[attacker].underFire)Mod("Not being fired upon",2);
     if(!fleet.ships[attacker].flagsReviewed||!fleet.ships[target].flagsReviewed)Warn("This-turn ship/target conditions are not both reviewed. No unconfirmed 'not under fire' bonus is awarded; review course and illumination flags.");
     Mod("Firing ship speed",OwnSpeed(own.speed));
     if(fleet.ships[attacker].courseChanged||fleet.ships[target].courseChanged)Mod("Course change >10° (confirmed)",-2);
     Mod("Gun-rate class",result.rate=="QF"?2:result.rate=="RF"?4:result.rate=="SF"?-2:0);
     Mod("Barrels in EACH roll",BarrelModifier(result.barrelsPerRoll));
     Mod("Target speed/aspect",SpeedAspect(other.speed,result.aspect));Mod("Target size",victim.sizeClass.StartsWith("B")?1:victim.sizeClass.StartsWith("E")?-1:victim.sizeClass.StartsWith("F")||victim.sizeClass.StartsWith("G")?-2:0);
     if(result.band>=2&&input.additionalSimilarShips>0)Mod("Confirmed overconcentration",-input.additionalSimilarShips);
     if(input.rangefinder){if(!input.night&&result.yards<=4000)Mod("Confirmed optical rangefinder",3);else Warn("Optical rangefinder modifier is unavailable at night or beyond 4,000 yd (§5.1.5).");Warn("Confirm actual rangefinder fit and any same-target battery restriction against annex remarks.");}
     if(input.extraModifier!=0){Mod("Umpire extra modifier",input.extraModifier);if(string.IsNullOrWhiteSpace(input.extraReason))Warn("Explain the additional modifier in the record.");}
     result.adjustedChance=result.baseChance+modifier*2;
     report.AppendLine($"GS 0: base {result.baseChance:0}% + 2 × ({modifier}) = {result.adjustedChance:0}%.");
     report.AppendLine($"{result.rolls} {(independent?"independent mount rolls":"battery roll")}; {result.barrelsPerRoll} barrels per roll; {new[]{"Short","Medium","Long","Extreme"}[result.band]} range.");
     if(result.baseChance<=0)Stop("Outside a valid GS 0 base hit-chance interval.");
     if(result.adjustedChance<=0)Stop("Adjusted hit chance is zero or negative (§5.1.1).");
     if(input.reaction)report.AppendLine(result.rate=="SF"?"Reaction fire: slow-fire exception retains full damage.":result.rate.StartsWith("SL")?"Reaction fire: confirm slow-loading treatment manually before applying damage.":"Reaction fire: halve damage after the appropriate multiplier (§5.1.1).");
     if(result.rate.StartsWith("SL"))Warn("Slow-loading class: confirm whether the SF accuracy/reaction exceptions apply; no SF modifier is inferred from SL alone. Use an explicit reviewed rate override if appropriate. Loading cycle requires manual verification.");
    }
    if(weapon==null)Warn("No verified Annex C shell/penetration/damage link for this weapon; do not substitute by bore alone.");
    else if(weapon.incompleteShells?.Length>0)Warn("Some shell rows have incomplete source extraction; review the original weapon page. Available rows are not a complete certified ammunition list.");
   }
   if(state.selectedShell=="")Warn("Shell type not recorded.");
   if(definition.className=="Italia")Warn("Italia/Lepanto: secondary and tertiary batteries cannot fire with main guns; reconcile all same-turn records.");
   Warn("Detection, tactical orders, land elevation, shell availability/date, component armor, damage, criticals and damage control still require manual review.");
   var dueEffects=fleet.ships.SelectMany((ship,i)=>ship.casualties.Where(c=>c.active&&!string.IsNullOrEmpty(c.nextDueUtc)&&DateTime.Parse(c.nextDueUtc).ToUniversalTime()<=scenario.Date).Select(c=>PantelleriaCombat.Catalog.ships[i].name+": "+c.kind)).ToArray();
   foreach(var due in dueEffects.Take(10))Warn("Casualty effect due for review: "+due);
   if(dueEffects.Length>10)Warn((dueEffects.Length-10)+" additional casualty effects are due; review vessel records.");
   report.AppendLine(result.prohibited?"RULE CONFLICT FOUND — manual adjudication required.":"PARTIAL RULE CHECK — manual adjudication and checklist required.");
   foreach(string warning in result.warnings)report.AppendLine("• "+warning);
   result.report=report.ToString();return result;
  }
 }
}
