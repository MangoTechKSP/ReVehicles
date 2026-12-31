using UnityEngine;

internal sealed partial class Jet
{
    internal void Colliders763()
    {
        Transform Place(string name,Vector3 center)
        {
            var node=new GameObject(name).transform;
            node.SetParent(root,false);
            node.localPosition=center;
            node.gameObject.layer=root.gameObject.layer;
            return node;
        }
        void Section(float a,float b,float y,float radius)
        {
            a=BodyStation763(a);b=BodyStation763(b);
            var shape=Place("767 fuselage collider",V(0,y,Z763((a+b)*.5f))).gameObject.AddComponent<CapsuleCollider>();
            shape.direction=2;
            shape.radius=radius;
            shape.height=b-a;
        }
        void Hull(string name,Vector3 center,Vector3 dimensions,Quaternion orientation)
        {
            var node=Place(name,center);
            node.localRotation=orientation;
            node.gameObject.AddComponent<BoxCollider>().size=dimensions;
        }

        Section(.64f,7.04f,-.46f,1.27f);
        Section(2.7f,10.91f,-.16f,1.94f);
        Section(5.50f,41.83f,-.058f,2.44f);
        Section(39.60f,47.23f,.361f,1.61f);
        Section(45.62f,52.79f,1.013f,.867f);
        for(int side=-1;side<=1;side+=2){
            Vector3 lip=Lip763(side);
            Hull("767 fan cowl collider",lip+V(0,0,-2.22f),V(2.482f,2.54f,4.11f),Quaternion.identity);
            Hull("767 core collider",lip+V(0,0,-4.68f),V(1.16f,1.31f,1.23f),Quaternion.identity);
            for(int i=0;i<5;i++){
                float a=Mathf.Lerp(2.54f,23.72f,i*.2f),b=Mathf.Lerp(2.54f,23.72f,(i+1)*.2f);
                Vector3 p=Foil763(side,a,.40f,0),q=Foil763(side,b,.40f,0);
                float chord=Chord763((a+b)*.5f);
                Hull("767 wing collider "+i,(p+q)*.5f,V((q-p).magnitude,.087f+.052f*chord,.64f*chord),
                    Quaternion.LookRotation(Vector3.Cross((q-p).normalized*side,Vector3.up),Vector3.up));
            }
            Hull("767 tailplane collider",Stab763(side,4.05f,.44f,0),V(9.15f,.277f,2.22f),Quaternion.Euler(0,side*30,side*5));
        }
        Hull("767 fin collider",Fin763(.52f,.48f,0),V(.25f,7.54f,2.42f),Quaternion.Euler(-39,0,0));
    }

    void Distant763()
    {
        for(int side=-1;side<=1;side+=2){
            for(int j=1;j<body763.GetLength(0);j++){
                int section=j;
                Vector3 Point(float u,float angle)
                {
                    float d=Mathf.Lerp(BodyStation763(body763[section-1,0]),BodyStation763(body763[section,0]),u);
                    float center=BodyProfile763(d,2),rim=BodyProfile763(d,angle<0?3:4);
                    return Skin763(side,d,Mathf.Lerp(center,rim,Mathf.Abs(Mathf.Sin(angle))));
                }
                Grid(SkinPaint,2,9,(u,v)=>Point(u,Mathf.Lerp(-.49f,Mathf.PI*.5f,v)),side<0);
                Grid(Belly,2,5,(u,v)=>Point(u,Mathf.Lerp(-Mathf.PI*.5f,-.49f,v)),side<0);
            }
            foreach(float d in Windows763(side))
                Panel(Glass,Skin763(side,d-.131f,.591f,-.03f),Skin763(side,d+.131f,.591f,-.03f),
                    Skin763(side,d+.131f,1.02f,-.03f),Skin763(side,d-.131f,1.02f,-.03f),true);
            Grid(Glass,9,4,(u,v)=>Skin763(side,1.89f+1.53f*u,.49f+.36f*u+v*(.43f-.13f*u),-.026f),side<0);
            foreach(int face in new[]{-1,1}){
                Grid(Al,12,6,(u,v)=>Foil763(side,Mathf.Lerp(2.49f,Boeing767.TipRoot,u),v,face),side!=face);
                Grid(Al,8,5,(u,v)=>Stab763(side,9.31f*u,v,face),side!=face);
                if(!short767)Grid(Tip,7,4,(u,v)=>Tip763(side,u,v,face),side!=face);
            }
            Grid(Fin,9,6,(u,v)=>Fin763(u,v,side),side>0);
            Vector3 lip=Lip763(side);
            Rod(Cowl,lip,lip+V(0,0,-4.36f),1.363f,18);
            Rod(Dark,lip,lip+V(0,0,.027f),1.18f,18);
            Rod(0x8f8880,lip+V(0,0,-4.36f),lip+V(0,0,-5.37f),.644f,12);
            Box(Al,lip+V(0,1.43f,-2.46f),V(.41f,1.21f,3.82f));
        }
        lowGear=Begin("767 distant wheels",lowShell,Vector3.zero);
        foreach(var leg in legs757){
            var wheel=leg.WheelCenter;
            Rod(Steel,wheel,leg.Trunnion,.121f,8);
            float spacing=leg.Side==0?Boeing767.NoseWheelX:Boeing767.MainWheelX;
            int count=leg.Side==0?1:2;
            for(int i=0;i<count;i++)for(int side=-1;side<=1;side+=2){
                Vector3 center=wheel+V(side*spacing,0,leg.Side==0?0:Boeing767.MainAxle*(2*i-1));
                float width=leg.Side==0?.164f:.212f;
                Rod(Rubber,center-Vector3.right*width,center+Vector3.right*width,leg.Radius,10);
            }
        }
        Flush();
        lowShell.gameObject.layer=lowGear.gameObject.layer=root.gameObject.layer;
    }
}
