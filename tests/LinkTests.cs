using System;
using System.Collections.Generic;
using UnityEngine;
using FerramAerospaceResearch;

// Test doubles model API signatures, with no KSP or FAR dependency.
public class CelestialBody {
    public GameObject scaledBody;
    public Transform transform=new Transform();
}
public class Vessel {public CelestialBody mainBody;}
public static class Planetarium { public static double GetUniversalTime()=>87432.125; }
public class Part {
    public HashSet<string> Modules = new HashSet<string>();
    public Vessel vessel=new Vessel();
    public Func<Part,Vector3,Vector3> Modifier;
}
namespace UnityEngine {
    public struct Quaternion { public float x; }
    public class Transform { public Quaternion rotation; }
    public class GameObject { public Transform transform=new Transform(); }
    public struct Vector3 {
        public float x,y,z;
        public float sqrMagnitude=>x*x+y*y+z*z;
        public static Vector3 zero=>default(Vector3);
    }
}
public class AssemblyLoader {
    public class FixtureAssembly {
        public bool far,weather;
        public Type GetType(string name){
            if(name.StartsWith("ReAtmo.") ? !weather : !far)return null;
            return typeof(AssemblyLoader).Assembly.GetType(name);
        }
    }
    public FixtureAssembly assembly=new FixtureAssembly();
    public static List<AssemblyLoader> loadedAssemblies=new List<AssemblyLoader>();
}
namespace FerramAerospaceResearch {
    public static class FARAPI {
        public static Func<Part,Vector3,Vector3> GetPartAeroForceModifier(Part p)=>p.Modifier;
        public static void SetPartAeroForceModifier(Part p,Func<Part,Vector3,Vector3> fn)=>p.Modifier=fn;
    }
    public static class FARAtmosphere {
        class Dispatcher { public bool IsCustom {get;set;} }
        static readonly Dispatcher windFunction=new Dispatcher();
        public static void CustomWind(bool custom){windFunction.IsCustom=custom;}
        // Pressure can be customized even while wind is at its default.
        public static bool IsCustom=>true;
        public static Vector3 sample;
        public static Vector3 position;
        public static Part owner;
        public static CelestialBody body;
        public static Vector3 GetWind(CelestialBody b,Part p,Vector3 pos){
            position=pos;owner=p;body=b;return sample;
        }
    }
}
namespace ReAtmo.RenderCore {
    public static class WindField { public static bool Enabled=true; }
}
namespace ReAtmo {
    public class EnvironmentFeature {
        public class Setting { public bool Value {get;set;}=true; }
        public Setting wind=new Setting(),affectVessel=new Setting();
        public bool IsRunning {get;set;}=true;
        public bool externalAero=true;
        public static int samples;
        public static Vessel sampled;
        public static float rotation;
        public static double time;
        public static Vector3 local=new Vector3{x=9,y=-7};
        static Vector3 VesselWind(Vessel craft,Quaternion frame,double ut){
            samples++;sampled=craft;rotation=frame.x;time=ut;return local;
        }
        public bool simulating;
        public Loads flight=new Loads();
        public class Loads { public Vector3 lastForce; public Vessel vessel; public int replaced; }
    }
}
namespace ReAtmo.Rendering {
    public static class FeatureRegistry {
        public static ReAtmo.EnvironmentFeature feature=new ReAtmo.EnvironmentFeature();
        public static T Get<T>() where T:class=>feature as T;
    }
}
internal static class LinkTests {
    static void Require(bool ok,string msg){if(!ok)throw new Exception(msg);}
    static void CheckWindSources(AeroLink link,Part part,CelestialBody body){
        var scene=ReAtmo.Rendering.FeatureRegistry.feature;
        scene.simulating=false;
        part.vessel.mainBody=body;
        body.scaledBody=new GameObject();
        body.scaledBody.transform.rotation=new Quaternion{x=.8f};
        body.transform.rotation=new Quaternion{x=.4f};
        FARAtmosphere.sample=Vector3.zero;
        Require(!link.AllowWeatherWind && link.Wind(body,Vector3.zero).x==0,"local weather disabled by default");
        link.AllowWeatherWind=true;
        FARAtmosphere.CustomWind(true);
        Require(link.Wind(body,Vector3.zero).x==0 && ReAtmo.EnvironmentFeature.samples==0,"custom calm provider wins");
        FARAtmosphere.CustomWind(false);
        Require(link.Wind(body,Vector3.zero).y==-7 && link.Status.Contains("ReAtmo wind"),"opted-in local weather");
        Require(ReAtmo.EnvironmentFeature.sampled==part.vessel && ReAtmo.EnvironmentFeature.rotation==.8f &&
                ReAtmo.EnvironmentFeature.time==Planetarium.GetUniversalTime(),"scaled frame, own vessel and UT");
        body.scaledBody=null;
        Require(link.Wind(body,Vector3.zero).x==9 && ReAtmo.EnvironmentFeature.rotation==.4f,"unscaled body rotation");
        FARAtmosphere.CustomWind(true);
        FARAtmosphere.sample=new Vector3{x=-5};
        Require(link.Wind(body,Vector3.zero).x==-5 && link.Status.Contains("FAR wind"),"live provider takes priority");
        FARAtmosphere.CustomWind(false);
        FARAtmosphere.sample=Vector3.zero;
        scene.wind.Value=false;
        Require(link.Wind(body,Vector3.zero).x==0,"wind off");
        scene.wind.Value=true;scene.affectVessel.Value=false;
        Require(link.Wind(body,Vector3.zero).x==0,"visual wind only");
        scene.affectVessel.Value=true;scene.externalAero=false;
        Require(link.Wind(body,Vector3.zero).x==0,"FAR delegation not confirmed");
        scene.externalAero=true;scene.simulating=true;
        Require(link.Wind(body,Vector3.zero).x==0,"never duplicate weather physics");
        scene.simulating=false;scene.IsRunning=false;
        Require(link.Wind(body,Vector3.zero).x==0,"disabled environment");
        scene.IsRunning=true;ReAtmo.RenderCore.WindField.Enabled=false;
        Require(link.Wind(body,Vector3.zero).x==0,"disabled field");
        ReAtmo.RenderCore.WindField.Enabled=true;
        Require(link.Wind(new CelestialBody(),Vector3.zero).x==0,"wrong body");
        Require(ReAtmo.EnvironmentFeature.samples==2,"no sampling while gated");
        ReAtmo.EnvironmentFeature.local.x=float.NaN;
        Require(link.Wind(body,Vector3.zero).x==0 && link.Status.Contains("FAR wind"),"invalid weather falls back to FAR");
        ReAtmo.EnvironmentFeature.local.x=9;
        link.AllowWeatherWind=false;
        Require(link.Wind(body,Vector3.zero).x==0,"opt out live");
    }
    static void Main(){
        var part=new Part();
        var link=new AeroLink();
        link.Attach(part);
        Require(!link.Conflict && link.Wind(null,Vector3.zero).sqrMagnitude==0,"absent mods");
        link.Detach();
        var mods=new AssemblyLoader();
        AssemblyLoader.loadedAssemblies.Add(mods);
        mods.assembly.weather=true;
        var scene=ReAtmo.Rendering.FeatureRegistry.feature;
        scene.simulating=true;scene.flight.replaced=1;
        scene.flight.vessel=part.vessel;scene.flight.lastForce=new Vector3{y=120};
        var legacy=new AeroLink();
        legacy.Attach(part);
        bool replace;
        Require(legacy.Weather(part.vessel,out replace).y==120 && replace,"weather load");
        Require(legacy.Weather(new Vessel(),out replace).y==0 && !replace,"wrong vessel");
        scene.flight.lastForce=Vector3.zero;
        Require(legacy.Weather(part.vessel,out replace).sqrMagnitude==0 && replace,"zero load on a replaced body");
        scene.flight.lastForce=new Vector3{x=float.NaN};
        Require(legacy.Weather(part.vessel,out replace).sqrMagnitude==0 && !replace,"invalid load");
        scene.flight.lastForce=new Vector3{y=120};scene.flight.replaced=0;
        Require(legacy.Weather(part.vessel,out replace).y==120 && !replace,"delta only");
        scene.simulating=false;
        scene.flight.replaced=1;
        Require(legacy.Weather(part.vessel,out replace).y==0 && !replace,"inactive weather");
        legacy.Detach();
        scene.simulating=true;
        Require(legacy.Weather(part.vessel,out replace).sqrMagnitude==0 && !replace,"detached weather");
        part.Modules.Add("FARAeroPartModule");
        link.Attach(part);
        Require(link.Conflict && part.Modifier==null,"FAR module without compatible API");
        mods.assembly.far=true;
        link.Attach(part);
        Require(link.Weather(part.vessel,out replace).y==0,"FAR takes priority");
        Require(!link.Conflict && part.Modifier!=null,"own part registered");
        FARAtmosphere.sample=new Vector3{x=13,y=-3,z=18};
        var body=new CelestialBody();
        Require(link.Wind(body,new Vector3{x=19}).y==-3,"signed vertical wind");
        Require(FARAtmosphere.body==body && FARAtmosphere.position.x==19 && FARAtmosphere.owner==part,"world sample context");
        Require(part.Modifier(part,FARAtmosphere.sample).sqrMagnitude==0,"no duplicate force");
        var second=new Part();
        second.Modules.Add("FARAeroPartModule");
        Require(part.Modifier(second,FARAtmosphere.sample).x==13,"never mask another part");
        CheckWindSources(link,part,body);
        var other=new AeroLink();other.Attach(part);
        Require(other.Conflict,"duplicate controller cannot claim ownership");
        other.Detach();
        Require(part.Modifier!=null,"duplicate controller cannot detach the owner");
        link.Attach(second);
        Require(part.Modifier==null && second.Modifier!=null,"rebind releases original part");
        link.Attach(part);
        Require(part.Modifier!=null && second.Modifier==null,"return to original part");
        FARAtmosphere.sample=new Vector3{x=float.NaN};
        Require(link.Wind(null,Vector3.zero).sqrMagnitude==0,"invalid wind");
        link.Detach();Require(part.Modifier==null,"unload");
        FARAtmosphere.sample=new Vector3{x=17};
        Require(link.Wind(body,Vector3.zero).sqrMagnitude==0 && !link.Conflict && link.Status=="RVJet","clean detached state");
        Func<Part,Vector3,Vector3> third=(p,f)=>f;
        part.Modifier=third;link=new AeroLink();link.Attach(part);
        Require(link.Conflict && part.Modifier==third,"respect existing provider");
        link.Detach();Require(part.Modifier==third,"respect on detach");
        part.Modifier=null;link=new AeroLink();link.Attach(part);
        link.AllowWeatherWind=true;
        int count=ReAtmo.EnvironmentFeature.samples;
        part.Modifier=third;link.Wind(body,Vector3.zero);
        Require(ReAtmo.EnvironmentFeature.samples==count,"no weather after ownership loss");
        Require(link.Conflict,"detect a later takeover");
        link.Detach();Require(part.Modifier==third,"preserve takeover");
        Console.WriteLine("PASS: mod discovery, ReAtmo replacement, opt-in wind gates, live FAR priority, body orientation/UT, invalid samples, per-part ownership, rebind, teardown and conflicts");
    }
}
