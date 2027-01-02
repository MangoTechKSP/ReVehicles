using UnityEngine;

internal sealed partial class Jet
{
    readonly Transform[] concordePaint=new Transform[4];
    internal static readonly string[] ConcordePaintNames={"Speedmarque","Landor","Negus","Tricolour","Pacific","Silver Arrow","Polar White"};
    static readonly int[,] concordeColors={
        {0xf7f7f2,0xf7f7f2,0xa51f32,0x213457,0xf7f7f2,0x233854,0x243354},
        {0xf4f3ed,0x263d56,0xaa343f,0x213451,0xf1f1e9,0x263f59,0x263b55},
        {0xf5f4eb,0x283c61,0xc43343,0x1e4075,0xf5f4eb,0x294b72,0x27354d},
        {0xf2f2ef,0xf2f2ef,0xae2638,0xf4f4f0,0xf2f2ef,0x39456a,0x2e3f5b},
        {0xe9eff3,0x102743,0x11b9ad,0x102743,0xe9eff3,0x102743,0x102743},
        {0xd7dee0,0x778291,0x9c3532,0x626b7a,0xd7dee0,0xc1493a,0x283747},
        {0xf8f8f3,0xf8f8f3,0xdbe5e8,0xf3f7f7,0xf9f9f4,0xebf3f5,0x586172}
    };

    void SkinLegendC(int side,string title,float station,float height,float size,int color)
    {
        int start=vertices.Count;
        Legend(title,C(0,height,station),size,color,0,-90*side);
        for(int n=start;n<vertices.Count;n++){
            var p=vertices[n];
            vertices[n]=SkinC(side,ConcordeSystems.Station(p.z),p.y,-.008f);
        }
    }
    void PaintConcordeTitles()
    {
        string[] name={"BRITISH AIRWAYS","BRITISH AIRWAYS","BRITISH AIRWAYS","AIR FRANCE"};
        string[] code={"G-BOAF","G-BOAG","G-BOAA","F-BTSD"};
        for(int i=0;i<4;i++){
            concordePaint[i]=Begin("Concorde period paint "+i,root,Vector3.zero);
            for(int side=-1;side<=1;side+=2){
                SkinLegendC(side,name[i],17.48f,1.007f,i==3?.304f:.283f,i==3?0x2e3f5b:0x28374b);
                SkinLegendC(side,code[i],47.71f,.971f,.157f,0x384456);
                if(i==0){
                    Grid(0xb22639,35,13,(u,v)=>{
                        float d=Mathf.Lerp(12.12f,15.42f,u);
                        float mid=.788f-.321f*u*u;
                        return SkinC(side,d,mid+.214f*v*SectionRise(u,.62f),-.016f);
                    },side<0);
                    Grid(0x253952,32,9,(u,v)=>{
                        float d=Mathf.Lerp(12.42f,15.66f,u);
                        return SkinC(side,d,.754f-.315f*u*u-.117f*v*Mathf.Sin(Mathf.PI*u),-.016f);
                    },side>0);
                }
                if(i==1||i==2){
                    BandC(side,9.87f,48.66f,Belly,_=>-.331f,_=>-.180f,2,-.018f);
                    BandC(side,9.88f,48.64f,StripePaint,_=>-.181f,_=>-.128f,2,-.019f);
                }
                for(int j=0;j<3;j++){
                    int ink=i==3?(j==0?0x263c72:j==1?0x425d9d:0xbe213a):
                        j==1?0xb3243d:0xf0eee9;
                    int b=j;
                    Grid(ink,15,23,(u,v)=>{
                        float h=.18f+.71f*v;
                        float a=i==3?.143f+.195f*b+.28f*v:.136f+.15f*b+.19f*v;
                        return TailC(side,h,a+.101f*u)+V(side*.023f,0,0);
                    },side<0);
                }
                if(i==0){
                    for(int band=0;band<3;band++){
                        int stripe=band;
                        Grid(band==1?0xb72036:0xf4f3ed,31,20,(u,v)=>{
                            float h=.133f+.817f*v;
                            float center=.429f+.353f*Mathf.Sin((v-.18f)*2.68f);
                            float width=.527f*(1-.451f*v);
                            return TailC(side,h,Mathf.Clamp(center+width*(u-.50f)+stripe*.066f,.057f,.727f))+
                                V(side*(.025f+.001f*stripe),0,0);
                        },side<0);
                    }
                }
            }
            Flush();
            concordePaint[i].gameObject.SetActive(i==0);
        }
    }

    void RepaintConcorde(int livery)
    {
        for(int i=0;i<slots.Length;i++){
            int rgb=concordeColors[livery,i];
            Paint(slots[i]).color=new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
        }
        for(int i=0;i<concordePaint.Length;i++)
            if(concordePaint[i]&&concordePaint[i].gameObject.activeSelf!=(i==livery))concordePaint[i].gameObject.SetActive(i==livery);
    }

