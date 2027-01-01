using UnityEngine;

public sealed partial class RVJet
{
    [KSPField(isPersistant=true)] public double a333OuterKg=-1,a333TrimKg=-1;
    [KSPField(guiName="Trim tank",guiUnits=" kg",guiFormat="F0")] public float a333TrimDisplay;
    Airbus333Fuel a333Fuel;
    [KSPField(isPersistant=true)] public int selections333=-1;
    [KSPField(isPersistant=true)] public float apu333;
    readonly Airbus333Services aux333=new Airbus333Services();

    void Advance333(float dt)
    {
        int spinning=(spool757L>=.17f?1:0)|(spool757R>=.17f?2:0);
        aux333.Step(dt,engine?spinning&~cutoff757:0,grounded&&contact,
            a333Fuel!=null&&a333Fuel.Inner>0,(float)vessel.altitude*3.28084f);
        selections333=aux333.Saved;
        apu333=aux333.Apu;
    }

    double FuelMass333()=>5*(part.Resources["LiquidFuel"]?.amount??0d);
    void StartFuel333()
    {
        if(!Is333)return;
        aux333.Restore(selections333,apu333);
        a333Fuel=new Airbus333Fuel();
        a333Fuel.Restore(FuelMass333(),a333OuterKg,a333TrimKg);
        Fields[nameof(a333TrimDisplay)].guiActive=true;
        Balance333();
    }
    double Supply333(double demand,float dt)
    {
        a333Fuel.Sync(FuelMass333());
        a333Fuel.Step(dt,(float)vessel.altitude,(float)vessel.verticalSpeed,engine,grounded&&contact);
        // Approximate 100 kg/h at full APU load. Do not add the auxiliary
        // draw to indicated engine flow or to the thrust multiplier.
        double auxiliary=aux333.On(Airbus333Services.Start)?dt*.028*aux333.Apu/5:0;
        double request=a333Fuel.Feed(demand+auxiliary);
        double drawn=request>0?part.RequestResource("LiquidFuel",request):0;
        a333Fuel.Burn(drawn);
        Balance333();
        return demand>0?drawn*demand/(demand+auxiliary):0;
    }
    void Balance333()
    {
        a333OuterKg=a333Fuel.Outer;
        a333TrimKg=a333Fuel.Trim;
        a333TrimDisplay=(float)a333TrimKg;
        float dry=part.mass;
        if(HighLogic.LoadedSceneIsFlight&&part.Rigidbody)
            dry=Mathf.Max(dry,part.Rigidbody.mass-(float)(a333Fuel.Total*.001));
        var offset=part.CoMOffset;
        offset.y=a333Fuel.Offset(dry);
        part.CoMOffset=offset;
    }

    bool thrust333=true;
    void Tick333(Jet jet,float dt)
    {
        var s=jet.avionics333;
        if(s==null)return;
        s.Lighting[0]=strobes;s.Lighting[1]=redBeacon;s.Lighting[2]=inspection;
        s.Lighting[3]=positionLight;s.Lighting[4]=landingLight;s.Lighting[5]=taxiLight;
        s.Lighting[6]=cabinLight;s.Lighting[7]=engine;
        var speed=Vector3.ProjectOnPlane((Vector3)vessel.srf_velocity,vessel.upAxis);
        s.ValidTrack=speed.sqrMagnitude>.25f&&vessel.north.sqrMagnitude>1e-7;
        if(s.ValidTrack)s.Course=Mathf.Repeat(Vector3.SignedAngle(vessel.north,speed,vessel.upAxis),360);
        float roll=JetModel.BankDegrees(Vector3.Dot(model.right,vessel.upAxis),Vector3.Dot(model.up,vessel.upAxis));
        s.Bank=director.BankCue-roll;
        s.Path=director.PathCue-Mathf.Atan2((float)vessel.verticalSpeed,Mathf.Max(.5f,speed.magnitude))*Mathf.Rad2Deg;
        s.Rate=director.RateLimit388;
        foreach(var station in s.Pilot)
            if(station.Clock==1)station.Time+=dt;
    }

    bool Act333(Jet jet,Jet.Command action,int sign,int channel)
    {
        var s=jet.avionics333;
        if(s==null)return false;
        switch(action){
            case Jet.Command.Service333:
                aux333.Press(channel);
                if((aux333.Armed&(1<<channel))!=0)
                    ScreenMessages.PostScreenMessage("ENG "+(channel-19)+" FIRE guard open. Press again within 5 s to isolate.",3);
                if(aux333.Inhibited!=0)DisengagePanel("Fuel interlock");
                break;
            case Jet.Command.Line333:
            case Jet.Command.Key333:
                if(action==Jet.Command.Line333){
                    channel=s.Line(channel);
                    if(channel<0)break;
                }
                int result=s.Key(channel,AutopilotOn,out int value);
                if(result==1)frequency=value;
                else if(result==2)AdjustSpeed(value/1.943844f-SelectedSpeed);
                else if(result==3)AdjustHeading(value-SelectedHeading);
                else if(result==4)AdjustAltitude(value/3.28084f-SelectedAltitude);
                break;
            case Jet.Command.Dial333:
                if(channel==7){
                    director.LimitClimb388(director.RateLimit388+sign*100);
                    s.Rate=director.RateLimit388;
                }else if(channel==20||channel==21){
                    int i=channel-18;
                    s.Brightness[i]=Mathf.Clamp(s.Brightness[i]+sign,1,10);
                }else s.Pilot[channel%2].Rotate(channel,sign);
                break;
            case Jet.Command.Mode333:
                if(channel<64)s.Mode(channel);
                else if(channel==64||channel==65){
                    int lane=channel-63;
                    if(!AutopilotOn||s.Ap==lane)ToggleAutopilot();
                    s.Ap=lane;
                }else if(channel==66||channel==75){
                    thrust333=s.Thrust=SelectAutoThrust(s.Thrust,channel==75);
                }else if(channel==68&&AutopilotOn&&GuidanceAvailable()){
                    director.LimitClimb388(0);
                    director.Track((float)vessel.altitude,SelectedHeading);
                }else if(channel>=69&&channel<=72){
                    s.Fuel=channel==69;
                    s.Extra=channel-69;
                }else if(channel==73||channel==74)s.Accept(channel==73);
                break;
            case Jet.Command.Speed:AdjustSpeed(sign/1.943844f);break;
            case Jet.Command.Heading:AdjustHeading(sign);break;
            case Jet.Command.Altitude:AdjustAltitude(sign*30.48f);break;
            default:return false;
        }
        jet.Redraw333();
        return true;
    }
}
