using System;

internal enum ConcordeMode
{
    Autothrottle1,Autothrottle2,Autopilot1,Autopilot2,IasAcquire,IasHold,MachHold,
    HeadingSelect,HeadingHold,RollHold,AltitudeSelect,AltitudeHold,VerticalSpeed,PitchHold,
    AirspeedSelector,HeadingSelector,AltitudeSelector,VerticalSpeedSelector,Disconnect
}
internal enum ConcordeSpeedControl { IasAcquire,IasHold,MachHold }
internal enum ConcordeLateralControl { Roll,HeadingSelect,HeadingHold }
internal enum ConcordeVerticalControl { Pitch,AltitudeSelect,AltitudeHold,VerticalSpeed }

internal sealed class ConcordeAfcs
{
    internal struct Input
    {
        internal float Pitch,Bank,Heading,Height,Vertical,Clearance,Mach,Alpha,PitchRate,RollRate,Gear;
        internal bool Powered,Ground;
    }
    static bool Finite(float x)=>!float.IsNaN(x)&&!float.IsInfinity(x);
    static float SafePower(float value)=>Finite(value)?ConcordeSystems.Unit(value):0;
    internal static bool CanManage(Input input,float cas,float power,float dt)
    {
        return input.Powered&&!input.Ground&&input.Clearance>=45&&input.Mach>=.28f&&
            input.Mach<=ConcordeSystems.Mmo&&input.Alpha<=ConcordeSystems.Stall-.027f&&dt>0&&dt<=.081f&&
            Finite(input.Mach+input.Alpha+input.Gear+input.Height+input.Clearance+cas+power)&&
            cas>=0&&power>=0&&power<=1;
    }
    static float Wrap(float degrees)=>(degrees%360+360)%360;
    internal void AdjustAltitude(float metres)=>Altitude=ConcordeSystems.Limit(Altitude+metres,45,18165);
    internal void AdjustHeading(float degrees)=>Heading=Wrap(Heading+degrees);
    internal void AdjustSpeed(float metresPerSecond,float height)
    {
        if(SpeedMode==ConcordeSpeedControl.MachHold)Mach=ConcordeSystems.Limit(Mach+metresPerSecond/300,.35f,2.02f);
        else Ias=ConcordeSystems.Limit(Ias+metresPerSecond*1.943844f,135,ConcordeSystems.Vmo(height)-5);
    }
    internal int Autopilot { get; private set; }
    internal int Throttles { get; private set; }
    internal int ActiveThrottle=>(Throttles&1)!=0?1:(Throttles&2)!=0?2:0;
    internal float Ias { get; private set; }=250;
    internal float Mach { get; private set; }=.82f;
    internal float Heading { get; private set; }
    internal float Altitude { get; private set; }=3048;
    internal float Climb { get; private set; }
    internal float Pitch { get; private set; }
    internal float Bank { get; private set; }
    internal ConcordeSpeedControl SpeedMode { get; private set; }
    internal ConcordeLateralControl Lateral { get; private set; }
    internal ConcordeVerticalControl Vertical { get; private set; }
    float throttle,baseThrottle,trim;

