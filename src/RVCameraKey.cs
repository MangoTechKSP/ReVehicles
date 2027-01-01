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
        !ReVehiclesBridge.OtherUIBusy&&!tutorialVisible&&GUIUtility.keyboardControl==0;

    // Only KSP activates this module. Never read the physical space bar here.
    public override bool IsStageable()=>true;
    public override void OnActive()
    {
        base.OnActive();
        if(HighLogic.LoadedSceneIsFlight&&part&&vessel&&stagingEnabled&&!engine)
            RequestStart();
    }
    void RequestStart()
    {
        var result=AircraftInput.Start(engine,SlidesOut,open||door>.001f,atmosphere.Conflict);
        if(result==AircraftInput.StartResult.Running)return;
        if(result==AircraftInput.StartResult.Start){
            engine=true;
            if(vessel==FlightGlobals.ActiveVessel)ScreenMessages.PostScreenMessage(RVText.T("Engine start commanded"),2);
            return;
        }
        if(vessel==FlightGlobals.ActiveVessel)
            ScreenMessages.PostScreenMessage(RVText.T(result==AircraftInput.StartResult.Slides?
                "Service the evacuation slides first":result==AircraftInput.StartResult.Doors?
                "Close all exterior doors first":"Engine start blocked by conflicting aerodynamic providers"),4);
    }
}
