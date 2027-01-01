using System;
using UnityEngine;

public interface IRVTower
{
    // Implement on the game thread. Frequencies use integer kHz.
    void Transmit(Guid vesselId, int frequency, string message);
}

public sealed partial class RVJet : ModuleCommand
{
    [KSPField] public string variant="";
    Airliner aircraft;
    [KSPField] public bool airbus;
    [KSPField] public bool max8;
    [KSPField] public bool acf;
    [KSPField(isPersistant=true)] public bool slatsOnly;
    [KSPField(isPersistant=true)] public float cleanOne;
    int lastLever;
    float equivalentKnots;
    float xlrMach,xlrCalibrated;
    float PanelAirKnots=>IsQuad?quadCas:UsesTwinJet?cas757:aircraft==Airliner.A321Xlr?xlrCalibrated:equivalentKnots;
    float EffectiveFlap=>JetModel.HighLift(aircraft,flap,cleanOne,xlrTakeoffMix);
    public static IRVTower Tower { get; set; }
    [KSPField(isPersistant = true)] public int frequency = 118000;
    [KSPField(isPersistant=true)] public int ngStandby=118500;
    [KSPField(isPersistant=true)] public float erSkidExtension;
    [KSPField(guiName="Tail skid")] public string skidStatus="RETRACTED";
    float erSkidCompression,erSkidAlert;
    [KSPField(isPersistant=true)] public float fourCrush;
    [KSPField(isPersistant=true)] public bool fourInspection;
    [KSPField(isPersistant=true)] public double fourFuelUsedKg;
    [KSPField(isPersistant=true,guiName="Cabin brightness",guiUnits="%",guiFormat="F0")]
    [UI_FloatRange(minValue=15f,maxValue=100f,stepIncrement=1f)]
    public float fourCabinLevel=100;
    bool CabinDimmable=>Is333||aircraft==Airliner.A321Xlr||aircraft==Airliner.A319Neo||aircraft==Airliner.A318||JetModel.ClEis(aircraft)||aircraft==Airliner.B736||aircraft==Airliner.B732;
    JetModel.OriginalReverse reverse;
    bool IsMax=>JetModel.IsMax(aircraft);
    [KSPField(isPersistant=true)] public int maxCutoff;
    [KSPField(isPersistant=true)] public float maxLeftN1=-1,maxRightN1=-1;

    void MaxFuelLever(int side)
    {
        if(!IsMax||side<0||side>1)return;
        int next=JetModel.MaxCutoff(maxCutoff,engine,side);
        if(!engine){
            RequestStart();
            if(!engine)return;
        }
        if(next==3)engine=false;
        maxCutoff=engine?next:0;
        if(next!=0){
            CancelReverse();
            DisengagePanel("Fuel switch");
        }
    }

    float MaxThrust(Rigidbody body,float throttle,float rho,float dt)
    {
        if(!engine)maxCutoff=0;
        float l=JetModel.MaxEngineStep(ref maxLeftN1,engine&&(maxCutoff&1)==0,throttle,rho,dt,aircraft);
        float r=JetModel.MaxEngineStep(ref maxRightN1,engine&&(maxCutoff&2)==0,throttle,rho,dt,aircraft);
        // The global door and reverse interlocks must see the faster engine.
        spool=Mathf.Max(maxLeftN1,maxRightN1);
        float sum=l+r;
        if(sum<=0)return 0;
        double need=JetModel.FuelDemand(aircraft,sum,dt);
        double fuel=part.RequestResource("LiquidFuel",need);
        if(fuel<need*.999){engine=false;maxCutoff=0;}
        part.AddThermalFlux(JetModel.HeatKw(fuel,dt));
        float available=Mathf.Clamp01((float)(fuel/need));
        // The translational load goes through the common force path.
        // Only the moment from unequal engine thrust is added here.
        body.AddTorque(model.up*(JetModel.MaxEngineArm*available*(reverse.Axial(l)-reverse.Axial(r))));
        return available*sum;
    }

    int loadedMains;
    float runwaySpeed,reverseWheelSpeed;
    float ReverseSpool=>IsConcorde||Is388?
        Mathf.Max(Mathf.Max(quadN1A,quadN1B),Mathf.Max(quadN1C,quadN1D)):
        Is333||Is777?Mathf.Max(spool757L,spool757R):spool;
    // Never re-arm reverse on load. Discard reverse RPM before enabling forward thrust.
    [KSPField(isPersistant=true)] public bool reverseWasActive;
    [KSPField(guiName="Reversers")] public string reverseStatus="STOWED";
    bool ReversePermitted=>JetModel.ReverseAllowed(loadedMains,gear>=.999f&&!retract,engine&&(!IsMax||maxCutoff==0)&&(!Is777||EffectiveCutoff757==0)&&(!IsConcorde||quadCutoff==0&&concordeAfcs.Throttles==0),
        door==0&&!open,!AutopilotOn&&Application.isFocused&&OwnsActiveCommand()&&!vessel.packed);
    [KSPEvent(guiActive=false,guiName="Toggle reverse thrust")]
    public void ToggleReverse()
    {
        if(!IsMax&&aircraft!=Airliner.B732&&!Is333&&!Is777&&!IsConcorde&&!Is388||!vessel)return;
        if(!reverse.Toggle(ReversePermitted,reverseWheelSpeed,vessel.ctrlState.mainThrottle))
            ScreenMessages.PostScreenMessage(RVText.T("Reverse requires both mains loaded, 18 m/s forward, idle throttle, engines on and CMD off."),4);
        reverseStatus=reverse.Status;
    }
    void CancelReverse()
    {
        reverse.Cancel();
        reverseStatus=reverse.Status;
        loadedMains=0;
    }
    float fourCompression;
    bool fourLoaded;
    bool EisServiceReady=>JetModel.ClEis(aircraft)&&vessel&&!vessel.packed&&
        JetModel.FourService(contact,vessel.srfSpeed,spool,vessel.ctrlState.mainThrottle,
            engine,vessel.ActionGroups[KSPActionGroup.Brakes],fourLoaded);
    bool EisServiceAllowed()
    {
        if(EisServiceReady)return true;
        ScreenMessages.PostScreenMessage(RVText.T(aircraft==Airliner.B734?
            "Stop on wheels, set brakes, shut down and unload the tail skid.":
            "Stop on wheels, set brakes, close throttles and shut down."),3);
        return false;
    }
    [KSPEvent(guiActive=false,guiName="Inspect / replace tail skid")]
    public void ServiceFourSkid()
    {
        if(aircraft!=Airliner.B734||!EisServiceAllowed())return;
        bool replaced=fourCrush>0;
        fourCrush=fourCompression=erSkidAlert=0;
        fourInspection=false;
        skidStatus="FIXED";
        if(model&&Airframe.Find(model,out var jet))jet.FourSkidPose(0);
        ScreenMessages.PostScreenMessage(RVText.T(replaced?"Tail skid cartridge replaced.":"Tail skid inspected."),3);
    }
    void ResetFourFuel()
    {
        if(!JetModel.ClEis(aircraft)||!EisServiceAllowed())return;
        fourFuelUsedKg=0;
        if(model&&Airframe.Find(model,out var jet))jet.fourFuelUsedKg=0;
    }
    [KSPField(isPersistant=true)] public bool a319Tx2;
    [KSPField(isPersistant=true)] public int a319OtherVhf;
    [KSPField(isPersistant=true)] public int a319Standby1=118500,a319Standby2=124000;

