using UnityEngine;

internal sealed partial class Jet
{
    const int Wall757=0xd5d8d9,Shell757=0xaab4bc,Carpet757=0x3a4759;

    int Seats757=>long757?Boeing757LongSeats.Capacity:Boeing757Seats.Capacity;
    int Comfort757=>long757?Boeing757LongSeats.ComfortStart:Boeing757Seats.ComfortStart;
    int Main757=>long757?Boeing757LongSeats.MainStart:Boeing757Seats.MainStart;
    bool Seat757(int index,out float x,out float z)=>long757?Boeing757LongSeats.Seat(index,out x,out z):Boeing757Seats.Seat(index,out x,out z);
    string SeatLabel757(int index)=>long757?Boeing757LongSeats.Label(index):Boeing757Seats.Label(index);

    void Cabin757()
    {
        Begin("757 floor and partitions",cabin,Vector3.zero);
        for(int i=0;i<(long757?87:72);i++){
            float d=3.24f+i*.502f,end=d+.502f;
            float a=Skin757(1,d,Boeing757.Floor,.097f).x;
            float b=Skin757(1,end,Boeing757.Floor,.097f).x;
            Panel(Carpet757,V(-a,Boeing757.Floor,Z757(d)),V(a,Boeing757.Floor,Z757(d)),
                V(b,Boeing757.Floor,Z757(end)),V(-b,Boeing757.Floor,Z757(end)));
        }
        float aisleLength=long757?42.73f:35.62f, center=3.56f+aisleLength*.5f;
        Box(0x202e41,V(0,Boeing757.Floor+.009f,Z757(center)),V(.456f,.017f,aisleLength));
        for(int i=-1;i<=1;i+=2){
            Box(0x9c9c88,V(i*.232f,Boeing757.Floor+.01f,Z757(center)),V(.016f,.019f,aisleLength-.12f));
            Rod(0x777c89,V(i*.467f,Boeing757.Floor+.009f,Z757(6.03f)),
                V(i*.467f,Boeing757.Floor+.009f,Z757(long757?44.82f:37.98f)),.009f,6);
        }
        for(int exit=0;exit<Doors757.Length;exit++){
            float z=Z757(DoorStation757(exit));
            int side=DoorSide757(exit);
            if(exit<8){
                Box(0x8a949b,V(side*.946f,Boeing757.Floor+.012f,z),V(1.372f,.024f,.89f));
                for(int j=0;j<5;j++)Box(0xb7bfc2,V(side*(1.108f+.103f*j),Boeing757.Floor+.029f,z),V(.017f,.007f,.745f));
            }else{
                CastPanel(0x7d8895,V(side*1.418f,.116f,z),V(.325f,.229f,.473f),Quaternion.identity,.025f);
                Rod(Al,V(side*1.71f,.218f,z-.19f),V(side*1.71f,.218f,z+.19f),.014f,9);
            }
            Box(0x526d68,V(side*1.245f,1.545f,z),V(.342f,.127f,.033f));
            for(int k=-1;k<=1;k+=2)Legend("EXIT",V(side*1.245f,1.549f,z+.018f*k),.064f,Reading,0,k>0?180:0);
        }
        foreach(float side in new[]{-1f,1f}){
            Partition757(side,3.603f,1.42f,.08f);
            Partition757(side,5.91f,1.54f,.06f);
            Partition757(side,long757?11.82f:10.755f,1.45f,.06f);
            Partition757(side,long757?46.74f:39.63f,1.42f,.082f);
        }

        Begin("757 kitchens and lavatories",cabin,Vector3.zero);
        Service757(1.13f,4.208f,2,false,90);
        Service757(-1.13f,4.191f,1,true,-90);
        if(long757){
            Service757(-1.14f,12.25f,1,true,-90);
            Service757(-1.14f,13.21f,1,true,-90);
            Service757(1.13f,12.66f,2,false,90);
            Service757(-1.14f,36.74f,1,true,-90);
            Service757(1.14f,36.74f,1,true,90);
            Service757(-1.13f,46.25f,2,false,-90);
            Service757(1.13f,46.25f,2,false,90);
        }else{
            Service757(1.19f,12.835f,1,true,-90);
            Service757(-1.16f,30.116f,1,true,-90);
            Service757(1.16f,30.087f,1,true,90);
            Service757(-1.13f,39.104f,2,false,-90);
            Service757(1.13f,39.104f,2,false,90);
        }
        Box(0x4a5965,V(0,.55f,Z757(long757?46.83f:39.72f)),V(.611f,2.018f,.178f));

        upperCabin=Begin("757 overhead valance",cabin,Vector3.zero);
        for(int i=0;i<(long757?81:67);i++){
            float d=5.58f+i*.492f;
            float z=Z757(d);
            Grid(0xe2e0d9,15,3,(u,v)=>V((2*u-1)*.69f,1.737f-.192f*Mathf.Pow(2*u-1,2),
                z-(v-.5f)*.49f));
            for(int s=-1;s<=1;s+=2){
                Box(0x8a99a0,V(s*.609f,1.567f,z),V(.043f,.056f,.49f));
                Box(Cove,V(s*.658f,1.586f,z),V(.073f,.026f,.49f));
                Box(Diffuser,V(s*.695f,1.558f,z),V(.035f,.014f,.491f));
                Box(0xa9b2b6,V(s*1.674f,.272f,z),V(.143f,.051f,.49f));
                Box(0xe1e0db,V(s*1.705f,.223f,z),V(.083f,.033f,.49f));
            }
        }
        for(int s=-1;s<=1;s+=2){
            void Racks(float from,float to,int count){
                float length=(to-from)/count;
                for(int i=0;i<count;i++)CeoLocker(s,Z757(from+length*(i+.5f)),length-.016f,false);
            }
            if(long757){
                Racks(6.03f,11.64f,5);
                Racks(14.58f,23.83f,8);
                Racks(26.39f,35.35f,8);
                Racks(37.17f,44.87f,7);
            }else{
                Racks(6.03f,10.53f,4);
                Racks(11.01f,13.22f,2);
                Racks(14.63f,29.47f,13);
                Racks(31.54f,37.77f,6);
            }
            float last=float.PositiveInfinity;
            for(int i=2;i<Seats757;i++){
                if(!Seat757(i,out float x,out float z)||x*s<0||z==last)continue;
                last=z;
                string label=SeatLabel757(i);
                int row=int.Parse(label.Substring(0,label.Length-1),System.Globalization.CultureInfo.InvariantCulture);
                ServiceUnit(s,z+.11f,i<Comfort757,row);
            }
        }

        displays=new SeatDisplay[Seats757];
        for(int section=0;section<(long757?6:5);section++){
            Begin("757 passenger seating section "+section,cabin,Vector3.zero);
            int start=2+section*39;
            for(int i=start;i<Mathf.Min(start+39,Seats757);i++)Passenger757(i);
        }
        Begin("757 passenger displays",cabin,Vector3.zero);
        for(int i=2;i<Seats757;i++)Display757(i);
        Flush();
        FlightDeck757();
    }

