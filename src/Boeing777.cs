using System;

// Boeing D6-58329-2 Rev G, 777-300ER. Coordinates use the fuselage
// midpoint and the geometric main truck center as published references.
internal static class Boeing777
{
    // Lower bits record the two guard positions. Upper bits isolate the
    // respective centre and right stabilizer trim channels.
    internal static int NormalizeStab(int mask)=>(mask&15)|((mask>>2)&3);
    internal static int SetStab(int mask,int side,bool forward)
    {
        mask=NormalizeStab(mask);
        if(side<0||side>1)return mask;
        int cover=1<<side,cut=cover<<2;
        if(forward)return mask|((mask&cover)==0?cover:cut);
        return mask&~((mask&cut)!=0?cut:cover);
    }
    internal static bool TrimAvailable(int mask)=>(mask&12)!=12;
    internal const float Length=73.86f,Datum=Length*.5f,Span=64.80f,Height=18.54f,Width=6.20f,Area=436.8f;
    internal const float Dry=167.829f,Ramp=352.441f,Takeoff=351.534f,Landing=251.290f,ZeroFuel=237.682f;
    internal const double FuelUnits=145570d/5d;
    internal const float Ground=-5.52f,Floor=-.55f,NoseShare=.095f;
    internal const float NoseStation=5.89f,MainStation=37.11f,NoseZ=Datum-NoseStation,MainZ=Datum-MainStation;
    internal const float Center=NoseShare*NoseZ+(1-NoseShare)*MainZ,MainTrack=10.97f;
    internal const float FrontAxle=1.45288f,AftAxle=1.4732f,MainHalfWheels=.6985f,NoseHalfWheels=.39116f;
    internal const float MainRadius=.6604f,NoseRadius=.5461f;
    internal const float EngineStation=25.76f,EngineX=9.61f,EngineY=-2.69f,FanRadius=128*.0254f*.5f;
    internal const float EngineRating=115540*.00444822161526f;
    internal const float BodyDrag=.0206f,Vmo=350,Mmo=.89f;
    internal const float DoorWidth=1.067f,DoorHeight=1.88f;
    internal static readonly string[] Doors={"1L","5L","1R","5R","2L","3L","4L","2R","3R","4R"};
    internal static readonly string[] Flaps={"UP","1","5","15","20","25","30"};
    internal static float Z(float station)=>Datum-station;
    internal static float Station(float z)=>Datum-z;
    internal static int Side(int i)=>i==0||i==1||i>=4&&i<=6?-1:1;
    internal static bool WingExit(int i)=>i==5||i==8;
    internal static float Entry(int i)
    {
        switch(i){
            case 0:case 2:return 6.74f;
            case 4:case 7:return 17.07f;
            case 5:case 8:return 32.92f;
            case 6:case 9:return 46.46f;
            default:return 59.67f;
        }
    }
    internal static float Sill(int i)=>i==1||i==3?-.37f:Floor+.038f;

    static float Unit(float x)=>Math.Max(0,Math.Min(1,x));
    static float Sample(float[] curve,float f)
    {
        float n=6*Unit(f);
        int i=Math.Min(5,(int)n);
        return curve[i]+(curve[i+1]-curve[i])*(n-i);
    }
    static readonly float[] degrees={0,0,5,15,20,25,30};
    static readonly float[] slats={0,.64f,.64f,.64f,.64f,1,1};
    static readonly float[] clZero={.24f,.35f,.56f,.73f,.89f,1.09f,1.26f};
    static readonly float[] clMax={1.59f,1.71f,1.89f,2.07f,2.29f,2.54f,2.72f};
    static readonly float[] flapDrag={0,.003f,.008f,.016f,.033f,.057f,.093f};
    static readonly int[] vfe={0,265,245,230,225,200,180};
    internal static float Trailing(float flap)=>Sample(degrees,flap);
    internal static float Leading(float flap)=>Sample(slats,flap);
    internal static float MaxLift(float flap)=>Sample(clMax,flap);
    internal static float Trim(float lift,float flap)=>(lift-Sample(clZero,flap))/5.48f;
    internal static float Stall(float flap)=>Trim(MaxLift(flap),flap);
    internal static float Lift(float alpha,float flap,float spoiler)
    {
        float demand=Sample(clZero,flap)+5.48f*alpha;
        float limit=demand>=0?MaxLift(flap):1.27f;
        return Math.Max(-limit,Math.Min(limit,demand))*(1-.68f*Unit(spoiler))/(1+.9f*Math.Max(0,Math.Abs(demand)-limit));
    }
    internal static float Drag(float lift,float flap,float spoiler,float gear,float alpha,float mach,bool shorter=false)
    {
        float transonic=Math.Max(0,mach-.811f);
        float span=shorter?Boeing772.Span:Span,area=shorter?Boeing772.Area:Area;
        return (shorter?Boeing772.BodyDrag:BodyDrag)+area*lift*lift/((float)Math.PI*.847f*span*span)+Sample(flapDrag,flap)+
            .128f*Unit(spoiler)+.034f*Unit(gear)+.44f*alpha*alpha+2.1f*transonic*transonic;
    }
    internal static int Vfe(float flap)=>vfe[Math.Max(0,Math.Min(6,(int)Math.Ceiling(6*Unit(flap)-.00001f)))];
    internal static float FlapTarget(int detent,float position,float cas,float altitude)
    {
        if(detent==0)return 0;
        if(position<=.0001f&&(cas>265||altitude>6096))return 0;
        while(detent>1&&cas>vfe[detent])detent--;
        return detent/6f;
    }
    internal static string Limit(float cas,float mach,float gear,float flap)
    {
        if(gear>.001f&&(cas>270||mach>.82f))return gear<.999f?"GEAR VLO":"GEAR VLE";
        int limit=Vfe(flap);
        if(limit>0&&cas>limit)return "FLAP VFE";
        return cas>Vmo||mach>Mmo?"OVERSPEED":null;
    }
    internal static float Spoiler(float lever,float roll,int side,bool ground)=>
        Math.Max(Unit(lever)*(ground?1:.72f),.73f*Unit((roll*side-.045f)/.955f));
    internal static float Thrust(float rpm,float rho,float mach)=>
        EngineRating*rpm*rpm*(float)Math.Pow(Unit(rho/1.225f),.81f)*(1-.24f*Unit(mach));
    internal static double Fuel(float thrust,float mach,float dt)=>thrust<=0||dt<=0?0:thrust*(.0084+.0068*Unit(mach))*dt/5;
    internal static float Suspension(float share,float compression,float rate,bool shorter=false)
    {
        if(share<=0||compression<=0)return 0;
        float dry=(shorter?Boeing772.Dry:Dry)*9.81f,ramp=(shorter?Boeing772.Ramp:Ramp)*9.81f;
        float spring=compression<.135f?dry*compression/.135f:dry+(ramp-dry)*(compression-.135f)/.205f;
        float beyond=Math.Max(0,compression-.34f);
        return share*Math.Max(0,Math.Min(3.6f*ramp,spring+11100*beyond+23200*beyond*beyond-1230*rate));
    }
    internal static float NoseSteer(float input,float speed)
    {
        float taxi=Unit(1-Math.Max(0,speed-5)/22);
        return input*(7+63*taxi*taxi)/(1+Math.Max(0,speed-24)*.045f);
    }
    internal static float RearSteer(float nose)=>-Math.Sign(nose)*6.5f*Unit((Math.Abs(nose)-13)/57);
}
