using System;

// Airbus A380-841, weight variant 000, with four Trent 970-84s.
// Airbus AC 2-2-0, 2-3-0 and 2-9-0 fix the external envelope and gear
// stations. EASA A.110 specifies the installed, sea-level thrust rating.
internal static class Airbus380
{
    internal const float Length=72.73f,Datum=Length*.5f,Span=79.75f,Height=24.1f,Width=7.14f,Area=845f;
    internal const float Dry=277f,Ramp=562f,Takeoff=560f,Landing=386f,ZeroFuel=361f;
    internal const double FuelUnits=323546d*.785d/5d;
    internal const float Ground=-6.19f,NoseStation=4.97f,WingStation=33.58f,BodyStation=36.85f;
    internal const float NoseZ=Datum-NoseStation,WingZ=Datum-WingStation,BodyZ=Datum-BodyStation;
    internal const float InnerEngine=14.8f,OuterEngine=25.7f,EngineRating=334.29f;
    internal const float MainFloor=-1.49f,UpperFloor=1.27f,PilotFloor=-.321f;
    internal const float Pilot=Datum-4.34f,Bulkhead=Datum-6.35f;
    internal const float Vmo=340,Mmo=.89f,BodyDrag=.0178f;
    internal const int ExitCount=16;
    internal static readonly string[] Doors={"M1L","M5L","M1R","M5R","M2L","M3L","M4L","M2R","M3R","M4R","U1L","U2L","U3L","U1R","U2R","U3R"};
    internal static readonly string[] Positions={"0","1","2","3","FULL"};
    static readonly float[] stations={6.49f,53.80f,6.49f,53.80f,16.55f,32.75f,44.68f,16.55f,32.75f,44.68f,20.9f,40.25f,49.20f,20.9f,40.25f,49.20f};
    static readonly float[] pitch={0,0,8,16,23,34},slat={0,16,16,20,23,28};
    static readonly float[] clZero={.26f,.34f,.53f,.73f,.94f,1.16f},clPeak={1.45f,1.65f,1.89f,2.15f,2.38f,2.58f};
    static readonly float[] profile={0,.0046f,.013f,.028f,.048f,.080f};
    static readonly int[] placards={0,263,222,220,196,182};

    internal static float Z(float station)=>Datum-station;
    internal static float Station(float z)=>Datum-z;
    internal static float DoorStation(int i)=>stations[i];
    internal static int Side(int i)=>Doors[i][Doors[i].Length-1]=='L'?-1:1;
    internal static bool Upper(int i)=>i>=10;
    internal static float Floor(bool upper)=>upper?UpperFloor:MainFloor;
    internal static float Sill(int i)=>Floor(Upper(i))+.036f;
    internal static float DoorHeight(int i)=>Upper(i)?1.92f:1.90f;
    internal static float DoorWidth(int i)=>1.07f;
    internal const float Idle=.205f;
    // Only the inboard engines have translating sleeves. The outboards
    // must not follow the common reverse power demand into forward thrust.
    internal static float Target(int i,float lever,bool reverse)=>
        Idle+(1-Idle)*(reverse&&!Reverses(i)?0:lever);
    internal static bool Reverses(int i)=>i==1||i==2;
    internal static float EngineX(int i)=>i==0||i==3?OuterEngine:InnerEngine;
    internal static float EngineStation(int i)=>i==0||i==3?29.94f:22.23f;
    internal static float EngineY(int i)=>i==0||i==3?-2.30f:-3.48f;
    internal static float GearZ(int i)=>i==0?NoseZ:i<3?WingZ:BodyZ;
    internal static float GearX(int i)=>i==0?0:(i<3?6.23f:2.63f)*(i%2==1?-1:1);
    internal static int Axles(int i)=>i==0?1:i<3?2:3;
    internal static float AxlePitch(int i)=>i<3?1.70f:1.42f;
    internal static float Tire(int i)=>i==0?.685f:.707f;
    internal static float HalfPair(int i)=>i==0?.343f:.665f;
    internal static float Share(int i)=>i==0?.086f:i<3?.184f:.273f;
    internal const float Center=.086f*NoseZ+2*(.184f*WingZ+.273f*BodyZ);
    internal static float Clamp(float v)=>Math.Max(0,Math.Min(1,v));
    static float Smooth(float v){v=Clamp(v);return v*v*(3-2*v);}
    internal static float Steer(int gear,int axle,float input,float speed)
    {
        float nose=Math.Max(-1,Math.Min(1,input))*(6+64*(1-Smooth((Math.Abs(speed)-2)/13)));
        if(gear==0)return nose;
        if(gear<3||axle!=2)return 0;
        return -Math.Sign(nose)*15*Smooth((Math.Abs(nose)-20)/50)*(1-Smooth((Math.Abs(speed)-3)/9));
    }
    internal static float Contact(float share,float compression,float velocity)
    {
        if(share<=0||compression<=0)return 0;
        float spring=compression<.13f?Dry*9.81f*compression/.13f:Dry*9.81f+(Ramp-Dry)*9.81f*(compression-.13f)/.243f;
        float end=Math.Max(0,compression-.373f);
        return share*Math.Max(0,Math.Min(Ramp*9.81f*3.55f,spring+21800*end+44600*end*end-2510*velocity));
    }

