using System.Collections.Generic;
using UnityEngine;

internal sealed partial class Jet
{
    // Match the forward interruption on LN-RCW and the aft window run
    // visible on LN-RRH. Keep the blank station solid at both mesh levels.
    internal static IEnumerable<float> SixWindows()
    {
        for(int i=-17;i<=14;i++)
            if(i!=6)yield return SixSeats.Exit+.508f*i;
    }

    internal void SixHulls()
    {
        if(!six||contactMeshes.Count!=0)return;
        ShortBodyHulls();
        NgHulls();
    }

    void SixBarrelDetail(int s)
    {
        // Aft identification, paired ports and pressure-relief markings.
        Legend("RV-6N",Skin(s,-1.02f,-.061f,.022f),.154f,Title,0,-s*90);
        foreach(float z in new[]{15.07f,15.36f}){
            var p=Skin(s,z,-.096f,.005f);
            var n=(p-Skin(s,z,-.096f)).normalized;
            Rod(InletMetal,p,p+n*.003f,.043f,28);
            Rod(Guard,p+n*.003f,p+n*.004f,.033f,28);
            Rod(Al,p+n*.004f,p+n*.006f,.027f,28);
            for(int i=0;i<6;i++){
                var b=p+n*.006f+V(0,.011f*Mathf.Cos(i*Tau/6),.011f*Mathf.Sin(i*Tau/6));
                Rod(Dark,b,b+n*.0012f,.0018f,8);
            }
        }
        if(s>0){
            // Two ram-air fairings on the belly, away from the wheel wells.
            foreach(float z in new[]{2.01f,11.61f}){
                var baseplate=Skin(1,z,-Mathf.PI/2);
                Ball(Al,baseplate,V(.044f,.016f,.163f),22);
                Vector3 Section(float u,float v,float face)=>baseplate+V(
                    face*Mathf.Sin(u*Mathf.PI)*(.022f-.014f*v),-.011f-.196f*v,
                    (.31f*u-.155f)*(1-.59f*v)-.084f*v);
                foreach(int f in new[]{-1,1})Grid(White,12,4,(u,v)=>Section(u,v,f),f<0);
                Grid(Guard,12,1,(u,v)=>Section(u,1,2*v-1),true);
            }
        }
        // Port and starboard wing roots meet the tube along the true
        // airfoil ordinate. Blend a narrow seal into the upper surface.
        Vector3 Root(float u,float v){
            float t=.056f+.879f*u;
            var p=Foil(s,1.88f,t,1)+Vector3.forward*WingShift;
            float x=Mathf.Abs(Skin(s,p.z,AtHeight(s,p.z,p.y)).x);
            float fade=Mathf.Sin(Mathf.PI*u);
            var q=Foil(s,x-.012f+(.024f+.104f*fade)*v,t,1);
            return q+V(0,.004f+.041f*(1-v)*(1-v)*fade,WingShift);
        }
        Grid(0xabb6bf,72,8,Root,s<0);
        Grid(0x545c61,72,2,(u,v)=>Root(u,.84f+.13f*v)+Vector3.up*.002f,s<0);
    }
}
