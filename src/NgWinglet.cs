using UnityEngine;

internal sealed partial class Jet
{
    // Continuous blend into a two-foot tip chord. D6-58325-7 2-14.
    internal static Vector3 NgTip(int s,float u,float t,float face)
    {
        float q=1-u;
        float x=17.19f+.374f*(1-q*q*q*q*q*q)+.2995f*u;
        float dx=2.244f*q*q*q*q*q+.2995f;
        float y=.104f*(x-17.19f)+2.365f*u*u*(1.71f-.71f*u);
        float dy=.104f*dx+2.365f*u*(3.42f-2.13f*u);
        var normal=V(-s*dy,dx,0).normalized;
        var edge=Foil(s,17.19f,t,0);
        float rootThickness=Foil(s,17.19f,t,1).y-edge.y;
        float depth=Mathf.Lerp(rootThickness,.033f*Mathf.Sqrt(t)*(1-t)*2.48f,u);
        float sweep=.269f*(1-q*q*q*q)+1.087f*u*u;
        float taper=Mathf.Lerp(edge.z,Foil(s,17.19f,0,0).z-.61f*t,u);
        return V(s*x,edge.y+y,taper-sweep)+normal*(face*depth);
    }
    void BlendedWinglet(int s,Transform parent,Vector3 last)
    {
        Begin("Blended winglet",parent,last,last);
        foreach(int f in new[]{1,-1}){
            Grid(Tip,32,16,(u,v)=>NgTip(s,u,v*v,f),s*f<0);
            Grid(InletMetal,32,6,(u,v)=>NgTip(s,u,.031f*v*v,f*1.06f),s*f<0);
            Grid(StripePaint,6,12,(u,v)=>NgTip(s,.688f+.047f*u+.09f*v,.035f+.959f*v,f*1.085f),s*f<0);
            Grid(Al,1,14,(u,v)=>NgTip(s,.11f+.006f*u,v*v,f*1.038f),s*f<0);
        }
        Grid(Tip,14,2,(u,v)=>NgTip(s,1,u,2*v-1),s<0);
        var p=NgTip(s,.054f,.044f,0);
        Ball(Guard,p,V(.093f,.058f,.139f),20);
        Ball(s<0?RedLens:GreenLens,p+V(s*.025f,.008f,.072f),V(.074f,.051f,.087f),20);
        for(int j=0;j<3;j++){
            var pin=NgTip(s,.721f+j*.119f,1,0);
            Rod(Al,pin+Vector3.forward*.016f,pin-Vector3.forward*.055f,.008f,8);
            Rod(Guard,pin-Vector3.forward*.055f,pin-Vector3.forward*.208f,.0048f,7);
        }
    }

    void LowNg(int s)
    {
        var shift=Vector3.forward*WingShift;
        for(int j=0;j<6;j++){
            Vector3 P(int i,float t)=>(plainNg?SevenTipPoint(s,i/6f,t,0):NgTip(s,i/6f,t,0))+shift;
            Panel(plainNg?Al:Tip,P(j,0),P(j+1,0),P(j+1,1),P(j,1),true);
        }
        var engine=V(s*NgEngineX,NgMountY,NgEngineZ)+shift;
        Grid(Cowl,22,1,(u,v)=>engine+NgSection(Tau*u,.86f+.218f*v,-1.366f+2.53f*v,.012f+.154f*v));
        Grid(InletMetal,22,1,(u,v)=>engine+NgSection(Tau*u,1.078f-.16f*v,1.164f+.306f*v,.166f-.09f*v));
        Grid(InletMetal,22,1,(u,v)=>engine+NgSection(Tau*u,.918f-.134f*v,1.47f-.138f*v,.076f*(1-v)));
        Rod(Dark,engine+V(0,0,1.3f),engine+V(0,0,1.332f),.784f,20);
        Rod(Steel,engine-V(0,0,2.4f),engine-V(0,0,1.29f),.504f,12);
        Box(Al,engine+V(0,.865f,-1.05f),V(.39f,1.08f,2.8f));
    }
}
