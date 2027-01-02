using UnityEngine;

// 747-400 gear stations and tyre designations: Boeing D6-58326-1 Rev F,
// figs 2.2.1, 4.1.1 and 7.2.1. Positive Z points towards the nose.
// Pivot and linkage stations are fit to the cutouts, not rigging data.
internal sealed partial class Jet
{
    const float JumboRadius=.6223f,JumboHubY=JumboRadius-5.48f,JumboAxle=.735f;

    sealed class JumboLeg
    {
        internal int i,side;
        internal bool nose,wing;
        internal Vector3 pivot,hub,anchor,lug,ramBase,ramEnd;
        internal Transform arm,slide,steering,truck;
        internal readonly Transform[] rolls=new Transform[2],links=new Transform[2],
            brace=new Transform[2],jack=new Transform[2],tiltJack=new Transform[2];
        internal readonly Transform[] door=new Transform[4];
        internal readonly Vector3[] axis=new Vector3[4];
        internal readonly Transform[][] doorJacks={new Transform[2],new Transform[2]};
        internal readonly Vector3[] jackFeet=new Vector3[2],jackEyes=new Vector3[2];
        internal float stroke,steer,degreesPerSecond,phase,braceLength;
    }
    JumboLeg[] jumboLegs;

    static float JumboEase(float lo,float hi,float value)
    {
        float t=Mathf.Clamp01((value-lo)/(hi-lo));
        return t*t*(3-2*t);
    }

    internal void JumboGear()
    {
        if(jumboLegs!=null)return;
        jumboLegs=new JumboLeg[5];
        Begin("747-400 wheel wells and trunnions",root,Vector3.zero);
        for(int i=0;i<5;i++){
            int s=i==0?0:(i%2==1?-1:1);
            var g=jumboLegs[i]=new JumboLeg{i=i,side=s,nose=i==0,wing=i==1||i==2};
            g.hub=g.nose?V(0,JumboHubY,27.585f):g.wing?V(5.50f*s,JumboHubY,3.515f):V(1.92f*s,JumboHubY,.445f);
            g.pivot=g.nose?V(0,-1.44f,27.396f):g.wing?V(5.50f*s,-1.625f,3.515f):V(1.92f*s,-.88f,1.445f);
            if(intercontinental){
                Vector3 delta=V(Intercontinental.GearX(i)-g.hub.x,0,Intercontinental.GearZ(i)-g.hub.z);
                g.hub+=delta;
                g.pivot+=delta;
            }
            JumboWell(g);
        }
        for(int i=0;i<5;i++){
            var g=jumboLegs[i];
            JumboLeaves(g);
            JumboDoorJacks(g);
            JumboUnit(g);
        }
        Flush();
        PoseJumboGear(1,0);
    }

    // Called before the contact rays. A missed ray leaves the oleo fully
    // extended. Wheel spin is integrated once per physics step, not per view.
    internal void JumboResetContacts(float dt)
    {
        if(jumboLegs==null)return;
        for(int i=0;i<5;i++){
            var g=jumboLegs[i];
            g.phase=Mathf.Repeat(g.phase+g.degreesPerSecond*dt,360);
            g.degreesPerSecond=Mathf.MoveTowards(g.degreesPerSecond,0,dt*(g.nose?150:290));
            g.stroke=-.20f;
            g.steer=0;
        }
    }

    internal void JumboContact(int i,float compression,float steer,float speed)
    {
        if(jumboLegs==null||(uint)i>=5)return;
        var g=jumboLegs[i];
        g.stroke=Mathf.Clamp(compression,-.2f,.25f);
        float limit=g.nose?70:g.wing?0:13;
        g.steer=Mathf.Clamp(steer,-limit,limit);
        g.degreesPerSecond=speed*Mathf.Rad2Deg/JumboRadius;
    }

