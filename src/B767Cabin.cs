using System;
using UnityEngine;

internal sealed partial class Jet
{
    const int Liner763=0xe3e1d9,Partition763=0xcccfcf,Carpet763=0x344457;

    // The fuselage tapers around the flight deck and both service vestibules.
    // Trim only vertices near the skin. Seats and walking geometry stay fixed.
    void FitCabin763()
    {
        Matrix4x4 toRoot=root.worldToLocalMatrix*current.localToWorldMatrix;
        Matrix4x4 toMesh=toRoot.inverse;
        for(int i=0;i<vertices.Count;i++){
            var p=toRoot.MultiplyPoint3x4(vertices[i]);
            float d=Station763(p.z);
            if(d>=4.5f&&d<=BodyStation763(42)&&Mathf.Abs(p.x)<1.6f&&p.y>=-.55f&&p.y<=1.68f)continue;
            float y=Mathf.Clamp(p.y,BodyProfile763(d,3)+.075f,BodyProfile763(d,4)-.075f);
            float width=Skin763(1,d,y,.095f).x;
            if(y!=p.y||Mathf.Abs(p.x)>width)
                vertices[i]=toMesh.MultiplyPoint3x4(V(Mathf.Clamp(p.x,-width,width),y,p.z));
        }
    }

    internal bool WithinCabin763(Vector3 p)
    {
        float d=Station763(p.z);
        return p.y>=BodyProfile763(d,3)-.008f&&p.y<=BodyProfile763(d,4)+.008f&&Mathf.Abs(p.x)<=Skin763(1,d,p.y,-.014f).x;
    }

