using UnityEngine;

internal sealed partial class Jet
{
    // Both short variants share the same tailplane stations relative to
    // the APU. On the neo the standard fin has a much shorter fixed cap,
    // its own hinge end and a different trailing-edge taper.
    const float A318Foot=2.11f,A318RudderLow=2.174f;
    float TailShift19=>a319n?JetModel.A319Cut-JetModel.A318Cut:0;
    float A318Top=>a319n?8.20f:8.99f;
    float A318RudderHigh=>a319n?7.965f:8.306f;
    string ShortTailName=>a319n?"A319neo ":"A318 ";
    const float A318Tip=6.225f,A318PlaneRoot=.564f,A318ElevatorRoot=1.167f;
    Vector3 A318Pin(float y)=>V(0,y,TailShift19-6.206f-.452f*(y-A318RudderLow));
    Vector3 A318RudderAxis=>A318Pin(A318RudderHigh)-A318Pin(A318RudderLow);
    float A318Radius(float y)=>Mathf.Lerp(.122f,.042f,Mathf.InverseLerp(A318Foot,A318Top,y));
    float A318Back(float y)=>TailShift19-9.901f+(a319n?.295f:.2616f)*(A318Top-y);
    float A318Lead(float y)
    {
        float root=1-Mathf.InverseLerp(A318Foot,3.427f,y);
        float cap=1-Mathf.Sqrt(1-Mathf.InverseLerp(A318Top-.302f,A318Top,y));
        return TailShift19-3.457f-.892f*(y-3.427f)+.791f*root*root*root*root-.383f*cap*cap;
    }
    Vector3 A318Blade(float y,float t,float f)
    {
        float r=Mathf.Lerp(.315f,.064f,Mathf.InverseLerp(A318Foot,A318Top,y));
        float x=r*Mathf.Sqrt(t)*(1-t)*2.598f+(A318Radius(y)+.012f)*t*t;
        return V(f*x,y,Mathf.Lerp(A318Lead(y),A318Pin(y).z,t));
    }
    Vector3 A318Tab(float y,float t,float f,float gap=0)
    {
        float x=Mathf.Lerp(A318Radius(y)+gap,.0035f,t)*(1+.16f*t);
        return V(f*x,y,Mathf.Lerp(A318Pin(y).z,A318Back(y),t));
    }
    float A318PlaneLead(float x)
    {
        float f=1-Mathf.InverseLerp(1.316f,1.836f,x);
        float q=Mathf.InverseLerp(5.874f,A318Tip,x),r=1-Mathf.Sqrt(1-q);
        return TailShift19-5.487f-.648f*(x-1.836f)+.339f*f*f-.403f*(.5f*q*q+.5f*r*r);
    }
    float A318PlaneBack(float x)=>TailShift19-9.54f+.222f*(A318Tip-x);
    float A318HingeZ(float x)=>TailShift19-7.364f-.3497f*(x-A318ElevatorRoot);
    Vector3 A318ElevatorPin(int s,float x)=>V(s*x,1.003f+.112f*x,A318HingeZ(x));
    Vector3 A318Plane(int s,float x,float z,float f)
    {
        float lead=A318PlaneLead(x),chord=lead-A318PlaneBack(x);
        float t=Mathf.Clamp01((lead-z)/chord);
        float h=.048f*chord*Mathf.Sqrt(t)*(1-t)*2.598f+.003f*t;
        return V(s*x,1.003f+.112f*x+f*h,z);
    }

