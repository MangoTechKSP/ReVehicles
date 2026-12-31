using UnityEngine;

internal sealed partial class Jet
{
    sealed class GearUnit757
    {
        internal int Side;
        internal float Radius,Stroke,Spin,Speed,Steer;
        internal Vector3 Trunnion,WheelCenter,RamAnchor,ActuatorLug;
        internal Transform Arm,Slide,Truck,Yoke;
        internal readonly Transform[] Wheels=new Transform[2],Door=new Transform[2],Links=new Transform[2],Actuator=new Transform[2];
    }

    readonly GearUnit757[] legs757=new GearUnit757[3];

    void Undercarriage757()
    {
        string family=b767?"767":"757";
        for(int i=0;i<3;i++){
            int side=i-1;
            bool nose=side==0;
            float radius=b767?(nose?Boeing767.NoseRadius:Boeing767.MainRadius):
                nose?Boeing757.NoseWheelRadius:Boeing757.MainWheelRadius;
            float z=nose?JetModel.NoseStation(type):JetModel.MainStation(type);
            var hub=V(side*(b767?Boeing767.MainTrack:Boeing757.MainTrack)*.5f,
                (b767?Boeing767.Ground:Boeing757.Ground)+radius,z);
            float pivotY=b767?(nose?-2.072f:-1.365f):nose?-1.598f:-.991f;
            var pivot=V(hub.x,pivotY,hub.z+(nose?-.104f:.181f));
            var leg=legs757[i]=new GearUnit757{Side=side,Radius=radius,Trunnion=pivot,WheelCenter=hub};
            if(b767)GearWell763(leg);else BuildWell757(leg);
            leg.Arm=Begin(family+(nose?" nose trunnion":" main trunnion "+side),root,pivot);
            Rod(Steel,pivot-V(.21f,0,0),pivot+V(.21f,0,0),nose?.131f:.202f,24);
            Rod(0x8797a4,pivot,hub+V(0,.608f,0),nose?.116f:.197f,24);
            Rod(0xc3c8cc,pivot-V(0,.093f,0),hub+V(0,.883f,0),nose?.153f:.224f,24);
            for(int k=0;k<3;k++){
                var ring=Vector3.Lerp(pivot,hub+V(0,.87f,0),.36f+.164f*k);
                Rod(0x606d78,ring,ring+V(0,.026f,0),nose?.158f:.231f,22);
                Rod(0x252c32,ring+V(.116f,0,.05f),ring+V(.092f,-.422f,.063f),.009f,9);
            }
            Vector3 collar=hub+V(0,nose?.782f:1.066f,0);
            leg.Slide=Begin(family+(nose?" nose oleo":" main oleo "+side),leg.Arm,hub,pivot);
            Rod(Al,collar,hub+V(0,.13f,0),nose?.088f:.133f,26);
            Rod(Steel,hub+V(0,.175f,0),hub+V(0,.25f,0),nose?.146f:.202f,24);
            Rod(0xa6a9a9,hub+V(0,.075f,0),hub+V(0,.193f,0),nose?.120f:.186f,24);
            if(nose){
                var p=hub+V(0,.358f,.132f);
                Box(0x4d5963,p+V(0,0,-.056f),V(.314f,.117f,.111f));
                for(int q=-1;q<=1;q+=2){
                    var lens=p+Vector3.right*q*.079f;
                    Rod(Guard,lens-Vector3.forward*.059f,lens,.058f,14);
                    Rod(TaxiLens,lens,lens+Vector3.forward*.019f,.052f,16);
                }
                Beam(2,leg.Slide,p-hub+V(0,0,.049f),7,0,71,38);
                GearTurnoffs(leg.Slide,hub,p);
            }
            leg.Yoke=Begin(family+(nose?" steerable collar":" truck yoke "+side),leg.Slide,hub,hub);
            Rod(Al,hub+V(0,-.056f,.016f),hub+V(0,.314f,0),nose?.091f:.146f,16);
            leg.Truck=Begin(family+" bogie "+side,leg.Yoke,hub,hub);
            if(!nose){
                CastPanel(0x7f8a90,hub+V(0,.076f,0),V(.309f,.213f,1.48f),Quaternion.identity,.078f);
                for(int n=-1;n<=1;n+=2){
                    var pin=hub+V(0,.083f,n*.451f);
                    Rod(Steel,pin-V(.119f,0,0),pin+V(.119f,0,0),.089f,16);
                    Rod(0x484e54,hub+V(.133f,.179f,-.562f),hub+V(.130f,.135f,.524f),.018f,8);
                }
            }
            int count=nose?1:2;
            for(int j=0;j<count;j++){
                Vector3 axle=hub+V(0,0,nose?0:(2*j-1)*(b767?Boeing767.MainAxle:Boeing757.MainAxle));
                leg.Wheels[j]=Begin(family+" axle "+side+" "+j,leg.Truck,axle,hub);
                BuildTire757(axle,nose,radius);
            }
            for(int j=0;j<2;j++){
                leg.Links[j]=Begin("757 torque link "+side+" "+j,leg.Arm,Vector3.zero,pivot);
                Rod(Al,Vector3.zero,Vector3.right,.051f,12);
                Rod(Steel,V(0,0,-.061f),V(0,0,.061f),.066f,12);
                Rod(Steel,V(1,0,-.061f),V(1,0,.061f),.066f,12);
                leg.Actuator[j]=Begin("757 retract ram "+side+" "+j,root,Vector3.zero);
                Rod(j==0?0x7b8993:Al,Vector3.zero,Vector3.right,j==0?.081f:.046f,16);
            }
            leg.RamAnchor=pivot+V(nose?-.53f:-side*.61f,.34f,nose?.51f:-.71f);
            leg.ActuatorLug=Vector3.Lerp(pivot,hub,.41f)+V(0,.02f,-.071f);
        }
        Flush();
        PoseGear757(1,0);
    }

