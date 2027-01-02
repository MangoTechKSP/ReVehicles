using UnityEngine;

internal sealed partial class Jet
{
    const int Liner77w=0xe4e0d6,PanelCabin77w=0xcdc9bc,Carpet77w=0x424b5a;

    void FitCabin77w()
    {
        Matrix4x4 matrix=root.worldToLocalMatrix*current.localToWorldMatrix;
        Matrix4x4 inv=matrix.inverse;
        for(int i=0;i<vertices.Count;i++){
            var p=matrix.MultiplyPoint3x4(vertices[i]);
            float d=Station777(p.z);
            if(d>=6.28f&&d<=(short777?46.6f:58)&&Mathf.Abs(p.x)<2.43f&&p.y>=-.63f&&p.y<1.593f)continue;
            float y=Mathf.Clamp(p.y,BodyProfile777(d,3)+.094f,BodyProfile777(d,4)-.094f);
            float r=BodySkin777(1,d,y,.112f).x;
            if(y!=p.y||Mathf.Abs(p.x)>r)
                vertices[i]=inv.MultiplyPoint3x4(V(Mathf.Clamp(p.x,-r,r),y,p.z));
        }
    }

    internal static float Floor77w(float d)=>Boeing777.Floor+.18f*Mathf.InverseLerp(56.6f,59.67f,d);
    internal static float Floor777(float z,bool shorter)=>shorter
        ?Boeing777.Floor+.18f*Mathf.InverseLerp(47.90f,49.54f,Boeing772.Station(z)):Floor77w(Boeing777.Station(z));
    float CabinFloor777(float station)=>Floor777(Z777(station),short777);
    Vector3 CabinetOrigin(float x,float station)=>a333?V(x,Airbus333.Floor(Airbus333.Z(station)),Airbus333.Z(station)):
        dreamliner?V(x,Floor787(Boeing789.Z(station)),Boeing789.Z(station)):
        V(x,CabinFloor777(station),Z777(station));

    internal static bool WithinCabin77w(Vector3 p,bool shorter=false)
    {
        float station=shorter?Boeing772.Station(p.z):Boeing777.Station(p.z);
        return p.y>=Profile77w(station,3,shorter)-.008f&&p.y<=Profile77w(station,4,shorter)+.008f&&
            Mathf.Abs(p.x)<=Skin77w(1,station,p.y,-.013f,shorter).x;
    }

    void BuildFloor777(int segments)
    {
        Begin("777 passenger floor and cross-aisles",cabin,Vector3.zero);
        for(int i=0;i<segments;i++){
            float a=4.94f+i*.48f,b=a+.48f;
            float f=CabinFloor777(a),g=CabinFloor777(b);
            float x=BodySkin777(1,a,f,.13f).x,y=BodySkin777(1,b,g,.13f).x;
            Panel(Carpet77w,V(-x,f,Z777(a)),V(x,f,Z777(a)),
                V(y,g,Z777(b)),V(-y,g,Z777(b)));
            for(int side=-1;side<=1;side+=2)
                for(int edge=-1;edge<=1;edge+=2){
                    float q=side*Boeing777Seats.AisleX+.286f*edge;
                    Box(0x93918a,V(q,(f+g)*.5f+.013f,Z777((a+b)*.5f)),V(.012f,.019f,.479f));
                }
        }
        for(int i=0;i<ExitCount777;i++){
            float d=ExitStation777(i),floor=CabinFloor777(d);
            int side=ExitSide777(i);
            Box(0x8b9196,V(side*2.127f,floor+.019f,Z777(d)),V(1.68f,.034f,1.08f));
            Legend("EXIT",V(side*2.21f,floor+2.121f,Z777(d)),.059f,Reading,0,side*90);
        }
        for(int side=-1;side<=1;side+=2)
            CastPanel(PanelCabin77w,V(side*1.417f,.562f,passage.Wall),V(2.079f,2.10f,.077f),Quaternion.identity,.035f);
    }

