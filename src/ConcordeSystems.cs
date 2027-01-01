using System;

// Production aircraft. Geometry uses longitudinal stations aft of the cold
// radome. Flight polars below are estimates for the simulator.
internal static class ConcordeSystems
{
    internal const float Length=62.10f,Span=25.56f,Height=11.40f,Datum=Length*.5f,Area=358.25f;
    internal const float Dry=78.7f,Takeoff=185.070f,Landing=111.130f,Ground=-5.46f;
    // Ray travel is measured from full extension. The mesh measures
    // axle travel from its design stance, 240 mm higher.
    internal const float Droop=.24f,Compression=.235f;
    internal const float Nose=12.19f,Main=Nose+18.19f,Track=7.72f,Share=.082f;
    internal const float NoseZ=Datum-Nose,MainZ=Datum-Main,Center=MainZ+Share*(NoseZ-MainZ);
    internal const float Mmo=2.04f,MaxAltitude=18290,MaxLift=1.36f,Stall=.319f;
    internal const float EngineDry=139.4f,EngineWet=169.3f;
    internal const int Passengers=100,FlightCrew=3,Capacity=Passengers+FlightCrew;
    internal const double FuelKg=95680;
    internal static readonly string[] NoseModes={"UP", "VIS/0", "5°", "12.5°"};
    internal static readonly string[] Doors={"1L","3L","1R","3R","2L","2R"};

    internal static float Z(float station)=>Datum-station;
    internal static float Station(float z)=>Datum-z;
    internal static float Limit(float x,float lo,float hi)=>Math.Max(lo,Math.Min(hi,x));
    internal static float Unit(float x)=>Limit(x,0,1);
    internal static float Smooth(float x){x=Unit(x);return x*x*(3-2*x);}
    internal static float Step(float from,float to,float delta)=>from+Limit(to-from,-delta,delta);
    // The real pedal and handwheel limits are 10 and 60 degrees. For a
    // single keyboard axis, a sustained manual command engages the tiller.
    // Blending, thresholds and actuator rates are simulator settings.
    internal static float Pedals(float yaw,float speed)=>Limit(yaw,-1,1)*(3+7/(1+.035f*speed*speed));
    internal struct GroundSteering
    {
        float held;
        internal float Angle {get;private set;}
        internal bool Tiller {get;private set;}
        internal void Advance(float yaw,float pilotYaw,float speed,float power,bool available,float dt)
        {
            if(!available||!(dt>0)||float.IsNaN(yaw+pilotYaw+speed+power)){
                this=default;
                return;
            }
            speed=Math.Abs(speed);
            float pedal=Pedals(yaw,speed);
            bool manual=speed<8&&power<.25f&&Math.Abs(pilotYaw)>=.75f&&pilotYaw*yaw>.5f;
            if(!manual||held*pilotYaw<0)held=0;
            if(manual)held=Limit(held+Math.Sign(pilotYaw)*dt,-1,1);
            Tiller=Math.Abs(held)>=.5f;
            float assist=Tiller?(1-Smooth((speed-3)/5))*(1-Smooth((power-.2f)/.05f)):0;
            float target=pedal+assist*(60*Limit(yaw,-1,1)-pedal);
            float rate=speed>=8||power>=.25f?100:Tiller?28:65;
            Angle=Step(Angle,target,rate*dt);
        }
    }
    internal const float Inner593=4.74f,Outer593=6.28f,Axis593=-1.82f,BucketPivot=46.765f;
    internal static float YawMoment(float[] force,JetModel.OriginalReverse buckets)=>
        (buckets.Axial(force[0])-buckets.Axial(force[3]))*Outer593+
        (buckets.Axial(force[1])-buckets.Axial(force[2]))*Inner593;
    internal static float Arm(int i)=>i==0||i==3?Outer593:Inner593;
    internal static float IntakeStation(float x)=>35.93f+.36f*(Math.Abs(x)-3.97f);
    internal static float BucketDegrees(float mach,float reverse)
    {
        float forward=21*(1-Smooth((mach-.55f)/.55f));
        return forward+(37.5f-forward)*Unit(reverse);
    }
    internal static float NozzleAngle(float rpm,float ramp,bool reheat,float reverse)=>
        3.7f*(1-rpm)+(reheat?5.4f:0)+3.6f*ramp+27*reverse;
    internal static float NozzleArea(float rpm,float ramp,bool reheat,float reverse)=>
        Unit((.665f+.032f*NozzleAngle(rpm,ramp,reheat,0))*(1-.91f*reverse));

