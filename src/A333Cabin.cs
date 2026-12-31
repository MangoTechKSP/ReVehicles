using UnityEngine;

internal sealed partial class Jet
{
    internal bool WithinCabin333(Vector3 p)
    {
        float d=Airbus333.Station(p.z);
        return p.y>=Section333(d,3)-.009f&&p.y<=Section333(d,4)+.009f&&Mathf.Abs(p.x)<=Skin333(1,d,p.y,-.017f).x;
    }
    void FitCabin333()
    {
        var transform=root.worldToLocalMatrix*current.localToWorldMatrix;
        var inverse=transform.inverse;
        for(int i=0;i<vertices.Count;i++){
            var p=transform.MultiplyPoint3x4(vertices[i]);
            float d=Airbus333.Station(p.z);
            if(d>7.85f&&d<43.46f&&Mathf.Abs(p.x)<2.30f&&p.y>-1.1f&&p.y<1.68f)continue;
            float y=Mathf.Clamp(p.y,Section333(d,3)+.075f,Section333(d,4)-.075f);
            float x=Skin333(1,d,y,.101f).x;
            if(p.y!=y||Mathf.Abs(p.x)>x)
                vertices[i]=inverse.MultiplyPoint3x4(V(Mathf.Clamp(p.x,-x,x),y,p.z));
        }
    }
    void Cabin333()
    {
        const int carpet=0x414b60,liner=0xdddcd5,edge=0x8c9294;
        Begin("A330 cabin carpet and threshold plates",cabin,Vector3.zero);
        cockpitFinish=true;
        for(int i=0;i<109;i++){
            float d=4.95f+i*.458f,e=d+.458f;
            float z=Airbus333.Z(d),to=Airbus333.Z(e);
            float rear=Airbus333.Floor(to),front=Airbus333.Floor(z);
            float x=Skin333(1,d,front,.151f).x,b=Skin333(1,e,rear,.151f).x;
            Panel(carpet,V(-x,front,z),V(x,front,z),V(b,rear,to),V(-b,rear,to));
            foreach(int side in new[]{-1,1})
            foreach(float margin in new[]{-.232f,.232f}){
                float line=side*Airbus333Seats.Aisle+margin;
                Panel(edge,V(line-.008f,front+.009f,z),V(line+.008f,front+.009f,z),
                    V(line+.008f,rear+.009f,to),V(line-.008f,rear+.009f,to));
            }
        }
        Flush();cockpitFinish=false;
        Begin("A330 partition and emergency signs",cabin,Vector3.zero);
        for(int side=-1;side<=1;side+=2){
            var front=V(side*1.284f,Airbus333.Floor(passage.Wall)+.989f,passage.Wall);
            CastPanel(liner,front,V(1.840f,2.032f,.074f),Quaternion.identity,.027f);
            Grid(liner,25,21,(u,v)=>{
                float d=Airbus333Seats.AftWall;
                var p=Skin333(side,d,Mathf.Lerp(Airbus333.Floor(Airbus333.Z(d)),Section333(d,4),v),.187f);
                return V(u*p.x,p.y,p.z);
            },side<0);
        }
        for(int i=0;i<8;i++){
            float z=Airbus333.Z(Airbus333.Entry(i)),floor=Airbus333.Floor(z);
            int side=Airbus333.Side(i);
            CastPanel(0xa2a5a4,V(side*1.986f,floor+.018f,z),V(1.585f,.036f,Airbus333.DoorWidth(i)),Quaternion.identity,.015f);
            Legend("EXIT",V(side*2.251f,floor+1.997f,z),.048f,Reading,0,side*90);
        }
        Begin("A330 cabin galleys and lavatories",cabin,Vector3.zero);
        Lav77w(-1.88f,5.09f,-90,false);
        Lav77w(1.86f,5.11f,90,false);
        Galley77w(2.04f,6.78f,2,90);
        Galley77w(-2.06f,6.78f,2,-90);
        Lav77w(-1.97f,18.48f,-90,false);
        Lav77w(1.95f,18.48f,90,false);
        Galley77w(0,18.41f,2,180);
        Lav77w(.056f,33.91f,180,true);
        Lav77w(-1.98f,34.95f,-90,false);
        Lav77w(1.96f,34.95f,90,false);
        Galley77w(0,36.41f,3,180);
        Lav77w(-1.89f,50.06f,-90,false);
        Lav77w(1.86f,50.06f,90,false);
        Galley77w(-1.89f,52.64f,4,-90);
        Galley77w(1.86f,52.64f,4,90);
        Galley77w(0,54.49f,4,180);
        for(int side=-1;side<=1;side+=2){
            foreach(float d in new[]{18.91f,22.48f,36.70f,46.25f}){
                float z=Airbus333.Z(d),floor=Airbus333.Floor(z);
                var p=V(side*2.195f,floor+.867f,z);
                CastPanel(liner,p,V(.782f,1.738f,.071f),Quaternion.identity,.030f);
                Rod(Al,p+V(-side*.335f,-.524f,-.046f),p+V(-side*.335f,.596f,-.046f),.011f,14);
            }
        }

        upperCabin=Begin("A330 crown panels and passenger service units",cabin,Vector3.zero);
        for(int i=0;i<86;i++){
            float d=6.96f+i*.545f,z=Airbus333.Z(d),height=Airbus333.Floor(z);
            Grid(liner,28,3,(u,v)=>{
                float x=(u*2-1)*2.182f,a=Mathf.Abs(x)*.459f;
                return V(x,height+2.476f-.42f*Mathf.Pow(a,2.4f),z-.545f*v);
            },true);
            for(int side=-1;side<=1;side+=2){
                Box(0xa9b6c0,V(side*1.621f,height+2.07f,z-.273f),V(.113f,.051f,.544f));
                Box(Diffuser,V(side*1.650f,height+2.043f,z-.273f),V(.068f,.022f,.542f));
                Box(0xb8c0bf,V(side*2.161f,height+1.606f,z-.273f),V(.204f,.027f,.542f));
                float station=z-.179f;
                Rod(0x58616a,V(side*2.12f,height+1.599f,station),V(side*2.12f,height+1.591f,station),.017f,13);
                Ball(Reading,V(side*2.19f,height+1.591f,station),V(.025f,.008f,.025f),14);
            }
        }
        for(int side=-1;side<=1;side+=2){
            void Bins(float a,float b,int count,bool center=false)
            {
                float step=(b-a)/count;
                for(int i=0;i<count;i++)Locker77w(side,Airbus333.Z(a+(i+.5f)*step),step-.022f,center);
            }
            Bins(7.36f,16.81f,9);Bins(19.26f,22.25f,3);Bins(22.73f,33.63f,10);
            Bins(36.89f,49.83f,12);
            Bins(7.45f,16.94f,8,true);Bins(19.31f,22.27f,3,true);Bins(22.77f,32.59f,9,true);
            Bins(36.96f,49.72f,12,true);
        }
        displays=new SeatDisplay[Airbus333Seats.Capacity];
        for(int begin=2;begin<Airbus333Seats.Capacity;begin+=26){
            Begin("A330 passenger seats "+(begin-2)/26,cabin,Vector3.zero);
            for(int i=begin;i<Mathf.Min(begin+26,Airbus333Seats.Capacity);i++){
                if(i<Airbus333Seats.Premium)Cirrus333(i);else Seat77w(i);
            }
        }
        Begin("A330 passenger displays",cabin,Vector3.zero);
        for(int i=2;i<Airbus333Seats.Capacity;i++)Screen77w(i);
        Flush();
        Deck333();
    }
    void Cirrus333(int index)
    {
        Airbus333Seats.Seat(index,out float x,out float z);
        float deck=Airbus333.Floor(z);
        Quaternion q=Quaternion.Euler(0,Airbus333Seats.Yaw(index),0);
        int side=x<0?-1:1,console=side*(Mathf.Abs(x)<1?1:-1);
        Vector3 P(float a,float b,float c)=>V(x,deck,z)+q*V(a,b,c);
        CastPanel(0x5b6573,P(0,.181f,.016f),V(.696f,.350f,.944f),q,.078f);
        Upholstery(0x2d425d,P(0,.434f,.115f),q*Quaternion.Euler(-90,0,0),.540f,.527f,.103f,.049f,.008f,.062f);
        WovenPad(0x3b506b,P(0,.776f,-.191f),q*Quaternion.Euler(-11,0,0),.548f,.717f,.136f,.067f,.010f,.075f);
        WovenPad(0x415876,P(0,1.091f,-.250f),q*Quaternion.Euler(-11,0,0),.504f,.227f,.116f,.052f,.010f,.066f);
        Grid(0xb2b8b8,19,15,(u,v)=>{
            float t=Mathf.Sin(Mathf.PI*u);
            return P(Mathf.Lerp(-.376f,.376f,u),.31f+(1.019f+.112f*t)*v,-.367f-.154f*t+.192f*v*v);
        },true);
        CastPanel(0x9da5a7,P(console*.376f,.799f,.214f),V(.268f,1.001f,.729f),q,.057f);
        CastPanel(0x43505e,P(console*.372f,1.132f,.282f),V(.273f,.028f,.633f),q,.018f);
        CastPanel(0x9da5a7,P(0,.241f,.748f),V(.564f,.452f,.309f),q,.041f);
        WovenPad(0x364b64,P(0,.274f,.601f),q*Quaternion.Euler(-90,0,0),.420f,.361f,.072f,.035f,.008f);
        Rod(0x792335,P(console*.352f,1.188f,.599f),P(console*.352f,1.188f,.061f),.010f,13);
        CastPanel(0x484f5b,P(console*.234f,.982f,.041f),V(.021f,.081f,.230f),q,.013f);
        for(int k=0;k<4;k++){
            var b=P(console*.221f,.996f,-.037f+.054f*k);
            Ball(k==2?0x96bdc9:0xc5c8bf,b,V(.003f,.013f,.012f),11);
        }
        Rod(0xd1d8d7,P(console*.363f,1.159f,.466f),P(console*.363f,1.282f,.390f),.018f,17);
        Ball(0xbcc5c5,P(console*.363f,1.286f,.379f),V(.032f,.022f,.029f),18);
        Legend(Airbus333Seats.Label(index),P(0,1.258f,-.387f),.036f,0xf0f0e1,0,Airbus333Seats.Yaw(index));
    }
}
