using System;

// Both inner tanks feed the engines symmetrically. LiquidFuel remains the
// vessel resource, and these quantities only track distribution and balance.
internal sealed class Airbus333Fuel
{
    internal const double InnerCap=84000*.785,OuterCap=7300*.785,TrimCap=6230*.785;
    internal const double Capacity=InnerCap+OuterCap+TrimCap;
    internal double Inner {get; private set;}
    internal double Outer {get; private set;}
    internal double Trim {get; private set;}
    internal double Total=>Inner+Outer+Trim;
    internal string Transfer {get; private set;}="AUTO";
    static double Limit(double amount,double cap)=>amount>0?Math.Min(amount,cap):0;

    internal void Restore(double mass,double outer,double trim)
    {
        double inner=mass-outer-trim;
        if(outer>=0&&outer<=OuterCap+.01&&trim>=0&&trim<=TrimCap+.01&&inner>=-.01&&inner<=InnerCap+.01){
            Outer=Limit(outer,OuterCap);Trim=Limit(trim,TrimCap);Inner=Limit(inner,InnerCap);
        }else Inner=Outer=Trim=0;
        Sync(mass);
    }
    internal void Sync(double mass)
    {
        double target=Limit(mass,Capacity),delta=target-Total;
        if(Math.Abs(delta)<.00001)return;
        if(delta<0){
            double factor=target/Total;
            Inner*=factor;Outer*=factor;Trim*=factor;
        }else{
            double add=Limit(delta,InnerCap-Inner);Inner+=add;delta-=add;
            add=Limit(delta,OuterCap-Outer);Outer+=add;delta-=add;
            Trim+=Limit(delta,TrimCap-Trim);
        }
    }
    internal void Step(float dt,float altitude,float climb,bool engines,bool onGround)
    {
        Transfer="AUTO";
        if(!(dt>0)||!engines)return;
        if(Inner<7100&&Outer>0){
            double moved=Limit(5.72*dt,Outer);Inner+=moved;Outer-=moved;
            Transfer="OUTER TO INNER";
        }
        if(onGround)return;
        if((altitude<7480||climb< -3.2f||Inner<9500)&&Trim>0){
            double moved=Limit(Limit(4.501*dt,Trim),InnerCap-Inner);
            Inner+=moved;Trim-=moved;
            if(moved>.00001)Transfer="TRIM FORWARD";
        }else if(altitude>7790&&Math.Abs(climb)<2.1f&&Inner>21000){
            double target=Math.Min(.88*TrimCap,(Inner+Outer)*.064);
            double moved=Limit(2.43*dt,target-Trim);
            Inner-=moved;Trim+=moved;
            if(moved>.00001)Transfer="TRIM AFT";
        }
    }
    internal double Feed(double units)=>Limit(units,Inner/5);
    internal void Burn(double units)=>Inner-=Limit(units*5,Inner);
    internal float Offset(float mass)
    {
        double all=Math.Max(1,mass)*1000+Total;
        return (float)-((Inner*.061+Outer*4.79+Trim*25.03)/all);
    }
}
