using System;

internal static class ModelTests
{
    static void Check(bool ok, string name)
    {
        if (!ok) throw new InvalidOperationException(name);
    }
    static void Main()
    {
        Check(JetModel.SafeDoor(true, 0, 0, 0), "parked");
        Check(!JetModel.SafeDoor(false, 0, 0, 0), "airborne");
        Check(!JetModel.SafeDoor(true, .5, 0, 0), "taxi");
        Check(!JetModel.SafeDoor(true, 0, .5f, 0), "running");
        Check(!JetModel.SafeDoor(true, 0, 0, .5f), "throttle applied");
        Check(JetModel.Lift(.45f, 0, 0) < JetModel.Lift(.25f, 0, 0), "stall");
        Check(JetModel.Lift(0, 1, 0) > JetModel.Lift(0, 0, 0), "flap lift");
        Check(JetModel.Lift(0, 0, 1) < JetModel.Lift(0, 0, 0), "spoiler dump");
        for (int i = -315; i <= 315; i++)
        for (int f = 0; f <= 10; f++)
        {
            float cl = JetModel.Lift(i * .01f, f * .1f, 0);
            Check(Math.Abs(cl) <= 2.48f, "lift envelope");
            Check(JetModel.Drag(cl, f * .1f, 0, 0, i * .01f) > 0, "positive drag");
        }
        float position = 0;
        for (int i = 0; i < 100; i++) position = JetModel.Approach(position, 1, .02f, 4);
        Check(Math.Abs(position - .5f) < .001, "actuator rate");
        Check(JetModel.Approach(position, 0, 12, 4) == 0, "actuator stop");
        Console.WriteLine("PASS: door interlocks, 6941 polar samples, stall, devices, actuator travel");
    }
}
