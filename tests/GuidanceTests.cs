#if RV_GUIDANCE_TESTS
using System;

internal static class GuidanceTests
{
    const float Deg = 57.29578f;
    static void Require(bool ok, string label)
    {
        if (!ok) throw new InvalidOperationException(label);
    }
    static RVGuidance.Sample Steady(float speed, float rho, float mass)
    {
        float cl = mass * 9.81f / JetModel.DynamicLoad(rho, speed);
        float alpha = (cl - .26f) / 5.1f;
        return new RVGuidance.Sample {
            Height = 2200, Clearance = 1900, Speed = speed, Density = rho, Heading = 355,
            Weight = mass * 9.81f, Powered = true, Alpha = alpha, Pitch = alpha * Deg,
            Mach = speed / 330, Gear = 0, Flap = 0
        };
    }
    // Point-mass longitudinal dynamics and coordinated turn. The roll and
    // pitch torques use the production aerodynamic model, with estimated
    // effective inertias. Not a substitute for testing the Unity rigidbody.
    static void Flight(float dt, float v, float density, float mass, int direction)
    {
        var s = Steady(v, density, mass);
        var ap = new RVGuidance();
        var cmd = new RVGuidance.Command { Throttle = .45f, Pitch = s.Alpha * .95f / .56f };
        ap.Engage(s, cmd);
        Require(ap.Active && ap.Speed == v && ap.Altitude == 2200 && ap.Heading == 355, "capture");
        ap.Alt(direction * 100);
        ap.Hdg(direction * 30);
        ap.Spd(direction * 5);
        float spool = .18f + .82f * cmd.Throttle;
        float surfacePitch=cmd.Pitch,surfaceRoll=0;
        float lastPitch = cmd.Pitch, lastRoll = 0, lastLever = cmd.Throttle;
        for (int i=0;i<145/dt;i++)
        {
            ap.Step(s,dt);
            Require(ap.Active, "unexpected disconnect: " + ap.Status);
            cmd = ap.Output;
            Require(Math.Abs(cmd.Roll-lastRoll) <= 1.701f*dt && Math.Abs(cmd.Pitch-lastPitch) <= 1.251f*dt
                && Math.Abs(cmd.Throttle-lastLever) <= .281f*dt, "slew rate");
            Require(cmd.Throttle >= 0 && cmd.Throttle <= 1 && Math.Abs(cmd.Pitch) <= .85f &&
                Math.Abs(cmd.Roll) <= .75f && Math.Abs(cmd.Yaw) <= .35f, "bounded commands");
            lastPitch = cmd.Pitch; lastRoll = cmd.Roll; lastLever = cmd.Throttle;
            float speed = (float)Math.Sqrt(s.Speed*s.Speed+s.Vertical*s.Vertical);
            float qS = JetModel.DynamicLoad(s.Density,speed);
            float axial = qS*(float)Math.Pow(Math.Cos(s.Alpha),2);
            float rate = 10/speed;
            surfaceRoll=JetModel.Approach(surfaceRoll,cmd.Roll,dt,.22f);
            surfacePitch=JetModel.Approach(surfacePitch,cmd.Pitch,dt,.21f);
            float l=JetModel.Spoiler(0,surfaceRoll,-1),r=JetModel.Spoiler(0,surfaceRoll,1);
            float mix=.8f*surfaceRoll+.2f*(r-l)/.49f;
            float cl = JetModel.Lift(s.Alpha,0,(l+r)*.5f);
            float drag = qS*JetModel.Drag(cl,0,(l+r)*.5f,0,s.Alpha);
            spool = JetModel.Approach(spool,.18f+.82f*cmd.Throttle,dt,6);
            float thrust = 260*spool*spool*density/1.225f;
            float path = (float)Math.Atan2(s.Vertical,s.Speed);
            float lift = axial*cl;
            float verticalLift = lift*(float)Math.Cos(s.Bank/Deg);
            s.RollRate -= dt*Deg*axial*JetModel.RollMoment(mix,-s.RollRate/Deg,rate)/(mass*14);
            s.PitchRate -= dt*Deg*axial*JetModel.PitchMoment(surfacePitch,s.Alpha,-s.PitchRate/Deg,rate)/(mass*80);
            s.Bank += s.RollRate*dt;
            s.Pitch += s.PitchRate*dt;
            s.Heading = RVGuidance.Wrap(s.Heading+dt*Deg*lift*(float)Math.Sin(s.Bank/Deg)/(mass*s.Speed));
            s.YawRate = Deg*9.81f*(float)Math.Sin(s.Bank/Deg)/s.Speed;
            s.Speed += dt*(thrust*(float)Math.Cos(s.Pitch/Deg)-drag*(float)Math.Cos(path)-verticalLift*(float)Math.Sin(path))/mass;
            s.Vertical += dt*((thrust*(float)Math.Sin(s.Pitch/Deg)+verticalLift*(float)Math.Cos(path)-drag*(float)Math.Sin(path))/mass-9.81f);
            s.Height += s.Vertical*dt;
            s.Clearance = s.Height-300;
            s.Mach = s.Speed/330;
            s.Alpha = s.Pitch/Deg-(float)Math.Atan2(s.Vertical,s.Speed);
        }
        Console.WriteLine("dt={0}, rho={1}, mass={2}, GS={3:F2}, ALT={4:F2}, HDG={5:F2}, VS={6:F2}",dt,density,mass,s.Speed,s.Height,s.Heading,s.Vertical);
        Require(Math.Abs(ap.Altitude-s.Height)<3 && Math.Abs(s.Vertical)<.35f, "altitude capture");
        Require(Math.Abs(ap.Speed-s.Speed)<1.0f, "speed capture");
        Require(Math.Abs(RVGuidance.HeadingError(ap.Heading,s.Heading))<.5f, "heading capture");
    }
    static void Main()
    {
        Require(RVGuidance.HeadingError(1,359)==2 && RVGuidance.HeadingError(359,1)==-2, "wrap");
        var ap = new RVGuidance();
        for (int i=0;i<12;i++)
        {
            var s=Steady(120,1,70);
            ap.Engage(s,new RVGuidance.Command());
            Require(ap.Active,"initial engage");
            switch(i)
            {
                case 0:s.Ground=true;break;
                case 1:s.Clearance=45;break;
                case 2:s.Alpha=JetModel.StallAngle(0);break;
                case 3:s.Bank=55;break;
                case 4:s.Mach=.87f;break;
                case 5:s.Powered=false;break;
                case 6:s.Override=true;break;
                case 7:s.Speed=42;break;
                case 8:s.Vertical=float.NaN;break;
                case 9:s.Spoilers=true;break;
                case 10:s.Density=0;break;
                case 11:s.Beta=.4f;break;
            }
            ap.Step(s,.02f);Require(!ap.Active,"fault "+i);
            ap.Engage(s,new RVGuidance.Command());Require(!ap.Active,"reengagement lockout "+i);
        }
        var nominal=Steady(120,1,70);
        ap.Engage(nominal, new RVGuidance.Command { Throttle = .58f });
        ap.Alt(float.NaN); ap.Hdg(float.PositiveInfinity); ap.Spd(float.NegativeInfinity);
        Require(ap.Altitude==2200 && ap.Heading==355 && ap.Speed==120,"reject invalid adjustments");
        ap.Hdg(725);ap.Alt(90000);ap.Spd(90000);
        Require(ap.Heading==0 && ap.Altitude==12500 && ap.Speed<=270,"upper setpoint limits");
        ap.Spd(-90000);ap.Alt(-90000);
        Require(ap.Speed>80 && ap.Altitude==45,"lower setpoint limits");
        ap.Step(nominal,0); Require(ap.Output.Throttle==.58f,"paused controls");
        ap.Disconnect("Manual"); Require(!ap.Active,"manual disconnect");
        foreach(float dt in new[]{.01f,.02f,.04f,.08f})
        foreach(int d in new[]{-1,1})
        {
            Flight(dt,115,1.15f,72,d);
            Flight(dt,150,.80f,63,d);
            Flight(dt,205,.50f,56,d);
        }
        Console.WriteLine("PASS 24 reduced-order trials and 12 disconnect cases");
    }
}
#endif
