using UnityEngine;

internal sealed partial class Jet
{
    // D6-58325-6 Rev E, figs 2.2.3, 7.2.4 and 7.12.5. Standard-pressure
    // H40 x 14.5-19 and 27 x 7.75-15. Dimensions here use the inch callouts
    // for wheel pairs and the metric datum for the 5.23 m truck spacing.
    internal const float ClHalfTrack=JetModel.ClHalfTrack,ClMainRadius=40*.0127f,ClNoseRadius=27*.0127f;
    internal const float ClMainOffset=30.5f*.0127f,ClNoseOffset=16*.0127f;
    internal const float ClMainHalfWidth=14.5f*.0127f,ClNoseHalfWidth=7.75f*.0127f;
    const int ClPrimer=0xbcb59c,ClWeb=0x8c886e,ClBushing=0x947453;
    const float ClTrunnionY=-1.30f,ClStayPin=.917f;
    const float ClStowedX=ClHalfTrack-(3.4f+ClTrunnionY-ClMainRadius);
    static Vector3 ClStayAnchor(int s)=>V(-s*.865f,.12f,0);

    // The 737 has no door over the outboard main wheel. Leave an actual
    // opening in the fuselage, with a circular inboard end and a throat
    // for the sweeping leg. The two wells share a central keel beam.
    void OpenMainBays(int s)
    {
        const float blend=1.86f;
        float roof=NgWell?-.541f:-.626f;
        float radius=NgWell?NgThroat:.567f;
        float stowed=NgWell?NgWheelX:ClStowedX;
        float z=MaxMainZ;
        float side=Skin(1,z,-.47f).x;
        Band(s,-21.06f+AftShift,z-blend,-Mathf.PI/2,-.47f,Belly);
        Band(s,z+blend,WellStart,-Mathf.PI/2,-.47f,Belly);
        Vector3 Outer(float x,float dz){
            var point=Skin(s,z+dz,WellAngle(z+dz,x));
            float flat=(NgWell?-2.007f:-1.94f)+.089f*Mathf.SmoothStep(0,1,x/1.23f);
            float roll=Mathf.SmoothStep(0,1,Mathf.InverseLerp(1.29f,side,x));
            float run=Mathf.SmoothStep(0,1,Mathf.InverseLerp(radius,blend,Mathf.Abs(dz)));
            point.y=Mathf.Lerp(flat,point.y,Mathf.Max(roll,run));
            return point;
        }
        Vector3 Rim(float u){
            float a=Mathf.PI*(u-.5f);
            return Outer(stowed-radius*Mathf.Cos(a),radius*Mathf.Sin(a));
        }
        Grid(Belly,14,40,(u,v)=>{
            var lip=Rim(v);
            return Outer(u*Mathf.Abs(lip.x),lip.z-z);
        },s<0);
        // Inboard pressure wall, shadow channel and flexible edge seal.
        Grid(ClPrimer,40,6,(u,v)=>{
            var lip=Rim(u);
            return V(lip.x,Mathf.Lerp(lip.y,roof,v),lip.z);
        },s>0);
        Grid(Rubber,40,4,(u,v)=>{
            var lip=Rim(u);
            var dir=V(s*stowed-lip.x,0,z-lip.z).normalized;
            return lip+dir*(.006f+.034f*v)+V(0,.002f-.013f*Mathf.Sin(Mathf.PI*v),0);
        },s>0);
        for(int j=-1;j<=1;j+=2){
            Grid(Belly,36,14,(u,v)=>Outer(side*u,j*Mathf.Lerp(radius,blend,v)),j*s<0);
            Grid(ClPrimer,22,4,(u,v)=>{
                var p=Outer(Mathf.Lerp(stowed,side,u),radius*j);
                p.y=Mathf.Lerp(p.y,roof,v);
                return p;
            },j*s>0);
            var rail=V(s*stowed,-1.13f,z+j*radius);
            Rod(ClWeb,rail,rail+V(s*.61f,0,0),.046f,10);
            if(NgWell){
                // Bearing bosses, hydraulic runs and clips on the fore and
                // aft well walls stay outside of the wheel sweep.
                for(int k=0;k<3;k++){
                    var h=V(s*(stowed+.037f),-.794f-.073f*k,z+j*(radius-.026f));
                    Rod(k==1?Al:Hydraulic,h,h+V(s*.555f,0,0),.011f,10);
                    for(int n=0;n<3;n++){
                        var clip=h+V(s*(.084f+.20f*n),0,0);
                        Box(ClWeb,clip,V(.023f,.042f,.044f));
                        Rod(Pin,clip-Vector3.up*.021f,clip-Vector3.up*.025f,.006f,8);
                    }
                }
                Rod(ClBushing,rail,rail+V(s*.061f,0,0),.056f,16);
                var block=rail+V(s*.559f,.171f,-j*.016f);
                Box(ClWeb,block,V(.064f,.385f,.073f));
                for(int k=0;k<3;k++){
                    var port=block+V(-s*.046f,.165f-.073f*k,-j*.01f);
                    Rod(ClBushing,port,port+V(s*.022f,0,0),.018f,6);
                }
            }
            for(int i=0;i<5;i++){
                float x=stowed+.121f*i;
                var f=Outer(x,radius*j);
                Rod(ClWeb,f+V(0,.016f,.006f*j),V(f.x,roof,f.z+.006f*j),.018f,8);
            }
        }
        // Terminate the roof at the web. A wider rectangular slab protrudes
        // beyond the curved pressure shell just below the windows.
        const float inboard=.087f;
        Box(ClPrimer,V(s*(inboard+side)*.5f,roof,z),V(side-inboard,.033f,2*radius+.046f));
        Box(ClWeb,V(s*(side-.008f),-.749f,z),V(.019f,.27f,2*radius+.006f));
        for(int i=0;i<4;i++){
            var a=V(s*(.49f+.321f*i),roof-.018f,z-radius+.007f);
            Box(ClWeb,a+V(0,0,radius-.007f),V(.043f,.026f,2*radius-.014f));
            for(int k=0;k<8;k++)Box(Pin,a+V(0,-.015f,.08f+.136f*k),V(.012f,.006f,.012f));
        }
        if(NgWell)NgWeb(s,z,stowed,roof);
        else for(int i=0;i<4;i++){
            float x=.434f-.024f*i;
            var a=V(s*x,-1.37f+.092f*i,z-radius+.003f);
            Hose(i<2?Al:Hydraulic,a,a+V(-s*.022f,.063f,.633f),a+V(s*.024f,-.013f,1.06f),a+V(s*.19f,.171f,1.08f),.01f);
        }
        for(int k=0;k<13;k++){
            var p=Rim((k+.5f)/13);
            var normal=V(s*stowed-p.x,0,z-p.z).normalized;
            Rod(Pin,p-normal*.024f,p-normal*.024f+Vector3.down*.007f,.009f,8);
        }
    }

