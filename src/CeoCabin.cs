using UnityEngine;

internal sealed partial class Jet
{
    void CeoCabin()
    {
        // The same pressure barrel and lowered cockpit as the A320neo.
        // Extend the aft floor under the rear service block.
        const float start=16.54f,end=CeoSeats.RearGalley-.50f;
        Box(0x40485a,V(0,-.505f,(start+end)/2),V(3.66f,.05f,start-end));
        Box(0x232937,V(0,-.477f,3.87f),V(.574f,.006f,25.29f));
        Box(0x4b5062,V(0,-.59f,16.782f),V(.784f,.061f,.641f),Quaternion.Euler(25,0,0));
        Box(0x404657,V(0,-.839f,17.326f),V(1.93f,.058f,.712f));
        for(int s=-1;s<=1;s+=2){
            Box(0x40485a,V(s*1.027f,-.505f,16.97f),V(1.27f,.05f,.86f));
            Box(0xb4c6ba,V(.272f*s,-.47f,3.695f),V(.012f,.005f,24.23f));
        }
        CeoCeiling();
        for(int s=-1;s<=1;s+=2){
            Begin("Seating "+s,cabin,Vector3.zero);
            for(int row=0;row<CeoSeats.Rows;row++){
                float z=CeoSeats.Row(row);
                int count=CeoSeats.Columns(row);
                bool first=count==2;
                float pitch=first?.722f:.5f;
                Box(Steel,V(1.06f*s,-.141f,z),V(first?1.303f:1.364f,.054f,.085f));
                for(int n=0;n<count;n++){
                    int index=CeoSeats.First(row)+2*n+(s>0?1:0);
                    CeoSeats.Seat(index,out float x,out float station);
                    Armrest(x-s*pitch*.5f,station,first,n==0,false);
                    CabinSeat(x,station,first?.575f:.449f,first);
                    if(n==count-1)Armrest(x+s*pitch*.5f,station,first,false,true);
                    if(first)AcfBusinessTrim(x,station);
                }
            }
        }
        Begin("A320-214 entry and service areas",cabin,Vector3.zero);
        Galley(1,CeoSeats.FrontGalley,1);
        Galley(-1,CeoSeats.RearGalley);
        AcfWashroom(-1,16.787f,17.39f,1);
        // Two attendants on the forward port module, one on each aft lav.
        CeoJumpseat(-.625f,16.787f);
        CeoJumpseat(-1.096f,16.787f);
        Box(0xdbe1e6,V(0,1.534f,17.229f),V(1.27f,.186f,.04f));
        Legend("FLIGHT DECK",V(0,1.515f,17.206f),.043f,Dark);
        for(int s=-1;s<=1;s+=2){
            AcfWashroom(s,CeoSeats.RearPartition,CeoSeats.RearLav,s<0?2:3);
            CeoJumpseat(.657f*s,CeoSeats.RearPartition);
            CeoBulkheads(s);
            AcfExitFittings(s,CeoSeats.ForwardExit,false);
            AcfExitFittings(s,CeoSeats.AftExit,false);
        }
        A320FlightDeck();
    }