    void BuildTire757(Vector3 center,bool nose,float radius)
    {
        float half=b767?(nose?Boeing767.NoseWheelX:Boeing767.MainWheelX):
            nose?Boeing757.NoseWheelHalfTrack:Boeing757.MainWheelHalfTrack;
        float band=b767?(nose?.1778f:.2286f):nose?Boeing757.NoseTyreHalfWidth:Boeing757.MainTyreHalfWidth;
        Rod(Steel,center-V(half+.143f,0,0),center+V(half+.143f,0,0),nose?.088f:.122f,26);
        for(int s=-1;s<=1;s+=2){
            Vector3 p=center+Vector3.right*s*half;
            float[] x={-band,-band*.95f,-band*.76f,-band*.59f,band*.59f,band*.76f,band*.95f,band};
            float[] roll={.66f,.82f,.947f,1,1,.947f,.82f,.66f};
            Vector3 Rim(float xx,float r,float angle)=>p+V(xx,radius*r*Mathf.Cos(angle),radius*r*Mathf.Sin(angle));
            for(int i=0;i<roll.Length-1;i++){
                float a=x[i],b=x[i+1],r0=roll[i],r1=roll[i+1];
                Grid(i==3?0x202125:Rubber,48,2,(u,v)=>Rim(Mathf.Lerp(a,b,v),Mathf.Lerp(r0,r1,v),Tau*u),true);
            }
            for(int i=-2;i<=2;i++)Grid(0x101114,48,1,
                (u,v)=>Rim(band*(i*.237f-.012f+.024f*v),1.0007f,Tau*u),true);
            for(int f=-1;f<=1;f+=2){
                Grid(0x23272a,48,3,(u,v)=>Rim(f*(band+.008f*v),Mathf.Lerp(.66f,.487f,v),Tau*u),f<0);
                Rod(0x34404d,p+V(f*(band-.028f),0,0),p+V(f*(band+.011f),0,0),radius*.586f,32);
                Rod(Al,p+V(s*f*(band+.009f),0,0),p+V(s*f*(band+.018f),0,0),radius*.487f,32);
            }
            for(int i=0;i<16;i++){
                float theta=Tau*(i+.5f)/16;
                Vector3 q=Rim(s*(band+.02f),.403f,theta);
                Rod(0x485564,q,q+Vector3.right*s*.008f,.020f,8);
                Rod(Steel,q+Vector3.right*s*.008f,q+Vector3.right*s*.019f,.011f,6);
            }
            Rod(0xb7c0c6,p+V(s*band,0,0),p+V(s*(band+.076f),0,0),radius*.22f,24);
            if(!nose){
                for(int r=0;r<5;r++)Rod(r%2==0?0x99968e:0x514e47,
                    p-V(s*(band+.024f+r*.031f),0,0),p-V(s*(band+.046f+r*.031f),0,0),radius*.564f,36);
            }
        }
    }

