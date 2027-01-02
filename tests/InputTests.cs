using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

// Deterministic substitutes for the input frame and active vessel only.
// The key handler, staging override and interlocks come from the plugin.
namespace UnityEngine
{
    sealed class DefaultExecutionOrder : Attribute
    {
        internal DefaultExecutionOrder(int value){ Order=value; }
        internal int Order { get; }
    }
    public class MonoBehaviour
    {
        public static implicit operator bool(MonoBehaviour instance)=>instance!=null;
        public int GetInstanceID()=>GetHashCode();
    }
    static class Application { internal static bool isFocused=true; }
    static class GUIUtility { internal static int keyboardControl; }
}
enum ControlTypes { PITCH=1,ROLL=4,THROTTLE=16,THROTTLE_CUT_MAX=32,CAMERAMODES=256, STAGING=512,GROUP_GEARS=1024,GROUP_BRAKES=2048 }
static class InputLockManager
{
    internal static readonly Dictionary<string,ControlTypes> Locks=new Dictionary<string,ControlTypes>();
    internal static void SetControlLock(ControlTypes type,string id)=>Locks.Add(id,type);
    internal static void RemoveControlLock(string id)
    {
        if(!Locks.Remove(id))throw new Exception("Removed unowned lock");
    }
    internal static bool IsLocked(ControlTypes type)=>!IsUnlocked(type);
    internal static bool IsUnlocked(ControlTypes type)
    {
        foreach(var value in Locks.Values)if((type&value)!=0)return false;
        return true;
    }
}
static class HighLogic { internal static bool LoadedSceneIsFlight=true; }
static class FlightDriver { internal static bool Pause; }
static class ReVehiclesBridge { internal static bool OtherUIBusy; }
namespace KSP.Localization
{
    static class Localizer { internal static string CurrentLanguage="en-us"; }
}
class BaseEvent { internal string guiName,name; }
class BaseField { internal string guiName; }
class BaseAction { internal KSPActionGroup actionGroup=KSPActionGroup.Gear;internal string guiName; }
static class ScreenMessages
{
    internal static string Last;
    internal static void PostScreenMessage(string msg,float seconds)=>Last=msg;
}
sealed class Binding
{
    internal bool Edge;
    internal bool GetKey(bool ignore)=>Edge;
    internal bool GetKeyDown(bool ignore)=>Edge;
}
static class GameSettings
{
    internal static Binding CAMERA_MODE=new Binding(),MODIFIER_KEY=new Binding();
    internal static Binding THROTTLE_UP=new Binding(),THROTTLE_DOWN=new Binding(),
        THROTTLE_CUTOFF=new Binding(),THROTTLE_FULL=new Binding();
}
sealed class Craft:MonoBehaviour
{
    internal bool Landed,Splashed,packed,IsControllable=true;
    internal double srfSpeed,verticalSpeed;
    internal float tonnes=155.7f;
    internal float GetTotalMass()=>tonnes;
    internal int situation=Vessel.Situations.PRELAUNCH;
    internal readonly Body mainBody=new Body();
    internal double atmDensity=1.22;
    internal sealed class Body {public bool atmosphereContainsOxygen=true;}
    internal readonly List<Part> GroundContacts=new List<Part>();
    internal int resets,updates;
    internal void ResetRBAnchor()=>resets++;
    internal void checkLanded()=>Landed=GroundContacts.Count>0;
    internal void UpdateLandedSplashed(){updates++;checkLanded();}
    internal readonly GroupState ActionGroups=new GroupState();
    internal readonly FlightCtrlState ctrlState=new FlightCtrlState();
}
sealed class Vessel {internal static class Situations {public const int PRELAUNCH=0;}}
static class FlightGlobals { internal static Craft ActiveVessel=new Craft(); }
public class CommandStub:MonoBehaviour
{
    internal bool stagingEnabled=true;
    internal int activations;
    public virtual void OnActive()=>activations++;
    public virtual bool IsStageable()=>false;
}
public sealed partial class RVJet:CommandStub
{
    internal bool stairs;
    internal void ToggleAirstairs()=>stairs=!stairs;
    string StairsLabel=>RVText.T(stairs?"1L stairs: selected":"1L stairs: off");
    internal readonly BaseEvent[] Events={new BaseEvent{guiName="Flight deck"},new BaseEvent{guiName="Foreign command"},new BaseEvent{name="ToggleAirstairs",guiName="1L stairs: off"}};
    internal readonly BaseField[] Fields={new BaseField{guiName="Livery"}};
    internal readonly ActionList Actions=new ActionList{new BaseAction{guiName="Toggle landing gear"}};
    internal bool guideChinese,guideLanguageChosen;
    internal void Refresh()=>RefreshLabels();
    internal class Provider { internal bool Conflict; }
    internal Provider atmosphere=new Provider();
    internal Part part=new Part();
    internal bool model=true,InCabin,owned=true,allow=true,tutorialVisible,engine,SlidesOut,open;
    internal float door;
    internal Craft vessel=FlightGlobals.ActiveVessel;
    internal bool GuideCapturesInput=>tutorialVisible&&guideHover;
    internal bool guideHover=true;
    bool OwnsActiveCommand()=>owned;
    internal bool SetCabinView(bool on)
    {
        if(!allow)return false;
        InCabin=on;
        return true;
    }
}
static class InputTests
{
    static void Check(bool value,string problem)
    {
        if(!value)throw new Exception(problem);
    }
    static void Main()
    {
        new RVJet().CheckGearInput();
        new RVJet().CheckPilotInput();
        new RVJet().CheckTaxi();
        new RVJet().CheckTwinColdStarts();
        var jet=new RVJet();
        var key=new RVCameraKey{Owner=jet};
        foreach(float sign in new[]{-1f,1f}){
            var drag=new AircraftInput.Drag();
            drag.Begin(AircraftInput.Grip.Throttle,0,1,600,400,900,.2f);
            drag.Rail(sign*160,-120);
            Check(drag.Sample(0,1,600+sign*80,340)&&Math.Abs(drag.Lever-.7f)<.0001f,"projected lever travel");
            Check(drag.Sample(0,1,600,400)&&Math.Abs(drag.Lever-.2f)<.0001f,"return along rail");
        }
        var handle=new AircraftInput.Lever();
        foreach(float axis in new[]{-1f,1f}){
            handle.Begin(true,0,8,4,0,300,400,axis*144,0);
            Check(!handle.Sample(4,0,300,430)&&!handle.Moved,"off-axis pointer cannot select a gate");
            for(int i=1;i<=8;i++){
                Check(handle.Sample(4,0,300+axis*18*i,400)&&handle.Selected==i,"nine flap detents");
                Check(!handle.Sample(4,0,300+axis*18*i-axis*9,400),"flap hysteresis");
            }
            Check(handle.Sample(4,0,300,400)&&handle.Selected==0,"flap return");
            Check(!handle.Sample(4,1,300,400)&&!handle.Held,"change seat cancels drag");
        }
        handle.Begin(false,1,3,6,1,180,120,0,90);
        Check(handle.Sample(6,1,180,179)&&handle.Selected==3,"speed brake full");
        Check(!handle.Sample(7,1,180,122)&&!handle.Held,"camera revision cancels speed brake");
        handle.Begin(true,0,8,4,0,300,400,0,0);
        Check(!handle.Held,"edge-on selector rail");
        Console.WriteLine("PASS opposing selector views, detents, hysteresis and cancellation");
        var knob=new AircraftInput.Press();
        knob.Begin(1,14,5,30,30,12);
        Check(knob.Target==14,"active plunger index");
        Check(!knob.Due(12.3f)&&knob.Repeat(1,14,5,12.4f)&&!knob.Due(12.41f),"hold threshold");
        Check(knob.Repeat(1,14,5,19)&&!knob.Repeat(1,14,5,19.01f),"one detent per frame after a stall");
        Check(!knob.End(1,14,5,30,30)&&knob.Target==-1,"no duplicate detent on release");
        knob.Begin(0,14,5,30,30,1);
        Check(!knob.Repeat(0,15,5,2)&&!knob.Held,"cancel on target change");
        knob.Begin(0,14,5,30,30,1);
        knob.Move(6,30,30);
        Check(!knob.Due(2)&&knob.Target==-1,"cancel on zoom or focus");
        knob.Begin(1,14,5,30,30,1);
        Check(knob.End(1,14,5,30,30),"short right tap");
        knob.Begin(0,14,5,30,30);
        Check(!knob.Due(500)&&knob.End(0,14,5,30,30),"switch never repeats");
        Console.WriteLine("PASS dial tap, hold, release, dropped frames, target and focus changes");
        var type=typeof(RVCameraKey);
        void Invoke(string callback)=>type.GetMethod(callback,BindingFlags.Instance|BindingFlags.NonPublic).Invoke(key,null);
        bool Free()=>InputLockManager.IsUnlocked(ControlTypes.CAMERAMODES);
        Check(type.GetCustomAttribute<DefaultExecutionOrder>().Order<0,"early camera callback");
        Invoke("Update");
        Check(!jet.InCabin&&Free(),"no unsolicited entry");
        GameSettings.CAMERA_MODE.Edge=true;
        foreach(var block in new Action<bool>[]{
            v=>jet.owned=!v,v=>jet.vessel.packed=v,v=>FlightDriver.Pause=v,
            v=>HighLogic.LoadedSceneIsFlight=!v,v=>Application.isFocused=!v,v=>ReVehiclesBridge.OtherUIBusy=v,
            v=>GameSettings.MODIFIER_KEY.Edge=v,v=>GUIUtility.keyboardControl=v?12:0,v=>jet.allow=!v,v=>jet.model=!v}){
            block(true);Invoke("Update");
            Check(!jet.InCabin&&Free(),"unavailable camera must fall through");
            block(false);
        }
        InputLockManager.SetControlLock(ControlTypes.CAMERAMODES,"foreign");
        Invoke("Update");Invoke("LateUpdate");
        Check(!jet.InCabin&&!Free()&&InputLockManager.Locks.Count==1,"foreign camera lock");
        InputLockManager.RemoveControlLock("foreign");
        Invoke("Update");
        Check(jet.InCabin&&!Free()&&InputLockManager.IsUnlocked(ControlTypes.STAGING),"enter and preserve staging");
        Invoke("LateUpdate");
        Check(Free(),"no next-frame lock");
        jet.tutorialVisible=true;Invoke("Update");Invoke("LateUpdate");
        Check(!jet.InCabin&&Free(),"C while reading tutorial");
        Invoke("Update");Invoke("LateUpdate");
        Check(jet.InCabin&&Free(),"return with tutorial open");
        jet.tutorialVisible=false;
        GameSettings.CAMERA_MODE=new Binding();
        Invoke("Update");
        Check(jet.InCabin&&Free(),"held or rebound key");
        GameSettings.CAMERA_MODE.Edge=true;
        Invoke("Update");
        Check(!jet.InCabin&&!Free(),"return from cockpit");
        Invoke("OnDisable");
        Check(Free(),"cleanup without late update");
        CommandStub command=jet;
        for(int m=0;m<256;m++){
            bool flag(int bit)=>(m&(1<<bit))!=0;
            string blockStart=AircraftInput.ColdStartBlock(flag(0),flag(1),flag(2),flag(3),!flag(4),!flag(5),!flag(6),flag(7));
            Check((blockStart==null)==(m==0),"cold start block "+m);
            if(blockStart!=null)Check(RVText.IsOurs(blockStart),"missing cold start translation "+blockStart);
        }
        Check(command.IsStageable(),"stage icon eligibility");
        foreach(var block in new Action<bool>[]{
            v=>jet.part=v?null:new Part(),v=>HighLogic.LoadedSceneIsFlight=!v,v=>jet.stagingEnabled=!v,
            v=>jet.SlidesOut=v,v=>jet.open=v,v=>jet.door=v?.01f:0,v=>jet.atmosphere.Conflict=v}){
            block(true);command.OnActive();
            Check(!jet.engine,"interlock");
            block(false);
        }
        command.OnActive();
        Check(jet.engine&&ScreenMessages.Last=="Engine start commanded","stage start");
        ScreenMessages.Last=null;
        command.OnActive();
        Check(jet.engine&&ScreenMessages.Last==null&&jet.activations==9,"repeat stage must not cut fuel");
        var blocked=new RVJet();
        bool stageReady=true;
        void StageOnce(){if(stageReady){stageReady=false;blocked.OnActive();}}
        blocked.door=.9f;StageOnce();blocked.door=0;StageOnce();
        Check(!blocked.engine&&blocked.activations==1&&ScreenMessages.Last.Contains("Stage used"),"blocked one-shot stage");
        blocked.ManualStart();Check(blocked.engine&&blocked.activations==1,"manual retry");
        blocked.engine=false;
        blocked.part.fuel=0;blocked.ManualStart();
        Check(!blocked.engine&&ScreenMessages.Last=="No LiquidFuel","empty feed");
        blocked.part.fuel=10;
        blocked.vessel.mainBody.atmosphereContainsOxygen=false;blocked.ManualStart();
        Check(!blocked.engine&&ScreenMessages.Last.Contains("oxygen"),"no oxygen");
        blocked.vessel.mainBody.atmosphereContainsOxygen=true;
        blocked.vessel.atmDensity=.01;blocked.ManualStart();
        Check(!blocked.engine&&ScreenMessages.Last.Contains("density"),"thin air");
        blocked.vessel.atmDensity=1.22;
        jet.Refresh();
        Check(jet.Events[0].guiName=="Flight deck"&&jet.guideLanguageChosen&&!jet.guideChinese,"default English");
        jet.ToggleAirstairs();
        KSP.Localization.Localizer.CurrentLanguage="zh-cn";
        jet.Refresh();
        Check(jet.Events[0].guiName=="驾驶舱面板"&&jet.Fields[0].guiName=="涂装"&&
            jet.Actions[0].guiName=="收放起落架"&&jet.guideChinese,"localized labels");
        Check(jet.Events[2].guiName=="左前登机梯已选用","dynamic event state");
        Check(jet.Events[1].guiName=="Foreign command"&&RVText.T("Unknown")== "Unknown","preserve external labels");
        Check(RVText.T("Engine start commanded")=="已发出发动机启动指令","startup message");
        RVText.Set(false);jet.Refresh();
        Check(jet.Events[0].guiName=="Flight deck"&&jet.Fields[0].guiName=="Livery"&&
            jet.Actions[0].guiName=="Toggle landing gear"&&jet.Events[2].guiName=="1L stairs: selected"&&!jet.guideChinese,"restore all English labels");
        RVText.Set(true);jet.Refresh();
        Check(jet.Events[0].guiName=="驾驶舱面板","repeated language override");
        Console.WriteLine("PASS language detection, session override, menu events, fields and actions");
        Console.WriteLine("PASS camera lifecycle, suppression, binding change, foreign lock, native activation callback and seven start guards (simulated host)");
    }
}
