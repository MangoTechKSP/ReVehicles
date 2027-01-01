using UnityEngine;

internal sealed partial class Jet
{
    void AcfCabin()
    {
        // The forward floor drops 340 mm into the common Airbus flight deck.
        Box(0x373849,V(0,-.505f,-.06f),V(3.66f,.05f,33.20f));
        Box(0x232937,V(0,-.477f,0),V(.574f,.006f,31.66f));
        AirbusDeckRamp();
        for(int s=-1;s<=1;s+=2){
            Box(0x373849,V(1.027f*s,-.505f,16.903f),V(1.27f,.05f,.726f));
            Box(0x94c5c4,V(.276f*s,-.471f,0),V(.012f,.005f,31.66f));
        }
        for(int s=-1;s<=1;s+=2){
            Begin("Seating "+s,cabin,Vector3.zero);
            for(int row=0;row<AcfSeats.Rows;row++){
                int count=AcfSeats.Columns(row);
                bool business=row<4;
                float z=AcfSeats.Row(row),pitch=business?.722f:.5f;
                float span=pitch*count-.136f;
                Box(Steel,V(s*(.348f+span*.5f),-.141f,z),V(span,.054f,.085f));
                for(int n=0;n<count;n++){
                    AcfSeats.Seat(AcfSeats.First(row)+2*n+(s>0?1:0),out float x,out float station);
                    Armrest(x-s*pitch*.5f,station,business,n==0,false);
                    CabinSeat(x,station,business?.601f:.449f,business);
                    if(n==count-1)Armrest(x+s*pitch*.5f,station,business,false,row!=AcfSeats.ShortRow);
                    if(business)AcfBusinessTrim(x,station);
                }
            }
        }
        AcfCeiling();
        Begin("ACF vestibules and service modules",cabin,Vector3.zero);
        CrewStation(1,AcfSeats.FrontPartition);
        CrewStation(-1,AcfSeats.RearPartition);
        Galley(1,AcfSeats.FrontGalley,1);
        Galley(-1,AcfSeats.MidGalley,1);
        Galley(-1,AcfSeats.RearGalley);
        AcfWashroom(-1,16.605f,17.243f,1);
        AcfWashroom(-1,-6.816f,-6.183f,2);
        for(int s=-1;s<=1;s+=2){
            AcfWashroom(s,AcfSeats.RearPartition+.025f,-14.159f,s<0?3:4);
            AcfThirdStation(s);
            AcfDivider(s);
            foreach(float z in new[]{AcfSeats.ForwardExit,AcfSeats.AftExit,AcfSeats.ThirdDoor})
                AcfExitFittings(s,z,z==AcfSeats.ThirdDoor);
        }
        // Stowage opposite the forward port washroom, above the worktop.
        Box(0xe0e5e6,V(.761f,1.374f,16.988f),V(.754f,.119f,.435f));
        Box(Marker,V(.761f,1.37f,16.766f),V(.217f,.042f,.014f));
        Legend("STOWAGE",V(.761f,1.37f,16.757f),.023f);
        Box(0xdbe1e6,V(0,1.537f,17.225f),V(1.37f,.195f,.039f));
        var saved=cabin;
        cabin=Begin("A321 flight deck",saved,DeckOffset);
        cockpitFinish=flightDeckFinish=true;
        AirbusDeck();
        cabin=saved;
    }

    void AcfBusinessTrim(float x,float z)
    {
        // Upholstered side wings and a pull-down drink ledge above the pouch.
        var lean=Quaternion.Euler(-8,0,0);
        Vector3 P(float u,float h,float d)=>V(x,.328f,z-.224f)+lean*V(u,h-.328f,d);
        for(int s=-1;s<=1;s+=2){
            var q=lean*Quaternion.Euler(0,-s*18,0);
            Upholstery(0x304d63,P(s*.229f,.594f,.111f),q,.091f,.195f,.089f,.033f,.005f);
            Box(0xae966f,P(s*.22f,.438f,.063f),V(.009f,.085f,.012f),lean);
        }
        Box(0x526174,P(0,.554f,-.074f),V(.318f,.046f,.018f),lean);
        Box(0xae966f,P(0,.537f,-.086f),V(.312f,.009f,.009f),lean);
    }

