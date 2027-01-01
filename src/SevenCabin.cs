using UnityEngine;

internal sealed partial class Jet
{
    void SevenCabin()
    {
        ShortBoeingFloor(0x354341,0x263536);
        const float start=SevenSeats.RunnerStart,end=SevenSeats.RunnerEnd;
        for(int s=-1;s<=1;s+=2){
            Box(0xbccbb0,V(.262f*s,-.471f,(start+end)/2),V(.012f,.006f,start-end));
            Box(0x64726e,V(.236f*s,-.472f,(start+end)/2),V(.008f,.004f,start-end));
        }
        NGCeiling();
        for(int s=-1;s<=1;s+=2){
            Begin("Seating "+s,cabin,Vector3.zero);
            for(int row=0;row<SevenSeats.Rows;row++){
                int count=SevenSeats.Columns(row);
                bool first=row<2;
                float pitch=first?.69f:.49f,z=SevenSeats.Row(row);
                float span=pitch*count-.123f;
                Box(Steel,V(s*(.353f+span*.5f),-.136f,z),V(span,.05f,.093f));
                for(int col=0;col<count;col++){
                    int index=SevenSeats.First(row)+2*col+(s>0?1:0);
                    SevenSeats.Seat(index,out float x,out float station);
                    Armrest(x-s*pitch*.5f,station,first,col==0,false);
                    CabinSeat(x,station,first?.57f:.436f,first);
                    if(col==count-1)Armrest(x+s*pitch*.5f,station,first,false,true);
                    if(first)SevenRecliner(x,station);
                }
            }
        }
        Begin("737-700 entrance and service modules",cabin,Vector3.zero);
        EightPartitions(SevenSeats.Divider);
        Galley(-1,SevenSeats.FrontGalley,1);
        Galley(-1,SevenSeats.RearGalley);
        NGLavatory(-1,SevenSeats.FrontLav,SevenSeats.FrontPartition,1);
        CrewStation(-1,SevenSeats.RearPartition);
        for(int s=-1;s<=1;s+=2){
            NGLavatory(s,SevenSeats.RearPartition+.028f,SevenSeats.RearLav,s<0?2:3);
            SevenHatch(s);
        }
        SevenAttendantPair();
        NGStowage();
        Begin("Flight deck",cabin,Vector3.zero);
        cockpitFinish=flightDeckFinish=true;
        FlightDeck();
        NGDetailPass();
    }

    void SevenSigns(float hatch=SevenSeats.Exit,float rear=SevenSeats.RearPartition)
    {
        // One double-sided cross-aisle sign, not two successive exits.
        ExitSign(1,SevenSeats.FrontPartition);
        ExitSign(1,hatch);
        Box(0xfff4cd,V(0,1.529f,hatch+.026f),V(.394f,.109f,.008f));
        Legend("EXIT",V(0,1.529f,hatch+.031f),.069f,0xa72824,0,180);
        for(int s=-1;s<=1;s+=2){
            Box(0xa72824,V(s*.151f,1.529f,hatch+.031f),V(.044f,.009f,.003f));
            for(int j=-1;j<=1;j+=2)
                Box(0xa72824,V(s*.165f,1.529f+.009f*j,hatch+.031f),V(.028f,.009f,.003f),Quaternion.Euler(0,0,-42*s*j));
        }
        foreach(float z in new[]{SevenSeats.FrontPartition,hatch,rear})
            Box(Tray,V(0,1.651f,z),V(.327f,.13f,.032f));
    }

    void SevenRecliner(float x,float z)
    {
        var lean=Quaternion.Euler(-8,0,0);
        Vector3 P(float u,float y,float d)=>V(x,.328f,z-.224f)+lean*V(u,y-.328f,d);
        for(int j=-1;j<=1;j+=2){
            var q=lean*Quaternion.Euler(0,-j*24,0);
            Upholstery(0x3a514a,P(.217f*j,.593f,.106f),q,.088f,.194f,.105f,.034f,.005f);
            Box(0xbaa174,P(.219f*j,.457f,.06f),V(.007f,.058f,.012f),lean);
        }
        // Folding cup ring on the literature pocket, recessed mounting plate.
        var p=P(.125f,.212f,-.104f);
        Box(0x263536,p,V(.161f,.161f,.012f),lean);
        Grid(0x90a6a0,18,1,(u,v)=>p+lean*V(Mathf.Cos(Tau*u)*(.062f+.009f*v),
            Mathf.Sin(Tau*u)*(.062f+.009f*v),-.008f));
        Box(Al,p+lean*V(0,-.068f,-.012f),V(.082f,.012f,.014f),lean);
    }

