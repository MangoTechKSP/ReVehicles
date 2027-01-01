using System;
using UnityEngine;

static class JetModel
{
    internal struct OriginalReverse
    {
        internal bool Active;
        internal float Axial(float force)=>force;
    }
}

public sealed partial class RVJet
{
    ConcordeSystems.GroundSteering steeringC;
    float quadN1A,quadN1B,quadN1C,quadN1D,netThrust;
    int quadCutoff,noseSelectorC,reheatArmedC,reheatActiveC;
    float noseDegreesC,visorTravelC,trimFuelC;
    readonly ConcordeServices concordeServices=new ConcordeServices();
    JetModel.OriginalReverse reverse;
    void SelectNoseC(int position)=>noseSelectorC=position;

    internal void CheckTaxi()
    {
        void Require(bool ok,string message){if(!ok){Console.WriteLine("FAIL taxi "+message);throw new Exception("taxi "+message);}}
        IsConcorde=true;
        grounded=contact=true;
        vessel.ActionGroups.Brakes=true;
        FlightInputHandler.state.mainThrottle=vessel.ctrlState.mainThrottle=0;
        CheckPreflightCard();CheckPanel(false);
        void Hint(string key) => Require(RollMessage()==RVText.T(key),"hint "+RollMessage()+" vs "+key);
        Hint("Space on the engine stage or One-click cold start.");
        InputLockManager.SetControlLock(ControlTypes.STAGING,"stage");
        Hint("Staging locked. Check the stock stage indicator.");
        InputLockManager.RemoveControlLock("stage");
        stagingEnabled=false;Hint("Staging disabled. Use One-click cold start.");stagingEnabled=true;
        part.State=PartStates.ACTIVE;Hint("Stage used. Right-click for One-click cold start.");part.State=PartStates.IDLE;
        open=true;OnActive();
        Require(stageSpent&&!engine&&rollHelpShown,"failed-stage assistance");
        Hint("Close all exterior doors first");
        open=false;Hint("Stage used. Right-click for One-click cold start.");
        part.fuel=0;Hint("No LiquidFuel");part.fuel=100;
        CheckRecovery();
        Hint("Starting four engines. Allow about 5 seconds.");
        Require(engine&&noseSelectorC==2&&vessel.ActionGroups.Brakes&&rollHintUntil>0&&
            nextRollHint==0&&rollHint==null&&vessel.ctrlState.mainThrottle==0,"stage with brakes");
        TaxiConcorde();
        Require(vessel.ActionGroups.Brakes&&vessel.ctrlState.mainThrottle==0,"cold lock");
        for(int n=0;n<270;n++){
            concordeServices.Step(.02f,true,false,0,101,0,0,quadN1A,quadN1B,quadN1C,quadN1D);
            quadN1A=ConcordeSystems.Rotor(0,quadN1A,true,0,.02f);
            quadN1B=ConcordeSystems.Rotor(1,quadN1B,true,0,.02f);
            quadN1C=ConcordeSystems.Rotor(2,quadN1C,true,0,.02f);
            quadN1D=ConcordeSystems.Rotor(3,quadN1D,true,0,.02f);
            Require(quadN1A==quadN1D&&quadN1B==quadN1C,"asymmetric startup");
            if(n<245)Require(!AllOlympusReady,"premature idle");
        }
        netThrust=4*ConcordeSystems.Thrust(quadN1A,1.225f,0,false);
        Require(AllOlympusReady&&netThrust>24&&netThrust<26&&concordeServices.Steer,"power before taxi");
        Hint("Brakes on. Use the 15% taxi button in the tutorial.");
        Require(StartReadout().Contains("21")&&rollHint.Contains(RVText.T("Brake ON")),"readout");
        vessel.ctrlState.mainThrottle=.65f;
        Hint("Brakes on. Tap X for idle before taxi.");
        vessel.ctrlState.mainThrottle=0;
        foreach(Action<bool> change in new Action<bool>[]{
            b=>owned=!b,b=>contact=!b,b=>grounded=!b,b=>vessel.srfSpeed=b?5:0,b=>FlightDriver.Pause=b,
            b=>vessel.packed=b,b=>vessel.Splashed=b,b=>ThrottleManaged=b,b=>walk.HoldsMovement=b,
            b=>quadCutoff=b?4:0,b=>open=b,b=>SlidesOut=b,b=>reverse.Active=b,b=>atmosphere.Conflict=b,
            b=>retract=b,b=>trimFuelC=b?800:0,b=>Application.isFocused=!b,b=>GameSettings.THROTTLE_CUTOFF.Edge=b,
            b=>FlightInputHandler.state.mainThrottle=b?.46f:0,b=>quadN1D=b?.43f:ConcordeSystems.Idle
        }){
            change(true);TaxiConcorde();
            Require(vessel.ActionGroups.Brakes&&vessel.ctrlState.mainThrottle==0,"interlock");
            change(false);
        }
        InputLockManager.SetControlLock(ControlTypes.GROUP_BRAKES,"brake");
        TaxiConcorde();Require(vessel.ActionGroups.Brakes,"brake lock");
        InputLockManager.RemoveControlLock("brake");
        CheckPanel(true);
        CheckRunwayGuide();
        GUI.Reset(2);DepartureActions(560,450);GUI.Reset();
        Require(!vessel.ActionGroups.Brakes&&vessel.ctrlState.mainThrottle==.15f&&
            FlightInputHandler.state.mainThrottle==.15f,"pilot taxi request");
        vessel.srfSpeed=1;Hint("A/D steer. X for idle. Hold B to brake.");
        steeringC.Advance(-1,-1,1,.15f,true,.15f);
        Time.unscaledTime+=1;
        Require(StartReadout().Contains("NWS -"),"pedal indicator "+rollHint);
        for(int n=0;n<125;n++)steeringC.Advance(-1,-1,1,.15f,true,.02f);
        Hint("Tiller active. Release yaw to centre.");
        Time.unscaledTime+=1;
        Require(StartReadout().Contains(RVText.T("Tiller")+" -60°"),"tiller readout "+rollHint);
        vessel.ActionGroups.Brakes=true;Hint("Braking. X selects idle.");
        vessel.ActionGroups.Brakes=false;vessel.srfSpeed=0;
        engine=false;noseSelectorC=3;
        FlightInputHandler.state.mainThrottle=vessel.ctrlState.mainThrottle=.65f;
        OnActive();
        Require(engine&&noseSelectorC==3&&!vessel.ActionGroups.Brakes&&vessel.ctrlState.mainThrottle==.65f,
            "respect existing power and nose");
        FlightInputHandler.state.mainThrottle=vessel.ctrlState.mainThrottle=0;
        Console.WriteLine("PASS Concorde stage, four rotors, hydraulics, taxi request, braking and power interlocks");
    }
}
