using UnityEngine;

internal sealed partial class Jet
{
    const int N19Fabric=0x233c58,N19Cap=0x124657b,N19Trim=0x61b1bc,N19Shell=0xb1bdc7;

    void Neo19Cabin()
    {
        Paint(N19Cap).SetFloat("_Glossiness",.37f);
        const float front=16.54f,end=-6.105f,start=15.5f,stop=-5.30f;
        Box(0x434f61,V(0,-.505f,(front+end)*.5f),V(3.66f,.05f,front-end));
        Box(0x25384a,V(0,-.477f,(start+stop)*.5f),V(.577f,.006f,start-stop));
        Box(0x4b5062,V(0,-.59f,16.782f),V(.784f,.061f,.641f),Quaternion.Euler(25,0,0));
        Box(0x404657,V(0,-.839f,17.326f),V(1.93f,.058f,.712f));
        for(int s=-1;s<=1;s+=2){
            Box(0x434f61,V(1.027f*s,-.505f,16.97f),V(1.27f,.05f,.86f));
            Box(0xb3c9bb,V(.276f*s,-.471f,(start+stop)*.5f),V(.012f,.005f,start-stop));
            Box(0x548596,V(.251f*s,-.472f,(start+stop)*.5f),V(.006f,.003f,start-stop));
            foreach(float z in new[]{Neo19Seats.ForwardExit,Neo19Seats.AftExit})
                Box(0xb3c9bb,V(.875f*s,-.475f,z),V(1.185f,.005f,.014f));
            foreach(float z in new[]{Neo19Seats.FrontDoor,Neo19Seats.RearDoor})
                Box(0x667989,V(1.059f*s,-.477f,z),V(1.42f,.005f,.798f));
        }
        Neo19Crown();
        for(int s=-1;s<=1;s+=2){
            Begin("Seating "+s,cabin,Vector3.zero);
            // Recessed aluminium seat tracks terminate before the cross aisles.
            float startTrack=Neo19Seats.Row(0)+.238f, endTrack=Neo19Seats.Row(Neo19Seats.Rows-1)-.238f;
            for(int n=0;n<3;n++){
                var track=V(s*(.554f+.5f*n),-.478f,(startTrack+endTrack)*.5f);
                Box(Steel,track,V(.061f,.005f,startTrack-endTrack));
                Box(Marker,track+V(0,.003f,0),V(.013f,.002f,startTrack-endTrack-.015f));
            }
            for(int row=0;row<Neo19Seats.Rows;row++){
                float z=Neo19Seats.Row(row);
                Box(Steel,V(1.054f*s,-.133f,z),V(1.36f,.064f,.081f));
                for(int n=0;n<3;n++){
                    int id=Neo19Seats.First(row)+2*n+(s>0?1:0);
                    Neo19Seats.Seat(id,out float x,out float station);
                    Armrest(x-s*.25f,z,false,n==0,false);
                    CabinSeat(x,station,.444f,false);
                    if(n==2)Armrest(x+s*.25f,z,false,false,true);
                    if(Neo19Seats.HasTray(id)){
                        ErTrayMount(x,z);
                        for(int k=-1;k<=1;k+=2)
                            Box(N19Shell,V(x+k*.192f,.077f,z-.248f),V(.035f,.064f,.045f),ErLean);
                    }
                }
            }
        }
        Begin("A319neo service modules",cabin,Vector3.zero);
        Neo19Stations();
        BuildCabinShades();
        BuildErTrays();
        A320FlightDeck();
    }

    void Neo19Crown()
    {
        upperCabin=Begin("A319neo ceiling",cabin,Vector3.zero);
        // Jointed centre panels with a recessed light guide and a shadow
        // gap on each side. Light colours follow the PAW dimmer.
        const float start=17.20f,end=-6.095f,step=(start-end)/16;
        for(int i=0;i<16;i++){
            float z=start-step*(i+.5f);
            Vector3 Roof(float x,float v)=>V(x,1.753f-.278f*x*x,z+(step-.005f)*(v-.5f));
            Grid(CrownWhite,14,1,(u,v)=>Roof(.892f*(u-.5f),v));
            for(int s=-1;s<=1;s+=2){
                Grid(Cove,5,1,(u,v)=>Roof(s*(.446f+.13f*u),v),s<0);
                Grid(CoveEdge,2,1,(u,v)=>Roof(s*(.576f+.045f*u),v),s<0);
                var q=Quaternion.Euler(0,0,-s*15);
                var p=V(.577f*s,1.655f,z);
                Box(0x607180,p,V(.086f,.022f,step-.006f),q);
                Box(Diffuser,p+q*V(-.021f*s,-.014f,0),V(.023f,.008f,step-.014f),q);
            }
        }
        const float high=Neo19Seats.FrontPartition-.023f,low=Neo19Seats.RearPartition+.023f;
        const float bay=(high-low)/13;
        for(int s=-1;s<=1;s+=2){
            for(int i=0;i<13;i++)AirbusBin(s,high-bay*(i+.5f),bay-.01f);
            for(int i=0;i<Neo19Seats.Rows;i++)ServiceUnit(s,Neo19Seats.Row(i),false,i+1);
        }
        foreach(float z in new[]{Neo19Seats.FrontPartition,Neo19Seats.ForwardExit,Neo19Seats.AftExit,Neo19Seats.RearPartition}){
            Box(Tray,V(0,1.669f,z),V(.304f,.162f,.035f));
            ExitSign(z>=Neo19Seats.ForwardExit?1:-1,z);
        }
    }

