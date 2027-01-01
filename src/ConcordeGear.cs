using UnityEngine;

internal sealed partial class Jet
{
    sealed class ConcordeGear
    {
        internal Transform Strut,Oleo,Truck;
        internal readonly Transform[] Axles=new Transform[2],Doors=new Transform[2];
        internal readonly float[] Travel=new float[2],Speed=new float[2],Spin=new float[2];
        internal Vector3 Pivot,Hub;
        internal float Steer,Shorten;
        internal int Side;
    }
    internal const float AxleC=.88f,NoseRadiusC=.3937f,MainRadiusC=.5969f;
    internal const float TailStationC=55.84f,TailBottomC=-1.294f;
    readonly ConcordeGear[] legsC=new ConcordeGear[3];
    Transform bumperC,bumperWheelC;
    float bumperStrokeC,bumperTurnC,bumperSpeedC;

    void BuildGearC()
    {
        for(int side=-1;side<=1;side++){
            const float half=ConcordeSystems.Track*.5f;
            bool nose=side==0;
            float track=side*half,station=nose?ConcordeSystems.Nose:ConcordeSystems.Main;
            float radius=nose?NoseRadiusC:MainRadiusC;
            var pivot=C(track,nose?-1.158f:-1.081f,station-.073f);
            var hub=C(track,ConcordeSystems.Ground+radius,station);
            var leg=legsC[side+1]=new ConcordeGear{Side=side,Pivot=pivot,Hub=hub,Shorten=nose?.096f:.670f};
            if(nose)NoseBayC(leg);
            else{
                float center=side*(half-1.665f),width=3.98f,roof=-1.075f;
                float front=station-1.38f,rear=station+1.43f;
                float lower=-1.615f;
                Begin("Concorde lined wheel bay "+side,root,Vector3.zero);
                Box(0x6e7770,C(center,roof,(front+rear)*.5f),V(width,.059f,rear-front));
                for(int j=0;j<8;j++)Rod(0x89938c,C(center-width*.48f,roof-.04f,Mathf.Lerp(front,rear,(j+.5f)/8)),
                    C(center+width*.48f,roof-.04f,Mathf.Lerp(front,rear,(j+.5f)/8)),.025f,10);
                for(int j=0;j<2;j++){
                    float x=center+(j-.5f)*width;
                    var hinge=C(x,lower,(front+rear)*.5f);
                    leg.Doors[j]=Begin("Concorde gear door "+side+" "+j,root,hinge);
                    CastPanel(SkinPaint,C((x+center)*.5f,lower,(front+rear)*.5f),
                        V(width*.493f,.070f,rear-front-.031f),Quaternion.identity,.033f);
                    for(int k=0;k<5;k++){
                        float d=Mathf.Lerp(front+.11f,rear-.11f,k/4f);
                        Rod(0x858d84,C(Mathf.Lerp(x,center,.065f),lower+.047f,d),
                            C(Mathf.Lerp(x,center,.95f),lower+.047f,d),.020f,11);
                    }
                }
            }
            leg.Strut=Begin("Concorde trunnion "+side,root,pivot);
            Rod(Al,pivot-V(.34f,0,0),pivot+V(.34f,0,0),.152f,26);
            if(nose)NoseLegC(hub,pivot);
            else{
                Rod(0x818b8b,pivot,hub+V(0,1.305f,.017f),.166f,32);
                Rod(0xb6b9b1,pivot+V(.03f,-.18f,-.15f),hub+V(.15f,.915f,-.18f),.056f,25);
                Rod(0x454e51,pivot+V(-.098f,-.133f,.101f),hub+V(-.134f,.907f,.089f),.016f,12);
                Rod(0x89978e,pivot+V(.23f,-.133f,-.176f),hub+V(.183f,.997f,-.146f),.018f,12);
                Rod(0x83908b,pivot-V(.79f*side,.090f,-1.087f),hub+V(.18f*side,1.904f,.35f),.077f,20);
            }
            leg.Oleo=Begin("Concorde sliding oleo "+side,leg.Strut,hub,pivot);
            Rod(Steel,hub+Vector3.up*1.474f,hub+Vector3.up*.142f,nose?.076f:.124f,32);
            if(!nose){
                Rod(Al,hub+V(.12f,.52f,-.107f),hub+V(0,.102f,-.279f),.045f,18);
                Rod(Al,hub+V(-.12f,.53f,-.108f),hub+V(0,.104f,-.279f),.045f,18);
            }else{
                var lamp=hub+V(0,.964f,.182f);
                Ball(TaxiLens,lamp,V(.117f,.067f,.039f),20);
                Beam(2,leg.Oleo,lamp-hub+V(0,0,.052f),1.46f,0,79,29);
                GearTurnoffs(leg.Oleo,hub,lamp);
            }
            leg.Truck=Begin("Concorde bogie and steering "+side,leg.Oleo,hub,hub);
            if(!nose){
                CastPanel(0x606865,hub+V(0,.142f,0),V(.306f,.276f,2.04f),Quaternion.identity,.061f);
                for(int k=0;k<5;k++){
                    float z=hub.z+.31f*(k-2);
                    Rod(0x909991,V(hub.x-.161f,hub.y+.196f,z),V(hub.x+.161f,hub.y+.196f,z),.028f,14);
                }
            }else{
                NoseTruckC(hub);
                SteeringLinksC(leg);
            }
            for(int j=0;j<(nose?1:2);j++){
                var wheel=hub+Vector3.forward*(nose?0:j==0?AxleC:-AxleC);
                leg.Axles[j]=Begin("Concorde wheel pair "+side+" "+j,leg.Truck,wheel,hub);
                if(nose)NoseWheelsC(wheel);
                else BuildWheelPair(wheel,radius,false,.481f,.2f);
            }
        }
        var attach=C(0,-.663f,TailStationC-.46f);
        var core=C(0,TailBottomC+.128f,TailStationC);
        bumperC=Begin("Concorde retractable tail bumper",root,attach);
        Rod(Al,attach,core+V(0,.090f,.066f),.094f,20);
        Rod(0x727e80,attach-V(0,.034f,.402f),core,.046f,17);
        bumperWheelC=Begin("Concorde bumper wheels",bumperC,core,attach);
        BuildWheelPair(core,.128f,true,.124f,.057f);
        Flush();
    }

