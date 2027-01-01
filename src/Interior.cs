using UnityEngine;

internal sealed partial class Jet
{
    // Local Y is up. Station Z increases toward the flight deck.
    void Interior()
    {
        if(original){OriginalCabin();return;}
        if(er){ErCabin();return;}
        if(clSeries){ClCabin();return;}
        if(six){SixCabin();return;}
        if(seven){SevenCabin();return;}
        if(ng){NGCabin();return;}
        if(max8){MaxEightCabin();return;}
        const int steel = 0x8a969f;
        Box(0x343f50, V(0,-.505f,1.55f), V(3.53f,.05f,28.9f));
        Box(0x343f50, V(0,-.505f,-13.56f), V(3.08f,.05f,1.32f));
        Box(0x253043, V(0,-.477f,.8f), V(.56f,.007f,27.6f));
        CabinCrown();
        for (int s=-1;s<=1;s+=2)
        {
            Begin("Seating "+s,cabin,Vector3.zero);
            for (int row=0;row<31;row++)
            {
                bool premium=row<4;
                float z=premium?13.55f-row*1.05f:9.2f-(row-4)*.79f;
                float pitch=premium ? .69f:.49f;
                float first=premium ? .69f:.535f;
                int count=premium?2:3;
                Box(steel,V(.99f*s,-.132f,z),V(1.32f,.042f,.09f));
                for(int i=0;i<=count;i++)
                {
                    float x=s*(first+pitch*(i-.5f));
                    Armrest(x,z,premium,i==0,i==count);
                    if(i<count) CabinSeat(x+s*pitch*.5f,z,pitch-(premium ? .12f:.054f),premium);
                }
            }
            Begin("Liner "+s,cabin,Vector3.zero);
        }
        CrewStation(1,14.23f);
        CrewStation(-1,-12.08f);
        Galley(1,15.74f,1);
        BuildLav9();
        Begin("MAX 9 aft galley",cabin,Vector3.zero);
        Galley(-1,-13.69f);
        Begin("Flight deck",cabin,Vector3.zero);
        cockpitFinish=flightDeckFinish=true;
        FlightDeck();
        MaxDetailPass();
    }

    // Signs are raised glyphs, legible from the approach to either vestibule.
    void ExitSign(int side, float z)
    {
        Box(Dark,V(0,1.529f,z),V(.41f,.125f,.047f));
        Box(0xfff4cd,V(0,1.529f,z-side*.025f),V(.394f,.109f,.008f));
        // Four 3-by-5 glyphs with a pixel between characters.
        string[] rows={"111 101 111 111","100 101 010 010","111 010 010 010","100 101 010 010","111 101 111 010"};
        for(int j=0;j<5;j++)for(int i=0;i<15;i++)
            if(rows[j][i]=='1') Box(0xa72824,V(side*(i-7)*.015f,1.529f+(2-j)*.015f,z-side*.031f),V(.0152f,.0152f,.003f));
        for(int s=-1;s<=1;s+=2)
        {
            Box(0xa72824,V(.151f*s,1.529f,z-side*.031f),V(.044f,.009f,.003f));
            for(int d=-1;d<=1;d+=2)
                Box(0xa72824,V(.165f*s,1.529f+d*.009f,z-side*.031f),V(.028f,.009f,.003f),Quaternion.Euler(0,0,-s*d*42));
        }
    }

    void CrewStation(int end,float z,int sideOnly=0)
    {
        // The folded pan, harness and interphone face the cross aisle.
        ExitSign(end,z);
        for(int s=-1;s<=1;s+=2)
        {
            if(sideOnly!=0&&s!=sideOnly)continue;
            float x=.753f*s;
            Vector3 P(float dx,float y,float d)=>V(x+s*dx,y,z+end*d);
            Box(0xdbe1e6,P(.207f,.256f,0),V(1.16f,1.47f,.045f));
            Box(0xdbe1e6,P(.024f,1.185f,0),V(.794f,.388f,.045f));
            Box(Steel,P(-.36f,.45f,0),V(.026f,1.858f,.055f));
            Box(Steel,P(0,.246f,.054f),V(.491f,1.33f,.065f));
            Box(Navy,P(0,.455f,.108f),V(.429f,.644f,.083f));
            Box(0x3b5269,P(0,.855f,.108f),V(.386f,.143f,.082f));
            Box(Dark,P(0,-.063f,.148f),V(.451f,.421f,.072f));
            Box(0x3b5269,P(0,-.052f,.19f),V(.415f,.365f,.033f));
            Rod(Al,P(-.244f,-.265f,.145f),P(.244f,-.265f,.145f),.022f);
            for(int j=-1;j<=1;j+=2)
            {
                Box(Rubber,P(.08f*j,.49f,.155f),V(.041f,.548f,.012f),Quaternion.Euler(0,0,-s*j*15));
                Box(Al,P(.102f*j,.58f,.165f),V(.049f,.039f,.009f));
                Rod(Al,P(j*.22f,-.28f,.179f),P(j*.22f,-.28f,.211f),.024f,8);
            }
            Box(Al,P(0,.207f,.17f),V(.087f,.072f,.024f));
            Box(0xa72824,P(0,.207f,.185f),V(.051f,.038f,.013f));
            Box(Dark,P(.399f,.631f,.048f),V(.16f,.417f,.053f));
            Box(0x3b5269,P(.398f,.68f,.083f),V(.079f,.23f,.053f));
            for(int j=-1;j<=1;j+=2)Box(Dark,P(.398f,.68f+j*.11f,.101f),V(.086f,.061f,.057f));
            for(int j=0;j<4;j++)Box(j==0?0x70eac2:Al,P(.345f+.035f*j,.463f,.079f),V(.023f,.021f,.012f));
        }
    }

