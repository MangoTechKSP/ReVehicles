using UnityEngine;

public sealed partial class RVJet
{
    readonly MaxModes maxMcp=new MaxModes();
    static bool FiniteMax(float v)=>!float.IsInfinity(v)&&!float.IsNaN(v);
    static void MaxNotice(string text)=>ScreenMessages.PostScreenMessage(RVText.T(text),2);
    bool HandBackMaxPower()
    {
        if(!IsMax||!maxMcp.Arm||!GuidanceAvailable()||!vessel.IsControllable||
            !CanSetHandThrottle()||vessel.ctrlState==null)return false;
        float last=director.Output.Throttle;
        if(!FiniteMax(last))return false;
        FlightInputHandler.state.mainThrottle=vessel.ctrlState.mainThrottle=Mathf.Clamp01(last);
        return true;
    }
    void ReleaseMaxPower()
    {
        if(AutopilotOn)HandBackMaxPower();
        maxMcp.Arm=false;
    }
    void MaxDisplayState(Jet j,float vs,float pitch)
    {
        j.maxModes=maxMcp;
        var air=(Vector3)vessel.srf_velocity-ambientWind;
        float density=(float)vessel.atmDensity;
        j.MaxMach=vessel.speedOfSound>0?air.magnitude/(float)vessel.speedOfSound:0;
        j.MaxCas=JetModel.CalibratedKnots(JetModel.EquivalentKnots(air.magnitude,density),j.MaxMach);
        j.MaxRadioFeet=contact||vessel.LandedOrSplashed?0:Mathf.Max(0,((float)vessel.radarAltitude-3.8f)*MaxModes.Feet);
        Vector3 up=vessel.upAxis;
        var forward=Vector3.ProjectOnPlane(model.forward,up);
        var track=Vector3.ProjectOnPlane(vessel.srf_velocity,up);
        j.MaxDrift=track.sqrMagnitude>1?Vector3.SignedAngle(forward,track,up):0;
        j.MaxGuided=AutopilotOn||ManualCue789;
        j.MaxPitchCue=Selections.PathCue+pitch-Mathf.Atan2(vs,Mathf.Max(1,(float)vessel.horizontalSrfSpeed))*Mathf.Rad2Deg;
        j.MaxBankCue=Selections.BankCue;
    }
    void EngageMax(FlightCtrlState raw,bool right,bool capture)
    {
        if(maxMcp.Block){MaxNotice("Raise the disengage bar first");return;}
        if(!AutopilotOn){
            var sample=ReadGuidance(raw);
            director.Engage(sample,new RVGuidance.Command{Pitch=raw.pitch,Roll=raw.roll,Yaw=raw.yaw,Throttle=raw.mainThrottle});
            if(!AutopilotOn){MaxNotice(director.Status);return;}
            // The hold-current menu command may reset the windows, but only
            // after successful engagement. The panel respects preselection.
            if(capture)maxMcp.ResetSelections();
            maxMcp.CaptureMissing(sample.Height,sample.Heading,
                JetModel.CalibratedKnots(JetModel.EquivalentKnots(sample.AirSpeed,sample.Density),sample.Mach));
        }
        maxMcp.Right=right;
    }
    void MaxPanelSpeed(int direction)
    {
        if(!GuidanceAvailable()||!AutopilotOn)return;
        var s=ReadGuidance(vessel.ctrlState);
        float cas=JetModel.CalibratedKnots(JetModel.EquivalentKnots(s.AirSpeed,s.Density),s.Mach);
        maxMcp.Tune(MaxKey.Speed,direction,s.Heading,s.Height*MaxModes.Feet,cas,s.Mach);
        if(Airframe.Find(model,out var jet))jet.TapMax(MaxKey.Speed,direction);
    }
    bool MaxStation=>walk.CanPoint&&walk.Seat>=0&&walk.Seat<2&&GuidanceAvailable()&&
        vessel.IsControllable&&vessel.ctrlState!=null;
    void OperateMax(Jet jet,MaxKey key,int sign)
    {
        if(!MaxStation||(uint)key>=(uint)MaxKey.Count)return;
        jet.TapMax(key,sign);
        if(key>=MaxKey.MinL)return;
        var m=maxMcp;
        if(key==MaxKey.Arm){
            if(m.Arm)ReleaseMaxPower();
            else if(CanSetHandThrottle())m.Arm=true;
            else MaxNotice("Control inhibited in the current configuration.");
            return;
        }
        if(key==MaxKey.FdL){m.FdLeft=!m.FdLeft;return;}
        if(key==MaxKey.FdR){m.FdRight=!m.FdRight;return;}
        if(key==MaxKey.Bar){
            m.Block=!m.Block;
            if(m.Block&&AutopilotOn)ToggleAutopilot();
            return;
        }
        var raw=vessel.ctrlState;
        if(key==MaxKey.CmdA||key==MaxKey.CmdB){
            EngageMax(raw,key==MaxKey.CmdB,false);return;
        }
        var s=ReadGuidance(raw);
        if(!FiniteMax(s.Heading+s.Height+s.AirSpeed+s.Mach+s.Density))return;
        float cas=JetModel.CalibratedKnots(JetModel.EquivalentKnots(s.AirSpeed,s.Density),s.Mach);
        switch(key){
            case MaxKey.HoldAlt:m.CaptureAltitude(s.Height);break;
            case MaxKey.SelectSpeed:
                if(!m.Arm){MaxNotice("Set A/T ARM first");break;}
                m.GroundMode=false;
                if(m.Mach<0&&m.Knots<0)m.Knots=Mathf.Clamp(Mathf.RoundToInt(cas),100,340);
                break;
            case MaxKey.SelectHeading:
                if(m.Heading<0)m.Heading=Mathf.RoundToInt(Mathf.Repeat(s.Heading,360))%360;
                break;
            case MaxKey.Vs:
                if(!m.VerticalMode&&m.Altitude<0)MaxNotice("Select an altitude first");
                else m.VerticalMode=!m.VerticalMode;
                break;
            default:
                float course=Selections.Active?Selections.Heading:s.Heading;
                float feet=(Selections.Active?Selections.Altitude:s.Height)*MaxModes.Feet;
                m.Tune(key,sign,course,feet,cas,s.Mach);
                if(key==MaxKey.Vertical&&m.Altitude>=0)m.VerticalMode=true;
                break;
        }
    }
}