    void A318Tail(int s)
    {
        Begin(ShortTailName+"fin "+s,root,Vector3.zero);
        void Run(float y0,float y1,int n){
            Grid(Fin,24,n,(u,v)=>A318Blade(Mathf.Lerp(y0,y1,v),u*u,s),s<0);
            Grid(InletMetal,4,n,(u,v)=>A318Blade(Mathf.Lerp(y0,y1,v),.009f*u*u,s*1.017f),s<0);
        }
        Run(A318Foot,3.427f,13);
        Run(3.427f,A318Top-.302f,24);
        Run(A318Top-.302f,A318Top,12);
        A318Flash(s,38);
        // The extension above the rudder is fixed. A straight hinge ends
        // below the cap, leaving room for the swept rudder to rise in yaw.
        float crown=A318RudderHigh+.067f;
        void After(float bottom,float top){
            Grid(Fin,8,6,(u,v)=>A318Tab(Mathf.Lerp(bottom,top,v),u,s,.012f),s<0);
            if(s<0)return;
            foreach(float y in new[]{bottom,top})
                Grid(Fin,8,1,(u,v)=>A318Tab(y,u,2*v-1,.012f),y==top);
            Grid(Fin,1,6,(u,v)=>A318Tab(Mathf.Lerp(bottom,top,v),1,2*u-1,.012f),true);
        }
        After(crown,A318Top);
        After(A318Foot,A318Foot+.02f);
        if(s>0)Grid(Fin,24,2,(u,v)=>A318Blade(A318Top,u*u,2*v-1),true);
        foreach(float y in new[]{3.44f,5.41f,7.346f,crown}){
            float length=y==crown?1:.164f;
            Grid(Steel,18,1,(u,v)=>A318Blade(y+.008f*v,length*u*u,s)+V(.002f*s,0,0),s<0);
        }
        // Fillet the root onto the curved pressure shell and APU cone.
        // Matching the actual skin also keeps the fillet out of the galley.
        Vector3 Foot(float u,float v){
            var p=u<=.75f?A318Blade(A318Foot,u/.75f,s):A318Tab(A318Foot,4*u-3,s,.012f);
            float width=Mathf.Abs(p.x)+.029f+.085f*Mathf.Sin(u*Mathf.PI);
            var eq=NeoSkin(s,p.z,0);
            var q=NeoSkin(s,p.z,Mathf.Acos(Mathf.Clamp01(width/Mathf.Abs(eq.x))),-.011f);
            return Vector3.Lerp(q,p,v)+V(-s*.22f*(width-Mathf.Abs(p.x))*Mathf.Sin(v*Mathf.PI),0,0);
        }
        Grid(Fin,56,6,Foot,s<0);
        Grid(Steel,56,1,(u,v)=>Foot(u,.22f+.035f*v)+V(.003f*s,0,0),s<0);
        for(int i=1;i<24;i++){
            var p=Foot(i/24f,.42f);
            Rod(Pin,p,p+V(.004f*s,0,0),.005f,6);
        }
        if(s>0){
            foreach(float end in new[]{0f,1f})
                Grid(Fin,2,6,(u,v)=>{
                    var p=Foot(end,v);p.x*=2*u-1;return p;
                },end>0);
            A318TailConeLights();
            A318MovingFin(crown);
        }
        A318Horizontal(s);
    }
    void A318Flash(int s,int steps)
    {
        // Keep both livery bands on the fixed skin and outside the cove.
        for(int j=0;j<2;j++)
            Grid(j==0?StripePaint:White,steps>15?6:2,steps,(u,v)=>{
                float y=2.68f+(A318Top-3.22f)*v;
                float t=.178f+.483f*v-.114f*(1-v)*(1-v)+
                    (j==0?.173f*u:.204f+.055f*u);
                return A318Blade(y,t,s)+V((steps>15?.0045f:.021f)*s,0,0);
            },s<0);
    }
    void A318MovingFin(float crown)
    {
        Vector3 Nose(float u,float v,float gap){
            float a=(u-.5f)*Mathf.PI;
            float y=gap>0?Mathf.Lerp(A318Foot+.02f,crown,v):Mathf.Lerp(A318RudderLow,A318RudderHigh,v);
            return A318Pin(y)+V(Mathf.Sin(a),0,1.098f*Mathf.Cos(a))*(A318Radius(y)+gap);
        }
        Grid(Rubber,16,18,(u,v)=>Nose(u,v,.012f),true);
        A318Wick(A318Tab(A318Top-.107f,1,0),Vector3.back);
        rudder=Begin(ShortTailName+"rudder",root,A318Pin(A318RudderLow));
        Grid(Steel,16,18,(u,v)=>Nose(u,v,0));
        foreach(int s in new[]{-1,1})
            Grid(Fin,11,22,(u,v)=>A318Tab(Mathf.Lerp(A318RudderLow,A318RudderHigh,v),u,s),s<0);
        for(int j=0;j<2;j++){
            float y=j==0?A318RudderLow:A318RudderHigh;
            Grid(Fin,11,1,(u,v)=>A318Tab(y,u,2*v-1),j==1);
            A318Close(A318Pin(y),u=>Nose(u,j,0),j==0);
        }
        Grid(Fin,1,18,(u,v)=>A318Tab(Mathf.Lerp(A318RudderLow,A318RudderHigh,v),1,2*u-1),true);
        for(int i=0;i<7;i++){
            float y=Mathf.Lerp(2.406f,A318RudderHigh-.268f,i/6f);
            var p=A318Pin(y);var axis=A318RudderAxis.normalized;
            Rod(Steel,p-axis*.046f,p+axis*.046f,A318Radius(y)+.006f,18);
            Rod(Al,p-axis*.016f,p+axis*.016f,A318Radius(y)+.008f,18);
        }
        foreach(float y in new[]{6.36f,7.234f,A318RudderHigh-.25f})A318Wick(A318Tab(y,1,0),Vector3.back);
    }
    void A318Close(Vector3 p,System.Func<float,Vector3> rim,bool reverse)
    {
        int first=vertices.Count;
        vertices.Add(p-offset);
        var idx=Indices(Steel);
        for(int i=0;i<=16;i++){
            vertices.Add(rim(i/16f)-offset);
            if(i==0)continue;
            idx.Add(first);idx.Add(first+i+(reverse?1:0));idx.Add(first+i+(reverse?0:1));
        }
    }
    void A318Wick(Vector3 p,Vector3 direction)
    {
        var k=direction.normalized;
        Rod(Al,p-k*.071f,p+k*.008f,.010f,10);
        Rod(Pin,p+k*.008f,p+k*.028f,.0075f,8);
        Rod(Guard,p+k*.028f,p+k*.179f,.0036f,8);
        Rod(Steel,p+k*.179f,p+k*.195f,.0028f,6);
    }

