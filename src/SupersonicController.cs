using UnityEngine;

public sealed partial class RVJet
{
    bool IsConcorde=>aircraft==Airliner.Concorde;
    [KSPField(isPersistant=true)] public int noseSelectorC,reheatArmedC,transferC;
    [KSPField(isPersistant=true)] public float noseDegreesC,visorTravelC,trimFuelC;
    [KSPField(isPersistant=true)] public float concordeInstrumentLight=.67f;
    [KSPField(isPersistant=true)] public bool concordeFlood,concordeRat;
    [KSPField(isPersistant=true)] public int concordeServiceConfig=ConcordeServices.Defaults,concordeCabinTarget=6500;
    [KSPField(isPersistant=true)] public float concordeCabinPressure=101.325f,concordeBattery=1;
    readonly ConcordeServices concordeServices=new ConcordeServices();
    readonly ConcordeAfcs concordeAfcs=new ConcordeAfcs();
    [KSPField(guiName="Nose / visor",guiActive=false)] public string noseStatusC;
    [KSPField(isPersistant=true)] public bool gearNeutralC;
    [KSPField(isPersistant=true)] public int landingExtendC=-1,landingCircuitC=-1;
    void SelectConcordeLamp(int channel)
    {
        if(channel==7){tailLogo=!tailLogo;return;}
        if(channel==12){turnoffs=!turnoffs;return;}
        if(channel<0||channel>3)return;
        if(landingExtendC<0)landingExtendC=landingLight?3:0;
        if(landingCircuitC<0)landingCircuitC=landingLight?3:0;
        if(channel<2)landingExtendC^=1<<channel;
        else landingCircuitC^=1<<(channel-2);
        landingLight=(landingCircuitC&3)!=0;
    }
    int reheatActiveC;
    ConcordeSystems.NoseDrive noseDriveC;
    ConcordeSystems.GroundSteering steeringC;
    void AdvanceSteeringC(float yaw,float speed,float power,float dt)
    {
        bool active=contact&&grounded&&gear>.99f&&!retract&&concordeServices.Steer;
        bool manual=active&&speed<8&&power<.25f&&Mathf.Abs(yaw)>.5f&&
            Application.isFocused&&OwnsActiveCommand()&&vessel.IsControllable&&FlightInputHandler.state!=null&&
            !ReVehiclesBridge.OtherUIBusy&&!walk.HoldsMovement&&!AutopilotOn&&!vessel.ActionGroups[KSPActionGroup.SAS]&&
            !InputLockManager.IsLocked(ControlTypes.YAW);
        steeringC.Advance(yaw,manual?FlightInputHandler.state.yaw:0,speed,power,active,dt);
    }
    void LoadConcorde()
    {
        if(!IsConcorde)return;
        noseSelectorC=Mathf.Clamp(noseSelectorC,0,3);
        float safe(float amount,float max)=>float.IsNaN(amount)?0:Mathf.Clamp(amount,0,max);
        noseDriveC.Visor=safe(visorTravelC,1);
        noseDriveC.Degrees=noseDriveC.Visor<.999f?0:safe(noseDegreesC,12.5f);
        trimFuelC=safe(trimFuelC,19800);
        if(HighLogic.LoadedSceneIsFlight&&vessel&&part&&
            (vessel.situation==Vessel.Situations.PRELAUNCH||vessel.Landed||part.GroundContact)){
            float fuelKg=(float)(5*(part.Resources["LiquidFuel"]?.amount??0d));
            float restored=ConcordeSystems.RestoreTrim(trimFuelC,fuelKg,true);
            if(restored<trimFuelC){
                trimFuelC=restored;
                var offset=part.CoMOffset;
                offset.y=ConcordeSystems.TrimOffset(restored,ConcordeSystems.Dry+.001f*fuelKg);
                part.CoMOffset=offset;
                if(vessel==FlightGlobals.ActiveVessel)
                    ScreenMessages.PostScreenMessage(RVText.T("Parked trim load corrected. Total fuel unchanged."),6);
            }
        }
        concordeInstrumentLight=float.IsNaN(concordeInstrumentLight)?.67f:Mathf.Clamp01(concordeInstrumentLight);
        concordeServices.Load(concordeServiceConfig,concordeBattery,concordeCabinPressure,concordeCabinTarget,concordeRat);
        reheatArmedC&=15;
        transferC=Mathf.Clamp(transferC,0,2);
        Fields[nameof(noseStatusC)].guiActive=true;
        Fields[nameof(concordeSound)].guiActive=true;
        Events[nameof(CycleConcordeNose)].guiActive=true;
        Events[nameof(TaxiConcorde)].guiActive=true;
        Events[nameof(PrepareConcorde)].guiActive=true;
        UpdateNoseStatusC();
    }
    void UpdateNoseStatusC()=>
        noseStatusC=noseDriveC.Degrees.ToString("F1")+"°  /  "+(noseDriveC.Visor<.001f?"UP":noseDriveC.Visor>.999f?"DOWN":"TRANSIT");

