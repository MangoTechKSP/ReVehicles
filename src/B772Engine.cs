using UnityEngine;

internal sealed partial class Jet
{
    // PW4000-112 with the rounded inlet, fan cowl barrel and stepped
    // bypass and primary nozzles visible on the 777-222ER.
    static readonly float[,] pw4090Cowl={
        {0,1.501f},{.104f,1.605f},{.265f,1.689f},{.591f,1.729f},
        {1.126f,1.732f},{1.9f,1.723f},{2.71f,1.683f},{3.47f,1.629f},
        {4.26f,1.548f},{4.87f,1.434f},{5.24f,1.368f}
    };

    void Engine772(int side,Transform parent,Vector3 origin)
    {
        var lip=Lip77w(side);
        int id=side<0?0:1,hot=GE90Hot+id;
        hot77w[id]=Paint(hot);
        hot77w[id].EnableKeyword("_EMISSION");
        hot77w[id].SetColor("_EmissionColor",Color.black);

        Vector3 Ring(float azimuth,float depth,float radius)=>lip+V(radius*Mathf.Cos(azimuth),radius*Mathf.Sin(azimuth),-depth);
        void Duct(int color,float a,float ra,float b,float rb,bool inside=false,int cells=96)
        {
            Grid(color,cells,4,(u,v)=>Ring(Tau*u,Mathf.Lerp(a,b,v),Mathf.Lerp(ra,rb,v)),(b>=a)!=inside);
        }

        Begin("PW4090 fan cowl "+side,parent,lip,origin);
        for(int i=1;i<pw4090Cowl.GetLength(0);i++){
            int row=i;
            Grid(i<4?InletMetal:Cowl,104,i<5?9:6,(u,v)=>Ring(Tau*u,
                Mathf.Lerp(pw4090Cowl[row-1,0],pw4090Cowl[row,0],v),
                Mathf.Lerp(pw4090Cowl[row-1,1],pw4090Cowl[row,1],v*v*(3-2*v))),true);
        }
        Duct(InletMetal,0,1.501f,.136f,1.479f,true);
        Duct(0x596369,.136f,1.479f,.644f,1.447f,true);
        Duct(0x2f383f,.644f,1.447f,1.44f,1.432f,true);
        Duct(0x40494f,1.44f,1.432f,2.04f,1.452f,true);
        Duct(0x242c34,2.04f,1.452f,2.28f,.361f,true);
        RbCap(0x252c31,Ring(0,2.282f,0),60,a=>Ring(a,2.281f,.362f),false);
        for(int i=0;i<42;i++){
            float a=Tau*i/42;
            Panel(0x71797d,Ring(a,2.19f,.385f),Ring(a-.028f,2.03f,1.446f),
                Ring(a+.008f,2.15f,1.444f),Ring(a+.037f,2.25f,.385f),true);
        }
        Duct(0x525c62,5.24f,1.368f,5.46f,1.316f);
        Duct(0x979897,5.46f,1.316f,5.534f,1.274f);
        Duct(0x37414a,5.534f,1.274f,5.11f,1.323f,true);
        Duct(0x848888,4.91f,.982f,5.56f,.914f);
        Duct(0x8c8f8b,5.56f,.914f,6.07f,.826f);
        Duct(0x686862,6.07f,.826f,6.28f,.759f);
        Duct(0x72655c,6.28f,.759f,6.34f,.688f);
        Duct(hot,6.34f,.688f,6.02f,.237f,true);
        Duct(0x9e9689,6.02f,.251f,6.54f,.132f);
        Duct(0x70665b,6.54f,.132f,6.73f,.017f);
        foreach(float depth in new[]{.62f,2.27f,3.82f,4.88f})
            Grid(0x778690,79,2,(u,v)=>Ring(Tau*u,depth+.007f*v,PwCowlRadius(depth)+.0025f),true);

        for(int s=-1;s<=1;s+=2){
            float a=s>0?-.55f:-2.586f;
            for(int j=0;j<5;j++){
                float d=2.54f+.292f*j;
                var p=Ring(a,d,PwCowlRadius(d)+.018f);
                var normal=V(Mathf.Cos(a),Mathf.Sin(a),0);
                Rod(0x8d9a9f,p,p+normal*.012f,.018f,11);
            }
        }
        Flush();

        Begin("777 PW4090 pylon "+side,parent,lip,origin);
        for(int face=-1;face<=1;face+=2)
            Grid(0xa4adb3,27,19,(u,v)=>{
                float d=.97f+4.94f*u;
                var p=Vector3.Lerp(Ring(Mathf.PI*.5f,d,PwCowlRadius(d)-.027f),
                    Foil77w(side,Boeing777.EngineX,.12f+.39f*u,-1),v);
                return p+Vector3.right*(face*.272f*Mathf.Pow(Mathf.Sin(Mathf.PI*u),.62f)*(1+.44f*Mathf.Sin(Mathf.PI*v)));
            },face>0);
        Rod(0x6b757e,lip+V(0,1.682f,-2.35f),Foil77w(side,Boeing777.EngineX,.384f,-1),.124f,21);
        Flush();

        fans77w[id]=Begin("PW4090 22-blade fan "+side,parent,lip,origin);
        Duct(0x474d50,.673f,.014f,.711f,.097f);
        Duct(0x4f565b,.711f,.097f,.862f,.186f);
        Duct(0x4c5459,.862f,.186f,1.183f,.265f);
        Duct(0x3f484d,1.183f,.265f,1.551f,.342f);
        Duct(0x384148,1.551f,.342f,1.791f,.359f);
        Grid(0xd9d9cc,42,4,(u,v)=>{
            float r=.017f+.249f*u,a=Tau*(1.12f*u+.082f)+.16f*v;
            return Ring(a,.679f+.50f*Mathf.Pow(u,1.78f)-.013f*v,r);
        });
        for(int i=0;i<22;i++){
            float azimuth=Tau*i/22;
            foreach(int face in new[]{-1,1})
                Grid(face>0?0x777c7d:0x4f585d,21,12,(u,v)=>{
                    float r=Mathf.Lerp(.323f,Boeing772.FanRadius,u);
                    float sweep=.143f*u+.122f*u*u;
                    float chord=.219f+.037f*Mathf.Sin(Mathf.PI*u)-.017f*u*u;
                    float depth=1.323f+.264f*u+.264f*v-.143f*u*v+.02f*face*Mathf.Sin(Mathf.PI*v);
                    return Ring(azimuth+sweep+chord*v,depth,r);
                },face>0);
            Grid(0x9a9e9e,20,2,(u,v)=>Ring(azimuth+.143f*u+.122f*u*u+.010f*v,
                1.322f+.264f*u,Mathf.Lerp(.323f,Boeing772.FanRadius,u)),true);
        }
        Flush();
    }

    static float PwCowlRadius(float depth)
    {
        int i=1;
        while(i<pw4090Cowl.GetLength(0)-1&&depth>pw4090Cowl[i,0])i++;
        float a=Mathf.InverseLerp(pw4090Cowl[i-1,0],pw4090Cowl[i,0],depth);
        return Mathf.Lerp(pw4090Cowl[i-1,1],pw4090Cowl[i,1],a*a*(3-2*a));
    }
}