    void A318Horizontal(int s)
    {
        Begin(ShortTailName+"stabilizer "+s,root,Vector3.zero);
        const float rootEnd=1.058f;
        Vector3 Fixed(float x,float t,float f)=>A318Plane(s,x,Mathf.Lerp(A318PlaneLead(x),A318HingeZ(x),t),f);
        void Span(float a,float b,int n){
            foreach(int f in new[]{-1,1}){
                Grid(0xbac5cf,n,18,(u,v)=>Fixed(Mathf.Lerp(a,b,u),v*v,f),s*f<0);
                Grid(InletMetal,n,6,(u,v)=>Fixed(Mathf.Lerp(a,b,u),.081f*v*v,1.021f*f),s*f<0);
                Grid(Steel,n,1,(u,v)=>Fixed(Mathf.Lerp(a,b,u),.082f+.003f*v,f)+V(0,.002f*f,0),s*f<0);
            }
        }
        Span(A318PlaneRoot,1.836f,14);
        Span(1.836f,5.874f,22);
        Span(5.874f,A318Tip,13);
        Grid(InletMetal,18,2,(u,v)=>Fixed(A318Tip,u*u,2*v-1),s<0);
        // Root tongue follows the cutback at the inboard elevator edge.
        Vector3 Tongue(float u,float v,float f){
            float x=Mathf.Lerp(A318PlaneRoot,rootEnd-.119f*v,u);
            return A318Plane(s,x,Mathf.Lerp(A318HingeZ(x),A318PlaneBack(x),v),f);
        }
        foreach(int f in new[]{-1,1})Grid(Al,5,9,(u,v)=>Tongue(u,v,f),s*f<0);
        Grid(Steel,9,1,(u,v)=>Tongue(1,u,2*v-1),s<0);
        Vector3 Cove(float x,float v,float clearance){
            var p=A318ElevatorPin(s,x);
            float a=(v-.5f)*Mathf.PI,w=Fixed(x,1,1).y-p.y;
            return p+V(0,Mathf.Sin(a),1.06f*Mathf.Cos(a))*(w-clearance);
        }
        Grid(Rubber,26,16,(u,v)=>Cove(Mathf.Lerp(rootEnd,A318Tip,u),v,0),s>0);
        for(int i=0;i<6;i++){
            float x=1.418f+.874f*i;
            var p=Fixed(x,1,-1);
            Ball(Al,p+V(0,.008f,.054f),V(.043f,.037f,.139f),12);
            Rod(Steel,p-V(.047f,0,0),p+V(.047f,0,0),.013f,10);
        }
        A318Wick(Fixed(6.211f,.45f,1),V(s*.033f,.21f,-1));
        A318LogoLamp(s);
        // Recess the rotating horn from the end plate. The hinge is both
        // swept and inclined, so full travel also moves the horn spanwise.
        const float movingTip=A318Tip-.015f;
        var h=A318ElevatorPin(s,A318ElevatorRoot);
        var axis=(A318ElevatorPin(s,movingTip)-h)*s;
        elevators.Add(new Joint(Begin(ShortTailName+"elevator",root,h),axis,1));
        Vector3 Elevator(float u,float t,float face){
            float x=Mathf.Lerp(A318ElevatorRoot-.133f*t,movingTip-.012f*t,u);
            var p=A318Plane(s,x,Mathf.Lerp(A318HingeZ(x),A318PlaneBack(x),t),face);
            p.y-=face*.012f*(1-t)*(1-t);
            return p;
        }
        foreach(int f in new[]{-1,1})Grid(0xbac5cf,28,10,(u,v)=>Elevator(u,v,f),s*f<0);
        Grid(Al,28,16,(u,v)=>Cove(Mathf.Lerp(A318ElevatorRoot,movingTip,u),v,.012f),s<0);
        for(int i=0;i<2;i++){
            float x=i==0?A318ElevatorRoot:movingTip;
            Grid(Steel,10,1,(u,v)=>Elevator(i,u,2*v-1),i==0?s>0:s<0);
            A318Close(A318ElevatorPin(s,x),v=>Cove(x,v,.012f),i==0?s<0:s>0);
        }
        Grid(Steel,28,1,(u,v)=>Elevator(u,1,2*v-1),s>0);
        foreach(float u in new[]{.565f,.702f,.84f,.971f})A318Wick(Elevator(u,1,0),Vector3.back);
    }

