using UnityEngine;

internal sealed partial class Jet
{
    const int SixLeather=0x12c3542, SixCloth=0x283d63, SixBack=0x464950;
    void SixCabin()
    {
        Paint(SixLeather).SetFloat("_Glossiness",.45f);
        ShortBoeingFloor(0x3c4350,0x27334b);
        float span=SixSeats.RunnerStart-SixSeats.RunnerEnd;
        for(int s=-1;s<=1;s+=2){
            float mid=SixSeats.RunnerEnd+span*.5f;
            Box(0xc3c7b8,V(s*.266f,-.471f,mid),V(.012f,.005f,span));
            Box(0x708298,V(s*.242f,-.472f,mid),V(.009f,.004f,span));
        }
        NGCeiling();
        for(int s=-1;s<=1;s+=2){
            Begin("Seating "+s,cabin,Vector3.zero);
            foreach(float center in SixWindows())
                Window(s,center,.255f,.132f,.097f,insideOnly:true);
            // Shallow vertical joints between paired sidewall panels stop
            // short of the emergency surround. Separate from the glazing.
            for(int j=-16;j<=14;j+=2){
                if(j==0)continue;
                float seam=SixSeats.Exit+.508f*(j-.5f);
                Grid(0xb9c2cc,2,15,(u,v)=>Skin(s,seam+.003f*(u-.5f),-.215f+v*.651f,-.058f),s<0);
            }
            for(int row=0;row<SixSeats.Rows;row++){
                bool premium=row<2;
                int count=SixSeats.Columns(row);
                float z=SixSeats.Row(row),pitch=premium?.69f:.49f;
                float beam=pitch*count-.123f;
                Box(Steel,V(s*(.353f+beam*.5f),-.136f,z),V(beam,.05f,.093f));
                for(int col=0;col<count;col++){
                    int id=SixSeats.First(row)+2*col+(s>0?1:0);
                    SixSeats.Seat(id,out float x,out float station);
                    Armrest(x-s*pitch*.5f,station,premium,col==0,false);
                    CabinSeat(x,station,premium?.57f:.436f,premium);
                    if(col==count-1)Armrest(x+s*pitch*.5f,station,premium,false,row!=SixSeats.ShortRow);
                    if(SixSeats.HasTray(id))ErTrayMount(x,station);
                    if(premium)SixPremiumBack(x,station,row==0);
                }
            }
        }
        Begin("737-600 service modules",cabin,Vector3.zero);
        EightPartitions(SixSeats.Divider);
        // The forward pair of folded jumpseats and the two compact entry
        // cupboards have the same stations as the short Classic.
        ClForwardService();
        FiveService(SixSeats.Exit,SixSeats.ExitAisle,SixSeats.RearPartition);
        Galley(-1,SixSeats.RearGalley);
        for(int s=-1;s<=1;s+=2){
            NGLavatory(s,SixSeats.RearPartition+.028f,SixSeats.RearLav,s<0?2:3);
            SevenHatch(s,SixSeats.Exit);
            SixServiceTrim(s);
        }
        BuildCabinShades();
        BuildErTrays();
        Begin("Flight deck",cabin,Vector3.zero);
        cockpitFinish=flightDeckFinish=true;
        FlightDeck();
        NGDetailPass();
    }

