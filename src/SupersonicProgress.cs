using UnityEngine;
public sealed partial class RVJet
{
    // Render a compact, noninteractive readout while the simulator
    // starter is working. The text is also available in Flight deck.
    string RollMessage()
    {
        if(!engine)return RVText.T("Start engines");
        if(quadCutoff!=0)return RVText.T("Check HP valves. Four engines required for taxi assist.");
        if(!AllOlympusReady)return RVText.T("Starting four engines. Allow about 5 seconds.");
        if(netThrust<=0)return RVText.T("No thrust");
        if(walk.HoldsMovement)return RVText.T("Return to a pilot seat");
        if(vessel.ActionGroups[KSPActionGroup.Brakes])
            return RVText.T("Brakes ON. Release the stock brakes to move.");
        if(vessel.ctrlState.mainThrottle<.02f)
            return RVText.T("Idle. Shift adds power. Z selects full power.");
        if(vessel.srfSpeed<.5)return RVText.T("Power rising. Check gear load if stationary.");
        return RVText.T("Rolling. X selects idle. Hold B to brake.");
    }
    void DrawStartProgress()
    {
        if(!IsConcorde||Time.unscaledTime>=rollHintUntil||Event.current.type!=EventType.Repaint||
            !engine||!vessel||vessel.packed||vessel.srfSpeed>15||vessel!=FlightGlobals.ActiveVessel||
            panel||tutorialVisible||FlightDriver.Pause||MapView.MapIsEnabled||ReVehiclesBridge.OtherUIBusy)return;
        if(Time.unscaledTime>=nextRollHint||rollHint==null){
            nextRollHint=Time.unscaledTime+.2f;
            rollHint=string.Format("OLYMPUS   N1   {0:P0}    {1:P0}    {2:P0}    {3:P0}\n{4:F1} kN    {5} {6:P0}    {7}   {8:F1} m/s\n{9}",
                quadN1A,quadN1B,quadN1C,quadN1D,netThrust,RVText.T("Throttle"),vessel.ctrlState.mainThrottle,
                RVText.T(vessel.ActionGroups[KSPActionGroup.Brakes]?"Brake ON":"Brake OFF"),vessel.srfSpeed,RollMessage());
        }
        GUI.Box(new Rect(10,108,Mathf.Min(412,Screen.width-20),69),rollHint);
    }
}
