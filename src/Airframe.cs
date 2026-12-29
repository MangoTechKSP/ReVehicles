using System.Collections.Generic;
using UnityEngine;

internal static class Airframe
{
    static readonly Dictionary<Transform, Jet> live=new Dictionary<Transform,Jet>();
    internal static Transform Install(Part part,bool airbus)
    {
        var parent=part.transform.Find("model");
        if(!parent)parent=part.transform;
        var stock=parent.GetComponentsInChildren<Renderer>();
        var stockColliders=parent.GetComponentsInChildren<Collider>();
        var jet=new Jet(parent,airbus);
        if(airbus)jet.root.localPosition=Vector3.down*JetModel.NeoCenter;
        jet.root.localRotation=Quaternion.Euler(-90,0,0);
        live.Add(jet.root,jet);
        foreach(var r in stock)r.enabled=false;
        foreach(var c in stockColliders)c.enabled=false;
        foreach(var t in jet.root.GetComponentsInChildren<Transform>())t.gameObject.layer=part.gameObject.layer;
        if(airbus){
            Hull(jet.root,new Vector3(0,0,3.77f),new Vector3(3.69f,3.9f,26.43f));
            Hull(jet.root,new Vector3(0,-.34f,18.684f),new Vector3(2.34f,2.46f,3.95f));
            Hull(jet.root,new Vector3(0,.74f,-11.89f),new Vector3(1.983f,1.91f,5.91f));
            for(int s=-1;s<=1;s+=2){
                Hull(jet.root,new Vector3(s*5.75f,-2,8.20f),new Vector3(2.12f,2.52f,3.28f));
                Hull(jet.root,new Vector3(s*9,-.58f,2.442f),new Vector3(14,.29f,2.54f),Quaternion.Euler(0,s*22,s*5));
            }
        }else{
            Hull(jet.root,new Vector3(0,0,1),new Vector3(3.45f,3.52f,30));
            Hull(jet.root,new Vector3(0,-.28f,17.8f),new Vector3(2.54f,2.36f,4.6f));
            Hull(jet.root,new Vector3(0,.76f,-16.7f),new Vector3(1.92f,1.7f,5.4f));
            for(int s=-1;s<=1;s+=2){
                Hull(jet.root,new Vector3(5.03f*s,-1.68f,3.24f),new Vector3(1.76f,2.06f,3.16f));
                Hull(jet.root,new Vector3(s*9,.06f,-2.16f),new Vector3(14,.29f,2.4f),Quaternion.Euler(0,s*21,s*5));
            }
        }
        // Include extended gear in placement bounds until the first unpacked
        // physics tick. Remove before spring forces are applied.
        if(HighLogic.LoadedSceneIsEditor || (HighLogic.LoadedSceneIsFlight &&
            part.vessel && part.vessel.situation==Vessel.Situations.PRELAUNCH)){
            var placement=new GameObject("Gear placement bounds").transform;
            placement.SetParent(jet.root,false);
            placement.gameObject.layer=jet.root.gameObject.layer;
            foreach(int side in new[]{-1,0,1})
                Hull(placement,airbus?new Vector3(3.795f*side,-3.75f,side==0?15.99f:3.35f):new Vector3(2.86f*side,-3.15f,side==0?15.2f:-1.9f),new Vector3(.17f,.1f,.18f));
        }
        jet.ShowCabin(false);
        return jet.root;
    }
    static void Hull(Transform root,Vector3 center,Vector3 size,Quaternion rotation=default(Quaternion))
    {
        var t=new GameObject("Hull").transform;
        t.SetParent(root,false);
        t.gameObject.layer=root.gameObject.layer;
        t.localPosition=center;
        if(rotation!=default(Quaternion))t.localRotation=rotation;
        t.gameObject.AddComponent<BoxCollider>().size=size;
    }
    internal static void Pose(Transform root,float roll,float pitch,float yaw,float flap,float spoiler,float door,float gear,float spool,JetModel.WingResponse wings,float dt)
    {
        Jet j;
        if(!root||!live.TryGetValue(root,out j))return;
        j.Pose(roll,pitch,yaw,flap,spoiler,door,gear,spool,wings,dt);
    }
    internal static void Refresh(Transform root,bool exploring)
    {
        Jet j;
        if(!root||!live.TryGetValue(root,out j))return;
        var cam=FlightCamera.fetch?FlightCamera.fetch.mainCamera:Camera.main;
        float range=cam?Vector3.Distance(cam.transform.position,root.position):float.PositiveInfinity;
        float height=cam?(cam.orthographic?cam.orthographicSize:range*Mathf.Tan(cam.fieldOfView*Mathf.Deg2Rad*.5f)):0;
        float pixels=cam&&height>.001f?21.06f*cam.pixelHeight/height:float.PositiveInfinity;
        j.Range(pixels,exploring);
        bool visible=exploring||range<25;
        j.ShowCabin(visible);
        if(visible&&!exploring)j.ConfigureView(false);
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