    void SixSeat(float x,float z,float w,bool premium)
    {
        var q=Quaternion.Euler(-8,0,0);
        Vector3 P(float dx,float h,float d)=>V(x,.328f,z-.224f)+q*V(dx,h-.328f,d);
        int fabric=premium?SixLeather:SixCloth;
        WovenPad(fabric,V(x,-.058f,z),Quaternion.Euler(-90,0,0),w,.462f,.103f,.064f,.008f);
        WovenPad(fabric,P(0,.267f,0),q,w,.661f,.094f,.057f,.006f,.035f);
        Vector3 Pad(float u,float v){
            float a=2*u-1;
            float d=.057f+.027f*(1-a*a)*Mathf.Sin(Mathf.PI*v);
            d+=.01f*Mathf.Exp(-40*(v-.34f)*(v-.34f))*(1-a*a);
            if(premium)d+=.0045f*Mathf.Sin(21*v+a*14+z)*a*a;
            return P(.351f*w*a,.016f+.51f*v,d);
        }
        Grid(premium?SixLeather:0x354c73,10,10,Pad);
        for(int j=-1;j<=1;j+=2){
            WovenPad(fabric,P(j*w*.404f,.266f,.051f),q,.169f*w,.537f,.093f,.031f,.008f,.062f);
            Grid(0x76869b,1,10,(u,v)=>Pad((j>0?.951f:.043f)+.006f*u,v)+q*V(0,0,.0012f));
        }
        if(premium){
            ErHeadrest(P(0,.612f,.006f),q,.549f,x*9+z);
            for(int j=-1;j<=1;j+=2){
                Upholstery(SixLeather,P(j*.228f,.552f,.09f),q*Quaternion.Euler(0,-23*j,0),.104f,.189f,.11f,.042f,.004f);
                Box(0xbcc4ca,P(j*.226f,.444f,.073f),V(.049f,.023f,.041f),q);
            }
        }else{
            // Padded cloth surround, shallow upper literature recess, card
            // and retaining lip. Leave the rotating tray catch unobstructed.
            WovenPad(fabric,P(0,.599f,.004f),q,w*.989f,.211f,.143f,.061f,.006f,.064f);
            Upholstery(SixBack,P(0,.546f,-.071f),q,w*.844f,.181f,.029f,.045f,0);
            Box(0x212632,P(0,.563f,-.088f),V(.274f,.094f,.011f),q);
            Box(0x92b6c8,P(-.026f,.567f,-.098f),V(.203f,.079f,.007f),q);
            Box(0xeae6d9,P(.009f,.559f,-.104f),V(.166f,.098f,.006f),q);
            Box(0x38537e,P(.009f,.586f,-.108f),V(.077f,.009f,.003f),q);
            Upholstery(SixBack,P(0,.528f,-.101f),q,.321f,.033f,.033f,.014f,0);
            for(int k=-3;k<=3;k++)
                Grid(0x405779,8,1,(u,v)=>Pad(u,.49f+k*.098f+.004f*v)+q*V(0,0,.0012f));
        }
        Upholstery(SixBack,P(0,.254f,-.046f),q,w*.962f,.517f,.029f,.029f,0);
        // Crossed elastic cords follow the pocket crown, with clipped
        // ends rather than parallel bars extending beyond the frame.
        var pocket=P(0,.049f,-.066f);
        Box(0x252a33,pocket,V(w*.818f,.171f,.02f),q);
        float half=w*.4f;
        for(int side=-1;side<=1;side+=2){
            Rod(0x68737d,P(side*half,-.035f,-.085f),P(side*half,.137f,-.085f),.006f,6);
            for(int k=-6;k<=6;k++){
                float start=half*k/5;
                float a=Mathf.Max(-1,(-half-start)/.064f),b=Mathf.Min(1,(half-start)/.064f);
                Vector3 Cord(float t,float offset)=>P(start+.064f*t,.048f+side*.083f*t+offset,-.086f-.004f*(1-t*t));
                if(a<b)Grid(0x535c68,2,1,(u,v)=>Cord(Mathf.Lerp(a,b,u),(v-.5f)*.003f),true);
            }
        }
        Rod(0x707983,P(-half,.137f,-.085f),P(half,.137f,-.085f),.007f,8);
    }

    void SixPremiumBack(float x,float z,bool display)
    {
        var q=Quaternion.Euler(-8,0,0);
        Vector3 P(float dx,float h,float d)=>V(x,.328f,z-.224f)+q*V(dx,h-.328f,d);
        // A small inset display for the second row. The landscape on it is
        // decorative artwork, not a flight-navigation instrument.
        if(display){
            Upholstery(SixBack,P(0,.485f,-.081f),q,.381f,.299f,.042f,.034f,0);
            Box(Rubber,P(0,.495f,-.108f),V(.254f,.178f,.015f),q);
            Box(0x567e99,P(0,.495f,-.117f),V(.219f,.145f,.004f),q);
            Grid(0x8cabb7,12,1,(u,v)=>P((u-.5f)*.217f,.423f+v*(.07f+.022f*Mathf.Sin(13*u)+.011f*Mathf.Cos(26*u)),-.12f),true);
            Grid(0x284667,12,1,(u,v)=>P((u-.5f)*.217f,.423f+v*(.03f+.019f*Mathf.Sin(17*u)),-.121f),true);
            for(int i=-2;i<=2;i++)Box(i==2?Reading:Steel,P(.026f*i,.382f,-.107f),V(.016f,.008f,.008f),q);
        }
        Upholstery(SixBack,P(0,.246f,-.077f),q,.419f,.123f,.042f,.019f,0);
        Box(Al,P(0,.287f,-.103f),V(.383f,.015f,.016f),q);
        Box(0x252b35,P(.115f,.235f,-.101f),V(.098f,.048f,.013f),q);
        Box(Al,P(.115f,.239f,-.11f),V(.076f,.015f,.01f),q);
    }

    void SixServiceTrim(int s)
    {
        // Aisle-facing cupboard catches and inset emergency equipment covers.
        for(int i=0;i<3;i++){
            var p=V(s*.956f,.132f+.108f*i,15.163f);
            Box(0xacb3b6,p,V(.823f,.098f,.018f));
            Box(0xe2e4e1,p-V(0,0,.011f),V(.811f,.088f,.015f));
            Box(0x555f68,p-V(0,0,.022f),V(.149f,.037f,.011f));
            Box(Al,p-V(0,.004f,.029f),V(.128f,.019f,.008f));
        }
        Box(0x314766,V(s*.971f,.549f,15.163f),V(1.056f,.058f,.016f));
        if(s<0){
            const float p=15.548f;
            Box(Marker,V(-.664f,.558f,p),V(.209f,.412f,.025f));
            Box(Dark,V(-.664f,.578f,p+.034f),V(.079f,.255f,.05f));
            for(int j=-1;j<=1;j+=2)Box(0x28313f,V(-.664f,.578f+.109f*j,p+.052f),V(.109f,.075f,.056f));
            for(int n=0;n<4;n++)Box(n==1?Annun:Al,V(-.73f+.044f*n,.398f,p+.019f),V(.029f,.023f,.014f));
            Legend("ATTENDANT",V(-.664f,.722f,p+.016f),.022f,Letter,0,180);
        }
    }
}