    internal void ClearContactC(float dt)
    {
        foreach(var leg in legsC){
            leg.Steer=0;
            for(int j=0;j<2;j++)leg.Travel[j]=Mathf.MoveTowards(leg.Travel[j],-ConcordeSystems.Droop,dt*1.9f);
        }
        bumperStrokeC=Mathf.MoveTowards(bumperStrokeC,0,dt*.62f);
        bumperSpeedC=Mathf.MoveTowards(bumperSpeedC,0,dt*5f);
    }
    internal void ContactC(float x,int wheel,float stroke,float steer,float speed)
    {
        if(wheel==2){
            bumperStrokeC=Mathf.Clamp(stroke,0,.13f);
            bumperSpeedC=speed;
            return;
        }
        var leg=legsC[x<0?0:x>0?2:1];
        leg.Travel[wheel]=Mathf.Clamp(stroke,-ConcordeSystems.Droop,ConcordeSystems.Compression);
        leg.Speed[wheel]=speed;
        if(x==0)leg.Steer=steer;
    }
    void GearPoseC(float t,float dt)
    {
        foreach(var leg in legsC){
            bool nose=leg.Side==0;
            float doors=ConcordeSystems.Smooth(Mathf.InverseLerp(.021f,.25f,t))*
                (1-(nose?1:.96f)*ConcordeSystems.Smooth(Mathf.InverseLerp(.805f,.995f,t)));
            float extension=ConcordeSystems.Smooth(Mathf.InverseLerp(.215f,.834f,t));
            for(int j=0;j<2;j++)
                leg.Doors[j].localRotation=Quaternion.Euler(0,0,95*(j==0?-1:1)*doors);
            if(nose){
                float smallDoors=ConcordeSystems.Smooth(Mathf.InverseLerp(.021f,.215f,t));
                for(int j=0;j<2;j++)rearPanelsC[j].localRotation=Quaternion.Euler(0,0,89*(j==0?-1:1)*smallDoors);
            }
            leg.Strut.localRotation=Quaternion.AngleAxis((1-extension)*(nose?-92.34f:-leg.Side*91.5f),
                nose?Vector3.right:Vector3.forward);
            float max=nose?leg.Travel[0]:Mathf.Max(leg.Travel[0],leg.Travel[1]);
            leg.Oleo.localPosition=leg.Hub-leg.Pivot+Vector3.up*(extension*max+(1-extension)*leg.Shorten);
            if(nose)PoseLinksC(extension*max+(1-extension)*leg.Shorten);
            float tilt=nose?0:Mathf.Atan2(leg.Travel[0]-leg.Travel[1],2*AxleC)*Mathf.Rad2Deg;
            leg.Truck.localRotation=Quaternion.Euler(extension*tilt,nose?extension*leg.Steer:0,0);
            for(int j=0;j<(nose?1:2);j++){
                float radius=nose?NoseRadiusC:MainRadiusC;
                leg.Spin[j]=Mathf.Repeat(leg.Spin[j]+leg.Speed[j]*dt*Mathf.Rad2Deg/radius,360);
                leg.Axles[j].localRotation=Quaternion.Euler(leg.Spin[j],0,0);
                leg.Speed[j]=Mathf.MoveTowards(leg.Speed[j],0,dt*(t<.85f?39:1.3f));
            }
            if(leg.Strut.gameObject.activeSelf!=(t>.018f))leg.Strut.gameObject.SetActive(t>.018f);
        }
        bumperC.localRotation=Quaternion.Euler(-79*(1-t)+bumperStrokeC*114,0,0);
        bumperTurnC=Mathf.Repeat(bumperTurnC+bumperSpeedC*dt*Mathf.Rad2Deg/.128f,360);
        bumperWheelC.localRotation=Quaternion.Euler(bumperTurnC,0,0);
    }
}
