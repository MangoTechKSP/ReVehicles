using UnityEngine;

internal sealed partial class Jet
{
    // Airbus A321 AC 7-2-0 XLR WV100. Unloaded 30x8.8R15 and 1270x455R22
    // tyres, paired at 500/927 mm. The uplock and panel kinematics below
    // are fitted to the visual wheel envelope, not maintenance rigging data.
    internal const float XlrUplock=80.2f;
    static float XlrHalfWidth(bool nose)=>nose?.11176f:.2275f;

    void XlrLegPose(int side,float travel)
    {
        // A saved flight or editor preview can begin gear-up, without a
        // preceding contact reset. The wheels only fit at airborne stroke.
        if(travel>=1)return;
        int index=side+1;
        axles[index].localPosition=neutral[index]-Vector3.up*.2f;
        axles[index].localRotation=Quaternion.identity;
        LinkPose(index);
    }

    void XlrLegPanel(int s,Vector3 p,bool lower)
    {
        // Inverse of the stowed trunnion rotation. Place the lower shingle
        // on the sliding axle. It rides over the fixed panel as the damper
        // compresses, leaving the enlarged tyre shoulder clear.
        float ca=Mathf.Cos(XlrUplock*Mathf.Deg2Rad),sa=Mathf.Sin(XlrUplock*Mathf.Deg2Rad);
        Vector3 Skin(float u,float v,float inset=0){
            float edge=2*u-1;
            float t=lower?Mathf.Lerp(.652f,1,v):.688f*v;
            float dx=Mathf.Lerp(.299f,-1.402f,t);
            float dy=-.259f-.567f*t-.014f*(1-edge*edge);
            float shift=lower?.028f:0;
            return p+V(s*(dx*ca-dy*sa+shift-inset),dx*sa+dy*ca+(lower?.2f:0),edge*.476f);
        }
        Grid(0xbec9cf,16,12,(u,v)=>Skin(u,v),s<0);
        Grid(0x818e99,16,12,(u,v)=>Skin(u,v,.016f),s>0);
        foreach(int edge in new[]{0,1}){
            Grid(Al,12,1,(u,v)=>Skin(edge,u,.016f*v),(s<0)^(edge==1));
            Grid(Steel,16,1,(u,v)=>Skin(u,edge,.016f*v),(s>0)^(edge==1));
            float a=edge==0?.045f:.955f;
            int count=lower?5:10;
            for(int n=0;n<count;n++){
                var q=Skin(a,(n+.5f)/count);
                Rod(Pin,q,q+Vector3.right*(s*.004f),.006f,8);
            }
        }
        foreach(float v in lower?new[]{.64f}:new[]{.188f,.761f}){
            Grid(Al,16,6,(u,t)=>Skin(.054f+.892f*u,v+(t-.5f)*.068f,.016f+.024f*Mathf.Sin(t*Mathf.PI)),s>0);
            for(int j=-1;j<=1;j+=2){
                var head=Skin(.5f+j*.318f,v,.034f);
                var foot=V(p.x+s*(lower?.088f:.144f),head.y,p.z+j*.046f);
                Rod(StrutPaint,head,foot,.021f,12);
                Rod(Pin,head,foot+V(0,.086f,0),.012f,9);
                Rod(Al,head-Vector3.up*.021f,head+Vector3.up*.021f,.026f,12);
            }
        }
        if(lower)return;
        var hatch=Skin(.56f,.41f);
        Rod(Steel,hatch,hatch+Vector3.right*(s*.005f),.056f,24);
        Rod(Al,hatch+Vector3.right*(s*.005f),hatch+Vector3.right*(s*.008f),.052f,24);
    }