    void AcfCeiling()
    {
        upperCabin=Begin("ACF ceiling and passenger service units",cabin,Vector3.zero);
        const float pitch=1.536f;
        for(int bay=0;bay<22;bay++){
            float z=17.18f-pitch*(bay+1);
            Vector3 Roof(float x,float v)=>V(x,1.752f-.26f*x*x,z+(pitch-.004f)*v);
            Grid(CrownWhite,16,2,(u,v)=>Roof((u-.5f)*.926f,v));
            for(int s=-1;s<=1;s+=2){
                Grid(Cove,5,2,(u,v)=>Roof(s*(.463f+.136f*u),v),s<0);
                Box(0x717884,V(.556f*s,1.65f,z+.766f),V(.094f,.02f,1.532f));
                Box(Diffuser,V(.525f*s,1.635f,z+.766f),V(.028f,.011f,1.524f));
            }
        }
        for(int s=-1;s<=1;s+=2){
            // Break the bin run at Door 3 and the mid-cabin monuments.
            for(int bay=0;bay<13;bay++)AirbusBin(s,14.016f-1.5f*bay);
            for(int bay=0;bay<4;bay++)AirbusBin(s,-7.636f-1.5f*bay);
            AcfEndBin(s,-4.994f,.258f);
            AcfEndBin(s,-13.499f,.607f);
            AcfEndBin(s,14.966f,.203f);
            for(int row=0;row<AcfSeats.Rows;row++)
                ServiceUnit(s,AcfSeats.Row(row),AcfSeats.Columns(row)==2,row+1);
        }
        foreach(float z in new[]{AcfSeats.FrontPartition,AcfSeats.ForwardExit,AcfSeats.AftExit,
                                 AcfSeats.ThirdDoor,AcfSeats.RearPartition}){
            Box(Tray,V(0,1.665f,z),V(.296f,.174f,.038f));
            if(z==AcfSeats.ThirdDoor||z==AcfSeats.ForwardExit)ExitSign(1,z);
            if(z==AcfSeats.AftExit)ExitSign(-1,z);
        }
    }

    // Short end closures use a plain cover rather than a usable bin door.
    void AcfEndBin(int s,float z,float half)
    {
        Vector3 P(float u,float v){
            float t=u*Mathf.PI*.5f;
            return V(s*(.603f+.908f*(1-Mathf.Cos(t))),1.641f-.605f*Mathf.Sin(t),z+half*v);
        }
        Vector3 Door(float u,float v)=>P(.56f*u,2*v-1);
        Grid(0xdce1e4,10,2,(u,v)=>P(.56f+.44f*u,2*v-1),s<0);
        ShelfLeaf(s,z,half,119f,14,Door,P(.483f,0),()=>{
            Grid(0xdce1e4,14,2,Door,s<0);
            var q=Quaternion.Euler(0,0,-s*35);
            Box(0x454e5c,P(.483f,0),V(.084f,.038f,.212f),q);
            Box(0xe1e3e4,P(.483f,0)+q*V(.009f*s,-.026f,0),V(.051f,.019f,.165f),q);
        });
        for(int end=-1;end<=1;end+=2)
            Panel(Tray,P(0,end),P(.45f,end),P(1,end),V(s*1.19f,1.526f,z+end*half),true);
        Box(Tray,V(s*1.515f,1.039f,z),V(.218f,.036f,2*half));
        Box(Diffuser,V(s*1.571f,1.016f,z),V(.031f,.01f,2*half-.036f));
    }

    void AcfDivider(int s)
    {
        const float z=11.362f;
        // A thin suspended divider and gathered curtain clear the tray and knees.
        Box(0xdce1e4,V(1.184f*s,.742f,z),V(.933f,.515f,.027f));
        Box(0x345267,V(1.184f*s,.504f,z-.016f),V(.932f,.029f,.007f));
        Box(0xab9978,V(.719f*s,.742f,z),V(.018f,.514f,.036f));
        Rod(Al,V(.359f*s,1.382f,z),V(.675f*s,1.382f,z),.014f,8);
        Rod(Al,V(.374f*s,1.384f,z),V(.374f*s,1.718f,z),.012f,8);
        Vector3 Drapery(float u,float v){
            float gather=Mathf.Exp(-65*(v-.38f)*(v-.38f));
            return V(s*(.371f+.276f*u+.18f*gather*(1-u)),.014f+1.366f*v,
                z+.023f*Mathf.Sin(Tau*6*u)*(1-.56f*gather));
        }
        Grid(0x345267,24,16,Drapery);
        Grid(0x345267,24,16,Drapery,true);
        Box(0xab9978,V(.594f*s,.528f,z),V(.118f,.061f,.032f));
    }

