using UnityEngine;

internal sealed partial class Jet
{
    const int SeatHide77w=0x464d5a,Cloth77w=0x39445a,SeatShell77w=0xb6b1a8,Wood77w=0x74665b;
    const int DoorsSuite77w=Boeing777Seats.Premium-2;
    struct SuiteDoor77w
    {
        internal Transform Leaf;
        internal Vector3 Anchor,Handle,Run;
        internal float Travel;
        internal bool Close;
    }
    readonly SuiteDoor77w[] suite77w=new SuiteDoor77w[DoorsSuite77w];
    bool movingSuite77w;

    void SuiteFrame77w(int seat,out Vector3 rootPosition,out Quaternion orientation,out int hand,out float wall)
    {
        Boeing777Seats.Seat(seat,out float x,out float z);
        float yaw=Boeing777Seats.Yaw(seat);
        rootPosition=V(x,Floor77w(Boeing777.Station(z)),z);
        orientation=Quaternion.Euler(0,yaw,0);
        int side=x<0?-1:1;
        hand=(Mathf.Abs(x)<1.16f?side:-side)*(yaw==0?1:-1);
        wall=Mathf.Abs(x)<1.16f?Mathf.Clamp(1.043f-Mathf.Abs(x),.362f,.595f):.506f;
    }

    void Suite77w(int i)
    {
        SuiteFrame77w(i,out var place,out var q,out int aisle,out float wall);
        bool first=i<Boeing777Seats.Business;
        Vector3 P(float x,float y,float z)=>place+q*V(x,y,z);
        float w=first?.693f:.695f;
        float depth=first?.669f:.577f;
        int finish=first?0xd7d0c6:0xc7c2bb,frame=first?0xa29a8f:0x9a9894;
        int finishWood=first?0x877565:Wood77w;
        var lean=q*Quaternion.Euler(first?-12:-10,0,0);
        CastPanel(frame,P(0,.199f,.161f),V(w+.139f,.385f,depth+.269f),q,.064f);
        WovenPad(SeatHide77w,P(0,.438f,.126f),q*Quaternion.Euler(-90,0,0),w,depth,.113f,.073f,.007f,.072f);
        WovenPad(first?0x524f4d:Cloth77w,P(0,.799f,-.183f),lean,w,.774f,.156f,.059f,.009f,.078f);
        WovenPad(first?0x82786d:0x4b5363,P(0,1.14f,-.207f),lean,w*.82f,.238f,.143f,.049f,.008f,.061f);
        Upholstery(finish,P(0,.844f,-.266f),lean,w+.116f,.884f,.11f,.094f,.011f,.069f);
        CastPanel(finish,P(-aisle*.416f,.634f,.203f),V(.301f,1.175f,.926f),q,.057f);
        CastPanel(finishWood,P(-aisle*.410f,1.194f,.229f),V(.301f,.083f,.872f),q,.027f);
        CastPanel(0x525b61,P(-aisle*.256f,.909f,-.151f),V(.038f,.152f,.258f),q,.017f);
        for(int j=0;j<5;j++)Box(j==1?0x819b8e:0xaaa7a0,P(-aisle*.236f,.926f,-.248f+.049f*j),V(.012f,.045f,.034f),q);
        var finishCap=P(-aisle*.417f,1.241f,.403f);
        Rod(0xc3bdb2,finishCap,finishCap+q*V(0,0,.192f),.024f,16);
        for(int j=0;j<11;j++){
            float a=-aisle*.411f+(j-5)*.0185f;
            var start=P(a,1.237f,-.124f);
            Rod(j%2==0?0x776a5d:0x827569,start,P(a+.009f,1.237f,.472f),.0017f,7);
        }

        float run=first?.918f:.732f;
        CastPanel(frame,P(0,.298f,run),V(w+.056f,.542f,.223f),q,.037f);
        CastPanel(0x4e4b48,P(0,.218f,run-.143f),V(w-.112f,.308f,.151f),q,.041f);
        WovenPad(first?0x5a5550:0x596170,P(0,.220f,run-.163f),q,w-.139f,.286f,.281f,.045f,.009f);
        Rod(Al,P(-.224f,.489f,run-.108f),P(.224f,.489f,run-.108f),.011f,11);
        CastPanel(finish,P(aisle*wall,.891f,-.205f),V(.081f,1.647f,first?.682f:.602f),q,.047f);
        Rod(0xa9a19a,P(aisle*wall,1.529f,-.51f),P(aisle*wall,1.529f,.116f),.025f,14);
        Legend(Boeing777Seats.Label(i),P(aisle*wall,1.454f,-.301f),.039f,0xf5eee5,0,Boeing777Seats.Yaw(i)+aisle*90);
        CastPanel(0xe1ded5,P(aisle*(wall-.037f),.983f,.363f),V(.086f,.091f,.488f),q,.019f);
    }