    [KSPEvent(guiActive=false,guiName="Concorde nose / visor")]
    public void CycleConcordeNose()=>SelectNoseC((noseSelectorC+1)%4);

    void SelectNoseC(int next)
    {
        if(!IsConcorde)return;
        next=Mathf.Clamp(next,0,3);
        if(next>noseSelectorC&&(quadMach>=.95f||next==3&&quadCas>270)){
            ScreenMessages.PostScreenMessage(RVText.T("Reduce speed before lowering the nose or visor."),3);
            return;
        }
        noseSelectorC=next;
    }
    void ConcordePanel()
    {
        GUILayout.BeginHorizontal();
        for(int i=0;i<4;i++)
            if(GUILayout.Button(RVText.T(ConcordeSystems.NoseModes[i])))SelectNoseC(i);
        GUILayout.EndHorizontal();
        GUILayout.Label(noseStatusC+"  M "+quadMach.ToString("F2"));
        GUILayout.BeginHorizontal();
        for(int i=0;i<4;i++)
            if(GUILayout.Button((i+1)+RVText.T(!engine||(quadCutoff&(1<<i))!=0?" CUT":" RUN")))QuadFuelSwitch(i);
        GUILayout.EndHorizontal();
        GUILayout.BeginHorizontal();
        for(int i=0;i<4;i++){
            int mask=1<<i;
            string state=(reheatActiveC&mask)!=0?" ON":(reheatArmedC&mask)!=0?" ARM":" OFF";
            if(GUILayout.Button(RVText.T("RH ")+(i+1)+RVText.T(state)))reheatArmedC^=mask;
        }
        GUILayout.EndHorizontal();
        GUILayout.BeginHorizontal();
        for(int i=4;i<6;i++)
            if(GUILayout.Button(entryNames[i]+(Requested(i)?" -":" +")))ToggleEntry(i);
        GUILayout.EndHorizontal();
        GUILayout.BeginHorizontal();
        GUILayout.Label(RVText.T("Trim ")+Mathf.RoundToInt(trimFuelC)+" kg");
        if(GUILayout.Button(RVText.T("FWD")))transferC=1;
        if(GUILayout.Button(RVText.T("AUTO")))transferC=0;
        if(GUILayout.Button(RVText.T("AFT")))transferC=2;
        GUILayout.EndHorizontal();
        GUILayout.BeginHorizontal();
        GUILayout.Label(RVText.T("Panel dimmer"));
        concordeInstrumentLight=GUILayout.HorizontalSlider(concordeInstrumentLight,0,1,GUILayout.MinWidth(100));
        if(GUILayout.Button(concordeFlood?RVText.T("Flood on"):RVText.T("Flood off")))concordeFlood=!concordeFlood;
        GUILayout.EndHorizontal();
        if(GUILayout.Button(RVText.T("Flight engineer seat"))){walk.Show(model,2);panel=false;}
    }
    void SyncConcorde(Jet jet)
    {
        jet.NoseSelectC=noseSelectorC;
        jet.GearUpC=retract;
        jet.GearNeutralC=gearNeutralC;
        jet.LandingExtendC=landingExtendC;
        jet.LandingCircuitC=landingCircuitC;
        jet.TurnSelectedC=turnoffs;
        jet.CabinSelectedC=cabinLight;
        jet.TaxiSelectedC=taxiLight;
        jet.InspectionSelectedC=inspection;
        jet.FloodSelectedC=concordeFlood;
        jet.NoseC=noseDriveC.Degrees;
        jet.VisorC=noseDriveC.Visor;
        jet.MachC=quadMach;
        jet.TrimC=trimFuelC;
        jet.ReheatC=reheatActiveC;
        QuadSignals(jet);
        jet.SelectedReheatC=reheatArmedC;
        jet.ReversePowerC=reverse.Power;
        var axes=vessel?.ctrlState;
        if(axes!=null)jet.TrimAxesC=new Vector3(axes.pitchTrim,axes.rollTrim,axes.yawTrim);
        jet.ServicesC=concordeServices;
        jet.AfcsC=concordeAfcs;
        jet.ConcordeCaution(ConcordeAlertIndex(alert),acknowledgedConcordeAlert==alert);
        jet.ConcordeLighting(concordeServices.Essential?concordeInstrumentLight:0,concordeFlood&&concordeServices.Essential);
        jet.concordeDoors[0]=doorL1;jet.concordeDoors[1]=doorL2;
        jet.concordeDoors[2]=doorR1;jet.concordeDoors[3]=doorR2;
        jet.concordeDoors[4]=doorL3;jet.concordeDoors[5]=doorR3;
    }
    void ReleaseOlympusPower()
    {
        var axes=vessel?.ctrlState;
        if(concordeAfcs.Throttles==0)return;
        if(axes==null||!OwnsActiveCommand()||vessel.packed||!Application.isFocused){
            concordeAfcs.ResetThrottles();
            return;
        }
        float power=concordeAfcs.ReleaseThrottles(axes.mainThrottle);
        // Respect a simultaneous physical cutoff or another mod's lock.
        if(CanSetHandThrottle())FlightInputHandler.state.mainThrottle=axes.mainThrottle=power;
    }
    void ChangeConcordeMode(ConcordeMode mode,int sign)
    {
        if(mode==ConcordeMode.Disconnect){
            concordeAfcs.ResetAutopilot();
            ReleaseOlympusPower();
            director.Disconnect("Manual");
            return;
        }
        if(!GuidanceAvailable())return;
        var raw=vessel.ctrlState;
        var sample=ReadGuidance(raw);
        bool apMode=mode==ConcordeMode.Autopilot1||mode==ConcordeMode.Autopilot2;
        if(apMode&&!director.Active){
            director.Engage(sample,new RVGuidance.Command{Pitch=raw.pitch,Roll=raw.roll,Yaw=raw.yaw,Throttle=raw.mainThrottle});
            if(!director.Active)return;
        }
        bool thrustMode=mode==ConcordeMode.Autothrottle1||mode==ConcordeMode.Autothrottle2;
        int channel=mode==ConcordeMode.Autothrottle1?1:2;
        if(thrustMode&&(concordeAfcs.Throttles&channel)==0&&
            !ConcordeAfcs.CanManage(ConcordeInput(sample),quadCas,raw.mainThrottle,TimeWarp.fixedDeltaTime)){
            ScreenMessages.PostScreenMessage(RVText.T("Autothrottle is outside its operating envelope."),2);
            return;
        }
        if(thrustMode&&concordeAfcs.Throttles==channel)ReleaseOlympusPower();
        else concordeAfcs.Configure(mode,ConcordeInput(sample),quadCas,raw.mainThrottle,sign);
        if(apMode&&concordeAfcs.Autopilot==0)director.Disconnect("Manual");
    }

