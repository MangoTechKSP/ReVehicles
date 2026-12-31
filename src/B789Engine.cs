using UnityEngine;

internal sealed partial class Jet
{
    readonly Transform[] fan789=new Transform[2];
    readonly Material[] hot789=new Material[2];
    readonly float[] spin789=new float[2],heat789=new float[2];
    static readonly float[,] genxCowl789={
        {0,1.485f},{.107f,1.585f},{.273f,1.677f},{.621f,1.700f},
        {1.191f,1.699f},{1.87f,1.686f},{2.62f,1.657f},{3.44f,1.592f},
        {4.13f,1.489f},{4.68f,1.386f},{4.99f,1.316f}
    };
    float EngineOffset787=>stretch787?Boeing78X.EngineX:short787?Boeing788.EngineX:Boeing789.EngineX;
    Vector3 Lip789(int side)=>V(EngineOffset787*side,short787?Boeing788.EngineY:Boeing789.EngineY,
        Boeing789.Z(stretch787?Boeing78X.EngineStation:short787?Boeing788.EngineStation:Boeing789.EngineStation));

    void GEnx789(int side,Transform spar,Vector3 origin)
    {
        int id=side<0?0:1,hot=GE90Hot+id;
        var lip=Lip789(side);
        hot789[id]=Paint(hot);
        hot789[id].EnableKeyword("_EMISSION");
        hot789[id].SetColor("_EmissionColor",Color.black);
        Vector3 Ring(float a,float depth,float r)=>lip+V(r*Mathf.Cos(a),r*Mathf.Sin(a),-depth);
        void Duct(int mat,float from,float radius,float to,float end,bool inside=false,int cells=96)
        {
            Grid(mat,cells,4,(u,v)=>Ring(Tau*u,Mathf.Lerp(from,to,v),Mathf.Lerp(radius,end,v)),(to>from)!=inside);
        }

        Begin("GEnx-1B74/75 fan barrel "+side,spar,lip,origin);
        for(int i=1;i<genxCowl789.GetLength(0);i++){
            int j=i;
            Grid(i<=3?InletMetal:Cowl,112,i<4?8:6,(u,v)=>Ring(Tau*u,
                Mathf.Lerp(genxCowl789[j-1,0],genxCowl789[j,0],v),
                Mathf.Lerp(genxCowl789[j-1,1],genxCowl789[j,1],v*v*(3-2*v))),true);
        }
        Duct(InletMetal,0,1.485f,.126f,1.461f,true);
        Duct(0x626d74,.126f,1.461f,.534f,1.440f,true);
        Duct(0x343f47,.534f,1.440f,1.244f,1.421f,true);
        Duct(0x374148,1.244f,1.421f,2.072f,1.449f,true);
        Duct(0x242d34,2.072f,1.449f,2.33f,.37f,true);
        RbCap(0x263139,Ring(0,2.331f,0),64,a=>Ring(a,2.331f,.370f),false);
        for(int i=0;i<38;i++){
            float a=Tau*i/38;
            Panel(0x606b70,Ring(a,2.28f,.403f),Ring(a-.031f,2.031f,1.431f),
                Ring(a+.006f,2.161f,1.436f),Ring(a+.028f,2.319f,.413f),true);
        }
        for(int j=0;j<16;j++){
            int tooth=j;
            Vector3 Serration(float u,float v,float inset)
            {
                float angle=Tau*(tooth+u)/16;
                float height=Mathf.Pow(Mathf.Sin(Mathf.PI*u),1.54f)*v;
                return Ring(angle,4.99f+.351f*height,1.316f-.069f*height-inset);
            }
            Grid(0x434a50,12,6,(u,v)=>Serration(u,v,0),true);
            Grid(0x586169,12,5,(u,v)=>Serration(u,1-v,.031f),true);
            Grid(0x8a9091,12,2,(u,v)=>Serration(u,1,.031f*v),true);
        }
        Duct(0x424d54,4.98f,1.285f,4.61f,1.324f,true);
        Duct(0x848789,4.06f,.937f,5.15f,.891f);
        Duct(0x878986,5.15f,.891f,5.79f,.827f);
        Duct(0x7b7871,5.79f,.827f,6.04f,.760f);
        Duct(0x625d55,6.04f,.760f,6.123f,.724f);
        Duct(hot,6.123f,.724f,5.958f,.259f,true);
        Duct(0x9c9486,6.005f,.290f,6.58f,.164f);
        Duct(0x776d5d,6.58f,.164f,6.75f,.020f);
        foreach(float d in new[]{.651f,1.803f,3.282f,4.61f})
            Grid(0x657580,90,1,(u,v)=>Ring(Tau*u,d+.0053f*v,CowlRadius789(d)+.0024f),true);
        Flush();

        Begin("787 GEnx pylon "+side,spar,lip,origin);
        for(int j=-1;j<=1;j+=2){
            int face=j;
            Grid(0x8e9aa2,31,22,(u,v)=>{
                float d=1.023f+4.37f*u;
                Vector3 mount=Ring(Mathf.PI*.5f,d,CowlRadius789(d)-.075f);
                var wing=Foil789(side,EngineOffset787,.119f+.47f*u,-1);
                return Vector3.Lerp(mount,wing,v)+V(face*.278f*Mathf.Pow(Mathf.Sin(Mathf.PI*u),.75f)*
                    (1+.47f*Mathf.Sin(Mathf.PI*v)),0,0);
            },face>0);
        }
        Rod(Steel,lip+V(0,1.59f,-2.28f),Foil789(side,EngineOffset787,.365f,-1),.138f,24);
        Flush();

        fan789[id]=Begin("GEnx-1B 18 composite blades "+side,spar,lip,origin);
        Duct(0x383e42,.765f,.012f,.91f,.112f);
        Duct(0x434b4e,.91f,.112f,1.14f,.249f);
        Duct(0x3c454a,1.14f,.249f,1.49f,.342f);
        Duct(0x30383d,1.49f,.342f,1.71f,.365f);
        Grid(0xe0e0d5,39,4,(u,v)=>Ring(Tau*(1.18f*u+.05f)+.183f*v,
            .772f+.405f*Mathf.Pow(u,1.62f)-.016f*v,.016f+.239f*u));
        for(int i=0;i<18;i++){
            float azimuth=Tau*i/18;
            foreach(int j in new[]{-1,1}){
                int face=j;
                Grid(face>0?0x555e62:0x343c40,24,13,(u,v)=>{
                    float r=Mathf.Lerp(.328f,Boeing789.FanRadius,u);
                    float twist=.293f*u*u-.093f*u;
                    float chord=.222f+.079f*Mathf.Sin(Mathf.PI*u)-.016f*u;
                    float d=1.238f+.245f*u+.271f*v-.148f*u*v+face*.026f*Mathf.Sin(v*Mathf.PI);
                    return Ring(azimuth+twist+chord*v,d,r);
                },face>0);
            }
            Grid(0x747c7e,20,2,(u,v)=>Ring(azimuth+.293f*u*u-.093f*u+.014f*v,
                1.238f+.245f*u,Mathf.Lerp(.328f,Boeing789.FanRadius,u)),true);
        }
        Flush();
    }

    static float CowlRadius789(float depth)
    {
        int i=1;
        while(i<genxCowl789.GetLength(0)-1&&depth>genxCowl789[i,0])i++;
        float t=Mathf.InverseLerp(genxCowl789[i-1,0],genxCowl789[i,0],depth);
        return Mathf.Lerp(genxCowl789[i-1,1],genxCowl789[i,1],t*t*(3-2*t));
    }

    void PoseGEnx789(float dt)
    {
        for(int i=0;i<2;i++){
            float rpm=N1757[i];
            spin789[i]=Mathf.Repeat(spin789[i]+rpm*6*2560*Mathf.Max(0,dt),360);
            fan789[i].localRotation=Quaternion.Euler(0,0,spin789[i]);
            float heat=JetModel.Approach(heat789[i],rpm*rpm,dt,rpm>.31f?8:21);
            if(Mathf.Abs(heat-heat789[i])>.0001f){
                heat789[i]=heat;
                hot789[i].SetColor("_EmissionColor",new Color(.35f,.13f,.034f)*(.167f*heat*heat));
            }
        }
    }
}
