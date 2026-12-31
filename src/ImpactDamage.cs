using System;

internal static class ImpactDamage
{
    internal enum Region { Nose,ForwardShell,CentreShell,AftShell,Tail,PortRoot,PortOuter,StarboardRoot,StarboardOuter }
    internal const int Regions=9;

    internal static Region Locate(float x,float z,float nose,float tail,float span)
    {
        float station=(nose-z)/Math.Max(1,nose-tail),fraction=Math.Abs(x)/Math.Max(1,span);
        if(station>.79f)return Region.Tail;
        if(fraction>.125f&&station>.20f){
            if(x<0)return fraction>.53f?Region.PortOuter:Region.PortRoot;
            return fraction>.53f?Region.StarboardOuter:Region.StarboardRoot;
        }
        if(station<.18f)return Region.Nose;
        if(station<.39f)return Region.ForwardShell;
        return station>.63f?Region.AftShell:Region.CentreShell;
    }

    internal static float Impact(float perpendicular,float tangential,float acceleration,float tolerance,bool gear)
    {
        if(float.IsNaN(perpendicular+tangential+acceleration+tolerance)||
           float.IsInfinity(perpendicular+tangential+acceleration+tolerance))return 0;
        float floor=gear?3.65f:Math.Max(4.8f,tolerance*.55f);
        float speed=Math.Max(perpendicular,acceleration*.77f)+
            Math.Min(Math.Max(0,perpendicular)*.53f,Math.Max(0,tangential)*.092f);
        if(speed<=floor)return 0;
        float excess=(speed-floor)/Math.Max(4,gear?tolerance*.77f:tolerance);
        return Math.Min(1.24f,excess*(.53f+.48f*excess));
    }

    internal static bool Fails(Region region,float localDamage,float hullDamage)
    {
        bool hull=region<=Region.Tail;
        return hullDamage>=1||localDamage>=(hull?.93f:1.08f);
    }

    internal static float Remaining(float damage)=>Math.Max(.35f,1-Math.Min(.65f,Math.Max(0,damage)*.51f));
}
