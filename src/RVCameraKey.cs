using UnityEngine;

// PartModule.OnUpdate runs after some stock input handlers. Claim the *one*
// unmodified camera-mode key edge before CameraManager.Update and release
// it in LateUpdate. KSP retains map controls, modifiers and the stage key.
[DefaultExecutionOrder(-16000)]
internal sealed class RVCameraKey : MonoBehaviour
{
    internal RVJet Owner;
    string frameLock;

    void Update()
    {
        Release();
        if(!Owner||!Owner.CameraKeyAvailable||!InputLockManager.IsUnlocked(ControlTypes.CAMERAMODES)
            ||GameSettings.MODIFIER_KEY.GetKey(false)||!GameSettings.CAMERA_MODE.GetKeyDown(false))return;
        if(!Owner.SetCabinView(!Owner.InCabin))return;
        frameLock="ReVehicles.CameraMode."+GetInstanceID();
        InputLockManager.SetControlLock(ControlTypes.CAMERAMODES,frameLock);
    }
    void LateUpdate()=>Release();
    void OnDisable()=>Release();
    void Release()
    {
        if(frameLock==null)return;
        InputLockManager.RemoveControlLock(frameLock);
        frameLock=null;
    }
}

public sealed partial class RVJet
{
    internal bool CameraKeyAvailable=>HighLogic.LoadedSceneIsFlight&&model&&vessel&&
        !vessel.packed&&OwnsActiveCommand()&&Application.isFocused&&!FlightDriver.Pause&&
        !ReVehiclesBridge.OtherUIBusy&&GUIUtility.keyboardControl==0;

    // Only KSP activates this module. Never read the physical space bar here.
    public override bool IsStageable()=>true;
    public override void OnActive()
    {
        base.OnActive();
        if(HighLogic.LoadedSceneIsFlight&&part&&vessel&&stagingEnabled&&!engine)
            RequestStart(true);
    }

    bool HasStartFuel()
    {
        var fuel=PartResourceLibrary.Instance.GetDefinition("LiquidFuel");
        if(fuel==null)return false;
        part.GetConnectedResourceTotals(fuel.id,out double amount,out double capacity,true);
        return amount>0;
    }

    string StartRefusal()
    {
        var result=AircraftInput.Start(engine,SlidesOut,open||door>.001f,atmosphere.Conflict);
        return result==AircraftInput.StartResult.Slides?"Service the evacuation slides first":
            result==AircraftInput.StartResult.Doors?"Close all exterior doors first":
            result!=AircraftInput.StartResult.Start?"Engine start blocked by conflicting aerodynamic providers":
            !vessel.mainBody.atmosphereContainsOxygen||!(vessel.atmDensity>=.02)?"Insufficient oxygen or air density":
            !HasStartFuel()?"No LiquidFuel":null;
    }

    void RequestStart(bool staged=false)
    {
        if(engine)return;
        if(staged&&IsConcorde){
            stageSpent=true;
            if(vessel==FlightGlobals.ActiveVessel&&SupportedForStart)ShowRollHelp();
        }
        string reason=StartRefusal();
        if(reason==null){
            engine=true;
            StartIndication(staged);
            if(vessel==FlightGlobals.ActiveVessel)ScreenMessages.PostScreenMessage(RVText.T("Engine start commanded"),2);
        }else if(vessel==FlightGlobals.ActiveVessel){
            // KSP already advanced the stage before OnActive. Do not
            // rewind it or fire other modules on a subsequent key press.
            string hint=staged?"\n"+RVText.T("Stage used. Correct the fault, then right-click the aircraft to start engines."):"";
            ScreenMessages.PostScreenMessage(RVText.T(reason)+hint,staged?7:4);
        }
    }
}
