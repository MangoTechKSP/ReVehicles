using UnityEngine;

internal sealed partial class Jet
{
    // Separate forward handles, reverse hinge, parking brake and start levers.
    // Only the thrust handles share the stock, single throttle axis.
    readonly Joint[] maxSleeves=new Joint[2];
    int maxFuelMask=-1,maxLatchIndex;
    float maxLeft=-1,maxRight=-1,maxReverse,maxReverseDemand;
    Transform maxLatch,maxBrakePull,maxParkLamp,maxTrimWheels,maxTrimBugs;
    internal float maxTrim;
    float trimTravel;
    readonly Transform[] maxStart=new Transform[2];
    static readonly Vector3 MaxHinge=V(0,.141f,.002f),MaxLatchArm=V(0,.058f,.064f);
    static readonly Vector3 ParkPivot=V(-.115f,.135f,17.458f);

    internal void MaxEngines(int cutoff,float left,float right,float extension,float reversePower)
    {
        maxFuelMask=cutoff&3;
        maxLeft=Mathf.Clamp01(left);maxRight=Mathf.Clamp01(right);
        maxReverse=Mathf.Clamp01(extension);
        maxReverseDemand=Mathf.Clamp01(reversePower);
    }
    float MaxN1(int side,float fallback)
    {
        float n=side==0?maxLeft:maxRight;
        return n<0?fallback:n;
    }

    void MaxGates()
    {
        var center=V(0,.115f,17.64f);
        // Follow the selector arcs with separate webs and polished lips.
        Vector3 Arch(float x,float radius,float deg)
        {
            float a=deg*Mathf.Deg2Rad;
            return center+V(x,radius*Mathf.Cos(a),radius*Mathf.Sin(a));
        }
        void Shell(float l,float r,float radius,int paint)
        {
            Grid(paint,2,36,(u,v)=>Arch(Mathf.Lerp(l,r,u),radius,Mathf.Lerp(-83,80,v)),true);
        }
        Shell(-.151f,.151f,.080f,Bakelite);
        for(int s=-1;s<=1;s+=2){
            float side=s;
            void PlateStrip(float l,float r,float radius,int paint)
            {
                Shell(s>0?l:-r,s>0?r:-l,radius,paint);
            }
            PlateStrip(0,.014f,.088f,Guard);
            PlateStrip(.041f,.104f,.091f,Plate);
            PlateStrip(.131f,.15f,.091f,Slate);
            PlateStrip(.102f,.105f,.0925f,Chrome);
            PlateStrip(.13f,.133f,.0925f,Chrome);
            PlateStrip(.041f,.043f,.0925f,Trim);
            for(int i=0;i<3;i++){
                float deg=63-126*i*.5f;
                Fastener(Arch(.144f*s,.0915f,deg),.0036f,90+deg);
            }
            // The wheel has its own rotating mesh. Keep its mouse region
            // fixed at the top of the rim and away from the flap track.
            Hot(Command.MaxTrim,"Pitch trim | Nose up / down",V(.177f*s,.235f,17.618f),
                V(.042f,.034f,.159f),null,s<0?0:1);
            PlateStrip(.047f,.077f,.0925f,Bakelite);
            Grid(0x327151,1,10,(u,v)=>Arch(s*Mathf.Lerp(.048f,.076f,u),.093f,
                Mathf.Lerp(2.5f,22.5f,v)),s>0);
            for(int i=-8;i<=8;i++){
                float a=i*5;
                var rot=Quaternion.Euler(90+a,0,0);
                Box(Letter,Arch(side*.071f,.094f,a),V(i%2==0?.009f:.004f,.0011f,.0006f),rot);
                if(i%4==0)Legend((8-i).ToString(),Arch(s*.056f,.094f,a),.006f,Letter,90+a);
            }
            Legend("STAB",Arch(s*.063f,.094f,52),.007f,Letter,142);
            Legend("TRIM",Arch(s*.063f,.094f,45),.007f,Letter,135);
            var fuel=V(.042f*s,.136f,17.457f);
            Rod(Guard,fuel,fuel+Vector3.up*.006f,.025f,32);
            Rod(Chrome,fuel+Vector3.up*.006f,fuel+Vector3.up*.009f,.021f,32);
            Rod(Bakelite,fuel+Vector3.up*.009f,fuel+Vector3.up*.010f,.017f,32);
            Legend(s<0?"1":"2",fuel+V(0,.002f,.032f),.011f,Letter,90);
        }
        for(int i=0;i<9;i++){
            float a=32-i*8.5f;
            Box(Letter,Arch(.099f,.094f,a),V(.009f,.0016f,.001f),Quaternion.Euler(90+a,0,0));
            Legend(JetModel.Positions[i],Arch(.087f,.094f,a),.007f,Letter,90+a);
        }
        Legend("FLAP",Arch(.091f,.094f,-48),.006f,Letter,42);
        Legend("DOWN",Arch(.091f,.094f,-56),.006f,Letter,34);
        for(int i=0;i<4;i++){
            float a=i==0?29:i==1?13:i==2?-16:-39;
            Box(Letter,Arch(-.099f,.094f,a),V(.009f,.0015f,.001f),Quaternion.Euler(90+a,0,0));
            Legend(i==0?"DN":i==1?"ARM":i==2?"FLT":"UP",Arch(-.087f,.094f,a),.006f,Letter,90+a);
        }
        CastPanel(Guard,V(0,.119f,17.476f),V(.304f,.036f,.123f),Quaternion.identity,.011f);
        Legend("IDLE",V(0,.138f,17.482f),.008f,Letter,90);
        Legend("CUTOFF",V(0,.138f,17.431f),.007f,Letter,90);
        Rod(Guard,ParkPivot,ParkPivot+V(0,.013f,0),.017f,24);
        var lens=ParkPivot+V(.032f,.003f,-.018f);
        Rod(Trim,lens,lens+V(0,.007f,0),.011f,20);
        Rod(0x59161a,lens+V(0,.007f,0),lens+V(0,.009f,0),.009f,20);
        for(int s=-1;s<=1;s+=2)Fastener(V(.141f*s,.137f,17.432f),.0045f,90);
    }