    internal struct NoseDrive
    {
        internal float Degrees,Visor;
        internal void Advance(int mode,float dt)
        {
            if(!(dt>0))return;
            float target=mode>=3?12.5f:mode==2?5:0;
            if(mode==0){
                Degrees=Step(Degrees,0,1.72f*dt);
                if(Degrees==0)Visor=Step(Visor,0,dt/6.3f);
                return;
            }
            Visor=Step(Visor,1,dt/5.8f);
            if(Visor==1)Degrees=Step(Degrees,target,1.56f*dt);
        }
        internal string Warning(float cas,float mach)=>
            mach>=.95f&&Visor>.001f?"VISOR":cas>270&&Degrees>5.01f?"NOSE":null;
    }

    internal static float Floor(float z)=>-.585f-.0036f*(Station(z)-12.1f);
    internal const float Pilot=Datum-8.50f,Engineer=Datum-9.68f,Bulkhead=Datum-10.75f,Aft=Datum-50.07f;
    static readonly float[] SeatColumns={-1.044f,-.555f,.555f,1.044f};
    static float Row(int r)=>r<10?16.43f+.943f*r:29.04f+.944f*(r-10);
    internal static bool Seat(int i,out float x,out float z)
    {
        x=z=0;
        if(i<FlightCrew||i>=Capacity)return false;
        int seat=i-FlightCrew;

        x=SeatColumns[seat%4];z=Z(Row(seat/4));
        return true;
    }
    internal static string Label(int i)=>i<3||i>=Capacity?"":((i-3)/4+((i-3)/4>=12?2:1)).ToString()+("ABCD"[(i-3)%4]);
    internal static bool Clear(float x,float y,float z)
    {
        float h=y-Floor(z),d=Station(z);
        if(d<7.83f||z<Aft||h<.49f||h>1.82f)return false;
        if(d<10.75f)return Math.Abs(x)<.249f||d>9.66f&&x>=-.21f&&x<.76f;
        bool crossing=Math.Abs(d-11.65f)<.66f||Math.Abs(d-26.02f)<.72f||Math.Abs(d-49.2f)<.62f;
        return Math.Abs(x)<(crossing?1.05f:.235f);
    }

    // All positions are in the aircraft construction frame. The mobile
    // stair is a ground service at 1L, independent of emergency slides.
    internal sealed class CabinAccess
    {
        internal const float LavZ=Datum-27.45f,DoorZ=Datum-11.65f,Top=2.60f,Going=.27f;
        internal const int Steps=28;
        internal const float Foot=Top+Steps*Going;
        internal static readonly float Rise=(Floor(DoorZ)+.027f-Ground)/Steps;
        internal bool Stairs {get;private set;}
        internal readonly float[] Leaves=new float[2],Lid=new float[2],Water=new float[2];
        internal readonly bool[] Open=new bool[2],Raised=new bool[2];
        internal int Occupant {get;private set;}=-1;
        internal bool Dirty=true;
        internal bool Cart;
        internal float Drawer;
        internal bool Surprise;
        internal float Paper;
        internal static float Drop(float x)=>Limit((-x-Top)/Going,0,Steps)*Rise;
        internal static bool OnSteps(float x,float z)=>x<-.93f&&Math.Abs(z-DoorZ)<.47f;
        internal static bool AtFoot(float x,float z)=>x<=-Foot+.14f&&x>=-Foot-1.55f&&Math.Abs(z-DoorZ)<.54f;
        internal static bool InDoor(float x,float z)=>Math.Abs(x)>.235f&&Math.Abs(x)<.56f&&Math.Abs(z-LavZ)<.40f;
        internal void SetStairs(bool parked,float travel,bool slide)
        {
            Stairs=parked&&!slide&&travel>=.995f;
        }
        internal bool Fits(float x,float y,float z)
        {
            if(Clear(x,y,z))return true;
            float h=y-Floor(z),w=Math.Abs(x),end=Math.Abs(z-LavZ);
            if(end<.47f&&w<1.04f&&h>=1.07f&&h<1.62f){
                int i=x<0?0:1;
                if(w>=.555f)return w<.819f||end<.24f&&h>1.16f;
                return Leaves[i]>=.97f&&end<.247f;
            }
            if(!Stairs||x>-.96f||x< -Foot-1.55f)return false;
            float dz=Math.Abs(z-DoorZ);
            float level=h+Drop(x);
            return dz<(x< -Foot?.53f:x< -1.57f?.426f:.283f)&&level>=.82f&&level<=1.53f;
        }
        internal bool Toggle(int channel)
        {
            if(channel<0||channel>7)return false;
            Dirty=true;
            int i=channel%2;
            if(channel<2)Open[i]=!Open[i];
            else if(channel<4)Raised[i]=!Raised[i];
            else if(channel<6)Water[i]=Water[i]>0?0:5;
            else if(channel==6){Cart=!Cart;if(!Cart)Surprise=false;}
            else if(Drawer>.98f)Surprise=!Surprise;
            else return false;
            return true;
        }
        internal void Tick(float dt,bool observer,float x,float z)
        {
            int previous=Occupant;
            Occupant=observer&&Math.Abs(z-LavZ)<.54f&&Math.Abs(x)>=.55f?(x<0?0:1):-1;
            Dirty|=previous!=Occupant;
            if(!(dt>0))return;
            for(int i=0;i<2;i++){
                bool blocked=observer&&InDoor(x,z)&&(x<0?0:1)==i;
                if(blocked)Open[i]=true;
                Dirty|=Leaves[i]!=(Open[i]?1:0)||Lid[i]!=(Raised[i]?1:0)||Water[i]>0;
                Leaves[i]=Step(Leaves[i],Open[i]?1:0,dt/.73f);
                Lid[i]=Step(Lid[i],Raised[i]?1:0,dt/.59f);
                Water[i]=Math.Max(0,Water[i]-dt);
            }
            Dirty|=Paper!=(Surprise?1:0)||Drawer!=(Cart?1:0);
            Paper=Step(Paper,Surprise?1:0,dt/.51f);
            if(Cart||Paper==0)Drawer=Step(Drawer,Cart?1:0,dt/.66f);
        }
    }

