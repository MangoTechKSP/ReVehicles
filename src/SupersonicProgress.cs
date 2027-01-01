using UnityEngine;

public sealed partial class RVJet
{
    // Passive external readout. All interactive controls live in a window.
    void DrawStartProgress()
    {
        if(!IsConcorde||Event.current.type!=EventType.Repaint||!HighLogic.LoadedSceneIsFlight||
            !vessel||!part||!model||vessel.packed||vessel.ctrlState==null||vessel.srfSpeed>15||
            panel||tutorialVisible||FlightDriver.Pause||!OwnsActiveCommand()||ReVehiclesBridge.OtherUIBusy)return;
        if(!rollHelpShown&&!engine&&vessel.srfSpeed<.75&&SupportedForStart)ShowRollHelp();
        if(Time.unscaledTime>=rollHintUntil||!SupportedForStart)return;
        GUI.Box(new Rect(10,108,Mathf.Min(450,Screen.width-20),72),StartReadout());
    }

    // Keep separate button positions so a double click on start can never
    // turn into a brake release. This row stays fixed when the guide scrolls.
    void DepartureActions(float w,float h)
    {
        GUI.Box(new Rect(14,h-175,w-28,72),StartReadout());
        bool narrow=w<515;
        float focus=Mathf.Min(104,(w-40)*.22f);
        if(GUI.Button(new Rect(14,h-100,focus,28),RVText.T("Throttles"))){
            int seat=walk.Active&&walk.Seat==1?1:0;
            panel=false;
            CancelPointer();
            if(walk.Show(model,seat))walk.FocusControls();
        }
        bool enabled=GUI.enabled;
        float start=Mathf.Min(152,(w-40)*.29f);
        GUI.enabled=enabled&&!engine&&SupportedForStart&&vessel.srfSpeed<.75&&
            vessel.IsControllable&&!walk.HoldsMovement&&!FlightDriver.Pause&&!ReVehiclesBridge.OtherUIBusy&&
            !InputLockManager.IsLocked(ControlTypes.GROUP_BRAKES)&&CanSetHandThrottle();
        if(GUI.Button(new Rect(20+focus,h-100,start,28),RVText.T(narrow?"Cold start":"One-click cold start")))ColdStart();
        GUI.enabled=enabled&&engine&&TaxiBlock()==null;
        if(GUI.Button(new Rect(26+focus+start,h-100,w-40-focus-start,28),
                RVText.T(narrow?"Brakes off + 15%":"Release brakes + 15% power")))TaxiConcorde();
        GUI.enabled=enabled;
    }
}
