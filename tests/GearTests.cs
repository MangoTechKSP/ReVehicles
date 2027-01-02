using System;
using UnityEngine;

namespace UnityEngine
{
    static class Time { public static float unscaledTime; }
}

[Flags] public enum KSPActionGroup { None=0, Gear=1, Custom01=2,Brakes=4 }
public enum KSPActionType { Activate, Deactivate, Toggle }
public struct KSPActionParam {public KSPActionGroup group;public KSPActionType type;}
class KSPEvent : Attribute { public bool guiActive;public string guiName; }
class KSPAction : Attribute { public KSPAction(string name,KSPActionGroup group=KSPActionGroup.None){} }
sealed class ActionList : System.Collections.Generic.List<BaseAction>
{
    public BaseAction this[string name]=>name=="GearAction"?this[0]:null;
}
sealed class GroupState
{
    internal bool Down,Brakes;
    internal void SetGroup(KSPActionGroup group,bool value){
        if(group!=KSPActionGroup.Brakes)throw new Exception("unexpected group");Brakes=value;
    }
    internal bool this[KSPActionGroup group]{
        get=>group==KSPActionGroup.Brakes?Brakes:Down;
        set{if(group!=KSPActionGroup.Gear)throw new Exception("unexpected action");Down=value;}
    }
}

sealed class PartResourceLibrary
{
    public static readonly PartResourceLibrary Instance=new PartResourceLibrary();
    public PartResourceLibrary GetDefinition(string n)=>n=="LiquidFuel"?this:null;
    public int id=>42;
}
enum PartStates {IDLE,ACTIVE}
sealed class Part:MonoBehaviour
{
    internal PartStates State;
    internal Craft vessel=FlightGlobals.ActiveVessel;
    internal bool GroundContact,PermanentGroundContact;
    internal double fuel=100;
    internal void GetConnectedResourceTotals(int id,out double amount,out double capacity,bool pulling){
        capacity=100;amount=id==42&&pulling?fuel:0;
    }
    internal readonly Hits currentCollisions=new Hits();
    internal sealed class Hits:System.Collections.Generic.List<Hit>{internal Hit KeyAt(int i)=>this[i];}
    internal sealed class Hit:MonoBehaviour
    {
        internal bool isTrigger;
        internal int layer=15;
        internal Hit gameObject=>this;
        internal Hit attachedRigidbody=>this;
        internal Part owner;
        internal T GetComponentInParent<T>()where T:class=>owner as T;
    }
}
public sealed partial class RVJet
{
    internal void ManualStart()=>RequestStart();
    bool PanelContains(Vector2 p)=>p.x>=700;
    bool DragStandHandle(Vector2 p)=>false;
    readonly GearNode gearNode=new GearNode();
    sealed class GearNode { internal int Center=>0; }
    int clicks;
    void ClickPanel(int n)=>clicks++;
    void PointAtCockpit(Vector2 p,int button,bool down,bool repeat=false){
        if(button==0&&down)GrabGear(p,60);
    }
    void CheckRetention()
    {
        void Require(bool ok,string what){if(!ok)throw new Exception("retention "+what);}
        grounded=true;
        for(int i=0;i<1000;i++)ReportGroundContact();
        Require(vessel.GroundContacts.Count==1&&part.GroundContact&&vessel.Landed&&vessel.resets==1000,"idle anchor");
        grounded=false;
        var ground=new Part.Hit();
        var external=new Part.Hit{layer=0,owner=new Part{vessel=new Craft()}};
        part.currentCollisions.Add(ground);
        part.currentCollisions.Add(external);
        ReportGroundContact();Gear();
        Require(!retract&&vessel.Landed,"belly load");
        part.currentCollisions.Remove(ground);
        ReportGroundContact();
        Require(vessel.Landed&&wheelContactReported,"external deck");
        part.PermanentGroundContact=true;
        external.owner.vessel=vessel;
        ReportGroundContact();
        Require(vessel.Landed&&wheelContactReported,"permanent ground");
        part.PermanentGroundContact=false;
        part.currentCollisions.Add(null);
        part.currentCollisions.Add(new Part.Hit{isTrigger=true});
        ReportGroundContact();ReportGroundContact();
        Require(!part.GroundContact&&!vessel.Landed&&vessel.updates==1&&vessel.resets==1001,"clear with unrelated collisions");
        part.currentCollisions.Clear();
        Gear();Require(retract,"release weight lock");
        void Frame(int x,int y,bool down){
            Input.mousePosition=new Vector2(x,Screen.height-y);
            Input.Press=Input.L=down;Input.Release=!down;
            StepCockpitPointer();Input.Press=Input.Release=false;
        }
        Frame(500,889,true);Require(!gearHand.Held,"toolbar owns initial press");
        Frame(500,800,true);Frame(500,889,false);
        Require(!retract&&clicks==1,"release across toolbar");
        Frame(710,490,true);Require(!gearHand.Held,"panel owns initial press");
        Frame(690,500,true);Frame(740,404,false);
        Require(retract&&clicks==2,"release across window");
        Gear();
        Console.WriteLine("PASS idle anchor, contact handoff, gear drag across panel and toolbar");
    }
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
        vessel.Landed=true;
        Gear();
        Require(!retract,"initial stock protection before the first wheel sample");
        vessel.Landed=false;
        CheckRetention();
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
        vessel.Landed=true;
        Stock(false);
        Require(retract&&!vessel.ActionGroups.Down,"stock UP with stale landed flag after lift-off");
        Stock(true);
        Require(!retract&&vessel.ActionGroups.Down,"stock DOWN with stale landed flag");
        vessel.Landed=false;
        var deckPart=new Part();
        var deckCollision=new Part.Hit();
        deckPart.currentCollisions.Add(deckCollision);
        vessel.GroundContacts.Add(deckPart);
        Stock(false);
        Require(!retract&&vessel.ActionGroups.Down,"attached part still on external support");
        deckCollision.owner=part;
        Stock(false);
        Require(retract,"same-vessel collision cannot keep weight lock");
        Stock(true);
        vessel.GroundContacts.Remove(deckPart);
        foreach(Action<bool> inhibit in new Action<bool>[]{
            v=>vessel.Splashed=v,v=>SlidesOut=v,v=>door=v?.8f:0,v=>open=v}){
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
        tutorialVisible=true;guideHover=false;
        Grab();Require(Release(500,292)&&retract,"tutorial outside window");
        guideHover=true;
        Grab();Require(!gearHand.Held,"tutorial inside window");
        tutorialVisible=false;Gear();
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
