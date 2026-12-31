using UnityEngine;

internal sealed partial class Jet
{
    const int HotCf6=0x8f6048;
    readonly Material[] hot763=new Material[2];
    readonly float[] thermal763=new float[2];

    static Vector3 Lip763(int side)=>V(side*Boeing767.EngineX,Boeing767.EngineY,Boeing767.Z(Boeing767.EngineStation));

    // Installed profile for the CF6-80C2 on the 767 pylon. The nacelle
    // diameter and length are separate from the bare engine dimensions.
    static readonly float[,] cowl763={
        {0,1.247f},{.089f,1.327f},{.234f,1.375f},{.482f,1.395f},{.927f,1.395f},
        {1.508f,1.386f},{2.111f,1.365f},{2.777f,1.345f},{3.364f,1.309f},
        {3.832f,1.25f},{4.266f,1.191f}
    };

    void Engine763(int side,Transform parent,Vector3 origin)
    {
        int index=side<0?0:1,heat=HotCf6+index;
        hot763[index]=Paint(heat);hot763[index].EnableKeyword("_EMISSION");
        hot763[index].SetColor("_EmissionColor",Color.black);
        string engine=short767?"CF6-80C2B4F":"CF6-80C2B6F";
        var lip=Lip763(side);
        Vector3 Ring(float a,float d,float r)=>lip+V(Mathf.Cos(a)*r,Mathf.Sin(a)*r,-d);
        Vector3 Skin(float angle,float k,float offset=0){
            int j=Mathf.Min(cowl763.GetLength(0)-2,Mathf.FloorToInt(k));
            float t=k-j;
            float d=Mathf.Lerp(cowl763[j,0],cowl763[j+1,0],t);
            float r=Mathf.Lerp(cowl763[j,1],cowl763[j+1,1],t*t*(3-2*t));
            return Ring(angle,d,r+offset);
        }
        void Cone(int paint,float front,float r0,float aft,float r1,int segments=84,bool inside=false)
        {
            Grid(paint,segments,3,(u,v)=>Ring(Tau*u,Mathf.Lerp(front,aft,v),Mathf.Lerp(r0,r1,v)),(aft>=front)!=inside);
        }

        Begin(engine+" fan nacelle "+side,parent,lip,origin);
        for(int i=0;i<cowl763.GetLength(0)-1;i++){
            int k=i;
            Grid(i<3?InletMetal:Cowl,96,i<4?8:5,(u,v)=>Skin(Tau*u,k+v),true);
        }
        Cone(InletMetal,0,1.247f,.137f,1.223f,inside:true);
        Cone(0x565c61,.137f,1.223f,.812f,1.189f,inside:true);
        Cone(0x2e353e,.812f,1.189f,1.459f,1.218f,inside:true);
        Cone(0x282e35,1.459f,1.218f,1.617f,.347f,inside:true);
        RbCap(0x252a30,Ring(0,1.615f,0),72,a=>Ring(a,1.617f,.35f),false);
        for(int i=0;i<32;i++){
            float a=Tau*i/32;
            Panel(0x525b61,Ring(a,1.51f,.346f),Ring(a-.036f,1.485f,1.20f),
                Ring(a+.012f,1.578f,1.199f),Ring(a+.037f,1.588f,.349f),true);
        }
        Cone(0x54565a,4.266f,1.19f,4.383f,1.162f);
        Cone(0x7a8085,4.383f,1.162f,4.50f,1.051f);
        Cone(0x404951,4.50f,1.051f,4.136f,1.101f,inside:true);
        Cone(0x494a49,4.073f,.776f,4.54f,.75f);
        Cone(0x8f8880,4.54f,.75f,4.83f,.678f);
        Cone(0x9a8c7f,4.83f,.678f,5.248f,.561f);
        Cone(0x5e554e,5.248f,.561f,5.293f,.523f);
        Cone(heat,5.293f,.523f,5.011f,.224f,inside:true);
        Cone(0x998673,4.984f,.243f,5.649f,.146f);
        Cone(0x6a6159,5.649f,.146f,5.936f,.015f);
        Rod(0x5b5958,Ring(0,5.915f,0),Ring(0,5.966f,0),.015f,12);

        for(int i=0;i<21;i++){
            float a=Tau*i/21;
            var p=Ring(a,4.01f,.767f);
            var q=Ring(a+.057f,4.036f,1.174f);
            Panel(0x71777b,p,q,Ring(a+.084f,4.233f,1.145f),Ring(a+.021f,4.207f,.782f),true);
        }
        foreach(int segment in new[]{3,6,8}){
            int seam=segment;
            Grid(0x5c6771,90,1,(u,v)=>Skin(Tau*u,seam+.013f*v,.004f),true);
            for(int i=0;i<38;i++){
                float a=Tau*(i+.5f)/38;
                var p=Skin(a,seam+.004f,.002f);
                var q=Skin(a,seam+.004f,.005f);
                Rod(0xb7bec1,p,q,.004f,6);
            }
        }
        for(int sign=-1;sign<=1;sign+=2){
            float a=sign>0?1.396f:1.787f;
            Grid(0x59666e,1,27,(u,v)=>Skin(a+.009f*u,3.71f+6.22f*v,.004f),true);
            var p=Skin(sign>0?.04f:Mathf.PI-.04f,6.25f,.004f);
            Box(0x7d8990,p,V(.012f,.125f,.235f));
            Rod(Al,p+V(sign*.01f,.032f,-.062f),p+V(sign*.012f,.031f,.043f),.009f,9);
        }

        Begin("767 CF6 pylon "+side,parent,lip,origin);
        Vector3 Pylon(float angle,float t){
            float w=.083f+.283f*Mathf.Sin(Mathf.PI*t);
            float x=lip.x+w*Mathf.Cos(Tau*angle);
            Vector3 mount=Foil763(side,Mathf.Abs(x),.28f+.212f*t,-1);
            float y=Mathf.Lerp(lip.y+1.353f,mount.y+.072f,t)+.156f*Mathf.Sin(Tau*angle)*Mathf.Sin(Mathf.PI*t);
            return V(x,y,Mathf.Lerp(lip.z-1.058f,mount.z,t));
        }
        Grid(Al,30,36,Pylon,true);
        for(int rib=1;rib<=3;rib++){
            float from=.237f*rib;
            Grid(0x656f76,30,2,(u,v)=>Pylon(u,from+.009f*v)+V(0,.004f,0),true);
        }

        fans763[index]=Begin(engine+" 38-blade rotor "+side,parent,lip,origin);
        for(int blade=0;blade<38;blade++){
            float theta=Tau*blade/38;
            Vector3 Blade(float chord,float span,int face){
                float r=Mathf.Lerp(.349f,Boeing767.FanRadius,span);
                float sweep=theta+(.54f-chord)*(.187f-.056f*span)-.164f*span+.078f*span*span;
                float camber=4*chord*(1-chord);
                return Ring(sweep,1.074f+.127f*span+chord*(.32f-.176f*span)-.049f*camber+.011f*face*camber,r);
            }
            Grid(0x636e77,7,16,(u,v)=>Blade(u,v,1),true);
            Grid(0x343d4a,7,16,(u,v)=>Blade(u,v,-1));
            Grid(InletMetal,2,16,(u,v)=>Blade(.047f*u,v,-1)+Vector3.forward*.003f);
            Grid(0x6d7880,7,1,(u,v)=>Vector3.Lerp(Blade(u,1,-1),Blade(u,1,1),v),true);
        }
        Vector3 Spinner(float a,float t,float offset=0)=>Ring(a,.642f+.461f*t,
            .353f*Mathf.Sin(t*Mathf.PI*.5f)+offset);
        Grid(0x252d32,56,18,(u,v)=>Spinner(Tau*u,.003f+.997f*v),true);
        Grid(White,65,2,(u,v)=>Spinner(Tau*(.06f+1.33f*u),.018f+.864f*u+.028f*(v-.5f),.003f),true);
        Rod(0x292d31,Spinner(0,0),Spinner(0,0)+V(0,0,.003f),.004f,12);
        Flush();
    }

    void Heat763(float dt)
    {
        for(int i=0;i<2;i++){
            float old=thermal763[i],rpm=N1757[i];
            float value=thermal763[i]=Mathf.MoveTowards(old,rpm,Mathf.Max(dt,0)*(rpm>old?.11f:.036f));
            if(old==value||(old<.54f&&value<.54f))continue;
            float light=Mathf.InverseLerp(.54f,1,value);
            hot763[i].SetColor("_EmissionColor",new Color(.164f,.042f,.013f)*light*light);
        }
    }
}
