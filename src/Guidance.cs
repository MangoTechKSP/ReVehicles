using System;
#if !RV_GUIDANCE_TESTS
using UnityEngine;
#endif

// Heading and horizontal ground speed targets, air-relative control envelope. All angles are degrees except alpha/beta.
// Keep the guidance law independent of Unity so the same code can be flown
// against a deterministic reduced-order plant in the test suite.
internal sealed class RVGuidance
{
    internal struct Sample
    {
        internal float Height, Clearance, Heading, Speed, Vertical, Pitch, Bank;
        internal float Alpha, Beta, PitchRate, RollRate, YawRate;
        // Positive along-wind is a tailwind. The horizontal crosswind
        // changes the norm of the ground velocity even at zero sideslip.
        internal float AirSpeed, AxialSpeed, AlongWind, CrossWind, UpWind;
        internal float Density, Weight, Flap, Gear, Mach;
        internal Airliner Type;
        internal bool Ground, Powered, Override, Spoilers;
    }
    internal struct Command
    {
        internal float Pitch, Roll, Yaw, Throttle;
    }
    const float Deg = 57.29578f;
    internal int RateLimit388 {get;private set;}
    internal void LimitClimb388(int feetPerMinute){
        RateLimit388=Active?Math.Max(0,Math.Min(1700,feetPerMinute)):0;
    }
    internal bool Active { get; private set; }
    internal float Altitude { get; private set; }
    internal float Heading { get; private set; }
    internal float Speed { get; private set; }
    internal string Status { get; private set; } = "Manual";
    internal Command Output { get; private set; }
    internal float BankCue {get;private set;}
    internal float PathCue {get;private set;}
    float throttleIntegral, heightIntegral,altitudeLimit;
    float floorSpeed, ceilingSpeed, safeAxial, requestedSpeed;
    internal static bool OverrideInput(float pitch, float roll, float yaw, float lever,
        float handPitch=0, float handRoll=0)
    {
        // Check each pilot input before adding the spring-loaded grip to
        // the stock axes. Opposing inputs must never mask an override.
        float sum = pitch + roll + yaw + lever + handPitch + handRoll;
        return float.IsNaN(sum) || float.IsInfinity(sum) ||
            Math.Abs(pitch) > .4f || Math.Abs(roll) > .4f || Math.Abs(yaw) > .4f ||
            Math.Abs(handPitch) > .4f || Math.Abs(handRoll) > .4f;
    }

    // The target is a heading, not a ground track. For a coordinated
    // turn, add the local wind triangle before clamping ground speed.
    static float GroundSpeed(float horizontalAirSpeed, Sample s)
    {
        float along = Math.Max(0, horizontalAirSpeed + s.AlongWind);
        return (float)Math.Sqrt(along * along + s.CrossWind * s.CrossWind);
    }

    // Invert JetModel.CalibratedKnots using the measured local sound speed
    // and density. CAS limits constrain airspeed before applying the wind
    // triangle to the ground-speed selection. Retain a small tracking margin.
    static float CertifiedCeiling(Sample s)
    {
        if(s.Type==Airliner.Concorde){
            float localSound=s.AirSpeed/s.Mach,cap=s.Gear>.001f?250:ConcordeSystems.Vmo(s.Height);
            float lo=0,hi=s.Gear>.001f?.89f:ConcordeSystems.Mmo-.013f;
            for(int i=0;i<20;i++){
                float trial=(lo+hi)*.5f;
                if(ConcordeSystems.Calibrated(localSound*trial,s.Density,trial)<cap-6)lo=trial;
                else hi=trial;
            }
            return localSound*lo;
        }
        bool b757=JetModel.Is757(s.Type),b767=JetModel.Is767(s.Type),b777=JetModel.Is777(s.Type),dreamliner=JetModel.Is787(s.Type),a333=s.Type==Airliner.A333,a388=s.Type==Airliner.A388;
        float cas=a388?Airbus380.Vmo:a333?Airbus333.Vmo:dreamliner?Boeing789.Vmo:b777?Boeing777.Vmo:b767?Boeing767.Vmo:b757?Boeing757.Vmo:JumboModel.Vmo;
        float mach=a388?Airbus380.Mmo:a333?Airbus333.Mmo:dreamliner?Boeing789.Mmo:b777?Boeing777.Mmo:b767?Boeing767.Mmo:b757?Boeing757.Mmo:s.Type==Airliner.B748?Intercontinental.MaxMach:JumboModel.Mmo;
        if(s.Gear>.001f){
            cas=a333||a388?250:dreamliner||b777||b767||b757||s.Gear<.999f?270:320;
            mach=a333||a388?.55f:.82f;
        }
        int vfe=a388?Airbus380.Vfe(s.Flap):a333?Airbus333.Vfe(s.Flap):dreamliner?Boeing789.Vfe(s.Flap):b777?Boeing777.Vfe(s.Flap):b767?Boeing767.Vfe(s.Flap):b757?Boeing757.Vfe(s.Flap):JumboModel.Vfe(s.Flap);
        if(vfe>0)cas=Math.Min(cas,vfe);
        double sound=s.AirSpeed/s.Mach;
        double a=sound*1.9438445/661.4788;
        double ratio=(cas-6)/661.4788;
        double impact=Math.Pow(1+.2*ratio*ratio,3.5)-1;
        double m=Math.Sqrt(5*(Math.Pow(1+impact/(a*a*s.Density/1.225),2.0/7)-1));
        return (float)(sound*Math.Min(mach-.025,m));
    }

