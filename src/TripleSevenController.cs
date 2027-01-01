using UnityEngine;

public sealed partial class RVJet
{
    readonly TwinServices777 services777=new TwinServices777();
    [KSPField(isPersistant=true)] public int switchState777=-1;
    [KSPField(isPersistant=true)] public float aux777,cabinFeet777;
    void Systems777(float dt)
    {
        int spinning=(spool757L>=.17f?1:0)|(spool757R>=.17f?2:0);
        double need=services777.On(TwinServices777.Apu)?dt*.006*services777.Aux:0;
        bool fuel=need>0?part.RequestResource("LiquidFuel",need)>=.999*need:
            (part.Resources["LiquidFuel"]?.amount??0)>0;
        services777.Step(dt,engine?spinning&~cutoff757:0,grounded&&contact,fuel,(float)vessel.altitude*3.28084f);
        var l=services777.Light;
        l[0]=landingLight;l[1]=redBeacon;l[2]=positionLight;l[3]=tailLogo;
        l[4]=inspection;l[5]=turnoffs;l[6]=taxiLight;l[7]=strobes;l[8]=cabinLight;
        switchState777=services777.Save;
        aux777=services777.Aux;cabinFeet777=services777.Cabin;
    }

    void SetService777(int channel, Jet.PilotStation777 deck)
    {
        if(channel<27){
            services777.Toggle(channel);
            if(services777.Cutoff!=0)DisengagePanel("Fuel interlock");
        }else if(channel<31){
            int page=channel-26;
            deck.SystemPage=deck.SystemPage==page?0:page;
        }else switch(channel){
            case 32:ToggleLandingLight();break;
            case 33:ToggleBeacon();break;
            case 34:ToggleNavigation();break;
            case 35:tailLogo=!tailLogo;break;
            case 36:inspection=!inspection;break;
            case 37:turnoffs=!turnoffs;break;
            case 38:ToggleTaxiLight();break;
            case 39:strobes=!strobes;break;
            case 40:Act(Jet.Command.Lights,1);break;
        }
    }
    bool thrust777=true;
    bool Act777(Jet jet,Jet.Command cmd,int sign,int channel)
    {
        var s=jet.station777;
        if(s==null)return false;
        switch(cmd){
            case Jet.Command.Service777:SetService777(channel,s);break;
            case Jet.Command.Line777:
            case Jet.Command.Key777:
                if(cmd==Jet.Command.Line777){
                    channel=s.Line(channel);
                    if(channel<0)break;
                }
                int status=s.Key(channel,AutopilotOn||ManualCue789,out int value);
                if(status==1)frequency=value;
                if(status==2)AdjustSpeed(value/1.943844f-SelectedSpeed);
                if(status==3)AdjustHeading(Mathf.DeltaAngle(SelectedHeading,value));
                if(status==4)AdjustAltitude(value/3.28084f-SelectedAltitude);
                break;
            case Jet.Command.Mode777:
                if(channel<2)s.Fd[channel]=!s.Fd[channel];
                else if(channel==2||channel==12)thrust777=s.AutoThrust=SelectAutoThrust(s.AutoThrust,channel==12);
                else if(channel==4&&AutopilotOn&&GuidanceAvailable()){
                    director.LimitClimb388(0);director.Track((float)vessel.altitude,SelectedHeading);
                }else if(channel==6||channel==7)s.Accepted|=s.Alerts&(channel==6?65:~65);
                else if(channel>=8&&channel<=11){
                    int seat=(channel-8)/2;
                    s.Level[seat]=Mathf.Clamp(s.Level[seat]+(channel%2==0?-1:1),1,10);
                }
                break;
            case Jet.Command.Dial777:
                if(channel==2)director.LimitClimb388(director.RateLimit388+sign*100);
                break;
            case Jet.Command.Speed:AdjustSpeed(sign/1.943844f);break;
            case Jet.Command.Heading:AdjustHeading(sign);break;
            case Jet.Command.Altitude:AdjustAltitude(sign*30.48f);break;
            default:return false;
        }
        jet.Refresh777();
        return true;
    }
}
