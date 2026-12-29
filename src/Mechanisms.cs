using UnityEngine;
internal sealed partial class Jet
{
    void Tail(int s)
    {
        Begin("Empennage "+s,root,Vector3.zero);
        var a=V(.37f*s,1.18f,-11.85f);var b=V(.065f*s,9.07f,-18.58f);
        var c=V(.045f*s,9.07f,-19.98f);var d=V(.19f*s,1.35f,-18.27f);
        Grid(Navy,8,14,(u,v)=>Vector3.Lerp(Vector3.Lerp(a,d,u),Vector3.Lerp(b,c,u),v),s<0);
        for(int i=0;i<2;i++){
            float f=.27f+i*.2f;
            Panel(i==0?Aqua:White,Vector3.Lerp(a,d,f)+V(s*.028f,0,0),
                Vector3.Lerp(b,c,f+.05f)+V(s*.028f,0,0),Vector3.Lerp(b,c,f+.32f)+V(s*.028f,0,0),
                Vector3.Lerp(a,d,f+.14f)+V(s*.028f,0,0),true);
        }
        Rod(Al,a,b,.041f);
        if(s==1){
            Panel(Navy,a,b,V(-b.x,b.y,b.z),V(-a.x,a.y,a.z),true);
            Panel(Navy,b,c,V(-c.x,c.y,c.z),V(-b.x,b.y,b.z),true);
            rudder=Begin("Rudder",root,V(0,1.35f,-18.27f));
            Panel(Navy,V(0,1.35f,-18.27f),V(0,9.07f,-19.98f),V(0,9.07f,-20.53f),V(0,1.35f,-20.1f),true);
        }
        Begin("Stabilizer",root,Vector3.zero);
        var h=V(s*.5f,.96f,-17.88f);var k=V(s*7.175f,1.78f,-20.46f);
        Panel(0xbcc7d1,V(.5f*s,.96f,-14.25f),V(7.175f*s,1.78f,-19.45f),k,h,true);
        Rod(Al,V(.5f*s,.96f,-14.25f),V(7.175f*s,1.78f,-19.45f),.045f);
        elevators.Add(new Joint(Begin("Elevator",root,h),(k-h)*s,1));
        Panel(Al,h,k,k-V(0,0,.42f),h-V(0,0,1.25f),true);
    }
    void Gear(int s)
    {
        bool nose=s==0;
        var p=V(2.86f*s,-1.02f,nose?15.2f:-1.9f);
        var g=Begin(nose?"Nose gear":"Main gear",root,p);
        wheels.Add(new Joint(g,nose?Vector3.right:Vector3.forward,nose?1:-s));
        float r=nose?.343f:.56f;
        var hub=V(p.x,-3.2f+r,p.z);
        if(nose){
            for(int side=-1;side<=1;side+=2){
                var m=V(side*.195f,-1.986f,15.77f);
                Box(White,m,V(.032f,.411f,1.674f),Quaternion.Euler(-9,0,0));
                Box(0xb32d2d,m+V(.018f*side,-.09f,-.617f),V(.012f,.378f,.041f),Quaternion.Euler(-9,0,0));
                for(int k=0;k<3;k++){
                    var from=hub+V(.027f*side,.28f+.124f*k,.007f);
                    Rod(0x35404b,from,from+V(.098f*side,.066f,-.113f),.015f,8);
                    Rod(Al,from+V(.098f*side,.066f,-.113f),from+V(.003f*side,.122f,-.027f),.016f,8);
                }
            }
            Rod(Al,hub+V(0,.29f,0),hub+V(0,.54f,.32f),.046f);
            Rod(Steel,hub+V(0,.54f,.32f),hub+V(0,1.09f,.91f),.055f);
        }
        Rod(Steel,p,Vector3.Lerp(p,hub,.68f),.11f);
        Rod(Al,Vector3.Lerp(p,hub,.62f),hub,.075f);
        Rod(White,p+V(-s*.65f,0,-.65f),hub+V(0,.36f,0),.058f);
        Rod(Al,hub-V(.37f,0,0),hub+V(.37f,0,0),.09f);
        for(int side=-1;side<=1;side+=2){
            float width=nose?.103f:.188f;
            var center=hub+V(side*(width+.037f),0,0);
            Grid(Rubber,44,20,(u,v)=>{
                float t=u*Tau,a=v*Tau,rad=r*(.786f+.214f*Mathf.Cos(a));
                return center+V(width*Mathf.Sin(a),rad*Mathf.Cos(t),rad*Mathf.Sin(t));
            });
            Rod(Al,center-V(width,0,0),center+V(width,0,0),r*.61f,36);
            for(int i=0;i<10;i++){
                float a=i*Tau/10;
                var bolt=center+V(width*side,.405f*r*Mathf.Cos(a),.405f*r*Mathf.Sin(a));
                Rod(Steel,bolt,bolt+V(side*.02f,0,0),r*.081f,8);
            }
        }
    }
    float bend;
    internal void Pose(float roll,float pitch,float yaw,float flap,float spoiler,float door,float gear,float spool,float loadG,float dt)
    {
        if(yokes[0]&&yokes[0].gameObject.activeInHierarchy){
        foreach(var yoke in yokes)yoke.localRotation=Quaternion.Euler(pitch*10,0,-roll*76);
        gearLever.localRotation=Quaternion.Euler(Mathf.Lerp(42,-42,gear),0,0);
        flapLever.localRotation=Quaternion.Euler(32-68*flap,0,0);
        brakeLever.localRotation=Quaternion.Euler(29-68*spoiler,0,0);
        quadrant.localRotation=Quaternion.Euler(-31+63*spool,0,0);
        }
        bend=Mathf.Lerp(bend,Mathf.Clamp(loadG,-1,2.5f),1-Mathf.Exp(-4*dt));
        for(int i=0;i<flex.Count;i++)flex[i].Turn(bend*(.24f+.134f*(i%7)));
        foreach(var a in ailerons)a.Turn(roll*19);
        foreach(var a in flaps){a.Turn(-flap*35);a.pivot.localPosition=a.origin+V(0,-.12f,-.56f)*flap;}
        foreach(var a in elevators)a.Turn(pitch*23);
        foreach(var a in spoilers)a.Turn(48*Mathf.Max(spoiler,Mathf.Max(0,roll*Mathf.Sign(a.origin.x))*.45f));
        foreach(var a in fans)a.pivot.Rotate(Vector3.forward,spool*dt*1630);
        foreach(var a in wheels)a.Turn((1-gear)*88);
        rudder.localRotation=Quaternion.AngleAxis(-yaw*26,V(0,7.72f,-1.71f));
        for(int i=0;i<4;i++){
            int s=i<2?-1:1;
            float z=i%2==0?15:-13;
            float travel=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.28f,1,door));
            doors[i].localPosition=Skin(s,z,.24f)+V(s*.54f*Mathf.SmoothStep(0,1,door*2.4f),0,travel*1.07f);
        }
    }
}