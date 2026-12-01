using System.Collections.Generic;
using UnityEngine;
namespace Ironclads {
 public static partial class Shipwright {
  // Horizontal positions and section offsets are interpreted from Brassey's
  // schematic plate 66, not surveyed as-fitted geometry. +Z is the bow.
  public static GameObject AuthorReUmbertoReplacement() {
   Materials();var d=ReUmbertoReplacement.Definition;var root=new GameObject("Re Umberto replacement").transform;root.gameObject.AddComponent<ReUmbertoReplacement>();
   var hull=PantelleriaAppearance.Paint("Re Umberto dark hull",new Color(.09f,.105f,.11f),4.7f);
   var pale=PantelleriaAppearance.Paint("Re Umberto ivory upperworks",new Color(.68f,.68f,.61f),4.7f);
   var funnel=PantelleriaAppearance.Paint("Re Umberto muted buff funnels",new Color(.53f,.45f,.28f),4.7f,true);
   var armor=PantelleriaAppearance.Paint("Re Umberto barbette armor",new Color(.36f,.38f,.36f),4.7f);
   ReUmbertoLoft(root,d,hull);
   var parts=new GameObject("Fixed fittings").transform;parts.SetParent(root,false);
   Box(parts,"Low central battery",new Vector3(0,5.65f,-2),new Vector3(16.2f,2,50),pale);
   Box(parts,"Fitted shelter deck",new Vector3(0,6.69f,-2),new Vector3(16.1f,.08f,49.8f),BattlePlankedDeck());
   // Two uptake trunks abreast forward and a single centreline funnel aft.
   foreach(var p in new[]{new Vector3(-2.7f,0,14),new Vector3(2.7f,0,14),new Vector3(0,0,-18)}) {
    Box(parts,"Funnel uptake trunk",new Vector3(p.x,7.4f,p.z),new Vector3(3.2f,1.4f,4),pale);
    ReUmbertoRod(parts,"Three-funnel arrangement",new Vector3(p.x,7.5f,p.z),new Vector3(p.x,15.7f,p.z),1.25f,funnel,sides:48);
    ReUmbertoRod(parts,"Black funnel lip",new Vector3(p.x,15.0f,p.z),new Vector3(p.x,15.76f,p.z),1.28f,Black,sides:48);
    foreach(float y in new[]{9f,12f,14.6f})ReUmbertoRod(parts,"Funnel reinforcing seam",new Vector3(p.x,y,p.z),new Vector3(p.x,y+.055f,p.z),1.28f,armor,sides:32);
    foreach(int side in new[]{-1,1})ReUmbertoRod(parts,"Funnel stay",new Vector3(p.x+side*1.1f,14,p.z),new Vector3(p.x+side*2.2f,6.8f,p.z+2),.022f,Rope,sides:3);
    var outlet=new GameObject("Coal exhaust outlet").transform;outlet.SetParent(root,false);outlet.localPosition=new Vector3(p.x,15.85f,p.z);outlet.gameObject.AddComponent<CruiserFunnel>();
   }
   ReUmbertoBridge(parts,20,8.2f,12,6,pale);
   ReUmbertoBridge(parts,21,10.5f,10,5,pale);
   ReUmbertoBridge(parts,-24,7.5f,11,4,pale);
   ReUmbertoRod(parts,"Conning tower",new Vector3(0,6.6f,22),new Vector3(0,9.3f,22),1.7f,armor,sides:48);
   // One military mast, with open tiers and a light topmast.
   ReUmbertoRod(parts,"Single military mast",new Vector3(0,6.7f,0),new Vector3(0,24.5f,0),.55f,pale,.27f,sides:32);
   ReUmbertoRod(parts,"Single topmast",new Vector3(0,23.8f,0),new Vector3(0,d.mastTop,0),.17f,armor,.055f,sides:24);
   foreach(float y in new[]{14.2f,24.4f}) {
    ReUmbertoRod(parts,"Circular fighting top",new Vector3(0,y-.22f,0),new Vector3(0,y,0),2.05f,pale,sides:64);
    ReUmbertoRoundRail(parts,y,2.01f,pale,40);
   }
   foreach(float y in new[]{20f,29f,32f})ReUmbertoRod(parts,"Signal yard",new Vector3(-4.6f,y,0),new Vector3(4.6f,y,0),.075f,armor,sides:12);
   foreach(int side in new[]{-1,1})foreach(float z in new[]{-15f,15f}) {
    var a=new Vector3(side*.2f,27,0);var b=new Vector3(side*6.8f,6.8f,z);
    ReUmbertoRod(parts,"Standing shroud",a,b,.027f,Rope,sides:4);
    ReUmbertoRod(parts,"Companion shroud",a+Vector3.forward*.5f,b+Vector3.forward*2,.025f,Rope,sides:4);
    for(int i=0;i<28;i++){float t=.15f+i*.029f;ReUmbertoRod(parts,"Ratline",Vector3.Lerp(a,b,t),Vector3.Lerp(a+Vector3.forward*.5f,b+Vector3.forward*2,t),.014f,Rope,sides:3);}
   }
   foreach(float z in new[]{-12f,12f}) {
    ReUmbertoRod(parts,"Boat derrick boom",new Vector3(0,20,0),new Vector3(0,11,z),.12f,pale,sides:16);
    ReUmbertoRod(parts,"Derrick topping lift",new Vector3(0,27,0),new Vector3(0,11,z),.025f,Rope,sides:3);
    ReUmbertoRod(parts,"Derrick lifting fall",new Vector3(0,11,z),new Vector3(0,8.4f,z),.025f,Rope,sides:3);
   }
   ReUmbertoBarbette(root,d,31,0,armor);ReUmbertoBarbette(root,d,-36,3,armor);
   foreach(int side in new[]{-1,1}) {
    // Eight active 152-mm slots stay in their existing game battery groups.
    foreach(float z in new[]{-19f,-9f,3f,13f}) {
     float x=z< -15||z>10?8.15f:9.5f;
     ReUmbertoRod(parts,"Secondary overhang platform",new Vector3(side*x,6.55f,z),new Vector3(side*x,6.76f,z),1.35f,pale,sides:32);
     ReUmbertoRod(parts,"Sponson supporting strut",new Vector3(side*(x-1),5,z),new Vector3(side*(x+.6f),6.6f,z),.12f,armor,sides:12);
     Box(parts,"Low secondary shield",new Vector3(side*(x+.65f),7.45f,z),new Vector3(.16f,1.3f,2),armor);
     BattleGun(parts,new Vector3(side*(x+.82f),7.75f,z),Vector3.right*side,.1524f,side,1,pale);
    }
    foreach(float z in new[]{-24f,0f,21f})BattleGun(parts,new Vector3(side*7.5f,7.5f,z),Vector3.right*side,.047f,side,.75f,pale);
    foreach(float z in new[]{-13f,-4f,5f}) {
     var p=new Vector3(side*5.0f,7.3f,z);BattleBoat(parts,p);
     for(int i=0;i<5;i++)Box(parts,"Boat floorboards",p+new Vector3((i-2)*.18f,-.17f,0),new Vector3(.15f,.08f,4.2f-Mathf.Abs(i-2)*.25f),Deck);
     foreach(float dz in new[]{-1.8f,1.8f}) {
      Box(parts,"Boat cradle",p+new Vector3(0,-.6f,dz),new Vector3(1.8f,.3f,.24f),armor);
      ReUmbertoRod(parts,"Boat davit",new Vector3(side*6.8f,6.8f,z+dz),new Vector3(side*6.8f,10,z+dz),.085f,pale,sides:12);
      ReUmbertoRod(parts,"Davit head",new Vector3(side*6.8f,10,z+dz),new Vector3(side*5.5f,10.4f,z+dz),.085f,pale,sides:12);
      ReUmbertoRod(parts,"Boat fall",new Vector3(side*5.5f,10.4f,z+dz),new Vector3(side*5.5f,7.8f,z+dz),.022f,Rope,sides:3);
     }
    }
    for(int i=0;i<40;i++) {
     float f=.08f+i*.84f/39,z=Mathf.Lerp(d.waterlineAft,d.waterlineFore,f),x=d.Width(d.waterlineWidths,f)*d.beam*.5f;
     foreach(float y in new[]{2.1f,3.7f}) {
      float xx=Mathf.Lerp(x,d.Width(d.deckWidths,f)*d.beam*.5f,y/4.65f);
      var p=new Vector3(side*(xx+.018f),y,z);ReUmbertoRod(parts,"Scuttle bronze rim",p,p+Vector3.right*side*.045f,.105f,Brass,sides:12);
      ReUmbertoRod(parts,"Scuttle recessed glass",p+Vector3.right*side*.047f,p+Vector3.right*side*.055f,.073f,Black,sides:12);
     }
    }
    // Rails follow the new deck's sampled contour, including the round counter.
    for(int i=0;i<144;i++) {
     float f=.018f+i*.964f/144,g=.018f+(i+1)*.964f/144;
     var a=ReUmbertoDeckEdge(d,f,side);var b=ReUmbertoDeckEdge(d,g,side);
     ReUmbertoRod(parts,"Sheer stanchion",a,a+Vector3.up*.95f,.028f,pale,sides:4);
     foreach(float h in new[]{.47f,.95f})ReUmbertoRod(parts,"Continuous sheer rail",a+Vector3.up*h,b+Vector3.up*h,.022f,pale,sides:4);
    }
    foreach(float z in new[]{-54f,-49f,49f,54f}) {
     float y=d.DeckHeight(z);var p=new Vector3(side*2.4f,y,z);
     Box(parts,"Mooring base",p+Vector3.up*.12f,new Vector3(1.6f,.2f,1),armor);
     foreach(float x in new[]{-.4f,.4f})ReUmbertoRod(parts,"Mooring bollard",p+new Vector3(x,.18f,0),p+new Vector3(x,.8f,0),.16f,armor,sides:24);
     Box(parts,"Hatch coaming",p+new Vector3(0,.22f,-2),new Vector3(1.1f,.4f,1.4f),pale);
     Box(parts,"Timber hatch lid",p+new Vector3(0,.44f,-2),new Vector3(1,.06f,1.3f),BattlePlankedDeck());
    }
    foreach(float z in new[]{-25f,-10f,8f,22f}) {
     var p=new Vector3(side*3.7f,6.8f,z);ReUmbertoRod(parts,"Cowl ventilator trunk",p,p+Vector3.up*1.4f,.30f,pale,sides:32);
     ReUmbertoRod(parts,"Cowl ventilator hood",p+Vector3.up*1.4f,p+new Vector3(side*.6f,1.4f,0),.38f,pale,.43f,sides:32);
     ReUmbertoRod(parts,"Cowl dark opening",p+new Vector3(side*.605f,1.4f,0),p+new Vector3(side*.62f,1.4f,0),.34f,Black,sides:32);
    }
    foreach(float z in new[]{-25f,21f}) {
     Vector3 foot=new Vector3(side*6.2f,4.7f,z-2),head=new Vector3(side*6.2f,6.8f,z);
     foreach(float x in new[]{-.35f,.35f})ReUmbertoRod(parts,"Companionway stringer",foot+Vector3.right*x,head+Vector3.right*x,.05f,pale,sides:8);
     for(int i=0;i<10;i++)Box(parts,"Companionway tread",Vector3.Lerp(foot,head,(i+.5f)/10),new Vector3(.8f,.07f,.24f),Deck);
    }
   }
   foreach(float z in new[]{-22f,-5f,11f}) {
    Box(parts,"Skylight coaming",new Vector3(0,6.92f,z),new Vector3(2.6f,.4f,3),pale);
    Box(parts,"Skylight glass",new Vector3(0,7.14f,z),new Vector3(2.4f,.05f,2.8f),Black);
    for(int i=0;i<6;i++)Box(parts,"Skylight glazing bar",new Vector3(0,7.18f,z-1.3f+i*.52f),new Vector3(2.4f,.035f,.045f),pale);
   }
   ReUmbertoRod(parts,"Anchor capstan",new Vector3(0,4.75f,51),new Vector3(0,5.7f,51),.7f,armor,sides:32);
   foreach(int side in new[]{-1,1})BattleAnchorCable(parts,new Vector3(side*.8f,4.8f,51),new Vector3(side*3.2f,4.8f,55));
   // Batching retains the current fleet's comparable render-component budget.
   Combine(parts,96);
   return root.gameObject;
  }
  // Specify actual circular resolution here; the legacy fleet rod helper applies
  // two accumulated subdivision multipliers that are unnecessary on tiny fittings.
  static void ReUmbertoRod(Transform root,string name,Vector3 a,Vector3 b,float radius,Material material,float tip=-1,int sides=12)
   =>Rod(root,name,a,b,radius,material,tip,Mathf.Max(2,Mathf.CeilToInt(sides*.5f)));
  static Vector3 ReUmbertoDeckEdge(ReplacementHullDefinition d,float f,int side)=>new Vector3(side*Mathf.Max(0,d.Width(d.deckWidths,f)*d.beam*.5f-.15f),d.At(d.deckY,f)+.05f,Mathf.Lerp(d.DeckAft,d.DeckFore,f));
  static void ReUmbertoBridge(Transform root,float z,float y,float width,float depth,Material paint) {
   Box(root,"Bridge gallery",new Vector3(0,y,z),new Vector3(width,.18f,depth),paint);
   Box(root,"Bridge wheelhouse",new Vector3(0,y+.8f,z),new Vector3(width*.55f,1.5f,depth*.8f),paint);
   Box(root,"Bridge front glazing",new Vector3(0,y+1,z+depth*.405f),new Vector3(width*.5f,.6f,.05f),Black);
   for(int i=0;i<7;i++)Box(root,"Glazing mullion",new Vector3(Mathf.Lerp(-width*.24f,width*.24f,i/6f),y+1,z+depth*.42f),new Vector3(.055f,.65f,.07f),paint);
   Box(root,"Wheelhouse roof",new Vector3(0,y+1.62f,z),new Vector3(width*.58f,.14f,depth*.86f),paint);
   foreach(int side in new[]{-1,1}) {
    CanopusRail(root,new Vector3(side*(width*.5f-.1f),y+.1f,z-depth*.48f),new Vector3(side*(width*.5f-.1f),y+.1f,z+depth*.48f),paint,6);
    foreach(float dz in new[]{-depth*.4f,depth*.4f})ReUmbertoRod(root,"Bridge gallery support",new Vector3(side*width*.3f,6.65f,z+dz),new Vector3(side*width*.42f,y,z+dz),.09f,paint,sides:12);
   }
  }
  static void ReUmbertoRoundRail(Transform root,float y,float r,Material paint,int n) {
   for(int i=0;i<n;i++){float a=i*Mathf.PI*2/n,b=(i+1)*Mathf.PI*2/n;var p=new Vector3(Mathf.Cos(a)*r,y,Mathf.Sin(a)*r);var q=new Vector3(Mathf.Cos(b)*r,y,Mathf.Sin(b)*r);ReUmbertoRod(root,"Top stanchion",p,p+Vector3.up*.8f,.025f,paint,sides:4);foreach(float h in new[]{.4f,.8f})ReUmbertoRod(root,"Top rail",p+Vector3.up*h,q+Vector3.up*h,.022f,paint,sides:4);}
  }
  static void ReUmbertoBarbette(Transform root,ReplacementHullDefinition d,float z,int group,Material paint) {
   var tr=new GameObject(group==0?"Forward open twin 343 mm":"After open twin 343 mm").transform;tr.SetParent(root,false);tr.localPosition=new Vector3(0,d.DeckHeight(z),z);tr.localRotation=Quaternion.Euler(0,group==0?0:180,0);tr.gameObject.AddComponent<TurretAssembly>();tr.gameObject.AddComponent<CruiserTurret>().group=group;
   // Sloping annular armor with an open top; do not close this with a turret roof.
   const int n=128;var v=new List<Vector3>();var t=new List<int>();
   for(int ring=0;ring<4;ring++)for(int i=0;i<n;i++){float a=i*Mathf.PI*2/n,r=new[]{7.2f,6.0f,5.68f,6.85f}[ring],y=new[]{-.05f,2.5f,2.5f,.16f}[ring];v.Add(new Vector3(Mathf.Cos(a)*r,y,Mathf.Sin(a)*r));}
   for(int ring=0;ring<4;ring++)for(int i=0;i<n;i++){int a=ring*n+i,b=ring*n+(i+1)%n,c=((ring+1)%4)*n+i,e=((ring+1)%4)*n+(i+1)%n;t.AddRange(new[]{a,c,b,b,c,e});}
   Part("Open sloping barbette armor",tr,Mesh("Re Umberto annular barbette",v,t),paint);
   ReUmbertoRod(tr,"Rotating gun platform",Vector3.up*.1f,Vector3.up*.9f,5.75f,Iron,sides:96);
   foreach(int side in new[]{-1,1}) {
    var axis=new Vector3(side*1.15f,3.05f,.35f);
    var carriage=new GameObject("Exposed hydraulic carriage").transform;carriage.SetParent(tr,false);carriage.localPosition=Vector3.up*1.35f;BattleOpenCarriage(carriage,axis-Vector3.up*1.35f,.343f,paint);
    Box(tr,"Hydraulic mounting bed",new Vector3(side*1.15f,1.4f,.2f),new Vector3(1.65f,1.2f,4.4f),paint);
    BattleGun(tr,axis,Vector3.forward,.343f,group);
    ReUmbertoRod(tr,"Recoil cylinder",new Vector3(side*1.15f,2.5f,-2),new Vector3(side*1.15f,2.5f,1.2f),.23f,paint,sides:32);
    foreach(float x in new[]{-.55f,.55f})ReUmbertoRod(tr,"Trunnion cheek",new Vector3(side*1.15f+x,1.8f,.35f),new Vector3(side*1.15f+x,3.05f,.35f),.17f,Iron,sides:24);
   }
   for(int i=0;i<36;i++){float a=i*Mathf.PI*2/36;Box(tr,"Barbette rim fastening",new Vector3(Mathf.Cos(a)*5.84f,2.53f,Mathf.Sin(a)*5.84f),new Vector3(.08f,.05f,.08f),Iron);}
   Combine(tr,24);
  }
  static void ReUmbertoLoft(Transform root,ReplacementHullDefinition d,Material paint) {
   const int stations=384,rings=64;var v=new List<Vector3>();var t=new List<int>();var dv=new List<Vector3>();var dt=new List<int>();var uv=new List<Vector2>();
   for(int i=0;i<=stations;i++) {
    float f=i/(float)stations,wl=d.Width(d.waterlineWidths,f)*d.beam*.5f,dw=d.Width(d.deckWidths,f)*d.beam*.5f,dy=d.At(d.deckY,f),ky=d.At(d.keelY,f),wz=Mathf.Lerp(d.waterlineAft,d.waterlineFore,f),dz=Mathf.Lerp(d.DeckAft,d.DeckFore,f),kz=Mathf.Lerp(d.keelAft,d.keelFore,f);
    for(int j=0;j<rings;j++) {
     float q=j/4f,x,y;
     if(q<=2){y=dy*(1-q/2);x=-Mathf.Lerp(wl,dw,y/dy);}
     else if(q<=12){float a=(q-2)/10*Mathf.PI;x=-wl*Mathf.Cos(a);y=ky*Mathf.Pow(Mathf.Max(0,Mathf.Sin(a)),.7f);}
     else if(q<=14){y=dy*(q-12)/2;x=Mathf.Lerp(wl,dw,y/dy);}
     else{y=dy;x=Mathf.Lerp(dw,-dw,(q-14)/2);}
     float z=y>=0?Mathf.Lerp(wz,dz,y/dy):Mathf.Lerp(wz,kz,y/Mathf.Min(-.001f,ky));v.Add(new Vector3(x,y,z));
    }
    dv.Add(new Vector3(-dw,dy+.025f,dz));dv.Add(new Vector3(dw,dy+.025f,dz));uv.Add(new Vector2(-dw/3.3f,dz/6));uv.Add(new Vector2(dw/3.3f,dz/6));
    if(i<stations){int a=i*2;dt.AddRange(new[]{a,a+2,a+1,a+1,a+2,a+3});}
   }
   for(int i=0;i<stations;i++)for(int j=0;j<rings;j++){int a=i*rings+j,b=i*rings+(j+1)%rings;t.AddRange(new[]{a,b,a+rings,b,b+rings,a+rings});}
   Part("Re Umberto distinct ram hull",root,Mesh("Re Umberto interpreted station hull",v,t),paint);
   Part("Re Umberto fitted weather deck",root,Mesh("Re Umberto sheer deck",dv,dt,uv),BattlePlankedDeck());
  }
 }
}