    void Partition757(float side,float station,float width,float depth)
    {
        var p=V(side*(width*.5f+(station<4?.365f:.248f)),.487f,Z757(station));
        CastPanel(Wall757,p,V(width,1.889f,depth),Quaternion.identity,.037f);
        Box(0x65737e,p+V(0,-.854f,0),V(width,.169f,depth+.009f));
        Box(Al,p+V(-side*(width*.5f-.024f),0,0),V(.032f,1.562f,depth+.006f));
    }

    void Service757(float side,float d,int carts,bool lav,float angle)
    {
        var frame=Quaternion.Euler(0,angle,0);
        Vector3 P(float x,float y,float z)=>V(side,Boeing757.Floor,Z757(d))+frame*V(x,y,z);
        float width=lav?.946f:.446f+.335f*carts;
        CastPanel(Wall757,P(0,1.004f,0),V(width,2.023f,lav?.719f:.673f),frame,.033f);
        Box(0x5a646e,P(0,.081f,-.352f),V(width-.043f,.162f,.014f),frame);
        Box(0x89949c,P(0,.963f,-.382f),V(width-.023f,.046f,.126f),frame);
        if(lav){
            CastPanel(0xd2d0c6,P(0,1.042f,-.368f),V(width-.143f,1.908f,.056f),frame,.023f);
            Box(0x53626b,P(.219f,.926f,-.404f),V(.064f,.181f,.032f),frame);
            Box(0x8d9e83,P(.209f,.961f,-.425f),V(.035f,.052f,.006f),frame);
            Legend("LAV",P(0,1.61f,-.412f),.06f,0x495158,0,angle);
            Rod(Al,P(.238f,1.08f,-.434f),P(.092f,1.08f,-.434f),.016f,12);
            return;
        }
        for(int i=0;i<carts;i++){
            float x=(i-(carts-1)*.5f)*.335f;
            CastPanel(0x757e86,P(x,.491f,-.355f),V(.319f,.878f,.076f),frame,.018f);
            CastPanel(0xa7adb0,P(x,.488f,-.404f),V(.286f,.804f,.028f),frame,.014f);
            Box(0xb74e3e,P(x-.083f,.845f,-.433f),V(.104f,.035f,.018f),frame);
            Rod(0x434d56,P(x-.094f,.754f,-.443f),P(x+.094f,.754f,-.443f),.017f,12);
            Box(0x3e4953,P(x,.174f,-.435f),V(.202f,.043f,.014f),frame);
            CastPanel(0x7f888b,P(x,1.214f,-.362f),V(.299f,.281f,.048f),frame,.013f);
            Rod(0x4c5660,P(x-.081f,1.25f,-.422f),P(x+.081f,1.25f,-.422f),.010f,10);
            Rod(Al,P(x-.082f,1.25f,-.405f),P(x-.082f,1.25f,-.422f),.009f,10);
            Rod(Al,P(x+.082f,1.25f,-.405f),P(x+.082f,1.25f,-.422f),.009f,10);
            Box(0x262e33,P(x-.073f,1.305f,-.396f),V(.106f,.037f,.009f),frame);
            Box(0x6b9a72,P(x-.089f,1.308f,-.402f),V(.034f,.011f,.004f),frame);
            for(int j=0;j<3;j++)Box(j==0?0xcead6b:0x373e43,
                P(x+.029f+.027f*j,1.305f,-.402f),V(.017f,.016f,.006f),frame);
            CastPanel(0x424d56,P(x,1.223f,-.394f),V(.217f,.182f,.018f),frame,.014f);
            for(int j=0;j<4;j++)Box(0x858d91,P(x,1.136f+.022f*j,-.407f),V(.17f,.004f,.004f),frame);
            CastPanel(0xb7b9b4,P(x,1.712f,-.348f),V(.299f,.452f,.037f),frame,.015f);
            Box(0x34414c,P(x,1.811f,-.371f),V(.112f,.046f,.012f),frame);
            Legend(i==0?"G1":"G2",P(x,1.809f,-.379f),.025f,0xf0eae0,0,angle);
            Rod(Al,P(x-.123f,1.518f,-.374f),P(x-.123f,1.908f,-.374f),.009f,9);
            Rod(0x657582,P(x-.055f,1.56f,-.39f),P(x+.055f,1.56f,-.39f),.012f,9);
        }
        Box(Reading,P(0,1.445f,-.351f),V(width-.024f,.019f,.091f),frame);
    }

