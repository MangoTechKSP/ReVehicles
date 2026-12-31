using System;

// Electrical channels, hydraulic pump routing and the four air groups
// follow the BA panels. Pressure and battery transients use a lumped model.
internal enum ConcordeControl
{
    Generator1, Generator2, Generator3, Generator4,
    Battery, GroundPower, BusTieLeft, BusTieRight,
    Green1, Green2, Blue3, Blue4, Yellow2, Yellow4,
    GroundGreen, GroundYellow, Rat, StandbyNose,
    Bleed1, Bleed2, Bleed3, Bleed4,
    CrossBleedLeft, CrossBleedRight, PressSystem,
    ForwardDischarge, AftDischarge, GroundRelief, CabinAltitude
}

internal sealed class ConcordeServices
{
    internal const int ConfigMask=(1<<28)-1;
    internal const int Defaults=0x3f | (3<<6) | (1<<14) | (15<<18) | (1<<27);
    const float SeaLevelKpa=101.325f,MaxDeltaKpa=73.77f;
    internal int Config { get; private set; }=Defaults;
    internal float Battery { get; private set; }=1;
    internal float Pressure { get; private set; }=SeaLevelKpa;
    internal int CabinTarget { get; private set; }=6500;
    internal bool RatOut { get; private set; }
    internal int Generators,OnlineBuses,AirGroups,External;
    internal float Green,Blue,Yellow;
    float brakePressure=2450;
    internal float CabinFeet=>145366.45f*(1-(float)Math.Pow(Math.Max(1,Pressure)/SeaLevelKpa,.190263f));
    internal float DifferentialPsi { get; private set; }
    internal bool MainAc=>OnlineBuses!=0;
    internal bool Essential=>MainAc||(On(ConcordeControl.Battery)&&Battery>.015f)||(RatOut&&Yellow>1800);
    internal float Controls=>ConcordeSystems.Unit(Math.Max(Green,Math.Max(Blue,Yellow))/3100);
    internal bool Steer=>Green>1200||Yellow>1200;
    internal bool Brakes=>brakePressure>700;
    internal bool Gear(bool retract)=>Green>1300||(!retract&&Yellow>1470);
    internal bool Nose(bool lowering)=>On(ConcordeControl.StandbyNose)?
        lowering&&Yellow>1470:Green>1300;

    internal bool On(ConcordeControl control)
    {
        int bit=(int)control;
        if(bit>=8&&bit<=13)return (Config&(1<<bit))==0;
        if(control==ConcordeControl.Rat)return RatOut;
        if(control==ConcordeControl.CabinAltitude)return false;
        return (Config&(1<<bit))!=0;
    }

    internal void Load(int config,float battery,float pressure,int cabinTarget,bool rat)
    {
        Config=config&ConfigMask;
        Battery=float.IsNaN(battery)?1:ConcordeSystems.Unit(battery);
        Pressure=float.IsNaN(pressure)?SeaLevelKpa:ConcordeSystems.Limit(pressure,1,SeaLevelKpa*1.1f);
        CabinTarget=Math.Max(0,Math.Min(11000,cabinTarget));
        RatOut=rat;
    }

    internal bool Change(ConcordeControl control,int direction,bool parked,float knots)
    {
        if(control==ConcordeControl.Rat){
            if(RatOut&&!parked||!RatOut&&knots<120)return false;
            RatOut=!RatOut;
            return true;
        }
        if(control==ConcordeControl.GroundPower&&!parked&&!On(control))return false;
        if(control==ConcordeControl.StandbyNose&&!parked&&On(control))return false;
        if(control==ConcordeControl.CabinAltitude){
            CabinTarget=Math.Max(0,Math.Min(11000,CabinTarget+(direction>0?250:-250)));
            return true;
        }
        Config^=1<<(int)control;
        return true;
    }

