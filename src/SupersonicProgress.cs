using UnityEngine;

public sealed partial class RVJet
{
    // Passive external readout. All interactive controls live in a window.
    void DrawStartProgress()
    {
        if(!IsConcorde||Event.current.type!=EventType.Repaint||!HighLogic.LoadedSceneIsFlight||
            !vessel||!part||!model||vessel.packed||vessel.ctrlState==null||(!runActive&&vessel.srfSpeed>15)||
            panel||tutorialVisible||FlightDriver.Pause||!OwnsActiveCommand()||ReVehiclesBridge.OtherUIBusy)return;
        if(!rollHelpShown&&!engine&&vessel.srfSpeed<.75&&SupportedForStart)ShowRollHelp();
        if(!runActive&&(Time.unscaledTime>=rollHintUntil||!SupportedForStart))return;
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
        GUI.enabled=enabled&&!runActive&&PrepareBlock()==null;
        float preset=narrow?174:218;
        if(GUI.Button(new Rect(14,h-207,preset,28),RVText.T(narrow?"5° nose + RH 1–4":PrepareButton)))PrepareConcorde();
        GUI.enabled=enabled;
        GUI.Box(new Rect(20+preset,h-207,w-34-preset,28),DepartureBrief(narrow));
    }

    float nextBrief;
    string brief;
    int briefMask=-1;
    string DepartureBrief(bool narrow)
    {
        int mask=reheatArmedC|(narrow?16:0)|(RVText.Chinese?32:0)|(engine?64:0);
        if(mask!=briefMask||Time.unscaledTime>=nextBrief){
            briefMask=mask;nextBrief=Time.unscaledTime+.5f;
            string rh="RH "+CountReheat(reheatArmedC)+"/4";
            string nose=noseDegreesC.ToString("F1")+"°";
            brief=!engine||RotateSpeed<=0?rh:narrow?
                nose+"  "+rh+"  "+RotateSpeed+" m/s":
                runMass.ToString("F1")+" t   "+nose+"   "+rh+"   "+RVText.T("Rotate")+" "+RotateSpeed+" m/s";
        }
        return brief;
    }
}
