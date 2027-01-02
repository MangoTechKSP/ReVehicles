using System.Collections.Generic;
using UnityEngine;

internal sealed partial class Jet
{
    static readonly float[] sevenSpan={1.86f,4.35f,7.8f,10.65f,13.5f,16.21f,Boeing757.TipRoot};
    readonly List<Move757> motion757=new List<Move757>();
    readonly Transform[] rotor757=new Transform[2];
    readonly float[] fanAngle757=new float[2];
    internal bool Ground757;

    enum Surface757 { Spar,Slat,Vane,Flap,Spoiler,Aileron,Elevator,Rudder }
    sealed class Move757
    {
        internal Transform Node;
        internal Vector3 Closed,Hinge;
        internal Surface757 Kind;
        internal int Side;
        internal bool GroundOnly;
        internal float Station,Length;
    }

    static float Lead757(float x)=>16.91f+.55f*Mathf.Min(x,10.65f)+.562f*Mathf.Max(0,x-10.65f);
    static float Aft757(float x)=>26.31f+.028f*Mathf.Min(x,7.7f)+.224f*Mathf.Max(0,x-7.7f);
    static float Chord757(float x)=>Aft757(x)-Lead757(x);

    Vector3 Foil757(int side,float x,float chord,float skin)
    {
        float camber=.076f*chord*(1-chord);
        float c=Chord757(x),f=x/Boeing757.TipRoot;
        float thickness=Mathf.Lerp(.135f,.09f,f);
        float shape=5*thickness*c*(.2969f*Mathf.Sqrt(Mathf.Max(0,chord))-.126f*chord-
            .3516f*chord*chord+.2843f*chord*chord*chord-.1036f*chord*chord*chord*chord);
        float incidence=Mathf.Lerp(.026f,-.024f,f);
        float y=-.772f+.0758f*(x-1.86f)+c*(camber+incidence*(.31f-chord))+shape*skin;
        return V(side*x,y,WingZ757(Lead757(x)+c*chord));
    }

    Transform Leaf757(string name,Transform parent,Vector3 origin,Vector3 pivot,Vector3 finish,
        int side,Surface757 kind,float station,float span)
    {
        var node=Begin(name,parent,pivot,origin);
        motion757.Add(new Move757{Node=node,Closed=node.localPosition,Hinge=(finish-pivot).normalized*side,
            Kind=kind,Side=side,Station=station,Length=span});
        return node;
    }

