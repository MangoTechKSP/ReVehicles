using UnityEngine;

internal sealed partial class Jet
{
    // Add fittings to the existing deck batch. All measurements are in the
    // deck frame, before the airframe's station and floor corrections.
    void BusDetailPass()
    {
        BusRoofFittings();
        BusFCUFittings();
        for(int s=-1;s<=1;s+=2)
        {
            // Connect the main shroud to the lower windshield gasket.
            Grid(Guard,20,10,(u,v)=>V(s*.947f*u,
                .456f+.036f*v+.014f*Mathf.Sin(v*Mathf.PI)-.008f*u,
                Mathf.Lerp(18.137f,18.621f-.418f*u,v)),s>0);
            BusSideConsole(s);
            BusFootwell(s);
        }
    }

    void BusRoofFittings()
    {
        // Narrow bus lines and boxed group identifiers on the overhead.
        // The current pushbuttons and seven moving switch handles stay clear.
        string[] tags={
            "IR1 IR3 IR2","ENG1 APU ENG2","GND CVR TEST",
            "ELAC1 SEC1 FAC1","GREEN ELEC PTU ELEC YELLOW","ELAC2 SEC2 FAC2",
            "CMD HORN CAPT","L1 L2 XFEED R1 R2","FWD TEST AFT",
            "GEN TEST RAT","GEN1 BAT1 BUS BAT2 GEN2","BLOW EXTR FAN",
            "TERR SYS FLAP","CKPT FWD AFT","MAN1 N1 MAN2",
            "BELTS EXIT PED","WING ENG1 PROBE ENG2 HEAT","MASTER START TEST"};
        for(int r=0;r<6;r++)for(int j=-1;j<=1;j++)
        {
            int i=r*3+j+1;
            var p=RoofPoint(j*.256f,16.68f+r*.157f);
            float w=j==0?.311f:.193f;
            string[] names=tags[i].Split(' ');
            int n=names.Length;
            float dx=(w-.014f)/n;
            for(int side=-1;side<=1;side+=2)
            {
                Fastener(p+V(-side*(w*.5f-.01f),-.0008f,side*.059f),.0033f,-90);
                Box(BusTrim,p+V(side*(w*.25f+.016f),-.00065f,-.058f),V(w*.5f-.071f,.001f,.0013f));
            }
            bool bus=j==0 && (r==1||r==2||r==3);
            if(bus)
            {
                Box(BusLight,p+V(0,-.0008f,.006f),V(dx*4,.0011f,.0019f));
                for(int k=-2;k<=2;k++)
                    Box(BusLight,p+V(k*dx,-.0009f,.006f),V(.0019f,.0012f,.019f));
            }
            for(int k=0;k<n;k++)
            {
                var t=p+V((k-(n-1)*.5f)*dx,0,.006f);
                if(i==1)
                {
                    // Recessed fire handles with hinged guards and finger lips.
                    for(int a=-1;a<=1;a+=2)
                    {
                        Box(Guard,t+V(a*.033f,-.019f,0),V(.005f,.026f,.067f));
                        Box(BusRed,t+V(a*.03f,-.031f,0),V(.006f,.006f,.064f));
                    }
                    Rod(Chrome,t+V(-.036f,-.023f,.032f),t+V(.036f,-.023f,.032f),.004f,8);
                    Box(BusRed,t+V(0,-.031f,-.031f),V(.061f,.005f,.007f));
                    Legend("PUSH",t+V(0,-.025f,-.015f),.0056f,Letter,-90);
                    Legend("AGENT",t+V(0,-.001f,.052f),.0059f,Letter,-90);
                    continue;
                }
                Legend(names[k],t+V(0,-.0013f,.055f),.0062f,Letter,-90);
                if(i==0||i==13)
                {
                    Legend(i==0?"NAV":"AUTO",t+V(0,-.001f,-.033f),.0056f,Letter,-90);
                    for(int a=-1;a<=1;a+=2)
                        Legend(i==0?(a<0?"OFF":"ATT"):(a<0?"C":"H"),
                            t+V(.024f*a,-.001f,-.019f),.0048f,Letter,-90);
                }
                else
                {
                    for(int a=-1;a<=1;a+=2){
                        // Thin lamp divider and inset upper lens, both below
                        // the existing silk-screen rather than over its letters.
                        var b=t+V(0,-.0176f,.026f*a);
                        Box(Guard,b+V(0,0,.008f),V(.029f,.001f,.0019f));
                        Box(a<0?Steel:BusTrim,b+V(0,0,-.011f),V(.018f,.001f,.0014f));
                    }
                    if((i==9&&k==2)||(i==6&&k==0)||(i==8&&k!=1))
                    {
                        var b=t-V(0,0,.026f);
                        for(int a=-1;a<=1;a+=2)
                            Box(BusRed,b+V(.021f*a,-.012f,0),V(.004f,.024f,.043f));
                        Rod(BusRed,b+V(-.023f,-.023f,-.02f),b+V(.023f,-.023f,-.02f),.003f,8);
                    }
                }
            }
        }
        // The installation leaves a dedicated 91 mm rail between the
        // anti-ice panel and forward utilities for the light selectors.
        string[] utility={"OVHD INT LT","DOME","ANN LT","STROBE","NOSE","WIPER"};
        for(int i=0;i<6;i++)
        {
            var p=RoofPoint((i-2.5f)*.12f,17.586f);
            Box(BusFrame,p+V(0,.006f,0),V(.117f,.012f,.083f));
            Legend(utility[i],p+V(0,-.001f,-.029f),.0066f,Letter,-90);
            var v=p+V(0,0,.007f);
            if(i==0||i==5)CeilingDial(v,false);
            else ToggleHead(v);
            Legend(i==5?"SLOW":i==0?"BRT":"ON",v+V(.036f,-.001f,.012f),.0053f,Letter,-90);
            Legend(i==0?"DIM":"OFF",v+V(-.034f,-.001f,.012f),.0053f,Letter,-90);
        }
        for(int i=0;i<7;i++)
        {
            var p=RoofPoint((i-3)*.108f,17.703f);
            Rod(Chrome,p-V(0,.007f,0),p-V(0,.009f,0),.012f,10);
            Legend("OFF",p+V(0,-.001f,-.03f),.006f,Letter,-90);
            if(i<6)Box(BusFrame,p+V(.054f,-.0009f,0),V(.0014f,.0013f,.116f));
            if(i==3||i==5)
                for(int k=-1;k<=1;k+=2)
                    Box(Guard,p+V(k*.023f,-.013f,0),V(.0035f,.026f,.059f));
        }
    }

