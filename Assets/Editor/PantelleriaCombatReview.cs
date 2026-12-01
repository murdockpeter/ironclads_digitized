using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
namespace Ironclads.Editor {
 public static class PantelleriaCombatReview {
  public static void Run() {
   int count=0;void Check(bool ok,string text){if(!ok)throw new Exception("Fleet combat review: "+text);count++;}
   void Reject(Action action,string text){bool rejected=false;try{action();}catch(InvalidDataException){rejected=true;}Check(rejected,text);}
   var cat=PantelleriaCombat.Catalog;PantelleriaCombat.ValidateCatalog(cat);Check(cat.ships.Length==42,"full order of battle");
   for(int i=0;i<42;i++) {
    var ship=cat.ships[i];Check(ship.id=="PANT-"+i.ToString("00")&&ship.name==PantelleriaScenario.Ships[i].name,"stable fleet identity "+i);
    Check(ship.groups.Length>0&&ship.groups.All(g=>!string.IsNullOrEmpty(g.source))&&ship.damageThresholds.Length==6&&ship.componentArmor!=null,"sourced equipment, component and damage data "+i);
    Check(ship.groups.Where(g=>g.kind=="gun").All(g=>g.caliberMm>0),"all gun bores known "+i);
   }
   int Guns(int ship)=>cat.ships[ship].groups.Where(g=>g.kind=="gun").Sum(g=>g.mounts*g.barrels);
   Check(Guns(0)==26&&Guns(24)==20,"Canopus and Bouvet include omitted tertiary batteries");
   Check(Guns(13)==28&&Guns(14)==32&&Guns(15)==32,"annex-specific Re Umberto versus sister light/57-mm fit");
   Check(cat.ships[13].DamageCapacity==366&&cat.ships[14].DamageCapacity==355&&cat.ships[15].DamageCapacity==365,"three distinct Italian DP capacities");
   Check(cat.ships[19].DamageCapacity==366&&cat.ships[20].DamageCapacity==360,"Italia and Lepanto distinct damage capacities");
   Check(cat.ships[16].speedSteps[0]==17&&cat.ships[17].speedSteps[0]==16&&cat.ships[18].speedSteps[0]==16,"Lauria sister speed exception");
   Check(cat.ships[11].groups.Any(g=>g.name.Contains("QF"))&&cat.ships[11].lightBatteryRating==6,"Admiral 1896–97 amendment");
   Check(cat.ships[32].groups.Any(g=>g.name=="340mm/35 Mle 1893")&&!cat.ships[32].groups.Any(g=>g.name.Contains("420mm")),"Terrible 1898 main battery");
   Check(cat.ships[20].groups.All(g=>g.kind!="torpedo")&&cat.ships[19].groups.Count(g=>g.kind=="torpedo")==1,"Italia/Lepanto dated tube removals");
   Check(cat.ships[39].groups[0].name.Contains("1885")&&cat.ships[38].groups[0].name.Contains("1887")&&cat.ships[40].speedSteps[0]==16,"Russian sister exceptions");
   Check(cat.ships[36].gunneryStandard=="0"&&cat.ships[36].annexGunneryStandard=="0*","dated standard overrides later annex value explicitly");
   Check(cat.ships[24].groups.Any(g=>g.weaponId==""&&g.name.Contains("274.4")),"unresolved gun identity is not silently replaced");
   Check(cat.weapons.All(w=>w.shells.All(a=>a.penetration.Length==4&&a.damage.Length==4)),"complete linked shell range cells");
   var state=PantelleriaScenario.Create();Check(state.pantelleria.combat.ships.Length==42,"all vessel states initialized");
   Check(state.pantelleria.combat.ships.All(s=>s.groups.All(g=>g.roundsRemaining==-1&&g.ammunition.All(a=>a.rounds==-1))),"unknown shell stocks are not unlimited or invented");
   PantelleriaCombat.RecordDamageTaken(state,13,92);Check(Mathf.Abs(PantelleriaCombat.DamageTaken(state,13)-92)<.001f&&PantelleriaCombat.ReferenceSpeed(state,13)==14,"DP/percent ledger and speed-track agreement");
   state.pantelleria.combat.ships[13].groups[0].disabled[0]=true;state.pantelleria.combat.ships[13].groups[0].roundsRemaining=12;
   state.pantelleria.combat.ships[13].casualties=new[]{new CombatCasualty{id="test-fire",kind="Fire",component="boat deck",notes="Manual test",severityPercent=4,inflictedUtc=state.utc,nextDueUtc=state.Date.AddMinutes(9).ToString("yyyy-MM-ddTHH:mm:ssZ")}};
   var copy=Scenario.Parse(JsonUtility.ToJson(state));Check(copy.pantelleria.combat.ships[13].groups[0].disabled[0]&&copy.pantelleria.combat.ships[13].groups[0].roundsRemaining==12&&copy.pantelleria.combat.ships[13].casualties[0].severityPercent==4,"weapon/ammo/critical save roundtrip");
   Check(PantelleriaCombat.AvailableBarrels(cat.ships[13].groups[0],copy.pantelleria.combat.ships[13].groups[0],1)==2,"disabled twin mount excludes two barrels");
   copy.pantelleria.combat=null;copy.pantelleria.combatDataVersion=0;copy=Scenario.Parse(JsonUtility.ToJson(copy));Check(copy.pantelleria.combat.ships.Length==42&&Mathf.Abs(PantelleriaCombat.DamageTaken(copy,13)-92)<.001f,"legacy save gains records without losing existing damage");
   copy.pantelleria.combat.ships[0].groups[0].disabledBarrels[0]=3;Reject(()=>Scenario.Parse(JsonUtility.ToJson(copy)),"invalid disabled-barrel count rejected");copy.pantelleria.combat.ships[0].groups[0].disabledBarrels[0]=0;
   copy.pantelleria.combat.ships[0].groups[0].roundsRemaining=-2;Reject(()=>Scenario.Parse(JsonUtility.ToJson(copy)),"invalid ammo sentinel rejected");copy.pantelleria.combat.ships[0].groups[0].roundsRemaining=-1;
   copy.pantelleria.combat.ships[0].casualties=new[]{new CombatCasualty{id="x",kind="Fire",component="x",notes="",inflictedUtc=copy.utc,nextDueUtc="not a date"}};Reject(()=>Scenario.Parse(JsonUtility.ToJson(copy)),"invalid casualty clock rejected");
   Check(ShotCheck.BaseChance(305,500)==30&&ShotCheck.BaseChance(305,500.01f)==25&&ShotCheck.BaseChance(152,6500)==0,"range-table boundaries");
   Check(ShotCheck.BaseChance(305,1400)+2*(-2+1+ShotCheck.SpeedAspect(12,"Broad"))==18,"published Indiana example: 18 percent");
   Check(ShotCheck.BaseChance(47,750)==18&&ShotCheck.Aspect(20)=="Narrow"&&ShotCheck.Aspect(90)=="Broad"&&ShotCheck.Aspect(150)=="Quarter","small-gun table and aspect sectors");
   Check(ShotCheck.Bears("F",135)==true&&ShotCheck.Bears("F",136)==false&&ShotCheck.Bears("A",45)==true&&ShotCheck.Bears("P",-90)==true&&ShotCheck.Bears("P",90)==false,"documented firing arcs");
   Check(ShotCheck.Bears("PS&S",-90)==true&&ShotCheck.Bears("PS&S",90)==true&&ShotCheck.Bears("Casemate",0)==null,"compound and unresolved arcs");
   var game=PantelleriaScenario.Create();game.pantelleria.combat.phase=2;game.pantelleria.combat.seaState=0;game.ships[0].east=game.ships[0].north=0;game.ships[0].heading=0;game.ships[21].east=0;game.ships[21].north=1400*.9144f;game.ships[21].heading=90;
   for(int i=1;i<42;i++)if(i!=21){game.ships[i].east=10000+i*100;game.ships[i].north=-10000;}
   game.ships[0].speed=9;game.ships[21].speed=12;game.pantelleria.combat.ships[0].underFire=true;
   var input=new ShotCheckInput{barrels=2};var report=ShotCheck.Evaluate(game,0,21,0,input);
   Check(report.rolls==1&&report.barrelsPerRoll==2&&report.adjustedChance==18&&!report.prohibited,"live geometry reproduces independent-mount example");
   input.barrels=4;Check(ShotCheck.Evaluate(game,0,21,0,input).prohibited,"off-arc after mounting cannot contribute to forward shot");input.barrels=2;
   game.ships[1].east=0;game.ships[1].north=500;Check(ShotCheck.Evaluate(game,0,21,0,input).warnings.Any(w=>w.Contains("Intervening")),"intervening ship blocks line of fire");game.ships[1].east=10000;
   game.pantelleria.combat.seaState=6;Check(ShotCheck.Evaluate(game,0,21,0,input).prohibited,"sea-state no-fire restriction");game.pantelleria.combat.seaState=0;
   game.pantelleria.combat.ships[0].underFire=false;var unconfirmed=ShotCheck.Evaluate(game,0,21,0,input).adjustedChance;game.pantelleria.combat.ships[0].flagsReviewed=true;Check(ShotCheck.Evaluate(game,0,21,0,input).adjustedChance==unconfirmed+4,"not-under-fire bonus needs explicit flag review");game.pantelleria.combat.ships[0].underFire=true;
   var loaded=game.pantelleria.combat.ships[0].groups[0];loaded.selectedShell="0: AP ";loaded.ammunition[0].rounds=0;Check(ShotCheck.Evaluate(game,0,21,0,input).prohibited,"selected shell stock prevents an unfunded shot");loaded.ammunition[0].rounds=-1;
   string before=JsonUtility.ToJson(game);ShotCheck.Evaluate(game,0,21,0,input);Check(before==JsonUtility.ToJson(game),"rule check is read-only");
   var entry=new CombatAuditEntry{id="audit-1",utc=game.utc,phase="Planned fire",groupId="g00",shell="AP",checkReport=report.report,notes="Manual adjudication",turn=1,attacker=0,target=21,barrels=2,d100=8,manualHits=1,manualDamage=20,acknowledged=new bool[ShotCheck.Checklist.Length],input=input};
   PantelleriaCombat.Append(game,entry);copy=Scenario.Parse(JsonUtility.ToJson(game));Check(copy.pantelleria.combat.ledger.Length==1&&copy.pantelleria.combat.ledger[0].d100==8&&copy.pantelleria.damagePercent[21]==0,"recording manual result does not apply damage");
   int snapshotBytes=Encoding.UTF8.GetByteCount(JsonUtility.ToJson(new TablePacket{type="state",state=JsonUtility.ToJson(game)}));Check(snapshotBytes<DirectTcpTransport.MaxFrame,"fleet state fits network transport");
   Directory.CreateDirectory("Artifacts/Pantelleria/Combat");File.WriteAllText("Artifacts/Pantelleria/Combat/editor-verification.txt",$"PASS: {count} checks; full 42-ship catalogue, dated sister exceptions, independent live state, source gaps, legacy save migration, validation, arc/range/modifier arithmetic and read-only manual checks. Snapshot {snapshotBytes} bytes / {DirectTcpTransport.MaxFrame} transport bytes.");Debug.Log($"COMBAT DATA PASS: {count} checks; snapshot {snapshotBytes} bytes.");
  }
 }
}
