using System.Collections.Generic;
using UnityEngine;

internal sealed partial class Jet
{
    enum Surface333 { Slat,Flap,Spoiler,InboardAileron,OutboardAileron,Elevator,Rudder,Stabilizer }
    struct Link333
    {
        internal Transform Node;
        internal Vector3 Origin,Axis;
        internal Surface333 Type;
        internal int Side,Section;
        internal float Chord;
    }
    readonly List<Link333> links333=new List<Link333>();
    readonly Transform[,] spar333=new Transform[2,3];
    internal float Knots333;
    internal bool GroundSpoilers333,Autopilot333;
    internal float Trim333;
    static readonly float[] breaks333={2.82f,11.60f,22.40f,29.01f};
    static readonly float[,] plan333={
        {2.82f,21.36f,35.24f},{6.43f,23.67f,34.17f},{10.56f,26.09f,34.25f},
        {14.21f,27.98f,35.90f},{17.65f,29.95f,37.37f},{22.40f,33.03f,39.29f},
        {26.21f,35.87f,40.48f},{29.01f,39.10f,42.22f}
    };

    static float Plan333(float x,int column)
    {
        int j=1;
        while(j<plan333.GetLength(0)-1&&x>plan333[j,0])j++;
        return Mathf.Lerp(plan333[j-1,column],plan333[j,column],
            Mathf.InverseLerp(plan333[j-1,0],plan333[j,0],x));
    }
    static float Chord333(float x)=>Plan333(x,2)-Plan333(x,1);
    static Vector3 Foil333(int side,float x,float t,int face)
    {
        float u=Mathf.InverseLerp(2.82f,29.01f,x),c=Chord333(x);
        float thickness=Mathf.Lerp(.127f,.078f,u)*c*2.01f*Mathf.Sqrt(t)*(1-t);
        float camber=.142f*Mathf.Sin(t*Mathf.PI)-.27f*(t-.25f)*u*u;
        float y=-1.172f+1.53f*u+.67f*u*u;
        return V(x*side,y+camber+face*thickness,Airbus333.Z(Plan333(x,1)+t*c));
    }
    Vector3 SmoothFoil333(int side,float x,float t,int face)
    {
        var p=Foil333(side,x,t,face);
        var span=Foil333(side,Mathf.Min(29.01f,x+.02f),t,face)-Foil333(side,Mathf.Max(2.82f,x-.02f),t,face);
        var chord=t<.0001f?Foil333(side,x,.004f,face)-Foil333(side,x,.004f,-face):
            Foil333(side,x,Mathf.Min(1,t+.004f),face)-Foil333(side,x,Mathf.Max(0,t-.004f),face);
        flatNormals[vertices.Count]=(side*face*Vector3.Cross(span,chord)).normalized;
        return p;
    }
    Transform SurfaceLeaf333(string label,Transform parent,Vector3 parentOrigin,Vector3 hinge,Vector3 end,
        int side,Surface333 type,int section=0,float chord=0)
    {
        var t=Begin(label,parent,hinge,parentOrigin);
        links333.Add(new Link333{Node=t,Origin=t.localPosition,Axis=(end-hinge).normalized*side,
            Type=type,Side=side,Section=section,Chord=chord});
        return t;
    }
    void BuildWing333(int side)
    {
        var carrier=root;
        Vector3 origin=Vector3.zero;
        const float slat=.133f,flap=.726f,spoiler=.554f;
        for(int i=0;i<3;i++){
            float low=breaks333[i],high=breaks333[i+1];
            var pivot=Foil333(side,low,.29f,0);
            var spar=Begin("A330 flex spar "+side+" "+i,carrier,pivot,origin);
            carrier=spar;origin=pivot;spar333[side<0?0:1,i]=spar;
            float X(float u)=>Mathf.Lerp(low,high,u);
            for(int face=-1;face<=1;face+=2){
                int f=face;
                float back=i==2||f<0?flap:spoiler;
                if(i==0&&f<0)OpenLowerWingBay(side,0xb3bfc8,low,high,GearMainOuter333,
                    Airbus333.Z(GearMainFore333),Airbus333.Z(GearMainAft333),slat,back,(x,chord)=>SmoothFoil333(side,x,chord,-1));
                else Grid(f>0?0xbec6d0:0xb3bfc8,45,23,(u,v)=>SmoothFoil333(side,X(u),Mathf.Lerp(slat,back,v),f),side!=f);
                if(i<2&&f>0)
                    Grid(0x687581,42,10,(u,v)=>Foil333(side,X(u),Mathf.Lerp(spoiler,flap,v),0),side<0);
            }
            void Device(string name,Surface333 type,float from,float to,float a,float b,int color,int index=0)
            {
                var p=Foil333(side,from,a,0);
                SurfaceLeaf333(name+" "+side+" "+index,spar,pivot,p,Foil333(side,to,a,0),side,type,index,Chord333((from+to)*.5f));
                bool upper=type==Surface333.Spoiler;
                for(int face=upper?1:-1;face<=1;face+=2){
                    int f=face;
                    Grid(color,24,9,(u,v)=>SmoothFoil333(side,Mathf.Lerp(from,to,u),Mathf.Lerp(a,b,v),f),side!=f);
                }
                foreach(float edge in new[]{from,to})
                    Grid(0x7b858c,3,9,(u,v)=>Vector3.Lerp(Foil333(side,edge,Mathf.Lerp(a,b,v),-1),
                        Foil333(side,edge,Mathf.Lerp(a,b,v),1),u),side>0);
            }
            int slatCount=i==0?2:i==1?3:2;
            for(int j=0;j<slatCount;j++){
                float a=Mathf.Lerp(low,high,(float)j/slatCount)+.014f;
                float b=Mathf.Lerp(low,high,(float)(j+1)/slatCount)-.014f;
                Device("A330 slat",Surface333.Slat,a,b,0,slat-.004f,Al,2*i+j);
            }
            if(i<2){
                Device("A330 Fowler flap",Surface333.Flap,low+.035f,high-.055f,flap+.003f,1,0xbfc6cb,i);
                for(int j=0;j<3;j++){
                    float a=Mathf.Lerp(low,high,j/3f)+.038f,b=Mathf.Lerp(low,high,(j+1)/3f)-.046f;
                    Device("A330 spoiler",Surface333.Spoiler,a,b,spoiler+.003f,flap-.006f,0xbec7ce,3*i+j);
                }
                Begin("A330 flap track canoes "+side+" "+i,spar,pivot,pivot);
                for(int j=0;j<2;j++){
                    float x=Mathf.Lerp(low,high,.29f+.46f*j),c=Chord333(x);
                    var p=Foil333(side,x,.715f,-1);
                    Grid(0xb0b9c1,23,19,(u,v)=>{
                        float r=SectionRise(v,.72f);
                        return p+V(.208f*r*Mathf.Cos(Tau*u),-.191f+.292f*r*Mathf.Sin(Tau*u),c*(.129f-.663f*v));
                    },side<0);
                }
            }else{
                Device("A330 inboard aileron",Surface333.InboardAileron,low+.050f,25.92f,flap+.006f,1,0xbfc7cc);
                Device("A330 outboard aileron",Surface333.OutboardAileron,25.96f,28.822f,flap+.007f,1,0xbfc7cc);
                Begin("A330 wing fence "+side,spar,pivot,pivot);
                var front=Foil333(side,29.01f,0,0);
                var back=Foil333(side,29.01f,1,0);
                Vector3 Fence(float u,float v,int f)
                {
                    var a=Vector3.Lerp(front,back,u);
                    var tip=front+V(side*1.14f,1.63f,-.82f)+Vector3.back*(.77f*u);
                    return Vector3.Lerp(a,tip,v)+V(side*f*.057f*Mathf.Sin(u*Mathf.PI)*Mathf.Sin(v*Mathf.PI),0,0);
                }
                for(int f=-1;f<=1;f+=2){
                    int face=f;
                    Grid(Tip,21,30,(u,v)=>Fence(u,v,face),side==f);
                    Grid(StripePaint,21,4,(u,v)=>Fence(u,.27f+.049f*v,face)+V(side*face*.002f,0,0),side==f);
                }
                var nav=Foil333(side,28.98f,.23f,0);
                Ball(side<0?RedLens:GreenLens,nav,V(.087f,.052f,.141f),23);
                Ball(WingStrobe,nav+V(side*.060f,-.016f,-.178f),V(.060f,.039f,.087f),19);
            }
            if(i==0){
                Begin("A330 flush wing root lights "+side,spar,pivot,pivot);
                var p=Foil333(side,4.44f,.108f,-1)+V(0,-.017f,.102f);
                CastPanel(0x5b6570,p,V(.297f,.149f,.182f),Quaternion.Euler(7,0,0),.046f);
                Ball(LandingLens,p+V(0,0,.077f),V(.112f,.054f,.046f),22);
                Beam(side<0?0:1,spar,p-pivot+V(0,0,.094f),1.8f,0,91,38);
                Engine333(side,spar,pivot);
            }
        }
    }

