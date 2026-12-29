using System;
using System.Collections.Generic;
using UnityEngine;
using FerramAerospaceResearch;

// Test doubles model API signatures, with no KSP or FAR dependency.
public class CelestialBody {}
public class Vessel {}
public class Part {
    public HashSet<string> Modules = new HashSet<string>();
    public Vessel vessel=new Vessel();
    public Func<Part,Vector3,Vector3> Modifier;
}
namespace UnityEngine {
    public struct Vector3 {
        public float x,y,z;
        public float sqrMagnitude=>x*x+y*y+z*z;
        public static Vector3 zero=>default(Vector3);
    }
}
public class AssemblyLoader {
    public System.Reflection.Assembly assembly=typeof(AssemblyLoader).Assembly;
    public static List<AssemblyLoader> loadedAssemblies=new List<AssemblyLoader>();
}
namespace FerramAerospaceResearch {
    public static class FARAPI {
        public static Func<Part,Vector3,Vector3> GetPartAeroForceModifier(Part p)=>p.Modifier;
        public static void SetPartAeroForceModifier(Part p,Func<Part,Vector3,Vector3> fn)=>p.Modifier=fn;
    }
    public static class FARAtmosphere {
        public static Vector3 sample;
        public static Vector3 GetWind(CelestialBody b,Part p,Vector3 pos)=>sample;
    }
}
namespace ReAtmo {
    public class EnvironmentFeature {
        public bool simulating;
        public int previousMode;
        public Loads flight=new Loads();
        public class Loads { public Vector3 lastForce; public Vessel vessel; }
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
    static void Main(){
        var part=new Part();
        var link=new AeroLink();
        link.Attach(part);
        Require(!link.Conflict && link.Wind(null,Vector3.zero).sqrMagnitude==0,"absent mods");
        link.Detach();
        AssemblyLoader.loadedAssemblies.Add(new AssemblyLoader());
        var scene=ReAtmo.Rendering.FeatureRegistry.feature;
        scene.simulating=true;scene.previousMode=2;
        scene.flight.vessel=part.vessel;scene.flight.lastForce=new Vector3{y=120};
        var legacy=new AeroLink();
        var bind=typeof(AeroLink).GetMethod("AttachWeather",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic);
        bind.Invoke(legacy,null);
        bool replace;
        Require(legacy.Weather(part.vessel,out replace).y==120 && replace,"weather load");
        Require(legacy.Weather(new Vessel(),out replace).y==0 && !replace,"wrong vessel");
        scene.previousMode=0;
        Require(legacy.Weather(part.vessel,out replace).y==120 && !replace,"delta only");
        scene.simulating=false;
        Require(legacy.Weather(part.vessel,out replace).y==0,"inactive weather");
        legacy.Detach();
        scene.simulating=true;
        part.Modules.Add("FARAeroPartModule");
        link=new AeroLink();link.Attach(part);
        Require(link.Weather(part.vessel,out replace).y==0,"FAR takes priority");
        Require(!link.Conflict && part.Modifier!=null,"own part registered");
        FARAtmosphere.sample=new Vector3{x=13,y=-3,z=18};
        Require(link.Wind(null,Vector3.zero).y==-3,"signed vertical wind");
        Require(part.Modifier(part,FARAtmosphere.sample).sqrMagnitude==0,"no duplicate force");
        FARAtmosphere.sample=new Vector3{x=float.NaN};
        Require(link.Wind(null,Vector3.zero).sqrMagnitude==0,"invalid wind");
        link.Detach();Require(part.Modifier==null,"unload");
        Func<Part,Vector3,Vector3> third=(p,f)=>f;
        part.Modifier=third;link=new AeroLink();link.Attach(part);
        Require(link.Conflict && part.Modifier==third,"respect existing provider");
        link.Detach();Require(part.Modifier==third,"respect on detach");
        part.Modifier=null;link=new AeroLink();link.Attach(part);
        part.Modifier=third;link.Wind(null,Vector3.zero);
        Require(link.Conflict,"detect a later takeover");
        link.Detach();Require(part.Modifier==third,"preserve takeover");
        Console.WriteLine("PASS: absent mods, weather modes and vessel isolation, FAR priority, FAR wind, invalid sample, part-only mask, teardown and modifier conflicts");
    }
}
