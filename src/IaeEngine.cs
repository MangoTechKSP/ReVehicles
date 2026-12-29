using UnityEngine;

internal sealed partial class Jet
{
    // A321 AC 2-12-0 Fig 040, May 2023. Distances run aft from the
    // leading lip. Width, upper and lower radii follow sections A through F.
    // The drawing's PPS column uses a separate power-plant datum.
    internal const float IaeY=-1.855f,IaeLip=9.93f,IaeFanRadius=63.5f*.0127f;
    internal const int IaeBlades=22;
    static readonly float[] iaeStation={.27f,.94f,2.10f,2.77f,3.22f,4.15f,5.26f};
    static readonly float[] iaeRadius={.959f,1.005f,1.005f,.99f,.965f,.82f,.62f};
    static readonly float[] iaeUp={.951f,.99f,1,.97f,.93f,.78f,.60f};
    static readonly float[] iaeDown={1.003f,1.10f,1.11f,1.07f,1.03f,.86f,.64f};

    static float IaeLoft(float[] y,float t)
    {
        int k=0;
        while(k<5&&t>iaeStation[k+1])k++;
        float x=Mathf.InverseLerp(iaeStation[k],iaeStation[k+1],t);
        float Slope(int i)=>(y[i+1]-y[i])/(iaeStation[i+1]-iaeStation[i]);
        float Tangent(int i){
            if(i==0)return Slope(0);
            if(i==6)return Slope(5);
            float l=Slope(i-1),r=Slope(i);
            return l*r<=0?0:2*l*r/(l+r);
        }
        float h=iaeStation[k+1]-iaeStation[k];
        return Mathf.Lerp(y[k],y[k+1],x*x*(3-2*x))+x*(1-x)*h*((1-x)*Tangent(k)-x*Tangent(k+1));
    }
    internal static Vector3 IaeSection(float a,float d,float dr=0)
    {
        float sn=Mathf.Sin(a);
        float r=IaeLoft(iaeRadius,d);
        float upper=IaeLoft(iaeUp,d),lower=IaeLoft(iaeDown,d);
        float lean=.098f*Mathf.Clamp01((.94f-d)/.67f);
        return V((r+dr)*Mathf.Cos(a),(.5f*(upper+lower)+dr)*sn+.5f*(upper-lower),
            -d-lean*(1-sn));
    }

