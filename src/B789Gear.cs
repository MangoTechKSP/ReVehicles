using UnityEngine;

internal sealed partial class Jet
{
    sealed class GearLeg789
    {
        internal Transform Strut,Barrel,Steering,Truck,Upper,Lower;
        internal readonly Transform[] Axle=new Transform[2],Doors=new Transform[2];
        internal readonly float[] Compression=new float[2],Rolling=new float[2],Spin=new float[2];
        internal Vector3 Pivot,Wheel;
        internal int Side;
        internal float Steer;
    }
    readonly GearLeg789[] legs789=new GearLeg789[3];

    void BuildGear789()
    {
        for(int side=-1;side<=1;side+=2)Bay789(side);
        Bay789(0);
        Flush();
    }

    void Bay789(int side)
    {
        bool nose=side==0;
        float radius=nose?Boeing789.NoseRadius:Boeing789.MainRadius;
        var wheel=V(side*Boeing789.MainTrack*.5f,Boeing789.Ground+radius,nose?Boeing789.NoseZ:Boeing789.MainZ);
        var pivot=V(wheel.x,nose?-2.413f:-1.634f,wheel.z+(nose?.142f:.206f));
        var leg=new GearLeg789{Side=side,Wheel=wheel,Pivot=pivot};
        legs789[side+1]=leg;
        float fore=Boeing789.Z(nose?3.77f:29.71f),aft=Boeing789.Z(nose?7.04f:34.01f);
        float x=nose?0:side*1.89f,width=nose?1.62f:2.95f,z=(fore+aft)*.5f;
        float roof=nose?-1.81f:-1.28f,belly=nose?-2.668f:-2.93f;
        Begin("787 wheel well "+side,root,Vector3.zero);
        Box(0x788072,V(x,roof,z),V(width,.084f,fore-aft));
        for(int i=0;i<2;i++){
            Box(0x7d877b,V(x+(i-.5f)*width,(roof+belly)*.5f,z),V(.037f,roof-belly,fore-aft));
            Box(0x778073,V(x,(roof+belly)*.5f,i==0?fore:aft),V(width,roof-belly,.059f));
        }
        for(int i=0;i<8;i++)
            Box(0x99a092,V(x,roof-.090f,Mathf.Lerp(aft+.055f,fore-.057f,i/7f)),V(width,.112f,.058f));
        for(int j=0;j<2;j++){
            float edge=x+(j-.5f)*width;
            leg.Doors[j]=Begin("787 wheel bay leaf "+side+" "+j,root,V(edge,belly,z));
            CastPanel(Belly,V((edge+x)*.5f,belly,z),V(width*.5f-.026f,.081f,fore-aft-.045f),
                Quaternion.identity,.033f);
            for(int i=0;i<6;i++)
                Box(0x929a91,V((edge+x)*.5f,belly+.048f,Mathf.Lerp(aft+.12f,fore-.11f,i/5f)),V(width*.43f,.067f,.064f));
        }

        leg.Strut=Begin("787 trunnion "+side,root,pivot);
        Rod(Al,pivot-V(.287f,0,0),pivot+V(.287f,0,0),nose?.134f:.253f,26);
        Rod(0x848e94,pivot,wheel+Vector3.up*.726f,nose?.127f:.242f,32);
        Rod(Al,pivot+V(.209f,-.09f,.06f),wheel+V(.106f,.601f,.192f),nose?.032f:.053f,17);
        Rod(0x565e67,pivot+V(-.160f,-.146f,-.077f),wheel+V(-.077f,.709f,-.117f),.028f,18);
        leg.Barrel=Begin("787 chrome shock strut "+side,leg.Strut,wheel,pivot);
        Rod(Steel,wheel+Vector3.up*.840f,wheel+Vector3.up*.098f,nose?.092f:.176f,33);
        Rod(Al,wheel+Vector3.up*.379f,wheel+Vector3.up*.269f,nose?.143f:.223f,25);
        if(nose){
            var mount=wheel+V(0,.818f,.242f);
            CastPanel(0x7c8689,mount,V(.367f,.156f,.117f),Quaternion.identity,.025f);
            Ball(TaxiLens,mount+V(0,0,.064f),V(.143f,.073f,.048f),21);
            Beam(2,leg.Barrel,mount-wheel+V(0,0,.087f),1.55f,0,91,36);
            GearTurnoffs(leg.Barrel,wheel,mount);
        }

        leg.Steering=Begin("787 steer axis "+side,leg.Barrel,wheel,wheel);
        leg.Truck=Begin("787 truck beam "+side,leg.Steering,wheel,wheel);
        if(!nose){
            CastPanel(0x627078,wheel+V(0,.118f,0),V(.426f,.367f,1.909f),Quaternion.identity,.075f);
            for(int j=-2;j<=2;j++)
                Rod(0x424d54,wheel+V(-.199f,.219f,j*.279f),wheel+V(.201f,.236f,j*.279f),.025f,11);
        }else Rod(0x808991,wheel,wheel+V(0,.292f,.052f),.150f,25);
        for(int i=0;i<(nose?1:2);i++){
            var axle=wheel+Vector3.forward*(nose?0:i==0?Boeing789.Axle:-Boeing789.Axle);
            leg.Axle[i]=Begin("787 axle "+side+" "+i,leg.Truck,axle,wheel);
            WheelPair789(axle,radius,nose);
        }
        leg.Upper=Begin("787 upper torque link "+side,leg.Strut,pivot,pivot);
        Rod(Al,pivot,pivot+Vector3.right,.050f,18);
        leg.Lower=Begin("787 lower torque link "+side,leg.Strut,pivot,pivot);
        Rod(Al,pivot,pivot+Vector3.right,.044f,18);
    }

