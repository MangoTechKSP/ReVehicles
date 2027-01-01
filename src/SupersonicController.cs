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
    int reheatActiveC;
    ConcordeSystems.NoseDrive noseDriveC;
    void LoadConcorde()
    {
        if(!IsConcorde)return;
        noseSelectorC=Mathf.Clamp(noseSelectorC,0,3);
        float safe(float amount,float max)=>float.IsNaN(amount)?0:Mathf.Clamp(amount,0,max);
        noseDriveC.Visor=safe(visorTravelC,1);
        noseDriveC.Degrees=noseDriveC.Visor<.999f?0:safe(noseDegreesC,12.5f);
        trimFuelC=safe(trimFuelC,19800);
        concordeInstrumentLight=float.IsNaN(concordeInstrumentLight)?.67f:Mathf.Clamp01(concordeInstrumentLight);
        concordeServices.Load(concordeServiceConfig,concordeBattery,concordeCabinPressure,concordeCabinTarget,concordeRat);
        reheatArmedC&=15;
        transferC=Mathf.Clamp(transferC,0,2);
        Fields[nameof(noseStatusC)].guiActive=true;
        Fields[nameof(concordeSound)].guiActive=true;
        Events[nameof(CycleConcordeNose)].guiActive=true;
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
            if(GUILayout.Button((i+1)+RVText.T((quadCutoff&(1<<i))!=0?" CUT":" RUN")))QuadFuelSwitch(i);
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
        jet.NoseC=noseDriveC.Degrees;
        jet.VisorC=noseDriveC.Visor;
        jet.MachC=quadMach;
        jet.TrimC=trimFuelC;
        jet.ReheatC=reheatActiveC;
        jet.ServicesC=concordeServices;
        jet.AfcsC=concordeAfcs;
        jet.ConcordeCaution(ConcordeAlertIndex(alert),acknowledgedConcordeAlert==alert);
        jet.ConcordeLighting(concordeServices.Essential?concordeInstrumentLight:0,concordeFlood&&concordeServices.Essential);
        jet.leverThrust=vessel?vessel.ctrlState.mainThrottle:0;
        jet.concordeDoors[0]=doorL1;jet.concordeDoors[1]=doorL2;
        jet.concordeDoors[2]=doorR1;jet.concordeDoors[3]=doorR2;
        jet.concordeDoors[4]=doorL3;jet.concordeDoors[5]=doorR3;
    }
    void ChangeConcordeMode(ConcordeMode mode,int sign)
    {
        if(mode==ConcordeMode.Disconnect){
            concordeAfcs.ResetAutopilot();
            concordeAfcs.ResetThrottles();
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
            (!sample.Powered||sample.Ground||sample.Clearance<45||sample.Mach<.28f)){
            ScreenMessages.PostScreenMessage(RVText.T("Autothrottle is outside its operating envelope."),2);
            return;
        }
        concordeAfcs.Configure(mode,ConcordeInput(sample),quadCas,raw.mainThrottle,sign);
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
        if(concordeAfcs.Throttles!=0)
            guided.mainThrottle=concordeAfcs.Throttle(input,quadCas,raw.mainThrottle,dt);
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

    void ConcordeWheels(Rigidbody body,Vector3 velocity,Vector3 forward,Vector3 up,float pedal)
    {
        float steer=(concordeServices.Steer?pedal:0)*(3+7/(1+.035f*velocity.sqrMagnitude));
        Wheel(body,velocity,forward,up,0,ConcordeSystems.NoseZ,ConcordeSystems.Share,steer,axle77w:0);
        for(int side=-1;side<=1;side+=2)
        for(int axle=0;axle<2;axle++)
            Wheel(body,velocity,forward,up,side*ConcordeSystems.Track*.5f,
                ConcordeSystems.MainZ+(axle==0?Jet.AxleC:-Jet.AxleC),(1-ConcordeSystems.Share)*.25f,0,axle77w:axle);
        Wheel(body,velocity,forward,up,0,ConcordeSystems.Z(Jet.TailStationC),.104f,0,axle77w:2);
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
            float rpm=JumboModel.Spool(i,jet.jumboN1[i],running,throttle,dt);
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
        body.AddTorque(model.up*(fraction*((quadForce[0]-quadForce[3])*ConcordeSystems.Arm(3)+
                                          (quadForce[1]-quadForce[2])*ConcordeSystems.Arm(2))));
        float fuel=(float)(5*(part.Resources["LiquidFuel"]?.amount??0d));
        trimFuelC=ConcordeSystems.TrimFuel(trimFuelC,fuel,quadMach,transferC,dt);
        var offset=part.CoMOffset;
        offset.y=ConcordeSystems.TrimOffset(trimFuelC,body.mass);
        part.CoMOffset=offset;
        return (quadForce[0]+quadForce[3]+quadForce[1]+quadForce[2])*fraction;
    }
}