    void Cabin77w()
    {
        BuildFloor777(122);
        for(int side=-1;side<=1;side+=2){
            for(int i=0;i<3;i++){
                float d=i==0?12.90f:i==1?39.92f:44.63f;
                CastPanel(PanelCabin77w,V(side*2.365f,.472f,Z777(d)),V(.86f,1.981f,.084f),Quaternion.identity,.032f);
                Rod(Al,V(side*1.942f,.11f,Z777(d)+.011f),V(side*1.942f,1.26f,Z777(d)+.011f),.014f,13);
            }
        }

        BuildLav9();
        Begin("777 galleys, bar and lavatories",cabin,Vector3.zero);
        Galley77w(1.86f,5.63f,3,90);
        Galley77w(-2.11f,17.92f,3,-90);
        Galley77w(2.11f,17.92f,3,90);
        Galley77w(0,33.52f,3,180);
        Galley77w(1.927f,45.38f,4,90);
        Galley77w(0,62.85f,4,180);
        Lav77w(-1.98f,16.44f,-90,false);
        Lav77w(1.98f,16.44f,90,false);
        Lav77w(-2.06f,33.95f,-90,false);
        Lav77w(2.07f,33.95f,90,false);
        Lav77w(-1.972f,45.41f,-90,true);
        Lav77w(.46f,58.89f,180,false);
        Lav77w(-1.94f,61.22f,-90,false);
        Lav77w(1.94f,61.22f,90,false);
        Bar77w();
        for(int side=-1;side<=1;side+=2){
            CeoJumpseat(side*2.239f,Z777(7.33f),side>0);
            CeoJumpseat(side*2.244f,Z777(59.05f));
            Grid(PanelCabin77w,18,16,(u,v)=>{
                var bound=BodySkin777(side,Boeing777Seats.AftWall,Mathf.Lerp(-.37f,2.695f,v),.175f);
                return V(bound.x*u,bound.y,bound.z);
            },side<0);
        }

        BuildCeiling777(109);
        for(int side=-1;side<=1;side+=2){
            void Bays(float from,float to,int count,bool center)
            {
                float width=(to-from)/count;
                for(int i=0;i<count;i++)Locker77w(side,Z777(from+(i+.5f)*width),width-.020f,center);
            }
            Bays(7.68f,13.17f,4,false);
            Bays(13.60f,16.21f,2,false);
            Bays(18.39f,32.15f,11,false);
            Bays(34.57f,39.71f,5,false);
            Bays(40.29f,44.47f,3,false);
            Bays(47.11f,58.73f,10,false);
            Bays(19.32f,31.84f,9,true);
            Bays(34.84f,39.71f,4,true);
            Bays(40.48f,44.12f,3,true);
            Bays(48.09f,58.67f,8,true);
        }

        displays=new SeatDisplay[Boeing777Seats.Capacity];
        for(int first=2;first<Boeing777Seats.Capacity;first+=28){
            Begin("777 passenger seats "+(first-2)/28,cabin,Vector3.zero);
            for(int i=first;i<Mathf.Min(first+28,Boeing777Seats.Capacity);i++){
                if(i<Boeing777Seats.Premium)Suite77w(i);else Seat77w(i);
            }
        }
        Begin("777 passenger screens",cabin,Vector3.zero);
        for(int i=2;i<Boeing777Seats.Capacity;i++)Screen77w(i);
        Flush();
        SuiteDoorPanels77w();
        FlightDeck77w();
    }

