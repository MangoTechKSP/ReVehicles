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
    internal static bool PositionOpen=>Call(positionOpen);
    internal static bool OtherUIBusy=>PositionOpen || Call(cameraBusy) ||
        InputLockManager.GetControlLock("ReCivil.LaunchDesk") != ControlTypes.None ||
        InputLockManager.GetControlLock("ReCivil.BuildingRange") != ControlTypes.None ||
        InputLockManager.GetControlLock("ReCivil.PlaceInput") != ControlTypes.None ||
        InputLockManager.IsAllLocked(ControlTypes.KEYBOARDINPUT);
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
    internal bool GuideCapturesInput=>TutorialUnderPointer&&!gearHand.Held&&!grip.Held&&!selector.Held;
    internal bool PanelContains(Vector2 p)=>panel&&window.Contains(p)||PassengerStair.Supported(aircraft)&&ServiceBoxC(p);
    internal bool InCabin=>walk.Active;
    internal bool SetCabinView(bool active)
    {
        if(walk.Active==active)return true;
        if(active){
            if(!model || !vessel || vessel.packed || !Application.isFocused ||
               FlightDriver.Pause || ReVehiclesBridge.PositionOpen)return false;
            panel=false;
            walk.Show(model,0,true);
        }else walk.Close();
        return walk.Active==active;
    }
    internal Transform ModelRoot=>model;
    internal void UpdateDisplays(Jet j,float speed,float alt,float vs,float pitch,float bank)
    {
        if(!walk.Active)return;
        var camera=walk.ViewCamera.transform;
        if(j.dreamliner||j.b777){
            Vector3 velocity=vessel.srf_velocity;
            Vector3 localUp=vessel.upAxis;
            var forward=Vector3.ProjectOnPlane(model.forward,localUp);
            var track=Vector3.ProjectOnPlane(velocity,localUp);
            var daylight=RenderSettings.sun;
            float ambient=daylight?Mathf.Clamp01(.21f-Vector3.Dot(daylight.transform.forward,vessel.upAxis)*1.58f):
                Mathf.Clamp01(RenderSettings.ambientLight.grayscale*2.5f);
            j.ShowHud789(camera.localPosition,new Jet.HudSample{
                Velocity=model.InverseTransformDirection(velocity),Drift=track.sqrMagnitude>1?Vector3.SignedAngle(forward,track,localUp):0,Speed=PanelAirKnots,GroundSpeed=speed*1.943844f,
                Altitude=alt*3.28084f,Radio=grounded&&contact?0:Mathf.Max(0,(float)vessel.radarAltitude*3.28084f),
                Climb=vs*196.85f,Heading=Mathf.Repeat(Vector3.SignedAngle(vessel.north,
                    Vector3.ProjectOnPlane(model.forward,vessel.upAxis),vessel.upAxis),360),Pitch=pitch,Bank=bank,
                SelSpeed=SelectedSpeed*1.943844f,SelAlt=SelectedAltitude*3.28084f,SelHdg=SelectedHeading,
                ManualPower=ManualThrust,Command=AutopilotOn,ManualCue=ManualCue789,TargetBank=Selections.BankCue,TargetPath=Selections.PathCue,Ground=grounded&&contact,
                Ambient=ambient,Throttle=vessel.ctrlState.mainThrottle,
                Mach=vessel.speedOfSound>0?(velocity-ambientWind).magnitude/(float)vessel.speedOfSound:0,
                Approach=gear>.97f&&flap>.35f&&vs<0,Alert=alert=="STALL"||alert=="GEAR"||alert=="TAIL SKID"?alert:null
            },Time.unscaledDeltaTime);
        }
        if(j.concorde)j.ConcordePassengerInfo(alt,speed);
        if(j.a388)j.View388(camera.localPosition,(camera.localRotation*Vector3.forward).z>.82f);
        else j.ConfigureView(j.jumbo?camera.localPosition.y>2.26f&&camera.localPosition.z>26.35f&&
            (camera.localRotation*Vector3.forward).z>.80f:camera.localPosition.z>((j.concorde||j.a388||j.a333||j.sevenFiftySeven||j.b767||j.b777||j.dreamliner)?j.passage.Wall:airbus?17.13f:j.er?ErSeats.FrontBulkhead:JetModel.ShortBoeing(aircraft)?MaxEightSeats.FrontBulkhead:16f) && (camera.localRotation*Vector3.forward).z>.82f);
        if((j.jumbo||j.a388||j.xlr||(j.a333||j.sevenFiftySeven||j.b767||j.b777||j.dreamliner))&&j.PassengerMode!=0)RefreshPassengerScreen(j);
        if(j.jumbo?(camera.localPosition.y<=2.26f||camera.localPosition.z<24.9f):camera.localPosition.z<((j.concorde||j.a388||j.a333||j.sevenFiftySeven||j.b767||j.b777||j.dreamliner)?j.passage.Wall:13))return;
        Vector3 up=vessel.upAxis,north=vessel.north;
        float hdg=Mathf.Repeat(Vector3.SignedAngle(north,Vector3.ProjectOnPlane(model.forward,up),up),360);
        if(j.jumbo||(j.concorde||j.a388||j.a333||j.sevenFiftySeven||j.b767||j.b777||j.dreamliner)||JetModel.HasSlatsOnly(aircraft)||j.plainNg||j.er||j.vintage)j.equivalentKnots=PanelAirKnots;
        if(IsMax)MaxDisplayState(j,vs,pitch);
        if(airbus)j.AirbusPilotSide=walk.Seat==1?1:0;
        j.PanelState(gear,flap,spoiler,door,engine,cabinLight,vessel.ActionGroups[KSPActionGroup.Brakes],alert,erSkidAlert>0||(j.cl400&&fourInspection)||(Is757Long&&crush753>0));
        if(j.jumbo)j.DrawJumbo(speed,alt,vs,pitch,bank,hdg,SelectedSpeed,SelectedAltitude,SelectedHeading,AutopilotOn,spool,frequency);
        else j.DrawInstruments(speed,alt,vs,pitch,bank,hdg,SelectedSpeed,SelectedAltitude,SelectedHeading,AutopilotOn,spool,frequency);
    }
    void RefreshPassengerScreen(Jet j)
    {
        Vector3 up=vessel.upAxis,north=vessel.north;
        float bearing=Mathf.Repeat(Vector3.SignedAngle(north,Vector3.ProjectOnPlane(model.forward,up),up),360);
        j.RefreshPassengerDisplay(walk.Seat,(float)vessel.srfSpeed,(float)vessel.altitude,bearing,Time.unscaledTime);
    }
    void OpenAirports()
    {
        walk.Close(true);
        if(ReVehiclesBridge.Airports())panel=false;
        else ScreenMessages.PostScreenMessage(RVText.T("ReCivil airport selector unavailable"),3);
    }
    [KSPField(isPersistant=true)] public bool cabinLight=true;
    [KSPField(isPersistant=true)] public bool landingLight,taxiLight,redBeacon,positionLight;
    [KSPEvent(guiActive=true,guiName="Landing lights")]
    public void ToggleLandingLight()
    {
        landingLight=!landingLight;
        if(IsConcorde)landingExtendC=landingCircuitC=landingLight?3:0;
    }
    [KSPEvent(guiActive=true,guiName="Taxi light")]
    public void ToggleTaxiLight()=>taxiLight=!taxiLight;
    [KSPEvent(guiActive=true,guiName="Navigation lights")]
    public void ToggleNavigation()=>positionLight=!positionLight;
    [KSPEvent(guiActive=true,guiName="Anti-collision beacon")]
    public void ToggleBeacon()=>redBeacon=!redBeacon;
    void OperateRoof737(Jet jet,int channel,int sign)
    {
        var panel=jet.roof737;
        panel.Turn(channel,sign);
        var id=(RoofId)channel;
        switch(id){
            case RoofId.StartL:case RoofId.StartR:
                int side=id==RoofId.StartL?0:1;
                if(panel[id]==0||panel[id]==3){
                    if(IsMax){
                        if(!engine||(maxCutoff&(1<<side))!=0)MaxFuelLever(side);
                    }else if(!engine)RequestStart();
                }
                break;
            case RoofId.Nav:positionLight=panel.On(id);break;
            case RoofId.Strobe:strobes=panel.On(id);break;
            case RoofId.TurnL:case RoofId.TurnR:
                turnoffs=panel.On(RoofId.TurnL)||panel.On(RoofId.TurnR);break;
            case RoofId.Att:case RoofId.Grd:case RoofId.Belt:case RoofId.Smoke:
                CabinSound(jet.RoofSpeaker737,ConcordeAcoustics.Layer.Call,.41f);
                ScreenMessages.PostScreenMessage(panel.Hint(channel,RVText.Chinese),2,ScreenMessageStyle.UPPER_CENTER);
                break;
        }
    }

    void Act(Jet.Command action,int sign,int channel=0)
    {
        if(GatedStand&&!CanUseStand&&(action==Jet.Command.FlapDown||action==Jet.Command.FlapUp||
            action==Jet.Command.Spoilers||action==Jet.Command.Brake))return;
        if((Is777||Is787&&(action==Jet.Command.Line777||action==Jet.Command.Key777||
            action==Jet.Command.Speed||action==Jet.Command.Altitude||action==Jet.Command.Heading))&&Airframe.Find(model,out var triple)&&Act777(triple,action,sign,channel))return;
        if(Is333&&Airframe.Find(model,out var wide)&&Act333(wide,action,sign,channel))return;
        if(Is388&&Airframe.Find(model,out var superjumbo)&&Act388(superjumbo,action,sign,channel))return;
        switch(action){
            case Jet.Command.XlrFuelPage:
                if(aircraft==Airliner.A321Xlr&&Airframe.Find(model,out var xlrDeck))xlrDeck.SelectCeoPage(action);
                break;
            case Jet.Command.EcamEng:
            case Jet.Command.EcamDoor:
            case Jet.Command.EcamWheel:
            case Jet.Command.EcamFlight:
            case Jet.Command.EcamStatus:
            case Jet.Command.Chrono:
            case Jet.Command.TableLeft:
            case Jet.Command.TableRight:
                if(Airframe.Find(model,out var deck)){
                    if(deck.enhancedDeck)deck.SelectCeoPage(action);
                    else if(deck.a333)deck.SelectEcam333(action);
                    else if(deck.a388)deck.SelectEcam388(action);
                }
                break;
            case Jet.Command.EcamToConfig:case Jet.Command.EcamAll:
            case Jet.Command.EcamUpper:case Jet.Command.EcamLower:
                if(aircraft==Airliner.A321Ceo&&Airframe.Find(model,out var classicDeck))
                    classicDeck.ClassicAction(action,sign);
                break;
            case Jet.Command.Neo19TransferL:case Jet.Command.Neo19TransferR:case Jet.Command.Neo19EcamTransfer:
                if(Airframe.Find(model,out var neoDeck)&&neoDeck.neoSystems)
                    neoDeck.Neo19Action(action,sign);
                break;
            case Jet.Command.SteepApproach:ToggleSteep();break;
            case Jet.Command.Rmp1Mhz:case Jet.Command.Rmp1Khz:case Jet.Command.Rmp1Swap:case Jet.Command.Rmp1Tx:
            case Jet.Command.Rmp2Mhz:case Jet.Command.Rmp2Khz:case Jet.Command.Rmp2Swap:case Jet.Command.Rmp2Tx:
            case Jet.Command.WxPower:case Jet.Command.WxTilt:case Jet.Command.PanelDim:
                if(Airframe.Find(model,out var bus319)&&bus319.dualVhf)
                    frequency=bus319.A319Action(action,frequency,sign);
                break;
            case Jet.Command.Speed:AdjustSpeed(5*sign);break;
            case Jet.Command.Altitude:AdjustAltitude(100*sign);break;
            case Jet.Command.Heading:AdjustHeading(5*sign);break;
            case Jet.Command.HoldGroundSpeed:case Jet.Command.HoldHeading:case Jet.Command.HoldAltitude:
                if(AutopilotOn&&GuidanceAvailable()){
                    var sample=ReadGuidance(vessel.ctrlState);
                    if(action==Jet.Command.HoldGroundSpeed)AdjustSpeed(sample.Speed-SelectedSpeed);
                    else if(action==Jet.Command.HoldHeading)AdjustHeading(Mathf.DeltaAngle(SelectedHeading,sample.Heading));
                    else AdjustAltitude(sample.Height-SelectedAltitude);
                }
                break;
            case Jet.Command.AP:ToggleAutopilot();break;
            case Jet.Command.Landing:ToggleLandingLight();break;
            case Jet.Command.LampC:
                if(IsConcorde)SelectConcordeLamp(channel);
                break;
            case Jet.Command.Taxi:ToggleTaxiLight();break;
            case Jet.Command.Beacon:ToggleBeacon();break;
            case Jet.Command.Navigation:ToggleNavigation();break;
            case Jet.Command.Guide:OpenTutorial();break;
            case Jet.Command.YokeRelease:
                if(!CanUseStand)break;
                if(Airframe.Find(model,out var wheel))wheel.Thumb737(channel,0);
                if(AutopilotOn)ToggleAutopilot();
                break;
            case Jet.Command.Disconnect:
                if(AutopilotOn)ToggleAutopilot();
                break;
            case Jet.Command.MasterAcknowledge388:
                if(Is388)Acknowledge388();
                break;
            case Jet.Command.Panel:Panel();break;
            case Jet.Command.Gear:Gear();break;
            case Jet.Command.NeutralC:
                if(IsConcorde&&!SlidesOut)gearNeutralC=!gearNeutralC;
                break;
            case Jet.Command.GearTestC:
                if(IsConcorde&&Airframe.Find(model,out var gearRig))gearRig.GearLampTestC=Time.unscaledTime+1;
                break;
            case Jet.Command.Efis789Key:case Jet.Command.Efis789Dial:
                if((Is787||Is777)&&Airframe.Find(model,out var efisJet))efisJet.Select789(channel,sign);
                break;
            case Jet.Command.HudDim789:case Jet.Command.HudManual789:case Jet.Command.HudSimple789:case Jet.Command.HudDirector789:
                if(Is787&&Airframe.Find(model,out var hudJet))hudJet.AdjustHud789(action,channel,sign);
                break;
            case Jet.Command.Hud789L:case Jet.Command.Hud789R:
                if(Is787&&Airframe.Find(model,out var dreamliner))dreamliner.ToggleHud789(action==Jet.Command.Hud789L?0:1);
                break;
            case Jet.Command.ConcordeInstrumentDim:
                if(IsConcorde)concordeInstrumentLight=Mathf.Clamp01(concordeInstrumentLight+sign*.18f);
                break;
            case Jet.Command.ConcordeFlood:
                if(IsConcorde)concordeFlood=!concordeFlood;
                break;
            case Jet.Command.ConcordeService:
                if(IsConcorde)ChangeConcordeService((ConcordeControl)channel,sign);
                break;
            case Jet.Command.ConcordeWarningReset:
                if(IsConcorde)AcknowledgeConcordeWarning(channel);
                break;
            case Jet.Command.ConcordeAfcs:
                if(IsConcorde){
                    if(Airframe.Find(model,out var afcsJet))afcsJet.PressAfcsC(channel,sign);
                    ChangeConcordeMode((ConcordeMode)channel,sign);
                }
                break;
            case Jet.Command.NoseCNext:SelectNoseC(noseSelectorC+1);break;
            case Jet.Command.NoseCPrev:SelectNoseC(noseSelectorC-1);break;
            case Jet.Command.ReheatC1:case Jet.Command.ReheatC2:case Jet.Command.ReheatC3:case Jet.Command.ReheatC4:
                if(IsConcorde)reheatArmedC^=1<<((int)action-(int)Jet.Command.ReheatC1);
                break;
            case Jet.Command.TrimCForward:if(IsConcorde)transferC=1;break;
            case Jet.Command.TrimCAuto:if(IsConcorde)transferC=0;break;
            case Jet.Command.TrimCAft:if(IsConcorde)transferC=2;break;
            case Jet.Command.FlapDown:if(TwinStand&&sign<0)RetractFlaps();else Extend();break;
            case Jet.Command.FlapUp:RetractFlaps();break;
            case Jet.Command.Spoilers:SpeedBrakes();break;
            case Jet.Command.Brake:vessel.ActionGroups.ToggleGroup(KSPActionGroup.Brakes);break;
            case Jet.Command.Engine:Engines();break;
            case Jet.Command.MaxFuel:MaxFuelLever(channel);break;
            case Jet.Command.Roof737:
                if(Airframe.Find(model,out var panel737)&&panel737.roof737!=null)
                    OperateRoof737(panel737,channel,sign);
                break;
            case Jet.Command.MaxMode:
                if(IsMax&&Airframe.Find(model,out var maxJet))OperateMax(maxJet,(MaxKey)channel,sign);
                break;
            case Jet.Command.ThrustRelease:
                if(IsMax&&MaxStation&&channel>=0&&channel<2&&Airframe.Find(model,out var maxThrust)){
                    maxThrust.TapReleaseMax(channel);
                    ReleaseMaxPower();
                }
                if(IsConcorde&&channel>=0&&channel<2&&Airframe.Find(model,out var thrustJet)){
                    thrustJet.ButtonUntilC[channel]=Time.unscaledTime+.20f;
                    ReleaseOlympusPower();
                }
                break;
            case Jet.Command.ConcordeTest:
                if(IsConcorde&&channel>=0&&channel<4&&Airframe.Find(model,out var checkJet))
                    checkJet.TestTimeC[channel]=Time.unscaledTime+.72f;
                break;
            case Jet.Command.ConcordeTrim:
                if(!IsConcorde||channel<0||channel>2||!CanDrag(AircraftInput.Grip.Column,0)||
                    FlightInputHandler.state==null||channel==2&&InputLockManager.IsLocked(ControlTypes.YAW))break;
                if(AutopilotOn||vessel.ActionGroups[KSPActionGroup.SAS]){
                    ScreenMessages.PostScreenMessage(RVText.T("Release SAS and autopilot to trim"),2);
                    break;
                }
                var trim=FlightInputHandler.state;
                float delta=sign*.0125f;
                if(channel==0)trim.pitchTrim=Mathf.Clamp(trim.pitchTrim+delta,-1,1);
                else if(channel==1)trim.rollTrim=Mathf.Clamp(trim.rollTrim+delta,-1,1);
                else trim.yawTrim=Mathf.Clamp(trim.yawTrim+delta,-1,1);
                break;
            case Jet.Command.Thrust789:
                if(Is787&&CanUseStand)
                    thrust789=SelectAutoThrust(thrust789,channel==12);
                break;
            case Jet.Command.Stab777:
                if(TwinStand&&CanUseStand)stab777=Boeing777.SetStab(stab777,channel,sign>0);
                break;
            case Jet.Command.YokeTrim:
                SwitchPitchTrim(channel,sign);
                break;
            case Jet.Command.MaxTrim:
                if(!IsMax||!CanDrag(AircraftInput.Grip.Column,channel)||FlightInputHandler.state==null)break;
                if(AutopilotOn||vessel.ActionGroups[KSPActionGroup.SAS]){
                    ScreenMessages.PostScreenMessage(RVText.T("Release SAS and autopilot to trim"),2);
                    break;
                }
                FlightInputHandler.state.pitchTrim=Mathf.Clamp(FlightInputHandler.state.pitchTrim+sign*.0125f,-1,1);
                break;
            case Jet.Command.Door:
                bool before=open;Boarding();
                if(before==open)ScreenMessages.PostScreenMessage("Park on wheels, stop engines, throttle and N1 at zero.",3);
                break;
            case Jet.Command.OriginalReverse:ToggleReverse();break;
            case Jet.Command.OriginalBugL:case Jet.Command.OriginalBugR:case Jet.Command.OriginalTest:
                if(aircraft==Airliner.B732&&Airframe.Find(model,out var originalDeck))originalDeck.OriginalAction(action,sign);
                break;
            case Jet.Command.SixCardL:case Jet.Command.SixCardR:
            case Jet.Command.SixMainL:case Jet.Command.SixMainR:
            case Jet.Command.SixLowerL:case Jet.Command.SixLowerR:
                if(aircraft==Airliner.B736&&Airframe.Find(model,out var sixDeck))sixDeck.SixAction(action,sign);
                break;
            case Jet.Command.FourReset:ResetFourFuel();break;
            case Jet.Command.FiveTest:
            case Jet.Command.FiveMapL:case Jet.Command.FiveMapR:
            case Jet.Command.FiveChartL:case Jet.Command.FiveChartR:
            case Jet.Command.FourFuel:
            case Jet.Command.FourN1L:case Jet.Command.FourN1R:
            case Jet.Command.ClAdiL:case Jet.Command.ClAdiR:
            case Jet.Command.ClHsiL:case Jet.Command.ClHsiR:
            case Jet.Command.ClMapL:case Jet.Command.ClMapR:
                if(JetModel.ClSeries(aircraft)&&Airframe.Find(model,out var clDeck))clDeck.ClAction(action,sign);
                break;
            case Jet.Command.Turnoff789:turnoffs=!turnoffs;break;
            case Jet.Command.Logo789:tailLogo=!tailLogo;break;
            case Jet.Command.Strobe757:strobes=!strobes;break;
            case Jet.Command.Inspect757:inspection=!inspection;break;
            case Jet.Command.Fuel757L:case Jet.Command.Fuel757R:
                FuelSwitch757(action==Jet.Command.Fuel757L?0:1);break;
            case Jet.Command.JumboFuel1:case Jet.Command.JumboFuel2:
            case Jet.Command.JumboFuel3:case Jet.Command.JumboFuel4:
                QuadFuelSwitch((int)action-(int)Jet.Command.JumboFuel1);break;
            case Jet.Command.NgEng:
            case Jet.Command.NgSys:
            case Jet.Command.NgClockLeft:
            case Jet.Command.NgClockRight:
            case Jet.Command.NgSwap:
            case Jet.Command.NgTuneLeft:
            case Jet.Command.NgTuneRight:
            case Jet.Command.ErChecklistLeft:case Jet.Command.ErChecklistRight:
            case Jet.Command.ErVisorLeft:case Jet.Command.ErVisorRight:
                if((IsJumbo||IsTwinBoeing||JetModel.PlainNg(aircraft)||aircraft==Airliner.B739||JetModel.Vintage(aircraft))&&Airframe.Find(model,out var ngDeck)){
                    frequency=ngDeck.NGAction(action,frequency);
                    ngStandby=ngDeck.NGStandbyKHz;
                }
                break;
            case Jet.Command.Tune789:
                if(Is787&&CanUseStand)frequency=Boeing789.Tune(frequency,channel,sign);
                break;
            case Jet.Command.Memory789:
                if(Is787&&CanUseStand)Memory789(channel,sign);
                break;
            case Jet.Command.RadioDown:frequency=Math.Max(118000,frequency-25);break;
            case Jet.Command.RadioUp:frequency=Math.Min(136975,frequency+25);break;
            case Jet.Command.Send:
                reply=Tower==null?"Tower offline":"Transmitting";
                Tower?.Transmit(vessel.id,frequency,"REQUEST_CLEARANCE");break;
            case Jet.Command.Lights:
                cabinLight=!cabinLight;
                if(Airframe.Find(model,out var plane))plane.CabinLighting(cabinLight&&(!IsConcorde||concordeServices.MainAc));
                foreach(var lamp in model.GetComponentsInChildren<Light>(true))if(lamp.name=="Indirect light")lamp.enabled=cabinLight;
                break;
        }
    }
    // The aircraft has broad rigid hull colliders, not a collider per seat or switch.
    // Limit the local picking ray at the partitions and occupied headrests.
    bool ThrottleManaged=>IsConcorde?concordeAfcs.Throttles!=0:AutopilotOn&&!ManualThrust;
    void ShowGrip(Vector2 p)
    {
        string label=selector.Held?
            (selector.Flaps?(RVText.Chinese?"襟翼 ":"FLAPS ")+GateFlapName:
                (RVText.Chinese?"减速板 ":"SPEED BRAKE ")+SpeedBrakeSetting):
            grip.Kind==AircraftInput.Grip.Throttle?
            RVText.T("Throttle ")+Mathf.RoundToInt(grip.Lever*100)+"%":
            RVText.T("Pitch ")+Mathf.RoundToInt(grip.Pitch*100)+"%    "+
            RVText.T("Roll ")+Mathf.RoundToInt(grip.Roll*100)+"%";
        GUI.Box(new Rect(Mathf.Clamp(p.x+13,0,Mathf.Max(0,Screen.width-212)),
            Mathf.Max(0,p.y-36),210,28),label);
    }
    readonly Vector2[] hintPixels=new Vector2[40];
    static void DrawMark(Vector2 pixel,Color tint,int size)
    {
        var old=GUI.color;
        float x=Mathf.Round(pixel.x)-size*.5f,y=Mathf.Round(pixel.y)-size*.5f;
        GUI.color=new Color(0,0,0,.75f);
        GUI.DrawTexture(new Rect(x-1,y-1,size+2,size+2),Texture2D.whiteTexture);
        GUI.color=tint;
        GUI.DrawTexture(new Rect(x,y,size,size),Texture2D.whiteTexture);
        GUI.color=old;
    }
    // Only the optional cockpit aid samples nearby controls. Reuse visibility
    // results when seated and looking at the same panel.
    void ShowNearby(Vector2 pointer)
    {
        if(!walk.Hints||!walk.WorldContains(pointer)||PanelContains(pointer)||
           !Airframe.Find(model,out var jet)||!FlightDeckPointer.OnDeck(jet,walk.Eye))return;
        int hintCount=walk.Nearby(jet,pointer,Time.unscaledTime,hintPixels);
        for(int i=0;i<hintCount;i++)if(!PanelContains(hintPixels[i]))
            DrawMark(hintPixels[i],new Color(.37f,.84f,1,.88f),4);
    }
    void CockpitGUI()
    {
        SyncToolbar();
        if(!OwnsActiveCommand()){CancelPointer();if(tutorialVisible)CloseTutorial();return;}
        DrawTutorial();
        if(Event.current.type==EventType.Repaint&&walk.CanPoint&&model&&!GuideCapturesInput){
            if(Time.unscaledTime<gearNoticeUntil&&!string.IsNullOrEmpty(gearNotice)){
                float width=Mathf.Min(Screen.width-16,Mathf.Max(230,GUI.skin.box.CalcSize(new GUIContent(gearNotice)).x+32));
                GUI.Box(new Rect((Screen.width-width)*.5f,Screen.height-83,width,32),gearNotice);
            }
            if(gearHand.Held&&gearHand.Moved){
                string text=!retract?GearBlocked():null;
                if(text==null)text=gearHand.Order.HasValue?RVText.T(retract?"Release for DOWN":"Release for UP"):GearReadout;
                else text=RVText.T(text);
                float w=Mathf.Min(Screen.width-8,GUI.skin.box.CalcSize(new GUIContent(text)).x+28);
                var m=Event.current.mousePosition;
                GUI.Box(new Rect(Mathf.Clamp(m.x+12,0,Screen.width-w),Mathf.Max(0,m.y-40),w,30),text);
                return;
            }
            if(grip.Held||selector.Held&&selector.Moved){ShowGrip(Event.current.mousePosition);return;}
            ShowNearby(Event.current.mousePosition);
            PointAtCockpit(Event.current.mousePosition,-1,false);
        }
    }

    Jet.Switch gearNode;
    void PointAtCockpit(Vector2 p,int button,bool down,bool repeat=false)
    {
        if(GuideCapturesInput||PanelContains(p)||!walk.WorldContains(p)||!Airframe.Find(model,out var jet))return;
        Ray ray=walk.LocalRay(p);
        float best=walk.SightLimit(ray);
        bool Hit(Vector3 center,Vector3 size)
        {
            if(!new Bounds(center,size).IntersectRay(ray,out var d)||d>=best||d<0)return false;
            best=d;return true;
        }
        Jet.Command action=Jet.Command.Panel;
        int seat=-1,target=-1;
        string label=null;
        if(jet.PickDeckDoor(ray,best,out float leafDistance)){
            target=1100;
            label=jet.passage.Waiting?"Step clear of door | Reverse":
                jet.passage.Requested?"Close flight deck door":"Open flight deck door";
            best=leafDistance;
        }
        if(FlightDeckPointer.OnDeck(jet,ray.origin)){
            int index=FlightDeckPointer.Pick(jet,ray,ref best);
            if(index>=0){var sw=jet.switches[index];label=sw.name;action=sw.action;target=index;}
        }
        if(jet.jumbo){
            for(int k=0;k<10;k++){
                float station=jet.JumboExitZ(k);
                if(ray.origin.y>2.26f||Mathf.Abs(ray.origin.z-station)>1.02f)continue;
                int s=Jet.JumboExitSide(k);
                float x=s*(Jet.JumboWidth(jet.intercontinental?Intercontinental.ReferenceStation(Jet.JumboDatum-station):Jet.JumboDatum-station,.485f)-.14f);
                if(Hit(new Vector3(x,.485f,station+(Requested(k)?.437f:0)),new Vector3(.31f,1.91f,Requested(k)?.197f:1.046f))){
                    label=(Requested(k)?"Close ":"Open ")+entryNames[k];action=Jet.Command.Door;
                    target=1000+k;
                }
            }
        }else if(jet.a388){
            if(jet.PickEntry388(ray,best,out int entry,out float entryDistance)){
                best=entryDistance;target=1000+entry;action=Jet.Command.Door;
                label=(Requested(entry)?"Close ":"Open ")+entryNames[entry];
            }
        }else if(jet.concorde){
            if(jet.PickConcordeEntry(ray,best,out int entry,out float entryDistance)){
                best=entryDistance;target=1000+entry;action=Jet.Command.Door;
                label=(Requested(entry)?"Close ":"Open ")+entryNames[entry];
            }
        }else if((jet.a333||jet.sevenFiftySeven||jet.b767||jet.b777||jet.dreamliner)){
            for(int k=0;k<entryNames.Length;k++){
                var sill=jet.EntrySill(k);
                int side=Is333?Airbus333.Side(k):Is787?Boeing789.Side(k):Is777?jet.ExitSide777(k):Is767?jet.ExitSide763(k):Is757Long?Boeing757Long.Side(k):Boeing757.Side(k);
                if(Mathf.Abs(ray.origin.z-sill.z)>((Is777||Is787)&&Requested(k)?1.89f:.93f)||ray.direction.x*side<.001f)continue;
                float height=Is333?Airbus333.DoorHeight(k):Is787?Boeing789.DoorHeight:Is777?Boeing777.DoorHeight:Is767?jet.ExitHeight763(k):Is757Long?Boeing757Long.DoorHeight(k):Boeing757.DoorHeight(k);
                float width=Is333?Airbus333.DoorWidth(k):Is787?Boeing789.DoorWidth:Is777?Boeing777.DoorWidth:Is767?Boeing767.DoorWidth(k):Is757Long?Boeing757Long.DoorWidth(k):Boeing757.DoorWidth(k);
                Vector3 center=Is787?jet.DoorPanel789(k):Is777?jet.DoorPanel77w(k):sill+new Vector3(-side*.12f,height*.52f,Requested(k)&&!Is767?width*.43f:0);
                if(Hit(center,new Vector3(.26f,Requested(k)&&!Is767&&!Is777&&!Is787?.56f:height,Requested(k)&&!Is767&&!Is777&&!Is787?.19f:width))){
                    label=(Requested(k)?"Close ":"Open ")+entryNames[k];action=Jet.Command.Door;
                    target=1000+k;
                }
            }
        }else for(int k=0;k<4;k++){
            var center=jet.DoorPosition(k);
            float station=jet.DoorStation(k);
            if(Mathf.Abs(ray.origin.z-station)>.71f||Mathf.Abs(ray.direction.x)<.001f)continue;
            // A translated door is actionable only through its own aperture.
            float wall=(Mathf.Sign(center.x)*(airbus?1.817f:1.72f)-ray.origin.x)/ray.direction.x;
            var crossing=ray.GetPoint(wall);
            int side=k<2?-1:1;
            float width=2*jet.DoorHalf(side,station);
            float height=jet.vintage||jet.plainNg||jet.er||jet.shortBus||jet.classic?jet.OpeningHeight(side,station):1.86f;
            if(wall<=0||Mathf.Abs(crossing.z-station)>width*.5f||crossing.y<-.45f||crossing.y>height-.45f)continue;
            // The jamb remains reachable while the leaf is outboard.
            bool jamb=Requested(k) && Hit(new Vector3(Mathf.Sign(center.x)*(airbus?1.817f:1.72f),.41f,station+width*.5f-.092f),new Vector3(.15f,.51f,.174f));
            if(jamb||Hit(center,new Vector3(.43f,height,width-.02f))){
                label=(Requested(k)?"Close ":"Open ")+entryNames[k];action=Jet.Command.Door;
                target=1000+k;
            }
        }
        float forward=(jet.concorde||jet.a388||jet.a333||jet.sevenFiftySeven||jet.b767||jet.b777||jet.dreamliner)?jet.passage.Wall:jet.original?15.30f:jet.six||jet.cl500?15.17f:jet.cl400?14.65f:jet.er?ErSeats.FrontLav:jet.seven||jet.cl300?SevenSeats.FrontLav:jet.ng?NGSeats.FrontLav:airbus?15.22f:max8?14.73f:14.22f;
        float rear=jet.a388?Airbus380.Z(56.34f):jet.concorde?ConcordeSystems.Aft:jet.a333?Airbus333.Z(Airbus333Seats.AftWall):jet.dreamliner?Boeing789.Z(jet.EndCabin787):jet.b777?jet.Z777(jet.short777?Boeing772Seats.AftWall:Boeing777Seats.AftWall):jet.short767?Boeing767Short.Z(Boeing767Short.AftWall):jet.b767?Boeing767.Z(Boeing767Seats.AftWall):jet.sevenFiftySeven?(Is757Long?Boeing757Long.Z(Boeing757Long.AftWall):Boeing757.Z(Boeing757Seats.AftWall)):jet.xlr?XlrSeats.RearLav:jet.original?OriginalSeats.RearPartition:jet.six?SixSeats.RearLav:jet.cl500?FiveSeats.RearLav:jet.cl400?FourSeats.RearLav:jet.classic?ClassicSeats.RearLav:jet.er?ErSeats.RearLav:jet.a318?A318Seats.RearPartition:jet.a319n?Neo19Seats.RearPartition:jet.a319?A319Seats.RearPartition:jet.seven||jet.cl300?SevenSeats.RearLav:jet.ng?NGSeats.RearLav:jet.ceo?CeoSeats.RearLav:acf?-14.65f:airbus?-7.60f:max8?-9.89f:-12.06f;
        if((jet.jumbo||ray.origin.z<forward&&ray.origin.z>rear)&&walk.Seat<0){
            int capacity=JetModel.Capacity(aircraft),firstEconomy=JetModel.FirstEconomy(aircraft);
            for(int i=2;i<capacity;i++){
                if(!JetModel.Seat(aircraft,i,out var x,out var z)||Mathf.Abs(z-ray.origin.z)>1.45f)continue;
                bool occupied=walk.Occupied(i);
                bool privacy=jet.b777&&jet.SuiteClosed77w(i);
                if(jet.jumbo&&((ray.origin.y>2.26f)!=(i>=(jet.intercontinental?IntercontinentalSeats.UpperStart:JumboSeats.UpperStart))))continue;
                if(jet.a388&&!Jet.SeatLevel388(ray.origin,i))continue;
                float y=jet.a388?A388Seats.Seat(i).Y+(occupied?.85f:.756f):jet.jumbo?(jet.intercontinental?IntercontinentalSeats.Floor(i):JumboSeats.Floor(i))+(occupied?.85f:.756f):
                    jet.concorde?ConcordeSystems.Floor(z)+(occupied?.86f:.69f):jet.a333?Airbus333.Floor(z)+(occupied?.85f:.756f):jet.dreamliner?jet.Floor787(z)+(occupied?.85f:.761f):jet.b777?Jet.Floor777(z,jet.short777)+(occupied?.86f:.77f):occupied?.37f:.31f;
                if(!Hit(new Vector3(x,y,z-.032f),
                    new Vector3(i<firstEconomy?.53f:.42f,occupied?.94f:.82f,.47f)))continue;
                target=2000+i;
                seat=i;label=privacy?"Open the suite panel":occupied?"Occupied":"Sit";
            }
        }
        int bin=-1;
        if(jet.JumboFindBin(ray,best,out int handle,out float binDistance)&&binDistance<best){
            best=binDistance;target=6000+handle;seat=-1;bin=handle;
            label=jet.JumboBinOpen(bin)?"Close overhead bin":"Open overhead bin";
        }
        int shade=-1,tray=-1;
        if((jet.a388||jet.concorde||jet.xlr||jet.a318||jet.a319n||jet.six||jet.er||jet.classic||jet.vintage)&&jet.FindTray(ray,best,out int traySeat,out float trayDist)&&trayDist>0&&trayDist<best){
            best=trayDist;bin=-1;tray=traySeat;target=4000+tray;seat=-1;label="Tray table";
        }
        if((jet.xlr||jet.shortBus||jet.six||jet.er||jet.classic||jet.vintage)&&jet.FindShade(ray,best,out int hitShade,out float shadeDist)&&shadeDist>0&&shadeDist<best){
            best=shadeDist;bin=tray=-1;shade=hitShade;target=3000+shade;seat=-1;label="Window shade";
        }
        int electronic=-1;bool lighter=false;
        if(jet.PickTint789(ray,Mathf.Min(best,2.3f),out int pane,out float paneHit)){
            best=paneHit;bin=tray=shade=seat=-1;electronic=pane;target=9000+pane;
            lighter=jet.UpperSwitch789(ray,pane);
            label=lighter?(RVText.Chinese?"调亮舷窗":"Lighten window"):RVText.Chinese?"电致变色舷窗 "+(jet.WindowTint789(pane)+1)+"/5   左键调暗  右键调亮":
                "Window tint "+(jet.WindowTint789(pane)+1)+"/5   L darker   R lighter";
        }
        int suiteDoor=-1;
        if(jet.PickSuiteDoor77w(ray,best,out int suite,out float suiteHit)){
            best=suiteHit;bin=tray=shade=seat=-1;suiteDoor=suite;
            target=7000+suite;
            label=jet.SuiteClosed77w(suite)?"Open suite panel":"Close suite panel";
        }
        // The broad walking occluder includes the suite console. In the
        // seated view replace it with the actual front face of this seat's
        // monitor. No ray to another seat can select this display.
        if((jet.jumbo||jet.a388||jet.xlr||(jet.a333||jet.sevenFiftySeven||jet.b767||jet.b777||jet.dreamliner))&&walk.Seat>=2&&jet.PassengerTouch(walk.Seat,ray,1.45f,out float panelHit)&&
            (bin<0&&tray<0&&shade<0&&suiteDoor<0&&electronic<0||panelHit<best)){
            target=5000+walk.Seat;seat=shade=tray=bin=suiteDoor=electronic=-1;
            label=jet.PassengerMode==0?"Flight information":jet.PassengerMode==1?"Switch off screen":jet.jumbo||jet.a388||(jet.a333||jet.sevenFiftySeven||jet.b767||jet.b777||jet.dreamliner)?"Reset display":"Welcome screen";
        }
        int readingLamp=-1;
        if(jet.a388&&jet.PickReading388(walk.Seat,ray,best,out bool lit)){
            readingLamp=walk.Seat;target=8000+readingLamp;
            seat=shade=tray=bin=suiteDoor=electronic=-1;
            label=lit?"Switch off reading lamp":"Switch on reading lamp";
        }
        if(jet.concorde&&jet.PickRoomC(ray,best,out int service,out float serviceHit,out string caption)){
            target=10000+service;label=caption;action=Jet.Command.Panel;best=serviceHit;
            seat=shade=tray=bin=suiteDoor=electronic=readingLamp=-1;
        }
        if(jet.HasForwardLav&&jet.PickLav9(ray,best,out int fixture,out float fixtureHit,out string description)){
            target=10100+fixture;label=description;action=Jet.Command.Panel;best=fixtureHit;
            seat=shade=tray=bin=suiteDoor=electronic=readingLamp=-1;
        }
        if(label==null){if(repeat)pointerPress.Cancel();return;}
        int channel=target>=0&&target<jet.switches.Count?jet.switches[target].channel:0;
        bool throttle=action==Jet.Command.DragThrottle;
        bool roofDial=action==Jet.Command.Roof737&&jet.roof737.Dial(channel);
        bool scroll=roofDial||jet.HasEncoder(target)||action==Jet.Command.YokeTrim||
            action==Jet.Command.MaxMode&&MaxModes.Dial((MaxKey)channel);
        if(repeat){
            if(!scroll||
                !pointerPress.Repeat(button,target,walk.Revision,Time.unscaledTime)){
                pointerPress.Cancel();return;
            }
            Act(action,button==0?1:-1,channel);
            jet.TurnConsole(target,button==0?1:-1);
            if(target>=0&&target<jet.switches.Count)ClickPanel(jet.switches[target].Center);
            return;
        }
        if(throttle||action==Jet.Command.DragColumn){
            var kind=throttle?AircraftInput.Grip.Throttle:AircraftInput.Grip.Column;
            if(button>=0){
                pointerPress.Cancel();
                if(button==0&&down&&CanDrag(kind,channel)){
                    var right=walk.ViewCamera.transform.localRotation*Vector3.right;
                    grip.Begin(kind,walk.Seat,walk.Revision,p.x,p.y,Screen.height,
                        throttle?FlightInputHandler.state.mainThrottle:vessel.ctrlState.mainThrottle,right.z);
                }
                return;
            }
            if(walk.Seat<0||walk.Seat>1||(!throttle&&airbus&&walk.Seat!=channel))
                label="Select the pilot seat for this control";
            else if(throttle&&ThrottleManaged)label="Disconnect automatic thrust first";
            else if(!CanDrag(kind,channel))label="Control inhibited in the current configuration.";
            else if(!throttle&&AutopilotOn)label="Pull past 40% for manual override";
        }
        bool dial=roofDial||action==Jet.Command.Tune789||action==Jet.Command.YokeTrim||action==Jet.Command.MaxMode&&MaxModes.Dial((MaxKey)channel)||
            action==Jet.Command.ConcordeTrim||action==Jet.Command.MaxTrim||action==Jet.Command.Dial777||action==Jet.Command.Dial333||action==Jet.Command.Efis789Dial||action==Jet.Command.HudDim789||action==Jet.Command.Rotary388||action==Jet.Command.Neo19EcamTransfer||action==Jet.Command.OriginalBugL||action==Jet.Command.OriginalBugR||
            action==Jet.Command.SixCardL||action==Jet.Command.SixCardR||
            action==Jet.Command.SixMainL||action==Jet.Command.SixMainR||
            action==Jet.Command.SixLowerL||action==Jet.Command.SixLowerR||
            action==Jet.Command.FiveMapL||action==Jet.Command.FiveMapR||
            action==Jet.Command.FiveChartL||action==Jet.Command.FiveChartR||
            action==Jet.Command.FourN1L||action==Jet.Command.FourN1R||
            action==Jet.Command.ClAdiL||action==Jet.Command.ClAdiR||
            action==Jet.Command.ClHsiL||action==Jet.Command.ClHsiR||
            action==Jet.Command.EcamUpper||action==Jet.Command.EcamLower||
            action==Jet.Command.Rmp1Mhz||action==Jet.Command.Rmp1Khz||
            action==Jet.Command.Rmp2Mhz||action==Jet.Command.Rmp2Khz||
            action==Jet.Command.WxTilt||action==Jet.Command.PanelDim||action==Jet.Command.ConcordeInstrumentDim||
            action==Jet.Command.ConcordeService&&channel==(int)ConcordeControl.CabinAltitude||
            action==Jet.Command.ConcordeAfcs&&channel>=(int)ConcordeMode.AirspeedSelector&&channel<=(int)ConcordeMode.VerticalSpeedSelector;
        if(button<0){
            label=action==Jet.Command.Roof737?jet.roof737.Hint(channel,RVText.Chinese):RVText.T(label);
            if(action==Jet.Command.Gear){
                string reason=GearInputBlock()??(!retract?GearBlocked():null);
                label=reason!=null?RVText.T(reason):GearReadout+" | "+
                    RVText.T(retract?"Click or drag down to extend":"Click or drag up to retract");
            }
            else if(GatedStand&&(action==Jet.Command.FlapUp||action==Jet.Command.FlapDown))
                label+=RVText.T(" | Drag to set ")+GateFlapName+(TwinStand?RVText.T("   L +   R -"):"");
            else if(GatedStand&&action==Jet.Command.Spoilers)label+=RVText.T(" | Drag to set ")+SpeedBrakeSetting;
            else if(TwinStand&&action==Jet.Command.Stab777){
                bool open=(stab777&(1<<channel))!=0,cut=(stab777&(4<<channel))!=0;
                label+=RVText.T(cut?" | R NORM":open?" | L CUTOUT   R close guard":" | L lift guard");
            }
            else if(action==Jet.Command.Memory789)label+=Stored789(channel);
            if(seat>=2)label+="  /  "+JetModel.SeatLabel(aircraft,seat);
            else if(dial)label+=RVText.T("   L +   R -");
            else if(action==Jet.Command.Altitude||action==Jet.Command.Speed||action==Jet.Command.Heading)
                label+=AutopilotOn||ManualCue789?RVText.T("   L +   R -"):Is787||Is777?RVText.T("   Engage A/P or F/D"):RVText.T("   Engage CMD first");
            if(target>=0&&target<jet.switches.Count){
                var cam=walk.ViewCamera;
                float focal=.5f*Screen.height/Mathf.Tan(.5f*cam.fieldOfView*Mathf.Deg2Rad);
                if(FlightDeckPointer.Project(walk.Eye,Quaternion.Inverse(cam.transform.localRotation),focal,
                    walk.ViewRect.center,jet.switches[target].Center,out var center)&&walk.WorldContains(center))
                    DrawMark(center,pointerPress.Held?new Color(1,.68f,.2f):new Color(.33f,1,.68f),6);
            }
            float width=Mathf.Clamp(GUI.skin.box.CalcSize(new GUIContent(label)).x+14,92,Mathf.Min(Screen.width,480));
            GUI.Box(new Rect(Mathf.Clamp(p.x+15,0,Mathf.Max(0,Screen.width-width-3)),Mathf.Max(0,p.y-33),width,28),label);
        }else{
            if(down){
                if(action==Jet.Command.Gear&&target>=0&&target<jet.switches.Count){
                    if(button==0){
                        gearNode=jet.switches[target];
                        var camera=walk.ViewCamera;
                        float distance=Mathf.Max(.15f,(gearNode.Center-walk.Eye).magnitude);
                        float scale=.5f*walk.ViewRect.height/Mathf.Tan(camera.fieldOfView*.5f*Mathf.Deg2Rad);
                        GrabGear(p,scale*.09f/distance);
                    }
                    return;
                }
                pointerPress.Begin(button,target,walk.Revision,p.x,p.y,
                    scroll?Time.unscaledTime:-1);
                if(button==0)jet.PushConsole(target);
                if(button==0&&GatedStand&&target>=0&&target<jet.switches.Count)
                    BeginStandHandle(jet,jet.switches[target],p);
                return;
            }
            if(!pointerPress.End(button,target,walk.Revision,p.x,p.y))return;
            if(jet.HasForwardLav&&target>=10100){
                if(button==0&&jet.ToggleLav9(target-10100)){
                    if(target==10103)CabinSound(ray.GetPoint(best),ConcordeAcoustics.Layer.Vacuum,.51f);
                    else ClickPanel(ray.GetPoint(best));
                }
            }
            else if(jet.concorde&&target>=10000){
                if(button==0&&jet.cabinC.Toggle(target-10000)){
                    ClickPanel(ray.GetPoint(best));
                    if(target==10007&&jet.cabinC.Surprise)
                        ScreenMessages.PostScreenMessage(RVText.T("A little delta. Seat 20A, Mach 2."),4);
                }
            }
            else if(readingLamp>=2){if(button==0)jet.ToggleReading388(readingLamp);}
            else if(suiteDoor>=2){if(button==0)jet.ToggleSuite77w(suiteDoor);}
            else if(electronic>=0){
                int oldTint=jet.WindowTint789(electronic);
                jet.AdjustTint789(electronic,button==0&&!lighter?1:-1);
                if(oldTint!=jet.WindowTint789(electronic))ClickPanel(jet.WindowButton789(electronic));
                windowTint789=jet.SaveTint789();
            }
            else if(bin>=0){if(button==0)jet.JumboToggleBin(bin);}
            else if(target>=5002){
                if(button==0){
                    jet.CyclePassengerDisplay(walk.Seat);
                    RefreshPassengerScreen(jet);
                }
            }
            else if(target==1100){if(button==0)FlightDeckDoor();}
            else if(target>=1000&&target<1000+entryNames.Length){if(button==0)ToggleEntry(target-1000);}
            else if(shade>=0){if(button==0)jet.ToggleShade(shade);}
            else if(tray>=0){if(button==0)jet.ToggleTray(tray);}
            else if(seat>=2){if(button==0&&!jet.SuiteClosed77w(seat))walk.Sit(model,seat);}
            else if(button==0||dial||action==Jet.Command.Memory789||TwinStand&&(action==Jet.Command.FlapDown||action==Jet.Command.Stab777)||action==Jet.Command.Altitude||action==Jet.Command.Speed||action==Jet.Command.Heading)
            {
                Act(action,button==0?1:-1,channel);
                jet.TurnConsole(target,button==0?1:-1);
                if(target>=0&&target<jet.switches.Count)ClickPanel(jet.switches[target].Center);
            }
        }
    }
}