    void Passenger757(int index)
    {
        Seat757(index,out float x,out float z);
        bool first=index<Comfort757,comfort=!first&&index<Main757;
        float width=first?.525f:.439f,half=width*.5f;
        Vector3 P(float a,float y,float d)=>V(x+a,Boeing757.Floor+y,z+d);
        Quaternion tilt=Quaternion.Euler(-8,0,0);
        int cloth=first?0x263345:comfort?0x304967:0x263e60;
        int shell=first?0xa7a9a8:Shell757;
        for(int s=-1;s<=1;s+=2){
            Box(Steel,P(s*half*.82f,.192f,.036f),V(.031f,.370f,.153f),Quaternion.Euler(-12,0,0));
            Box(0x626e77,P(s*half*.82f,.03f,.053f),V(.065f,.041f,.434f));
            Rod(Al,P(s*half*.82f,.05f,.226f),P(s*half*.82f,.089f,.226f),.014f,8);
            Box(0x5a6674,P(s*half,.532f,.051f),V(first?.071f:.033f,.111f,first?.421f:.357f));
            CastPanel(0x656d76,P(s*half,.598f,.051f),V(first?.076f:.045f,.046f,first?.432f:.349f),Quaternion.identity,.019f);
            Rod(0x3d4651,P(s*(half-.031f),.443f,-.127f),P(s*.043f,.442f,-.06f),.011f,8);
        }
        Box(Al,P(.048f,.446f,-.064f),V(.051f,.015f,.028f));
        Box(0x323f51,P(0,.346f,0),V(width-.006f,.061f,.443f));
        WovenPad(cloth,P(0,.407f,.024f),Quaternion.Euler(-90,0,0),width,.442f,.103f,.047f,.008f);
        WovenPad(cloth,P(0,.699f,-.191f),tilt,width,.642f,.129f,.059f,.012f,.059f);
        int headrest=first?0x3b4f67:0x405b7c;
        WovenPad(headrest,P(0,.977f,-.178f),tilt,width*.818f,.244f,.132f,.052f,.01f,.068f);
        for(int side=-1;side<=1;side+=2)
            WovenPad(headrest,P(side*width*.326f,.969f,-.128f),Quaternion.Euler(-8,side*32,0),
                width*.24f,.20f,.071f,.031f,.006f,.033f);
        if(comfort)CastPanel(0xa5343b,P(0,1.091f,-.158f),V(width*.601f,.022f,.087f),tilt,.009f);
        Upholstery(shell,P(0,.709f,-.258f),tilt,width-.008f,.656f,.048f,.051f,.005f,.054f);
        CastPanel(0xc0c6cb,P(0,.539f,-.28f),V(width*.838f,.245f,.024f),tilt,.021f);
        Box(0x344352,P(0,.656f,-.296f),V(.089f,.016f,.017f),tilt);
        for(int j=0;j<10;j++){
            float a=(j-4.5f)*width*.072f;
            Rod(0x48586c,P(a,.481f,-.31f),P(a-.029f,.372f,-.311f),.0036f,5);
            Rod(0x607183,P(a,.481f,-.312f),P(a+.029f,.372f,-.309f),.0036f,5);
        }
        Box(0x596775,P(0,.483f,-.318f),V(width*.81f,.012f,.016f));
        Legend(SeatLabel757(index),P(0,1.041f,-.255f),.024f,0xe9e8e1);
    }

