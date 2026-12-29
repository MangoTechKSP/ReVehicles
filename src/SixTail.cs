using UnityEngine;

internal sealed partial class Jet
{
    // D6-58325-7 Rev C, 2.2.1 and 2.3.1. Positions are absolute, in the
    // -600 body frame. The span and swept tips come from the plan view.
    // Section thickness and hinge stations are fitted to the outline.
    const float SixFinTop=9.37f,SixTailTip=7.175f,SixTailRoot=.235f;
    const float SixRudderLow=1.815f,SixRudderHigh=9.14f;
    const float SixInboard=1.012f,SixOutboard=6.66f;
    static float SixTrailing(float y)=>-7.93f-.208f*(y-1.8f);
    static Vector3 SixHinge(float y)=>V(0,y,-6.44f-.343f*(y-1.8f));
    static readonly Vector3 SixRudderAxis=SixHinge(SixRudderHigh)-SixHinge(SixRudderLow);
    static float SixNoseRadius(float y)=>Mathf.Lerp(.117f,.021f,Mathf.InverseLerp(1.8f,9.22f,y));
    static float SixFinLead(float y)
    {
        // Smooth intersection of dorsal extension and swept leading edge.
        // The upper fillet rolls into a short, nearly flat dielectric cap.
        float strake=.17f-2.665f*(y-1.94f),blade=-2.87f-.733f*(y-1.94f);
        float d=strake-blade;
        float cap=1-Mathf.Sqrt(1-Mathf.InverseLerp(9.06f,SixFinTop,y));
        float lead=.5f*(strake+blade+Mathf.Sqrt(d*d+.11f))-.49f*cap*cap;
        // Stop the buried end aft of the galley until above the ceiling.
        return Mathf.Min(lead,Mathf.Lerp(-4.12f,.26f,Mathf.InverseLerp(1.65f,1.91f,y)));
    }
    static Vector3 SixFin(float y,float t,float face)
    {
        float z=SixFinLead(y),h=SixHinge(y).z;
        float radius=Mathf.Lerp(.287f,.028f,Mathf.InverseLerp(1.70f,SixFinTop,y));
        float x=radius*Mathf.Sqrt(t)*(1-t)*2.598f+(SixNoseRadius(y)+.010f)*t*t;
        return V(face*x,y,Mathf.Lerp(z,h,t));
    }
    static Vector3 SixRudder(float y,float t,float face,float gap=0)
    {
        var h=SixHinge(y);
        float w=Mathf.Lerp(SixNoseRadius(y)+gap,.003f,t)*(1+.19f*t);
        return V(face*w,y,Mathf.Lerp(h.z,SixTrailing(y),t));
    }
    static float SixPlaneLead(float x)
    {
        float t=Mathf.InverseLerp(6.31f,SixTailTip,x),arc=1-Mathf.Sqrt(1-t);
        return Mathf.Min(-3.96f,-4.486f-.706f*(x-1.276f)-.931f*(.75f*t*t+.25f*arc*arc));
    }
    static float SixPlaneTrail(float x)=>-10.18f+.319f*(SixTailTip-x);
    static float SixPlaneHinge(float x)=>
        1-(.415f+.097f*(SixTailTip-x))/(SixPlaneLead(x)-SixPlaneTrail(x));
    static Vector3 SixPlane(int s,float x,float t,float face)
    {
        float z=SixPlaneLead(x),chord=z-SixPlaneTrail(x);
        float h=.051f*chord*Mathf.Sqrt(t)*(1-t)*2.598f+.003f*t;
        return V(s*x,1.284f+.142f*x+face*h,z-t*chord);
    }

    // Close a semicircular control nose without collapsed quads at its axis.
    void SixEndPlate(Vector3 center,int steps,System.Func<float,Vector3> rim,bool reverse)
    {
        var faces=Indices(Steel);
        int start=vertices.Count;
        vertices.Add(center-offset);
        for(int i=0;i<=steps;i++){
            vertices.Add(rim((float)i/steps)-offset);
            if(i==0)continue;
            faces.Add(start);faces.Add(start+i+(reverse?1:0));faces.Add(start+i+(reverse?0:1));
        }
    }