    void MaxLevers(Transform deck,Vector3 pivot)
    {
        // A waisted ivory grip with eased end flanges. The two handles
        // have separate hit boxes but operate one linked KSP power command.
        for(int s=-1;s<=1;s+=2){
            var hub=pivot+V(s*.046f,.156f,0);
            CastPanel(Al,pivot+V(s*.027f,.081f,0),V(.021f,.153f,.042f),Quaternion.identity,.006f);
            Rod(Guard,hub-V(s*.042f,0,0),hub+V(s*.046f,0,0),.019f,30);
            Grid(Knob,44,24,(u,v)=>{
                float a=u*Tau;
                float end=Mathf.Abs(v*2-1);
                float r=.022f+.0054f*end*end+.0011f*Mathf.SmoothStep(0,1,(end-.77f)*6);
                return hub+V(s*(v-.5f)*.084f,Mathf.Cos(a)*r,Mathf.Sin(a)*r);
            },s<0);
            for(int side=-1;side<=1;side+=2){
                var end=hub+V(.0416f*side,0,0);
                Rod(Knob,end,end+V(.002f*side,0,0),.0288f,32);
            }
            Rod(Trim,hub+V(.044f*s,0,0),hub+V(.047f*s,0,0),.015f,24);
            // The stencil wraps around the aft, upward-facing sector.
            Legend(s<0?"1":"2",hub+V(0,.0209f,-.0091f),.015f,Marker,66);
            Legend("A/T",hub+V(0,.0126f,-.0188f),.0065f,Marker,34);
            Legend("DISENGAGE",hub+V(0,.005f,-.0225f),.0053f,Marker,13);
            var arrow=hub+V(.019f*s,.013f,-.0196f);
            Box(Marker,arrow,V(.009f,.0017f,.0006f),Quaternion.Euler(34,0,0));
            for(int k=-1;k<=1;k+=2)
                Box(Marker,arrow+V(.003f*s,.0009f*k,.0006f*k),V(.004f,.0012f,.0006f),
                    Quaternion.Euler(34,0,0)*Quaternion.Euler(0,0,-37*k*s));
            ThrottleGrip(quadrant,hub,V(.082f,.055f,.054f));
        }
        for(int i=0;i<2;i++){
            int s=i==0?-1:1;
            var pin=pivot+V(.093f*s,.156f,0);
            maxAT[i]=Begin("MAX A/T disconnect "+i,quadrant,pin,pivot);
            Rod(Guard,pin-V(.005f*s,0,0),pin+V(.007f*s,0,0),.011f,26);
            Rod(0x434449,pin+V(.007f*s,0,0),pin+V(.0078f*s,0,0),.0095f,26);
            Hot(Command.ThrustRelease,"Disconnect autothrottle",pin+V(.006f*s,0,0),
                V(.021f,.029f,.029f),quadrant,i);
        }
        var hinge=pivot+MaxHinge;
        maxLatch=Begin("MAX reverse lift handles",quadrant,hinge,pivot);
        maxLatchIndex=switches.Count;
        for(int s=-1;s<=1;s+=2){
            var knuckle=hinge+V(s*.039f,.010f,.035f);
            var grip=hinge+MaxLatchArm+V(s*.025f,0,0);
            Rod(Chrome,hinge+V(s*.038f,0,0),knuckle,.0075f,16);
            Rod(Knob,knuckle,grip+V(s*.014f,0,0),.007f,16);
            Rod(Knob,grip-V(.022f,0,0),grip+V(.022f,0,0),.014f,26);
            for(int h=-1;h<=1;h+=2)
                Rod(Knob,grip+V(.019f*h,0,0),grip+V(.022f*h,0,0),.016f,26);
            Legend(s<0?"1":"2",grip+V(0,.0132f,-.0059f),.010f,Marker,66);
            Hot(Command.OriginalReverse,"Reverse thrust levers",grip,V(.045f,.035f,.035f),quadrant);
        }
        for(int i=0;i<2;i++){
            float x=i==0?-.042f:.042f;
            var pin=V(x,.145f,17.457f);
            maxStart[i]=Begin("MAX engine "+(i+1)+" start lever",deck,pin);
            Rod(Chrome,pin,pin+V(0,.027f,0),.0095f,24);
            Rod(0xd3934d,pin+V(0,.018f,0),pin+V(0,.024f,0),.0099f,24);
            var cap=pin+V(0,.037f,0);
            Ball(Bakelite,cap,V(.018f,.021f,.018f),24);
            Rod(Guard,cap-V(0,.007f,0),cap+V(0,.007f,0),.018f,24);
            Hot(Command.MaxFuel,i==0?"Engine 1 | Idle / cutoff":"Engine 2 | Idle / cutoff",cap,
                V(.046f,.045f,.045f),maxStart[i],i);
        }
        maxTrimWheels=Begin("MAX stabilizer wheels",deck,V(0,.09f,17.619f));
        for(int s=-1;s<=1;s+=2){
            // Stabilizer trim wheel, witness band and graduated window.
            var wheel=V(.170f*s,.09f,17.619f);
            Vector3 W(float x)=>wheel+Vector3.right*x*s;
            Rod(Guard,W(-.012f),W(.023f),.148f,64);
            Rod(Rubber,W(-.014f),W(.025f),.137f,64);
            Rod(Plate,W(-.018f),W(.027f),.080f,36);
            Rod(Chrome,W(-.019f),W(.029f),.024f,26);
            for(int i=0;i<2;i++){
                float start=i*180+25;
                Grid(Knob,1,12,(u,v)=>{
                    float a=(start+v*32)*Mathf.Deg2Rad;
                    return W(Mathf.Lerp(-.012f,.023f,u))+V(0,.1484f*Mathf.Cos(a),.1484f*Mathf.Sin(a));
                },s>0);
            }
        }
        maxTrimBugs=Begin("MAX matched trim pointers",deck,pivot);
        for(int side=-1;side<=1;side+=2){
            var arrow=pivot+V(.077f*side,.095f,0);
            Box(0xe99a43,arrow,V(.007f,.002f,.005f));
            Panel(Knob,arrow+V(.002f*side,.0012f,.0034f),arrow+V(-.005f*side,.0012f,.0007f),
                arrow+V(-.005f*side,.0012f,-.0007f),arrow+V(.002f*side,.0012f,-.0034f),true);
        }
        maxBrakePull=Begin("MAX parking brake",deck,ParkPivot);
        Rod(Al,ParkPivot,ParkPivot+V(0,.061f,0),.008f,18);
        var handle=ParkPivot+V(0,.064f,0);
        CastPanel(Knob,handle,V(.047f,.013f,.054f),Quaternion.identity,.006f);
        Legend("PARKING",handle+V(0,.0068f,.011f),.0054f,Marker,90);
        Legend("BRAKE",handle+V(0,.0068f,.002f),.0062f,Marker,90);
        Legend("PULL",handle+V(0,.0068f,-.012f),.0082f,Marker,90);
        Hot(Command.Brake,"Parking brake",handle,V(.053f,.037f,.061f),maxBrakePull);
        var lens=ParkPivot+V(.032f,.013f,-.018f);
        maxParkLamp=Begin("MAX park telltale",deck,lens);
        Ball(0xff4025,lens,V(.0091f,.006f,.0091f),16);
    }

