using System;

// 737-400 passive skid. The FCTM tail contact attitude is 11.4 degrees
// with the main oleos extended. The station is estimated from the side
// elevation, with height set against the extended tyre datum at y=-3.40.
internal static class FourStrike
{
    internal const float Z=-10.39f, Y=-.7444622f;
    internal const float Travel=.125f, Yield=.019f, CrushTravel=.106f;

    static float Unit(float x)=>float.IsNaN(x)?0:Math.Max(0,Math.Min(1,x));
    internal static float Offset(float crush)=>CrushTravel*Unit(crush);
    internal static float Rest(float crush)=>Offset(crush)/Travel;

    // depth is penetration from the original shoe, in metres. Only the
    // elastic part returns after contact. The honeycomb records its peak
    // displacement, so repeated samples at rest cannot pump the cartridge.
    // Stiffness, damping and stroke are simulation estimates, not AMM limits.
    internal static float Force(float depth,float outwardSpeed,ref float crush,out float compression)
    {
        crush=Unit(crush);
        compression=Rest(crush);
        if(float.IsNaN(depth)||float.IsInfinity(depth)||float.IsNaN(outwardSpeed)||
            float.IsInfinity(outwardSpeed)||depth<=Offset(crush))return 0;
        crush=Math.Max(crush,depth>=Travel?1:Unit((depth-Yield)/CrushTravel));
        compression=Unit(depth/Travel);
        float spring=Math.Min(Yield,depth-Offset(crush));
        float stop=Math.Max(0,depth-Travel);
        // kN, with a progressive damper at the onset of contact. Never pull
        // the aeroplane into the ground on rebound.
        double force=7200d*spring+3500d*stop-65d*outwardSpeed*(spring/Yield);
        return (float)Math.Max(0,Math.Min(360,force));
    }
}
