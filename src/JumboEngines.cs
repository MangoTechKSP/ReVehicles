using UnityEngine;

// Boeing D6-58326-1, figs 2.2.1 and 2.3.1 (Rolls-Royce installation).
// The lip is the local datum. Positive station is aft, hence decreasing Z.
// Envelope and fan are dimensioned. Intermediate rings, seams and internal
// mixer profiles are reconstructions from installed 747-436 photographs.
internal sealed partial class Jet
{
    internal const int JumboFanBlades=24;
    const float RbTip=.5f*86.3f*.0254f;
    readonly Transform[] rbFan=new Transform[4];
    readonly float[] rbDegrees=new float[4];

    internal Vector3 JumboLip(int index)
    {
        bool outer=index==0||index==3;
        if(intercontinental)return V(Intercontinental.EngineSpan(index),outer?-2.62f:-3.09f,
            JumboDatum-(outer?Intercontinental.OuterIntake:Intercontinental.InnerIntake));
        return V((index<2?-1:1)*(outer?21:11.68f),outer?-2.625f:-3.365f,
            JumboDatum-(outer?32.77f:24.05f));
    }

    internal void JumboEnginePose(float spool,float dt)
    {
        // FAA E30NE note 2: 100% LP rotor speed = 3,900 rpm. Positive Z
        // turns clockwise looking into the inlet. Each spool may coast on
        // independently after its own fuel switch has been cut off.
        if(!(dt>0))return;
        for(int i=0;i<4;i++){
            float n=jumboN1[i];
            if(!rbFan[i]||!(n>0))continue;
            rbDegrees[i]=Mathf.Repeat(rbDegrees[i]+Mathf.Min(n,1.1f)*3900f*6f*dt,360);
            rbFan[i].localRotation=Quaternion.Euler(0,0,rbDegrees[i]);
        }
    }

    static Vector3 RbCircle(float a,float d,float radius)=>V(Mathf.Cos(a)*radius,Mathf.Sin(a)*radius,-d);