    void BusFCUFittings()
    {
        // Knurling runs along the existing knob skirts. The front index
        // lines and numeric displays belong to the shared FCU model.
        void Knurl(float x,float y,float z,float radius,int count)
        {
            for(int k=0;k<count;k++)
            {
                float a=k*Tau/count;
                Box(k%2==0?BusLight:Trim,V(x+radius*Mathf.Sin(a),y+radius*Mathf.Cos(a),z),
                    V(.0023f,.0016f,.014f),Quaternion.Euler(0,0,-a*Mathf.Rad2Deg));
            }
        }
        foreach(float x in new[]{-.251f,-.13f,.13f,.254f})
        {
            Knurl(x,.34f,18.041f,.0181f,14);
            for(int a=-1;a<=1;a+=2)
                Box(BusFrame,V(x+.051f*a,.394f,18.058f),V(.002f,.036f,.009f));
        }
        for(int s=-1;s<=1;s+=2)
        {
            // EFIS filter key witness marks and the five range detents.
            for(int i=0;i<5;i++)
                Box(BusTrim,V(s*(.376f+.042f*i),.412f,18.0525f),V(.017f,.0014f,.0011f));
            for(int k=0;k<3;k++)
            {
                float xx=s*(.385f+k*.075f);
                Knurl(xx,.352f,18.045f,.0162f,12);
                for(int i=-2;i<=2;i++)
                {
                    float a=i*.69f;
                    Box(Letter,V(xx+.0227f*Mathf.Sin(a),.352f+.0227f*Mathf.Cos(a),18.0648f),
                        V(.0013f,.0036f,.001f),Quaternion.Euler(0,0,-a*Mathf.Rad2Deg));
                }
                Legend(k==0?"10 - 320":k==1?"ARC":"BARO",V(xx,.321f,18.064f),.0057f);
            }
            for(int i=-1;i<=1;i+=2)
            {
                Fastener(V(.322f*s,.366f+i*.045f,18.061f),.004f);
                Fastener(V(.571f*s,.366f+i*.044f,18.065f),.0039f);
                Box(Bakelite,V(.657f*s,.366f+i*.024f,18.073f),V(.116f,.006f,.017f));
            }
            // Anti-glare shroud: cover joints, demister slots, retaining
            // screws and the end grip. Highest point remains below 470 mm.
            Box(Plate,V(.335f*s,.4627f,18.132f),V(.0025f,.0012f,.112f));
            for(int i=0;i<4;i++)Fastener(V((.078f+i*.219f)*s,.462f,18.088f),.0048f,90);
            for(int i=0;i<17;i++)
            {
                float xx=(.39f+.023f*i)*s;
                Box(Guard,V(xx,.463f,18.157f),V(.012f,.0015f,.036f),Quaternion.Euler(0,15*s,0));
            }
            Rod(Plate,V(.82f*s,.45f,18.06f),V(.833f*s,.45f,18.06f),.016f,14);
            for(int k=0;k<3;k++)
                Box(BusTrim,V((.845f+.013f*k)*s,.429f,18.077f),V(.008f,.006f,.021f));
            // Backlit legends occupy the spare spaces next to selector knobs.
            Legend(s<0?"MACH":"ALT",V(.303f*s,.366f,18.061f),.0062f);
            Legend(s<0?"PUSH":"PULL",V(.303f*s,.352f,18.061f),.0062f);
            Box(Plate,V(.192f*s,.34f,18.057f),V(.033f,.029f,.012f));
            Legend(s<0?"SPD":"MTRS",V(.192f*s,.34f,18.05f),.0059f);
        }
    }