    void AcfWashroom(int s,float low,float high,int number)
    {
        // Enclosed lavatory monument with an aisle-side bi-fold door.
        // Step the outboard shoulder inwards below the pressure shell.
        float z=(low+high)*.5f,depth=high-low;
        Vector3 P(float x,float y,float dz)=>V(x*s,y,z+dz);
        Box(0xdbe1e6,P(1.014f,.132f,0),V(1.236f,1.224f,depth));
        Box(0xdbe1e6,P(.843f,1.011f,0),V(.894f,.534f,depth));
        Box(0xdbe1e6,P(.728f,1.368f,0),V(.664f,.18f,depth));
        Box(Marker,P(.387f,.457f,0),V(.02f,1.80f,depth-.036f));
        for(int k=-1;k<=1;k+=2){
            Box(0xe9e9e5,P(.373f,.455f,k*(depth-.052f)*.25f),V(.013f,1.78f,(depth-.066f)*.5f));
            for(int j=0;j<7;j++)
                Box(0x919da5,P(.365f,-.365f+j*.025f,k*(depth-.052f)*.25f),V(.005f,.009f,.175f));
        }
        Box(Steel,P(.356f,.517f,.062f),V(.023f,.199f,.066f));
        Rod(Al,P(.328f,.447f,.062f),P(.328f,.581f,.062f),.012f,8);
        for(int j=-1;j<=1;j+=2)Rod(Al,P(.329f,.516f+j*.064f,.062f),P(.355f,.516f+j*.064f,.062f),.012f,8);
        Box(Marker,P(.362f,.851f,0),V(.012f,.166f,.351f));
        Legend("LAV "+number,P(.353f,.882f,0),.049f,Letter,0,90*s);
        Box(0x68bba7,P(.354f,.811f,0),V(.006f,.022f,.146f));
    }

    void AcfThirdStation(int s,float station=-4.985f)
    {
        // The short row gives up its two window seats to the aft-facing
        // foldaway positions. The pan stays outside the transverse escape path.
        Vector3 P(float u,float y,float d)=>V(((classic?1.535f-.051f*Mathf.Clamp01((y-.44f)/.39f):1.555f)+u)*s,y,station-d);
        Box(Tray,P(0,.104f,0),V(.428f,1.168f,.071f));
        Box(Tray,P(-.041f,.826f,0),V(.346f,.276f,.071f));
        Box(Steel,P(0,.148f,.05f),V(.413f,1.076f,.044f));
        Box(Steel,P(-.041f,.819f,.05f),V(.335f,.266f,.044f));
        Upholstery(Navy,P(-.012f,.459f,.104f),Quaternion.identity,.391f,.689f,.083f,.035f,0,.09f);
        Upholstery(0x3b5269,P(-.041f,.876f,.102f),Quaternion.identity,.328f,.134f,.079f,.027f,0);
        Box(Dark,P(0,-.09f,.129f),V(.42f,.432f,.056f));
        Box(Navy,P(0,-.09f,.173f),V(.394f,.413f,.055f));
        for(int j=-1;j<=1;j+=2){
            Box(Rubber,P(j*.074f,.498f,.15f),V(.037f,.546f,.009f),Quaternion.Euler(0,0,-s*j*14));
            Box(Steel,P(j*.205f,-.325f,.099f),V(.031f,.22f,.104f));
        }
        Rod(Al,P(-.211f,-.296f,.182f),P(.211f,-.296f,.182f),.021f,8);
        Box(Al,P(0,.218f,.156f),V(.082f,.066f,.019f));
        Box(0xbb372f,P(0,.218f,.169f),V(.053f,.027f,.009f));
    }

    void AcfExitFittings(int s,float z,bool third)
    {
        float a=third?.104f:.451f;
        var p=Skin(s,z,a,-.078f);
        var q=Quaternion.Euler(0,0,s*a*Mathf.Rad2Deg);
        Vector3 P(float d,float h,float dz)=>p+q*V(-s*d,h,dz);
        Box(Tray,p,V(.048f,.139f,.355f),q);
        Box(Marker,P(.026f,0,0),V(.012f,.082f,.239f),q);
        Rod(0xb23d37,P(.061f,0,-.093f),P(.061f,0,.093f),.016f,10);
        for(int j=-1;j<=1;j+=2)Rod(Al,P(.019f,0,j*.092f),P(.06f,0,j*.092f),.017f,8);
        var sign=Skin(s,z,third?.431f:.386f,-.098f);
        Box(0xb33830,sign,V(.036f,.071f,.244f),Quaternion.Euler(0,0,s*24));
        Legend("EXIT",sign-V(.023f*s,.01f,0),.041f,Letter,-24,90*s);
        if(!third)return;
        for(int k=-1;k<=1;k+=2){
            Grid(0xa3b0b8,16,1,(u,v)=>Skin(s,z+k*(.391f+.016f*v),-.206f+.84f*u,-.062f),k*s>0);
            var grip=Skin(s,z+.302f*k,.24f,-.105f);
            Rod(Al,grip-q*V(0,.15f,0),grip+q*V(0,.15f,0),.017f,10);
            for(int j=-1;j<=1;j+=2){
                var foot=grip+q*V(0,.139f*j,0);
                Rod(Al,foot,foot+V(.068f*s,0,0),.017f,8);
            }
        }
    }
}
