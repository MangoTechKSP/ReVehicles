using UnityEngine;

internal sealed partial class Jet
{
    static Vector3 Horizontal333(int side,float x,float t,int face)
    {
        float w=x/9.7f,c=Mathf.Lerp(8.47f,2.02f,w);
        float leading=Mathf.Lerp(53.15f,61.65f,w);
        float y=1.526f+.341f*w;
        float thick=Mathf.Lerp(.092f,.057f,w)*c*1.82f*Mathf.Sqrt(t)*(1-t);
        return V(side*x,y+thick*face,Airbus333.Z(leading+t*c));
    }
    static Vector3 Fin333(float height,float t,int face)
    {
        float start=Mathf.Lerp(52.43f,60.57f,height)-1.24f*Mathf.Pow(Mathf.Max(0,1-5.4f*height),1.94f);
        float end=Mathf.Lerp(61.20f,62.89f,height);
        float x=face*Mathf.Lerp(.101f,.050f,height)*(end-start)*2.03f*Mathf.Sqrt(t)*(1-t);
        return V(x,Mathf.Lerp(2.660f,Airbus333.Ground+Airbus333.Height,height),Airbus333.Z(Mathf.Lerp(start,end,t)));
    }
    void Tail333()
    {
        const float elevator=.757f,rudder=.717f;
        var pivot=Horizontal333(1,0,.284f,0);
        var trim=SurfaceLeaf333("A330 trimmable horizontal stabilizer",root,Vector3.zero,pivot,pivot+Vector3.right,1,Surface333.Stabilizer);
        for(int side=-1;side<=1;side+=2){
            Begin("A330 horizontal stab "+side,trim,pivot,pivot);
            foreach(int f in new[]{-1,1})
                Grid(0xbcc6d0,47,21,(u,v)=>Horizontal333(side,9.7f*u,elevator*v,f),f!=side);
            var p=Horizontal333(side,.97f,elevator,0);
            SurfaceLeaf333("A330 elevator "+side,trim,pivot,p,Horizontal333(side,9.58f,elevator,0),side,Surface333.Elevator);
            foreach(int f in new[]{-1,1})
                Grid(0xc1c9d0,43,15,(u,v)=>Horizontal333(side,Mathf.Lerp(.98f,9.60f,u),Mathf.Lerp(elevator+.004f,1,v),f),f!=side);
        }
        Begin("A330 swept fin",root,Vector3.zero);
        foreach(int f in new[]{-1,1}){
            Grid(Fin,47,24,(u,v)=>Fin333(u,rudder*v,f),f>0);
            Grid(StripePaint,23,6,(u,v)=>Fin333(.114f+.802f*u,.235f+.195f*u+.031f*v,f)+V(.0038f*f,0,0),f>0);
        }
        var hinge=Fin333(.031f,rudder,0);
        SurfaceLeaf333("A330 rudder",root,Vector3.zero,hinge,Fin333(.993f,rudder,0),1,Surface333.Rudder);
        foreach(int f in new[]{-1,1})
            Grid(Fin,42,17,(u,v)=>Fin333(u,Mathf.Lerp(rudder+.005f,1,v),f),f>0);
        Flush();
    }
    void RootFairing333()
    {
        Begin("A330 belly wing root fairing",root,Vector3.zero);
        for(int side=-1;side<=1;side+=2){
            void Draw(float from,float to)
            {
                Grid(Belly,28,26,(u,v)=>{
                    float d=Mathf.Lerp(from,to,u);
                    float rise=SectionRise(Mathf.InverseLerp(20.33f,40.14f,d),2.01f);
                    var body=Skin333(side,d,-2.80f+.93f*v,-.016f);
                    return body+V(side*1.421f*rise*Mathf.Sin(v*Mathf.PI*.74f),.613f*rise*v,0);
                },side<0);
            }
            Draw(20.33f,GearMainFore333);
            Draw(GearMainAft333,40.14f);
        }
    }
}
