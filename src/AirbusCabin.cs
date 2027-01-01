using UnityEngine;

internal sealed partial class Jet
{
    // Representative single-class 174-seat cabin. The exit rows move all
    // following seats aft. The same coordinates drive the camera and manifest.
    void AirbusCabin()
    {
        if(a319n){Neo19Cabin();return;}
        if(a318){A318Cabin();return;}
        if(a319){A319Cabin();return;}
        if(ceo){CeoCabin();return;}
        Box(0x373849,V(0,-.505f,3.495f),V(3.66f,.05f,26.09f));
        Box(0x232937,V(0,-.477f,3.87f),V(.574f,.006f,25.29f));
        AirbusDeckRamp();
        // Airspace-style continuous light channels with individual bin doors.
        upperCabin=Begin("A320 cabin ceiling",cabin,Vector3.zero);
        for(int i=0;i<17;i++){
            float z=16.795f-1.542f*i;
            Grid(0xe8e9ea,24,2,(u,v)=>{
                float x=(u-.5f)*1.184f;
                return V(x,1.752f-.26f*x*x,z-1.536f*v);
            });
            foreach(int s in new[]{-1,1}){
                var p=V(s*.53f,1.65f,z-.768f);
                Box(0x717884,p,V(.122f,.02f,1.538f));
                Box(0x8deaff,p-V(0,.014f,0),V(.051f,.012f,1.53f));
                Box(Diffuser,p-V(s*.049f,.012f,0),V(.015f,.008f,1.535f));
            }
        }
        foreach(int s in new[]{-1,1}){
            Box(0x94c5c4,V(.28f*s,-.47f,3.695f),V(.012f,.005f,24.23f));
            for(int b=0;b<15;b++)AirbusBin(s,14.293f-1.5f*b);
            for(int row=0;row<29;row++)ServiceUnit(s,JetModel.NeoRow(row),false,row+1);
        }
        foreach(int s in new[]{-1,1}){
            Begin("Seating "+s,cabin,Vector3.zero);
            for(int row=0;row<29;row++){
                float z=JetModel.NeoRow(row);
                Box(Steel,V(1.06f*s,-.141f,z),V(1.364f,.054f,.085f));
                for(int n=0;n<=3;n++){
                    float x=(.304f+n*.5f)*s;
                    Armrest(x,z,false,n==0,n==3);
                    if(n==3)continue;
                    float cx=x+s*.25f;
                    CabinSeat(cx,z,.449f,false);
                }
            }
            Begin("Airbus window liner "+s,cabin,Vector3.zero);
            foreach(float z in new[]{5.78f,6.63f}){
                var pos=V(1.727f*s,.84f,z);
                Box(0xbfc7cb,pos,V(.055f,.108f,.323f));
                Box(0x9c3639,pos-V(.033f*s,0,0),V(.024f,.042f,.186f));
                Legend("EXIT",pos-V(.049f*s,0,0),.031f,Letter,0,90*s);
            }
        }
        CrewStation(1,15.24f);
        CrewStation(-1,-7.62f);
        Galley(1,16.773f);
        Galley(-1,-9.144f);
        A320FlightDeck();
    }
    void A320FlightDeck()
    {
        var saved=cabin;
        var deck=Begin("A320 cockpit",saved,DeckOffset);
        cabin=deck;
        cockpitFinish=flightDeckFinish=true;
        AirbusDeck();
        cabin=saved;
    }
    void AirbusBin(int side,float z,float length=1.486f)
    {
        Vector3 Point(float u,float v){
            float f=u*Mathf.PI*.5f;
            return V(side*(.603f+.908f*(1-Mathf.Cos(f))),1.641f-.605f*Mathf.Sin(f),z+(v-.5f)*length);
        }
        Vector3 Door(float u,float v)=>Point(.56f*u,v);
        Grid(0xdce1e4,10,3,(u,v)=>Point(.56f+.44f*u,v),side<0);
        ShelfLeaf(side,z,length*.5f,119f,14,Door,Point(.483f,.5f),()=>{
            Grid(0xdce1e4,14,3,Door,side<0);
            var handle=Point(.483f,.5f);
            var q=Quaternion.Euler(0,0,-side*35);
            Box(0x454e5c,handle,V(.084f,.038f,.262f),q);
            Box(0xabbac4,handle+q*V(0,-.019f,0),V(.061f,.024f,.228f),q);
            Box(0xe1e3e4,handle+q*V(.009f*side,-.033f,0),V(.041f,.014f,.197f),q);
        });
        for(int j=0;j<2;j++){
            Grid(0x949ea8,18,1,(u,v)=>Point(u,j)+V(0,.02f*v,0),side*(j==0?-1:1)<0);
            Panel(Tray,Point(0,j),Point(.45f,j),Point(1,j),V(side*1.19f,1.526f,z+(j-.5f)*(length-.001f)),true);
        }
        Box(0xa4b4be,V(1.516f*side,1.039f,z),V(.22f,.036f,length));
        Box(Diffuser,V(1.571f*side,1.016f,z),V(.031f,.01f,length-.043f));
    }
}
