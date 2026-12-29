using System.Collections.Generic;
using UnityEngine;
using FlapPoint=System.Func<float,float,float,UnityEngine.Vector3>;

internal sealed partial class Jet
{
    // Classic triple-slot thrust gate, NASA CR-4746 §2.1.3 and Boeing
    // 737-300/400/500 MTM 27-51-CC, pp. 24–25. The two triangular corners
    // are hinged to the midflaps, not to the aft flaps or engine fairing.
    // Planform and cam profile are estimates. BL 4.83 m is the engine axis.
    const float FiveGateBL=4.83f,FiveGateHalf=.119f,FiveGateSpan=.296f;
    const float FiveGateStart=.382f,FiveGateElbow=.727f;
    const float FiveArm=.092f;
    struct FiveGateLink
    {
        internal Joint gate;
        internal Vector3 hub,clevis;
        internal float rodSquared,hand;

        // Intersect the bellcrank's horizontal arc with the sphere swept
        // by the fixed-length pushrod. Pick the forward solution on both
        // wings, including during a reversal between flap detents.
        internal Vector3 CrankPin(Vector3 end)
        {
            Vector3 v=end-hub;
            float span=Mathf.Sqrt(v.x*v.x+v.z*v.z);
            float along=(FiveArm*FiveArm+v.sqrMagnitude-rodSquared)/(2*span);
            float across=hand*Mathf.Sqrt(Mathf.Max(0,FiveArm*FiveArm-along*along));
            return hub+V(v.x*along+v.z*across,0,v.z*along-v.x*across)/span;
        }
    }
    List<FiveGateLink> fiveGateLinks;

    static float FiveEdge(float t)
    {
        float u=t<=FiveGateElbow?Mathf.InverseLerp(FiveGateStart,FiveGateElbow,t):
            Mathf.InverseLerp(1,FiveGateElbow,t);
        return FiveGateHalf+FiveGateSpan*u;
    }

    // Fairing stays with the spar. The foreflaps part around the sides of
    // this spine, leaving a narrow exhaust path even with the gates shut.
    void FiveGateFairing(FlapPoint point)
    {
        float h=point(FiveGateBL,0,1).y-point(FiveGateBL,0,0).y;
        Vector3 Shell(float u,float v){
            float sn=Mathf.Sin(Tau*u),cs=Mathf.Cos(Tau*u);
            float t=Mathf.Max(0,v);
            float r=Mathf.Sqrt(1-.998f*(v<0?v*v:t*t*t));
            var p=point(FiveGateBL,t,1);
            return p+V(.102f*r*cs,(h+.046f)*(sn-1)*r+.024f*Mathf.Min(v,0),
                v<0?-.412f*v:-.117f*t);
        }
        Grid(SkinPaint,28,10,(u,v)=>Shell(u,v-1),true);
        Grid(SkinPaint,28,18,Shell,true);
        for(int i=0;i<2;i++){
            float a=i==0?.174f:.697f;
            Grid(Al,28,1,(u,v)=>{
                var p=Shell(u,a+.009f*v);
                return p+V(.0013f*Mathf.Cos(Tau*u),.0013f*Mathf.Sin(Tau*u),0);
            },true);
        }
        Ball(Al,Shell(0,1)-Vector3.right*.00455f,V(.005f,.008f,.007f),10);
    }

