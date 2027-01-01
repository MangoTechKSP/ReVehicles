using System.Collections.Generic;
using UnityEngine;

internal sealed partial class Jet
{
    // A single mipmapped repeat per aircraft, shared by coloured cushions
    // and soft luggage. Do not modify paints used by airframe or seat shells.
    Texture2D cabinWarp,cabinBump;
    void WovenPad(int tone,Vector3 p,Quaternion q,float w,float h,float d,float radius,float crown,float taper=0)
    {
        int key=0x30000000|(tone&0xffffff);
        if(!mats.ContainsKey(key)){
            if(!cabinWarp){
                const int n=192;
                var pixels=new Color32[n*n];var relief=new Color32[n*n];
                var height=new float[n*n];
                var rng=new System.Random(8714);
                for(int j=0;j<n;j++)for(int i=0;i<n;i++){
                    int index=j*n+i;
                    float u=i/(float)n,v=j/(float)n;
                    float thread=Mathf.Sin(Tau*(i%6)/6),weft=Mathf.Cos(Tau*(j%6)/6);
                    float twill=((i/6+j/6)%4<2)?thread:weft;
                    float seed=(float)rng.NextDouble()-.5f;
                    float fleck=Nap(u,v,12,458);
                    float rib=Mathf.Abs(((i+j)%48)-24);
                    float stripe=rib<2?1:rib<5?.48f:0;
                    float toneValue=219+15*twill+16*seed+13*fleck+17*stripe;
                    byte c=(byte)Mathf.Clamp(toneValue,146,255);
                    pixels[index]=new Color32(c,c,(byte)Mathf.Min(255,c+3),255);
                    height[index]=twill*.093f+seed*.056f+.016f*stripe;
                }
                for(int j=0;j<n;j++)for(int i=0;i<n;i++){
                    float dx=height[j*n+(i+n-1)%n]-height[j*n+(i+1)%n];
                    float dy=height[((j+n-1)%n)*n+i]-height[((j+1)%n)*n+i];
                    var normal=V(dx,dy,1).normalized;
                    relief[j*n+i]=new Color32((byte)(127.5f*(1+normal.x)),(byte)(127.5f*(1+normal.y)),(byte)(127.5f*(1+normal.z)),255);
                }
                cabinWarp=SeatMap("Cabin diagonal twill",n,pixels,false);
                cabinBump=SeatMap("Cabin yarn relief",n,relief,true);
            }
            var m=Paint(key);
            m.name="Woven cabin fabric "+tone.ToString("X");
            m.mainTexture=cabinWarp;
            m.color*=1.102f;
            if(m.HasProperty("_Glossiness"))m.SetFloat("_Glossiness",.13f);
            if(m.HasProperty("_BumpMap")){
                m.SetTexture("_BumpMap",cabinBump);m.EnableKeyword("_NORMALMAP");
                m.SetFloat("_BumpScale",.67f);
            }
        }
        Upholstery(key,p,q,w,h,d,radius,crown,taper);
    }

    // Material identifiers live outside the 24-bit livery palette.
    const int PilotPad=0x4000001, PilotStrap=0x4000002, PilotHide=0x4000003;
    readonly List<Texture2D> seatMaps=new List<Texture2D>(6);
    struct WovenPatch
    {
        internal int first,last,columns,cut;
        internal Vector3 origin,right,up;
        internal float scale;
    }
    readonly List<WovenPatch> patches=new List<WovenPatch>();

