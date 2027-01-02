using System.Collections.Generic;
using UnityEngine;

internal sealed partial class Jet
{
    enum Surface763 { Spar, Slat, Vane, Flap, Spoiler, AileronInner, AileronOuter, Elevator, Rudder }
    sealed class Joint763
    {
        internal Transform Part;
        internal Vector3 Rest,Axis;
        internal Surface763 Surface;
        internal int Side;
        internal float SpanStart,SpanLength,Chord;
        internal bool HatchOverride;
    }

    static readonly float[] edges763={2.51f,5.85f,10.10f,12.37f,16.61f,20.62f,Boeing767.TipRoot};
    readonly List<Joint763> surfaces763=new List<Joint763>();
    readonly Transform[] fans763=new Transform[2];
    readonly float[] fanAngle763=new float[2];
    internal bool Ground763;
    internal float AirKnots763;
    bool aileronLocked763;
    float outboardTravel763=1;
    static float Leading763(float x)=>18.38f+.685f*(x-2.51f);
    static float Trailing763(float x)=>x<11.85f?29.61f+.093f*(x-2.51f):30.4786f+.393f*(x-11.85f);
    static float Chord763(float x)=>Trailing763(x)-Leading763(x);

    static Vector3 Foil763(int side,float x,float t,float face)
    {
        float chord=Chord763(x),ratio=x/Boeing767.TipRoot;
        float thick=5*chord*Mathf.Lerp(.146f,.105f,ratio)*(.2969f*Mathf.Sqrt(Mathf.Max(0,t))-.1260f*t-
            .3516f*t*t+.2843f*t*t*t-.1036f*t*t*t*t);
        float camber=chord*(.078f*t*(1-t)+Mathf.Lerp(.027f,-.017f,ratio)*(.31f-t));
        return V(side*x,-1.036f+.0617f*(x-2.51f)+camber+face*thick,Boeing767.Z(Leading763(x)+t*chord));
    }

    Transform JointSurface763(string name,Transform parent,Vector3 origin,Vector3 pivot,Vector3 end,
        int side,Surface763 type,float x=0,float span=0,float chord=0,bool hatchOverride=false)
    {
        var part=Begin(name,parent,pivot,origin);
        surfaces763.Add(new Joint763{Part=part,Rest=part.localPosition,Axis=(end-pivot).normalized*side,
            Surface=type,Side=side,SpanStart=x,SpanLength=span,Chord=chord,HatchOverride=hatchOverride});
        return part;
    }