    void CeoCeiling()
    {
        upperCabin=Begin(a318?"A318 ceiling":classic?"A321 classic ceiling":"A320-214 original cabin ceiling",cabin,Vector3.zero);
        // Separate ribbed ceiling panels, fluorescent coves and fixed
        // luggage shelves with hinged doors. All lenses use the light switch.
        const float front=17.204f;
        float aft=classic?ClassicSeats.RearGalley-.463f:a318?-3.70f:a319?-6.10f:CeoSeats.RearGalley-.463f;
        int panels=classic?22:a318?14:a319?15:18;
        float step=(front-aft)/panels;
        for(int i=0;i<panels;i++){
            float z=front-step*(i+.5f);
            Grid(CrownWhite,18,1,(u,v)=>{
                float x=(u-.5f)*1.114f;
                return V(x,1.741f-.285f*x*x,z+(v-.5f)*(step-.006f));
            });
            for(int s=-1;s<=1;s+=2){
                var q=Quaternion.Euler(0,0,-s*21);
                var p=V(s*.609f,1.628f,z);
                Box(0xa2a8ab,p,V(.13f,.021f,step-.006f),q);
                Box(a319?Reading:Diffuser,p-q*V(0,.016f,0),V(.095f,.013f,step-.039f),q);
                Box(0xe1dfd6,V(s*.699f,1.595f,z),V(.079f,.034f,step-.009f),q);
            }
        }
        for(int s=-1;s<=1;s+=2){
            void Run(float high,float low,int count){
                float length=(high-low)/count;
                for(int i=0;i<count;i++)
                    CeoLocker(s,high-length*(i+.5f),length-.009f,i%4==1);
            }
            if(classic){ClassicLockers(s);continue;}
            if(a318){
                Run(15.202f,A318Seats.Divider+.028f,2);
                Run(A318Seats.Divider-.028f,(s>0?A318Seats.RearLav:A318Seats.RearPartition)+.026f,10);
                for(int row=0;row<A318Seats.Rows;row++)
                    if(A318Seats.Columns(row,s)>0)ServiceUnit(s,A318Seats.Row(row),row<2,row+1);
                continue;
            }
            if(a319){
                Run(15.202f,A319Seats.Divider+.028f,2);
                Run(A319Seats.Divider-.028f,(s<0?A319Seats.RearLav:A319Seats.RearPartition)+.026f,11);
                for(int row=0;row<A319Seats.Rows;row++){
                    int count=A319Seats.Columns(row,s);
                    if(count>0)ServiceUnit(s,A319Seats.Row(row),count==2,row+1);
                }
                continue;
            }
            Run(15.202f,CeoSeats.Divider+.028f,2);
            Run(CeoSeats.Divider-.028f,-7.098f,12);
            for(int row=0;row<CeoSeats.Rows;row++)
                ServiceUnit(s,CeoSeats.Row(row),row<3,row+1);
        }
        if(classic){
            foreach(float z in new[]{ClassicSeats.FrontPartition,ClassicSeats.ForwardExit,
                                      ClassicSeats.AftExit,ClassicSeats.RearPartition}){
                Box(Tray,V(0,1.666f,z),V(.31f,.157f,.035f));
                ExitSign(z>0?1:-1,z);
            }
            return;
        }
        if(shortBus){A319Signs();return;}
        foreach(float z in new[]{CeoSeats.FrontPartition,CeoSeats.ForwardExit,
                                  CeoSeats.AftExit,CeoSeats.RearPartition}){
            Box(0xd6d7d4,V(0,1.666f,z),V(.31f,.157f,.035f));
            ExitSign(z==CeoSeats.FrontPartition||z==CeoSeats.ForwardExit?1:-1,z);
        }
    }

    void CeoLocker(int s,float z,float length,bool monitor)
    {
        // Two curved mouldings meet at the hinge rail and the lower lip.
        Vector3 Leaf(float u,float v){
            float edge=.009f*Mathf.Pow(Mathf.Abs(2*v-1),12);
            return V(s*(.701f+.206f*u*u+edge),1.582f-.48f*u+.025f*u*u,z+(v-.5f)*length);
        }
        Grid(a319?0xe6e3db:0xe4e2dc,12,6,Leaf,s<0);
        for(int j=0;j<2;j++){
            var a=Leaf(0,j);var b=Leaf(1,j);
            Panel(0xaab1b6,a,Leaf(.59f,j),b,V(s*1.25f,1.278f,b.z),true);
            Panel(0xc9c9c6,a,V(s*1.25f,1.278f,b.z),V(s*1.17f,1.492f,b.z),V(s*.963f,1.63f,b.z),true);
        }
        Box(0xa0a8ad,V(s*.715f,1.58f,z),V(.039f,.014f,length));
        Box(0xd7d7d1,V(s*1.185f,1.094f,z),V(.576f,.082f,length));
        Box(0x959da3,V(s*.893f,1.111f,z),V(.044f,.048f,length));
        Grid(0xdddcd7,5,1,(u,v)=>V(s*(1.47f+.211f*u),1.103f-.215f*u*u,z+(v-.5f)*length),s<0);
        Box(Reading,V(s*1.472f,1.047f,z),V(.044f,.012f,length-.029f));
        var latch=Leaf(.734f,.5f);
        var q=Quaternion.Euler(0,0,s*34);
        Box(Marker,latch,V(.044f,.101f,.263f),q);
        Box(0xb8bdbd,latch+q*V(-s*.023f,.011f,0),V(.021f,.059f,.233f),q);
        Box(0xe3e0db,latch+q*V(-s*.035f,-.015f,0),V(.018f,.022f,.192f),q);
        if(!monitor)return;
        // Period drop-down video equipment, latched flush outboard of the PSUs.
        float panel=z+.417f;
        Box(0x959da3,V(s*1.359f,1.037f,panel),V(.155f,.033f,.294f));
        Box(0xe4e2dc,V(s*1.359f,1.018f,panel),V(.141f,.014f,.273f));
        Rod(Steel,V(s*1.296f,1.013f,panel+.123f),V(s*1.422f,1.013f,panel+.123f),.008f,8);
    }

