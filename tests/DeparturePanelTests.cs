using System;
using System.Collections.Generic;
using UnityEngine;

// Record the production IMGUI rectangles. ColdStart and the camera are
// boundaries in this harness. TaxiConcorde is the actual flight handler.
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
    int starts;
    void ColdStart()=>starts++;
    void CheckPanel(bool ready)
    {
        void Check(bool ok,string what){if(!ok)throw new Exception("departure controls "+what);}
        bool brakes=vessel.ActionGroups.Brakes;
        float power=vessel.ctrlState.mainThrottle;
        foreach(int w in new[]{360,400,480,514,515,559,560}){
            GUI.Reset(1);
            DepartureActions(w,325);
            float right=0;
            foreach(var rect in GUI.buttons){
                Check(rect.x>=right+5&&rect.y>=120&&rect.w>=70&&rect.h>=24,"button spacing "+w);
                right=rect.x+rect.w;
                Check(right<=w-12&&rect.y+rect.h<=325-70,"window bounds");
            }
            Check(GUI.buttons.Count==3&&GUI.enabled&&GUI.box!=null,"button count");
            Check(starts==(ready?0:1),"start enable");
            starts=0;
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
