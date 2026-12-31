using System;

// 747-8 passenger geometry. Station is measured aft from the radome.
// Boeing D6-58326-3 Rev E, figures 2.2.2 and 2.7.1 and table 2.1.2.
internal static class Intercontinental
{
    internal const float Length = 76.25f;
    internal const float Span = 68.40f;
    internal const float Area = 554f;
    internal const float MaxMach = .90f;
    const float NoseShare=.07f, MainShare=(1-NoseShare)*.25f;
    internal const float Center=JumboSeats.Nose-(NoseShare*NoseAxle+2*MainShare*(WingAxle+BodyAxle));
    internal static float GearZ(int index)=>JumboSeats.Nose-(index==0?NoseAxle:index<=2?WingAxle:BodyAxle);
    internal static float GearX(int index)
    {
        if(index==0)return 0;
        return (index%2==0?1:-1)*(index<=2?WingAxleTrack:BodyAxleTrack)*.5f;
    }
    internal const float EmptyMass = 220.128f;
    internal const float RampMass = 449.056f;
    internal const float TakeoffMass = 447.695f;
    internal const float LandingMass = 312.071f;
    internal const float ZeroFuelMass = 295.288f;
    internal const double FuelUnits = 238609d * .785d / 5d;
    internal const float NoseAxle = 7.74f;
    internal const float WingAxle = NoseAxle + 29.66f;
    internal const float BodyAxle = WingAxle + 3.07f;
    internal const float WingAxleTrack = 10.99f;
    internal const float BodyAxleTrack = 3.83f;
    internal const float InnerEngineX = 11.93f;
    internal const float OuterEngineX = 21.18f;
    internal const float InnerIntake = 27.25f;
    internal const float OuterIntake = 35.86f;
    internal const float FanRadius = 104.7f * .0254f / 2f;
    internal const int FanBlades = 18;
    internal const float Thrust = 4f * 66500f * .00444822161526f;

    // Register the common shell and cabin tooling onto measured entry stations.
    // Interpolation between those stations is a modelling approximation.
    static readonly float[] Reference = { 9.50f, 18.80f, 30.61f, 40.74f, 55.14f, 70.67f };
    static readonly float[] Passenger = { 9.50f, 22.90f, 34.70f, 46.30f, 60.80f, Length };
    static float Map(float station, float[] reference, float[] sample)
    {
        if (station <= reference[0]) return station;
        for (int i = 1; i < reference.Length; i++) {
            if (station <= reference[i]) {
                float step = (station - reference[i - 1]) / (reference[i] - reference[i - 1]);
                return sample[i - 1] + (sample[i] - sample[i - 1]) * step;
            }
        }
        return station + sample[sample.Length - 1] - reference[reference.Length - 1];
    }

    internal static float Station(float reference) => Map(reference, Reference, Passenger);
    internal static float ReferenceStation(float station) => Map(station, Passenger, Reference);
    internal static float Door(int index) => Passenger[index];
    internal static float EngineSpan(int index) => (index < 2 ? -1f : 1f) *
        (index == 0 || index == 3 ? OuterEngineX : InnerEngineX);
}
