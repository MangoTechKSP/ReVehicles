using UnityEngine;

internal sealed partial class Jet
{
    // Early fin with the shorter fillet, rolled cap and a distinct balance
    // horn. Fit the outline against section 2.2.2 of D6-58325-6 Rev E.
    const float OriginalFinTop=8.09f,OriginalHingeLow=1.59f,OriginalHingeHigh=7.694f;
    static Vector3 OriginalHinge(float y)=>V(0,y,-6.295f-.392f*(y-1.59f));
    static readonly Vector3 OriginalRudderAxis=OriginalHinge(OriginalHingeHigh)-OriginalHinge(OriginalHingeLow);
    static float OriginalFinLead(float y)
    {
        float roll=Mathf.InverseLerp(7.46f,OriginalFinTop,y);
        float fillet=Mathf.InverseLerp(3.81f,1.88f,y);
        return -3.704f-.851f*(y-3.81f)+1.18f*fillet*fillet-
               .622f*(1-Mathf.Sqrt(1-roll*roll));
    }
    static float OriginalNoseR(float y)=>Mathf.Lerp(.098f,.021f,Mathf.InverseLerp(1.46f,7.84f,y));
    static Vector3 OriginalFin(float y,float t,float face)
    {
        float w=Mathf.Lerp(.296f,.037f,Mathf.InverseLerp(1.56f,8.09f,y));
        float x=w*2.598f*Mathf.Sqrt(t)*(1-t)+(OriginalNoseR(y)+.009f)*t*t;
        return V(face*x,y,Mathf.Lerp(OriginalFinLead(y),OriginalHinge(y).z,t));
    }
    static Vector3 OriginalRudder(float y,float u,float face)
    {
        var h=OriginalHinge(y);
        float trailing=-7.621f-.264f*(y-1.59f);
        return V(face*Mathf.Lerp(OriginalNoseR(y),.004f,u),y,Mathf.Lerp(h.z,trailing,u));
    }
    static float OriginalPlaneLead(float x)
    {
        float r=Mathf.InverseLerp(5.08f,5.485f,x);
        return Mathf.Min(-4.021f,-4.85f-.661f*(x-1.24f)-.34f*(1-Mathf.Sqrt(1-r*r)));
    }
    static float OriginalPlaneTrail(float x)=>-9.47f+.262f*(5.485f-x);
    static float OriginalPlaneHinge(float x)=>
        1-(.493f+.101f*(5.485f-x))/(OriginalPlaneLead(x)-OriginalPlaneTrail(x));
    static Vector3 OriginalPlane(int s,float x,float t,float face)
    {
        float z=OriginalPlaneLead(x),chord=z-OriginalPlaneTrail(x);
        float h=.052f*chord*Mathf.Sqrt(t)*(1-t)*2.598f+.003f*t;
        return V(s*x,1.168f+.129f*x+face*h,z-t*chord);
    }
    void OriginalFinBands(int s,int steps)
    {
        foreach(int band in new[]{0,1}){
            Grid(band==0?StripePaint:White,steps<15?1:5,steps,(u,v)=>{
                float y=1.943f+5.842f*v;
                float t=.407f-.214f*v+(band==0?.139f*u:.169f+.052f*u);
                return OriginalFin(y,t,s)+V(s*(steps<15?.021f:.005f),0,0);
            },s<0);
        }
    }
    void OriginalTail(int s)
    {
        Begin("Original vertical skin "+s,root,Vector3.zero);
        foreach(int j in new[]{0,1,2}){
            float a=j==0?1.394f:j==1?3.81f:7.46f;
            float b=j==0?3.81f:j==1?7.46f:8.09f;
            Grid(Fin,24,j==1?27:16,(u,v)=>OriginalFin(Mathf.Lerp(a,b,v),u*u,s),s<0);
            Grid(InletMetal,6,16,(u,v)=>OriginalFin(Mathf.Lerp(a,b,v),u*u*.034f,s*1.023f),s<0);
        }
        OriginalFinBands(s,42);
        Grid(0x737d89,18,1,(u,v)=>OriginalFin(7.736f+.009f*v,u*u,s)+V(s*.002f,0,0),s<0);
        foreach(float y in new[]{2.54f,3.95f,5.35f,6.75f}){
            for(int i=0;i<16;i++){
                var p=OriginalFin(y,.15f+.046f*i,s);
                Rod(Pin,p,p+Vector3.right*(.0021f*s),.003f,6);
            }
        }
        foreach(bool top in new[]{true,false}){
            float a=top?7.754f:1.413f,b=top?8.09f:1.537f;
            Grid(Fin,8,6,(u,v)=>OriginalRudder(Mathf.Lerp(a,b,v),u,s),s<0);
            if(s<0)continue;
            foreach(float y in new[]{a,b})
                Grid(Fin,8,1,(u,v)=>OriginalRudder(y,u,2*v-1),y==b);
            Grid(Fin,1,4,(u,v)=>OriginalRudder(Mathf.Lerp(a,b,v),1,2*u-1),true);
        }
        if(s>0){
            Grid(Fin,24,2,(u,v)=>OriginalFin(8.09f,u*u,2*v-1),true);
            Vector3 Cove(float u,float v,float d){
                float y=Mathf.Lerp(OriginalHingeLow,OriginalHingeHigh,v),angle=(u-.5f)*Mathf.PI;
                return OriginalHinge(y)+V(Mathf.Sin(angle),0,Mathf.Cos(angle)*1.074f)*(OriginalNoseR(y)+d);
            }
            Grid(Rubber,14,16,(u,v)=>Cove(u,v,.009f),true);
            // The early VHF navigation aerials are carried on either side
            // near the tip and point aft along the cap.
            for(int side=-1;side<=1;side+=2){
                var p=OriginalFin(7.875f,.37f,side);
                Ball(Al,p,V(.039f,.043f,.162f),18);
                Rod(Steel,p,p+V(side*.075f,0,-.265f),.013f,12);
                Rod(Guard,p+V(side*.075f,0,-.265f),p+V(side*.198f,0,-.641f),.007f,10);
            }
            rudder=Begin("Rudder",root,OriginalHinge(OriginalHingeLow));
            Grid(Steel,14,16,(u,v)=>Cove(u,v,0));
            foreach(int face in new[]{-1,1})
                Grid(Fin,9,26,(u,v)=>OriginalRudder(Mathf.Lerp(OriginalHingeLow,OriginalHingeHigh,v),u,face),face<0);
            foreach(float y in new[]{OriginalHingeLow,OriginalHingeHigh})
                Grid(Steel,9,1,(u,v)=>OriginalRudder(y,u,2*v-1),y==OriginalHingeHigh);
            Grid(Fin,1,20,(u,v)=>OriginalRudder(Mathf.Lerp(OriginalHingeLow,OriginalHingeHigh,v),1,2*u-1),true);
            for(int i=0;i<7;i++){
                var p=OriginalHinge(1.914f+.902f*i);
                var d=OriginalRudderAxis.normalized*.042f;
                Rod(Al,p-d,p+d,.101f-.0107f*i,14);
            }
            foreach(float y in new[]{5.82f,6.45f,7.08f})
                SixWick(OriginalRudder(y,1,0),Vector3.back);
        }
        SweptStabilizer(s);
    }
}