    void BuildCeiling777(int sections)
    {
        upperCabin=Begin("777 cove lighting and ceiling",cabin,Vector3.zero);
        for(int i=0;i<sections;i++){
            float d=6.57f+.483f*i,z=Z777(d);
            Grid(Liner77w,22,3,(u,v)=>{
                float x=(2*u-1)*2.239f;
                float crown=1.769f+.328f*Mathf.Clamp01(1-Mathf.Abs(x)/1.32f)-.239f*Mathf.Pow(Mathf.Abs(x)/2.24f,2.18f);
                return V(x,crown,z-.483f*v);
            },true);
            for(int s=-1;s<=1;s+=2){
                Box(Cove,V(s*1.503f,1.753f,z-.2415f),V(.109f,.041f,.482f));
                Box(Diffuser,V(s*1.551f,1.724f,z-.2415f),V(.060f,.017f,.481f));
                // The window ledge ends at each door jamb, including
                // the partial segments at the front of the cabin.
                float from=d,to=d+.483f;
                const float gap=Boeing777.DoorWidth*.5f+.042f;
                for(int k=0;k<(short777?8:10);k++){
                    if(ExitSide777(k)!=s)continue;
                    float station=ExitStation777(k);
                    if(from>=station+gap||to<=station-gap)continue;
                    if(from<station-gap)to=station-gap;
                    else from=station+gap;
                }
                if(to-from>.002f)Box(0xc5c4bb,V(s*2.79f,.274f,Z777((from+to)*.5f)),V(.171f,.048f,to-from));
            }
        }
    }

    void Locker77w(int side,float z,float width,bool center)
    {
        int hand=center?-side:side;
        float rise=a333?.18f+.46f*Airbus333.Floor(z):0;
        float x=center?.824f:1.506f,hinge=(center?1.902f:1.764f)+rise,floor=(center?1.575f:1.306f)+rise;
        float back=center?side*.072f:a333?Skin333(side,Airbus333.Station(z)+width*.5f,hinge+.092f,.177f).x:dreamliner?Skin789(side,Boeing789.Station(z)+width*.5f,hinge+.092f,.173f).x:
            BodySkin777(side,Station777(z)+width*.5f,hinge+.092f,.185f).x;
        Vector3 Leaf(float u,float v)=>V(side*x+hand*(center?.234f:.305f)*u*u,
            Mathf.Lerp(hinge,floor,u)+.021f*u*u,z+(v-.5f)*width);
        var grip=Leaf(.757f,.50f);
        ShelfLeaf(hand,z,width*.5f,a333&&!center?77:104,16,Leaf,grip,()=>{
            Grid(Liner77w,15,8,Leaf,hand<0);
            CastPanel(0x6d7375,grip,V(.063f,.099f,.258f),Quaternion.Euler(0,0,hand*28),.013f);
            CastPanel(0xb8b9b2,grip+V(-hand*.031f,.012f,0),V(.032f,.051f,.205f),Quaternion.Euler(0,0,hand*28),.010f);
        },structure:new Vector2(back,hinge+.092f));
        float lip=Leaf(1,.5f).x;
        Box(0xd8d4c9,V((back+lip)*.5f,floor+.018f,z),V(Mathf.Abs(back-lip),.061f,width));
        Box(0x9b9f9c,V(lip,floor+.042f,z),V(.044f,.052f,width));
        for(int i=0;i<2;i++)
            Panel(0xa5a5a2,Leaf(0,i),Leaf(.57f,i),Leaf(1,i),V(back,floor+.015f,Leaf(1,i).z),true);
        if(!center){
            Box(Diffuser,V(side*2.102f,floor-.026f,z),V(.088f,.012f,width-.033f));
            for(int i=-1;i<=1;i+=2){
                var lamp=V(side*(2.127f+.118f*i),floor-.06f,z+.198f);
                Rod(0x879091,lamp,lamp-Vector3.up*.024f,.042f,17);
                Rod(Reading,lamp-Vector3.up*.024f,lamp-Vector3.up*.027f,.025f,15);
            }
        }
    }

