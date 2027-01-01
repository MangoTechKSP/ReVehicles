using UnityEngine;

internal sealed partial class Jet
{
    internal readonly ConcordeSystems.CabinAccess cabinC=new ConcordeSystems.CabinAccess();
    const float RoomZ=ConcordeSystems.CabinAccess.LavZ;
    readonly Transform[] lavPanelC=new Transform[8],lidC=new Transform[2],streamC=new Transform[2],occupiedC=new Transform[2],tapC=new Transform[2];
    Transform trolleyC,cardC,serviceStairsC;
    Vector3 cartOriginC;
    static readonly float roomFloorC=ConcordeSystems.Floor(RoomZ);
    static Vector3 RoomPoint(int i,float x,float h,float z=0)=>V(i==0?-x:x,roomFloorC+h,RoomZ+z);

    void WashroomsC()
    {
        for(int i=0;i<2;i++){
            int s=i==0?-1:1;
            Vector3 P(float x,float y,float z=0)=>RoomPoint(i,x,y,z);
            Begin("Concorde washroom "+i,cabin,Vector3.zero);
            CastPanel(0x6c7778,P(.833f,.005f),V(.897f,.018f,1.11f),Quaternion.identity,.008f);
            for(int j=0;j<2;j++){
                int sign=j*2-1;
                CastPanel(0xbab3a5,P(.862f,.882f,sign*.570f),V(.954f,1.76f,.049f),Quaternion.identity,.018f);
                CastPanel(0xcac2b1,P(.406f,.917f,sign*.456f),V(.11f,1.825f,.232f),Quaternion.identity,.018f);
                Box(Al,P(.354f,.91f,sign*.344f),V(.012f,1.80f,.012f));
                Box(0x453f38,P(.414f,j==0?.029f:1.758f),V(.104f,.048f,.689f));
            }
            CastPanel(0xc9c5b8,P(.412f,1.805f),V(.129f,.124f,.728f),Quaternion.identity,.018f);
            Legend("LAVATORY",P(.343f,1.809f),.044f,0x383b39,0,90*s);
            Box(0x42554c,P(.342f,1.587f,-.425f),V(.02f,.059f,.117f));
            Box(0x88c19e,P(.331f,1.587f,-.425f),V(.006f,.036f,.093f));
            Grid(0xbcb7a8,18,10,(u,v)=>SkinC(s,ConcordeSystems.Station(RoomZ)+1.114f*(u-.5f),
                Mathf.Lerp(roomFloorC+.02f,1.14f,v),.148f),s>0);
            // Washbasin, recessed mirror, waste aperture, tap and towel slot.
            CastPanel(0xb7b5a9,P(.992f,.908f,.357f),V(.549f,.051f,.376f),Quaternion.identity,.024f);
            CastPanel(0xe0d9c9,P(.984f,.684f,.407f),V(.50f,.425f,.277f),Quaternion.identity,.034f);
            Ball(0x696f71,P(.982f,.931f,.348f),V(.190f,.019f,.132f),28);
            Ball(0xcad1ce,P(.982f,.939f,.348f),V(.167f,.014f,.114f),26);
            Rod(0x5b6360,P(.982f,.948f,.348f),P(.982f,.955f,.348f),.025f,16);
            Rod(Al,P(.982f,.933f,.489f),P(.982f,1.081f,.489f),.018f,16);
            Rod(Al,P(.982f,1.07f,.489f),P(.982f,1.07f,.348f),.014f,16);
            CastPanel(0x83857f,P(.902f,1.374f,.525f),V(.484f,.539f,.048f),Quaternion.identity,.02f);
            Box(0x8eaaae,P(.902f,1.374f,.498f),V(.457f,.513f,.009f));
            Box(Diffuser,P(.902f,1.665f,.497f),V(.447f,.029f,.035f));
            CastPanel(0xa49c8d,P(.957f,1.36f,-.518f),V(.374f,.314f,.059f),Quaternion.identity,.022f);
            Box(0x504c48,P(.957f,1.276f,-.483f),V(.249f,.028f,.012f));
            Box(0xede6d5,P(.957f,1.239f,-.468f),V(.195f,.08f,.011f),Quaternion.Euler(-15,0,0));
            CastPanel(0xe4ddcf,P(1.038f,.243f,-.307f),V(.4f,.412f,.351f),Quaternion.identity,.065f);
            Ball(0x737975,P(1.038f,.456f,-.24f),V(.174f,.02f,.194f),22);
            Grid(0xe7e3d6,32,10,(u,v)=>P(1.038f+(.166f+.026f*Mathf.Cos(Tau*v))*Mathf.Cos(Tau*u),
                .461f+.021f*Mathf.Sin(Tau*v),-.243f+(.18f+.026f*Mathf.Cos(Tau*v))*Mathf.Sin(Tau*u)),s>0);
            var pin=P(1.038f,.477f,-.433f);
            lidC[i]=Begin("Concorde lavatory lid "+i,cabin,pin);
            Ball(0xeee7d8,pin+V(0,.022f,.194f),V(.201f,.022f,.223f),26);
            Rod(Al,pin-V(.162f,0,0),pin+V(.162f,0,0),.017f,12);
            var tap=P(.982f,1.083f,.489f);
            tapC[i]=Begin("Concorde tap "+i,cabin,tap);
            Box(Al,tap+V(-s*.042f,.013f,0),V(.114f,.018f,.032f));
            streamC[i]=Begin("Concorde basin stream "+i,cabin,tap);
            Rod(0x9ac9cc,P(.982f,1.066f,.348f),P(.982f,.95f,.348f),.004f,9);
            occupiedC[i]=Begin("Concorde occupied flag "+i,cabin,P(.322f,1.587f,-.425f));
            Box(0xb7513e,P(.322f,1.587f,-.425f),V(.009f,.04f,.097f));
            // Telescoping leaves slide into the two side pockets.
            for(int k=0;k<4;k++){
                int sign=k<2?-1:1;
                var c=P(k%2==0?.376f:.427f,.899f,sign*(.086f+.171f*(k%2)));
                lavPanelC[i*4+k]=Begin("Concorde washroom panel "+i+" "+k,cabin,c);
                CastPanel(0xcfc7b7,c,V(.034f,1.703f,.172f),Quaternion.identity,.011f);
                for(int face=-1;face<=1;face+=2){
                    var a=c+V(face*.02f,.139f,0);
                    Box(0xb9b19f,a,V(.006f,1.009f,.132f));
                    if(k%2!=0)continue;
                    var knob=a+V(face*.029f,-.125f,-sign*.05f);
                    Rod(0x646a6d,knob,knob+V(0,.156f,0),.012f,14);
                    for(int n=0;n<2;n++)Rod(Al,knob+V(0,n*.156f,0),knob+V(-face*.03f,n*.156f,0),.01f,12);
                }
            }
        }
        UpdateRoomPoseC();
    }
    void CartDrawerC(Vector3 front)
    {
        cartOriginC=front;
        trolleyC=Begin("Concorde forward service drawer",cabin,front);
        CastPanel(0xacb3b2,front,V(.089f,.745f,.32f),Quaternion.identity,.017f);
        Box(0x91654d,front+V(-.051f,.272f,0),V(.016f,.057f,.10f));
        Rod(0x656862,front+V(-.069f,.225f,-.103f),front+V(-.069f,.225f,.103f),.014f,12);
        for(int side=-1;side<=1;side+=2){
            Box(0x727e85,front+V(.239f,.191f,side*.144f),V(.421f,.118f,.012f));
            Rod(Al,front+V(-.064f,.225f,side*.09f),front+V(-.039f,.225f,side*.09f),.009f,12);
        }
        Box(0x596665,front+V(.239f,.14f,0),V(.408f,.017f,.292f));
        Box(0xe4dcbd,front+V(.165f,.157f,0),V(.19f,.009f,.235f));
        var pivot=front+V(.177f,.182f,0);
        cardC=Begin("Concorde folded souvenir",trolleyC,pivot,front);
        for(int s=-1;s<=1;s+=2){
            Vector3 Fold(float u,float v)=>pivot+V(s*u*v*.068f,.029f*v*(1-u),.106f-.18f*v);
            Grid(s<0?0xffbc47:0xe69026,2,2,Fold,s<0);
            Grid(0xffdc79,2,2,Fold,s>0);
            Rod(0x865333,Fold(1,1),Fold(.25f,.88f),.002f,6);
        }
        Rod(0xc37524,pivot,pivot+V(0,.029f,-.18f),.003f,8);
    }

