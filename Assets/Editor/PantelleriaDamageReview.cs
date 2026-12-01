using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Ironclads.Editor {
 public static class PantelleriaDamageReview {
  public static void Run() {
   int count=0;
   void Check(bool ok,string message){count++;if(!ok)throw new InvalidDataException("Automatic damage review: "+message);}
   void Reject(Action action,string message){bool rejected=false;try{action();}catch(InvalidDataException){rejected=true;}Check(rejected,message);}
   Scenario Game(){var s=PantelleriaScenario.Create();s.pantelleria.combat.automation.enabled=true;s.pantelleria.combat.phase=2;foreach(var v in s.pantelleria.combat.automation.vessels){v.opticalFit=1;v.ageBand=1;}return s;}
   DamageHit Manual(int target,float dp)=>new DamageHit{attacker=target==0?21:0,target=target,kind=1,manualDamage=dp,judgeConfirmed=true,label="Reference test"};
   Check(!PantelleriaScenario.Create().pantelleria.combat.automation.enabled,"assistance defaults off");
   float[] ratios={.09f,.10f,.20f,.30f,.40f,.50f,.60f,.70f,.80f,.90f,1,1.2f,1.4f,1.6f,1.8f,2,2.2f,2.4f,2.6f,2.8f,3};
   for(int row=0;row<ratios.Length;row++)for(int d6=1;d6<=6;d6++)Check(PantelleriaDamage.CriticalCount(ratios[row],d6)==Mathf.Max(0,d6+row-5),"printed critical-count table row "+row+" / D6 "+d6);
   Check(PantelleriaDamage.CriticalCount(.1999f,6)==2,"critical ratio rounds down");
   Check(PantelleriaDamage.EffectivePenetration(20,"AP",true)==15&&PantelleriaDamage.EffectivePenetration(20,"SAP",true)==15&&PantelleriaDamage.EffectivePenetration(20,"APC",true)==20&&PantelleriaDamage.EffectivePenetration(20,"CPC",true)==10&&PantelleriaDamage.EffectivePenetration(20,"APp",true)==10,"face-hardened shell-family reductions");
   Check(PantelleriaDamage.DamageMultiplier(4,0)==2&&PantelleriaDamage.DamageMultiplier(4,2)==1&&PantelleriaDamage.DamageMultiplier(10,3)==3,"short and long gun damage multipliers");
   var canopus=PantelleriaCombat.Catalog.ships[0];Check(PantelleriaDamage.WeaponArmorComponent(canopus,"tertiary",canopus.groups.First(g=>g.name.StartsWith("12pdr")))=="12-pdr","12-pounder component armor uses source exception rather than belt");
   Check(PantelleriaDamage.WeaponArmorComponent(canopus,"secondary",canopus.groups.First(g=>g.name.StartsWith("6in")))=="6-in casemate","inch-designated secondary armor exception");
   for(int pen=5;pen<=25;pen+=10)Check(PantelleriaDamage.OptionalPenetrationThreshold(pen,pen)==5,"equal optional penetration is 50 percent");
   Check(PantelleriaDamage.OptionalPenetrationThreshold(20,23)==1&&PantelleriaDamage.OptionalPenetrationThreshold(15,18)==0&&PantelleriaDamage.OptionalPenetrationThreshold(8,6)==10,"optional penetration extreme columns");
   for(int roll=1;roll<=100;roll++){Check(!string.IsNullOrEmpty(PantelleriaDamage.CriticalCode(roll,true)),"penetrating D100 coverage "+roll);Check(!string.IsNullOrEmpty(PantelleriaDamage.CriticalCode(roll,false)),"nonpenetrating D100 coverage "+roll);Check(!string.IsNullOrEmpty(PantelleriaDamage.CriticalCode(roll,true,true)),"underwater D100 coverage "+roll);}
   Check(Enumerable.Range(1,100).Count(r=>PantelleriaDamage.CriticalCode(r,true)=="engineering")==30&&Enumerable.Range(1,100).Count(r=>PantelleriaDamage.CriticalCode(r,true)=="fire")==12,"printed engineering/fire interval sizes");
   Check(PantelleriaDamage.CriticalCode(9,true)=="mainMagazine"&&PantelleriaDamage.CriticalCode(9,false)=="mainTemporary"&&PantelleriaDamage.CriticalCode(24,false)=="tertiary"&&PantelleriaDamage.CriticalCode(55,false)=="stacks"&&PantelleriaDamage.CriticalCode(100,false)=="rudderTemporary","printed critical boundary effects");
   var off=PantelleriaScenario.Create();Reject(()=>PantelleriaDamage.Queue(off,Manual(21,1)),"queue blocked while off");
   var s=Game();Reject(()=>PantelleriaDamage.Preview(s,1),"empty preview rejected");
   PantelleriaDamage.Queue(s,Manual(21,1));string before=JsonUtility.ToJson(s);var preview=PantelleriaDamage.Preview(s,1);
   Check(before==JsonUtility.ToJson(s),"preview leaves table, damage and queue untouched");
   var repeated=PantelleriaDamage.Preview(s,1);Check(preview.report==repeated.report&&JsonUtility.ToJson(new DamageHistory{dice=preview.dice})==JsonUtility.ToJson(new DamageHistory{dice=repeated.dice}),"same seed yields identical report and dice");
   var next=PantelleriaDamage.Apply(s,preview);Check(Mathf.Abs(PantelleriaCombat.DamageTaken(next,21)-1)<.001f&&next.pantelleria.combat.automation.queue.Length==0&&next.pantelleria.combat.automation.history.Length==1,"apply commits DP, clears queue and saves audit");
   Check(next.pantelleria.combat.ships[0].groups[0].roundsRemaining==-1,"confirmed hits do not consume unknown attack expenditure");
   Reject(()=>PantelleriaDamage.Apply(next,preview),"double apply rejected");s.ships[0].heading+=1;Reject(()=>PantelleriaDamage.Apply(s,preview),"stale geometry rejects preview");s=Game();PantelleriaDamage.Queue(s,Manual(21,1));s.pantelleria.combat.phase=4;Reject(()=>PantelleriaDamage.Preview(s,1),"phase-stale queue rejected");
   s=Game();PantelleriaDamage.Queue(s,Manual(0,PantelleriaCombat.Catalog.ships[0].DamageCapacity));PantelleriaDamage.Queue(s,Manual(21,PantelleriaCombat.Catalog.ships[21].DamageCapacity));preview=PantelleriaDamage.Preview(s,19);next=PantelleriaDamage.Apply(s,preview);
   Check(next.pantelleria.combat.automation.vessels[0].destroyed&&next.pantelleria.combat.automation.vessels[21].destroyed,"mutual fatal hits resolve simultaneously");
   Check(!next.pantelleria.sunk[0]&&!next.pantelleria.sunk[21]&&preview.dice.Count(d=>d.sides==10)==2,"DP exhaustion leaves navigation hulks with D10 x 3-turn sinking delays");
   next.utc=next.Date.AddMinutes(100).ToString("yyyy-MM-ddTHH:mm:ssZ");PantelleriaDamage.AdvanceClock(next);Check(next.pantelleria.sunk[0]&&next.pantelleria.sunk[21],"destroyed hulks eventually sink");
   s=Game();s.pantelleria.combat.automation.vessels[0].engineeringLoss=1;Check(PantelleriaDamage.SpeedCap(s,0)==14,"engineering casualty reduces speed potential");float speed=s.ships[0].speed;PantelleriaDamage.AdvanceClock(s);Check(s.ships[0].speed==Mathf.Max(14,speed-3),"damage coasting uses half Fast B deceleration");
   s=Game();s.pantelleria.combat.automation.vessels[0].nonPenEngineeringLoss=2;Check(PantelleriaDamage.SpeedCap(s,0)==9,"two nonpenetrating engineering steps");
   var hit=new DamageHit{attacker=0,target=21,group=0,shell=0,barrels=2,successes=1,yards=800,judgeConfirmed=true};s=Game();PantelleriaDamage.Queue(s,hit);preview=PantelleriaDamage.Preview(s,1);Check(preview.report.Contains("effective Pen")&&preview.report.Contains("raw"),"linked shells produce inspectable penetration and damage calculations");
   s=Game();hit=JsonUtility.FromJson<DamageHit>(JsonUtility.ToJson(hit));hit.armorOverride=100;PantelleriaDamage.Queue(s,hit);preview=PantelleriaDamage.Preview(s,1);Check(preview.report.Contains("non-penetrating x0.5"),"failed armor penetration halves DP");
   s=Game();hit=JsonUtility.FromJson<DamageHit>(JsonUtility.ToJson(hit));hit.armorOverride=1;PantelleriaDamage.Queue(s,hit);preview=PantelleriaDamage.Preview(s,1);Check(preview.report.Contains("through-shot x0.1"),"thin armor through-shot reduces DP to one tenth");
   s=Game();s.pantelleria.combat.phase=5;s.pantelleria.combat.ships[0].casualties=new[]{new CombatCasualty{id="due",kind="Fire",component="",notes="Judge damage control complete",inflictedUtc=s.utc,nextDueUtc=s.utc,automatic=true,effectCode="fire",severityPercent=1}};preview=PantelleriaDamage.Preview(s,1,false,true);next=PantelleriaDamage.Apply(s,preview);Check(Mathf.Abs(PantelleriaCombat.DamageTaken(next,0)-PantelleriaCombat.Catalog.ships[0].DamageCapacity*.01f)<.001f,"due fire DP calculated from original capacity");Check(next.pantelleria.combat.ships[0].casualties[0].nextDueUtc==s.Date.AddMinutes(30).ToString("yyyy-MM-ddTHH:mm:ssZ"),"ongoing damage schedule advances once");Reject(()=>PantelleriaDamage.Preview(next,1,false,true),"due fire cannot be applied twice at same clock");
   s.pantelleria.combat.ships[0].casualties[0].active=false;Reject(()=>PantelleriaDamage.Preview(s,1,false,true),"repaired casualty does no ongoing damage");
   s=Game();s.pantelleria.combat.phase=1;var underwater=Manual(21,5);underwater.kind=2;underwater.narrow=true;underwater.stern=true;PantelleriaDamage.Queue(s,underwater);preview=PantelleriaDamage.Preview(s,1);next=PantelleriaDamage.Apply(s,preview);Check(next.pantelleria.combat.ships[21].casualties.Any(c=>c.effectCode=="flood")&&preview.report.Contains("2.5 DP"),"underwater narrow damage and immediate flooding");
   var legacy=Game();legacy.pantelleria.combat.damageVersion=0;legacy.pantelleria.combat.automation=null;legacy=Scenario.Parse(JsonUtility.ToJson(legacy));Check(!legacy.pantelleria.combat.automation.enabled&&legacy.pantelleria.combat.automation.vessels.Length==42,"old saves gain disabled optional automation");
   next=Scenario.Parse(JsonUtility.ToJson(next));Check(next.pantelleria.combat.automation.history[0].dice.Length>0,"dice survive validated save roundtrip");
   next.pantelleria.combat.automation.vessels[0].engineeringLoss=-1;Reject(()=>Scenario.Parse(JsonUtility.ToJson(next)),"invalid effect state rejected");
   // A deterministic sample exercises the whole expanded table without forcing a particular result in production.
   int totalCrits=0,magazines=0,reviewItems=0;for(int seed=1;seed<=45;seed++) {s=Game();for(int i=0;i<42;i++){s.ships[i].east=-18000+i*850;s.ships[i].north=0;}PantelleriaDamage.Queue(s,Manual(21,PantelleriaCombat.Catalog.ships[21].DamageCapacity/3));preview=PantelleriaDamage.Preview(s,seed);next=PantelleriaDamage.Apply(s,preview);totalCrits+=preview.dice.Count(d=>d.sides==100);magazines+=next.pantelleria.sunk[21]?1:0;reviewItems+=preview.pending;Check(Encoding.UTF8.GetByteCount(JsonUtility.ToJson(new TablePacket{type="state",state=preview.afterJson}))<DirectTcpTransport.MaxFrame,"resolved state fits real network frame seed "+seed);}
   Check(totalCrits>100&&magazines>0&&reviewItems>0,"sample includes secondary chains, magazine sinking and unresolved source reviews");
   s=Game();for(int i=0;i<42;i++)PantelleriaDamage.Queue(s,Manual(i,1));preview=PantelleriaDamage.Preview(s,1);next=PantelleriaDamage.Apply(s,preview);Check(Enumerable.Range(0,42).All(i=>PantelleriaCombat.DamageTaken(next,i)>.99f),"entire OOB receives phase damage together");
   s=Game();s.pantelleria.combat.ships[21].casualties=Enumerable.Range(0,128).Select(i=>new CombatCasualty{id="existing-"+i,kind="Other",component="",notes="Capacity test",inflictedUtc=s.utc,nextDueUtc=""}).ToArray();PantelleriaDamage.Queue(s,Manual(21,100));before=JsonUtility.ToJson(s);bool capacityBlocked=false;for(int seed=1;seed<=12&&!capacityBlocked;seed++)try{PantelleriaDamage.Preview(s,seed);}catch(InvalidDataException){capacityBlocked=true;}Check(capacityBlocked&&before==JsonUtility.ToJson(s),"record-budget failure rolls back the entire proposed resolution");
   Directory.CreateDirectory("Artifacts/Pantelleria/AutoDamage");File.WriteAllText("Artifacts/Pantelleria/AutoDamage/editor-verification.txt",$"PASS: {count} checks. Rule table boundaries, seed repeatability, read-only previews, atomic/double/stale apply protection, simultaneous fatal fire, sinking/coasting, linked armor/through-shot, ongoing effects, underwater packets, legacy/save validation, {totalCrits} sampled critical rolls, {magazines} immediate magazine sinkings and network-frame budgets.");Debug.Log($"AUTO DAMAGE PASS: {count} checks.");
  }
 }
}