    void IaeHull(int s)
    {
        var c=V(s*5.75f,IaeY,IaeLip+NeoWing);
        ContactHull("Cowl hull "+s,6,20,(r,i)=>{
            float a=Tau*i/20;
            if(r==0)return c+V(.887f*Mathf.Cos(a),.89f*Mathf.Sin(a),-.098f*(1-Mathf.Sin(a)));
            return c+IaeSection(a,iaeStation[r==1?1:r==2?2:r+1]);
        });
    }
    void LowIae(int s)
    {
        var c=V(5.75f*s,IaeY,IaeLip+NeoWing);
        Grid(Cowl,24,5,(u,v)=>c+IaeSection(Tau*u,.27f+4.08f*v),true);
        Grid(Steel,24,2,(u,v)=>c+IaeSection(Tau*u,4.35f+.91f*v),true);
        Grid(InletMetal,24,1,(u,v)=>c+Vector3.Lerp(IaeSection(Tau*u,.27f),
            V(.824f*Mathf.Cos(Tau*u),.824f*Mathf.Sin(Tau*u),-.098f*(1-Mathf.Sin(Tau*u))),v));
        Rod(Dark,c+V(0,0,-.31f),c+V(0,0,-.23f),.863f,24);
        Rod(Rubber,c+V(0,0,-5.255f),c+V(0,0,-5.18f),.605f,24);
        Box(Al,c+V(0,1.03f,-3.235f),V(.351f,.745f,4.24f));
    }
    void IaePylon(int s,Vector3 c)
    {
        // The keel blends into the nacelle above the reverser and fades
        // into a short aft boat-tail below the fixed leading-edge cuff.
        float[] d={.395f,.571f,.98f,1.66f,2.28f,2.99f,3.52f,3.96f,4.64f,5.25f,5.59f,6.12f,6.68f};
        float[] h={.957f,1.075f,1.177f,1.249f,1.376f,1.443f,1.506f,1.52f,1.498f,1.473f,1.421f,1.392f,1.31f};
        float[] l={.93f,.896f,.869f,.771f,.701f,.596f,.524f,.501f,.413f,.432f,.572f,.846f,1.265f};
        float[] w={.008f,.091f,.157f,.176f,.19f,.209f,.224f,.23f,.236f,.227f,.195f,.118f,.008f};
        Vector3 Surface(float a,float v,float lift=0){
            int k=Mathf.Min(11,(int)v);
            float Sample(float[] q)=>Mathf.Lerp(q[k],q[k+1],v-k);
            float cs=Mathf.Cos(a),sn=Mathf.Sin(a);
            float x=c.x+Mathf.Sign(cs)*Mathf.Pow(Mathf.Abs(cs),.7f)*(Sample(w)+lift);
            float z=c.z-Sample(d);
            float front=NeoFoil(s,Mathf.Abs(x),0,0).z;
            float t=Mathf.Clamp01((front-z)/(front-NeoFoil(s,Mathf.Abs(x),1,0).z));
            float top=Mathf.Min(c.y+Sample(h),NeoFoil(s,Mathf.Abs(x),t,1).y-.034f+Mathf.Max(0,z-front)*.177f);
            float floor=Mathf.Min(c.y+Sample(l),top-.012f);
            return V(x,Mathf.Lerp(floor,top,.5f+.5f*Mathf.Sign(sn)*Mathf.Pow(Mathf.Abs(sn),.57f)),z);
        }
        Grid(Al,32,60,(u,v)=>Surface(Tau*u,v*12),true);
        foreach(int k in new[]{0,12}){
            var m=(Surface(0,k)+Surface(Mathf.PI,k))*.5f;
            Grid(Steel,32,1,(u,v)=>Vector3.Lerp(m,Surface(Tau*u,k),v),k==0);
        }
        for(int j=-1;j<=1;j+=2){
            float a=j<0?Mathf.PI:0;
            Grid(0x515963,9,26,(u,v)=>Surface(a+j*(u-.65f)*1.54f,3.11f+6.1f*v,.004f),j>0);
            foreach(float station in new[]{1.75f,3.1f,5.3f,7.26f,9.23f,10.55f})
                Grid(Pin,13,1,(u,v)=>Surface(a+j*(u-.5f)*2.7f,station+.021f*v,.007f),j>0);
            var p=Surface(a,6.12f,.007f);
            Rod(Pin,p,p+V(.006f*j,0,0),.092f,24);
            for(int n=0;n<8;n++){
                var bolt=p+V(j*.006f,.073f*Mathf.Cos(n*Tau/8),.073f*Mathf.Sin(n*Tau/8));
                Rod(Al,bolt,bolt+V(.004f*j,0,0),.006f,6);
            }
        }
    }
    internal static Vector3 IaeBlade(float index,float t,float u,float face)
    {
        float a=Tau*index/IaeBlades+.062f*u-.091f*Mathf.Sin(u*Mathf.PI)
            +Mathf.Lerp(.416f,.191f,u)*t+.031f*Mathf.Sin(t*Mathf.PI);
        float r=Mathf.Lerp(.202f,IaeFanRadius,u);
        float camber=Mathf.Sin(Mathf.PI*t);
        float z=-1.235f-.105f*u-.264f*t+.048f*camber-.046f*u*u;
        return V(r*Mathf.Cos(a),r*Mathf.Sin(a),z+face*(.0016f+(.012f-.009f*u)*camber));
    }