    static float Stall(Sample s)=>s.Type==Airliner.A388?Airbus380.Stall(s.Flap):s.Type==Airliner.Concorde?ConcordeSystems.Stall:JetModel.IsJumbo(s.Type)?JumboModel.StallAngle(s.Flap):
        s.Type==Airliner.A333?Airbus333.Stall(s.Flap):JetModel.Is787(s.Type)?Boeing789.Stall(s.Flap):JetModel.Is777(s.Type)?Boeing777.Stall(s.Flap):JetModel.Is767(s.Type)?Boeing767.Stall(s.Flap):JetModel.Is757(s.Type)?Boeing757.Stall(s.Flap):JetModel.StallAngle(s.Flap);

    static float Clip(float x, float lo, float hi) => Math.Max(lo, Math.Min(hi, x));
    internal static float Wrap(float angle) => (angle % 360 + 360) % 360;
    internal static float HeadingError(float target, float current) => Wrap(target - current + 180) - 180;
    internal void Alt(float delta) { if (Active && !float.IsNaN(delta) && !float.IsInfinity(delta)) Altitude = Clip(Altitude + delta, 45, altitudeLimit); }
    internal void Hdg(float delta) { if (Active && !float.IsNaN(delta) && !float.IsInfinity(delta)) Heading = Wrap(Heading + delta); }
    internal void Spd(float delta) { if (Active && !float.IsNaN(delta) && !float.IsInfinity(delta)) Speed = requestedSpeed = Clip(Speed + delta, floorSpeed, ceilingSpeed); }
    internal void Track(float altitude,float heading)
    {
        if(!Active)return;
        if(!float.IsNaN(altitude)&&!float.IsInfinity(altitude))Altitude=Clip(altitude,45,altitudeLimit);
        if(!float.IsNaN(heading)&&!float.IsInfinity(heading))Heading=Wrap(heading);
    }
    internal void Disconnect(string reason)
    {
        RateLimit388=0;
        Active = false;
        Status = reason;
        throttleIntegral = heightIntegral = 0;
    }
    internal bool Safe(Sample s)
    {
        // Fail closed on invalid telemetry as well as recognizable hazards.
        float sum = s.Height+s.Clearance+s.Heading+s.Speed+s.Vertical+s.Pitch+s.Bank+
            s.Alpha+s.Beta+s.PitchRate+s.RollRate+s.YawRate+s.Density+s.Weight+s.Mach+s.Flap+s.Gear+
            s.AirSpeed+s.AxialSpeed+s.AlongWind+s.CrossWind+s.UpWind;
        bool concorde=s.Type==Airliner.Concorde;
        bool b757=JetModel.Is757(s.Type),b767=JetModel.Is767(s.Type),b777=JetModel.Is777(s.Type),dreamliner=JetModel.Is787(s.Type),a333=s.Type==Airliner.A333,a388=s.Type==Airliner.A388;
        bool jumbo=JetModel.IsJumbo(s.Type);
        string reason = null;
        if (float.IsNaN(sum) || float.IsInfinity(sum) || s.Weight <= 0 || s.Mach <= 0 || s.Speed < 0) reason = "Invalid data";
        else if (s.Override) reason = "Manual override";
        else if (s.Ground || s.Clearance <= 45) reason = "Ground proximity";
        else if (Math.Abs(s.Vertical) > 25 || Math.Abs(s.UpWind) > 18) reason = "Vertical rate";
        else if (s.Vertical < -12 && s.Clearance < 45 - 4 * s.Vertical) reason = "Sink rate";
        else if (!s.Powered || s.Density < (concorde?.085f:.19f)) reason = "No thrust";
        else if (s.Spoilers) reason = "Speed brakes";
        else if (s.Alpha >= Stall(s) - .015f || s.Alpha < -.18f) reason = "Stall margin";
        else if (Math.Abs(s.Bank) > 45 || Math.Abs(s.Pitch) > 22 || Math.Abs(s.Beta) > .32f) reason = "Attitude";
        else if (s.Height > (concorde?ConcordeSystems.MaxAltitude:12600)) reason = "Upper envelope";
        else if(concorde){
            float cas=ConcordeSystems.Calibrated(s.AirSpeed,s.Density,s.Mach);
            if(s.AirSpeed<=0||s.Gear<0||s.Gear>1)reason="Invalid data";
            else if(s.Gear>.001f&&(s.Mach>.91f||cas>250))reason="GEAR VLE";
            else if(s.Mach>ConcordeSystems.Mmo||cas>ConcordeSystems.Vmo(s.Height))reason="OVERSPEED";
        }
        else if (jumbo||a388||a333||dreamliner||b777||b767||b757) {
            if(!(s.AirSpeed>0)||s.Flap<0||s.Flap>1||s.Gear<0||s.Gear>1)reason="Invalid data";
            else {
                float cas=JetModel.CalibratedKnots(JetModel.EquivalentKnots(s.AirSpeed,s.Density),s.Mach);
                reason=a388?Airbus380.SpeedAlert(cas,s.Mach,s.Gear,s.Flap):a333?Airbus333.Limit(cas,s.Mach,s.Gear,s.Flap):dreamliner?Boeing789.Limit(cas,s.Mach,s.Gear,s.Flap):b777?Boeing777.Limit(cas,s.Mach,s.Gear,s.Flap):b767?Boeing767.Limit(cas,s.Mach,s.Gear,s.Flap):b757?Boeing757.Limit(cas,s.Mach,s.Gear,s.Flap):
                    JumboModel.SpeedAlert(cas,s.Mach,s.Gear,false,s.Flap,0,0,s.Type==Airliner.B748);
            }
        }
        else if (s.Mach >= .86f || s.AirSpeed > 275) reason = "Upper envelope";
        if (reason == null)
        {
            float peak=a388?Airbus380.PeakLift(s.Flap):concorde?ConcordeSystems.Lift(ConcordeSystems.Stall,s.Mach):jumbo?JumboModel.MaxLift(s.Flap):a333?Airbus333.MaxLift(s.Flap):dreamliner?Boeing789.MaxLift(s.Flap):b777?Boeing777.MaxLift(s.Flap):b767?Boeing767.MaxLift(s.Flap):b757?Boeing757.MaxLift(s.Flap):1.53f+.94f*s.Flap;
            float levelStall = (float)Math.Sqrt(s.Weight / (JetModel.DynamicLoad(s.Density, 1,s.Type) * peak));
            float loadedStall = levelStall / (float)Math.Sqrt(Math.Cos(s.Bank / Deg));
            safeAxial = Math.Max(58, loadedStall * 1.19f);
            floorSpeed = GroundSpeed(safeAxial, s);
            float maxAir = concorde||jumbo||a388||a333||dreamliner||b777||b767||b757?CertifiedCeiling(s):Math.Min(270, .83f * s.AirSpeed / s.Mach);
            float verticalAir = s.Vertical - s.UpWind;
            ceilingSpeed = GroundSpeed((float)Math.Sqrt(Math.Max(0, maxAir * maxAir - verticalAir * verticalAir)), s);
            if (s.AxialSpeed < Math.Max(53, loadedStall * 1.08f) || floorSpeed >= ceilingSpeed) reason = "Low airspeed";
            else if (s.AxialSpeed + s.AlongWind < 10) reason = "Headwind limit";
        }
        if (reason == null) return true;
        Disconnect(reason);
        return false;
    }