    void ClMainMount(int s,Vector3 p)
    {
        var stay=p+ClStayAnchor(s);
        var axis=Vector3.forward;
        Rod(StrutPaint,stay,stay+V(s*.048f,.112f,0),.074f,16);
        Rod(Pin,stay-axis*.102f,stay+axis*.102f,.089f,16);
        Rod(ClBushing,stay-axis*.112f,stay+axis*.112f,.042f,12);
        Rod(Pin,p-axis*.371f,p+axis*.371f,.116f,24);
        for(int j=-1;j<=1;j+=2){
            var top=p+V(0,.224f+.05f*j,.338f*j);
            var bolt=p+V(0,0,.267f*j);
            Rod(StrutPaint,bolt,top+V(s*.214f,0,0),.072f,14);
            Rod(Al,bolt,top-V(s*.212f,0,0),.064f,14);
            Rod(StrutPaint,bolt-axis*.063f,bolt+axis*.063f,.149f,20);
            Rod(ClBushing,bolt+axis*(.062f*j),bolt+axis*(.091f*j),.081f,16);
            Rod(Al,bolt+axis*(.091f*j),bolt+axis*(.112f*j),.042f,6);
            var rib=stay+V(0,.035f,.09f*j);
            Rod(ClPrimer,rib,top-V(s*.193f,0,0),.038f,12);
            Rod(ClWeb,rib,top-V(s*.733f,0,0),.044f,12);
        }
    }

