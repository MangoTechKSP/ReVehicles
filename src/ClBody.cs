using System.Collections.Generic;
using UnityEngine;

internal sealed partial class Jet
{
    // Boeing D6-58325-6 Rev E, 2.2.3. The pressure shell ends at
    // station 32.18. The swept stabilizer extends another 1.22 metres.
    float[,] ClSections()
    {
        var sections=MaxSections(AftShift);
        // Hold the full section through the aft doors and galley, then
        // start the upsweep into the shorter Classic tail cone.
        float[,] aft={
            {-11.12f,.14f,.14f,1.19f},{-10.65f,.38f,.39f,1.09f},
            {-9.28f,.92f,.96f,.76f},{-7.09f,1.57f,1.58f,.29f},
            {-5.42f,1.812f,1.85f,.065f},{-3.86f,1.88f,1.94f,0}
        };
        for(int i=0;i<6;i++)for(int j=0;j<4;j++)sections[i,j]=aft[i,j]-(j==0?ClConeOffset:0);
        return sections;
    }

    internal static IEnumerable<float> FiveWindows()
    {
        // Two aft plugs, the forward closet and the missing frame ahead
        // of the wing are not usable passenger windows.
        for(int i=-16;i<=13;i++)
            if(i!=6)yield return FiveSeats.Exit+.508f*i;
    }
    internal IEnumerable<float> ClWindows()=>cl500?FiveWindows():cl400?FourWindows():SevenWindows();
    internal static IEnumerable<float> FourWindows()
    {
        // G-GBTA. One normal pane between the two Type III hatches.
        for(int i=-24;i<=17;i++)
            if(i!=4&&i!=6)yield return FourSeats.ForwardExit+.508f*i;
    }

    // Retain the glazed eyebrows on the -400 and -500. The -300 reference is a
    // late-service Classic with the eyebrow panes plugged. Follow the actual
    // crown interpolation, including the rake of the forward two posts.
    void ClEyebrows(int s)
    {
        var starts=new[]{Skin(s,17.36f,.619f),V(s*1.28f,1.065f,17.92f),V(s*.91f,.992f,18.42f)};
        float[] angles={.619f,.87f,1.06f};
        for(int j=0;j<2;j++){
            Vector3 Roof(float u,float v,float rise){
                var p=Vector3.Lerp(starts[j],starts[j+1],u);
                float k=Mathf.Lerp(angles[j],angles[j+1],u);
                return Skin(s,p.z,Mathf.Lerp(k,Mathf.PI/2,v),rise)+(p-Skin(s,p.z,k))*Mathf.Pow(1-v,1.75f);
            }
            float Top(float u)=>.071f+Mathf.Lerp(.204f,.286f,u);
            Vector3 Plate(float u,float v,float rise){
                float x=.105f+.801f*u;
                return Roof(x,Mathf.Lerp(.071f,Top(x),v),rise);
            }
            if(original||six||cl400||cl500){
                // Each side of the roof has two openings. Share the curved
                // rim between the outer skin, the return and the headliner.
                var lining=V(-s*.016f,-.017f,0);
                for(int layer=0;layer<2;layer++){
                    bool flip=(s>0)!=(layer==1);
                    int colour=layer==0?SkinPaint:0x797e84;
                    Vector3 P(float u,float v)=>Roof(u,v,0)+lining*layer;
                    Grid(colour,3,18,(u,v)=>P(.105f*u,v),flip);
                    Grid(colour,3,18,(u,v)=>P(.906f+.094f*u,v),flip);
                    Grid(colour,16,3,(u,v)=>P(.105f+.801f*u,.071f*v),flip);
                    Grid(colour,16,14,(u,v)=>{
                        float x=.105f+.801f*u;
                        return P(x,Mathf.Lerp(Top(x),1,v));
                    },flip);
                }
                Grid(DeckGlazing,16,7,(u,v)=>Plate(u,v,0),s>0);
                for(int edge=0;edge<4;edge++){
                    Vector3 Border(float u,float t)=>Plate(edge<2?u:edge==2?.047f*t:1-.047f*t,
                        edge>=2?u:edge==0?.095f*t:1-.095f*t,.002f);
                    bool flip=(s>0)!=(edge==1||edge==2);
                    Grid(Rubber,16,2,Border,flip);
                    Grid(0x343a41,16,2,(u,v)=>Border(u,0)+lining*v*1.18f,flip);
                    Grid(0x343a41,16,2,(u,v)=>Border(u,0)+lining*v*1.18f,!flip);
                    Grid(Rubber,16,2,(u,v)=>Border(u,v)+lining*1.18f,!flip);
                }
            }
            for(int i=0;i<4;i++){
                Grid(Steel,16,1,(u,v)=>Plate(i<2?u:i==2?.009f*v:1-.009f*v,
                    i>=2?u:i==0?.021f*v:1-.021f*v,.004f),(s>0)!=(i==1||i==2));
            }
            for(int i=0;i<4;i++)foreach(float v in new[]{.073f,.928f})
                Ball(Al,Plate(.055f+i*.296f,v,.004f),V(.004f,.004f,.004f),8);
        }
    }