    internal void Engage(Sample s, Command initial)
    {
        if (!Safe(s)) return;
        float sum = initial.Pitch + initial.Roll + initial.Yaw + initial.Throttle;
        if (float.IsNaN(sum) || float.IsInfinity(sum)) { Disconnect("Invalid controls"); return; }
        Output = initial;
        BankCue = s.Bank;
        PathCue = (float)Math.Atan2(s.Vertical,Math.Max(s.Speed,1))*Deg;
        altitudeLimit=s.Type==Airliner.Concorde?ConcordeSystems.MaxAltitude-125:12500;
        Altitude = Clip(s.Height, 45, altitudeLimit);
        Heading = Wrap(s.Heading);
        Speed = requestedSpeed = Clip(s.Speed, floorSpeed, ceilingSpeed);
        heightIntegral = throttleIntegral = 0;
        Active = true;
        Status = "ALT / HDG / GS";
    }

    static float Slew(float oldValue, float target, float step) =>
        oldValue + Clip(target - oldValue, -step, step);
    // Convert a MAX airspeed command back to a horizontal target in the
    // local wind. Invert the same impact-pressure function used on the PFD.
    internal static float MaxGroundTarget(Sample s,MaxModes m)
    {
        if(m==null||m.Knots<0&&m.Mach<0||!(s.Mach>0&&s.AirSpeed>0&&s.Density>0))return s.Speed;
        float sound=s.AirSpeed/s.Mach;
        float v=m.Mach*.01f*sound;
        if(m.Mach<0){
            float low=0,high=Math.Min(270,.83f*sound);
            for(int i=0;i<16;i++){
                float trial=(low+high)*.5f;
                float cas=JetModel.CalibratedKnots(JetModel.EquivalentKnots(trial,s.Density),trial/sound);
                if(cas<m.Knots)low=trial;else high=trial;
            }
            v=(low+high)*.5f;
        }
        float vert=s.Vertical-s.UpWind;
        return GroundSpeed((float)Math.Sqrt(Math.Max(0,v*v-vert*vert)),s);
    }
    internal void Step(Sample s, float dt,float? manualThrottle=null,MaxModes max=null)
    {
        if (!Active || !Safe(s) || !(dt > 0)) return;
        if (dt > .081f) { Disconnect("Physics timestep"); return; }
        // A transient gust can temporarily constrain the selected target.
        // Restore the original selection when the wind envelope recovers.
        if(max!=null&&!JetModel.IsMax(s.Type))max=null;
        if(max!=null){
            if(max.Altitude>=0)Altitude=Clip(max.Altitude/MaxModes.Feet,45,altitudeLimit);
            if(max.Heading>=0)Heading=Wrap(max.Heading);
            if(max.Knots>=0||max.Mach>=0)requestedSpeed=MaxGroundTarget(s,max);
        }
        Speed = Clip(requestedSpeed, floorSpeed, ceilingSpeed);
        float v = s.AirSpeed;
        float qS = JetModel.DynamicLoad(s.Density, v,s.Type);
        float axialLoad = JetModel.DynamicLoad(s.Density, s.AxialSpeed,s.Type);
        float bankLimit = Clip((s.AxialSpeed / safeAxial - .90f) * 220, 0, 24);
        float bank = Clip(HeadingError(Heading, s.Heading) * v * .012f, -bankLimit, bankLimit);
        float turn = 9.81f / v * (float)Math.Sin(s.Bank / Deg) * Deg;
        float roll = .055f * (bank - s.Bank) - .14f * s.RollRate;
        float yaw = .057f * (turn - s.YawRate) + .68f * s.Beta;

        float cl = s.Weight / (axialLoad * (float)Math.Cos(s.Bank / Deg));
        bool jumbo=JetModel.IsJumbo(s.Type);
        bool b757=JetModel.Is757(s.Type),b767=JetModel.Is767(s.Type),b777=JetModel.Is777(s.Type),dreamliner=JetModel.Is787(s.Type),a333=s.Type==Airliner.A333,a388=s.Type==Airliner.A388;
        bool concorde=s.Type==Airliner.Concorde;
        float trim = Clip(a388?Airbus380.Trim(cl,s.Flap):concorde?ConcordeSystems.TrimAlpha(cl,s.Mach):jumbo?JumboModel.TrimAlpha(cl,s.Flap):a333?Airbus333.Trim(cl,s.Flap):dreamliner?Boeing789.Trim(cl,s.Flap):b777?Boeing777.Trim(cl,s.Flap):b767?Boeing767.Trim(cl,s.Flap):b757?Boeing757.Trim(cl,s.Flap):(cl-.26f-1.08f*s.Flap)/5.1f, -.13f, Stall(s)-.04f);
        float drag = qS * (a388?Airbus380.Drag(cl,s.Flap,0,s.Gear,trim,s.Mach):concorde?ConcordeSystems.Drag(cl,trim,s.Mach,s.Gear,0):jumbo?JumboModel.Drag(cl,s.Flap,0,s.Gear,trim,s.Mach,s.Type==Airliner.B748):
            a333?Airbus333.Drag(cl,s.Flap,0,s.Gear,trim,s.Mach):s.Type==Airliner.B78X?Boeing78X.Drag(cl,s.Flap,0,s.Gear,trim,s.Mach):s.Type==Airliner.B788?Boeing788.Drag(cl,s.Flap,0,s.Gear,trim,s.Mach):dreamliner?Boeing789.Drag(cl,s.Flap,0,s.Gear,trim,s.Mach):b777?Boeing777.Drag(cl,s.Flap,0,s.Gear,trim,s.Mach,s.Type==Airliner.B772):b767?Boeing767.Drag(cl,s.Flap,0,s.Gear,trim,s.Mach,s.Type==Airliner.B762):b757?Boeing757.Drag(cl,s.Flap,0,s.Gear,trim,s.Mach,s.Type==Airliner.B753):JetModel.Drag(cl,s.Flap,0,s.Gear,trim,s.Type));
        float thrust = a388?4*Airbus380.Thrust(1,s.Density,s.Mach):concorde?4*ConcordeSystems.Thrust(1,s.Density,s.Mach,false):jumbo?4*JumboModel.EngineThrust(1,s.Density,s.Mach,s.Type==Airliner.B748):
            a333?2*Airbus333.Thrust(1,s.Density,s.Mach):s.Type==Airliner.B78X?2*Boeing78X.Thrust(1,s.Density,s.Mach):s.Type==Airliner.B788?2*Boeing788.Thrust(1,s.Density,s.Mach):dreamliner?2*Boeing789.Thrust(1,s.Density,s.Mach):s.Type==Airliner.B772?2*Boeing772.Thrust(1,s.Density,s.Mach):b777?2*Boeing777.Thrust(1,s.Density,s.Mach):b767?2*Boeing767.Thrust(1,s.Density,s.Mach,s.Type==Airliner.B762):b757?2*Boeing757.Thrust(1,s.Density,s.Mach,s.Type==Airliner.B753):JetModel.TakeoffThrust(s.Type) * Math.Min(1, s.Density / 1.225f);
        float margin = (thrust * .92f - drag) * v / s.Weight;
        float speedError = Speed - s.Speed;
        float heightError = Altitude - s.Height;
        if (Math.Abs(heightError) < 40) heightIntegral = Clip(heightIntegral + heightError * dt * .0015f, -1.2f, 1.2f);
        else heightIntegral = 0;
        float climb = Clip(heightError * .08f + heightIntegral, -9, Clip(margin + s.UpWind, -3, 9));
        if(max!=null&&max.VerticalMode){
            float capture=Clip(heightError*.08f,-19,Clip(margin+s.UpWind,-3,21));
            climb=max.Climb(heightError,capture);
            if(max.VerticalMode)heightIntegral=0;
        }
        if((a388||a333||b777)&&RateLimit388>0){
            float limit=RateLimit388/196.8504f;
            climb=Clip(climb,-limit,limit);
        }
        if (s.AxialSpeed < safeAxial) climb = Math.Min(climb, Math.Max(-6, (s.AxialSpeed - safeAxial) * .8f));
        // Reduce sink demand before the hard clearance cutout. Restoring
        // level flight takes precedence over chasing an unreachable target.
        climb = Math.Max(climb, Clip((65 - s.Clearance) * .075f, max!=null&&max.VerticalMode?-19:-9, 0));
        if (concorde||jumbo||a388||a333||dreamliner||b777||b767||b757?s.Speed>ceilingSpeed:s.Mach>.825f) climb = Math.Max(climb, 0);
        if(max!=null){
            max.RateLimited=max.VerticalMode&&Math.Abs(max.Vertical-climb*196.8504f)>45;
            max.SpeedLimited=Math.Abs(requestedSpeed-Speed)>.3f;
            max.GroundKnots=(int)Math.Round(Speed*1.943844f);
        }
        BankCue = bank;
        PathCue = (float)Math.Atan2(climb, Math.Max(s.Speed,1))*Deg;
        float airClimb = climb - s.UpWind;
        float path = (airClimb + .55f * (climb - s.Vertical)) * Deg / v;
        float pitchTarget = Clip(trim * Deg + path, -9, 15);
        float pitch = .95f / .56f * s.Alpha + .091f * (pitchTarget - s.Pitch) - .42f * s.PitchRate;
        if (s.Alpha > Stall(s) - .045f) pitch = Math.Min(0, pitch);

        float required = drag + s.Weight * airClimb / v;
        float baseLever = ((float)Math.Sqrt(Clip(required / thrust, 0, 1)) - .18f) / .82f;
        float throttle = baseLever + .057f * speedError + throttleIntegral;
        // Track the physical lever while autothrust is off. Re-engaging
        // starts from its last position, with no hidden integral wind-up.
        if(manualThrottle.HasValue)throttleIntegral=0;
        else if ((throttle < 1 || speedError < 0) && (throttle > 0 || speedError > 0))
            throttleIntegral = Clip(throttleIntegral + speedError * dt * .003f, -.28f, .28f);
        Output = new Command {
            Pitch = Slew(Output.Pitch, Clip(pitch, -.75f, .85f), 1.25f * dt),
            Roll = Slew(Output.Roll, Clip(roll, -.75f, .75f), 1.7f * dt),
            Yaw = Slew(Output.Yaw, Clip(yaw, -.35f, .35f), dt),
            Throttle = manualThrottle.HasValue?Clip(manualThrottle.Value,0,1):Slew(Output.Throttle, Clip(throttle, 0, 1), .28f * dt)
        };
    }
}

