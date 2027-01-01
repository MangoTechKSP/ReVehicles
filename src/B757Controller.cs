using UnityEngine;

public sealed partial class RVJet
{
    bool Is333=>aircraft==Airliner.A333;
    bool UsesTwinJet=>IsTwinBoeing||Is333;
    bool Is777=>JetModel.Is777(aircraft);
    bool Is787=>JetModel.Is787(aircraft);
    bool Is788=>aircraft==Airliner.B788;
    bool Is78X=>aircraft==Airliner.B78X;
    bool Is772=>aircraft==Airliner.B772;
    bool Is762=>aircraft==Airliner.B762;
    bool Is767=>JetModel.Is767(aircraft);
    bool IsTwinBoeing=>JetModel.Is757(aircraft)||Is767||Is777||Is787;
    bool Is757Long=>aircraft==Airliner.B753;
    int ExitMask757=>Is757Long?4095:aircraft==Airliner.B77W?1023:Is762?63:255;
    [KSPField(isPersistant=true)] public int cutoff757;
    [KSPField(isPersistant=true)] public float spool757L,spool757R;
    [KSPField(isPersistant=true)] public float overwing753L1,overwing753L2,overwing753R1,overwing753R2;
    readonly float[] force757=new float[2];
    readonly double[] demand757=new double[2];
    float mach757,cas757;
    int EffectiveCutoff757=>cutoff757|(Is333?aux333.Inhibited:Is777?services777.Cutoff:0);
    bool GuidancePower757=>engine&&EffectiveCutoff757==0&&(!Is333||aux333.CanGuide)&&(!Is777||services777.Guide)&&spool757L>=.175f&&spool757R>=.175f;

    void FuelSwitch757(int side)
    {
        if(!UsesTwinJet)return;
        cutoff757^=1<<side;
        if(cutoff757!=0)DisengagePanel("Fuel switch");
    }

    void Controls757()
    {
        GUILayout.BeginHorizontal();
        if(GUILayout.Button((cutoff757&1)==0?RVText.T("L RUN"):RVText.T("L CUT")))FuelSwitch757(0);
        if(GUILayout.Button((cutoff757&2)==0?RVText.T("R RUN"):RVText.T("R CUT")))FuelSwitch757(1);
        GUILayout.EndHorizontal();
        for(int row=4;row<entryNames.Length;row+=4){
            GUILayout.BeginHorizontal();
            for(int i=row;i<Mathf.Min(row+4,entryNames.Length);i++)
                if(GUILayout.Button(entryNames[i]+(Requested(i)?" -":" +")))ToggleEntry(i);
            GUILayout.EndHorizontal();
        }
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
        if(aircraft==Airliner.B77W){
            doorR4=Move(doorR4,8);
            doorR5=Move(doorR5,9);
        }
        if(Is757Long){
            overwing753L1=Move(overwing753L1,8);
            overwing753L2=Move(overwing753L2,9);
            overwing753R1=Move(overwing753R1,10);
            overwing753R2=Move(overwing753R2,11);
        }
    }

    void Sync757(Jet jet)
    {
        if(jet==null)return;
        for(int i=0;i<entryNames.Length;i++){
            if(Is333)jet.PoseEntry333(i,LeafTravel(i));
            else if(Is787)jet.PoseEntry789(i,LeafTravel(i));
            else if(Is777)jet.PoseEntry77w(i,LeafTravel(i));
            else if(Is767)jet.PoseEntry763(i,LeafTravel(i));
            else jet.EntryPose757(i,LeafTravel(i));
        }
        jet.N1757[0]=spool757L;jet.N1757[1]=spool757R;
        jet.AirKnots763=jet.AirKnots77w=jet.AirKnots789=cas757;
        jet.AirMach789=mach757;
        jet.CruiseCamber789=vessel&&vessel.altitude>=7620&&!contact;
        jet.Power757Cutoff=EffectiveCutoff757;
    }

    float Power757(Jet jet,Rigidbody body,float throttle,float rho,float dt)
    {
        if(jet==null){engine=false;return 0;}
        float n1Left=0,n1Right=0;
        double total=0;
        for(int i=0;i<2;i++){
            bool available=engine&&(EffectiveCutoff757&(1<<i))==0;
            float rpm=JumboModel.Spool(i+1,i==0?spool757L:spool757R,available,throttle,dt);
            if(i==0)n1Left=rpm;else n1Right=rpm;
            force757[i]=available?(Is333?Airbus333.Thrust(rpm,rho,mach757):Is78X?Boeing78X.Thrust(rpm,rho,mach757):Is788?Boeing788.Thrust(rpm,rho,mach757):Is787?Boeing789.Thrust(rpm,rho,mach757):Is772?Boeing772.Thrust(rpm,rho,mach757):Is777?Boeing777.Thrust(rpm,rho,mach757):Is767?Boeing767.Thrust(rpm,rho,mach757,Is762):Boeing757.Thrust(rpm,rho,mach757,Is757Long)):0;
            if(Is777)force757[i]*=1-services777.BleedCost(i);
            demand757[i]=Is333?Airbus333.Fuel(force757[i],mach757,dt):Is787?Boeing789.Fuel(force757[i],mach757,dt):Is772?Boeing772.Fuel(force757[i],mach757,dt):Is777?Boeing777.Fuel(force757[i],mach757,dt):Is767?Boeing767.Fuel(force757[i],mach757,dt):Boeing757.Fuel(force757[i],mach757,dt);
            total+=demand757[i];
        }
        spool757L=n1Left;spool757R=n1Right;
        spool=.5f*(n1Left+n1Right);
        double supplied=a333Fuel!=null?Supply333(total,dt):total>0?part.RequestResource("LiquidFuel",total):0;
        float fuel=total>0?Mathf.Clamp01((float)(supplied/total)):0;
        if(total>0&&fuel<.999f)engine=false;
        if(supplied>0)part.AddThermalFlux(JetModel.HeatKw(supplied,dt));
        for(int i=0;i<2;i++)jet.FuelFlow757[i]=JumboModel.FuelFlow(demand757[i]*fuel,dt);
        float arm=Is333?Airbus333.EngineX:Is78X?Boeing78X.EngineX:Is788?Boeing788.EngineX:Is787?Boeing789.EngineX:Is777?Boeing777.EngineX:Is767?Boeing767.EngineX:Is757Long?Boeing757Long.EngineX:Boeing757.EngineX;
        if((Is333||TwinStand)&&!engine)reverse.Cancel();
        float differential=Is333||TwinStand?reverse.Axial(force757[0])-reverse.Axial(force757[1]):force757[0]-force757[1];
        body.AddTorque(model.up*(differential*arm*fuel));
        return (force757[0]+force757[1])*fuel;
    }
}
