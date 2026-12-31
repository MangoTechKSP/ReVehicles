using UnityEngine;

internal sealed partial class Jet
{
    Vector3 Stab777(int side,float distance,float t,float face)
    {
        float span=distance/10.765f;
        float lead=Mathf.Lerp(61.88f,70.21f,span),chord=Mathf.Lerp(10.06f,3.17f,span);
        float thickness=chord*Mathf.Lerp(.105f,.061f,span)*2.19f*Mathf.Sqrt(t)*(1-t);
        return V(side*distance,1.595f+.853f*span+face*thickness,Z777(ShortStation777(lead+t*chord)));
    }
    Vector3 Fin77w(float height,float t,float face)
    {
        float lead=55.49f+15.22f*height-1.74f*Mathf.Pow(Mathf.Clamp01(1-2.8f*height),1.8f);
        float back=Mathf.Lerp(69.21f,73.86f,height);
        float y=Mathf.Lerp(2.754f,Boeing777.Ground+(short777?Boeing772.Height:Boeing777.Height),height);
        float thickness=(back-lead)*Mathf.Lerp(.105f,.058f,height)*2.26f*Mathf.Sqrt(t)*(1-t);
        return V(face*thickness,y,Z777(ShortStation777(Mathf.Lerp(lead,back,t))));
    }
    void Tail77w()
    {
        const float stabHinge=.711f,finHinge=.704f,tabHinge=.894f;
        for(int side=-1;side<=1;side+=2){
            Begin("777 stabilizer torque box "+side,root,Vector3.zero);
            for(int face=-1;face<=1;face+=2)
                Grid(Al,45,32,(u,v)=>Stab777(side,10.765f*u,stabHinge*v,face),side!=face);
            Grid(0x7c8894,43,5,(u,v)=>Stab777(side,10.765f*u,stabHinge,2*v-1),side>0);
            var hinge=Stab777(side,1.812f,stabHinge,0);
            JointWing77w("777 elevator "+side,root,Vector3.zero,hinge,Stab777(side,10.702f,stabHinge,0),
                side,Surface77w.Elevator);
            foreach(int face in new[]{-1,1})
                Grid(0xbcc3c9,38,19,(u,v)=>Stab777(side,Mathf.Lerp(1.81f,10.72f,u),
                    Mathf.Lerp(stabHinge+.003f,1,v),face),side!=face);
        }

        Begin("777 vertical stabilizer",root,Vector3.zero);
        for(int side=-1;side<=1;side+=2){
            Grid(Fin,50,43,(u,v)=>Fin77w(u,finHinge*v,side),side>0);
            Grid(StripePaint,12,26,(u,v)=>Fin77w(.28f+.612f*u,.267f+.191f*u+.027f*v,side)+
                V(.007f*side,0,0),side>0);
        }
        var top=Fin77w(.979f,finHinge,0);
        var pivot=Fin77w(.038f,finHinge,0);
        var rudder=JointWing77w("777 rudder",root,Vector3.zero,pivot,top,1,Surface77w.Rudder);
        for(int side=-1;side<=1;side+=2){
            Grid(Fin,29,24,(u,v)=>Fin77w(.58f*u,Mathf.Lerp(finHinge+.002f,tabHinge,v),side),side>0);
            Grid(Fin,8,10,(u,v)=>Fin77w(Mathf.Lerp(.58f,1,u),Mathf.Lerp(finHinge+.002f,1,v),side),side>0);
        }
        var tab=Fin77w(.059f,tabHinge,0);
        JointWing77w("777 rudder geared tab",rudder,pivot,tab,Fin77w(.575f,tabHinge,0),1,Surface77w.RudderTab);
        foreach(int side in new[]{-1,1})
            Grid(Fin,29,13,(u,v)=>Fin77w(Mathf.Lerp(.059f,.575f,u),Mathf.Lerp(tabHinge+.004f,1,v),side),side>0);
        Flush();
    }
}