    void Cabin763()
    {
        float floor=Boeing767.Floor;
        Begin("767 twin-aisle floor",cabin,Vector3.zero);
        int floorSections=short767?71:84;
        for(int i=0;i<floorSections;i++){
            float d=3.58f+.495f*i,end=d+.495f;
            float a=Skin763(1,d,floor,.097f).x,b=Skin763(1,end,floor,.097f).x;
            Panel(Carpet763,V(-a,floor,Z763(d)),V(a,floor,Z763(d)),
                V(b,floor,Z763(end)),V(-b,floor,Z763(end)));
        }
        for(int side=-1;side<=1;side+=2){
            float x=side*.963f;
            float aisleMid=Z763(short767?22.55f:25.6f),aisleLength=short767?31.72f:38.3f;
            Box(0x2b394a,V(x,floor+.011f,aisleMid),V(.495f,.017f,aisleLength));
            for(int i=-1;i<=1;i+=2)
                Box(0x99978c,V(x+i*.257f,floor+.014f,aisleMid),V(.017f,.018f,aisleLength+.01f));
            for(int station=0;station<3;station++){
                float d=station<2?ExitStation763(station):short767?19.71f:22.63f;
                Box(0x8d9798,V(side*1.747f,floor+.018f,Z763(d)),V(1.162f,.027f,station==2?1.47f:1.08f));
                Legend("EXIT",V(side*1.752f,1.738f,Z763(d)),.075f,Reading,0,side*90);
            }
            CabinetPartition763(V(side*1.051f,.571f,passage.Wall),V(1.385f,2.014f,.075f));
            for(int i=0;i<(short767?1:2);i++){
                float d=short767?13.52f:i==0?14.86f:18.48f;
                CabinetPartition763(V(side*1.95f,.507f,Z763(d)),V(.719f,1.92f,.076f));
                Rod(Al,V(side*1.578f,-.379f,Z763(d)),V(side*1.578f,1.43f,Z763(d)),.017f,12);
            }
        }
        Begin("767 galley, lavatory and service trim",cabin,Vector3.zero);
        Galley763(1.59f,4.18f,3,90);
        if(short767)Galley763(1.79f,17.44f,2,90);
        else{
            Galley763(-1.79f,15.29f,2,-90);
            Galley763(1.79f,15.29f,2,90);
        }
        Galley763(0,short767?38.10f:44.56f,4,180);
        float rear=short767?38.56f:44.99f;
        for(int side=-1;side<=1;side+=2)
            Grid(Partition763,14,16,(u,v)=>{
                var envelope=Skin763(side,rear,Mathf.Lerp(-.45f,2.381f,v),.111f);
                return V(envelope.x*u,envelope.y,envelope.z);
            },side<0);
        Lav763(-1.71f,4.66f,-90);
        if(short767){
            Lav763(0,17.98f,0);
            Lav763(-1.65f,17.48f,-90);
            Lav763(-1.62f,36.92f,-90);
        }else{
            Lav763(-1.80f,6.25f,-90);
            Lav763(0,22.24f,0);
            Lav763(0,23.49f,180);
            Lav763(-1.62f,43.25f,-90);
            Lav763(1.62f,43.25f,90);
        }
        CeoJumpseat(-1.95f,Z763(5.103f));
        CeoJumpseat(1.95f,Z763(6.041f),true);
        CeoJumpseat(-1.97f,Z763(BodyStation763(41.98f)));
        CeoJumpseat(1.97f,Z763(BodyStation763(41.98f)));

        upperCabin=Begin("767 twin-aisle cabin crown",cabin,Vector3.zero);
        for(int j=0;j<(short767?68:80);j++){
            float d=5.95f+.474f*j,z=Z763(d);
            Grid(Liner763,16,3,(u,v)=>{
                float x=(u*2-1)*1.57f;
                return V(x,1.651f+.206f*Mathf.Clamp01(1-Mathf.Abs(x)/.74f)-.247f*Mathf.Clamp01((Mathf.Abs(x)-1.17f)/.47f),z-.474f*v);
            },true);
            for(int s=-1;s<=1;s+=2){
                Box(Cove,V(s*1.174f,1.659f,z-.237f),V(.072f,.029f,.473f));
                Box(Diffuser,V(s*1.207f,1.626f,z-.237f),V(.047f,.016f,.474f));
                Box(0xbabec0,V(s*2.235f,.30f,z-.237f),V(.153f,.067f,.474f));
            }
        }
        for(int side=-1;side<=1;side+=2){
            void Bays(float from,float to,int count,bool center){
                float length=(to-from)/count;
                for(int i=0;i<count;i++)Locker763(side,Z763(from+(i+.5f)*length),length-.018f,center);
            }
            if(short767){
                Bays(6.57f,13.28f,5,false);
                Bays(14.05f,17.12f,3,false);
                Bays(20.23f,35.36f,11,false);
                Bays(7.56f,13.13f,4,true);
                Bays(14.47f,16.71f,2,true);
                Bays(20.51f,35.26f,10,true);
            }else{
                Bays(6.43f,14.10f,6,false);
                Bays(15.88f,20.88f,4,false);
                Bays(23.78f,41.66f,13,false);
                Bays(8.07f,13.60f,3,true);
                Bays(16.08f,21.21f,4,true);
                Bays(24.61f,40.97f,12,true);
            }
        }

        int capacity=JetModel.Capacity(type);
        displays=new SeatDisplay[capacity];
        for(int start=2;start<capacity;start+=36){
            int chunk=(start-2)/36;
            Begin("767 passenger seats "+chunk,cabin,Vector3.zero);
            for(int i=start;i<Mathf.Min(start+36,capacity);i++){
                if(!short767&&i<Boeing767Seats.PremiumStart)Suite763(i);
                else Recliner763(i);
            }
        }
        Begin("767 passenger monitors",cabin,Vector3.zero);
        for(int i=2;i<capacity;i++)Display763(i);
        Flush();
        Deck763();
    }

    void Locker763(int side,float z,float length,bool center)
    {
        int direction=center?-side:side;
        float y=center?1.739f:1.659f,x=center?.681f:1.284f;
        float lip=center?.188f:.254f;
        float d=Station763(z)+length*.5f;
        float wall=center?side*.095f:Skin763(side,d,y+.112f,.172f).x;
        float floor=center?1.548f:1.287f;
        Vector3 Leaf(float u,float v)=>V(side*x+direction*lip*u*u,Mathf.Lerp(y,floor,u)+.026f*u*u,z+(v-.5f)*length);
        var grip=Leaf(.758f,.50f);
        ShelfLeaf(direction,z,length*.5f,103,14,Leaf,grip,()=>{
            Grid(Liner763,14,8,Leaf,direction<0);
            CastPanel(0x576473,grip,V(.055f,.096f,.251f),Quaternion.Euler(0,0,direction*27),.012f);
            CastPanel(0xb2b8b7,grip+V(-direction*.028f,.012f,0),V(.031f,.056f,.216f),Quaternion.Euler(0,0,direction*27),.009f);
        },structure:new Vector2(wall,y+.112f));
        float lipX=Leaf(1,.5f).x;
        Box(0xd6d7d2,V((wall+lipX)*.5f,floor+.014f,z),V(Mathf.Abs(wall-lipX),.061f,length));
        Box(0x899699,V(lipX,floor+.045f,z),V(.037f,.057f,length));
        for(int e=0;e<2;e++)
            Panel(0xa4afba,Leaf(0,e),Leaf(.57f,e),Leaf(1,e),V(wall,floor+.015f,Leaf(1,e).z),true);
        if(!center){
            Box(Reading,V(side*1.865f,floor-.045f,z),V(.059f,.016f,length-.033f));
            for(int s=-1;s<=1;s+=2)
                Rod(0x72828c,V(side*(1.806f+.088f*s),floor-.067f,z+.14f),
                    V(side*(1.806f+.088f*s),floor-.088f,z+.14f),.032f,14);
        }
    }

