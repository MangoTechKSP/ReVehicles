using System;
using System.Reflection;
using UnityEngine;

// Optional ReCam / ReCivil protocol. No assembly references to either mod.
public static class ReVehiclesBridge
{
    public static bool Available => RVJet.ActiveAircraft != null;
    public static bool CabinActive => Available && RVJet.ActiveAircraft.InCabin;
    public static bool SetCabinActive(bool active)
    {
        var jet=RVJet.ActiveAircraft;
        return jet!=null && jet.SetCabinView(active);
    }
    public static void TogglePanel() => RVJet.ActiveAircraft?.Panel();
    public static void OpenTutorial() => RVJet.ActiveAircraft?.OpenTutorial();

    static Func<bool> Probe(string type,string name)
    {
        foreach(var a in AssemblyLoader.loadedAssemblies)
        {
            var t=a.assembly.GetType(type);
            if(t==null)continue;
            var m=t.GetMethod(name,BindingFlags.Public|BindingFlags.Static,null,Type.EmptyTypes,null);
            if(m!=null&&m.ReturnType==typeof(bool))
                return (Func<bool>)Delegate.CreateDelegate(typeof(Func<bool>),m);
        }
        return null;
    }
    static readonly Func<bool> airports=Probe("ReCivil.PositionApi","OpenLaunchSites");
    static readonly Func<bool> positionOpen=Probe("ReCivil.PositionApi","IsOpen");
    static readonly Func<bool> cameraBusy=Probe("ReCam.ToolbarApi","get_BlocksVehicleInput");
    static bool Call(Func<bool> f)
    {
        if(f==null)return false;
        try{return f();}
        catch(Exception){return false;}
    }
    internal static bool OtherUIBusy=>Call(positionOpen)||Call(cameraBusy);
    internal static bool HasAirports=>airports!=null;
    internal static bool Airports()=>Call(airports);
}

