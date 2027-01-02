using UnityEngine;

internal sealed partial class Jet
{
    sealed class Leg333
    {
        internal Transform Strut,Barrel,Steering,Bogie,Upper,Lower;
        internal readonly Transform[] Wheels=new Transform[2],Doors=new Transform[4],Ram=new Transform[2];
        internal readonly float[] Compression=new float[2],Spin=new float[2],Speed=new float[2];
        internal Vector3 Hub,Pivot;
        internal int Side;
        internal float Steer;
    }
    readonly Leg333[] gear333=new Leg333[3];
    const float GearNoseFore333=3.82f,GearNoseAft333=8.25f,GearNoseHalf333=.775f;
    const float GearMainFore333=29.91f,GearMainAft333=34.58f,GearMainInner333=.235f,GearMainOuter333=3.905f;
    float BaySkin333(float x,bool nose,float z=0)=>nose?LowerHullAt(Airbus333.Station(z),x):
        -2.894f+.47f*Mathf.Pow(Mathf.Clamp01((Mathf.Abs(x)-.24f)/3.57f),2.61f);

    void Gear333()
    {
        foreach(int side in new[]{-1,0,1})Leg333Build(side);
        Flush();
    }
    void Leg333Build(int side)
    {
        bool nose=side==0;
        float radius=nose?Airbus333.NoseRadius:Airbus333.MainRadius;
        var hub=V(side*Airbus333.Track*.5f,Airbus333.Ground+radius,nose?Airbus333.NoseZ:Airbus333.MainZ);
        var pivot=V(nose?0:side*4.04f,nose?-2.21f:-1.79f,hub.z+(nose?.044f:.260f));
        var leg=new Leg333{Hub=hub,Pivot=pivot,Side=side};
        gear333[side+1]=leg;
        float fore=Airbus333.Z(nose?GearNoseFore333:GearMainFore333),aft=Airbus333.Z(nose?GearNoseAft333:GearMainAft333),center=nose?0:2.07f*side;
        float width=nose?2*GearNoseHalf333:3.67f,roof=nose?-1.48f:-.374f;
        float Ceiling(float x,float z)
        {
            if(nose||Mathf.Abs(x)<2.56f)return roof;
            float span=Mathf.Max(2.82f,Mathf.Abs(x));
            float chord=Mathf.InverseLerp(Foil333(side,span,0,1).z,Foil333(side,span,1,1).z,z);
            float wing=Foil333(side,span,chord,1).y-.108f;
            return Mathf.Lerp(roof,Mathf.Min(roof,wing),JumboEase(2.56f,3.17f,Mathf.Abs(x)));
        }
        if(!nose)MainWellFairing(side,GearMainFore333,GearMainAft333,GearMainInner333,GearMainOuter333,
            (x,d)=>V(side*x,BaySkin333(x,false),Airbus333.Z(d)),_=>-1.615f,(x,d)=>{
                float chord=Mathf.InverseLerp(Plan333(x,1),Plan333(x,2),d);
                return Foil333(side,x,chord,-1);
            });
        Begin("A330 lined gear well "+side,root,Vector3.zero);
        Grid(0x77817e,32,29,(u,v)=>{
            float x=center+width*(u-.5f),z=Mathf.Lerp(aft,fore,v);
            return V(x,Ceiling(x,z),z);
        },true);
        for(int j=0;j<2;j++){
            float rail=center+(j-.5f)*width;
            Grid(0x768278,29,4,(u,v)=>{
                float along=Mathf.Lerp(aft,fore,u);
                return V(rail,Mathf.Lerp(BaySkin333(rail,nose,along),Ceiling(rail,along),v),along);
            },j!=0);
            float z=j==0?fore:aft;
            Grid(0x7b867b,23,5,(u,v)=>{
                float x=center+width*(u-.5f);
                return V(x,Mathf.Lerp(BaySkin333(x,nose,z)+.035f,Ceiling(x,z),v),z);
            },j==0);
        }
        for(int j=0;j<8;j++){
            float along=Mathf.Lerp(aft+.13f,fore-.11f,j/7f);
            for(int k=0;k<8;k++){
                float a=center+width*(k/8f-.5f),b=a+width/8f;
                Rod(0x92998c,V(a,Ceiling(a,along)-.040f,along),V(b,Ceiling(b,along)-.040f,along),.022f,9);
            }
        }
        for(int j=0;j<(nose?4:2);j++){
            int hinge=j%2;
            float edge=center+(hinge-.5f)*width;
            float split=nose?center:center+side*.67f;
            float from=nose&&j<2?Mathf.Lerp(aft,fore,.45f):aft;
            float to=nose&&j>=2?Mathf.Lerp(aft,fore,.45f):fore;
            var p=V(edge,BaySkin333(edge,nose,(from+to)*.5f),(from+to)*.5f);
            leg.Doors[j]=Begin("A330 gear bay leaf "+side+" "+j,root,p);
            for(int i=0;i<2;i++){
                int layer=i;
                Grid(i==0?Belly:0x92978e,24,16,(u,v)=>{
                    float x=Mathf.Lerp(edge,split,.007f+.985f*u);
                    float along=Mathf.Lerp(from+.008f,to-.008f,v);
                    return V(x,BaySkin333(x,nose,along)+layer*.045f,along);
                },(hinge==1)==(i==0));
            }
            for(int rib=0;rib<4;rib++){
                float z=Mathf.Lerp(from+.095f,to-.095f,rib/3f);
                float b=Mathf.Lerp(edge,split,.891f);
                Rod(0x798478,V(edge,BaySkin333(edge,nose,z)+.055f,z),
                    V(b,BaySkin333(b,nose,z)+.055f,z),.027f,13);
            }
        }

        leg.Strut=Begin("A330 gear trunnion "+side,root,pivot);
        Rod(Al,pivot-Vector3.right*.248f,pivot+Vector3.right*.248f,nose?.139f:.238f,28);
        Rod(0x737f89,pivot,hub+Vector3.up*(nose?.621f:.854f),nose?.151f:.232f,31);
        Rod(Al,pivot+V(side*.218f,-.09f,.085f),hub+V(side*.123f,.745f,.148f),.046f,21);
        for(int k=0;k<3;k++){
            var a=pivot+V(side*.14f,-.133f-.036f*k,-.121f-.036f*k);
            var b=hub+V(side*.109f,.794f+.045f*k,-.132f-.042f*k);
            Rod(k==0?0x485059:0x87928e,a,b,.013f,12);
        }
        if(!nose){
            var p=pivot+V(side*.326f,-.537f,.08f);
            CastPanel(Belly,p,V(.079f,1.163f,1.184f),Quaternion.Euler(5,0,side*8),.046f);
            CastPanel(0x818980,p-V(.054f*side,0,0),V(.030f,.992f,.958f),Quaternion.Euler(5,0,side*8),.027f);
        }

        leg.Barrel=Begin("A330 oleo piston "+side,leg.Strut,hub,pivot);
        Rod(Steel,hub+Vector3.up*.986f,hub+Vector3.up*.091f,nose?.096f:.183f,36);
        Rod(0x9fa9ad,hub+Vector3.up*.380f,hub+Vector3.up*.287f,nose?.132f:.254f,28);
        if(nose){
            var lamp=hub+V(0,.883f,.239f);
            CastPanel(Steel,lamp,V(.389f,.163f,.132f),Quaternion.identity,.027f);
            Ball(TaxiLens,lamp+V(0,0,.082f),V(.127f,.073f,.038f),20);
            Beam(2,leg.Barrel,lamp-hub+V(0,0,.108f),1.72f,0,91,33);
            GearTurnoffs(leg.Barrel,hub,lamp);
        }
        leg.Steering=Begin("A330 steer axle "+side,leg.Barrel,hub,hub);
        leg.Bogie=Begin("A330 bogie frame "+side,leg.Steering,hub,hub);
        if(!nose){
            CastPanel(0x697882,hub+V(0,.125f,0),V(.442f,.354f,2.310f),Quaternion.identity,.071f);
            for(int j=-2;j<=2;j++)
                Rod(0x4e5c66,hub+V(-.181f,.198f,j*.303f),hub+V(.181f,.198f,j*.303f),.028f,17);
        }
        for(int i=0;i<(nose?1:2);i++){
            var centerWheel=hub+Vector3.forward*(nose?0:i==0?Airbus333.Axle:-Airbus333.Axle);
            leg.Wheels[i]=Begin("A330 axle "+side+" "+i,leg.Bogie,centerWheel,hub);
            BuildWheelPair(centerWheel,radius,nose,nose?Airbus333.NoseHalfTrack:Airbus333.MainHalfTrack,nose?.1975f:.265f);
        }
        leg.Upper=Begin("A330 upper torque link "+side,leg.Strut,pivot,pivot);
        Rod(Al,pivot,pivot+Vector3.forward,.049f,19);
        leg.Lower=Begin("A330 lower torque link "+side,leg.Strut,pivot,pivot);
        Rod(Al,pivot,pivot+Vector3.forward,.045f,19);
        if(!nose){
            leg.Ram[0]=Begin("A330 bogie pitch trimmer barrel "+side,leg.Strut,pivot,pivot);
            Rod(0x6d7b82,pivot,pivot+Vector3.forward,.080f,20);
            Rod(Al,pivot+Vector3.forward*.830f,pivot+Vector3.forward,.084f,20);
            leg.Ram[1]=Begin("A330 bogie pitch trimmer piston "+side,leg.Strut,pivot,pivot);
            Rod(Al,pivot,pivot+Vector3.forward,.054f,20);
        }
    }
    internal void ClearContacts333(float dt)
    {
        foreach(var leg in gear333)if(leg!=null){
            leg.Steer=0;
            for(int i=0;i<2;i++)leg.Compression[i]=Mathf.MoveTowards(leg.Compression[i],-.128f,dt*1.85f);
        }
    }
    internal void Contact333(int side,int axle,float travel,float angle,float speed)
    {
        var leg=gear333[side+1];
        leg.Compression[axle]=Mathf.Clamp(travel,-.13f,.298f);
        leg.Speed[axle]=speed;
        if(side==0)leg.Steer=angle;
    }
    void PoseGear333(float gear,float dt)
    {
        foreach(var leg in gear333){
            bool nose=leg.Side==0;
            float doors=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.026f,.241f,gear))*
                (1-.951f*Mathf.SmoothStep(0,1,Mathf.InverseLerp(.797f,.985f,gear)));
            for(int j=0;j<(nose?4:2);j++){
                bool linked=nose?j>=2:leg.Side<0?j==0:j==1;
                float angle=linked?JumboEase(.048f,.29f,gear):doors;
                leg.Doors[j].localRotation=Quaternion.Euler(0,0,(j%2==0?-1:1)*(nose?92:linked?76:99)*angle);
            }
            float down=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.241f,.827f,gear));
            leg.Strut.localRotation=Quaternion.AngleAxis((1-down)*(nose?-98f:-leg.Side*122f),nose?Vector3.right:Vector3.forward);
            float compress=nose?leg.Compression[0]:Mathf.Max(leg.Compression[0],leg.Compression[1]);
            leg.Barrel.localPosition=leg.Hub-leg.Pivot+Vector3.up*(down*compress+(nose?.14f:.153f)*(1-down));
            leg.Steering.localRotation=Quaternion.Euler(0,nose?leg.Steer*down:0,0);
            if(!nose){
                float pitch=Mathf.Atan2(leg.Compression[0]-leg.Compression[1],2*Airbus333.Axle)*Mathf.Rad2Deg;
                float unloaded=1-Mathf.InverseLerp(-.111f,-.003f,compress);
                leg.Bogie.localRotation=Quaternion.Euler(down*Mathf.Lerp(-Mathf.Clamp(pitch,-9,9),-12.3f,unloaded),0,0);
                var top=leg.Hub-leg.Pivot+V(.083f*leg.Side,.966f,.082f);
                var pin=leg.Barrel.localPosition+leg.Bogie.localRotation*V(.073f*leg.Side,.154f,.691f);
                JumboRamPose(leg.Ram,top,pin,.578f);
            }
            float radius=nose?Airbus333.NoseRadius:Airbus333.MainRadius;
            for(int i=0;i<(nose?1:2);i++){
                leg.Spin[i]=Mathf.Repeat(leg.Spin[i]+leg.Speed[i]*dt*Mathf.Rad2Deg/radius,360);
                leg.Wheels[i].localRotation=Quaternion.Euler(leg.Spin[i],0,0);
                leg.Speed[i]=Mathf.MoveTowards(leg.Speed[i],0,dt*(gear<.81f?65:2.6f));
            }
            Vector3 a=leg.Hub-leg.Pivot+V(0,.933f,-.150f),b=leg.Barrel.localPosition+V(0,.236f,-.158f);
            Vector3 knee=(a+b)*.5f-Vector3.forward*Mathf.Sqrt(Mathf.Max(0,.423f*.423f-(a-b).sqrMagnitude*.25f));
            JumboAim(leg.Upper,a,knee,true);JumboAim(leg.Lower,knee,b,true);
        }
    }
}
