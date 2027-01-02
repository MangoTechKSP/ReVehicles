using System.Collections.Generic;
using UnityEngine;

internal sealed partial class Jet
{
    enum Surface789 { Slat, Krueger, Flap, Flaperon, Aileron, Spoiler, Elevator, Rudder }
    struct Actuator789
    {
        internal Transform Leaf;
        internal Vector3 Rest,Axis;
        internal Surface789 Type;
        internal float Chord;
        internal int Side,Index;
    }
    readonly List<Actuator789> actuators789=new List<Actuator789>();
    readonly Transform[,] flex789=new Transform[2,3];
    static readonly float[] sparBreaks789={2.885f,11.57f,23.10f,30.06f};
    static readonly float[] slatBreaks789={11.57f,14.76f,17.87f,21.06f,23.10f,28.32f};
    internal bool GroundSpoilers789;
    internal float AirKnots789,AirMach789;
    internal bool CruiseCamber789;
    float camber789;

    static readonly float[,] wingPlan789={
        {2.885f,21.82f,34.14f},{6.15f,23.76f,34.38f},{10.48f,26.52f,34.59f},
        {14.95f,29.43f,35.87f},{19.52f,32.44f,37.76f},{24.05f,35.53f,39.72f},
        {27.18f,38.08f,41.42f},{28.97f,40.25f,42.57f},{30.06f,43.34f,43.36f}
    };
    static float Plan789(float x,int field)
    {
        int i=1;
        while(i<wingPlan789.GetLength(0)-1&&x>wingPlan789[i,0])i++;
        return Mathf.Lerp(wingPlan789[i-1,field],wingPlan789[i,field],
            Mathf.InverseLerp(wingPlan789[i-1,0],wingPlan789[i,0],x));
    }
    static float Chord789(float x)=>Plan789(x,2)-Plan789(x,1);
    Vector3 Foil789(int side,float x,float t,int face)
    {
        float u=Mathf.InverseLerp(2.885f,30.06f,x),c=Chord789(x);
        float thickness=(.124f-.054f*u)*c*2.15f*Mathf.Sqrt(t)*(1-t);
        float body=-.94f+2.42f*Mathf.Pow(u,1.51f)+.49f*Mathf.Pow(u,7);
        float washout=-.36f*(t-.28f)*u*u;
        float rake=stretch787?.6f*Mathf.SmoothStep(0,1,Mathf.InverseLerp(24.05f,30.06f,x)):0;
        return V(side*x,body+.137f*Mathf.Sin(Mathf.PI*t)+washout+face*thickness,Boeing789.Z(MainWingStation787(Plan789(x,1)+t*c)+rake));
    }
    Vector3 SmoothFoil789(int side,float x,float t,int face)
    {
        var p=Foil789(side,x,t,face);
        var span=Foil789(side,Mathf.Min(30.06f,x+.021f),t,face)-Foil789(side,Mathf.Max(2.885f,x-.021f),t,face);
        var chord=t<.0001f?Foil789(side,x,.004f,face)-Foil789(side,x,.004f,-face):
            Foil789(side,x,Mathf.Min(1,t+.004f),face)-Foil789(side,x,Mathf.Max(0,t-.004f),face);
        flatNormals[vertices.Count]=(side*face*Vector3.Cross(span,chord)).normalized;
        return p;
    }
    Transform SurfaceNode789(string name,Transform parent,Vector3 origin,Vector3 p,Vector3 q,int side,
        Surface789 type,float chord=0,int index=0)
    {
        var leaf=Begin(name,parent,p,origin);
        actuators789.Add(new Actuator789{Leaf=leaf,Rest=leaf.localPosition,Axis=(q-p).normalized*side,
            Type=type,Chord=chord,Side=side,Index=index});
        return leaf;
    }

