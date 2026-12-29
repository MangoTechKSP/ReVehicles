using UnityEngine;

internal sealed partial class Jet
{
    // AC A320 2-2-0 fig 004 and 2-3-0 fig 004. Both the lens fairing and
    // the upper and lower fence follow the seventh spar, including torsion.
    internal static Vector3 CeoCap(int s,float u,float t,float face)
    {
        var start=NeoFoil(s,16.29f,t,face);
        float x=16.29f+.716f*u;
        float lead=.82736f-.367f*u-.305f*Mathf.Pow(u,5);
        float trail=-.81f-.207f*u;
        float h=Mathf.Sqrt(t)*(1-t)*.091f;
        return V(s*x,Mathf.Lerp(start.y,.539f+face*h+.028f*t,u),
            Mathf.Lerp(lead,trail,t));
    }

    // Local profile stations from the lower point to the upper cap.
    // The fence has a thickened central shoe and swept, rounded end caps.
    static readonly float[] fenceY={-.045f,-.04f,-.016f,.081f,.234f,.39f,.477f,.54f,.567f,.602f,.822f,.917f,.951f,.955f};
    static readonly float[] fenceLeading={-.811f,-.789f,-.766f,-.697f,-.559f,-.367f,-.143f,.156f,.095f,-.018f,-.643f,-.949f,-1.078f,-1.096f};
    static readonly float[] fenceTrailing={-1.017f,-1.028f,-1.029f,-1.026f,-1.021f,-1.018f,-1.014f,-1.016f,-1.019f,-1.042f,-1.221f,-1.304f,-1.34f,-1.336f};
    static Vector3 FencePoint(int s,float v,float t,float f)
    {
        int last=fenceY.Length-1;
        int i=Mathf.Min(last-1,(int)(v*last));
        float w=v*last-i;
        float At(float[] a)=>Mathf.Lerp(a[i],a[i+1],w);
        float y=At(fenceY);
        float depth=.044f-.029f*Mathf.Abs(y-.47f)*1.84f;
        float curve=2.599f*Mathf.Sqrt(t)*(1-t);
        return V(s*(17.006f+f*curve*depth),y,Mathf.Lerp(At(fenceLeading),At(fenceTrailing),t));
    }

    void CeoFence(int s)
    {
        const int rows=13;
        foreach(int f in new[]{-1,1}){
            Grid(0xc6cfd6,16,18,(u,v)=>CeoCap(s,u,v*v,f),f*s<0);
            Grid(InletMetal,16,5,(u,v)=>CeoCap(s,u,.079f*v*v,f*1.06f),f*s<0);
            Grid(Tip,20,rows,(u,v)=>FencePoint(s,v,u*u,f),s*f<0);
            Grid(StripePaint,4,rows,(u,v)=>FencePoint(s,v,.56f+.094f*u+.117f*v,f*1.054f),s*f<0);
            Grid(Al,4,rows,(u,v)=>FencePoint(s,v,.018f*u*u,f*1.12f),s*f<0);
            Grid(Steel,1,15,(u,v)=>CeoCap(s,.224f+.009f*u,v,f*1.045f),s*f<0);
        }
        foreach(float end in new[]{0f,1f})
            Grid(Tip,18,1,(u,v)=>FencePoint(s,end,u,2*v-1),end==1?s<0:s>0);
        // Smooth port/starboard navigation light fairings under the cap.
        var lamp=CeoCap(s,.662f,.058f,0);
        Ball(Guard,lamp,V(.167f,.062f,.142f),24);
        Ball(s<0?RedLens:GreenLens,lamp+V(s*.013f,0,.04f),V(.145f,.055f,.137f),24);
        Ball(WingStrobe,CeoCap(s,.871f,.092f,0),V(.054f,.041f,.086f),16);
        foreach(float station in new[]{1.48f,4.34f,9.45f,11.35f}){
            var p=FencePoint(s,station/rows,1,0);
            Rod(Al,p+Vector3.forward*.046f,p-Vector3.forward*.024f,.0075f,7);
            Rod(Dark,p-Vector3.forward*.024f,p-Vector3.forward*.159f,.0041f,6);
        }
        for(int i=0;i<4;i++){
            var point=CeoCap(s,.041f+i*.249f,1,0);
            Rod(Al,point+Vector3.forward*.033f,point-Vector3.forward*.031f,.009f,8);
            Rod(Dark,point-Vector3.forward*.031f,point-Vector3.forward*.218f,.004f,6);
        }
    }

    void LowCeo(int s)
    {
        foreach(int face in new[]{-1,1})
            Grid(Al,3,4,(u,v)=>CeoCap(s,u,v,face)+Vector3.forward*NeoWing,s*face<0);
        for(int j=0;j<13;j++){
            Vector3 P(int i,float t)=>FencePoint(s,i/13f,t,0)+Vector3.forward*NeoWing;
            Panel(Tip,P(j,0),P(j,1),P(j+1,1),P(j+1,0),true);
        }
        if(classic){LowIae(s);return;}
        var axis=V(s*5.75f,CeoAxis,8.95f+NeoWing);
        Grid(Cowl,24,4,(u,v)=>axis+CeoRing(u*Tau,-2.59f+3.16f*v,.90f+.155f*Mathf.Sin(2.21f*v),.039f,.022f));
        Grid(InletMetal,24,1,(u,v)=>axis+CeoRing(u*Tau,.57f+.24f*v,1.024f-.082f*v,.03f,.084f*v));
        Grid(InletMetal,24,1,(u,v)=>axis+CeoRing(u*Tau,.81f-.15f*v,.942f-.068f*v,.03f*(1-v),.084f*(1-v)));
        Rod(Dark,axis+V(0,0,.59f),axis+V(0,0,.655f),.881f,22);
        Rod(Steel,axis-V(0,0,4.16f),axis-V(0,0,2.55f),.46f,16);
        Box(Al,axis+V(0,1.025f,-1.944f),V(.38f,1.015f,3.37f));
    }
}