    internal void PoseJumboGear(float travel,float dt)
    {
        if(jumboLegs==null)return;
        float t=Mathf.Clamp01(travel);
        for(int i=0;i<5;i++){
            var g=jumboLegs[i];
            // Separate hydraulic circuits. No leg moves while its outer
            // closure is passing the wheel. Reversing the lever retraces it.
            float down=JumboEase(g.nose?.20f:g.wing?.24f:.19f,g.nose?.75f:g.wing?.79f:.74f,t);
            float fold=1-down;
            float mechanical=JumboEase(.035f,.18f,t);
            float hydraulic=mechanical*(1-JumboEase(.805f,.985f,t));
            JumboDoorPose(g,mechanical,hydraulic);
            Quaternion swing=g.wing?Quaternion.AngleAxis(-90*g.side*fold,Vector3.forward)
                :Quaternion.AngleAxis((g.nose?-90:64.9f)*fold,Vector3.right);
            g.arm.localRotation=swing;
            // Landed contact is sampled at each truck's centre. Compensate
            // for the lower axle of a tilted pair while on the approach.
            float flying=JumboEase(0,.20f,-g.stroke);
            float locked=1-JumboEase(.795f,.965f,t);
            // The folded body assembly uses a 24-degree effective rake to
            // represent the shortening linkage, not a measured bogie limit.
            float pitch=g.nose?0:Mathf.Lerp((g.wing?14:7)*flying,g.wing?51.7f:24,locked);
            float adjust=g.nose?0:JumboAxle*Mathf.Sin(pitch*Mathf.Deg2Rad)*(1-locked);
            float stroke=Mathf.Lerp(g.stroke,-.20f,locked)+adjust;
            Vector3 delta=Vector3.up*stroke;
            g.slide.localPosition=g.hub-g.pivot+delta;
            g.steering.localRotation=Quaternion.AngleAxis((1-locked)*g.steer,Vector3.up);
            g.truck.localRotation=Quaternion.AngleAxis(-pitch,Vector3.right);
            if(t<.65f)g.degreesPerSecond=Mathf.MoveTowards(g.degreesPerSecond,0,Mathf.Max(0,dt)*4900);
            Quaternion rolling=Quaternion.AngleAxis(g.phase,Vector3.right);
            g.rolls[0].localRotation=rolling;
            if(!g.nose)g.rolls[1].localRotation=rolling;
            JumboLinkPose(g,swing,delta);
        }
    }

    void JumboLinkPose(JumboLeg g,Quaternion swing,Vector3 delta)
    {
        // Fixed-length torque links meet at the circle-intersection knee.
        // Steering takes place below the sliding piston on a separate yoke.
        float len=g.nose?.455f:.508f;
        Vector3 a=g.hub+V(0,g.nose?.872f:.972f,-.158f);
        Vector3 b=g.hub+delta+V(0,g.nose?.197f:.209f,-.158f);
        Vector3 knee=.5f*(a+b)+Vector3.back*Mathf.Sqrt(Mathf.Max(0,len*len-.25f*(a-b).sqrMagnitude));
        JumboAim(g.links[0],a-g.pivot,knee-g.pivot,false);
        JumboAim(g.links[1],knee-g.pivot,b-g.pivot,false);
        // Fold the main brace in its own retraction plane. The center joint
        // stays on the side opposite the ceiling through the entire sweep.
        a=g.anchor;
        b=g.pivot+swing*(g.lug-g.pivot);
        Vector3 normal=g.wing?Vector3.forward:Vector3.right;
        Vector3 rad=Vector3.Cross(normal,b-a).normalized;
        if((g.wing&&g.side>0)||g.nose)rad=-rad;
        knee=.5f*(a+b)+rad*Mathf.Sqrt(Mathf.Max(0,g.braceLength*g.braceLength-.25f*(a-b).sqrMagnitude));
        JumboAim(g.brace[0],a,knee,false,normal);
        JumboAim(g.brace[1],knee,b,false,normal);
        JumboRamPose(g.jack,g.ramBase,g.pivot+swing*(g.ramEnd-g.pivot),g.nose?1.065f:g.wing?1.54f:.93f);
        if(!g.nose){
            // Both ends of the tilt actuator turn with the steering collar.
            var top=V(.216f,.673f,.073f);
            var low=g.truck.localRotation*V(.216f,.11f,-.48f);
            JumboRamPose(g.tiltJack,top,low,.595f);
        }
    }

