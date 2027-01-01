using UnityEngine;

internal sealed partial class Jet
{
    // ATA 32-10-00. The center fairing is fixed to the leg. The two
    // end panels rotate on separate hinges. Dimensions are fitted to
    // the modeled trunnion, lower stay and tyre envelope.
    // Hard lines on the curved pressure web. Leave the innermost 40 mm
    // to the flexible seal. Tie both ends into the straight wall runs.
    void NgWeb(int s,float z,float stowed,float roof)
    {
        Vector3 Wall(float u,float y,float depth){
            float a=(u-.5f)*Mathf.PI;
            return V(s*(stowed-(NgThroat-depth)*Mathf.Cos(a)),y,z+(NgThroat-depth)*Mathf.Sin(a));
        }
        for(int j=0;j<3;j++){
            float h=-.794f-.073f*j;
            Grid(j==1?Al:Hydraulic,40,7,(u,v)=>Wall(u,h+.011f*Mathf.Cos(Tau*v),.026f+.011f*Mathf.Sin(Tau*v)),s<0);
            for(int k=-1;k<=1;k+=2){
                var a=Wall(k<0?0:1,h,.026f);
                Rod(j==1?Al:Hydraulic,a,a+V(s*.054f,0,0),.011f,8);
                Rod(ClBushing,a+V(s*.018f,0,0),a+V(s*.045f,0,0),.015f,6);
            }
        }
        for(int i=0;i<9;i++){
            float u=(i+.5f)/9;
            var q=Quaternion.Euler(0,s*(u-.5f)*180,0);
            Box(ClWeb,Wall(u,(roof-1.825f)*.5f,.005f),V(.018f,1.825f+roof,.046f),q);
            Box(Pin,Wall(u,-.867f,.022f),V(.034f,.248f,.024f),q);
            foreach(float y in new[]{-.761f,-.975f,-1.27f,-1.69f})
                Rod(Pin,Wall(u,y,.012f),Wall(u,y,y>-1?.041f:.018f),.008f,6);
        }
        for(int i=1;i<9;i++){
            float u=i/9f;
            Rod(ClWeb,Wall(u,-1.347f,0),Wall(u,-1.347f,.009f),.082f,16);
            Rod(ClPrimer,Wall(u,-1.347f,.009f),Wall(u,-1.347f,.012f),.066f,16);
            Rod(ClBushing,Wall(u,-1.347f,.012f),Wall(u,-1.347f,.017f),.019f,6);
        }
    }

    void NgSaddle(Vector3 p)
    {
        // A cast fork with a shallow filleted arch over each pivot.
        for(int j=-1;j<=1;j+=2){
            var b=p+V(0,0,j*.277f);
            Box(ClWeb,b+V(0,.327f,0),V(.713f,.09f,.196f));
            var end=b+V(0,0,j*.102f);
            Rod(Pin,b,end,.148f,24);
            Rod(StrutPaint,end,end+V(0,0,j*.014f),.115f,24);
            Rod(ClBushing,end,end+V(0,0,j*.021f),.073f,20);
            Rod(Pin,end,end+V(0,0,j*.026f),.056f,8);
            for(int k=0;k<8;k++){
                var pin=end+V(.094f*Mathf.Cos(Tau*k/8),0,.014f*j)+V(0,.094f*Mathf.Sin(Tau*k/8),0);
                Rod(Steel,pin,pin+V(0,0,j*.009f),.011f,6);
            }
            for(int side=-1;side<=1;side+=2){
                var lug=b+V(side*.284f,.277f,0);
                Rod(ClBushing,lug,lug+V(0,-.017f,0),.035f,6);
                Rod(StrutPaint,b+V(.101f*side,.029f,0),lug,.044f,12);
            }
        }
    }