    static float Sample(float[] values,float flight)
    {
        float u=Clamp(flight)*5;
        int i=Math.Min(4,(int)u);
        return values[i]+(values[i+1]-values[i])*(u-i);
    }
    internal static float FlapTarget(int detent,bool slatsOnly)=>
        detent<=0?0:detent==1?(slatsOnly?.2f:.4f):(Math.Min(4,detent)+1)*.2f;
    internal static float Leading(float travel)=>Sample(slat,travel);
    internal static float Trailing(float travel)=>Sample(pitch,travel);
    internal static float Trim(float lift,float flap)=>(lift-Sample(clZero,flap))/5.86f;
    internal static float Stall(float flap)=>Trim(Sample(clPeak,flap),flap);
    internal static float Lift(float alpha,float flap,float spoiler)
    {
        float raw=Sample(clZero,flap)+alpha*5.86f;
        float limit=raw<0?1.08f:Sample(clPeak,flap);
        return Math.Max(-limit,Math.Min(raw,limit))*(1-.76f*Clamp(spoiler))/(1+.8f*Math.Max(0,Math.Abs(raw)-limit));
    }
    internal static float Drag(float lift,float flap,float spoiler,float gear,float alpha,float mach)
    {
        float wave=Math.Max(0,mach-.831f);
        return BodyDrag+Area*lift*lift/((float)Math.PI*.854f*Span*Span)+Sample(profile,flap)
            +.126f*Clamp(spoiler)+.029f*Clamp(gear)+.364f*alpha*alpha+2.31f*wave*wave;
    }
    internal static int Vfe(float flap)=>placards[(int)Math.Ceiling(Clamp(flap)*5-.00001f)];
    internal static float PeakLift(float flap)=>Sample(clPeak,flap);
    internal static string SpeedAlert(float cas,float mach,float gear,float flap)
    {
        int vfe=Vfe(flap);
        if(gear>.001f&&(cas>250||mach>.55f))return gear<.999f?"GEAR VLO":"GEAR VLE";
        if(vfe>0&&cas>vfe)return "FLAP VFE";
        return cas>Vmo||mach>Mmo?"OVERSPEED":null;
    }
    internal static float Thrust(float rpm,float density,float mach)=>
        EngineRating*Clamp(rpm)*Clamp(rpm)*(float)Math.Pow(Clamp(density/1.225f),.76f)*(1-.21f*Clamp(mach));
    internal static double Fuel(float thrust,float dt,float mach)=>
        Math.Max(0,thrust)*(.0089+.00595*Clamp(mach))*Math.Max(0,dt)/5d;
}