    internal void UpdateRoomPoseC()
    {
        if(!lavPanelC[0]||!cabinC.Dirty)return;
        cabinC.Dirty=false;
        for(int i=0;i<2;i++){
            float t=ConcordeSystems.Smooth(cabinC.Leaves[i]);
            for(int k=0;k<4;k++){
                var leaf=lavPanelC[i*4+k];
                var p=leaf.localPosition;
                p.z=RoomZ+(k<2?-1:1)*Mathf.Lerp(.086f+.171f*(k%2),.424f+.015f*(k%2),t);
                leaf.localPosition=p;
            }
            lidC[i].localRotation=Quaternion.Euler(-90*ConcordeSystems.Smooth(cabinC.Lid[i]),0,0);
            bool wet=cabinC.Water[i]>0,busy=cabinC.Occupant==i;
            if(wet!=streamC[i].gameObject.activeSelf)streamC[i].gameObject.SetActive(wet);
            if(busy!=occupiedC[i].gameObject.activeSelf)occupiedC[i].gameObject.SetActive(busy);
            tapC[i].localRotation=Quaternion.Euler(0,wet?44:0,0);
        }
        if(!trolleyC)return;
        trolleyC.localPosition=cartOriginC+Vector3.left*(.282f*ConcordeSystems.Smooth(cabinC.Drawer));
        float f=ConcordeSystems.Smooth(cabinC.Paper);
        cardC.localPosition=V(.177f,.182f+f*.192f,0);
        cardC.localRotation=Quaternion.Euler(-f*18,f*340,-f*27);
    }

