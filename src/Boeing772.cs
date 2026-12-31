using System;

// PW4090-powered 777-222ER, with the 658,000 lb ramp option.
// Keep the geometric main-truck datum common with the 777-300ER.
internal static class Boeing772
{
    internal const float Length=63.73f,Span=60.93f,Area=427.8f,Height=18.42f;
    internal const float ForePlug=5.34f,AftPlug=Boeing777.Length-Length-ForePlug,Datum=Boeing777.Datum-ForePlug;
    internal const float Dry=144.330f,Ramp=298.463f,Takeoff=297.557f,Landing=213.188f,ZeroFuel=199.581f;
    internal const double FuelUnits=137454d/5d;
    internal const float NoseZ=Datum-Boeing777.NoseStation,MainZ=Boeing777.MainZ;
    internal const float Center=Boeing777.NoseShare*NoseZ+(1-Boeing777.NoseShare)*MainZ;
    internal const float NoseRadius=.5334f,MainRadius=.635f,AftAxle=1.4732f;
    internal const float FanRadius=112*.0254f*.5f,EngineRating=90500*.00444822161526f;
    internal const float EngineStation=20.22f,EngineY=-2.79f,BodyDrag=.0187f;
    internal const float DeckWall=Boeing777Seats.DeckWall-ForePlug,PilotZ=Boeing777Seats.PilotZ-ForePlug;
    internal static readonly string[] Doors={"1L","4L","1R","4R","2L","3L","2R","3R"};

    const float ForeCut=13.25f,AftCut=49.35f;
    internal static float Reference(float d)=>d<ForeCut?d:d<AftCut-ForePlug?d+ForePlug:d+ForePlug+AftPlug;
    internal static float FromReference(float d)=>d-Math.Min(ForePlug,Math.Max(0,d-ForeCut))-
        Math.Min(AftPlug,Math.Max(0,d-AftCut));
    internal static float Z(float station)=>Datum-station;
    internal static float Station(float z)=>Datum-z;
    internal static int Side(int index)=>index==0||index==1||index==4||index==5?-1:1;
    internal static bool WingExit(int index)=>index==5||index==7;
    internal static float Entry(int index)=>index==0||index==2?6.75f:index==1||index==3?49.54f:
        index==4||index==6?17.07f:36.33f;
    internal static float Thrust(float rpm,float rho,float mach)=>
        EngineRating*rpm*rpm*(float)Math.Pow(Math.Max(0,Math.Min(1,rho/1.225f)),.80f)*(1-.257f*Math.Max(0,Math.Min(1,mach)));
    internal static double Fuel(float thrust,float mach,float dt)=>thrust<=0||dt<=0?0:
        thrust*(.0091+.0073*Math.Max(0,Math.Min(1,mach)))*dt/5;
    internal static float Epr(float spool)=>1+.48f*spool*spool;
}