#if !RV_GUIDANCE_TESTS
public sealed partial class RVJet
{
    readonly RVGuidance director = new RVGuidance();
    // A separate guidance computer can drive the 777 and 787 flight directors without
    // writing a single control axis. Its outputs are never copied to guided.
    RVGuidance manualDirector789;
    bool ManualCue789=>(Is787||Is777||IsMax&&maxMcp.Director)&&!AutopilotOn&&manualDirector789!=null&&manualDirector789.Active;
    RVGuidance Selections=>ManualCue789?manualDirector789:director;
    void Cue789(FlightCtrlState raw)
    {
        if(AutopilotOn||!walk.Active||!GuidanceAvailable()||!Airframe.Find(model,out var jet)||!(IsMax?maxMcp.Director:jet.DirectorRequested789)){
            if(manualDirector789!=null&&manualDirector789.Active)manualDirector789.Disconnect("Inactive");
            return;
        }
        var state=ReadGuidance(raw);
        // Normal hand flying is the purpose of this channel. Reject
        // non-finite inputs even when no actuator can receive this command.
        if(float.IsNaN(raw.pitch+raw.roll+raw.yaw+raw.mainThrottle)||
           float.IsInfinity(raw.pitch+raw.roll+raw.yaw+raw.mainThrottle)){
            manualDirector789?.Disconnect("Invalid controls");return;
        }
        state.Override=false;
        if(manualDirector789==null)manualDirector789=new RVGuidance();
        if(!manualDirector789.Active)
            manualDirector789.Engage(state,new RVGuidance.Command{Throttle=raw.mainThrottle});
        if(manualDirector789.Active)
            manualDirector789.Step(state,TimeWarp.fixedDeltaTime,raw.mainThrottle,IsMax?maxMcp:null);
    }
    readonly FlightCtrlState guided = new FlightCtrlState();
    public bool AutopilotOn => director.Active;
    public float SelectedAltitude => IsConcorde?concordeAfcs.Altitude:Selections.Altitude;
    public float SelectedHeading => IsConcorde?concordeAfcs.Heading:Selections.Heading;
    public float SelectedSpeed => IsConcorde?concordeAfcs.Ias/1.943844f:Selections.Speed;
    public void AdjustAltitude(float metres)
    {
        if(IsConcorde)concordeAfcs.AdjustAltitude(metres);
        else if(IsMax&&Selections.Active&&FiniteMax(metres)){Selections.Alt(metres);maxMcp.CaptureAltitude(Selections.Altitude);}
        else Selections.Alt(metres);
    }
    public void AdjustHeading(float degrees)
    {
        if(IsConcorde)concordeAfcs.AdjustHeading(degrees);
        else if(IsMax&&Selections.Active&&FiniteMax(degrees)){Selections.Hdg(degrees);maxMcp.Heading=Mathf.RoundToInt(Selections.Heading)%360;}
        else Selections.Hdg(degrees);
    }
    public void AdjustSpeed(float metresPerSecond)
    {
        if(IsConcorde&&vessel!=null)concordeAfcs.AdjustSpeed(metresPerSecond,(float)vessel.altitude);
        else if(IsMax&&Selections.Active&&FiniteMax(metresPerSecond)){
            maxMcp.Knots=maxMcp.Mach=-1;maxMcp.GroundMode=true;
            Selections.Spd(metresPerSecond);
        }else Selections.Spd(metresPerSecond);
    }