    void Galley77w(float x,float station,int carts,int direction,Vector3? origin=null)
    {
        var q=Quaternion.Euler(0,direction,0);
        Vector3 cabinet=origin??CabinetOrigin(x,station);
        Vector3 P(float a,float y,float z)=>cabinet+q*V(a,y,z);
        float w=carts*.347f+.202f;
        CastPanel(PanelCabin77w,P(0,1.142f,0),V(w,2.292f,.755f),q,.046f);
        CastPanel(0x8c8c86,P(0,1.052f,-.413f),V(w+.054f,.055f,.205f),q,.023f);
        Box(Diffuser,P(0,1.571f,-.417f),V(w-.066f,.019f,.15f),q);
        for(int i=0;i<carts;i++){
            float a=(i-(carts-1)*.5f)*.347f;
            CastPanel(0x89929a,P(a,.502f,-.392f),V(.326f,.831f,.061f),q,.031f);
            CastPanel(0xb0b5b4,P(a,.502f,-.430f),V(.289f,.763f,.038f),q,.014f);
            Rod(0x4f5c62,P(a-.088f,.745f,-.458f),P(a+.088f,.745f,-.458f),.019f,13);
            Box(0x9a463c,P(a-.071f,.826f,-.449f),V(.115f,.041f,.017f),q);
            CastPanel(0x647771,P(a,1.327f,-.407f),V(.319f,.366f,.056f),q,.016f);
            CastPanel(0x343c41,P(a,1.279f,-.444f),V(.238f,.217f,.023f),q,.014f);
            Rod(Al,P(a-.082f,1.338f,-.469f),P(a+.082f,1.338f,-.469f),.013f,13);
            CastPanel(0xb9bcbb,P(a,1.846f,-.411f),V(.314f,.528f,.05f),q,.021f);
            Rod(0x64737a,P(a-.071f,1.679f,-.447f),P(a+.071f,1.679f,-.447f),.011f,12);
            Box(0x547972,P(a-.044f,1.480f,-.444f),V(.085f,.023f,.013f),q);
            for(int j=0;j<3;j++)Box(j==1?0xaa875d:0x4d5d62,P(a+.026f+.031f*j,1.482f,-.444f),V(.022f,.029f,.017f),q);
        }
    }

    void Lav77w(float x,float station,int direction,bool wide,Vector3? origin=null)
    {
        var q=Quaternion.Euler(0,direction,0);
        Vector3 cabinet=origin??CabinetOrigin(x,station);
        Vector3 P(float a,float y,float z)=>cabinet+q*V(a,y,z);
        float w=wide?1.66f:1.124f,d=wide?.632f:.491f;
        CastPanel(PanelCabin77w,P(0,1.076f,0),V(w,2.159f,2*d),q,.041f);
        CastPanel(0xd6d2c7,P(0,1.060f,-d-.012f),V(wide?1.06f:.796f,2.021f,.052f),q,.028f);
        float edge=wide?.49f:.349f;
        for(int s=-1;s<=1;s+=2)
            Rod(0x868f90,P(edge*s,.184f,-d-.049f),P(edge*s,1.966f,-d-.049f),.014f,12);
        Rod(Al,P(-edge,.994f,-d-.082f),P(-edge+.223f,.994f,-d-.082f),.017f,15);
        Box(0x535f62,P(-edge+.10f,1.107f,-d-.049f),V(.154f,.043f,.013f),q);
        Box(0x8eae9e,P(-edge+.101f,1.108f,-d-.061f),V(.104f,.022f,.009f),q);
        Legend(wide?"ACCESSIBLE":"LAVATORY",P(0,1.811f,-d-.055f),.044f,0x555e5a,0,direction);
        Box(0x818884,P(0,.139f,-d-.046f),V(wide?.969f:.708f,.123f,.014f),q);
    }

    void Bar77w()
    {
        float z=Z777(33.60f);
        CastPanel(0x776c5e,V(0,.511f,z),V(1.283f,.129f,.781f),Quaternion.identity,.067f);
        CastPanel(0x917e69,V(0,.024f,z+.204f),V(1.191f,.884f,.411f),Quaternion.identity,.057f);
        CastPanel(0x596263,V(0,.565f,z+.274f),V(1.221f,.041f,.225f),Quaternion.identity,.019f);
        for(int i=0;i<5;i++){
            float x=(i-2)*.207f;
            var p=V(x,.61f,z+.297f);
            Rod(0xc7cac4,p,p+V(0,.087f,0),.041f,14);
            Rod(0x829591,p+V(0,.086f,0),p+V(0,.092f,0),.037f,14);
        }
        Legend("REFRESHMENTS",V(0,.26f,z-.015f),.044f,0xf4e6cd);
    }
}