    void BuildWell757(GearUnit757 leg)
    {
        bool nose=leg.Side==0;
        int side=leg.Side;
        float z0=nose?Boeing757.Z(6.72f):Boeing757.Z(25.71f);
        float z1=nose?Boeing757.Z(3.26f):Boeing757.Z(22.23f);
        float x0=nose?-.572f:side*.42f,x1=nose?.572f:side*2.93f;
        float top=nose?-1.142f:-.715f;
        Begin("757 gear well "+side,root,Vector3.zero);
        Box(0x6d7665,V((x0+x1)*.5f,top,(z0+z1)*.5f),V(Mathf.Abs(x1-x0),.049f,z1-z0));
        for(int j=0;j<=1;j++){
            float x=j==0?x0:x1,z=j==0?z0:z1;
            Box(0x656f61,V(x,top-.421f,(z0+z1)*.5f),V(.025f,.841f,z1-z0));
            Box(0x656f61,V((x0+x1)*.5f,top-.421f,z),V(Mathf.Abs(x1-x0),.841f,.026f));
        }
        for(int j=1;j<=5;j++){
            float z=Mathf.Lerp(z0,z1,j/6f);
            Box(0x748272,V((x0+x1)*.5f,top-.074f,z),V(Mathf.Abs(x1-x0),.139f,.041f));
        }
        for(int j=0;j<3;j++)Rod(j==2?0x343942:Al,V(Mathf.Lerp(x0,x1,.12f+.073f*j),top-.312f-j*.091f,z0+.125f),
            V(Mathf.Lerp(x0,x1,.12f+.073f*j),top-.312f-j*.091f,z1-.152f),.014f,8);
        for(int j=0;j<2;j++){
            float hinge=nose?(j==0?x0:x1):j==0?x0:x1;
            float edge=nose?0:Mathf.Lerp(x0,x1,.514f);
            float belly=-1.996f;
            var p=V(hinge,belly,(z0+z1)*.5f);
            leg.Door[j]=Begin("757 wheel door "+side+" "+j,root,p);
            Box(Belly,V((hinge+edge)*.5f,belly,p.z),V(Mathf.Abs(hinge-edge)-.007f,.029f,z1-z0-.017f));
            for(int k=0;k<4;k++){
                var beam=V(Mathf.Lerp(hinge,edge,.55f),belly+.021f,Mathf.Lerp(z0,z1,.15f+.229f*k));
                Box(0x6d776e,beam,V(Mathf.Abs(hinge-edge)*.78f,.054f,.027f));
            }
        }
    }

    void PoseGear757(float travel,float dt)
    {
        for(int i=0;i<legs757.Length;i++){
            var g=legs757[i];
            if(g==null)continue;
            bool nose=g.Side==0;
            float door=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.038f,.27f,travel))
                *(1-.882f*Mathf.SmoothStep(0,1,Mathf.InverseLerp(.78f,.987f,travel)));
            for(int j=0;j<2;j++)
                g.Door[j].localRotation=Quaternion.Euler(0,0,(nose?(j==0?1:-1):g.Side*(j==0?1:-1))*96*door);
            float move=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.22f,.83f,travel));
            Quaternion rotation=Quaternion.AngleAxis((nose?-88:-g.Side*98)*(1-move),nose?Vector3.right:Vector3.forward);
            g.Arm.localRotation=rotation;
            g.Slide.localPosition=g.WheelCenter-g.Trunnion+V(0,g.Stroke*move,0);
            g.Yoke.localRotation=Quaternion.Euler(0,nose?g.Steer*move:0,0);
            g.Truck.localRotation=Quaternion.Euler(nose?0:(1-move)*-31f+move*8f*Mathf.InverseLerp(.001f,-.15f,g.Stroke),0,0);
            g.Spin=Mathf.Repeat(g.Spin+g.Speed*dt,360);
            g.Speed=Mathf.MoveTowards(g.Speed,0,(travel<.82f?4700f:160f)*Mathf.Max(0,dt));
            for(int j=0;j<(nose?1:2);j++)g.Wheels[j].localRotation=Quaternion.Euler(g.Spin,0,0);
            var a=g.WheelCenter+V(0,.674f,-.181f)-g.Trunnion;
            var b=g.Slide.localPosition+V(0,.225f,-.184f);
            var joint=(a+b)*.5f-V(0,0,Mathf.Sqrt(Mathf.Max(0,.31f*.31f-(a-b).sqrMagnitude*.25f)));
            JumboAim(g.Links[0],a,joint,true);
            JumboAim(g.Links[1],joint,b,true);
            JumboRamPose(g.Actuator,g.RamAnchor,g.Trunnion+rotation*(g.ActuatorLug-g.Trunnion),.693f);
        }
    }

    void Reset757Contacts(float dt)
    {
        foreach(var leg in legs757){
            if(leg==null)continue;
            leg.Stroke=Mathf.MoveTowards(leg.Stroke,-.16f,dt*1.85f);
            leg.Steer=Mathf.MoveTowards(leg.Steer,0,dt*104f);
        }
    }

    internal void Wheel757(int contact,float compression,float angle,float speed)
    {
        if((uint)contact>=3||legs757[contact]==null)return;
        var leg=legs757[contact];
        leg.Stroke=Mathf.Clamp(compression,-.16f,.20f);
        leg.Steer=Mathf.Clamp(angle,-67f,67f);
        leg.Speed=speed*Mathf.Rad2Deg/leg.Radius;
    }
}
