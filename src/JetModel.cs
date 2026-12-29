using System;

internal static class JetModel
{
    // Engineering estimates for the prototype, not certified flight data.
    internal const float Area = 127f;
    internal static bool SafeDoor(bool landed, double speed, float spool, float throttle) =>
        landed && speed < 0.5 && spool < 0.02f && throttle < 0.01f;

    internal static float Lift(float alpha, float flap, float spoiler)
    {
        float demand = 0.26f + 5.1f * alpha + 1.08f * flap;
        float peak = demand >= 0 ? 1.53f + 0.94f * flap : 1.12f;
        float excess = Math.Max(0, Math.Abs(demand) - peak);
        return Math.Sign(demand) * Math.Min(peak, Math.Abs(demand))
            * (1 - 0.64f * spoiler) / (1 + 0.75f * excess);
    }

    internal static float Drag(float cl, float flap, float spoiler, float gear, float alpha) =>
        0.021f + 0.045f * cl * cl + 0.095f * flap * flap + 0.11f * spoiler
        + 0.019f * gear + 0.52f * (float)Math.Pow(Math.Sin(alpha), 2);

    internal static float Approach(float current, float target, float dt, float seconds)
    {
        float step = dt / seconds;
        return current + Math.Max(-step, Math.Min(step, target - current));
    }
}
