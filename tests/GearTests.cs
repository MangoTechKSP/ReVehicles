using System;
using UnityEngine;

namespace UnityEngine
{
    static class Time { public static float unscaledTime; }
}

[Flags] public enum KSPActionGroup { None=0, Gear=1, Custom01=2 }
public enum KSPActionType { Activate, Deactivate, Toggle }
public struct KSPActionParam {public KSPActionGroup group;public KSPActionType type;}
class KSPEvent : Attribute { public bool guiActive;public string guiName; }
class KSPAction : Attribute { public KSPAction(string name,KSPActionGroup group){} }
sealed class ActionList : System.Collections.Generic.List<BaseAction>
{
    public BaseAction this[string name]=>name=="GearAction"?this[0]:null;
}
sealed class GroupState
{
    internal bool Down;
    internal bool this[KSPActionGroup group]{
        get=>Down;
        set{if(group!=KSPActionGroup.Gear)throw new Exception("unexpected action");Down=value;}
    }
}

public sealed partial class RVJet
{
    bool contact,retract,gearNeutralC,IsConcorde;
    float gear=1;
    bool OwnsFlightCommand()=>owned;

    internal void CheckGearInput()
    {
        void Require(bool ok,string what){if(!ok)throw new Exception("gear "+what);}
        void Edge(bool released){Input.L=!released;Input.Release=released;}
        void Grab(){Edge(false);GrabGear(new Vector2(500,360),60);}
        bool Release(float x,float y){Edge(true);return DragGear(new Vector2(x,y));}
        void Stock(bool down){
            vessel.ActionGroups.Down=down;
            GearAction(new KSPActionParam{group=KSPActionGroup.Gear,type=down?KSPActionType.Activate:KSPActionType.Deactivate});
        }
        walk.Seat=0;walk.Revision=12;
        SyncGearGroup();
        Require(vessel.ActionGroups.Down,"initial stock indication");
        Time.unscaledTime=2;
        contact=true;
        Grab();
        Require(!DragGear(new Vector2(500,308))&&HandlePosition>.85f&&HandlePosition<.95f,"ground tug");
        Require(Release(500,310)&&!retract&&vessel.ActionGroups.Down&&gearNotice.Contains("Weight"),"ground interlock");
        Time.unscaledTime=3;
        Require(HandlePosition==1,"return on lock");
        Stock(false);
        Require(!retract&&vessel.ActionGroups.Down,"reject G and reset indicator");
        contact=false;
        foreach(Action<bool> inhibit in new Action<bool>[]{
            v=>vessel.Landed=v,v=>vessel.Splashed=v,v=>SlidesOut=v,v=>door=v?.8f:0,v=>open=v}){
            inhibit(true);Gear();Require(!retract&&vessel.ActionGroups.Down,"protected");inhibit(false);
        }
        for(int s=0;s<2;s++){
            walk.Seat=s;
            Grab();Require(Release(501,362)&&retract&&!vessel.ActionGroups.Down,"tap");
            Grab();Require(!DragGear(new Vector2(509,390))&&HandlePosition>.45f&&HandlePosition<.55f,"halfway");
            Require(Release(515,411)&&!retract&&vessel.ActionGroups.Down,"lower");
            Grab();Require(!Release(500,423)&&!retract,"wrong direction");
            Grab();Require(!Release(500,348)&&!retract,"short pull");
            Grab();Require(!Release(641,361)&&!retract,"horizontal escape");
            Grab();Require(Release(496,302)&&retract,"fast release stroke");
            gear=.6f;
            Stock(true);Require(!retract&&GearReadout=="Gear extending","reverse in transit");
            Stock(true);Require(!retract,"repeated DOWN");
            Stock(false);Require(retract&&GearReadout=="Gear retracting","G up");
            Stock(false);Require(retract,"repeated UP");
            Gear();Require(!retract&&vessel.ActionGroups.Down,"PAW");
            gear=1;
        }
        walk.Seat=0;
        foreach(Action<bool> deny in new Action<bool>[] {
            b=>owned=!b,b=>walk.Revision=b?88:12,b=>walk.Seat=b?1:0,b=>Input.M=b,b=>Input.R=b,
            b=>tutorialVisible=b,b=>vessel.packed=b,b=>vessel.IsControllable=!b,b=>Application.isFocused=!b,
            b=>ReVehiclesBridge.OtherUIBusy=b,b=>FlightDriver.Pause=b
        }){
            Grab();deny(true);
            Require(!Release(500,280)&&!retract&&!gearHand.Held,"interruption");
            deny(false);
        }
        Grab();CancelPointer();Require(!Release(500,290)&&!retract,"cancel");
        Grab();Stock(false);Require(!Release(500,370)&&retract,"stock preemption");Gear();
        Grab();Edge(false);Input.L=false;Require(!DragGear(new Vector2(500,300))&&!gearHand.Held&&!retract,"lost edge");
        InputLockManager.SetControlLock(ControlTypes.GROUP_GEARS,"foreign");
        Grab();Require(!gearHand.Held,"foreign lock");InputLockManager.RemoveControlLock("foreign");
        IsConcorde=true;gearNeutralC=true;Gear();
        Require(!retract&&!gearNeutralC,"resume neutral");
        IsConcorde=false;
        Actions[0].actionGroup=KSPActionGroup.Custom01;
        GearAction(new KSPActionParam{group=KSPActionGroup.Custom01,type=KSPActionType.Toggle});
        Require(retract&&vessel.ActionGroups.Down,"custom group retains stock state");
        Actions[0].actionGroup=KSPActionGroup.Gear;Gear();
        Input.L=Input.Release=false;
        Console.WriteLine("PASS gear click, up/down drag, G, indication, PAW, load lock, custom group, handoff and interruption");
    }
}