    static void JumboAim(Transform part,Vector3 a,Vector3 b,bool scale,Vector3 hinge=default(Vector3))
    {
        Vector3 v=b-a;
        part.localPosition=a;
        if(hinge==Vector3.zero)hinge=Vector3.right;
        Vector3 u=Vector3.Cross(v,hinge);
        part.localRotation=u.sqrMagnitude>1e-9f?Quaternion.LookRotation(v,u):Quaternion.FromToRotation(Vector3.forward,v);
        if(scale)part.localScale=V(1,1,Mathf.Max(.0001f,v.magnitude));
    }
    // A continuous meridian with real recessed rain grooves. Preserve
    // the outside tyre radius used by the existing wheel contact model.
    void GroovedTire(Vector3 centre,float radius,float width,float shoulder,bool nose)
    {
        int count=nose?4:5;
        float halfSlot=nose?.024f:.021f,depth=nose?.010f:.014f;
        float Height(float x){
            float a=Mathf.Abs(x);
            return radius*(1-(1-shoulder)*a*a*a*a);
        }
        float at=-1,y=Height(-1);
        void To(float x,float drop=0){
            float top=Height(x)-drop;
            Grid(Rubber,56,1,(u,v)=>{
                float r=Mathf.Lerp(y,top,v);
                return centre+V(width*Mathf.Lerp(at,x,v),r*Mathf.Cos(Tau*u),r*Mathf.Sin(Tau*u));
            });
            at=x;y=top;
        }
        To(-.945f);To(-.834f);To(-.692f);
        for(int i=0;i<count;i++){
            float x=(i-(count-1)*.5f)*(nose?.293f:.246f);
            if(at<0&&x>0)To(0);
            To(x-halfSlot*1.5f);
            To(x-halfSlot,.0018f);
            To(x-halfSlot*.74f,depth);
            To(x+halfSlot*.74f,depth);
            To(x+halfSlot,.0018f);
            To(x+halfSlot*1.5f);
        }
        To(.692f);To(.834f);To(.945f);To(1);
    }

    void ForkMount(Vector3 hub,Vector3 pin,float r,bool lower)
    {
        var p=hub+pin;
        // Lugs on the fixed sleeve and the sliding collar move with
        // their respective parents. Leave the clevis in the middle clear.
        float sign=lower?-1:1;
        for(int s=-1;s<=1;s+=2){
            var tip=p+V(s*r*.66f,0,0);
            var foot=hub+V(s*r*.66f,pin.y+sign*r*.48f,pin.z*.46f);
            Rod(0x88959c,foot,tip,r*.65f,12);
            Rod(Steel,tip-Vector3.right*(r*.28f),tip+Vector3.right*(r*.28f),r*.88f,18);
        }
    }
    void StrutPipes(Vector3 pivot,Vector3 bottom,float radius)
    {
        var dir=(pivot-bottom).normalized;
        for(int end=0;end<=1;end++){
            var ring=bottom+dir*(.023f+end*.102f);
            Rod(Al,ring,ring+dir*.023f,radius+.012f,28);
            Rod(0x4a5459,ring-dir*.011f,ring,radius+.003f,28);
        }
        for(int s=-1;s<=1;s+=2){
            for(int j=0;j<2;j++){
                var d=V(s*(radius+.025f),0,-.038f-j*.035f);
                var a=pivot+d-dir*.095f;
                var b=bottom+d+dir*.191f;
                Rod(j==0?0x464e50:0x2c3031,a,b,.011f,10);
                for(int n=0;n<4;n++){
                    var at=Vector3.Lerp(a,b,.127f+n*.278f);
                    Rod(n==3?0x966941:Al,at,at+dir*.027f,.016f,12);
                    if(j==0)Rod(0x86949a,at,at-V(s*.066f,0,.024f),.013f,10);
                }
                Rod(Al,b,b-dir*.049f,.015f,12);
                Rod(Steel,b-dir*.049f,b-dir*.049f-V(s*.071f,0,0),.012f,10);
            }
        }
    }

