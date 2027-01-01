using UnityEngine;

public sealed partial class RVJet
{
    AircraftInput.Press pointerPress;
    AircraftInput.Drag grip;
    AircraftInput.Lever selector;
    readonly FlightCtrlState handFlight=new FlightCtrlState();

    float? deferredPower;
    object powerOwner;
    float initialInput;
    readonly FlightCtrlState pendingFlight=new FlightCtrlState();

    void ClearPowerTransfer()
    {
        deferredPower=null;
        powerOwner=null;
    }
    // If the cabin owns the walking lock, the last command belongs to
    // this part only. Publish it once on unlock if it is still ours.
    bool HandBackPower()
    {
        ClearPowerTransfer();
        if(!PanelPower||ManualThrust||!GuidanceAvailable()||!vessel.IsControllable||
            FlightInputHandler.state==null||vessel.ctrlState==null)return false;
        float last=director.Output.Throttle;
        if(float.IsNaN(last)||float.IsInfinity(last))return false;
        last=Mathf.Clamp(last,0,1);
        if(walk.HoldsMovement){
            deferredPower=last;
            powerOwner=vessel;
            initialInput=FlightInputHandler.state.mainThrottle;
            return false;
        }
        if(!CanSetHandThrottle())return false;
        FlightInputHandler.state.mainThrottle=vessel.ctrlState.mainThrottle=last;
        return true;
    }
    FlightCtrlState PowerForPilot(FlightCtrlState raw)
    {
        if(!deferredPower.HasValue)return raw;
        if(!ReferenceEquals(powerOwner,vessel)||!GuidanceAvailable()||!vessel.IsControllable||
            FlightInputHandler.state==null||ThrottleManaged){
            ClearPowerTransfer();return raw;
        }
        float power=deferredPower.Value;
        if(walk.HoldsMovement){
            pendingFlight.CopyFrom(raw);
            pendingFlight.mainThrottle=power;
            return pendingFlight;
        }
        ClearPowerTransfer();
        if(CanSetHandThrottle()&&System.Math.Abs(FlightInputHandler.state.mainThrottle-initialInput)<.0001f)
            FlightInputHandler.state.mainThrottle=vessel.ctrlState.mainThrottle=raw.mainThrottle=power;
        return raw;
    }
    void DisengagePanel(string reason)
    {
        if(!AutopilotOn)return;
        HandBackPower();
        director.Disconnect(reason);
    }
    bool SelectAutoThrust(bool current,bool disconnectOnly)
    {
        if(current&&AutopilotOn)HandBackPower();
        return !current&&!disconnectOnly;
    }

