using UnityEngine;

public sealed partial class RVJet
{
    bool Is757=>aircraft==Airliner.B752;
    const int ExitMask757=255;
    [KSPField(isPersistant=true)] public int cutoff757;
    [KSPField(isPersistant=true)] public float spool757L,spool757R;
    readonly float[] force757=new float[2];
    readonly double[] demand757=new double[2];
    float mach757,cas757;
    bool GuidancePower757=>engine&&cutoff757==0&&spool757L>=.175f&&spool757R>=.175f;

    void FuelSwitch757(int side)
    {
        if(!Is757)return;
        cutoff757^=1<<side;
        if(cutoff757!=0&&AutopilotOn)director.Disconnect("Fuel switch");
    }

    void Controls757()
    {
        GUILayout.BeginHorizontal();
        if(GUILayout.Button((cutoff757&1)==0?"L RUN":"L CUT"))FuelSwitch757(0);
        if(GUILayout.Button((cutoff757&2)==0?"R RUN":"R CUT"))FuelSwitch757(1);
        GUILayout.EndHorizontal();
        GUILayout.BeginHorizontal();
        for(int i=4;i<8;i++)
            if(GUILayout.Button(entryNames[i]+(Requested(i)?" -":" +")))ToggleEntry(i);
        GUILayout.EndHorizontal();
    }

    void StepExtraEntries757(float dt)
    {
        float Move(float position,int i){
            float step=JetModel.LeafStep(position,entryMask,i,dt);
            door=Mathf.Max(door,step);
            return step;
        }
        doorL3=Move(doorL3,4);
        doorL4=Move(doorL4,5);
        doorL5=Move(doorL5,6);
        doorR3=Move(doorR3,7);
    }

    void Sync757(Jet jet)
    {
        if(jet==null)return;
        for(int i=0;i<8;i++)jet.EntryPose757(i,LeafTravel(i));
        jet.N1757[0]=spool757L;jet.N1757[1]=spool757R;
        jet.Power757Cutoff=cutoff757;
    }

    float Power757(Jet jet,Rigidbody body,float throttle,float rho,float dt)
    {
        if(jet==null){engine=false;return 0;}
        float n1Left=0,n1Right=0;
        double total=0;
        for(int i=0;i<2;i++){
            bool available=engine&&(cutoff757&(1<<i))==0;
            float rpm=JumboModel.Spool(i+1,i==0?spool757L:spool757R,available,throttle,dt);
            if(i==0)n1Left=rpm;else n1Right=rpm;
            force757[i]=available?Boeing757.Thrust(rpm,rho,mach757):0;
            demand757[i]=Boeing757.Fuel(force757[i],mach757,dt);
            total+=demand757[i];
        }
        spool757L=n1Left;spool757R=n1Right;
        spool=.5f*(n1Left+n1Right);
        double supplied=total>0?part.RequestResource("LiquidFuel",total):0;
        float fuel=total>0?Mathf.Clamp01((float)(supplied/total)):0;
        if(total>0&&fuel<.999f)engine=false;
        if(supplied>0)part.AddThermalFlux(JetModel.HeatKw(supplied,dt));
        for(int i=0;i<2;i++)jet.FuelFlow757[i]=JumboModel.FuelFlow(demand757[i]*fuel,dt);
        body.AddTorque(model.up*((force757[0]-force757[1])*Boeing757.EngineX*fuel));
        return (force757[0]+force757[1])*fuel;
    }
}
