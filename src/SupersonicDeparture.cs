using UnityEngine;

// Advice for the simulator's Concorde polar. This path never writes a
// pitch, gear, throttle or brake command. Reheat setup is a separate click.
public sealed partial class RVJet
{
    const string PrepareButton="5° nose + arm four reheats";
    float runPitch,runEas,runPower,climbingFor,runMass,nextWeightCheck,elapsedRun;
    bool runArmed,runActive;
    string lastRunCue;
    float RotateSpeed=>ConcordeSystems.RotateEas(runMass);
    bool HeavyRun=>runMass>ConcordeSystems.DryRunLimit;

    void TrackDeparture(float forwardEas,float pitch,float dt,float power)
    {
        runEas=forwardEas;
        runPitch=pitch;
        runPower=power;
        if(vessel!=FlightGlobals.ActiveVessel||!engine||retract||vessel.Splashed||reverse.Active){
            if(runActive)rollHintUntil=nextRollHint=0;
            runArmed=runActive=false;
            climbingFor=0;
            return;
        }
        if(grounded&&contact&&gear>.99f&&vessel.srfSpeed<3)runArmed=true;
        if(!runArmed&&!runActive)return;

        // Latch the mass as the ground roll starts. Read it in the physics
        // callback rather than once for each IMGUI layout and paint pass.
        if(!runActive&&grounded&&contact){
            if(runMass<=0||Time.unscaledTime>=nextWeightCheck){
                runMass=(float)vessel.GetTotalMass();
                nextWeightCheck=Time.unscaledTime+.5f;
            }
            if(forwardEas>=3&&vessel.srfSpeed>=3&&power>=.75f&&
                !vessel.ActionGroups[KSPActionGroup.Brakes]){
                runActive=true;
                nextRollHint=0;
                elapsedRun=0;
            }
        }
        if(!runActive)return;
        // Pausing or spending a long wall-clock interval at low FPS
        // cannot consume the physics-time departure window.
        elapsedRun+=dt;
        climbingFor=ConcordeSystems.ClimbTime(climbingFor,!contact&&!grounded&&!vessel.Landed,
            (float)vessel.verticalSpeed,dt);
        if((forwardEas<2&&contact)||climbingFor>18||elapsedRun>=120){
            runActive=runArmed=false;
            climbingFor=0;
            nextRollHint=0;
        }
    }

    string RunCue()
    {
        if(!vessel.IsControllable)return "No control. Check crew, power and connection.";
        if(walk.HoldsMovement)return "Return to a pilot seat";
        if(quadCutoff!=0||netThrust<=0)return "Check HP valves and thrust.";
        if(AutopilotOn)return "Autopilot engaged";
        if(climbingFor>=ConcordeSystems.ConfirmClimb&&GearBlocked()==null)return "Climbing. G selects gear up.";
        if(!contact)return runPitch>=ConcordeSystems.ReleasePitch?
            "Ease off S. Hold a shallow climb.":"Check for positive climb.";
        if(vessel.ActionGroups[KSPActionGroup.Brakes])return "Brakes on. Check power.";
        if(runPitch>=ConcordeSystems.ReleasePitch)return "Ease off S. Hold a shallow climb.";
        if(ConcordeSystems.AwaitTrim(trimFuelC))return "Wait for forward trim transfer.";
        if(!(runPower>=.98f))return "Takeoff power low. Check throttle.";
        if(RotateSpeed<=0)return "Weight outside the tested range.";
        if(noseSelectorC!=2||noseDegreesC<4.9f||noseDegreesC>5.1f||visorTravelC<.99f)
            return "Check nose 5° and visor down.";
        if(HeavyRun&&reheatArmedC!=15)return "Heavy. Check reheat and runway length.";
        if((HeavyRun||reheatArmedC!=0)&&reheatActiveC!=15)
            return "Check actual reheat. Expect RH 4/4.";
        if(runEas>=RotateSpeed)return "Hold S to rotate.";
        if(runEas>=RotateSpeed-8)return "Approaching rotation. Check speed.";
        return "Accelerating. Keep the nose down.";
    }

    string RunReadout()
    {
        string cue=RunCue();
        if(cue==lastRunCue&&Time.unscaledTime<nextRollHint&&hintChinese==RVText.Chinese&&rollHint!=null)
            return rollHint;
        lastRunCue=cue;
        hintChinese=RVText.Chinese;
        nextRollHint=Time.unscaledTime+.1f;
        return rollHint=string.Format("{0:F1} t    EAS {1:F0} / {2:F0} m/s    {3:F1}°    {4:F1} m/s ↑\n"+
            "{5:F0} kN     RH {6}/4     {7} {8:F1}°\n{9}",
            runMass,runEas,RotateSpeed,runPitch,vessel.verticalSpeed,
            netThrust,CountReheat(reheatActiveC),RVText.T("Nose"),noseDegreesC,RVText.T(cue));
    }
    static int CountReheat(int mask)=>(mask&1)+((mask>>1)&1)+((mask>>2)&1)+((mask>>3)&1);

    string PrepareBlock()
    {
        string reason=TaxiBlock();
        if(reason!=null)return reason;
        if(!concordeServices.Essential||!concordeServices.Nose(true))
            return "Check ground contact, speed and hydraulics";
        if(RotateSpeed<=0)
            return "Weight outside the tested range.";
        return null;
    }

    [KSPEvent(guiActive=false,guiName=PrepareButton)]
    public void PrepareConcorde()
    {
        string blocked=PrepareBlock();
        if(blocked!=null){
            if(vessel&&vessel==FlightGlobals.ActiveVessel)ScreenMessages.PostScreenMessage(RVText.T(blocked),4);
            return;
        }
        SelectNoseC(2);
        reheatArmedC=15;
        ShowRollHelp();
        ScreenMessages.PostScreenMessage(RVText.T("5° selected. Four reheats armed. Check nose before power."),5);
    }
}
