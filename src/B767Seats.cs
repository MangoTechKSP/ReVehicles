using UnityEngine;

internal sealed partial class Jet
{
    const int Cloth763=0x24446b,SeatPlastic763=0xb3bec9,PremiumCloth763=0x233446;

    void Suite763(int row)
    {
        Boeing767Seats.Seat(row,out float x,out float z);
        float floor=Boeing767.Floor;
        int side=x<0?-1:1;
        bool againstWindow=Mathf.Abs(x)>1.1f;
        float desk=againstWindow?(row%2==0?side:-side):side;
        Vector3 P(float a,float h,float d)=>V(x+a,floor+h,z+d);
        var tilt=Quaternion.Euler(-11,0,0);
        CastPanel(SeatPlastic763,P(0,.22f,.283f),V(.651f,.421f,.873f),Quaternion.identity,.069f);
        WovenPad(0x344754,P(0,.429f,.184f),Quaternion.Euler(-90,0,0),.567f,.616f,.118f,.057f,.006f,.024f);
        WovenPad(0x30445b,P(0,.79f,-.207f),tilt,.562f,.656f,.136f,.063f,.013f,.057f);
        WovenPad(0x425681,P(0,1.085f,-.21f),tilt,.495f,.235f,.147f,.055f,.009f,.082f);
        Upholstery(0xd7dcdb,P(0,.803f,-.268f),tilt,.669f,.724f,.093f,.075f,.009f,.055f);
        CastPanel(0x9ea7b0,P(desk*.41f,.483f,.13f),V(.292f,.959f,.851f),Quaternion.identity,.059f);
        CastPanel(0xced2cf,P(desk*.407f,.945f,.10f),V(.279f,.052f,.837f),Quaternion.identity,.022f);
        CastPanel(0x71838e,P(desk*.407f,.974f,-.182f),V(.232f,.025f,.181f),Quaternion.identity,.018f);
        CastPanel(0x3f4d5a,P(desk*.274f,.777f,-.125f),V(.032f,.133f,.294f),Quaternion.identity,.014f);
        for(int i=0;i<5;i++)
            Box(i==0?0xb9c9b2:0x98a1a9,P(desk*.253f,.783f,-.24f+.051f*i),V(.011f,.043f,.029f));
        CastPanel(0xbdc8cd,P(-desk*.314f,.386f,-.018f),V(.094f,.671f,.612f),Quaternion.identity,.036f);
        WovenPad(0x43546a,P(-desk*.317f,.734f,.037f),Quaternion.Euler(-90,0,0),.092f,.422f,.066f,.028f,.008f);
        CastPanel(0xa1acb6,P(0,.324f,.794f),V(.532f,.566f,.276f),Quaternion.identity,.032f);
        Box(0x4d5864,P(0,.216f,.723f),V(.438f,.289f,.161f));
        Upholstery(0x374553,P(0,.216f,.647f),Quaternion.identity,.438f,.258f,.284f,.039f,.014f);
        Rod(0xb4c0c8,P(-.249f,.462f,.796f),P(.249f,.462f,.796f),.015f,12);
        Rod(0xaaa498,P(desk*.423f,.957f,-.078f),P(desk*.423f,.961f,-.114f),.043f,24);
        Rod(Al,P(desk*.478f,1.087f,-.329f),P(desk*.478f,1.224f,-.329f),.018f,14);
        Ball(Reading,P(desk*.449f,1.239f,-.334f),V(.044f,.031f,.036f),18);
        Box(0x273347,P(-.091f,.494f,-.025f),V(.099f,.014f,.171f),Quaternion.Euler(0,-11,0));
        Box(Al,P(-.024f,.501f,-.035f),V(.051f,.021f,.038f));
        Legend(Boeing767Seats.Label(row),P(desk*.438f,.988f,-.236f),.031f,0xe8e4d5,0,15*desk);
    }

