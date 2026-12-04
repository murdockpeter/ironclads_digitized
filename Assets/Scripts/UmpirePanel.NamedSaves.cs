using System;
using System.Globalization;
using System.IO;
using UnityEngine;

namespace Ironclads
{
    public partial class UmpirePanel
    {
        PantelleriaSaveStore namedStore;
        string namedSaveName="Pantelleria setup";
        string[] namedSaveNames;
        Vector2 namedSaveScroll;
        bool namingSave,releaseSaveFocus;
        public bool NamingSave=>scene.scenario.Pantelleria&&scene.showOverlay&&namingSave;
        public void ReleaseSaveNameFocus(){namingSave=false;fleetOrderEditing=false;releaseSaveFocus=true;}
        internal void ResumeSaveFields(string path)
        {
            namedSaveName=Path.GetFileNameWithoutExtension(path);namedSaveNames=null;SyncScenarioFields();
        }
        void NamedSaves()
        {
            bool enabled=GUI.enabled;GUI.enabled=true;
            try
            {
                if(namedStore==null)namedStore=new PantelleriaSaveStore();
                if(namedSaveNames==null)namedSaveNames=namedStore.Names();
                Heading("NAMED SAVED GAMES");Text("Save name");
                GUI.SetNextControlName("PantelleriaSaveName");namedSaveName=GUILayout.TextField(namedSaveName,64,field);
                bool exists=false;try{exists=File.Exists(namedStore.PathFor(namedSaveName));}catch(ArgumentException){}
                if(Button(exists?"Update named save (keep previous backup)":"Save as named game"))
                {
                    namedStore.Save(scene.scenario,namedSaveName);namedSaveName=PantelleriaSaveStore.ValidateName(namedSaveName);namedSaveNames=namedStore.Names();
                    scene.status="Saved game: "+namedSaveName;
                }
                GUI.enabled=ManageTable&&exists;
                if(Button("Load named game"))
                {
                    var loaded=namedStore.Load(namedSaveName);chart.Remember();scene.dawn.SetClickPlacement(false);scene.scenario=loaded;
                    SyncScenarioFields();scene.Overview();scene.status="Loaded game: "+namedSaveName+". Undo restores the previous table.";
                }
                GUI.enabled=true;
                Text("Saved games (newest first). Select a name, then Load. Updating keeps the previous version as .bak.");
                if(namedSaveNames.Length==0)Text("No named saves yet. Your original quick save is still available below.");
                else
                {
                    namedSaveScroll=GUILayout.BeginScrollView(namedSaveScroll,GUILayout.Height(Mathf.Min(180,namedSaveNames.Length*43)));
                    foreach(string name in namedSaveNames)if(Button((string.Equals(name,namedSaveName,StringComparison.OrdinalIgnoreCase)?"> ":"")+name)){namedSaveName=name;ReleaseSaveNameFocus();}
                    GUILayout.EndScrollView();
                }
                if(Button("Refresh saved games"))namedSaveNames=namedStore.Names();
                if(Button("Open saved games folder")){Directory.CreateDirectory(namedStore.DirectoryPath);Application.OpenURL(new Uri(namedStore.DirectoryPath+Path.DirectorySeparatorChar).AbsoluteUri);}
                Heading("ORIGINAL QUICK SAVE");
            }
            catch(Exception e){Error(e);}
            finally {GUI.enabled=enabled;}
        }
    }
}