    void ClMainLeg(int s,Vector3 p,Vector3 hub)
    {
        var lug=hub+V(0,ClStayPin,0);
        Rod(ClBushing,lug-V(0,0,.127f),lug+V(0,0,.127f),.084f,18);
        Rod(Al,lug-V(0,0,.161f),lug+V(0,0,.161f),.045f,12);
        // A bellied strut fairing leaves room for the lower wheel arch.
        // The outer lip turns in toward the wing at the trunnion.
        Vector3 SkinPoint(float u,float v,float back=0){
            float k=2*u-1;
            float arc=Mathf.Sqrt(Mathf.Max(0,1-k*k));
            float x=.219f+.181f*v+.029f*arc;
            float y=.027f-v*(.83f-.252f*arc);
            return p+V(s*(x-back),y,k*(.338f+.055f*v));
        }
        Grid(0xc7cdd0,24,12,(u,v)=>SkinPoint(u,v),s<0);
        Grid(ClPrimer,24,12,(u,v)=>SkinPoint(u,v,.015f),s>0);
        foreach(float side in new[]{0f,1f}){
            Grid(Al,24,1,(u,v)=>SkinPoint(u,side,v*.015f),(s<0)^(side==1));
            Grid(Pin,12,1,(u,v)=>SkinPoint(side,u,v*.015f),(s>0)^(side==1));
        }
        for(int k=0;k<3;k++){
            float v=.14f+.31f*k;
            var a=SkinPoint(.5f,v,.026f);
            var b=p+V(0,a.y-p.y,0);
            Rod(ClWeb,b,a,.034f,12);
            for(int j=-1;j<=1;j+=2){
                var edge=SkinPoint(.5f+.399f*j,v,.023f);
                Rod(ClPrimer,a,edge,.015f,8);
                Rod(StrutPaint,b+V(0,.061f,0),edge,.016f,8);
            }
        }
        for(int i=0;i<12;i++){
            float u=(i+.5f)/12;
            var q=SkinPoint(u,.956f);
            Rod(Pin,q-V(.003f*s,0,0),q+V(.003f*s,0,0),.006f,8);
        }
        var boss=SkinPoint(.46f,.264f);
        Ball(0xb9c3c9,boss,V(.023f,.067f,.115f),16);
        Grid(Pin,18,1,(u,v)=>SkinPoint(u,.4f+.009f*v,-.0025f),s<0);
    }

