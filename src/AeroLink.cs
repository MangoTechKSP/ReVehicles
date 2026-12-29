using System;
using System.Reflection;
using System.Linq.Expressions;
using UnityEngine;

// One adapter per aircraft. Never register a global wind function or change
// another part's modifier. The scene owns the lifetime of all delegates.
internal sealed class AeroLink
{
    static T Bind<T>(string name,string method) where T:class
    {
        foreach(var item in AssemblyLoader.loadedAssemblies){
            var t=item.assembly.GetType(name);
            if(t==null)continue;
            foreach(var m in t.GetMethods(BindingFlags.Static|BindingFlags.Public)){
                if(m.Name!=method)continue;
                var fn=Delegate.CreateDelegate(typeof(T),m,false) as T;
                if(fn!=null)return fn;
            }
        }
        return null;
    }

    // ReAtmo 1.5.13 has no public load event. Compile a read-only accessor
    // once and fail closed on any schema change. Never apply its force again.
    Func<Vessel,Vector3> weatherLoad;
    Func<Vessel,bool> replacesBody;
    void AttachWeather()
    {
        foreach(var item in AssemblyLoader.loadedAssemblies){
            var registry=item.assembly.GetType("ReAtmo.Rendering.FeatureRegistry");
            var env=item.assembly.GetType("ReAtmo.EnvironmentFeature");
            if(registry==null || env==null)continue;
            Status="RVJet + ReAtmo (no telemetry)";
            try{
                var method=registry.GetMethod("Get",BindingFlags.Public|BindingFlags.Static);
                var feature=method.MakeGenericMethod(env).Invoke(null,null);
                if(feature==null)return;
                var root=Expression.Constant(feature,env);
                var flight=Expression.Field(root,"flight");
                var target=Expression.Parameter(typeof(Vessel),"craft");
                var valid=Expression.AndAlso(Expression.Field(root,"simulating"),
                    Expression.ReferenceEqual(Expression.Field(flight,"vessel"),target));
                var load=Expression.Condition(valid,Expression.Field(flight,"lastForce"),Expression.Default(typeof(Vector3)));
                // ReAtmo can skip a shielded, submerged or kinematic part even
                // in a replacement mode. Conversely, a replaced body can have
                // zero net load. RVJet queries only its single-part vessel.
                var replaced=Expression.GreaterThan(Expression.Field(flight,"replaced"),Expression.Constant(0));
                replacesBody=Expression.Lambda<Func<Vessel,bool>>(Expression.AndAlso(valid,replaced),target).Compile();
                weatherLoad=Expression.Lambda<Func<Vessel,Vector3>>(load,target).Compile();
                Status="RVJet + ReAtmo";
            }catch(Exception){weatherLoad=null;replacesBody=null;}
            return;
        }
    }
    internal Vector3 Weather(Vessel craft,out bool body)
    {
        body=false;
        if(weatherLoad!=null && craft!=null){
            try{
                Vector3 v=weatherLoad(craft);
                if(v.sqrMagnitude<1e10f){
                    body=replacesBody(craft);
                    return v;
                }
            }catch(Exception){weatherLoad=null;replacesBody=null;Status="RVJet + ReAtmo (no telemetry)";}
        }
        return Vector3.zero;
    }
    const string Far="FerramAerospaceResearch.";
    Func<CelestialBody,Part,Vector3,Vector3> wind;
    Func<Part,Func<Part,Vector3,Vector3>> read;
    Action<Part,Func<Part,Vector3,Vector3>> write;
    readonly Func<Part,Vector3,Vector3> own;
    Part owner;
    bool hasFarModule;
    internal bool Conflict {get;private set;}
    internal string Status {get;private set;}="RVJet";
    internal bool AllowWeatherWind {get;set;}
    bool checkedWeatherWind;
    Func<bool> useWeatherWind;
    Func<Vessel,Quaternion,double,Vector3> vesselWind;

