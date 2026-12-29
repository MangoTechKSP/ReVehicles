using UnityEngine;

internal sealed partial class Jet
{
    // Standard tip. The cap shares the moving spar and ends at BL 17.16 m.
    const float SevenTipRoot=16.91f;
    internal static Vector3 SevenTipPoint(int side,float u,float t,float face)
    {
        float x=Mathf.Lerp(SevenTipRoot,JetModel.SevenSpan*.5f,u);
        var core=Foil(side,x,t,0);
        float roll=Mathf.Sqrt(Mathf.Max(0,1-u*u));
        core.z+=(1-roll)*Mathf.Lerp(-.168f,.076f,t);
        core.y+=roll*(Foil(side,x,t,face).y-Foil(side,x,t,0).y);
        return core;
    }

    void PlainTip(int s,Transform parent,Vector3 last)
    {
        Begin("Plain tip",parent,last,last);
        foreach(int face in new[]{1,-1}){
            Grid(Al,32,16,(u,v)=>SevenTipPoint(s,Mathf.Sin(u*Mathf.PI*.5f),v*v,face),s*face<0);
            Grid(InletMetal,12,5,(u,v)=>SevenTipPoint(s,u,.038f*v*v,face*1.03f),s*face<0);
            Grid(Steel,1,20,(u,v)=>SevenTipPoint(s,.062f+.025f*u,v*v,1.016f*face),s*face<0);
            for(int i=0;i<11;i++){
                var p=SevenTipPoint(s,.15f,.099f+i*.081f,face);
                Rod(Pin,p,p+Vector3.up*(face*.002f),.005f,8);
            }
        }
        var lens=SevenTipPoint(s,.56f,.036f,0);
        Ball(Guard,lens,V(.096f,.06f,.154f),24);
        Ball(s<0?RedLens:GreenLens,lens+V(.016f*s,.004f,.063f),V(.087f,.054f,.105f),24);
        Ball(WingStrobe,lens+V(.067f*s,.002f,-.082f),V(.04f,.042f,.056f),16);
        foreach(float u in new[]{.22f,.81f}){
            var pin=SevenTipPoint(s,u,1,0);
            Rod(Al,pin+Vector3.forward*.023f,pin-Vector3.forward*.067f,.008f,10);
            Rod(Guard,pin-Vector3.forward*.067f,pin-Vector3.forward*.235f,.004f,8);
        }
    }
}