    // Detail follows the Museum of Flight 737-300 nose well. The two
    // snubber pads line up with the unloaded tyre crowns in the up lock.
    void ClNoseLiner(int s,float roof)
    {
        Vector3 Edge(float z)=>Skin(s,z,WellAngle(z,.402f));
        Grid(ClPrimer,42,1,(u,v)=>{
            float z=Mathf.Lerp(WellStart,WellEnd,u);
            return Vector3.Lerp(Edge(z),V(.402f*s,roof,z),v);
        },s<0);
        for(int i=0;i<8;i++){
            float z=WellStart+.089f+.366f*i;
            var edge=Edge(z);
            float h=roof-edge.y;
            Box(ClWeb,V(s*.392f,roof-h*.5f,z),V(.019f,h,.044f));
            for(int j=1;j<10;j++)
                Box(Al,V(s*.38f,roof-h*j/10,z),V(.006f,.009f,.009f));
            var a=Edge(z)+V(0,.008f,0);
            var b=Edge(z+.10f)+V(0,.008f,0);
            if(i==1||i==4||i==6)Rod(Pin,a,b,.025f,10);
        }
        for(int i=0;i<4;i++){
            float x=(.081f+.081f*i)*s;
            float end=i>2?WellEnd-.19f:WellStart+1.68f;
            var a=V(x,roof-.026f,WellStart+.034f);
            var b=V(x,roof-.026f,end);
            Rod(i==1?Hydraulic:ClWeb,a,b,.007f,8);
            Hose(Pin,b,b+V(0,0,.103f),b+V(s*.042f,-.018f,.102f),b+V(s*.044f,-.127f,.102f),.007f);
            for(int n=0;n<4;n++)Box(Pin,Vector3.Lerp(a,b,.132f+.222f*n),V(.025f,.023f,.016f));
        }
        var pad=V(ClNoseOffset*s,roof-.029f,MaxNoseZ+1.996f);
        Box(ClWeb,pad,V(.317f,.024f,.544f));
        Box(StrutPaint,pad-V(0,.016f,0),V(.288f,.013f,.51f));
        Box(ClBushing,pad-V(0,.03f,0),V(.102f,.028f,.203f));
        Box(Rubber,pad-V(0,.045f,0),V(.087f,.01f,.174f));
        for(int j=-1;j<=1;j+=2)for(int k=-4;k<=4;k++)
            Box(Pin,pad+V(j*.129f,-.024f,k*.052f),V(.009f,.005f,.009f));
        // The leg bearing is fixed to the rear bulkhead, not to a leaf.
        var pivot=V(s*.328f,-1.06f,MaxNoseZ);
        Rod(StrutPaint,pivot,V(s*.382f,roof,MaxNoseZ-.061f),.066f,14);
        Rod(ClWeb,pivot,V(s*.372f,-1.156f,WellStart),.052f,14);
        Rod(Steel,pivot,pivot+V(.068f*s,0,0),.09f,18);
        if(s<0)return;
        Box(ClPrimer,V(0,roof,(WellStart+WellEnd)*.5f),V(.812f,.023f,WellEnd-WellStart));
        foreach(float z in new[]{WellStart,WellEnd}){
            Grid(ClPrimer,18,1,(u,v)=>{
                float x=2*u-1;
                float y=Skin(1,z,WellAngle(z,Mathf.Abs(x)*.402f)).y;
                return V(.402f*x,Mathf.Lerp(y,roof,v),z);
            },z==WellEnd);
        }
        for(int k=1;k<=5;k++){
            float z=WellStart+.334f*k;
            Box(ClWeb,V(0,roof-.014f,z),V(.79f,.009f,.021f));
            for(int j=-11;j<=11;j++)
                Box(Pin,V(j*.034f,roof-.02f,z),V(.008f,.005f,.008f));
        }
        var bearing=ClDragAnchor;
        for(int j=-1;j<=1;j+=2){
            var pin=bearing+V(j*.326f,0,0);
            Rod(ClPrimer,pin,V(.37f*j,roof,18.365f),.041f,12);
            Rod(Steel,pin-V(.064f,0,0),pin+V(.064f,0,0),.049f,16);
        }
    }
    void ClNoseLeaf(int s)
    {
        if(cl500)FiveGearId(s);
        // Riveted closed-box doors, narrow rubber seam, three triangular
        // hinge forgings on each side, and a recessed forward access point.
        Vector3 P(float x,float z,float h=0)=>Skin(s,z,WellAngle(z,x),-.027f-h);
        for(int k=0;k<32;k++){
            float z=WellStart+2.76f*k/32;
            Rod(ClWeb,P(.332f,z,.005f),P(.332f,z+.08625f,.005f),.017f,8);
            Rod(Rubber,P(.013f,z),P(.013f,z+.08625f),.011f,8);
            Box(Pin,P(.292f,z+.04f,.003f),V(.008f,.007f,.008f));
        }
        foreach(float dz in new[]{.27f,1.271f,2.308f}){
            float z=WellStart+dz;
            var a=P(.388f,z,.062f);
            var b=P(.191f,z);
            Rod(ClPrimer,a,b,.019f,10);
            Rod(Steel,a-V(0,0,.071f),a+V(0,0,.071f),.027f,10);
            for(int j=-1;j<=1;j+=2){
                var ear=P(.353f,z+.087f*j);
                Panel(ClPrimer,a,b,ear,ear+V(0,.012f,0),true);
                Rod(ClPrimer,ear,a,.014f,8);
                Rod(Al,b,ear,.012f,8);
            }
        }
        Box(Hydraulic,P(.168f,WellEnd-.225f,.003f),V(.074f,.008f,.123f));
        Box(Pin,P(.168f,WellEnd-.225f,.01f),V(.026f,.007f,.091f));
    }

