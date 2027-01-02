using System;

// A330-323 WV052, PW4168A and the basic wing/trim tank installation.
// Stations follow the Airbus airport planning coordinate drawings.
internal static class Airbus333
{
    internal const float Length=63.67f,Datum=Length*.5f,Span=60.30f,Height=16.83f,Width=5.64f,Area=361.6f;
    internal const float Dry=123.94f,Ramp=233.9f,Takeoff=233f,Landing=187f,ZeroFuel=175f;
    internal const double FuelUnits=76561d/5d;
    internal const float Ground=-4.93f,NoseStation=6.67f,MainStation=32.045f,Track=10.684f,NoseShare=.091f;
    internal const float NoseZ=Datum-NoseStation,MainZ=Datum-MainStation,Center=NoseShare*NoseZ+(1-NoseShare)*MainZ;
    internal const float NoseRadius=.525f,MainRadius=.700f,NoseHalfTrack=.355f,MainHalfTrack=.6985f,Axle=.9905f;
    internal const float EngineStation=21.45f,EngineX=9.37f,EngineY=-2.67f,EngineRating=68600*.00444822161526f,FanRadius=1.27f;
    internal const float Vmo=330,Mmo=.86f,BodyDrag=.0213f;
    internal static readonly string[] Doors={"1L","4L","1R","4R","2L","3L","2R","3R"};
    internal static readonly string[] Flaps={"0","1","2","3","FULL"};
    static readonly float[] trailing={0,0,8,14,22,32};
    static readonly float[] leading={0,16,16,20,23,23};
    static readonly float[] zeroLift={.219f,.322f,.483f,.697f,.901f,1.078f};
    static readonly float[] clMax={1.56f,1.75f,1.91f,2.18f,2.45f,2.67f};
    static readonly float[] drag={0,.004f,.009f,.022f,.044f,.074f};
    static readonly int[] vfe={0,240,215,196,186,180};

    internal static float Z(float station)=>Datum-station;
    internal static float Station(float z)=>Datum-z;
    internal static int Side(int door)=>door==0||door==1||door==4||door==5?-1:1;
    internal static float Entry(int door)=>door==0||door==2?5.85f:door==4||door==6?17.74f:Overwing(door)?35.96f:50.96f;
    internal static bool Overwing(int door)=>door==5||door==7;
    internal static float DoorWidth(int door)=>Overwing(door)?.788f:1.073f;
    internal static float DoorHeight(int door)=>Overwing(door)?1.55f:1.90f;
    internal static float Sill(int door)=>Floor(Z(Entry(door)))+.027f;
    // The passenger deck follows the fuselage datum. Only the short
    // transition between the flight deck and door 1 is inclined.
    internal static float Floor(float z)=>-.467f+.0223f*Math.Min(0,Station(z)-5.85f);
    internal static float Clamp(float v)=>Math.Max(0,Math.Min(1,v));

    static float Sample(float[] t,float progress)
    {
        float p=5*Clamp(progress);
        int i=Math.Min(4,(int)p);
        return t[i]+(p-i)*(t[i+1]-t[i]);
    }
    internal static float FlapTarget(int detent,bool slatsOnly)=>
        detent==0?0:detent==1?(slatsOnly?.2f:.4f):(Math.Min(4,detent)+1)*.2f;
    internal static float Trailing(float flap)=>Sample(trailing,flap);
    internal static float Leading(float flap)=>Sample(leading,flap);
    internal static bool SlatsOnly(int detent,bool selected,bool previous,bool ground,float cas)=>
        detent==1&&(selected||(!ground&&(cas>=200||previous&&cas>100)));
    internal static float MaxLift(float flap)=>Sample(clMax,flap);
    internal static float Trim(float lift,float flap)=>(lift-Sample(zeroLift,flap))/5.49f;
    internal static float Stall(float flap)=>Trim(MaxLift(flap),flap);
    internal static float Lift(float angle,float flap,float spoiler)
    {
        float cl=Sample(zeroLift,flap)+5.49f*angle;
        float max=cl>=0?MaxLift(flap):1.172f;
        return Math.Max(-max,Math.Min(cl,max))*(1-.71f*Clamp(spoiler))/(1+.94f*Math.Max(0,Math.Abs(cl)-max));
    }
    internal static float Drag(float lift,float flap,float spoiler,float gear,float alpha,float mach)
    {
        float wave=Math.Max(0,mach-.812f);
        return BodyDrag+Area*lift*lift/((float)Math.PI*.823f*Span*Span)+Sample(drag,flap)+.13f*Clamp(spoiler)
            +.028f*Clamp(gear)+.377f*alpha*alpha+2.24f*wave*wave;
    }
    internal static int Vfe(float flap)=>vfe[Math.Min(5,Math.Max(0,(int)Math.Ceiling(5*Clamp(flap)-.00001f)))];
    internal static string Limit(float cas,float mach,float gear,float flap)
    {
        int placard=Vfe(flap);
        if(gear>.001f&&(cas>250||mach>.55f))return gear<.999f?"GEAR VLO":"GEAR VLE";
        if(placard>0&&cas>placard)return "FLAP VFE";
        return cas>Vmo||mach>Mmo?"OVERSPEED":null;
    }
    internal static float Spoiler(float lever,float roll,int side,float flap,bool ground)=>
        Math.Max(Clamp(lever)*(ground?1:flap>.97f?0:.54f),.68f*Clamp((roll*side-.054f)/.946f));
    internal static float Thrust(float rpm,float density,float mach)=>
        EngineRating*rpm*rpm*(float)Math.Pow(Clamp(density/1.225f),.793f)*(1-.224f*Clamp(mach));
    internal static double Fuel(float thrust,float mach,float dt)=>Math.Max(0,thrust)*(.0092+.0068*Clamp(mach))*Math.Max(0,dt)/5d;
    internal static float Suspension(float share,float compression,float speed)
    {
        if(share<=0||compression<=0)return 0;
        const float dry=Dry*9.81f,ramp=Ramp*9.81f;
        float spring=compression<.124f?dry*compression/.124f:dry+(ramp-dry)*(compression-.124f)/.191f;
        float end=Math.Max(0,compression-.315f);
        return share*Math.Max(0,Math.Min(ramp*3.62f,spring+10350*end+25200*end*end-1040*speed));
    }
    internal static float NoseSteer(float input,float speed)
    {
        float blend=Clamp(1-Math.Max(0,speed-3)/22f);
        return input*(6+66*blend*blend)/(1+Math.Max(0,speed-25)*.041f);
    }
}
