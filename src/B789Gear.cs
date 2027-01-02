using UnityEngine;

internal sealed partial class Jet
{
    const float Fork789=.406f;
    sealed class GearLeg789
    {
        internal Transform Strut,Barrel,Steering,Truck,Upper,Lower;
        internal Transform[] SemiLever;
        internal readonly Transform[] Axle=new Transform[2],Doors=new Transform[2];
        internal readonly float[] Compression=new float[2],Rolling=new float[2],Spin=new float[2];
        internal Vector3 Pivot,Wheel;
        internal int Side;
        internal float Steer;
    }
    readonly GearLeg789[] legs789=new GearLeg789[3];
    internal float SemiLeverTilt78X;

    float MainRadius787=>short787?Boeing788.MainRadius:Boeing789.MainRadius;
    float MainTireWidth787=>short787?Boeing788.MainHalfWidth:.2667f;
    float MainWheels787=>short787?Boeing788.MainHalfWheels:Boeing789.MainHalfWheels;

    internal static float MainBaySkin787(float x,bool stretch=false)
    {
        float span=Mathf.Clamp01((Mathf.Abs(x)-.23f)/3.43f);
        return -2.937f+.62f*Mathf.Pow(span,2.40f)-(stretch?.14f*Mathf.Sin(span*2.54f):0);
    }

    // The -10 stows its truck at a different angle. Move the clevis up
    // the sliding collar so the rear of the beam clears the pin.
    Vector3 SliderLug789(bool nose)=>V(0,stretch787&&!nose?.46f:.394f,-.248f);
    void BuildGear789()
    {
        for(int side=-1;side<=1;side+=2)Bay789(side);
        Bay789(0);
        Flush();
    }