    void JumboEngine(int index,Transform panel,Vector3 origin)
    {
        if(intercontinental){GEnxEngine(index,panel,origin);return;}
        var c=JumboLip(index);
        Begin("RB211-524G2 nacelle "+(index+1),panel,c,origin);
        RbStrut(c);
        RbNozzle(c);
        // Monotone cubic interpolation preserves the 2.59 m envelope.
        // Sample the same curve on both sides of the rolled intake lip
        // and at the colour boundaries of the reverser sleeve.
        const int n=80;
        int last=rbHull.GetLength(0)-1;
        float Curve(int k,int col,float t){
            float b=rbHull[k,col],e=rbHull[k+1,col],d=e-b;
            float Slope(float a)=>a*d>0?2*a*d/(a+d):0;
            float m=k==0?d:Slope(b-rbHull[k-1,col]);
            float p=k+1==last?d:Slope(rbHull[k+2,col]-e);
            return b+d*(3-2*t)*t*t+t*(1-t)*((1-t)*m-t*p);
        }
        Vector3 Point(float a,float ring,float dr=0){
            int k=Mathf.Min(last-1,(int)ring);
            float t=ring-k;
            return c+RbCircle(a,Curve(k,0,t),Curve(k,1,t)+dr);
        }
        void Shell(int key,int start,int end,int steps){
            Grid(key,n,steps,(u,v)=>Point(Tau*u,Mathf.Lerp(start,end,v)));
        }
        // Aft edge -> lip -> acoustic duct. The outer nozzle, common
        // exhaust tube and the mixer are built separately in RbNozzle.
        Shell(Cowl,0,4,9);
        Shell(0x252a32,4,5,1);
        Shell(Cowl,5,8,7);
        Shell(0x292f37,8,9,1);
        Shell(Cowl,9,11,4);
        Shell(InletMetal,11,20,19);
        Shell(0x848c91,20,21,2);
        Shell(0x626970,21,22,2);
        Shell(0x343b43,22,23,2);
        Shell(0x1c212a,23,24,2);
        // Sectional skin breaks in the anti-ice ring, shallow latch recesses
        // and the two hinge rails of the stowed translating C-ducts.
        for(int i=0;i<3;i++){
            float a=Tau*i/3-Mathf.PI*.5f;
            Grid(Steel,1,22,(u,v)=>{
                float t=a+.0033f*(u-.5f),w=11+9*v;
                return Point(t,w)+RbCircle(t,-.0016f*Mathf.Sin(v*Mathf.PI),.0016f*Mathf.Cos(v*Mathf.PI));
            });
        }
        for(int i=0;i<60;i++){
            float a=Tau*(i+.5f)/60;
            var p=Point(a,11);
            var v=RbCircle(a,-.18f,1);
            Rod(Steel,p-v*.002f,p+v*.004f,.0052f,5);
        }
        for(int s=-1;s<=1;s+=2){
            float crown=Mathf.PI*.5f+.143f*s;
            Grid(0x555d67,1,14,(u,v)=>Point(crown+.006f*u,.15f+8.1f*v,.002f));
            float baseAngle=-Mathf.PI*.5f+.064f*s;
            Grid(0x42464b,1,16,(u,v)=>Point(baseAngle+.006f*u,.1f+8.09f*v,.002f));
            float side=s>0?0:Mathf.PI;
            // Fan cowl servicing hatch and the heat-sensitive warning band.
            Vector3 Hatch(float angle,float r)=>Point(side+s*(.206f+.093f*r*Mathf.Sin(angle)),
                6.67f+.474f*r*Mathf.Cos(angle),.0025f);
            Grid(0x4a535c,28,1,(u,v)=>Hatch(Tau*u,.946f+.054f*v),s<0);
            var latch=Hatch(0,0);
            Box(Al,latch,V(.009f,.034f,.074f),Quaternion.Euler(0,0,s*11.8f));
            for(int j=0;j<3;j++){
                float a=side+s*(-.155f+.024f*j);
                Grid(j==0?0xd1a051:0xb4bac0,1,3,(u,v)=>Point(a+.009f*u,3.02f+(.38f-.072f*j)*v,.003f));
            }
        }
        for(int i=0;i<6;i++){
            // Keep the latch faces on the curved cheek, clear of the keel.
            var q=Quaternion.Euler(0,0,12);
            var p=Point(1.5f*Mathf.PI+12*Mathf.Deg2Rad,1.1f+1.28f*i);
            Box(0x303743,p,V(.108f,.014f,.069f),q);
            Box(Al,p-q*V(0,.008f,0),V(.076f,.008f,.039f),q);
            Box(Steel,p-q*V(0,.013f,0),V(.044f,.005f,.022f),q);
        }
        // Dark casing behind the rotor and stationary inlet guide vanes.
        Rod(0x10141a,c-V(0,0,1.852f),c-V(0,0,1.86f),1.105f,72);
        for(int j=0;j<48;j++){
            float a=Tau*j/48;
            Panel(0x343d47,c+RbCircle(a,1.79f,.35f),c+RbCircle(a+.075f,1.79f,1.097f),
                c+RbCircle(a+.115f,1.842f,1.097f),c+RbCircle(a+.044f,1.842f,.35f),true);
        }
        rbFan[index]=Begin("RB211 LP rotor "+(index+1),panel,c,origin);
        RbRotor(c);
        rbDegrees[index]=index*4.23f;
        rbFan[index].localRotation=Quaternion.Euler(0,0,rbDegrees[index]);
        Flush();
    }