    void RememberRadios(bool tx2,int other,int firstStandby,int secondStandby)
    {
        a319Tx2=tx2;
        a319OtherVhf=other;
        a319Standby1=firstStandby;
        a319Standby2=secondStandby;
    }
    void RestoreRadios(Jet jet)
    {
        // A pre-radio save has only an active frequency. Recognize the
        // factory VHF 2 channel without changing intentionally equal channels
        // in saves that already contain the second active frequency.
        if(a319OtherVhf==0){
            a319Tx2=frequency==123450;
            a319OtherVhf=a319Tx2?118000:123450;
        }
        jet.BindA319Radio(a319Tx2,a319OtherVhf,a319Standby1,a319Standby2,RememberRadios);
    }
    [KSPField(isPersistant = true)] public bool engine, open, spoilers, retract;
    [KSPField(isPersistant = true)] public int detent;
    [KSPField(isPersistant=true)] public bool namedFlaps;
    [KSPField(isPersistant=true)] public int entryMask=-1;
    [KSPField(isPersistant=true)] public string windowTint789="";
    [KSPField(isPersistant=true)] public float doorL1,doorL2,doorR1,doorR2;
    [KSPField(isPersistant=true)] public bool airstairs=true;
    JetModel.SteepApproach steep;
    // A saved SAL lever at FULL must never become an ordinary airborne
    // speed brake on reload. Re-arm manually after loading a saved approach.
    [KSPField(isPersistant=true)] public bool steepWasSelected;
    [KSPField(guiName="STEEP APPR")] public string steepStatus="OFF";
    [KSPEvent(guiActive=false,guiName="Toggle steep approach")]
    public void ToggleSteep()
    {
        if(aircraft!=Airliner.A318||!vessel)return;
        bool engage=!steep.Selected&&!steep.Ground;
        if(engage&&(!OwnsActiveCommand()||vessel.packed||contact||!engine||spoilers||
            spoiler>.01f||atmosphere.Conflict||vessel.radarAltitude<=30)){
            ScreenMessages.PostScreenMessage(RVText.T("Arm airborne above 30 m with engines on, speed brakes stowed and aircraft control."),4);
            return;
        }
        steep.Select(engage,ref spoilers);
        steepWasSelected=engage;
        steepStatus=steep.Status;
    }
    bool UseAirstairs=>aircraft==Airliner.A319&&airstairs;
    bool StairsUnlocked=>JetModel.CanSelectStairs(aircraft,entryMask,doorL1);
    string StairsLabel=>RVText.T(airstairs?"1L stairs: selected":"1L stairs: off");
    [KSPEvent(guiActive=false,guiName="1L stairs")]
    public void ToggleAirstairs()
    {
        if(!StairsUnlocked){
            if(aircraft==Airliner.A319)ScreenMessages.PostScreenMessage(RVText.T("Close 1L fully before changing the stairs selection."),3);
            return;
        }
        airstairs=!airstairs;
        Events[nameof(ToggleAirstairs)].guiName=StairsLabel;
    }
    string[] entryNames=>JetModel.EntryNames(aircraft);
    bool Requested(int index)=>(entryMask&(1<<index))!=0;
    void ToggleEntry(int index)
    {
        if((slideMask&(1<<index))!=0){ScreenMessages.PostScreenMessage(RVText.T("Service slide before closing this exit."),3);return;}
        int before=entryMask;
        entryMask=JetModel.SelectEntry(entryMask,index,!engine&&CanOpen(),entryNames.Length);
        open=entryMask!=0;
        if(before==entryMask)ScreenMessages.PostScreenMessage(RVText.T("Park on wheels, stop engines, throttle and N1 at zero."),3);
    }
    void AdvanceEntries(float dt)
    {
        bool unsafeToOpen=!CanOpen()||engine;
        if(unsafeToOpen)entryMask=0;
        entryMask|=slideMask;
        open=entryMask!=0;
        doorL1=JetModel.LeafStep(doorL1,entryMask,0,dt,UseAirstairs,unsafeToOpen&&(slideMask&1)==0);
        doorL2=JetModel.LeafStep(doorL2,entryMask,1,dt);
        doorR1=JetModel.LeafStep(doorR1,entryMask,2,dt);
        doorR2=JetModel.LeafStep(doorR2,entryMask,3,dt);
        door=Mathf.Max(Mathf.Max(doorL1,doorL2),Mathf.Max(doorR1,doorR2));
        if(IsConcorde){
            doorL3=JetModel.LeafStep(doorL3,entryMask,4,dt);
            doorR3=JetModel.LeafStep(doorR3,entryMask,5,dt);
            door=Mathf.Max(door,Mathf.Max(doorL3,doorR3));
        }else if(Is388)AdvanceExits388(dt);
        else if(IsJumbo)AdvanceQuadExits(dt);
        else if(UsesTwinJet)StepExtraEntries757(dt);
    }
    [KSPField(isPersistant = true)] public float door, gear = 1, spool, flap, spoiler;
    [KSPField(guiActive = true, guiName = "Annunciator")] public string alert = "Standby";
    [KSPField(guiActive = true, guiName = "ATC")] public string reply = "No clearance";
    readonly AeroLink atmosphere=new AeroLink();
    Vector3 ambientWind;
    [KSPField(isPersistant=true,guiActive=true,guiName="ReAtmo wind with FAR")]
    [UI_Toggle(enabledText="Use if available",disabledText="FAR only")]
    public bool useReAtmoWind;
    [KSPField(guiActive=true,guiName="Aerodynamics")] public string airSource="RVJet";
    readonly CabinView walk = new CabinView();
    [KSPField(isPersistant = true, guiActive = true, guiName = "View numpad keys")]
    [UI_Toggle(enabledText = "On", disabledText = "Off")]
    public bool viewKeys = true;
    float nextRefresh;
    [KSPEvent(guiActive=true,guiName="Open / close flight deck door")]
    public void FlightDeckDoor()
    {
        if(model&&Airframe.Find(model,out var j))j.passage.Toggle();
    }
    [KSPEvent(guiActive = true, guiName = "Explore cabin")]
    public void Explore()
    {
        if (vessel == FlightGlobals.ActiveVessel) walk.Toggle(model);
    }
    protected override void OnDestroy()
    {
        RevokeGuidance("Unload");
        DisposeWarnings();
        GameEvents.onPartWillDie.Remove(WreckageOnDeath);
        if(IsConcorde||Is388||concordeControls)DisposeConcordeAudio();
        if(Is388)Dispose388Sound();
        GameEvents.onGamePause.Remove(PauseFlightControls);
        atmosphere.Detach();
        CleanupUI();
        GameEvents.onVesselChange.Remove(ReleaseCabinOnVesselChange);
        CloseTutorial();
        walk.Close(true);
        CloseCargoView();
        Airframe.Remove(model);
        base.OnDestroy();
    }
    void ReleaseCabinOnVesselChange(Vessel active)
    {
        if (active != vessel) ReleaseCabinControls();
    }
    void RevokeGuidance(string reason)
    {
        ClearPowerTransfer();
        if(AutopilotOn)director.Disconnect(reason);
        // Authority is gone. Do not write to the active craft's throttle.
        if(IsConcorde)concordeAfcs.LoseAuthority();
    }
    void ReleaseCabinControls()
    {
        CancelPointer();
        if(concordeControls)concordeControls.Stop();
        CancelReverse();
        SilenceWarnings();
        RevokeGuidance("Control released");
        walk.Close(true);
        CloseTutorial();
    }
    void OnApplicationFocus(bool focused) { if (!focused) ReleaseCabinControls(); }
    void OnDisable() => ReleaseCabinControls();
    Transform model, placementBounds;
    bool panel, contact, grounded, wheelContactReported;

    Rect window = new Rect(32, 80, 290, 310);
    readonly RaycastHit[] hits = new RaycastHit[24];
    readonly System.Collections.Generic.List<MonoBehaviour> markers = new System.Collections.Generic.List<MonoBehaviour>();

    public void Receive(int khz, string message)
    {
        if (frequency == khz) reply = message;
    }