    void Galley(int end,float front,int sideOnly=0)
    {
        // Positive equipment depth projects toward the cross aisle.
        Vector3 At(float x,float y,float d)=>V(x,y,front-end*d);
        // Raised numbered placards use a single-sided face over each
        // equipment skin. Mirroring both axes keeps the numbers legible aft.
        void Badge(float x,float y,float d,int number)
        {
            Box(White,At(x,y,d),V(.067f,.041f,.005f));
            string digits=number.ToString("00");
            string[] marks={"75557","26227","71747","71717","55711","74717","74757","71111","75757","75717"};
            for(int n=0;n<2;n++)for(int j=0;j<5;j++)for(int i=0;i<3;i++){
                if(((marks[digits[n]-'0'][j]-'0')&(4>>i))==0)continue;
                var a=At(x+end*(4*n+i-3)*.0055f,y+(.011f-j*.0055f),d+.0035f);
                var u=V(end*.00279f,0,0);var v=V(0,.00279f,0);
                Panel(Dark,a-u+v,a+u+v,a+u-v,a-u-v);
            }
        }
        bool aft=end<0&&sideOnly==0;
        float back=front+end*.463f;
        // A clear 760 mm opening forward, closed pressure liner aft.
        for(int s=-1;s<=1;s+=2)
        {
            if(sideOnly!=0&&s!=sideOnly)continue;
            Box(0xcbd3d9,V(.929f*s,.224f,back),V(1.098f,1.408f,.044f));
            Box(0xcbd3d9,V(.743f*s,1.149f,back),V(.726f,.442f,.044f));
            Box(Steel,V(.375f*s,.484f,back),V(.031f,1.928f,.063f));
        }
        if(sideOnly==0)Box(0xcbd3d9,V(0,1.514f,back),V(1.306f,.157f,.055f));
        if(aft)Box(0xcbd3d9,V(0,.48f,back),V(.746f,1.92f,.038f));
        // Half-size carts with twin casters, retention turnbuttons and toe brakes.
        for(int s=-1;s<=1;s+=2)
        {
            if(sideOnly!=0&&s!=sideOnly)continue;
            float x=.931f*s;
            Box(0x646f7c,At(x,.016f,-.213f),V(1.074f,.984f,.442f));
            Box(Al,At(x,.533f,-.156f),V(1.10f,.047f,.565f));
            Box(Dark,At(x,.564f,-.155f),V(1.107f,.021f,.568f));
            Box(Al,At(x,.586f,.115f),V(1.102f,.024f,.022f));
            Box(0xe5e9ed,At(x,.598f,-.408f),V(1.035f,.125f,.036f));
            for(int i=-1;i<=1;i++)
            {
                float cx=x+i*.343f;
                Box(Al,At(cx,.05f,.03f),V(.318f,.858f,.043f));
                Box(i==0?Navy:0x3b5269,At(cx,.041f,.056f),V(.288f,.797f,.013f));
                Box(Dark,At(cx,.366f,.068f),V(.205f,.073f,.019f));
                Rod(Al,At(cx-.107f,.364f,.087f),At(cx+.107f,.364f,.087f),.012f,8);
                Badge(cx,.219f,.066f,(aft?7:1)+(s>0?3:0)+i+1);
                // Reinforced corner stiles, recessed paddle and hinge blocks.
                for(int t=-1;t<=1;t+=2)
                {
                    Box(Steel,At(cx+t*.136f,.036f,.066f),V(.009f,.781f,.01f));
                    Box(Al,At(cx-.132f,.021f+t*.231f,.075f),V(.025f,.092f,.017f));
                    Box(Steel,At(cx+t*.098f,.365f,.078f),V(.019f,.043f,.02f));
                }
                Box(Steel,At(cx+.113f,.081f,.072f),V(.034f,.143f,.02f));
                Box(Rubber,At(cx+.113f,.081f,.084f),V(.019f,.107f,.008f));
                Box(Al,At(cx+.114f,.093f,.093f),V(.012f,.074f,.016f));
                Box(Al,At(cx,-.309f,.069f),V(.268f,.058f,.015f));
                Box(0xa72824,At(cx+.095f,.479f,.073f),V(.052f,.094f,.018f),Quaternion.Euler(0,0,12));
                Rod(Al,At(cx+.095f,.49f,.082f),At(cx+.095f,.49f,.094f),.011f,8);
                for(int t=-1;t<=1;t+=2)
                {
                    Rod(Rubber,At(cx+t*.112f-.019f,-.43f,.021f),At(cx+t*.112f+.019f,-.43f,.021f),.045f,10);
                    Box(t==1?0xa72824:0x278562,At(cx+t*.042f,-.376f,.076f),V(.062f,.021f,.063f));
                }
            }
            // The upper rack steps inboard to follow the fuselage crown.
            Box(0xcbd3d9,At(.805f*s,.948f,-.239f),V(.812f,.727f,.389f));
            Box(0xfff4dd,At(.817f*s,1.066f,.015f),V(.774f,.021f,.107f));
            for(int j=0;j<2;j++)
            {
                float cx=(.594f+.396f*j)*s;
                Box(Steel,At(cx,1.197f,-.024f),V(.383f,.218f,.047f));
                Box(0xe5e9ed,At(cx,1.197f,.004f),V(.361f,.19f,.023f));
                Box(Dark,At(cx,1.157f,.021f),V(.149f,.053f,.013f));
                Box(Al,At(cx,1.16f,.032f),V(.116f,.018f,.012f));
                Badge(cx-.11f,1.25f,.02f,(aft?17:13)+(s>0?2:0)+j);
                Box(0xa72824,At(cx+.139f,1.249f,.024f),V(.024f,.079f,.016f),Quaternion.Euler(0,0,19));
                Rod(Steel,At(cx+.133f,1.266f,.032f),At(cx+.133f,1.266f,.04f),.01f,8);
            }
            float oven=.602f*s;
            Box(Dark,At(oven,.828f,-.004f),V(.382f,.441f,.091f));
            Box(Al,At(oven,.799f,.047f),V(.352f,.35f,.019f));
            Box(Glass,At(oven,.762f,.059f),V(.287f,.203f,.011f));
            for(int j=-1;j<=1;j++)
                Box(Steel,At(oven,.759f+j*.046f,.067f),V(.25f,.005f,.005f));
            Rod(Rubber,At(oven-.158f,.925f,.084f),At(oven+.158f,.925f,.084f),.018f,8);
            // Rack rails behind tinted glass, gasket, cooling grille and timer.
            for(int t=-1;t<=1;t+=2)
            {
                Box(Steel,At(oven+t*.149f,.771f,.064f),V(.012f,.226f,.015f));
                Box(Rubber,At(oven+t*.148f,.924f,.068f),V(.022f,.045f,.042f));
            }
            for(int vent=0;vent<10;vent++)
                Box(Dark,At(oven+(vent-4.5f)*.026f,.637f,.06f),V(.018f,.009f,.008f));
            Box(0x70eac2,At(oven-.075f,.999f,.044f),V(.096f,.024f,.01f));
            for(int digit=0;digit<4;digit++)
                Box(Dark,At(oven-.106f+.02f*digit,.999f,.051f),V(.008f,.012f,.004f));
            for(int j=0;j<3;j++)Rod(Al,At(oven+.021f+j*.048f,.999f,.043f),At(oven+.021f+j*.048f,.999f,.061f),.014f,8);
            float coffee=.997f*s;
            Box(Dark,At(coffee,.835f,-.032f),V(.327f,.402f,.036f));
            Box(Steel,At(coffee,.978f,.009f),V(.331f,.123f,.121f));
            Box(Rubber,At(coffee,.605f,.035f),V(.31f,.054f,.171f));
            Box(Al,At(coffee,.628f,.069f),V(.307f,.012f,.113f));
            for(int slit=0;slit<12;slit++)
                Box(Dark,At(coffee+(slit-5.5f)*.024f,.635f,.069f),V(.01f,.004f,.094f));
            for(int t=-1;t<=1;t+=2)
                Box(Steel,At(coffee+t*.157f,.77f,.013f),V(.013f,.314f,.102f));
            for(int j=-1;j<=1;j+=2)
            {
                float cx=coffee+j*.073f;
                Rod(Al,At(cx,.641f,.051f),At(cx,.799f,.051f),.061f,16);
                Rod(Dark,At(cx,.799f,.051f),At(cx,.823f,.051f),.062f,16);
                Rod(Al,At(cx,.922f,.048f),At(cx,.845f,.048f),.012f,8);
                // Insulated carafe with a free-standing loop handle, collars
                // and an angled pouring lip beneath the dispensing valve.
                Rod(Steel,At(cx,.645f,.051f),At(cx,.665f,.051f),.064f,14);
                Rod(Rubber,At(cx,.78f,.051f),At(cx,.799f,.051f),.064f,14);
                Rod(Al,At(cx,.795f,.051f),At(cx,.822f,-.005f),.018f,8);
                Box(Rubber,At(cx,.738f,.153f),V(.022f,.107f,.019f));
                for(int t=-1;t<=1;t+=2)
                    Box(Rubber,At(cx,.738f+t*.049f,.129f),V(.023f,.019f,.057f));
                Box(Dark,At(cx,.981f,.073f),V(.087f,.067f,.012f));
                Box(j>0?0x70eac2:White,At(cx,.982f,.081f),V(.041f,.029f,.015f));
            }
        }
    }

}