    void XlrBrake(int side,Vector3 hub)
    {
        // The heat shield, piston housing and hydraulic feed are fixed to
        // the axle. Only the rim and tyres below rotate with wheel speed.
        Vector3 Ax(float d)=>hub+Vector3.right*(side*d);
        Rod(Steel,Ax(.127f),Ax(.157f),.185f,28);
        Rod(Hydraulic,Ax(.157f),Ax(.265f),.221f,36);
        for(int n=0;n<6;n++){
            float start=.159f+.017f*n;
            Rod(0x48474a,Ax(start),Ax(start+.011f),.229f,36);
        }
        Rod(0x777679,Ax(.251f),Ax(.269f),.245f,40);
        for(int k=0;k<8;k++){
            float a=(k+.5f)*Tau/8;
            var d=V(0,.155f*Mathf.Cos(a),.155f*Mathf.Sin(a));
            Rod(Pin,Ax(.135f)+d,Ax(.16f)+d,.032f,12);
            Rod(Steel,Ax(.129f)+d,Ax(.14f)+d,.014f,6);
        }
        var feed=Ax(.163f)+V(0,.196f,.028f);
        Box(Pin,feed,V(.057f,.043f,.089f));
        Hose(Hydraulic,feed,Ax(.118f)+V(0,.289f,.143f),Ax(.123f)+V(0,.26f,.177f),
            Ax(.075f)+V(0,.207f,.051f),.009f);
    }

    void XlrRim(bool nose,int side,Vector3 c,float r,float width)
    {
        float rim=nose?.1905f:.2794f;
        Vector3 Ax(float h)=>c+Vector3.right*(side*h*width);
        Vector3 Face(float a,float d,float h)=>Ax(h)+V(0,Mathf.Cos(a)*d*rim,Mathf.Sin(a)*d*rim);
        void Bevel(int color,float h,float h2,float d,float d2){
            Grid(color,48,1,(u,v)=>Face(Tau*u,Mathf.Lerp(d,d2,v),Mathf.Lerp(h,h2,v)),side<0);
        }
        Rod(Pin,Ax(-.823f),Ax(.653f),rim*1.012f,44);
        Rod(0x53606b,Ax(.651f),Ax(.678f),rim*.916f,44);
        Rod(StrutPaint,Ax(.675f),Ax(.701f),rim*.845f,44);
        Bevel(StrutPaint,.632f,.883f,1.012f,1.066f);
        Bevel(Al,.883f,.923f,1.066f,1.007f);
        Bevel(Pin,.923f,.686f,1.007f,.832f);
        Bevel(StrutPaint,.699f,.886f,.53f,.381f);
        Bevel(Al,.886f,.886f,.381f,.281f);
        Rod(StrutPaint,Ax(.811f),Ax(.981f),rim*.29f,32);
        Rod(Al,Ax(.981f),Ax(1.012f),rim*.207f,24);
        int count=nose?8:10;
        for(int k=0;k<count;k++){
            float a=k*Tau/count,b=a+Mathf.PI/count;
            Rod(Pin,Face(a,.607f,.699f),Face(a,.607f,.781f),rim*.068f,10);
            Rod(Steel,Face(a,.607f,.781f),Face(a,.607f,.834f),rim*.051f,6);
            Rod(0x495661,Face(b,.682f,.699f),Face(b,.682f,.708f),rim*.107f,16);
            Rod(Guard,Face(b,.682f,.708f),Face(b,.682f,.711f),rim*.084f,14);
        }
        Rod(Hydraulic,Face(0,.761f,.70f),Face(0,.761f,.939f),.006f,8);
        Rod(Al,Face(0,.761f,.939f),Face(0,.761f,.962f),.007f,8);
        // Raised scuff ribs and balance mark on the spinning sidewall.
        foreach(float radius in new[]{.781f,.802f})
            Grid(TyreWall,56,4,(u,v)=>Face(Tau*u,(radius+.009f*v)*r/rim,
                .998f+.008f*Mathf.Sin(v*Mathf.PI)),side>0);
        Rod(0xb13b2b,Face(0,.748f*r/rim,.991f),Face(0,.748f*r/rim,1.005f),.009f,10);
    }
}
