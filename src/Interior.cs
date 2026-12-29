using UnityEngine;

internal sealed partial class Jet
{
    // Local Y is up. Station Z increases toward the flight deck.
    void Interior()
    {
        const int navy = 0x233447, steel = 0x8a969f, trim = 0xcbd3d9;
        Box(0x343f50, V(0,-.505f,1.55f), V(3.53f,.05f,28.9f));
        Box(0x343f50, V(0,-.505f,-13.56f), V(3.08f,.05f,1.32f));
        Box(0x253043, V(0,-.477f,.8f), V(.56f,.007f,27.6f));
        // Curved, individually jointed ceiling liners avoid a single long vertex-lit face.
        for(int b=0;b<19;b++)
        {
            float z=15.79f-b*1.56f;
            Grid(0xe8e9ea,10,2,(u,v)=>V((u-.5f)*1.18f,1.72f-.29f*(u-.5f)*(u-.5f),z-1.552f+1.552f*v));
        }
        for (int s=-1;s<=1;s+=2)
        {
            Box(0x99d4d9,V(.265f*s,-.471f,.8f), V(.012f,.006f,27.6f));
            Box(0xaddcfb,V(.55f*s,1.629f,1),V(.084f,.023f,29.6f));
            Box(0x6c88a5,V(.6f*s,1.575f,1),V(.084f,.025f,29.6f),Quaternion.Euler(0,0,-32*s));
            for (int bay=0;bay<17;bay++)
            {
                float z=13.25f-1.56f*bay;
                float baySpan=bay==16 ? .54f : .775f;
                if(bay==16)z+=.235f;
                // Quadratic section around the bucket lip, then a second return
                // over the passenger service unit to the window light trough.
                Grid(0xdbe1e6,12,2,(u,v)=>{
                    float k=1-u;
                    return V(s*(.585f*k*k+1.34f*k*u+1.439f*u*u),
                        1.55f*k*k+2.021f*k*u+1.008f*u*u,z+baySpan*(2*v-1));
                },s<0);
                for(int t=-1;t<=1;t+=2)
                    Panel(trim,V(s*.585f,1.55f,z+t*baySpan),V(s*.778f,1.183f,z+t*baySpan),
                        V(s*1.439f,1.008f,z+t*baySpan),V(s*1.059f,1.407f,z+t*baySpan),true);
                Box(0x73808c,V(.783f*s,1.18f,z),V(.044f,.059f,.22f),Quaternion.Euler(0,0,40*s));
                Box(0xecf0f1,V(.766f*s,1.164f,z),V(.035f,.03f,.176f),Quaternion.Euler(0,0,40*s));
                Box(0xfff4dd,V(1.418f*s,.977f,z),V(.074f,.015f,2*baySpan));
                Grid(trim,5,2,(u,v)=>V(s*(1.435f+.19f*u),.999f-.149f*u*u,z+baySpan*(2*v-1)),s<0);
                for (int j=-1;j<=1;j+=2)
                {
                    float b=z+j*baySpan*.5f;
                    Box(trim,V(1.109f*s,1.042f,b),V(.265f,.101f,.395f),Quaternion.Euler(0,0,-9*s));
                    Box(steel,V(1.109f*s,.993f,b),V(.235f,.022f,.38f));
                    Box(navy,V(1.109f*s,.995f,b+.247f),V(.18f,.033f,.085f));
                    Box(0xfff4cd,V(1.109f*s,.975f,b+.247f),V(.098f,.01f,.026f));
                    for (int i=-1;i<=1;i++)
                    {
                        Rod(navy,V(1.066f*s,.986f,b+i*.105f),V(1.066f*s,.972f,b+i*.105f),.027f,8);
                        Rod(0xfff4cd,V(1.158f*s,.986f,b+i*.105f),V(1.158f*s,.972f,b+i*.105f),.023f,8);
                    }
                }
            }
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
                    Box(0x677585,V(x,.082f,z-.10f),V(.036f,.24f,.087f));
                    Box(navy,V(x,.207f,z+.015f),V(premium ? .114f:.045f,.049f,.396f));
                    if(i<count) CabinSeat(x+s*pitch*.5f,z,pitch-(premium ? .12f:.054f),premium);
                }
            }
            Begin("Liner "+s,cabin,Vector3.zero);
        }
        CrewStation(1,14.23f);
        CrewStation(-1,-12.08f);
        Galley(1,15.74f);
        Galley(-1,-13.69f);
        Begin("Flight deck",cabin,Vector3.zero);
        FlightDeck();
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

    void CrewStation(int end,float z)
    {
        // The folded pan, harness and interphone face the cross aisle.
        ExitSign(end,z);
        for(int s=-1;s<=1;s+=2)
        {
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

    void Galley(int end,float front)
    {
        // Positive equipment depth projects toward the cross aisle.
        Vector3 At(float x,float y,float d)=>V(x,y,front-end*d);
        bool aft=end<0;
        float back=front+end*.463f;
        // A clear 760 mm opening forward, closed pressure liner aft.
        for(int s=-1;s<=1;s+=2)
        {
            Box(0xcbd3d9,V(.929f*s,.224f,back),V(1.098f,1.408f,.044f));
            Box(0xcbd3d9,V(.743f*s,1.149f,back),V(.726f,.442f,.044f));
            Box(Steel,V(.375f*s,.484f,back),V(.031f,1.928f,.063f));
        }
        Box(0xcbd3d9,V(0,1.514f,back),V(1.306f,.157f,.055f));
        if(aft)Box(0xcbd3d9,V(0,.48f,back),V(.746f,1.92f,.038f));
        // Half-size carts with twin casters, retention turnbuttons and toe brakes.
        for(int s=-1;s<=1;s+=2)
        {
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
                Box(White,At(cx,.219f,.065f),V(.088f,.043f,.007f));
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
            }
            float oven=.602f*s;
            Box(Dark,At(oven,.828f,-.004f),V(.382f,.441f,.091f));
            Box(Al,At(oven,.799f,.047f),V(.352f,.35f,.019f));
            Box(Glass,At(oven,.762f,.059f),V(.287f,.203f,.011f));
            for(int j=-1;j<=1;j++)
                Box(Steel,At(oven,.759f+j*.046f,.067f),V(.25f,.005f,.005f));
            Rod(Rubber,At(oven-.158f,.925f,.084f),At(oven+.158f,.925f,.084f),.018f,8);
            Box(0x70eac2,At(oven-.075f,.999f,.044f),V(.096f,.024f,.01f));
            for(int j=0;j<3;j++)Rod(Al,At(oven+.021f+j*.048f,.999f,.043f),At(oven+.021f+j*.048f,.999f,.061f),.014f,8);
            float coffee=.997f*s;
            Box(Dark,At(coffee,.835f,-.032f),V(.327f,.402f,.036f));
            Box(Steel,At(coffee,.978f,.009f),V(.331f,.123f,.121f));
            Box(Rubber,At(coffee,.605f,.035f),V(.31f,.054f,.171f));
            for(int j=-1;j<=1;j+=2)
            {
                float cx=coffee+j*.073f;
                Rod(Al,At(cx,.641f,.051f),At(cx,.799f,.051f),.061f,16);
                Rod(Dark,At(cx,.799f,.051f),At(cx,.823f,.051f),.062f,16);
                Rod(Al,At(cx,.922f,.048f),At(cx,.845f,.048f),.012f,8);
                Box(Rubber,At(cx,.736f,.122f),V(.022f,.12f,.033f));
                Box(j>0?0x70eac2:White,At(cx,.982f,.075f),V(.041f,.029f,.015f));
            }
        }
    }

    void CabinSeat(float x,float z,float w,bool premium)
    {
        const int frame=0x646f7c, cloth=0x203248;
        Quaternion lean=Quaternion.Euler(-8,0,0);
        Box(frame,V(x,-.291f,z-.038f),V(.054f,.37f,.125f));
        Box(frame,V(x,-.452f,z),V(.069f,.049f,.405f));
        // Superelliptic upholstery sections. Duplicate equatorial rings
        // preserve the crown and side bolsters without tessellating flat faces.
        void Cushion(int c,Vector3 origin,Vector3 half,Quaternion q)
        {
            Grid(c,12,6,(u,v)=>{
                float angle=u*Tau;
                float cx=Mathf.Cos(angle),cy=Mathf.Sin(angle);
                float d=2*v-1;
                float scale=Mathf.Pow(Mathf.Max(0,1-d*d*d*d),.22f);
                float depth=Mathf.Sign(d)*Mathf.Sqrt(Mathf.Abs(d));
                float ax=Mathf.Sign(cx)*Mathf.Pow(Mathf.Abs(cx),.35f);
                float ay=Mathf.Sign(cy)*Mathf.Pow(Mathf.Abs(cy),.35f);
                return origin+q*V(half.x*ax*scale,half.y*ay*scale,half.z*depth);
            });
        }
        Cushion(cloth,V(x,-.057f,z),V(w*.5f,.23f,.057f),Quaternion.Euler(90,0,0));
        Cushion(cloth,V(x,.328f,z-.224f),V(w*.5f,.403f,.055f),lean);
        Cushion(premium?0x735345:0x3b5269,V(x,.599f,z-.206f),V(w*.44f,.115f,.057f),lean);
        Box(0x3b5269,V(x,.62f,z-.304f),V(w*.68f,.083f,.013f),lean);
        if(z>16)return;
        // Tray, rotary catch and literature pocket on the aft face.
        Box(0x9ba6b0,V(x,.347f,z-.285f),V(w*.89f,.299f,.022f),lean);
        Box(0xe1e5e6,V(x,.348f,z-.304f),V(w*.83f,.273f,.018f),lean);
        Box(frame,V(x,.494f,z-.337f),V(.078f,.03f,.022f),lean);
        Rod(0x9ba6b0,V(x,.494f,z-.341f),V(x,.494f,z-.356f),.012f,6);
        for(int side=-1;side<=1;side+=2)
        {
            float pivot=x+side*w*.396f;
            Box(frame,V(pivot,.181f,z-.278f),V(.015f,.082f,.026f),lean);
            Box(0xc8d4da,V(pivot,.215f,z-.293f),V(.036f,.022f,.018f),lean);
        }
        Box(0xd8cec2,V(x,.106f,z-.255f),V(.166f,.14f,.019f),lean);
        Box(0x3b5269,V(x,.129f,z-.281f),V(w*.8f,.014f,.023f),lean);
        Box(0x172436,V(x,.05f,z-.266f),V(w*.81f,.163f,.029f),lean);
    }

}