    // Each loom terminates at a circular coupling on the common pin.
    // LookRotation reverses local X and the aft normal at the knee.
    void NgTorqueLoom(bool upper,float length)
    {
        const int blue=0x335b97,amber=0xedb22e,orange=0xc8491b,brass=0xab8c4d;
        float sign=upper?-1:1;
        Vector3 Point(float x,float y,float z)=>V(sign*x,-sign*y,z);
        for(int j=-1;j<=1;j+=2){
            float x=.067f*j;
            var start=Point(x,0,0);
            var finish=Point(x,0,length);
            Rod(Hydraulic,start,finish,.021f,9);
            Rod(Pin,Point(.038f*j,0,0),Point(.101f*j,0,0),.038f,16);
            Rod(brass,Point(.101f*j,0,0),Point(.112f*j,0,0),.019f,6);
            var a=Point(x,.025f,.014f);
            var b=Point(x,.025f,length-.014f);
            var delta=Point(j*.018f,0,0);
            foreach(int n in new[]{0,1}){
                var d=n*delta;
                float r=n==0?.009f:.004f;
                Hose(n==0?blue:amber,a+d,a+d+Point(.028f*j,.053f,.111f),
                    b+d+Point(-.021f*j,.031f,-.103f),b+d,r);
            }
            for(int n=0;n<2;n++){
                var clamp=Point(x+(n==0?.009f:-.003f)*j,.052f,n==0?.117f:length-.127f);
                Box(Hydraulic,clamp,V(.073f,.03f,.022f));
                Rod(Pin,clamp,clamp-Point(0,.053f,0),.011f,8);
                for(int t=-1;t<=1;t+=2){
                    var stud=clamp+Point(.025f*t,.013f,0);
                    Rod(brass,stud,stud+Point(0,.008f,0),.006f,6);
                }
            }
            Rod(Pin,start,Point(x,.029f,.025f),.013f,8);
            Rod(Pin,finish,Point(x,.029f,length-.025f),.013f,8);
        }
        var a0=Point(0,.018f,0);
        var b0=Point(0,.018f,length);
        Hose(orange,a0,a0+Point(.04f,.115f,.18f),b0+Point(-.042f,.065f,-.16f),b0,.012f);
        Rod(Pin,Point(-.072f,.016f,.205f),Point(.072f,.016f,.205f),.012f,8);
        Rod(Hydraulic,Point(0,.016f,.205f),Point(0,.087f,.205f),.012f,8);
        Rod(StrutPaint,Point(0,.086f,.188f),Point(0,.086f,.228f),.017f,10);
        if(!upper)return;
        for(int j=-1;j<=1;j+=2){
            var t=Point(j*.127f,.022f,.054f);
            Box(StrutPaint,t,V(.067f,.056f,.068f));
            Box(Hydraulic,t+Point(0,.029f,0),V(.055f,.004f,.041f));
            Rod(StrutPaint,t,Point(.075f*j,0,.044f),.02f,8);
            for(int k=-1;k<=1;k+=2){
                var bolt=t+Point(k*.018f,.029f,.026f);
                Rod(brass,bolt,bolt+Point(0,.004f,0),.005f,6);
            }
        }
    }

    sealed class SixDoor
    {
        internal Transform panel,link;
        internal float arm,phase,length,branch;
        internal int side;
        internal Vector3 hinge;
        internal float error;

        internal void Move(Vector3 joint)
        {
            // Solve in the panel parent's frame, with X positive outboard.
            // Project the rod sphere onto the plane of the crank.
            var d=joint-hinge;
            float r=Mathf.Sqrt(d.x*d.x+d.y*d.y);
            float cosine=(d.sqrMagnitude+arm*arm-length*length)/(2*r*arm);
            float phi=Mathf.Atan2(d.y,d.x*side)+branch*Mathf.Acos(Mathf.Clamp(cosine,-1,1));
            var end=hinge+V(side*arm*Mathf.Cos(phi),arm*Mathf.Sin(phi),0);
            panel.localRotation=Quaternion.AngleAxis(side*(phi*Mathf.Rad2Deg-phase),Vector3.forward);
            link.localPosition=joint;
            link.localRotation=Quaternion.LookRotation(end-joint,Vector3.up);
            error=Mathf.Abs((end-joint).magnitude-length);
        }
    }
    SixDoor[] sixDoors;
    internal float SixLinkError(int i)=>sixDoors[i].error;

