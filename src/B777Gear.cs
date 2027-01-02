using UnityEngine;

internal sealed partial class Jet
{
    const float Fork777=.396f;
    sealed class Truck77w
    {
        internal Transform Strut,Oleo,Steering,Bogie,RearYoke,Lever,Rod,UpperLink,LowerLink;
        internal readonly Transform[] Doors=new Transform[2],Axles=new Transform[3];
        internal readonly float[] Compression=new float[3],Rolling=new float[3],Spin=new float[3];
        internal Vector3 Pivot,Wheel,LeverLug;
        internal float Steer;
        internal int Side;
    }
    readonly Truck77w[] trucks77w=new Truck77w[3];
    internal float Rotation77w;

    float TireRadius777(bool nose)=>short777?(nose?Boeing772.NoseRadius:Boeing772.MainRadius):
        nose?Boeing777.NoseRadius:Boeing777.MainRadius;

    void Gear77w()
    {
        for(int i=0;i<3;i++){
            int side=i-1;
            bool nose=side==0;
            float radius=TireRadius777(nose);
            var wheel=V(side*Boeing777.MainTrack*.5f,Boeing777.Ground+radius,nose?JetModel.NoseStation(type):Boeing777.MainZ);
            var pivot=V(wheel.x,nose?-2.392f:-1.616f,wheel.z+(nose?-.129f:.254f));
            var gear=trucks77w[i]=new Truck77w{Side=side,Wheel=wheel,Pivot=pivot};
            Well77w(gear);

            gear.Strut=Begin("777 trunnion "+side,root,pivot);
            Rod(Al,pivot-V(.261f,0,0),pivot+V(.261f,0,0),nose?.145f:.271f,28);
            Rod(0x8f989e,pivot,wheel+V(0,.868f,0),nose?.131f:.296f,30);
            Rod(Steel,wheel+V(0,.666f,0),wheel+V(0,.932f,0),nose?.109f:.216f,25);
            for(int brace=-1;brace<=1;brace+=2){
                Rod(Al,pivot+V(brace*.166f,-.185f,.065f),wheel+V(brace*.064f,.724f,.221f),.039f,18);
                Rod(0x616e75,pivot+V(brace*.201f,-.264f,-.063f),wheel+V(brace*.083f,.617f,-.217f),.026f,16);
            }
            StrutPipes(pivot,wheel+V(0,.868f,0),nose?.131f:.296f);
            ForkMount(wheel,V(0,.974f,-.353f),nose?.036f:.069f,false);
            gear.LeverLug=pivot+V(0,-.57f,.56f);
            if(!nose&&!short777){
                for(int k=-1;k<=1;k+=2)
                    Rod(Al,pivot+V(.158f*k,-.419f,.076f),gear.LeverLug+V(.082f*k,0,0),.049f,18);
                Rod(Steel,gear.LeverLug-V(.16f,0,0),gear.LeverLug+V(.16f,0,0),.087f,22);
            }
            gear.Oleo=Begin("777 chrome oleo "+side,gear.Strut,wheel,pivot);
            Rod(Steel,wheel+V(0,.963f,0),wheel+V(0,.097f,0),nose?.093f:.205f,33);
            Rod(Al,wheel+V(0,.219f,0),wheel+V(0,.306f,0),nose?.145f:.241f,25);
            var lug=wheel+V(-side*.291f,.375f,.171f);
            Ball(0x7d8b93,lug,V(.145f,.105f,.167f),17);
            if(nose){
                var lamp=wheel+V(0,.831f,.274f);
                CastPanel(0x74848e,lamp,V(.429f,.176f,.106f),Quaternion.identity,.028f);
                Ball(TaxiLens,lamp+Vector3.forward*.056f,V(.157f,.075f,.051f),22);
                Beam(2,gear.Oleo,lamp-wheel+Vector3.forward*.068f,1.65f,0,91,39);
                GearTurnoffs(gear.Oleo,wheel,lamp);
            }
            ForkMount(wheel,V(0,.427f,-.276f),nose?.036f:.069f,true);
            gear.Steering=Begin("777 steering knuckle "+side,gear.Oleo,wheel,wheel);
            gear.Bogie=Begin("777 truck beam "+side,gear.Steering,wheel,wheel);
            if(!nose){
                CastPanel(0x6b8189,wheel+V(0,.121f,0),V(.386f,.377f,3.271f),Quaternion.identity,.082f);
                if(!short777){
                    var pin=wheel+V(0,.365f,1.06f);
                    CastPanel(Al,pin-V(0,.056f,0),V(.233f,.197f,.226f),Quaternion.identity,.047f);
                    Rod(Steel,pin-V(.164f,0,0),pin+V(.164f,0,0),.061f,20);
                }
                Rod(Steel,wheel-V(.439f,0,0),wheel+V(.439f,0,0),.168f,27);
                for(int j=0;j<7;j++){
                    float z=-1.114f+j*.355f;
                    Rod(0x252d33,wheel+V(-.204f,.256f,z),wheel+V(.204f,.256f,z+.082f),.024f,11);
                }
            }else Rod(0x879298,wheel+V(0,.329f,.012f),wheel,.151f,21);

            for(int j=0;j<(nose?1:3);j++){
                float z=nose?0:j==0?Boeing777.FrontAxle:j==1?0:-Boeing777.AftAxle;
                Vector3 axle=wheel+V(0,0,z);
                Transform parent=gear.Bogie;
                if(j==2){
                    parent=gear.RearYoke=Begin("777 steerable aft axle "+side,gear.Bogie,axle,wheel);
                    Rod(Al,axle+V(0,.216f,-.085f),axle+V(0,-.013f,.049f),.143f,21);
                }
                gear.Axles[j]=Begin("777 wheel pair "+side+" "+j,parent,axle,j==2?axle:wheel);
                Wheels77w(axle,nose,radius);
            }
            if(!nose&&!short777){
                gear.Lever=Begin("777 semi-lever cylinder "+side,gear.Strut,pivot,pivot);
                Rod(Al,pivot,pivot+Vector3.forward,.121f,23);
                gear.Rod=Begin("777 polished semi-lever ram "+side,gear.Strut,pivot,pivot);
                Rod(Steel,pivot,pivot+Vector3.forward,.064f,18);
            }
            gear.UpperLink=Begin("777 upper torque arm "+side,gear.Strut,pivot,pivot);
            TorqueFork(pivot,Fork777,nose?.036f:.069f,false);
            gear.LowerLink=Begin("777 lower torque arm "+side,gear.Strut,pivot,pivot);
            TorqueFork(pivot,Fork777,nose?.036f:.069f,true);
            Flush();
        }
    }

