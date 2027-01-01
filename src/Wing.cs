using UnityEngine;
using System.Collections.Generic;
internal sealed partial class Jet
{
    class Joint
    {
        internal Transform pivot;
        internal Vector3 axis,origin;
        internal float sign;
        internal Joint(Transform p,Vector3 a,float s){pivot=p;origin=p.localPosition;axis=a.normalized;sign=s;}
        internal void Turn(float angle){pivot.localRotation=Quaternion.AngleAxis(sign*angle,axis);}
    }
    readonly List<Joint> flex=new List<Joint>(),flaps=new List<Joint>(),ailerons=new List<Joint>(),
        spoilers=new List<Joint>(),elevators=new List<Joint>(),wheels=new List<Joint>(),fans=new List<Joint>();
    readonly List<Joint> slats=new List<Joint>();
    Transform rudder;
    internal static Vector3 Foil(int s,float x,float t,float face)
    {
        float lead=4.62f-.515f*x,trail=x<5.8f?-3.2f:-3.2f-(x-5.8f)*.288f;
        // Preserve chord behind the fixed rear spar at the main wheel well.
        trail-=.46f*Mathf.Clamp01((4.30f-x)/.86f);
        float chord=lead-trail;
        float thick=.57f*chord*(.2969f*Mathf.Sqrt(t)-.126f*t-.3516f*t*t+.2843f*t*t*t-.1015f*t*t*t*t);
        return V(s*x,-.87f+.104f*x+chord*.064f*t*(1-t)+face*thick,lead-t*chord);
    }
    static readonly float[] spans={1.35f,4.3f,5.8f,8.2f,10.6f,12.9f,15,17.19f};
    void Wing(int s)
    {
        Vector3 last=Vector3.zero;
        Transform parent=StationGroup("Wing box "+s,WingShift);

        for(int i=0;i<spans.Length-1;i++){
            float a=spans[i],b=plainNg&&i==6?SevenTipRoot:spans[i+1];
            // The fixed wing box extends aft over the trunnion. Run the
            // hinge back into the normal flap line outside the wheel bay.
            float Edge(float x)=>Mathf.Lerp(.865f,.722f,Mathf.InverseLerp(4.3f,5.8f,x));
            Vector3 Section(float x,float f,float v)=>Foil(s,x,Mathf.Lerp(Edge(x),1,v),f);
            var origin=Foil(s,a,.4f,0);
            var w=Begin("Spar "+s+"."+i,parent,origin,last);
            flex.Add(new Joint(w,Vector3.forward,s));
            if(i==0)LandingLamp(w,origin,s);
            foreach(int face in new[]{1,-1}){
                // Leave the nose of the section to the moving leading-edge device.
                Grid(Steel,3,2,(u,v)=>Foil(s,Mathf.Lerp(a,b,u),.046f+.021f*v,face),face*s<0);
                Grid(0xc6cfd6,i<2?12:3,17,(u,v)=>{
                    float x=Mathf.Lerp(a,b,u);
                    return Foil(s,x,Mathf.Lerp(.067f,Edge(x),v),face);
                },face*s<0);
            }
            Panel(Steel,Foil(s,a,.046f,1),Foil(s,a,.046f,-1),Foil(s,b,.046f,-1),Foil(s,b,.046f,1),true);
            Grid(Steel,12,1,(u,v)=>Section(Mathf.Lerp(a,b,u),2*v-1,0),s<0);
            var slat=Foil(s,a,.067f,0);
            var leading=new Joint(Begin(i<2?"Inboard leading edge":"Slat",w,slat,origin),
                (Foil(s,b,.067f,0)-slat)*s,1);
            slats.Add(leading);
            void Cuff(float start,float stop,int material){
                foreach(int face in new[]{1,-1})
                    Grid(material,5,10,(u,v)=>Foil(s,Mathf.Lerp(start,stop,u),.067f*v*v,face)+Vector3.up*face*.005f,face*s<0);
                Panel(Steel,Foil(s,start,.067f,1),Foil(s,stop,.067f,1),Foil(s,stop,.067f,-1),Foil(s,start,.067f,-1),true);
                foreach(float x in new[]{start,stop})
                    Grid(Steel,10,1,(u,v)=>Foil(s,x,.067f*u*u,2*v-1),x==start?s>0:s<0);
            }
            if(i==1){
                float center=ng?NgEngineX:5.03f;
                Cuff(a,center-.36f,Al);
                Cuff(center+.36f,b,Al);
                Begin("Fixed nacelle cuff",w,origin,origin);
                Cuff(center-.357f,center+.357f,InletMetal);
            }else Cuff(a,b,Al);
            if(i>0&&i<5){
                var p=Foil(s,a,.54f,1);
                var axis=(Foil(s,b,.54f,1)-p)*s;
                spoilers.Add(new Joint(Begin("Lift dump",w,p,origin),axis*s,s));
                Grid(Steel,4,5,(u,v)=>Foil(s,Mathf.Lerp(a+.04f,b-.04f,u),.54f+v*.175f,1)+Vector3.up*.012f,s>0);
                Grid(Al,4,5,(u,v)=>Foil(s,Mathf.Lerp(a+.04f,b-.04f,u),.54f+v*.175f,1)+Vector3.up*.012f,s<0);
            }
            Vector3 hinge=Section(a,0,0);
            bool outer=i>=5;
            var joint=new Joint(Begin(outer?"Aileron":"Fowler flap",w,hinge,origin),
                (Section(b,0,0)-hinge)*s,outer?s:1);
            (outer?ailerons:flaps).Add(joint);
            foreach(int f in new[]{1,-1})
                Grid(0xbac6ce,i<2?12:3,8,(u,v)=>Section(Mathf.Lerp(a+.007f,b-.007f,u),f,v),f*s<0);
            Grid(Steel,12,1,(u,v)=>Section(Mathf.Lerp(a+.007f,b-.007f,u),2*v-1,0),s>0);
            foreach(float x in new[]{a+.007f,b-.007f})
                Grid(Steel,8,1,(u,v)=>Section(x,2*v-1,u),x<b-.01f?s>0:s<0);
            if(!outer){
                for(int l=i==0?1:0;l<2;l++){
                    var track=Section(Mathf.Lerp(a,b,l==0?.24f:i==0?.849f:.76f),-1,.04f);
                    Rod(Steel,track+V(0,-.012f,0),track+V(0,-.029f,.65f),.032f,8);
                }
            }
            if(i==1){
                if(ng)Cfm56(w,origin,s);
                else Engine(w,origin,s);
            }
            if(i>0&&i<=4){
                Begin("Track fairing",w,origin,origin);
                Ball(White,Foil(s,b-.32f,.82f,-1)+V(0,-.065f,0),V(.115f,.126f,1.05f),24);
            }
            last=origin;parent=w;
        }
        if(plainNg){PlainTip(s,parent,last);return;}
        if(ng){BlendedWinglet(s,parent,last);return;}
        Begin("Advanced technology tip",parent,last,last);
        foreach(int up in new[]{-1,1}){
            Vector3 nose=Foil(s,17.19f,0,0),back=Foil(s,17.19f,1,0);
            Vector3 top=nose+V(.75f*s,up>0?2.48f:-1.05f,up>0?-1.56f:-1.18f);
            for(int i=0;i<12;i++){
                float f=i/12f,g=(i+1)/12f;
                Panel(i==9?StripePaint:Tip,Vector3.Lerp(nose,top,f),Vector3.Lerp(nose,top,g),
                    Vector3.Lerp(back,top-Vector3.forward*.36f,g),Vector3.Lerp(back,top-Vector3.forward*.36f,f),true);
            }
        }
        Ball(s<0?0xe63535:0x2feb94,Foil(s,17.15f,.04f,0),V(.054f,.05f,.1f));
    }
    // Fan and liners stay concentric. Only the lower, outer nacelle is
    // relieved. The relief fades at the throat and aft bypass nozzle.
    internal const float FanRadius=69f*.0254f*.5f;
    internal static Vector3 CowlPoint(float angle,float radius,float z,float relief)
    {
        float y=Mathf.Sin(angle);
        float chin=Mathf.Clamp01((-y-.74f)/.26f);
        return V(Mathf.Cos(angle)*radius,y*radius+relief*chin*chin,z);
    }
    static Vector3 BladePoint(float a,float u,float v)
    {
        float r=Mathf.Lerp(.191f,FanRadius,v);
        float sweep=.178f*v-.143f*Mathf.Sin(v*Mathf.PI*1.65f)+.056f*Mathf.Sin(v*Tau);
        float t=a+sweep+u*(.366f-.125f*v);
        return V(r*Mathf.Cos(t),r*Mathf.Sin(t),.645f+.224f*(1-u)-.078f*v+.059f*Mathf.Sin(Mathf.PI*u));
    }
    void Engine(Transform w,Vector3 pivot,int s)
    {
        Vector3 c=V(JetModel.MaxEngineArm*s,-1.68f,3.24f);
        Begin("LEAP-1B",w,c,pivot);
        // Tapered pylon, with the lower fairing running over the fan case.
        float[] stations={-3.32f,-2.89f,-2.12f,-1.32f,-.52f,.18f,.64f,.8f};
        float[] top={1.09f,1.39f,1.59f,1.59f,1.53f,1.4f,1.24f,1.12f};
        float[] low={1.06f,.78f,.58f,.59f,.78f,.92f,1.01f,1.09f};
        float[] half={.018f,.076f,.202f,.245f,.224f,.185f,.105f,.018f};
        for(int j=1;j<stations.Length;j++){
            Grid(Al,28,6,(u,v)=>{
                float a=u*Tau;
                float x=Mathf.Cos(a),y=Mathf.Sin(a);
                float width=Mathf.Lerp(half[j-1],half[j],v);
                float h=Mathf.Lerp(top[j-1],top[j],v),l=Mathf.Lerp(low[j-1],low[j],v);
                // Conform the pylon spine to the suction surface under the
                // stationary cuff. Blend away the front after the leading edge.
                float dx=width*Mathf.Sign(x)*Mathf.Pow(Mathf.Abs(x),.72f);
                float span=Mathf.Abs(c.x+dx),station=c.z+Mathf.Lerp(stations[j-1],stations[j],v);
                float lead=Foil(s,span,0,0).z;
                float fraction=(lead-station)/(lead-Foil(s,span,1,0).z);
                float limit=Foil(s,span,Mathf.Clamp01(fraction),1).y-c.y-.034f;
                h=Mathf.Min(h,limit+Mathf.Max(0,station-lead)*.06f);
                return c+V(dx,
                    Mathf.Lerp(l,h,.5f+.5f*Mathf.Sign(y)*Mathf.Pow(Mathf.Abs(y),.66f)),
                    Mathf.Lerp(stations[j-1],stations[j],v));
            });
        }
        // Separate core plug, exhaust duct and thin chevron-edged bypass shell.
        void Ring(int paint,float z0,float r0,float f0,float z1,float r1,float f1,float tooth0=0,float tooth1=0)
        {
            Grid(paint,144,1,(u,v)=>{
                float a=Tau*u;
                float tooth=1-Mathf.Abs(2*Mathf.Repeat(18*u,1)-1);
                return c+CowlPoint(a,Mathf.Lerp(r0,r1,v),Mathf.Lerp(z0,z1,v)
                    -Mathf.Lerp(tooth0,tooth1,v)*tooth,Mathf.Lerp(f0,f1,v));
            });
        }
        Ring(Steel,-2.94f,.01f,0,-2.68f,.155f,0);
        Ring(0x484845,-2.68f,.155f,0,-2.25f,.247f,0);
        Ring(Rubber,-2.25f,.247f,0,-2.06f,.35f,0);
        Ring(Dark,-2.06f,.35f,0,-2.42f,.43f,0);
        Ring(Al,-2.42f,.43f,0,-2.42f,.449f,0);
        Ring(0x756d64,-2.42f,.449f,0,-2.13f,.51f,0);
        Ring(Steel,-2.13f,.51f,0,-1.69f,.58f,0);
        Ring(Dark,-1.69f,.58f,0,-.73f,.645f,0);
        Ring(Rubber,-.73f,.645f,0,-.71f,.945f,0);
        // The cascade is fixed to the fan case. Park it under the tapered
        // sleeve, clear of both the mobile inner liner and outer fairing.
        Ring(Guard,-.992f,.965f,.022f,-.551f,.965f,.022f);
        for(int n=0;n<44;n++){
            float a=Tau*n/44;
            if(Mathf.Abs(Mathf.Cos(a))<.18f)continue; // pylon and keel
            Vector3 P(float angle,float r,float z)=>c+CowlPoint(angle,r,z,.039f);
            var rail=P(a,.983f,-.988f);
            Rod(Steel,rail,rail+V(0,0,.441f),.009f,7);
            for(int k=0;k<9;k++){
                float z=-.571f-.046f*k;
                Panel(k%2==0?0x626974:0x4a535b,
                    P(a,.966f,z-.024f),P(a+Tau/44,.966f,z-.024f),
                    P(a+Tau/44,.985f,z),P(a,.985f,z),true);
            }
        }
        var nacelle=current;
        var sleeve=Begin("LEAP translating sleeve "+s,w,c,pivot);
        maxSleeves[s<0?0:1]=new Joint(sleeve,Vector3.forward,s);
        Ring(Dark,-.71f,.945f,0,-1.255f,.912f,.019f,0,.204f);
        Ring(Al,-1.255f,.912f,.019f,-1.255f,.929f,.019f,.204f,.204f);
        Ring(Cowl,-1.255f,.929f,.019f,-.918f,1.019f,.055f,.204f);
        Ring(Cowl,-.918f,1.019f,.055f,-.563f,1.072f,.087f);
        Ring(Steel,-.563f,1.072f,.087f,-.551f,1.073f,.087f);
        Ring(Trim,-.551f,1.073f,.087f,-.551f,.946f,.026f);
        Ring(Guard,-.551f,.946f,.026f,-.71f,.945f,0);
        // Continue on the fixed parent. The fan and pylon stay stationary.
        Begin("LEAP fan inlet "+s,nacelle,c,c);
        Ring(Guard,-.551f,.966f,.022f,-.551f,1.073f,.087f);
        Ring(Cowl,-.551f,1.073f,.087f,.23f,1.129f,.116f);
        Ring(Dark,.23f,1.129f,.116f,.24f,1.129f,.116f);
        Ring(Cowl,.24f,1.129f,.116f,.95f,1.135f,.119f);
        Ring(Steel,.95f,1.135f,.119f,.96f,1.135f,.119f);
        Ring(Cowl,.96f,1.135f,.119f,1.196f,1.115f,.11f);
        // One continuous rolled lip. Duplicate longitudinal boundaries here
        // would leave a hard facet at each station after normal calculation.
        float[] lipZ={1.196f,1.34f,1.437f,1.495f,1.517f,1.513f,1.49f,1.433f,1.33f,1.225f};
        float[] lipR={1.115f,1.092f,1.063f,1.028f,.992f,.964f,.940f,.915f,.894f,.886f};
        float[] lift={.110f,.100f,.091f,.074f,.055f,.040f,.028f,.013f,.004f,0};
        Grid(InletMetal,144,36,(u,v)=>{
            int i=Mathf.Min(8,Mathf.FloorToInt(v*9));
            float f=v*9-i;
            Vector3 Point(int n)=>CowlPoint(u*Tau,lipR[n],lipZ[n],lift[n]);
            var a=Point(i);var b=Point(i+1);
            var m0=(b-Point(Mathf.Max(0,i-1))).normalized*(b-a).magnitude;
            var m1=(Point(Mathf.Min(9,i+2))-a).normalized*(b-a).magnitude;
            return c+Vector3.Lerp(a,b,f*f*(3-2*f))+f*(1-f)*((1-f)*m0-f*m1);
        });
        Ring(Steel,1.225f,.886f,0,1.218f,.886f,0);
        Ring(0x8896a0,1.218f,.886f,0,.934f,.883f,0);
        Ring(Dark,.934f,.883f,0,.59f,.883f,0);
        Rod(0x090c11,c+V(0,0,.575f),c+V(0,0,.594f),.883f,72);
        // Body-side vortex generator and the latch rail under the split cowls.
        var baseFront=c+V(-s*1.072f,.336f,.824f);
        var baseRear=c+V(-s*1.064f,.336f,.062f);
        Panel(Cowl,baseFront,baseFront+V(-s*.20f,.092f,-.45f),
            baseRear+V(-s*.211f,.085f,-.053f),baseRear,true);
        Box(Steel,c+V(0,-1.013f,.56f),V(.036f,.014f,.76f));
        for(int i=0;i<4;i++)Box(Al,c+V(0,-1.026f,.288f+.177f*i),V(.103f,.016f,.046f));
        for(int i=0;i<72;i++){
            float a=Tau*i/72;
            var p=c+CowlPoint(a,1.114f,1.213f,.109f);
            var normal=V(Mathf.Cos(a),Mathf.Sin(a),.15f);
            Rod(Steel,p-normal*.003f,p+normal*.003f,.005f,5);
        }
        fans.Add(new Joint(Begin("Fan",w,c,pivot),Vector3.forward,s));
        for(int i=0;i<18;i++){
            float a=i*Tau/18;
            Grid(0x303842,7,23,(u,v)=>c+BladePoint(a,u,v),true);
            Grid(InletMetal,3,23,(u,v)=>c+BladePoint(a,u*.057f,v)
                +Vector3.forward*(.004f+.006f*Mathf.Sin(u*Mathf.PI)),true);
        }
        Ball(0x131820,c+V(0,0,.79f),V(.219f,.219f,.32f),48);
        Grid(White,92,2,(u,v)=>{
            float a=1.54f+Tau*1.13f*u,r=.015f+.133f*u*u;
            r+=(v-.5f)*(.005f+.029f*Mathf.Sin(Mathf.PI*u*.79f));
            return c+V(r*Mathf.Cos(a),r*Mathf.Sin(a),.794f+.32f*Mathf.Sqrt(1-r*r/(.219f*.219f)));
        },true);
    }
}