    void Wing757(int s)
    {
        Transform previous=root;
        Vector3 parentPivot=Vector3.zero;
        for(int i=0;i<sevenSpan.Length-1;i++){
            float start=sevenSpan[i],end=sevenSpan[i+1],centre=(start+end)*.5f,chord=Chord757(centre);
            float X(float u)=>Mathf.Lerp(start,end,u);
            Vector3 pivot=Foil757(s,start,.35f,0);
            var spar=Leaf757("757 articulated spar "+s+" "+i,previous,parentPivot,pivot,
                Foil757(s,end,.35f,0),s,Surface757.Spar,start,end-start);
            previous=spar;parentPivot=pivot;
            bool aileron=i>=4;
            bool flaps=!aileron;
            bool spoiler=i<=3;
            float nose=i<5?.129f:0;
            const float hinge=.722f;
            for(int face=-1;face<=1;face+=2){
                if(i==0&&face<0)OpenLowerWingBay(s,0xaeb8be,start,end,TwinMainOuter,TwinBayZ(TwinMainFore),TwinBayZ(TwinMainAft),
                    nose,hinge,(x,chordwise)=>Foil757(s,x,chordwise,-1));
                else Grid(face>0?0xc5cbd0:0xaeb8be,14,15,
                    (u,v)=>Foil757(s,X(u),Mathf.Lerp(nose,face>0&&spoiler?.557f:hinge,v),face),s!=face);
                if(face>0)Grid(0x777f84,14,2,(u,v)=>Foil757(s,X(u),.317f+.002f*v,1)+V(0,.0035f,0),s<0);
            }
            Grid(0x677481,12,3,(u,v)=>Foil757(s,X(u),hinge,2*v-1),s>0);
            Grid(0x677481,12,3,(u,v)=>Foil757(s,X(u),nose,2*v-1),s<0);
            for(int side=0;side<=1;side++){
                int j=side;
                Grid(0x969da4,12,2,(u,v)=>Foil757(s,X(j),Mathf.Lerp(nose,hinge,u),2*v-1),s!=(side==0?1:-1));
            }
            if(i==0){
                var p=Foil757(s,2.53f,.015f,-.16f);
                Ball(Guard,p-V(0,0,.13f),V(.165f,.092f,.162f),16);
                Ball(LandingLens,p,V(.127f,.069f,.084f),18);
                Beam(s<0?0:1,spar,p-pivot+V(0,-.031f,.097f),4,s*2,133,22);
            }
            if(i==1)PW2037(s,spar,pivot);
            if(long757&&i==0){
                for(int mark=0;mark<2;mark++){
                    float centerline=mark==0?.458f:.647f;
                    Grid(0xd5d2b6,12,2,(u,v)=>Foil757(s,X(.198f+.746f*u),
                        centerline+.008f*v,1)+V(0,.004f,0),s<0);
                }
                for(int mark=0;mark<3;mark++){
                    float at=.36f+.22f*mark;
                    for(int f=-1;f<=1;f+=2)
                        Grid(0xb3ad88,3,5,(u,v)=>Foil757(s,X(at+.092f*v+.034f*u),
                            .553f+.076f*f*(1-v),1)+V(0,.004f,0),s*f<0);
                }
            }
            void Device(string name,Surface757 kind,float a,float b,float t0,float t1,int paint)
            {
                var p=Foil757(s,a,t0,0);
                Leaf757(name,spar,pivot,p,Foil757(s,b,t0,0),s,kind,centre,chord);
                for(int face=-1;face<=1;face+=2){
                    Grid(paint,11,12,(u,v)=>Foil757(s,Mathf.Lerp(a,b,u),Mathf.Lerp(t0,t1,v),face),s!=face);
                }
                for(int k=0;k<2;k++){
                    int edge=k;
                    Grid(0x7e8a94,10,2,(u,v)=>Foil757(s,Mathf.Lerp(a,b,u),edge==0?t0:t1,2*v-1),s!=(edge==0?1:-1));
                    Grid(0x929da6,8,2,(u,v)=>Foil757(s,edge==0?a:b,Mathf.Lerp(t0,t1,u),2*v-1),s!=(edge==0?-1:1));
                }
            }
            if(i<5)Device("757 slat "+s+" "+i,Surface757.Slat,start+.006f,end-.006f,0,nose-.001f,Al);
            if(spoiler){
                int count=i==1||i==2?2:1;
                for(int j=0;j<count;j++){
                    float a=X((float)j/count)+.012f,b=X((float)(j+1)/count)-.012f;
                    Vector3 top=Foil757(s,a,.557f,1);
                    Leaf757("757 spoiler "+s+" "+i+"."+j,spar,pivot,top,Foil757(s,b,.557f,1),s,
                        Surface757.Spoiler,centre,chord);
                    motion757[motion757.Count-1].GroundOnly=i==1&&j==1;
                    for(int face=0;face<2;face++)Grid(face==0?0xb5bec4:0x737e82,9,6,
                       (u,v)=>Foil757(s,Mathf.Lerp(a,b,u),Mathf.Lerp(.557f,hinge-.002f,v),1)-V(0,.025f*face,0),s!=(face==0?1:-1));
                }
            }
            if(aileron){
                float a=start+(i==4?.017f:0),b=end-(i==5?.43f:0);
                Device("757 aileron "+s+" "+i,Surface757.Aileron,a,b,hinge,1,0xd7dbdd);
                if(i==5)for(int face=-1;face<=1;face+=2)
                    Grid(Al,4,5,(u,v)=>Foil757(s,Mathf.Lerp(b,end,u),Mathf.Lerp(hinge,1,v),face),s!=face);
            }
            if(flaps){
                Device("757 flap vane "+s+" "+i,Surface757.Vane,start+.019f,end-.014f,hinge,.805f,0x9ca8b2);
                Device("757 flap "+s+" "+i,Surface757.Flap,start+.019f,end-.014f,.806f,1,0xd7dadd);
                for(int j=0;j<2;j++){
                    Vector3 f=Foil757(s,X(.28f+.39f*j),.765f,-1);
                    Begin("757 flap track "+s+" "+i+"."+j,spar,f,pivot);
                    Grid(0xb4bdc3,22,24,(u,v)=>{
                        float r=Mathf.Sin(Mathf.PI*v),a=Tau*u;
                        return f+V(.065f*Mathf.Cos(a)*r,-.035f+.117f*Mathf.Sin(a)*r,chord*(.25f-.56f*v));
                    });
                    Rod(Steel,f+V(0,-.069f,.245f),f+V(0,-.087f,-.21f),.027f,10);
                }
            }
        }
        BlendedTip757(s,previous,parentPivot);
    }