    void ClNoseHead(Vector3 p,Vector3 hub)
    {
        Rod(StrutPaint,p-V(.325f,0,0),p+V(.325f,0,0),.071f,18);
        var head=hub+V(0,.831f,.019f);
        Box(StrutPaint,head,V(.379f,.19f,.231f));
        Box(0xaf3223,head+V(.086f,.034f,.117f),V(.156f,.055f,.006f));
        for(int k=0;k<3;k++)Box(White,head+V(.085f,.049f-.013f*k,.121f),V(.125f,.003f,.003f));
        var pin=p+ClDragLug;
        Rod(ClPrimer,pin-V(0,0,.102f),pin,.05f,14);
        Rod(Pin,pin-V(.102f,0,0),pin+V(.102f,0,0),.042f,14);
        for(int s=-1;s<=1;s+=2){
            var ram=head+V(s*.163f,-.067f,-.108f);
            var end=ram+V(s*.055f,0,.356f);
            Rod(StrutPaint,ram,Vector3.Lerp(ram,end,.591f),.052f,16);
            Rod(Al,Vector3.Lerp(ram,end,.567f),end,.028f,12);
            Rod(ClWeb,end,head+V(0,-.127f,.144f),.026f,12);
            Hose(Hydraulic,ram,ram+V(s*.057f,.108f,-.14f),p+V(.196f*s,-.451f,-.213f),p+V(.175f*s,0,0),.009f);
        }
        // One sealed-beam taxi light, not the LED array used by the NG.
        // Leave the full 250 mm visual compression and steering envelope
        // below the housing, including the inboard tyre shoulder at 40°.
        var lamp=hub+V(0,.704f,.191f);
        Box(StrutPaint,lamp,V(.193f,.196f,.064f));
        Box(Steel,lamp+V(0,.067f,-.059f),V(.144f,.091f,.065f));
        Rod(ClBushing,lamp,lamp+V(0,0,.046f),.087f,24);
        Rod(Al,lamp+V(0,0,.045f),lamp+V(0,0,.053f),.081f,24);
        Ball(TaxiLens,lamp+V(0,0,.053f),V(.074f,.074f,.017f),24);
        for(int j=-1;j<=1;j+=2)for(int k=-1;k<=1;k+=2){
            var bolt=lamp+V(.081f*j,.082f*k,.032f);
            Rod(Pin,bolt,bolt+V(0,0,.009f),.006f,6);
        }
        Beam(2,current,lamp-p+V(0,0,.085f),7,0,54,41);
    }

