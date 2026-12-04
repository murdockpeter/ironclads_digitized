using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Ironclads
{
    public sealed class PantelleriaObservability : MonoBehaviour
    {
        public MaritimeScene scene;
        public int Observer {get;private set;}=-1;
        public bool Visible {get;private set;}
        public bool OptionalIdentification=true,PriorTacticalContact,BattleSmoke;
        int contextShip=-1;bool menu;Vector2 contextPoint;
        readonly List<LineRenderer> rings=new List<LineRenderer>();readonly List<Material> materials=new List<Material>();
        readonly Color[] colors={new Color(1,.56f,.18f,.8f),new Color(.3f,.75f,1,.9f),new Color(1,.85f,.22f,.9f),new Color(.85f,.45f,1,.9f),new Color(.25f,1,.62f,.9f)};
        readonly float[] radii=new float[5];readonly string[] names=new string[5];
        GUIStyle text,title,button,toggle;Texture2D background;SightingGuide guide;int target=-1;string unavailable="";Vector2 legendScroll;
        Rect Legend=>new Rect(Screen.width-Mathf.Min(370,Screen.width-350)-20,110,Mathf.Min(370,Screen.width-350),Mathf.Min(550,Screen.height-170));
        Rect Menu=>new Rect(Mathf.Clamp(contextPoint.x,Mathf.Min(335,Screen.width-315),Screen.width-315),Mathf.Clamp(Screen.height-contextPoint.y,105,Screen.height-175),305,165);
        public bool MenuOpen=>menu;
        public int DrawnRingCount=>rings.Count(r=>r!=null&&r.gameObject.activeSelf);
        public void CloseMenu(){menu=false;}
        public bool PointerOverUI(Vector2 point)=>scene!=null&&scene.showOverlay&&((menu&&Menu.Contains(new Vector2(point.x,Screen.height-point.y)))||(Visible&&!menu&&Legend.Contains(new Vector2(point.x,Screen.height-point.y))));
        public void OpenMenu(int ship,Vector2 point){if(!scene.scenario.Pantelleria||!scene.showOverlay||ship<0||ship>=42)return;contextShip=ship;contextPoint=point;menu=true;}
        public void Show(int ship){if(!scene.scenario.Pantelleria||ship<0||ship>=42)return;Observer=ship;Visible=true;menu=false;PriorTacticalContact=false;Refresh();}
        public void Hide(){Visible=false;menu=false;foreach(var ring in rings)ring.gameObject.SetActive(false);}
        public void Refresh()
        {
            guide=null;unavailable="";
            if(!Visible||!scene.scenario.Pantelleria||Observer<0)return;
            var s=scene.scenario;int previousTarget=target;target=Enumerable.Range(0,42).Where(i=>PantelleriaScenario.Ships[i].Side!=PantelleriaScenario.Ships[Observer].Side&&!PantelleriaDamage.Destroyed(s,i))
                .OrderBy(i=>(s.ships[i].Position-s.ships[Observer].Position).sqrMagnitude).DefaultIfEmpty(-1).First();
            if(previousTarget!=target)PriorTacticalContact=false;
            if(target<0){unavailable="No opposing afloat targets.";return;}
            try{guide=PantelleriaSightings.Evaluate(s,Observer,target,scene.SunAltitude>0,BattleSmoke);}
            catch(Exception e){unavailable=e.Message;}
        }
        void LateUpdate()
        {
            if(scene==null||scene.seaRoot==null)return;
            if(!scene.scenario.Pantelleria||BreakoutDesk.IsOpen(scene)){Hide();return;}
            if(Visible&&PantelleriaDamage.Destroyed(scene.scenario,Observer)){Hide();return;}
            if(menu&&(!scene.showOverlay||scene.globeMode))menu=false;
            if(!Visible)return;Refresh();
            bool draw=guide!=null&&!scene.globeMode&&scene.OverlayMode<2&&!PantelleriaDamage.Destroyed(scene.scenario,Observer);
            while(rings.Count<5)
            {
                int i=rings.Count;var material=new Material(Shader.Find("Ironclads/Chart"));material.SetColor("_Color",colors[i]);materials.Add(material);
                var ring=WorldBuilder.Line(scene.seaRoot,"Observability guide "+i,new Vector3[257],material,3);ring.gameObject.SetActive(false);rings.Add(ring);
            }
            if(guide!=null)
            {
                radii[0]=guide.heavySmoke?guide.smokeKyd.Max():0;radii[1]=guide.shipKyd.Max();radii[2]=OptionalIdentification?guide.nationalityKyd:0;radii[3]=OptionalIdentification?guide.classKyd:guide.shipKyd[2];radii[4]=guide.shipKyd[4];
                names[0]="Smoke only / outer "+PantelleriaSightings.DetectionChance(radii[0]*1000,guide.smokeKyd)+"% band";names[1]="Ship sighting / outer "+PantelleriaSightings.DetectionChance(radii[1]*1000,guide.shipKyd)+"% band";names[2]="Nationality POSSIBLE / optional D10";
                names[3]=OptionalIdentification?"Class POSSIBLE / optional D10":"Ship detection / 50% band";names[4]="Ship detection / 100% band";
            }
            for(int i=0;i<5;i++)
            {
                rings[i].gameObject.SetActive(draw&&radii[i]>0);if(!draw||radii[i]<=0)continue;
                float radius=radii[i]*914.4f;var points=new Vector3[257];var centre=scene.scenario.ships[Observer].Position+Vector3.up*4;
                for(int j=0;j<=256;j++){float angle=j*Mathf.PI*2/256;points[j]=centre+new Vector3(Mathf.Sin(angle)*radius,0,Mathf.Cos(angle)*radius);}
                rings[i].SetPositions(points);rings[i].startWidth=rings[i].endWidth=Mathf.Max(3,scene.distance*.0012f);
            }
        }
        void Styles()
        {
            if(background!=null)return;background=new Texture2D(1,1);background.SetPixel(0,0,new Color(.025f,.055f,.065f,.97f));background.Apply();
            text=new GUIStyle(GUI.skin.label){fontSize=12,wordWrap=true,normal={textColor=new Color(.82f,.9f,.91f)}};
            title=new GUIStyle(text){fontStyle=FontStyle.Bold,normal={textColor=new Color(1,.75f,.35f)}};
            button=new GUIStyle(GUI.skin.button){fontSize=12,wordWrap=true,padding=new RectOffset(7,7,6,6)};
            toggle=new GUIStyle(GUI.skin.toggle){fontSize=12,wordWrap=true,normal={textColor=Color.white},onNormal={textColor=Color.white}};
        }
        public void FitRings()
        {
            Refresh();if(guide==null)return;
            scene.globeMode=false;scene.target=scene.scenario.ships[Observer].Position;scene.distance=Mathf.Max(3000,(guide.heavySmoke?guide.smokeKyd.Max():guide.shipKyd.Max())*914.4f*3.2f);scene.pitch=65;scene.SetCamera();
        }
        void OnGUI()
        {
            if(scene==null||!scene.scenario.Pantelleria||scene.globeMode||BreakoutDesk.IsOpen(scene))return;Styles();
            if(Visible&&guide!=null&&scene.WorldLabelsVisible)
                for(int i=0;i<5;i++)if(radii[i]>0)
                {
                    float angle=(30+i*35)*Mathf.Deg2Rad;var p=scene.view.WorldToScreenPoint(scene.scenario.ships[Observer].Position+new Vector3(Mathf.Sin(angle),0,Mathf.Cos(angle))*radii[i]*914.4f+Vector3.up*5);
                    if(p.z>0&&p.x>(scene.showOverlay?340:8)&&p.x<Screen.width-210&&p.y>70&&p.y<Screen.height-100){Color old=GUI.color;GUI.color=colors[i];GUI.Label(new Rect(p.x,Screen.height-p.y,220,34),names[i]+" / "+radii[i].ToString("0.#")+" kyd",text);GUI.color=old;}
                }
            if(!scene.showOverlay)return;
            if(menu)
            {
                GUI.DrawTexture(Menu,background);GUILayout.BeginArea(new Rect(Menu.x+10,Menu.y+8,Menu.width-20,Menu.height-16));
                GUILayout.Label("OBSERVABILITY / "+PantelleriaScenario.Ships[contextShip].name,title);
                if(GUILayout.Button("Show sighting / identification rings",button))Show(contextShip);
                if(GUILayout.Button("Hide observability rings",button))Hide();
                if(GUILayout.Button("Close",button))menu=false;GUILayout.EndArea();return;
            }
            if(!Visible)return;
            GUI.DrawTexture(Legend,background);GUILayout.BeginArea(new Rect(Legend.x+12,Legend.y+10,Legend.width-24,Legend.height-20));
            GUILayout.Label("OBSERVABILITY / "+PantelleriaScenario.Ships[Observer].name,title);
            if(guide==null){GUILayout.Label(unavailable,text);if(GUILayout.Button("Hide rings",button))Hide();GUILayout.EndArea();return;}
            legendScroll=GUILayout.BeginScrollView(legendScroll);
            GUILayout.Label("Vs nearest opposing ship: "+PantelleriaScenario.Ships[target].name+" (size B). Daylight / "+guide.visibility+"% table.",text);
            if(GUILayout.Button("Fit observability rings in view",button))FitRings();
            OptionalIdentification=GUILayout.Toggle(OptionalIdentification,"Optional identification rule 4.1.4",toggle);
            PriorTacticalContact=GUILayout.Toggle(PriorTacticalContact,"Ship detected in previous Tactical Turn",toggle);
            BattleSmoke=GUILayout.Toggle(BattleSmoke,"Optional battle-smoke reduction (wind <20 kn)",toggle);
            for(int i=0;i<5;i++)if(radii[i]>0){Color old=GUI.color;GUI.color=colors[i];GUILayout.Label(names[i]+": "+radii[i].ToString("0.#")+" kyd",text);GUI.color=old;}
            float yards=Vector3.Distance(scene.scenario.ships[Observer].Position,scene.scenario.ships[target].Position)/.9144f;
            int chance=PantelleriaSightings.DetectionChance(yards,guide.shipKyd),smoke=guide.heavySmoke?PantelleriaSightings.DetectionChance(yards,guide.smokeKyd):0;
            GUILayout.Label("Current range "+(yards/1000).ToString("0.00")+" kyd: ship "+chance+"%; smoke "+(guide.heavySmoke?smoke+"%":"not established by this guide")+". Hull "+(yards<=19000?"up":"down")+".",text);
            if(OptionalIdentification)
            {
                int nationality=PantelleriaSightings.ClassificationChance(chance,yards<=19000,false,guide.visibility),classification=PantelleriaSightings.ClassificationChance(chance,yards<=19000,true,guide.visibility);
                GUILayout.Label("Conditional D10 chances: nationality "+nationality+"%; class "+classification+"%. "+(PriorTacticalContact?"Prior-contact condition marked by judge.":"Prior Tactical Turn ship contact REQUIRED."),text);
            }
            else GUILayout.Label("Normal rules: class is identified when the ship is spotted.",text);
            GUILayout.Label("Smoke is NOT ship/class identification. Unmodified bands only; cues, coast background and obscuration need judge review. Shared umpire view; no automatic fog of war.",text);
            if(GUILayout.Button("Hide rings",button))Hide();GUILayout.EndScrollView();GUILayout.EndArea();
        }
        void OnDestroy(){foreach(var material in materials)if(material!=null)Destroy(material);if(background!=null)Destroy(background);}
    }
}