    void Neo19Slimline(float x,float z,float w)
    {
        // A narrow shell carries a tensioned centre pad. Its aft surface
        // shares the table's eight-degree reference angle, including the
        // latch bearing and the low safety-card pocket below the pivot.
        var q=ErLean;
        var origin=V(x,.328f,z-.224f);
        Vector3 P(float u,float h,float d)=>origin+q*V(u,h-.328f,d);
        Upholstery(N19Fabric,V(x,-.054f,z-.008f),Quaternion.Euler(-90,0,0),w,.428f,.098f,.056f,.005f);
        Upholstery(N19Shell,P(0,.301f,-.029f),q,w,.727f,.048f,.061f,0,.073f);
        Upholstery(N19Fabric,P(0,.269f,.016f),q,w-.015f,.572f,.063f,.067f,.011f,.08f);
        Upholstery(N19Cap,P(0,.602f,.037f),q,w-.058f,.184f,.084f,.045f,.008f,.046f);
        // Piped bolster seams and a stitched two-tone headrest ribbon.
        for(int s=-1;s<=1;s+=2){
            Grid(0x416078,4,6,(u,v)=>P(s*w*(.295f+.135f*u)*(1-.087f*v),.05f+.444f*v,
                .05f+.019f*Mathf.Sin(Mathf.PI*u)*Mathf.Sin(Mathf.PI*v)),s<0);
            Grid(N19Trim,1,6,(u,v)=>P(s*w*(.297f+.006f*u)*(1-.087f*v),.05f+.444f*v,.052f),s<0);
        }
        Grid(N19Trim,8,1,(u,v)=>P((u-.5f)*.314f,.634f+.014f*v-.033f*u,.0885f-.006f*Mathf.Abs(2*u-1)));
        // Subtle keyed handhold, power socket and the folded safety card.
        Box(Marker,P(0,.587f,-.056f),V(.292f,.052f,.009f),q);
        Box(N19Shell,P(0,.599f,-.064f),V(.251f,.013f,.009f),q);
        Box(Al,P(-.111f,.577f,-.062f),V(.021f,.009f,.003f),q);
        Box(Dark,P(-.111f,.577f,-.064f),V(.016f,.005f,.002f),q);
        Box(N19Trim,P(-.091f,.577f,-.062f),V(.004f,.004f,.003f),q);
        Box(0x445669,P(0,.041f,-.060f),V(.316f,.161f,.016f),q);
        Box(0xe6ebeb,P(-.031f,.094f,-.071f),V(.202f,.108f,.005f),q);
        Box(0xb43438,P(-.031f,.135f,-.075f),V(.202f,.015f,.003f),q);
        Box(N19Fabric,P(0,.041f,-.077f),V(.323f,.135f,.009f),q);
        Box(0x63798b,P(0,.106f,-.083f),V(.324f,.012f,.006f),q);
    }

    void Neo19Stations()
    {
        Galley(1,Neo19Seats.FrontGalley,1);
        Galley(-1,Neo19Seats.RearGalley,1);
        AcfWashroom(-1,16.787f,17.39f,1);
        AcfWashroom(-1,-6.092f,-5.363f,2);
        CeoJumpseat(-.625f,16.787f);
        CeoJumpseat(-1.096f,16.787f);
        // The rear port single jumpseat faces the two aft-facing seats
        // across the vestibule. No class divider or mid-cabin lavatory.
        CeoJumpseat(-.95f,-5.363f,true);
        CeoJumpseat(.615f,Neo19Seats.RearPartition-.021f);
        CeoJumpseat(1.083f,Neo19Seats.RearPartition-.021f);
        for(int s=-1;s<=1;s+=2){
            AcfExitFittings(s,Neo19Seats.ForwardExit,false);
            AcfExitFittings(s,Neo19Seats.AftExit,false);
            foreach(float z in new[]{Neo19Seats.FrontPartition,Neo19Seats.RearPartition}){
                if(s<0&&z==Neo19Seats.FrontPartition)continue;
                Box(0xd9e0e2,V(s*1.018f,.183f,z),V(1.271f,1.326f,.04f));
                Box(0xd9e0e2,V(s*.822f,1.109f,z),V(.879f,.526f,.04f));
                Box(Marker,V(.389f*s,.432f,z),V(.026f,1.821f,.046f));
                Box(N19Trim,V(.412f*s,.432f,z),V(.009f,1.821f,.045f));
            }
        }
        float panel=Neo19Seats.FrontPartition-.023f;
        Box(Marker,V(.895f,.55f,panel),V(.736f,.219f,.012f));
        Legend("A319 NEO",V(.895f,.561f,panel-.009f),.074f,Letter);
        Box(N19Trim,V(.895f,.479f,panel-.008f),V(.531f,.009f,.003f));
        Box(0xdbe1e6,V(0,1.534f,17.229f),V(1.27f,.186f,.04f));
        Legend("FLIGHT DECK",V(0,1.515f,17.206f),.043f,Dark);
        Box(0xd9e0e2,V(0,.483f,-5.962f),V(.764f,1.926f,.05f));
        Box(0xd9e0e2,V(0,1.552f,-5.962f),V(1.25f,.212f,.05f));
        Box(Marker,V(0,.723f,-5.931f),V(.548f,.126f,.018f));
        Legend("CREW ONLY",V(0,.723f,-5.919f),.047f,Letter,0,180);
    }
}
