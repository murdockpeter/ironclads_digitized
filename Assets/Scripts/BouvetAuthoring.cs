using System.Collections.Generic;
using UnityEngine;
namespace Ironclads {
 public static partial class Shipwright {
  public static GameObject AuthorBouvetReplacement() {
   Materials();var d=BouvetReplacement.Definition;var root=new GameObject("Bouvet replacement prototype").transform;root.gameObject.AddComponent<BouvetReplacement>();
   var hull=PantelleriaAppearance.Paint("Bouvet charcoal hull",new Color(.095f,.115f,.13f),6.9f);
   var pale=PantelleriaAppearance.Paint("Bouvet pale upperworks",new Color(.64f,.65f,.61f),6.9f);
   var funnel=PantelleriaAppearance.Paint("Bouvet early pale funnels",new Color(.59f,.60f,.56f),6.9f,true);
   // Tonal interpretation of period photography; exact February 1901 shades
   // and the after axial mount's finish remain unverified.
   var lightArmor=PantelleriaAppearance.Paint("Bouvet light axial gunhouse paint",new Color(.63f,.625f,.585f),6.9f);
   var darkArmor=PantelleriaAppearance.Paint("Bouvet charcoal side gunhouse paint",new Color(.105f,.115f,.12f),6.9f);
   foreach(var armor in new[]{lightArmor,darkArmor}) {
    armor.SetFloat("_Metallic",.055f);armor.SetFloat("_Glossiness",.18f);
    armor.SetFloat("_RoofDimming",armor==lightArmor?.14f:.08f);armor.SetFloat("_RoofMatte",.07f);
   }
   BouvetLoft(root,d,hull);
   var fixedParts=new GameObject("Fixed fittings").transform;fixedParts.SetParent(root,false);
   // Separate uptake houses leave the boat-deck galleries visibly open between them.
   Box(fixedParts,"Low central shelter",new Vector3(0,7.5f,-2),new Vector3(4.6f,1.0f,38),pale);
   foreach(float z in new[]{11f,-12f})Box(fixedParts,"Separate machinery uptake house",new Vector3(0,8.6f,z),new Vector3(5.6f,2.8f,7.6f),pale);
   foreach(int side in new[]{-1,1}) {
    Box(fixedParts,"Boat deck edge girder",new Vector3(side*4.2f,9.85f,-2),new Vector3(.16f,.28f,37.8f),pale);
    foreach(float z in new[]{-20f,-5f,4f,17f}) {
     float foot=d.DeckHeight(z)+.08f;
     BattleRod(fixedParts,"Open gallery column",new Vector3(side*3.5f,foot,z),new Vector3(side*3.5f,10,z),.09f,pale,sides:8);
     BattleRod(fixedParts,"Gallery knee brace",new Vector3(side*3.5f,8.6f,z),new Vector3(side*4.2f,9.85f,z+1.3f),.065f,pale,sides:6);
    }
    for(int i=0;i<16;i++) {
     float z=-20.8f+i*2.35f;
     var a=new Vector3(side*4.4f,10.1f,z);var b=a+Vector3.forward*2.35f;
     BattleRod(fixedParts,"Boat gallery rail post",a,a+Vector3.up*.82f,.024f,pale,sides:3);
     BattleRod(fixedParts,"Boat gallery handrail",a+Vector3.up*.82f,b+Vector3.up*.82f,.022f,pale,sides:3);
    }
    foreach(float z in new[]{-18f,15f}) {
     Box(fixedParts,"Uptake ventilation opening",new Vector3(side*2.83f,8.8f,z<0?-12:11),new Vector3(.04f,.85f,1.8f),Black);
     for(int i=0;i<4;i++)Box(fixedParts,"Ventilation louvre",new Vector3(side*2.86f,8.5f+i*.2f,z<0?-12:11),new Vector3(.07f,.045f,1.9f),pale);
    }
   }
   Box(fixedParts,"Boat deck timber",new Vector3(0,10.045f,-2),new Vector3(9.0f,.09f,37.8f),BattlePlankedDeck());
   // Early photographic interpretation: a compact tiered bridge, not one deep cone.
   BouvetCone(fixedParts,"Forward bridge fairing",new Vector3(0,7.0f,24),new Vector3(0,9.3f,24),2.6f,3.7f,pale,.75f);
   BouvetBridgeGallery(fixedParts,24,9.3f,4.35f,3.0f,pale);
   Box(fixedParts,"Forward wheelhouse",new Vector3(0,10.55f,25.1f),new Vector3(5.8f,1.9f,4.6f),pale);
   Box(fixedParts,"Bridge front windows",new Vector3(0,10.8f,27.43f),new Vector3(5.1f,.65f,.06f),Black);
   for(int i=0;i<7;i++)Box(fixedParts,"Bridge window mullion",new Vector3(-2.5f+i*5f/6,10.8f,27.48f),new Vector3(.06f,.7f,.08f),pale);
   Box(fixedParts,"Bridge roof",new Vector3(0,11.55f,25.1f),new Vector3(6.3f,.16f,5),pale);
   foreach(int side in new[]{-1,1}) {
    Box(fixedParts,"Side wheelhouse glazing",new Vector3(side*2.94f,10.8f,25.1f),new Vector3(.06f,.65f,3.9f),Black);
    BattleRod(fixedParts,"Bridge wing bracket",new Vector3(side*2.0f,8.1f,24),new Vector3(side*4.1f,9.3f,24),.10f,pale,sides:12);
   }
   foreach(int side in new[]{-1,1}) {
    for(int i=0;i<8;i++) {
     float t=i/8f,u=(i+1)/8f;
     var a=new Vector3(side*3.8f,Mathf.Lerp(7.0f,9.3f,t),Mathf.Lerp(19.5f,22.5f,t));
     var b=new Vector3(side*3.8f,Mathf.Lerp(7.0f,9.3f,u),Mathf.Lerp(19.5f,22.5f,u));
     Box(fixedParts,"Bridge companionway tread",a,new Vector3(.75f,.08f,.32f),Iron);
     BattleRod(fixedParts,"Companionway handrail",a+Vector3.up*.8f,b+Vector3.up*.8f,.025f,pale,sides:3);
    }
    BattleRod(fixedParts,"Bridge communication pipe",new Vector3(side*1.9f,9.5f,24),new Vector3(side*1.9f,12.9f,24),.08f,pale,sides:8);
   }
   BattleRod(fixedParts,"Heavy tubular military foremast",new Vector3(0,7,24),new Vector3(0,25,24),.78f,pale,.48f,sides:40);
   BouvetCone(fixedParts,"Upper gallery underside",new Vector3(0,12.0f,24),new Vector3(0,13.0f,24),1.1f,3.1f,pale,.70f);
   BouvetBridgeGallery(fixedParts,24,13,3.1f,2.2f,pale);
   Box(fixedParts,"Upper bridge chartroom",new Vector3(0,14.05f,24.2f),new Vector3(3.6f,1.6f,3.0f),pale);
   Box(fixedParts,"Upper chartroom glazing",new Vector3(0,14.25f,25.73f),new Vector3(3.15f,.6f,.045f),Black);
   for(int i=0;i<5;i++)Box(fixedParts,"Upper chartroom mullion",new Vector3(-1.5f+i*.75f,14.25f,25.77f),new Vector3(.055f,.65f,.06f),pale);
   BouvetBridgeGallery(fixedParts,24,14.85f,3.6f,2.6f,pale);
   foreach(int side in new[]{-1,1}) {
    BattleRod(fixedParts,"Upper bridge wing brace",new Vector3(side*1.6f,13.2f,24),new Vector3(side*3.3f,14.85f,24),.085f,pale,sides:8);
    foreach(float offset in new[]{-.30f,.30f})BattleRod(fixedParts,"Companionway stringer",new Vector3(side*3.8f+offset,6.94f,19.5f),new Vector3(side*3.8f+offset,9.24f,22.5f),.065f,pale,sides:6);
   }
   foreach(float y in new[]{18.5f,23.5f}) {
    float radius=y<20?2.3f:1.55f;
    BouvetCone(fixedParts,"Shallow military platform underside",new Vector3(0,y-.7f,24),new Vector3(0,y,24),.55f,radius,pale);
    BattleRod(fixedParts,"Forward military platform",new Vector3(0,y,24),new Vector3(0,y+.18f,24),radius,pale,sides:40);
    if(y<20) {
     // Separate screens leave open embrasures, rather than a single opaque tub.
     for(int i=0;i<8;i++) {
      float a=i*45*Mathf.Deg2Rad;var panel=Box(fixedParts,"Military top protective screen",new Vector3(Mathf.Sin(a)*(radius-.09f),y+.65f,24+Mathf.Cos(a)*(radius-.09f)),new Vector3(1.3f,.9f,.10f),pale);
      panel.transform.localRotation=Quaternion.Euler(0,i*45,0);
     }
    }else BouvetRoundRail(fixedParts,24,y+.19f,radius-.06f,24,pale);
   }
   BattleRod(fixedParts,"Fore topmast",new Vector3(0,23,24),new Vector3(0,40,24),.18f,pale,.07f,sides:24);
   foreach(float y in new[]{26f,31f})BattleRod(fixedParts,"Fore signal yard",new Vector3(-4,y,24),new Vector3(4,y,24),.08f,Iron,sides:10);
   BattleRod(fixedParts,"Fore searchlight cradle",new Vector3(0,23.7f,24),new Vector3(0,24.3f,24),.12f,pale,sides:12);
   BattleRod(fixedParts,"Fore searchlight housing",new Vector3(0,24.6f,24),new Vector3(0,24.6f,24.7f),.40f,pale,sides:20);
   BattleRod(fixedParts,"Fore searchlight lens",new Vector3(0,24.6f,24.71f),new Vector3(0,24.6f,24.74f),.33f,White,sides:20);
   float afterDeck=d.DeckHeight(-30);
   foreach(int side in new[]{-1,1})foreach(float dz in new[]{-2f,2f})BattleRod(fixedParts,"After bridge column",new Vector3(side*3.2f,d.DeckHeight(-30+dz),-30+dz),new Vector3(side*3.2f,9,-30+dz),.13f,pale,sides:12);
   Box(fixedParts,"After bridge",new Vector3(0,9.1f,-30),new Vector3(7.3f,.2f,5),pale);
   BattleRod(fixedParts,"Slender after military mast",new Vector3(0,afterDeck,-30),new Vector3(0,30,-30),.25f,pale,.10f,sides:24);
   BattleRod(fixedParts,"After fighting top",new Vector3(0,18.5f,-30),new Vector3(0,18.85f,-30),1.35f,pale,sides:32);BouvetRoundRail(fixedParts,-30,18.86f,1.28f,18,pale);
   BattleRod(fixedParts,"After signal yard",new Vector3(-3.6f,26,-30),new Vector3(3.6f,26,-30),.07f,Iron,sides:10);
   foreach(int side in new[]{-1,1}) {foreach(float dz in new[]{-8f,8f})BattleRod(fixedParts,"Foremast standing stay",new Vector3(0,32,24),new Vector3(side*5.2f,d.DeckHeight(24+dz)+.1f,24+dz),.025f,Rope,sides:3);foreach(float dz in new[]{-7f,7f})BattleRod(fixedParts,"Aftermast standing stay",new Vector3(0,24,-30),new Vector3(side*5.0f,d.DeckHeight(-30+dz)+.1f,-30+dz),.025f,Rope,sides:3);}
   foreach(float z in new[]{11f,-12f}) {
    float top=z>0?18.6f:17.4f,radius=z>0?2.1f:1.85f;
    BattleRod(fixedParts,"Funnel base casing",new Vector3(0,8.7f,z),new Vector3(0,10.1f,z),radius+.18f,pale,sides:32);
    BattleRod(fixedParts,"Broad early cylindrical funnel",new Vector3(0,10,z),new Vector3(0,top,z),radius,funnel,sides:40);
    BattleRod(fixedParts,"Black funnel lip",new Vector3(0,top-.7f,z),new Vector3(0,top+.05f,z),radius+.04f,Black,sides:40);
    foreach(float y in new[]{11.5f,14.5f})BattleRod(fixedParts,"Funnel seam",new Vector3(0,y,z),new Vector3(0,y+.045f,z),radius+.025f,Iron,sides:24);
    // Light curved cap stays are visible above the funnel openings in the early view.
    foreach(int side in new[]{-1,1}) for(int i=0;i<12;i++) {
     float a=i*Mathf.PI/12,b=(i+1)*Mathf.PI/12;
     Vector3 u=side<0?Vector3.right:Vector3.forward;
     BattleRod(fixedParts,"Funnel cap grille",new Vector3(0,top+.08f,z)+u*(Mathf.Cos(a)*radius)+Vector3.up*(Mathf.Sin(a)*.6f),new Vector3(0,top+.08f,z)+u*(Mathf.Cos(b)*radius)+Vector3.up*(Mathf.Sin(b)*.6f),.025f,Iron,sides:3);
    }
    var outlet=new GameObject("Coal exhaust outlet").transform;outlet.SetParent(root,false);outlet.localPosition=new Vector3(0,top+.15f,z);outlet.gameObject.AddComponent<CruiserFunnel>();
   }
   float foreZ=BouvetReplacement.ForeGunZ,aftZ=BouvetReplacement.AfterGunZ,wingZ=BouvetReplacement.WingGunZ;
   float foreBase=BouvetReplacement.ForeGunHeight-BouvetReplacement.HeavyHouseAxis;
   float otherBase=BouvetReplacement.OtherHeavyHeight-BouvetReplacement.HeavyHouseAxis;
   BouvetTurret(root,"Forward 305 mm",new Vector3(0,foreBase,foreZ),3.2f,.305f,0,0,lightArmor,true);
   BouvetTurret(root,"After 305 mm",new Vector3(0,otherBase,aftZ),3.1f,.305f,3,180,lightArmor,true);
   foreach(int side in new[]{-1,1}) {
    float wingX=BouvetReplacement.WingGunX;
    BattleRod(fixedParts,"Balanced wing armored pillar",new Vector3(side*wingX,2.4f,wingZ),new Vector3(side*wingX,otherBase-.65f,wingZ),1.0f,darkArmor,sides:24);
    BouvetCone(fixedParts,"Balanced wing shallow pedestal cap",new Vector3(side*wingX,otherBase-.70f,wingZ),new Vector3(side*wingX,otherBase,wingZ),1.0f,2.6f,darkArmor);
    BouvetTurret(root,"Wing 274 mm",new Vector3(side*wingX,otherBase,wingZ),2.6f,.2744f,side,side*90,darkArmor,false);
    foreach(int end in new[]{-1,1}) {
     // Jane's plan shows an end pair and four smaller guns flanking the wing nest.
     // Only the heavy-gun axis heights are explicitly dimensioned on the page.
     float z=end>0?29:-43,level=end>0?5.8f:3.7f,x=end>0?6.9f:8.3f;
     BouvetSponson(fixedParts,d,"End secondary hull apron",side,x,z,level-1.3f,level,1.55f,hull);
     BouvetTurret(root,"End 138 mm",new Vector3(side*x,level,z),1.5f,.1386f,side,side*90,darkArmor,false);
     float lowerZ=wingZ+end*6.5f;BouvetSponson(fixedParts,d,"Amidship secondary hull apron",side,8.7f,lowerZ,2.7f,3.7f,1.5f,hull);
     BouvetTurret(root,"Amidship 138 mm",new Vector3(side*8.7f,3.7f,lowerZ),1.45f,.1386f,side,side*90,darkArmor,false);
    }
    // Keep the existing six representative light mounts and eighteen active slots.
    for(int i=0;i<3;i++){float z=-16+i*16;Box(fixedParts,"Light gun platform",new Vector3(side*4.1f,10.1f,z),new Vector3(2.4f,.18f,2.8f),pale);BattleRod(fixedParts,"Light gun platform brace",new Vector3(side*3.2f,8,z),new Vector3(side*5.0f,10.05f,z),.10f,pale,sides:12);BattleGun(fixedParts,new Vector3(side*4.3f,11,z),Vector3.right*side,.047f,side,.9f,pale);}
    // The 100 mm pieces are decorative; rule and operational gun slots are unchanged.
    foreach(float z in new[]{-19f,-7f,7f,15f}) {var go=new GameObject("Decorative 100 mm battery").transform;go.SetParent(fixedParts,false);go.localPosition=new Vector3(side*4.9f,10.8f,z);Box(fixedParts,"Outboard battery platform",new Vector3(side*4.8f,10.1f,z),new Vector3(1.8f,.16f,2.2f),pale);BattleGun(go,Vector3.zero,Vector3.right*side,.100f,side,.75f,pale);Object.DestroyImmediate(go.GetComponentInChildren<GunMount>());}
    foreach(float z in new[]{-8f,8f}) {
     BattleBoat(fixedParts,new Vector3(side*3.2f,11.0f,z));
     foreach(float dz in new[]{-2.3f,2.3f}) {
      BattleRod(fixedParts,"Boat crutch",new Vector3(side*3.2f,10.1f,z+dz),new Vector3(side*3.2f,10.7f,z+dz),.07f,pale,sides:10);
      BouvetDavit(fixedParts,side,z+dz,pale);
     }
    }
    for(int i=0;i<36;i++){float f=.1f+i*.8f/35,wl=d.At(d.waterlineWidths,f)*d.beam*.5f,dy=d.At(d.deckY,f),y=dy*.53f,width=BouvetSectionWidth(d,f,.53f),z=Mathf.Lerp(Mathf.Lerp(d.waterlineAft,d.waterlineFore,f),Mathf.Lerp(d.DeckAft,d.DeckFore,f),.53f);var p=new Vector3(side*(width+.015f),y,z);BattleRod(fixedParts,"Scuttle rim",p,p+Vector3.right*side*.035f,.12f,Iron,sides:8);BattleRod(fixedParts,"Scuttle dark glass",p+Vector3.right*side*.038f,p+Vector3.right*side*.045f,.085f,Black,sides:8);}
    foreach(float z in new[]{-51f,50f}) {float y=d.DeckHeight(z)+.05f;Box(fixedParts,"Mooring foot",new Vector3(side*2.4f,y,z),new Vector3(1.7f,.17f,1),Iron);foreach(float x in new[]{-.4f,.4f})BattleRod(fixedParts,"Mooring bollard",new Vector3(side*2.4f+x,y,z),new Vector3(side*2.4f+x,y+.8f,z),.18f,Iron,sides:16);}
    foreach(float z in new[]{-48f,-34f,44f,49f}){float y=d.DeckHeight(z);Box(fixedParts,"Weather deck hatch coaming",new Vector3(side*2.1f,y+.18f,z),new Vector3(1.2f,.3f,1.8f),pale);Box(fixedParts,"Hatch planked lid",new Vector3(side*2.1f,y+.36f,z),new Vector3(1.12f,.08f,1.7f),BattlePlankedDeck());BattleRod(fixedParts,"Hatch hinge",new Vector3(side*2.1f-.5f,y+.42f,z-.7f),new Vector3(side*2.1f+.5f,y+.42f,z-.7f),.04f,Iron,sides:12);}
   }
   float anchorY=d.DeckHeight(49);BattleRod(fixedParts,"Anchor capstan",new Vector3(0,anchorY,49),new Vector3(0,anchorY+.9f,49),.65f,Iron,sides:24);foreach(int side in new[]{-1,1})BattleAnchorCable(fixedParts,new Vector3(side*.8f,anchorY+.15f,48),new Vector3(side*2.3f,d.DeckHeight(53)+.15f,53));
   Combine(fixedParts,12);
   var rail=new GameObject("Individual sheer rail fittings").transform;rail.SetParent(root,false);
   foreach(int side in new[]{-1,1})for(int i=0;i<120;i++) {float f=.025f+i*.95f/120,g=.025f+(i+1)*.95f/120;var a=BouvetDeckEdge(d,f,side);var b=BouvetDeckEdge(d,g,side);BattleRod(rail,"Rail stanchion",a,a+Vector3.up*.95f,.028f,pale,sides:3);foreach(float y in new[]{.47f,.95f})BattleRod(rail,"Continuous sheer rail",a+Vector3.up*y,b+Vector3.up*y,.02f,pale,sides:3);}
   return root.gameObject;
  }
  // Authored rounded end shapes, not surveyed offsets. Waterline sampling stays
  // identical to the CPU/shader contact profile; rounding affects the deck and topsides.
  static float BouvetDeckWidth(ReplacementHullDefinition d,float f) {
   f=Mathf.Clamp01(f);float width=d.At(d.deckWidths,f);
   if(f<.05f){float t=f/.05f;float oval=d.deckWidths[1]*Mathf.Sqrt(Mathf.Max(0,2*t-t*t));width=Mathf.Lerp(width,oval,(1-t)*(1-t));}
   if(f>.95f){float t=(1-f)/.05f;float oval=d.deckWidths[19]*Mathf.Sqrt(Mathf.Max(0,2*t-t*t));width=Mathf.Lerp(width,oval,(1-t)*(1-t));}
   return width*d.beam*.5f;
  }
  static float BouvetSectionWidth(ReplacementHullDefinition d,float f,float height) {
   float ends=Mathf.Max(Mathf.SmoothStep(0,1,(f-.72f)/.28f),Mathf.SmoothStep(0,1,(.22f-f)/.22f));
   float power=Mathf.Lerp(1.6f,.85f,ends),wl=d.At(d.waterlineWidths,f)*d.beam*.5f;
   return Mathf.Lerp(wl,BouvetDeckWidth(d,f),Mathf.Pow(Mathf.Clamp01(height),power));
  }
  static float BouvetSkinWidth(ReplacementHullDefinition d,float z,float y) {
   float f=Mathf.InverseLerp(d.waterlineAft,d.waterlineFore,z),height=0;
   for(int i=0;i<5;i++){height=Mathf.Clamp01(y/d.At(d.deckY,f));f=Mathf.InverseLerp(Mathf.Lerp(d.waterlineAft,d.DeckAft,height),Mathf.Lerp(d.waterlineFore,d.DeckFore,height),z);}
   return BouvetSectionWidth(d,f,Mathf.Clamp01(y/d.At(d.deckY,f)));
  }
  static void BouvetSponson(Transform root,ReplacementHullDefinition d,string name,int side,float centre,float z,float bottom,float top,float radius,Material paint) {
   const int around=32,levels=6;var v=new List<Vector3>();var triangles=new List<int>();
   for(int row=0;row<levels;row++)for(int j=0;j<=around;j++) {
    float t=row/(float)(levels-1),a=-Mathf.PI*.5f+j*Mathf.PI/around,y=Mathf.Lerp(bottom,top,t);
    float zz=z+Mathf.Sin(a)*radius*Mathf.Lerp(1.6f,1,t),skin=BouvetSkinWidth(d,zz,y)+.012f;
    float rim=Mathf.Max(skin,centre+Mathf.Cos(a)*radius);
    v.Add(new Vector3(side*Mathf.Lerp(skin,rim,t*t*(3-2*t)),y,zz));
   }
   for(int row=0;row<levels-1;row++)for(int j=0;j<around;j++) {
    int a=row*(around+1)+j,b=a+1,c=a+around+1,e=c+1;
    triangles.AddRange(side>0?new[]{a,c,b,b,c,e}:new[]{a,b,c,b,e,c});
   }
   Part(name,root,Mesh(name,v,triangles),paint);
  }
  static void BouvetBridgeGallery(Transform root,float z,float y,float halfWidth,float halfLength,Material paint) {
   const float bevel=.6f;var ring=new[]{new Vector3(-halfWidth,0,-halfLength+bevel),new Vector3(-halfWidth+bevel,0,-halfLength),new Vector3(halfWidth-bevel,0,-halfLength),new Vector3(halfWidth,0,-halfLength+bevel),new Vector3(halfWidth,0,halfLength-bevel),new Vector3(halfWidth-bevel,0,halfLength),new Vector3(-halfWidth+bevel,0,halfLength),new Vector3(-halfWidth,0,halfLength-bevel)};
   var v=new List<Vector3>();var t=new List<int>();
   foreach(float h in new[]{0f,.18f})foreach(var p in ring)v.Add(p+new Vector3(0,y+h,z));
   for(int i=0;i<8;i++){int j=(i+1)%8;t.AddRange(new[]{i,j,i+8,j,j+8,i+8});}
   for(int i=1;i<7;i++){t.AddRange(new[]{0,i+1,i,8,8+i,8+i+1});}
   // Orient the closed gallery skin outwards.
   for(int i=0;i<t.Count;i+=3){int temp=t[i+1];t[i+1]=t[i+2];t[i+2]=temp;}
   Part("Bevelled bridge gallery",root,Mesh("Gallery deck",v,t),paint);
   for(int i=0;i<8;i++) {
    Vector3 a=ring[i]+new Vector3(0,y+.19f,z),b=ring[(i+1)%8]+new Vector3(0,y+.19f,z);
    int segments=Mathf.CeilToInt(Vector3.Distance(a,b)/1.6f);
    for(int j=0;j<segments;j++) {
     var p=Vector3.Lerp(a,b,j/(float)segments);BattleRod(root,"Gallery stanchion",p,p+Vector3.up*.8f,.025f,paint,sides:3);
    }
    foreach(float h in new[]{.4f,.8f})BattleRod(root,"Gallery rail",a+Vector3.up*h,b+Vector3.up*h,.025f,paint,sides:3);
   }
  }
  static Vector3 BouvetDeckEdge(ReplacementHullDefinition d,float f,int side)=>new Vector3(side*Mathf.Max(0,BouvetDeckWidth(d,f)-.12f),d.At(d.deckY,f)+.045f,Mathf.Lerp(d.DeckAft,d.DeckFore,f));
  static void BouvetRoundRail(Transform root,float z,float y,float radius,int n,Material paint){for(int i=0;i<n;i++){float a=i*Mathf.PI*2/n,b=(i+1)*Mathf.PI*2/n;var p=new Vector3(Mathf.Cos(a)*radius,y,z+Mathf.Sin(a)*radius);var q=new Vector3(Mathf.Cos(b)*radius,y,z+Mathf.Sin(b)*radius);BattleRod(root,"Top stanchion",p,p+Vector3.up*.85f,.025f,paint,sides:3);foreach(float h in new[]{.42f,.85f})BattleRod(root,"Top guard rail",p+Vector3.up*h,q+Vector3.up*h,.022f,paint,sides:3);}}
  static void BouvetCone(Transform root,string name,Vector3 bottom,Vector3 top,float r0,float r1,Material paint,float zScale=1){const int n=64;var v=new List<Vector3>();var t=new List<int>();for(int level=0;level<2;level++)for(int i=0;i<n;i++){float a=i*Mathf.PI*2/n;v.Add((level==0?bottom:top)+new Vector3(Mathf.Cos(a),0,Mathf.Sin(a)*zScale)*(level==0?r0:r1));}for(int i=0;i<n;i++){int j=(i+1)%n;t.AddRange(new[]{i,i+n,j,j,i+n,j+n});}Part(name,root,Mesh(name,v,t),paint);}
  static void BouvetDavit(Transform root,int side,float z,Material paint) {
   BattleRod(root,"Boat davit upright",new Vector3(side*4.3f,9.5f,z),new Vector3(side*4.3f,12.7f,z),.095f,paint,sides:10);
   for(int i=0;i<10;i++) {
    float a=i*Mathf.PI*.5f/10,b=(i+1)*Mathf.PI*.5f/10;
    BattleRod(root,"Curved boat davit",new Vector3(side*(3.2f+1.1f*Mathf.Cos(a)),12.7f+1.1f*Mathf.Sin(a),z),new Vector3(side*(3.2f+1.1f*Mathf.Cos(b)),12.7f+1.1f*Mathf.Sin(b),z),.095f,paint,sides:6);
   }
   BattleRod(root,"Boat fall",new Vector3(side*3.2f,13.8f,z),new Vector3(side*3.2f,11.4f,z),.025f,Rope,sides:3);
  }
  static void BouvetTurret(Transform root,string name,Vector3 pos,float radius,float bore,int group,float bearing,Material paint,bool trainable) {
   var tr=new GameObject(name).transform;tr.SetParent(root,false);tr.localPosition=pos;tr.localRotation=Quaternion.Euler(0,bearing,0);tr.gameObject.AddComponent<TurretAssembly>();if(trainable)tr.gameObject.AddComponent<CruiserTurret>().group=group;
   float height=bore<.2f?1.55f:2.45f,axis=height*.61f;
   BattleRod(tr,"Supported barbette",Vector3.down*.12f,Vector3.up*.48f,radius*.97f,paint,sides:32);
   const int n=64;var v=new List<Vector3>();var t=new List<int>();
   for(int level=0;level<4;level++)for(int i=0;i<n;i++) {
    float a=i*Mathf.PI*2/n,y=new[]{.35f,.52f,height-.16f,height}[level],r=radius*(level==0?.97f:level==3?.94f:1);
    v.Add(new Vector3(Mathf.Cos(a)*r,y,Mathf.Sin(a)*r*1.08f));
   }
   for(int level=0;level<3;level++)for(int i=0;i<n;i++){int a=level*n+i,b=level*n+(i+1)%n;t.AddRange(new[]{a,a+n,b,b,a+n,b+n});}
   for(int end=0;end<2;end++){int c=v.Count;v.Add(new Vector3(0,end==0?.35f:height,0));for(int i=0;i<n;i++){int a=end*3*n+i,b=end*3*n+(i+1)%n;t.AddRange(end==0?new[]{c,a,b}:new[]{c,b,a});}}
   Part("Low cylindrical French gunhouse",tr,Mesh(name+" shallow roof armor",v,t),paint);
   float scale=bore<.2f?.65f:1;
   Box(tr,"Gunhouse access hatch",new Vector3(0,height+.04f,-radius*.45f),new Vector3(.8f*scale,.08f,.6f*scale),paint);
   foreach(int side in new[]{-1,1}) {
    BattleRod(tr,"Hatch lifting handle",new Vector3(side*.23f*scale,height+.08f,-radius*.45f),new Vector3(side*.23f*scale,height+.20f,-radius*.45f),.025f,Iron,sides:4);
    BattleRod(tr,"Gun mounting trunnion",new Vector3(side*radius*.70f,axis,radius*.50f),new Vector3(side*radius*.85f,axis,radius*.50f),bore*.6f,Iron,sides:12);
   }
   BattleGun(tr,new Vector3(0,axis,radius*.72f),Vector3.forward,bore,group);Combine(tr,1);
  }
  static void BouvetLoft(Transform root,ReplacementHullDefinition d,Material paint){const int stations=256,rings=64;var v=new List<Vector3>();var t=new List<int>();var dv=new List<Vector3>();var dt=new List<int>();var uv=new List<Vector2>();
   for(int i=0;i<=stations;i++){float f=i/(float)stations,wl=d.At(d.waterlineWidths,f)*d.beam*.5f,dw=BouvetDeckWidth(d,f),dy=d.At(d.deckY,f),ky=d.At(d.keelY,f),wz=Mathf.Lerp(d.waterlineAft,d.waterlineFore,f),dz=Mathf.Lerp(d.DeckAft,d.DeckFore,f),kz=Mathf.Lerp(d.keelAft,d.keelFore,f);
    for(int j=0;j<16;j++)for(int step=0;step<4;step++){float q=j+step/4f,x,y;if(q<=2){y=dy*(1-q/2);x=-BouvetSectionWidth(d,f,y/dy);}else if(q<=12){float a=(q-2)/10*Mathf.PI;x=-wl*Mathf.Cos(a);y=ky*Mathf.Pow(Mathf.Max(0,Mathf.Sin(a)),.72f);}else if(q<=14){y=dy*(q-12)/2;x=BouvetSectionWidth(d,f,y/dy);}else{y=dy;x=Mathf.Lerp(dw,-dw,(q-14)/2);}float z=y>=0?Mathf.Lerp(wz,dz,y/Mathf.Max(dy,.001f)):Mathf.Lerp(wz,kz,y/Mathf.Min(ky,-.001f));v.Add(new Vector3(x,y,z));}
    dv.Add(new Vector3(-dw,dy+.035f,dz));dv.Add(new Vector3(dw,dy+.035f,dz));uv.Add(new Vector2(-dw/3.3f,dz/6));uv.Add(new Vector2(dw/3.3f,dz/6));if(i<stations){int a=i*2;dt.AddRange(new[]{a,a+2,a+1,a+1,a+2,a+3});}
   }
   for(int i=0;i<stations;i++)for(int j=0;j<rings;j++){int a=i*rings+j,b=i*rings+(j+1)%rings;t.AddRange(new[]{a,b,a+rings,b,b+rings,a+rings});}
   Part("Bouvet distinct tumblehome hull",root,Mesh("Bouvet interpreted station hull",v,t),paint);Part("Bouvet fitted sheer deck",root,Mesh("Bouvet stepped sheer deck",dv,dt,uv),BattlePlankedDeck());
  }
 }
}
