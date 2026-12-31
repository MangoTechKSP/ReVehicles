using System;

// Boeing D6-58327 H, sections 2.1.2, 2.2.1, 2.3.1, 2.7.1.
// Distances are in metres, masses in tonnes, thrust in kilonewtons.
// Static polar, tyre compliance and actuator rates are fitted to the game.
internal static class Boeing757
{
    internal const float Length=47.32f, Datum=Length/2, Span=41.07f, TipRoot=19.025f;
    internal const float Height=13.56f, Width=3.76f, Area=185.25f, BodyDrag=.0218f;
    internal const float Dry=59.363f, Ramp=116.119f, Takeoff=115.666f, Landing=95.254f, ZeroFuel=85.275f;
    internal const float Ground=-4.35f, Floor=-.46f;
    internal const double FuelUnits=34275d/5d;
    internal const float NoseStation=5.89f,MainStation=24.18f,MainTrack=7.32f;
    internal const float NoseZ=Datum-NoseStation,MainZ=Datum-MainStation,MainAxle=.5715f;
    internal const float EngineX=6.48f,EngineStation=16.61f,EngineY=-2.205f;
    internal const float EngineRating=37000*.00444822161526f;
    internal const float PressureSill=Floor+.042f;
    internal const float NoseShare=.105f;
    internal const float NoseWheelRadius=.3937f, MainWheelRadius=.508f;
    internal const float NoseWheelHalfTrack=.3048f,MainWheelHalfTrack=.4318f;
    internal const float NoseTyreHalfWidth=.1651f,MainTyreHalfWidth=.18415f;
    internal const float Center=NoseShare*NoseZ+(1-NoseShare)*MainZ;
    internal static readonly string[] Doors={"1L","4L","1R","4R","2L","3L","2R","3R"};
    internal static readonly string[] Flaps={"UP","1","5","15","20","25","30"};
    internal static float Z(float station)=>Datum-station;
    internal static float Station(float z)=>Datum-z;
    internal static float Entry(int index)
    {
        switch(index){
            case 0:return 5.05f;
            case 2:return 4.78f;
            case 1:case 3:return 38.23f;
            case 4:case 6:return 13.99f;
            default:return 31.08f; // Approximation read from the four-door drawing.
        }
    }
    internal static int Side(int index)=>index==0||index==1||index==4||index==5?-1:1;
    internal static float DoorWidth(int index)=>index==0||index==4||index==6?.84f:index==5||index==7?.61f:.76f;
    internal static float DoorHeight(int index)=>index==5||index==7?1.18f:index==2?1.65f:1.83f;

    static float Clip(float t)=>Math.Max(0,Math.Min(1,t));
    static float Sample(float[] values,float position){
        float index=Clip(position)*6;
        int i=Math.Min(5,(int)index);
        return values[i]+(values[i+1]-values[i])*(index-i);
    }
    // AMM 22-00-01 describes detents in lever units. In particular, UP and
    // 1 both keep the trailing edge stowed and 30 is the full landing angle.
    static readonly float[] flapDegrees={0,0,5,15,20,25,36};
    static readonly float[] flapTraverse={0,0,.51f,.70f,.80f,.88f,1};
    static readonly float[] slatTravel={0,.62f,.62f,.62f,.62f,1,1};
    static readonly float[] liftAtZero={.21f,.29f,.48f,.70f,.90f,1.06f,1.20f};
    static readonly float[] cleanToFull={1.50f,1.67f,1.82f,2.05f,2.25f,2.40f,2.52f};
    static readonly float[] flapDrag={0,.003f,.007f,.018f,.034f,.055f,.083f};

    internal static float Flap(float position)=>Sample(flapDegrees,position);
    internal static float Fowler(float position)=>Sample(flapTraverse,position);
    internal static float Slat(float position)=>Sample(slatTravel,position);
    internal static float Spoiler(float lever,float roll,int side,bool ground,bool groundOnly=false)
    {
        if(groundOnly)return ground?lever:0;
        float brake=lever*(ground?1:.72f);
        return Math.Max(brake,.71f*Clip(roll*side));
    }
    internal static float Trim(float lift,float flap)=>(lift-Sample(liftAtZero,flap))/5.33f;
    internal static float MaxLift(float flap)=>Sample(cleanToFull,flap);
    internal static float Stall(float flap)=>Trim(MaxLift(flap),flap);
    internal static float Lift(float alpha,float flap,float spoil)
    {
        float peak=alpha>=0?Sample(cleanToFull,flap):1.1f;
        float demand=Sample(liftAtZero,flap)+5.33f*alpha;
        return Math.Max(-peak,Math.Min(peak,demand))*(1-.70f*Clip(spoil))/(1+.81f*Math.Max(0,Math.Abs(demand)-peak));
    }
    internal static float Drag(float lift,float flap,float spoil,float gear,float alpha,float mach,bool stretched=false)
    {
        float wave=Math.Max(0,mach-.793f);
        return (stretched?Boeing757Long.BodyDrag:BodyDrag)+Area*lift*lift/((float)Math.PI*.815f*Span*Span)+
            Sample(flapDrag,flap)+.13f*Clip(spoil)+.025f*Clip(gear)+.46f*alpha*alpha+1.48f*wave*wave;
    }

    internal const float Vmo=350f,Mmo=.86f;
    static readonly int[] limits={0,240,220,210,195,190,162};
    internal static int Vfe(float flap)=>limits[Math.Max(0,Math.Min(6,(int)Math.Ceiling(Clip(flap)*6-.00001f)))];

    internal static float Thrust(float spool,float rho,float mach,bool stretched=false)
    {
        float lapse=(float)Math.Pow(Clip(rho/1.225f),.899f);
        return (stretched?Boeing757Long.EngineRating:EngineRating)*spool*spool*lapse*(1-.256f*Clip(mach));
    }

    internal static double Fuel(float thrust,float mach,float dt)
    {
        if(thrust<=0||dt<=0)return 0;
        return thrust*(.0118+.006f*Clip(mach))*dt/5;
    }

    internal static string Limit(float cas,float mach,float gear,float flap)
    {
        if(gear>.001f&&(cas>270||mach>.82f))return gear<.999f?"GEAR VLO":"GEAR VLE";
        int vfe=Vfe(flap);
        if(vfe>0&&cas>vfe)return "FLAP VFE";
        return cas>Vmo||mach>Mmo?"OVERSPEED":null;
    }

    internal static float Suspension(float share,float compression,float rate,bool stretched=false)
    {
        if(share<=0||compression<=0)return 0;
        float dry=stretched?Boeing757Long.Dry:Dry,ramp=stretched?Boeing757Long.Ramp:Ramp;
        float light=dry*9.81f;
        float force=compression<.11f?light*compression/.11f:
            light+(ramp-dry)*9.81f/.18f*(compression-.11f);
        float stop=Math.Max(0,compression-.29f);
        return share*Math.Max(0,Math.Min(3.6f*ramp*9.81f,force+stop*(5200+11000*stop)-560*rate));
    }
}
