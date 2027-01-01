using UnityEngine;
using UnityEngine.Rendering;

internal sealed partial class Jet
{
    // Symmetric section in the optical plane. The adjoining Bezier spans
    // share a tangent at the shoulder, at the widest point and at the heel.
    // Parameter -1 is the top centre, 0 the support, 1 the side, 3 the keel.
    internal static Vector2 CombinerSection789(float a)
    {
        Vector2 Cubic(float t,Vector2 p,Vector2 u,Vector2 v,Vector2 q){
            float s=1-t;
            return p*(s*s*s)+u*(3*t*s*s)+v*(3*t*t*s)+q*(t*t*t);
        }
        if(a<0){
            float u=1+a;
            return new Vector2(.149f*u,.143f-.006f*u*u);
        }
        var widest=new Vector2(.219f,.004f);
        var lower=new Vector2(.161f,-.114f);
        if(a<=1)return Cubic(a,new Vector2(.149f,.137f),new Vector2(.193f,.1334564f),
            new Vector2(.219f,.065f),widest);
        if(a<=2)return Cubic(a-1,widest,new Vector2(.219f,-.057f),new Vector2(.200f,-.104f),lower);
        return Cubic(a-2,lower,new Vector2(.122f,-.124f),new Vector2(.056f,-.139f),new Vector2(0,-.139f));
    }

    // A small fixed set of chords inside the actual glass. Keep a clear
    // margin under the upper clamps and allow for the finite stroke width.
    static Vector3[] CombinerPlanes789()
    {
        var result=new Vector3[16];
        for(int j=0;j<result.Length;j++){
            float a=-1f+j*.25f;
            var p=CombinerSection789(a);
            var q=CombinerSection789(a+.25f);
            var n=new Vector2(p.y-q.y,q.x-p.x).normalized;
            result[j]=V(n.x,n.y,Vector2.Dot(n,p)-(a>=0&&a<=1?.0105f:.004f));
        }
        return result;
    }

