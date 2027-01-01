using UnityEngine;

public sealed partial class RVJet
{
    // The tutorial, action group and part menu all have to respect the
    // same pilot locks before touching brake or throttle commands.
    string ColdControlBlock()
    {
        if(!vessel.IsControllable)return "No control. Check crew, power and connection.";
        if(walk.HoldsMovement)return "Return to a pilot seat";
        if(!Application.isFocused||ReVehiclesBridge.OtherUIBusy||FlightDriver.Pause||
            vessel.ctrlState==null||!CanSetHandThrottle()||InputLockManager.IsLocked(ControlTypes.GROUP_BRAKES))
            return "Release throttle keys and check input locks.";
        return null;
    }
    // Ground start is deliberately separate from staging and individual
    // fuel selectors. Never clear fire handles, damage or evacuation slides.
    [KSPEvent(guiActive=true,guiName="One-click cold start")]
    public void ColdStart()
    {
        if(!HighLogic.LoadedSceneIsFlight||!vessel||!part||!model||!OwnsActiveCommand()||
            vessel.packed||FlightDriver.Pause||!Airframe.Find(model,out var jet))return;
        string blocked=ColdControlBlock();
        if(blocked!=null){ScreenMessages.PostScreenMessage(RVText.T(blocked),4);return;}
        bool parked=!vessel.Splashed&&gear>.99f&&!retract&&(grounded||vessel.situation==Vessel.Situations.PRELAUNCH||
            vessel.Landed||part.GroundContact)&&vessel.srfSpeed<.75;
        bool fire=Is388&&jet.systems388.FireMask!=0||
            Is333&&(aux333.On(Airbus333Services.Fire1)||aux333.On(Airbus333Services.Fire2));
        bool doors=open||door>.001f||entryMask!=0||doorL1>.001f||doorL2>.001f||doorR1>.001f||doorR2>.001f||
            doorL3>.001f||doorL4>.001f||doorR3>.001f||doorR4>.001f||
            Is388&&jet.EntryOpen388||IsConcorde&&jet.ConcordeOpen||IsJumbo&&jet.JumboOpen;
        string failure=AircraftInput.ColdStartBlock(engine,SlidesOut,doors,atmosphere.Conflict,parked,
            HasStartFuel(),vessel.mainBody.atmosphereContainsOxygen&&vessel.atmDensity>=.02,fire);
        if(failure!=null){ScreenMessages.PostScreenMessage(RVText.T(failure),4);return;}
        vessel.ActionGroups.SetGroup(KSPActionGroup.Brakes,true);
        ClearPowerTransfer();
        CancelPointer();
        if(FlightInputHandler.state!=null)FlightInputHandler.state.mainThrottle=0;
        if(vessel.ctrlState!=null)vessel.ctrlState.mainThrottle=0;
        CancelReverse();
        if(GatedStand)SetSpeedBrakeGate(0);
        spoilers=false;
        if(IsConcorde){
            concordeServiceConfig=ConcordeServices.Defaults;
            concordeServices.Load(concordeServiceConfig,concordeBattery,concordeCabinPressure,concordeCabinTarget,concordeRat);
            SelectNoseC(2);
            reheatArmedC=0;
            transferC=0;
        }else if(Is388){
            var s=jet.systems388;
            for(int i=0;i<12;i++)s.On[i]=true;
            for(int i=14;i<36;i++)s.On[i]=true;
            SaveSelection388(s);
        }else if(Is333){
            selections333=aux333.Selection|=Airbus333Services.Defaults;
        }else if(Is777){
            services777.Restore(-1,aux777,cabinFeet777);
            switchState777=services777.Save;
        }
        if(IsQuad)quadCutoff=0;
        if(UsesTwinJet)cutoff757=0;
        if(IsMax)maxCutoff=0;
        redBeacon=positionLight=true;
        RequestStart();
        if(engine)ScreenMessages.PostScreenMessage(RVText.T("Starting at idle. Brakes set. Check N1 and thrust before releasing brakes."),6);
    }
    [KSPAction("One-click cold start")]
    public void ColdStartAction(KSPActionParam p)=>ColdStart();
}