    // ATA 23-60. A bonded foot, ferrule, resistive rod and discharge tip.
    // Place the trailing wicks on the moving skins, the tip wicks on the caps.
    void SixWick(Vector3 p,Vector3 direction)
    {
        var n=direction.normalized;
        Rod(Al,p-n*.064f,p+n*.011f,.011f,10);
        Rod(Steel,p+n*.011f,p+n*.038f,.008f,8);
        Rod(Guard,p+n*.038f,p+n*.169f,.0042f,8);
        Rod(Pin,p+n*.169f,p+n*.190f,.0034f,6);
    }
    void SixTail(int s)
    {
        Begin("NG-600 fin skin "+s,root,Vector3.zero);
        void SkinRun(float lo,float hi,int steps){
            Grid(Fin,20,steps,(u,v)=>SixFin(Mathf.Lerp(lo,hi,v),u*u,s),s<0);
            Grid(InletMetal,5,steps,(u,v)=>SixFin(Mathf.Lerp(lo,hi,v),.022f*u*u,s*1.025f),s<0);
        }
        SkinRun(1.34f,3.74f,22);
        SkinRun(3.74f,9.06f,20);
        SkinRun(9.06f,SixFinTop,12);
        SixFinMarkings(s,36);
        // A fixed cap above the rudder and a short fixed heel below it.
        void Cap(float low,float high,bool top){
            Grid(Fin,8,4,(u,v)=>SixRudder(Mathf.Lerp(low,high,v),u,s,.010f),s<0);
            if(s<0)return;
            foreach(float y in new[]{low,high})
                Grid(Fin,8,1,(u,v)=>SixRudder(y,u,2*v-1,.010f),y==high);
            Grid(Fin,2,4,(u,v)=>SixRudder(Mathf.Lerp(low,high,v),1,2*u-1,.010f),true);
            if(top)Grid(Fin,20,2,(u,v)=>SixFin(high,u*u,2*v-1),true);
        }
        Cap(1.34f,1.765f,false);
        Cap(9.197f,SixFinTop,true);
        Grid(Steel,20,1,(u,v)=>SixFin(9.195f+.008f*v,u*u,s)+V(.002f*s,0,0),s<0);
        // Two maintenance panels, parameterized on the cambered fin skin.
        foreach(float y in new[]{3.69f,6.92f}){
            Grid(Al,32,1,(u,v)=>{
                float a=Tau*u,c=Mathf.Cos(a),d=Mathf.Sin(a);
                return SixFin(y+(.115f+.008f*v)*Mathf.Sign(d)*Mathf.Pow(Mathf.Abs(d),.57f),
                    .839f+(.053f+.003f*v)*Mathf.Sign(c)*Mathf.Pow(Mathf.Abs(c),.57f),s)+V(.003f*s,0,0);
            },s>0);
        }
        if(s>0)SixMovingRudder();
        SweptStabilizer(s);
    }
    void SixFinMarkings(int s,int steps)
    {
        for(int layer=0;layer<2;layer++)
            Grid(layer==0?StripePaint:White,steps>12?5:1,steps,(u,v)=>{
                float y=1.93f+7.17f*v;
                float t=.37f-.21f*v+(layer==0?.156f*u:.192f+.049f*u);
                return SixFin(y,t,s)+V((steps>12?.005f:.019f)*s,0,0);
            },s<0);
    }
    void SixMovingRudder()
    {
        Vector3 Cove(float u,float v,float gap){
            float a=(u-.5f)*Mathf.PI,y=Mathf.Lerp(SixRudderLow,SixRudderHigh,v);
            return SixHinge(y)+V(Mathf.Sin(a),0,1.06f*Mathf.Cos(a))*(SixNoseRadius(y)+gap);
        }
        Grid(Rubber,14,20,(u,v)=>Cove(u,v,.010f),true);
        SixWick(SixRudder(9.265f,1,0),V(0,.14f,-1));
        var hinge=SixHinge(SixRudderLow);
        rudder=Begin("Rudder",root,hinge);
        Grid(Steel,14,20,(u,v)=>Cove(u,v,0));
        SixEndPlate(hinge,14,u=>Cove(u,0,0),true);
        SixEndPlate(SixHinge(SixRudderHigh),14,u=>Cove(u,1,0),false);
        foreach(int f in new[]{-1,1})
            Grid(Fin,9,26,(u,v)=>SixRudder(Mathf.Lerp(SixRudderLow,SixRudderHigh,v),u,f),f<0);
        foreach(float y in new[]{SixRudderLow,SixRudderHigh})
            Grid(Fin,9,1,(u,v)=>SixRudder(y,u,2*v-1),y==SixRudderHigh);
        Grid(Fin,1,18,(u,v)=>SixRudder(Mathf.Lerp(SixRudderLow,SixRudderHigh,v),1,2*u-1),true);
        for(int i=0;i<9;i++){
            float y=Mathf.Lerp(2.062f,8.938f,i/8f);
            var p=SixHinge(y);
            var d=SixRudderAxis.normalized*.031f;
            Rod(Steel,p-d,p+d,SixNoseRadius(y)+.004f,14);
        }
        foreach(float y in new[]{7.42f,8.14f,8.86f})SixWick(SixRudder(y,1,0),Vector3.back);
    }

