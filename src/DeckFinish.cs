using UnityEngine;
using System.Collections.Generic;

internal sealed partial class Jet
{
    bool cockpitFinish,flightDeckFinish;
    Texture2D grain,grainNormal;
    readonly Dictionary<int,Material> deckSurfaces=new Dictionary<int,Material>();

    // Match the value range of the Concorde panels. A grey-blue Airbus
    // casting, warm Boeing console and neutral instrument hood keep separate
    // pigments. The passenger cabin and exterior never use these materials.
    internal const int FlightHood=-801,FlightFrame=-802,FlightPanel=-803,FlightEdge=-804,
        FlightLiner=-805,FlightCap=-806,FlightRubber=-807,FlightPlinth=-808;

    bool DeckFinishKey(int key,out int tone)
    {
        tone=0;
        if(key<0||key>0xffffff||key==Al||key==Steel||key==Glass||key==InletMetal||
           key==Letter||key==Ink388||key==Ink333||key==Knob||key==White)return false;
        if(key==Glare388||key==Brow763||key==Shroud77w||key==Coaming789||key==JCoffee||
           key==Bakelite||key==Seal388)tone=FlightHood;
        else if(key==BusFrame||key==DeckCasting388||key==BlueGray333||key==Frame789||key==DeckBrown757||
            key==Console763||key==Console77w||key==JUmber||key==Guard||key==0x343a41)tone=FlightFrame;
        else if(key==Panel388||key==Panel333||key==Panel757||key==Panel763||key==Panel77w||
            key==Slate||key==BusBlue||key==Plate||key==JWalnut||key==0x414a49)tone=FlightPanel;
        else if(key==Edge388||key==Trim||key==BusTrim||key==JSand||key==0x9b8c79||
            key==0xafa393||key==0x70808c||key==0x63798b)tone=FlightEdge;
        else if(key==ShellDeck789||key==LinerDeck388||key==BusLight||key==JBeige||key==0x87918b||
            key==0x8f9898||key==0x869190||key==0xaeb0a8||key==0xa3a89f||key==0xa7aba5)tone=FlightLiner;
        else if(key==Key388||key==Button333||key==Bezel757||key==JDark||key==0x333c3b)tone=FlightCap;
        else if(key==0x414958||key==0x444e54||key==0x434c59)tone=FlightPlinth;
        else{
            // Remaining neutral equipment paints include vintage panels and
            // sidewalls. Retain safety colours, illuminated lenses, stamped
            // legends, machined hardware and light rotary grips.
            int r=key>>16,g=(key>>8)&255,b=key&255;
            int top=Mathf.Max(r,Mathf.Max(g,b)),low=Mathf.Min(r,Mathf.Min(g,b));
            if(top-low>55||top>=160||top<28||key==0x203248||key==0x3179ae)return false;
            tone=top<44?FlightRubber:top<62?FlightCap:top<78?FlightFrame:top<104?FlightPanel:FlightEdge;
        }
        return true;
    }

    internal int DeckPaintCount {get;private set;}
    Material FlightCoat(int tone)
    {
        if(deckSurfaces.TryGetValue(tone,out var found))return found;
        bool warm=jumbo||sevenFiftySeven||b767||b777;
        bool cool=a388||a333||neo;
        int Pigment(int neutral,int blue,int bronze)=>warm?bronze:cool?blue:neutral;
        int pigment=tone==FlightHood?0x111214:tone==FlightRubber?0x131519:
            tone==FlightFrame?Pigment(0x1c1f21,0x1b2024,0x211f1e):
            tone==FlightPanel?Pigment(0x292b2c,0x252b30,0x2d2926):
            tone==FlightEdge?Pigment(0x383b3c,0x353e45,0x413c36):
            tone==FlightLiner?Pigment(0x434542,0x3d454a,0x4a4641):
            tone==FlightPlinth?0x1b1d1f:0x1a1b1c;
        BuildGrain();
        var finish=new Material(Paint(pigment)){
            name="Flight deck enamel "+(-800-tone),mainTexture=grain
        };
        finish.DisableKeyword("_EMISSION");
        if(finish.HasProperty("_EmissionColor"))finish.SetColor("_EmissionColor",Color.black);
        if(finish.HasProperty("_BumpMap")){
            finish.SetTexture("_BumpMap",grainNormal);
            finish.SetFloat("_BumpScale",tone==FlightHood?.75f:.42f);
            finish.EnableKeyword("_NORMALMAP");
        }
        if(finish.HasProperty("_Glossiness"))
            finish.SetFloat("_Glossiness",tone==FlightHood?.095f:tone==FlightCap?.235f:tone==FlightEdge?.195f:.145f);
        deckSurfaces.Add(tone,finish);
        DeckPaintCount++;
        return finish;
    }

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
        if(flightDeckFinish&&DeckFinishKey(key,out int finish))return FlightCoat(finish);
        if(key!=DeckCasting388&&key!=Panel388&&key!=Glare388&&key!=Key388&&key!=JWalnut&&key!=JUmber&&key!=JSand&&key!=BusBlue&&key!=BusFrame&&key!=BusTrim&&key!=Slate&&key!=Guard&&key!=Plate&&
            key!=Panel763&&key!=Console763&&key!=Brow763&&key!=0x9b8c79&&
            key!=Panel77w&&key!=Console77w&&key!=Shroud77w&&key!=0xafa393&&
            key!=Olympic&&key!=PlateOlympic&&key!=AfcsPlate&&key!=DeckTrimC&&key!=DeckPanelC&&key!=DeckShadeC&&key!=LeatherC&&key!=FaceC&&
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
            coat.SetFloat("_Glossiness",concorde&&key==Olympic?.56f:concordeMatte?.145f:key==Bakelite?.41f:.27f);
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
