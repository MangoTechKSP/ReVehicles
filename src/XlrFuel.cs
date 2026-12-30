using System;

// EASA.A.064, A321-253NY five-tank installation: usable litres, converted
// at 0.785 kg/L. KSP LiquidFuel remains the sole mass and consumption ledger.
// Both wings feed equally in this twin-engine model (no asymmetric failures).
internal sealed class XlrFuel
{
    internal const double WingPair=15380*.785,Center=8150*.785,Rear=12961*.785,Forward=3121*.785;
    internal const double Capacity=WingPair+Center+Rear+Forward;
    internal const float Mac=4.1935f;
    double wings,center,rear,forward;
    bool wingPump,auxPump;
    internal float LeftKg=>(float)(wings*.5);
    internal float RightKg=>LeftKg;
    internal float CenterKg=>(float)center;
    internal float RearKg=>(float)rear;
    internal float ForwardKg=>(float)forward;
    internal double Quantity=>wings+center+rear+forward;
    internal float TotalKg=>(float)Quantity;
    internal bool RearTransfer {get; private set;}
    internal bool ForwardTransfer {get; private set;}
    internal bool CenterTransfer {get; private set;}
    internal float CgPercent {get; private set;}=25;
    internal bool WingPump=>wingPump;
    internal bool AuxPump=>auxPump;

    static bool Valid(double n,double limit)=>n>=0&&n<=limit+.002;
    static double Clamp(double x,double limit)=>x>0?Math.Min(x,limit):0;
    internal void EditorLoad(double kg)
    {
        Restore(kg,-1,-1,-1,false,false);
        RearTransfer=ForwardTransfer=CenterTransfer=false;
    }
    internal void Restore(double total,double savedCenter,double savedRear,double savedForward,bool wing,bool aux)
    {
        double rest=total-savedCenter-savedRear-savedForward;
        if(Valid(savedCenter,Center)&&Valid(savedRear,Rear)&&Valid(savedForward,Forward)&&
           rest>=-.005&&rest<=WingPair+.005){
            center=Clamp(savedCenter,Center);
            rear=Clamp(savedRear,Rear);
            forward=Clamp(savedForward,Forward);
            wings=Clamp(rest,WingPair);
            wingPump=wing;
            auxPump=aux;
        }else{
            wings=center=rear=forward=0;
            wingPump=auxPump=false;
        }
        Sync(total);
    }
    // External refuelling fills wing and centre first. Split the remainder
    // across both auxiliaries so a partial load starts close to trim.
    internal void Sync(double target)
    {
        double change=Clamp(target,Capacity)-Quantity;
        if(Math.Abs(change)<1e-8)return;
        if(change>0){
            double add=Clamp(change,WingPair-wings);
            wings+=add; change-=add;
            add=Clamp(change,Center-center);
            center+=add; change-=add;
            double space=Rear-rear+Forward-forward;
            if(space>0&&change>0){
                double ratio=Math.Min(1,change/space);
                rear+=(Rear-rear)*ratio;
                forward+=(Forward-forward)*ratio;
            }
        }else{
            double scale=Clamp(target,Capacity)/Quantity;
            wings*=scale;center*=scale;rear*=scale;forward*=scale;
        }
    }
    // Positive stations here are aft of the assumed 25% MAC dry reference.
    // Arms are geometry estimates. No AFM envelope or trim automation implied.
    internal float Offset(float nonFuelTonnes)
    {
        double kg=Math.Max(1f,nonFuelTonnes)*1000+Quantity;
        float aft=(float)((.08*wings-.8*center+4.85*rear-4.4*forward)/kg);
        CgPercent=25+100*aft/Mac;
        return -aft;
    }

    // Jet pumps supply wings from centre. No published RCT controller law:
    // hysteresis, flow limits (kg/s) and proportional auxiliary scheduling
    // below are simulation choices. A transfer never creates fuel or overfills.
    internal void Transfer(float seconds,bool powered,bool airborne)
    {
        CenterTransfer=RearTransfer=ForwardTransfer=false;
        if(!(seconds>0)||!powered)return;
        if(wings<WingPair-450)wingPump=true;
        if(wingPump&&center>0){
            double moved=Math.Min(center,Math.Min(8.0*seconds,WingPair-wings));
            wings+=moved;center-=moved;
            CenterTransfer=moved>1e-8;
        }
        if(wings>=WingPair-.001||center<=.001)wingPump=false;
        if(!airborne)return;
        if(center<Center-500)auxPump=true;
        double available=rear+forward;
        if(auxPump&&available>0){
            double moved=Math.Min(available,Math.Min(6.0*seconds,Center-center));
            double aft=moved*rear/available;
            rear=Math.Max(0,rear-aft);
            forward=Math.Max(0,forward-(moved-aft));
            center+=moved;
            RearTransfer=aft>1e-8;ForwardTransfer=moved-aft>1e-8;
        }
        if(center>=Center-.001||rear+forward<=.001)auxPump=false;
    }
    internal double AvailableUnits(double demand)=>Clamp(demand,wings/5);
    internal void Burn(double suppliedUnits)=>wings-=Clamp(suppliedUnits*5,wings);
}