    internal static float Exit(int i)=>i==0||i==2?11.65f:i==1||i==3?49.2f:26.02f;
    internal static int Side(int i)=>i==0||i==1||i==4?-1:1;
    internal static float DoorWidth(int i)=>Side(i)<0&&i!=1?.76f:.61f;
    internal static float DoorHeight(int i)=>Side(i)<0&&i!=1?1.67f:1.22f;
    internal static float Incidence(float pitch,float roll,int side,float mach)=>
        Limit(-pitch*(mach<1.2f?21:12)-side*roll*(mach<1.2f?15:9),-25,22);
    internal static float Lift(float alpha,float mach)
    {
        float basic=.17f+alpha*(3.04f-1.24f*Smooth(mach-1));
        float vortex=4.42f*alpha*Math.Abs(alpha)*(1-.78f*Smooth(mach-.88f));
        float lift=basic+vortex,limit=MaxLift-Math.Max(0,mach-1)*.32f;
        return Limit(lift,-.75f,limit)/(1+7*Math.Max(0,Math.Abs(alpha)-Stall));
    }
    internal static float Drag(float cl,float alpha,float mach,float gear,float nose)
    {
        float sonic=(mach-1.015f)/.214f;
        float cruise=Smooth((mach-1.08f)/.83f);
        return .0224f-.0116f*cruise+.168f*cl*cl+.13f*alpha*alpha+.0195f*(float)Math.Exp(-sonic*sonic)
            +.0047f*cruise+.038f*gear+.00083f*nose;
    }
    internal static float Vmo(float height)=>
        height<1524?300+100*Unit(height/1524):400+130*Unit((height-9753.6f)/3352.8f);
    internal static float Calibrated(float trueSpeed,float density,float mach)
    {
        if(!(mach>0)||!(density>0))return 0;
        double ms=mach*mach,sound=trueSpeed/mach,ratio=density/1.225*(sound/340.294)*(sound/340.294);
        double pressure=mach<=1?Math.Pow(1+.2*ms,3.5):Math.Pow(1.2*ms,3.5)*Math.Pow(6/(7*ms-1),2.5);
        return (float)(661.4788*Math.Sqrt(5*(Math.Pow(1+ratio*(pressure-1),2.0/7)-1)));
    }
    internal static float TrimAlpha(float load,float mach)
    {
        float a=-.143f,b=Stall;
        for(int i=0;i<16;i++){
            float mid=(a+b)*.5f;
            if(Lift(mid,mach)<load)a=mid;
            else b=mid;
        }
        return(a+b)*.5f;
    }
    // Simulation advisory for the configured dry mass and wing polar.
    // Approximate EAS at sea level from the 199 kt maximum-weight
    // example in BEA F-SC000725pa, section 6.6. Scale q with weight.
    internal const float DryRunLimit=160,ReleasePitch=10;
    internal static float RotateEas(float tonnes)=>tonnes>=Dry&&tonnes<=Takeoff?
        (float)Math.Round((199/1.9438445)*Math.Sqrt(tonnes/Takeoff)):0;
    internal static float Ramp(float mach)=>Smooth((mach-1.22f)/.78f);
    // One HP valve per engine. Opening one with the aircraft cold requests
    // the normal start guard and keeps the other three valves closed.
    internal static int ValveMask(int mask,bool running,int channel)
    {
        int closed=running?mask&15:15;
        return channel<0||channel>=4?closed:closed^(1<<channel);
    }
    internal static bool Reheat(bool armed,float command,float rpm,float mach)=>armed&&command>.86f&&rpm>.82f
        &&(mach<.56f||mach>=.95f&&mach<1.70f);
    // Normalized Olympus speed for the simulator. The compressed start
    // interval is independent of 747 spool timing. Dry idle has a small
    // rolling margin at the default fuel load with the parking brake off.
    internal const float Idle=.215f;
    internal static float Rotor(int i,float current,bool running,float lever,float dt)
    {
        float n=Unit(current);
        if(!(dt>0))return n;
        bool outer=i==0||i==3;
        if(running&&n<Idle){
            float slope=Idle/(outer?5.2f:5f);
            float time=(Idle-n)/slope;
            if(dt<time)return n+dt*slope;
            n=Idle;dt-=time;
        }
        float target=running?Idle+(1-Idle)*Unit(lever):0;
        float tau=(!running?4.3f:target>n?2.05f:1.62f)*(outer?1.04f:1);
        float next=target+(n-target)*(float)Math.Exp(-dt/tau);
        return Math.Abs(target-next)<.0001f?target:next;
    }
    internal static float Thrust(float rpm,float rho,float mach,bool reheat)
    {
        if(!(rpm>0)||!(rho>0))return 0;
        float ram=1+1.15f*Ramp(mach)+.19f*Unit(mach);
        return (reheat?EngineWet:EngineDry)*rpm*rpm*(float)Math.Pow(Unit(rho/1.225f),.69)*ram;
    }
    internal static double Fuel(float thrust,bool reheat,float mach,float dt)=>
        Math.Max(0,thrust)*(reheat?.0440:.025+.008*Smooth(mach-1))*Math.Max(0,dt)/5;
    internal static float Support(float share,float compression,float outward)
    {
        if(!(compression>0))return 0;
        float stiffness=compression<.166f?Dry*9.81f*compression/.166f:Dry*9.81f+(Takeoff-Dry)*9.81f*(compression-.166f)/.237f;
        return share*Limit(stiffness-1020*outward,0,Takeoff*9.81f*3.2f);
    }

