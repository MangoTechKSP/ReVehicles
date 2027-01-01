// Single source for the point of application and sign of aircraft forces.
// The production Part and the isolated Unity rigidbody harness call this code.
using UnityEngine;

internal static class AircraftForces
{
    internal static float Spoiler(Airliner type,float lever,float roll,int side,float flap,bool ground)=>
        type==Airliner.A333?Airbus333.Spoiler(lever,roll,side,flap,ground):
        JetModel.Is787(type)?Boeing789.Spoiler(lever,roll,side,ground):
        JetModel.Is777(type)?Boeing777.Spoiler(lever,roll,side,ground):
        JetModel.Is767(type)?Boeing767.Spoiler(lever,roll,side,ground):
        JetModel.Is757(type)?Boeing757.Spoiler(lever,roll,side,ground):
        JetModel.Spoiler(lever,roll,side);

    internal static float Apply(Airliner type,Rigidbody rb,Transform model,Vector3 velocity,float thrust,
        float lift,float drag,float qS,float axialLoad,float alpha,float beta,float pitch,float roll,float yaw,
        float differential,float asymmetricDamage)
    {
        Vector3 f=model.forward,r=model.right,u=model.up;
        rb.AddForce(f*thrust+Vector3.Cross(velocity,r).normalized*lift
            -qS*(velocity.normalized*drag+r*(.34f*beta)));
        Vector3 omega=rb.angularVelocity;
        float rate=10/Mathf.Max(30,velocity.magnitude);
        bool jumbo=JetModel.IsJumbo(type);
        float bank=.8f*roll+.2f*differential/.49f;
        float rollRate=Vector3.Dot(omega,f),pitchRate=Vector3.Dot(omega,r),yawRate=Vector3.Dot(omega,u);
        float rollMoment=jumbo?JumboModel.RollMoment(bank,rollRate,rate):JetModel.RollMoment(bank,rollRate,rate);
        rollMoment+=.054f*asymmetricDamage;
        float yawMoment=jumbo?JumboModel.YawMoment(yaw,beta,yawRate,rate):JetModel.YawMoment(yaw,beta,yawRate,rate);
        float pitchMoment=JetModel.PitchMoment(type,pitch,alpha,pitchRate,rate,axialLoad,rb.mass);
        rb.AddTorque(axialLoad*(f*rollMoment+r*pitchMoment+u*yawMoment));
        return rollMoment;
    }

    internal static float Twin(Airliner type,float rpm,float density,float mach)
    {
        if(type==Airliner.A333)return Airbus333.Thrust(rpm,density,mach);
        if(type==Airliner.B78X)return Boeing78X.Thrust(rpm,density,mach);
        if(type==Airliner.B788)return Boeing788.Thrust(rpm,density,mach);
        if(type==Airliner.B789)return Boeing789.Thrust(rpm,density,mach);
        if(type==Airliner.B772)return Boeing772.Thrust(rpm,density,mach);
        if(type==Airliner.B77W)return Boeing777.Thrust(rpm,density,mach);
        if(JetModel.Is767(type))return Boeing767.Thrust(rpm,density,mach,type==Airliner.B762);
        return Boeing757.Thrust(rpm,density,mach,type==Airliner.B753);
    }
}
