using System;
using System.Globalization;
using System.Linq;
using UnityEngine;

namespace Ironclads
{
    public partial class UmpirePanel
    {
        bool fleetShowAll,fleetAdvanced,fleetOrderEditing;
        readonly string[] fleetCourses=new string[42],fleetSpeeds=new string[42];
        readonly bool[] fleetInvalid=new bool[42];
        Scenario fleetDraftScenario;
        public bool EditingTableText=>NamingSave||(scene.scenario.Pantelleria&&scene.showOverlay&&fleetOrderEditing);
        void SyncFleetDrafts()
        {
            if(fleetDraftScenario==scene.scenario)return;
            // Keep a captain's in-progress text through same-turn network
            // snapshots; host loads, Undo and completed turns refresh the fields.
            if(fleetOrderEditing&&scene.network!=null&&scene.network.Active&&!scene.network.CanManage&&fleetDraftScenario!=null&&fleetDraftScenario.turn==scene.scenario.turn)return;
            fleetDraftScenario=scene.scenario;
            for(int i=0;i<42;i++){fleetCourses[i]=null;fleetSpeeds[i]=null;fleetInvalid[i]=false;}
        }
        void ClearDivisionDrafts()
        {
            foreach(int i in PantelleriaScenario.Members(pantDivision)){fleetInvalid[i]=false;fleetCourses[i]=null;fleetSpeeds[i]=null;}
        }
        void PantFleetTurnControls()
        {
            SyncFleetDrafts();
            int invalid=Array.FindIndex(fleetInvalid,b=>b);
            Heading("ALL FLEETS / MOVE + ADVANCE CLOCK");
            GUILayout.Label("One click applies all plotted orders and moves both sides.",small);
            GUI.enabled=ManageTable&&invalid<0;
            GUILayout.BeginHorizontal();
            if(Button("Move ALL ships\n3 minutes"))RunFleetTurn(180);
            if(Button("Move ALL ships\n30 minutes"))RunFleetTurn(1800);
            GUILayout.EndHorizontal();
            GUI.enabled=ManageTable;if(Button("Undo last table action")){chart.Undo();ReleaseSaveNameFocus();fleetDraftScenario=null;SyncScenarioFields();}
            GUI.enabled=true;
            if(invalid>=0)GUILayout.Label("Check course / speed for "+PantelleriaScenario.Ships[invalid].name+" below.",small);
        }
        void RunFleetTurn(int seconds)
        {
            if(!scene.dawn.AdvanceFleet(seconds))return;
            ReleaseSaveNameFocus();fleetDraftScenario=null;SyncScenarioFields();
        }
        void PantFleetOrderEditor()
        {
            SyncFleetDrafts();Heading("NEXT FLEET MOVE / PLOTTED ORDERS");
            fleetShowAll=GUILayout.Toggle(fleetShowAll,"Show all 42 ships' orders",toggle);
            GUILayout.Label("Course 0–359.9° true; knots; R = astern. Edits stage the next fleet move; save the game to keep them.",small);
            GUILayout.BeginHorizontal();GUILayout.Label("Ship",small,GUILayout.Width(100));GUILayout.Label("Course",small,GUILayout.Width(62));GUILayout.Label("Knots",small,GUILayout.Width(54));GUILayout.Label("R",small,GUILayout.Width(30));GUILayout.EndHorizontal();
            int[] indices=fleetShowAll?Enumerable.Range(0,42).ToArray():PantelleriaScenario.Members(pantDivision);
            int nation=-1;
            foreach(int i in indices)
            {
                var ship=scene.scenario.ships[i];bool destroyed=PantelleriaDamage.Destroyed(scene.scenario,i);
                if(fleetShowAll&&nation!=PantelleriaScenario.Ships[i].nation){nation=PantelleriaScenario.Ships[i].nation;Heading(PantelleriaScenario.Nations[nation]);}
                string courseName="FleetOrderCourse"+i,speedName="FleetOrderSpeed"+i,focus=GUI.GetNameOfFocusedControl();
                if(fleetCourses[i]==null||(!fleetInvalid[i]&&focus!=courseName))fleetCourses[i]=ship.dobOrderedHeading.ToString("R",CultureInfo.InvariantCulture);
                if(fleetSpeeds[i]==null||(!fleetInvalid[i]&&focus!=speedName))fleetSpeeds[i]=ship.orderedSpeed.ToString("R",CultureInfo.InvariantCulture);
                string oldCourse=fleetCourses[i],oldSpeed=fleetSpeeds[i];bool astern=ship.orderedAstern;
                GUI.enabled=!destroyed&&(ManageTable||scene.dawn.Own(i));Color previous=GUI.color;if(fleetInvalid[i])GUI.color=new Color(1,.55f,.5f);
                GUILayout.BeginHorizontal();GUILayout.Label(ship.name+(destroyed?" [OUT]":""),small,GUILayout.Width(100));
                GUI.SetNextControlName(courseName);fleetCourses[i]=GUILayout.TextField(fleetCourses[i],12,field,GUILayout.Width(62));
                GUI.SetNextControlName(speedName);fleetSpeeds[i]=GUILayout.TextField(fleetSpeeds[i],12,field,GUILayout.Width(54));
                bool reverse=GUILayout.Toggle(astern,"",toggle,GUILayout.Width(30));GUILayout.EndHorizontal();GUI.color=previous;GUI.enabled=true;
                bool valid=float.TryParse(fleetCourses[i],NumberStyles.Float,CultureInfo.InvariantCulture,out float course)&&float.IsFinite(course)&&course>=0&&course<360;
                valid &= float.TryParse(fleetSpeeds[i],NumberStyles.Float,CultureInfo.InvariantCulture,out float speed)&&float.IsFinite(speed)&&speed>=0&&speed<=35;
                fleetInvalid[i]=!destroyed&&!valid;
                if(!destroyed&&valid&&(oldCourse!=fleetCourses[i]||oldSpeed!=fleetSpeeds[i]||astern!=reverse))
                    scene.dawn.SetFleetOrder(i,course,speed,reverse);
            }
        }
    }
}