    void Bay789(int side)
    {
        bool nose=side==0;
        float radius=nose?Boeing789.NoseRadius:MainRadius787;
        var wheel=V(side*Boeing789.MainTrack*.5f,DreamlinerGround+radius,nose?Boeing789.NoseZ:JetModel.MainStation(type));
        var pivot=V(nose?0:side*4.0f,nose?-2.413f:stretch787?-1.70f:-1.85f,wheel.z+(nose?.142f:.206f));
        var leg=new GearLeg789{Side=side,Wheel=wheel,Pivot=pivot};
        legs789[side+1]=leg;
        float fore=Boeing789.Z(nose?3.77f:MainWingStation787(29.71f)),aft=Boeing789.Z(nose?7.04f:MainWingStation787(34.01f));
        float x=nose?0:side*1.91f,width=nose?1.62f:3.35f,z=(fore+aft)*.5f;
        float roof=nose?-1.81f:stretch787?-.356f:-.408f;
        float Skin(float xPosition)=>nose?-2.668f+.091f*(xPosition*xPosition):MainBaySkin787(xPosition,stretch787);
        if(!nose){
            Begin("787 main gear trunnion fairing "+side,root,Vector3.zero);
            Grid(Belly,25,33,(u,v)=>{
                float w=Mathf.Lerp(3.579f,4.79f,u);
                float d=Boeing789.Station(Mathf.Lerp(fore+.44f,aft-.37f,v));
                float chord=Mathf.InverseLerp(MainWingStation787(Plan789(w,1)),
                    MainWingStation787(Plan789(w,2)),d);
                float wing=Foil789(side,w,chord,-1).y;
                float rootBlend=Mathf.SmoothStep(0,1,u);
                float edgeBlend=Mathf.SmoothStep(0,1,Mathf.Min(v,1-v)*9.7f);
                float depth=Mathf.Lerp(Skin(w)-.011f,wing,rootBlend)-.196f*Mathf.Sin(Mathf.PI*u);
                return V(side*w,Mathf.Lerp(wing,depth,edgeBlend),Boeing789.Z(d));
            },side>0);
            Grid(Belly,17,27,(u,v)=>{
                float w=side*Mathf.Lerp(0,.245f,u);
                float d=Mathf.Lerp(fore+.315f,aft-.315f,v);
                float lip=Mathf.SmoothStep(0,1,Mathf.Min(v,1-v)*14);
                return V(w,Mathf.Lerp(-2.665f,Skin(w),lip),d);
            },side>0);
        }
        Begin("787 wheel well "+side,root,Vector3.zero);
        Box(0x788072,V(x,roof,z),V(width,.071f,fore-aft));
        for(int i=0;i<2;i++){
            float edge=x+(i-.5f)*width;
            float lip=Skin(edge)+.068f;
            Box(0x798377,V(edge,(roof+lip)*.5f,z),V(.034f,roof-lip,fore-aft));
            Grid(0x768074,19,2,(u,v)=>{
                float w=x+width*(u-.5f);
                return V(w,Mathf.Lerp(Skin(w)+.068f,roof,v),i==0?fore:aft);
            },i==0);
        }
        for(int i=0;i<8;i++)
            Box(0x949d94,V(x,roof-.046f,Mathf.Lerp(aft+.055f,fore-.057f,i/7f)),V(width,.062f,.044f));
        for(int j=0;j<2;j++){
            float edge=x+(j-.5f)*width,center=(edge+x)*.5f;
            leg.Doors[j]=Begin("787 wheel bay leaf "+side+" "+j,root,V(edge,Skin(edge),z));
            for(int face=0;face<2;face++){
                int layer=face;
                Grid(face==0?Belly:0x8b968b,22,7,(u,v)=>{
                    float w=Mathf.Lerp(edge,x,.007f+.986f*u);
                    return V(w,Skin(w)+.052f*layer,Mathf.Lerp(aft+.021f,fore-.021f,v));
                },(j==1)==(face==0));
            }
            for(int k=0;k<6;k++){
                float rail=Mathf.Lerp(aft+.13f,fore-.13f,k/5f);
                float a=Mathf.Lerp(edge,x,.09f),b=Mathf.Lerp(edge,x,.91f);
                Rod(0x707b73,V(a,Skin(a)+.081f,rail),V(center,Skin(center)+.081f,rail),.029f,11);
                Rod(0x707b73,V(center,Skin(center)+.081f,rail),V(b,Skin(b)+.081f,rail),.029f,11);
            }
            Rod(0x717f83,V(edge,Skin(edge)+.038f,aft+.09f),V(edge,Skin(edge)+.038f,fore-.09f),.032f,12);
        }

        leg.Strut=Begin("787 trunnion "+side,root,pivot);
        Rod(Al,pivot-V(.287f,0,0),pivot+V(.287f,0,0),nose?.134f:.253f,26);
        Rod(0x848e94,pivot,wheel+Vector3.up*.726f,nose?.127f:.242f,32);
        var clamp=wheel+V(0,.79f,.009f);
        float sleeve=nose?.138f:.251f;
        Rod(Steel,clamp-Vector3.up*.069f,clamp+Vector3.up*.085f,sleeve,32);
        Rod(Al,clamp-Vector3.up*.074f,clamp-Vector3.up*.036f,sleeve+.016f,32);
        Rod(Al,clamp+Vector3.up*.043f,clamp+Vector3.up*.078f,sleeve+.013f,32);
        Rod(0x313435,clamp-Vector3.up*.083f,clamp-Vector3.up*.073f,sleeve-.014f,30);
        for(int s=-1;s<=1;s+=2){
            var upper=pivot+V(s*(nose?.187f:.229f),-.09f,.052f);
            var lug=clamp+V(s*(sleeve-.016f),.011f,.061f);
            Rod(Al,upper,lug,nose?.027f:.041f,16);
            Rod(Steel,lug-Vector3.right*.047f,lug+Vector3.right*.047f,.044f,16);
            Rod(Al,lug,lug+Vector3.right*(.056f*s),.023f,6);
            // Clipped hydraulic pipes and harness on the non-sliding barrel.
            var feed=pivot+V(s*(sleeve+.024f),-.091f,.122f);
            var socket=clamp+V(s*(sleeve+.026f),.118f,.072f);
            for(int j=0;j<2;j++){
                var d=V(s*j*.018f,0,-j*.033f);
                var a=feed+d;var b=socket+d;
                Rod(j==0?0x2d3233:0x657074,a,b,.0095f,10);
                Rod(Al,b,b+Vector3.down*.061f,.016f,12);
                Rod(Steel,b+Vector3.down*.061f,lug+V(0,.016f,0),.012f,10);
                for(int k=0;k<3;k++){
                    var c=Vector3.Lerp(a,b,.26f+.315f*k);
                    Rod(j==0&&k==1?0xb87534:Al,c,c+Vector3.up*.026f,.013f,12);
                }
            }
        }
        if(!nose){
            var door=pivot+V(side*.294f,-.502f,-.132f);
            CastPanel(Belly,door,V(.071f,1.018f,1.032f),Quaternion.Euler(4,0,-side*5),.034f);
            CastPanel(0x79857d,door-V(side*.041f,0,0),V(.032f,.883f,.921f),Quaternion.Euler(4,0,-side*5),.016f);
            for(int k=0;k<3;k++){
                var a=pivot+V(side*.115f,-.093f-k*.038f,-.149f-k*.058f);
                var b=wheel+V(side*.187f,.691f+k*.044f,-.145f-k*.033f);
                Rod(k==1?0x77888f:0x33383c,a,b,.0127f,12);
                Rod(Al,b,b-V(0,.072f,0),.019f,12);
            }
        }
        ForkMount(wheel,V(0,.929f,-.297f),nose?.035f:.056f,false);
        leg.Barrel=Begin("787 chrome shock strut "+side,leg.Strut,wheel,pivot);
        Rod(Steel,wheel+Vector3.up*.840f,wheel+Vector3.up*.098f,nose?.092f:.176f,33);
        Rod(Al,wheel+Vector3.up*.379f,wheel+Vector3.up*.269f,nose?.143f:.223f,25);
        if(nose){
            var mount=wheel+V(0,.698f,.274f);
            // The light carrier moves with the sliding collar. A pair of
            // stays ties the housing into the collar above the two tyres.
            Rod(Al,wheel+Vector3.up*.349f,wheel+Vector3.up*.38f,.158f,34);
            Rod(0x363f42,wheel+Vector3.up*.31f,wheel+Vector3.up*.33f,.148f,34);
            for(int s=-1;s<=1;s+=2){
                var basePin=wheel+V(s*.088f,.338f,.113f);
                var ear=mount+V(s*.105f,-.022f,-.048f);
                Rod(Al,basePin,ear,.023f,14);
                Rod(Steel,basePin-Vector3.right*.044f,basePin+Vector3.right*.044f,.029f,14);
                Rod(0x353a3d,basePin+V(0,0,.025f),ear+V(0,0,.017f),.008f,10);
            }
            CastPanel(0x58646c,mount,V(.303f,.144f,.102f),Quaternion.identity,.019f);
            Rod(Steel,mount+V(0,0,.039f),mount+V(0,0,.086f),.094f,32);
            Rod(0x25292d,mount+V(0,0,.086f),mount+V(0,0,.091f),.082f,32);
            Ball(TaxiLens,mount+V(0,0,.093f),V(.072f,.072f,.023f),24);
            for(int k=0;k<8;k++){
                var ring=mount+V(.087f*Mathf.Cos(Tau*k/8),.087f*Mathf.Sin(Tau*k/8),.086f);
                Rod(Al,ring,ring+Vector3.forward*.006f,.004f,6);
            }
            Beam(2,leg.Barrel,mount-wheel+V(0,0,.123f),1.55f,0,91,36);
            GearTurnoffs(leg.Barrel,wheel,mount);
        }

        ForkMount(wheel,SliderLug789(nose),nose?.035f:.056f,true);
        leg.Steering=Begin("787 steer axis "+side,leg.Barrel,wheel,wheel);
        leg.Truck=Begin("787 truck beam "+side,leg.Steering,wheel,wheel);
        if(!nose){
            CastPanel(0x627078,wheel+V(0,.118f,0),V(.426f,.367f,1.909f),Quaternion.identity,.075f);
            for(int j=-2;j<=2;j++)
                Rod(0x424d54,wheel+V(-.199f,.219f,j*.279f),wheel+V(.201f,.236f,j*.279f),.025f,11);
        }else Rod(0x808991,wheel,wheel+V(0,.292f,.052f),.150f,25);
        for(int i=0;i<(nose?1:2);i++){
            var axle=wheel+Vector3.forward*(nose?0:i==0?MainAxle787:-MainAxle787);
            leg.Axle[i]=Begin("787 axle "+side+" "+i,leg.Truck,axle,wheel);
            BuildWheelPair(axle,radius,nose,nose?Boeing789.NoseHalfWheels:MainWheels787,nose?.2032f:MainTireWidth787);
        }
        leg.Upper=Begin("787 upper torque link "+side,leg.Strut,pivot,pivot);
        TorqueFork(pivot,Fork789,nose?.035f:.056f,false);
        leg.Lower=Begin("787 lower torque link "+side,leg.Strut,pivot,pivot);
        TorqueFork(pivot,Fork789,nose?.035f:.056f,true);
        if(stretch787&&!nose){
            leg.SemiLever=new Transform[2];
            leg.SemiLever[0]=Begin("787-10 SLG hydraulic barrel "+side,leg.Strut,pivot,pivot);
            Rod(0x67757a,pivot,pivot+Vector3.forward,.100f,24);
            Rod(0x3f535b,pivot+V(.092f*side,.031f,.102f),
                pivot+V(.092f*side,.031f,.362f),.036f,15);
            Rod(Al,pivot+Vector3.forward*.804f,pivot+Vector3.forward,.106f,24);
            leg.SemiLever[1]=Begin("787-10 SLG telescopic piston "+side,leg.Strut,pivot,pivot);
            Rod(Al,pivot,pivot+Vector3.forward,.065f,24);
            Rod(0x7b8589,pivot-Vector3.right*.085f,pivot+Vector3.right*.085f,.095f,23);
        }
    }