    void BusSideConsole(int s)
    {
        // Quick-donning mask box sits on the paired side-console plates.
        // The two leaves meet around the red squeeze tabs of the regulator.
        Vector3 At(float x,float y,float z)=>V((1.008f+x)*s,.184f+y,17.143f+z);
        for(int a=-1;a<=1;a+=2)
        {
            Box(Plate,At(.054f*a,.004f,0),V(.105f,.009f,.358f));
            Rod(Trim,At(.107f*a,.009f,-.119f),At(.107f*a,.009f,.119f),.004f,10);
            for(int k=-1;k<=1;k+=2)
            {
                Fastener(At(.096f*a,.009f,.162f*k),.0044f,90);
                Box(Steel,At(.107f*a,.01f,.1f*k),V(.015f,.009f,.034f));
            }
        }
        Box(Guard,At(0,.012f,.014f),V(.134f,.01f,.128f));
        Rod(Trim,At(0,.015f,.014f),At(0,.023f,.014f),.047f,18);
        Rod(Rubber,At(0,.022f,.014f),At(0,.032f,.014f),.037f,18);
        for(int a=-1;a<=1;a+=2)
        {
            Box(BusRed,At(a*.038f,.038f,.014f),V(.014f,.042f,.068f),Quaternion.Euler(0,0,-a*s*12));
            for(int i=-2;i<=2;i++)
                Box(0x752a27,At(a*.041f,.059f,.014f+i*.01f),V(.01f,.002f,.003f));
        }
        Rod(Chrome,At(0,.031f,.014f),At(0,.036f,.014f),.019f,12);
        Legend("OXYGEN",At(0,.01f,.139f),.012f,Letter,90);
        Legend("MASK",At(0,.01f,.111f),.009f,Letter,90);
        Box(Dark,At(0,.012f,-.114f),V(.164f,.008f,.069f));
        Legend("TEST RESET",At(0,.017f,-.098f),.008f,Letter,90);
        Box(BusTrim,At(0,.024f,-.128f),V(.091f,.015f,.019f));
        var stick=V(.932f*s,.19f,17.617f);
        for(int i=-1;i<=1;i+=2)for(int k=-1;k<=1;k+=2)
            Fastener(stick+V(i*.084f,0,k*.1f),.0043f,90);
        // Bracket on the side-light rail. The cradle is deliberately open
        // so its rails, clips, and the view through the window remain visible.
        var anchor=V(s*1.156f,.185f,17.456f);
        Box(BusFrame,anchor,V(.09f,.023f,.144f));
        for(int a=-1;a<=1;a+=2)Fastener(anchor+V(0,.012f,.056f*a),.0055f,90);
        var knee=V(1.159f*s,.36f,17.444f);
        Rod(Bakelite,anchor,knee,.018f,12);
        var socket=V(1.121f*s,.473f,17.465f);
        Rod(Guard,knee,socket,.015f,12);
        Rod(Steel,knee-V(0,0,.027f),knee+V(0,0,.027f),.024f,12);
        Ball(Bakelite,socket,V(.031f,.031f,.031f),12);
        var q=Quaternion.Euler(17,75*s,0);
        Vector3 P(float u,float v,float d)=>socket+q*V(u,v,-d);
        Box(Guard,P(0,0,.032f),V(.075f,.065f,.018f),q);
        for(int a=-1;a<=1;a+=2)
        {
            Box(Plate,P(.048f*a,0,.041f),V(.014f,.169f,.016f),q);
            Box(Bakelite,P(0,.086f*a,.044f),V(.219f,.017f,.021f),q);
            for(int k=-1;k<=1;k+=2)
            {
                Box(Guard,P(.093f*k,.083f*a,.059f),V(.031f,.02f,.018f),q);
                Box(Steel,P(.093f*k,.077f*a,.07f),V(.031f,.022f,.006f),q);
            }
        }
        Rod(Trim,P(-.014f,0,.043f),P(-.014f,0,.05f),.006f,8);
        Rod(Trim,P(.014f,0,.043f),P(.014f,0,.05f),.006f,8);
        // Recessed outboard return: map light, dimmer and chart clip.
        var wall=Quaternion.Euler(0,-16*s,0);
        Vector3 Wp(float x,float y,float d)=>V(.966f*s,.12f,17.941f)+wall*V(x,y,-.1885f-d);
        Box(BusTrim,Wp(0,.139f,.003f),V(.161f,.18f,.01f),wall);
        Box(BusFrame,Wp(0,.139f,.01f),V(.147f,.163f,.007f),wall);
        Legend("MAP LT",Wp(0,.194f,.015f),.009f,Letter,0,-16*s);
        Rod(Guard,Wp(0,.137f,.013f),Wp(0,.137f,.027f),.038f,20);
        Rod(Knob,Wp(0,.137f,.026f),Wp(0,.137f,.049f),.023f,16);
        Box(Plate,Wp(0,.149f,.05f),V(.003f,.019f,.002f),wall);
        Legend("OFF    BRT",Wp(0,.082f,.015f),.008f,Letter,0,-16*s);
        for(int j=-1;j<=1;j+=2)
            Rod(Chrome,Wp(j*.063f,.208f,.013f),Wp(j*.063f,.208f,.016f),.004f,8);
    }

