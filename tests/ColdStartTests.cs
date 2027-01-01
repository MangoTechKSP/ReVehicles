using System;
using UnityEngine;

// Scene services that are absent from the input host. The ground-start
// event itself is linked from the plugin, including all of its guards.
static class Airframe
{
    internal sealed class Aircraft
    {
        internal bool EntryOpen388=>false;
        internal bool JumboOpen=>false;
        internal bool ConcordeOpen;
        internal readonly AirServices systems388=new AirServices();
    }
    internal static readonly Aircraft Current=new Aircraft();
    internal static bool Find(bool model,out Aircraft jet){jet=Current;return model;}
}
sealed class AirServices
{
    internal int FireMask=>0;
    internal bool[] On=new bool[36];
}
static class Airbus333Services
{
    internal const int Fire1=1,Fire2=2,Defaults=0;
}
sealed class OtherSystems
{
    internal int Selection;
    internal bool On(int channel)=>false;
    internal void Restore(int switches,float aux,float height){}
    internal int Save=>0;
}

public sealed partial class RVJet
{
    bool IsQuad=>IsConcorde;
    bool Is333=>false;
    bool Is388=>false;
    bool IsJumbo=>false;
    bool Is777=>false;
    bool IsMax,UsesTwinJet;
    bool GatedStand=>false;
    void SaveSelection388(AirServices ignored){}
    void SetSpeedBrakeGate(int gate){}
    void CancelReverse()=>reverse.Active=false;
    bool spoilers,redBeacon,positionLight;
    int entryMask,transferC,concordeServiceConfig,cutoff757,maxCutoff,selections333,switchState777;
    int concordeCabinTarget=6500;
    float concordeBattery=1,concordeCabinPressure=101.325f;
    bool concordeRat=false;
    float doorL1=0,doorL2=0,doorL3=0,doorL4=0,doorR1=0,doorR2=0,doorR3=0,doorR4=0;
    float aux777=0,cabinFeet777=0;
    readonly OtherSystems aux333=new OtherSystems(),services777=new OtherSystems();

    internal void CheckTwinColdStarts()
    {
        grounded=contact=true;
        foreach(bool max in new[]{true,false}){
            engine=false;IsMax=max;UsesTwinJet=!max;
            vessel.ActionGroups.Brakes=false;
            FlightInputHandler.state.mainThrottle=vessel.ctrlState.mainThrottle=.40f;
            cutoff757=maxCutoff=3;
            ColdStart();
            if(!engine||!vessel.ActionGroups.Brakes||vessel.ctrlState.mainThrottle!=0||
                maxCutoff!=(max?0:3)||cutoff757!=(max?3:0))
                throw new Exception("wrong twin fuel selection on start");
        }
        vessel.ActionGroups.Brakes=false;
        Console.WriteLine("PASS MAX and twin engine cold-start selection and idle commands");
    }

    void CheckRecovery()
    {
        void Check(bool ok,string why){if(!ok)throw new Exception("cold-start recovery "+why);}
        Check(!engine&&stageSpent,"missing spent stage");
        int fired=activations;
        float initial=.65f;
        vessel.ActionGroups.Brakes=false;
        FlightInputHandler.state.mainThrottle=vessel.ctrlState.mainThrottle=initial;
        transferC=2;quadCutoff=15;spoilers=reverse.Active=true;
        reheatArmedC=15;concordeServiceConfig=0;
        trimFuelC=4500;
        void NoChange(){
            Check(!engine&&!vessel.ActionGroups.Brakes&&vessel.ctrlState.mainThrottle==initial&&
                FlightInputHandler.state.mainThrottle==initial&&quadCutoff==15&&reheatArmedC==15&&
                transferC==2&&spoilers&&reverse.Active,"mutated on rejection");
        }
        foreach(Action<bool> change in new Action<bool>[]{
            b=>entryMask=b?1:0,b=>doorL3=b?.2f:0,b=>Airframe.Current.ConcordeOpen=b,
            b=>SlidesOut=b,b=>vessel.srfSpeed=b?4:0,b=>part.fuel=b?0:100,b=>vessel.packed=b,
            b=>atmosphere.Conflict=b,b=>FlightDriver.Pause=b,b=>vessel.mainBody.atmosphereContainsOxygen=!b,
            b=>retract=b,b=>owned=!b,b=>vessel.Splashed=b,b=>walk.HoldsMovement=b,
            b=>GameSettings.THROTTLE_FULL.Edge=b,b=>vessel.IsControllable=!b,b=>Application.isFocused=!b
        }){
            change(true);
            ColdStartAction(default(KSPActionParam));NoChange();
            GUI.Reset(1);DepartureActions(560,450);NoChange();
            change(false);
        }
        GUI.Reset(1);DepartureActions(560,450);GUI.Reset();
        Check(engine&&activations==fired&&vessel.ActionGroups.Brakes&&vessel.ctrlState.mainThrottle==0&&
            FlightInputHandler.state.mainThrottle==0&&noseSelectorC==2&&quadCutoff==0&&reheatArmedC==0&&
            !reverse.Active&&!spoilers&&concordeServiceConfig==ConcordeServices.Defaults&&
            redBeacon&&positionLight&&trimFuelC==4500&&transferC==0,"single-stage recovery");
        trimFuelC=0;
        Console.WriteLine("PASS rejected stage to actual ColdStart, 17 guards, brake hold, trim, valves and ignition");
    }
}
