using System;
using UnityEngine;

public sealed partial class RVJet
{
    bool Is388=>aircraft==Airliner.A388;
    bool IsQuad=>Is388||IsJumbo||IsConcorde;
    readonly float[] entryPosition388=new float[Airbus380.ExitCount];
    bool IsJumbo=>JetModel.IsJumbo(aircraft);
    bool IsIntercontinental=>aircraft==Airliner.B748;
    bool JumboGuidancePower=>engine&&quadCutoff==0&&
        quadN1A>=.175f&&quadN1B>=.175f&&quadN1C>=.175f&&quadN1D>=.175f;
    [KSPField(isPersistant=true)] public int quadCutoff;
    [KSPField(isPersistant=true)] public float quadN1A,quadN1B,quadN1C,quadN1D;
    [KSPField(isPersistant=true)] public float doorL3,doorL4,doorL5,doorR3,doorR4,doorR5;
    readonly float[] quadForce=new float[4];
    readonly double[] quadDemand=new double[4];
    float quadCas,quadMach;
    float FlapCommand=>IsConcorde?0:Is388?Airbus380.FlapTarget(detent,slatsOnly):Is333?Airbus333.FlapTarget(detent,slatsOnly):Is787?Boeing789.Target(detent):IsJumbo||IsTwinBoeing?JumboModel.FlapTarget(detent):airbus?detent*.25f:JetModel.FlapTarget(detent);

    void RestoreQuad(Jet jet)
    {
        quadCutoff&=15;
        if(IsConcorde&&quadCutoff==15){engine=false;quadCutoff=0;}
        float Safe(float n)=>float.IsNaN(n)?0:Mathf.Clamp01(n);
        jet.jumboN1[0]=quadN1A=Safe(quadN1A);jet.jumboN1[1]=quadN1B=Safe(quadN1B);
        jet.jumboN1[2]=quadN1C=Safe(quadN1C);jet.jumboN1[3]=quadN1D=Safe(quadN1D);
        doorL3=Safe(doorL3);doorL4=Safe(doorL4);doorL5=Safe(doorL5);
        doorR3=Safe(doorR3);doorR4=Safe(doorR4);doorR5=Safe(doorR5);
        if(IsJumbo)AdvanceQuadExits(0);
        else if(Is388){
            for(int i=0;i<entryPosition388.Length;i++)entryPosition388[i]=Requested(i)?1:0;
            RestoreServices388(jet);
            Sync388(jet);
        }
        else SyncConcorde(jet);
        QuadSignals(jet);
    }
    void QuadSignals(Jet jet)
    {
        jet.jumboCutoff=IsConcorde&&!engine?15:quadCutoff;
        jet.jumboLever=detent;
        jet.jumboMach=quadMach;
        jet.jumboExtraTravel[0]=doorL3;jet.jumboExtraTravel[1]=doorL4;jet.jumboExtraTravel[2]=doorL5;
        jet.jumboExtraTravel[3]=doorR3;jet.jumboExtraTravel[4]=doorR4;jet.jumboExtraTravel[5]=doorR5;
        var fuel=part.Resources["LiquidFuel"];
        jet.jumboFuelKg=fuel==null?0:(float)(fuel.amount*5);
    }
    void AdvanceQuadExits(float dt)
    {
        float Move(float v,int k){
            float t=JetModel.LeafStep(v,entryMask,k,dt);
            door=Mathf.Max(door,t);
            return t;
        }
        doorL3=Move(doorL3,4);doorL4=Move(doorL4,5);doorL5=Move(doorL5,6);
        doorR3=Move(doorR3,7);doorR4=Move(doorR4,8);doorR5=Move(doorR5,9);
    }
    void QuadFuelSwitch(int index)
    {
        if(!IsQuad||index<0||index>3)return;
        if(IsConcorde){
            int next=ConcordeSystems.ValveMask(quadCutoff,engine,index);
            if(!engine){
                RequestStart();
                if(!engine)return;
            }
            if(next==15)engine=false;
            quadCutoff=engine?next:0;
            if(next!=0){
                CancelReverse();
                if(concordeAfcs.Throttles!=0)ReleaseOlympusPower();
                if(AutopilotOn){
                    concordeAfcs.ResetAutopilot();
                    director.Disconnect("Fuel switch");
                }
            }
            return;
        }
        quadCutoff^=1<<index;
        if(AutopilotOn&&quadCutoff!=0)director.Disconnect("Fuel switch");
    }
    void QuadControls()
    {
        GUILayout.BeginHorizontal();
        for(int i=0;i<4;i++)
            if(GUILayout.Button((i+1)+((quadCutoff&(1<<i))!=0?" CUT":" RUN")))QuadFuelSwitch(i);
        GUILayout.EndHorizontal();
        for(int start=4;start<entryNames.Length;start+=6){
            GUILayout.BeginHorizontal();
            for(int k=start;k<Math.Min(start+6,entryNames.Length);k++)
                if(GUILayout.Button(entryNames[k]+(Requested(k)?" -":" +")))ToggleEntry(k);
            GUILayout.EndHorizontal();
        }
    }
    void AdvanceExits388(float dt)
    {
        for(int i=0;i<entryPosition388.Length;i++){
            entryPosition388[i]=JetModel.LeafStep(entryPosition388[i],entryMask,i,dt);
            door=Mathf.Max(door,entryPosition388[i]);
        }
    }

