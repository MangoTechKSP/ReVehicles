// Editor-only integration harness. The supplied CloudLightApi.cs is compiled
// unchanged. These doubles supply the narrow KSP and weather dependencies.
// No part of this test or the provider is built into ReVehicles.dll.
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.Rendering;

namespace ReAtmo
{
    internal class Vessel { public bool loaded=true,packed=false; }
    internal class Part:MonoBehaviour { public Vessel vessel; }
    internal static class FlightGlobals { public static Vessel ActiveVessel; }
    internal static class HighLogic { public static bool LoadedSceneIsFlight=true; }
    internal static class VolumeCloudPass {
        internal static float CrownKm(List<RenderCore.Layer> layers,RenderCore.Layer layer)=>0;
    }
    internal static class PlanetPasses {
        internal static Matrix4x4 LayerMatrix(RenderCore.PlanetView view,RenderCore.Field f)=>Matrix4x4.identity;
    }
    internal static class EarthWeather {
        internal static int CycloneCount(double time)=>0;
        internal static Vector4 Cyclone(double time,int i,out Vector4 data){data=Vector4.zero;return data;}
    }
}
namespace ReAtmo.RenderCore
{
    internal class Field {
        internal bool NativeAtlas=>false;
        internal bool AnnualWeather=>false;
        internal bool Cirrus=>false;
        internal double ForecastTime(double time)=>time;
    }
    internal class Layer {
        internal float BottomKm=1,ThicknessKm=1;
        internal Field Flat=new Field();
    }
    internal class PlanetView {
        internal Matrix4x4 AtmosphereFrame=Matrix4x4.identity;
        internal Vector3 CameraPosKm=new Vector3(0,6372.5f,0);
        internal float RadiusKm=6371;
        internal double Time=0;
        internal List<Layer> Volumes=new List<Layer>{new Layer()};
    }
}
internal sealed partial class Jet
{
    internal void CheckPulse(float phase){blink=phase;LightStep(0);}
}

public static class CloudProbe
{
    static void Require(bool ok,string message){if(!ok)throw new Exception(message);}
    public static void Run()
    {
        var view=new ReAtmo.RenderCore.PlanetView();
        var camera=new GameObject("Cloud integration test").AddComponent<Camera>();
        camera.transform.position=new Vector3(0,6,-60);
        camera.transform.forward=Vector3.forward;
        camera.fieldOfView=88;
        var method=typeof(ReAtmo.CloudLightApi).GetMethod("SubmitV1",BindingFlags.Public|BindingFlags.Static);
        var submit=(Jet.CloudEmitter)Delegate.CreateDelegate(typeof(Jet.CloudEmitter),method);
        var cb=new CommandBuffer();
        int window=Shader.PropertyToID("_RV_LampWindow");
        int Bind(int budget){
            cb.Clear();
            ReAtmo.CloudLightApi.Unbind(cb);
            bool used=ReAtmo.CloudLightApi.Bind(cb,camera,view,budget);
            Graphics.ExecuteCommandBuffer(cb);
            var sample=Shader.GetGlobalVector(window);
            Require(used==(sample.z>0)&&(!used||sample.x<sample.y),"Invalid cloud light window "+sample);
            return Mathf.RoundToInt(sample.z);
        }
        foreach(Airliner type in Enum.GetValues(typeof(Airliner))){
            var vessel=ReAtmo.FlightGlobals.ActiveVessel=new ReAtmo.Vessel();
            var anchor=new GameObject("Aircraft test");
            anchor.AddComponent<ReAtmo.Part>().vessel=vessel;
            var jet=new Jet(anchor.transform,type);
            void Select(bool strobe,bool beacon,bool landing,bool taxi,bool turn,bool ground,float gear=1){
                jet.ExtendedLights(strobe,turn,false,false,gear,ground);
                jet.SetLights(landing,taxi,beacon,false,gear);
                ReAtmo.CloudLightApi.Reset();
            }
            int Submit(float phase){jet.CheckPulse(phase);return jet.SubmitCloudLights(submit);}
            Select(true,true,true,true,true,true);
            Require(Submit(.01f)==6&&Bind(100)==4&&Bind(50)==2,type+" budget");
            Vector4 first=Shader.GetGlobalVectorArray("_RV_LampPos")[0];
            var delta=new Vector3(4000,-3000,1132);
            anchor.transform.position+=delta;camera.transform.position+=delta;
            Require(Bind(100)==4&&(Shader.GetGlobalVectorArray("_RV_LampPos")[0]-first).sqrMagnitude<1e-9f,type+" floating origin");
            anchor.transform.position-=delta;camera.transform.position-=delta;
            view.Volumes[0].BottomKm=5;
            Require(Bind(100)==0,type+" clear deck");
            view.Volumes[0].BottomKm=1;
            vessel.packed=true;
            Require(Bind(100)==0&&Submit(.01f)==0,type+" packed");
            vessel.packed=false;
            Select(true,false,false,false,false,true);
            Require(Submit(.01f)==3&&Bind(100)==3,type+" three strobes");
            ReAtmo.CloudLightApi.Reset();
            Require(Submit(.18f)==(jet.neo?2:0),type+" wing repetition");
            Select(false,true,false,false,false,true);
            Require(Submit(.61f)==2&&Bind(100)==2,type+" beacons");
            Select(false,false,false,true,true,true);
            int taxiCount=type==Airliner.Max8||type==Airliner.Max9?4:3;
            Require(Submit(.35f)==taxiCount,type+" taxi and turnoff");
            if(JetModel.IsJumbo(type)||JetModel.Is757(type)||JetModel.Is767(type)||JetModel.Is777(type)||JetModel.Is787(type)||type==Airliner.A333||type==Airliner.Concorde){
                Select(false,false,false,true,true,false);
                Require(Submit(.35f)==0,type+" airborne turnoff");
            }
            Select(false,false,false,true,true,false,0);
            Require(Submit(.35f)==0,type+" gear up");
            Select(false,false,true,false,false,false,0);
            Require(Submit(.35f)==2&&Bind(100)==2,type+" landing");
            ReAtmo.FlightGlobals.ActiveVessel=new ReAtmo.Vessel();
            Require(Bind(100)==0&&Submit(.35f)==0,type+" owner change");
            ReAtmo.FlightGlobals.ActiveVessel=vessel;
            Select(false,false,false,false,false,true);
            Require(Submit(.61f)==0&&Bind(100)==0,type+" extinguish");
            ReVehicles.CloudLightBridge.Unregister(jet.root);
            UnityEngine.Object.DestroyImmediate(anchor);
            Debug.Log("RVTEST Cloud API "+type+" passed");
        }
        cb.Release();
        UnityEngine.Object.DestroyImmediate(camera.gameObject);
    }
}