    void Wing789(int side)
    {
        int hand=side<0?0:1;
        var carrier=root;
        Vector3 origin=Vector3.zero;
        const float nose=.119f,trail=.727f,spoiler=.559f;
        for(int i=0;i<3;i++){
            float low=sparBreaks789[i],high=sparBreaks789[i+1];
            var pivot=Foil789(side,low,.314f,0);
            var spar=Begin("787 composite spar "+side+" "+i,carrier,pivot,origin);
            carrier=spar;origin=pivot;flex789[hand,i]=spar;
            float X(float u)=>Mathf.Lerp(low,high,u);
            for(int face=-1;face<=1;face+=2){
                int f=face;
                if(i==0&&f<0)OpenLowerWingBay(side,0xb5bec7,low,high,MainBayOuter789,
                    Boeing789.Z(MainWingStation787(MainBayFore789)),Boeing789.Z(MainWingStation787(MainBayAft789)),
                    nose,trail,(x,chord)=>SmoothFoil789(side,x,chord,-1));
                else Grid(f>0?0xc3cace:0xb5bec7,44,23,(u,v)=>SmoothFoil789(side,X(u),
                    Mathf.Lerp(nose,i==2?trail:f>0?spoiler:trail,v),f),side!=f);
                if(i<2&&f>0)
                    Grid(0x69747d,40,8,(u,v)=>Foil789(side,X(u),Mathf.Lerp(spoiler,trail,v),0),side<0);
            }

            Transform Device(string label,Surface789 form,float a,float b,float from,float to,int paint,int index=0)
            {
                bool top=form==Surface789.Spoiler;
                float pivotT=form==Surface789.Slat||form==Surface789.Krueger?to:from;
                int f0=top?1:0;
                var start=Foil789(side,a,pivotT,f0);
                var leaf=SurfaceNode789("787 "+label+" "+side+" "+index,spar,pivot,start,
                    Foil789(side,b,pivotT,f0),side,form,Chord789((a+b)*.5f),index);
                foreach(int face in new[]{-1,1})
                    Grid(paint,23,14,(u,v)=>{
                        float x=Mathf.Lerp(a,b,u),t=Mathf.Lerp(from,to,v);
                        return top?Foil789(side,x,t,1)-V(0,.023f*(1-face),0):SmoothFoil789(side,x,t,face);
                    },side!=face);
                if(!top){
                    Grid(0x78868e,19,4,(u,v)=>Vector3.Lerp(Foil789(side,Mathf.Lerp(a,b,u),from,-1),Foil789(side,Mathf.Lerp(a,b,u),from,1),v),
                        side<0);
                    Grid(0x77828a,19,4,(u,v)=>Vector3.Lerp(Foil789(side,Mathf.Lerp(a,b,u),to,-1),Foil789(side,Mathf.Lerp(a,b,u),to,1),v),
                        side>0);
                }
                return leaf;
            }
            void PlainWrap(float a,float b,float from,float to,int paint)
            {
                foreach(int f in new[]{-1,1})
                    Grid(paint,24,13,(u,v)=>SmoothFoil789(side,Mathf.Lerp(a,b,u),Mathf.Lerp(from,to,v),f),side!=f);
            }
            if(i==0){
                PlainWrap(low,3.13f,0,nose,Al);
                Device("slat",Surface789.Slat,3.13f,8.18f,0,nose,Al,1);
                Device("Krueger seal",Surface789.Krueger,8.226f,11.57f,0,nose,Al);
            }else{
                for(int s=0;s<5;s++){
                    float a=slatBreaks789[s],b=slatBreaks789[s+1];
                    if(a>=low&&b<=high)Device("slat",Surface789.Slat,a+.011f,b-.012f,0,nose,Al,s+2);
                }
                if(i==2){
                    PlainWrap(28.32f,high,0,nose,Tip);
                    PlainWrap(28.26f,high,trail,1,Tip);
                    var cap=Foil789(side,29.923f,.274f,0);
                    Ball(side<0?RedLens:GreenLens,cap,V(.097f,.045f,.129f),20);
                    Ball(WingStrobe,Foil789(side,29.938f,.601f,0),V(.072f,.034f,.086f),19);
                }
            }

            if(i<2){
                int count=i==0?3:4;
                for(int j=0;j<count;j++){
                    float a=X(j/(float)count)+.012f,b=X((j+1)/(float)count)-.013f;
                    Device("spoiler",Surface789.Spoiler,a,b,spoiler,trail,0xc9cfd4,i==0?j+1:j+4);
                }
                float from=i==0?3.20f:11.62f,to=i==0?9.69f:23.04f;
                var flap=Device("flap",Surface789.Flap,from,to,trail,1,0xc3cbd1,i+1);
                var hinge=offset;
                for(int j=0;j<2;j++){
                    float x=Mathf.Lerp(from,to,(j+.6f)*.44f);
                    var attach=Foil789(side,x,.827f,-1);
                    Begin("787 flap track "+side+" "+i+" "+j,flap,attach,hinge);
                    Grid(0x9ca9b1,27,13,(u,v)=>{
                        float a=Tau*u,r=Mathf.Sin(Mathf.PI*v);
                        return attach+V(.167f*r*Mathf.Cos(a),-.158f+.128f*r*Mathf.Sin(a),.80f-2.32f*v);
                    });
                }
                if(i==0)Device("flaperon",Surface789.Flaperon,9.75f,11.56f,trail,1,0xcbd1d6);
            }else Device("aileron",Surface789.Aileron,23.14f,28.23f,trail,1,0xc9cfd4);

            if(i==0){
                Vector3 lamp=Foil789(side,4.59f,.040f,-1);
                Begin("787 wing-root landing lamp "+side,spar,lamp,pivot);
                Rod(Al,lamp-Vector3.forward*.053f,lamp,.104f,21);
                Ball(LandingLens,lamp+Vector3.forward*.019f,V(.090f,.084f,.032f),20);
                Beam(hand,spar,lamp-pivot,.76f,side*1.2f,124,27);
                GEnx789(side,spar,pivot);
            }
        }
        Flush();
    }