    bool PanelPower=>IsMax||Is388||Is333||Is777||Is787;
    // Keep a running hold during map use only on the same active craft.
    bool KeepPanelGuidance=>PanelPower&&AutopilotOn&&MapView.MapIsEnabled&&OwnsFlightCommand();
    bool GuidanceAvailable() => Application.isFocused && (OwnsActiveCommand()||KeepPanelGuidance) &&
        model && !vessel.packed && part && part.Rigidbody && !atmosphere.Conflict;

    RVGuidance.Sample ReadGuidance(FlightCtrlState raw)
    {
        Vector3 up = vessel.upAxis, north = vessel.north, velocity = (Vector3)vessel.srf_velocity - ambientWind;
        Vector3 f = model.forward, r = model.right, u = model.up;
        Vector3 horizontal = Vector3.ProjectOnPlane(f, up).normalized;
        float trueSpeed = velocity.magnitude;
        Vector3 omega = part.Rigidbody.angularVelocity * Mathf.Rad2Deg;
        double radius = vessel.mainBody.Radius + vessel.altitude;
        double gravity = vessel.mainBody.gravParameter / (radius * radius);
        return new RVGuidance.Sample {
            Height = (float)vessel.altitude, Clearance = (float)vessel.radarAltitude,
            Heading = north.sqrMagnitude < 1e-8f ? float.NaN : Vector3.SignedAngle(north, horizontal, up),
            Speed = (float)vessel.horizontalSrfSpeed, Vertical = (float)vessel.verticalSpeed,
            AirSpeed = trueSpeed, AxialSpeed = Vector3.Dot(velocity, f),
            AlongWind = Vector3.Dot(ambientWind, horizontal),
            CrossWind = Vector3.Dot(ambientWind, Vector3.Cross(up, horizontal)),
            UpWind = Vector3.Dot(ambientWind, up),
            Pitch = JetModel.PitchDegrees(Vector3.Dot(f, up)),
            Bank = JetModel.BankDegrees(Vector3.Dot(r, up), Vector3.Dot(u, up)),
            Alpha = Mathf.Atan2(-Vector3.Dot(velocity, u), Vector3.Dot(velocity, f)),
            Beta = Mathf.Asin(Mathf.Clamp(Vector3.Dot(velocity, r) / Mathf.Max(.1f, velocity.magnitude), -1, 1)),
            PitchRate = -Vector3.Dot(omega, r), RollRate = -Vector3.Dot(omega, f), YawRate = Vector3.Dot(omega, u),
            Density = (float)vessel.atmDensity, Mach = vessel.speedOfSound > 0 ? trueSpeed / (float)vessel.speedOfSound : float.NaN,
            Weight = (float)(vessel.GetTotalMass() * gravity),
            Type=aircraft, Gear = gear, Flap = IsJumbo||Is388||UsesTwinJet?flap:EffectiveFlap,
            Spoilers = spoilers || spoiler > .05f || (aircraft==Airliner.A318&&steep.InhibitsGuidance),
            Powered = (IsQuad?JumboGuidancePower:UsesTwinJet?GuidancePower757:engine&&(!IsMax||maxCutoff==0)) &&
                (!Is388||canGuide388)&&(!IsConcorde||concordeServices.Essential&&concordeServices.Controls>.7f) && vessel.mainBody.atmosphereContainsOxygen,
            Ground = contact || vessel.LandedOrSplashed || part.GroundContact,
            Override = ReferenceEquals(raw,handFlight)
                ? RVGuidance.OverrideInput(vessel.ctrlState.pitch,vessel.ctrlState.roll,raw.yaw,raw.mainThrottle,grip.Pitch,grip.Roll)
                : RVGuidance.OverrideInput(raw.pitch, raw.roll, raw.yaw, raw.mainThrottle)
        };
    }