public sealed partial class RVJet
{
    internal static RVJet ActiveAircraft
    {
        get
        {
            if(toolbarOwner&&toolbarOwner.OwnsActiveCommand())return toolbarOwner;
            if(!HighLogic.LoadedSceneIsFlight||!FlightGlobals.ActiveVessel||MapView.MapIsEnabled)return null;
            var p=FlightGlobals.ActiveVessel.GetReferenceTransformPart();
            var m=p?p.FindModuleImplementing<RVJet>():null;
            if(!m&&FlightGlobals.ActiveVessel.rootPart)m=FlightGlobals.ActiveVessel.rootPart.FindModuleImplementing<RVJet>();
            return m&&m.OwnsActiveCommand()?m:null;
        }
    }
    internal bool GuideCapturesInput=>tutorialVisible;
    internal bool InCabin=>walk.Active;
    internal bool SetCabinView(bool active)
    {
        if(walk.Active==active)return true;
        if(active){
            if(!model || !vessel || vessel.packed || !Application.isFocused)return false;
            CloseTutorial();
            panel=false;
            walk.Show(model,0);
        }else walk.Close(true);
        return walk.Active==active;
    }
    internal Transform ModelRoot=>model;
    internal void UpdateDisplays(Jet j,float speed,float alt,float vs,float pitch,float bank)
    {
        if(!walk.Active)return;
        var camera=walk.ViewCamera.transform;
        j.ConfigureView(camera.localPosition.z>16f && (camera.localRotation*Vector3.forward).z>.82f);
        if(camera.localPosition.z<13)return;
        Vector3 up=vessel.upAxis,north=vessel.north;
        float hdg=Mathf.Repeat(Vector3.SignedAngle(north,Vector3.ProjectOnPlane(model.forward,up),up),360);
        float gs=Vector3.ProjectOnPlane(vessel.srf_velocity,up).magnitude;
        j.DrawInstruments(gs,alt,vs,pitch,bank,hdg,SelectedSpeed,SelectedAltitude,SelectedHeading,AutopilotOn,spool,frequency);
    }
    void OpenAirports()
    {
        walk.Close(true);
        if(ReVehiclesBridge.Airports())panel=false;
        else ScreenMessages.PostScreenMessage("ReCivil airport selector unavailable",3);
    }
    bool cabinLight=true;
    void Act(Jet.Command action,int sign)
    {
        switch(action){
            case Jet.Command.Speed:AdjustSpeed(5*sign);break;
            case Jet.Command.Altitude:AdjustAltitude(100*sign);break;
            case Jet.Command.Heading:AdjustHeading(5*sign);break;
            case Jet.Command.AP:ToggleAutopilot();break;
            case Jet.Command.Panel:Panel();break;
            case Jet.Command.Gear:Gear();break;
            case Jet.Command.FlapDown:Extend();break;
            case Jet.Command.FlapUp:RetractFlaps();break;
            case Jet.Command.Spoilers:SpeedBrakes();break;
            case Jet.Command.Brake:vessel.ActionGroups.ToggleGroup(KSPActionGroup.Brakes);break;
            case Jet.Command.Engine:Engines();break;
            case Jet.Command.Door:
                bool before=open;Boarding();
                if(before==open)ScreenMessages.PostScreenMessage("Park on wheels, stop engines, throttle and N1 at zero.",3);
                break;
            case Jet.Command.RadioDown:frequency=Math.Max(118000,frequency-25);break;
            case Jet.Command.RadioUp:frequency=Math.Min(136975,frequency+25);break;
            case Jet.Command.Send:
                reply=Tower==null?"Tower offline":"Transmitting";
                Tower?.Transmit(vessel.id,frequency,"REQUEST_CLEARANCE");break;
            case Jet.Command.Lights:
                cabinLight=!cabinLight;
                foreach(var lamp in model.GetComponentsInChildren<Light>(true))if(lamp.name=="Indirect light")lamp.enabled=cabinLight;
                break;
        }
    }
    void CockpitGUI()
    {
        SyncToolbar();
        if(!OwnsActiveCommand()){if(tutorialVisible)CloseTutorial();return;}
        DrawTutorial();
        var e=Event.current;
        if(!walk.Active||!model||tutorialVisible||ReVehiclesBridge.OtherUIBusy||
           (panel&&window.Contains(e.mousePosition))||!walk.ViewRect.Contains(e.mousePosition))return;
        if(e.type!=EventType.Repaint&&e.type!=EventType.MouseDown)return;
        if(!Airframe.Find(model,out var jet))return;
        Rect rect=walk.ViewRect;
        var p=e.mousePosition;
        Ray world=walk.ViewCamera.ViewportPointToRay(new Vector3((p.x-rect.x)/rect.width,1-(p.y-rect.y)/rect.height,0));
        var ray=new Ray(model.InverseTransformPoint(world.origin),model.InverseTransformDirection(world.direction));
        float best=2.45f;
        bool Hit(Vector3 center,Vector3 size)
        {
            if(!new Bounds(center,size).IntersectRay(ray,out var d)||d>=best||d<0)return false;
            best=d;return true;
        }
        Jet.Command action=Jet.Command.Panel;
        int seat=-1;
        string label=null;
        if(ray.origin.z>15.87f)foreach(var sw in jet.switches){
            if(Hit(sw.center,sw.half*2)){label=sw.name;action=sw.action;}
        }
        for(int k=0;k<4;k++){
            var center=jet.DoorPosition(k);
            if(Mathf.Abs(ray.origin.z-center.z)<1.64f&&Hit(center,new Vector3(.43f,1.86f,.92f))){
                label=open?"Close boarding doors":"Open boarding doors";action=Jet.Command.Door;
            }
        }
        if(ray.origin.z<15&&walk.Seat<0){
            for(int i=2;i<180;i++){
                if(!JetModel.PassengerSeat(i,out var x,out var z)||Mathf.Abs(z-ray.origin.z)>1.45f)continue;
                if(!Hit(new Vector3(x,.24f,z-.032f),new Vector3(i<18?.53f:.42f,.82f,.47f)))continue;
                seat=i;label=i<part.protoModuleCrew.Count?"Occupied":"Sit";
            }
        }
        if(label==null)return;
        if(e.type==EventType.Repaint){
            if(seat>=2)label+="  /  "+SeatName(seat);
            else if(action==Jet.Command.Altitude||action==Jet.Command.Speed||action==Jet.Command.Heading)
                label+=AutopilotOn?"   L +   R -":"   Engage CMD first";
            GUI.Box(new Rect(Mathf.Clamp(p.x+15,0,Mathf.Max(0,Screen.width-283)),p.y-33,280,28),label);
        }else if(e.button==0||e.button==1){
            if(seat>=2){if(e.button==0)walk.Sit(model,seat);}
            else if(e.button==0||action==Jet.Command.Altitude||action==Jet.Command.Speed||action==Jet.Command.Heading)
                Act(action,e.button==0?1:-1);
            e.Use();
        }
    }
    static string SeatName(int seat)
    {
        bool front=seat<18;
        int n=seat-(front?2:18),cols=front?2:3,col=n/2%cols;
        return ((front?1:5)+n/(2*cols)).ToString()+(front?"ACDF":"ABCDEF")[n%2==0?cols-1-col:cols+col];
    }
}