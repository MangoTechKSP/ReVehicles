using System;

// 787-9 earlier United GEnx-1B74/75 installation, with the
// 557,000 lb takeoff option and the D6-58333 Rev P ground geometry.
internal static class Boeing789
{
    internal const float Length=62.81f,Datum=Length*.5f,Span=60.12f,Height=17.02f,Width=5.77f,Area=377f;
    internal const float Dry=128.85f,Ramp=253.331f,Takeoff=252.651f,Landing=192.776f,ZeroFuel=181.436f;
    internal const double FuelUnits=101522d/5d;
    internal const float Ground=-4.71f,Floor=-.29f,NoseShare=.098f;
    internal const float NoseStation=5.41f,MainStation=31.24f,NoseZ=Datum-NoseStation,MainZ=Datum-MainStation;
    internal const float Center=NoseShare*NoseZ+(1-NoseShare)*MainZ,MainTrack=9.80f;
    internal const float Axle=.75565f,NoseHalfWheels=.3683f,MainHalfWheels=.762f,NoseRadius=.508f,MainRadius=.6858f;
    internal const float EngineStation=20.80f,EngineX=9.91f,EngineY=-2.29f,FanRadius=111.1f*.0254f*.5f;
    internal const float EngineRating=74100*.00444822161526f,BodyDrag=.0187f,Vmo=350,Mmo=.90f;
    internal const float DoorWidth=1.067f,DoorHeight=1.88f;
    internal static readonly string[] Doors={"1L","4L","1R","4R","2L","3L","2R","3R"};
    internal static readonly string[] Flaps={"UP","1","5","10","15","17","18","20","25","30"};
    internal static int Tune(int khz,int channel,int sign)
    {
        int step=channel==0?1000:25;
        long next=(long)khz+step*Math.Sign(sign);
        return (int)Math.Max(118000L,Math.Min(136975L,next/25*25));
    }
    internal const int LastFlap=9;
    static readonly float[] degrees={0,0,5,10,15,17,18,20,25,30};
    static readonly float[] slats={0,.68f,.68f,.68f,.68f,.68f,.68f,.68f,1,1};
    static readonly float[] clZero={.22f,.34f,.54f,.66f,.80f,.87f,.92f,1.00f,1.14f,1.26f};
    static readonly float[] clMax={1.59f,1.71f,1.89f,2.02f,2.17f,2.24f,2.31f,2.38f,2.60f,2.72f};
    static readonly float[] flapDrag={0,.004f,.008f,.013f,.021f,.026f,.029f,.040f,.062f,.087f};
    static readonly int[] vfe={0,260,240,230,220,215,215,210,190,180};

    internal static float Z(float station)=>Datum-station;
    internal static float Station(float z)=>Datum-z;
    internal static float ChangeBarrel(float station,float first,float forward,float aft,float last,float plug,float total)
    {
        if(station<=first)return station;
        if(station<forward)return station+plug*(station-first)/(forward-first);
        if(station<=aft)return station+plug;
        if(station<last)return station+plug+(total-plug)*(station-aft)/(last-aft);
        return station+total;
    }

    internal static int Side(int i)=>i==0||i==1||i==4||i==5?-1:1;
    internal static float Entry(int i)=>i==0||i==2?6.30f:i==4||i==6?18.36f:i==5||i==7?35.43f:49.66f;
    internal static float Sill(int i)=>i==1||i==3?Floor+.139f:Floor+.035f;
    static float Unit(float v)=>Math.Max(0,Math.Min(1,v));
    static float Sample(float[] curve,float flap)
    {
        float x=LastFlap*Unit(flap);
        int lower=Math.Min(LastFlap-1,(int)x);
        return curve[lower]+(x-lower)*(curve[lower+1]-curve[lower]);
    }
    internal static float Target(int detent)=>Math.Max(0,Math.Min(LastFlap,detent))/(float)LastFlap;
    internal static float FlapTarget(int detent,float position,float cas,float altitude)
    {
        if(detent==0||position<=.0001f&&(cas>260||altitude>6096))return 0;
        while(detent>1&&cas>vfe[detent])detent--;
        return Target(detent);
    }
    internal static float Trailing(float flap)=>Sample(degrees,flap);
    internal static float Leading(float flap)=>Sample(slats,flap);
    internal static float MaxLift(float flap)=>Sample(clMax,flap);
    internal static float Trim(float lift,float flap)=>(lift-Sample(clZero,flap))/5.46f;
    internal static float Stall(float flap)=>Trim(MaxLift(flap),flap);
    internal static int Vfe(float flap)=>vfe[Math.Max(0,Math.Min(LastFlap,(int)Math.Ceiling(LastFlap*Unit(flap)-.00001f)))];
    internal static string Limit(float cas,float mach,float gear,float flap)
    {
        if(gear>.001f&&(cas>270||mach>.82f))return gear<.999f?"GEAR VLO":"GEAR VLE";
        int placard=Vfe(flap);
        if(placard>0&&cas>placard)return "FLAP VFE";
        return cas>Vmo||mach>Mmo?"OVERSPEED":null;
    }
    internal static float Spoiler(float lever,float roll,int side,bool ground)=>
        Math.Max(Unit(lever)*(ground?1:.68f),.76f*Unit((roll*side-.038f)/.962f));
    internal static float Lift(float alpha,float flap,float spoil)
    {
        float lift=Sample(clZero,flap)+5.46f*alpha;
        float limit=lift>=0?MaxLift(flap):1.19f;
        return Math.Max(-limit,Math.Min(limit,lift))*(1-.65f*Unit(spoil))/(1+1.07f*Math.Max(0,Math.Abs(lift)-limit));
    }
    internal static float Drag(float lift,float flap,float spoiler,float gear,float alpha,float mach)
    {
        float wave=Math.Max(0,mach-.826f);
        return BodyDrag+Area*lift*lift/((float)Math.PI*.858f*Span*Span)+Sample(flapDrag,flap)+
            .123f*Unit(spoiler)+.031f*Unit(gear)+.39f*alpha*alpha+2.08f*wave*wave;
    }
    internal static float Thrust(float rpm,float rho,float mach)=>
        EngineRating*rpm*rpm*(float)Math.Pow(Unit(rho/1.225f),.76f)*(1-.231f*Unit(mach));
    internal static double Fuel(float thrust,float mach,float dt)=>thrust<=0||dt<=0?0:thrust*(.0082+.00612*Unit(mach))*dt/5;
    internal static float Suspension(float share,float compression,float rate,float dryMass=Dry,float rampMass=Ramp)
    {
        if(share<=0||compression<=0)return 0;
        float dry=dryMass*9.81f,ramp=rampMass*9.81f;
        float spring=compression<.112f?dry*compression/.112f:dry+(ramp-dry)*(compression-.112f)/.191f;
        float beyond=Math.Max(0,compression-.303f);
        return share*Math.Max(0,Math.Min(3.72f*ramp,spring+10200*beyond+26200*beyond*beyond-1010*rate));
    }
    internal static float NoseSteer(float input,float speed)
    {
        float taxi=Unit(1-Math.Max(0,speed-5)/21);
        return input*(7+63*taxi*taxi)/(1+Math.Max(0,speed-25)*.046f);
    }
}