    void SevenHatch(int s,float z=SevenSeats.Exit)
    {
        // The handle cover and EXIT plate are shared with the NG. Follow
        // the cabin liner for the inner reveal and the lower lift strap.

        for(int j=-1;j<=1;j+=2)
            Grid(0xa8b1b0,14,1,(u,v)=>Skin(s,z+j*(.302f+.013f*v),-.049f+.552f*u,-.061f),s*j>0);
        var p=Skin(s,z,.061f,-.071f);
        var q=Quaternion.Euler(0,0,s*3.5f);
        Box(0xe2e2d8,p,V(.024f,.081f,.229f),q);
        Box(0x635f57,p+q*V(-s*.014f,0,0),V(.009f,.041f,.173f),q);
        Rod(Al,p+q*V(-s*.027f,0,-.076f),p+q*V(-s*.027f,0,.076f),.009f,8);
        for(int j=-1;j<=1;j+=2)
            Box(Al,p+q*V(-s*.02f,0,.075f*j),V(.019f,.028f,.021f),q);
    }

    void SevenAttendantPair()
    {
        // Two separate folding pans on one port-side support frame. This
        // keeps the entire width of the passenger and service doors free.
        const float z=SevenSeats.FrontBulkhead-.031f;
        Box(Steel,V(-.874f,.229f,z-.011f),V(.933f,1.404f,.027f));
        Rod(Al,V(-1.328f,-.274f,z-.134f),V(-.417f,-.274f,z-.134f),.019f,10);
        for(int n=0;n<2;n++){
            float x=-.646f-.456f*n;
            Vector3 P(float u,float y,float d)=>V(x+u,y,z-d);
            Upholstery(0x30443e,P(0,.457f,.066f),Quaternion.identity,.411f,.69f,.092f,.038f,0);
            Upholstery(0x526c63,P(0,.868f,.062f),Quaternion.identity,.373f,.128f,.075f,.028f,0);
            Box(Dark,P(0,-.091f,.088f),V(.423f,.416f,.041f));
            Upholstery(0x526c63,P(0,-.089f,.128f),Quaternion.identity,.4f,.383f,.047f,.028f,0);
            for(int j=-1;j<=1;j+=2){
                Box(Rubber,P(j*.073f,.481f,.118f),V(.036f,.523f,.011f),Quaternion.Euler(0,0,-j*15));
                Box(Al,P(j*.101f,.596f,.126f),V(.049f,.029f,.011f));
                Box(Steel,P(j*.194f,-.275f,.086f),V(.027f,.13f,.113f));
            }
            Box(Al,P(0,.226f,.122f),V(.081f,.066f,.021f));
            Box(0xaa3831,P(0,.226f,.137f),V(.045f,.031f,.012f));
        }
        // Interphone and status lamps on the forward lavatory wall.
        float face=SevenSeats.FrontPartition;
        Box(Marker,V(-.642f,.676f,face+.025f),V(.191f,.477f,.051f));
        Box(0x455352,V(-.642f,.711f,face+.074f),V(.068f,.253f,.052f));
        for(int j=-1;j<=1;j+=2)Box(Dark,V(-.642f,.711f+j*.123f,face+.096f),V(.092f,.065f,.064f));
        for(int k=0;k<4;k++)Box(k==0?Annun:Al,V(-.705f+.042f*k,.491f,face+.057f),V(.03f,.027f,.009f));
        Legend("INTERPHONE",V(-.642f,.886f,face+.053f),.018f,Letter,0,180);
    }
}
