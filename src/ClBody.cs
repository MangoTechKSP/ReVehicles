using System.Collections.Generic;
using UnityEngine;

internal sealed partial class Jet
{
    // Boeing D6-58325-6 Rev E, 2.2.3. The pressure shell ends at
    // station 32.18. The swept stabilizer extends another 1.22 metres.
    static float[,] ClSections()
    {
        var sections=MaxSections(JetModel.ClTailShift);
        // Hold the full section through the aft doors and galley, then
        // start the upsweep into the shorter Classic tail cone.
        float[,] aft={
            {-11.12f,.14f,.14f,1.19f},{-10.65f,.38f,.39f,1.09f},
            {-9.28f,.92f,.96f,.76f},{-7.09f,1.57f,1.58f,.29f},
            {-5.42f,1.812f,1.85f,.065f},{-3.86f,1.88f,1.94f,0}
        };
        for(int i=0;i<6;i++)for(int j=0;j<4;j++)sections[i,j]=aft[i,j];
        return sections;
    }

    internal static IEnumerable<float> ClWindows()=>SevenWindows();

    // Flush blanking plates above the main windscreens. The reference is a
    // late-service Classic with the eyebrow panes plugged. Follow the actual
    // crown interpolation, including the rake of the forward two posts.
    void ClEyebrows(int s)
    {
        var starts=new[]{Skin(s,17.36f,.619f),V(s*1.28f,1.065f,17.92f),V(s*.91f,.992f,18.42f)};
        float[] angles={.619f,.87f,1.06f};
        for(int j=0;j<2;j++){
            Vector3 Plate(float u,float v,float rise){
                u=.105f+.801f*u;
                v=.071f+v*Mathf.Lerp(.204f,.286f,u);
                var p=Vector3.Lerp(starts[j],starts[j+1],u);
                float k=Mathf.Lerp(angles[j],angles[j+1],u);
                return Skin(s,p.z,Mathf.Lerp(k,Mathf.PI/2,v),rise)+(p-Skin(s,p.z,k))*Mathf.Pow(1-v,1.75f);
            }
            for(int i=0;i<4;i++){
                Grid(Steel,16,1,(u,v)=>Plate(i<2?u:i==2?.009f*v:1-.009f*v,
                    i>=2?u:i==0?.021f*v:1-.021f*v,.004f),(s>0)!=(i==1||i==2));
            }
            for(int i=0;i<4;i++)foreach(float v in new[]{.073f,.928f})
                Ball(Al,Plate(.055f+i*.296f,v,.004f),V(.004f,.004f,.004f),8);
        }
    }

    static readonly Vector3 ClRudderAxis=V(0,6.56f,-1.415f);
    static Vector3 ClFin(float h,float t,float face)
    {
        float lead=-4.74f-5.41f*h+2.7f*Mathf.Pow(1-h,14);
        float hinge=-9.62f-1.415f*h;
        float radius=Mathf.Lerp(.307f,.058f,h);
        float x=radius*Mathf.Sqrt(Mathf.Clamp01(t*4.5f))*(1-.69f*t*t);
        return V(face*x,1.35f+h*6.56f,Mathf.Lerp(lead,hinge,t));
    }
    static Vector3 ClPlane(int s,float u,float t,float face)
    {
        float x=Mathf.Lerp(.43f,6.35f,u);
        float z=Mathf.Lerp(Mathf.Lerp(-6.30f,-10.43f,u),Mathf.Lerp(-10.18f,-12.34f,u),t);
        float thick=Mathf.Lerp(.174f,.069f,u)*Mathf.Sqrt(t)*(1-t)*2.598f;
        return V(s*x,1.19f+.625f*u+face*thick,z);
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
        if(s==1){
            var hinge=V(0,1.35f,-9.62f);
            rudder=Begin("Rudder",root,hinge);
            foreach(int f in new[]{-1,1}){
                Grid(Fin,6,22,(u,v)=>hinge+ClRudderAxis*v+
                    V(f*Mathf.Lerp(.091f,.017f,v)*(1-.94f*u),0,-Mathf.Lerp(1.05f,.63f,v)*u),f<0);
            }
            for(int i=1;i<6;i++){
                var p=hinge+ClRudderAxis*(i/6f);
                Rod(Steel,p-.009f*ClRudderAxis,p+.009f*ClRudderAxis,.092f-.009f*i);
            }
            Grid(Fin,6,1,(u,v)=>V((2*v-1)*.017f*(1-.94f*u),7.91f,-11.035f-.63f*u),true);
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
        if(!cl300||contactMeshes.Count!=0)return;
        void Body(string name,params float[] z)=>
            ContactHull("CL "+name,z.Length,20,(r,i)=>Skin(1,z[r],Tau*i/20));
        Body("cone",-11.12f,-10.65f,-10,-9.28f,-8.35f,-7.09f);
        Body("tail",-7.09f,-6.46f,-5.42f,-4.67f,-3.86f);
        Body("tube",-3.86f,15);
        Body("deck",15,16.6f,17.5f,18.2f,18.95f,19.52f);
        Body("radome",19.52f,19.78f,20.3f,20.55f,20.92f,21.059f);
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
        Panel(Fin,ClFin(0,1,s),ClFin(1,1,s),V(0,7.91f,-11.665f),V(0,1.35f,-10.67f),true);
        Grid(StripePaint,1,8,(u,v)=>ClFin(v,.36f-.23f*v+u*.147f,s)+V(s*.021f,0,0),s<0);
        var c=ClCenter(s);
        for(int i=1;i<ClEnvelope.Length;i++)
            Grid(i==ClEnvelope.Length-1?InletMetal:i<=1?Steel:Cowl,24,1,(u,v)=>
                c+Vector3.Lerp(ClCase(Tau*u,ClEnvelope[i-1]),ClCase(Tau*u,ClEnvelope[i]),v));
        Rod(Dark,c+Vector3.forward*1.225f,c+Vector3.forward*1.242f,.785f,24);
        Box(Al,c+V(0,.922f,-1.46f),V(.36f,1,2.42f));
    }
}