    [KSPEvent(guiActive = true, guiName = "Autopilot hold / disconnect")]
    public void ToggleAutopilot()
    {
        if(IsConcorde){
            ChangeConcordeMode(AutopilotOn?ConcordeMode.Disconnect:ConcordeMode.Autopilot1,1);
            return;
        }
        if (AutopilotOn) {
            DisengagePanel("Manual"); return;
        }
        if(IsMax&&maxMcp.Block){MaxNotice("Raise the disengage bar first");return;}
        if (!GuidanceAvailable()) { director.Disconnect("Unavailable"); return; }
        var raw = PowerForPilot(vessel.ctrlState);
        if(IsMax){EngageMax(raw,false,true);return;}
        director.Engage(ReadGuidance(raw), new RVGuidance.Command {
            Pitch = raw.pitch, Roll = raw.roll, Yaw = raw.yaw, Throttle = raw.mainThrottle });
    }

    bool thrust789=true;
    bool ManualThrust=>Is787&&!thrust789||IsMax&&!maxMcp.Arm||Is388&&!thrust388||Is333&&!thrust333||Is777&&!thrust777;

    FlightCtrlState GuidedControls(FlightCtrlState raw)
    {
        if(IsConcorde)return GuideConcorde(raw);
        if(Is787||Is777||IsMax)Cue789(raw);
        if (!AutopilotOn) return raw;
        if (!GuidanceAvailable()) { director.Disconnect("Unavailable"); return raw; }
        var s = ReadGuidance(raw);
        // RVJet calls this only from OnFixedUpdate. The rendered pose uses
        // the actual actuator state, so no floating-point tick key is needed.
        bool manualThrust=ManualThrust;
        director.Step(s, TimeWarp.fixedDeltaTime,manualThrust?(float?)raw.mainThrottle:null,IsMax?maxMcp:null);
        if (!AutopilotOn) {
            if(!manualThrust&&HandBackPower())raw.mainThrottle=vessel.ctrlState.mainThrottle;
            return PowerForPilot(raw);
        }
        guided.CopyFrom(raw);
        var c = director.Output;
        guided.pitch = c.Pitch;
        guided.roll = c.Roll;
        guided.yaw = c.Yaw;
        if(!manualThrust)guided.mainThrottle = c.Throttle;
        return guided;
    }

