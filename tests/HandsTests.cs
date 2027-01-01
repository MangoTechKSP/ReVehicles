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
        internal static float Min(float a,float b)=>Math.Min(a,b);
        internal static float Clamp(float f,float min,float max)=>Math.Max(min,Math.Min(max,f));
    }
    static class Screen { internal const int height=900,width=1440; }
    static class Input
    {
        internal static bool L,R,M,Release,Press;
        internal static Vector2 mousePosition;
        internal static bool GetMouseButtonDown(int n)=>n==0&&Press;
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
        internal bool Active=>true;
        internal bool HoldsMovement,focused;
        internal bool Show(bool model,int seat)=>model;
        internal void FocusControls()=>focused=true;
        internal bool WorldContains(Vector2 p)=>p.y>=0&&p.y<Screen.height-32;
        internal bool CanPoint=>Application.isFocused&&!FlightDriver.Pause&&!ReVehiclesBridge.OtherUIBusy;
    }
    bool airbus,ThrottleManaged;
    bool PanelPower=true,ManualThrust;
    bool GuidanceAvailable()=>owned&&Application.isFocused&&!vessel.packed&&!atmosphere.Conflict;
    sealed class Simulation {
        internal bool Active;
        internal Command Output;
        internal struct Command {internal float Throttle;}
        internal void Disconnect(string reason)=>Active=false;
    }
    readonly Simulation director=new Simulation();
    bool AutopilotOn=>director.Active;
    void CheckHandBack()
    {
        void Check(bool ok,string test){if(!ok)throw new Exception(test);}
        var ship=vessel;
        var raw=ship.ctrlState;
        void Start()
        {
            raw.mainThrottle=FlightInputHandler.state.mainThrottle=.18f;
            director.Output.Throttle=.71f;director.Active=true;
        }
        Start();
        DisengagePanel("Fuel interlock");
        Check(!director.Active&&raw.mainThrottle==.71f&&FlightInputHandler.state.mainThrottle==.71f,"fuel handback");
        Start();
        Check(!SelectAutoThrust(true,true)&&raw.mainThrottle==.71f&&director.Active,"button leaves AP active");
        Check(!SelectAutoThrust(false,true)&&SelectAutoThrust(false,false),"disconnect cannot rearm");
        Start();ManualThrust=true;
        DisengagePanel("Fuel switch");
        Check(raw.mainThrottle==.18f,"manual authority");
        ManualThrust=false;
        Start();director.Output.Throttle=float.NaN;
        Check(!HandBackPower()&&raw.mainThrottle==.18f,"invalid output");
        foreach(string mode in new[]{"normal","foreign","changed","control","swapped","cut","axis","autothrust"}){
            Start();walk.HoldsMovement=true;
            InputLockManager.SetControlLock(ControlTypes.THROTTLE,"walk");
            DisengagePanel("Manual");
            var shadow=PowerForPilot(raw);
            Check(shadow!=raw&&shadow.mainThrottle==.71f&&raw.mainThrottle==.18f&&
                FlightInputHandler.state.mainThrottle==.18f,"isolate walking power");
            walk.HoldsMovement=false;InputLockManager.RemoveControlLock("walk");
            if(mode=="foreign")InputLockManager.SetControlLock(ControlTypes.THROTTLE,"other");
            if(mode=="changed")owned=false;
            if(mode=="swapped")vessel=new Craft();
            if(mode=="control")vessel.IsControllable=false;
            if(mode=="cut")GameSettings.THROTTLE_CUTOFF.Edge=true;
            if(mode=="axis")FlightInputHandler.state.mainThrottle=.41f;
            ThrottleManaged=mode=="autothrust";
            PowerForPilot(vessel.ctrlState);
            Check(!deferredPower.HasValue&&raw.mainThrottle==(mode=="normal"?.71f:.18f)&&
                FlightInputHandler.state.mainThrottle==(mode=="normal"?.71f:mode=="axis"?.41f:.18f),"release "+mode);
            if(mode=="foreign")InputLockManager.RemoveControlLock("other");
            owned=true;vessel=ship;ship.IsControllable=true;
            ThrottleManaged=GameSettings.THROTTLE_CUTOFF.Edge=false;
        }
        director.Active=false;
        Console.WriteLine("PASS power handback, fuel interlock, walking lock and seven competing commands");
    }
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
        CheckHandBack();
        var throttle=AircraftInput.Grip.Throttle;
        var stick=AircraftInput.Grip.Column;
        void Check(bool value,string test){if(!value)throw new Exception(test);}
        var raw=vessel.ctrlState;
        FlightInputHandler.state.mainThrottle=raw.mainThrottle=.2f;raw.yaw=-.1f;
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
        Hold(throttle);FlightInputHandler.state.mainThrottle=.73f;
        DragGrip(new Vector2(400,376));
        Check(!grip.Held&&raw.mainThrottle==.2f&&FlightInputHandler.state.mainThrottle==.73f,"axis moved before first sample");
        FlightInputHandler.state.mainThrottle=raw.mainThrottle;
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
        Hold(throttle);Input.L=false;Input.Release=true;
        DragGrip(new Vector2(400,280));
        Check(!grip.Held&&Math.Abs(raw.mainThrottle-.5f)<1e-5,"fast throttle flick");
        Input.L=true;Input.Release=false;
        Hold(throttle);
        FlightInputHandler.state.mainThrottle=raw.mainThrottle=.05f;
        Input.L=false;Input.Release=true;DragGrip(new Vector2(400,280));
        Check(!grip.Held&&raw.mainThrottle==.05f,"physical input beats fast flick");
        Input.L=true;Input.Release=false;
        Hold(stick);DragGrip(new Vector2(500,300));
        pointerPress.Begin(0,2,walk.Revision,382,391);
        PauseFlightControls();
        Check(!grip.Held&&!pointerPress.Held&&quiet&&concordeControls.stopped,"pause callback clears held inputs");
        Console.WriteLine("PASS held yoke, isolated pitch/roll, stock throttle, pilot side, auto thrust and ten interruptions");
    }
}
