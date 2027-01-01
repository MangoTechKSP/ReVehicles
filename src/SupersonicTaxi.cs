using UnityEngine;

// Staging retains the pilot's power and brake commands. Only the explicitly
// selected taxi shortcut may change both. No repeated throttle injection.
public sealed partial class RVJet
{
    const string TaxiCommand="Release brakes and set 15% taxi thrust";
    const float TaxiPower=.15f;
    float rollHintUntil,nextRollHint;
    string rollHint;

    bool rollHelpShown,stageSpent,hintChinese;
    bool SupportedForStart=>gear>=.99f&&!retract&&!vessel.Splashed&&
        (grounded||vessel.Landed||part.GroundContact||vessel.situation==Vessel.Situations.PRELAUNCH);
    void ShowRollHelp()
    {
        rollHelpShown=true;
        rollHintUntil=Time.unscaledTime+60;
        nextRollHint=0;
        rollHint=null;
    }

    string RollMessage()
    {
        if(!vessel.IsControllable)return RVText.T("No control. Check crew, power and connection.");
        if(walk.HoldsMovement)return RVText.T("Return to a pilot seat");
        if(!engine){
            string reason=StartRefusal();
            if(reason!=null)return RVText.T(reason);
            if(stageSpent||part.State==PartStates.ACTIVE)
                return RVText.T("Stage used. Right-click for One-click cold start.");
            if(!stagingEnabled)return RVText.T("Staging disabled. Use One-click cold start.");
            if(InputLockManager.IsLocked(ControlTypes.STAGING))
                return RVText.T("Staging locked. Check the stock stage indicator.");
            return RVText.T("Space on the engine stage or One-click cold start.");
        }
        if(quadCutoff!=0)return RVText.T("Check HP valves. Four engines required for taxi assist.");
        if(!AllOlympusReady)return RVText.T("Starting four engines. Allow about 5 seconds.");
        if(netThrust<=0)return RVText.T("No thrust");
        if(reverse.Active)return RVText.T("Stow reverse before taxi.");
        if(ConcordeSystems.AwaitTrim(trimFuelC))
            return RVText.T("Wait for forward trim transfer.")+"  "+ConcordeSystems.TrimSeconds(trimFuelC)+" s";
        if(vessel.srfSpeed>=.5&&vessel.ActionGroups[KSPActionGroup.Brakes])
            return RVText.T("Braking. X selects idle.");
        if(vessel.srfSpeed<=3){
            if(!grounded||!contact||!concordeServices.Brakes||!concordeServices.Steer)
                return RVText.T("Check ground contact, speed and hydraulics");
            if(ThrottleManaged||AutopilotOn)return RVText.T("Taxi controls unavailable");
            if(runMass>0&&RotateSpeed==0)return RVText.T("Weight outside the tested range.");
            if(HeavyRun&&reheatArmedC!=15&&vessel.ctrlState.mainThrottle<=TaxiPower+.001f)
                return RVText.T("Heavy. Select 5° and arm four reheats.");
            if(vessel.ActionGroups[KSPActionGroup.Brakes])
                return RVText.T(vessel.ctrlState.mainThrottle>TaxiPower+.001f?
                    "Brakes on. Tap X for idle before taxi.":
                    "Brakes on. Use the 15% taxi button in the tutorial.");
        }
        if(vessel.srfSpeed>=.5){
            return RVText.T(steeringC.Tiller?"Tiller active. Release yaw to centre.":
                "A/D steer. X for idle. Hold B to brake.");
        }
        if(vessel.ctrlState.mainThrottle<.02f)
            return RVText.T("Idle. Shift adds power. Z selects full power.");
        return RVText.T("Power rising. Check gear load if stationary.");
    }

