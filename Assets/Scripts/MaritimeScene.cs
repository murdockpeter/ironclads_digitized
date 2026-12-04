using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ironclads
{
    public class MaritimeScene : MonoBehaviour
    {
        public Scenario scenario = new Scenario();
        public Camera view;
        public Transform[] vessels = new Transform[2];
        public Transform seaRoot, globeRoot, globe, marker;
        public Material oceanMaterial, skyMaterial;
        public Light sun;
        public bool globeMode, animateTime, showOverlay = true, soundEnabled = true;
        bool hideWorldText;
        public int OverlayMode=>showOverlay?0:hideWorldText?2:1;
        public bool WorldLabelsVisible=>showOverlay||!hideWorldText;
        public float NorthScreenAngle=>Mathf.Atan2(Vector3.Dot(Vector3.forward,view.transform.right),Vector3.Dot(Vector3.forward,view.transform.up))*Mathf.Rad2Deg;
        public void OrientNorth()
        {
            globeMode=false;yaw=0;SetCamera();
            status="North-up view. Location, zoom and tilt retained.";
        }
        public void CycleOverlayMode()
        {
            if(showOverlay){showOverlay=false;hideWorldText=false;}
            else if(!hideWorldText)hideWorldText=true;
            else {showOverlay=true;hideWorldText=false;}
        }
        public float seaVolume=1;
        public int selected;
        public MultiplayerSession network;
        public PantelleriaObservability observability;
        Vector2 rightPress;bool rightPressed,rightDragged;
        public Vector3 target = new Vector3(0,6,50);
        public float yaw = -40, pitch = 22, distance = 350;
        public float globeYaw = -8, globePitch = 43, globeDistance = 325;
        public string status = "Scenario ready. You have the conn.";
        public float SunAltitude {get; private set;}
        public ParticleSystem rain;
        AudioSource ambience;
        public void SetSeaAudio(bool enabled,float volume)
        {
            soundEnabled=enabled;seaVolume=Mathf.Clamp01(volume);UpdateSeaAudio();
            if(Application.isPlaying){PlayerPrefs.SetInt("SeaAudio.Enabled",enabled?1:0);PlayerPrefs.SetFloat("SeaAudio.Volume",seaVolume);PlayerPrefs.Save();}
        }
        void UpdateSeaAudio(){if(ambience!=null)ambience.volume=soundEnabled&&!globeMode?Mathf.Clamp01(.28f+scenario.windKnots*.007f)*seaVolume:0;}
        GameObject nearOcean;
        public MeshFilter NearOceanSurface=>nearOcean.GetComponent<MeshFilter>();
        Transform farOcean;
        bool initialized;
        string fleetId;
        public bool suppliedMonitor,suppliedVirginia;
        public void SelectSuppliedModels(bool monitor,bool virginia){suppliedMonitor=monitor&&SuppliedShips.Available(true);suppliedVirginia=virginia&&SuppliedShips.Available(false);UpdateWorld();status="Local ship appearance updated; table positions and orders retained.";}
        public void SelectCanopusModel(bool prototype,bool persist=true)
        {
            PantelleriaModels.SelectCanopus(prototype,persist);if(!scenario.Pantelleria)return;
            GetComponent<BatteryEffects>()?.Clear();GetComponent<EngineExhaust>()?.ResetFunnels();dawn?.ResetEffects();
            var old=vessels[0];old.gameObject.SetActive(false);if(Application.isPlaying)Destroy(old.gameObject);else DestroyImmediate(old.gameObject);
            vessels[0]=Shipwright.CreatePantelleriaShip(0).transform;vessels[0].SetParent(seaRoot,false);UpdateWorld();
            status=prototype?"Canopus replacement prototype selected.":"Canopus previous model selected.";
        }
        public void SelectBouvetModel(bool prototype,bool persist=true) {
            PantelleriaModels.SelectBouvet(prototype,persist);if(!scenario.Pantelleria)return;
            GetComponent<BatteryEffects>()?.Clear();GetComponent<EngineExhaust>()?.ResetFunnels();dawn?.ResetEffects();
            var old=vessels[24];old.gameObject.SetActive(false);if(Application.isPlaying)Destroy(old.gameObject);else DestroyImmediate(old.gameObject);
            vessels[24]=Shipwright.CreatePantelleriaShip(24).transform;vessels[24].SetParent(seaRoot,false);UpdateWorld();status=prototype?"Bouvet replacement prototype selected.":"Bouvet previous model selected.";
        }
        public void SelectReUmbertoModel(bool prototype,bool persist=true) {
            PantelleriaModels.SelectReUmberto(prototype,persist);if(!scenario.Pantelleria)return;
            GetComponent<BatteryEffects>()?.Clear();GetComponent<EngineExhaust>()?.ResetFunnels();dawn?.ResetEffects();
            var old=vessels[13];old.gameObject.SetActive(false);if(Application.isPlaying)Destroy(old.gameObject);else DestroyImmediate(old.gameObject);
            vessels[13]=Shipwright.CreatePantelleriaShip(13).transform;vessels[13].SetParent(seaRoot,false);UpdateWorld();status=prototype?"Re Umberto researched replacement selected.":"Re Umberto previous model selected.";
        }
        public void SelectStLouisModel(bool prototype,bool persist=true) {
            PantelleriaModels.SelectStLouis(prototype,persist);if(!scenario.Pantelleria)return;
            GetComponent<BatteryEffects>()?.Clear();GetComponent<EngineExhaust>()?.ResetFunnels();dawn?.ResetEffects();
            var old=vessels[21];old.gameObject.SetActive(false);if(Application.isPlaying)Destroy(old.gameObject);else DestroyImmediate(old.gameObject);
            vessels[21]=Shipwright.CreatePantelleriaShip(21).transform;vessels[21].SetParent(seaRoot,false);UpdateWorld();status=prototype?"St. Louis researched replacement selected.":"St. Louis previous model selected.";
        }
        Transform monitorTurret;
        public HamptonTerrain terrain;
        public HamptonSupport support;
        public PantelleriaCoast pantelleriaCoast;
        public PantelleriaWash pantelleriaWash;
        public Transform Vessel(int i)=>scenario.Hampton&&i==2?support?.minnesota:scenario.Hampton&&i==3?support?.patrickHenry:vessels[i];
        public CloseActionTable closeAction;
        public void StartCloseAction(int variant=0){if(network!=null&&!network.CanManage)return;GetComponent<RuleChart>()?.Remember();scenario=CloseActionScenario.Create(variant);selected=0;animateTime=false;if(closeAction==null){closeAction=gameObject.AddComponent<CloseActionTable>();closeAction.scene=this;}closeAction.Bind(true);Overview();status="Close Action / Nelson vs Brueys: review scattering and opening sail before plotting.";}
        public DawnNavalTable dawn;
        public void StartPantelleria(){if(network!=null&&!network.CanManage)return;GetComponent<RuleChart>()?.Remember();scenario=PantelleriaScenario.Create();selected=0;animateTime=false;Overview();dawn.measure=false;status="Pantelleria / 14 February 1901 / fictional 42-battleship fleet action. Review the editable division-column preset and 15-knot opening.";}
        public void StartUlsan(){if(network!=null&&!network.CanManage)return;GetComponent<RuleChart>()?.Remember();scenario=UlsanScenario.Create();selected=0;animateTime=false;Overview();status="Ulsan — 14 August 1904, 05:20 scenario time. Seven-cruiser setup loaded.";}
        public void StartScenario(bool hampton)
        {
            if(network!=null&&!network.CanManage){status="The host chooses the scenario.";return;}
            GetComponent<RuleChart>()?.Remember();bool miniatures=scenario.Miniatures;scenario=hampton?Scenario.HamptonRoads():new Scenario();
            if(miniatures){scenario.rulesetId="iron-fire";scenario.hexMode=false;}
            selected=0;animateTime=false;GetComponent<GunneryTools>().preset=3;
            if(!miniatures)GetComponent<RuleChart>().Snap();Overview();
            status=hampton?"Hampton Roads, 9 March 1862. Reconstructed scenery; weather and opening positions are umpire presets.":"Ferrol playtest setup: 2,000 yards apart, approaching on reciprocal courses. Umpire controls movement.";
        }
        public void StartJames(){if(network!=null&&!network.CanManage){status="The host chooses the scenario.";return;}GetComponent<RuleChart>()?.Remember();scenario=JamesScenario.Create();selected=0;animateTime=false;var guns=GetComponent<GunneryTools>();guns.preset=3;guns.pickedTarget=false;guns.fleetTarget=3;guns.reach=12;GetComponent<RuleChart>().Snap();Overview();status="Stonewall at the Gates - 28 March 1865 alternate history. Six ironclads.";}
        void EnsureFleet()
        {
            string appearance=scenario.scenarioId+(scenario.CloseAction?"-"+scenario.closeAction.variant:"")+(scenario.Hampton?(suppliedMonitor?"-M":"")+(suppliedVirginia?"-V":""):"");
            if(fleetId==appearance)return;
            GetComponent<BatteryEffects>()?.Clear();GetComponent<EngineExhaust>()?.ResetFunnels();
            foreach(var vessel in vessels)if(vessel!=null){vessel.gameObject.SetActive(false);if(Application.isPlaying)Destroy(vessel.gameObject);else DestroyImmediate(vessel.gameObject);}
            vessels=new Transform[scenario.ships.Length];
            for(int i=0;i<vessels.Length;i++){vessels[i]=(scenario.CloseAction?Shipwright.CreateCloseActionShip(CloseActionScenario.Spec(scenario,i)):scenario.James?Shipwright.CreateJamesShip(i):scenario.Pantelleria?Shipwright.CreatePantelleriaShip(i):scenario.DoB?Shipwright.CreateCruiser(i):scenario.Hampton?(i==0?(suppliedMonitor?Shipwright.CreateSuppliedHybrid(true):Shipwright.CreateMonitor()):(suppliedVirginia?Shipwright.CreateSuppliedHybrid(false):Shipwright.CreateVirginia())):Shipwright.Create(i==1)).transform;vessels[i].SetParent(seaRoot,false);}
            selected=Mathf.Clamp(selected,0,vessels.Length-1);
            if(scenario.DoB&&dawn==null){dawn=gameObject.AddComponent<DawnNavalTable>();dawn.scene=this;}
            dawn?.ResetEffects();if(scenario.DoB&&dawn!=null)dawn.target=scenario.Pantelleria?21:3;
            if(scenario.Pantelleria&&pantelleriaCoast==null)pantelleriaCoast=gameObject.AddComponent<PantelleriaCoast>();
            monitorTurret=scenario.Hampton?vessels[0].GetComponentInChildren<TurretAssembly>().transform:null;
            if(scenario.Coastal&&terrain==null){terrain=gameObject.AddComponent<HamptonTerrain>();terrain.Build(seaRoot);}
            if(scenario.Hampton&&support==null){support=gameObject.AddComponent<HamptonSupport>();support.scene=this;support.Build();}
            support?.Refresh();
            fleetId=appearance;
        }

        public void Initialize()
        {
            if(initialized)return;initialized=true;
            QualitySettings.antiAliasing=4;QualitySettings.shadowDistance=1200;QualitySettings.shadows=ShadowQuality.All;
            QualitySettings.shadowResolution=ShadowResolution.High;QualitySettings.vSyncCount=1;
            RenderSettings.ambientMode=AmbientMode.Trilight;RenderSettings.fogMode=FogMode.ExponentialSquared;
            seaRoot=new GameObject("Local sea — meters east/north").transform;
            globeRoot=new GameObject("Global chart").transform;globeRoot.position=new Vector3(0,10000,0);
            oceanMaterial=new Material(Shader.Find("Ironclads/Ocean"));
            oceanMaterial.SetTexture("_NormalTex",WorldBuilder.WaterNormals());
            skyMaterial=new Material(Shader.Find("Ironclads/Sky"));RenderSettings.skybox=skyMaterial;
            nearOcean=WorldBuilder.Ocean(seaRoot,oceanMaterial,2400,256,0);
            farOcean=WorldBuilder.Ocean(seaRoot,oceanMaterial,120000,128,-2.8f).transform;
            EnsureFleet();
            rain=WorldBuilder.Particles(seaRoot,"Rain",true);
            globe=WorldBuilder.Globe(globeRoot).transform;
            marker=GameObject.CreatePrimitive(PrimitiveType.Sphere).transform;marker.name="Scenario location";marker.SetParent(globeRoot,false);
            marker.localScale=Vector3.one*1.8f;DestroyImmediate(marker.GetComponent<Collider>());
            var markerMat=Shipwright.MakeMaterial("Position marker",new Color(.95f,.56f,.19f));
            markerMat.EnableKeyword("_EMISSION");markerMat.SetColor("_EmissionColor",new Color(1,.4f,.05f));marker.GetComponent<Renderer>().sharedMaterial=markerMat;
            sun=new GameObject("Geographic sunlight").AddComponent<Light>();sun.type=LightType.Directional;sun.shadows=LightShadows.Soft;sun.shadowBias=.035f;
            RenderSettings.sun=sun;
            view=new GameObject("Umpire camera").AddComponent<Camera>();view.tag="MainCamera";view.nearClipPlane=.3f;view.farClipPlane=scenario.Pantelleria?400000:70000;
            view.fieldOfView=48;view.allowHDR=true;view.gameObject.AddComponent<AudioListener>();
            view.gameObject.AddComponent<SeaAudioOutput>();
            view.depthTextureMode|=DepthTextureMode.Depth;
            ambience=gameObject.AddComponent<AudioSource>();ambience.loop=true;ambience.spatialBlend=0;
            if(Application.isPlaying){soundEnabled=PlayerPrefs.GetInt("SeaAudio.Enabled",1)!=0;seaVolume=Mathf.Clamp01(PlayerPrefs.GetFloat("SeaAudio.Volume",1));}
            UpdateSeaAudio();
            if(Application.isPlaying) {ambience.clip=SeaAudio();ambience.Play();}
            if(Application.isPlaying)gameObject.AddComponent<ReleaseChecker>();
            gameObject.AddComponent<UmpirePanel>().scene=this;
            observability=gameObject.AddComponent<PantelleriaObservability>();observability.scene=this;
            gameObject.AddComponent<RuleChart>().scene=this;
            gameObject.AddComponent<GunneryTools>().scene=this;
            gameObject.AddComponent<BroadsideOverlay>().scene=this;
            gameObject.AddComponent<CourseMovement>().scene=this;
            gameObject.AddComponent<PatrickHenryControl>().scene=this;
            gameObject.AddComponent<BatteryEffects>().scene=this;
            gameObject.AddComponent<EngineExhaust>().scene=this;
            network=gameObject.AddComponent<MultiplayerSession>();network.scene=this;
            closeAction=gameObject.AddComponent<CloseActionTable>();closeAction.scene=this;
            if(Application.isPlaying&&Array.IndexOf(Environment.GetCommandLineArgs(),"-verify-close-action")>=0&&FindFirstObjectByType<CloseActionVerification>()==null)gameObject.AddComponent<CloseActionVerification>();
            if(Application.isPlaying&&Array.IndexOf(Environment.GetCommandLineArgs(),"-verify-lobby")>=0)gameObject.AddComponent<LobbyVerification>();
            if(Application.isPlaying&&Array.IndexOf(Environment.GetCommandLineArgs(),"-verify-runtime")>=0)gameObject.AddComponent<RuntimeVerification>();
            if(Application.isPlaying&&Array.IndexOf(Environment.GetCommandLineArgs(),"-verify-james")>=0)gameObject.AddComponent<JamesVerification>();
            if(Application.isPlaying&&Array.IndexOf(Environment.GetCommandLineArgs(),"-verify-campaign")>=0)gameObject.AddComponent<CampaignVerification>();
            if(Application.isPlaying&&Array.IndexOf(Environment.GetCommandLineArgs(),"-verify-hampton")>=0)gameObject.AddComponent<HamptonVerification>();
            if(Application.isPlaying&&Array.IndexOf(Environment.GetCommandLineArgs(),"-verify-ulsan")>=0)gameObject.AddComponent<UlsanVerification>();
            if(Application.isPlaying&&Array.IndexOf(Environment.GetCommandLineArgs(),"-verify-pantelleria")>=0)gameObject.AddComponent<PantelleriaVerification>();
            if(!scenario.Hampton&&!scenario.DoB)Overview();
            UpdateWorld();SetCamera();
        }
        void Awake() => Initialize();
        static AudioClip SeaAudio()
        {
            const int rate=22050,count=rate*12;var samples=new float[count];
            var random=new System.Random(817);float low=0;
            for(int i=0;i<count;i++) {
                low=Mathf.Lerp(low,(float)random.NextDouble()*2-1,.07f);
                float swell=.6f+.25f*Mathf.Sin(i/(float)rate*2*Mathf.PI/6)+.15f*Mathf.Sin(i/(float)rate*2*Mathf.PI/3);
                samples[i]=low*swell*.65f*Mathf.Min(1,Mathf.Min(i,count-1-i)/600f);
            }
            var clip=AudioClip.Create("Generated ocean ambience",count,1,rate,false);clip.SetData(samples,0);return clip;
        }
        public void UpdateWorld()
        {
            if(!initialized)return;
            EnsureFleet();terrain?.Position(scenario);
            if(farOcean!=null)farOcean.localScale=scenario.Pantelleria?new Vector3(8,1,8):Vector3.one;
            pantelleriaCoast?.Refresh(this);
            if(scenario.Pantelleria&&pantelleriaWash==null)pantelleriaWash=gameObject.AddComponent<PantelleriaWash>();
            support?.Refresh();
            if(monitorTurret!=null)monitorTurret.localRotation=Quaternion.Euler(0,scenario.ships[0].turretHeading,0);
            Vector3 localSun=Navigation.SunDirection(scenario.Date,scenario.latitude,scenario.longitude);
            SunAltitude=Mathf.Asin(localSun.y)*Mathf.Rad2Deg;
            float daylight=Mathf.SmoothStep(0,1,Mathf.InverseLerp(-.12f,.20f,localSun.y));
            float visualDaylight=scenario.DoB&&dawn!=null&&dawn.lowLightAid?Mathf.Max(.45f,daylight):daylight;
            Color haze=Color.Lerp(new Color(.012f,.018f,.035f),new Color(.49f,.64f,.70f),visualDaylight);
            haze=Color.Lerp(haze,new Color(.32f,.38f,.42f)*(.15f+.85f*daylight),scenario.cloud*.68f);
            Color sunColor=Color.Lerp(new Color(1,.40f,.16f),new Color(1,.95f,.82f),Mathf.Clamp01(localSun.y*3));
            float strength=daylight*(1-scenario.cloud*.77f);
            Vector3 wind=Quaternion.Euler(0,scenario.windFrom+180,0)*Vector3.forward;
            Shader.SetGlobalVector("_SunDirection",localSun);Shader.SetGlobalColor("_SunColor",sunColor*strength);
            Shader.SetGlobalColor("_SkyTint",haze);Shader.SetGlobalFloat("_SeaTime",Application.isPlaying?Time.time:15);
            PantelleriaAppearance.RefreshWeather(scenario);
            Shader.SetGlobalVector("_Wind",new Vector4(wind.x,wind.z,0,0));Shader.SetGlobalFloat("_WindSpeed",scenario.windKnots);
            oceanMaterial.SetFloat("_WaveHeight",scenario.waveHeight);skyMaterial.SetFloat("_Cloud",scenario.cloud);
            sun.color=sunColor;sun.intensity=strength*1.3f;
            Vector3 lightDir=globeMode?Navigation.GlobePoint(0,0):localSun;
            if(globeMode) {
                // At lat/lon 0, local up becomes globe +Z, north becomes +Y.
                Vector3 g=Navigation.SunDirection(scenario.Date,0,0);lightDir=new Vector3(-g.x,g.z,g.y);
                sun.intensity=1.1f;sun.color=Color.white;
            }
            sun.transform.rotation=Quaternion.LookRotation(-lightDir,Mathf.Abs(lightDir.y)>.99f?Vector3.forward:Vector3.up);
            RenderSettings.ambientSkyColor=globeMode?new Color(.03f,.03f,.035f):haze*(.47f+.15f*daylight);
            RenderSettings.ambientEquatorColor=globeMode?new Color(.015f,.015f,.02f):haze*.43f;
            RenderSettings.ambientGroundColor=globeMode?Color.black:new Color(.065f,.09f,.10f)*(.1f+.9f*daylight);
            RenderSettings.fog=!globeMode;RenderSettings.fogColor=haze;
            RenderSettings.fogDensity=1.52f/(scenario.visibilityKm*1000);if(scenario.Pantelleria)RenderSettings.fogDensity=Mathf.Min(RenderSettings.fogDensity,.45f/Mathf.Max(distance,1));
            seaRoot.gameObject.SetActive(!globeMode);globeRoot.gameObject.SetActive(globeMode);
            view.clearFlags=globeMode?CameraClearFlags.SolidColor:CameraClearFlags.Skybox;view.backgroundColor=new Color(.002f,.004f,.010f);
            marker.localPosition=Navigation.GlobePoint(scenario.latitude,scenario.longitude)*101.3f;
            for(int i=0;i<scenario.ships.Length;i++) {
                if(scenario.Pantelleria)vessels[i].gameObject.SetActive(!scenario.pantelleria.sunk[i]);
                if(scenario.CloseAction){vessels[i].gameObject.SetActive(!scenario.closeAction.logs[i].removed);vessels[i].GetComponent<CloseActionVisual>()?.Refresh(scenario.closeAction.logs[i],scenario.ships[i].heading,scenario.windFrom,scenario.windKnots);}
                var s=scenario.ships[i];float time=Application.isPlaying?Time.time:15;
                if(scenario.Pantelleria){var replacement=vessels[i].GetComponent<PantelleriaReplacement>();var pose=PantelleriaHydrodynamics.Pose(s,replacement!=null?replacement.MotionModel:PantelleriaScenario.Ships[i].model,time,scenario.waveHeight,scenario.windFrom);vessels[i].localPosition=s.Position+Vector3.up*pose.x;vessels[i].localRotation=Quaternion.Euler(pose.y,s.heading,pose.z);}
                else {vessels[i].localPosition=s.Position+Vector3.up*WaveAt(s.Position,time)*.65f;vessels[i].localRotation=Quaternion.Euler(Mathf.Sin(time*.6f+i)*scenario.waveHeight*.65f,s.heading,Mathf.Sin(time*.83f+i*2)*scenario.waveHeight*1.25f);}
                if(scenario.Pantelleria)vessels[i].GetComponent<NavalColours>()?.Refresh(s.heading,s.speed,scenario.windFrom,scenario.windKnots,time);
                if(scenario.James)foreach(var turret in vessels[i].GetComponentsInChildren<JamesTurret>())turret.transform.localRotation=Quaternion.Euler(0,turret.group==0?s.turretHeading:s.aftTurretHeading,0);
                if(scenario.DoB)foreach(var turret in vessels[i].GetComponentsInChildren<CruiserTurret>())turret.transform.localRotation=Quaternion.Euler(0,turret.group==0?s.turretHeading:s.aftTurretHeading,0);
            }
            pantelleriaWash?.Refresh(this);
            var emission=rain.emission;emission.rateOverTime=scenario.rain*2000;
            rain.transform.position=view.transform.position+Vector3.up*48;
            rain.transform.rotation=Quaternion.Euler(90,0,0);
            var velocity=rain.velocityOverLifetime;velocity.x=wind.x*scenario.windKnots*.25f;velocity.z=wind.z*scenario.windKnots*.25f;
            UpdateSeaAudio();
        }
        public float WaveAt(Vector3 p,float t)
        {
            if(scenario.Pantelleria)return PantelleriaHydrodynamics.Sample(p,t,scenario.waveHeight,scenario.windFrom).x;
            Vector3 d=Quaternion.Euler(0,scenario.windFrom+180,0)*Vector3.forward;
            return scenario.waveHeight*(.32f*Mathf.Sin((p.x*d.x+p.z*d.z)*.14f+t*1.2f)+.14f*Mathf.Sin((p.x*d.z-p.z*d.x)*.29f+t*1.7f)+.04f*Mathf.Sin(p.x*.73f+p.z*.6f+t*2.3f));
        }
        void Update()
        {
            if(!initialized)return;
            if(BreakoutDesk.IsOpen(this))return;
            if(scenario.Miniatures||scenario.DoB||scenario.James||scenario.CloseAction)animateTime=false;
            if(network!=null&&network.Active){animateTime=false;if(!scenario.Miniatures&&!scenario.DoB)scenario.hexMode=true;}
            var panel=GetComponent<UmpirePanel>();bool namingSave=panel!=null&&panel.EditingTableText;
            if(namingSave&&(Input.GetMouseButtonDown(0)||Input.GetMouseButtonDown(1))&&Input.mousePosition.x>330){panel.ReleaseSaveNameFocus();namingSave=false;}
            if(!namingSave){
            if(Input.GetKeyDown(KeyCode.Tab)) ToggleGlobe();
            if(Input.GetKeyDown(KeyCode.H))CycleOverlayMode();
            if(Input.GetKeyDown(KeyCode.F))Focus(selected);
            if(Input.GetKeyDown(KeyCode.Alpha1))Focus(0);
            if(Input.GetKeyDown(KeyCode.Alpha2))Focus(1);
            if(Input.GetKeyDown(KeyCode.Space)&&!scenario.hexMode)animateTime=!animateTime;
            if(Input.GetKeyDown(KeyCode.Escape)){if(observability!=null&&observability.MenuOpen)observability.CloseMenu();else Application.Quit();}
            }
            if(Input.GetKeyDown(KeyCode.F12)) Screenshot();
            bool outsidePanel=(!showOverlay || Input.mousePosition.x>330)&&!(observability!=null&&observability.PointerOverUI(Input.mousePosition));
            if(Input.GetMouseButtonDown(1)){rightPress=Input.mousePosition;rightPressed=outsidePanel;rightDragged=false;}
            if(rightPressed&&Input.GetMouseButton(1)&&Vector2.Distance(rightPress,Input.mousePosition)>=6)rightDragged=true;
            if(Input.GetMouseButtonDown(0)&&outsidePanel)observability?.CloseMenu();
            if(Input.GetMouseButtonUp(1))
            {
                if(rightPressed&&!rightDragged&&outsidePanel&&scenario.Pantelleria&&showOverlay&&!globeMode&&dawn!=null&&!dawn.ClickPlacement)
                {int ship=dawn.PlacementPick(Input.mousePosition);observability.OpenMenu(ship>=0?ship:selected,Input.mousePosition);}
                rightPressed=false;
            }
            if(outsidePanel) {
                if(Input.GetMouseButton(1)&&(!scenario.Pantelleria||rightDragged)) {
                    float dx=Input.GetAxisRaw("Mouse X")*3,dy=Input.GetAxisRaw("Mouse Y")*3;
                    if(globeMode){globeYaw-=dx;globePitch=Mathf.Clamp(globePitch-dy,-85,85);}
                    else {yaw+=dx;pitch=Mathf.Clamp(pitch-dy,3,88);}
                }
                float scroll=Input.mouseScrollDelta.y;
                if(globeMode)globeDistance=Mathf.Clamp(globeDistance*Mathf.Exp(-scroll*.10f),115,600);
                else distance=Mathf.Clamp(distance*Mathf.Exp(-scroll*.12f),18,scenario.Pantelleria?180000:scenario.DoB||scenario.CloseAction?80000:scenario.Coastal?45000:12000);
                if(!globeMode) {
                    Vector3 right=Quaternion.Euler(0,yaw,0)*Vector3.right,forward=Quaternion.Euler(0,yaw,0)*Vector3.forward;
                    if(Input.GetMouseButton(2))target-=right*Input.GetAxisRaw("Mouse X")*distance*.025f+forward*Input.GetAxisRaw("Mouse Y")*distance*.025f;
                    float x=0,z=0;if(!namingSave){if(Input.GetKey(KeyCode.A))x--;if(Input.GetKey(KeyCode.D))x++;if(Input.GetKey(KeyCode.W))z++;if(Input.GetKey(KeyCode.S))z--;}
                    target+=(right*x+forward*z)*Time.deltaTime*distance*.45f;
                    target.x=Mathf.Clamp(target.x,-scenario.Limit,scenario.Limit);target.z=Mathf.Clamp(target.z,-scenario.Limit,scenario.Limit);
                } else if(Input.GetMouseButtonDown(0)) PickGlobe();
            }
            if(animateTime&&!scenario.hexMode) scenario.Advance(Time.deltaTime*60);
            SetCamera();UpdateWorld();
        }
        public void SetCamera()
        {
            if(globeMode) {
                Vector3 direction=Navigation.GlobePoint(globePitch,globeYaw);
                view.transform.position=globeRoot.position+direction*globeDistance;view.transform.LookAt(globeRoot.position);
                view.nearClipPlane=.1f;view.farClipPlane=1200;
            } else {
                view.transform.position=target+Quaternion.Euler(pitch,yaw,0)*new Vector3(0,0,-distance);
                view.transform.LookAt(target);view.nearClipPlane=Mathf.Max(.3f,distance*.001f);view.farClipPlane=scenario.Pantelleria?400000:70000;
                nearOcean.transform.position=new Vector3(Mathf.Round(target.x/100)*100,0,Mathf.Round(target.z/100)*100);
            }
        }
        public void Focus(int i)
        {
            if(scenario.CloseAction){globeMode=false;selected=i;target=scenario.ships[i].Position+Vector3.up*19;distance=scenario.Length(i)*2.3f;pitch=18;yaw=scenario.ships[i].heading-65;UpdateWorld();SetCamera();return;}
            if(scenario.James){globeMode=false;selected=i;target=scenario.ships[i].Position+Vector3.up*3;distance=scenario.Length(i)*1.7f;pitch=20;yaw=scenario.ships[i].heading-65;UpdateWorld();SetCamera();return;}
            if(scenario.DoB){globeMode=false;selected=i;target=scenario.ships[i].Position+Vector3.up*8;distance=scenario.Length(i)*1.6f;pitch=17;yaw=scenario.ships[i].heading-65;UpdateWorld();SetCamera();return;}
            globeMode=false;selected=i;target=scenario.ships[i].Position+Vector3.up*(i==0?10:6);
            if(scenario.Hampton)target=scenario.ships[i].Position+Vector3.up*(i==0?1.8f:3);
            distance=scenario.Hampton?(i==0?85:125):i==0?160:100;pitch=scenario.Hampton?20:15;yaw=scenario.ships[i].heading-65;
            UpdateWorld();SetCamera();
        }
        public void InspectDetail(bool bow)
        {
            globeMode=false;var ship=scenario.ships[selected];bool stonewall=selected==1;
            float length=scenario.Length(selected),deck=scenario.Deck(selected);
            Vector3 local=bow?new Vector3(0,deck,length*.47f):stonewall?new Vector3(0,deck+1.25f,22.0f):new Vector3(7.5f,deck-.85f,0);
            if(scenario.CloseAction)local=bow?new Vector3(0,deck+2,length*.4f):new Vector3(5,deck-1,0);
            if(scenario.Hampton&&!bow)local=selected==0?new Vector3(0,1.8f,3):new Vector3(6,1.5f,15);
            target=ship.Position+Quaternion.Euler(0,ship.heading,0)*local;
            yaw=ship.heading+(bow?-135:stonewall?-160:-90);pitch=bow?18:10;
            distance=bow?(stonewall?26:34):18;UpdateWorld();SetCamera();
        }
        public void InspectStern()
        {
            globeMode=false;var ship=scenario.ships[selected];float length=scenario.Length(selected),deck=scenario.Deck(selected);
            target=ship.Position+Quaternion.Euler(0,ship.heading,0)*new Vector3(0,deck-1,-length*.47f);
            yaw=ship.heading+32;pitch=18;distance=selected==0?29:24;UpdateWorld();SetCamera();
        }
        public void Overview() {if(scenario.DoB||scenario.James||scenario.CloseAction){globeMode=false;var bounds=new Bounds(scenario.ships[0].Position,Vector3.zero);foreach(var ship in scenario.ships)bounds.Encapsulate(ship.Position);target=bounds.center;distance=Mathf.Max(2500,bounds.size.magnitude*1.7f);pitch=65;UpdateWorld();SetCamera();return;}globeMode=false;target=(scenario.ships[0].Position+scenario.ships[1].Position)/2+Vector3.up*5;distance=Mathf.Max(330,Vector3.Distance(scenario.ships[0].Position,scenario.ships[1].Position)*1.65f);pitch=32;UpdateWorld();SetCamera();}
        public void ToggleGlobe() {globeMode=!globeMode;if(globeMode){globeYaw=(float)scenario.longitude;globePitch=(float)scenario.latitude;}UpdateWorld();SetCamera();}
        void PickGlobe()
        {
            if(network!=null&&!network.CanManage){status="The host controls the table location.";return;}
            Ray ray=view.ScreenPointToRay(Input.mousePosition);
            if(Physics.Raycast(ray,out var hit,1000)) {
                Vector2 ll=Navigation.GlobeLatLon(hit.point-globeRoot.position);
                scenario.latitude=Math.Round(Mathf.Clamp(ll.x,-85,85),4);scenario.longitude=Math.Round(ll.y,4);
                status="Sea board relocated. Globe imagery is modern; local shorelines are not yet modeled.";
            }
        }
        public void Step(float seconds) {if(network!=null&&network.Active){status="Continuous movement is disabled in multiplayer; place your ship by hex.";return;}scenario.Advance(seconds);animateTime=false;status=$"Advanced {seconds:0} seconds. Movement is kinematic; adjudicate effects yourself.";}
        public void Screenshot()
        {
            string path=System.IO.Path.Combine(Application.persistentDataPath,"Ironclads-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".png");
            ScreenCapture.CaptureScreenshot(path);status="Screenshot: "+path;
        }
        public bool ResumeLatestPantelleria(PantelleriaSaveStore store=null,string quickSavePath=null)
        {
            try
            {
                var loaded=(store??new PantelleriaSaveStore()).LoadLatest(out string path,quickSavePath);
                if(loaded==null){status="No saved Pantelleria game found; initial setup opened.";return false;}
                dawn?.SetClickPlacement(false);scenario=loaded;GetComponent<UmpirePanel>()?.ResumeSaveFields(path);Overview();
                status="Resumed saved game: "+System.IO.Path.GetFileNameWithoutExtension(path);return true;
            }
            catch(Exception e){status="Could not resume the last save: "+e.Message+" Saves were left unchanged.";Debug.LogWarning(status);return false;}
        }
        IEnumerator Start()
        {
            string[] args=Environment.GetCommandLineArgs();
            if(Array.IndexOf(args,"-breakout-campaign")>=0)BreakoutDesk.Show(this);
            if(Array.IndexOf(args,"-close-action")>=0)StartCloseAction();
            else if(Array.IndexOf(args,"-james-1865")>=0)StartJames();
            else if(Array.IndexOf(args,"-ulsan")>=0)StartUlsan();
            else if(Array.IndexOf(args,"-resume-pantelleria")>=0){StartPantelleria();ResumeLatestPantelleria();}
            else if(Array.IndexOf(args,"-pantelleria")>=0)StartPantelleria();
            else if(Array.IndexOf(args,"-hampton-roads")>=0)StartScenario(true);
            if(!scenario.CloseAction&&!scenario.DoB&&!scenario.James&&Array.IndexOf(args,"-iron-fire")>=0){scenario.rulesetId="iron-fire";scenario.hexMode=false;animateTime=false;GetComponent<UmpirePanel>().ShowTab(9);}
            if(Array.IndexOf(args,"-patrick-henry")>=0){if(!scenario.Hampton)StartScenario(true);GetComponent<UmpirePanel>().ShowTab(11);support.InspectPatrick();}
            if(Array.IndexOf(args,"-supplied-models")>=0){if(!scenario.Hampton)StartScenario(true);SelectSuppliedModels(true,true);GetComponent<UmpirePanel>().ShowTab(3);Focus(1);}
            if(Array.IndexOf(args,"-niagara-stern")>=0){if(scenario.Hampton||scenario.DoB)StartScenario(false);selected=0;InspectStern();}
            int i=Array.IndexOf(args,"-capture");
            if(i>=0&&i+1<args.Length) {
                yield return new WaitForSeconds(2);yield return new WaitForEndOfFrame();
                ScreenCapture.CaptureScreenshot(args[i+1]);yield return new WaitForSeconds(1);Application.Quit();
            }
        }
    }
}