    void Wing763(int side)
    {
        var previous=root;
        Vector3 origin=Vector3.zero;
        for(int i=0;i<edges763.Length-1;i++){
            float start=edges763[i],end=short767&&i==5?23.47f:edges763[i+1],chord=Chord763((start+end)*.5f);
            Vector3 pivot=Foil763(side,start,.32f,0);
            var section=JointSurface763("767 elastic wing section "+side+" "+i,previous,origin,pivot,
                Foil763(side,end,.32f,0),side,Surface763.Spar,start,end-start,chord);
            previous=section;origin=pivot;
            int spoilerPanels=i==0||i==4?1:i==1||i==3?2:0;
            bool flap=i!=2&&i!=5;
            const float slat=.113f,hinge=.718f;
            float Span(float u)=>Mathf.Lerp(start,end,u);
            for(int f=-1;f<=1;f+=2){
                if(i==0&&f<0)OpenLowerWingBay(side,0xadb8be,start,end,TwinMainOuter,TwinBayZ(TwinMainFore),TwinBayZ(TwinMainAft),
                    slat,hinge,(x,chordwise)=>Foil763(side,x,chordwise,-1));
                else Grid(f>0?0xbec8ce:0xadb8be,15,18,
                    (u,v)=>Foil763(side,Span(u),Mathf.Lerp(slat,f>0&&spoilerPanels>0?.547f:hinge,v),f),side!=f);
                if(f>0)Grid(0x707d85,15,2,(u,v)=>Foil763(side,Span(u),.405f+.002f*v,1)+V(0,.003f,0),side<0);
            }
            Grid(0x64707a,13,3,(u,v)=>Foil763(side,Span(u),slat,2*v-1),side<0);
            Grid(0x697783,13,3,(u,v)=>Foil763(side,Span(u),hinge,2*v-1),side>0);

            void Device(string name,Surface763 kind,float a,float b,float front,float back,int paint,bool hatchOverride=false)
            {
                float y=kind==Surface763.Spoiler?1:0;
                var p=Foil763(side,a,front,y);
                JointSurface763(name,section,pivot,p,Foil763(side,b,front,y),side,kind,0,0,chord,hatchOverride);
                for(int f=-1;f<=1;f+=2)
                    Grid(paint,13,12,(u,v)=>{
                        float x=Mathf.Lerp(a,b,u),t=Mathf.Lerp(front,back,v);
                        return kind==Surface763.Spoiler?Foil763(side,x,t,1)-V(0,.028f*(1-f)*.5f,0):Foil763(side,x,t,f);
                    },side!=f);
                if(kind!=Surface763.Spoiler){
                    Grid(0x6d7b85,11,2,(u,v)=>Foil763(side,Mathf.Lerp(a,b,u),front,2*v-1),side<0);
                    Grid(0x87919a,11,2,(u,v)=>Foil763(side,Mathf.Lerp(a,b,u),back,2*v-1),side>0);
                }
            }

            Device("767 slat "+side+" "+i,Surface763.Slat,start+.012f,end-.012f,0,slat-.001f,Al);
            for(int j=0;j<spoilerPanels;j++){
                float a=Span((float)j/spoilerPanels)+.011f,b=Span((float)(j+1)/spoilerPanels)-.011f;
                Device("767 spoiler "+side+" "+i+"."+j,Surface763.Spoiler,a,b,.547f,hinge-.002f,0xc1c6c9,i==0);
            }
            if(flap){
                float startFlap=hinge;
                if(i<2){
                    Device("767 inboard flap vane "+side+" "+i,Surface763.Vane,start+.018f,end-.017f,hinge,.801f,0x8b9aa5);
                    startFlap=.803f;
                }
                Device("767 Fowler flap "+side+" "+i,Surface763.Flap,start+.018f,end-.017f,startFlap,1,0xc7cdd0);
                for(int track=0;track<2;track++){
                    var at=Foil763(side,Span(.26f+.45f*track),.749f,-1);
                    Begin("767 flap carriage fairing "+side+" "+i+"."+track,section,pivot,pivot);
                    Grid(0xa8b2b8,26,22,(u,v)=>{
                        var r=Mathf.Sin(Mathf.PI*v);
                        return at+V(.092f*r*Mathf.Cos(Tau*u),-.074f+.188f*r*Mathf.Sin(Tau*u),chord*(.25f-.583f*v));
                    });
                    Rod(Steel,at+V(0,-.062f,.192f),at+V(0,-.159f,-.32f),.027f,12);
                }
            }else{
                Device(i==2?"767 inboard aileron "+side:"767 outboard aileron "+side,
                    i==2?Surface763.AileronInner:Surface763.AileronOuter,start+.014f,end-.362f,hinge,1,0xd0d3d6);
                for(int f=-1;f<=1;f+=2)
                    Grid(Al,4,5,(u,v)=>Foil763(side,Mathf.Lerp(end-.362f,end,u),Mathf.Lerp(hinge,1,v),f),side!=f);
            }
            if(i==0){
                var pos=Foil763(side,3.09f,.021f,-.16f);
                Ball(Guard,pos-V(0,0,.137f),V(.207f,.12f,.169f),20);
                Ball(LandingLens,pos,V(.153f,.092f,.081f),22);
                Beam(side<0?0:1,section,pos-pivot+V(0,-.016f,.098f),4,2.6f*side,136,23);
            }
            if(i==1)Engine763(side,section,pivot);
        }
        if(short767)PlainTip762(side,previous,origin);else Winglet763(side,previous,origin);
    }

    void PlainTip762(int side,Transform spar,Vector3 origin)
    {
        var pivot=Foil763(side,23.47f,0,0);
        Begin("767-200ER flush wing cap "+side,spar,pivot,origin);
        Vector3 Point(float u,float t,int face)
        {
            float span=23.47f+(Boeing767.TipRoot-23.47f)*u*Mathf.Pow(Mathf.Max(0,Mathf.Sin(Mathf.PI*t)),.36f);
            Vector3 p=Foil763(side,span,t,0);
            return p+Vector3.up*(Foil763(side,span,t,face).y-p.y)*Mathf.Sqrt(Mathf.Max(0,1-u*u));
        }
        foreach(int face in new[]{-1,1})
            Grid(Tip,15,28,(u,v)=>Point(u,v,face),side!=face);
        var nav=Point(.58f,.20f,0);
        Ball(side<0?RedLens:GreenLens,nav,V(.069f,.059f,.132f),19);
        var flash=Point(.64f,.59f,0);
        Ball(WingStrobe,flash,V(.066f,.050f,.094f),17);
        Rod(0x626b71,Point(.4f,.96f,0),Point(.4f,.96f,0)+V(0,0,-.232f),.007f,8);
    }