    // Ring station aft of intake, radius. The throat contracts ahead of
    // the 86.3-inch blade tips before diffusing into the fan case.
    static readonly float[,] rbHull={
        {3.994f,1.086f},{3.79f,1.13f},{3.346f,1.211f},{2.80f,1.262f},
        {2.307f,1.282f},{2.294f,1.283f},{1.922f,1.293f},{1.483f,1.295f},
        {.961f,1.275f},{.95f,1.274f},{.571f,1.252f},{.268f,1.226f},
        {.156f,1.211f},{.064f,1.19f},{.017f,1.163f},{0,1.132f},
        {.012f,1.106f},{.056f,1.084f},{.123f,1.07f},{.194f,1.066f},
        {.267f,1.068f},{.502f,1.077f},{.835f,1.091f},{1.165f,1.103f},{1.857f,1.104f}
    };

    // Explicit fans avoid degenerate quads at the centre of a closed profile.
    void RbCap(int key,Vector3 center,int n,System.Func<float,Vector3> rim,bool rear)
    {
        int start=vertices.Count;
        var f=Indices(key);
        vertices.Add(center-offset);
        for(int i=0;i<n;i++){
            vertices.Add(rim(Tau*i/n)-offset);
            int a=start+1+i,b=start+1+(i+1)%n;
            f.Add(start);f.Add(rear?b:a);f.Add(rear?a:b);
        }
    }

    void RbRotor(Vector3 c)
    {
        // Twisted, unsnubbed, wide-chord fan. The titanium nose wraps onto
        // both sides. Taper the thickness independently of the radial sweep.
        for(int i=0;i<JumboFanBlades;i++){
            float start=Tau*i/JumboFanBlades;
            Vector3 Blade(float u,float v,float side){
                float r=Mathf.Lerp(.306f,RbTip,v);
                float rake=.024f-.105f*v+.116f*v*v;
                float chord=.221f+.127f*v-.017f*v*v;
                float camber=4*u*(1-u);
                float wall=(.002f+.0125f*camber)*(1-.56f*v)*side;
                float theta=start+rake+(.46f-u)*chord+.049f*camber+wall/r;
                float d=1.235f+.053f*v-.068f*v*v+(.396f-.194f*v)*u-.031f*camber-wall;
                return c+RbCircle(theta,d,r);
            }
            Grid(0x5b626a,5,12,(u,v)=>Blade(u,v,1));
            Grid(0x424a54,5,12,(u,v)=>Blade(u,v,-1),true);
            Grid(InletMetal,1,12,(u,v)=>Blade(u*.045f,v,1)+V(0,0,.0016f));
            Grid(Al,1,12,(u,v)=>Blade(0,v,2*u-1),true);
            Grid(Steel,4,1,(u,v)=>Blade(u,1,1-2*v));
            Grid(0x343b42,1,8,(u,v)=>Blade(1,v,2*u-1));
        }
        Rod(0x333940,c-V(0,0,1.742f),c-V(0,0,1.216f),.333f,64);
        Rod(0x1e2229,c-V(0,0,1.216f),c-V(0,0,1.185f),.318f,64);
        for(int i=0;i<12;i++){
            var p=c+RbCircle(Tau*i/12,1.19f,.298f);
            Rod(Al,p,p+V(0,0,.01f),.0062f,6);
        }
        Vector3 Spinner(float a,float u,float dr=0){
            float t=u*Mathf.PI*.5f;
            return c+RbCircle(a,1.195f-.456f*Mathf.Cos(t),.289f*Mathf.Sin(t))+
                   RbCircle(a,-dr*Mathf.Cos(t),dr*Mathf.Sin(t));
        }
        Grid(0x21242b,56,12,(u,v)=>Spinner(Tau*u,.006f+.994f*v),true);
        RbCap(0x21242b,Spinner(0,0),56,a=>Spinner(a,.006f),false);
        Grid(White,74,2,(u,v)=>{
            float t=.008f+.773f*u+(v-.5f)*(.015f+.069f*u);
            return Spinner(Tau*(1.16f*u+.1f),t,.0027f);
        },true);
    }