    void SixDoorPanels(int s,Transform leg)
    {
        if(sixDoors==null)sixDoors=new SixDoor[4];
        for(int k=0;k<2;k++){
            bool inner=k==0;
            var parent=inner?leg:root;
            var pin=inner?V(.424f*s,-.749f,-.04786f):leg.localPosition+V(.36f*s,.045f,.211f);
            var door=new SixDoor{
                side=s,hinge=pin,branch=inner?-1:1,arm=inner?.07723136f:.09131781f,
                phase=inner?117.87471f:-20.95676f,length=inner?.45054024f:.3064305f
            };
            sixDoors[(s<0?0:2)+k]=door;
            string id=(inner?"inner ":"outer ")+s;
            door.panel=Begin("NG door "+id,parent,pin);
            Vector3 Surface(float u,float v,float depth=0){
                float t=2*u-1;
                if(inner){
                    // The two points at the corners wrap around the wheel.
                    float dz=t*(.359f+.059f*v);
                    float run=1.071f-Mathf.Sqrt(.661f*.661f-dz*dz);
                    // Roll outboard while still above the tyre crown.
                    // A straight taper crosses the loaded outer shoulder.
                    return V(s*(.424f+.215f*Mathf.SmoothStep(0,1,v/.35f)+.010f*Mathf.Sin(v*Mathf.PI)+depth),-.749f-v*run,dz);
                }
                return leg.localPosition+V(s*(.36f+.369f*v),.045f+.017f*Mathf.Sin(v*Mathf.PI)+depth,t*(.317f-.013f*v));
            }
            Grid(0xc7cfd6,26,10,(u,v)=>Surface(u,v),s<0);
            Grid(ClPrimer,26,10,(u,v)=>Surface(u,v,-.012f),s>0);
            for(int edge=0;edge<=1;edge++){
                Grid(Pin,26,1,(u,v)=>Surface(u,edge,-.012f*v),(s>0)^(edge==1));
                Grid(Steel,10,1,(u,v)=>Surface(edge,u,-.012f*v),(s<0)^(edge==1));
                float f=edge==0?.089f:.911f;
                Rod(ClWeb,Surface(f,.06f,-.017f),Surface(f,.88f,-.017f),.009f,10);
                for(int n=0;n<7;n++){
                    var a=Surface(f,.085f+.131f*n,.0006f);
                    Rod(Pin,a,a+(inner?V(.0015f*s,0,0):Vector3.up*.0015f),.0045f,7);
                }
            }
            for(int j=-1;j<=1;j++){
                var h=Surface(.5f+.36f*j,0);
                Rod(Al,h-Vector3.forward*.045f,h+Vector3.forward*.045f,.019f,14);
                Rod(Steel,h-Vector3.forward*.053f,h+Vector3.forward*.053f,.009f,10);
            }
            var bell=pin+Quaternion.AngleAxis(s*door.phase,Vector3.forward)*Vector3.right*(s*door.arm);
            Rod(ClWeb,pin,bell,.014f,12);
            Rod(Steel,bell-Vector3.forward*.025f,bell+Vector3.forward*.025f,.017f,12);
            door.link=Begin("NG door pushrod "+id,parent,Vector3.zero);
            var end=Vector3.forward*door.length;
            Rod(Al,Vector3.zero,end,.009f,10);
            Rod(ClWeb,end*.18f,end*.77f,.014f,12);
            foreach(var p in new[]{Vector3.zero,end})Ball(Pin,p,V(.019f,.019f,.019f),12);
        }
    }
    void SixDoorPose(int i,int s,Transform leg,Vector3 knee,Vector3 lug)
    {
        if(sixDoors==null||sixDoors[i*2]==null)return;
        sixDoors[i*2].Move(Vector3.Lerp(lug,knee,.14675167f));
        sixDoors[i*2+1].Move(leg.localPosition+leg.localRotation*V(.00842287f*s,-.03246479f,.211f));
    }
}
