using System;
using UnityEngine;

internal sealed partial class Jet
{
    // These dimensions are paired with the openings in the pressure shell.
    float TwinNoseFore=>b767?2.30f:b777?3.06f:3.10f;
    float TwinNoseAft=>b767?6.10f:b777?7.22f:6.72f;
    float TwinNoseHalf=>b767?.702f:b777?.823f:.572f;
    float TwinMainFore=>b767?BodyStation763(24.53f):b777?WingStation777(34.49f):ShipStation757(22.23f);
    float TwinMainAft=>b767?BodyStation763(29.41f):b777?WingStation777(39.81f):ShipStation757(25.71f);
    float TwinMainOuter=>b767?2.88f:b777?3.44f:2.93f;
    const float TwinMainKeel=.101f;

    float TwinBayZ(float station)=>b767?Z763(station):b777?Z777(station):Z757(station);

    float LowerHullAt(float station,float x)
    {
        float bottom=ForwardProfile(station,3),waist=ForwardProfile(station,2);
        float width=Mathf.Abs(x);
        if(width<.0001f)return bottom;
        for(int i=0;i<17;i++){
            float height=(bottom+waist)*.5f;
            if(ForwardSkin(1,station,height,0).x<width)bottom=height;
            else waist=height;
        }
        return (bottom+waist)*.5f;
    }

    float TwinSill(float station,float x,bool nose)
    {
        if(nose)return LowerHullAt(station,x);
        float width=TwinMainOuter;
        float rise=b767?.52f:b777?.54f:.40f;
        return ForwardProfile(station,3)-.028f+rise*Mathf.Pow(Mathf.Abs(x)/width,2.8f);
    }

    Vector3 TwinSillPoint(float station,float x,bool nose,float lift=0)
        =>V(x,TwinSill(station,x,nose)+lift,TwinBayZ(station));

    Vector3 TwinLowerWing(int side,float x,float station)
    {
        float z=TwinBayZ(station);
        Vector3 Point(float chord)=>b767?Foil763(side,x,chord,-1):
            b777?Foil77w(side,x,chord,-1):Foil757(side,x,chord,-1);
        return Point(Mathf.InverseLerp(Point(0).z,Point(1).z,z));
    }

    void MainWellFairing(int side,float front,float back,float inner,float outer,
        Func<float,float,Vector3> sill,Func<float,float> stationY,Func<float,float,Vector3> wing)
    {
        Begin("Main wheel bay wing fairing "+side,root,Vector3.zero);
        Grid(Belly,24,22,(u,v)=>{
            float d=Mathf.Lerp(front,back,u),x=outer+.91f*v;
            return Vector3.Lerp(sill(x,d),wing(x,d),Mathf.SmoothStep(0,1,v));
        },side>0);
        for(int end=0;end<2;end++){
            bool leading=end==0;
            float station=leading?front:back;
            Grid(Belly,32,24,(u,v)=>{
                float d=station+(leading?-1.94f:1.55f)*v;
                var start=sill(outer*u,d);
                var body=ForwardSkin(side,d,Mathf.Lerp(ForwardProfile(d,3),stationY(d),u*u),0);
                return Vector3.Lerp(start,body,Mathf.SmoothStep(0,1,v));
            },(side>0)!=leading);
        }
        Grid(Belly,7,23,(u,v)=>sill(inner*u,Mathf.Lerp(front,back,v)),side>0);
    }

    void OpenLowerWingBay(int side,int paint,float low,float high,float outer,float ahead,float behind,
        float slat,float flap,Func<float,float,Vector3> point)
    {
        float lip=Mathf.Clamp(outer,low,high);
        if(lip>low){
            for(int end=0;end<2;end++){
                bool front=end==0;
                Grid(paint,16,24,(u,v)=>{
                    float x=Mathf.Lerp(low,lip,u);
                    float at=Mathf.InverseLerp(point(x,0).z,point(x,1).z,front?ahead:behind);
                    at=Mathf.Clamp(at,slat,flap);
                    return point(x,front?Mathf.Lerp(slat,at,v):Mathf.Lerp(at,flap,v));
                },side>0);
            }
        }
        if(high>lip)Grid(paint,37,25,(u,v)=>point(Mathf.Lerp(lip,high,u),Mathf.Lerp(slat,flap,v)),side>0);
    }

