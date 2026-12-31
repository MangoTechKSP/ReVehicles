using UnityEngine;

internal sealed partial class Jet
{
    internal static float Floor789(float z,bool shortBody=false)=>Boeing789.Floor+.134f*
        Mathf.InverseLerp(shortBody?40.61f:46.77f,shortBody?43.56f:49.66f,Boeing789.Station(z));
    internal float Floor787(float z)=>Floor789(z,short787);
    int BusinessLimit787=>short787?Boeing788Seats.Premium:Boeing789Seats.Premium;
    bool EconomyPlus787(int seat)=>short787?Boeing788Seats.Plus(seat):Boeing789Seats.Plus(seat);

    internal bool WithinCabin789(Vector3 p)
    {
        float d=Boeing789.Station(p.z);
        return p.y>=Section789(d,3)-.008f&&p.y<=Section789(d,4)+.008f&&Mathf.Abs(p.x)<=Skin789(1,d,p.y,-.015f).x;
    }
    void FitCabin789()
    {
        var world=root.worldToLocalMatrix*current.localToWorldMatrix;
        var inverse=world.inverse;
        for(int i=0;i<vertices.Count;i++){
            var p=world.MultiplyPoint3x4(vertices[i]);
            float d=Boeing789.Station(p.z);
            if(d>=7.78f&&d<=ShellStation787(44.35f)&&Mathf.Abs(p.x)<=2.307f&&p.y>-.49f&&p.y<1.69f)continue;
            float y=Mathf.Clamp(p.y,Section789(d,3)+.079f,Section789(d,4)-.079f);
            float r=Skin789(1,d,y,.099f).x;
            if(p.y!=y||Mathf.Abs(p.x)>r)
                vertices[i]=inverse.MultiplyPoint3x4(V(Mathf.Clamp(p.x,-r,r),y,p.z));
        }
    }

    void Cabin789()
    {
        const int trim=0xd8d3cb,carpet=0x444e61,edge=0x939391;
        Begin("787 full-length cabin floor",cabin,Vector3.zero);
        for(int seg=0;seg<(short787?93:106);seg++){
            float d=5.17f+seg*.453f,e=d+.453f,z=Boeing789.Z(d),to=Boeing789.Z(e);
            float floor=Floor787(z),aft=Floor787(to);
            float x=Skin789(1,d,floor,.159f).x,r=Skin789(1,e,aft,.159f).x;
            Panel(carpet,V(-x,floor,z),V(x,floor,z),V(r,aft,to),V(-r,aft,to));
            for(int side=-1;side<=1;side+=2){
                float lane=side*Boeing789Seats.Aisle;
                foreach(float cord in new[]{lane-.238f,lane+.238f})
                    Box(edge,V(cord,(floor+aft)*.5f+.011f,(z+to)*.5f),V(.014f,.014f,.449f));
            }
        }
        for(int i=0;i<8;i++){
            float z=Boeing789.Z(EntryStation787(i)),floor=Floor787(z);
            int side=Boeing789.Side(i);
            Box(0x959da4,V(1.936f*side,floor+.015f,z),V(1.729f,.031f,1.069f));
            Legend("EXIT",V(2.283f*side,floor+2.09f,z),.052f,Reading,0,side*90);
        }
        for(int side=-1;side<=1;side+=2){
            CastPanel(trim,V(side*1.243f,.699f,passage.Wall),V(1.745f,1.979f,.069f),Quaternion.identity,.034f);
            Grid(trim,24,21,(u,v)=>{
                var border=Skin789(side,EndCabin787,Mathf.Lerp(-.154f,2.519f,v),.173f);
                return V(border.x*u,border.y,border.z);
            },side<0);
        }

        Begin("787 lavatories, galleys and bulkheads",cabin,Vector3.zero);
        if(short787)ServiceCabin788();else ServiceCabin789();

        upperCabin=Begin("787 arched ceiling and passenger service units",cabin,Vector3.zero);
        for(int i=0;i<(short787?69:79);i++){
            float d=7.135f+i*.569f,z=Boeing789.Z(d);
            Grid(0xe1ded8,24,3,(u,v)=>{
                float x=(2*u-1)*2.193f,a=Mathf.Abs(x)/2.193f;
                float y=2.475f-.491f*Mathf.Pow(a,2.94f)+.014f*Mathf.Cos(4.2f*a);
                return V(x,y,z-.569f*v);
            },true);
            for(int s=-1;s<=1;s+=2){
                Box(0xb1babf,V(1.558f*s,1.885f,z-.283f),V(.082f,.041f,.568f));
                Box(Diffuser,V(1.594f*s,1.868f,z-.283f),V(.059f,.021f,.561f));
                Box(0xc3c9c8,V(2.194f*s,.431f,z-.283f),V(.072f,.013f,.566f));
            }
        }
        for(int side=-1;side<=1;side+=2){
            void Bins(float a,float b,int count,bool center=false)
            {
                float width=(b-a)/count;
                for(int i=0;i<count;i++)Locker77w(side,Boeing789.Z(a+(i+.5f)*width),width-.024f,center);
            }
            if(short787){
                Bins(7.76f,13.94f,5);Bins(16.29f,21.53f,5);
                Bins(22.15f,31.27f,9);Bins(33.35f,42.36f,9);
                Bins(7.96f,13.84f,5,true);Bins(16.43f,21.31f,4,true);
                Bins(22.14f,30.57f,8,true);Bins(33.44f,42.77f,9,true);
            }else{
                Bins(7.89f,16.81f,7);Bins(19.36f,24.55f,5);
                Bins(24.82f,27.69f,3);Bins(28.57f,33.04f,5);
                Bins(36.55f,49.09f,12);
                Bins(8.07f,16.93f,7,true);Bins(19.88f,27.72f,7,true);
                Bins(28.44f,33.04f,5,true);Bins(38.27f,49.39f,10,true);
            }
        }
        WindowControls789();
        int seats=JetModel.Capacity(type);
        displays=new SeatDisplay[seats];
        for(int first=2;first<seats;first+=27){
            Begin("787 passenger seats "+(first-2)/27,cabin,Vector3.zero);
            for(int i=first;i<Mathf.Min(first+27,seats);i++){
                if(i<BusinessLimit787)PolarisPod(i);else Seat77w(i);
            }
        }
        Begin("787 passenger displays",cabin,Vector3.zero);
        for(int i=2;i<seats;i++)Screen77w(i);
        Flush();
        Deck789();
    }