    void SweptStabilizer(int s)
    {
        Begin((original?"Original stabilizer ":"NG-600 stabilizer ")+s,root,Vector3.zero);
        // Use the same rolled hinge construction on the two short bodies,
        // with separate chord, dihedral, hinge and tip station definitions.
        float inner=original?.944f:.912f,outer=original?5.19f:6.721f;
        float tip=original?5.485f:SixTailTip;
        float inboard=original?1.036f:SixInboard,outboard=original?5.128f:SixOutboard;
        float Hinge(float x)=>original?OriginalPlaneHinge(x):SixPlaneHinge(x);
        Vector3 Plane(int side,float x,float t,float f)=>original?OriginalPlane(side,x,t,f):SixPlane(side,x,t,f);
        Vector3 Pivot(int side,float x)=>Plane(side,x,Hinge(x),0);
        void Fixed(float l,float r,int n,bool full){
            foreach(int f in new[]{-1,1}){
                Grid(0xbcc7d1,n,19,(u,v)=>{
                    float x=Mathf.Lerp(l,r,u);
                    return Plane(s,x,(full?1:Hinge(x))*v*v,f);
                },s*f<0);
                Grid(InletMetal,n,7,(u,v)=>Plane(s,Mathf.Lerp(l,r,u),.067f*v*v,1.018f*f),s*f<0);
            }
        }
        Fixed(SixTailRoot,inner,5,true);
        Fixed(inner,outer,26,false);
        Fixed(outer,tip,14,true);
        foreach(float x in new[]{inner,outer,tip})
            Grid(Al,18,2,(u,v)=>Plane(s,x,Mathf.Lerp(x==tip?0:Hinge(x),1,u),2*v-1),
                x==outer?s>0:s<0);
        // The pivot follows the swept, dihedral rear spar. Leave a circular
        // cove around the leading edge instead of overlapping flat plates.
        Vector3 Cove(float x,float v,float gap){
            float a=(v-.5f)*Mathf.PI;
            var p=Pivot(s,x);
            float r=Plane(s,x,Hinge(x),1).y-p.y;
            return p+V(0,Mathf.Sin(a),1.095f*Mathf.Cos(a))*(r+gap);
        }
        Grid(Rubber,24,12,(u,v)=>Cove(Mathf.Lerp(inner,outer,u),v,0),s>0);
        SixWick(Plane(s,tip-.02f,.66f,0),V(s*.040f,.04f,-1));
        foreach(float x in original?new[]{1.38f,2.49f,3.64f,4.74f}:new[]{1.632f,3.04f,4.655f,6.105f}){
            var p=Plane(s,x,Hinge(x),-1);
            Ball(Al,p+V(0,.006f,.055f),V(.052f,.041f,.178f),12);
            Rod(Pin,p-V(.058f,0,0),p+V(.058f,0,0),.015f,8);
        }
        var h=Pivot(s,inboard);
        var axis=(Pivot(s,outboard)-h)*s;
        elevators.Add(new Joint(Begin("Elevator",root,h),axis,1));
        Vector3 Elevator(float x,float t,float f){
            var p=Plane(s,x,Mathf.Lerp(Hinge(x),1,t),f);
            p.y-=f*.011f*(1-t)*(1-t);
            return p;
        }
        Grid(Steel,24,12,(u,v)=>Cove(Mathf.Lerp(inboard,outboard,u),v,-.011f),s<0);
        SixEndPlate(h,12,v=>Cove(inboard,v,-.011f),s<0);
        SixEndPlate(Pivot(s,outboard),12,v=>Cove(outboard,v,-.011f),s>0);
        foreach(int f in new[]{-1,1})
            Grid(Al,24,9,(u,v)=>Elevator(Mathf.Lerp(inboard,outboard,u),v,f),s*f<0);
        foreach(float x in new[]{inboard,outboard})
            Grid(Steel,9,1,(u,v)=>Elevator(x,u,2*v-1),x==inboard?s>0:s<0);
        Grid(Al,24,1,(u,v)=>Elevator(Mathf.Lerp(inboard,outboard,u),1,2*v-1),s>0);
        // One recessed balance-tab outline and its four hinge barrels.
        float tabStart=original?1.53f:1.94f,tabEnd=original?4.43f:5.52f;
        foreach(int f in new[]{-1,1}){
            Grid(Steel,16,1,(u,v)=>Elevator(Mathf.Lerp(tabStart,tabEnd,u),.694f+.014f*v,f)+V(0,.002f*f,0),s*f<0);
            foreach(float x in new[]{tabStart,tabEnd})
                Grid(Steel,1,4,(u,v)=>Elevator(x+.008f*u,.699f+.301f*v,f)+V(0,.002f*f,0),s*f<0);
        }
        for(int i=0;i<4;i++){
            float x=Mathf.Lerp(tabStart+.146f,tabEnd-.146f,i/3f);
            Rod(Al,Elevator(x-.058f,.70f,-1),Elevator(x+.058f,.70f,-1),.013f,10);
        }
        foreach(float x in original?new[]{4.41f,4.735f}:new[]{5.81f,6.418f})SixWick(Elevator(x,1,0),Vector3.back);
    }

