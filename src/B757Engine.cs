using UnityEngine;

internal sealed partial class Jet
{
    Vector3 Lip757(int side)=>long757?V(side*Boeing757Long.EngineX,Boeing757Long.EngineY,Boeing757Long.Z(Boeing757Long.EngineStation)):
        V(side*Boeing757.EngineX,Boeing757.EngineY,Boeing757.Z(Boeing757.EngineStation));
    string EngineName757=>long757?"PW2043":"PW2037";
    const int PwHot=0x937a5b;
    readonly Material[] hot757=new Material[2];
    readonly float[] temperature757=new float[2];
    const float PW2037Tip=78.5f*.0254f*.5f;
    static readonly float[,] nacelle757={
        {0,1.13f},{.095f,1.225f},{.286f,1.298f},{.54f,1.329f},
        {.959f,1.345f},{1.49f,1.341f},{2.13f,1.318f},{2.76f,1.284f},
        {3.34f,1.218f},{3.92f,1.174f},{4.186f,1.109f}
    };

    void PW2037(int side,Transform wing,Vector3 origin)
    {
        int number=side<0?0:1;
        int hotKey=PwHot+number;
        hot757[number]=Paint(hotKey);
        hot757[number].EnableKeyword("_EMISSION");
        hot757[number].SetColor("_EmissionColor",Color.black);
        Vector3 lip=Lip757(side);
        var cowl=Begin(EngineName757+" fan cowl "+side,wing,lip,origin);
        Vector3 Circle(float angle,float station,float radius)=>lip+RbCircle(angle,station,radius);
        const int around=96;
        float Shape(int k,int col,float t){
            int last=nacelle757.GetLength(0)-1;
            float a=nacelle757[k,col],b=nacelle757[k+1,col];
            float blend=t*t*(3-2*t);
            float m=.5f*(b-nacelle757[Mathf.Max(0,k-1),col]);
            float n=.5f*(nacelle757[Mathf.Min(last,k+2),col]-a);
            return Mathf.Clamp(Mathf.Lerp(a,b,blend)+t*(1-t)*((1-t)*m-t*n),Mathf.Min(a,b),Mathf.Max(a,b));
        }
        Vector3 Skin(float angle,float ring,float surplus=0){
            int k=Mathf.Min(nacelle757.GetLength(0)-2,Mathf.FloorToInt(ring));
            return Circle(angle,Shape(k,0,ring-k),Shape(k,1,ring-k)+surplus);
        }
        void SkinRing(int color,float a,float b,int divisions){
            Grid(color,around,divisions,(u,v)=>Skin(Tau*u,Mathf.Lerp(b,a,v)));
        }
        SkinRing(InletMetal,0,2.113f,13);
        SkinRing(Cowl,2.113f,6.013f,15);
        SkinRing(0x333942,6.013f,6.028f,1);
        SkinRing(Cowl,6.028f,9.56f,12);
        SkinRing(InletMetal,9.56f,10,5);
        void Tube(int color,float a,float ra,float b,float rb,int sections=80)
        {
            Grid(color,sections,3,(u,v)=>Circle(Tau*u,Mathf.Lerp(a,b,v),Mathf.Lerp(ra,rb,v)));
        }
        Tube(InletMetal,0,1.13f,.058f,1.067f);
        Tube(0x828d94,.058f,1.067f,.34f,1.013f);
        Tube(0x606b74,.34f,1.013f,.75f,1.001f);
        Tube(0x323b45,.75f,1.001f,1.11f,1.009f);
        Tube(0x252e39,1.11f,1.009f,1.594f,1.039f);
        Tube(0x1e242b,1.594f,1.039f,1.605f,.287f);
        Tube(0x7c8386,4.222f,1.086f,4.186f,1.109f);
        Tube(0x999d9a,4.222f,1.060f,4.222f,1.086f);
        Tube(0x4b5357,4.222f,1.060f,3.853f,1.123f);
        Tube(0x252a2b,3.853f,1.123f,3.48f,.698f);
        Tube(0x827971,4.505f,.671f,3.916f,.741f);
        Tube(0xada093,5.214f,.622f,4.505f,.671f);
        Tube(0x6f635a,5.238f,.586f,5.214f,.622f);
        Tube(0x3f3b38,5.238f,.586f,4.967f,.613f);
        Tube(hotKey,4.967f,.613f,4.837f,.303f);
        Tube(0x7c6f60,5.349f,.219f,4.798f,.325f,56);
        Tube(0x85776d,5.632f,.023f,5.349f,.219f,56);
        RbCap(0x7a6d62,lip-Vector3.forward*5.632f,56,t=>Circle(t,5.632f,.023f),true);
        for(int j=0;j<28;j++){
            float a=Tau*j/28;
            Panel(0x424b55,Circle(a,1.575f,.289f),Circle(a+.016f,1.575f,1.035f),
                Circle(a+.065f,1.594f,1.035f),Circle(a+.035f,1.594f,.289f),true);
        }

        // Fine anti-ice lap joint and the two translating-sleeve reverser rails.
        for(int i=0;i<60;i++){
            float a=Tau*(i+.5f)/60;
            var p=Skin(a,2.113f,.002f);
            var normal=V(Mathf.Cos(a),Mathf.Sin(a),0);
            Rod(Al,p-normal*.002f,p+normal*.003f,.0046f,6);
        }
        for(int s=-1;s<=1;s+=2){
            float crown=Mathf.PI/2+s*.115f,keel=-Mathf.PI/2+s*.085f;
            Grid(0x46535c,1,22,(u,v)=>Skin(crown+.007f*u,3.1f+6.1f*v,.002f));
            Grid(0x4a545b,1,22,(u,v)=>Skin(keel+.008f*u,3.1f+6.1f*v,.002f));
            for(int k=0;k<4;k++){
                var p=Skin(keel+.018f*s,3.83f+1.07f*k,.004f);
                Box(0x39434a,p,V(.078f,.017f,.112f),Quaternion.Euler(0,0,90+keel*Mathf.Rad2Deg));
            }
            float sector=s>0?.021f:Mathf.PI-.021f;
            Vector3 Plate(float a,float r)=>Skin(sector+.069f*Mathf.Sin(a)*r,4.15f+.627f*Mathf.Cos(a)*r,.003f);
            Grid(0x8d9699,27,1,(u,v)=>Plate(Tau*u,.955f+.045f*v));
            var edge=Plate(0,.83f);
            Box(Al,edge,V(.013f,.031f,.088f));
        }

        Begin(EngineName757+" pylon "+side,wing,lip,origin);
        Vector3 Pylon(float u,float t){
            float angle=Tau*u;
            float w=.073f+.194f*Mathf.Sin(Mathf.PI*t);
            float x=lip.x+w*Mathf.Cos(angle);
            var top=Foil757(side,Mathf.Abs(x),.11f+.36f*t,-1);
            float z=Mathf.Lerp(lip.z-.83f,top.z,t);
            float y=Mathf.Lerp(lip.y+1.32f,top.y+.035f,t)+.242f*Mathf.Sin(angle)*Mathf.Sin(Mathf.PI*t);
            return V(x,y,z);
        }
        Grid(Al,28,36,Pylon,true);
        for(int i=0;i<=2;i++){
            float start=.18f+i*.279f;
            Grid(0x6a7480,26,2,(u,v)=>Pylon(u,start+.012f*v)+V(0,.002f,0),true);
        }
        rotor757[number]=Begin(EngineName757+" fan rotor "+side,wing,lip,origin);
        const int blades=36;
        for(int i=0;i<blades;i++){
            float angle=Tau*i/blades;
            Vector3 B(float u,float v,float face){
                float camber=4*u*(1-u);
                float r=Mathf.Lerp(.303f,PW2037Tip,v);
                float a=angle-.133f*v+.093f*v*v+(.46f-u)*(.149f-.043f*v)+.037f*camber;
                return Circle(a,1.026f+.11f*v+u*(.294f-.126f*v)-camber*.039f+.009f*face*camber,r);
            }
            Grid(0x56616a,7,13,(u,v)=>B(u,v,1));
            Grid(0x373f47,7,13,(u,v)=>B(u,v,-1),true);
            Grid(InletMetal,2,13,(u,v)=>B(u*.044f,v,-1)-V(0,0,.002f),true);
            Grid(0x77838c,5,1,(u,v)=>B(u,1,2*v-1));
        }
        Tube(0x23282c,1.522f,.316f,.998f,.306f,48);
        Vector3 Hub(float a,float u,float dr=0)=>Circle(a,.614f+.388f*u,Mathf.Sin(u*Mathf.PI*.5f)*.301f+dr);
        Grid(0x21272e,52,12,(u,v)=>Hub(Tau*u,.003f+.997f*v),true);
        RbCap(0x21272e,Hub(0,0),52,a=>Hub(a,.003f),false);
        Grid(White,56,2,(u,v)=>Hub(Tau*(1.28f*u+.089f),.02f+.832f*u+(v-.5f)*(.018f+.057f*u),.002f),true);
        Flush();
    }
}

internal sealed partial class Jet
{
    void Heat757(float dt)
    {
        for(int i=0;i<hot757.Length;i++){
            var material=hot757[i];
            if(!material)continue;
            float old=temperature757[i],rpm=N1757[i];
            float temperature=temperature757[i]=Mathf.MoveTowards(old,rpm,Mathf.Max(0,dt)*(rpm>old?.115f:.033f));
            if(temperature==old||(old<.55f&&temperature<.55f))continue;
            float hot=Mathf.InverseLerp(.55f,1,temperature);
            material.SetColor("_EmissionColor",new Color(.15f,.037f,.011f)*hot*hot);
        }
    }

    internal readonly float[] N1757=new float[2],FuelFlow757=new float[2];
    internal int Power757Cutoff;
}