    bool CanDrag(AircraftInput.Grip kind,int station)
    {
        if(!walk.CanPoint||walk.Seat<0||walk.Seat>1||!OwnsActiveCommand()||!vessel.IsControllable||
           vessel.packed||GuideCapturesInput||atmosphere.Conflict)return false;
        if(kind==AircraftInput.Grip.Throttle)return !ThrottleManaged&&CanSetHandThrottle();
        return (!airbus||walk.Seat==station)&&
            !InputLockManager.IsLocked(ControlTypes.PITCH|ControlTypes.ROLL);
    }
    static bool CanSetHandThrottle()=>FlightInputHandler.state!=null&&
                !InputLockManager.IsLocked(ControlTypes.THROTTLE|ControlTypes.THROTTLE_CUT_MAX)&&
                !GameSettings.THROTTLE_CUTOFF.GetKey(false)&&!GameSettings.THROTTLE_FULL.GetKey(false)&&
                !GameSettings.THROTTLE_UP.GetKey(false)&&!GameSettings.THROTTLE_DOWN.GetKey(false);
    void CancelPointer(){gearHand.Cancel();selector.Cancel();grip.Cancel();pointerPress.Cancel();}
    void PauseFlightControls()
    {
        CancelPointer();
        SilenceWarnings();
        if(concordeControls)concordeControls.Stop();
    }
    // Never leave a pitch or roll value in the stock input buffer. The
    // current aircraft samples the held grip only for its own physics tick.
    FlightCtrlState PilotControls(FlightCtrlState raw)
    {
        if(grip.Kind!=AircraftInput.Grip.Column||!grip.Moved)return raw;
        if(!CanDrag(grip.Kind,grip.Seat)||!Input.GetMouseButton(0)||
            !grip.Current(walk.Seat,walk.Revision)){grip.Cancel();return raw;}
        handFlight.CopyFrom(raw);
        handFlight.pitch=Mathf.Clamp(raw.pitch+grip.Pitch,-1,1);
        handFlight.roll=Mathf.Clamp(raw.roll+grip.Roll,-1,1);
        return handFlight;
    }
    // A held instrument must survive unrelated IMGUI layout/repaint passes.
    // Read actual button edges only once, including release outside a control.
    void StepCockpitPointer()
    {
        if(!walk.CanPoint||!model||GuideCapturesInput){CancelPointer();return;}
        var p=new Vector2(Input.mousePosition.x,Screen.height-Input.mousePosition.y);
        pointerPress.Move(walk.Revision,p.x,p.y);
        if(gearHand.Held){
            if(DragGear(p))ClickPanel(gearNode.Center);
            return;
        }
        if(grip.Held){DragGrip(p);return;}
        if(selector.Held&&DragStandHandle(p))return;
        // Clip new presses, not an existing grab. A release over the
        // toolbar must reach the captured lever before any new target.
        if(!walk.WorldContains(p)||PanelContains(p)){CancelPointer();return;}
        if(pointerPress.Due(Time.unscaledTime)&&Input.GetMouseButton(pointerPress.Button)){
            PointAtCockpit(p,pointerPress.Button,false,true);
            return;
        }
        for(int button=0;button<2;button++){
            if(Input.GetMouseButtonDown(button))PointAtCockpit(p,button,true);
            // A slow frame can report both press and release. Do not
            // strand the captured lever until another unrelated click.
            if(gearHand.Held){
                if(Input.GetMouseButtonUp(0)&&DragGear(p))ClickPanel(gearNode.Center);
                return;
            }
            if(grip.Held){if(Input.GetMouseButtonUp(0))DragGrip(p);return;}
            if(selector.Held&&(!Input.GetMouseButtonUp(0)||DragStandHandle(p)))return;
            if(Input.GetMouseButtonUp(button)&&pointerPress.Button==button){
                PointAtCockpit(p,button,false);
                pointerPress.Cancel();
            }
        }
    }
    void DragGrip(Vector2 p)
    {
        // Yield before sampling, including a release coincident with a cut,
        // full power command or a change to the physical throttle axis.
        // If a fast throttle drag has no intermediate frame, sample the
        // release position once. A held drag retains its last power setting.
        bool release=Input.GetMouseButtonUp(0);
        bool quick=release&&!grip.Moved&&grip.Kind==AircraftInput.Grip.Throttle;
        if((!quick&&(!Input.GetMouseButton(0)||release))||Input.GetMouseButton(1)||Input.GetMouseButton(2)||
           !CanDrag(grip.Kind,grip.Seat)||grip.Kind==AircraftInput.Grip.Throttle&&
           System.Math.Abs(FlightInputHandler.state.mainThrottle-grip.Lever)>.0001f){grip.Cancel();return;}
        if(grip.Sample(walk.Seat,walk.Revision,p.x,p.y)&&grip.Kind==AircraftInput.Grip.Throttle){
            // The stock handler seeds its next tick from this normalized
            // state. On release, standard axis and keyboard controls resume.
            FlightInputHandler.state.mainThrottle=grip.Lever;
            vessel.ctrlState.mainThrottle=grip.Lever;
        }
        if(release)grip.Cancel();
    }
}