    void BuildTwinWheelBay(int side,string typeName,Transform[] leaves,Vector3[] axes)
    {
        bool nose=side==0;
        float front=nose?TwinNoseFore:TwinMainFore,back=nose?TwinNoseAft:TwinMainAft;
        float left=nose?-TwinNoseHalf:side*TwinMainKeel,right=nose?TwinNoseHalf:side*TwinMainOuter;
        float width=Mathf.Abs(right-left),center=(left+right)*.5f;
        float near=TwinBayZ(front),far=TwinBayZ(back),z=(near+far)*.5f;
        float roof=b767?(nose?-1.46f:-.85f):b777?(nose?-1.45f:-.82f):(nose?-1.09f:-.63f);
        const int frame=0x6b756e,liner=0x888f83,seal=0x434e50;
        if(!nose)MainWellFairing(side,front,back,TwinMainKeel,TwinMainOuter,
            (x,d)=>TwinSillPoint(d,side*x,false),d=>Mathf.Lerp(ForwardProfile(d,3),ForwardProfile(d,2),.311f),
            (x,d)=>TwinLowerWing(side,x,d));
        Begin(typeName+" lined gear well "+side,root,Vector3.zero);
        Box(liner,V(center,roof,z),V(width,.047f,near-far));
        for(int edge=0;edge<2;edge++){
            float x=edge==0?left:right;
            float station=edge==0?front:back;
            Grid(frame,24,5,(u,v)=>{
                var p=TwinSillPoint(Mathf.Lerp(front,back,u),x,nose,.017f);
                return V(p.x,Mathf.Lerp(p.y,roof,v),p.z);
            },(x==left)==(side>=0));
            Grid(frame,42,4,(u,v)=>{
                var p=TwinSillPoint(station,Mathf.Lerp(left,right,u),nose,.015f);
                return V(p.x,Mathf.Lerp(p.y,roof,v),p.z);
            },(edge==0)==(side>=0));
        }
        for(int i=0;i<8;i++){
            float station=Mathf.Lerp(front,back,(i+.5f)/8);
            Box(0x9aa095,V(center,roof-.045f,TwinBayZ(station)),V(width,.081f,.052f));
            foreach(float rail in new[]{.19f,.48f,.81f}){
                float x=Mathf.Lerp(left,right,rail);
                var at=V(x,roof-.102f,TwinBayZ(station));
                Rod(Al,at,at+Vector3.up*.024f,.024f,9);
            }
        }
        for(int i=0;i<3;i++){
            float x=Mathf.Lerp(left,right,.103f+i*.047f),y=roof-.164f-i*.092f;
            var a=V(x,y,near-.086f);
            var b=V(x,y,far+.173f);
            Rod(i==0?0x3a4852:i==2?0x82936e:Al,a,b,.016f,13);
            Rod(liner,b,V(x,roof-.028f,far+.041f),.017f,13);
        }
        int count=nose?4:2;
        float split=nose?Mathf.Clamp(front+.65f*(back-front),front+.1f,back-.1f):front;
        for(int i=0;i<count;i++){
            int sideIndex=i%2;
            float edge=sideIndex==0?left:right;
            float first=nose&&i<2?split:front,last=nose&&i>=2?split:back;
            var hinge=TwinSillPoint(first,edge,nose,.009f);
            var hingeEnd=TwinSillPoint(last,edge,nose,.009f);
            axes[i]=(hinge-hingeEnd).normalized;
            leaves[i]=Begin(typeName+" wheel bay leaf "+side+" "+i,root,hinge);
            Vector3 Point(float u,float v,float layer){
                float x=Mathf.Lerp(edge,center,.005f+.988f*u);
                return TwinSillPoint(Mathf.Lerp(first+.006f,last-.006f,v),x,nose,layer);
            }
            bool reverse=center>edge;
            Grid(Belly,18,24,(u,v)=>Point(u,v,0),reverse);
            Grid(liner,18,24,(u,v)=>Point(u,v,.037f),!reverse);
            // Recess the seal beneath the visible edge so the seam stays
            // dark and the folded tyre cannot be seen through it.
            Grid(seal,1,24,(u,v)=>{
                float x=center+(edge==left?1:-1)*.016f*u;
                return TwinSillPoint(Mathf.Lerp(first+.001f,last-.001f,v),x,nose,.021f);
            },reverse);
            if(nose&&i<2)Grid(seal,19,2,(u,v)=>{
                float x=Mathf.Lerp(edge,center,.008f+.982f*u);
                return TwinSillPoint(first+.022f*(2*v-1),x,true,.023f);
            },reverse);
            foreach(float end in new[]{0f,1f}){
                Grid(seal,18,1,(u,v)=>Point(u,end,v*.037f),(end==0)==reverse);
                Grid(seal,24,1,(u,v)=>Point(end,u,v*.037f),(end!=0)==reverse);
            }
            for(int j=0;j<5;j++){
                float station=(j+.5f)/5f;
                for(int k=0;k<7;k++)Rod(frame,Point(.071f+.857f*k/7,station,.048f),
                    Point(.071f+.857f*(k+1)/7,station,.048f),.016f,9);
                var pin=Point(.056f,station,.060f);
                Rod(Al,pin-Vector3.forward*.064f,pin+Vector3.forward*.064f,.024f,13);
            }
        }
    }

    // Door angles are referenced to the direction from hinge to free edge.
    // With a full-down gear only the short trailing nose leaves stay open.
    void PoseTwinBay(int side,Transform[] doors,Vector3[] axes,float travel)
    {
        bool nose=side==0;
        float open=JumboEase(.025f,.196f,travel);
        float main=open*(1-JumboEase(.865f,.992f,travel));
        for(int i=0;i<(nose?4:2);i++){
            float sign=(i%2==0?-1:1)*(nose?1:side);
            doors[i].localRotation=Quaternion.AngleAxis(sign*96f*(nose&&i<2?open:main),axes[i]);
        }
    }
}