    void PoseWing333(float roll,float pitch,float yaw,float flap,float speedBrake,JetModel.WingResponse flex)
    {
        float slat=Airbus333.Leading(flap),flaps=Airbus333.Trailing(flap);
        float droop=flaps<.005f?0:flaps<=8.005f?5f:10f;
        for(int h=0;h<2;h++){
            float bend=h==0?flex.left:flex.right,sign=h==0?-1:1;
            for(int i=0;i<3;i++)
                if(spar333[h,i])spar333[h,i].localRotation=Quaternion.Euler(0,0,sign*bend*(i==0?1.34f:i==1?1.00f:.66f));
        }
        foreach(var part in links333){
            float angle=0;
            Vector3 shift=Vector3.zero;
            switch(part.Type){
                case Surface333.Slat:
                    angle=slat;shift=V(0,-.0056f*slat,.017f*slat);break;
                case Surface333.Flap:
                    angle=flaps;shift=V(0,-.0101f*flaps,-part.Chord*flaps*.00295f);break;
                case Surface333.Spoiler:
                    float demand=part.Section==0&&!GroundSpoilers333?0:
                        Airbus333.Spoiler(speedBrake,roll,part.Side,flap,GroundSpoilers333);
                    if(part.Section==0)demand=GroundSpoilers333?speedBrake:0;
                    angle=-demand*(GroundSpoilers333?50:part.Section<3?39:34);break;
                case Surface333.InboardAileron:
                    angle=droop+(roll*part.Side>0?-26:-19)*roll*part.Side;break;
                case Surface333.OutboardAileron:
                    float power=flap>.01f?1:1-Mathf.InverseLerp(Autopilot333?279:177,Autopilot333?302:196,Knots333);
                    angle=droop+(roll*part.Side>0?-29:-22)*roll*part.Side*power;break;
                case Surface333.Elevator:angle=-24*pitch;break;
                case Surface333.Rudder:angle=29*yaw/(1+.006f*Mathf.Max(0,Knots333-124));break;
                case Surface333.Stabilizer:angle=Trim333;break;
            }
            part.Node.localRotation=Quaternion.AngleAxis(angle,part.Axis);
            part.Node.localPosition=part.Origin+shift;
        }
    }
}
