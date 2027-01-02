using System.Collections.Generic;
using UnityEngine;

internal static class Airframe
{
    static readonly Dictionary<Transform, Jet> live=new Dictionary<Transform,Jet>();
    internal static Transform Install(Part part,Airliner type)
    {
        var parent=part.transform.Find("model");
        if(!parent)parent=part.transform;
        var stock=parent.GetComponentsInChildren<Renderer>();
        var stockColliders=parent.GetComponentsInChildren<Collider>();
        var jet=new Jet(parent,type);
        jet.root.localPosition=Vector3.down*JetModel.Center(type);
        jet.root.localRotation=Quaternion.Euler(-90,0,0);
        live.Add(jet.root,jet);
        foreach(var r in stock){r.enabled=false;r.forceRenderingOff=true;}
        foreach(var c in stockColliders)c.enabled=false;
        foreach(var t in jet.root.GetComponentsInChildren<Transform>())t.gameObject.layer=part.gameObject.layer;
        AircraftHulls.Install(jet,type,HighLogic.LoadedSceneIsEditor ||
            (HighLogic.LoadedSceneIsFlight && part.vessel && part.vessel.situation==Vessel.Situations.PRELAUNCH));
        // Build the full interior on placement, even with all doors shut.
        jet.InstallCabin();
        return jet.root;
    }
    internal static void Pose(Transform root,float roll,float pitch,float yaw,float flap,float spoiler,float door,float gear,float spool,JetModel.WingResponse wings,float dt)
    {
        Jet j;
        if(!root||!live.TryGetValue(root,out j))return;
        j.Pose(roll,pitch,yaw,flap,spoiler,door,gear,spool,wings,dt);
    }
    internal static bool Find(Transform root,out Jet jet)=>live.TryGetValue(root,out jet);
    internal static void Instruments(Transform root,float speed,float alt,float vs,float pitch,float bank)
    {
        if(!root||!live.TryGetValue(root,out var jet))return;
        var mod=RVJet.ActiveAircraft;
        if(mod&&mod.ModelRoot==root)mod.UpdateDisplays(jet,speed,alt,vs,pitch,bank);
    }
    internal static void Remove(Transform root)
    {
        Jet j;
        if(ReferenceEquals(root,null)||!live.TryGetValue(root,out j))return;
        live.Remove(root);j.Release();
    }
}
