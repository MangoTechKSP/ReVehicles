using UnityEngine;

internal sealed partial class Jet
{
    const int GE90Hot=0x84624e;
    readonly Transform[] fans77w=new Transform[2];
    readonly Material[] hot77w=new Material[2];
    readonly float[] angle77w=new float[2],temperature77w=new float[2];

    Vector3 Lip77w(int side)=>V(side*Boeing777.EngineX,short777?Boeing772.EngineY:Boeing777.EngineY,
        short777?Boeing772.Z(Boeing772.EngineStation):Boeing777.Z(Boeing777.EngineStation));
    static readonly float[,] ge90Profile={
        {0,1.777f},{.104f,1.867f},{.313f,1.938f},{.639f,1.982f},
        {1.227f,1.98f},{2.00f,1.957f},{2.86f,1.917f},{3.66f,1.883f},
        {4.46f,1.837f},{5.21f,1.742f},{5.77f,1.648f},{6.011f,1.575f}
    };

    void Engine77w(int side,Transform parent,Vector3 origin)
    {
        var lip=Lip77w(side);
        int id=side<0?0:1;
        int hot=GE90Hot+id;
        hot77w[id]=Paint(hot);
        hot77w[id].EnableKeyword("_EMISSION");
        hot77w[id].SetColor("_EmissionColor",Color.black);
        Vector3 Ring(float angle,float depth,float radius)=>lip+V(radius*Mathf.Cos(angle),radius*Mathf.Sin(angle),-depth);
        void Cone(int color,float d0,float r0,float d1,float r1,bool inside=false,int sides=100)
        {
            Grid(color,sides,3,(u,v)=>Ring(Tau*u,Mathf.Lerp(d0,d1,v),Mathf.Lerp(r0,r1,v)),(d1>=d0)!=inside);
        }

        Begin("GE90-115B fan cowl "+side,parent,lip,origin);
        for(int i=0;i<ge90Profile.GetLength(0)-1;i++){
            int row=i;
            Grid(i<3?InletMetal:Cowl,112,i<4?8:5,(u,v)=>Ring(Tau*u,
                Mathf.Lerp(ge90Profile[row,0],ge90Profile[row+1,0],v),
                Mathf.Lerp(ge90Profile[row,1],ge90Profile[row+1,1],v*v*(3-2*v))),true);
        }
        Cone(InletMetal,0,1.777f,.115f,1.745f,true);
        Cone(0x626b72,.115f,1.745f,.615f,1.672f,true);
        Cone(0x3d464e,.615f,1.672f,1.28f,1.637f,true);
        Cone(0x303a41,1.28f,1.637f,2.16f,1.663f,true);
        Cone(0x2a333a,2.16f,1.663f,2.385f,.432f,true);
        RbCap(0x252c33,Ring(0,2.38f,0),76,a=>Ring(a,2.382f,.435f),false);
        for(int i=0;i<42;i++){
            float a=Tau*i/42;
            Panel(0x58636c,Ring(a,2.265f,.45f),Ring(a-.033f,2.113f,1.639f),
                Ring(a+.004f,2.21f,1.634f),Ring(a+.037f,2.307f,.449f),true);
        }
        Cone(0x50555a,6.011f,1.575f,6.17f,1.532f);
        Cone(0x91979b,6.17f,1.532f,6.26f,1.419f);
        Cone(0x3d4448,6.26f,1.419f,5.83f,1.523f,true);
        Cone(0x525b61,5.61f,1.108f,6.25f,1.041f);
        Cone(0x85827b,6.25f,1.041f,6.698f,.983f);
        Cone(0x928a7e,6.698f,.983f,7.20f,.858f);
        Cone(0x5a514a,7.20f,.858f,7.35f,.745f);
        Cone(hot,7.35f,.745f,7.044f,.276f,true);
        Cone(0xaaa094,6.981f,.292f,7.70f,.196f);
        Cone(0x736b63,7.70f,.196f,8.045f,.025f);
        for(int j=0;j<18;j++){
            float a=Tau*j/18;
            Rod(0x677078,Ring(a,6.14f,1.383f),Ring(a+.024f,5.89f,1.057f),.020f,9);
        }

        foreach(float d in new[]{.72f,2.49f,4.22f,5.42f})
            Grid(0x697f8a,84,1,(u,v)=>Ring(u*Tau,d+.0055f*v,Radius77w(d)+.0024f));
        for(int j=0;j<8;j++){
            float a=(.65f+.511f*j)*side;
            var p=Ring(a,3.151f,Radius77w(3.151f)+.008f);
            Vector3 normal=V(Mathf.Cos(a),Mathf.Sin(a),0);
            Rod(0x8d9caa,p,p+normal*.023f,.015f,12);
        }
        Flush();

        Begin("777 GE90 pylon "+side,parent,lip,origin);
        for(int face=-1;face<=1;face+=2)
            Grid(0x959fa8,30,20,(u,v)=>{
                float d=1.14f+5.36f*u;
                var basePoint=Ring(Mathf.PI*.5f,d,Radius77w(d)-.063f);
                Vector3 attach=Foil77w(side,Boeing777.EngineX,.16f+.332f*u,-1);
                Vector3 p=Vector3.Lerp(basePoint,attach,v);
                float half=.29f*Mathf.Pow(Mathf.Sin(Mathf.PI*u),.65f)*(1+.5f*Mathf.Sin(Mathf.PI*v));
                return p+Vector3.right*(face*half);
            },face>0);
        Rod(Steel,lip+V(side*.015f,1.879f,-2.4f),Foil77w(side,Boeing777.EngineX,.391f,-1),.138f,24);
        Flush();

        fans77w[id]=Begin("GE90-115B 22-blade fan "+side,parent,lip,origin);
        Cone(0x343b40,.968f,.005f,1.074f,.165f);
        Cone(0x343b40,1.074f,.165f,1.283f,.351f);
        Cone(0x495159,1.283f,.351f,1.64f,.434f);
        Cone(0x323941,1.64f,.434f,1.904f,.432f);
        Grid(0xe6e3d8,40,4,(u,v)=>{
            float r=.014f+.366f*u;
            float a=2.2f+Tau*(.1f+1.26f*u)+.153f*v;
            return Ring(a,.976f+.438f*Mathf.Pow(u,1.66f)-.007f*v,r);
        },false);
        for(int i=0;i<22;i++){
            float start=Tau*i/22;
            foreach(int f in new[]{-1,1})
                Grid(f>0?0x565e62:0x414849,19,10,(u,v)=>{
                    float r=Mathf.Lerp(.376f,Boeing777.FanRadius,u);
                    float sweep=.319f*u*u-.087f*u;
                    float chord=Mathf.Lerp(.162f,.263f,Mathf.Sin(u*Mathf.PI*.74f))*(1-.12f*u);
                    float depth=1.374f+.297f*u+.244f*v-.193f*u*v+.024f*f*Mathf.Sin(Mathf.PI*v);
                    return Ring(start+sweep+chord*v,depth,r);
                },f>0);
            Grid(0x858b89,18,2,(u,v)=>Ring(start+.319f*u*u-.087f*u+.012f*v,1.371f+.297f*u,
                Mathf.Lerp(.376f,Boeing777.FanRadius,u)),true);
        }
        Flush();
    }

    static float Radius77w(float d)
    {
        int i=1;
        while(i<ge90Profile.GetLength(0)-1&&d>ge90Profile[i,0])i++;
        float t=Mathf.InverseLerp(ge90Profile[i-1,0],ge90Profile[i,0],d);
        return Mathf.Lerp(ge90Profile[i-1,1],ge90Profile[i,1],t*t*(3-2*t));
    }

    void PoseEngines77w(float dt)
    {
        for(int i=0;i<2;i++){
            if(!fans77w[i])continue;
            float rpm=N1757[i];
            angle77w[i]=Mathf.Repeat(angle77w[i]+rpm*6*(short777?2900:2355)*Mathf.Max(0,dt),360);
            fans77w[i].localRotation=Quaternion.Euler(0,0,angle77w[i]);
            float heat=JetModel.Approach(temperature77w[i],rpm*rpm,dt,rpm>.30f?9:19);
            if(Mathf.Abs(heat-temperature77w[i])>.0001f){
                temperature77w[i]=heat;
                hot77w[i].SetColor("_EmissionColor",new Color(.34f,.113f,.034f)*(.18f*heat*heat));
            }
        }
    }
}