    void Sync388(Jet jet)
    {
        QuadSignals(jet);
        var s=jet.systems388;
        jet.jumboCutoff=quadCutoff|s.Inhibited;
        s.Light[0]=strobes;s.Light[1]=redBeacon;s.Light[2]=inspection;s.Light[3]=positionLight;
        s.Light[4]=landingLight;s.Light[5]=taxiLight;s.Light[6]=cabinLight;
        s.Accepted=acknowledged388==alert;
        jet.vsLimit388=director.RateLimit388;
        jet.Mach388=quadMach;jet.Reverse388=reverse.Extension;
        jet.GroundSpoilers388=contact&&loadedMains==3;
        Array.Copy(entryPosition388,jet.entryTravel388,entryPosition388.Length);
    }

    float QuadPower(Jet jet,Rigidbody body,float throttle,float rho,float dt)
    {
        if(jet==null){engine=false;return 0;}
        double total=0;
        float sum=0;
        for(int i=0;i<4;i++){
            bool running=engine&&((quadCutoff|(Is388?jet.systems388.Inhibited:0))&(1<<i))==0;
            float n=Is388?JetModel.Approach(jet.jumboN1[i],running?.205f+.795f*throttle:0,dt,7.4f):
                JumboModel.Spool(i,jet.jumboN1[i],running,throttle,dt);
            jet.jumboN1[i]=n;
            sum+=n;
            quadForce[i]=running?(Is388?Airbus380.Thrust(n,rho,quadMach):JumboModel.EngineThrust(n,rho,quadMach,IsIntercontinental)):0;
            quadDemand[i]=Is388?Airbus380.Fuel(quadForce[i],dt,quadMach):JumboModel.FuelDemand(quadForce[i],dt,quadMach,IsIntercontinental);
            if(Is388&&Airbus380.Reverses(i))quadForce[i]=reverse.Axial(quadForce[i]);
            total+=quadDemand[i];
        }
        quadN1A=jet.jumboN1[0];quadN1B=jet.jumboN1[1];
        quadN1C=jet.jumboN1[2];quadN1D=jet.jumboN1[3];
        spool=sum*.25f;
        double supplied=total>0?part.RequestResource("LiquidFuel",total):0;
        float fraction=total>0?Mathf.Clamp01((float)(supplied/total)):0;
        if(total>0&&fraction<.999f)engine=false;
        if(supplied>0)part.AddThermalFlux(JetModel.HeatKw(supplied,dt));
        for(int i=0;i<4;i++)jet.jumboFlow[i]=JumboModel.FuelFlow(quadDemand[i]*fraction,dt);
        // Pair differences keep symmetric thrust exactly torque-free.
        float arm(int index)=>Is388?Airbus380.EngineX(index):IsIntercontinental?Intercontinental.EngineSpan(index):JumboModel.EngineX(index);
        float yaw=(quadForce[0]-quadForce[3])*arm(3)+(quadForce[1]-quadForce[2])*arm(2);
        body.AddTorque(model.up*(yaw*fraction));
        return (quadForce[0]+quadForce[3]+quadForce[1]+quadForce[2])*fraction;
    }
}