    Vector3 Tip757(int s,float u,float v,float side)
    {
        Vector3 p=Foil757(s,Boeing757.TipRoot,v,side);
        float outboard=1.483f*(1-Mathf.Pow(1-u,2.6f));
        float rise=2.43f*u*u;
        float station=1.567f*u*u, taper=1-.72f*u;
        float hinge=WingZ757(Lead757(Boeing757.TipRoot));
        return V(s*(Boeing757.TipRoot+outboard+.027f*side*Mathf.Sin(Mathf.PI*v)*(1-u)),p.y+rise,
            hinge-station+(p.z-hinge)*taper);
    }

    void BlendedTip757(int s,Transform parent,Vector3 parentPivot)
    {
        Begin("757 blended winglet "+s,parent,Foil757(s,Boeing757.TipRoot,0,0),parentPivot);
        for(int f=-1;f<=1;f+=2){
            Grid(Tip,28,16,(u,v)=>Tip757(s,u,v,f),s!=f);
            Grid(StripePaint,9,11,(u,v)=>Tip757(s,Mathf.Lerp(.695f,.748f,u)+v*.084f,v,f)+V(.007f*s*f,0,0),s!=f);
        }
        var spot=Tip757(s,.152f,.203f,0);
        Ball(s<0?RedLens:GreenLens,spot,V(.085f,.056f,.127f),18);
        Ball(WingStrobe,Tip757(s,.16f,.82f,0),V(.055f,.035f,.071f),16);
    }

    void PoseWing757(float roll,float pitch,float yaw,float flap,float spoiler,JetModel.WingResponse flex,float dt)
    {
        float previousAngle=0;
        float deflection=Boeing757.Flap(flap),fowler=Boeing757.Fowler(flap),slat=Boeing757.Slat(flap);
        foreach(var node in motion757){
            float side=node.Side;
            Vector3 position=node.Closed;
            float angle;
            switch(node.Kind){
                case Surface757.Spar:
                    if(node.Station<2)previousAngle=0;
                    float tip=side<0?flex.left:flex.right;
                    float Rise(float x)=>Mathf.Pow(Mathf.Clamp01((x-1.86f)/17.165f),1.81f)*tip;
                    float local=Mathf.Atan2(Rise(node.Station+node.Length)-Rise(node.Station),node.Length)*Mathf.Rad2Deg;
                    node.Node.localRotation=Quaternion.AngleAxis(side*(local-previousAngle),Vector3.forward);
                    previousAngle=local;
                    continue;
                case Surface757.Slat:
                    angle=-18*slat;
                    position+=V(0,-.063f*slat,node.Length*.036f*slat);
                    break;
                case Surface757.Vane:
                    angle=-.53f*deflection;
                    position+=V(0,-node.Length*.019f*fowler,-node.Length*.029f*fowler);
                    break;
                case Surface757.Flap:
                    angle=-deflection;
                    position+=V(0,-node.Length*.058f*fowler,-node.Length*.075f*fowler);
                    break;
                case Surface757.Spoiler:
                    angle=51*Boeing757.Spoiler(spoiler,roll,node.Side,Ground757,node.GroundOnly);
                    break;
                case Surface757.Aileron:angle=roll*side*22;break;
                case Surface757.Elevator:angle=23*pitch;break;
                default:angle=-26*yaw;break;
            }
            node.Node.localPosition=position;
            node.Node.localRotation=Quaternion.AngleAxis(angle,node.Hinge);
        }
        for(int i=0;i<rotor757.Length;i++)if(rotor757[i]){
            fanAngle757[i]=Mathf.Repeat(fanAngle757[i]+N1757[i]*6*3650f*Mathf.Max(0,dt),360);
            rotor757[i].localRotation=Quaternion.Euler(0,0,fanAngle757[i]);
        }
    }
}