    // A rigid fork pivots around the pin across local X. The second pin
    // sits along local Z, the axis that JumboAim points at the other pivot.
    void TorqueFork(Vector3 basePin,float length,float gauge,bool lower)
    {
        var last=basePin+Vector3.forward*length;
        float width=gauge*1.88f;
        float inner=lower?.55f:1f,outer=lower?1f:1.25f;
        var widthA=Vector3.right*width*(lower?inner:outer);
        var widthB=Vector3.right*width*(lower?outer:inner);
        Rod(Steel,basePin-widthA,basePin+widthA,gauge*.73f,16);
        Rod(Steel,last-widthB,last+widthB,gauge*.73f,16);
        for(int i=-1;i<=1;i+=2){
            var a=basePin+widthA*(i*.78f);
            var b=last+widthB*(i*.78f);
            Rod(Al,a,b,gauge*.46f,14);
            foreach(var end in new[]{a,b}){
                var pin=Vector3.right*(gauge*.39f);
                Rod(Al,end-pin,end+pin,gauge,20);
                Rod(0x525e62,end+pin*i,end+pin*(1.25f*i),gauge*.69f,18);
                Rod(Steel,end+pin*(1.25f*i),end+pin*(1.54f*i),gauge*.49f,6);
            }
        }
        var cross=Vector3.Lerp(widthA,widthB,.29f);
        var brace=Vector3.Lerp(basePin,last,.29f);
        Rod(0x7c8789,brace-cross*.79f,brace+cross*.79f,gauge*.37f,12);
    }
    static void PoseTorqueFork(Transform upper,Transform lower,Vector3 fixedPin,Vector3 slider,float length)
    {
        var travel=slider-fixedPin;
        float offset=Mathf.Sqrt(Mathf.Max(0,length*length-travel.sqrMagnitude*.25f));
        var elbow=(fixedPin+slider)*.5f+Vector3.Cross(Vector3.right,travel).normalized*offset;
        JumboAim(upper,fixedPin,elbow,false);
        JumboAim(lower,elbow,slider,false);
    }

    static void JumboRamPose(Transform[] pair,Vector3 a,Vector3 b,float barrel)
    {
        float run=(b-a).magnitude;
        float length=Mathf.Min(run*.972f,barrel);
        JumboAim(pair[0],a,a+(b-a).normalized*length,true);
        JumboAim(pair[1],b,a,true);
    }

    // Four door sections per gear. The forward nose pair and the main
    // wheel-well leaves close again at downlock. Strut doors stay deployed.
    void JumboLeaves(JumboLeg g)
    {
        if(g.nose){
            for(int s=-1;s<=1;s+=2){
                int j=s<0?0:1;
                JumboLeaf(g,j,s,.78f,0,26.88f,28.36f,-1,"Nose strut");
                JumboLeaf(g,j+2,s,.78f,0,28.36f,31.84f,-1,"Nose forward");
            }
        }else if(g.wing){
            // Hydraulic door folds inward around the centre keel. The
            // two mechanical leaves concertina outboard beside the leg.
            JumboLeaf(g,0,g.side,.53f,2.44f,2.25f,4.78f,-1,"Wing well inboard");
            JumboLeaf(g,1,g.side,2.44f,4.56f,2.25f,4.78f,0,"Wing well outboard");
            JumboLeaf(g,2,g.side,6.03f,5.23f,2.25f,4.78f,-1,"Wing strut outer");
            JumboLeaf(g,3,g.side,5.23f,4.56f,2.25f,4.78f,2,"Wing strut fairing");
        }else{
            JumboLeaf(g,0,g.side,2.825f,1.835f,-4.63f,-1.12f,-1,"Body well outer");
            JumboLeaf(g,1,g.side,1.835f,1.015f,-4.63f,-1.12f,0,"Body well inner");
            JumboLeaf(g,2,g.side,2.825f,2.065f,-1.12f,1.68f,-1,"Body strut outer");
            JumboLeaf(g,3,g.side,1.015f,2.065f,-1.12f,1.68f,-1,"Body strut inner");
        }
    }