    // A318 AC 2-10-0, items 2, 8 and 12. Keep the three independently
    // switched lens materials out of the static exterior paint palette.
    const int A318NavWhite=0x9ebe5ce,A318FlashWhite=0xaeaf4ff,A318LogoWhite=0xbf4e3c3;
    bool a318NavLit,a318FlashLit,a318LogoLit;
    Light a318LeftBeam,a318RightBeam;
    void A318TailConeLights()
    {
        Grid(InletMetal,48,3,(u,v)=>{
            float r=.12f+.059f*v;
            return V(r*Mathf.Cos(Tau*u),1.06f-.016f*v+r*Mathf.Sin(Tau*u),TailShift19-10.39f+.125f*v);
        });
        foreach(int s in new[]{-1,1}){
            for(int i=0;i<6;i++){
                float z=TailShift19-9.61f+.052f*i;
                Grid(Guard,4,1,(u,v)=>NeoSkin(s,z+.024f*v,.165f+.27f*u,.019f),s<0);
                Grid(Steel,4,1,(u,v)=>NeoSkin(s,z+.022f+.013f*v,.165f+.27f*u,.024f-.01f*v),s<0);
            }
            Ball(Al,V(s*.024f,1.207f,TailShift19-10.24f),V(.045f,.042f,.124f));
            Ball(A318NavWhite,V(s*.024f,1.219f,TailShift19-10.345f),V(.023f,.024f,.038f));
        }
        Ball(Al,V(0,.874f,TailShift19-10.217f),V(.063f,.053f,.143f));
        Ball(A318FlashWhite,V(0,.858f,TailShift19-10.342f),V(.048f,.032f,.043f));
    }
    void A318LogoLamp(int s)
    {
        Vector3 Lens(float u,float r,float lift){
            float x=3.03f+s*.085f*r*Mathf.Cos(Tau*u);
            return A318Plane(s,x,TailShift19-7.094f+.118f*r*Mathf.Sin(Tau*u),1)+V(0,lift,0);
        }
        Grid(Steel,28,1,(u,v)=>Lens(u,.78f+.22f*v,.012f-.008f*v));
        Grid(A318LogoWhite,28,3,(u,v)=>Lens(u,.78f*v,.018f-.006f*v*v));
        var lamp=new GameObject(ShortTailName+"logo beam "+s).AddComponent<Light>();
        lamp.transform.SetParent(current,false);
        var p=Lens(0,0,.041f);
        lamp.transform.localPosition=p;
        lamp.transform.localRotation=Quaternion.LookRotation(V(0,5.68f,TailShift19-6.35f)-p);
        lamp.type=LightType.Spot;lamp.range=9;lamp.spotAngle=56;lamp.intensity=2.8f;
        lamp.color=new Color(1,.94f,.84f);lamp.renderMode=LightRenderMode.ForceVertex;
        lamp.shadows=LightShadows.None;lamp.enabled=false;
        ReVehicles.CloudLightBridge.Register(root,lamp);
        if(s<0)a318LeftBeam=lamp;else a318RightBeam=lamp;
    }
    void A318TailLights()
    {
        bool pulse=navigationOn&&blink<.059f;
        if(navigationOn!=a318NavLit){a318NavLit=navigationOn;Luminous(A318NavWhite,navigationOn,1.4f);}
        if(pulse!=a318FlashLit){a318FlashLit=pulse;Luminous(A318FlashWhite,pulse,3.4f);}
        bool loaded=(axles[0]&&axles[0].localPosition.y>neutral[0].y-.19f)||
                    (axles[2]&&axles[2].localPosition.y>neutral[2].y-.19f);
        bool on=(!distant&&logoSelected)||navigationOn&&!distant&&(loaded||(flaps.Count>0&&
                Quaternion.Angle(Quaternion.identity,flaps[0].pivot.localRotation)>=14.99f));
        if(on==a318LogoLit)return;
        a318LogoLit=on;Luminous(A318LogoWhite,on,1.5f);
        if(a318LeftBeam)a318LeftBeam.enabled=on;
        if(a318RightBeam)a318RightBeam.enabled=on;
    }
    void A318FarTail(int s)
    {
        if(s>0){
            Ball(A318NavWhite,V(0,1.219f,TailShift19-10.321f),V(.059f,.044f,.06f),8);
            Ball(A318FlashWhite,V(0,.858f,TailShift19-10.316f),V(.06f,.044f,.067f),8);
            Grid(Fin,8,1,(u,v)=>A318Blade(A318Top,u*u,2*v-1),true);
            Grid(Fin,3,1,(u,v)=>A318Tab(A318Top,u,2*v-1,.012f),true);
        }
        Grid(Fin,8,16,(u,v)=>A318Blade(Mathf.Lerp(A318Foot,A318Top,v),u*u,s),s<0);
        Grid(Fin,3,7,(u,v)=>A318Tab(Mathf.Lerp(A318Foot,A318Top,v),u,s,.012f),s<0);
        Grid(Fin,10,1,(u,v)=>{
            var p=u<.75f?A318Blade(A318Foot,u/.75f,s):A318Tab(A318Foot,4*u-3,s,.012f);
            return p-V(0,.66f*(1-v),0);
        },s<0);
        A318Flash(s,12);
        Grid(Al,6,1,(u,v)=>A318Plane(s,A318Tip,Mathf.Lerp(A318PlaneLead(A318Tip),A318PlaneBack(A318Tip),u*u),2*v-1),s<0);
        foreach(int f in new[]{-1,1})
            Grid(Al,10,6,(u,v)=>{
                float x=Mathf.Lerp(A318PlaneRoot,A318Tip,u);
                return A318Plane(s,x,Mathf.Lerp(A318PlaneLead(x),A318PlaneBack(x),v*v),f);
            },s*f<0);
    }
    void A318TailHulls()
    {
        float[] widths={A318PlaneRoot,1.32f,1.84f,2.99f,4.35f,5.87f,6.10f,A318Tip};
        for(int s=-1;s<=1;s+=2)
            ContactHull("Tailplane hull "+s,widths.Length,12,(r,i)=>{
                float x=widths[r],t=.5f-.5f*Mathf.Cos(Tau*i/12);
                return A318Plane(s,x,Mathf.Lerp(A318PlaneLead(x),A318PlaneBack(x),t),i<6?1:-1);
            });
        float[] heights={A318Foot,2.50f,3.427f,5.1f,7.3f,A318Top-.684f,A318Top-.302f,A318Top-.08f,A318Top};
        ContactHull("Fin hull",heights.Length,10,(r,i)=>{
            float y=heights[r];int j=i<5?i:9-i;
            return j==4?A318Tab(y,1,i<5?1:-1):
                A318Blade(y,j==0?.001f:j==1?.115f:j==2?.396f:1,i<5?1:-1);
        });
    }
}