    static ConcordeAfcs.Input ConcordeInput(RVGuidance.Sample source)=>new ConcordeAfcs.Input{
        Pitch=source.Pitch,Bank=source.Bank,Heading=source.Heading,Height=source.Height,Vertical=source.Vertical,
        Clearance=source.Clearance,Mach=source.Mach,Alpha=source.Alpha,PitchRate=source.PitchRate,
        RollRate=source.RollRate,Gear=source.Gear,Powered=source.Powered,Ground=source.Ground
    };

    FlightCtrlState GuideConcorde(FlightCtrlState raw)
    {
        if(!director.Active&&concordeAfcs.Throttles==0)return raw;
        if(!GuidanceAvailable()){
            concordeAfcs.ResetAutopilot();
            concordeAfcs.ResetThrottles();
            director.Disconnect("Unavailable");
            return raw;
        }
        var sample=ReadGuidance(raw);
        var input=ConcordeInput(sample);
        float dt=TimeWarp.fixedDeltaTime;
        guided.CopyFrom(raw);
        if(director.Active){
            director.Track(concordeAfcs.Altitude,concordeAfcs.Heading);
            director.Step(sample,dt);
            if(director.Active){
                var command=director.Output;
                guided.pitch=concordeAfcs.PitchDemand(input,command.Pitch);
                guided.roll=concordeAfcs.RollDemand(input,command.Roll);
                guided.yaw=command.Yaw;
            }else concordeAfcs.ResetAutopilot();
        }
        if(concordeAfcs.Throttles!=0){
            float demand=concordeAfcs.Throttle(input,quadCas,raw.mainThrottle,dt);
            if(concordeAfcs.Throttles!=0)guided.mainThrottle=demand;
            else if(CanSetHandThrottle()){
                // Keep the last commanded thrust on an automatic dropout.
                // Otherwise a stale pre-engagement lever can command reheat.
                FlightInputHandler.state.mainThrottle=vessel.ctrlState.mainThrottle=demand;
                guided.mainThrottle=demand;
            }
        }
        return guided;
    }

