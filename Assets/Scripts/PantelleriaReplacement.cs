using System;
using UnityEngine;
namespace Ironclads {
    [Serializable] public sealed class ReplacementHullDefinition
    {
        public string name,coverage;public float loa,lbp,waterlineAft,waterlineFore,beam,draft,foreMastZ,aftMastZ,mastTop;
        public float[] fractions,waterlineWidths,deckWidths,keelY,deckY;public string[] sources;
        public bool roundCounter;
        public float At(float[] values,float f){float t=Mathf.Clamp01(f)*20;int i=Mathf.Min(19,Mathf.FloorToInt(t));return Mathf.Lerp(values[i],values[i+1],t-i);}
        public float Width(float[] values,float f)=>roundCounter&&f<.05f?Mathf.Lerp(values[0],values[1],Mathf.Sqrt(Mathf.Clamp01(f*20))):At(values,f);
        public float WaterlineWidth(float z)=>z<waterlineAft||z>waterlineFore?0:Width(waterlineWidths,Mathf.InverseLerp(waterlineAft,waterlineFore,z))*beam*.5f;
        public float deckAft,deckFore,keelAft,keelFore;
        public float DeckAft=>deckAft==0?-loa*.5f:deckAft;public float DeckFore=>deckFore==0?loa*.5f-4.5f:deckFore;
        public float DeckHeight(float z)=>At(deckY,Mathf.InverseLerp(DeckAft,DeckFore,z));
    }
    public abstract class PantelleriaReplacement : MonoBehaviour {
        public Transform[] turretRoots,assemblyRoots,exhaustOutlets;public int[] turretGroups;
        public abstract ReplacementHullDefinition Hull {get;}public abstract int ShipIndex {get;}
        public abstract float WashProfile {get;}protected abstract string WaterlinePrefix {get;}
        BattleshipClass motion;
        public BattleshipClass MotionModel {get{if(motion==null){var c=PantelleriaScenario.Ships[ShipIndex].model;motion=new BattleshipClass(Hull.name,Hull.waterlineFore-Hull.waterlineAft,Hull.beam,c.speed,c.bore,c.fore,c.aft,c.secondary,c.funnels,c.layout,c.open,c.tumblehome);}return motion;}}
        public void BindRuntime() {
            if(assemblyRoots!=null)foreach(var root in assemblyRoots)if(root.GetComponent<TurretAssembly>()==null)root.gameObject.AddComponent<TurretAssembly>();
            for(int i=0;i<turretRoots.Length;i++){var root=turretRoots[i];if(root.GetComponent<TurretAssembly>()==null)root.gameObject.AddComponent<TurretAssembly>();var turret=root.GetComponent<CruiserTurret>();if(turret==null)turret=root.gameObject.AddComponent<CruiserTurret>();turret.group=turretGroups[i];}
            foreach(var outlet in exhaustOutlets)if(outlet.GetComponent<CruiserFunnel>()==null)outlet.gameObject.AddComponent<CruiserFunnel>();
        }
        public float HalfWidth(float z)=>Hull.WaterlineWidth(z);
        public void PushWaterline(){Shader.SetGlobalFloatArray(WaterlinePrefix+"WaterlineWidths",Hull.waterlineWidths);Shader.SetGlobalVector(WaterlinePrefix+"WaterlineBounds",new Vector4(Hull.waterlineAft,Hull.waterlineFore,0,0));}
    }
}
