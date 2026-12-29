using UnityEngine;

internal sealed partial class Jet
{
    // A320 AC figures 2-2-0-004, 2-3-0-004 and 2-12-0-028. Distances
    // relative to the front fan cowl joint. Positive axial values point forward.
    internal const float CeoAxis=-2.0f, CeoFanRadius=68.3f*.0127f;
    internal const int CeoBlades=36;
    internal static Vector3 CeoRing(float a,float z,float r,float drop,float rake)
    {
        float sn=Mathf.Sin(a);
        return V(Mathf.Cos(a)*r,r*sn-drop*Mathf.Pow(Mathf.Max(0,-sn),2.4f),z+rake*sn);
    }

    void CeoMount(int s,Vector3 c)
    {
        // The rear knife edge disappears into the fixed section. At the
        // front, the cap follows the wing nose before descending to the cowl.
        float[] station={-4.96f,-4.61f,-4.15f,-3.72f,-3.31f,-2.94f,-2.69f,-2.25f,-1.63f,-1.08f,-.72f,-.41f,-.25f};
        float[] height={1.37f,1.484f,1.56f,1.614f,1.665f,1.657f,1.626f,1.56f,1.496f,1.378f,1.27f,1.174f,1.08f};
        float[] foot={1.28f,1.095f,.774f,.611f,.579f,.594f,.64f,.882f,.995f,1.015f,1.023f,1.032f,1.044f};
        float[] width={.006f,.055f,.147f,.201f,.204f,.205f,.196f,.194f,.181f,.151f,.107f,.067f,.009f};
        Vector3 Mount(float a,float t)
        {
            int k=Mathf.Min(11,(int)t);
            float Interp(float[] q)=>Mathf.Lerp(q[k],q[k+1],t-k);
            float cs=Mathf.Cos(a),sn=Mathf.Sin(a);
            float x=c.x+Interp(width)*Mathf.Sign(cs)*Mathf.Pow(Mathf.Abs(cs),.68f);
            float z=Interp(station)+c.z;
            float lead=NeoFoil(s,Mathf.Abs(x),0,0).z;
            float chord=lead-NeoFoil(s,Mathf.Abs(x),1,0).z;
            float top=NeoFoil(s,Mathf.Abs(x),Mathf.Clamp01((lead-z)/chord),1).y;
            float high=Mathf.Min(c.y+Interp(height),top-.028f+Mathf.Max(0,z-lead)*.172f);
            float low=Mathf.Min(c.y+Interp(foot),high-.009f);
            return V(x,Mathf.Lerp(low,high,.5f+.5f*Mathf.Sign(sn)*Mathf.Pow(Mathf.Abs(sn),.64f)),z);
        }
        Grid(Al,32,60,(u,v)=>Mount(u*Tau,v*12));
        foreach(int k in new[]{0,12}){
            var axis=(Mount(0,k)+Mount(Mathf.PI,k))*.5f;
            Grid(Steel,32,1,(u,v)=>Vector3.Lerp(axis,Mount(Tau*u,k),v),k==12);
        }
        foreach(int k in new[]{3,5,7,9,10})
            Grid(Steel,32,1,(u,v)=>Mount(u*Tau,k+v*.029f)+V(.002f*Mathf.Cos(Tau*u),.002f*Mathf.Sin(Tau*u),0));
    }