    void BuildHud789(Transform deck)
    {
        hudGlass789=new Material(Shader.Find("Standard")??Shader.Find("Transparent/Diffuse")){
            name="787 dichroic combiner",color=new Color(.32f,.109f,.515f,.245f)
        };
        hudGlass789.SetOverrideTag("RenderType","Transparent");
        hudGlass789.SetFloat("_Mode",2);
        hudGlass789.SetInt("_SrcBlend",(int)BlendMode.SrcAlpha);
        hudGlass789.SetInt("_DstBlend",(int)BlendMode.OneMinusSrcAlpha);
        hudGlass789.SetInt("_ZWrite",0);
        hudGlass789.EnableKeyword("_ALPHABLEND_ON");
        hudGlass789.renderQueue=(int)RenderQueue.Transparent;
        hudGlass789.SetFloat("_Glossiness",.62f);
        optics789=new Projector789[2];
        cockpitFinish=flightDeckFinish=true;
        for(int side=-1;side<=1;side+=2){
            int i=side<0?0:1;
            var face=Eye789(side)+V(0,0,.585f);
            var pin=V(face.x,1.696f,face.z-.143f);
            var hud=optics789[i]=new Projector789{Glass=face};
            var bracket=Begin("787 HUD hinge "+side,deck,Vector3.zero);
            // Projector, ventilation slots, lens hood and twin bearing carriers.
            CastPanel(Frame789,pin+V(0,.090f,-.216f),V(.312f,.124f,.58f),Quaternion.identity,.038f);
            CastPanel(Coaming789,pin+V(0,.039f,-.148f),V(.245f,.072f,.222f),Quaternion.Euler(12,0,0),.027f);
            for(int k=0;k<10;k++)
                Box(0x131719,pin+V(0,-.025f,-.441f+.016f*k),V(.159f,.008f,.005f));
            var lens=pin+V(0,-.006f,-.127f);
            Rod(Bakelite,lens,lens+V(0,-.008f,.01f),.043f,32);
            Rod(0x263640,lens+V(0,-.008f,.01f),lens+V(0,-.011f,.014f),.033f,36);
            for(int h=-1;h<=1;h+=2){
                CastPanel(Frame789,pin+V(h*.125f,.047f,-.029f),V(.052f,.165f,.147f),Quaternion.identity,.021f);
                Rod(0x17191a,pin+V(h*.094f,0,0),pin+V(h*.166f,0,0),.047f,28);
                Rod(Steel,pin+V(h*.163f,0,0),pin+V(h*.172f,0,0),.025f,24);
            }
            hud.Hinge=Begin("787 combiner "+side,bracket,pin);
            // Formed optical glass, bare lower rim and black upper clamps.
            // All coordinates follow one continuous outline including the polished return.
            Vector3 Edge(int h,float a)
            {
                Vector2 at=CombinerSection789(a);
                return face+V(h*at.x,at.y,.151f*at.y);
            }
            // Sweep circular sections along the edge. A shared ring at each
            // sample keeps the polished edge smooth all the way to the centre.
            void Bead(int hand,int metal,float start,float end,int steps,float radius,float inset)
            {
                Vector3 normal=V(0,.151f,-1).normalized;
                Grid(metal,14,steps,(u,v)=>{
                    float a=Mathf.Lerp(start,end,v);
                    var tangent=(Edge(hand,a+.0005f)-Edge(hand,a-.0005f)).normalized;
                    var radial=Vector3.Cross(tangent,normal)*hand;
                    return Edge(hand,a)+normal*(Mathf.Cos(u*Tau)*radius)
                        +radial*(inset+Mathf.Sin(u*Tau)*radius);
                },hand<0);
            }
            foreach(int h in new[]{-1,1}){
                var node=pin+V(h*.113f,-.102f,.053f);
                var corner=Edge(h,0)+V(0,.002f,0);
                Rod(0x181b1e,pin+V(h*.115f,0,0),node,.024f,21);
                Rod(0x394248,node,corner,.015f,20);
                Rod(Bakelite,node+V(h*.012f,.003f,0),corner+V(h*.009f,0,0),.007f,12);
                Ball(Frame789,node,V(.03f,.034f,.028f),20);
                Fastener(node+Vector3.back*.027f,.011f);
                Fastener(corner+Vector3.back*.012f,.006f);
                Bead(h,0xb4aace,-1,0,24,.0016f,0);
                Bead(h,0x171819,0,1,42,.008f,0);
                Bead(h,0x41464a,0,1,42,.0041f,.0063f);
                Bead(h,0xa797b8,1,3,88,.00155f,0);
            }
            // Aft hinge axis keeps the combiner below the projector at stow.
            var lever=pin+V(0,-.153f,.083f);
            Rod(Frame789,lever+V(-.124f,0,0),lever+V(.124f,0,0),.018f,20);
            CastPanel(0x282f32,lever,V(.179f,.045f,.032f),Quaternion.identity,.009f);
            hud.Latch=Begin("787 combiner lock "+side,hud.Hinge,pin,pin);
            CastPanel(0x687171,lever+V(0,0,-.026f),V(.091f,.031f,.027f),Quaternion.identity,.007f);
            Legend("UNLOCK",lever+V(0,0,-.040f),.010f,Letter);
            Hot(i==0?Command.Hud789L:Command.Hud789R,"HUD combiner lock",lever+V(0,0,-.033f),
                V(.145f,.082f,.079f),hud.Hinge);
            // An accessible grip on the arm follows the combiner into its overhead detent.
            Hot(i==0?Command.Hud789L:Command.Hud789R,"Raise / lower HUD",Edge(-side,0)+V(0,.026f,0),
                V(.074f,.097f,.075f),hud.Hinge);
            var pane=Begin("787 optical combiner "+side,hud.Hinge,face,pin);
            // Clockwise perimeter seen from the pilot eye. Use a single
            // planar fan so the upper crown and lower edge meet without a seam.
            const int samples=128;
            int origin=vertices.Count;
            var fan=Indices(Glass);
            vertices.Add(face-offset);
            for(int j=0;j<samples*2;j++){
                bool right=j<samples;
                float t=right?j/(float)samples:2-j/(float)samples;
                vertices.Add(Edge(right?1:-1,t*4-1)-offset);
                fan.Add(origin);fan.Add(origin+1+j);fan.Add(origin+1+(j+1)%(samples*2));
            }
            Flush();
            var paneRenderer=pane.GetComponent<MeshRenderer>();
            paneRenderer.sharedMaterial=hudGlass789;paneRenderer.shadowCastingMode=ShadowCastingMode.Off;
            var node789=new GameObject("787 collimated projector "+side).transform;
            node789.SetParent(pane,false);
            hud.Mesh=new Mesh{name="787 HUD strokes "+side};
            hud.Mesh.MarkDynamic();
            node789.gameObject.AddComponent<MeshFilter>().sharedMesh=hud.Mesh;
            hud.Renderer=node789.gameObject.AddComponent<MeshRenderer>();
            hud.Phosphor=new Material(Shader.Find("Unlit/Color")??Shader.Find("Sprites/Default")){
                name="787 green projection "+side,renderQueue=3070
            };
            hud.Renderer.sharedMaterial=hud.Phosphor;
            hud.Renderer.shadowCastingMode=ShadowCastingMode.Off;
            hud.Renderer.receiveShadows=false;
            hud.Renderer.enabled=false;
            // Concentric pull knob and knurled brightness rim by the overhead console.
            var tilt=Quaternion.Euler(-79,0,0);
            var lamp=V(side*.478f,1.822f,27.942f);
            Begin("787 HUD brightness plate "+side,deck,Vector3.zero);
            CastPanel(Frame789,lamp,V(.151f,.192f,.043f),tilt,.012f);
            Legend("HUD BRT",lamp+tilt*V(0,.071f,-.023f),.014f,Letter,-79);
            Legend("PULL MANUAL",lamp+tilt*V(0,-.073f,-.023f),.011f,Letter,-79);
            for(int mark=0;mark<11;mark++){
                float a=(mark-5)*.46f;
                var dir=V(Mathf.Sin(a),Mathf.Cos(a),0);
                Rod(Letter,lamp+tilt*(dir*.042f+Vector3.back*.023f),
                    lamp+tilt*(dir*.050f+Vector3.back*.023f),.0012f,7);
            }
            var baseKnob=lamp+tilt*V(0,0,-.024f);
            hud.Wheel=Begin("787 HUD brightness "+side,deck,baseKnob);
            Rod(Bakelite,baseKnob,baseKnob+Vector3.back*.036f,.034f,32);
            Rod(Frame789,baseKnob+Vector3.back*.036f,baseKnob+Vector3.back*.047f,.019f,28);
            for(int k=0;k<26;k++){
                var a=k*Mathf.PI/13;
                var x=baseKnob+V(.033f*Mathf.Cos(a),.033f*Mathf.Sin(a),0);
                Rod(0x465055,x,x+Vector3.back*.034f,.0021f,7);
            }
            Box(Letter,baseKnob+V(0,.026f,-.036f),V(.003f,.012f,.003f));
            Flush();
            hud.Change(0);
            Hot(Command.HudManual789,"HUD brightness auto / manual",baseKnob+tilt*V(0,0,-.052f),
                V(.032f,.043f,.032f),null,i);
            for(int h=-1;h<=1;h+=2)
                Hot(Command.HudDim789,"HUD brightness",baseKnob+tilt*V(h*.031f,0,-.027f),
                    V(.028f,.072f,.071f),null,i);
        }
        cockpitFinish=flightDeckFinish=false;
    }
}
