using UnityEngine;

internal sealed partial class Jet
{
    void WingRootFairing77w()
    {
        Begin("777 wing box fairing",root,Vector3.zero);
        for(int side=-1;side<=1;side+=2){
            void Fairing(float first,float last,int steps)
            {
                Grid(Belly,steps,19,(u,v)=>{
                    float d=Mathf.Lerp(first,last,u);
                    var point=BodySkin777(side,d,-2.973f+.332f*v,-.011f);
                    float t=Mathf.InverseLerp(WingStation777(23.97f),WingStation777(49.11f),d);
                    float depth=SectionRise(t,1.77f)*Mathf.Sin(Mathf.PI*.79f*v);
                    return point+V(side*1.387f*depth,.886f*depth*v,0);
                },side<0);
            }
            Fairing(WingStation777(23.97f),TwinMainFore,27);
            Fairing(TwinMainAft,WingStation777(49.11f),26);
        }
        Flush();
    }

    internal void Colliders77w()
    {
        Transform Build(string name,Vector3 center)
        {
            var node=new GameObject(name).transform;
            node.SetParent(root,false);
            node.localPosition=center;
            node.gameObject.layer=root.gameObject.layer;
            return node;
        }
        void Barrel(float from,float to,float y,float r)
        {
            var node=Build("777 fuselage collider",V(0,y,Z777((ShortStation777(to)+ShortStation777(from))*.5f)));
            var collider=node.gameObject.AddComponent<CapsuleCollider>();
            collider.direction=2;
            collider.height=to-from;
            collider.radius=r;
        }
        void Hull(string name,Vector3 p,Vector3 size,Quaternion rotation)
        {
            var node=Build(name,p);
            node.localRotation=rotation;
            node.gameObject.AddComponent<BoxCollider>().size=size;
        }

        Barrel(.58f,6.68f,-.59f,1.388f);
        Barrel(2.39f,11.57f,-.22f,2.34f);
        Barrel(5.70f,61.20f,-.019f,3.012f);
        Barrel(59.52f,68.37f,.434f,1.933f);
        Barrel(66.46f,72.83f,1.09f,.932f);
        for(int side=-1;side<=1;side+=2){
            Vector3 lip=Lip77w(side);
            Hull("777 fan cowl collider",lip+V(0,0,-3.19f),V(3.46f,3.58f,5.68f),Quaternion.identity);
            Hull("777 engine core collider",lip+V(0,0,-6.55f),V(1.65f,1.69f,1.51f),Quaternion.identity);
            for(int i=0;i<6;i++){
                float end=HalfSpan777-.51f;
                float from=Mathf.Lerp(3.12f,end,i/6f),to=Mathf.Lerp(3.12f,end,(i+1)/6f);
                var a=Foil77w(side,from,.43f,0);var b=Foil77w(side,to,.43f,0);
                float chord=Chord77w((from+to)*.5f);
                var rot=Quaternion.LookRotation(Vector3.Cross((b-a).normalized*side,Vector3.up),Vector3.up);
                Hull("777 wing collider "+i,(a+b)*.5f,V((b-a).magnitude,.13f+.058f*chord,.67f*chord),rot);
            }
            Hull("777 stabilizer collider",Stab777(side,5.48f,.427f,0),V(10.77f,.405f,3.32f),Quaternion.Euler(0,side*27,side*5));
        }
        Hull("777 fin collider",Fin77w(.52f,.481f,0),V(.37f,8.45f,3.25f),Quaternion.Euler(-34,0,0));
    }

    void Distant77w()
    {
        for(int side=-1;side<=1;side+=2){
            for(int i=1;i<body77w.GetLength(0);i++){
                int row=i;
                Vector3 P(float u,float angle)
                {
                    float d=Mathf.Lerp(ShortStation777(body77w[row-1,0]),ShortStation777(body77w[row,0]),u),center=BodyProfile777(d,2);
                    float rim=BodyProfile777(d,angle<0?3:4);
                    return BodySkin777(side,d,Mathf.Lerp(center,rim,Mathf.Abs(Mathf.Sin(angle))));
                }
                Grid(SkinPaint,3,9,(u,v)=>P(u,Mathf.Lerp(-.52f,Mathf.PI*.5f,v)),side<0);
                Grid(Belly,3,5,(u,v)=>P(u,Mathf.Lerp(-Mathf.PI*.5f,-.52f,v)),side<0);
            }
            foreach(float d in Windows77w(side))
                Panel(Glass,BodySkin777(side,d-.138f,.598f,-.021f),BodySkin777(side,d+.138f,.598f,-.021f),
                    BodySkin777(side,d+.138f,1.046f,-.021f),BodySkin777(side,d-.138f,1.046f,-.021f),true);
            Grid(Glass,10,4,(u,v)=>BodySkin777(side,1.97f+2.33f*u,.573f+.13f*u+v*(.17f+.45f*u),-.028f),side<0);
            foreach(int face in new[]{-1,1}){
                Grid(Al,15,7,(u,v)=>Foil77w(side,Mathf.Lerp(2.95f,29.52f,u),v,face),side!=face);
                Grid(Tip,6,5,(u,v)=>Foil77w(side,Mathf.Lerp(29.52f,HalfSpan777,u),v,face),side!=face);
                Grid(Al,9,6,(u,v)=>Stab777(side,10.765f*u,v,face),side!=face);
            }
            Grid(Fin,11,7,(u,v)=>Fin77w(u,v,side),side>0);
            Vector3 lip=Lip77w(side);
            Rod(Cowl,lip,lip+V(0,0,-6.08f),1.94f,22);
            Rod(Dark,lip,lip+V(0,0,.024f),1.681f,24);
            Rod(0x8e8780,lip+V(0,0,-6.08f),lip+V(0,0,-7.44f),.873f,15);
            Box(Al,lip+V(0,1.95f,-2.87f),V(.56f,1.339f,4.534f));
        }
        lowGear=Begin("777 distant wheels",lowShell,Vector3.zero);
        foreach(var gear in trucks77w){
            Vector3 wheel=gear.Wheel;
            Rod(Steel,wheel,gear.Pivot,.162f,9);
            if(gear.Side==0)
                Rod(Rubber,wheel-Vector3.right*.49f,wheel+Vector3.right*.49f,TireRadius777(true),11);
            else for(int j=0;j<3;j++){
                float z=j==0?Boeing777.FrontAxle:j==1?0:-Boeing777.AftAxle;
                var axle=wheel+V(0,0,z);
                foreach(int side in new[]{-1,1}){
                    var center=axle+Vector3.right*(side*Boeing777.MainHalfWheels);
                    Rod(Rubber,center-Vector3.right*.264f,center+Vector3.right*.264f,TireRadius777(false),12);
                }
            }
        }
        Flush();
        lowShell.gameObject.layer=lowGear.gameObject.layer=root.gameObject.layer;
    }
}