    static int Running(float a,float b,float c,float d)=>
        (a>=.165f?1:0)|(b>=.165f?2:0)|(c>=.165f?4:0)|(d>=.165f?8:0);

    internal void Step(float dt,bool parked,bool door,float knots,float ambient,float throttle,int shutdown,
        float engine1,float engine2,float engine3,float engine4)
    {
        if(!(dt>0))return;
        int engines=Running(engine1,engine2,engine3,engine4)&~shutdown;
        External=parked&&On(ConcordeControl.GroundPower)?1:0;
        Generators=engines&Config&15;
        OnlineBuses=External!=0?3:((Generators&3)!=0?1:0)|((Generators&12)!=0?2:0);
        if(External==0&&On(ConcordeControl.BusTieLeft)&&On(ConcordeControl.BusTieRight)&&OnlineBuses!=0)OnlineBuses=3;
        if(MainAc)Battery=ConcordeSystems.Step(Battery,1,dt/740);
        else if(On(ConcordeControl.Battery))Battery=ConcordeSystems.Step(Battery,0,dt/1450);

        bool groundGreen=MainAc&&parked&&On(ConcordeControl.GroundGreen);
        bool groundYellow=MainAc&&parked&&On(ConcordeControl.GroundYellow);
        bool pump(int engine,ConcordeControl control)=>(engines&(1<<engine))!=0&&On(control);
        bool green=pump(0,ConcordeControl.Green1)||pump(1,ConcordeControl.Green2);
        bool blue=pump(2,ConcordeControl.Blue3)||pump(3,ConcordeControl.Blue4);
        bool standby=pump(1,ConcordeControl.Yellow2)||pump(3,ConcordeControl.Yellow4);
        bool emergency=RatOut&&!parked&&knots>112;
        Green=ConcordeSystems.Step(Green,green?4000:groundGreen?2340:0,dt*(green||groundGreen?1950:890));
        Blue=ConcordeSystems.Step(Blue,blue?4000:0,dt*(blue?1950:890));
        Yellow=ConcordeSystems.Step(Yellow,standby?4000:emergency?2700:groundYellow?2340:0,dt*(standby||emergency||groundYellow?1700:830));
        float supply=Math.Max(Green,Yellow);
        brakePressure=Math.Max(brakePressure-(parked?.8f:11f)*dt,Math.Min(supply,3400));

        int packs=(Config>>18)&15;
        AirGroups=packs&engines;
        if(parked&&External!=0)AirGroups|=packs;
        if(On(ConcordeControl.CrossBleedLeft)&&(AirGroups&3)!=0)AirGroups|=packs&3;
        if(On(ConcordeControl.CrossBleedRight)&&(AirGroups&12)!=0)AirGroups|=packs&12;
        ambient=ambient>0?ambient:1;
        float demand=ambient;
        bool systemTwo=On(ConcordeControl.PressSystem);
        bool pressurePower=External!=0||(OnlineBuses&(systemTwo?2:1))!=0;
        if(!door&&AirGroups!=0&&pressurePower&&(!parked||!On(ConcordeControl.GroundRelief))){
            float selected=SeaLevelKpa*(float)Math.Pow(1-CabinTarget/145366.45f,5.25588f);
            float target=ConcordeSystems.Limit(selected,ambient,ambient+MaxDeltaKpa);
            int shut=(On(ConcordeControl.ForwardDischarge)?1:0)+(On(ConcordeControl.AftDischarge)?1:0);
            demand=parked?ambient+(throttle>.80f?1.28f:.23f):
                Math.Min(ambient+MaxDeltaKpa,target+shut*4f);
        }
        float rate=door?3.4f:AirGroups==0?.56f:demand>=Pressure?.23f:.18f;
        Pressure=Math.Min(ambient+77.23f,ConcordeSystems.Step(Pressure,demand,dt*rate));
        DifferentialPsi=Math.Max(0,Pressure-ambient)*.1450377f;
    }
}