    // The PAW and the tutorial share the same interlocks. Poll resource
    // totals at most five times a second while displaying ground advice.
    string StartReadout()
    {
        if(runActive)return RunReadout();
        if(Time.unscaledTime<nextRollHint&&rollHint!=null&&hintChinese==RVText.Chinese)return rollHint;
        hintChinese=RVText.Chinese;
        nextRollHint=Time.unscaledTime+.2f;
        bool turning=steeringC.Tiller||System.Math.Abs(steeringC.Angle)>=.5f;
        string title=turning?(steeringC.Tiller?RVText.T("Tiller"):"NWS")+
            " "+steeringC.Angle.ToString("+0;-0;0")+"°":"OLYMPUS";
        return rollHint=string.Format("{11}   N1   {0:P1}   {1:P1}   {2:P1}   {3:P1}\n{4:F1} kN    {5} {6:P0}    {7}   {8:F1} m/s   {10:F2} g\n{9}",
            quadN1A,quadN1B,quadN1C,quadN1D,netThrust,RVText.T("Throttle"),vessel.ctrlState.mainThrottle,
            RVText.T(vessel.ActionGroups[KSPActionGroup.Brakes]?"Brake ON":"Brake OFF"),vessel.srfSpeed,RollMessage(),wheelWeight,title);
    }

    void StartIndication(bool staged)
    {
        if(!IsConcorde||vessel!=FlightGlobals.ActiveVessel||!SupportedForStart||vessel.srfSpeed>5)return;
        if(staged&&noseSelectorC==0&&vessel.srfSpeed<.75)SelectNoseC(2);
        ShowRollHelp();
    }
    bool AllOlympusReady=>engine&&quadCutoff==0&&
        quadN1A>=ConcordeSystems.Idle-.001f&&quadN1B>=ConcordeSystems.Idle-.001f&&
        quadN1C>=ConcordeSystems.Idle-.001f&&quadN1D>=ConcordeSystems.Idle-.001f;
    string TaxiBlock()
    {
        if(!IsConcorde||!HighLogic.LoadedSceneIsFlight||!vessel||!OwnsActiveCommand()||
            !Application.isFocused||vessel.packed||!vessel.IsControllable||FlightDriver.Pause||
            ReVehiclesBridge.OtherUIBusy||atmosphere.Conflict||vessel.ctrlState==null||
            walk.HoldsMovement||ThrottleManaged||AutopilotOn||!CanSetHandThrottle()||
            InputLockManager.IsLocked(ControlTypes.GROUP_BRAKES))return "Taxi controls unavailable";
        if(!grounded||!contact||retract||gear<.999f||vessel.srfSpeed>3||vessel.Splashed||
            !concordeServices.Brakes||!concordeServices.Steer)return "Check ground contact, speed and hydraulics";
        if(open||door>.001f||SlidesOut||reverse.Active||!AllOlympusReady||netThrust<=0)
            return "Close exits and wait for four engines at idle";
        if(ConcordeSystems.AwaitTrim(trimFuelC))return "Wait for forward trim transfer.";
        if(quadN1A>.36f||quadN1B>.36f||quadN1C>.36f||quadN1D>.36f||
            vessel.ctrlState.mainThrottle>TaxiPower+.001f||FlightInputHandler.state.mainThrottle>TaxiPower+.001f)
            return "Reduce power to idle first";
        return null;
    }
    [KSPEvent(guiActive=false,guiName=TaxiCommand)]
    public void TaxiConcorde()
    {
        string reason=TaxiBlock();
        if(reason!=null){
            if(vessel==FlightGlobals.ActiveVessel)ScreenMessages.PostScreenMessage(RVText.T(reason),4);
            return;
        }
        ShowRollHelp();
        CancelPointer();
        ClearPowerTransfer();
        FlightInputHandler.state.mainThrottle=vessel.ctrlState.mainThrottle=TaxiPower;
        vessel.ActionGroups.SetGroup(KSPActionGroup.Brakes,false);
        ScreenMessages.PostScreenMessage(RVText.T("Taxi thrust set. Use X for idle and B to brake."),5);
    }
}
