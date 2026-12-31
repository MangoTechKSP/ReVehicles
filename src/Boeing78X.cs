using System;

// GEnx-powered United 787-10, 560,000 lb option. D6-58333 Rev P.
internal static class Boeing78X
{
    internal const float Length=68.30f,Height=17.02f;
    internal const float Dry=135.55f,Ramp=254.692f,Takeoff=254.011f,Landing=201.848f,ZeroFuel=192.776f;
    internal const float NoseShare=.103f,MainStation=34.29f,MainZ=Boeing789.Datum-MainStation;
    internal const float Center=NoseShare*Boeing789.NoseZ+(1-NoseShare)*MainZ;
    internal const float EngineStation=23.85f,EngineX=9.71f,EngineRating=76100*.00444822161526f;
    internal const float BodyDrag=.01986f,TakeoffTilt=22.4f,StowTilt=-12.2f;

    internal static float Entry(int index)=>index==0||index==2?6.30f:index==4||index==6?21.41f:
        index==5||index==7?38.48f:55.14f;

    internal static float ShellTemplate(float station)=>
        Boeing789.ChangeBarrel(station,7.92f,21.41f,38.48f,55.14f,-3.05f,-5.48f);
    internal static float ShellStation(float station)=>
        Boeing789.ChangeBarrel(station,7.92f,18.36f,35.43f,49.66f,3.05f,5.48f);

    internal static bool RotationLock(bool ground,bool gearDown,bool ready,bool braking,float forward,float throttle)=>
        ground&&gearDown&&ready&&!braking&&forward>=60f&&throttle>=.74f;

    internal static float AdvanceTilt(float current,bool gearDown,bool grounded,bool locked,float pitch,float dt)
    {
        float target=gearDown?(grounded?(locked?TakeoffTilt*Math.Max(0,Math.Min(1,(pitch-1.5f)/7.8f)):0):TakeoffTilt):0;
        float limit=Math.Max(0,dt)*(locked?31f:46f);
        return current+Math.Max(-limit,Math.Min(limit,target-current));
    }

    internal static void AxleOffsets(float tilt,out float longitudinal,out float vertical)
    {
        double angle=tilt*Math.PI/180;
        longitudinal=Boeing789.Axle*(float)Math.Cos(angle);
        vertical=Boeing789.Axle*(float)Math.Sin(angle);
    }

    internal static float Thrust(float rpm,float density,float mach)=>
        Boeing789.Thrust(rpm,density,mach)*(EngineRating/Boeing789.EngineRating);
    internal static float Drag(float lift,float flap,float spoiler,float gear,float alpha,float mach)=>
        Boeing789.Drag(lift,flap,spoiler,gear,alpha,mach)+BodyDrag-Boeing789.BodyDrag;
    internal static float Suspension(float share,float compression,float rate)=>
        Boeing789.Suspension(share,compression,rate,Dry,Ramp);
}