    void CabinetPartition763(Vector3 center,Vector3 size)=>
        CastPanel(Partition763,center,size,Quaternion.identity,.039f);

    void Galley763(float x,float station,int carts,float heading)
    {
        var frame=Quaternion.Euler(0,heading,0);
        Vector3 P(float a,float y,float z)=>V(x,Boeing767.Floor,Z763(station))+frame*V(a,y,z);
        float width=carts*.337f+.161f;
        CastPanel(Partition763,P(0,1.066f,0),V(width,2.156f,.694f),frame,.042f);
        Box(0x485360,P(0,.069f,-.349f),V(width-.027f,.127f,.021f),frame);
        CastPanel(0x989c9a,P(0,1.015f,-.406f),V(width+.05f,.047f,.158f),frame,.017f);
        for(int i=0;i<carts;i++){
            float a=(i-(carts-1)*.5f)*.337f;
            CastPanel(0x89959f,P(a,.494f,-.361f),V(.317f,.829f,.058f),frame,.029f);
            CastPanel(0xb0b4b0,P(a,.497f,-.403f),V(.285f,.757f,.032f),frame,.016f);
            Box(0xa74b3e,P(a-.061f,.833f,-.424f),V(.106f,.035f,.014f),frame);
            Rod(0x36424c,P(a-.08f,.745f,-.443f),P(a+.08f,.745f,-.443f),.018f,11);
            Box(0x6e7880,P(a,.177f,-.424f),V(.208f,.036f,.020f),frame);
            CastPanel(0x7d8589,P(a,1.305f,-.369f),V(.303f,.341f,.055f),frame,.014f);
            CastPanel(0x333d45,P(a,1.257f,-.401f),V(.231f,.187f,.02f),frame,.016f);
            Rod(Al,P(a-.092f,1.311f,-.426f),P(a+.092f,1.311f,-.426f),.011f,10);
            Box(0x689876,P(a-.06f,1.438f,-.406f),V(.064f,.027f,.01f),frame);
            for(int k=0;k<3;k++)Box(k==0?0xaa8450:0x50565c,P(a+.034f+.028f*k,1.44f,-.404f),V(.021f,.022f,.012f),frame);
            CastPanel(0xb8bcbb,P(a,1.799f,-.362f),V(.311f,.494f,.042f),frame,.017f);
            Rod(0x65717a,P(a-.068f,1.647f,-.396f),P(a+.068f,1.647f,-.396f),.012f,11);
        }
        Box(Reading,P(0,1.55f,-.381f),V(width-.045f,.018f,.135f),frame);
    }

    void Lav763(float x,float station,float heading)
    {
        var q=Quaternion.Euler(0,heading,0);
        Vector3 P(float a,float y,float z)=>V(x,Boeing767.Floor,Z763(station))+q*V(a,y,z);
        CastPanel(0xd4d5d0,P(0,1.047f,0),V(1.206f,2.106f,.986f),q,.042f);
        CastPanel(0xc4c5c0,P(0,1.036f,-.504f),V(.816f,1.958f,.049f),q,.031f);
        for(int side=-1;side<=1;side+=2)
            Rod(0x717a81,P(side*.402f,.111f,-.54f),P(side*.402f,1.987f,-.54f),.012f,9);
        Rod(Al,P(-.32f,.984f,-.572f),P(-.124f,.984f,-.572f),.018f,14);
        Box(0x42575d,P(-.30f,1.061f,-.533f),V(.107f,.037f,.012f),q);
        Box(0x8ab499,P(-.303f,1.061f,-.541f),V(.072f,.018f,.006f),q);
        Legend("LAVATORY",P(0,1.748f,-.534f),.044f,0x4a626e,0,heading);
        Box(0x656f78,P(0,.103f,-.538f),V(.722f,.071f,.014f),q);
    }
}
