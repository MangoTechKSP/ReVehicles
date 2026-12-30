using UnityEngine;

internal sealed partial class Jet
{
    // Airbus A321XLR Development and Flight Test, slide 13. Only the inner
    // element changes to a reprofiled single slot. The two mesh spans below
    // are one inboard flap divided at a wing flex station. Both must rotate
    // on the same line despite the change in chord behind the wheel well.
    // Intermediate ordinates and the track linkage are visual estimates.
    static float XlrEdge(float x)
    {
        float lead=6.06f-.512f*(x-6.07f);
        float cove=Mathf.SmoothStep(2.568f,2.13f+.238f*(lead-2.13f),
            Mathf.InverseLerp(4.31f,5.48f,x));
        return (lead-cove)/(lead-2.13f);
    }

    static Vector3 XlrHinge(int s,float x)=>V(s*x,-.924f+.106f*(x-1.93f),3.132f);

    static Vector3 XlrProfile(int s,float x,float t,float face)
    {
        float edge=XlrEdge(x);
        var p=NeoFoil(s,x,Mathf.Lerp(edge,1,t),face);
        // Preserve the exact cove and trailing edge while rounding the
        // shoulders and giving the pressure surface a flatter aft run.
        float chord=(1-edge)*(3.93f-.512f*(x-6.07f));
        p.y+=chord*t*(1-t)*(.037f*(1-t)+.018f*face);
        return p;
    }

    void XlrInboardDetail(int s,int span,float left,float right)
    {
        Vector3 Skin(float x,float t)=>XlrProfile(s,x,t,-1)-Vector3.up*.002f;
        // Flush inspection discs, fastener rows and the trailing edge strip
        // follow the profile instead of projecting through the thin skin.
        Grid(0x84949e,20,1,(u,v)=>Skin(Mathf.Lerp(left,right,u),.915f+.014f*v),s>0);
        for(int n=0;n<3;n++){
            float station=Mathf.Lerp(left,right,(n+.5f)/3);
            if(span==1&&n==0)continue;
            Vector3 Cap(float u,float v){
                float theta=Tau*u;
                return Skin(station+.069f*v*Mathf.Cos(theta),.33f+.114f*v*Mathf.Sin(theta));
            }
            Grid(0x687680,24,1,(u,v)=>Cap(u,.938f+.062f*v),s<0);
            Grid(0xb1bec8,24,1,(u,v)=>Cap(u,.928f*v),s<0);
            for(int k=0;k<6;k++){
                var p=Cap(k/6f,.77f);
                Rod(Pin,p,p-Vector3.up*.0017f,.0041f,6);
            }
        }
    }

    sealed class XlrTrack
    {
        internal Transform flap,barrel,rod;
        internal Vector3 fixedPin,lug;
    }
    XlrTrack[] xlrTracks;

    void XlrInboardTrack(int s,Transform spar,Vector3 origin,Transform flight,Vector3 pivot)
    {
        const float x=4.87f;
        if(xlrTracks==null)xlrTracks=new XlrTrack[2];
        var a=NeoFoil(s,x,.66f,-1)-Vector3.up*.082f;
        var b=XlrProfile(s,x,.60f,-1)-Vector3.up*.129f;
        var track=xlrTracks[s<0?0:1]=new XlrTrack{flap=flight,fixedPin=a-origin,lug=b-pivot};
        // Two open half shells. Their gap exposes the moving carriage and
        // piston at high deflection, while the front shoe stays on the spar.
        void Shell(Vector3 p,bool aft){
            Vector3 Surface(float u,float v){
                float section=aft?Mathf.Lerp(.0001f,.694f,v):Mathf.Lerp(.707f,.9999f,v);
                float r=.155f*Mathf.Pow(Mathf.Sin(section*Mathf.PI),.68f)*(.66f+.61f*section);
                float angle=Mathf.Lerp(.80f*Mathf.PI,2.20f*Mathf.PI,u);
                return p+V(r*Mathf.Cos(angle),r*1.2f*Mathf.Sin(angle)-.031f*(1-section),
                    -1.395f+2.768f*section);
            }
            Grid(White,24,24,Surface);
            Grid(0x52616c,24,2,(u,v)=>Vector3.Lerp(Surface(u,aft?1:0),
                p+V(0,0,aft?.526f:.562f),v),!aft);
            foreach(int edge in new[]{0,1})
                Grid(Steel,22,1,(u,v)=>Surface(edge,u)+Vector3.up*(v*.029f),edge==0);
        }
        Shell(b,true);
        for(int j=-1;j<=1;j+=2){
            var cheek=b+Vector3.right*(j*.081f);
            Rod(Al,cheek,cheek+V(0,.14f,.044f),.026f,10);
            Rod(Pin,cheek,cheek+Vector3.right*(j*.026f),.035f,16);
        }
        Rod(Steel,b-Vector3.right*.102f,b+Vector3.right*.102f,.024f,16);
        Begin("XLR fixed track",spar,origin,origin);
        Shell(b,false);
        Ball(White,a+V(0,.043f,-.228f),V(.127f,.117f,.45f),18);
        Rod(Steel,a-Vector3.right*.107f,a+Vector3.right*.107f,.046f,16);
        for(int j=-1;j<=1;j+=2){
            var foot=a+Vector3.right*(j*.088f);
            Rod(Al,foot,foot+V(j*.032f,.126f,-.167f),.031f,12);
        }
        track.barrel=Begin("XLR fixed barrel",spar,Vector3.zero);
        Rod(Hydraulic,Vector3.zero,Vector3.forward*.964f,.048f,16);
        foreach(float p in new[]{.042f,.247f,.890f,.942f})
            Rod(Al,Vector3.forward*p,Vector3.forward*(p+.026f),.055f,16);
        track.rod=Begin("XLR carriage rod",spar,Vector3.zero);
        Rod(Steel,Vector3.zero,Vector3.back*.962f,.026f,14);
        Ball(Al,Vector3.zero,V(.053f,.046f,.061f),12);
        XlrAlignTrack(track);
    }

    static void XlrAlignTrack(XlrTrack t)
    {
        // Both ends are expressed in the flexing spar's own frame.
        var end=t.flap.localPosition+t.flap.localRotation*t.lug;
        var q=Quaternion.LookRotation(end-t.fixedPin,Vector3.up);
        t.barrel.localPosition=t.fixedPin;
        t.rod.localPosition=end;
        t.barrel.localRotation=t.rod.localRotation=q;
    }

    void XlrTrackPose()
    {
        if(xlrTracks==null)return;
        for(int i=0;i<xlrTracks.Length;i++)
            if(xlrTracks[i]!=null)XlrAlignTrack(xlrTracks[i]);
    }
}
