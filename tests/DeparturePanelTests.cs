using System;
using System.Collections.Generic;
using UnityEngine;

// Record the production IMGUI rectangles. The camera and game services
// are test doubles. Both startup and taxi dispatch into the plugin code.
namespace UnityEngine
{
    enum EventType {Repaint,Layout}
    static class Event {internal static readonly Frame current=new Frame();}
    sealed class Frame {internal EventType type;}
    struct Rect
    {
        internal float x,y,w,h;
        internal Rect(float x,float y,float w,float h){this.x=x;this.y=y;this.w=w;this.h=h;}
    }
    static class GUI
    {
        internal static bool enabled=true;
        internal static int press=-1;
        internal static List<Rect> buttons=new List<Rect>();
        internal static string box;
        internal static void Box(Rect bounds,string message)=>box=message;
        internal static void Reset(int target=-1){press=target;buttons.Clear();box=null;}
        internal static bool Button(Rect bounds,string caption){
            if(string.IsNullOrEmpty(caption))throw new Exception("missing button text");
            buttons.Add(bounds);
            return enabled&&press==buttons.Count-1;
        }
    }
}

public sealed partial class RVJet
{
    bool panel;
    float wheelWeight=1;
    void TrackDeparture(float forward,float pitch,float dt)=>
        TrackDeparture(forward,pitch,dt,vessel.ctrlState.mainThrottle);
    void CheckRunwayGuide()
    {
        void Check(bool ok,string step){if(!ok)throw new Exception("runway advice "+step);}
        void Cue(string wanted){
            Check(RunCue()==wanted,"expected "+wanted+" got "+RunCue());
            Check(RunReadout().Contains(RVText.T(wanted)),"stale advice");
        }
        // Start with engines running, brakes applied and no power.
        Check(vessel.ActionGroups.Brakes&&AllOlympusReady,"test setup");
        trimFuelC=4500;
        Time.unscaledTime+=75;
        GUI.Reset();DrawStartProgress();
        Check(GUI.box!=null&&GUI.box.Contains("62 s")&&TaxiBlock()!=null,"trim countdown");
        trimFuelC=0;
        TrackDeparture(0,0,.02f);
        Check(RotateSpeed==94&&PrepareBlock()==null,"default setup "+PrepareBlock());
        vessel.tonnes=191;
        Time.unscaledTime+=1;TrackDeparture(0,0,.02f);
        Check(PrepareBlock()!=null&&RotateSpeed==0,"overweight limit");
        vessel.tonnes=174.38f;
        Time.unscaledTime+=1;TrackDeparture(0,0,.02f);
        Check(HeavyRun&&RotateSpeed==99,"full tanks");
        Check(RollMessage()==RVText.T("Heavy. Select 5° and arm four reheats."),"wet alert");
        vessel.srfSpeed=4;PrepareConcorde();
        Check(reheatArmedC==0,"speed inhibit");
        vessel.srfSpeed=0;quadCutoff=1;
        GUI.Reset(3);DepartureActions(560,450);
        Check(reheatArmedC==0,"cut engine");
        quadCutoff=0;noseSelectorC=0;
        GUI.Reset(3);DepartureActions(560,450);GUI.Reset();
        Check(reheatArmedC==15&&noseSelectorC==2&&vessel.ActionGroups.Brakes&&
            vessel.ctrlState.mainThrottle==0&&FlightInputHandler.state.mainThrottle==0,"power unchanged");
        vessel.ctrlState.mainThrottle=1;
        vessel.srfSpeed=6;TrackDeparture(6,0,.02f);
        Check(!runActive,"brake guard");
        vessel.ActionGroups.Brakes=false;
        TrackDeparture(6,0,.02f);
        Check(runActive,"no acceleration card");
        Cue("Check nose 5° and visor down.");
        reheatActiveC=15;noseDegreesC=5;visorTravelC=1;
        Cue("Accelerating. Keep the nose down.");
        vessel.tonnes=150;Time.unscaledTime+=1;
        Time.unscaledTime+=170;
        TrackDeparture(80,0,.02f);
        Check(runActive,"wall time must not abort takeoff");
        reheatActiveC=0;
        TrackDeparture(100,0,.02f,.8f);
        Cue("Takeoff power low. Check throttle.");
        TrackDeparture(100,0,.02f,1);
        Cue("Check actual reheat. Expect RH 4/4.");
        reheatActiveC=7;
        Cue("Check actual reheat. Expect RH 4/4.");
        reheatArmedC=0;reheatActiveC=0;
        Cue("Heavy. Check reheat and runway length.");
        reheatActiveC=reheatArmedC=15;
        trimFuelC=200;
        Cue("Wait for forward trim transfer.");
        trimFuelC=0;
        TrackDeparture(95,0,.02f);
        Check(RotateSpeed==99&&CountReheat(reheatActiveC)==4,"mass latch and reheat");
        Cue("Approaching rotation. Check speed.");
        TrackDeparture(99,0,.02f);
        Cue("Hold S to rotate.");
        TrackDeparture(109,10,.02f);
        Cue("Ease off S. Hold a shallow climb.");
        grounded=contact=false;
        vessel.Landed=false;
        vessel.verticalSpeed=1.7;
        TrackDeparture(112,9,.02f);
        Cue("Check for positive climb.");
        grounded=contact=true;TrackDeparture(111,11,.02f);
        grounded=contact=false;
        for(int i=0;i<31;i++)TrackDeparture(113,13,.02f);
        Cue("Climbing. G selects gear up.");
        retract=true;TrackDeparture(114,13,.02f);
        Check(!runActive&&!runArmed,"gear up handoff");
        retract=false;grounded=contact=true;vessel.verticalSpeed=0;
        vessel.ctrlState.mainThrottle=0;vessel.tonnes=155.7f;vessel.srfSpeed=0;
        vessel.ActionGroups.Brakes=true;
        TrackDeparture(0,0,.02f);
        Check(RotateSpeed==94,"weight refresh");
        Console.WriteLine("PASS Concorde runway advice, preselection, mass, power, brakes, rotation and climb");
    }
    void CheckPanel(bool ready)
    {
        void Check(bool ok,string what){if(!ok)throw new Exception("departure controls "+what);}
        bool brakes=vessel.ActionGroups.Brakes;
        float power=vessel.ctrlState.mainThrottle;
        foreach(int w in new[]{360,400,480,514,515,559,560}){
            GUI.Reset(1);
            DepartureActions(w,325);
            float right=0,lastY=0;
            foreach(var rect in GUI.buttons){
                if(rect.y!=lastY){right=0;lastY=rect.y;}
                Check(rect.x>=right+5&&rect.y>=110&&rect.w>=70&&rect.h>=24,"button spacing "+w);
                right=rect.x+rect.w;
                Check(right<=w-12&&rect.y+rect.h<=325-70,"window bounds");
            }
            Check(GUI.buttons.Count==4&&GUI.enabled&&GUI.box!=null,"button count");
            Check(engine,"start button");
            if(!ready)engine=false;
            Check(brakes==vessel.ActionGroups.Brakes&&power==vessel.ctrlState.mainThrottle,"no taxi on start");
        }
        GUI.Reset(0);DepartureActions(560,450);
        Check(walk.focused,"throttle focus");
        GUI.Reset(2);
        if(ready){
            InputLockManager.SetControlLock(ControlTypes.GROUP_BRAKES,"test");
            DepartureActions(560,450);
            InputLockManager.RemoveControlLock("test");
        }else DepartureActions(560,450);
        Check(brakes==vessel.ActionGroups.Brakes&&power==vessel.ctrlState.mainThrottle,"taxi disabled");
        GUI.Reset(2);
        GUI.enabled=false;DepartureActions(560,450);
        Check(!GUI.enabled&&brakes==vessel.ActionGroups.Brakes&&power==vessel.ctrlState.mainThrottle,"host disabled");
        GUI.enabled=true;
        GUI.Reset();
    }
    void CheckPreflightCard()
    {
        GUI.Reset();
        Event.current.type=EventType.Layout;
        DrawStartProgress();
        CheckCard(GUI.box==null&&!rollHelpShown);
        Event.current.type=EventType.Repaint;
        DrawStartProgress();
        CheckCard(GUI.box!=null&&rollHelpShown&&GUI.box.Contains("N1"));
        GUI.Reset();tutorialVisible=true;DrawStartProgress();
        CheckCard(GUI.box==null);
        tutorialVisible=false;
        Time.unscaledTime+=61;
        DrawStartProgress();
        CheckCard(GUI.box==null);
        void CheckCard(bool ok){if(!ok)throw new Exception("preflight overlay");}
    }
}
