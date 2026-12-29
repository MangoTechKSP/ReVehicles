using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Aircraft coordinates in metres. Z points toward the nose and Y is up.
internal sealed partial class Jet
{
    const int White=0xe9eff3, Navy=0x102743, Aqua=0x11b9ad, Glass=0x173247,
        Al=0xa9b5c2, Dark=0x212831, Rubber=0x15171b, Steel=0x657584;
    const int InletMetal=0xcdd4db;
    const float Tau=2*Mathf.PI;
    static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
    readonly List<Vector3> vertices=new List<Vector3>();
    readonly Dictionary<int,List<int>> faces=new Dictionary<int,List<int>>();
    readonly Dictionary<int,Material> mats=new Dictionary<int,Material>();
    internal readonly Transform root;
    Transform current;
    Vector3 offset;
    internal Jet(Transform parent)
    {
        root=new GameObject("737-9").transform;
        root.SetParent(parent,false);
        Begin("Pressure vessel",root,Vector3.zero);
        Shell();
        foreach(int s in new[]{-1,1}) { Wing(s); Tail(s); Gear(s); }
        Gear(0);
        Flush();
        highRenderers=root.GetComponentsInChildren<Renderer>(true);
        if(!parent)EnsureCabin();
    }
    internal void EnsureCabin()
    {
        if(cabin)return;
        cabin=Begin("Cabin",root,Vector3.zero);
        Interior();
        for(int i=0;i<10;i++){
            var lamp=new GameObject("Indirect light").AddComponent<Light>();
            lamp.transform.SetParent(cabin,false);
            lamp.transform.localPosition=V(0,i==9?.9f:1.41f,-11.7f+i*3.25f);
            lamp.range=4.8f;lamp.intensity=1.34f;lamp.color=new Color(.75f,.855f,1);
            lamp.renderMode=LightRenderMode.ForceVertex;
        }
        DeckMotion();
        CabinLighting(true);
        foreach(var child in cabin.GetComponentsInChildren<Transform>(true))child.gameObject.layer=root.gameObject.layer;
        Flush();
    }
    Transform Begin(string name,Transform parent,Vector3 pivot,Vector3 origin=default(Vector3))
    {
        Flush();
        current=new GameObject(name).transform;
        current.SetParent(parent,false);
        current.localPosition=pivot-origin;
        offset=pivot;
        return current;
    }
    Material Paint(int rgb)
    {
        Material m;
        if(mats.TryGetValue(rgb,out m))return m;
        var shader=Shader.Find("Standard")??Shader.Find("KSP/Specular")??Shader.Find("Diffuse");
        m=new Material(shader);
        m.color=new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
        bool metal=rgb==Al||rgb==Steel;
        m.SetFloat("_Metallic",rgb==InletMetal?.39f:metal?.54f:.04f);
        m.SetFloat("_Glossiness",rgb==InletMetal?.61f:metal||rgb==Glass?.76f:rgb==White||rgb==Navy||rgb>0xffffff?.51f:.23f);
        if(rgb==0xe8e9ea||rgb==0xdbe1e6||rgb==0xd8dce1||rgb==0x203248||rgb==0x343a41||rgb==0x4e5966){
            m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",m.color*(rgb==0x203248?.26f:.17f));
        }
        if(rgb==Letter||rgb==0xfff4cd||rgb==0x8deaff||rgb==0x70eac2||rgb==0xfff4dd||rgb==0xaddcfb||rgb==0x65da9c||rgb==0x6bd8ee||rgb==0x3179ae){
            m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",m.color*.8f);
        }
        mats.Add(rgb,m);
        return m;
    }
    void Flush()
    {
        if(vertices.Count==0)return;
        var mesh=new Mesh {name=current.name, indexFormat=IndexFormat.UInt32};
        mesh.SetVertices(vertices);
        mesh.subMeshCount=faces.Count;
        var materials=new List<Material>();
        foreach(var f in faces){mesh.SetTriangles(f.Value,materials.Count,false);materials.Add(Paint(f.Key));}
        mesh.RecalculateNormals();mesh.RecalculateBounds();
        current.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
        current.gameObject.AddComponent<MeshRenderer>().sharedMaterials=materials.ToArray();
        if(Application.isPlaying)mesh.UploadMeshData(true);
        vertices.Clear();faces.Clear();
    }
    List<int> Indices(int c)
    {
        List<int> f;
        if(!faces.TryGetValue(c,out f))faces[c]=f=new List<int>();
        return f;
    }
    void Panel(int c,Vector3 a,Vector3 b,Vector3 d,Vector3 e,bool both=false)
    {
        int i=vertices.Count;
        vertices.Add(a-offset);vertices.Add(b-offset);vertices.Add(d-offset);vertices.Add(e-offset);
        var f=Indices(c);f.Add(i);f.Add(i+1);f.Add(i+2);f.Add(i);f.Add(i+2);f.Add(i+3);
        if(both)Panel(c,e,d,b,a);
    }
    void Grid(int c,int u,int v,Func<float,float,Vector3> point,bool reverse=false)
    {
        int start=vertices.Count;var f=Indices(c);
        for(int j=0;j<=v;j++)for(int i=0;i<=u;i++){
            vertices.Add(point((float)i/u,(float)j/v)-offset);
            if(i*j==0)continue;
            int k=start+j*(u+1)+i,a=k-u-2,b=reverse?k-1:a+1,d=reverse?a+1:k-1;
            f.Add(a);f.Add(b);f.Add(k);f.Add(k);f.Add(d);f.Add(a);
        }
    }
    void Box(int rgb,Vector3 center,Vector3 size,Quaternion rotation=default(Quaternion))
    {
        var x=rotation*V(size.x*.5f,0,0);var y=rotation*V(0,size.y*.5f,0);var z=rotation*V(0,0,size.z*.5f);
        for(int k=0;k<3;k++){
            var p=center+z;Panel(rgb,p-x-y,p+x-y,p+x+y,p-x+y);
            p=center-z;Panel(rgb,p-x+y,p+x+y,p+x-y,p-x-y);
            var t=x;x=y;y=z;z=t;
        }
    }
    void Rod(int rgb,Vector3 a,Vector3 b,float radius,int sides=12)
    {
        var q=Quaternion.FromToRotation(Vector3.forward,b-a);
        Grid(rgb,sides,3,(u,v)=>Vector3.Lerp(a,b,Mathf.Clamp01(v*3-1))+
            q*V(Mathf.Cos(Tau*u),Mathf.Sin(Tau*u),0)*(v==0||v==1?0:radius));
    }
    void Ball(int rgb,Vector3 center,Vector3 radii,int sides=16)
    {
        Grid(rgb,sides,sides/2,(u,v)=>{
            float l=(v-.5f)*Mathf.PI;
            return center+Vector3.Scale(radii,V(Mathf.Cos(l)*Mathf.Cos(u*Tau),Mathf.Sin(l),Mathf.Cos(l)*Mathf.Sin(u*Tau)));
        },true);
    }
    internal void Release()
    {
        if(root)foreach(var mf in root.GetComponentsInChildren<MeshFilter>(true))UnityEngine.Object.Destroy(mf.sharedMesh);
        if(atlas)UnityEngine.Object.Destroy(atlas);
        if(glassMat)UnityEngine.Object.Destroy(glassMat);
        foreach(var m in mats.Values)UnityEngine.Object.Destroy(m);
        if(root)UnityEngine.Object.Destroy(root.gameObject);
    }
}