    void PoseWing789(float roll,float pitch,float yaw,float flap,float spoiler,JetModel.WingResponse flex,float dt)
    {
        float angle=Boeing789.Trailing(flap),slat=Boeing789.Leading(flap),ratio=angle/30;
        float demand=CruiseCamber789&&AirMach789>=.54f&&AirMach789<=.87f&&flap<.001f?.88f:0;
        camber789=JetModel.Approach(camber789,demand,dt,11);
        for(int side=-1;side<=1;side+=2){
            float previous=0,load=side<0?flex.left:flex.right;
            for(int i=0;i<3;i++){
                float start=sparBreaks789[i],end=sparBreaks789[i+1];
                float U(float x)=>Mathf.InverseLerp(2.885f,30.06f,x);
                float dy=load*(Mathf.Pow(U(end),2.12f)-Mathf.Pow(U(start),2.12f));
                float slope=Mathf.Atan2(dy,end-start)*Mathf.Rad2Deg;
                flex789[side<0?0:1,i].localRotation=Quaternion.AngleAxis(side*(slope-previous),Vector3.forward);
                previous=slope;
            }
        }
        foreach(var joint in actuators789){
            var pos=joint.Rest;
            float deflect;
            switch(joint.Type){
                case Surface789.Slat:
                    deflect=20*slat;
                    pos+=V(0,-.056f*joint.Chord*slat,.085f*joint.Chord*slat);
                    break;
                case Surface789.Krueger:
                    deflect=103*slat;pos+=V(0,-.14f*slat,.087f*slat);
                    break;
                case Surface789.Flap:
                    deflect=-angle-camber789*(joint.Index==1?1f:1.5f);
                    pos+=V(0,-.052f*joint.Chord*ratio,-.087f*joint.Chord*ratio);
                    break;
                case Surface789.Flaperon:
                    deflect=roll*joint.Side*22-14*ratio-camber789;
                    break;
                case Surface789.Aileron:
                    deflect=roll*joint.Side*Mathf.Lerp(25,13,Mathf.InverseLerp(200,270,AirKnots789))-9*ratio;
                    break;
                case Surface789.Spoiler:
                    float travel=Boeing789.Spoiler(spoiler,roll,joint.Side,GroundSpoilers789);
                    deflect=(GroundSpoilers789?60:48)*travel-(1-travel)*(7*ratio+camber789);
                    break;
                case Surface789.Elevator:deflect=pitch*24;break;
                default:deflect=-yaw*28;break;
            }
            joint.Leaf.localPosition=pos;
            joint.Leaf.localRotation=Quaternion.AngleAxis(deflect,joint.Axis);
        }
    }
}
