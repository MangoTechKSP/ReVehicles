using System;

// Boeing D6-58327 H, figures 2.2.2, 2.3.2 and 2.7.1. The plugs sit
// between door 2 and the wing and between the main gear and door 4.
internal static class Boeing757Long
{
    internal const float Length=54.43f, Datum=Length*.5f, Span=41.02f, Height=13.56f;
    internal const float FrontPlug=4.06f, RearPlug=Length-Boeing757.Length-FrontPlug;
    internal const float WingShift=Datum-Boeing757.Datum-FrontPlug;
    internal const float NoseShift=Datum-Boeing757.Datum;
    internal const float TailShift=Datum-Boeing757.Datum-FrontPlug-RearPlug;
    internal const float Dry=64.319f, Ramp=122.923f, Takeoff=122.449f, Landing=101.604f, ZeroFuel=95.254f;
    internal const float BodyDrag=.0241f;
    internal const double FuelUnits=34925d/5d;
    internal const float EngineX=6.50f,EngineStation=20.68f,EngineY=-2.115f,EngineRating=42600*.00444822161526f;
    internal const float NoseZ=Datum-5.89f,MainZ=Datum-(5.89f+22.35f);
    internal const float Center=Boeing757.NoseShare*NoseZ+(1-Boeing757.NoseShare)*MainZ;
    internal const float DeckWall=Boeing757Seats.DeckWall+NoseShift, PilotZ=Boeing757Seats.PilotZ+NoseShift;
    internal const float AftWall=46.56f;
    internal const float SkidStation=47.25f, SkidGroundClearance=2.79f;
    internal static readonly string[] Doors={"1L","4L","1R","4R","2L","3L","2R","3R","OW1L","OW2L","OW1R","OW2R"};
    internal static float Z(float station)=>Datum-station;

    // The skin profiles are keyed to the -200 tooling. Preserve the nose,
    // tail and constant cabin section by mapping only the two plugs.
    internal static float StationFromBase(float station)
    {
        if(station<14.62f)return station;
        if(station<16.04f)return station+FrontPlug*(station-14.62f)/1.42f;
        if(station<31.54f)return station+FrontPlug;
        if(station<35.21f)return station+FrontPlug+RearPlug*(station-31.54f)/3.67f;
        return station+FrontPlug+RearPlug;
    }
    internal static float BaseStation(float station)
    {
        if(station<14.62f)return station;
        if(station<16.04f+FrontPlug)return 14.62f+(station-14.62f)*1.42f/(1.42f+FrontPlug);
        if(station<31.54f+FrontPlug)return station-FrontPlug;
        if(station<35.21f+FrontPlug+RearPlug)
            return 31.54f+(station-31.54f-FrontPlug)*3.67f/(3.67f+RearPlug);
        return station-FrontPlug-RearPlug;
    }

    internal static float Entry(int index)
    {
        switch(index){
            case 1:case 3:return 45.34f;
            case 5:case 7:return 35.99f;
            case 8:case 10:return 24.75f;
            case 9:case 11:return 25.72f;
            default:return Boeing757.Entry(index);
        }
    }
    internal static int Side(int index)=>index<8?Boeing757.Side(index):index<10?-1:1;
    internal static float DoorWidth(int index)=>index<8?Boeing757.DoorWidth(index):.506f;
    internal static float DoorHeight(int index)=>index<8?Boeing757.DoorHeight(index):.916f;
    internal static float Sill(int index)=>index<8?Boeing757.PressureSill:.245f;
}