    [KSPField(isPersistant=true)] public int livery;
    [KSPField(guiActiveEditor=true,guiActive=true,guiName="Livery")] public string paintName="Pacific";
    [KSPEvent(guiActiveEditor=true,guiActive=true,guiName="Previous livery")]
    public void PreviousPaint()=>SelectPaint(livery-1);
    [KSPEvent(guiActiveEditor=true,guiActive=true,guiName="Next livery")]
    public void NextPaint()=>SelectPaint(livery+1);
    void SelectPaint(int choice)
    {
        var paints=IsConcorde?Jet.ConcordePaintNames:Jet.Schemes;
        int count=paints.Length;
        livery=((choice%count)+count)%count;
        paintName=(livery+1)+" / "+count+"  "+paints[livery];
        if(model&&Airframe.Find(model,out var jet))jet.Repaint(livery);
    }
    public override void OnStart(StartState state)
    {
        base.OnStart(state);
        if(HighLogic.LoadedSceneIsFlight)GameEvents.onGamePause.Add(PauseFlightControls);
        aircraft=JetModel.Resolve(variant,airbus,max8,acf);
        airbus=JetModel.IsAirbus(aircraft);
        if(GatedStand)landingDump.Restore(brakeGate737,automaticDump);
        InitialiseDamage();
        bool a318=aircraft==Airliner.A318;
        Fields[nameof(steepStatus)].guiActive=a318;
        Events[nameof(ToggleSteep)].guiActive=a318;
        if(a318&&steepWasSelected){
            spoilers=steepWasSelected=false;
            spoiler=0;
        }
        bool original=aircraft==Airliner.B732;
        if(IsMax){
            maxCutoff=engine?maxCutoff&3:0;
            if(maxCutoff==3){maxCutoff=0;engine=false;}
            float RestoreFan(float fan)=>Mathf.Clamp01(fan>=0&&fan<=1?fan:spool);
            maxLeftN1=RestoreFan(maxLeftN1);maxRightN1=RestoreFan(maxRightN1);
            if(reverseWasActive)maxLeftN1=maxRightN1=engine?.18f:0;
        }
        Fields[nameof(reverseStatus)].guiActive=original||IsMax||Is333||Is777||IsConcorde||Is388;
        Events[nameof(ToggleReverse)].guiActive=original||IsMax||Is333||Is777||IsConcorde||Is388;
        if((original||IsMax||Is333||Is777||IsConcorde||Is388)&&reverseWasActive){
            if(IsConcorde||Is388)quadN1A=quadN1B=quadN1C=quadN1D=0;
            if(Is333||Is777){spool757L=Mathf.Min(spool757L,.18f);spool757R=Mathf.Min(spool757R,.18f);}
            spool=Mathf.Min(spool,engine?.18f:0);
            reverseWasActive=false;
        }
        bool four=aircraft==Airliner.B734;
        Fields[nameof(skidStatus)].guiActive=four||aircraft==Airliner.B739;
        Fields[nameof(fourCabinLevel)].guiActive=CabinDimmable;
        Events[nameof(ServiceFourSkid)].guiActive=four;
        Fields[nameof(skid753Status)].guiActive=Is757Long;
        Events[nameof(ServiceSkid753)].guiActive=Is757Long;
        if(Is757Long){
            crush753=float.IsNaN(crush753)?0:Mathf.Clamp01(crush753);
            skid753Status=crush753>0?"Inspect skid":"Serviceable";
        }
        var stairEvent=Events[nameof(ToggleAirstairs)];
        stairEvent.guiActive=aircraft==Airliner.A319;
        stairEvent.guiName=StairsLabel;
        acf=aircraft==Airliner.A321Acf||aircraft==Airliner.A321Xlr;
        LoadXlr();
        StartFuel333();
        if(Is777)services777.Restore(switchState777,aux777,cabinFeet777);
        LoadConcorde();
        max8=aircraft==Airliner.Max8;
        detent=IsConcorde?0:Is787?Mathf.Clamp(detent,0,Boeing789.LastFlap):IsJumbo||IsTwinBoeing?Mathf.Clamp(detent,0,6):airbus?Mathf.Clamp(detent,0,4):JetModel.RestoreFlaps(detent,namedFlaps);
        lastLever=detent;
        cleanOne=JetModel.HasSlatsOnly(aircraft)?Mathf.Clamp01(cleanOne):0;
        namedFlaps=true;
        if(entryMask<0)doorL1=doorL2=doorR1=doorR2=door;
        entryMask=UsesTwinJet?(entryMask>=0?entryMask&ExitMask757:open?ExitMask757:0):
            Is388&&entryMask>=0?entryMask&65535:IsConcorde&&entryMask>=0?entryMask&63:IsJumbo&&entryMask>=0?entryMask&1023:JetModel.EntryMask(entryMask,open);
        if(UsesTwinJet){
            cutoff757&=3;
            spool757L=float.IsNaN(spool757L)?0:Mathf.Clamp01(spool757L);
            spool757R=float.IsNaN(spool757R)?0:Mathf.Clamp01(spool757R);
        }
        open=entryMask!=0;
        wings=JetModel.WingResponse.Parked(aircraft);
        model = Airframe.Install(part,aircraft);
        if(model&&Airframe.Find(model,out var initial)){
        if(initial.dualVhf)RestoreRadios(initial);
            if(Is787)initial.RestoreTint789(windowTint789);
            if(initial.jumbo||initial.concorde||initial.a388)RestoreQuad(initial);
            if(initial.jumbo||initial.er||initial.plainNg||initial.vintage)initial.NGStandbyKHz=ngStandby;
            if(initial.cl400){
                fourCrush=float.IsNaN(fourCrush)?0:Mathf.Clamp01(fourCrush);
                fourInspection=JetModel.FourInspection(fourInspection,fourCrush,false);
                fourCompression=FourStrike.Rest(fourCrush);
                initial.FourSkidPose(fourCompression);
                skidStatus=fourInspection?"CHECK SKID":"FIXED";
            }
            if(JetModel.ClEis(aircraft)){
                if(!(fourFuelUsedKg>=0)||double.IsInfinity(fourFuelUsedKg))fourFuelUsedKg=0;
                initial.fourFuelUsedKg=fourFuelUsedKg;
            }
            if(CabinDimmable){
                fourCabinLevel=float.IsNaN(fourCabinLevel)?100:Mathf.Clamp(fourCabinLevel,15,100);
                initial.SetCabinLevel(fourCabinLevel*.01f);
            }
            if(initial.er){
                erSkidExtension=Mathf.Clamp01(erSkidExtension);
                initial.ErSkidPose(erSkidExtension,0);
            }
            initial.acfCleanOne=cleanOne;
            initial.xlrFuel=xlrFuel;
            initial.a333FuelDisplay=a333Fuel;
            if(Is333)initial.services333=aux333;
            if(Is777)initial.supply777=services777;
            initial.xlrTakeoffMix=xlrTakeoffMix;
            initial.AirstairsSelected=UseAirstairs;
            RestoreSlides(initial);
            if(UsesTwinJet){
                if(Is777){
                    float RestoreTravel(float value)=>float.IsNaN(value)?0:Mathf.Clamp01(value);
                    doorL3=RestoreTravel(doorL3);doorL4=RestoreTravel(doorL4);doorL5=RestoreTravel(doorL5);
                    doorR3=RestoreTravel(doorR3);doorR4=RestoreTravel(doorR4);doorR5=RestoreTravel(doorR5);
                    StepExtraEntries757(0);
                }
                Sync757(initial);
            }
            else initial.SetEntries(doorL1,doorL2,doorR1,doorR2,entryMask);
        }
        SelectPaint(livery);
        if (!model) alert = "Airframe unavailable";
        else Airframe.Pose(model, 0, 0, 0, flap, spoiler, door, gear, spool, wings, 0);
        if(model)placementBounds=model.Find("Gear placement bounds");
        RefreshLabels();
        SetupUI();
        if (HighLogic.LoadedSceneIsFlight)
        {
            if(model)model.gameObject.AddComponent<RVCameraKey>().Owner=this;
            atmosphere.Attach(part);
            airSource=atmosphere.Status;
            GameEvents.onVesselChange.Remove(ReleaseCabinOnVesselChange);
            GameEvents.onVesselChange.Add(ReleaseCabinOnVesselChange);
        }
    }

    [KSPEvent(guiActive = true, guiName = "Flight deck")]
    public void Panel() => panel = !panel;
    [KSPEvent(guiActive = true, guiName = "Start / shut down engines")]
    public void Engines() { if(IsMax)maxCutoff=0; if(engine)engine=false;else RequestStart(); }
    [KSPEvent(guiActive = true, guiName = "Open / close boarding doors")]
    public void Boarding()
    {
        if(open)entryMask=slideMask;
        else if(!engine&&CanOpen())entryMask=Is388?65535:IsConcorde?63:IsJumbo?1023:UsesTwinJet?ExitMask757:15;
        open=entryMask!=0;
    }
    bool CanOpen() => (!UsesTwinJet||(spool757L<.02f&&spool757R<.02f)) && JetModel.SafeDoor(contact, vessel.srfSpeed, spool, vessel.ctrlState.mainThrottle);
    [KSPEvent(guiActive = true, guiName = "Toggle landing gear")]
    public void Gear()
    {
        if(IsConcorde&&gearNeutralC){gearNeutralC=false;return;}
        if(retract||(!contact&&!vessel.Landed&&!open&&door==0))retract=!retract;
    }
    [KSPEvent(guiActive = true, guiName = "Toggle speed brakes")]
    public void SpeedBrakes()
    {
        if(WingSlides)return;
        if(GatedStand)SetSpeedBrakeGate(SpeedBrakeGate==0?(loadedMains!=0?3:2):0);
        else spoilers=!spoilers;
    }
    [KSPEvent(guiActive = true, guiName = "Extend flaps")]
    public void Extend() => SelectFlapDetent(Math.Min(IsConcorde?0:Is787?Boeing789.LastFlap:IsJumbo||IsTwinBoeing?6:airbus?4:8,detent+1));
    [KSPEvent(guiActive = true, guiName = "Retract flaps")]
    public void RetractFlaps() => SelectFlapDetent(Math.Max(0,detent-1));

    void SelectFlapDetent(int next)
    {
        if(aircraft==Airliner.A321Xlr)
            xlrDeparting=JetModel.XlrDepartureMode(xlrDeparting,detent,next,loadedMains,
                vessel?vessel.srfSpeed:double.PositiveInfinity);
        detent=next;
    }
    [KSPAction("Toggle landing gear", KSPActionGroup.Gear)]
    public void GearAction(KSPActionParam p) => Gear();

