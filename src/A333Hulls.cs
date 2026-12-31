using UnityEngine;

internal sealed partial class Jet
{
    internal void Colliders333()
    {
        Transform Node(string name,Vector3 p)
        {
            var t=new GameObject(name).transform;
            t.SetParent(root,false);
            t.localPosition=p;t.gameObject.layer=root.gameObject.layer;
            return t;
        }
        void Capsule(float a,float b,float y,float radius)
        {
            var node=Node("A330 pressure shell collider",V(0,y,Airbus333.Z((a+b)*.5f)));
            var collider=node.gameObject.AddComponent<CapsuleCollider>();
            collider.direction=2;collider.radius=radius;collider.height=b-a;
        }
        void Hull(string name,Vector3 p,Vector3 size,Quaternion rotation)
        {
            var t=Node(name,p);
            t.localRotation=rotation;
            t.gameObject.AddComponent<BoxCollider>().size=size;
        }
        Capsule(.43f,6.48f,-.348f,1.304f);
        Capsule(2.12f,11.72f,-.143f,2.219f);
        Capsule(5.78f,53.42f,.022f,2.775f);
        Capsule(51.25f,59.39f,.653f,1.632f);
        Capsule(57.66f,62.83f,1.307f,.798f);
        foreach(int side in new[]{-1,1}){
            var p=Intake333(side);
            Hull("A330 fan cowl collider",p+V(0,0,-2.43f),V(2.84f,2.91f,4.65f),Quaternion.identity);
            Hull("A330 exhaust collider",p+V(0,0,-5.37f),V(1.47f,1.53f,1.81f),Quaternion.identity);
            for(int i=0;i<6;i++){
                float low=Mathf.Lerp(2.82f,29.01f,i/6f),high=Mathf.Lerp(2.82f,29.01f,(i+1)/6f);
                var a=Foil333(side,low,.432f,0);var b=Foil333(side,high,.432f,0);
                var q=Quaternion.LookRotation(Vector3.Cross((b-a).normalized*side,Vector3.up),Vector3.up);
                float chord=Chord333((low+high)*.5f);
                Hull("A330 wing collider "+i,(a+b)*.5f,V((b-a).magnitude,.068f+.065f*chord,.70f*chord),q);
            }
            Hull("A330 horizontal stab collider",Horizontal333(side,4.79f,.432f,0),
                V(9.78f,.371f,2.94f),Quaternion.Euler(0,side*34,side*3.7f));
        }
        Hull("A330 vertical fin collider",Fin333(.527f,.464f,0),V(.397f,8.218f,3.018f),Quaternion.Euler(-34,0,0));
    }
    void Distant333()
    {
        for(int side=-1;side<=1;side+=2){
            for(int j=1;j<sections333.GetLength(0);j++){
                int row=j;
                Vector3 Shell(float t,float theta)
                {
                    float d=Mathf.Lerp(sections333[row-1,0],sections333[row,0],t);
                    float center=Section333(d,2);
                    return Skin333(side,d,Mathf.Lerp(center,Section333(d,theta<0?3:4),Mathf.Abs(Mathf.Sin(theta))));
                }
                Grid(SkinPaint,3,10,(u,v)=>Shell(u,Mathf.Lerp(-.533f,Mathf.PI*.5f,v)),side<0);
                Grid(Belly,3,5,(u,v)=>Shell(u,Mathf.Lerp(-Mathf.PI*.5f,-.533f,v)),side<0);
            }
            foreach(float s in Windows333)
                Panel(Glass,Skin333(side,s-.135f,WindowLine333(s)-.195f,-.014f),
                    Skin333(side,s+.135f,WindowLine333(s)-.195f,-.014f),
                    Skin333(side,s+.135f,WindowLine333(s)+.195f,-.014f),
                    Skin333(side,s-.135f,WindowLine333(s)+.195f,-.014f),true);
            for(int i=0;i<3;i++){
                int k=i;
                Grid(Glass,6,3,(u,v)=>GlassPoint333(side,k,u,Mathf.Lerp(
                    Mathf.Lerp(cockpitGlass333[k,1],cockpitGlass333[k+1,1],u),
                    Mathf.Lerp(cockpitGlass333[k,2],cockpitGlass333[k+1,2],u),v),-.019f),side<0);
            }
            foreach(int face in new[]{-1,1}){
                Grid(Al,19,7,(u,v)=>Foil333(side,Mathf.Lerp(2.82f,29.01f,u),v,face),side!=face);
                Grid(Al,11,7,(u,v)=>Horizontal333(side,9.7f*u,v,face),side!=face);
            }
            var start=Foil333(side,29.01f,0,0);
            Panel(Tip,start,start+V(side*1.14f,1.63f,-.82f),start+V(side*1.14f,1.63f,-1.59f),Foil333(side,29.01f,1,0),true);
            Grid(Fin,10,7,(u,v)=>Fin333(u,v,side),side>0);
            var cowl=Intake333(side);
            Rod(Cowl,cowl,cowl-Vector3.forward*4.97f,1.503f,21);
            Rod(Dark,cowl,cowl+Vector3.forward*.022f,1.273f,22);
            Rod(0x8e8e85,cowl-Vector3.forward*4.97f,cowl-Vector3.forward*6.69f,.746f,15);
            Box(Al,cowl+V(0,1.613f,-2.804f),V(.558f,1.211f,3.94f));
        }
        lowGear=Begin("A330 low detail undercarriage",lowShell,Vector3.zero);
        foreach(var leg in gear333){
            bool nose=leg.Side==0;
            Rod(Steel,leg.Hub,leg.Pivot,nose?.122f:.181f,9);
            for(int i=0;i<(nose?1:2);i++)
            for(int s=-1;s<=1;s+=2){
                var tire=leg.Hub+V(s*(nose?Airbus333.NoseHalfTrack:Airbus333.MainHalfTrack),0,nose?0:Airbus333.Axle*(i==0?1:-1));
                float w=nose?.1975f:.265f;
                Rod(Rubber,tire-V(w,0,0),tire+V(w,0,0),nose?Airbus333.NoseRadius:Airbus333.MainRadius,13);
            }
        }
        Flush();
        lowShell.gameObject.layer=lowGear.gameObject.layer=root.gameObject.layer;
    }
}