    void RbNozzle(Vector3 c)
    {
        // The -524G has a common nozzle. A recessed hot stream, scalloped
        // mixer, bypass passage and thermally discoloured jet pipe are all
        // visible from the rear, unlike separate cold and core exit cones.
        void Ring(int key,float d,float r,float d1,float r1,int n=80){
            Grid(key,n,1,(u,v)=>c+RbCircle(u*Tau,Mathf.Lerp(d,d1,v),Mathf.Lerp(r,r1,v)));
        }
        Ring(0x797269,4.061f,1.08f,3.994f,1.086f);
        Ring(0x938b81,4.395f,1.041f,4.061f,1.08f);
        Ring(0x867f78,4.815f,.982f,4.395f,1.041f);
        Ring(0x675f59,4.889f,.967f,4.815f,.982f);
        Ring(Al,5.058f,.93f,4.889f,.967f);
        Ring(Steel,5.074f,.917f,5.058f,.93f);
        Ring(InletMetal,5.074f,.898f,5.074f,.917f);
        Ring(0x524d49,4.957f,.91f,5.074f,.898f);
        Ring(0x393837,4.507f,.948f,4.957f,.91f);
        Ring(0x2c2c2d,3.894f,.992f,4.507f,.948f);
        Ring(0x222427,3.368f,1.007f,3.894f,.992f);
        Ring(0x101318,3.368f,.548f,3.368f,1.007f);
        for(int i=0;i<12;i++){
            float a=Tau*i/12;
            Grid(0x5d5955,1,4,(u,v)=>c+RbCircle(a+.0045f*u,4.055f+.749f*v,1.084f-.091f*v-.008f*v*v));
            Panel(0x353639,c+RbCircle(a,3.38f,.574f),c+RbCircle(a+.051f,3.38f,1),
                c+RbCircle(a+.018f,3.695f,1),c+RbCircle(a-.036f,3.702f,.606f),true);
        }
        // Scallop spacing and depths are visual estimates, not a turbine
        // performance model. Dark inner faces keep the lobes hollow.
        Vector3 Mixer(float u,float v,float dr){
            float a=Tau*u,wave=Mathf.Cos(a*18);
            float k=v*v*(3-2*v);
            float radius=.572f+.055f*v+.127f*k*wave+dr;
            return c+RbCircle(a,3.37f+v*.975f+.061f*k*wave,radius);
        }
        Grid(0x655f58,144,5,(u,v)=>Mixer(u,v,0),true);
        Grid(0x3d3936,144,5,(u,v)=>Mixer(u,v,-.009f));
        Grid(0x9b9183,144,1,(u,v)=>Mixer(u,1,-.009f+.009f*v));
        Ring(0x18191b,3.55f,.26f,3.55f,.551f);
        for(int i=0;i<42;i++){
            float a=Tau*i/42;
            Panel(0x5e5b57,c+RbCircle(a,3.588f,.246f),c+RbCircle(a-.055f,3.588f,.563f),
                c+RbCircle(a+.02f,3.68f,.563f),c+RbCircle(a+.086f,3.68f,.246f),true);
        }
        Ring(0x424041,3.917f,.253f,3.551f,.271f,56);
        Ring(0x655d54,4.152f,.205f,3.917f,.253f,56);
        Ring(0x57524e,4.372f,.096f,4.152f,.205f,56);
        Ring(0x514941,4.425f,.036f,4.372f,.096f,56);
        RbCap(0x1f1d1c,c-V(0,0,4.425f),56,a=>c+RbCircle(a,4.425f,.036f),true);
    }