    void OnGUI()
    {
        if(HighLogic.LoadedSceneIsFlight&&vessel==FlightGlobals.ActiveVessel)RefreshLabels();
        walk.Draw();
        CockpitGUI();
        if (panel && HighLogic.LoadedSceneIsFlight && vessel == FlightGlobals.ActiveVessel)
            window = GUILayout.Window(GetInstanceID(), window, Draw, "ReVehicles | "+JetModel.Title(aircraft));
    }
    void Draw(int id)
    {
        GUILayout.BeginHorizontal();
        if(GUILayout.Button(RVText.T("Flight"))){services=lightPage=false;panelScroll=Vector2.zero;}
        if(GUILayout.Button(RVText.T("Ground"))){services=true;lightPage=false;panelScroll=Vector2.zero;}
        if(GUILayout.Button(RVText.T("Lights"))){lightPage=true;services=false;panelScroll=Vector2.zero;}
        if(GUILayout.Button(RVText.Chinese?"EN":"中文",GUILayout.Width(49))){
            RVText.Set(!RVText.Chinese);RefreshLabels();
        }
        GUILayout.EndHorizontal();
        panelScroll=GUILayout.BeginScrollView(panelScroll,GUILayout.Width(328),GUILayout.Height(Mathf.Min(550,Mathf.Max(125,Screen.height-188))));
        if(services)ServicePanel();
        else if(lightPage)ExteriorPanel();
        else FlightPanel();
        GUILayout.EndScrollView();
        if(GUILayout.Button(RVText.T("Close")))panel=false;
        GUI.DragWindow(new Rect(0,0,10000,22));
    }
    void FlightPanel()
    {
        if(atmosphere.Conflict)GUILayout.Label(airSource);
        GUILayout.Label(RVText.T(alert) + "   N1 " + spool.ToString("P0"));
        if((IsMax||aircraft==Airliner.B732||Is333||Is777||IsConcorde||Is388)&&GUILayout.Button((RVText.Chinese?"反推 | " : "Reverse thrust | ")+RVText.T(reverseStatus)))ToggleReverse();
        if(aircraft==Airliner.B734&&fourInspection&&GUILayout.Button(RVText.T("Inspect / replace tail skid")))ServiceFourSkid();
        if (GUILayout.Button(engine ? RVText.T("Engine cutoff") : RVText.T("Engine start"))) Engines();
        if(model&&Airframe.Find(model,out var viewed)){
            var doorState=viewed.passage;
            if(GUILayout.Button(doorState.Waiting?RVText.T("Step clear of flight deck door | Reverse"):
               doorState.Requested?RVText.T("Close flight deck door"):RVText.T("Open flight deck door")))FlightDeckDoor();
        }
        GUILayout.BeginHorizontal();
        if(GUILayout.Button(open?RVText.T("Close exits"):RVText.T("Open exits")))Boarding();
        for(int k=0;k<4;k++)
            if(GUILayout.Button(entryNames[k]+(Requested(k)?" -":" +")))ToggleEntry(k);
        GUILayout.EndHorizontal();
        if(IsConcorde)ConcordePanel();
        if(IsJumbo||Is388)QuadControls();
        if(UsesTwinJet)Controls757();
        if(IsMax){
            GUILayout.BeginHorizontal();
            if(GUILayout.Button(RVText.T(engine&&(maxCutoff&1)==0?"L RUN":"L CUT")))MaxFuelLever(0);
            if(GUILayout.Button(RVText.T(engine&&(maxCutoff&2)==0?"R RUN":"R CUT")))MaxFuelLever(1);
            GUILayout.EndHorizontal();
        }
        if(aircraft==Airliner.A319){
            bool enabled=GUI.enabled;
            GUI.enabled=enabled&&StairsUnlocked;
            if(GUILayout.Button(StairsLabel))ToggleAirstairs();
            GUI.enabled=enabled;
        }
        if (GUILayout.Button((RVText.Chinese?"起落架 ":"Gear ") + gear.ToString("P0"))) Gear();
        if(aircraft==Airliner.A318&&GUILayout.Button(RVText.T("STEEP APPR | ")+RVText.T(steepStatus)))ToggleSteep();
        if(!IsConcorde){
        string brakeSetting=GatedStand?SpeedBrakeSetting+" "+spoiler.ToString("P0"):steep.Selected?(spoilers?"FULL":"RETRACT"):spoiler.ToString("P0");
        if (GUILayout.Button((RVText.Chinese?"减速板 ":"Speed brakes ") + brakeSetting)) SpeedBrakes();
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("-")) RetractFlaps();
        string setting=(Is333||Is388||JetModel.HasSlatsOnly(aircraft))&&detent==1&&!slatsOnly?"1+F":(Is388?Airbus380.Positions:IsJumbo?JumboModel.Positions:Is787?Boeing789.Flaps:Is777?Boeing777.Flaps:Is767?Boeing767.Flaps:IsTwinBoeing?Boeing757.Flaps:Is333?Airbus333.Flaps:airbus?JetModel.AirbusPositions:JetModel.Positions)[detent];
        bool moving=Mathf.Abs(flap-FlapCommand)>.001f||
            JetModel.HasSlatsOnly(aircraft)&&detent==1&&Mathf.Abs(cleanOne-(slatsOnly?1:0))>.001f;
        if(xlrFuel!=null&&(detent==2||detent==3))setting+=(xlrDeparting?" TO ":" APPR ")+JetModel.XlrTrailing(flap,cleanOne,xlrTakeoffMix).ToString("F0")+"°";
        GUILayout.Label((RVText.Chinese?"襟翼 ":"Flaps ")+setting+(moving?(RVText.Chinese?"  移动中":"  MOVING"):""));
        if (GUILayout.Button("+")) Extend();
        GUILayout.EndHorizontal();
        }
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("-")) frequency = Math.Max(118000, frequency - 25);
        GUILayout.Label((frequency / 1000f).ToString("F3") + " MHz");
        if (GUILayout.Button("+")) frequency = Math.Min(136975, frequency + 25);
        GUILayout.EndHorizontal();
        if (GUILayout.Button(RVText.T("Request clearance")))
        {
            reply = Tower == null ? "Tower offline" : "Transmitting";
            Tower?.Transmit(vessel.id, frequency, "REQUEST_CLEARANCE");
        }
        GUILayout.Label(RVText.T(reply));
        GUILayout.BeginHorizontal();
        if(GUILayout.Button("<",GUILayout.Width(34)))PreviousPaint();
        GUILayout.Label(paintName);
        if(GUILayout.Button(">",GUILayout.Width(34)))NextPaint();
        GUILayout.EndHorizontal();
        GuidancePanel();
        if (GUILayout.Button(RVText.T("Captain seat"))) { walk.Show(model,0);panel=false; }
        if (ReVehiclesBridge.HasAirports && GUILayout.Button(RVText.T("ReCivil airports"))) OpenAirports();
        if (GUILayout.Button(RVText.T("Aircraft tutorial"))) { OpenTutorial();panel=false; }
        if (GUILayout.Button(RVText.T("Explore cabin"))) { Explore(); panel = false; }

    }

    public override void OnUpdate()
    {
        base.OnUpdate();
        if (!model || !HighLogic.LoadedSceneIsFlight || vessel == null) {
            if(IsConcorde||Is388||concordeControls)StopConcordeAudio();
            if(Is388)Stop388Sound();
            ReleaseCabinControls();
            return;
        }
        bool allowed = Application.isFocused && OwnsActiveCommand() && !vessel.packed;
        if(!allowed)CancelReverse();
        if(!allowed&&!(Application.isFocused&&!vessel.packed&&KeepPanelGuidance))RevokeGuidance("Control unavailable");
        walk.InputStep(model, allowed, viewKeys);
        StepCockpitPointer();
        UpdateWarnings(allowed);
        if (Time.unscaledTime >= nextRefresh || (walk.Active && !viewWasActive))
        {
            nextRefresh = Time.unscaledTime + .4f;
            Airframe.Refresh(model, walk.Active);
        }
        viewWasActive = walk.Active;
        if(Airframe.Find(model,out var airframe)){
            if(airframe.maxPanel){
                airframe.maxModes=maxMcp;
                airframe.maxTrim=Mathf.Clamp(vessel.ctrlState.pitchTrim,-1,1);
                airframe.MaxEngines(engine?maxCutoff:3,maxLeftN1,maxRightN1,reverse.Extension,reverse.Power);
            }
            if(airframe.original){
                airframe.originalReverseRequested=reverse.Requested;
                airframe.originalReverseRecovering=reverse.Recovering;
                airframe.originalReversePower=reverse.Power;
                airframe.originalReverseExtension=reverse.Extension;
                airframe.OriginalReversePose(reverse.Extension);
            }
            if(airframe.a318){
                airframe.steepSelected=steep.Selected;
                airframe.steepLever=steep.Selected&&spoilers;
                airframe.steepActive=steep.Active;
                airframe.steepExtension=steep.Extension;
                airframe.steepCue=steep.Cue;
            }
            if(airframe.cl400)airframe.FourSkidPose(fourCompression);
            if(CabinDimmable)airframe.SetCabinLevel(fourCabinLevel*.01f);
            if(airframe.er)airframe.ErSkidPose(erSkidExtension,erSkidCompression);
            if(GatedStand){
                airframe.gearRequest737=retract?0:1;
                airframe.brakeRequest737=SpeedBrakeGate;
                if(Is777){
                    airframe.Reverse777=reverse.Extension;
                    airframe.FuelSelected777=cutoff757;
                    airframe.StabMask777=Boeing777.NormalizeStab(stab777);
                }
            }
            airframe.FlapSelector=detent;
            if(!ThrottleManaged)airframe.leverThrust=reverse.Lever(deferredPower??vessel.ctrlState.mainThrottle);
            if(airframe.jumbo)QuadSignals(airframe);
            if(airframe.a388){Sync388(airframe);Update388Sound(airframe);}
            if((walk.Active||airframe.ReleasingKey)&&(airframe.a388||airframe.a333||airframe.b777))
                airframe.MoveConsole(pointerPress.Target,walk.Active?Time.unscaledDeltaTime:1);
            if(airframe.concorde){
                SyncConcorde(airframe);
                UpdateConcordeSound(airframe);
            }
            airframe.acfCleanOne=cleanOne;
            airframe.xlrTakeoffMix=xlrTakeoffMix;
            if(airbus){
                airframe.AirbusPilotSide=walk.Seat==1?1:0;
                if(airframe.neoSystems)airframe.equivalentKnots=PanelAirKnots;
            }
            if(!FlightDriver.Pause&&airframe.passage.Step(Time.deltaTime,walk.DoorwayOccupied,walk.Eye.x,walk.Eye.z))
                airframe.PoseDeckDoor();
            airframe.AirstairsSelected=UseAirstairs;
            if(UsesTwinJet)Sync757(airframe);
            else airframe.SetEntries(doorL1,doorL2,doorR1,doorR2,entryMask);
            if(!FlightDriver.Pause)airframe.EvacPose(slideMask,Time.deltaTime);
            airframe.ExtendedLights(strobes,turnoffs,inspection,tailLogo,gear,grounded&&contact);
            airframe.SetLights(landingLight,taxiLight,redBeacon,positionLight,gear);
            airframe.SyncCabinLight(cabinLight&&(!IsConcorde||concordeServices.MainAc));
        }
        Airframe.Pose(model, surfaceRoll, surfacePitch, surfaceYaw, flap, spoiler, door, gear, spool, wings, Time.deltaTime);
        Vector3 up = vessel.upAxis;
        Airframe.Instruments(model, (float)vessel.horizontalSrfSpeed, (float)vessel.altitude, (float)vessel.verticalSpeed,
            JetModel.PitchDegrees(Vector3.Dot(model.forward, up)),
            JetModel.BankDegrees(Vector3.Dot(model.right, up), Vector3.Dot(model.up, up)));
        if(walk.Active){
            if(Is787&&Airframe.Find(model,out var projected)){
                try{walk.Render(part);}
                finally{projected.HideHud789();}
            }else walk.Render(part);
        }
    }
    bool viewWasActive;
    JetModel.WingResponse wings;
    float surfaceRoll,surfacePitch,surfaceYaw,semiLeverTilt;

    public override void OnFixedUpdate()
    {
        base.OnFixedUpdate();
        if (!model || !HighLogic.LoadedSceneIsFlight || !vessel || vessel.packed || !part.Rigidbody) return;
        if(placementBounds){
            placementBounds.gameObject.SetActive(false);
            Destroy(placementBounds.gameObject);
            placementBounds=null;
        }
        var rb = part.Rigidbody;
        if(ApplyImpact())return;
        atmosphere.AllowWeatherWind=useReAtmoWind;
        ambientWind=atmosphere.Wind(vessel.mainBody,rb.position);
        airSource=atmosphere.Status;
        var c = vessel.ctrlState;
        if(Is388&&Airframe.Find(model,out var active388))Advance388(active388,TimeWarp.fixedDeltaTime);
        if(Is333)Advance333(TimeWarp.fixedDeltaTime);
        if(Is777)Systems777(TimeWarp.fixedDeltaTime);
        c = GuidedControls(PilotControls(PowerForPilot(c)));
        if(Is777&&Airframe.Find(model,out var deck777)&&deck777.station777!=null){
            deck777.station777.Rate=director.RateLimit388;
            deck777.station777.Fuel=(float)(part.Resources["LiquidFuel"]?.amount??0)*5;
        }
        if(Is333&&Airframe.Find(model,out var active333))Tick333(active333,TimeWarp.fixedDeltaTime);
        float dt = TimeWarp.fixedDeltaTime;
        if (dt <= 0) return;
        if(SlidesOut){engine=false;retract=false;gearNeutralC=false;vessel.ActionGroups.SetGroup(KSPActionGroup.Brakes,true);}
        if(WingSlides){spoilers=false;surfaceRoll=0;}
        Vector3 v = vessel.srf_velocity;
        Vector3 f = model.forward, r = model.right, u = model.up;
        bool leverLocked=false;
        if(Is78X){
            bool down=gear>.99f&&!retract,onGround=contact&&grounded;
            leverLocked=Boeing78X.RotationLock(onGround,down,GuidancePower757,
                vessel.ActionGroups[KSPActionGroup.Brakes],Vector3.Dot(v,f),c.mainThrottle);
            float pitch=JetModel.PitchDegrees(Vector3.Dot(f,vessel.upAxis));
            semiLeverTilt=Boeing78X.AdvanceTilt(semiLeverTilt,down,onGround,leverLocked,pitch,dt);
        }
        contact = grounded = false;
        loadedMains=0;
        runwaySpeed=0;
        reverseWheelSpeed=float.PositiveInfinity;
        if(Airframe.Find(model,out var rig)){
            rig.ResetContacts(dt);
            if(Is78X)rig.SemiLeverTilt78X=semiLeverTilt;
            rig.leverThrust=reverse.Lever(c.mainThrottle);
        }
        if(gear>.99f&&Is388){
            for(int station=0;station<5;station++)
                for(int axle=0;axle<Airbus380.Axles(station);axle++)
                    Wheel(rb,v,f,u,Airbus380.GearX(station),Airbus380.GearZ(station)+Jet.AxleOffset388(station,axle),
                        Airbus380.Share(station)/Airbus380.Axles(station),c.yaw,station,axle);
        }else if(gear>.99f&&IsConcorde)ConcordeWheels(rb,v,f,u,c.yaw);
        else if(gear>.99f&&IsJumbo){
            for(int i=0;i<5;i++)Wheel(rb,v,f,u,IsIntercontinental?Intercontinental.GearX(i):JumboModel.Track(i),
                IsIntercontinental?Intercontinental.GearZ(i):JumboModel.Station(i),JumboModel.Share(i),c.yaw,i);
        }else if(gear>.99f&&Is333){
            float steer=Airbus333.NoseSteer(c.yaw,v.magnitude);
            Wheel(rb,v,f,u,0,Airbus333.NoseZ,Airbus333.NoseShare,steer,axle77w:0);
            const float share=(1-Airbus333.NoseShare)*.25f;
            for(int side=-1;side<=1;side+=2){
                float track=side*Airbus333.Track*.5f;
                Wheel(rb,v,f,u,track,Airbus333.MainZ+Airbus333.Axle,share,0,axle77w:0);
                Wheel(rb,v,f,u,track,Airbus333.MainZ-Airbus333.Axle,share,0,axle77w:1);
            }
        }else if(gear>.99f&&Is787){
            float steer=Boeing789.NoseSteer(c.yaw,v.magnitude);
            float noseShare=Is78X?Boeing78X.NoseShare:Is788?Boeing788.NoseShare:Boeing789.NoseShare;
            Wheel(rb,v,f,u,0,Boeing789.NoseZ,noseShare,steer,axle77w:0);
            float share=(1-noseShare)*.25f,main=JetModel.MainStation(aircraft);
            float axle=Is788?Boeing788.Axle:Boeing789.Axle,rise=0,transfer=0;
            if(Is78X){
                Boeing78X.AxleOffsets(semiLeverTilt,out axle,out rise);
                if(leverLocked)transfer=.48f*semiLeverTilt/Boeing78X.TakeoffTilt;
            }
            for(int side=-1;side<=1;side+=2){
                float x=side*Boeing789.MainTrack*.5f;
                Wheel(rb,v,f,u,x,main+axle,share*(1-transfer),0,axle77w:0,height:rise);
                Wheel(rb,v,f,u,x,main-axle,share*(1+transfer),0,axle77w:1,height:-rise);
            }
        }else if(gear>.99f&&Is777){
            float taxiSpeed=v.magnitude;
            float steer=Boeing777.NoseSteer(c.yaw,taxiSpeed);
            float rearSteer=Boeing777.RearSteer(steer);
            Wheel(rb,v,f,u,0,JetModel.NoseStation(aircraft),Boeing777.NoseShare,steer,axle77w:0);
            const float load=(1-Boeing777.NoseShare)/6f;
            for(int side=-1;side<=1;side+=2){
                float track=side*Boeing777.MainTrack*.5f;
                Wheel(rb,v,f,u,track,Boeing777.MainZ+Boeing777.FrontAxle,load,0,axle77w:0);
                Wheel(rb,v,f,u,track,Boeing777.MainZ,load,0,axle77w:1);
                Wheel(rb,v,f,u,track,Boeing777.MainZ-Boeing777.AftAxle,load,rearSteer,axle77w:2);
            }
        }else if(gear>.99f&&IsTwinBoeing){
            float halfTrack=(Is767?Boeing767.MainTrack:Boeing757.MainTrack)*.5f;
            float noseShare=Is767?Boeing767.NoseShare:Boeing757.NoseShare,share=(1-noseShare)*.5f;
            float main=JetModel.MainStation(aircraft),nose=JetModel.NoseStation(aircraft);
            Wheel(rb,v,f,u,-halfTrack,main,share,0);
            Wheel(rb,v,f,u,0,nose,noseShare,c.yaw);
            Wheel(rb,v,f,u,halfTrack,main,share,0);
        }else if (gear > .99f)
        {
            float main=JetModel.MainStation(aircraft),offset=airbus?3.795f:JetModel.Vintage(aircraft)?JetModel.ClHalfTrack:2.86f;
            Wheel(rb, v, f, u, 0, JetModel.NoseStation(aircraft), 1f/9, c.yaw);
            Wheel(rb, v, f, u, -offset, main, 4f/9, 0);
            Wheel(rb, v, f, u, offset, main, 4f/9, 0);
        }
        if(aircraft==Airliner.B739||aircraft==Airliner.B734)TailSkid(rb,v,u,dt);
        if(Is757Long)SkidContact753(rig,rb,v,u,dt);
        ReportGroundContact();
        AdvanceEntries(dt);
        if(!IsConcorde||!gearNeutralC&&concordeServices.Gear(retract))
            gear = JetModel.Approach(gear, retract ? 0 : 1, dt, Is388?16.8f:IsConcorde?12.6f:IsJumbo?14:UsesTwinJet?11:8);
        float rho = (float)vessel.atmDensity;
        if(IsQuad||UsesTwinJet||JetModel.HasSlatsOnly(aircraft)||JetModel.Vintage(aircraft)||JetModel.PlainNg(aircraft)||aircraft==Airliner.B739)
            equivalentKnots=JetModel.EquivalentKnots((v-ambientWind).magnitude,rho);
        if(IsQuad){
            float sonic=(float)vessel.speedOfSound;
            quadMach=sonic>0?(v-ambientWind).magnitude/sonic:0;
            quadCas=IsConcorde?ConcordeSystems.Calibrated((v-ambientWind).magnitude,rho,quadMach):
                JetModel.CalibratedKnots(equivalentKnots,quadMach);
        }
        if(UsesTwinJet){
            float sonic=(float)vessel.speedOfSound;
            mach757=sonic>0?(v-ambientWind).magnitude/sonic:0;
            cas757=JetModel.CalibratedKnots(equivalentKnots,mach757);
        }
        if(JetModel.HasSlatsOnly(aircraft)){
            if(aircraft==Airliner.A321Xlr){
                float sonic=(float)vessel.speedOfSound;
                xlrMach=sonic>0?(v-ambientWind).magnitude/sonic:0;
                xlrCalibrated=JetModel.CalibratedKnots(equivalentKnots,xlrMach);
            }
            slatsOnly=JetModel.AcfSlatsOnly(detent,lastLever,slatsOnly,PanelAirKnots);
            // During retraction from slats only keep the trailing edge at zero.
            if(flap<=0)cleanOne=slatsOnly?1:0;
            else if(detent!=0)cleanOne=JetModel.Approach(cleanOne,slatsOnly?1:0,dt,6);
            lastLever=detent;
        }
        if(Is388)slatsOnly=detent==1&&!grounded&&quadCas>=212;
        if(Is333)slatsOnly=Airbus333.SlatsOnly(detent,false,slatsOnly,grounded&&contact,cas757);
        float flapTarget=Is787?Boeing789.FlapTarget(detent,flap,cas757,(float)vessel.altitude):Is777?Boeing777.FlapTarget(detent,flap,cas757,(float)vessel.altitude):FlapCommand;
        flap = JetModel.Approach(flap, flapTarget, dt, IsJumbo?36:UsesTwinJet?30:24);
        if (!vessel.mainBody.atmosphereContainsOxygen || rho < .02f) engine = false;
        float throttle=c.mainThrottle;
        if(IsMax||aircraft==Airliner.B732||Is333||Is777||IsConcorde||Is388){
            throttle=reverse.Step(ReversePermitted,reverseWheelSpeed,throttle,ReverseSpool,dt);
            reverseWasActive=reverse.Active;
        }
        float thrust;
        if(IsConcorde){
            StepConcordeServices(dt,throttle);
            thrust=PowerConcorde(rig,rb,throttle,rho,dt);
        }
        else if(IsJumbo||Is388)thrust=QuadPower(rig,rb,throttle,rho,dt);
        else if(UsesTwinJet)thrust=Power757(rig,rb,throttle,rho,dt);
        else if(IsMax)thrust=MaxThrust(rb,throttle,rho,dt);
        else{
        spool = JetModel.Approach(spool, engine ? .18f + .82f * throttle : 0, dt, 6);
        thrust = engine ? JetModel.TakeoffThrust(aircraft) * spool * spool * Mathf.Clamp01(rho / 1.225f) : 0;
            if(rig!=null&&(rig.vintage||rig.six||rig.a318||rig.neoSystems))rig.clFuelKgPerHour=0;
        if(xlrFuel!=null)StepXlr(dt);
        if (thrust > 0)
        {
            double demand = JetModel.FuelDemand(aircraft,thrust,dt);
            double request=xlrFuel==null?demand:xlrFuel.AvailableUnits(demand);
            double supplied=request>0?part.RequestResource("LiquidFuel",request):0;
            if(xlrFuel!=null)xlrFuel.Burn(supplied);
        if(rig!=null&&(rig.vintage||rig.six||rig.a318||rig.neoSystems))rig.clFuelKgPerHour=JetModel.FuelPerEngine(supplied,dt);
            if(JetModel.ClEis(aircraft)){
                fourFuelUsedKg+=JetModel.FuelUsedPerEngine(supplied);
                if(rig!=null)rig.fourFuelUsedKg=fourFuelUsedKg;
            }
            if (supplied < demand * .999) engine = false;
            thrust *= (float)(supplied / demand);
            part.AddThermalFlux(JetModel.HeatKw(supplied, dt));
        }
        if(xlrFuel!=null)UpdateXlrBalance();
        }
        if(IsMax||aircraft==Airliner.B732||Is333||Is777||IsConcorde){
            if(!engine)reverse.Cancel();
            thrust=reverse.Axial(thrust);
            reverseStatus=reverse.Status;
            if(Is333&&rig!=null)rig.Reverse333=reverse.Extension;
            if(Is777&&rig!=null)rig.Reverse777=reverse.Extension;
            if(IsConcorde&&rig!=null)rig.ReverseC=reverse.Extension;
        }
        if(Is388){if(!engine)reverse.Cancel();reverseStatus=reverse.Status;}
        bool ordinary=spoilers;
        if(aircraft==Airliner.A318){
            // Approximate radio height using the reference gear-to-body
            // offset. EAS stands in for IAS at low approach speeds.
            float radio=Mathf.Max(0,(float)vessel.radarAltitude-3.8f);
            bool configured=!retract&&gear>.999f&&detent==4&&flap>.999f&&equivalentKnots<=177;
            ordinary=steep.Step(dt,radio,engine&&!atmosphere.Conflict&&!open&&door==0,
                configured,throttle,loadedMains,ref spoilers);
            steepWasSelected=steep.Selected||steep.Ground;
            steepStatus=steep.Cue.Length==0?steep.Status:steep.Cue;
        }
        float brakeTarget=GatedStand?LandingBrakeTarget(c.mainThrottle,dt):ordinary?1:0;
        if(aircraft==Airliner.B763&&ordinary)
            brakeTarget=Boeing767.SpeedBrakeLimit(cas757,(float)vessel.GetTotalMass(),flap,loadedMains==3);
        spoiler=JetModel.Approach(spoiler,brakeTarget,dt,steep.Ground?.55f:1.4f);
        // Wheels and door interlocks use planet-relative velocity. Only
        // aerodynamic forces and flow angles are relative to the airmass.
        v-=ambientWind;
        if(atmosphere.Conflict){
            RevokeGuidance("Aero conflict");
            alert=airSource;
            rb.AddForce(f*thrust);
            wings.Step(0,0,dt,aircraft);
            return;
        }
        float speed = v.magnitude;
        float forward = Vector3.Dot(f, v);
        float alpha = Mathf.Atan2(-Vector3.Dot(v, u), Mathf.Max(.1f, forward));
        float beta = Mathf.Asin(Mathf.Clamp(Vector3.Dot(v, r) / Mathf.Max(.1f, speed), -1, 1));
        float qS = JetModel.DynamicLoad(rho, speed,aircraft);
        float axialLoad = JetModel.DynamicLoad(rho, Mathf.Max(0, forward),aircraft);
        float controlAuthority=IsConcorde?concordeServices.Controls:1;
        surfaceRoll=JetModel.Approach(surfaceRoll,WingSlides?0:controlAuthority*Mathf.Clamp(c.roll,-1,1),dt,.22f);
        surfacePitch=JetModel.Approach(surfacePitch,controlAuthority*Mathf.Clamp(c.pitch,-1,1),dt,.21f);
        surfaceYaw=JetModel.Approach(surfaceYaw,controlAuthority*Mathf.Clamp(c.yaw,-1,1),dt,.29f);
        bool groundSpoilers=UsesTwinJet&&loadedMains==3;
        if(UsesTwinJet&&rig!=null){
            if(Is333){
                rig.Knots333=cas757;rig.Autopilot333=AutopilotOn;rig.GroundSpoilers333=groundSpoilers;
                rig.Trim333=JetModel.Approach(rig.Trim333,contact?0:Mathf.Clamp(alpha*Mathf.Rad2Deg*.39f-2.7f*surfacePitch,-6.2f,7.8f),dt,8.5f);
            }
            rig.Ground757=groundSpoilers;
            rig.Ground763=rig.GroundSpoilers77w=rig.GroundSpoilers789=groundSpoilers;
            if(Is777){
                float pitch=JetModel.PitchDegrees(Vector3.Dot(f,vessel.upAxis));
                rig.Rotation77w=!Is772&&!reverse.Active&&groundSpoilers&&throttle>=.55f&&runwaySpeed>30?pitch:0;
            }
        }
        float port=Is333?Airbus333.Spoiler(spoiler,surfaceRoll,-1,flap,groundSpoilers):Is787?Boeing789.Spoiler(spoiler,surfaceRoll,-1,groundSpoilers):Is777?Boeing777.Spoiler(spoiler,surfaceRoll,-1,groundSpoilers):Is767?Boeing767.Spoiler(spoiler,surfaceRoll,-1,groundSpoilers):IsTwinBoeing?Boeing757.Spoiler(spoiler,surfaceRoll,-1,groundSpoilers):JetModel.Spoiler(spoiler,surfaceRoll,-1);
        float starboard=Is333?Airbus333.Spoiler(spoiler,surfaceRoll,1,flap,groundSpoilers):Is787?Boeing789.Spoiler(spoiler,surfaceRoll,1,groundSpoilers):Is777?Boeing777.Spoiler(spoiler,surfaceRoll,1,groundSpoilers):Is767?Boeing767.Spoiler(spoiler,surfaceRoll,1,groundSpoilers):IsTwinBoeing?Boeing757.Spoiler(spoiler,surfaceRoll,1,groundSpoilers):JetModel.Spoiler(spoiler,surfaceRoll,1);
        float symmetric=(port+starboard)*.5f;
        float highLift=EffectiveFlap;
        float liftSpoiler=aircraft==Airliner.A318?steep.AerodynamicFraction(symmetric):symmetric;
        float cl = Is388?Airbus380.Lift(alpha,flap,liftSpoiler):IsConcorde?ConcordeSystems.Lift(alpha,quadMach):IsJumbo?JumboModel.Lift(alpha,flap,liftSpoiler):Is333?Airbus333.Lift(alpha,flap,liftSpoiler):Is787?Boeing789.Lift(alpha,flap,liftSpoiler):Is777?Boeing777.Lift(alpha,flap,liftSpoiler):Is767?Boeing767.Lift(alpha,flap,liftSpoiler):IsTwinBoeing?Boeing757.Lift(alpha,flap,liftSpoiler):JetModel.Lift(alpha, highLift, liftSpoiler);
        float drag = Is388?Airbus380.Drag(cl,flap,symmetric,gear,alpha,quadMach):IsConcorde?ConcordeSystems.Drag(cl,alpha,quadMach,gear,noseDegreesC):IsJumbo?JumboModel.Drag(cl,flap,symmetric,gear,alpha,quadMach,IsIntercontinental):
            Is333?Airbus333.Drag(cl,flap,symmetric,gear,alpha,mach757):Is78X?Boeing78X.Drag(cl,flap,symmetric,gear,alpha,mach757):Is788?Boeing788.Drag(cl,flap,symmetric,gear,alpha,mach757):Is787?Boeing789.Drag(cl,flap,symmetric,gear,alpha,mach757):Is777?Boeing777.Drag(cl,flap,symmetric,gear,alpha,mach757,Is772):Is767?Boeing767.Drag(cl,flap,symmetric,gear,alpha,mach757,Is762):
            IsTwinBoeing?Boeing757.Drag(cl,flap,symmetric,gear,alpha,mach757,Is757Long):JetModel.Drag(cl, highLift, symmetric, gear, alpha,aircraft);
        if(aircraft==Airliner.A318)drag+=steep.ExtraDrag(symmetric);
        float lift = axialLoad * cl*(ImpactDamage.Remaining(portDamage)+ImpactDamage.Remaining(starboardDamage))*.5f;
        drag+=.059f*Mathf.Clamp01(hullDamage)+.027f*Mathf.Clamp01(portDamage+starboardDamage);
        bool replacesBody=false;
        Vector3 weatherLoad=vessel.parts.Count==1
            ? atmosphere.Weather(vessel,out replacesBody) : Vector3.zero;
        // Replacement modes already supply body drag. Keep induced, device
        // and gear drag plus lift and control moments on the modeled wing.
        drag-=JetModel.DragCredit(replacesBody,qS,-Vector3.Dot(weatherLoad,v.normalized),aircraft);
        rb.AddForce(f * thrust + Vector3.Cross(v, r).normalized * lift
            - qS * (v.normalized * drag + r * (.34f * beta)));
        var w = rb.angularVelocity;
        float rate = 10 / Mathf.Max(30, speed);
        float differential=starboard-port;
        if(aircraft==Airliner.A318)
            differential=JetModel.A318Differential(spoiler,surfaceRoll,steep.Extension,differential);
        float effectiveRoll=.8f*surfaceRoll+.2f*differential/.49f;
        float rollMoment=IsJumbo?JumboModel.RollMoment(effectiveRoll,Vector3.Dot(w,f),rate):JetModel.RollMoment(effectiveRoll,Vector3.Dot(w,f),rate);
        rollMoment+=.054f*(ImpactDamage.Remaining(starboardDamage)-ImpactDamage.Remaining(portDamage));
        wings.Step(lift+Vector3.Dot(weatherLoad,u),axialLoad*rollMoment,dt,aircraft);
        rb.AddTorque(axialLoad * (f * rollMoment
            + r * (IsJumbo?JumboModel.PitchMoment(surfacePitch,alpha,Vector3.Dot(w,r),rate):JetModel.PitchMoment(surfacePitch, alpha, Vector3.Dot(w, r), rate))
            + u * (IsJumbo?JumboModel.YawMoment(surfaceYaw,beta,Vector3.Dot(w,u),rate):JetModel.YawMoment(surfaceYaw, beta, Vector3.Dot(w, u), rate))));
        alert=JetModel.Annunciation(alpha>(Is388?Airbus380.Stall(flap):IsConcorde?ConcordeSystems.Stall:IsJumbo?JumboModel.StallAngle(flap):Is333?Airbus333.Stall(flap):Is787?Boeing789.Stall(flap):Is777?Boeing777.Stall(flap):Is767?Boeing767.Stall(flap):IsTwinBoeing?Boeing757.Stall(flap):JetModel.StallAngle(highLift))&&forward>25,
            !contact&&vessel.radarAltitude<150&&vessel.verticalSpeed< -2&&gear<.99f,
            erSkidAlert>0||Is757Long&&skidAlert753>0,door>0,engine);
        if(IsMax&&engine&&maxCutoff!=0&&alert=="RUN")alert="ENG SHUTDOWN";
        if(IsConcorde&&alert!="STALL"&&alert!="GEAR"){
            string limit=noseDriveC.Warning(quadCas,quadMach);
            if(limit==null&&(quadMach>ConcordeSystems.Mmo||quadCas>ConcordeSystems.Vmo((float)vessel.altitude)))limit="OVERSPEED";
            if(limit!=null)alert=limit;
            else if(concordeServices.CabinFeet>11100&&!grounded)alert="CABIN ALT";
            else if(concordeServices.Controls<.45f&&!grounded)alert="HYD PRESS";
            else if(!concordeServices.MainAc&&engine&&!grounded)alert="ELEC";
            else if(engine&&quadCutoff!=0)alert="ENG SHUTDOWN";
            else if(engine&&concordeServices.AirGroups==0&&!grounded)alert="AIR";
            else if(hullDamage+portDamage+starboardDamage>.48f)alert="STRUCTURAL";
        }
        if(Is388&&rig!=null&&alert!="STALL"&&alert!="GEAR"){
            string limit=Airbus380.SpeedAlert(quadCas,quadMach,gear,flap);
            if(limit!=null)alert=limit;
            else if(engine&&(quadCutoff|rig.systems388.Inhibited)!=0)alert="ENG SHUTDOWN";
            else if(!rig.systems388.Ac&&!grounded)alert="ELEC";
            else if(!grounded&&!rig.systems388.FlightReady)alert="HYD PRESS";
            else if(rig.systems388.CabinAltitude>3048)alert="CABIN ALT";
        }
        if(IsJumbo&&alert!="STALL"&&alert!="GEAR"){
            string limit=JumboModel.SpeedAlert(quadCas,quadMach,gear,retract,flap,loadedMains,runwaySpeed*1.94384449f,IsIntercontinental);
            if(limit!=null)alert=limit;
            else if(engine&&quadCutoff!=0)alert="ENG SHUTDOWN";
        }
        if(UsesTwinJet&&alert!="STALL"&&alert!="GEAR"){
            string limit=Is333?Airbus333.Limit(cas757,mach757,gear,flap):Is787?Boeing789.Limit(cas757,mach757,gear,flap):Is777?Boeing777.Limit(cas757,mach757,gear,flap):Is767?Boeing767.Limit(cas757,mach757,gear,flap):Boeing757.Limit(cas757,mach757,gear,flap);
            if(limit!=null)alert=limit;
            else if(engine&&EffectiveCutoff757!=0)alert="ENG SHUTDOWN";
        }
        if(xlrFuel!=null&&alert!="STALL"&&alert!="GEAR"){
            var overspeed=JetModel.XlrSpeedAlert(xlrCalibrated,xlrMach,
                gear,retract,flap,cleanOne,xlrTakeoffMix,loadedMains,runwaySpeed*1.94384449f);
            if(overspeed!=null)alert=overspeed;
        }
    }

    // Follow the stock wheel contract without forcing the vessel situation.
    // Preserve collision-owned ground state during a belly landing.
    void ReportGroundContact()
    {
        if (vessel.GroundContacts == null) return;
        if (grounded && (!wheelContactReported || !part.GroundContact || !vessel.GroundContacts.Contains(part)))
        {
            wheelContactReported = true;
            part.GroundContact = true;
            if (!vessel.GroundContacts.Contains(part)) vessel.GroundContacts.Add(part);
            vessel.checkLanded();
        }
        else if (!grounded && wheelContactReported)
        {
            wheelContactReported = false;
            if (part.PermanentGroundContact || (part.currentCollisions != null && part.currentCollisions.Count > 0)) return;
            part.GroundContact = false;
            vessel.GroundContacts.Remove(part);
            vessel.checkLanded();
        }
    }

    bool IsWheelSurface(Collider surface, Rigidbody body)
    {
        if (!surface || surface.transform.IsChildOf(part.transform)) return false;
        var candidate = body ? body.GetComponentInParent<Part>() : null;
        if (candidate && candidate.vessel == vessel) return false;
        // ReCivil runways and building contacts share terrain layer 15.
        // Inspect the collider's optional marker without a DLL dependency.
        surface.GetComponents(markers);
        for (int i = 0; i < markers.Count; i++)
            if (markers[i] && markers[i].GetType().FullName == "ReCivil.BuildingSurface") return false;
        int layer = surface.gameObject.layer;
        return layer == 15 || !Physics.GetIgnoreLayerCollision(part.gameObject.layer, layer);
    }

    // A skid strike creates a restoring moment but is not weight on wheels.
    // It must never authorize boarding, inhibit a gear command or claim landing.
    void TailSkid(Rigidbody rb,Vector3 velocity,Vector3 up,float dt)
    {
        bool four=aircraft==Airliner.B734;
        float y=four?FourStrike.Y:JetModel.ErSkidY(erSkidExtension);
        float z=four?FourStrike.Z:JetModel.ErSkidZ(erSkidExtension);
        const float reach=.78f;
        float scale=Mathf.Max(.0001f,Mathf.Abs(model.lossyScale.y));
        var origin=model.TransformPoint(0,y+reach,z);
        float d=reach*scale;
        int count=Physics.RaycastNonAlloc(origin,-up,hits,d,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
        int nearest=-1;
        for(int i=0;i<count;i++){
            if(hits[i].rigidbody==rb||hits[i].distance>=d||Vector3.Dot(up,hits[i].normal)<.45f||
               !IsWheelSurface(hits[i].collider,hits[i].rigidbody))continue;
            nearest=i;d=hits[i].distance;
        }
        float depth=nearest<0?0:Mathf.Max(0,reach-d/scale);
        // Measure from the original shoe and subtract only the irreversible
        // stroke before contact. A spent cartridge does not spring back.
        bool touch=depth>(four?FourStrike.Offset(fourCrush):0);
        if(touch){
            var hit=hits[nearest];
            var support=hit.rigidbody;
            var relative=support?rb.GetPointVelocity(hit.point)-support.GetPointVelocity(hit.point):
                velocity+Vector3.Cross(rb.angularVelocity,hit.point-rb.worldCenterOfMass);
            float outward=Vector3.Dot(relative,hit.normal);
            float normal=four?FourStrike.Force(depth,outward,ref fourCrush,out fourCompression):
                JetModel.ErSkidForce(depth,outward);
            var slip=Vector3.ProjectOnPlane(relative,hit.normal);
            var force=normal*(hit.normal-Vector3.ClampMagnitude(slip,.18f));
            rb.AddForceAtPosition(force,hit.point);
            if(support&&!support.isKinematic)support.AddForceAtPosition(-force,hit.point);
        }
        if(four){
            if(!touch)FourStrike.Force(0,0,ref fourCrush,out fourCompression);
            fourLoaded=touch;
            fourInspection=JetModel.FourInspection(fourInspection,fourCrush,touch);
            erSkidAlert=JetModel.ErSkidAlert(erSkidAlert,touch,dt);
            skidStatus=touch?"CONTACT":fourInspection?"CHECK SKID":"FIXED";
            return;
        }
        erSkidCompression=Mathf.Clamp01(depth/JetModel.ErSkidTravel);
        erSkidExtension=JetModel.ErSkidStep(erSkidExtension,gear,flap,touch,dt);
        erSkidAlert=JetModel.ErSkidAlert(erSkidAlert,touch,dt);
        skidStatus=touch?"CONTACT":erSkidAlert>0?"CHECK SKID":erSkidExtension>=1?"EXTENDED":
            erSkidExtension<=0?"RETRACTED":"MOVING";
    }

    void Wheel(Rigidbody rb, Vector3 velocity, Vector3 f, Vector3 u,
        float x, float y, float share, float steering,int group=-1,int axle77w=-1,float height=0)
    {
        float baseline=Is388?Airbus380.Ground+2.65f:group>=0?-3.98f:IsConcorde?(axle77w==2?Jet.TailBottomC+.523f:ConcordeSystems.Ground+2.40f):Is333?Airbus333.Ground+2.213f:Is787?(Is788?Boeing788.Ground:Boeing789.Ground)+2.11f:
            Is777?Boeing777.Ground+2.33f:Is767?Boeing767.Ground+1.94f:IsTwinBoeing?Boeing757.Ground+1.78f:airbus?-2.30f:-1.7f;
        Vector3 origin = model.TransformPoint(x,baseline+height,y);
        float scale = Mathf.Abs(model.lossyScale.y);
        float rayLength = Is388?2.78f:IsConcorde?(axle77w==2?.523f:2.64f):Is333?2.337f:Is787?2.222f:Is777?2.465f:Is767?2.06f:IsTwinBoeing?1.89f:1.7f;
        float d = rayLength * scale;
        int n = Physics.RaycastNonAlloc(origin, -u, hits, d, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        int nearest = -1;
        for (int i = 0; i < n; i++)
        {
            if (hits[i].rigidbody == rb || hits[i].distance >= d || Vector3.Dot(hits[i].normal, u) < .45f) continue;
            if (!IsWheelSurface(hits[i].collider, hits[i].rigidbody)) continue;
            nearest = i;
            d = hits[i].distance;
        }
        if (nearest < 0) return;
        var hit = hits[nearest];
        var support = hit.rigidbody;
        // Both dynamic bodies are in the same floating frame. For static
        // surfaces use planet-relative motion to avoid frame velocity offsets.
        Vector3 local = support
            ? rb.GetPointVelocity(hit.point) - support.GetPointVelocity(hit.point)
            : velocity + Vector3.Cross(rb.angularVelocity, hit.point - rb.worldCenterOfMass);
        // At design mass, 0.20 m of compression puts the axle at the authored pose.
        float normal = JetModel.NormalForce(share, rayLength - d / scale, Vector3.Dot(local, hit.normal),aircraft);
        if (normal <= 0) return;
        if(Vector3.Dot(local,hit.normal)<-3.65f)QueueContact(hit.point,hit.normal,local,0,true);
        normal*=ImpactDamage.Remaining(undercarriageDamage);
        if(!IsConcorde||axle77w!=2)contact=true;
        var deck = support ? support.GetComponentInParent<Part>() : null;
        if(!IsConcorde||axle77w!=2)grounded |= !support || (deck && deck.vessel && deck.vessel.LandedOrSplashed);
        float angle = Is388?Airbus380.Steer(group,axle77w,steering,local.magnitude):group>=0?JumboModel.Steer(group,steering,local.magnitude):axle77w>=0?steering:JetModel.Steering(steering, local.magnitude);
        Vector3 ahead = Vector3.ProjectOnPlane(Quaternion.AngleAxis(angle, hit.normal) * f, hit.normal).normalized;
        if((group>0||IsConcorde||UsesTwinJet||Has737||aircraft==Airliner.A318||aircraft==Airliner.A321Xlr)&&x!=0){
            loadedMains|=x<0?1:2;
            float rolling=Vector3.Dot(local,ahead);
            runwaySpeed=Mathf.Max(runwaySpeed,Mathf.Abs(rolling));
            reverseWheelSpeed=JetModel.SlowestMain(reverseWheelSpeed,rolling);
        }
        if(Airframe.Find(model,out var rig)){
            float speed=Vector3.Dot(local,ahead)/scale;
            if(Is388)rig.SetAxle388(group,axle77w,2.65f-d/scale,angle,speed);
            else if(group>=0)rig.JumboContact(group,1.5f-d/scale,angle,speed);
            else if(IsConcorde)rig.ContactC(x,axle77w,(axle77w==2?.523f:2.40f)-d/scale,angle,speed);
            else if(Is333)rig.Contact333(x<0?-1:x>0?1:0,axle77w,2.213f-d/scale,angle,speed);
            else if(Is787)rig.Contact789(x==0?1:x<0?0:2,axle77w,2.11f-d/scale,angle,speed);
            else if(axle77w>=0)rig.Contact77w(x==0?1:x<0?0:2,axle77w,2.33f-d/scale,angle,speed);
            else if(IsTwinBoeing)rig.Wheel757(x==0?1:x<0?0:2,(Is767?1.94f:1.78f)-d/scale,angle,speed);
            else rig.Contact(x==0?1:x<0?0:2,1.5f-d/scale,angle,speed);
        }
        Vector3 side = Vector3.Cross(ahead, hit.normal);
        bool brake = x != 0 && vessel.ActionGroups[KSPActionGroup.Brakes] &&
            (!IsConcorde||concordeServices.Brakes);
        Vector3 friction = -side * Vector3.Dot(local, side) * .68f
            - ahead * Mathf.Clamp(Vector3.Dot(local, ahead), -1, 1) * (brake ? .65f : .012f);
        var force = normal * (hit.normal + Vector3.ClampMagnitude(friction, .78f));
        rb.AddForceAtPosition(force, hit.point);
        if (support && !support.isKinematic) support.AddForceAtPosition(-force, hit.point);
    }
}