    void ServiceCabin789()
    {
        const int trim=0xd8d3cb;
        Lav77w(-1.94f,5.69f,-90,false);
        Lav77w(1.96f,7.21f,90,false);
        Lav77w(-1.94f,17.19f,-90,false);
        Lav77w(-1.92f,34.05f,-90,true);
        Lav77w(1.95f,33.62f,90,false);
        Lav77w(.40f,34.36f,180,false);
        Lav77w(1.955f,34.73f,90,false);
        Galley77w(1.85f,5.61f,3,90);
        Galley77w(.069f,6.99f,2,180);
        Galley77w(1.94f,17.28f,3,90);
        Galley77w(.037f,18.89f,3,180);
        Galley77w(-1.94f,50.71f,4,-90);
        Galley77w(1.94f,50.71f,4,90);
        Galley77w(0,52.71f,4,180);
        for(int side=-1;side<=1;side+=2){
            CeoJumpseat(side*2.163f,Boeing789.Z(6.94f),side>0);
            CeoJumpseat(side*2.133f,Boeing789.Z(50.33f),side>0);
            foreach(float d in new[]{24.66f,27.97f,37.83f}){
                var p=V(side*2.228f,.509f,Boeing789.Z(d));
                CastPanel(trim,p,V(.821f,1.861f,.073f),Quaternion.identity,.034f);
                Rod(Al,p+V(-side*.369f,-.522f,-.047f),p+V(-side*.369f,.578f,-.047f),.013f,14);
            }
        }

    }

    void ServiceCabin788()
    {
        const int trim=0xd8d3cb;
        Lav77w(-1.94f,5.68f,-90,false);
        Lav77w(1.98f,7.02f,90,false);
        Lav77w(.055f,31.33f,180,true);
        Lav77w(1.95f,31.54f,90,false);
        Lav77w(-1.84f,44.58f,-90,false);
        Lav77w(1.88f,43.00f,90,false);
        Galley77w(1.88f,5.58f,3,90);
        Galley77w(.054f,6.98f,2,180);
        Galley77w(-1.97f,14.24f,3,-90);
        Galley77w(1.98f,14.26f,3,90);
        Galley77w(2.02f,45.53f,4,90);
        Galley77w(-1.89f,46.08f,3,-90);
        Galley77w(0,46.85f,4,180);
        for(int side=-1;side<=1;side+=2){
            CeoJumpseat(side*2.15f,Boeing789.Z(6.87f),side>0);
            CeoJumpseat(side*2.10f,Boeing789.Z(44.24f),side>0);
            foreach(float d in new[]{18.82f,21.91f,33.04f}){
                var p=V(side*2.213f,.509f,Boeing789.Z(d));
                CastPanel(trim,p,V(.837f,1.861f,.065f),Quaternion.identity,.030f);
                Rod(Al,p+V(-side*.369f,-.522f,-.044f),p+V(-side*.369f,.578f,-.044f),.013f,14);
            }
        }
    }
}