    // Map a complete cut panel in the maker's frame. Dominant-axis projection
    // changes abruptly at the rolled edge of a cushion or a raised armrest.
    void CutCloth(int start,Vector3 centre,Quaternion frame,float repeat,int columns=0,int cut=-1)
    {
        patches.Add(new WovenPatch{first=start,last=vertices.Count,origin=centre-offset,
            right=frame*Vector3.right,up=frame*Vector3.up,scale=1/repeat,columns=columns,cut=cut});
    }
    void DressPanels(Vector2[] uv,Vector4[] tangent,Vector3[] normals)
    {
        foreach(var patch in patches){
            if(patch.cut==-2){
                int stride=patch.columns+1;
                var across=(vertices[patch.first+stride]-vertices[patch.first]).normalized;
                var span=Vector3.Distance(vertices[patch.first+stride],vertices[patch.first]);
                float arc=0;
                for(int j=0;j<stride;j++){
                    int here=patch.first+j;
                    if(j>0)arc+=Vector3.Distance(vertices[here],vertices[here-1]);
                    int prev=j==0?patch.first+stride-2:here-1;
                    int next=j+1==stride?patch.first+1:here+1;
                    var edge=(vertices[next]-vertices[prev]).normalized;
                    for(int row=0;row<2;row++){
                        int k=here+row*stride;
                        uv[k]=new Vector2(arc,row*span)*patch.scale;
                        var t=Vector3.ProjectOnPlane(edge,normals[k]).normalized;
                        tangent[k]=new Vector4(t.x,t.y,t.z,Vector3.Dot(Vector3.Cross(normals[k],t),across)<0?-1:1);
                    }
                }
                continue;
            }
            DressPatch(patch,uv,tangent,normals);
        }
        patches.Clear();
    }
    void DressPatch(WovenPatch patch,Vector2[] uv,Vector4[] tangent,Vector3[] normals)
    {
        for(int i=patch.first;i<patch.last;i++){
            var p=vertices[i]-patch.origin;
            uv[i]=new Vector2(Vector3.Dot(p,patch.right),Vector3.Dot(p,patch.up))*patch.scale;
            if(patch.columns>0){
                int width=patch.columns+1;
                float u=((i-patch.first)%width)/(float)patch.columns;
                float v=((i-patch.first)/width)/(float)((patch.last-patch.first)/width-1);
                if(patch.cut>=0){
                    int start=patch.cut==0?0:patch.cut==1?480:848;
                    int height=patch.cut==0?480:patch.cut==1?368:176;
                    uv[i]=new Vector2((5+501*u)/512,(start+5+(height-11)*v)/1024);
                }else uv[i]=new Vector2(u,uv[i].y);
            }
            var n=normals[i];
            var t=Vector3.ProjectOnPlane(patch.right,n);
            if(t.sqrMagnitude<1e-6f)t=Vector3.Cross(patch.up,n);
            t.Normalize();
            tangent[i]=new Vector4(t.x,t.y,t.z,Vector3.Dot(Vector3.Cross(n,t),patch.up)<0?-1:1);
        }
    }

    // Periodic value noise with smooth, wraparound interpolation. Each octave
    // has an integral number of cells, including across the last texel.
    static float Nap(float x,float y,int count,int seed)
    {
        float Value(int i,int j){
            unchecked{
                uint k=(uint)((i&(count-1))*374761393+(j&(count-1))*668265263+seed);
                k=(k^(k>>13))*1274126177u;
                return ((k^(k>>16))&65535)/32767.5f-1;
            }
        }
        x*=count;y*=count;
        int a=Mathf.FloorToInt(x),b=Mathf.FloorToInt(y);
        x-=a;y-=b;
        x=x*x*(3-2*x);y=y*y*(3-2*y);
        return Mathf.Lerp(Mathf.Lerp(Value(a,b),Value(a+1,b),x),Mathf.Lerp(Value(a,b+1),Value(a+1,b+1),x),y);
    }
    Texture2D SeatMap(string name,int size,Color32[] pixels,bool linear)
    {
        var map=new Texture2D(size,pixels.Length/size,TextureFormat.RGBA32,true,linear){
            name=name,filterMode=FilterMode.Trilinear,anisoLevel=4,wrapMode=TextureWrapMode.Repeat};
        map.SetPixels32(pixels);
        map.Apply(true,true);
        seatMaps.Add(map);
        return map;
    }
    Material Textile(int key)
    {
        if(deckSurfaces.TryGetValue(key,out var cached))return cached;
        bool pad=key==PilotPad,belt=key==PilotStrap;
        int n=pad?256:128;
        var albedo=new Color32[n*n];
        var relief=new Color32[n*n];
        var heights=new float[n*n];
        string label=belt?"Harness twill":!pad?"Armrest leather":neo&&!a388?"Crew moquette":"Crew sheepskin";
        int tint=belt?(neo?0x687789:0x655e57):!pad?(neo?0x34475b:0x373738):
            a388?0xddd3ba:neo?(ceo?0x537e9c:0x4c779a):vintage?0xb9b0a0:0xb5b6b5;
        var material=new Material(Paint(tint)){name=label};
        var rng=new System.Random(45371+key);
        for(int j=0;j<n;j++)for(int i=0;i<n;i++){
            float u=(i+.5f)/n,v=(j+.5f)/n;
            float speck=(float)rng.NextDouble()*2-1;
            float coarse=Nap(u,v,8,713),grainy=Nap(u,v,32,352);
            float value,h;
            if(pad&&(!neo||a388)){
                // Twisted locks with a broken nap. Vary the direction of the
                // short fibres over each tuft to avoid regular white noise.
                float x=u+.008f*grainy,y=v+.009f*Nap(u,v,32,913);
                float tuft=Nap(x,y,64,537),curl=Nap(x,y,128,193);
                h=.46f*tuft+.24f*curl+.27f*grainy+.21f*speck;
                value=202+17*coarse+65*h+21*speck;
            }else if(pad||belt){
                // Broken diagonal twill for the covers, narrow warp ribs and
                // a reinforced longitudinal selvedge on each belt.
                int a=i/4,b=j/4;
                float warp=Mathf.Sin(Tau*(i+.5f)/4),weft=Mathf.Sin(Tau*(j+.5f)/4);
                float weave=((a-b)&3)<2?warp:weft;
                float yarn=belt?warp*.67f+weave*.33f:weave;
                float edge=belt&&Mathf.Abs(u-.5f)>.418f?.7f:0;
                h=.45f*yarn+.15f*grainy+.16f*speck+edge;
                value=202+50*h+18*speck+15*coarse+12*grainy;
                if(pad&&((a+2*b)&7)==1)value+=23;
            }else{
                h=.55f*Nap(u,v,64,179)+.27f*grainy+.12f*speck;
                value=222+23*h+7*coarse;
            }
            heights[j*n+i]=h;
            byte gray=(byte)Mathf.Clamp(value,0,255);
            albedo[j*n+i]=new Color32(gray,gray,gray,255);
        }
        for(int j=0;j<n;j++)for(int i=0;i<n;i++){
            float dx=heights[j*n+((i-1)&(n-1))]-heights[j*n+((i+1)&(n-1))];
            float dy=heights[((j-1)&(n-1))*n+i]-heights[((j+1)&(n-1))*n+i];
            var normal=V(dx,dy,pad?1.6f:2.4f).normalized;
            relief[j*n+i]=new Color32((byte)(127.5f+127.5f*normal.x),(byte)(127.5f+127.5f*normal.y),
                (byte)(127.5f+127.5f*normal.z),255);
        }
        if(pad){
            UpholsteryAtlas(ref albedo,ref relief);
            n=512;
        }
        material.mainTexture=SeatMap(label,n,albedo,false);
        if(material.HasProperty("_BumpMap")){
            material.SetTexture("_BumpMap",SeatMap(label+" relief",n,relief,true));
            material.SetFloat("_BumpScale",pad?.88f:.62f);
            material.EnableKeyword("_NORMALMAP");
        }
        if(material.HasProperty("_Glossiness"))material.SetFloat("_Glossiness",pad?.105f:belt?.27f:.39f);
        if(material.HasProperty("_Metallic"))material.SetFloat("_Metallic",0);
        deckSurfaces.Add(key,material);
        return material;
    }