    void IaeEngine(int s,Transform wing,Vector3 origin)
    {
        var c=V(5.75f*s,IaeY,IaeLip);
        Begin("IAE V2533-A5",wing,c,origin);
        IaePylon(s,c);
        Vector3 At(float a,float d,float dr=0)=>c+IaeSection(a,d,dr);
        Vector3 Ring(float a,float d,float r)=>c+V(r*Mathf.Cos(a),r*Mathf.Sin(a),-d);
        void Outer(int paint,float start,float end,int rows,float radial=0){
            Grid(paint,96,rows,(u,v)=>At(u*Tau,Mathf.Lerp(start,end,v),radial),true);
        }
        // Rolled lip with a six-degree highlight line and an acoustic liner.
        float[] length={.27f,.164f,.091f,.041f,.011f,0,.009f,.034f,.082f,.179f,.365f,.703f,1.047f,1.76f};
        float[] rad={.959f,.954f,.942f,.922f,.897f,.875f,.855f,.839f,.828f,.82f,.815f,.814f,.814f,.814f};
        Vector3 Intake(float a,float k){
            int i=Mathf.Min(length.Length-2,(int)k);
            float d=Mathf.Lerp(length[i],length[i+1],k-i);
            float r=Mathf.Lerp(rad[i],rad[i+1],k-i);
            float fade=1-Mathf.SmoothStep(0,1,k/5);
            float slope=1-Mathf.SmoothStep(0,1,(k-6)/6);
            float sn=Mathf.Sin(a);
            return c+V(r*Mathf.Cos(a),sn*(r+.018f*fade)-.026f*fade,-d-.098f*(1-sn)*slope);
        }
        Grid(InletMetal,112,20,(u,v)=>Intake(u*Tau,10*v));
        for(int i=10;i<13;i++)Grid(i==10?0x898982:i==11?0x686b69:0x303739,112,2,(u,v)=>Intake(u*Tau,i+v));
        for(int i=0;i<20;i++){
            float a=i*Tau/20;
            Rod(0x485052,Intake(a,10.34f),Intake(a,12.28f),.0017f,5);
        }
        Rod(0x11191e,c+V(0,0,-1.78f),c+V(0,0,-1.755f),.815f,72);
        Outer(Cowl,.27f,4.18f,52);
        Outer(0x827a72,4.18f,4.94f,12);
        Outer(0x554f4b,4.94f,5.26f,6);
        foreach(float station in new[]{.272f,.94f,2.10f,3.86f,4.178f,4.945f})
            Outer(station<4?Steel:Dark,station,station+.009f,1,.002f);
        for(int j=0;j<64;j++){
            float a=j*Tau/64;
            Rod(Pin,At(a,.296f,.001f),At(a,.296f,.004f),.0046f,6);
        }
        // Service panels, fastener line, hazard marks and two small strakes.
        for(int j=-1;j<=1;j+=2){
            float a=j<0?Mathf.PI:0;
            Vector3 Side(float y,float d,float height=.006f)=>At(a+j*y,d,height);
            Grid(Steel,1,12,(u,v)=>Side(.084f+.006f*u,.28f+v*.66f),j>0);
            Grid(0xb43429,1,10,(u,v)=>Side(-.54f+.422f*v,.987f+.018f*u),j<0);
            for(int i=0;i<2;i++){
                float d=i==0?1.263f:1.772f,y=i==0?-.334f:-.426f;
                float r=i==0?.161f:.08f;
                Vector3 PanelAt(float u,float v,float height){
                    float cs=Mathf.Cos(u*Tau),sn=Mathf.Sin(u*Tau);
                    float f=Mathf.Pow(Mathf.Pow(cs,6)+Mathf.Pow(sn,6),-1/6f);
                    return Side(y+sn*(r-.017f)*v*f,d+cs*r*v*f,height);
                }
                Grid(Pin,32,1,(u,v)=>PanelAt(u,.972f+.028f*v,.005f),j<0);
                var latch=Side(y+r*.61f,d,.009f);
                Box(Al,latch,V(.016f,.039f,.081f),Quaternion.Euler(0,0,j*y*57.3f));
                for(int n=0;n<8;n++){
                    var p=PanelAt(n/8f,.876f,.008f);
                    Rod(Steel,p,p+V(j*.003f,0,0),.005f,6);
                }
            }
            for(int k=0;k<2;k++){
                Vector3 RingMark(float u,float v)=>Side(-.055f+.057f*v*Mathf.Sin(Tau*u),
                    .805f+.208f*k+.055f*v*Mathf.Cos(Tau*u),.005f);
                Grid(0x9b2727,24,1,(u,v)=>RingMark(u,.82f+.18f*v),j<0);
                Rod(0x922e27,RingMark(.12f,.93f),RingMark(.62f,.93f),.004f,5);
            }
            for(int i=0;i<5;i++)Grid(Pin,1,4,(u,v)=>Side(-.099f-.015f*i-.005f*u,1.173f+.174f*v,.003f),j<0);
            var p0=Side(.353f,.815f,-.009f);var p1=Side(.376f,1.366f,.277f);
            var p2=Side(.389f,1.629f,.253f);var p3=Side(.36f,1.496f,-.018f);
            Panel(Cowl,p0,p1,p2,p3,true);
            Rod(InletMetal,p0,p1,.006f,8);
            Rod(Cowl,p1,p2,.005f,6);
        }
        // The common nozzle contains the mixer and centrebody. The aft
        // opening stays clear of any exposed, separate fan exhaust.
        Vector3 Throat(float a,float t){
            float d=5.26f-t*.915f;
            return At(a,d,-.014f-.124f*t);
        }
        Grid(Al,96,1,(u,v)=>At(Tau*u,5.26f,-.014f*v),true);
        Grid(0x343332,96,14,(u,v)=>Throat(Tau*u,v),true);
        Rod(0x18191b,c+V(0,0,-4.351f),c+V(0,0,-4.34f),.688f,72);
        Grid(0x57544f,144,12,(u,v)=>Ring(Tau*u,4.36f+.368f*v,
            .395f+(.039f+.042f*v)*Mathf.Cos(Tau*u*16)),true);
        Grid(Al,144,1,(u,v)=>Ring(Tau*u,4.728f,.395f+.081f*Mathf.Cos(Tau*u*16)-.01f*v),true);
        Grid(0x726c62,64,16,(u,v)=>Ring(Tau*u,4.34f+.624f*v,.214f*(1-v*v)+.012f),true);
        Rod(Steel,c+V(0,0,-4.966f),c+V(0,0,-4.95f),.013f);

        fans.Add(new Joint(Begin("V2500 fan",wing,c,origin),Vector3.forward,1));
        for(int i=0;i<IaeBlades;i++){
            Vector3 B(float u,float v,float f)=>c+IaeBlade(i,u,v,f);
            Grid(0x494d4e,8,14,(u,v)=>B(u,v,1),true);
            Grid(0x252c31,8,14,(u,v)=>B(u,v,-1));
            Grid(Al,2,14,(u,v)=>B(.038f*u,v,1)+Vector3.forward*.0011f,true);
            Grid(InletMetal,1,14,(u,v)=>B(0,v,2*u-1));
            Grid(Steel,1,14,(u,v)=>B(1,v,2*u-1),true);
            Grid(Hydraulic,8,1,(u,v)=>B(u,1,2*v-1));
        }
        float Nose(float r)=>.882f+.379f*(1-Mathf.Sqrt(Mathf.Clamp01(1-r*r/.0625f)));
        Grid(0x171b1c,80,21,(u,v)=>Ring(Tau*u,Nose(.249f*v),.249f*v),true);
        Grid(Dark,80,1,(u,v)=>Ring(Tau*u,Mathf.Lerp(Nose(.249f),1.74f,v),.249f+.016f*v),true);
        for(int j=0;j<8;j++){
            float a=j*Tau/8;
            var p=Ring(a,Nose(.211f),.211f);
            var axis=V(Mathf.Cos(a),Mathf.Sin(a),.482f).normalized;
            Rod(Steel,p,p+axis*.004f,.008f,10);
            Rod(Dark,p+axis*.004f,p+axis*.006f,.004f,6);
        }
        Grid(White,64,4,(u,v)=>{
            float r=.031f+.156f*u+(v-.5f)*(.058f-.033f*u);
            return Ring(3.63f+2.98f*u,Nose(r)-.0034f,r);
        },true);
    }
}