    void DistantC()
    {
        for(int side=-1;side<=1;side+=2){
            BandC(side,0,ConcordeSystems.Length,SkinPaint,_=>-6,_=>6,10);
            Grid(Glass,21,4,(u,v)=>{
                float s=Mathf.Lerp(7.04f,9.63f,u);
                return SkinC(side,s,Mathf.Lerp(.57f+.222f*u,.862f+.466f*u,v),-.025f);
            },side<0);
            foreach(float d in windowsC)
                Panel(Glass,SkinC(side,d-.126f,CenterWindowC(d)-.131f,-.018f),SkinC(side,d+.126f,CenterWindowC(d)-.131f,-.018f),
                    SkinC(side,d+.126f,CenterWindowC(d)+.131f,-.018f),SkinC(side,d-.126f,CenterWindowC(d)+.131f,-.018f),true);
            foreach(int f in new[]{-1,1})
                Grid(SkinPaint,24,6,(u,v)=>FoilC(side,Mathf.Lerp(.871f,ConcordeSystems.Span*.5f,u),v,f),side*f<0);
            Grid(Fin,22,13,(u,v)=>TailC(side,u,v),side>0);
            for(int i=0;i<2;i++){
                float x=ConcordeSystems.Arm(1-i)*side;
                float front=Lip593(x)+.46f;
                Box(NacelleC,C(x,Axis593,(front+44.71f)*.5f),V(1.534f,1.385f,44.71f-front));
                Box(0x1c252b,C(x,Axis593,front-.006f),V(1.414f,1.254f,.017f));
                Rod(0x817972,C(x,Axis593,44.62f),C(x,Axis593,46.40f),.734f,18);
                Rod(0x241f1f,C(x,Axis593,46.39f),C(x,Axis593,46.48f),.666f,18);
                foreach(int sign in new[]{-1,1})
                    Grid(0x554e47,12,2,(u,v)=>C(x+.704f*Mathf.Cos(u*Mathf.PI),
                        Axis593+sign*.704f*Mathf.Sin(u*Mathf.PI),46.28f+1.359f*Mathf.Sin(u*Mathf.PI)*v),sign>0);
            }
        }
        lowGear=Begin("Distant gear",lowShell,Vector3.zero);
        for(int side=-1;side<=1;side++){
            float x=side*ConcordeSystems.Track*.5f,r=side==0?NoseRadiusC:MainRadiusC;
            var hub=V(x,ConcordeSystems.Ground+r,side==0?ConcordeSystems.NoseZ:ConcordeSystems.MainZ);
            Rod(Al,hub,hub+V(0,3.884f,0),.119f,7);
            foreach(int tire in new[]{-1,1}){
                var a=hub+V((side==0?.221f:.481f)*tire,0,side==0?0:-AxleC);
                Rod(Rubber,a-Vector3.right*.141f,a+Vector3.right*.141f,r,12);
                if(side!=0)Rod(Rubber,a+V(-.195f,0,2*AxleC),a+V(.195f,0,2*AxleC),r,12);
            }
        }
        Flush();
        lowShell.gameObject.layer=lowGear.gameObject.layer=root.gameObject.layer;
    }

    internal void CollidersC()
    {
        for(int i=0;i<fuselageC.GetLength(0)-1;i++){
            float a=fuselageC[i,0],b=fuselageC[i+1,0],d=(a+b)*.5f;
            var box=new GameObject("Concorde pressure hull collision").transform;
            bool nose=b<=NoseJointC;
            box.SetParent(nose?noseC:root,false);
            box.gameObject.layer=root.gameObject.layer;
            box.localPosition=C(0,(SectionC(d,4)+SectionC(d,3))*.5f,d)-(nose?C(0,-.517f,NoseJointC):Vector3.zero);
            box.gameObject.AddComponent<BoxCollider>().size=V(SectionC(d,1)*1.37f,(SectionC(d,4)-SectionC(d,3))*.76f,b-a);
        }
        for(int side=-1;side<=1;side+=2){
            var engine=new GameObject("Olympus pair collision").transform;
            engine.SetParent(root,false);
            engine.gameObject.layer=root.gameObject.layer;
            engine.localPosition=C(side*5.51f,Axis593,41.86f);
            engine.gameObject.AddComponent<BoxCollider>().size=V(2.94f,1.34f,9.26f);
            for(int i=0;i<6;i++){
                float x=Mathf.Lerp(2.51f,12.22f,(i+.5f)/6),d=StationCurveC(wingC,x,1),tail=StationCurveC(wingC,x,2);
                var box=new GameObject("Concorde delta collision").transform;
                box.SetParent(root,false);
                box.gameObject.layer=root.gameObject.layer;
                box.localPosition=C(side*x,StationCurveC(wingC,x,3),(d+tail)*.5f);
                box.gameObject.AddComponent<BoxCollider>().size=V(1.62f,.135f,(tail-d)*.87f);
            }
        }
    }
}