    void WheelPair789(Vector3 axle,float radius,bool nose)
    {
        float half=nose?Boeing789.NoseHalfWheels:Boeing789.MainHalfWheels,width=nose?.2032f:.2667f;
        Rod(Steel,axle-Vector3.right*(half+.142f),axle+Vector3.right*(half+.142f),nose?.098f:.139f,22);
        for(int side=-1;side<=1;side+=2){
            var w=axle+V(side*half,0,0);
            Vector3 Ring(float u,float x,float r)=>w+V(x,r*Mathf.Cos(Tau*u),r*Mathf.Sin(Tau*u));
            Vector3 Tread(float u,float v)=>Ring(u,Mathf.Lerp(-width,width,v),
                radius*(.828f+.172f*Mathf.Sin(Mathf.PI*v)));
            Grid(Rubber,52,16,Tread);
            for(int k=-2;k<=2;k++)
                Grid(0x252729,52,2,(u,v)=>Tread(u,.5f+k*.091f+.008f*v)+
                    V(0,.0013f*Mathf.Cos(Tau*u),.0013f*Mathf.Sin(Tau*u)));
            foreach(int face in new[]{-1,1}){
                Grid(0x1b1d22,52,7,(u,v)=>Ring(u,face*(width+.026f*Mathf.Sin(Mathf.PI*v)),
                    radius*Mathf.Lerp(.552f,.828f,v)),face>0);
                var cap=w+Vector3.right*face*(width+.001f);
                Rod(0x707a82,w,cap,radius*.554f,40);
                Rod(0x9ca8af,cap,cap+V(face*.038f,0,0),radius*.211f,25);
                if(!nose){
                    for(int j=0;j<9;j++){
                        float a=Tau*j/9,r=.431f*radius;
                        var point=cap+V(face*.016f,r*Mathf.Cos(a),r*Mathf.Sin(a));
                        Rod(face==side?Al:0x4b565c,point,point+V(face*.031f,0,0),face==side?.011f:.023f,10);
                    }
                }
            }
        }
    }

    internal void ClearGear789(float dt)
    {
        foreach(var gear in legs789)if(gear!=null){
            gear.Steer=0;
            for(int i=0;i<2;i++)gear.Compression[i]=Mathf.MoveTowards(gear.Compression[i],-.13f,dt*1.86f);
        }
    }
    internal void Contact789(int leg,int axle,float compression,float steer,float speed)
    {
        var gear=legs789[leg];
        gear.Compression[axle]=Mathf.Clamp(compression,-.13f,.269f);
        gear.Rolling[axle]=speed;
        if(gear.Side==0)gear.Steer=steer;
    }
    void PoseGear789(float travel,float dt)
    {
        foreach(var gear in legs789){
            bool nose=gear.Side==0;
            float door=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.04f,.245f,travel))*
                (1-.91f*Mathf.SmoothStep(0,1,Mathf.InverseLerp(.79f,.997f,travel)));
            for(int j=0;j<2;j++)
                gear.Doors[j].localRotation=Quaternion.Euler(0,0,(j==0?1:-1)*(nose?1:gear.Side)*94*door);
            float down=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.19f,.814f,travel));
            gear.Strut.localRotation=Quaternion.AngleAxis((1-down)*(nose?-87:-gear.Side*99),nose?Vector3.right:Vector3.forward);
            float compression=nose?gear.Compression[0]:Mathf.Max(gear.Compression[0],gear.Compression[1]);
            gear.Barrel.localPosition=gear.Wheel-gear.Pivot+V(0,down*compression,0);
            gear.Steering.localRotation=Quaternion.Euler(0,nose?gear.Steer*down:0,0);
            if(!nose){
                float pitch=Mathf.Atan2(gear.Compression[1]-gear.Compression[0],2*Boeing789.Axle)*Mathf.Rad2Deg;
                gear.Truck.localRotation=Quaternion.Euler(Mathf.Lerp(-22,Mathf.Clamp(-pitch,-10,8),down),0,0);
            }
            float radius=nose?Boeing789.NoseRadius:Boeing789.MainRadius;
            for(int i=0;i<(nose?1:2);i++){
                gear.Spin[i]=Mathf.Repeat(gear.Spin[i]+gear.Rolling[i]*dt*Mathf.Rad2Deg/radius,360);
                gear.Axle[i].localRotation=Quaternion.Euler(gear.Spin[i],0,0);
                gear.Rolling[i]=Mathf.MoveTowards(gear.Rolling[i],0,dt*(travel<.84f?62:2.4f));
            }
            var fixedPin=gear.Wheel-gear.Pivot+V(0,.809f,-.129f);
            var slider=gear.Barrel.localPosition+V(0,.201f,-.144f);
            var mid=(fixedPin+slider)*.5f+V(0,0,-Mathf.Sqrt(Mathf.Max(0,.406f*.406f-.25f*(fixedPin-slider).sqrMagnitude)));
            JumboAim(gear.Upper,fixedPin,mid,true);JumboAim(gear.Lower,mid,slider,true);
        }
    }
}