    void MaxFlapGrip(Vector3 p)
    {
        var elbow=p+V(0,.115f,0);
        Rod(Chrome,p,elbow,.0085f,16);
        Rod(Al,elbow,p+V(.02f,.149f,0),.0085f,16);
        var end=p+V(.02f,.163f,0);
        CastPanel(Knob,end,V(.057f,.035f,.044f),Quaternion.identity,.008f);
        Legend("FLAP",end+V(0,.018f,0),.011f,Marker,90);
    }
    void MaxBrakeGrip(Vector3 p)
    {
        var elbow=p+V(0,.106f,0);
        var end=p+V(-.021f,.161f,0);
        Rod(Chrome,p,elbow,.008f,17);
        Rod(Al,elbow,end,.009f,18);
        CastPanel(Knob,end,V(.041f,.034f,.055f),Quaternion.identity,.008f);
        Legend("SPD",end+V(0,.0176f,.007f),.009f,Marker,90);
        Legend("BRK",end+V(0,.0176f,-.007f),.009f,Marker,90);
    }
    void MaxQuadrantPose(float dt)
    {
        if(maxControls!=null)MaxMotion(dt);
        float speed=Application.isPlaying?dt*455:360;
        for(int i=0;i<2;i++){
            bool enabled=maxFuelMask<0?enginesOn:(maxFuelMask&(1<<i))==0;
            maxStart[i].localRotation=Quaternion.RotateTowards(maxStart[i].localRotation,
                Quaternion.Euler(enabled?31:-31,0,0),speed);
        }
        trimTravel=Application.isPlaying?Mathf.MoveTowards(trimTravel,maxTrim,dt*.4f):maxTrim;
        maxTrimWheels.localRotation=Quaternion.Euler(-2160*trimTravel,0,0);
        maxTrimBugs.localRotation=Quaternion.Euler(-40*trimTravel,0,0);
        maxBrakePull.localPosition=Vector3.MoveTowards(maxBrakePull.localPosition,
            ParkPivot-Vector3.up*(parked?0:.033f),speed*.00036f);
        if(maxParkLamp.gameObject.activeSelf!=parked)maxParkLamp.gameObject.SetActive(parked);
        maxLatch.localRotation=Quaternion.Euler(-maxReverse*(50+23*maxReverseDemand),0,0);
        for(int i=0;i<2;i++){
            var key=switches[maxLatchIndex+i];
            key.center=key.pivot+MaxHinge+maxLatch.localRotation*(MaxLatchArm+V(i==0?-.025f:.025f,0,0));
            switches[maxLatchIndex+i]=key;
        }
    }
}