    void Recliner763(int i)
    {
        JetModel.Seat(type,i,out float x,out float z);
        bool business=short767&&i<Boeing767Short.FirstEconomy;
        bool premium=short767?business:i<Boeing767Seats.ComfortStart;
        bool comfort=!short767&&!premium&&i<Boeing767Seats.MainStart;
        float width=business?.5334f:premium?.517f:short767?.455f:.469f,half=width*.5f;
        Vector3 P(float a,float y,float d)=>V(x+a,Boeing767.Floor+y,z+d);
        var tilt=Quaternion.Euler(business?-16:premium?-12:-7,0,0);
        for(int side=-1;side<=1;side+=2){
            float edge=side*half;
            var foot=P(edge*.83f,.037f,.121f);
            Rod(0x67717d,foot,foot+V(0,.004f,-.47f),.023f,13);
            Box(0x626e79,P(edge*.829f,.187f,.064f),V(.042f,.281f,.126f),Quaternion.Euler(-13,0,0));
            CastPanel(SeatPlastic763,P(edge,.539f,.025f),V(premium?.069f:.039f,.14f,.412f),Quaternion.identity,.017f);
            CastPanel(0x596775,P(edge,.611f,.029f),V(premium?.081f:.043f,.035f,.367f),Quaternion.identity,.014f);
            Box(0x293541,P(edge*.86f,.553f,.171f),V(.022f,.038f,.043f));
        }
        int fabric=business?0x374562:premium?PremiumCloth763:short767?0x334b55:Cloth763;
        WovenPad(fabric,P(0,.404f,.036f),Quaternion.Euler(-90,0,0),width,.442f,.105f,.052f,.007f);
        WovenPad(fabric,P(0,.709f,-.186f),tilt,width,.626f,.124f,.055f,.009f,.051f);
        Upholstery(SeatPlastic763,P(0,.701f,-.243f),tilt,width-.006f,.658f,.058f,.054f,.009f,.061f);
        int head=business?0x555b70:comfort?0x9a3643:short767?0x405e6b:0x3b546e;
        WovenPad(head,P(0,.989f,-.167f),tilt,width*.83f,premium?.267f:.228f,.121f,.046f,.012f,.036f);
        for(int side=-1;side<=1;side+=2)
            WovenPad(head,P(side*width*.33f,.984f,-.117f),Quaternion.Euler(-8,side*27,0),
                width*.231f,.201f,.088f,.032f,.006f,.034f);
        CastPanel(0xc2c9cc,P(0,.565f,-.284f),V(width*.817f,.208f,.031f),tilt,.019f);
        Box(0x4d5c69,P(0,.683f,-.306f),V(.11f,.014f,.014f),tilt);
        for(int k=0;k<9;k++){
            float a=width*.084f*(k-4);
            Rod(0x43546b,P(a,.488f,-.301f),P(a-.011f,.374f,-.309f),.004f,5);
            Rod(0x637285,P(a-.008f,.488f,-.304f),P(a+.021f,.374f,-.309f),.0032f,5);
        }
        Box(0x4a5767,P(0,.481f,-.31f),V(width*.77f,.012f,.013f));
        Box(0x323e4a,P(0,.359f,-.294f),V(.097f,.049f,.021f));
        Box(0xabafac,P(0,.371f,-.306f),V(.032f,.009f,.006f));
        if(premium){
            var foot=P(0,.224f,.104f);
            Rod(Al,foot-V(.231f,0,0),foot+V(.231f,0,0),.016f,11);
            Upholstery(PremiumCloth763,foot+V(0,-.073f,.169f),Quaternion.Euler(26,0,0),.397f,.216f,.064f,.037f,.004f);
        }
        if(business){
            var mount=P(0,.263f,.212f);
            Rod(0x718088,mount+V(-.197f,0,0),mount+V(.197f,0,0),.024f,14);
            WovenPad(fabric,P(0,.178f,.307f),Quaternion.Euler(42,0,0),.442f,.296f,.069f,.037f,.006f);
            var pocket=P(0,.762f,-.335f);
            Rod(0x596779,pocket+V(-.183f,0,0),pocket+V(.183f,0,0),.009f,13);
            Box(0xb2b7b7,P(half*.97f,.633f,.184f),V(.037f,.019f,.096f));
            for(int k=0;k<3;k++)Box(0x485065,P(half*.97f,.646f,.153f+.03f*k),V(.021f,.01f,.018f));
        }
        Legend(JetModel.SeatLabel(type,i),P(0,1.063f,-.241f),.026f,0xe5e5de);
    }

    void Display763(int i)
    {
        JetModel.Seat(type,i,out float x,out float z);
        bool suite=!short767&&i<Boeing767Seats.PremiumStart;
        bool premium=short767?i<Boeing767Short.FirstEconomy:i<Boeing767Seats.ComfortStart;
        float width=suite?.352f:premium?.282f:.236f;
        Vector3 p=V(x,suite?.492f:.404f,z+(suite?.72f:short767&&premium?.578f:.426f));
        Quaternion q=Quaternion.Euler(suite?11:17,0,0);
        bool backrest=false;
        if(!suite)for(int j=i-1;j>=2;j--){
            JetModel.Seat(type,j,out float from,out float ahead);
            if(ahead-z>1.13f)break;
            if(!short767&&j<Boeing767Seats.PremiumStart||ahead-z<.63f||Mathf.Abs(from-x)>.014f)continue;
            p=V(x,.397f,ahead-.323f);q=Quaternion.Euler(-7,0,0);
            backrest=true;break;
        }
        if(suite){
            var post=V(x,Boeing767.Floor+.585f,z+.816f);
            var bracket=p+q*V(0,0,.029f);
            Rod(Al,post,bracket,.025f,14);
            CastPanel(SeatPlastic763,bracket,V(.106f,.086f,.038f),q,.013f);
        }else if(!backrest){
            float half=.5f*(premium?(short767?.5334f:.517f):short767?.455f:.469f);
            DisplayArm(V(x+(x<0?-half:half),Boeing767.Floor+.603f,z+.177f),p,q);
        }
        CastPanel(0x495767,p+q*V(0,0,.014f),V(width+.038f,width*.59f+.036f,.04f),q,.015f);
        Box(0x162438,p,V(width,width*.5625f,.006f),q);
        Rod(0x84919d,p+q*V(0,-width*.297f,-.011f),p+q*V(0,-width*.296f,-.014f),.008f,10);
        RecordDisplay(i,p,q,width);
    }
}