    // Total resource mass stays in LiquidFuel. The trim amount is the part
    // of that same fuel carried aft instead of in the forward collection.
    internal const float ForwardPump=73;
    internal static int TrimSeconds(float aftKg)=>(int)Math.Ceiling(Math.Max(0,aftKg-1)/ForwardPump);
    internal static float TrimFuel(float aft,float fuelKg,float mach,int mode,float dt)
    {
        float available=Limit(fuelKg-4200,0,19800);
        float wanted=mode==1?0:mode==2?available:available*Smooth((mach-.81f)/.92f);
        return Limit(Step(aft,wanted,(wanted>aft?61:ForwardPump)*Math.Max(0,dt)),0,available);
    }
    // On the runway a saved AFT selection must not keep pumping
    // into the tail. The existing pump rate still governs the return.
    // Legacy saves could put the CG behind even the last bogie axle.
    // Only on loading a parked craft, reconcile that nonphysical tank
    // distribution with a minimum half of the nominal static nose share.
    // The aircraft still owns exactly the same total KSP LiquidFuel.
    internal static float RestoreTrim(float savedKg,float fuelKg,bool parked)
    {
        float supported=Limit(savedKg,0,Math.Min(19800,Math.Max(0,fuelKg-4200)));
        if(!parked)return supported;
        float maxArm=.5f*Share*(NoseZ-MainZ);
        float momentLimit=maxArm*(Dry*1000+fuelKg)/13.6f;
        return Math.Min(supported,momentLimit);
    }

    internal static int TrimMode(int requested,bool onGround)=>requested==2&&onGround?0:requested;
    internal static bool AwaitTrim(float aftKg)=>aftKg>1f;
    internal const float ConfirmClimb=.60f;
    internal static float ClimbTime(float elapsed,bool clear,float vertical,float dt)=>
        clear&&vertical>1?elapsed+dt:0;
    internal static float TrimOffset(float fuelAft,float massTonnes)=>-13.6f*fuelAft/Math.Max(1,massTonnes*1000);
}