    static Vector3 Tip763(int side,float rise,float t,float face)
    {
        float root=Boeing767.TipRoot;
        var y=Foil763(side,root,t,face);
        float f=1-Mathf.Pow(1-rise,2.54f);
        float outboard=(Boeing767.Span*.5f-root)*f;
        float crown=3.38f*rise*rise;
        float z=Boeing767.Z(Leading763(root));
        return V(side*(root+outboard+.023f*face*Mathf.Sin(Mathf.PI*t)*(1-rise)),
            y.y+crown,z-2.16f*rise*rise+(y.z-z)*(1-.77f*rise));
    }
    void Winglet763(int side,Transform spar,Vector3 origin)
    {
        var pivot=Foil763(side,Boeing767.TipRoot,0,0);
        Begin("767 blended winglet "+side,spar,pivot,origin);
        for(int f=-1;f<=1;f+=2){
            Grid(Tip,32,20,(u,v)=>Tip763(side,u,v,f),side!=f);
            Grid(StripePaint,9,10,(u,v)=>Tip763(side,.72f+.057f*u+.092f*v,v,f)+V(.008f*side*f,0,0),side!=f);
        }
        var nav=Tip763(side,.122f,.175f,0);
        Ball(side<0?RedLens:GreenLens,nav,V(.091f,.064f,.127f),20);
        Ball(WingStrobe,Tip763(side,.122f,.826f,0),V(.061f,.041f,.082f),16);
    }

    void PoseWing763(float roll,float pitch,float yaw,float flap,float brake,JetModel.WingResponse flex,float dt)
    {
        float prev=0,flapAngle=Boeing767.Trailing(flap),slats=Boeing767.Leading(flap);
        float throwFraction=flapAngle/34;
        aileronLocked763=Boeing767.AileronLocked(AirKnots763,aileronLocked763);
        outboardTravel763=JetModel.Approach(outboardTravel763,aileronLocked763?0:1,dt,.65f);
        foreach(var node in surfaces763){
            int side=node.Side;
            Vector3 position=node.Rest;
            float angle;
            switch(node.Surface){
                case Surface763.Spar:
                    if(node.SpanStart<2.6f)prev=0;
                    float tip=side<0?flex.left:flex.right;
                    float Rise(float x)=>Mathf.Pow(Mathf.Clamp01((x-2.51f)/(Boeing767.TipRoot-2.51f)),1.87f)*tip;
                    float a=Mathf.Atan2(Rise(node.SpanStart+node.SpanLength)-Rise(node.SpanStart),node.SpanLength)*Mathf.Rad2Deg;
                    node.Part.localRotation=Quaternion.AngleAxis(side*(a-prev),Vector3.forward);
                    prev=a;continue;
                case Surface763.Slat:
                    angle=-19*slats;
                    position+=V(0,-.068f*slats,.037f*node.Chord*slats);
                    break;
                case Surface763.Vane:
                    angle=-.52f*flapAngle;
                    position+=V(0,-.015f*node.Chord*throwFraction,-.032f*node.Chord*throwFraction);
                    break;
                case Surface763.Flap:
                    angle=-flapAngle;
                    position+=V(0,-.056f*node.Chord*throwFraction,-.078f*node.Chord*throwFraction);
                    break;
                case Surface763.Spoiler:
                    int hatch=side<0?4:short767?5:6;
                    bool protectedExit=node.HatchOverride&&(entry763[hatch]>.04f||!short767&&entry763[hatch+1]>.04f);
                    angle=protectedExit?0:53*Boeing767.Spoiler(brake,roll,side,Ground763);
                    break;
                case Surface763.AileronInner:angle=22*roll*side-8*throwFraction;break;
                case Surface763.AileronOuter:
                    angle=22*roll*side*outboardTravel763;
                    break;
                case Surface763.Elevator:angle=25*pitch;break;
                default:angle=-27*yaw;break;
            }
            node.Part.localPosition=position;
            node.Part.localRotation=Quaternion.AngleAxis(angle,node.Axis);
        }
        for(int i=0;i<fans763.Length;i++)if(fans763[i]){
            fanAngle763[i]=Mathf.Repeat(fanAngle763[i]+N1757[i]*6*3410f*Mathf.Max(0,dt),360);
            fans763[i].localRotation=Quaternion.Euler(0,0,fanAngle763[i]);
        }
    }
}