    void ClApu()
    {
        // Recessed exhaust liner and annular end lip. Place the collector
        // forward of the cut plane, with the smaller black opening inside.
        float end=-21.06f+AftShift;
        Vector3 Tube(float u,float r,float z)=>V(r*Mathf.Cos(Tau*u),1.19f+r*Mathf.Sin(Tau*u),end+z);
        Grid(InletMetal,52,2,(u,v)=>Tube(u,.142f-.025f*v,-.008f),true);
        Grid(Steel,52,2,(u,v)=>Tube(u,.142f,-.008f+.019f*v),false);
        Grid(0x383838,52,6,(u,v)=>Tube(u,.117f-.012f*v,-.008f+.197f*v),true);
        Grid(0x15191d,52,1,(u,v)=>Tube(u,.105f*(1-v),.189f),true);
        for(int i=0;i<12;i++)
            Rod(Pin,Tube(i/12f,.13f,-.008f),Tube(i/12f,.13f,-.011f),.003f,6);
        // Flush scoop on the starboard side, aft of the service door.
        Vector3 Scoop(float u,float v,float depth){
            float half=.023f+.093f*u*u;
            return Skin(1,end+5.16f-.69f*u,-.015f+half*(2*v-1),depth);
        }
        Grid(Dark,18,9,(u,v)=>Scoop(u,v,.008f),false);
        Grid(0x66717a,15,7,(u,v)=>Scoop(.88f*u,.09f+.82f*v,.011f),false);
        foreach(float v in new[]{0f,1f})for(int i=0;i<9;i++)
            Rod(Al,Scoop(i/9f,v,.012f),Scoop((i+1)/9f,v,.012f),.008f,8);
        for(int i=0;i<8;i++)Rod(Al,Scoop(1,i/8f,.012f),Scoop(1,(i+1)/8f,.012f),.009f,8);
    }