    void SuiteDoorPanels77w()
    {
        var panels=Begin("777 suite privacy panels",cabin,Vector3.zero);
        for(int i=2;i<Boeing777Seats.Premium;i++){
            SuiteFrame77w(i,out var place,out var q,out int aisle,out float wall);
            bool first=i<Boeing777Seats.Business;
            var pivot=place+q*V(aisle*wall,1.041f,-.296f);
            var leaf=Begin("777 suite privacy panel "+Boeing777Seats.Label(i),panels,pivot);
            CastPanel(first?0xc4b7a8:0xb9b3ab,pivot,V(.048f,first?1.159f:.932f,first?.593f:.468f),q,.016f);
            Rod(0xb2a697,pivot+q*V(0,.458f,-.198f),pivot+q*V(0,.458f,.208f),.0145f,14);
            var grip=pivot+q*V(.045f*aisle,.025f,.197f);
            CastPanel(0x969188,grip,V(.028f,.106f,.096f),q,.014f);
            Rod(Al,grip+q*V(.011f*aisle,-.038f,0),grip+q*V(.011f*aisle,.042f,0),.008f,11);
            suite77w[i-2]=new SuiteDoor77w{Leaf=leaf,Anchor=pivot,Handle=grip,Run=q*Vector3.forward*(first?.666f:.565f)};
            Flush();
        }
    }

    internal bool PickSuiteDoor77w(Ray ray,float limit,out int seat,out float distance)
    {
        seat=-1;distance=limit;
        if(!b777||short777||!cabin)return false;
        for(int i=0;i<suite77w.Length;i++){
            var door=suite77w[i];
            if(!door.Leaf||!door.Leaf.gameObject.activeInHierarchy)continue;
            var p=door.Handle+door.Leaf.localPosition-door.Anchor;
            if(Mathf.Abs(ray.origin.z-p.z)>1.41f)continue;
            if(new Bounds(p,V(.114f,.160f,.155f)).IntersectRay(ray,out float hit)&&hit>0&&hit<distance){
                distance=hit;seat=i+2;
            }
        }
        return seat>=2;
    }
    internal bool SuiteClosed77w(int seat)=>!short777&&seat>=2&&seat<Boeing777Seats.Premium&&suite77w[seat-2].Close;
    internal void ToggleSuite77w(int seat)
    {
        if(seat<2||seat>=Boeing777Seats.Premium)return;
        suite77w[seat-2].Close=!suite77w[seat-2].Close;
        movingSuite77w=true;
    }
    void StepSuite77w(float dt)
    {
        if(!movingSuite77w||!(dt>0))return;
        movingSuite77w=false;
        for(int i=0;i<suite77w.Length;i++){
            var door=suite77w[i];
            float target=door.Close?1:0;
            if(door.Travel==target)continue;
            door.Travel=Mathf.MoveTowards(door.Travel,target,dt/.78f);
            door.Leaf.localPosition=door.Anchor+door.Run*(door.Travel*door.Travel*(3-2*door.Travel));
            movingSuite77w|=door.Travel!=target;
            suite77w[i]=door;
        }
    }

    bool SeatPosition777(int i,out float x,out float z)=>JetModel.Seat(type,i,out x,out z);

    void Seat77w(int i)
    {
        SeatPosition777(i,out float x,out float z);
        bool premium=i<JetModel.FirstEconomy(type);
        float floor=a333?Airbus333.Floor(z):dreamliner?Floor787(z):Floor777(z,short777),width=premium?.496f:a333?.456f:.434f;
        Vector3 P(float a,float y,float d)=>V(x+a,floor+y,z+d);
        var tilt=Quaternion.Euler(premium?-11:-8,0,0);
        for(int side=-1;side<=1;side+=2){
            float a=side*width*.46f;
            Rod(0x718086,P(a,.024f,.186f),P(a,.023f,-.287f),.023f,13);
            CastPanel(0x758186,P(a,.202f,.062f),V(.045f,.326f,.154f),Quaternion.Euler(-12,0,0),.018f);
            CastPanel(SeatShell77w,P(a,.522f,.016f),V(.061f,.151f,.442f),Quaternion.identity,.021f);
            CastPanel(0x4c5258,P(a,.597f,.033f),V(.072f,.033f,.369f),Quaternion.identity,.017f);
            Box(0x737c7d,P(a,.551f,.195f),V(.038f,.043f,.057f));
        }
        WovenPad(premium?0x3b4755:0x3f4f64,P(0,.418f,.054f),Quaternion.Euler(-90,0,0),width,.455f,.105f,.052f,.008f);
        WovenPad(Cloth77w,P(0,.743f,-.218f),tilt,width,.658f,.138f,.056f,.011f,.058f);
        Upholstery(SeatShell77w,P(0,.725f,-.283f),tilt,width-.011f,.681f,.055f,.047f,.008f,.051f);
        WovenPad(a333?(premium?0x465677:Airbus333Seats.Comfort(i)?0x253a62:0x404f68):dreamliner||short777?(premium?0x584d6e:(dreamliner?EconomyPlus787(i):Boeing772Seats.Plus(i))?0x223656:0x626a74):premium?0x66584f:0x555b69,P(0,1.048f,-.23f),tilt,width*.831f,.234f,.103f,.048f,.012f,.053f);
        CastPanel(0xc4beb6,P(0,.582f,-.331f),V(width*.87f,.225f,.026f),tilt,.020f);
        Rod(0x777c79,P(-.051f,.701f,-.347f),P(.052f,.701f,-.347f),.008f,11);
        for(int i0=-3;i0<=3;i0++)
            Rod(0x52656d,P(i0*width*.105f,.468f,-.359f),P((i0+.17f)*width*.105f,.359f,-.336f),.004f,6);
        Rod(0x7e8686,P(-width*.38f,.476f,-.36f),P(width*.38f,.476f,-.36f),.009f,12);
        if(premium)
            WovenPad(0x595950,P(0,.208f,.243f),Quaternion.Euler(28,0,0),.386f,.254f,.061f,.043f,.008f);
        Legend(JetModel.SeatLabel(type,i),P(0,1.129f,-.308f),.025f,0xe0dacc);
    }

