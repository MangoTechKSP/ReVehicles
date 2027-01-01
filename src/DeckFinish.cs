using UnityEngine;
using System.Collections.Generic;

internal sealed partial class Jet
{
    bool cockpitFinish;
    Texture2D grain,grainNormal;
    readonly Dictionary<int,Material> deckSurfaces=new Dictionary<int,Material>();

    // A fine, repeatable eggshell surface. Build it once per interior. Never
    // mutate a paint-slot material also used on the outside of the aircraft.
    void BuildGrain()
    {
        if(grain)return;
        const int n=128;
        var rgb=new Color32[n*n];var bump=new Color32[n*n];
        var noise=new System.Random(320737);
        for(int i=0;i<rgb.Length;i++){
            byte value=(byte)(233+noise.Next(23));
            rgb[i]=new Color32(value,value,value,255);
            int x=noise.Next(-13,14),y=noise.Next(-13,14);
            bump[i]=new Color32((byte)(128+x),(byte)(128+y),254,255);
        }
        grain=new Texture2D(n,n,TextureFormat.RGBA32,true){name="Flight deck enamel",anisoLevel=2};
        grain.SetPixels32(rgb);grain.Apply(true,true);
        grainNormal=new Texture2D(n,n,TextureFormat.RGBA32,true,true){name="Enamel microtexture",anisoLevel=2};
        grainNormal.SetPixels32(bump);grainNormal.Apply(true,true);
    }
    Material InteriorCoat(int key)
    {
        if(a388&&key==Ink388){
            if(!deckSurfaces.TryGetValue(key,out var legend)){
                legend=new Material(Paint(key)){name="A380 integral lettering"};
                legend.EnableKeyword("_EMISSION");
                legend.SetColor("_EmissionColor",Color.black);
                deckSurfaces.Add(key,legend);
            }
            return legend;
        }
        if(key==PilotPad||key==PilotStrap||key==PilotHide)return Textile(key);
        if(key!=DeckCasting388&&key!=Panel388&&key!=Glare388&&key!=Key388&&key!=JWalnut&&key!=JUmber&&key!=JSand&&key!=BusBlue&&key!=BusFrame&&key!=BusTrim&&key!=Slate&&key!=Guard&&key!=Plate&&
            key!=Panel763&&key!=Console763&&key!=Brow763&&key!=0x9b8c79&&
            key!=Panel77w&&key!=Console77w&&key!=Shroud77w&&key!=0xafa393&&
            key!=DeckTrimC&&key!=DeckPanelC&&key!=DeckShadeC&&key!=LeatherC&&key!=FaceC&&
            key!=DeckFloorC&&key!=SatinC&&key!=DialEdgeC&&
            key!=Bakelite&&key!=Trim&&key!=Knob&&key!=0x34424d&&key!=0x2d3842&&key!=0x626975&&
            key!=0x4e5966&&key!=0x435e73&&key!=0x343a41&&key!=0x363d44)return Paint(key);
        if(deckSurfaces.TryGetValue(key,out var coat))return coat;
        BuildGrain();
        coat=new Material(Paint(key));
        coat.mainTexture=grain;
        if(coat.HasProperty("_BumpMap")){
            coat.SetTexture("_BumpMap",grainNormal);
            coat.SetFloat("_BumpScale",.52f);
            coat.EnableKeyword("_NORMALMAP");
        }
        if(coat.HasProperty("_Glossiness")){
            bool concordeMatte=concorde&&(key==DeckShadeC||key==DeckPanelC||key==FaceC||key==DeckTrimC||key==DeckFloorC);
            coat.SetFloat("_Glossiness",concordeMatte?.145f:key==Bakelite?.41f:.27f);
        }
        deckSurfaces.Add(key,coat);
        return coat;
    }

    void SurfaceUV(Mesh mesh,Vector2[] paletteUV)
    {
        var uv=paletteUV??new Vector2[vertices.Count];
        var tangents=new Vector4[vertices.Count];
        var normals=mesh.normals;
        for(int i=0;i<uv.Length;i++){
            if(uv[i].x>0)continue;
            var normal=normals[i];
            var x=Mathf.Abs(normal.x);var y=Mathf.Abs(normal.y);var z=Mathf.Abs(normal.z);
            var right=x>y&&x>z?Vector3.forward:Vector3.right;
            var along=Vector3.Cross(normal,right).normalized;
            var p=vertices[i];
            var up=x>y&&x>z?Vector3.up:y>z?Vector3.forward:Vector3.up;
            uv[i]=new Vector2(Vector3.Dot(p,right),Vector3.Dot(p,up))*7.5f;
            var t=Vector3.Cross(along,normal).normalized;
            tangents[i]=new Vector4(t.x,t.y,t.z,Vector3.Dot(along,up)<0?-1:1);
        }
        DressPanels(uv,tangents,normals);
        mesh.uv=uv;mesh.tangents=tangents;
    }

    // Project each face margin onto a rounded cuboid and set analytic
    // normals across the shared tangencies. The centre of every face is flat.
    void CastPanel(int rgb,Vector3 center,Vector3 size,Quaternion q,float radius)
    {
        Vector3 half=size*.5f,core=half-Vector3.one*radius;
        int count=radius>.006f?5:3;
        float Across(float h,float t){
            if(t==0)return -h;
            if(t==1)return h;
            if(count==5 && (t<.3f || t>.7f))return Mathf.Sign(t-.5f)*(h-radius*.56f);
            return Mathf.Sign(t-.5f)*(h-radius);
        }
        for(int axis=0;axis<3;axis++){
            int h=(axis+1)%3,k=(axis+2)%3;
            for(int side=-1;side<=1;side+=2){
                Grid(rgb,count,count,(u,v)=>{
                    Vector3 p=Vector3.zero;
                    p[axis]=side*half[axis];
                    p[h]=Across(half[h],u);
                    p[k]=Across(half[k],v);
                    var foot=Vector3.Max(-core,Vector3.Min(core,p));
                    var normal=(p-foot).normalized;
                    flatNormals[vertices.Count]=q*normal;
                    return center+q*(foot+normal*radius);
                },side<0);
            }
        }
    }
}
