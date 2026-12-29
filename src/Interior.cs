using UnityEngine;

internal sealed partial class Jet
{
    // Local Y is up. Station Z increases toward the flight deck.
    void Interior()
    {
        const int navy = 0x233447, steel = 0x8a969f, trim = 0xcbd3d9;
        Box(0x343f50, V(0,-.505f,1.55f), V(3.53f,.05f,28.9f));
        Box(0x343f50, V(0,-.505f,-13.56f), V(3.04f,.05f,1.32f));
        Box(0x253043, V(0,-.477f,.8f), V(.56f,.007f,27.6f));
        Box(0xe8e9ea, V(0,1.683f,1), V(1.20f,.035f,29.7f));
        for (int s=-1;s<=1;s+=2)
        {
            Box(0x99d4d9,V(.265f*s,-.471f,.8f), V(.012f,.006f,27.6f));
            Box(0xaddcfb,V(.55f*s,1.63f,1),V(.09f,.05f,29.6f));
            Box(trim,V(.65f*s,1.52f,1),V(.33f,.055f,29.6f),Quaternion.Euler(0,0,-37*s));
            // Stowage bins. A separate reveal, latch and light rail define each bay.
            for (int bay=0;bay<17;bay++)
            {
                float z=13.25f-1.56f*bay;
                Box(0xdbe1e6,V(.77f*s,1.31f,z),V(.48f,.065f,1.549f),Quaternion.Euler(0,0,-47*s));
                Box(trim,V(1.16f*s,1.064f,z),V(.64f,.11f,1.549f),Quaternion.Euler(0,0,-11*s));
                Box(0x73808c,V(.843f*s,1.169f,z),V(.05f,.05f,.22f));
                Box(0xecf0f1,V(.822f*s,1.163f,z),V(.035f,.03f,.176f));
                Box(0xfff4dd,V(1.373f*s,.944f,z),V(.064f,.02f,1.55f));
                for (int j=-1;j<=1;j+=2)
                {
                    float b=z+j*.39f;
                    Box(steel,V(1.109f*s,1.002f,b),V(.235f,.03f,.38f));
                    for (int i=-1;i<=1;i++)
                    {
                        Rod(navy,V(1.066f*s,.986f,b+i*.105f),V(1.066f*s,.972f,b+i*.105f),.027f,8);
                        Rod(0xfff7dc,V(1.158f*s,.986f,b+i*.105f),V(1.158f*s,.972f,b+i*.105f),.023f,8);
                    }
                }
            }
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
                    Box(0x677585,V(x,.082f,z-.10f),V(.036f,.24f,.087f));
                    Box(navy,V(x,.207f,z+.015f),V(premium ? .114f:.045f,.049f,.396f));
                    if(i<count) CabinSeat(x+s*pitch*.5f,z,pitch-(premium ? .12f:.054f),premium);
                }
            }
            // Forward galley and rear pressure bulkhead leave the aisle clear.
            Box(trim,V(s*.99f,.35f,15.76f),V(1.16f,1.66f,.22f));
            Box(steel,V(s*.93f,.28f,15.634f),V(.97f,1.41f,.035f));
            for(int i=0;i<3;i++)
            {
                float x=s*(.62f+i*.31f);
                Box(0xe5e9ed,V(x,.06f,15.597f),V(.292f,.95f,.043f));
                Box(navy,V(x,.434f,15.568f),V(.174f,.049f,.021f));
                Box(navy,V(x,.758f,15.597f),V(.292f,.381f,.043f));
            }
        }
        Box(trim,V(0,.46f,-13.91f),V(2.23f,1.88f,.07f));
        FlightDeck();
    }

    void CabinSeat(float x,float z,float w,bool premium)
    {
        const int frame=0x646f7c, cloth=0x203248;
        Quaternion lean=Quaternion.Euler(-8,0,0);
        Box(frame,V(x,-.291f,z-.038f),V(.054f,.37f,.125f));
        Box(frame,V(x,-.452f,z),V(.069f,.049f,.405f));
        Box(cloth,V(x,-.057f,z),V(w,.114f,.45f));
        Box(cloth,V(x,.328f,z-.224f),V(w,.788f,.097f),lean);
        Box(premium?0x735345:0x3b5269,V(x,.599f,z-.206f),V(w*.84f,.212f,.084f),lean);
        Box(0xc8d4da,V(x,.654f,z-.325f),V(w*.77f,.108f,.022f),lean);
        // Tray, rotary catch and literature pocket on the aft face.
        Box(0x9ba6b0,V(x,.347f,z-.285f),V(w*.89f,.299f,.022f),lean);
        Box(0xe1e5e6,V(x,.348f,z-.304f),V(w*.83f,.273f,.018f),lean);
        Box(frame,V(x,.504f,z-.337f),V(.078f,.03f,.022f),lean);
        Box(0xd8cec2,V(x,.106f,z-.255f),V(.166f,.14f,.019f),lean);
        Box(0x172436,V(x,.05f,z-.266f),V(w*.81f,.163f,.029f),lean);
    }

    void FlightDeck()
    {
        const int panel=0x465363, dark=0x101923, pale=0xb9c2cb, cyan=0x6bd8ee;
        Box(0x393e46,V(0,-.51f,17.4f),V(2.24f,.06f,2.8f));
        Box(panel,V(0,.142f,18.36f),V(2.15f,.555f,.28f));
        Box(dark,V(0,.456f,18.22f),V(2.19f,.072f,.327f));
        Box(panel,V(0,.445f,18.046f),V(1.13f,.1f,.079f));
        Box(panel,V(0,-.183f,17.665f),V(.445f,.594f,1.21f));
        Box(panel,V(0,1.18f,17.45f),V(.625f,.08f,1.02f));
        for(int i=-5;i<=5;i++)
        {
            float x=i*.093f;
            Rod(pale,V(x,.44f,18.01f),V(x,.44f,17.978f),.019f);
            for(int j=0;j<6;j++)
                Box(j==1?cyan:dark,V(x*.54f,1.13f,17.06f+j*.15f),V(.029f,.035f,.046f));
        }
        for(int s=-1;s<=1;s+=2)
        {
            float x=s*.52f;
            CabinSeat(x,17.4f,.508f,true);
            Rod(dark,V(x,-.48f,17.97f),V(x,.228f,17.796f),.036f);
            Rod(dark,V(x-.126f,.22f,17.79f),V(x+.126f,.22f,17.79f),.022f);
            for(int j=-1;j<=1;j+=2)
            {
                float h=x+j*.135f;
                Rod(dark,V(h,.218f,17.79f),V(h,.342f,17.787f),.023f);
                Box(0x972e27,V(h,.344f,17.786f),V(.028f,.016f,.038f));
                Box(panel,V(h,-.262f,18.126f),V(.138f,.125f,.059f));
            }
            Rod(dark,V(s*.044f,.112f,17.711f),V(s*.044f,.268f,17.79f),.016f);
            Rod(pale,V(s*.012f,.268f,17.79f),V(s*.082f,.268f,17.79f),.029f);
            for(int j=0;j<2;j++)
            {
                float m=s*(.261f+j*.433f);
                Box(0x252a34,V(m,.2f,18.194f),V(.416f,.341f,.059f));
                Box(dark,V(m,.2f,18.159f),V(.376f,.312f,.018f));
                if(j==1)
                {
                    Box(0x3179ae,V(m,.251f,18.146f),V(.19f,.102f,.011f));
                    Box(0x935e35,V(m,.149f,18.146f),V(.19f,.101f,.011f));
                    for(int n=-4;n<=4;n++)
                        Box(pale,V(m,.2f+n*.02f,18.137f),V(n%2==0 ? .08f:.04f,.003f,.004f));
                }
                else for(int n=-4;n<=4;n++)
                    Box(0x65da9c,V(m+n*.027f,.205f+.078f*Mathf.Cos(n*.36f),18.145f),V(.02f,.005f,.006f),Quaternion.Euler(0,0,-n*18));
                for(int n=-4;n<=4;n++)
                    Box(cyan,V(m-.15f,.2f+n*.029f,18.144f),V(.034f,.006f,.006f));
            }
        }
    }
}
