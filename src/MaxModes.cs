using System;

// One physical MCP and two EFIS stations. Flight logic lives on the part,
// independently of whether the high detail cockpit is currently instantiated.
internal enum MaxKey
{
    CourseL, Speed, Heading, Altitude, Vertical, CourseR,
    Arm, FdL, FdR, Bar, CmdA, CmdB, SelectHeading, HoldAlt, SelectSpeed, Vs, Change,
    MinL, MapL, RangeL, BaroL, MinR, MapR, RangeR, BaroR,
    VectorL, MetricL, PosL, DataL, VectorR, MetricR, PosR, DataR,
    Count
}

internal sealed class MaxModes
{
    internal const float Feet=3.28084f;
    internal bool Arm=true, Block, Right, FdLeft, FdRight, VerticalMode;
    internal int CourseL=360, CourseR=360, Vertical;
    internal int Heading=-1, Altitude=-1, Knots=-1, Mach=-1;
    internal bool GroundMode,RateLimited,SpeedLimited;
    internal int GroundKnots;
    internal bool Director=>FdLeft||FdRight;
    internal static bool Dial(MaxKey key)=>key>=MaxKey.CourseL&&key<=MaxKey.CourseR||
        key>=MaxKey.MinL&&key<=MaxKey.BaroR;
    static int Circle(int a)=>((a%360)+360)%360;
    static int Limit(int v,int lo,int hi)=>Math.Min(hi,Math.Max(lo,v));
    static int Whole(float f)=>float.IsNaN(f)||float.IsInfinity(f)?0:(int)Math.Round(f);
    internal void Tune(MaxKey key,int sign,float course,float feet,float cas,float mach)
    {
        int d=sign<0?-1:1;
        switch(key){
            case MaxKey.CourseL:CourseL=Circle(CourseL-1+d)+1;break;
            case MaxKey.CourseR:CourseR=Circle(CourseR-1+d)+1;break;
            case MaxKey.Heading:Heading=Circle((Heading<0?Whole(course):Heading)+d);break;
            case MaxKey.Altitude:
                Altitude=Limit((Altitude<0?Whole(feet/100)*100:Altitude)+100*d,200,41000);break;
            case MaxKey.Vertical:
                int step=Math.Abs(Vertical)<1000||Math.Abs(Vertical)==1000&&Vertical*d<0?50:100;
                Vertical=Limit(Vertical+d*step,-7900,6000);
                break;
            case MaxKey.Speed:
                GroundMode=false;
                if(Mach>=0)Mach=Limit(Mach+d,40,82);
                else Knots=Limit((Knots>=0?Knots:Math.Max(100,Whole(cas)))+d,100,340);
                break;
            case MaxKey.Change:
                if(!(cas>1&&mach>.01f)||float.IsInfinity(cas+mach))break;
                GroundMode=false;
                if(Mach<0){
                    Mach=Limit(Whole(100*mach*(Knots<0?cas:Knots)/cas),40,82);
                    Knots=-1;
                }else{
                    Knots=Limit(Whole(cas*Mach/(100*mach)),100,340);
                    Mach=-1;
                }
                break;
        }
    }
    internal void CaptureMissing(float height,float course,float cas)
    {
        GroundMode=false;
        if(Altitude<0)Altitude=Limit(Whole(height*Feet),148,41010);
        if(Heading<0)Heading=Circle(Whole(course));
        if(Knots<0&&Mach<0)Knots=Limit(Whole(cas),100,340);
    }
    internal void ResetSelections()
    {
        Altitude=Heading=Knots=Mach=-1;
        GroundMode=RateLimited=SpeedLimited=VerticalMode=false;
    }
    internal void CaptureAltitude(float height)
    {
        Altitude=Limit(Whole(height*Feet),148,41010);
        VerticalMode=false;
    }
    internal float Climb(float error,float nominal)
    {
        if(!VerticalMode)return nominal;
        // Stop short of the selected altitude with the usual capture law.
        // Never follow a wheel selection through the target or away from it.
        if(Math.Abs(error)<3){VerticalMode=false;return nominal;}
        if(nominal*error<=0)return nominal;
        if(Vertical*error<=0)return 0;
        return Math.Sign(error)*Math.Min(Math.Abs(nominal),Math.Abs(Vertical)/196.8504f);
    }
}
