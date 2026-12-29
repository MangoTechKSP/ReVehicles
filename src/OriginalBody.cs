using System.Collections.Generic;
using UnityEngine;

internal sealed partial class Jet
{
    // Boeing D6-58325-6, Rev E, 2.2.2. Absolute metres in the common
    // nose datum. Keep the installed engine in the second spar segment.
    static readonly float[] OriginalSpans={1.35f,3.845f,5.78f,7.52f,9.36f,11.12f,12.68f,13.925f};
    internal static IEnumerable<float> OriginalWindows()
    {
        for(int i=-17;i<=14;i++)yield return OriginalSeats.Exit+i*.508f;
    }
    internal static Vector3 OriginalFoil(int s,float x,float t,float face)
    {
        float inner=Mathf.Min(5.5f,x);
        float lead=10.21f-.66f*(inner-1.88f)-.535f*(x-inner);
        float trail=4.34f-.297f*(x-inner);
        float chord=lead-trail;
        float thickness=.61f-.115f*Mathf.InverseLerp(1.35f,14.175f,x);
        float shape=.2969f*Mathf.Sqrt(t)-.126f*t-.3516f*t*t+.2843f*t*t*t-.1036f*t*t*t*t;
        float centre=-1.258f+.0782f*x+chord*(.017f-.048f*t+.067f*t*(1-t));
        return V(s*x,centre+thickness*chord*shape*face,lead-chord*t);
    }
    internal void OriginalReversePose(float extension)
    {
        if(!original)return;
        float f=Mathf.Clamp01(extension);
        OriginalBuckets(f);
        if(cabin)OriginalReverseLever(f);
    }

    void OriginalBarrelDetail(int s)
    {
        // Short aft registration below the pressure windows. Metal
        // surrounds at the wing-to-body intersection follow the camber.
        Legend("RV-2A",Skin(s,-.767f,-.051f,.016f),.14f,Title,0,-90*s);
        Vector3 JointStrip(float u,float v,int face){
            float t=.014f+.981f*u;
            var refPt=OriginalFoil(s,1.83f,t,face);
            float x=Mathf.Abs(Skin(s,refPt.z,AtHeight(s,refPt.z,refPt.y)).x);
            float fade=Mathf.Pow(Mathf.Sin(u*Mathf.PI),.47f);
            var p=OriginalFoil(s,x-.056f+(.141f+.113f*fade)*v,t,face);
            p.y+=face*(.006f+.113f*fade*(1-v)*(1-v));
            return p;
        }
        foreach(int f in new[]{1,-1}){
            Grid(0xadb8c3,60,8,(u,v)=>JointStrip(u,v,f),s*f>0);
            Grid(0x5f6a74,60,2,(u,v)=>JointStrip(u,.922f+.047f*v,f)+Vector3.up*(.002f*f),s*f>0);
            for(int i=0;i<25;i++){
                var p=JointStrip((i+.5f)/25,.818f,f);
                Rod(Pin,p,p+Vector3.up*(.003f*f),.005f,6);
            }
        }
        // Longitudinal lap joints on the early pressurized barrel.
        foreach(float a in new[]{-.157f,.538f}){
            Grid(0xc4cbd0,54,1,(u,v)=>Skin(s,Mathf.Lerp(-1.68f,15.46f,u),a+.003f*v,.0018f),s>0);
            for(int i=0;i<66;i++){
                float z=-1.45f+.254f*i;
                var pin=Skin(s,z,a+.005f,.0021f);
                Rod(Pin,pin,pin+V(s*.0018f,0,0),.0032f,6);
            }
        }
        if(s==1){
            foreach(float z in new[]{1.98f,10.96f}){
                var p=Skin(1,z,-Mathf.PI*.5f);
                Ball(Al,p,V(.041f,.016f,.159f),20);
                foreach(int f in new[]{-1,1})
                    Grid(White,10,6,(u,v)=>p+V(.022f*f*Mathf.Sin(Tau*.5f*u)*(1-.61f*v),
                        -.204f*v,(u-.5f)*.286f*(1-.67f*v)-.089f*v),f<0);
            }
        }
    }

    internal void OriginalHulls()
    {
        if(!original||contactMeshes.Count!=0)return;
        ShortBodyHulls();
        for(int s=-1;s<=1;s+=2){
            ContactHull("Original wing "+s,8,12,(r,i)=>OriginalFoil(s,r==7?14.175f:OriginalSpans[r],
                .5f-.5f*Mathf.Cos(Tau*i/12),i<6?1:-1));
            OriginalCowlHull(s);
            ContactHull("Original stabilizer "+s,8,12,(r,i)=>OriginalPlane(s,.27f+5.215f*r/7,
                .5f-.5f*Mathf.Cos(Tau*i/12),i<6?1:-1));
        }
        ContactHull("Original fin",9,10,(r,i)=>{
            float y=Mathf.Lerp(1.53f,8.09f,r/8f);
            int j=i<5?i:9-i;
            return j==4?OriginalRudder(y,1,i<5?1:-1):OriginalFin(y,j==0?.002f:j==1?.12f:j==2?.46f:1,i<5?1:-1);
        });
    }

    void OriginalDistant(int s)
    {
        foreach(int f in new[]{-1,1}){
            Grid(Al,12,6,(u,v)=>OriginalFoil(s,Mathf.Lerp(1.35f,14.175f,u),v*v,f),s*f<0);
            Grid(Al,7,4,(u,v)=>OriginalPlane(s,.27f+5.215f*u,v,f),s*f<0);
        }
        Grid(Fin,6,12,(u,v)=>OriginalFin(Mathf.Lerp(1.53f,8.09f,v),u*u,s),s<0);
        Grid(Fin,2,8,(u,v)=>OriginalRudder(Mathf.Lerp(1.53f,8.09f,v),u,s),s<0);
        OriginalFinBands(s,10);
        OriginalLowEngine(s);
    }
}
