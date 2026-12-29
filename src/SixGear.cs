using UnityEngine;

internal sealed partial class Jet
{
    // ATA 32-10-00. The center fairing is fixed to the leg. The two
    // end panels rotate on separate hinges. Dimensions are fitted to
    // the modeled trunnion, lower stay and tyre envelope.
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
                    float run=1.071f-Mathf.Sqrt(.629f*.629f-dz*dz);
                    return V(s*(.424f+.010f*Mathf.Sin(v*Mathf.PI)+depth),-.749f-v*run,dz);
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
