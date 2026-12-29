using System.Collections.Generic;
using UnityEngine;

internal static class Airframe
{
    static readonly Dictionary<Transform, Jet> live=new Dictionary<Transform,Jet>();
    internal static Transform Install(Part part)
    {
        var parent=part.transform.Find("model");
        if(!parent)parent=part.transform;
        var stock=parent.GetComponentsInChildren<Renderer>();
        var stockColliders=parent.GetComponentsInChildren<Collider>();
        var jet=new Jet(parent);
        jet.root.localRotation=Quaternion.Euler(-90,0,0);
        live.Add(jet.root,jet);
        foreach(var r in stock)r.enabled=false;
        foreach(var c in stockColliders)c.enabled=false;
        foreach(var t in jet.root.GetComponentsInChildren<Transform>())t.gameObject.layer=part.gameObject.layer;
        Hull(jet.root,new Vector3(0,0,1),new Vector3(3.45f,3.52f,30));
        Hull(jet.root,new Vector3(0,-.28f,17.8f),new Vector3(2.54f,2.36f,4.6f));
        Hull(jet.root,new Vector3(0,.76f,-16.7f),new Vector3(1.92f,1.7f,5.4f));
        for(int s=-1;s<=1;s+=2){
            Hull(jet.root,new Vector3(5.03f*s,-1.68f,3.24f),new Vector3(1.76f,2.06f,3.16f));
            Hull(jet.root,new Vector3(s*9,.06f,-2.16f),new Vector3(14,.29f,2.4f),Quaternion.Euler(0,s*21,s*5));
        }
        jet.Occupants(part.protoModuleCrew.Count);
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
    internal static void Pose(Transform root,float roll,float pitch,float yaw,float flap,float spoiler,float door,float gear,float spool,float loadG,float dt)
    {
        Jet j;
        if(!root||!live.TryGetValue(root,out j))return;
        j.Pose(roll,pitch,yaw,flap,spoiler,door,gear,spool,loadG,dt);
    }
    internal static void Refresh(Transform root,int count,bool exploring)
    {
        Jet j;
        if(!root||!live.TryGetValue(root,out j))return;
        var cam=Camera.main;
        j.ShowCabin(exploring||!cam||(cam.transform.position-root.position).sqrMagnitude<1600);
        j.Occupants(count);
    }
    internal static void Remove(Transform root)
    {
        Jet j;
        if(ReferenceEquals(root,null)||!live.TryGetValue(root,out j))return;
        live.Remove(root);j.Release();
    }
}