    // Trim the actual skins and edge ribs of all three elements. Cutting
    // the aft flap back to the same corner gives the gate a free trailing
    // edge, with no extra surface underneath as the gate opens.
    void FiveGateCut(int s,float l,float r,float from,float to,FlapPoint point)
    {
        for(int side=-1;side<=1;side+=2){
            int hand=s*side;
            float outer=side<0?l:r;
            Vector3 SkinAt(float u,float t,float f)=>
                point(Mathf.Lerp(FiveGateBL+side*FiveEdge(t),outer,u),t,f);
            void Run(float a,float b,int steps){
                foreach(int f in new[]{1,-1})
                    Grid(0xb8c4ce,8,steps,(u,v)=>SkinAt(u,Mathf.Lerp(a,b,v),f),hand*f<0);
                Grid(Steel,steps,1,(u,v)=>SkinAt(0,Mathf.Lerp(a,b,u),2*v-1),hand>0);
            }
            if(from<FiveGateStart&&to>FiveGateStart){
                Run(from,FiveGateStart,3);
                Run(FiveGateStart,to,7);
            }else Run(from,to,7);
            Grid(Steel,8,1,(u,v)=>SkinAt(u,from,2*v-1),hand>0);
            if(to<1)Grid(0x75828c,8,1,(u,v)=>SkinAt(u,to,2*v-1),hand<0);
        }
    }

    void FiveGatePair(int s,Transform main,Vector3 origin,FlapPoint point)
    {
        if(fiveGateLinks==null)fiveGateLinks=new List<FiveGateLink>(4);
        for(int side=-1;side<=1;side+=2){
            int hand=s*side;
            Vector3 Hinge(float t)=>point(FiveGateBL+side*(FiveEdge(t)-.004f),t,1);
            var p=Hinge(FiveGateStart);
            var line=Hinge(FiveGateElbow)-p;
            // Orient the hinge axis consistently from left to right.
            var pivot=Begin("CL exhaust gate",main,p,origin);
            var gate=new Joint(pivot,line*hand,1);
            Vector3 Leaf(float u,float t,float f){
                float w=Mathf.Lerp(FiveGateHalf,FiveEdge(t)-.009f,u);
                return point(FiveGateBL+side*w,t,f);
            }
            void Strip(float a,float b){
                foreach(int f in new[]{1,-1})
                    Grid(f>0?0xb8c4ce:Al,6,8,(u,v)=>Leaf(u,Mathf.Lerp(a,b,v),f),hand*f<0);
                for(int i=0;i<2;i++)
                    Grid(Steel,8,1,(u,v)=>Leaf(i,Mathf.Lerp(a,b,u),2*v-1),i==0?hand>0:hand<0);
            }
            const float nose=.400f,tip=.982f;
            Strip(nose,FiveGateElbow);
            Strip(FiveGateElbow,tip);
            Grid(Steel,6,1,(u,v)=>Leaf(u,nose,2*v-1),hand>0);
            Grid(Steel,6,1,(u,v)=>Leaf(u,tip,2*v-1),hand<0);
            foreach(float f in new[]{.204f,.738f}){
                var h=p+line*f;
                var axis=line.normalized;
                Rod(Steel,h-axis*.036f,h+axis*.036f,.009f,12);
                Rod(InletMetal,h-axis*.013f,h+axis*.013f,.011f,12);
            }
            // Lower clevis tied to the moving gate. The cam end stays in
            // the midflap frame. ClTrackPose batches the four short rods.
            var crank=point(FiveGateBL+side*(FiveEdge(.586f)+.123f),.586f,-1)+Vector3.up*.017f;
            var clevis=Leaf(.39f,.653f,-1);
            Rod(Steel,clevis-Vector3.up*.018f,clevis+Vector3.up*.018f,.009f,10);
            fiveGateLinks.Add(new FiveGateLink{
                gate=gate,hub=crank-origin-Vector3.forward*FiveArm,clevis=clevis-p,
                rodSquared=(crank-clevis).sqrMagnitude,hand=hand
            });
        }
    }

    static float FiveGateAngle(float units)=>30*Mathf.SmoothStep(0,1,Mathf.InverseLerp(25,40,units));
    void FiveGatePose(float units)
    {
        // Cam engagement starts at 25 units. At 40 the gate sits 30 degrees
        // above the midflap, even while that flap is itself angled down.
        float up=FiveGateAngle(units);
        foreach(var link in fiveGateLinks)link.gate.Turn(up);
    }
}
