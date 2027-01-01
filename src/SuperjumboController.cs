using System;
using System.Globalization;
using UnityEngine;

public sealed partial class RVJet
{
    [KSPField(isPersistant=true)] public string serviceSelection388="";
    [KSPField(isPersistant=true)] public float apu388,pressureHeight388;
    bool canGuide388,thrust388=true;
    void RestoreServices388(Jet jet)
    {
        var s=jet.systems388;
        if(ulong.TryParse(serviceSelection388,NumberStyles.HexNumber,CultureInfo.InvariantCulture,out var mask)){
            for(int j=0;j<44;j++)s.On[j]=(mask&(1UL<<j))!=0;
            s.FireMask=(int)(mask>>44)&15;
        }
        s.AuxSpeed=float.IsNaN(apu388)?0:Mathf.Clamp01(apu388);
        s.CabinAltitude=float.IsNaN(pressureHeight388)?0:Mathf.Clamp(pressureHeight388,0,30000);
        if(engine){
            if(quadN1A>.17f||quadN1B>.17f)s.Green=1;
            if(quadN1C>.17f||quadN1D>.17f)s.Yellow=1;
        }
    }

    void Advance388(Jet jet,float dt)
    {
        if(!(dt>0)||!vessel)return;
        var s=jet.systems388;
        int running=0;
        for(int j=0;j<4;j++)if(engine&&jet.jumboN1[j]>.175f&&(quadCutoff&(1<<j))==0)running|=1<<j;
        var tank=part.Resources["LiquidFuel"];
        bool fuel=tank!=null&&tank.amount>0;
        if(fuel&&s.On[12]&&s.On[13]){
            double need=.017*dt;
            fuel=part.RequestResource("LiquidFuel",need)>=need*.999;
        }
        bool requested=s.On[13];
        s.Step(dt,running,contact||vessel.LandedOrSplashed||part.GroundContact,(float)vessel.altitude,fuel);
        if(requested!=s.On[13])SaveSelection388(s);
        if(jet.EntryOpen388)s.CabinAltitude=Mathf.Max(0,(float)vessel.altitude);
        apu388=s.AuxSpeed;pressureHeight388=s.CabinAltitude;
        canGuide388=s.FlightReady&&s.Inhibited==0;
        thrust388=s.AutoThrust;
    }

    void SaveSelection388(DeckSystems388 s)
    {
        ulong mask=(ulong)(s.FireMask&15)<<44;
        for(int i=0;i<44;i++)if(s.On[i])mask|=1UL<<i;
        serviceSelection388=mask.ToString("X12",CultureInfo.InvariantCulture);
    }
    bool Act388(Jet jet,Jet.Command cmd,int sign,int channel)
    {
        var s=jet.systems388;
        jet.Refresh388();
        switch(cmd){
            case Jet.Command.Key388:
                int result=s.Key(channel,AutopilotOn,out int value);
                if(result==1)frequency=value;
                else if(result==2)AdjustSpeed(value/1.943844f-SelectedSpeed);
                else if(result==3)AdjustHeading(value-SelectedHeading);
                else if(result==4)AdjustAltitude(value/3.28084f-SelectedAltitude);
                break;
            case Jet.Command.Service388:
                s.Switch(channel);SaveSelection388(s);
                if((channel>=40&&channel<=43)&&s.On[channel]&&(s.FireMask&(1<<(channel-40)))==0)
                    ScreenMessages.PostScreenMessage("ENG "+(channel-39)+" FIRE guard open. Select again to isolate.",3);
                break;
            case Jet.Command.Panel388:s.Select(channel);break;
            case Jet.Command.Rotary388:
                if(channel==7)director.LimitClimb388(director.RateLimit388+100*sign);
                else s.Rotate(channel,sign);
                break;
            case Jet.Command.Page388:s.Page=channel;break;
            case Jet.Command.Mode388:
                if(channel<2){
                    if(!AutopilotOn||s.Ap==channel+1)ToggleAutopilot();
                    s.Ap=channel+1;
                }else if(channel==2||channel==3)
                    thrust388=s.AutoThrust=SelectAutoThrust(s.AutoThrust,channel==3);
                else if(channel==4&&AutopilotOn){
                    director.LimitClimb388(0);
                    director.Track((float)vessel.altitude,SelectedHeading);
                }
                break;
            case Jet.Command.Speed:AdjustSpeed(sign/1.943844f);break;
            case Jet.Command.Heading:AdjustHeading(sign);break;
            case Jet.Command.Altitude:AdjustAltitude(sign*30.48f);break;
            case Jet.Command.JumboFuel1:case Jet.Command.JumboFuel2:
            case Jet.Command.JumboFuel3:case Jet.Command.JumboFuel4:
                int index=(int)cmd-(int)Jet.Command.JumboFuel1;
                if(!engine){
                    Engines();
                    if(engine)quadCutoff=15^(1<<index);
                }else{
                    QuadFuelSwitch(index);
                    if(quadCutoff==15){engine=false;quadCutoff=0;}
                }
                break;
            default:return false;
        }
        return true;
    }
}
