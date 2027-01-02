using UnityEngine;

internal sealed partial class Jet
{
    // Local metres aft of the nose. Fit each half-breadth, keel and crown
    // separately. The leading sqrt term rounds the pole. Value and tangent
    // agree with the adjoining Hermite loft at the selected parting station.
    static float Dome(float[,] sections,float d,int channel,int join,float fullness)
    {
        float length=sections[join,0];
        float u=Mathf.Clamp01(d/length);
        float origin=sections[0,channel],end=sections[join,channel];
        float span=end-origin;
        float slope=length*(sections[join+1,channel]-sections[join-1,channel])/
            (sections[join+1,0]-sections[join-1,0]);
        float a=span*fullness;
        float c=slope-span+.5f*a;
        return origin+a*Mathf.Sqrt(u)+(span-a-c)*u+c*u*u;
    }

    // The leading rings use a squared parameter. This retains the shoulder
    // stations and devotes extra samples to the high-curvature nose cap.
    static float NoseSample(float a,float b,float u)=>Mathf.Lerp(a,b,a==0?u*u:u);

    float ForwardProfile(float d,int channel)
    {
        if(a388)return Shell388(d,channel);
        if(a333)return Section333(d,channel);
        if(b777)return BodyProfile777(d,channel);
        if(dreamliner)return Section789(d,channel);
        if(b767)return BodyProfile763(d,channel);
        if(sevenFiftySeven)return Body757Value(d,channel);
        var j=new JumboSection(d);
        return channel==1?j.r:channel==2?j.c:channel==3?j.low:j.top;
    }

    Vector3 ForwardSkin(int side,float d,float y,float inset)
    {
        if(a388)return Skin388(side,d,y,inset);
        if(a333)return Skin333(side,d,y,inset);
        if(b777)return BodySkin777(side,d,y,inset);
        if(dreamliner)return Skin789(side,d,y,inset);
        if(b767)return Skin763(side,d,y,inset);
        if(sevenFiftySeven)return Skin757(side,d,y,inset);
        return JumboSide(side,d,y,inset);
    }

    Vector3 DomePoint(int side,float d,float angle,float lift=0)
    {
        float fraction=Mathf.Sin(angle);
        float level=Mathf.Lerp(ForwardProfile(d,2),ForwardProfile(d,fraction<0?3:4),Mathf.Abs(fraction));
        var p=ForwardSkin(side,d,level,0);
        return p+V(side*Mathf.Cos(angle),fraction,.37f).normalized*lift;
    }

    // Match shading across the 747, 757 and 767's separate paint bands.
    Vector3 ForebodyNormal(int side,float d,Vector3 p)
    {
        if(d>5)return p;
        if(d<.0003f){flatNormals[vertices.Count]=Vector3.forward;return p;}
        float waist=ForwardProfile(d,2),v=p.y-waist;
        float height=ForwardProfile(d,v>=0?4:3);
        float angle=Mathf.Asin(Mathf.Clamp(v/Mathf.Abs(height-waist),-1,1));
        float delta=Mathf.Min(.005f,.4f*d);
        var axis=DomePoint(side,d+delta,angle)-DomePoint(side,d-delta,angle);
        var arc=DomePoint(side,d,Mathf.Min(angle+.011f,Tau*.25f))-
            DomePoint(side,d,Mathf.Max(angle-.011f,-Tau*.25f));
        var n=side*Vector3.Cross(axis,arc);
        if(n.sqrMagnitude>1e-10f)flatNormals[vertices.Count]=n.normalized;
        return p;
    }

    void RadomeTrim()
    {
        // The parting line is independent of the windshield on each type.
        // Its slight rake follows the sloped forward pressure bulkhead.
        float joint=jumbo?1.67f:a388?1.48f:a333?1.02f:b777?1.19f:dreamliner?1.016f:b767?1.08f:.923f;
        float rake=jumbo?.103f:a388?.114f:a333?.072f:b777?.051f:dreamliner?.148f:b767?.038f:.063f;
        int count=jumbo?5:a388?6:dreamliner?3:4;
        Begin("Radar cover and bonding strips",root,Vector3.zero);
        for(int side=-1;side<=1;side+=2){
            float Edge(float angle)=>joint+rake*Mathf.Sin(angle);
            Vector3 At(float a,float offset,float lift)=>DomePoint(side,Edge(a)+offset,a,lift);
            Grid(0x78818a,1,92,(u,v)=>At((v-.5f)*Mathf.PI,.007f*u,.005f),side<0);
            Grid(0xb8bfc6,1,92,(u,v)=>At((v-.5f)*Mathf.PI,.009f+.004f*u,.0046f),side<0);
            for(int n=0;n<count;n++){
                float angle=Mathf.PI*((n+.5f)/count-.5f);
                float stop=Edge(angle)-.027f;
                Grid(0xb1bbc0,42,1,(u,v)=>DomePoint(side,Mathf.Lerp(.091f,stop,u),angle+.008f*(v-.5f),.006f),side<0);
                var end=DomePoint(side,stop,angle,.004f);
                var axis=V(side*Mathf.Cos(angle),Mathf.Sin(angle),.31f).normalized;
                Rod(0x747c84,end,end+.004f*axis,.0045f,7);
            }
            for(int i=0;i<18;i++){
                float angle=Mathf.PI*((i+.5f)/18-.5f);
                Rod(0x879099,At(angle,.031f,.003f),At(angle,.031f,.006f),.0035f,7);
            }
            // The final ring has a finite radius to keep the section
            // inversions well defined. Seal its face at the aircraft datum.
            Grid(SkinPaint,1,20,(u,v)=>{
                var p=DomePoint(side,0,(v-.5f)*Mathf.PI);
                p.x*=u;flatNormals[vertices.Count]=Vector3.forward;return p;
            },side<0);
        }
        Flush();
    }