    internal static Vector3 CeoBlade(float sector,float u,float v,float side)
    {
        // Narrow-chord blade. The tip is much closer to radial than the LEAP.
        float a=sector+.031f*v-.033f*Mathf.Sin(v*Mathf.PI)+u*Mathf.Lerp(.284f,.113f,v)+.009f*Mathf.Sin(Mathf.PI*u);
        float r=Mathf.Lerp(.216f,CeoFanRadius,v);
        float z=-.103f-.047f*v-.204f*u+.038f*Mathf.Sin(Mathf.PI*u);
        float h=.00135f+(.007f-.0048f*v)*Mathf.Sin(u*Mathf.PI);
        return V(Mathf.Cos(a)*r,Mathf.Sin(a)*r,z+side*h);
    }
    void CeoEngine(int s,Transform wing,Vector3 origin)
    {
        var c=V(s*5.75f,CeoAxis,8.95f);
        Begin(a318?"CFM56-5B9/P":a319?"CFM56-5B6":"CFM56-5B4",wing,c,origin);
        CeoMount(s,c);
        Vector3 R(float a,float z,float r,float low=0,float rake=0)=>c+CeoRing(a,z,r,low,rake);
        void Shell(int key,float z0,float r0,float z1,float r1,float d0=0,float d1=0,float a0=0,float a1=0)
        {
            Grid(key,112,1,(u,v)=>R(u*Tau,Mathf.Lerp(z0,z1,v),Mathf.Lerp(r0,r1,v),
                Mathf.Lerp(d0,d1,v),Mathf.Lerp(a0,a1,v)));
        }
        // Short centre plug, annular primary nozzle, turbine case bands,
        // bypass duct, then the four pivoting reverser panels.
        Shell(0x3c3734,-4.232f,.004f,-4.23f,.066f);
        Shell(0x776f68,-4.23f,.066f,-4.032f,.112f);
        Shell(0x4e4a48,-4.032f,.112f,-3.717f,.192f);
        Shell(0x101214,-3.717f,.192f,-3.713f,.308f);
        Shell(0x322f2c,-3.713f,.308f,-4.062f,.325f);
        Shell(Al,-4.062f,.325f,-4.062f,.341f);
        Shell(0x686464,-4.062f,.341f,-3.949f,.358f);
        Shell(0x908b84,-3.949f,.358f,-2.945f,.564f);
        Shell(Steel,-2.945f,.564f,-2.911f,.569f);
        Shell(0x817d79,-2.911f,.569f,-2.573f,.617f);
        Shell(Steel,-2.573f,.617f,-2.539f,.621f);
        Shell(0x535150,-2.539f,.621f,-1.964f,.65f);
        Shell(0x151a1e,-1.964f,.65f,-1.96f,.867f);
        Shell(0x363d41,-1.96f,.867f,-2.521f,.843f);
        Shell(InletMetal,-2.521f,.843f,-2.521f,.865f);
        Shell(Al,-2.521f,.865f,-2.488f,.88f);
        Shell(Cowl,-2.488f,.88f,-2.019f,.949f,0,.033f);
        Shell(Cowl,-2.019f,.949f,-1.31f,1.033f,.033f,.073f);
        Shell(Steel,-1.31f,1.033f,-1.298f,1.035f,.073f,.073f);
        Shell(Cowl,-1.298f,1.035f,-.849f,1.056f,.073f,.105f);
        Shell(Cowl,-.849f,1.056f,-.426f,1.059f,.105f,.11f);
        Shell(Cowl,-.426f,1.059f,-.007f,1.05f,.11f,.103f);
        Shell(Dark,-.007f,1.05f,.006f,1.05f,.103f,.103f);
        Shell(Cowl,.006f,1.05f,.516f,1.027f,.103f,.059f,0,.055f);
        Shell(Steel,.516f,1.027f,.526f,1.026f,.059f,.058f,.055f,.055f);
        // Six-degree inclined inlet, transitioning to a concentric circular liner.
        float[] zs={.526f,.66f,.751f,.802f,.821f,.81f,.765f,.689f,.583f,.461f};
        float[] rs={1.026f,1.011f,.99f,.968f,.943f,.917f,.895f,.881f,.875f,.875f};
        float[] relief={.058f,.051f,.039f,.022f,.014f,.009f,.004f,.002f,0,0};
        float[] tilt={.055f,.079f,.091f,.097f,.099f,.096f,.091f,.082f,.067f,.044f};
        Grid(InletMetal,112,36,(u,v)=>{
            int i=Mathf.Min(8,(int)(v*9));
            Vector3 A(int k)=>R(Tau*u,zs[k],rs[k],relief[k],tilt[k]);
            float t=9*v-i;
            Vector3 p=A(i),q=A(i+1);
            float d=(q-p).magnitude;
            var m0=(q-A(Mathf.Max(i-1,0))).normalized*d;
            var m1=(A(Mathf.Min(9,i+2))-p).normalized*d;
            return Vector3.Lerp(p,q,t*t*(3-2*t))+t*(1-t)*((1-t)*m0-t*m1);
        });
        Shell(0x707980,.461f,.875f,.364f,.877f,0,0,.044f,.03f);
        Shell(0x47545b,.364f,.877f,.011f,.878f,0,0,.03f,0);
        Shell(0x293437,.011f,.878f,-.456f,.878f);
        for(int i=0;i<16;i++){
            float a=i*Tau/16;
            Rod(Steel,R(a,.455f,.874f,0,.044f),R(a,.013f,.876f),.002f,5);
        }
        Shell(0x1c2225,-.456f,.878f,-.53f,.878f);
        Rod(0x090d11,c-Vector3.forward*.541f,c-Vector3.forward*.526f,.883f,80);
        for(int i=0;i<48;i++){
            float a=Tau*i/48;
            Panel(0x364045,R(a,-.512f,.26f),R(a+.061f,-.456f,.26f),
                R(a+.068f,-.428f,.878f),R(a+.036f,-.512f,.878f),true);
        }
        // Four flush pivoting reverser doors. Each seam is projected onto
        // the two slopes of the aft cowl rather than drawn on a chord plane.
        Vector3 Detail(float angle,float z,float extra){
            float t=Mathf.InverseLerp(-2.488f,-2.019f,z),w=Mathf.InverseLerp(-2.019f,-1.31f,z);
            return R(angle,z,.88f+.069f*t+.084f*w+extra,.033f*t+.04f*w);
        }
        for(int k=0;k<4;k++){
            float a=(k+.5f)*Tau/4;
            Vector3 Mark(float u,float v){
                float z=Mathf.Lerp(-2.168f,-1.337f,v);
                float shoulder=.61f-.105f*Mathf.Clamp01((.17f-v)/.17f)-.12f*Mathf.Clamp01((v-.68f)/.32f);
                return Detail(a+u*shoulder,z,.0026f);
            }
            foreach(int f in new[]{1,-1}){
                Grid(Steel,1,16,(u,v)=>Mark(f*(1-.014f*u),v),f>0);
                Grid(Steel,12,1,(u,v)=>Mark(2*u-1,(f>0?0:.99f)+.01f*v));
                for(int j=0;j<2;j++){
                    var pin=Mark(f*.971f,.257f+.348f*j);
                    Vector3 n=V(pin.x-c.x,pin.y-c.y,0).normalized;
                    Rod(Steel,pin-n*.003f,pin+n*.0015f,.0145f,10);
                    Rod(Al,pin+n*.0015f,pin+n*.0028f,.0075f,6);
                }
            }
        }
        // Fan-cowl access doors, inlet fasteners and under-keel locks.
        for(int i=0;i<68;i++){
            float a=Tau*(i+.5f)/68;
            Rod(Al,R(a,.546f,1.023f,.058f,.059f),R(a,.546f,1.029f,.058f,.059f),.004f,5);
        }
        foreach(float a in new[]{.296f,Mathf.PI-.296f}){
            Grid(Steel,40,1,(u,v)=>{
                float z=-.327f+.141f*(1-.044f*v)*Mathf.Cos(u*Tau);
                return R(a+.074f*Mathf.Sin(u*Tau)*(1-.078f*v),z,1.064f-.021f*Mathf.Max(0,z+.428f));
            },true);
            for(int i=0;i<2;i++){
                var pin=R(a,-.401f+.143f*i,1.058f);
                Rod(Al,pin,pin+V(Mathf.Cos(a),Mathf.Sin(a),0)*.009f,.011f,7);
            }
        }
        for(int k=0;k<4;k++){
            float z=-.184f-.308f*k;
            float depth=1.168f-.043f*Mathf.Abs(z+.541f);
            Box(Steel,c+V(0,-depth,z),V(.127f,.017f,.061f));
            Box(Al,c+V(0,-depth-.011f,z),V(.081f,.008f,.035f));
        }
        Vector3 Cheek(float y,float z,float ext)=>c+V(-s*(Mathf.Sqrt(1.055f*1.055f-y*y)+ext),y,z);
        var q0=Cheek(.346f,.179f,-.028f);
        var q1=Cheek(.408f,-.369f,.248f);
        var q2=Cheek(.41f,-.734f,.158f);
        var q3=Cheek(.387f,-.932f,-.038f);
        Panel(Cowl,q0,q1,q2,q3,true);
        Rod(Al,q0,q1,.008f,8);
        Rod(Cowl,q1,q2,.007f,7);

        fans.Add(new Joint(Begin("CFM56-5B fan",wing,c,origin),Vector3.forward,1));
        for(int i=0;i<CeoBlades;i++){
            Vector3 Blade(float u,float v,float f)=>c+CeoBlade(Tau*i/CeoBlades,u,v,f);
            Grid(0x41484d,5,14,(u,v)=>Blade(u,v,1),true);
            Grid(0x262d33,5,14,(u,v)=>Blade(u,v,-1));
            Grid(InletMetal,2,14,(u,v)=>Blade(u*.051f,v,1)+Vector3.forward*.0014f,true);
            Grid(Al,1,14,(u,v)=>Blade(0,v,2*u-1));
            Grid(Steel,1,14,(u,v)=>Blade(1,v,2*u-1),true);
            Grid(Dark,5,1,(u,v)=>Blade(u,1,2*v-1));
        }
        // Interlocking midspan snubbers, separate from the fixed guide vanes.
        for(int i=0;i<CeoBlades;i++){
            Vector3 Point(int k,float v)=>c+CeoBlade(Tau*(i+k)/CeoBlades,.54f,v,1);
            Grid(0x474d50,2,1,(u,v)=>Vector3.Lerp(Point(0,.544f+v*.017f),Point(1,.544f+v*.017f),u),true);
            Rod(Steel,Point(0,.557f),Point(1,.557f),.003f,5);
        }
        // Two-piece spinner. A short black nose cone seats in the wider
        // satin-metal rear fairing. Recesses follow the taper normal.
        float Nose(float r)=>.354f-1.36f*r-.089f*r*r;
        Grid(0x171b1e,72,14,(u,v)=>R(u*Tau,Nose(.189f*v),.189f*v),true);
        Shell(Al,.088f,.193f,Nose(.189f),.189f);
        Grid(0x79796e,72,16,(u,v)=>R(Tau*u,-.244f+.332f*v,.292f-.099f*v*v));
        Shell(Steel,-.261f,.292f,-.244f,.292f);
        Shell(0x343938,-.527f,.281f,-.261f,.292f);
        for(int i=0;i<12;i++){
            float a=Tau*i/12;
            var seat=R(a,Nose(.161f),.161f);
            var normal=V(Mathf.Cos(a),Mathf.Sin(a),.715f).normalized;
            Rod(0x080b0c,seat,seat+normal*.0028f,.0124f,10);
            Rod(Steel,seat+normal*.0028f,seat+normal*.0041f,.0056f,6);
        }
        for(int i=0;i<CeoBlades;i++){
            float a=Tau*i/CeoBlades;
            Rod(0x1b2023,R(a,-.197f,.289f),R(a,-.197f,.292f),.0061f,7);
        }
        Grid(White,122,3,(u,v)=>{
            float r=.004f+.139f*u*u+(v-.5f)*(.006f+.027f*Mathf.Sin(2.32f*u));
            return R(.4f+Tau*.897f*u,Nose(r)+.0031f,r);
        },true);
    }
}
