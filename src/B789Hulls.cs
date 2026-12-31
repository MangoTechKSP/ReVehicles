using UnityEngine;

internal sealed partial class Jet
{
    internal void Colliders789()
    {
        Transform Node(string name,Vector3 local)
        {
            var t=new GameObject(name).transform;
            t.SetParent(root,false);
            t.localPosition=local;t.gameObject.layer=root.gameObject.layer;
            return t;
        }
        void Barrel(float a,float b,float y,float radius)
        {
            a=ShellStation787(a);b=ShellStation787(b);
            var t=Node("787 pressure shell collider",V(0,y,Boeing789.Z((a+b)*.5f)));
            var c=t.gameObject.AddComponent<CapsuleCollider>();
            c.direction=2;c.radius=radius;c.height=b-a;
        }
        void Hull(string name,Vector3 p,Vector3 size,Quaternion angle)
        {
            var t=Node(name,p);
            t.localRotation=angle;
            t.gameObject.AddComponent<BoxCollider>().size=size;
        }
        Barrel(.46f,5.83f,-.52f,1.246f);
        Barrel(2.10f,10.69f,-.19f,2.206f);
        Barrel(5.81f,53.33f,-.008f,2.845f);
        Barrel(51.90f,58.82f,.558f,1.486f);
        Barrel(57.77f,61.83f,1.141f,.702f);
        for(int side=-1;side<=1;side+=2){
            var lip=Lip789(side);
            Hull("787 fan cowl",lip+V(0,0,-2.42f),V(2.98f,3.11f,4.62f),Quaternion.identity);
            Hull("787 engine core",lip+V(0,0,-5.31f),V(1.51f,1.52f,1.96f),Quaternion.identity);
            for(int i=0;i<6;i++){
                float a=Mathf.Lerp(2.89f,29.71f,i/6f),b=Mathf.Lerp(2.89f,29.71f,(i+1)/6f);
                var from=Foil789(side,a,.44f,0);var to=Foil789(side,b,.44f,0);
                float chord=Chord789((a+b)*.5f);
                var q=Quaternion.LookRotation(Vector3.Cross((to-from).normalized*side,Vector3.up),Vector3.up);
                Hull("787 wing "+i,(from+to)*.5f,V((to-from).magnitude,.093f+.051f*chord,.68f*chord),q);
            }
            Hull("787 stabilizer",Stab789(side,5.01f,.46f,0),V(9.91f,.412f,3.01f),Quaternion.Euler(0,side*28,side*3.4f));
        }
        Hull("787 vertical tail",Fin789(.518f,.454f,0),V(.342f,8.26f,2.95f),Quaternion.Euler(-31,0,0));
    }

    void Distant789()
    {
        for(int side=-1;side<=1;side+=2){
            for(int j=1;j<sections789.GetLength(0);j++){
                int row=j;
                Vector3 P(float u,float a)
                {
                    float d=Mathf.Lerp(ShellStation787(sections789[row-1,0]),ShellStation787(sections789[row,0]),u);
                    float mid=Section789(d,2),limit=Section789(d,a<0?3:4);
                    return Skin789(side,d,Mathf.Lerp(mid,limit,Mathf.Abs(Mathf.Sin(a))));
                }
                Grid(SkinPaint,3,9,(u,v)=>P(u,Mathf.Lerp(-.51f,Mathf.PI*.5f,v)),side<0);
                Grid(Belly,3,5,(u,v)=>P(u,Mathf.Lerp(-Mathf.PI*.5f,-.51f,v)),side<0);
            }
            foreach(float d in Windows789)
                Panel(Glass,Skin789(side,d-.163f,.572f,-.024f),Skin789(side,d+.163f,.572f,-.024f),
                    Skin789(side,d+.163f,1.125f,-.024f),Skin789(side,d-.163f,1.125f,-.024f),true);
            for(int pane=0;pane<2;pane++){
                int p=pane;
                Grid(Glass,7,3,(u,v)=>GlassPoint789(side,p,u,Mathf.Lerp(Mathf.Lerp(glass789[p,1],glass789[p+1,1],u),
                    Mathf.Lerp(glass789[p,2],glass789[p+1,2],u),v),-.034f),side<0);
            }
            foreach(int f in new[]{-1,1}){
                Grid(Al,21,8,(u,v)=>Foil789(side,Mathf.Lerp(2.885f,30.06f,u),v,f),side!=f);
                Grid(Al,10,6,(u,v)=>Stab789(side,9.905f*u,v,f),side!=f);
            }
            Grid(Fin,10,7,(u,v)=>Fin789(u,v,side),side>0);
            var lip=Lip789(side);
            Rod(Cowl,lip,lip+V(0,0,-4.98f),1.61f,21);
            Rod(Dark,lip,lip+V(0,0,.023f),1.411f,22);
            Rod(0x847f74,lip+V(0,0,-4.98f),lip+V(0,0,-6.71f),.779f,13);
            Box(Al,lip+V(0,1.623f,-2.34f),V(.502f,1.211f,4.18f));
        }
        lowGear=Begin("787 distant undercarriage",lowShell,Vector3.zero);
        foreach(var gear in legs789){
            bool nose=gear.Side==0;
            Rod(Steel,gear.Wheel,gear.Pivot,.130f,9);
            for(int row=0;row<(nose?1:2);row++){
                float z=nose?0:row==0?MainAxle787:-MainAxle787;
                for(int side=-1;side<=1;side+=2){
                    var p=gear.Wheel+V(side*(nose?Boeing789.NoseHalfWheels:MainWheels787),0,z);
                    float width=nose?.2032f:MainTireWidth787;
                    Rod(Rubber,p-Vector3.right*width,p+Vector3.right*width,nose?Boeing789.NoseRadius:MainRadius787,12);
                }
            }
        }
        Flush();
        lowShell.gameObject.layer=lowGear.gameObject.layer=root.gameObject.layer;
    }
}