    bool ForwardDisplay757(int index,out int previous)
    {
        if(!long757)return Boeing757Seats.HasForwardBackrest(index,out previous);
        previous=-1;
        Seat757(index,out float x,out float z);
        for(int i=index-1;i>=2;i--){
            Seat757(i,out float from,out float ahead);
            if(ahead-z>1.07f)break;
            if(ahead-z<.63f||Mathf.Abs(from-x)>.012f)continue;
            previous=i;
            return true;
        }
        return false;
    }

    void Display757(int index)
    {
        bool first=index<Comfort757;
        Seat757(index,out float x,out float z);
        Quaternion q;
        Vector3 p;
        float width=first?.252f:.218f;
        if(ForwardDisplay757(index,out int prev)){
            Seat757(prev,out float ahead,out float zAhead);
            q=Quaternion.Euler(-8,0,0);
            p=V(ahead,.396f,zAhead-.311f);
        }else{
            q=Quaternion.Euler(16,0,0);
            p=V(x,.331f,z+.382f);
            float side=x<0?-1:1;
            var basePoint=V(x+side*(first?.237f:.192f),.085f,z+.176f);
            var elbow=V(basePoint.x,.261f,z+.364f);
            var yoke=V(x,.308f,z+.412f);
            Rod(0x606b77,basePoint,elbow,.028f,12);
            Rod(0x5d6670,elbow,yoke,.019f,12);
            Ball(0x46535f,elbow,V(.035f,.031f,.032f),12);
        }
        CastPanel(0x414c5b,p+q*V(0,0,.014f),V(width+.031f,width*.594f+.028f,.033f),q,.012f);
        Box(0x192c44,p,V(width,width*.5625f,.005f),q);
        RecordDisplay(index,p,q,width);
    }
}
