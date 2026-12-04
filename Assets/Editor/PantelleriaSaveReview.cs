using System;
using System.IO;
using System.Linq;
using UnityEngine;

namespace Ironclads.Editor
{
    public static class PantelleriaSaveReview
    {
        public static void Run()
        {
            int checks=0;
            void Check(bool ok,string label){checks++;if(!ok)throw new InvalidDataException("Named saves: "+label);}
            void Reject(Action action,string label){bool rejected=false;try{action();}catch(ArgumentException){rejected=true;}catch(InvalidDataException){rejected=true;}Check(rejected,label);}
            string root=Path.GetFullPath(Path.Combine("Artifacts/Pantelleria/NamedSaves/Stores",Guid.NewGuid().ToString("N")));
            var store=new PantelleriaSaveStore(root);var state=PantelleriaScenario.Create();string initial=JsonUtility.ToJson(state);
            Check(store.Names().Length==0,"missing directory is an empty list");
            foreach(string invalid in new[]{""," ","../escape","C:\\elsewhere","with.dot","CON","com1","LPT9","bad/name","line\nbreak",new string('a',65)})
                Reject(()=>store.PathFor(invalid),"reject filename "+invalid);
            Check(store.PathFor("  Match One setup  ")==Path.Combine(root,"Match One setup.json"),"trim name and retain spaces");
            store.Save(state,"Match One setup");string originalFile=File.ReadAllText(store.PathFor("Match One setup"));
            Check(JsonUtility.ToJson(store.Load("Match One setup"))==initial,"all 42 ships, orders and combat state roundtrip");
            state.ships[10].east+=123;state.turn++;state.utc=state.Date.AddMinutes(3).ToString("yyyy-MM-ddTHH:mm:ssZ");state.pantelleria.divisionOrders[4]="Hold the line";
            string next=JsonUtility.ToJson(state);store.Save(state,"Turn 02 - Hood repositioned");
            Check(JsonUtility.ToJson(store.Load("Match One setup"))==initial&&JsonUtility.ToJson(store.Load("Turn 02 - Hood repositioned"))==next,"two independently named games");
            store.Save(state,"Match One setup");
            Check(File.ReadAllText(store.PathFor("Match One setup")+".bak")==originalFile,"overwrite preserves exact previous bytes");
            string secondFile=File.ReadAllText(store.PathFor("Match One setup"));state.ships[10].north+=55;store.Save(state,"Match One setup");
            Check(File.ReadAllText(store.PathFor("Match One setup")+".bak")==secondFile,"repeated overwrite refreshes previous backup");
            Check(store.Names().Length==2&&!store.Names().Any(n=>n.Contains(".bak")),"list excludes backups");
            Check(Directory.GetFiles(root,"*.tmp-*").Length==0,"no temporary save files remain");
            File.SetLastWriteTimeUtc(store.PathFor("Turn 02 - Hood repositioned"),DateTime.UtcNow.AddMinutes(1));
            Check(store.Names()[0]=="Turn 02 - Hood repositioned","list sorts newest first");
            store.Save(state,"Équipe 1 (setup)");Check(store.Names().Contains("Équipe 1 (setup)"),"Unicode and parentheses supported");
            string current=File.ReadAllText(store.PathFor("Match One setup"));
            Reject(()=>store.Save(new Scenario(),"Match One setup"),"another module cannot overwrite a fleet save");
            Check(File.ReadAllText(store.PathFor("Match One setup"))==current,"rejected save leaves original intact");
            File.WriteAllText(store.PathFor("Other module"),JsonUtility.ToJson(new Scenario()));
            Reject(()=>store.Load("Other module"),"load rejects another module");
            File.WriteAllText(store.PathFor("Corrupt"),"{");Reject(()=>store.Load("Corrupt"),"load rejects corrupt JSON");
            var invalidState=Scenario.Parse(initial);invalidState.ships[0].east=float.NaN;
            Reject(()=>store.Save(invalidState,"Match One setup"),"invalid coordinates cannot replace a save");
            Check(File.ReadAllText(store.PathFor("Match One setup"))==current,"validation failure leaves existing file intact");
            Check(state.TableSavePath.EndsWith("pantelleria-1901.json"),"original quick-save path remains compatible");
            var resumeStore=new PantelleriaSaveStore(Path.Combine(root,"Resume"));
            string quick=Path.Combine(root,"legacy-quick.json");
            Check(resumeStore.LatestPath(quick)==null&&resumeStore.LoadLatest(out string emptyPath,quick)==null&&emptyPath==null,"no saves is a safe empty result");
            resumeStore.Save(state,"Named checkpoint");string named=resumeStore.PathFor("Named checkpoint");
            Check(resumeStore.LatestPath(quick)==named,"named save resumes when no quick save exists");
            File.WriteAllText(quick,initial);File.SetLastWriteTimeUtc(quick,DateTime.UtcNow.AddMinutes(1));
            Check(resumeStore.LatestPath(quick)==quick&&JsonUtility.ToJson(resumeStore.LoadLatest(out string quickPath,quick))==initial&&quickPath==quick,"newer original quick save wins and loads");
            File.SetLastWriteTimeUtc(named,DateTime.UtcNow.AddMinutes(2));string namedBytes=File.ReadAllText(named);DateTime namedTime=File.GetLastWriteTimeUtc(named);
            Check(resumeStore.LatestPath(quick)==named&&JsonUtility.ToJson(resumeStore.LoadLatest(out string namedPath,quick))==JsonUtility.ToJson(state)&&namedPath==named,"newer named save wins and loads");
            Check(File.ReadAllText(named)==namedBytes&&File.GetLastWriteTimeUtc(named)==namedTime,"resume leaves save bytes and timestamp unchanged");
            File.WriteAllText(named+".bak",initial);File.SetLastWriteTimeUtc(named+".bak",DateTime.UtcNow.AddYears(1));
            File.WriteAllText(named+".tmp-test",initial);File.SetLastWriteTimeUtc(named+".tmp-test",DateTime.UtcNow.AddYears(1));
            Check(resumeStore.LatestPath(quick)==named,"newer backup and temporary files are ignored");
            File.WriteAllText(named,"{");File.SetLastWriteTimeUtc(named,DateTime.UtcNow.AddMinutes(2));
            Reject(()=>resumeStore.LoadLatest(out string ignored,quick),"a damaged newest save is reported rather than silently loading an older game");
            string report="PASS: "+checks+" named-save checks; isolated store "+root;
            Directory.CreateDirectory("Artifacts/Pantelleria/NamedSaves");File.WriteAllText("Artifacts/Pantelleria/NamedSaves/editor-verification.txt",report);Debug.Log(report);
        }
    }
}