    void BuildWheelPair(Vector3 axle,float radius,bool nose,float half,float width)
    {
        Rod(Steel,axle-Vector3.right*(half+.142f),axle+Vector3.right*(half+.142f),nose?.098f:.139f,22);
        for(int side=-1;side<=1;side+=2){
            var w=axle+V(side*half,0,0);
            Vector3 Ring(float u,float x,float r)=>w+V(x,r*Mathf.Cos(Tau*u),r*Mathf.Sin(Tau*u));
            GroovedTire(w,radius,width,.828f,nose);
            foreach(int face in new[]{-1,1}){
                Grid(0x1b1d22,52,7,(u,v)=>Ring(u,face*(width+.026f*Mathf.Sin(Mathf.PI*v)),
                    radius*Mathf.Lerp(.552f,.828f,v)),face>0);
                var cap=w+Vector3.right*face*(width+.001f);
                var axis=Vector3.right*face;
                bool outside=face==side;
                Rod(Steel,w,cap,radius*.554f,44);
                // A turned rim, recessed web and hub cap with a keeper ring.
                Grid(Al,56,7,(u,v)=>Ring(u,face*(width+.001f+.023f*Mathf.Sin(Mathf.PI*v*.92f)),
                    radius*Mathf.Lerp(.477f,.556f,v)),face>0);
                Rod(0x96a0a4,cap,cap+axis*.008f,radius*.478f,44);
                Rod(0x464e57,cap+axis*.008f,cap+axis*.015f,radius*.211f,30);
                Rod(Al,cap+axis*.015f,cap+axis*.056f,radius*.185f,30);
                Rod(0x526170,cap+axis*.056f,cap+axis*.063f,radius*.137f,26);
                Rod(Al,cap+axis*.063f,cap+axis*.074f,radius*.097f,20);
                int bolts=nose?10:14;
                for(int j=0;j<bolts;j++){
                    float a=Tau*j/bolts,r=.401f*radius;
                    var stud=cap+axis*.008f+V(0,r*Mathf.Cos(a),r*Mathf.Sin(a));
                    Rod(0x424d54,stud,stud+axis*.009f,.018f,12);
                    Rod(Steel,stud+axis*.009f,stud+axis*.021f,.012f,6);
                    if(!outside)continue;
                    float t=a+Mathf.PI/bolts;
                    var well=cap+axis*.008f+V(0,.304f*radius*Mathf.Cos(t),.304f*radius*Mathf.Sin(t));
                    Rod(0x667178,well,well+axis*.004f,.057f*radius,16);
                    Rod(0x2b3237,well+axis*.004f,well+axis*.006f,.044f*radius,14);
                }
                if(outside){
                    var valve=cap+axis*.009f+V(0,radius*.304f,0);
                    Rod(0x313434,valve,valve+axis*.027f,.009f,10);
                    Rod(0xb7974c,valve+axis*.027f,valve+axis*.041f,.006f,10);
                }else if(!nose){
                    for(int j=0;j<6;j++){
                        var p=cap+axis*(.011f+j*.016f);
                        Rod(j%2==0?0x34363b:0x646970,p,p+axis*.014f,radius*.434f,32);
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
                gear.Doors[j].localRotation=Quaternion.Euler(0,0,(j==0?-1:1)*94*door);
            float down=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.19f,.814f,travel));
            gear.Strut.localRotation=Quaternion.AngleAxis((1-down)*(nose?-87:-gear.Side*(stretch787?112f:117.6f)),nose?Vector3.right:Vector3.forward);
            float compression=nose?gear.Compression[0]:Mathf.Max(gear.Compression[0],gear.Compression[1]);
            gear.Barrel.localPosition=gear.Wheel-gear.Pivot+V(0,down*compression,0);
            gear.Steering.localRotation=Quaternion.Euler(0,nose?gear.Steer*down:0,0);
            if(!nose){
                float pitch=Mathf.Atan2(gear.Compression[1]-gear.Compression[0],2*MainAxle787)*Mathf.Rad2Deg;
                float stow=stretch787?-Boeing78X.StowTilt:0;
                float tilt=stretch787?-SemiLeverTilt78X:Mathf.Clamp(-pitch,-10,8);
                gear.Truck.localRotation=Quaternion.Euler(Mathf.Lerp(stow,tilt,down),0,0);
                if(gear.SemiLever!=null){
                    var head=gear.Wheel-gear.Pivot+V(gear.Side*.066f,1.074f,.088f);
                    var clevis=gear.Barrel.localPosition+gear.Truck.localRotation*V(gear.Side*.061f,.145f,.574f);
                    JumboRamPose(gear.SemiLever,head,clevis,.588f);
                }
            }
            float radius=nose?Boeing789.NoseRadius:MainRadius787;
            for(int i=0;i<(nose?1:2);i++){
                gear.Spin[i]=Mathf.Repeat(gear.Spin[i]+gear.Rolling[i]*dt*Mathf.Rad2Deg/radius,360);
                gear.Axle[i].localRotation=Quaternion.Euler(gear.Spin[i],0,0);
                gear.Rolling[i]=Mathf.MoveTowards(gear.Rolling[i],0,dt*(travel<.84f?62:2.4f));
            }
            var fixedPin=gear.Wheel-gear.Pivot+V(0,.929f,-.297f);
            var slider=gear.Barrel.localPosition+SliderLug789(nose);
            PoseTorqueFork(gear.Upper,gear.Lower,fixedPin,slider,Fork789);
        }
    }
}