    static readonly Vector3 ClRudderAxis=V(0,6.56f,-1.415f);
    float ClConeOffset=>original?-2.64f:six||cl500?-2.39f:cl400?3.05f:0;
    float ClTailOffset=>cl500?-2.39f:cl400?3:0;
    Vector3 ClFin(float h,float t,float face)
    {
        float lead=-4.74f-5.41f*h+2.7f*Mathf.Pow(1-h,14);
        float hinge=-9.62f-1.415f*h;
        float radius=Mathf.Lerp(.307f,.058f,h);
        float x=radius*Mathf.Sqrt(Mathf.Clamp01(t*4.5f))*(1-.69f*t*t);
        return V(face*x,1.35f+h*6.56f,Mathf.Lerp(lead,hinge,t)-ClTailOffset);
    }
    Vector3 ClPlane(int s,float u,float t,float face)
    {
        float x=Mathf.Lerp(.43f,6.35f,u);
        float z=Mathf.Lerp(Mathf.Lerp(-6.30f,-10.43f,u),Mathf.Lerp(-10.18f,-12.34f,u),t);
        float thick=Mathf.Lerp(.174f,.069f,u)*Mathf.Sqrt(t)*(1-t)*2.598f;
        return V(s*x,1.19f+.625f*u+face*thick,z-ClTailOffset);
    }
    void ClTail(int s)
    {
        Begin("Classic fin skin "+s,root,Vector3.zero);
        Grid(Fin,20,44,(u,v)=>ClFin(v,u*u,s),s<0);
        if(s==1)Grid(Fin,16,2,(u,v)=>ClFin(1,u*u,2*v-1),true);
        Grid(InletMetal,4,40,(u,v)=>ClFin(v,.016f*u,1.017f*s),s<0);
        for(int i=0;i<2;i++){
            Grid(i==0?StripePaint:White,4,32,(u,v)=>{
                float k=.11f+.81f*v;
                return ClFin(k,.36f-.23f*v+i*.177f+u*(i==0?.147f:.051f),s)+Vector3.right*(.004f*s);
            },s<0);
        }
        if(cl400||cl500){
            // Fin cap seam and the access panel at the top of the fin.
            Grid(Steel,24,1,(u,v)=>ClFin(.976f+.0014f*v,u*u,s)+V(.002f*s,0,0),s<0);
            for(int i=0;i<4;i++){
                float a=i*.25f;
                Grid(Al,10,2,(u,v)=>{
                    float q=(a+u*.25f)*Tau;
                    return ClFin(.942f+(.021f+.0016f*v)*Mathf.Sin(q),.715f+(.207f+.012f*v)*Mathf.Cos(q),s)+V(s*.004f,0,0);
                },s>0);
            }
        }
        if(s==1){
            var hinge=V(0,1.35f,-9.62f-ClTailOffset);
            rudder=Begin("Rudder",root,hinge);
            foreach(int f in new[]{-1,1}){
                Grid(Fin,6,22,(u,v)=>hinge+ClRudderAxis*v+
                    V(f*Mathf.Lerp(.091f,.017f,v)*(1-.94f*u),0,-Mathf.Lerp(1.05f,.63f,v)*u),f<0);
            }
            for(int i=1;i<6;i++){
                var p=hinge+ClRudderAxis*(i/6f);
                Rod(Steel,p-.009f*ClRudderAxis,p+.009f*ClRudderAxis,.092f-.009f*i);
            }
            Grid(Fin,6,1,(u,v)=>V((2*v-1)*.017f*(1-.94f*u),7.91f,-11.035f-.63f*u-ClTailOffset),true);
        }
        Begin("Classic stabilizer "+s,root,Vector3.zero);
        void Surface(float a,float b){
            foreach(int f in new[]{-1,1})
                Grid(Al,14,16,(u,v)=>ClPlane(s,u,Mathf.Lerp(a,b,v*v),f),s*f<0);
            Grid(Al,16,2,(u,v)=>ClPlane(s,1,Mathf.Lerp(a,b,u),2*v-1),s<0);
        }
        Surface(0,.717f);
        Grid(Steel,16,2,(u,v)=>ClPlane(s,u,.717f,2*v-1),s>0);
        foreach(int f in new[]{1,-1})Grid(InletMetal,12,6,(u,v)=>ClPlane(s,u,.06f*v*v,f*1.021f),s*f<0);
        var a0=ClPlane(s,0,.717f,0);
        elevators.Add(new Joint(Begin("Elevator",root,a0),(ClPlane(s,1,.717f,0)-a0)*s,1));
        Surface(.72f,1);
        Grid(Steel,16,2,(u,v)=>ClPlane(s,u,.72f,2*v-1),s<0);
        for(int j=0;j<4;j++){
            var p=ClPlane(s,.18f+.22f*j,.72f,-1);
            Ball(Steel,p,V(.042f,.035f,.156f),12);
        }
    }