    // Two equal, rigid links. Construct the yoke around the oleo, with
    // the transverse hinge axis following the folded triangle's plane.
    const float ClDragLength=.632f;
    Vector3 ClDragAnchor=>V(0,-1.355f,MaxNoseZ+1.25f);
    static Vector3 ClDragLug=>V(0,-.858f,.139f);
    Transform clDragTop,clDragBottom;
    void ClMakeNoseBrace(Transform leg)
    {
        clDragTop=Begin("Classic nose drag yoke",leg,Vector3.zero);
        float l=ClDragLength;
        for(int s=-1;s<=1;s+=2){
            var a=V(.304f*s,0,0);
            var b=V(.076f*s,0,l);
            Rod(StrutPaint,a,b,.031f,12);
            Rod(Pin,a-V(.035f,0,0),a+V(.035f,0,0),.043f,12);
            var web=a+V(0,.018f,0);
            Panel(ClPrimer,web,web-V(.125f*s,0,0),b+V(.017f*s,.015f,-.141f),b+V(0,.018f,0),true);
        }
        Rod(StrutPaint,V(-.302f,0,0),V(.302f,0,0),.027f,14);
        Rod(Pin,V(-.12f,0,l),V(.12f,0,l),.045f,16);
        clDragBottom=Begin("Classic nose drag link",leg,Vector3.zero);
        for(int s=-1;s<=1;s+=2){
            var a=V(.046f*s,0,0);
            Rod(StrutPaint,a,a+V(0,0,l),.024f,12);
            Rod(Al,a+V(0,0,.12f),a+V(0,0,l-.136f),.029f,12);
        }
        Rod(Pin,V(-.075f,0,l),V(.075f,0,l),.038f,14);
        ClNoseBrace(leg);
    }
    void ClNoseBrace(Transform leg)
    {
        var a=ClDragAnchor;
        var b=leg.localPosition+leg.localRotation*ClDragLug;
        var d=b-a;
        float h=Mathf.Sqrt(Mathf.Max(0,ClDragLength*ClDragLength-.25f*d.sqrMagnitude));
        var knee=.5f*(a+b)+Vector3.Cross(Vector3.right,d).normalized*h;
        var inv=Quaternion.Inverse(leg.localRotation);
        void Link(Transform t,Vector3 start,Vector3 end){
            t.localPosition=inv*(start-leg.localPosition);
            t.localRotation=inv*Quaternion.LookRotation(end-start,Vector3.Cross(end-start,Vector3.right));
        }
        Link(clDragTop,a,knee);
        Link(clDragBottom,knee,b);
    }
    void ClRim(int s,int side,Vector3 c,float r,float width)
    {
        bool nose=s==0,outer=s==side;
        float bead=(nose?15:19)*.0127f;
        Vector3 Ax(float f)=>c+V(side*width*f,0,0);
        Vector3 Rad(float a,float d)=>V(0,Mathf.Cos(a)*d,Mathf.Sin(a)*d);
        void Ring(int colour,float d0,float d1,float x0,float x1){
            Grid(colour,48,2,(u,v)=>Ax(Mathf.Lerp(x0,x1,v))+Rad(u*Tau,Mathf.Lerp(d0,d1,v)),side<0);
        }
        Rod(Pin,Ax(nose?-.849f:-.714f),Ax(.67f),bead+.002f,40);
        Ring(StrutPaint,bead+.007f,bead+.012f,.711f,.916f);
        Ring(Al,bead+.012f,bead-.003f,.916f,.946f);
        Ring(ClWeb,bead-.003f,bead-.007f,.946f,.709f);
        Rod(StrutPaint,Ax(.664f),Ax(.726f),bead-.002f,44);
        if(outer){
            // Slightly convex white hub cap with a bolted inspection
            // plate, two recessed access points and a machined outer rim.
            Vector3 Face(float a,float rad,float offset=0)=>
                Ax(1.035f-.111f*rad*rad)+Rad(a,rad*(bead-.004f))+V(side*offset,0,0);
            Grid(StrutPaint,64,8,(u,v)=>Face(Tau*u,1-.934f*v),side<0);
            Rod(StrutPaint,Ax(.987f),Ax(1.036f),.017f,18);
            Grid(Pin,48,1,(u,v)=>Face(Tau*u,.365f-.008f*v,.0008f),side<0);
            for(int k=0;k<10;k++){
                float a=Tau*k/10;
                Rod(ClWeb,Face(a,.781f,-.001f),Face(a,.781f,.001f),.008f,8);
                Rod(Al,Face(a,.781f,.001f),Face(a,.781f,.004f),.004f,6);
            }
            for(int j=0;j<2;j++){
                float a=j*Mathf.PI;
                Rod(Pin,Face(a,.555f,-.003f),Face(a,.555f,.002f),.021f,16);
                Rod(Hydraulic,Face(a,.555f,.002f),Face(a,.555f,.003f),.0155f,16);
            }
        }else{
            Ring(StrutPaint,bead*.596f,bead*.397f,.723f,.984f);
            Rod(Al,Ax(.721f),Ax(.985f),bead*.407f,24);
            Rod(Steel,Ax(.984f),Ax(1.047f),bead*.22f,12);
            int n=nose?8:10;
            for(int k=0;k<n;k++){
                var lug=Rad(Tau*k/n,bead*.654f);
                var port=Rad(Tau*(k+.5f)/n,bead*.745f);
                Rod(Al,Ax(.717f)+lug,Ax(.835f)+lug,.014f,10);
                Rod(Steel,Ax(.832f)+lug,Ax(.927f)+lug,.011f,6);
                Rod(Pin,Ax(.723f)+port,Ax(.75f)+port,bead*.13f,12);
                Rod(Hydraulic,Ax(.749f)+port,Ax(.764f)+port,bead*.101f,12);
            }
        }
        if(cl500)FiveWheelFace(side,c,bead,width,outer);
        // Raised sidewall ribs, valve witness and balance mark.
        for(int j=0;j<2;j++){
            float radius=r*(.752f+j*.041f);
            Ring(TyreWall,radius+.004f,radius-.004f,1.004f,1.003f);
        }
        var dot=Rad(.18f,r*.768f);
        Rod(0xad362a,Ax(.991f)+dot,Ax(1.008f)+dot,.007f,10);
    }
}
