using UnityEngine;

internal sealed partial class Jet
{
    void Cabin772()
    {
        BuildFloor777(99);
        BuildLav9();
        Begin("777-200ER galley and service stations",cabin,Vector3.zero);
        Galley77w(1.85f,5.71f,3,90);
        Galley77w(0,7.25f,2,180);
        Galley77w(0,18.26f,3,180);
        Galley77w(-1.94f,50.72f,3,-90);
        Galley77w(1.94f,50.72f,3,90);
        Galley77w(0,51.95f,4,180);
        Lav77w(-1.99f,16.14f,-90,false);
        Lav77w(1.99f,16.14f,90,false);
        Lav77w(-2.04f,35.36f,-90,false);
        Lav77w(2.04f,35.21f,90,true);
        Lav77w(.44f,37.34f,180,false);
        Lav77w(-2.00f,48.29f,-90,false);
        Lav77w(2.00f,48.29f,90,false);
        for(int side=-1;side<=1;side+=2){
            for(int i=0;i<2;i++){
                float d=i==0?24.58f:27.59f;
                var p=V(side*2.393f,.428f,Z777(d));
                CastPanel(0xd7d5d1,p,V(.939f,1.826f,.081f),Quaternion.identity,.035f);
                Rod(Steel,p+V(-side*.412f,-.592f,-.047f),p+V(-side*.412f,.621f,-.047f),.013f,13);
            }
            CeoJumpseat(side*2.268f,Z777(7.31f));
            CeoJumpseat(side*2.227f,Z777(50.07f),side>0);
            Grid(0xc9c7c4,21,18,(u,v)=>{
                var outer=BodySkin777(side,Boeing772Seats.AftWall,Mathf.Lerp(-.37f,2.702f,v),.17f);
                return V(outer.x*u,outer.y,outer.z);
            },side<0);
        }

        BuildCeiling777(95);
        for(int side=-1;side<=1;side+=2){
            void Lockers(float start,float end,int bins,bool center)
            {
                float width=(end-start)/bins;
                for(int i=0;i<bins;i++)Locker77w(side,Z777(start+(i+.5f)*width),width-.020f,center);
            }
            Lockers(7.68f,15.59f,7,false);
            Lockers(18.62f,24.38f,5,false);
            Lockers(24.78f,27.32f,3,false);
            Lockers(28.72f,34.73f,6,false);
            Lockers(37.42f,47.82f,9,false);
            Lockers(8.02f,15.36f,6,true);
            Lockers(19.59f,24.43f,4,true);
            Lockers(24.78f,34.12f,8,true);
            Lockers(38.43f,47.83f,8,true);
        }

        displays=new SeatDisplay[Boeing772Seats.Capacity];
        for(int first=2;first<Boeing772Seats.Capacity;first+=28){
            Begin("777 passenger seats "+(first-2)/28,cabin,Vector3.zero);
            for(int i=first;i<Mathf.Min(first+28,Boeing772Seats.Capacity);i++){
                if(i<Boeing772Seats.Premium)PolarisPod(i);else Seat77w(i);
            }
        }
        Begin("777 passenger screens",cabin,Vector3.zero);
        for(int i=2;i<Boeing772Seats.Capacity;i++)Screen77w(i);
        Flush();
        FlightDeck77w();
    }

    void PolarisPod(int index)
    {
        JetModel.Seat(type,index,out float x,out float z);
        var q=Quaternion.Euler(0,JetModel.SeatYaw(type,index),0);
        float floor=dreamliner?Floor787(z):Floor777(z,true);
        int side=x<0?-1:1;
        int table=Mathf.Abs(x)>(dreamliner?Boeing789Seats.Aisle:1.16f)?-side:side;
        Vector3 P(float u,float v,float w)=>V(x,floor,z)+q*V(u,v,w);

        CastPanel(0x515562,P(0,.177f,.096f),V(.682f,.348f,.835f),q,.069f);
        WovenPad(0x3d4152,P(0,.409f,.078f),q*Quaternion.Euler(-90,0,0),.551f,.489f,.112f,.053f,.008f,.061f);
        WovenPad(0x474e59,P(0,.745f,-.169f),q*Quaternion.Euler(-10,0,0),.557f,.701f,.154f,.063f,.011f,.071f);
        WovenPad(0x3b465a,P(0,1.044f,-.207f),q*Quaternion.Euler(-10,0,0),.444f,.219f,.126f,.047f,.009f,.055f);
        Upholstery(0x656c74,P(0,.719f,-.248f),q*Quaternion.Euler(-10,0,0),.641f,.822f,.104f,.119f,.008f,.057f);
        for(int arm=-1;arm<=1;arm+=2)
            CastPanel(0x5a6069,P(.313f*arm,.542f,.065f),V(.053f,.093f,.449f),q,.019f);

        var cabinet=P(.381f*table,.627f,.195f);
        CastPanel(0x909590,cabinet,V(.309f,1.18f,.893f),q,.057f);
        CastPanel(0xacaa9f,P(.373f*table,1.185f,.221f),V(.314f,.047f,.783f),q,.020f);
        CastPanel(0x4c565e,P(.234f*table,.908f,-.107f),V(.031f,.168f,.263f),q,.017f);
        for(int i=0;i<4;i++)Box(i==0?0x779cad:0x9f9e92,
            P(.215f*table,.942f,-.186f+i*.043f),V(.013f,.035f,.031f),q);
        Rod(0x4a545c,P(.271f*table,1.212f,.117f),P(.271f*table,1.212f,.184f),.033f,16);
        CastPanel(0x505963,P(0,.836f,-.345f),V(.684f,1.345f,.116f),q,.052f);
        CastPanel(0x6b747a,P(-table*.284f,.841f,-.174f),V(.071f,1.205f,.433f),q,.034f);
        Legend(JetModel.SeatLabel(type,index),P(0,1.398f,-.410f),.038f,0xf2f0e5,0,JetModel.SeatYaw(type,index));
        bool entryRow=short777&&index<6;
        CastPanel(0x838681,P(0,.231f,entryRow?.654f:.737f),V(.635f,.471f,entryRow?.229f:.316f),q,.046f);
        WovenPad(0x465269,P(0,.242f,.557f),q,.459f,.273f,.199f,.044f,.009f,.065f);
    }
}
