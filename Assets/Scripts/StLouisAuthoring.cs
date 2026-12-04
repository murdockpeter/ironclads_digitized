using System.Collections.Generic;
using UnityEngine;
namespace Ironclads {
 public static partial class Shipwright {
  // Early-service interpretation. Positions and offsets are not surveyed lines.
  public static GameObject AuthorStLouisReplacement() {
   Materials();var d=StLouisReplacement.Definition;var root=new GameObject("St. Louis bespoke early-service model").transform;root.gameObject.AddComponent<StLouisReplacement>();
   var hull=PantelleriaAppearance.Paint("St Louis charcoal hull",new Color(.10f,.12f,.13f),4.8f);
   var pale=PantelleriaAppearance.Paint("St Louis pale upperworks",new Color(.64f,.65f,.61f),4.8f);
   var funnel=PantelleriaAppearance.Paint("St Louis pale funnels",new Color(.60f,.59f,.53f),4.8f,true);
   StLouisLoft(root,d,hull);
   var parts=new GameObject("Fixed fittings").transform;parts.SetParent(root,false);
   Box(parts,"Tumblehome central battery",new Vector3(0,5.65f,0),new Vector3(13.2f,2.0f,53),pale);
   Box(parts,"Central shelter teak deck",new Vector3(0,6.69f,0),new Vector3(13.1f,.08f,52.8f),BattlePlankedDeck());
   foreach(float z in new[]{9f,-9f}) {
    Box(parts,"Separate uptake casing",new Vector3(0,7.5f,z),new Vector3(4,1.6f,5),pale);
    ReUmbertoRod(parts,"Two centreline funnels",new Vector3(0,8,z),new Vector3(0,18,z),1.45f,funnel,sides:48);
    ReUmbertoRod(parts,"Black funnel cap",new Vector3(0,17.15f,z),new Vector3(0,18.05f,z),1.49f,Black,sides:48);
    foreach(float y in new[]{10f,13f,16f})ReUmbertoRod(parts,"Funnel seam",new Vector3(0,y,z),new Vector3(0,y+.045f,z),1.48f,Iron,sides:32);
    foreach(int side in new[]{-1,1})ReUmbertoRod(parts,"Funnel stay",new Vector3(side*1.3f,16,z),new Vector3(side*4,6.8f,z+3),.023f,Rope,sides:3);
    var outlet=new GameObject("Coal exhaust outlet").transform;outlet.SetParent(root,false);outlet.localPosition=new Vector3(0,18.15f,z);outlet.gameObject.AddComponent<CruiserFunnel>();
   }
   foreach(int end in new[]{-1,1}) {
    float z=end>0?d.foreMastZ:d.aftMastZ,top=end>0?d.mastTop:d.mastTop-3;
    ReUmbertoBridge(parts,z,end>0?9.0f:8.0f,end>0?10:8,5,pale);
    ReUmbertoRod(parts,"Armoured conning tower",new Vector3(0,6.7f,z+end*2),new Vector3(0,8.8f,z+end*2),1.6f,hull,sides:40);
    ReUmbertoRod(parts,"Tubular military mast",new Vector3(0,6.7f,z),new Vector3(0,24,z),.60f,pale,.35f,sides:40);
    ReUmbertoRod(parts,"Slender topmast",new Vector3(0,23,z),new Vector3(0,top,z),.15f,pale,.06f,sides:24);
    foreach(float y in new[]{18.8f,23.7f}) {
     float radius=y<20?2.15f:1.5f;
     ReUmbertoRod(parts,"Military fighting platform",new Vector3(0,y-.2f,z),new Vector3(0,y,z),radius,pale,sides:48);
     var rail=new GameObject("Fighting top rails").transform;rail.SetParent(parts,false);rail.localPosition=Vector3.forward*z;ReUmbertoRoundRail(rail,y,radius-.08f,pale,24);
    }
    foreach(float y in new[]{27f,31f})ReUmbertoRod(parts,"Signal yard",new Vector3(-4,y,z),new Vector3(4,y,z),.075f,Iron,sides:12);
    foreach(int side in new[]{-1,1})foreach(float dz in new[]{-7f,7f})ReUmbertoRod(parts,"Military mast stay",new Vector3(0,29,z),new Vector3(side*5,Mathf.Abs(z+dz)<=26.5f?6.8f:d.DeckHeight(z+dz)+.05f,z+dz),.025f,Rope,sides:3);
    StLouisTurret(root,d,end>0?37:-38,end>0?0:3,hull);
   }
   foreach(int side in new[]{-1,1}) {
    // Five 138.6-mm slots per side; one upper central piece and four lower positions.
    foreach(float z in new[]{-24f,-13f,0f,13f,24f}) {
     float y=z==0?7.6f:5.45f,x=z==0?6.7f:8.15f;
     ReUmbertoRod(parts,"Secondary sponson foundation",new Vector3(side*x,y-1.3f,z),new Vector3(side*x,y-.75f,z),1.1f,hull,sides:32);
     Box(parts,"Secondary dark embrasure",new Vector3(side*(x+.12f),y,z),new Vector3(.08f,.95f,1.65f),Black);
     Box(parts,"Secondary protective shield",new Vector3(side*(x+.3f),y,z),new Vector3(.16f,1.35f,2),pale);
     BattleGun(parts,new Vector3(side*(x+.42f),y,z),Vector3.right*side,.1386f,side,.65f,pale);
    }
    foreach(float z in new[]{-19f,-6f,6f,19f}) {
     var decorative=new GameObject("Decorative 100 mm battery").transform;decorative.SetParent(parts,false);decorative.localPosition=new Vector3(side*6.3f,7.8f,z);
     BattleGun(decorative,Vector3.zero,Vector3.right*side,.100f,side,.95f,pale);Object.DestroyImmediate(decorative.GetComponentInChildren<GunMount>());
    }
    foreach(float z in new[]{-21f,0f,21f})BattleGun(parts,new Vector3(side*5.6f,8.0f,z),Vector3.right*side,.047f,side,1.2f,pale);
    foreach(float z in new[]{-11f,0f,11f}) {
     BattleBoat(parts,new Vector3(side*3.8f,7.4f,z));
     foreach(float dz in new[]{-2f,2f}) {
      Box(parts,"Boat cradle",new Vector3(side*3.8f,6.9f,z+dz),new Vector3(1.8f,.35f,.25f),Iron);
      ReUmbertoRod(parts,"Boat davit",new Vector3(side*5.3f,6.8f,z+dz),new Vector3(side*5.3f,10,z+dz),.09f,pale,sides:12);
      ReUmbertoRod(parts,"Davit curved head",new Vector3(side*5.3f,10,z+dz),new Vector3(side*3.9f,10.4f,z+dz),.09f,pale,sides:12);
      ReUmbertoRod(parts,"Boat fall",new Vector3(side*3.9f,10.4f,z+dz),new Vector3(side*3.9f,7.8f,z+dz),.02f,Rope,sides:3);
     }
    }
    for(int i=0;i<144;i++) {
     float f=.02f+i*.96f/144,g=.02f+(i+1)*.96f/144;var a=ReUmbertoDeckEdge(d,f,side);var b=ReUmbertoDeckEdge(d,g,side);
     ReUmbertoRod(parts,"Sheer rail stanchion",a,a+Vector3.up*.9f,.025f,pale,sides:4);
     foreach(float y in new[]{.45f,.9f})ReUmbertoRod(parts,"Sheer rail",a+Vector3.up*y,b+Vector3.up*y,.02f,pale,sides:4);
    }
    for(int i=0;i<38;i++) {
     float f=.08f+i*.84f/37,dy=d.At(d.deckY,f),y=2.9f,x=Mathf.Lerp(d.Width(d.waterlineWidths,f),d.Width(d.deckWidths,f),y/dy)*d.beam*.5f,z=Mathf.Lerp(Mathf.Lerp(d.waterlineAft,d.waterlineFore,f),Mathf.Lerp(d.DeckAft,d.DeckFore,f),y/dy);
     var p=new Vector3(side*(x+.02f),y,z);ReUmbertoRod(parts,"Scuttle rim",p,p+Vector3.right*side*.04f,.11f,Iron,sides:12);ReUmbertoRod(parts,"Scuttle glass",p+Vector3.right*side*.045f,p+Vector3.right*side*.055f,.077f,Black,sides:12);
    }
    foreach(float z in new[]{-49f,-30f,30f,49f}) {
     float y=d.DeckHeight(z);Box(parts,"Deck hatch",new Vector3(side*2,y+.2f,z),new Vector3(1.4f,.35f,1.8f),pale);
     foreach(float dx in new[]{-.4f,.4f})ReUmbertoRod(parts,"Mooring bollard",new Vector3(side*3+dx,y,z),new Vector3(side*3+dx,y+.7f,z),.16f,Iron,sides:20);
    }
    foreach(float z in new[]{-18f,-4f,4f,18f}) {
     var p=new Vector3(side*2.8f,6.8f,z);ReUmbertoRod(parts,"Cowl ventilator",p,p+Vector3.up*1.4f,.28f,pale,sides:24);ReUmbertoRod(parts,"Cowl hood",p+Vector3.up*1.4f,p+new Vector3(side*.6f,1.4f,0),.35f,pale,sides:24);
    }
   }
   foreach(int side in new[]{-1,1})BattleAnchorCable(parts,new Vector3(side*.7f,d.DeckHeight(47)+.1f,47),new Vector3(side*2.8f,d.DeckHeight(52)+.1f,52));
   ReUmbertoRod(parts,"Anchor capstan",new Vector3(0,5,48),new Vector3(0,5.9f,48),.65f,Iron,sides:32);
   Combine(parts,96);return root.gameObject;
  }
  static void StLouisTurret(Transform root,ReplacementHullDefinition d,float z,int group,Material paint) {
   var tr=new GameObject(group==0?"Forward twin 305 mm":"After twin 305 mm").transform;tr.SetParent(root,false);tr.localPosition=new Vector3(0,d.DeckHeight(z),z);tr.localRotation=Quaternion.Euler(0,group==0?0:180,0);tr.gameObject.AddComponent<TurretAssembly>();tr.gameObject.AddComponent<CruiserTurret>().group=group;
   ReUmbertoRod(tr,"Main barbette foundation",Vector3.down*.08f,Vector3.up*.65f,3.5f,paint,sides:64);
   ReUmbertoRod(tr,"Circular twin gunhouse",Vector3.up*.55f,Vector3.up*2.75f,3.65f,paint,3.4f,sides:96);
   foreach(int side in new[]{-1,1}) {BattleGun(tr,new Vector3(side*.75f,1.8f,2.6f),Vector3.forward,.305f,group);Box(tr,"Roof sighting hood",new Vector3(side*.85f,2.85f,-.6f),new Vector3(.7f,.25f,.8f),paint);}
   Box(tr,"Turret roof hatch",new Vector3(0,2.8f,-1.8f),new Vector3(1,.08f,.8f),paint);Combine(tr,24);
  }
  static void StLouisLoft(Transform root,ReplacementHullDefinition d,Material paint) {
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
   Part("St Louis distinct tumblehome hull",root,Mesh("St Louis interpreted station hull",v,t),paint);
   Part("St Louis fitted weather deck",root,Mesh("St Louis sheer deck",dv,dt,uv),BattlePlankedDeck());
  }
 }
}
