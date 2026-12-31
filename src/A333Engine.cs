using UnityEngine;

internal sealed partial class Jet
{
    readonly Transform[] fan333=new Transform[2],reverser333=new Transform[2];
    readonly Vector3[] reverseOrigin333=new Vector3[2];
    readonly Material[] turbine333=new Material[2];
    readonly float[] spin333=new float[2],warm333=new float[2];
    internal float Reverse333;
    static readonly float[,] nacelle333={
        {0,1.303f},{.090f,1.403f},{.206f,1.477f},{.438f,1.526f},
        {1.22f,1.527f},{2.18f,1.506f},{3.19f,1.450f},{4.02f,1.344f},{4.95f,1.201f}
    };
    static Vector3 Intake333(int side)=>V(side*Airbus333.EngineX,Airbus333.EngineY,Airbus333.Z(Airbus333.EngineStation));
    static float Cowl333(float d)
    {
        int j=1;
        while(j<nacelle333.GetLength(0)-1&&d>nacelle333[j,0])j++;
        float t=Mathf.InverseLerp(nacelle333[j-1,0],nacelle333[j,0],d);
        return Mathf.Lerp(nacelle333[j-1,1],nacelle333[j,1],t*t*(3-2*t));
    }
    void Engine333(int side,Transform spar,Vector3 origin)
    {
        int id=side<0?0:1,key=0x2a00603+id;
        var nose=Intake333(side);
        turbine333[id]=Paint(key);
        turbine333[id].EnableKeyword("_EMISSION");
        turbine333[id].SetColor("_EmissionColor",Color.black);
        Vector3 Ring(float a,float d,float r)=>nose+V(r*Mathf.Cos(a),r*Mathf.Sin(a),-d);
        void RingWall(int paint,float from,float r0,float to,float r1,bool inside=false,int sides=102)
        {
            Grid(paint,sides,7,(u,v)=>Ring(Tau*u,Mathf.Lerp(from,to,v),Mathf.Lerp(r0,r1,v)),(from<to)!=inside);
        }

        Begin("PW4168A steel lip and fixed cowl "+side,spar,nose,origin);
        for(int i=1;i<=6;i++){
            int j=i;
            Grid(j<=3?InletMetal:Cowl,112,11,(u,v)=>{
                float d=Mathf.Lerp(nacelle333[j-1,0],nacelle333[j,0],v);
                return Ring(Tau*u,d,Cowl333(d));
            },true);
        }
        RingWall(InletMetal,0,1.303f,.174f,1.290f,true);
        RingWall(0x6b767b,.174f,1.290f,.571f,1.283f,true);
        RingWall(0x464f59,.571f,1.283f,1.543f,1.279f,true);
        RingWall(0x333d46,1.543f,1.279f,1.982f,1.281f,true);
        RingWall(0x2f3b44,1.982f,1.281f,2.295f,.369f,true);
        RbCap(0x20282e,Ring(0,2.294f,0),56,a=>Ring(a,2.294f,.384f),false);
        for(int i=0;i<42;i++){
            float a=Tau*i/42;
            Panel(0x63717c,Ring(a,2.270f,.382f),Ring(a+.039f,2.024f,1.277f),
                Ring(a+.068f,2.179f,1.277f),Ring(a+.030f,2.307f,.381f),true);
        }
        foreach(float d in new[]{.422f,1.143f,2.15f})
            Grid(0x677680,96,1,(u,v)=>Ring(Tau*u,d+.005f*v,Cowl333(d)+.002f),true);

        Begin("PW4168A cascade vanes and exhaust "+side,spar,nose,origin);
        for(int i=0;i<40;i++){
            float a=Tau*(i+.5f)/40;
            for(int j=0;j<6;j++){
                float d=2.916f+j*.092f;
                Panel(0x738087,Ring(a-.045f,d,1.326f),Ring(a+.050f,d,1.326f),
                    Ring(a+.052f,d+.053f,1.440f),Ring(a-.046f,d+.053f,1.440f),true);
            }
        }
        RingWall(0x545e67,2.84f,1.311f,4.36f,1.164f);
        RingWall(0x858582,3.714f,.907f,4.98f,.826f);
        RingWall(0x94928b,4.98f,.826f,5.908f,.704f);
        RingWall(0x6b685f,5.908f,.704f,6.103f,.663f);
        RingWall(key,6.103f,.663f,5.994f,.270f,true);
        RingWall(0x9e9588,5.981f,.268f,6.629f,.159f);
        RingWall(0x767267,6.629f,.159f,6.803f,.021f);
        for(int i=0;i<24;i++){
            float a=Tau*i/24;
            Rod(0x9fa6a8,Ring(a,4.958f,.830f),Ring(a,5.13f,.811f),.0104f,9);
        }
        reverser333[id]=Begin("PW4168A translating reverser sleeve "+side,spar,nose,origin);
        reverseOrigin333[id]=reverser333[id].localPosition;
        Grid(Cowl,110,42,(u,v)=>{
            float d=Mathf.Lerp(2.832f,4.95f,v);
            return Ring(Tau*u,d,Cowl333(d)+.002f);
        },true);
        RingWall(0x868e91,4.93f,1.203f,4.97f,1.176f);
        RingWall(0x5b6269,4.97f,1.176f,4.39f,1.210f,true);

        Begin("A330 PW pylon "+side,spar,nose,origin);
        foreach(int f in new[]{-1,1}){
            int face=f;
            Grid(0x8c9aa2,30,21,(u,v)=>{
                float d=1.023f+4.41f*u;
                var c=Ring(Mathf.PI*.5f,d,Cowl333(d)-.059f);
                var w=Foil333(side,Airbus333.EngineX,.099f+.515f*u,-1);
                return Vector3.Lerp(c,w,v)+V(face*.286f*Mathf.Pow(Mathf.Sin(Mathf.PI*u),.69f)*
                    (1+.45f*Mathf.Sin(v*Mathf.PI)),0,0);
            },f>0);
        }
        for(int i=0;i<2;i++){
            int inner=i==0?-side:side;
            float a=inner<0?2.80f:.34f;
            var p=Ring(a,1.11f,Cowl333(1.11f));
            Panel(0x80909b,p,p+V(.261f*inner,.173f,-.488f),p-Vector3.forward*.842f,p-Vector3.forward*.645f,true);
        }

        fan333[id]=Begin("PW4168A 34 titanium blades "+side,spar,nose,origin);
        RingWall(0x383d42,.733f,.013f,.912f,.146f);
        RingWall(0x41474c,.912f,.146f,1.219f,.266f);
        RingWall(0x4b5256,1.219f,.266f,1.606f,.341f);
        Grid(0xe5e4d8,43,4,(u,v)=>Ring(Tau*(1.20f*u+.05f)+.171f*v,
            .735f+.434f*Mathf.Pow(u,1.61f)-.017f*v,.016f+.223f*u));
        for(int blade=0;blade<34;blade++){
            float azimuth=Tau*blade/34;
            float Twist(float u)=>.131f*u*u-.096f*u;
            float Depth(float u,float v)=>1.238f+.177f*u+.241f*v-.077f*u*v;
            foreach(int f in new[]{-1,1}){
                int face=f;
                Grid(face>0?0x656b70:0x4c565d,19,11,(u,v)=>Ring(
                    azimuth+Twist(u)+Mathf.Lerp(.143f,.093f,u)*v,Depth(u,v)+face*.021f*Mathf.Sin(v*Mathf.PI),
                    Mathf.Lerp(.315f,Airbus333.FanRadius,u)),f>0);
            }
            const float span=.581f;
            float shroud=Mathf.Lerp(.315f,Airbus333.FanRadius,span);
            Grid(0x80868b,9,3,(u,v)=>Ring(azimuth+Twist(span)-.018f+.208f*u,
                Depth(span,.45f)+.083f*v,shroud-.032f+.064f*v));
        }
        Flush();
    }
    void PoseEngines333(float dt)
    {
        for(int i=0;i<2;i++){
            float rpm=N1757[i];
            spin333[i]=Mathf.Repeat(spin333[i]+rpm*6*2890*Mathf.Max(0,dt),360);
            fan333[i].localRotation=Quaternion.Euler(0,0,spin333[i]);
            reverser333[i].localPosition=reverseOrigin333[i]-Vector3.forward*(.625f*Reverse333);
            float amount=JetModel.Approach(warm333[i],rpm*rpm,dt,rpm>.35f?7.4f:24.5f);
            if(Mathf.Abs(amount-warm333[i])>.0001f){
                warm333[i]=amount;
                turbine333[i].SetColor("_EmissionColor",new Color(.336f,.115f,.030f)*(.176f*amount*amount));
            }
        }
    }
}