    // Rows at partitions and exits have no seatback to carry the display.
    // The hinge sits in the end of the armrest and extends behind the bezel.
    void DisplayArm(Vector3 mount,Vector3 screen,Quaternion rotation)
    {
        var swivel=screen+rotation*V(0,-.029f,.029f);
        var elbow=V(mount.x,swivel.y-.084f,swivel.z);
        CastPanel(0x434d5a,mount,V(.044f,.054f,.067f),Quaternion.identity,.012f);
        Rod(Al,mount,elbow,.017f,12);
        Rod(0x566370,elbow,swivel,.014f,12);
        Ball(0x343f49,elbow,V(.026f,.026f,.024f),12);
        Ball(0x535e69,swivel,V(.036f,.026f,.028f),12);
    }

    void Screen77w(int i)
    {
        SeatPosition777(i,out float x,out float z);
        int business=a333?Airbus333Seats.Premium:dreamliner?BusinessLimit787:short777?Boeing772Seats.Premium:Boeing777Seats.Premium;
        bool suite=i<business,first=!a333&&!dreamliner&&!short777&&i<Boeing777Seats.Business;
        float angle=JetModel.SeatYaw(type,i),width=first?.665f:suite?.489f:i<JetModel.FirstEconomy(type)?.279f:.233f;
        Quaternion yaw=Quaternion.Euler(0,angle,0);
        float floor=a333?Airbus333.Floor(z):dreamliner?Floor787(z):Floor777(z,short777);
        Vector3 center=V(x,floor+(first?1.112f:suite?.983f:.881f),z)+yaw*V(0,0,first?1.046f:short777&&i<6?.655f:suite?.804f:.415f);
        bool backrest=false;
        for(int j=i-1;!suite&&j>=business;j--){
            SeatPosition777(j,out float from,out float prior);
            if(prior-z>1.24f)break;
            if(prior-z<.61f||Mathf.Abs(from-x)>.017f)continue;
            center=V(x,floor+.908f,prior-.369f);
            backrest=true;
            break;
        }
        Quaternion q=yaw*Quaternion.Euler(suite?7:-7,0,0);
        if(suite){
            float run=first?.918f:a333?.748f:short777&&i<6?.654f:dreamliner||short777?.737f:.732f;
            float height=a333||short777||dreamliner?.45f:.556f;
            var basePoint=V(x,floor+height,z)+yaw*V(0,0,run+.056f);
            var bracket=center+q*V(0,0,.037f);
            CastPanel(0x565d65,basePoint,V(.154f,.055f,.075f),yaw,.016f);
            foreach(float offset in new[]{-.047f,.047f}){
                var shift=yaw*Vector3.right*offset;
                Rod(0x747e86,basePoint+shift,bracket+shift,.016f,12);
            }
            CastPanel(0x484f58,bracket,V(.162f,.096f,.044f),q,.012f);
        }else if(!backrest){
            float half=(i<JetModel.FirstEconomy(type)?.496f:a333?.456f:.434f)*.46f;
            DisplayArm(V(x+(x<0?-half:half),floor+.595f,z+.173f),center,q);
        }
        CastPanel(0x6b6560,center+q*V(0,0,.021f),V(width+.047f,width*.5625f+.042f,.052f),q,.018f);
        Box(0x202832,center,V(width,width*.5625f,.006f),q);
        Rod(0x6f7779,center+q*V(0,-width*.306f,-.012f),center+q*V(0,-width*.308f,-.014f),.011f,11);
        RecordDisplay(i,center,q,width);
    }
}