    // Optional local sampling only. Maxwell's global IsCustom also covers
    // pressure, temperature etc. Consult the live wind dispatcher instead.
    void BindWeatherWind()
    {
        checkedWeatherWind=true;
        var dispatcher=wind.Method.DeclaringType.GetField("windFunction",BindingFlags.NonPublic|BindingFlags.Static);
        if(dispatcher==null)return;
        var custom=Expression.Property(Expression.Field(null,dispatcher),"IsCustom");
        Type env=null,registry=null,field=null;
        foreach(var item in AssemblyLoader.loadedAssemblies){
            if(env==null){
                env=item.assembly.GetType("ReAtmo.EnvironmentFeature");
                if(env!=null)registry=item.assembly.GetType("ReAtmo.Rendering.FeatureRegistry");
            }
            if(field==null)field=item.assembly.GetType("ReAtmo.RenderCore.WindField");
        }
        if(env==null || registry==null || field==null)return;
        var feature=registry.GetMethod("Get",BindingFlags.Public|BindingFlags.Static)
            .MakeGenericMethod(env).Invoke(null,null);
        if(feature==null)return;
        var root=Expression.Constant(feature,env);
        Expression enabled=Expression.Not(custom);
        enabled=Expression.AndAlso(enabled,Expression.Property(root,"IsRunning"));
        enabled=Expression.AndAlso(enabled,Expression.Field(root,"externalAero"));
        enabled=Expression.AndAlso(enabled,Expression.Not(Expression.Field(root,"simulating")));
        enabled=Expression.AndAlso(enabled,Expression.Property(Expression.Field(root,"wind"),"Value"));
        enabled=Expression.AndAlso(enabled,Expression.Property(Expression.Field(root,"affectVessel"),"Value"));
        enabled=Expression.AndAlso(enabled,Expression.Field(null,field,"Enabled"));
        var sample=env.GetMethod("VesselWind",BindingFlags.Static|BindingFlags.NonPublic,
            null,new[]{typeof(Vessel),typeof(Quaternion),typeof(double)},null);
        if(sample==null)return;
        vesselWind=(Func<Vessel,Quaternion,double,Vector3>)Delegate.CreateDelegate(
            typeof(Func<Vessel,Quaternion,double,Vector3>),sample);
        useWeatherWind=Expression.Lambda<Func<bool>>(enabled).Compile();
    }

    // A static lambda can be cached across instances. Each link needs a
    // distinct identity so a second controller cannot release our modifier.
    internal AeroLink(){own=SuppressBody;}
    Vector3 SuppressBody(Part part,Vector3 force)=>ReferenceEquals(part,owner)?Vector3.zero:force;

    internal void Attach(Part part)
    {
        Detach();
        owner=part;
        hasFarModule=part.Modules.Contains("FARAeroPartModule");
        wind=Bind<Func<CelestialBody,Part,Vector3,Vector3>>(Far+"FARAtmosphere","GetWind");
        if(!hasFarModule){
            if(wind==null)AttachWeather();
            return;
        }
        // A one-part transport has no individual FAR wings or hinged parts.
        // Keep the full force model local and mask the voxel body's duplicate
        // drag, lift and torque on this part through FAR's public per-part API.
        read=Bind<Func<Part,Func<Part,Vector3,Vector3>>>(Far+"FARAPI","GetPartAeroForceModifier");
        write=Bind<Action<Part,Func<Part,Vector3,Vector3>>>(Far+"FARAPI","SetPartAeroForceModifier");
        try{
            if(read!=null && write!=null && read(part)==null)write(part,own);
            Conflict=read==null || read(part)!=own;
        }catch(Exception){Conflict=true;}
        Status=Conflict?"FAR modifier conflict - do not fly":"RVJet + FAR";
    }
    internal void Detach()
    {
        try{
            if(read!=null && write!=null && owner!=null && read(owner)==own)write(owner,null);
        }catch(Exception){ /* FAR may already have removed the module. */ }
        weatherLoad=null;replacesBody=null;
        checkedWeatherWind=false;useWeatherWind=null;vesselWind=null;
        wind=null;read=null;write=null;
        hasFarModule=false;Conflict=false;Status="RVJet";
        owner=null;
    }
    internal Vector3 Wind(CelestialBody body,Vector3 position)
    {
        if(hasFarModule && !Conflict){
            try{Conflict=read(owner)!=own;}
            catch(Exception){Conflict=true;}
            if(Conflict)Status="FAR modifier conflict - do not fly";
        }
        if(wind==null)return Vector3.zero;
        if(hasFarModule && !Conflict){
            Status="RVJet + FAR (FAR wind)";
            if(AllowWeatherWind && body!=null && owner.vessel!=null && owner.vessel.mainBody==body){
                try{
                    if(!checkedWeatherWind)BindWeatherWind();
                    if(useWeatherWind!=null && useWeatherWind()){
                        // Match EnvironmentFeature.FixedStep. VesselWind applies
                        // the body's weather frame and EarthWeather forecast clock.
                        var rotation=body.scaledBody!=null ? body.scaledBody.transform.rotation : body.transform.rotation;
                        var local=vesselWind(owner.vessel,rotation,Planetarium.GetUniversalTime());
                        if(local.sqrMagnitude<1e8f){
                            Status="RVJet + FAR (ReAtmo wind)";
                            return local;
                        }
                    }
                }catch(Exception){useWeatherWind=null;vesselWind=null;}
            }
        }
        try{
            var v=wind(body,owner,position);
            if(v.sqrMagnitude<1e8f)return v;
        }catch(Exception){wind=null;}
        if(hasFarModule && !Conflict)Status="RVJet + FAR (wind unavailable)";
        return Vector3.zero;
    }
}