    internal void ClHulls()
    {
        if(!clSeries||contactMeshes.Count!=0)return;
        ShortBodyHulls();
        ClSurfaceHulls();
    }
    void ShortBodyHulls()
    {
        void Body(string name,params float[] z)=>
            ContactHull((original?"Original ":six?"NG ":"CL ")+name,z.Length,20,(r,i)=>Skin(1,z[r],Tau*i/20));
        float shift=ClConeOffset;
        Body("cone",-11.12f-shift,-10.65f-shift,-10-shift,-9.28f-shift,-8.35f-shift,-7.09f-shift);
        Body("tail",-7.09f-shift,-6.46f-shift,-5.42f-shift,-4.67f-shift,-3.86f-shift);
        if(cl400){
            Body("upsweep",-6.91f,-6,-5,-4,-3,-2);
            Body("tube",-2,15);
        }
        else Body("tube",-3.86f-shift,15);
        Body("deck",15,16.6f,17.5f,18.2f,18.95f,19.52f);
        Body("radome",19.52f,19.78f,20.3f,20.55f,20.92f,21.059f);
    }
    void ClSurfaceHulls()
    {
        for(int s=-1;s<=1;s+=2){
            ContactHull("CL wing "+s,ClSpans.Length,12,(r,i)=>{
                float t=.5f-.5f*Mathf.Cos(Tau*i/12);
                return ClFoil(s,r==7?14.44f:ClSpans[r],t,i<6?1:-1);
            });
            ContactHull("CL tailplane "+s,3,12,(r,i)=>
                ClPlane(s,r*.5f,.5f-.5f*Mathf.Cos(Tau*i/12),i<6?1:-1));
            // Skip the intermediate fairing ring for the convex proxy.
            // Seven sections retain the flat keel without exceeding 120 vertices.
            ContactHull("CL engine "+s,7,16,(r,i)=>
                ClCenter(s)+ClCase(Tau*i/16,ClEnvelope[r<3?r:r+1]));
        }
        ContactHull("CL fin",6,6,(r,i)=>{
            var p=ClFin(r*.2f,i==0||i==5?.001f:i==1||i==4?.38f:1,i<3?1:-1);
            if(i==2||i==3)p.z-=Mathf.Lerp(1.05f,.63f,r*.2f);
            return p;
        });
    }

    void ClDistant(int s)
    {
        foreach(int f in new[]{-1,1}){
            Grid(Al,10,6,(u,v)=>ClFoil(s,Mathf.Lerp(1.32f,14.44f,u),v*v,f),s*f<0);
            Grid(Al,3,3,(u,v)=>ClPlane(s,u,v,f),s*f<0);
        }
        Grid(Fin,4,10,(u,v)=>ClFin(v,u,s),s<0);
        Panel(Fin,ClFin(0,1,s),ClFin(1,1,s),V(0,7.91f,-11.665f-ClTailOffset),V(0,1.35f,-10.67f-ClTailOffset),true);
        Grid(StripePaint,1,8,(u,v)=>ClFin(v,.36f-.23f*v+u*.147f,s)+V(s*.021f,0,0),s<0);
        var c=ClCenter(s);
        for(int i=1;i<ClEnvelope.Length;i++)
            Grid(i==ClEnvelope.Length-1?InletMetal:i<=1?Steel:Cowl,24,1,(u,v)=>
                c+Vector3.Lerp(ClCase(Tau*u,ClEnvelope[i-1]),ClCase(Tau*u,ClEnvelope[i]),v));
        Rod(Dark,c+Vector3.forward*1.225f,c+Vector3.forward*1.242f,.785f,24);
        Box(Al,c+V(0,.922f,-1.46f),V(.36f,1,2.42f));
    }
}