    void GuidancePanel()
    {
        if (GUILayout.Button(AutopilotOn ? RVText.T("A/P DISCONNECT") : RVText.T("A/P HOLD CURRENT"))) ToggleAutopilot();
        GUILayout.Label(RVText.T(director.Status));
        if (!AutopilotOn) return;
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("-100")) AdjustAltitude(-100);
        GUILayout.Label(RVText.T("ALT ") + SelectedAltitude.ToString("F0") + " m");
        if (GUILayout.Button("+100")) AdjustAltitude(100);
        GUILayout.EndHorizontal();
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("-5°")) AdjustHeading(-5);
        GUILayout.Label(RVText.T("HDG ") + (Mathf.RoundToInt(SelectedHeading) % 360).ToString("000"));
        if (GUILayout.Button("+5°")) AdjustHeading(5);
        GUILayout.EndHorizontal();
        GUILayout.BeginHorizontal();
        if(IsMax){
            if(GUILayout.Button("-"))MaxPanelSpeed(-1);
            GUILayout.Label(maxMcp.GroundMode?"GS "+Mathf.RoundToInt(SelectedSpeed*1.943844f)+" KT":
                maxMcp.Mach>=0?"MACH ."+maxMcp.Mach:"IAS "+maxMcp.Knots+" KT");
            if(GUILayout.Button("+"))MaxPanelSpeed(1);
        }else{
            if (GUILayout.Button("-5")) AdjustSpeed(-5);
            GUILayout.Label(RVText.T("GS ") + SelectedSpeed.ToString("F0") + " m/s");
            if (GUILayout.Button("+5")) AdjustSpeed(5);
        }
        GUILayout.EndHorizontal();
    }
}
#endif
