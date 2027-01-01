using System;
using UnityEngine;

namespace UnityEngine
{
    struct Vector2
    {
        internal float x,y;
        internal Vector2(float x,float y){this.x=x;this.y=y;}
    }
    static class Mathf
    {
        internal static float Clamp(float f,float min,float max)=>Math.Max(min,Math.Min(max,f));
    }
    static class Input
    {
        internal static bool L,R,M,Release;
        internal static bool GetMouseButton(int n)=>n==0?L:n==1?R:M;
        internal static bool GetMouseButtonUp(int n)=>n==0&&Release;
    }
}
sealed class FlightCtrlState
{
    internal float mainThrottle,pitch,roll,yaw;
    internal void CopyFrom(FlightCtrlState source)
    {
        mainThrottle=source.mainThrottle;
        pitch=source.pitch;roll=source.roll;yaw=source.yaw;
    }
}
static class FlightInputHandler
{
    internal static FlightCtrlState state=new FlightCtrlState();
}
public sealed partial class RVJet
{
    sealed class View
    {
        internal int Seat=0,Revision=0;
        internal bool CanPoint=>Application.isFocused&&!FlightDriver.Pause&&!ReVehiclesBridge.OtherUIBusy;
    }
    bool airbus,ThrottleManaged;
    sealed class SwitchAudio:MonoBehaviour
    {
        internal bool stopped;
        internal void Stop()=>stopped=true;
    }
    readonly SwitchAudio concordeControls=new SwitchAudio();
    bool quiet;
    void SilenceWarnings()=>quiet=true;
    readonly View walk=new View();
    internal void CheckPilotInput()
    {
        var throttle=AircraftInput.Grip.Throttle;
        var stick=AircraftInput.Grip.Column;
        void Check(bool value,string test){if(!value)throw new Exception(test);}
        var raw=vessel.ctrlState;
        raw.mainThrottle=.2f;raw.yaw=-.1f;
        Input.L=true;
        void Hold(AircraftInput.Grip kind)
        {
            Check(CanDrag(kind,0),"unexpected lock");
            grip.Begin(kind,0,walk.Revision,400,400,1000,raw.mainThrottle);
        }
        Hold(stick);
        DragGrip(new Vector2(480,560));
        var held=PilotControls(raw);
        Check(held.pitch==1&&Math.Abs(held.roll-.5f)<1e-5&&held.yaw==raw.yaw,"two-axis hand input");
        Check(raw.pitch==0&&raw.roll==0&&held.mainThrottle==raw.mainThrottle,"pitch or roll leaked");
        Input.L=false;
        Check(PilotControls(raw)==raw&&!grip.Held,"spring return");
        Input.L=true;
        foreach(var interrupt in new Action<bool>[] {
            b=>FlightDriver.Pause=b,b=>Application.isFocused=!b,b=>ReVehiclesBridge.OtherUIBusy=b,
            b=>owned=!b,b=>vessel.IsControllable=!b,b=>vessel.packed=b,
            b=>tutorialVisible=b,b=>atmosphere.Conflict=b,b=>walk.Seat=b?-1:0,
            b=>walk.Revision=b?1:0
        }){
            Hold(stick);DragGrip(new Vector2(300,350));
            interrupt(true);
            Check(PilotControls(raw)==raw&&!grip.Held,"lost authority must release");
            interrupt(false);
            Hold(throttle);interrupt(true);
            DragGrip(new Vector2(400,100));
            Check(!grip.Held&&raw.mainThrottle==.2f,"inactive throttle");
            interrupt(false);
        }
        airbus=true;
        Check(CanDrag(stick,0)&&!CanDrag(stick,1),"sidestick ownership");
        airbus=false;
        ThrottleManaged=true;
        Check(!CanDrag(throttle,0)&&CanDrag(stick,0),"automatic thrust guard");
        ThrottleManaged=false;
        InputLockManager.SetControlLock(ControlTypes.ROLL|ControlTypes.THROTTLE,"foreign");
        Check(!CanDrag(throttle,0)&&!CanDrag(stick,0),"control locks");
        InputLockManager.RemoveControlLock("foreign");
        Hold(throttle);Input.R=true;DragGrip(new Vector2(400,100));Input.R=false;
        Check(!grip.Held&&raw.mainThrottle==.2f,"look conflict");
        Hold(throttle);Input.M=true;DragGrip(new Vector2(400,100));Input.M=false;
        Check(!grip.Held&&raw.mainThrottle==.2f,"pan conflict");
        Hold(throttle);DragGrip(new Vector2(400,280));
        Check(Math.Abs(raw.mainThrottle-.7f)<1e-5&&FlightInputHandler.state.mainThrottle==raw.mainThrottle,"stock throttle path");
        Input.L=false;Input.Release=true;
        DragGrip(new Vector2(400,256));
        Check(!grip.Held&&Math.Abs(raw.mainThrottle-.7f)<1e-5,"release retains power");
        Input.Release=false;
        Input.L=true;
        foreach(var key in new[]{GameSettings.THROTTLE_CUTOFF,GameSettings.THROTTLE_FULL,
                                 GameSettings.THROTTLE_DOWN,GameSettings.THROTTLE_UP}){
            Hold(throttle);DragGrip(new Vector2(400,360));
            key.Edge=true;
            float last=raw.mainThrottle;
            DragGrip(new Vector2(400,470));
            Check(!grip.Held&&raw.mainThrottle==last&&!CanDrag(throttle,0),"stock binding wins");
            key.Edge=false;
        }
        Hold(throttle);DragGrip(new Vector2(400,530));
        Check(!grip.Sample(0,0,405,530),"no throttle repeat on transverse motion");
        FlightInputHandler.state.mainThrottle=raw.mainThrottle=0;
        DragGrip(new Vector2(400,460));
        Check(!grip.Held&&raw.mainThrottle==0&&FlightInputHandler.state.mainThrottle==0,"physical throttle takeover");
        Hold(throttle);DragGrip(new Vector2(400,220));
        FlightInputHandler.state.mainThrottle=raw.mainThrottle=0;
        Input.L=false;Input.Release=true;
        DragGrip(new Vector2(400,90));
        Check(!grip.Held&&raw.mainThrottle==0&&FlightInputHandler.state.mainThrottle==0,"cut on release");
        Input.L=true;Input.Release=false;
        Hold(stick);DragGrip(new Vector2(500,300));
        pointerPress.Begin(0,2,walk.Revision,382,391);
        PauseFlightControls();
        Check(!grip.Held&&!pointerPress.Held&&quiet&&concordeControls.stopped,"pause callback clears held inputs");
        Console.WriteLine("PASS held yoke, isolated pitch/roll, stock throttle, pilot side, auto thrust and ten interruptions");
    }
}