    static void JumboDoorPose(JumboLeg g,float mechanical,float hydraulic)
    {
        for(int j=0;j<4;j++){
            float angle;
            if(g.nose)angle=((j&1)==0?-1:1)*(j<2?mechanical*97:hydraulic*101);
            else if(g.wing){
                angle=g.side*(j==0?-92*hydraulic:j==1?163*hydraulic:
                    j==2?99*mechanical:-18*mechanical);
            }else{
                angle=g.side*(j==0?99*hydraulic:j==1?-33*hydraulic:
                    j==2?104*JumboEase(.14f,1,mechanical):-105*mechanical);
            }
            g.door[j].localRotation=Quaternion.AngleAxis(angle,g.axis[j]);
        }
        for(int k=0;k<2;k++){
            var leaf=g.door[JumboJackLeaf(g,k)];
            Vector3 eye=leaf.localPosition+leaf.localRotation*g.jackEyes[k];
            JumboRamPose(g.doorJacks[k],g.jackFeet[k],eye,.404f);
        }
    }

    static int JumboJackLeaf(JumboLeg g,int k)=>g.nose?2+k:k==0?0:g.wing?2:3;
    void JumboDoorJacks(JumboLeg g)
    {
        for(int k=0;k<2;k++){
            var door=g.door[JumboJackLeaf(g,k)];
            int s=g.nose?(k==0?-1:1):g.side;
            float z=g.nose?31.73f:g.wing?4.685f:k==0?-4.53f:1.555f;
            int direction=s*(g.nose||g.wing==(k==1)?-1:1);
            var basePoint=JumboLip(door.localPosition.x,z);
            var foot=basePoint+V(direction*.084f,.582f,0);
            var eye=JumboLip(basePoint.x+direction*.218f,z)+V(0,.042f,0);
            g.jackFeet[k]=foot;
            g.jackEyes[k]=eye-door.localPosition;
            Begin("Door actuator bracket",root,foot);
            Box(Steel,foot-V(direction*.045f,0,0),V(.091f,.132f,.103f));
            Rod(Al,foot-V(0,0,.061f),foot+V(0,0,.061f),.034f,10);
            Hose(Hydraulic,foot,foot+V(direction*.075f,.088f,0),
                foot+V(0,.249f,0),foot+V(-direction*.084f,.283f,0),.010f);
            for(int j=0;j<2;j++){
                g.doorJacks[k][j]=Begin(j==0?"Door jack barrel":"Door jack piston",root,Vector3.zero);
                JumboRam(j,.031f);
            }
        }
    }

    Vector3 JumboLip(float x,float z)=>V(x,JumboKeel(Mathf.Abs(x),z),JumboZ(JumboDatum-z));

    void JumboLeaf(JumboLeg g,int j,int s,float hinge,float edge,float aft,float fore,int parent,string name)
    {
        var a=JumboLip(hinge*s,aft);
        var b=JumboLip(hinge*s,fore);
        g.axis[j]=(b-a).normalized;
        var mount=parent<0?root:g.door[parent];
        Vector3 origin=parent<0?Vector3.zero:g.door[parent].localPosition;
        g.door[j]=Begin(name+" door "+s,mount,a,origin);
        float w=Mathf.Abs(hinge-edge),length=fore-aft;
        // Curved panels follow the real cutout on all four edges. The
        // narrow recess at the hinge line is a rubber seal, not a hole.
        Vector3 P(float u,float v,float depth=0){
            float x=s*Mathf.Lerp(hinge,edge,u),z=Mathf.Lerp(aft,fore,v);
            return JumboLip(x,z)+Vector3.up*depth;
        }
        bool reverse=s*(edge-hinge)<0;
        int n=Mathf.CeilToInt(w*12),m=Mathf.CeilToInt(length*9);
        Grid(Belly,n,m,(u,v)=>P(u,v),reverse);
        Grid(StrutPaint,n,m,(u,v)=>P(u,v,.026f),!reverse);
        for(int k=0;k<2;k++){
            Grid(Pin,m,1,(u,v)=>P(k,u,.026f*v),reverse^(k==1));
            Grid(Pin,n,1,(u,v)=>P(u,k,.026f*v),reverse^(k==0));
        }
        float seam=.0075f/w;
        Grid(Hydraulic,1,m,(u,v)=>P(1-u*seam,v,-.0012f),!reverse);
        Grid(Hydraulic,n,1,(u,v)=>P(u,v*.006f/length,-.0012f),reverse);
        // Hat-section stampings around the perimeter and across the door.
        for(int k=0;k<=3;k++){
            float v=.064f+.872f*k/3;
            int turns=w>1.4f?8:4;
            for(int l=0;l<turns;l++){
                float u0=.08f+.84f*l/turns,u1=.08f+.84f*(l+1)/turns;
                Rod(Pin,P(u0,v,.039f),P(u1,v,.039f),.017f,6);
            }
            for(int end=0;end<2;end++){
                Vector3 h=P(end==0?.08f:.92f,v,.039f);
                Rod(Steel,h,h+V(0,.024f,0),.018f,8);
            }
        }
        for(int k=0;k<2;k++){
            float u=k==0?.08f:.92f;
            for(int l=0;l<6;l++)
                Rod(Pin,P(u,.064f+.872f*l/6,.037f),P(u,.064f+.872f*(l+1)/6,.037f),.015f,6);
        }
        for(int k=0;k<3;k++){
            float v=.12f+.38f*k;
            var h=P(.015f,v,.039f);
            Rod(Steel,h-V(0,0,.093f),h+V(0,0,.093f),.032f,10);
            Rod(Al,h-V(0,0,.041f),h+V(0,0,.041f),.038f,10);
            Rod(StrutPaint,h,P(.137f,v,.043f),.022f,8);
            var catchPin=P(.956f,v,.04f);
            Box(Steel,catchPin,V(.046f,.026f,.093f));
            Rod(Al,catchPin-V(0,0,.061f),catchPin+V(0,0,.061f),.012f,8);
        }
    }