    void RbStrut(Vector3 c)
    {
        int s=c.x<0?-1:1;
        float span=Mathf.Abs(c.x);
        // Sections on the crown of the fan cowl blend into the fixed
        // leading-edge bay and then into the forward wing box. The aft three
        // ribs follow each wing's own swept chord rather than a common Z.
        float[] rib={0,.058f,.176f,.338f,.535f,.72f,.88f,1,1.158f,1.287f,1.413f};
        float[] beam={.016f,.071f,.134f,.182f,.202f,.208f,.211f,.214f,.219f,.134f,.015f};
        Vector3 Strut(float a,float v,float proud=0){
            int k=Mathf.Min(9,(int)v);
            float f=v-k;
            float t=Mathf.Lerp(rib[k],rib[k+1],f);
            float w=Mathf.Lerp(beam[k],beam[k+1],f);
            float u=Mathf.Cos(a),m=Mathf.Sin(a);
            float dx=(w+proud)*Mathf.Sign(u)*Mathf.Pow(Mathf.Abs(u),.62f);
            float x=span+s*dx;
            float lead=JumboFoil(s,x,0,0).z;
            float z=t<1?Mathf.Lerp(c.z-.93f,lead,t):JumboFoil(s,x,t-1,0).z;
            float d=c.z-z;
            float near=JumboFoil(s,x,0,0).y;
            float limit=JumboFoil(s,x,Mathf.Max(0,t-1),-1).y;
            float top=t<1?Mathf.Lerp(c.y+1.275f,near+.022f,Mathf.Pow(t,.77f)):limit+.022f;
            // The fairing unwraps over the common nozzle without entering
            // the hot passage. Only its forward lip overlaps the cowl skin.
            float aft=JumboFoil(s,x,.413f,-1).y;
            float aftZ=JumboFoil(s,x,.413f,0).z;
            float rise=Mathf.InverseLerp(4.55f,c.z-aftZ,d);
            float skirt=1.24f-.245f*Mathf.SmoothStep(0,1,Mathf.InverseLerp(2.31f,4.18f,d));
            float low=Mathf.Lerp(c.y+skirt,aft-.021f,rise);
            float y=Mathf.Lerp(Mathf.Min(top-.012f,low),top,.5f+.5f*Mathf.Sign(m)*Mathf.Pow(Mathf.Abs(m),.68f));
            return V(c.x+dx,y+m*proud,z);
        }
        Grid(Al,24,42,(u,v)=>Strut(Tau*u,10*v),true);
        foreach(int k in new[]{0,10}){
            var mid=(Strut(0,k)+Strut(Mathf.PI,k))*.5f;
            RbCap(Al,mid,24,a=>Strut(a,k),k==10);
        }
        foreach(float v in new[]{2.7f,4.42f,6.33f,8.18f})
            Grid(0x757f88,24,1,(u,t)=>Strut(u*Tau,v+.018f*t,.0035f),true);
        Grid(0x8d8073,8,23,(u,v)=>Strut(Mathf.PI*(1.282f+.436f*u),4.92f+4.64f*v,.005f),true);
        for(int j=0;j<3;j++){
            float v=6.63f+.78f*j;
            Grid(0x544f4a,8,1,(u,t)=>Strut(Mathf.PI*(1.282f+.436f*u),v+.024f*t,.008f),true);
        }
        for(int side=-1;side<=1;side+=2){
            float a=side==1?0:Mathf.PI;
            // Access cover on each cheek, with recessed fasteners.
            Vector3 Cover(float angle,float r)=>Strut(a+side*(.193f+.322f*r*Mathf.Sin(angle)),
                4.95f+.36f*r*Mathf.Cos(angle),.004f);
            Grid(0x72797e,24,1,(u,v)=>Cover(Tau*u,.916f+.084f*v),side>0);
            for(int k=0;k<6;k++){
                var p=Cover(k*Tau/6,.78f);
                Rod(Steel,p,p+V(side*.0035f,0,0),.006f,5);
            }
            // Fairing seam and a dark leading-edge seal. Local chord
            // limits leave both of the neighbouring Krueger panels free.
            Grid(0x69717a,1,22,(u,v)=>Strut(a-side*(.387f+.013f*u),1.71f+7.62f*v,.004f),side<0);
            Grid(0x71777a,1,12,(u,v)=>Strut(a+side*(.838f+.021f*u),6.96f+2.83f*v,.004f),side>0);
        }
    }
}