    // Lay the three pieces out in a shared atlas. Bake just the local
    // occlusion beneath fixed straps, piping and darts. The directional
    // light and specular lobe still respond to the live cabin lamps.
    static void UpholsteryAtlas(ref Color32[] colors,ref Color32[] bumps)
    {
        var rgb=new Color32[512*1024];
        var normal=new Color32[rgb.Length];
        float Shade(float x){return 1/(1+x*x);}
        for(int y=0;y<1024;y++){
            bool back=y<480,head=y>=848;
            int start=back?0:head?848:480;
            float v=Mathf.Clamp01((y-start-5f)/(back?469:head?165:357))*2-1;
            float t=Mathf.Clamp01((v-.02f)/.969f);
            float shoulder=.60f+.15f*(1-t)+.047f*Mathf.Sin(4*t);
            float lap=.49f+.44f*Mathf.Clamp01((v+.235f)/.85f);
            float border=.14f*Shade((1-Mathf.Abs(v))*31);
            float contact=back?.21f*Shade((1+v)*5):head?0:.24f*Shade((v-.785f)*7);
            float zone=back?Mathf.Clamp01(1+v*14):Mathf.Clamp01((v+.32f)*17)*Mathf.Clamp01((.69f-v)*16);
            int row=(y+(int)(3*Mathf.Sin(.078f*y)))&255;
            int drift=(int)(3*Mathf.Sin(.032f*y));
            for(int x=0;x<512;x++){
                float u=Mathf.Abs(Mathf.Clamp01((x-5f)/501)*2-1);
                float amount=1-border-contact-.15f*Shade((1-u)*24);
                if(!head){
                    amount-=.19f*Shade((u-.70f)*48);
                    amount-=.57f*zone*Shade((u-(back?shoulder:lap))*9);
                    if(!back){
                        float dx=(u-.505f)*5.6f,dy=(v+.205f)*5.9f;
                        amount-=.23f/(1+dx*dx*dx*dx+dy*dy*dy*dy);
                    }
                }
                int ix=(x+drift)&255;
                int at=(row<<8)+ix;
                byte value=(byte)(colors[at].r*Mathf.Clamp(amount,.32f,1));
                rgb[y*512+x]=new Color32(value,value,value,255);
                normal[y*512+x]=bumps[at];
            }
        }
        colors=rgb;bumps=normal;
    }
}