    internal bool PickRoomC(Ray ray,float limit,out int channel,out float distance,out string message)
    {
        channel=-1;distance=limit;message=null;
        if(!lavPanelC[0])return false;
        int hit=-1;
        float best=Mathf.Min(limit,1.53f);
        string label=null;
        void Test(int code,Vector3 p,Vector3 size,string text){
            if(!new Bounds(p,size).IntersectRay(ray,out float d)||d<=.001f||d>=best)return;
            best=d;hit=code;label=text;
        }
        if(Mathf.Abs(ray.origin.z-RoomZ)<1.37f){
            for(int i=0;i<2;i++){
                int s=i==0?-1:1;
                float x=s*ray.origin.x;
                if(x<-.25f)continue;
                bool inside=x>.51f&&Mathf.Abs(ray.origin.z-RoomZ)<.54f;
                string use=cabinC.Open[i]?"Close lavatory door":"Open lavatory door";
                for(int k=0;k<4;k++)Test(i,lavPanelC[4*i+k].localPosition,V(.102f,1.7f,.176f),use);
                for(int j=-1;j<=1;j+=2)
                    Test(i,RoomPoint(i,.4f,1.10f,j*.406f),V(.16f,1.22f,.185f),use);
                if(!inside)continue;
                var lid=lidC[i];
                Test(i+2,lid.localPosition+lid.localRotation*V(0,.02f,.19f),
                    cabinC.Lid[i]>.5f?V(.424f,.451f,.113f):V(.424f,.122f,.45f),
                    cabinC.Raised[i]?"Lower lid":"Lift lid");
                Test(i+4,RoomPoint(i,.982f,1.024f,.39f),V(.345f,.212f,.282f),
                    cabinC.Water[i]>0?"Turn off tap":"Run tap");
            }
        }
        if(trolleyC&&Mathf.Abs(ray.origin.z-cartOriginC.z)<1.14f&&Mathf.Abs(ray.origin.x)<.31f){
            var p=trolleyC.localPosition;
            Test(6,p-V(.029f,0,0),V(.076f,.726f,.321f),cabinC.Cart?"Close galley drawer":"Open galley drawer");
            if(cabinC.Drawer>.98f)Test(7,p+cardC.localPosition,V(.218f,.126f,.24f),"Folded menu");
        }
        distance=best;channel=hit;message=label;return hit>=0;
    }
    internal void SetMobileStairsC(bool parked,bool slide)
    {
        cabinC.SetStairs(parked,exitTravelC[0],slide);
        if(cabinC.Stairs&&!serviceStairsC)BuildMobileStairsC();
        if(serviceStairsC&&serviceStairsC.gameObject.activeSelf!=cabinC.Stairs)
            serviceStairsC.gameObject.SetActive(cabinC.Stairs);
    }
    void BuildMobileStairsC()
    {
        const float top=ConcordeSystems.CabinAccess.Top,foot=ConcordeSystems.CabinAccess.Foot;
        const float depth=ConcordeSystems.CabinAccess.Going,z=ConcordeSystems.CabinAccess.DoorZ;
        float y=SillC(0),ground=ConcordeSystems.Ground,rise=ConcordeSystems.CabinAccess.Rise;
        serviceStairsC=Begin("Concorde mobile passenger stairs",root,Vector3.zero);
        Box(0x535b5e,V(-1.954f,y-.069f,z),V(1.32f,.126f,1.095f));
        for(int i=0;i<ConcordeSystems.CabinAccess.Steps-1;i++){
            var p=V(-top-(i+.5f)*depth,y-.032f-(i+1)*rise,z);
            Box(0x747f82,p,V(depth+.006f,.064f,1.07f));
            Box(0xf4b944,p+V(-depth*.44f,.034f,0),V(.03f,.008f,1.064f));
            Box(0xcdcfca,p+V(depth*.47f,rise*.5f,0),V(.022f,rise,.995f));
        }
        for(int side=-1;side<=1;side+=2){
            Vector3 At(float offset,float h)=>V(-offset,h,z+side*.534f);
            Rod(0xa9b3b2,At(top,y-.128f),At(foot-.2f,ground+.081f),.074f,10);
            for(int k=0;k<2;k++){
                float h=k==0?.505f:1.002f;
                Rod(Al,At(side>0?2.24f:1.58f,y+h),At(top,y+h),.025f,12);
                Rod(Al,At(top,y+h),At(foot,ground+h),.025f,12);
            }
            for(int k=0;k<=8;k++){
                float x=k==0?(side>0?2.24f:1.58f):top+4*(k-1)*depth,level=y-ConcordeSystems.CabinAccess.Drop(-x);
                Rod(Al,At(x,level-.028f),At(x,level+1.006f),.021f,10);
            }
            Rod(0xd5d4cd,At(2.07f,ground+.334f),At(2.07f,y-.085f),.089f,10);
            Rod(0xb7b9b6,At(7.62f,ground+.334f),At(2.07f,y-.239f),.069f,10);
            Rod(0x737c80,At(2.07f,ground+.341f),At(8.65f,ground+.341f),.087f,12);
            foreach(float centre in new[]{2.25f,8.21f}){
                var w=At(centre,ground+.198f);
                Rod(Rubber,w-V(0,0,.083f),w+V(0,0,.083f),.198f,20);
                Rod(Al,w-V(0,0,.087f),w+V(0,0,.087f),.106f,16);
            }
        }
        Flush();
    }
}
