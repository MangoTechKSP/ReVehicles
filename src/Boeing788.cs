using System;

// D6-58333 Rev P geometry. Keep the family nose datum so the flight
// deck and nose gear retain their locations when the body plugs change.
internal static class Boeing788
{
    internal const float Length=56.72f,Height=16.92f,Ground=-4.69f;
    internal const float Dry=119.975f,Ramp=228.383f,Takeoff=227.930f,Landing=172.365f,ZeroFuel=161.025f;
    internal const double FuelUnits=101343d/5d;
    internal const float NoseShare=.102f,MainStation=28.19f,MainZ=Boeing789.Datum-MainStation;
    internal const float Center=NoseShare*Boeing789.NoseZ+(1-NoseShare)*MainZ;
    internal const float EngineStation=17.76f,EngineX=9.73f,EngineY=-2.09f;
    internal const float EngineRating=69800*.00444822161526f,BodyDrag=.01785f;
    internal const float MainRadius=.635f,MainHalfWidth=.254f,MainHalfWheels=.6477f,Axle=.73025f;

    internal static float Entry(int index)=>index==0||index==2?6.30f:index==4||index==6?15.32f:
        index==5||index==7?32.39f:43.56f;

    // Reinsert the removed plugs when sampling the common pressure-shell sections.
    // The flight deck, wing span and tail chord retain their own dimensions.
    internal static float ShellTemplate(float station)=>ChangeBarrel(station,7.92f,15.32f,34.01f-3.04f,43.56f,3.04f,6.10f);
    internal static float ShellStation(float station)=>ChangeBarrel(station,7.92f,18.36f,34.01f,49.66f,-3.04f,-6.10f);
    static float ChangeBarrel(float station,float first,float forward,float aft,float last,float plug,float total)
    {
        if(station<=first)return station;
        if(station<forward)return station+plug*(station-first)/(forward-first);
        if(station<=aft)return station+plug;
        if(station<last)return station+plug+(total-plug)*(station-aft)/(last-aft);
        return station+total;
    }

    internal static float Thrust(float rpm,float density,float mach)=>
        Boeing789.Thrust(rpm,density,mach)*(EngineRating/Boeing789.EngineRating);
    internal static float Drag(float lift,float flap,float spoiler,float gear,float alpha,float mach)=>
        Boeing789.Drag(lift,flap,spoiler,gear,alpha,mach)+BodyDrag-Boeing789.BodyDrag;
    internal static float Suspension(float share,float compression,float rate)=>
        Boeing789.Suspension(share,compression,rate,Dry,Ramp);
}