    bool ConcordeParked=>(grounded||vessel.Landed)&&vessel.horizontalSrfSpeed<.7&&vessel.ActionGroups[KSPActionGroup.Brakes];

    void ChangeConcordeService(ConcordeControl control,int direction)
    {
        if(!concordeServices.Change(control,direction,ConcordeParked,quadCas)){
            ScreenMessages.PostScreenMessage(RVText.T("Control inhibited in the current configuration."),2);
            return;
        }
        concordeServiceConfig=concordeServices.Config;
        concordeCabinTarget=concordeServices.CabinTarget;
        concordeRat=concordeServices.RatOut;
    }

    void StepConcordeServices(float dt,float throttle)
    {
        concordeServices.Step(dt,ConcordeParked,door>.016f||hullDamage>.62f,quadCas,(float)vessel.staticPressurekPa,throttle,
            engine?quadCutoff:15,quadN1A,quadN1B,quadN1C,quadN1D);
        concordeBattery=concordeServices.Battery;
        concordeCabinPressure=concordeServices.Pressure;
    }

    float PowerConcorde(Jet jet,Rigidbody body,float throttle,float density,float dt)
    {
        float noseTarget=noseSelectorC==3?12.5f:noseSelectorC==2?5:0;
        bool lowering=noseSelectorC>0&&noseTarget>=noseDriveC.Degrees;
        if(concordeServices.Essential&&concordeServices.Nose(lowering))noseDriveC.Advance(noseSelectorC,dt);
        noseDegreesC=noseDriveC.Degrees;
        visorTravelC=noseDriveC.Visor;
        UpdateNoseStatusC();
        if(jet==null){engine=false;return 0;}
        spool=0;
        double demand=0;
        reheatActiveC=0;
        for(int i=0;i<4;i++){
            bool running=engine&&(quadCutoff&(1<<i))==0;
            float rpm=ConcordeSystems.Rotor(i,jet.jumboN1[i],running,throttle,dt);
            jet.jumboN1[i]=rpm;
            bool reheat=running&&!reverse.Active&&ConcordeSystems.Reheat((reheatArmedC&(1<<i))!=0,throttle,rpm,quadMach);
            if(reheat)reheatActiveC|=1<<i;
            quadForce[i]=running?ConcordeSystems.Thrust(rpm,density,quadMach,reheat):0;
            quadDemand[i]=ConcordeSystems.Fuel(quadForce[i],reheat,quadMach,dt);
            demand+=quadDemand[i];
            spool+=rpm*.25f;
        }
        quadN1A=jet.jumboN1[0];quadN1B=jet.jumboN1[1];quadN1C=jet.jumboN1[2];quadN1D=jet.jumboN1[3];
        double supplied=demand>0?part.RequestResource("LiquidFuel",demand):0;
        float fraction=demand>0?Mathf.Clamp01((float)(supplied/demand)):0;
        if(demand>0&&fraction<.999f){engine=false;reheatActiveC=0;}
        if(supplied>0)part.AddThermalFlux(JetModel.HeatKw(supplied,dt));
        for(int i=0;i<4;i++)jet.jumboFlow[i]=JumboModel.FuelFlow(quadDemand[i]*fraction,dt);
        if(!engine)reverse.Cancel();
        body.AddTorque(model.up*(fraction*ConcordeSystems.YawMoment(quadForce,reverse)));
        float fuel=(float)(5*(part.Resources["LiquidFuel"]?.amount??0d));
        // Ground support cannot safely carry an arbitrary aft trim
        // selection from an old save. Resume automatic management and
        // preserve the actual fuel mass and transfer speed.
        int mode=ConcordeSystems.TrimMode(transferC,grounded||vessel.Landed||part.GroundContact||
            vessel.situation==Vessel.Situations.PRELAUNCH);
        if(mode!=transferC){
            transferC=mode;
            if(vessel==FlightGlobals.ActiveVessel)
                ScreenMessages.PostScreenMessage(RVText.T("Ground trim protection. Returning fuel forward in AUTO."),5);
        }
        trimFuelC=ConcordeSystems.TrimFuel(trimFuelC,fuel,quadMach,transferC,dt);
        var offset=part.CoMOffset;
        offset.y=ConcordeSystems.TrimOffset(trimFuelC,body.mass);
        part.CoMOffset=offset;
        return (quadForce[0]+quadForce[3]+quadForce[1]+quadForce[2])*fraction;
    }
}
