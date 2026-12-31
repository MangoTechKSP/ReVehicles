using UnityEngine;

internal sealed partial class Jet
{
    Vector3 Stab763(int side,float x,float t,float face)
    {
        float span=x/9.31f,lead=Mathf.Lerp(46.28f,52.64f,span),chord=Mathf.Lerp(5.51f,1.62f,span);
        float width=chord*(.105f-.058f*span)*2.1f*Mathf.Sqrt(t)*(1-t);
        return V(x*side,1.388f+.802f*span+width*face,Z763(BodyStation763(lead+t*chord)));
    }
    Vector3 Fin763(float span,float chord,float side)
    {
        float lead=40.44f+11.92f*span-1.95f*Mathf.Pow(Mathf.Max(0,1-2.6f*span),2.9f);
        float aft=Mathf.Lerp(51.83f,54.94f,span);
        float z=Z763(BodyStation763(Mathf.Lerp(lead,aft,chord)));
        float y=Mathf.Lerp(2.378f,Boeing767.Ground+Boeing767.Height,span);
        float thickness=(aft-lead)*Mathf.Lerp(.107f,.061f,span)*Mathf.Sqrt(chord)*(1-chord);
        return V(side*thickness,y,z);
    }

    void Tail763()
    {
        for(int side=-1;side<=1;side+=2){
            Begin("767 horizontal stabilizer "+side,root,Vector3.zero);
            for(int face=-1;face<=1;face+=2){
                Grid(Al,27,27,(u,v)=>Stab763(side,u*9.31f,.719f*v,face),side!=face);
                Grid(0x68747b,26,1,(u,v)=>Stab763(side,u*9.31f,.093f+.006f*v,face)+Vector3.up*.004f*face,side!=face);
            }
            Vector3 a=Stab763(side,.617f,.718f,0),b=Stab763(side,9.31f,.718f,0);
            JointSurface763("767 elevator "+side,root,Vector3.zero,a,b,side,Surface763.Elevator);
            for(int face=-1;face<=1;face+=2)
                Grid(0xc7cbd0,26,15,(u,v)=>Stab763(side,Mathf.Lerp(.617f,9.31f,u),.72f+.28f*v,face),side!=face);
            for(int i=0;i<4;i++){
                var p=Stab763(side,6.13f+.863f*i,.997f,0);
                Rod(0x525d63,p,p+V(0,0,-.184f),.007f,7);
            }
        }
        Begin("767 pressure fin and dorsal fillet",root,Vector3.zero);
        for(int side=-1;side<=1;side+=2){
            Grid(Fin,42,28,(u,v)=>Fin763(u,.737f*v,side),side>0);
            Grid(StripePaint,21,6,(u,v)=>Fin763(.245f+.658f*u,.187f+.224f*u+.074f*v,side*1.027f),side>0);
            Grid(0x737e85,33,1,(u,v)=>Fin763(u,.732f+.007f*v,1.009f*side),side>0);
        }
        var basePoint=Fin763(.099f,.74f,0);
        JointSurface763("767 rudder",root,Vector3.zero,basePoint,Fin763(1,.74f,0),1,Surface763.Rudder);
        for(int face=-1;face<=1;face+=2)
            Grid(Fin,33,18,(u,v)=>Fin763(.099f+.901f*u,.742f+.258f*v,face),face>0);
        for(int i=0;i<6;i++){
            var tip=Fin763(.287f+.13f*i,1,0);
            Rod(0x4d5863,tip,tip-V(0,0,.161f),.008f,8);
        }
    }
}