    void CeoBulkheads(int s)
    {
        float z=classic?ClassicSeats.Divider:a318?A318Seats.Divider:a319?A319Seats.Divider:CeoSeats.Divider;
        const float front=CeoSeats.FrontPartition;
        int drape=classic?0x374853:a318?0x223451:a319?0x375669:0x555569;
        Box(0xdeddd5,V(s*1.019f,.206f,front),V(1.271f,1.372f,.035f));
        Box(0xdeddd5,V(s*.827f,1.113f,front),V(.887f,.442f,.035f));
        Box(drape,V(s*1.019f,.51f,front-.021f),V(1.266f,.035f,.009f));
        Box(0xb39768,V(s*.391f,.425f,front),V(.019f,1.811f,.045f));
        Box(0x595461,V(s*.789f,.793f,front-.022f),V(.578f,.108f,.012f));
        Legend("FIRST",V(s*.789f,.793f,front-.031f),.048f,0xe7d9b7);
        // Rigid class divider with a gathered fabric curtain on a ceiling rail.
        Box(0xdeddd5,V(s*1.196f,.727f,z),V(.887f,.634f,.035f));
        Box(drape,V(s*1.196f,.452f,z-.021f),V(.886f,.046f,.01f));
        Box(0xb39768,V(s*.754f,.726f,z),V(.019f,.642f,.042f));
        Rod(Al,V(s*.402f,1.372f,z),V(s*.804f,1.372f,z),.013f,8);
        Rod(Al,V(s*.418f,1.374f,z),V(s*.418f,1.696f,z),.012f,8);
        Vector3 Fold(float u,float v){
            float waist=Mathf.Exp(-68*(v-.4f)*(v-.4f));
            return V(s*(.399f+.301f*u+.206f*waist*(1-u)),.025f+1.341f*v,
                     z+.024f*Mathf.Sin(Tau*6*u)*(1-.64f*waist));
        }
        Grid(drape,24,16,Fold);
        Grid(drape,24,16,Fold,true);
        Box(0xb39768,V(s*.652f,.56f,z),V(.113f,.067f,.032f));
    }

    void CeoJumpseat(float x,float z,bool forward=false)
    {
        Vector3 P(float dx,float y,float d)=>V(x+dx,y,z+(forward?d:-d));
        Box(Steel,P(0,.221f,.019f),V(.439f,1.345f,.041f));
        Upholstery(Navy,P(0,.46f,.074f),Quaternion.identity,.415f,.667f,.077f,.036f,0);
        Upholstery(0x424e62,P(0,.861f,.068f),Quaternion.identity,.357f,.128f,.075f,.029f,0);
        Box(Dark,P(0,-.102f,.093f),V(.416f,.403f,.038f));
        Upholstery(0x424e62,P(0,-.102f,.13f),Quaternion.identity,.39f,.381f,.044f,.031f,0);
        for(int j=-1;j<=1;j+=2){
            Box(Rubber,P(j*.075f,.492f,.119f),V(.038f,.506f,.012f),Quaternion.Euler(0,0,-j*15));
            Box(Al,P(j*.098f,.589f,.128f),V(.052f,.027f,.01f));
            Box(Steel,P(j*.192f,-.254f,.072f),V(.027f,.126f,.09f));
        }
        Rod(Al,P(-.21f,-.272f,.131f),P(.21f,-.272f,.131f),.018f,8);
        Box(Al,P(0,.222f,.123f),V(.079f,.069f,.022f));
        Box(0xb33830,P(0,.222f,.138f),V(.042f,.029f,.012f));
    }
}
