using System.Collections.Generic;
using UnityEngine;

internal sealed partial class Jet
{
    // One shared high-contrast, depth-tested glyph sheet. A changed number
    // updates only the small mesh for that window, with no new textures.
    Texture2D glyphSheetC;
    Material glyphPaintC;
    internal readonly List<ReadoutC> readoutsC=new List<ReadoutC>();
    void CreateGlyphSheetC()
    {
        glyphSheetC=new Texture2D(512,256,TextureFormat.RGBA32,true){
            name="Concorde luminous panel stencil",filterMode=FilterMode.Trilinear,
            anisoLevel=4,wrapMode=TextureWrapMode.Clamp};
        var pixels=new Color32[512*256];
        for(int row=0;row<256;row++){
            Color32 lit=row<128?new Color32(255,203,114,255):new Color32(235,240,203,255);
            for(int x=0;x<512;x++){
                int code=x/32+16*((row%128)/32),u=(x%32-6)/4,v=(row%32-2)/4;
                bool ink=code<stencil.Length&&x%32>=6&&u<5&&row%32>=2&&v<7&&
                    (stencil[code][6-v]&(16>>u))!=0;
                lit.a=(byte)(ink?255:0);
                pixels[row*512+x]=lit;
            }
        }
        glyphSheetC.SetPixels32(pixels);glyphSheetC.Apply(true,true);
        var shader=Shader.Find("Unlit/Transparent")??Shader.Find("Sprites/Default")??
            Shader.Find("KSP/Alpha/Translucent")??Shader.Find("Legacy Shaders/Transparent/Diffuse");
        glyphPaintC=new Material(shader){mainTexture=glyphSheetC,renderQueue=2990,name="Concorde readouts"};
    }
    internal sealed class ReadoutC
    {
        internal readonly Transform transform;
        internal GameObject gameObject=>transform.gameObject;
        public static implicit operator bool(ReadoutC field)=>field!=null&&field.transform;
        readonly Mesh mesh;
        readonly Vector3[] vertices;
        readonly Vector2[] uv;
        readonly float width,height;
        readonly int band;
        string value;
        internal ReadoutC(Jet jet,Transform parent,Vector3 p,float w,float h,string initial,bool ivory)
        {
            width=w;height=h;band=ivory?128:0;
            var node=new GameObject("Concorde readout "+initial);
            transform=node.transform;transform.SetParent(parent,false);transform.localPosition=p;
            node.layer=parent.gameObject.layer;
            int count=w>.3f?26:14;
            vertices=new Vector3[count*4];uv=new Vector2[count*4];
            var indices=new int[count*6];
            for(int i=0;i<count;i++){
                int a=i*4,b=i*6;
                indices[b]=a;indices[b+1]=a+1;indices[b+2]=a+2;
                indices[b+3]=a;indices[b+4]=a+2;indices[b+5]=a+3;
            }
            mesh=new Mesh{name="Concorde instrument digits"};
            mesh.MarkDynamic();mesh.vertices=vertices;mesh.triangles=indices;
            var normals=new Vector3[vertices.Length];
            for(int i=0;i<normals.Length;i++)normals[i]=Vector3.back;
            mesh.normals=normals;
            mesh.bounds=new Bounds(Vector3.zero,V(w,h,.002f));
            node.AddComponent<MeshFilter>().sharedMesh=mesh;
            var display=node.AddComponent<MeshRenderer>();
            if(!jet.glyphPaintC)jet.CreateGlyphSheetC();
            display.sharedMaterial=jet.glyphPaintC;
            display.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            display.receiveShadows=false;
            jet.readoutsC.Add(this);
            text=initial;
        }
        internal string text
        {
            get=>value;
            set{
                if(this.value==value)return;
                this.value=value;
                int n=Mathf.Min(vertices.Length/4,value.Length);
                float h=Mathf.Min(height,width*7f/Mathf.Max(1,6*n-1)),d=h/7;
                for(int i=0;i<n;i++){
                    char c=value[i];
                    int k=c>='0'&&c<='9'?c-'0':c>='A'&&c<='Z'?c-'A'+10:
                        c=='-'?36:c=='/'?37:c=='.'||c==','?38:c=='+'?39:40;
                    int v=4*i;
                    float x=(i*6-(n*6-1)*.5f)*d;
                    vertices[v]=V(x,h*.5f,0);vertices[v+1]=V(x+5*d,h*.5f,0);
                    vertices[v+2]=V(x+5*d,-h*.5f,0);vertices[v+3]=V(x,-h*.5f,0);
                    float s=(k%16*32+6)/512f,t=(band+k/16*32+2)/256f;
                    uv[v]=new Vector2(s,t+28/256f);uv[v+1]=new Vector2(s+20/512f,t+28/256f);
                    uv[v+2]=new Vector2(s+20/512f,t);uv[v+3]=new Vector2(s,t);
                }
                for(int i=n*4;i<vertices.Length;i++)vertices[i]=Vector3.zero;
                mesh.vertices=vertices;mesh.uv=uv;
                mesh.bounds=new Bounds(Vector3.zero,V(width,height,.002f));
            }
        }
    }
}