    void BusFootwell(int side)
    {
        float x=.53f*side;
        var tilt=Quaternion.Euler(-19,0,0);
        for(int j=-1;j<=1;j+=2)
        {
            var p=V(x+j*.099f,-.291f,18.008f);
            Vector3 At(float a,float b,float c)=>p+tilt*V(a,b,c);
            for(int s=-1;s<=1;s+=2)
            {
                Box(Bakelite,At(s*.071f,0,-.024f),V(.008f,.135f,.021f),tilt);
                Rod(Chrome,At(s*.075f,-.047f,0),At(s*.083f,-.047f,0),.011f,10);
                Rod(Plate,At(s*.08f,-.047f,0),p+V(s*.046f,-.15f,.124f),.009f,8);
            }
            Box(BusTrim,At(0,-.066f,-.034f),V(.152f,.012f,.052f),tilt);
            Box(Dark,p+V(0,-.185f,-.095f),V(.183f,.007f,.316f));
            for(int i=-2;i<=2;i++)
                Box(Steel,p+V(.03f*i,-.18f,-.099f),V(.007f,.003f,.277f));
        }
        Box(BusFrame,V(x,-.164f,18.12f),V(.177f,.086f,.036f));
        Rod(Bakelite,V(x,-.158f,18.104f),V(x,-.158f,18.073f),.021f,14);
        Box(Guard,V(x,-.158f,18.067f),V(.095f,.019f,.017f));
        Legend("PEDALS",V(x,-.129f,18.1f),.008f);
    }
}
