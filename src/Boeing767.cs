using System;

// Boeing D6-58328 K and the 407,000 lb 767-332ER configuration.
// Distances are in metres, mass is in tonnes and thrust is in kN.
internal static class Boeing767
{
    internal const float Length=54.94f,Datum=Length*.5f,Width=5.03f,Height=15.85f;
    internal const float WingSpan=47.57f,Span=50.88f,TipRoot=WingSpan*.5f,Area=283.35f;
    internal const float Dry=90.010f,Ramp=185.519f,Takeoff=184.612f,Landing=145.149f,ZeroFuel=133.809f;
    internal const double FuelUnits=73377d/5d;
    internal const float Ground=-4.77f,Floor=-.45f,NoseShare=.095f;
    internal const float NoseStation=4.55f,MainStation=27.31f,NoseZ=Datum-NoseStation,MainZ=Datum-MainStation;
    internal const float Center=NoseShare*NoseZ+(1-NoseShare)*MainZ,MainTrack=9.30f;
    internal const float MainAxle=.7112f,MainWheelX=.5715f,NoseWheelX=.3175f;
    internal const float MainRadius=.5842f,NoseRadius=.4699f;
    internal const float EngineX=7.92f,EngineStation=18.54f,EngineY=-2.526f;
    internal const float FanRadius=93*.0254f*.5f,EngineRating=60030*.00444822161526f;
    internal const float BodyDrag=.0228f,ShortDrag=.0213f,Vmo=360f,Mmo=.86f;
    internal static readonly string[] Doors={"1L","2L","1R","2R","OW1L","OW2L","OW1R","OW2R"};
    internal static readonly string[] Flaps={"UP","1","5","15","20","25","30"};
    internal static float Z(float station)=>Datum-station;
    internal static float Station(float z)=>Datum-z;

    internal static float Entry(int i)
    {
        switch(i){
            case 0:case 2:return 5.70f;
            case 1:case 3:return 42.55f;
            case 4:case 6:return 22.17f;
            default:return 23.10f;
        }
    }
    internal static int Side(int i)=>i==0||i==1||i==4||i==5?-1:1;
    internal static float Sill(int i)=>i<4?Floor+.04f:.305f;
    internal static float DoorWidth(int i)=>i<4?1.067f:.508f;
    internal static float DoorHeight(int i)=>i<4?(Side(i)<0?1.88f:1.83f):.914f;

    static float Unit(float f)=>Math.Max(0,Math.Min(1,f));
    static float Sample(float[] curve,float f)
    {
        float travel=Unit(f)*6;
        int i=Math.Min(5,(int)travel);
        return curve[i]+(curve[i+1]-curve[i])*(travel-i);
    }
    static readonly float[] degrees={0,0,5,15,20,25,34};
    static readonly float[] slats={0,.65f,.65f,.65f,.65f,1,1};
    static readonly float[] lift0={.21f,.30f,.49f,.67f,.88f,1.06f,1.18f};
    static readonly float[] liftMax={1.52f,1.65f,1.82f,2.01f,2.22f,2.37f,2.54f};
    static readonly float[] flapDrag={0,.003f,.007f,.017f,.034f,.052f,.085f};
    static readonly int[] vfe={0,250,230,210,210,180,170};
    internal static float Trailing(float f)=>Sample(degrees,f);
    internal static float Leading(float f)=>Sample(slats,f);
    internal static float MaxLift(float f)=>Sample(liftMax,f);
    internal static float Trim(float lift,float f)=>(lift-Sample(lift0,f))/5.24f;
    internal static float Stall(float f)=>Trim(MaxLift(f),f);
    internal static float Lift(float alpha,float flap,float spoiler)
    {
        float demand=Sample(lift0,flap)+5.24f*alpha;
        float cap=demand>=0?MaxLift(flap):1.15f;
        return Math.Max(-cap,Math.Min(cap,demand))*(1-.69f*Unit(spoiler))/(1+.78f*Math.Max(0,Math.Abs(demand)-cap));
    }
    internal static float Drag(float lift,float flap,float spoiler,float gear,float alpha,float mach,bool shorter=false)
    {
        float wave=Math.Max(0,mach-.795f);
        return (shorter?ShortDrag:BodyDrag)+Area*lift*lift/((float)Math.PI*.83f*WingSpan*WingSpan)+Sample(flapDrag,flap)+
            .143f*Unit(spoiler)+.029f*Unit(gear)+.43f*alpha*alpha+1.61f*wave*wave;
    }
    internal static int Vfe(float f)=>vfe[Math.Max(0,Math.Min(6,(int)Math.Ceiling(6*Unit(f)-.00001f)))];
    internal static string Limit(float cas,float mach,float gear,float flap)
    {
        if(gear>.001f&&(cas>270||mach>.82f))return gear<.999f?"GEAR VLO":"GEAR VLE";
        int limit=Vfe(flap);
        if(limit>0&&cas>limit)return "FLAP VFE";
        return cas>Vmo||mach>Mmo?"OVERSPEED":null;
    }
    internal static bool AileronLocked(float cas,bool wasLocked)=>cas>=(wasLocked?270:280);
    internal static float SpeedBrakeLimit(float cas,float mass,float flap,bool ground)=>
        !ground&&flap<=.001f&&mass>154.2214f&&cas>320?.5f:1;
    internal static float Spoiler(float lever,float roll,int side,bool ground)
    {
        float brake=Unit(lever)*(ground?1:.71f);
        return Math.Max(brake,.74f*Unit((roll*side-.048f)/.952f));
    }

    internal static float Thrust(float rpm,float density,float mach,bool shorter=false)=>
        (shorter?Boeing767Short.EngineRating:EngineRating)*rpm*rpm*(float)Math.Pow(Unit(density/1.225f),.90f)*(1-.255f*Unit(mach));
    internal static double Fuel(float thrust,float mach,float dt)=>thrust<=0||dt<=0?0:thrust*(.0104+.0065*Unit(mach))*dt/5;
    internal static float Suspension(float share,float compression,float rate,bool shorter=false)
    {
        if(share<=0||compression<=0)return 0;
        float dry=shorter?Boeing767Short.Dry:Dry,ramp=shorter?Boeing767Short.Ramp:Ramp;
        float empty=dry*9.81f;
        float spring=compression<.12f?empty*compression/.12f:empty+(ramp-dry)*9.81f*(compression-.12f)/.205f;
        float beyond=Math.Max(0,compression-.325f);
        return share*Math.Max(0,Math.Min(3.6f*ramp*9.81f,spring+6400*beyond+15000*beyond*beyond-720*rate));
    }
}