    void FitForwardLiner()
    {
        // Clip the exterior corners of the forward partitions and signs.
        // All comparisons are in local airframe coordinates even for the
        // stretched 757's translated deck and the Concorde engineer station.
        var toRoot=root.worldToLocalMatrix*current.localToWorldMatrix;
        var toLocal=toRoot.inverse;
        float tip=concorde?ConcordeSystems.Z(0):a388?Airbus380.Z(0):Z757(0);
        bool reveal=concorde&&current.name=="Concorde aisle carpet and cabin window liners";
        for(int k=0;k<vertices.Count;k++){
            var p=toRoot.MultiplyPoint3x4(vertices[k]);
            float d=tip-p.z;
            if(a388&&d>6.69f){
                // Taper the outboard backs of monuments, leaving their
                // aisle-facing doors, pulls and service panels planar.
                if(Mathf.Abs(p.x)<1.7f||d<45&&Mathf.Abs(p.x)<2.4f&&p.y<2.5f)continue;
                float edge=Skin388(1,d,p.y,.056f).x;
                if(Mathf.Abs(p.x)>edge)vertices[k]=toLocal.MultiplyPoint3x4(V(Mathf.Sign(p.x)*edge,p.y,p.z));
                continue;
            }
            if(sevenFiftySeven&&d>8.12f){
                if(Mathf.Abs(p.x)<.83f&&p.y<1.62f)continue;
                float span757=Skin757(1,d,p.y,.075f).x;
                if(Mathf.Abs(p.x)>span757)vertices[k]=toLocal.MultiplyPoint3x4(V(Mathf.Sign(p.x)*span757,p.y,p.z));
                continue;
            }
            if(d<(concorde?6.80f:1.25f)||d>(concorde?50.3f:a388?6.69f:8.12f))continue;
            if(concorde&&d>10.8f){
                // Leave the reveals in the thickness of the wall. Furniture,
                // monuments and bulkheads stay inside the pressure skin.
                if(Mathf.Abs(p.x)<.7f&&p.y<1.2f&&p.y>-.85f)continue;
                float clearance=reveal?.012f:.055f;
                float h=Mathf.Clamp(p.y,SectionC(d,3)+clearance,SectionC(d,4)-clearance);
                float limit=SkinC(1,d,h,clearance).x;
                if(h!=p.y||Mathf.Abs(p.x)>limit)
                    vertices[k]=toLocal.MultiplyPoint3x4(V(Mathf.Clamp(p.x,-limit,limit),h,p.z));
                continue;
            }
            if(!concorde&&!a388&&d>4.9f&&Mathf.Abs(p.x)<1.3f&&p.y<1.15f&&p.y>-.65f)continue;
            float y=Mathf.Clamp(p.y,(concorde?SectionC(d,3):ForwardProfile(d,3))+.081f,
                (concorde?SectionC(d,4):ForwardProfile(d,4))-.081f);
            float span=concorde?SkinC(1,d,y,.052f).x:ForwardSkin(1,d,y,.077f).x;
            if(p.y!=y||Mathf.Abs(p.x)>span)
                vertices[k]=toLocal.MultiplyPoint3x4(V(Mathf.Clamp(p.x,-span,span),y,p.z));
        }
    }
    // Subdivide where a constant-height band begins. Otherwise an interval
    // whose midpoint lies below the glass cutout loses a triangular patch.
    void DomeCuts(System.Collections.Generic.SortedSet<float> stations,params float[] heights)
    {
        foreach(float h in heights){
            float a=0,b=4.6f;
            if(h<ForwardProfile(a,4)||h>ForwardProfile(b,4))continue;
            for(int k=0;k<22;k++){
                float d=.5f*(a+b);
                if(ForwardProfile(d,4)<h)a=d;else b=d;
            }
            stations.Add(b);
        }
    }
    // Painted retaining bands on the exterior leave the dark rubber bead
    // of each pane exposed. Round the four corners in panel coordinates.
    void ScreenTrim(int side,System.Func<float,float,float,Vector3> point,float width,float height)
    {
        const int gasket=0x202931;
        int paint=dreamliner?0x353e47:SkinPaint;
        for(int e=0;e<4;e++){
            Vector3 P(float t,float f,float depth){
                float inset=(e<2?width:height)*f;
                return e<2?point(e==0?inset:1-inset,t,-depth):point(t,e==2?inset:1-inset,-depth);
            }
            Grid(paint,3,26,(u,v)=>P(v,u*.63f,.031f),(e==1||e==2)!=(side<0));
            Grid(gasket,2,26,(u,v)=>P(v,.63f+u*.40f,.030f),(e==1||e==2)!=(side<0));
            for(int k=0;k<6;k++){
                float t=(k+.5f)/6;
                Rod(0x6d7375,P(t,.35f,.03f),P(t,.35f,.034f),.0027f,6);
            }
        }
        for(int i=0;i<4;i++){
            Vector3 R(float angle,float weight){
                float u=width*(1+1.55f*(1-Mathf.Cos(angle))*weight);
                float v=height*(1+1.55f*(1-Mathf.Sin(angle))*weight);
                return point(i%2==0?u:1-u,i<2?v:1-v,-.029f);
            }
            for(int k=0;k<9;k++){
                float a=Tau*k/36,b=Tau*(k+1)/36;
                Panel(gasket,R(a,0),R(a,.5f),R(a,1),R(b,1),true);
            }
        }
    }
}