    void JumboWell(JumboLeg g)
    {
        bool nose=g.nose,wing=g.wing;
        float a=nose?-.78f:(wing?.53f:1.015f)*g.side;
        float b=nose?.78f:(wing?6.03f:2.825f)*g.side;
        float left=Mathf.Min(a,b),right=Mathf.Max(a,b);
        float aft=nose?26.88f:wing?2.25f:-4.63f,fore=nose?31.84f:wing?4.78f:1.68f;
        float zc=.5f*(aft+fore),xc=.5f*(left+right);
        // The ceiling is below the passenger floor. Exposed recesses use
        // subdued primer with piping and a separate perimeter flange.
        float ceiling=nose?-.562f:wing?-.67f:-.565f;
        const int primer=0x636e69,channel=0x3a474a;
        Box(channel,V(xc,ceiling+.012f,JumboZ(JumboDatum-zc)),V(right-left,.024f,JumboZ(JumboDatum-fore)-JumboZ(JumboDatum-aft)));
        for(int k=0;k<2;k++){
            float x=k==0?left:right,side=k==0?1:-1;
            float z=k==0?aft:fore;
            Vector3 Across(float u,float v){
                var p=JumboLip(Mathf.Lerp(left,right,u),z);
                p.y=Mathf.Lerp(p.y,ceiling,v);return p;
            }
            Vector3 Along(float u,float v){
                var p=JumboLip(x,Mathf.Lerp(aft,fore,u));
                p.y=Mathf.Lerp(p.y,ceiling,v);return p;
            }
            Grid(primer,50,2,Across,k==1);
            Grid(primer,54,2,Along,k==0);
            Grid(channel,50,1,(u,v)=>Across(u,.017f+.024f*v)+V(0,0,.002f*side),k==1);
            Grid(channel,54,1,(u,v)=>Along(u,.017f+.024f*v)+V(.002f*side,0,0),k==0);
            int bays=Mathf.CeilToInt((fore-aft)/.52f);
            for(int l=1;l<bays;l++){
                float u=(float)l/bays;
                var start=Along(u,.085f);var end=Along(u,.97f);
                Box(Pin,(start+end)*.5f+V(.01f*side,0,0),V(.023f,end.y-start.y,.043f));
            }
            for(int l=0;l<3;l++){
                var start=Across(.055f,.72f+l*.095f)+V(0,0,.019f*side);
                var end=Across(.945f,.72f+l*.095f)+V(0,0,.019f*side);
                Rod(l==0?Al:Hydraulic,start,end,l==0?.016f:.011f,8);
            }
            float railX=x+.061f*side;
            Rod(Steel,V(railX,ceiling-.046f,JumboZ(JumboDatum-aft)),V(railX,ceiling-.046f,JumboZ(JumboDatum-fore)),.033f,8);
        }
        // Tie bars, loom, hydraulic manifolds and the uplock hook.
        int ribs=Mathf.CeilToInt((fore-aft)/.47f);
        for(int k=1;k<ribs;k++){
            float z=Mathf.Lerp(aft,fore,(float)k/ribs);
            Box(primer,V(xc,ceiling-.013f,JumboZ(JumboDatum-z)),V(right-left,.026f,.047f));
        }
        for(int k=0;k<3;k++){
            float x=left+.108f+k*.052f;
            Rod(k==1?Al:Hydraulic,V(x,ceiling-.057f,aft+.035f),V(x,ceiling-.057f,fore-.035f),.013f,8);
        }
        float qx=wing?g.side*4.25f:nose?.52f:g.side*2.46f;
        var valve=V(qx,ceiling-.116f,wing?fore-.17f:aft+.24f);
        Box(Steel,valve,V(.18f,.17f,.235f));
        for(int k=-1;k<=1;k++){
            var stub=valve+V(k*.05f,-.091f,0);
            Rod(Al,stub,stub-V(0,.038f,0),.021f,6);
            Hose(Hydraulic,stub-V(0,.038f,0),stub-V(0,.168f,0),
                stub+V(0,-.084f,wing?-.30f:.30f),stub+V(0,.19f,wing?-.30f:.30f),.009f);
        }
        var shaft=wing?Vector3.forward:Vector3.right;
        float spread=wing?.72f:nose?.50f:.56f;
        Rod(Steel,g.pivot-shaft*spread,g.pivot+shaft*spread,.122f,20);
        for(int s=-1;s<=1;s+=2){
            var p=g.pivot+s*shaft*(spread-.088f);
            Rod(Pin,p-shaft*.087f,p+shaft*.087f,.168f,14);
            Box(Steel,V(p.x,(p.y+ceiling)*.5f,p.z),wing?V(.356f,ceiling-p.y,.156f):V(.156f,ceiling-p.y,.356f));
            Rod(Al,p+s*shaft*.088f,p+s*shaft*.106f,.096f,16);
        }
        // Mounts lie in the retraction plane of the landing gear. The
        // hydraulic jack and folding drag brace have independent eyes.
        g.anchor=wing?V(3.01f*g.side,-.96f,4.29f):nose?V(.20f,-.785f,29.30f):V(g.hub.x+.13f*g.side,-.80f,-1.82f);
        g.lug=wing?V(5.42f*g.side,-2.79f,3.665f):nose?V(.14f,-2.966f,27.66f):V(g.hub.x+.13f*g.side,-2.951f,.30f);
        g.ramBase=wing?V(3.20f*g.side,-.913f,2.58f):nose?V(-.52f,-.94f,29.222f):V(g.hub.x-g.side*.51f,-.976f,-1.171f);
        g.ramEnd=wing?V(5.33f*g.side,-2.486f,3.226f):nose?V(-.155f,-2.295f,27.50f):V(g.hub.x-g.side*.153f,-2.29f,.70f);
        if(intercontinental){
            // Fixed bearings follow the stretched shell. Moving eyes stay
            // at their original offsets from the measured wheel station.
            float axleZ=nose?27.585f:wing?3.515f:.445f;
            var offset=Vector3.forward*(g.hub.z-axleZ);
            g.anchor.z=JumboZ(JumboDatum-g.anchor.z);
            g.ramBase.z=JumboZ(JumboDatum-g.ramBase.z);
            g.lug+=offset;
            g.ramEnd+=offset;
        }
        g.braceLength=(g.anchor-g.lug).magnitude*.502f;
        Box(Pin,g.anchor+Vector3.up*((ceiling-g.anchor.y)*.5f),V(.135f,ceiling-g.anchor.y,.125f));
        Box(Pin,g.ramBase+Vector3.up*((ceiling-g.ramBase.y)*.5f),V(.12f,ceiling-g.ramBase.y,.12f));
    }
}
