using UnityEngine;

internal sealed partial class Jet
{
    const int Wall757=0xd5d8d9,Shell757=0xaab4bc,Carpet757=0x3a4759;

    void Cabin757()
    {
        Begin("757 floor and partitions",cabin,Vector3.zero);
        for(int i=0;i<72;i++){
            float d=3.24f+i*.502f,end=d+.502f;
            float a=Skin757(1,d,Boeing757.Floor,.097f).x;
            float b=Skin757(1,end,Boeing757.Floor,.097f).x;
            Panel(Carpet757,V(-a,Boeing757.Floor,Boeing757.Z(d)),V(a,Boeing757.Floor,Boeing757.Z(d)),
                V(b,Boeing757.Floor,Boeing757.Z(end)),V(-b,Boeing757.Floor,Boeing757.Z(end)));
        }
        Box(0x202e41,V(0,Boeing757.Floor+.009f,Boeing757.Z(21.37f)),V(.456f,.017f,35.62f));
        for(int i=-1;i<=1;i+=2){
            Box(0x9c9c88,V(i*.232f,Boeing757.Floor+.01f,Boeing757.Z(21.37f)),V(.016f,.019f,35.5f));
            Rod(0x777c89,V(i*.467f,Boeing757.Floor+.009f,Boeing757.Z(6.03f)),
                V(i*.467f,Boeing757.Floor+.009f,Boeing757.Z(37.98f)),.009f,6);
        }
        foreach(float d in new[]{4.78f,5.05f,13.99f,31.08f,38.23f}){
            for(int s=-1;s<=1;s+=2){
                if(d==4.78f&&s<0||d==5.05f&&s>0)continue;
                Box(0x8a949b,V(s*.946f,Boeing757.Floor+.012f,Boeing757.Z(d)),V(1.372f,.024f,.89f));
                for(int j=0;j<5;j++)Box(0xb7bfc2,V(s*(1.108f+.103f*j),Boeing757.Floor+.029f,Boeing757.Z(d)),V(.017f,.007f,.745f));
                Box(0x526d68,V(s*1.245f,1.545f,Boeing757.Z(d)),V(.342f,.127f,.033f));
                for(int k=-1;k<=1;k+=2)Legend("EXIT",V(s*1.245f,1.549f,Boeing757.Z(d)+.018f*k),.064f,Reading,0,k>0?180:0);
            }
        }
        foreach(float side in new[]{-1f,1f}){
            Partition757(side,3.603f,1.42f,.08f);
            Partition757(side,5.91f,1.54f,.06f);
            Partition757(side,10.755f,1.45f,.06f);
            Partition757(side,39.63f,1.42f,.082f);
        }

        Begin("757 kitchens and lavatories",cabin,Vector3.zero);
        Service757(1.13f,4.208f,2,false,90);
        Service757(-1.13f,4.191f,1,true,-90);
        Service757(1.19f,12.835f,1,true,-90);
        Service757(-1.16f,30.116f,1,true,-90);
        Service757(1.16f,30.087f,1,true,90);
        Service757(-1.13f,39.104f,2,false,-90);
        Service757(1.13f,39.104f,2,false,90);
        Box(0x4a5965,V(0,.55f,Boeing757.Z(39.72f)),V(.611f,2.018f,.178f));

        upperCabin=Begin("757 overhead valance",cabin,Vector3.zero);
        for(int i=0;i<67;i++){
            float d=5.58f+i*.492f;
            float z=Boeing757.Z(d);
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
                for(int i=0;i<count;i++)CeoLocker(s,Boeing757.Z(from+length*(i+.5f)),length-.016f,false);
            }
            Racks(6.03f,10.53f,4);
            Racks(11.01f,13.22f,2);
            Racks(14.63f,29.47f,13);
            Racks(31.54f,37.77f,6);
            for(int row=0;row<35;row++){
                float d=6.44f+.902f*row;
                if(Mathf.Abs(d-13.99f)<.66f||Mathf.Abs(d-31.08f)<.66f)continue;
                ServiceUnit(s,Boeing757.Z(d),row<5,row+1);
            }
        }

        displays=new SeatDisplay[Boeing757Seats.Capacity];
        for(int section=0;section<5;section++){
            Begin("757 passenger seating section "+section,cabin,Vector3.zero);
            int start=2+section*39;
            for(int i=start;i<Mathf.Min(start+39,Boeing757Seats.Capacity);i++)Passenger757(i);
        }
        Begin("757 passenger displays",cabin,Vector3.zero);
        for(int i=2;i<Boeing757Seats.Capacity;i++)Display757(i);
        Flush();
        FlightDeck757();
    }

    void Partition757(float side,float station,float width,float depth)
    {
        var p=V(side*(width*.5f+(station<4?.365f:.248f)),.487f,Boeing757.Z(station));
        CastPanel(Wall757,p,V(width,1.889f,depth),Quaternion.identity,.037f);
        Box(0x65737e,p+V(0,-.854f,0),V(width,.169f,depth+.009f));
        Box(Al,p+V(-side*(width*.5f-.024f),0,0),V(.032f,1.562f,depth+.006f));
    }

    void Service757(float side,float d,int carts,bool lav,float angle)
    {
        var frame=Quaternion.Euler(0,angle,0);
        Vector3 P(float x,float y,float z)=>V(side,Boeing757.Floor,Boeing757.Z(d))+frame*V(x,y,z);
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
        Boeing757Seats.Seat(index,out float x,out float z);
        bool first=index<Boeing757Seats.ComfortStart,comfort=!first&&index<Boeing757Seats.MainStart;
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
        Legend(Boeing757Seats.Label(index),P(0,1.041f,-.255f),.024f,0xe9e8e1);
    }

    void Display757(int index)
    {
        bool first=index<Boeing757Seats.ComfortStart;
        Boeing757Seats.Seat(index,out float x,out float z);
        Quaternion q;
        Vector3 p;
        float width=first?.252f:.218f;
        if(Boeing757Seats.HasForwardBackrest(index,out int prev)){
            Boeing757Seats.Seat(prev,out float ahead,out float zAhead);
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
