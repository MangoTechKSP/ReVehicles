using UnityEngine;

internal sealed partial class Jet
{
    // D6-58325-7 Rev C, 2-14 and 2-19. The 61 inch circular fan sits
    // behind a rolled inlet and an outer shell with a broad, relieved keel.
    float NgMountY=>NgEngineY-(plainNg?.025f:0);
    internal const float NgEngineX=4.83f,NgEngineY=-1.717f,NgEngineZ=2.96f;
    internal const float NgFanRadius=61f*.0254f*.5f;
    internal static Vector3 NgSection(float angle,float r,float z,float relief)
    {
        float sn=Mathf.Sin(angle),cs=Mathf.Cos(angle),low=Mathf.Max(0,-sn);
        float cheek=.864f*relief*low*low*(2-low);
        return V(cs*(r+cheek),r*sn+relief*Mathf.Pow(low,5.75f),z);
    }
    internal static Vector3 NgBlade(float sector,float u,float v,float side)
    {
        float r=Mathf.Lerp(.217f,NgFanRadius,v);
        float sweep=.027f*v-.047f*Mathf.Sin(Mathf.PI*v);
        float a=sector+sweep+Mathf.Lerp(.392f,.143f,v)*u+.012f*Mathf.Sin(Mathf.PI*u);
        float z=.883f-.085f*v-.238f*u+.052f*Mathf.Sin(Mathf.PI*u);
        float half=.0013f+(.009f-.005f*v)*Mathf.Sin(Mathf.PI*u);
        return V(r*Mathf.Cos(a),r*Mathf.Sin(a),z+side*half);
    }
    void Cfm56(Transform wing,Vector3 origin,int s)
    {
        Vector3 c=V(s*NgEngineX,NgMountY,NgEngineZ);
        Begin(six?"CFM56-7B22":er?"CFM56-7B27":seven?"CFM56-7B24":"CFM56-7B26",wing,c,origin);
        // The pylon spine is limited by the suction surface. Wing flex
        // carries the spinner, engine and fairings in the same frame.
        float[] rail={-3.02f,-2.54f,-2.11f,-1.65f,-1.14f,-.59f,-.18f,.18f,.47f,.71f};
        float[] top={1.13f,1.37f,1.53f,1.61f,1.58f,1.49f,1.39f,1.28f,1.166f,1.083f};
        float[] lower={1.037f,.743f,.553f,.539f,.656f,.854f,.979f,1.012f,1.043f,1.076f};
        float[] half={.017f,.096f,.18f,.232f,.223f,.211f,.186f,.141f,.077f,.014f};
        Vector3 Pylon(float angle,float along){
            int i=Mathf.Min(8,Mathf.FloorToInt(along));
            float h=along-i;
            float Sample(float[] series)=>Mathf.Lerp(series[i],series[i+1],h);
            float x=Mathf.Cos(angle),y=Mathf.Sin(angle);
            float dx=Sample(half)*Mathf.Sign(x)*Mathf.Pow(Mathf.Abs(x),.72f);
            float span=Mathf.Abs(c.x+dx),z=c.z+Sample(rail);
            float lead=Foil(s,span,0,0).z;
            float t=Mathf.InverseLerp(lead,Foil(s,span,1,0).z,z);
            float cap=Foil(s,span,t,1).y-.032f+Mathf.Max(0,z-lead)*.09f;
            float high=Mathf.Min(c.y+Sample(top),cap);
            float low=Mathf.Min(c.y+Sample(lower),high-.007f);
            return V(c.x+dx,Mathf.Lerp(low,high,.5f+.5f*Mathf.Sign(y)*Mathf.Pow(Mathf.Abs(y),.68f)),z);
        }
        Grid(Al,32,45,(u,v)=>Pylon(Tau*u,9*v));
        foreach(int k in new[]{0,9}){
            var axis=(Pylon(0,k)+Pylon(Mathf.PI,k))*.5f;
            Grid(Steel,32,1,(u,v)=>Vector3.Lerp(axis,Pylon(Tau*u,k),v),k==9);
        }
        foreach(int k in new[]{2,5,7})
            Grid(0x67707a,32,1,(u,v)=>Pylon(Tau*u,k+.018f*v)+V(.002f*Mathf.Cos(Tau*u),.002f*Mathf.Sin(Tau*u),0));

        // Separate core plug, tailpipe, splitter and unbroken bypass nozzle.
        void Ring(int key,float z0,float r0,float z1,float r1,float a=0,float b=0){
            Grid(key,96,1,(u,v)=>c+NgSection(Tau*u,Mathf.Lerp(r0,r1,v),Mathf.Lerp(z0,z1,v),Mathf.Lerp(a,b,v)));
        }
        Ring(0x3f4348,-2.836f,.009f,-2.586f,.141f);
        Ring(0x525051,-2.586f,.141f,-2.27f,.205f);
        Ring(0x2e3035,-2.27f,.205f,-1.941f,.236f);
        Ring(0x15181e,-1.941f,.236f,-1.912f,.391f);
        Ring(0x323740,-1.912f,.391f,-2.421f,.409f);
        Ring(Al,-2.421f,.409f,-2.421f,.431f);
        Ring(0x777066,-2.421f,.431f,-2.26f,.472f);
        Ring(0x867f79,-2.26f,.472f,-1.88f,.54f);
        Ring(Steel,-1.88f,.54f,-1.86f,.542f);
        Ring(0x595b5d,-1.86f,.542f,-1.22f,.589f);
        Ring(Dark,-1.22f,.589f,-.862f,.627f);
        Ring(0x10121b,-.862f,.627f,-.862f,.856f);
        Ring(0x393f48,-.862f,.856f,-1.366f,.839f,0,.006f);
        Ring(Al,-1.366f,.839f,-1.366f,.863f,.006f,.007f);
        Ring(0x939ca3,-1.366f,.863f,-1.256f,.902f,.007f,.022f);
        Ring(Cowl,-1.256f,.902f,-.96f,.972f,.022f,.068f);
        Ring(Cowl,-.96f,.972f,-.481f,1.045f,.068f,.142f);
        Ring(Steel,-.481f,1.045f,-.471f,1.046f,.142f,.142f);
        Ring(Cowl,-.471f,1.046f,.063f,1.074f,.142f,.166f);
        Ring(Guard,.063f,1.074f,.073f,1.074f,.166f,.166f);
        Ring(Cowl,.073f,1.074f,.991f,1.08f,.166f,.171f);
        Ring(Al,.991f,1.08f,1.005f,1.08f,.171f,.171f);
        Ring(Cowl,1.005f,1.08f,1.191f,1.065f,.171f,.156f);
        float[] zLip={1.191f,1.301f,1.393f,1.453f,1.47f,1.459f,1.416f,1.36f,1.271f,1.187f};
        float[] rLip={1.065f,1.044f,1.008f,.963f,.917f,.878f,.84f,.812f,.795f,.789f};
        float[] relief={.156f,.141f,.121f,.097f,.076f,.056f,.036f,.017f,.005f,0};
        Vector3 Lip(float angle,float at){
            int i=Mathf.Min(8,Mathf.FloorToInt(at));
            float t=at-i;
            Vector3 P(int j)=>NgSection(angle,rLip[j],zLip[j],relief[j]);
            Vector3 a=P(i),b=P(i+1);
            float d=(b-a).magnitude;
            Vector3 m=(b-P(Mathf.Max(0,i-1))).normalized*d,n=(P(Mathf.Min(9,i+2))-a).normalized*d;
            return c+Vector3.Lerp(a,b,t*t*(3-2*t))+t*(1-t)*((1-t)*m-t*n);
        }
        Grid(InletMetal,128,36,(u,v)=>Lip(u*Tau,9*v));
        for(int j=0;j<3;j++){
            float angle=Tau*j/3-Mathf.PI*.5f;
            Grid(Steel,1,26,(u,v)=>Lip(angle+.0036f*u,v*9)+Vector3.forward*.0016f);
        }
        Ring(0xaab2b5,1.187f,.789f,1.168f,.788f);
        Ring(0x777f87,1.168f,.788f,.944f,.785f);
        Ring(0x343946,.944f,.785f,.589f,.784f);
        Rod(0x0e1119,c+V(0,0,.507f),c+V(0,0,.517f),.784f,72);
        Ring(Guard,.589f,.784f,.506f,.784f);
        for(int j=0;j<72;j++){
            float a=j*Tau/72;
            var p=c+NgSection(a,1.064f,1.18f,.155f);
            var normal=V(Mathf.Cos(a),Mathf.Sin(a),.13f);
            Rod(Steel,p-normal*.003f,p+normal*.006f,.0046f,5);
        }
        for(int j=0;j<4;j++){
            var p=c+V(0,-.909f,.186f+j*.224f);
            Box(Al,p,V(.134f,.013f,.059f));
            Box(Guard,p-V(0,.008f,0),V(.082f,.007f,.036f));
            Box(Al,p-V(0,.011f,0),V(.044f,.006f,.023f));
        }
        var start=c+V(-s*1.014f,.35f,.998f);
        var end=c+V(-s*1.009f,.35f,.119f);
        var outer=c+V(-s*1.249f,.441f,.312f);
        Panel(Cowl,start,outer,end+V(-s*.219f,.082f,-.069f),end,true);
        Rod(Al,start,outer,.006f,10);
        for(int side=-1;side<=1;side+=2){
            float angle=side>0?.164f:Mathf.PI-.164f;
            Vector3 Access(float a,float v)=>c+NgSection(angle+.103f*Mathf.Sin(a)*v,1.084f,.474f+.162f*Mathf.Cos(a)*v,.171f);
            Grid(0x7d8790,28,1,(u,v)=>Access(Tau*u,.95f+.05f*v),side<0);
            var p=c+V(side*1.064f,.184f,.474f);
            Box(Al,p,V(.009f,.029f,.093f),Quaternion.Euler(0,0,side*10));
        }

        fans.Add(new Joint(Begin("CFM fan",wing,c,origin),Vector3.forward,1));
        for(int i=0;i<24;i++){
            float a=i*Tau/24;
            foreach(int f in new[]{-1,1})Grid(0x343b45,6,18,(u,v)=>c+NgBlade(a,u,v,f),f>0);
            Grid(InletMetal,2,18,(u,v)=>c+NgBlade(a,u*.041f,v,1)+Vector3.forward*.0011f,true);
            Grid(Al,1,18,(u,v)=>c+NgBlade(a,0,v,2*u-1));
            Grid(Steel,6,1,(u,v)=>c+NgBlade(a,u,1,2*v-1));
        }
        Rod(0x3a4149,c+V(0,0,.592f),c+V(0,0,.872f),.232f,48);
        Ball(0x12161a,c+V(0,0,.861f),V(.195f,.195f,.303f),40);
        for(int i=0;i<24;i++){
            float a=i*Tau/24;
            var p=c+V(.213f*Mathf.Cos(a),.213f*Mathf.Sin(a),.872f);
            Rod(Al,p,p+Vector3.forward*.006f,.005f,7);
        }
        Grid(White,88,2,(u,v)=>{
            float a=-.68f+Tau*1.31f*u,r=.013f+.119f*u*u+(v-.5f)*(.003f+.024f*u);
            return c+V(r*Mathf.Cos(a),r*Mathf.Sin(a),.864f+.303f*Mathf.Sqrt(1-r*r/(.195f*.195f)));
        },true);
    }
}
