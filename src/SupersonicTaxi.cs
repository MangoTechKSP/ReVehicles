using UnityEngine;

// Staging retains the pilot's power and brake commands. Only the explicitly
// selected taxi shortcut may change both. No repeated throttle injection.
public sealed partial class RVJet
{
    const string TaxiCommand="Release brakes and set 15% taxi thrust";
    const float TaxiPower=.15f;
    float rollHintUntil,nextRollHint;
    string rollHint;

    void StartIndication(bool staged)
    {
        if(!IsConcorde||vessel!=FlightGlobals.ActiveVessel)return;
        bool onRunway=grounded||vessel.Landed||part.GroundContact||
            vessel.situation==Vessel.Situations.PRELAUNCH;
        if(!onRunway||vessel.srfSpeed>5||gear<.99f||retract)return;
        if(staged&&noseSelectorC==0&&vessel.srfSpeed<.75)SelectNoseC(2);
        rollHintUntil=Time.unscaledTime+45;
        nextRollHint=0;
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
        CancelPointer();
        ClearPowerTransfer();
        FlightInputHandler.state.mainThrottle=vessel.ctrlState.mainThrottle=TaxiPower;
        vessel.ActionGroups.SetGroup(KSPActionGroup.Brakes,false);
        ScreenMessages.PostScreenMessage(RVText.T("Taxi thrust set. Use X for idle and B to brake."),5);
    }
}