    void Wheels77w(Vector3 axle,bool nose,float radius)
    {
        float center=nose?Boeing777.NoseHalfWheels:Boeing777.MainHalfWheels;
        float width=short777?(nose?.2159f:.254f):nose?.22225f:.2667f;
        Rod(Al,axle-V(center+.14f,0,0),axle+V(center+.14f,0,0),nose?.109f:.164f,24);
        for(int side=-1;side<=1;side+=2){
            var wheel=axle+V(side*center,0,0);
            GroovedTire(wheel,radius,width,.829f,nose);
            for(int wall=-1;wall<=1;wall+=2){
                int face=wall;
                Grid(Rubber,51,8,(u,v)=>{
                    float r=Mathf.Lerp(radius*.576f,radius*.829f,v);
                    float x=face*(width+.028f*Mathf.Sin(Mathf.PI*v));
                    return wheel+V(x,r*Mathf.Cos(Tau*u),r*Mathf.Sin(Tau*u));
                },face>0);
                for(int ribs=0;ribs<2;ribs++){
                    int rib=ribs;
                    Grid(0x292d30,51,2,(u,v)=>{
                        float r=radius*(.665f+.087f*rib+.005f*v);
                        return wheel+V(face*(width+.028f+.012f*Mathf.Sin(Mathf.PI*rib*.46f)),r*Mathf.Cos(Tau*u),r*Mathf.Sin(Tau*u));
                    },face>0);
                }
            }
            Vector3 outer=wheel+V(side*(width+.001f),0,0);
            Rod(Al,wheel,outer,radius*.582f,40);
            Rod(0x57626a,outer,outer+V(side*.0215f,0,0),radius*.492f,40);
            Rod(0xa0aab3,outer+V(side*.022f,0,0),outer+V(side*.052f,0,0),radius*.249f,26);
            for(int j=0;j<12;j++){
                float a=Tau*j/12;
                var p=outer+V(side*.025f,.356f*radius*Mathf.Cos(a),.356f*radius*Mathf.Sin(a));
                Rod(Al,p,p+V(side*.025f,0,0),.0135f,9);
            }
            if(!nose){
                var p=wheel-V(side*(width+.027f),0,0);
                Rod(0x343a3d,p-V(side*.065f,0,0),p,radius*.528f,28);
                for(int j=0;j<8;j++){
                    float a=Tau*j/8;
                    Vector3 f=p+V(-side*.042f,.392f*radius*Mathf.Cos(a),.392f*radius*Mathf.Sin(a));
                    Rod(0x757e82,f,f+V(-side*.025f,0,0),.016f,9);
                }
            }
        }
    }

