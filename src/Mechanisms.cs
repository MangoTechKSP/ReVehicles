using UnityEngine;
internal sealed partial class Jet
{
    void Tail(int s)
    {
        Begin("Empennage "+s,root,Vector3.zero);
        var a=V(.37f*s,1.18f,-11.85f);var b=V(.065f*s,9.07f,-18.58f);
        var c=V(.045f*s,9.07f,-19.98f);var d=V(.19f*s,1.35f,-18.27f);
        Grid(Fin,8,14,(u,v)=>Vector3.Lerp(Vector3.Lerp(a,d,u),Vector3.Lerp(b,c,u),v),s<0);
        for(int i=0;i<2;i++){
            float f=.27f+i*.2f;
            Panel(i==0?StripePaint:White,Vector3.Lerp(a,d,f)+V(s*.028f,0,0),
                Vector3.Lerp(b,c,f+.05f)+V(s*.028f,0,0),Vector3.Lerp(b,c,f+.32f)+V(s*.028f,0,0),
                Vector3.Lerp(a,d,f+.14f)+V(s*.028f,0,0),true);
        }
        Rod(Al,a,b,.041f);
        if(s==1){
            Panel(Fin,a,b,V(-b.x,b.y,b.z),V(-a.x,a.y,a.z),true);
            Panel(Fin,b,c,V(-c.x,c.y,c.z),V(-b.x,b.y,b.z),true);
            rudder=Begin("Rudder",root,V(0,1.35f,-18.27f));
            Panel(Fin,V(0,1.35f,-18.27f),V(0,9.07f,-19.98f),V(0,9.07f,-20.53f),V(0,1.35f,-20.1f),true);
        }
        Begin("Stabilizer",root,Vector3.zero);
        var h=V(s*.5f,.96f,-17.88f);var k=V(s*7.175f,1.78f,-20.46f);
        Panel(0xbcc7d1,V(.5f*s,.96f,-14.25f),V(7.175f*s,1.78f,-19.45f),k,h,true);
        Rod(Al,V(.5f*s,.96f,-14.25f),V(7.175f*s,1.78f,-19.45f),.045f);
        elevators.Add(new Joint(Begin("Elevator",root,h),(k-h)*s,1));
        Panel(Al,h,k,k-V(0,0,.42f),h-V(0,0,1.25f),true);
    }
    // Ordering matches the three contact rays: port main, nose, starboard main.
    readonly Transform[] axles=new Transform[3],tires=new Transform[3];
    readonly Vector3[] neutral=new Vector3[3];
    readonly float[] spin=new float[3],rate=new float[3];
    internal void Contact(int index,float compression,float steer,float speed)
    {
        rate[index]=speed*Mathf.Rad2Deg/(index==1?.343f:.56f);
        axles[index].localPosition=neutral[index]+Vector3.up*Mathf.Clamp(compression,-.20f,.25f);
        axles[index].localRotation=Quaternion.AngleAxis(steer,Vector3.up);
    }
    internal void ResetContacts(float dt)
    {
        for(int i=0;i<3;i++){
            spin[i]=Mathf.Repeat(spin[i]+rate[i]*dt,360);
            tires[i].localRotation=Quaternion.AngleAxis(spin[i],Vector3.right);
            rate[i]=Mathf.MoveTowards(rate[i],0,dt*120);
            axles[i].localPosition=neutral[i]-Vector3.up*.2f;
            axles[i].localRotation=Quaternion.identity;
        }
    }
    readonly Transform[] bayDoors=new Transform[2];
    void NoseBay()
    {
        // Each leaf hinges on the pressure shell, independently of the
        // trunnion. The doors stay open with the leg down.
        for(int side=-1;side<=1;side+=2){
            var hinge=V(.406f*side,-1.855f,16.15f);
            bayDoors[side<0?0:1]=Begin("Nose bay "+side,root,hinge);
            for(int i=0;i<12;i++){
                float z0=14.94f+i*.207f,z1=z0+.207f;
                Vector3 Leaf(float z,float span,float inset){
                    float x=side*(.407f-.403f*span);
                    float a=Mathf.Acos(Mathf.Abs(x)/1.88f);
                    return Skin(side,z,-a,.012f-inset);
                }
                Grid(SkinPaint,4,1,(u,v)=>Leaf(Mathf.Lerp(z0,z1,v),u,0),side>0);
                Grid(0x919ca4,4,1,(u,v)=>Leaf(Mathf.Lerp(z0,z1,v),u,.026f),side<0);
                foreach(float edge in new[]{0f,1f})
                    Panel(Steel,Leaf(z0,edge,0),Leaf(z1,edge,0),Leaf(z1,edge,.026f),Leaf(z0,edge,.026f),true);
                if(i==1||i==10)
                    Rod(Al,Leaf(z0,.14f,.026f),Leaf(z0,.86f,.026f),.014f,8);
                if(i==2||i==3)
                    Grid(0xb73228,1,1,(u,v)=>Leaf(Mathf.Lerp(z0,z1,v),.62f+.065f*u,-.004f),side>0);
            }
        }
    }
    void Gear(int s)
    {
        bool nose=s==0;
        var p=V(2.86f*s,-1.02f,nose?15.2f:-1.9f);
        if(nose)NoseBay();
        var g=Begin(nose?"Nose gear":"Main gear",root,p);
        wheels.Add(new Joint(g,nose?Vector3.right:Vector3.forward,nose?-1:-s));
        float r=nose?.343f:.56f;
        var hub=V(p.x,-3.2f+r,p.z);
        if(nose){
            NoseLamp(g,p);
            for(int side=-1;side<=1;side+=2){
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
        Rod(White,p+V(-s*.65f,0,-.65f),Vector3.Lerp(p,hub,.65f),.058f);
        var axle=axles[s+1]=Begin("Oleo "+s,g,hub,p);
        neutral[s+1]=axle.localPosition;
        Rod(Al,Vector3.Lerp(p,hub,.46f),hub,.075f);
        tires[s+1]=Begin("Wheel pair "+s,axle,hub,hub);
        Rod(Al,hub-V(nose?.24f:.37f,0,0),hub+V(nose?.24f:.37f,0,0),.09f);
        for(int side=-1;side<=1;side+=2){
            float width=nose?.103f:.188f;
            var center=hub+V(side*(width+.037f),0,0);
            Grid(Rubber,44,32,(u,v)=>{
                float t=u*Tau,a=v*Tau,rad=r*(.786f+.214f*Mathf.Cos(a));
                int groove=Mathf.RoundToInt(v*32);
                if(groove==1||groove==31||groove==3||groove==29)rad-=r*.018f;
                return center+V(width*Mathf.Sin(a),rad*Mathf.Cos(t),rad*Mathf.Sin(t));
            });
            Rod(Al,center-V(width,0,0),center+V(width,0,0),r*.61f,36);
            Rod(Steel,center+V(width*side,0,0),center+V((width+.018f)*side,0,0),r*.515f,28);
            Rod(Al,center+V(width*side,0,0),center+V((width+.04f)*side,0,0),r*.25f,24);
            for(int i=0;i<10;i++){
                float a=i*Tau/10;
                var bolt=center+V(width*side,.405f*r*Mathf.Cos(a),.405f*r*Mathf.Sin(a));
                Rod(Al,bolt,bolt+V(side*.037f,0,0),r*.081f,8);
            }
        }
    }
    // Slope changes sampled at the seven spar midpoints, normalized
    // so integrating the slopes over the spans recovers tip displacement.
    static class BendProfile { internal static readonly float[] slope=BuildSlopes(); }
    static float[] BuildSlopes(){
        float[] weights=new float[7];
        float integral=0,previous=0;
        for(int i=0;i<7;i++){
            float t=((spans[i]+spans[i+1])*.5f-spans[0])/(spans[7]-spans[0]);
            float derivative=t*(2-t);
            integral+=derivative*(spans[i+1]-spans[i]);
            weights[i]=derivative-previous;
            previous=derivative;
        }
        for(int i=0;i<7;i++)weights[i]*=Mathf.Rad2Deg/integral;
        return weights;
    }
    internal int FlapSelector=-1;
    readonly float[] entryTravel=new float[4];
    bool individualEntries;
    internal void SetEntries(float l1,float l2,float r1,float r2)
    {
        individualEntries=true;
        entryTravel[0]=l1;entryTravel[1]=l2;entryTravel[2]=r1;entryTravel[3]=r2;
    }
    internal void Pose(float roll,float pitch,float yaw,float flap,float spoiler,float door,float gear,float spool,JetModel.WingResponse wings,float dt)
    {
        LightStep(dt);
        if(distant){
            if(lowGear.gameObject.activeSelf!=(gear>.5f))lowGear.gameObject.SetActive(gear>.5f);
            return;
        }
        if(yokes[0]&&yokes[0].gameObject.activeInHierarchy){
        foreach(var yoke in yokes)yoke.localRotation=Quaternion.Euler(pitch*10,0,-roll*76);
        gearLever.localRotation=Quaternion.Euler(Mathf.Lerp(42,-42,gear),0,0);
        flapLever.localRotation=Quaternion.Euler(32-68*(FlapSelector<0?JetModel.FlapPosition(flap,false):FlapSelector/8f),0,0);
        brakeLever.localRotation=Quaternion.Euler(29-68*spoiler,0,0);
        quadrant.localRotation=Quaternion.Euler(-31+63*spool,0,0);
        }
        for(int i=0;i<flex.Count;i++)
            flex[i].Turn((flex[i].sign<0?wings.left:wings.right)*BendProfile.slope[i%7]);
        for(int i=0;i<slats.Count;i++){
            var a=slats[i];
            float lead=JetModel.Leading(flap,i%7<2);
            float extension=i%7<2?.078f:.155f;
            a.Turn((i%7<2?32:21)*lead);
            a.pivot.localPosition=a.origin+V(0,-.085f,extension)*lead;
        }
        foreach(var a in ailerons)a.Turn(a.sign*JetModel.Aileron(roll,a.sign));
        float fowler=1-(1-flap)*(1-flap);
        float deflection=JetModel.FlapPosition(flap,true);
        foreach(var a in flaps){
            a.Turn(-deflection);
            a.pivot.localPosition=a.origin+V(0,-.126f*flap,-.56f*fowler);
        }
        foreach(var a in elevators)a.Turn(pitch*23);
        foreach(var a in spoilers)a.Turn(48*JetModel.Spoiler(spoiler,roll,a.sign));
        foreach(var a in fans)a.pivot.Rotate(Vector3.forward,spool*dt*1630);
        float doorsOpen=Mathf.SmoothStep(0,1,Mathf.InverseLerp(0,.32f,gear));
        for(int i=0;i<2;i++)
            bayDoors[i].localRotation=Quaternion.AngleAxis((i==0?-1:1)*doorsOpen*96,Vector3.forward);
        foreach(var a in wheels){
            bool nose=a.axis.x>.9f;
            float travel=Mathf.SmoothStep(0,1,Mathf.InverseLerp(nose?.19f:0,1,gear));
            a.Turn((1-travel)*(nose?92:88));
            if(a.pivot.gameObject.activeSelf!=(gear>.001f))a.pivot.gameObject.SetActive(gear>.001f);
        }
        rudder.localRotation=Quaternion.AngleAxis(-yaw*26,V(0,7.72f,-1.71f));
        for(int i=0;i<4;i++){
            int s=i<2?-1:1;
            float z=i%2==0?15:-13;
            float fraction=individualEntries?entryTravel[i]:door;
            float unlock=Mathf.SmoothStep(0,1,Mathf.InverseLerp(0,.14f,fraction));
            if(doorHandles[i])doorHandles[i].localRotation=Quaternion.Euler(-90*unlock,0,0);
            float travel=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.32f,1,fraction));
            float reach=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.12f,.45f,fraction));
            float arc=Mathf.Sin(travel*Mathf.PI);
            float outward=-.026f*unlock+.367f*reach+.324f*arc;
            doors[i].localPosition=Skin(s,z,.24f)+V(s*outward,.026f*unlock,travel*1.08f);
            doors[i].localRotation=Quaternion.Euler(0,s*(7*arc-2*(unlock-reach)),0);
        }
    }
}