    internal void LoseAuthority(){ResetAutopilot();ResetThrottles();}
    internal void ResetAutopilot()=>Autopilot=0;
    internal void ResetThrottles(){Throttles=0;trim=0;}
    internal float ReleaseThrottles(float manual)
    {
        float handoff=Throttles!=0?throttle:manual;
        ResetThrottles();
        return SafePower(handoff);
    }
    internal void Configure(ConcordeMode action,Input input,float cas,float lever,int sign)
    {
        if(action!=ConcordeMode.Disconnect&&
            !Finite(input.Pitch+input.Bank+input.Heading+input.Height+input.Vertical+input.Mach+cas+lever))return;
        switch(action){
            case ConcordeMode.Autopilot1:
            case ConcordeMode.Autopilot2:
                int channel=action==ConcordeMode.Autopilot1?1:2;
                if(Autopilot==channel){ResetAutopilot();break;}
                if(Autopilot==0){
                    Pitch=ConcordeSystems.Limit(input.Pitch,-11,15);
                    Bank=ConcordeSystems.Limit(input.Bank,-24,24);
                    Heading=Wrap(input.Heading);
                    Altitude=input.Height;
                    Lateral=ConcordeLateralControl.Roll;
                    Vertical=ConcordeVerticalControl.Pitch;
                }
                Autopilot=channel;break;
            case ConcordeMode.Autothrottle1:
            case ConcordeMode.Autothrottle2:
                int index=action==ConcordeMode.Autothrottle1?1:2;
                if(Throttles==0){baseThrottle=throttle=ConcordeSystems.Unit(lever);trim=0;}
                Throttles^=index;break;
            case ConcordeMode.IasAcquire:
                SpeedMode=ConcordeSpeedControl.IasAcquire;trim=0;break;
            case ConcordeMode.IasHold:
                SpeedMode=ConcordeSpeedControl.IasHold;Ias=cas;trim=0;break;
            case ConcordeMode.MachHold:
                SpeedMode=ConcordeSpeedControl.MachHold;Mach=input.Mach;trim=0;break;
            case ConcordeMode.HeadingSelect:Lateral=ConcordeLateralControl.HeadingSelect;break;
            case ConcordeMode.HeadingHold:Lateral=ConcordeLateralControl.HeadingHold;Heading=Wrap(input.Heading);break;
            case ConcordeMode.RollHold:Lateral=ConcordeLateralControl.Roll;Bank=ConcordeSystems.Limit(input.Bank,-24,24);break;
            case ConcordeMode.AltitudeSelect:Vertical=ConcordeVerticalControl.AltitudeSelect;break;
            case ConcordeMode.AltitudeHold:Vertical=ConcordeVerticalControl.AltitudeHold;Altitude=input.Height;break;
            case ConcordeMode.VerticalSpeed:Vertical=ConcordeVerticalControl.VerticalSpeed;Climb=ConcordeSystems.Limit(input.Vertical,-12.7f,12.7f);break;
            case ConcordeMode.PitchHold:Vertical=ConcordeVerticalControl.Pitch;Pitch=ConcordeSystems.Limit(input.Pitch,-11,15);break;
            case ConcordeMode.AirspeedSelector:
                if(SpeedMode==ConcordeSpeedControl.MachHold)Mach=ConcordeSystems.Limit(Mach+sign*.01f,.35f,2.02f);
                else Ias=ConcordeSystems.Limit(Ias+sign*5,135,ConcordeSystems.Vmo(input.Height)-5);
                break;
            case ConcordeMode.HeadingSelector:Heading=Wrap(Heading+sign);break;
            case ConcordeMode.AltitudeSelector:Altitude=ConcordeSystems.Limit(Altitude+sign*30.48f,45,18165);break;
            case ConcordeMode.VerticalSpeedSelector:Climb=ConcordeSystems.Limit(Climb+sign*.508f,-12.7f,12.7f);break;
            case ConcordeMode.Disconnect:ResetAutopilot();ResetThrottles();break;
        }
    }

    internal float Throttle(Input input,float cas,float manual,float dt)
    {
        if(Throttles==0)return SafePower(manual);
        if(!CanManage(input,cas,manual,dt))return ReleaseThrottles(manual);
        float ceiling=input.Gear>.01f?246:ConcordeSystems.Vmo(input.Height)-7;
        float error=SpeedMode==ConcordeSpeedControl.MachHold?
            Math.Min((Mach-input.Mach)*192,(ceiling-cas)*.83f):Math.Min(Ias,ceiling)-cas;
        float raw=baseThrottle+error*.019f+trim,demand=ConcordeSystems.Unit(raw);
        if(!Finite(raw))return ReleaseThrottles(manual);
        if((raw>.003f||error>0)&&(raw<.997f||error<0))
            trim=ConcordeSystems.Limit(trim+error*dt*.0028f,-.70f,.70f);
        throttle=ConcordeSystems.Step(throttle,demand,dt*.31f);
        return throttle;
    }

    internal float PitchDemand(Input s,float auto)
    {
        if(Vertical==ConcordeVerticalControl.AltitudeSelect&&Math.Abs(Altitude-s.Height)<16&&Math.Abs(s.Vertical)<2.7f)
            Vertical=ConcordeVerticalControl.AltitudeHold;
        if(Vertical==ConcordeVerticalControl.VerticalSpeed){
            float correction=ConcordeSystems.Limit((Climb-s.Vertical)*.75f,-9,9);
            return ConcordeSystems.Limit(.95f/.56f*s.Alpha+.054f*correction-.42f*s.PitchRate,-.70f,.80f);
        }
        if(Vertical!=ConcordeVerticalControl.Pitch)return auto;
        return ConcordeSystems.Limit(.95f/.56f*s.Alpha+.076f*(Pitch-s.Pitch)-.42f*s.PitchRate,-.70f,.80f);
    }
    internal float RollDemand(Input s,float auto)=>Lateral==ConcordeLateralControl.Roll?
        ConcordeSystems.Limit(.055f*(Bank-s.Bank)-.14f*s.RollRate,-.75f,.75f):auto;
}