    void Well77w(Truck77w gear)
    {
        bool nose=gear.Side==0;int s=gear.Side;
        float near=Z777(nose?3.44f:WingStation777(34.49f)),far=Z777(nose?7.22f:WingStation777(39.81f)),z=(near+far)*.5f;
        float a=nose?-.823f:s*.435f,b=nose?.823f:s*3.440f;
        float ceiling=nose?-1.79f:-1.23f,bottom=nose?-2.729f:-3.095f;
        float center=(a+b)*.5f,width=Mathf.Abs(b-a);
        Begin("777 wheel well "+s,root,Vector3.zero);
        Box(0x737c68,V(center,ceiling,z),V(width,.071f,near-far));
        for(int i=0;i<2;i++){
            Box(0x818976,V(i==0?a:b,(ceiling+bottom)*.5f,z),V(.033f,ceiling-bottom,near-far));
            Box(0x798174,V(center,(ceiling+bottom)*.5f,i==0?far:near),V(width,ceiling-bottom,.043f));
        }
        for(int j=0;j<8;j++){
            float d=Mathf.Lerp(far+.062f,near-.06f,j/7f);
            Box(0x95a091,V(center,ceiling-.078f,d),V(width,.138f,.055f));
            Rod(0x7a8481,V(center-.28f*width,ceiling-.19f,d),V(center-.30f*width,ceiling-.27f,d+.06f),.023f,15);
        }
        for(int i=0;i<2;i++){
            float edge=i==0?a:b;
            gear.Doors[i]=Begin("777 wheel bay leaf "+s+" "+i,root,V(edge,bottom,z));
            Box(Belly,V((edge+center)*.5f,bottom,z),V(width*.5f-.021f,.089f,near-far-.031f));
            for(int j=0;j<6;j++)Box(0x818574,V((edge+center)*.5f,bottom+.081f,Mathf.Lerp(far+.21f,near-.18f,j*.2f)),
                V(width*.429f,.089f,.063f));
        }
    }

    internal void ClearGearContacts77w(float dt)
    {
        foreach(var gear in trucks77w)if(gear!=null){
            gear.Steer=0;
            for(int i=0;i<gear.Compression.Length;i++)
                gear.Compression[i]=Mathf.MoveTowards(gear.Compression[i],-.17f,dt*1.94f);
        }
    }
    internal void Contact77w(int leg,int axle,float compression,float steer,float speed)
    {
        var gear=trucks77w[leg];
        if(gear==null)return;
        gear.Compression[axle]=Mathf.Clamp(compression,-.17f,.26f);
        gear.Rolling[axle]=speed;
        if(gear.Side==0||axle==2)gear.Steer=steer;
    }

    void PoseGear77w(float travel,float dt)
    {
        foreach(var gear in trucks77w){
            if(gear==null)continue;
            int side=gear.Side;
            bool nose=side==0;
            float open=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.024f,.24f,travel))*
                (1-.906f*Mathf.SmoothStep(0,1,Mathf.InverseLerp(.79f,.994f,travel)));
            for(int j=0;j<2;j++)
                gear.Doors[j].localRotation=Quaternion.Euler(0,0,(nose?1:side)*(j==0?1:-1)*98*open);
            float sweep=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.20f,.846f,travel));
            gear.Strut.localRotation=Quaternion.AngleAxis((1-sweep)*(nose?-89:-side*100),nose?Vector3.right:Vector3.forward);
            float compression=nose?gear.Compression[0]:Mathf.Max(gear.Compression[0],gear.Compression[1],gear.Compression[2]);
            gear.Oleo.localPosition=gear.Wheel-gear.Pivot+Vector3.up*(sweep*compression);
            gear.Steering.localRotation=Quaternion.Euler(0,nose?sweep*gear.Steer:0,0);
            if(!nose){
                float pitch=Mathf.Clamp(Mathf.Atan2(gear.Compression[2]-gear.Compression[0],2.926f)*Mathf.Rad2Deg,0,10);
                float rotation=Mathf.Clamp(Rotation77w*.84f,0,12.4f);
                float tilt=Mathf.Lerp(-29,-Mathf.Max(pitch,rotation),sweep);
                gear.Bogie.localRotation=Quaternion.Euler(tilt,0,0);
                gear.RearYoke.localRotation=Quaternion.Euler(0,gear.Steer*sweep,0);
                if(gear.Lever){
                    var anchor=gear.LeverLug-gear.Pivot;
                    var pin=gear.Oleo.localPosition+gear.Bogie.localRotation*V(0,.365f,1.06f);
                    var sliding=Vector3.Lerp(anchor,pin,.64f);
                    JumboAim(gear.Lever,anchor,sliding,true);
                    JumboAim(gear.Rod,sliding,pin,true);
                }
            }
            float radius=TireRadius777(nose);
            for(int j=0;j<(nose?1:3);j++){
                gear.Spin[j]=Mathf.Repeat(gear.Spin[j]+gear.Rolling[j]*Mathf.Rad2Deg/radius*Mathf.Max(0,dt),360);
                gear.Rolling[j]=Mathf.MoveTowards(gear.Rolling[j],0,Mathf.Max(0,dt)*(travel<.86f?63:2.2f));
                gear.Axles[j].localRotation=Quaternion.Euler(gear.Spin[j],0,0);
            }
            var a=gear.Wheel-gear.Pivot+V(0,.974f,-.353f);
            var b=gear.Oleo.localPosition+V(0,.427f,-.276f);
            PoseTorqueFork(gear.UpperLink,gear.LowerLink,a,b,Fork777);
        }
    }
}
