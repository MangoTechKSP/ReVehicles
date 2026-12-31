using UnityEngine;

internal sealed partial class Jet
{
    internal void Colliders757()
    {
        void Hull(string name,Vector3 point,Vector3 size,Quaternion orientation)
        {
            var t=new GameObject(name).transform;
            t.SetParent(root,false);t.localPosition=point;t.localRotation=orientation;
            t.gameObject.layer=root.gameObject.layer;
            t.gameObject.AddComponent<BoxCollider>().size=size;
        }
        void Section(float a,float b,float y,float radius)
        {
            var node=new GameObject("757 fuselage collider").transform;
            a=ShipStation757(a);b=ShipStation757(b);
            node.SetParent(root,false);node.localPosition=V(0,y,Z757((a+b)*.5f));
            node.gameObject.layer=root.gameObject.layer;
            CapsuleCollider shape=node.gameObject.AddComponent<CapsuleCollider>();
            shape.direction=2;shape.radius=radius;shape.height=b-a;
        }
        Section(.68f,6.7f,-.307f,1.10f);
        Section(3.53f,9.88f,-.024f,1.54f);
        Section(6.5f,38.54f,.029f,1.838f);
        Section(36.89f,43.55f,.289f,1.398f);
        Section(41.91f,46.27f,.909f,.547f);
        for(int s=-1;s<=1;s+=2){
            Hull("757 nacelle collider",Lip757(s)+V(0,0,-1.862f),V(2.29f,2.47f,3.95f),Quaternion.identity);
            Hull("757 hot section collider",Lip757(s)+V(0,0,-4.401f),V(1.093f,1.169f,1.54f),Quaternion.identity);
            for(int i=0;i<4;i++){
                float a=Mathf.Lerp(2.14f,18.61f,i*.25f),b=Mathf.Lerp(2.14f,18.61f,(i+1)*.25f);
                Vector3 left=Foil757(s,a,.43f,0),right=Foil757(s,b,.43f,0);
                Vector3 axis=(right-left).normalized*s;
                Quaternion rot=Quaternion.LookRotation(Vector3.Cross(axis,Vector3.up),Vector3.up);
                float chord=Chord757((a+b)*.5f);
                Hull("757 wing collider "+i,(left+right)*.5f,V((right-left).magnitude,.14f+.049f*chord,.655f*chord),rot);
            }
            Hull("757 tailplane collider",Stab757(s,3.88f,.44f,0),V(7.81f,.272f,2.13f),Quaternion.Euler(0,s*36,s*5));
        }
        Hull("757 fin collider",V(0,5.51f,TailZ757(43.81f)),V(.226f,7.18f,3.03f),Quaternion.Euler(-29,0,0));
    }

    void Distant757()
    {
        for(int s=-1;s<=1;s+=2){
            for(int i=1;i<body757.GetLength(0);i++){
                int j=i;
                Vector3 P(float u,float angle){
                    float station=Mathf.Lerp(ShipStation757(body757[j-1,0]),ShipStation757(body757[j,0]),u);
                    float y=Body757Value(station,2);
                    return Skin757(s,station,Mathf.Lerp(y,Body757Value(station,angle<0?3:4),Mathf.Abs(Mathf.Sin(angle))));
                }
                Grid(SkinPaint,1,8,(u,v)=>P(u,Mathf.Lerp(-.54f,Mathf.PI*.5f,v)),s<0);
                Grid(Belly,1,4,(u,v)=>P(u,Mathf.Lerp(-Mathf.PI*.5f,-.54f,v)),s<0);
            }
            foreach(float d in Windows757(s))Panel(Glass,Skin757(s,d-.11f,.553f,-.034f),Skin757(s,d+.11f,.553f,-.034f),
                Skin757(s,d+.11f,.941f,-.034f),Skin757(s,d-.11f,.941f,-.034f),true);
            Grid(Glass,6,4,(u,v)=>Skin757(s,1.89f+1.55f*u,.56f+v*.49f,-.027f),s<0);
            for(int f=-1;f<=1;f+=2){
                Grid(Al,10,6,(u,v)=>Foil757(s,Mathf.Lerp(1.86f,Boeing757.TipRoot,u),v,f),s!=f);
                Grid(Al,7,4,(u,v)=>Stab757(s,7.605f*u,v,f),s!=f);
                Grid(Tip,5,4,(u,v)=>Tip757(s,u,v,f),s!=f);
            }
            Grid(Fin,9,6,(u,v)=>Fin757(u,v,s),s>0);
            var lip=Lip757(s);
            Rod(Cowl,lip,lip-Vector3.forward*4.22f,1.303f,16);
            Rod(Dark,lip,lip+Vector3.forward*.024f,1.072f,16);
            Rod(0x838580,lip-Vector3.forward*4.22f,lip-Vector3.forward*5.61f,.6f,12);
            Box(Al,lip+V(0,1.32f,-2.31f),V(.306f,1.137f,3.79f));
        }
        lowGear=Begin("757 distant wheels",lowShell,Vector3.zero);
        foreach(var leg in legs757){
            var p=leg.WheelCenter;
            Rod(Steel,p,leg.Trunnion,.101f,8);
            for(int i=0;i<(leg.Side==0?1:2);i++){
                var axle=p+V(0,0,leg.Side==0?0:Boeing757.MainAxle*(i*2-1));
                Rod(Rubber,axle-Vector3.right*.452f,axle+Vector3.right*.452f,leg.Radius,10);
            }
        }
        Flush();
        lowShell.gameObject.layer=lowGear.gameObject.layer=root.gameObject.layer;
    }
}