    void SixDistantTail(int s)
    {
        foreach(int f in new[]{-1,1})
            Grid(Al,8,5,(u,v)=>SixPlane(s,Mathf.Lerp(SixTailRoot,SixTailTip,u),v*v,f),s*f<0);
        Grid(Fin,7,16,(u,v)=>SixFin(Mathf.Lerp(1.34f,SixFinTop,v),u*u,s),s<0);
        Grid(Fin,2,5,(u,v)=>SixRudder(Mathf.Lerp(1.34f,SixFinTop,v),u,s,.010f),s<0);
        SixFinMarkings(s,10);
    }
    void SixTailHulls()
    {
        // Neutral, immutable proxies. No collider cooking during deflection.
        float[] span={SixTailRoot,1.28f,3.56f,5.97f,6.31f,6.69f,7.01f,SixTailTip};
        for(int s=-1;s<=1;s+=2)
            ContactHull("Tailplane hull "+s,span.Length,12,(r,i)=>
                SixPlane(s,span[r],.5f-.5f*Mathf.Cos(Tau*i/12),i<6?1:-1));
        float[] height={1.34f,1.94f,2.76f,3.18f,3.55f,5.5f,7.1f,9.06f,9.29f,SixFinTop};
        ContactHull("Fin hull",height.Length,10,(r,i)=>{
            float y=height[r];
            int j=i<5?i:9-i;
            if(j==4)return SixRudder(y,1,i<5?1:-1);
            float t=j==0?.001f:j==1?.10f:j==2?.4f:1;
            var p=SixFin(y,t,i<5?1:-1);
            // A convex hull containing the dorsal fillet would bridge the
            // concave knee with nearly two metres of empty collision volume.
            float blade=Mathf.Min(SixFinLead(y),-2.87f-.733f*(y-1.94f));
            p.z=Mathf.Lerp(blade,SixHinge(y).z,t);
            return p;
        });
    }
}
