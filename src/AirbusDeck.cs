using UnityEngine;

// Coordinates below are relative to the deck parent. Keep pivots and
// click regions in this frame, including the sidestick disconnect buttons.
internal sealed partial class Jet
{
    const int BusBlue=0x627d97,BusFrame=0x405b74,BusTrim=0x92a7b9,BusLight=0xb7cbdb;
    const int BusAmber=0xf1b45e,BusRed=0xa73428,BusPad=0x435e73;
    const float BusTilt=62,BusMcdZ=17.935f,BusMcdY=-.044f;
    bool twinRmp=>shortBus||classic;
    internal bool enhancedDeck=>ceo||a319n;
    // Keep the map rack and speaker clear of the outboard display controls.
    Vector3 BusReturn(int s)=>V((a319n?1.023f:.966f)*s,.12f,17.941f);
    readonly Transform[] sideControllers=new Transform[2];
    Transform busThrust,busFlaps,busSpeedBrake,busGear,busParking,busMasters;

    void AirbusDeck()
    {
        Begin(enhancedDeck?CeoType+" flight deck":acf?"A321 instrument panel":"A320 instrument panel",cabin,Vector3.zero);
        Box(0x34424d,V(0,-.51f,17.33f),V(1.974f,.06f,2.258f));
        Box(BusFrame,V(0,.036f,18.196f),V(1.846f,.751f,.075f));
        Box(BusBlue,V(0,.113f,18.161f),V(1.91f,.556f,.051f));
        Box(Bakelite,V(0,.383f,18.141f),V(1.784f,.111f,.124f));
        Box(0x2d3842,V(0,.448f,18.126f),V(1.791f,.028f,.133f));
        Rod(Rubber,V(-.913f,.45f,18.06f),V(.913f,.45f,18.06f),.015f,16);
        for(int s=-1;s<=1;s+=2)
        {
            float x=s*.53f;
            // Curved kick panel seals the gap under the side equipment rack.
            Grid(BusFrame,8,1,(u,v)=>V(s*(.796f+.056f*u*u),-.486f+.44f*v,17.72f+.472f*u),s<0);
            Box(BusFrame,V(s*.875f,-.258f,17.99f),V(.143f,.479f,.398f));
            // Hood returns lead down to the outboard map lockers.
            Box(BusFrame,BusReturn(s),V(.191f,.543f,.377f),Quaternion.Euler(0,-16*s,0));
            Box(Dark,V(.917f*s,.369f,18.037f),V(.132f,.081f,.197f),Quaternion.Euler(0,-17*s,-21*s));
            Box(BusBlue,V(1.008f*s,-.158f,17.317f),V(.405f,.631f,1.041f));
            Box(BusTrim,V(1.008f*s,.161f,17.317f),V(.409f,.027f,1.051f));
            Box(BusFrame,V(1.008f*s,.176f,17.143f),V(.272f,.009f,.462f));
            Box(Guard,V(1.008f*s,.181f,17.143f),V(.239f,.006f,.393f));
            for(int j=0;j<2;j++)
            {
                float sx=(j==0?.662f:.363f)*s;
                BusDisplay(sx,.161f,.279f,.24f);
                if(enhancedDeck)continue;
                Box(BusFrame,V(sx,-.005f,18.118f),V(.257f,.066f,.031f));
                for(int k=-1;k<=1;k++)
                {
                    float knob=sx+k*.081f;
                    Dial(knob,-.011f,18.101f,.012f,BusLight);
                    Legend(k<0?"PFD":k==0?"ND":"BRT",V(knob,.017f,18.099f),.0063f);
                }
            }
            if(enhancedDeck)CeoTableSlot(s);
            else{
                // Recessed retractable work table below the instrument display.
                Box(Guard,V(x,-.07f,18.12f),V(.515f,.043f,.057f));
                Box(BusTrim,V(x,-.067f,18.073f),V(.486f,.023f,.102f));
                Box(BusFrame,V(x,-.069f,18.018f),V(.48f,.029f,.015f));
                Box(Bakelite,V(x,-.068f,18.009f),V(.134f,.016f,.007f));
                Legend("PULL",V(x,-.068f,18.004f),.008f);
            }
            BusSeat(s);
            BusMCDU(s);
        }
        if(enhancedDeck)CeoCentrePanel();else NeoCentrePanel();
        BusFCU();
        BusPedestal();
        BusCanopy();
        BusDetailPass();
        AddScreens(cabin);
        BusMovingParts();
        Flush();
    }

    void NeoCentrePanel()
    {
        BusDisplay(0,.162f,.249f,.24f);
        // The lower ECAM sits on the inclined centre console between the
        // MCDUs. Its bezel, buttons and display share the same transform.
        var ecamTilt=Quaternion.Euler(BusTilt,0,0);
        Box(BusFrame,BusFms(0,0,0,0),V(.183f,.325f,.056f),ecamTilt);
        Box(Plate,BusFms(0,0,.065f,.028f),V(.172f,.177f,.012f),ecamTilt);
        for(int j=0;j<12;j++){
            float x=(j%4-1.5f)*.041f,y=-.047f-.033f*(j/4);
            Box(Bakelite,BusFms(0,x,y,.031f),V(.038f,.026f,.015f),ecamTilt);
            Legend(new[]{"ENG","BLEED","PRESS","ELEC","HYD","FUEL","APU","COND","DOOR","WHEEL","F CTL","STS"}[j],
                BusFms(0,x,y,.04f),.0061f,Letter,BusTilt);
        }
        Box(Guard,V(-.173f,.23f,18.101f),V(.08f,.097f,.028f));
        Legend("ISIS",V(-.173f,.294f,18.103f),.008f);
        Dial(-.173f,.152f,18.126f,.018f,BusLight);
        Legend("BRK FAN",V(.17f,.292f,18.111f),.008f);
        Legend("LDG GEAR",V(.17f,.222f,18.111f),.008f);
        for(int i=-1;i<=1;i++)
        {
            var at=V(.17f+.023f*i,i==0?.272f:.245f,18.118f);
            Box(Bakelite,at,V(.022f,.018f,.026f));
        }
        Box(Dark,V(.17f,.134f,18.11f),V(.024f,.134f,.057f));
        Legend("UP",V(.196f,.184f,18.109f),.009f);
        Legend("DN",V(.196f,.09f,18.109f),.009f);
        Legend("AUTO BRK",V(.171f,.045f,18.115f),.007f);
        for(int i=-1;i<=1;i++)
        {
            var at=V(.171f+.024f*i,.023f,18.115f);
            Box(Guard,at,V(.022f,.032f,.032f));
            Legend(i<0?"LO":i==0?"MED":"MAX",at+V(0,0,-.017f),.005f);
        }
    }

    void BusDisplay(float x,float y,float w,float h)
    {
        Box(BusFrame,V(x,y,18.127f),V(w+.011f,h+.011f,.049f));
        Box(Bakelite,V(x,y,18.102f),V(w,h,.021f));
        Box(Guard,V(x,y,18.091f),V(w-.014f,h-.016f,.009f));
        for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2)
            Fastener(V(x+(w*.5f-.008f)*i,y+(h*.5f-.008f)*j,18.091f),.0032f);
    }

    void BusSeat(int s)
    {
        float x=.53f*s;
        // Telescopic seat base, paired tracks, bolstered cushion and harness slots.
        for(int j=-1;j<=1;j+=2)
        {
            float r=x+j*.151f;
            Box(Steel,V(r,-.46f,17.307f),V(.041f,.036f,.797f));
            Box(Guard,V(r,-.442f,17.307f),V(.014f,.006f,.742f));
            Box(BusTrim,V(r,-.377f,17.367f),V(.048f,.122f,.365f));
            var pedal=V(x+j*.099f,-.291f,18.008f);
            Box(Plate,pedal,V(.148f,.133f,.048f),Quaternion.Euler(-19,0,0));
            Rod(Steel,pedal+V(0,0,.012f),pedal+V(0,-.15f,.14f),.023f);
            for(int i=-2;i<=2;i++)
                Box(Chrome,pedal+V(0,.022f*i,-.029f-.0075f*i),V(.132f,.005f,.007f));
        }
        Box(BusBlue,V(x,-.201f,17.356f),V(.385f,.254f,.428f));
        Box(BusFrame,V(x,-.105f,17.391f),V(.461f,.045f,.489f));
        var tilt=Quaternion.Euler(-7,0,0);
        Upholstery(BusPad,V(x,-.047f,17.397f),Quaternion.Euler(-90,0,0),.47f,.494f,.099f,.057f,.008f);
        Upholstery(BusFrame,V(x,.33f,17.122f),tilt,.475f,.838f,.071f,.066f,0,.104f);
        Upholstery(BusPad,V(x,.316f,17.179f),tilt,.445f,.698f,.105f,.061f,.015f,.08f);
        Upholstery(0x69859c,V(x,.712f,17.159f),tilt,.306f,.189f,.128f,.05f,.008f);
        for(int a=-1;a<=1;a+=2)
        {
            Box(Bakelite,V(x+a*.117f,.614f,17.194f),V(.068f,.028f,.032f));
            Box(Steel,V(x+a*.25f,.111f,17.24f),V(.033f,.255f,.061f));
            // Stow the inner armrest clear of the aft radar panel.
            var arm=V(x+a*.251f,.208f,17.215f);
            var fold=Quaternion.Euler(twinRmp&&a==-s?-78:0,0,0);
            Box(BusFrame,arm+fold*V(0,0,.172f),V(.063f,.055f,.367f),fold);
            Upholstery(BusPad,arm+fold*V(0,.035f,.172f),fold*Quaternion.Euler(-90,0,0),.075f,.373f,.036f,.024f,.002f);
            if(twinRmp){
                Rod(Trim,arm-V(.035f,0,0),arm+V(.035f,0,0),.023f,16);
                Rod(Guard,arm+V(.035f*a,0,0),arm+V(.038f*a,0,0),.017f,14);
                Rod(Chrome,arm+V(.038f*a,0,0),arm+V(.04f*a,0,0),.006f,8);
            }
        }
    }

    static Vector3 BusFCUPoint(float x,float y,float z)=>V(x,y-.099f,z+.1f);
    void BusFCU()
    {
        Box(BusBlue,BusFCUPoint(0,.466f,17.984f),V(.67f,.113f,.044f));
        float[] sites={-.251f,-.13f,.13f,.254f};
        string[] legends={"SPD / MACH","HDG / TRK","ALT","V/S"};
        for(int i=0;i<4;i++)
        {
            float x=sites[i];
            Box(Guard,BusFCUPoint(x,.493f,17.959f),V(.1f,.033f,.01f));
            Legend(legends[i],BusFCUPoint(x,.517f,17.96f),.0082f);
            Dial(x,.34f,18.06f,.018f,i==2?Chrome:Knob);
            for(int j=-3;j<=3;j++){
                float a=j*.48f;
                Box(Letter,BusFCUPoint(x+.024f*Mathf.Sin(a),.439f+.024f*Mathf.Cos(a),17.959f),
                    V(.0014f,.004f,.001f),Quaternion.Euler(0,0,-a*Mathf.Rad2Deg));
            }
        }
        Hot(Command.Speed,"FCU selected speed",BusFCUPoint(-.251f,.459f,17.948f),V(.105f,.105f,.05f));
        Hot(Command.Heading,"FCU heading",BusFCUPoint(-.13f,.459f,17.948f),V(.105f,.105f,.05f));
        Hot(Command.Altitude,"FCU altitude",BusFCUPoint(.13f,.459f,17.948f),V(.105f,.105f,.05f));
        Hot(Command.Panel,"Flight controls",BusFCUPoint(.254f,.454f,17.948f),V(.104f,.105f,.05f));
        for(int s=-1;s<=1;s+=2)
        {
            var a=BusFCUPoint(s*.028f,.467f,17.952f);
            Box(Guard,a,V(.046f,.037f,.018f));
            Legend(s<0?"AP1":"DISC",a+V(0,-.004f,-.01f),.008f);
            Hot(s<0?Command.AP:Command.Disconnect,s<0?"Autopilot hold / release":"Disconnect autopilot",a,V(.046f,.048f,.041f));
            Box(BusFrame,BusFCUPoint(s*.46f,.466f,17.99f),V(.24f,.11f,.048f));
            for(int k=0;k<3;k++)
            {
                float xx=s*(.385f+k*.075f);
                Dial(xx,.352f,18.064f,.016f,k==2?BusLight:Knob);
                Legend(k==0?"RANGE":k==1?"MODE":"QNH",BusFCUPoint(xx,.482f,17.964f),.007f);
            }
            for(int k=0;k<5;k++){
                var b=BusFCUPoint((.376f+.042f*k)*s,.506f,17.961f);
                Box(Guard,b,V(.036f,.017f,.016f));
                Legend(new[]{"CSTR","WPT","VOR","NDB","ARPT"}[k],b-V(0,0,.009f),.0058f);
            }
            var alert=BusFCUPoint(.657f*s,.465f,17.984f);
            for(int j=-1;j<=1;j+=2)
                Box(Guard,alert+V(.027f*j*s,0,0),V(.053f,.044f,.034f));
            var menu=BusFCUPoint(.768f*s,.46f,17.986f);
            Box(BusFrame,menu,V(.097f,.062f,.042f));
            Legend("GUIDE",menu-V(0,0,.023f),.01f);
            Hot(Command.Guide,"Aircraft tutorial",menu,V(.106f,.076f,.062f));
        }
        Legend("LOC     APPR",BusFCUPoint(0,.424f,17.96f),.007f);
        Legend(enhancedDeck?CeoType:acf?"A321NEO":"A320NEO",BusFCUPoint(0,.51f,17.96f),.009f);
    }

    // Set the early MCDUs slightly forward of the middle ECAM keypad.
    // Their bottom key row must clear the raised twin RMP housings.
    Vector3 BusFms(int s,float x,float y,float d)=>
        V(.204f*s,enhancedDeck?-.122f:BusMcdY,twinRmp&&s!=0?17.98f:BusMcdZ)+Quaternion.Euler(BusTilt,0,0)*V(x,y,-d);
    void BusMCDU(int s)
    {
        var tilt=Quaternion.Euler(BusTilt,0,0);
        Vector3 At(float x,float y,float d)=>BusFms(s,x,y,d);
        Box(BusBlue,At(0,0,0),V(.217f,.325f,.053f),tilt);
        Box(Guard,At(0,.086f,.028f),V(.151f,.113f,.014f),tilt);
        for(int i=0;i<6;i++)for(int d=-1;d<=1;d+=2)
            Box(Bakelite,At(.089f*d,.129f-i*.017f,.032f),V(.016f,.011f,.012f),tilt);
        string[] fn={"DIR","PROG","PERF","INIT","DATA","F-PLN","RAD","FUEL","SEC","MENU"};
        for(int i=0;i<10;i++){
            float x=(i%5-2)*.038f,y=.009f-(i/5)*.024f;
            Box(Plate,At(x,y,.033f),V(.035f,.02f,.012f),tilt);
            Legend(fn[i],At(x,y,.04f),.0056f,Letter,BusTilt);
        }
        string alphabetKeys="ABCDEFGHIJKLMNOPQRSTUVWXYZ /.-";
        for(int j=0;j<6;j++)for(int k=0;k<5;k++){
            float x=.006f+.02f*k,y=twinRmp?-.033f-.018f*j:-.039f-.021f*j;
            Box(Guard,At(x,y,.033f),V(.017f,twinRmp?.015f:.017f,.014f),tilt);
            Legend(alphabetKeys[j*5+k].ToString(),At(x,y,.041f),.0085f,Letter,BusTilt);
        }
        for(int i=0;i<12;i++){
            float x=-.086f+.024f*(i%3),y=twinRmp?-.055f-.023f*(i/3):-.064f-.026f*(i/3);
            Rod(Bakelite,At(x,y,.028f),At(x,y,.04f),.0107f,10);
            Legend("123456789.0+"[i].ToString(),At(x,y,.041f),.008f,Letter,BusTilt);
        }
        for(int a=-1;a<=1;a+=2)for(int b=-1;b<=1;b+=2)
            Fastener(At(.102f*a,.155f*b,.027f),.003f,BusTilt);
        Hot(Command.Send,"MCDU | Request clearance",At(0,.081f,.039f),V(.19f,.075f,.108f));
    }

    const float BusSelectorZ=17.275f,BusThrustZ=17.609f,BusMasterZ=17.435f;
    static Vector3 BusRadioCenter(int s)=>V(.188f*s,.047f,17.639f);
    void BusPedestal()
    {
        Box(BusFrame,V(0,-.291f,17.52f),V(.49f,.366f,.571f));
        Box(BusBlue,V(0,-.036f,twinRmp?17.392f:17.403f),V(.495f,.158f,twinRmp?.775f:.797f));
        Box(BusFrame,V(0,.044f,BusThrustZ),V(.217f,.014f,.257f));
        Box(BusFrame,V(0,.046f,BusMasterZ),V(.201f,.011f,.143f));
        for(int s=-1;s<=1;s+=2){
            BusQuadrant(s);
            if(twinRmp)A319RadioPanel(s);else BusRadioPanel(s);
            var master=V(.059f*s,.052f,BusMasterZ);
            Rod(Chrome,master,master+V(0,.003f,0),.021f,12);
            Rod(Guard,master+V(0,.003f,0),master+V(0,.009f,0),.017f,12);
            Legend("ON",master+V(0,.001f,.037f),.0065f,Letter,90);
            Legend("OFF",master+V(0,.001f,-.035f),.0065f,Letter,90);
            Box(Guard,master+V(0,.002f,-.053f),V(.036f,.006f,.022f));
            Box(Plate,master+V(0,.0055f,-.053f),V(.03f,.002f,.016f));

            // The speedbrake and flap gates lie aft of the engine masters.
            var gate=V(.18f*s,.047f,BusSelectorZ);
            Box(BusFrame,gate,V(.118f,.007f,.211f));
            Box(Guard,gate+V(0,.004f,0),V(.025f,.006f,.155f));
            for(int k=-1;k<=1;k+=2)
                Box(Trim,gate+V(k*.015f,.004f,0),V(.003f,.005f,.156f));
            string[] marks=s>0?new[]{"0","1","2","3","FULL"}:new[]{"RET","","1/2","","FULL"};
            for(int j=0;j<5;j++){
                float z=.11f*Mathf.Sin((36-18*j)*Mathf.Deg2Rad);
                Box(Letter,gate+V(.022f*s,.0046f,z),V(.01f,.001f,.002f));
                if(marks[j].Length>0)Legend(marks[j],gate+V(.04f*s,.0048f,z),.007f,Letter,90);
            }
            Legend(s>0?"FLAPS":"SPEED BRK",gate+V(0,.005f,.09f),.008f,Letter,90);
            Fastener(gate+V(-s*.05f,.004f,-.096f),.0037f,90);
            Fastener(master+V(.033f*s,0,.062f),.0036f,90);
        }
        Rod(Dark,V(0,.05f,BusMasterZ),V(0,.065f,BusMasterZ),.022f,16);
        Box(Knob,V(0,.074f,BusMasterZ),V(.018f,.022f,.038f));
        Box(Plate,V(0,.086f,BusMasterZ+.008f),V(.003f,.002f,.015f));
        Legend("NORM",V(0,.053f,BusMasterZ+.038f),.007f,Letter,90);
        Legend("CRANK      IGN",V(0,.053f,BusMasterZ-.022f),.006f,Letter,90);
        Hot(Command.Engine,"Engine masters",V(0,.084f,BusMasterZ),V(.171f,.086f,.083f));
        Box(Guard,V(0,.046f,17.249f),V(.136f,.015f,.135f));
        Legend("PARK BRK",V(0,.055f,17.295f),.009f,Letter,90);
        Hot(Command.Brake,"Parking brake",V(0,.096f,17.248f),V(.116f,.084f,.09f));
        if(twinRmp)A319AftConsole();
        for(int j=-1;j<=1;j+=2){
            Legend(j<0?"OFF":"ON",V(j*.048f,.056f,17.202f),.008f,Letter,90);
            if(twinRmp)continue;
            Box(BusFrame,V(j*.119f,.046f,17.09f),V(.213f,.013f,.134f));
            for(int i=-2;i<=2;i++){
                var a=V(j*.119f+i*.037f,.055f,17.109f);
                Rod(Guard,a,a+V(0,.019f,0),.013f,10);
                Legend(new[]{"VHF","INT","PA","NAV","ADF"}[i+2],a-V(0,0,.037f),.007f,Letter,90);
            }
        }
    }

    void BusCanopy()
    {
        // Three sloped-system bays with boxed pushbuttons, fire guards and
        // rotary knobs. Utility lever positions share the existing animation.
        Box(Guard,V(0,1.192f,17.19f),V(.751f,.076f,1.189f));
        for(int s=-1;s<=1;s+=2){
            Box(BusBlue,V(.391f*s,1.187f,17.18f),V(.039f,.089f,1.221f));
            Rod(Guard,V(.418f*s,1.141f,17.566f),V(.418f*s,1.141f,17.719f),.01f);
            for(int a=-1;a<=1;a+=2)
                Rod(Guard,V(.418f*s,1.141f,17.593f+.126f*a),V(.389f*s,1.169f,17.593f+.126f*a),.009f);
        }
        string[] systems={"ADIRS","FIRE","RCDR","FLT CTL","HYD","FLT CTL","EVAC","FUEL","CARGO",
            "EMER ELEC","ELEC","VENT","GPWS","AIR COND","ENG","SIGNS","ANTI ICE","APU"};
        for(int r=0;r<6;r++)for(int j=-1;j<=1;j++)
        {
            int i=r*3+j+1;
            var p=RoofPoint(j*.256f,16.68f+r*.157f);
            float w=j==0?.311f:.193f;
            if(a318&&i==14){A318EnginePanel(p);continue;}
            Box(BusBlue,p+V(0,.009f,0),V(w,.018f,.151f));
            Legend(systems[i],p-V(0,.001f,.058f),.009f,Letter,-90);
            for(int a=-1;a<=1;a+=2)
                Fastener(p+V(a*(w*.5f-.01f),-.001f,.059f*a),.0034f,-90);
            int n=j==0?5:3;
            if(i==1||i==0||i==13)n=3;
            for(int k=0;k<n;k++)
            {
                var t=p+V((k-(n-1)*.5f)*(w-.014f)/n,0,.006f);
                if(i==1){
                    Box(Guard,t-V(0,.005f,0),V(.07f,.011f,.07f));
                    Box(BusRed,t-V(0,.015f,0),V(.054f,.018f,.052f));
                    Legend(k==1?"APU":k==0?"ENG 1":"ENG 2",t-V(0,.025f,0),.008f,Letter,-90);
                }
                else if(i==0||i==13)CeilingDial(t,false);
                else{
                    for(int a=-1;a<=1;a+=2){
                        var b=t+V(0,-.006f,.026f*a);
                        Box(Bakelite,b,V(.036f,.014f,.036f));
                        Box(Plate,b-V(0,.008f,0),V(.031f,.006f,.029f));
                        Legend(a>0?"OFF":"FAULT",b-V(0,.012f,0),.0051f,a>0?BusTrim:0xb49668,-90);
                    }
                }
            }
        }
        string[] labels={"LAND","CABIN","TAXI","DOORS","BEACON","ENGINE","NAV"};
        Command[] actions={Command.Landing,Command.Lights,Command.Taxi,Command.Door,Command.Beacon,Command.Engine,Command.Navigation};
        Box(BusBlue,RoofPoint(0,17.703f,-.009f),V(.755f,.018f,.142f));
        for(int i=0;i<7;i++){
            var p=RoofPoint((i-3)*.108f,17.703f);
            Legend(labels[i],p+V(0,-.001f,-.05f),.008f,Letter,-90);
            Rod(Bakelite,p,p-V(0,.008f,0),.017f,12);
            Legend("ON",p+V(0,-.001f,.044f),.0065f,Letter,-90);
            Hot(actions[i],labels[i],p-V(0,.024f,0),V(.085f,.069f,.11f));
        }
    }

    void BusMovingParts()
    {
        OverheadMotion(cabin);
        if(twinRmp)A319Dials();
        if(classic)ClassicDimmerKnobs();
        for(int s=-1;s<=1;s+=2)
        {
            if(enhancedDeck)CeoSideMechanisms(s);
            var axis=V(.932f*s,.189f,17.617f);
            Begin("Sidestick surround",cabin,Vector3.zero);
            Box(BusFrame,axis-V(0,.012f,0),V(.195f,.026f,.23f));
            Grid(Rubber,28,28,(u,v)=>{
                float a=Tau*u,rad=.071f-.03f*v+.0043f*Mathf.Cos(4*Tau*v);
                return axis+V(Mathf.Cos(a)*rad,.059f*v,Mathf.Sin(a)*rad*.94f);
            },true);
            for(int i=-1;i<=1;i+=2)for(int k=-1;k<=1;k+=2)
                Rod(Steel,axis+V(i*.077f,.002f,k*.094f),axis+V(i*.077f,.007f,k*.094f),.0057f,8);
            var stick=Begin(s<0?"Captain sidestick":"First officer sidestick",cabin,axis);
            sideControllers[s<0?0:1]=stick;
            var grip=axis+V(-.016f*s,.181f,-.009f);
            // Narrow waist, forward trigger, thumb rest and palm swell.
            Grid(Bakelite,28,32,(u,v)=>{
                float a=Tau*u,bend=Mathf.Sin(v*Mathf.PI);
                float ribs=.0023f*Mathf.Cos(v*Tau*6)*Mathf.Max(0,Mathf.Sin(a))*bend;
                float rad=.024f+.012f*bend+.008f*Mathf.Pow(v,5)+ribs;
                return axis+V(-s*.016f*v+rad*Mathf.Cos(a),.025f+.158f*v,
                    -.009f*v-.013f*bend+rad*Mathf.Sin(a)*.948f);
            },true);
            Ball(Guard,grip,V(.043f,.034f,.04f),20);
            Ball(Bakelite,grip+V(-s*.019f,-.013f,-.006f),V(.037f,.023f,.038f),16);
            var trigger=grip+V(0,-.027f,.027f);
            Box(Dark,trigger,V(.037f,.044f,.017f),Quaternion.Euler(-22,0,0));
            for(int n=0;n<3;n++)
                Rod(Guard,trigger+V(-.014f,-.005f+n*.008f,.009f),trigger+V(.014f,-.005f+n*.008f,.009f),.002f,8);
            var takeover=grip+V(-.024f*s,.011f,-.027f);
            Rod(Guard,takeover,takeover+V(-.009f*s,.006f,-.014f),.018f,24);
            Rod(BusRed,takeover,takeover+V(-.011f*s,.008f,-.018f),.014f,28);
            Ball(BusRed,takeover+V(-.011f*s,.008f,-.018f),V(.012f,.012f,.009f),14);
            Hot(Command.Disconnect,"Sidestick | AP disconnect",takeover,V(.081f,.068f,.069f),stick);
        }
        var masterPivot=V(0,.056f,BusMasterZ);
        busMasters=Begin("Engine master switches",cabin,masterPivot);
        for(int s=-1;s<=1;s+=2){
            var p=masterPivot+V(.059f*s,0,0);
            Rod(Chrome,p,p+V(0,.031f,0),.008f,10);
            Rod(Trim,p+V(0,.021f,0),p+V(0,.033f,0),.012f,10);
            Box(Bakelite,p+V(0,.041f,0),V(.038f,.027f,.026f));
            Box(Plate,p+V(0,.055f,0),V(.033f,.003f,.022f));
            Legend(s<0?"ENG 1":"ENG 2",p+V(0,.057f,0),.0068f,Letter,90);
        }
        var pivot=V(0,.046f,BusThrustZ);
        busThrust=Begin("Thrust levers",cabin,pivot);
        for(int s=-1;s<=1;s+=2){
            var h=pivot+V(.038f*s,.143f,0);
            // Black lifting handles and pivot pins ride with each thrust
            // lever. The red disconnect cap stays on the outboard end.
            Box(Bakelite,h-V(0,.062f,0),V(.028f,.128f,.037f));
            Rod(Guard,h-V(.034f*s,0,0),h+V(.039f*s,0,0),.027f,20);
            for(int i=-1;i<=1;i+=2){
                var rim=h+V(.031f*i,0,0);
                Rod(Bakelite,rim,rim+V(.003f*i,0,0),.028f,18);
            }
            Rod(Plate,h+V(.039f*s,0,0),h+V(.042f*s,0,0),.019f,14);
            Rod(BusRed,h+V(.042f*s,0,0),h+V(.047f*s,0,0),.013f,14);
            var hinge=h-V(0,.041f,.003f);
            Rod(Trim,hinge-V(.017f,0,0),hinge+V(.017f,0,0),.007f,10);
            Box(Guard,h+V(0,-.011f,.027f),V(.031f,.077f,.012f),Quaternion.Euler(27,0,0));
            Box(Bakelite,h+V(0,.023f,.045f),V(.059f,.018f,.024f),Quaternion.Euler(18,0,0));
        }
       var flap=V(.18f,.047f,BusSelectorZ);
        busFlaps=Begin("Airbus flap selector",cabin,flap);
        Rod(Chrome,flap,flap+V(0,.109f,0),.009f);
        Box(Bakelite,flap+V(0,.11f,0),V(.064f,.031f,.044f));
        Box(White,flap+V(0,.127f,0),V(.034f,.004f,.029f));
        Hot(Command.FlapDown,"Extend flaps",flap+V(0,.101f,-.034f),V(.077f,.085f,.065f),busFlaps);
        Hot(Command.FlapUp,"Retract flaps",flap+V(0,.101f,.034f),V(.077f,.085f,.065f),busFlaps);
        var brake=V(-.18f,.047f,BusSelectorZ);
        busSpeedBrake=Begin("Airbus speed brake",cabin,brake);
        Rod(Chrome,brake,brake+V(0,.11f,0),.009f);
        Rod(Bakelite,brake+V(-.031f,.113f,0),brake+V(.031f,.113f,0),.021f,14);
        Hot(Command.Spoilers,"Speed brake",brake+V(0,.108f,0),V(.079f,.076f,.075f),busSpeedBrake);
        var gear=enhancedDeck?CeoGear:V(.17f,.135f,18.093f);
        busGear=Begin("Airbus landing gear",cabin,gear);
        var hub=gear-V(0,0,enhancedDeck?.05f:.074f);
        var halfWidth=V(enhancedDeck?.014f:.018f,0,0);
        Rod(Al,gear,hub-V(0,0,.002f),.009f);
        Rod(Rubber,hub-halfWidth,hub+halfWidth,enhancedDeck?.016f:.02f,18);
        Hot(Command.Gear,"Landing gear",enhancedDeck?hub:gear-V(0,0,.07f),V(.071f,.071f,.065f),busGear);
        var parking=V(0,.056f,17.249f);
        busParking=Begin("Airbus parking brake",cabin,parking);
        Rod(Chrome,parking,parking+V(0,.042f,0),.012f);
        Box(Guard,parking+V(0,.05f,0),V(.087f,.026f,.029f));
        Legend("PARK",parking+V(0,.064f,0),.009f,Letter,90);
    }

    // One pilot input stream is available. Display it at the captain's
    // independent stick, leaving the other spring-centred until selected.
    internal int AirbusPilotSide=0;
    void AirbusMotion(float roll,float pitch,float throttle,float brake,float flaps,float gear,float dt)
    {
        if(!busThrust||!busThrust.gameObject.activeInHierarchy)return;
        if(enhancedDeck){ceoRoll=roll;ceoPitch=pitch;CeoSideMotion(dt);}
        for(int i=0;i<2;i++)
            sideControllers[i].localRotation=i==AirbusPilotSide?
                Quaternion.Euler(-16*Mathf.Clamp(pitch,-1,1),0,-20*Mathf.Clamp(roll,-1,1)):Quaternion.identity;
        busThrust.localRotation=Quaternion.Euler(Mathf.Lerp(-32,36,throttle),0,0);
        busSpeedBrake.localRotation=Quaternion.Euler(Mathf.Lerp(36,-36,brake),0,0);
        busFlaps.localRotation=Quaternion.Euler(Mathf.Lerp(36,-36,flaps),0,0);
        busGear.localRotation=Quaternion.Euler(Mathf.Lerp(39,-39,gear),0,0);
        busMasters.localRotation=Quaternion.Euler(enginesOn?22:-22,0,0);
        busParking.localRotation=Quaternion.Euler(0,parked?90:0,0);
    }

    // Reuse the existing unlit atlas and its 5 Hz update. Both navigation
    // displays use one range source. The old inboard display region is now
    // two different ECAM pages, never a duplicated engine image.
    void AirbusScreens(System.Action<Vector3,float,float,int,int,int,int,float> screen)
    {
        if(a319n)Neo19PrimaryScreens(screen);
        for(int s=-1;s<=1;s+=2){
            if(!a319n){
                screen(V(s*.662f,.161f,18.085f),.249f,.211f,s<0?0:960,0,320,240,0);
                screen(V(s*.363f,.161f,18.085f),.249f,.211f,640,0,320,240,0);
            }
            screen(BusFms(s,0,.086f,.036f),.141f,.102f,440,242,156,78,BusTilt);
            if(!twinRmp)screen(BusRadioCenter(s)+V(0,.014f,.076f),.102f,.031f,679,244,165,36,90);
            screen(BusFCUPoint(.63f*s,.465f,17.966f),.047f,.036f,862,244,89,60,0);
            screen(BusFCUPoint(.684f*s,.465f,17.966f),.047f,.036f,962,244,89,60,0);
        }
        if(enhancedDeck)CeoScreenLayout(screen);
        else{
            screen(V(0,.162f,18.085f),.219f,.211f,320,0,160,160,0);
            screen(BusFms(0,0,.065f,.036f),.158f,.158f,480,0,160,160,BusTilt);
            screen(V(-.173f,.23f,18.085f),.071f,.078f,96,72,128,123,0);
            for(int j=-1;j<=1;j++)screen(V(.17f+.023f*j,j==0?.272f:.245f,18.104f),.02f,.014f,607,245,60,27,0);
        }
        float[] fcux={-.251f,-.13f,.13f,.254f};
        for(int j=0;j<4;j++)
            screen(BusFCUPoint(fcux[j],.493f,17.952f),.094f,.026f,84*(j+1),243,84,30,0);
        screen(BusFCUPoint(-.028f,.477f,17.942f),.029f,.004f,1062,244,35,10,0);
    }

    internal float equivalentKnots;
    void AirbusInstruments(float n1,bool ap,float vs)
    {
        Fill(320,0,320,240,Cb);
        Fill(440,242,156,78,Cb);
        Word(447,305,enhancedDeck?CeoType+"   ATC":acf?"A321NEO    ATC":"A320NEO    ATC",Cw,2);
        // Preserve the actual tuned frequency in the radio region and copy
        // its numeric field to the MCDUs in the shared raster.
        Word(447,283,twinRmp&&transmitTwo?"VHF 2":"VHF 1",Cc,2);
        for(int j=0;j<10;j++)for(int i=0;i<66;i++)
            ink[(j+283)*W+501+i]=ink[(j*2+255)*W+685+2*i];
        Word(447,264,"REQUEST",Cg,2);
        Word(447,248,"CLEARANCE",Cg,2);
        Fill(336,243,84,30,Cb);
        int v=Mathf.Clamp(Mathf.RoundToInt(vs*196.85f),-9999,9999);
        Word(340,250,v.ToString("0000"),Ca,3);
        // Detent 1 can keep the slats out with the trailing edge clean.
        // Read physical travel so an auto-retraction never shows a false stop.
        int slot=FlapSelector<0?Mathf.Clamp(Mathf.RoundToInt(indicatedFlaps*4),0,4):FlapSelector;
        bool one=(acf||enhancedDeck)&&slot==1;
        bool transit=Mathf.Abs(indicatedFlaps-.25f*slot)>.001f||
            one&&acfCleanOne>.001f&&acfCleanOne<.999f;
        string setting=transit?"TRANS":one&&acfCleanOne<=.001f?"1+F":JetModel.AirbusPositions[slot];
        for(int s=0;s<2;s++){
            Fill(s*960+107,216,213,24,Cb);
            Word(s*960+112,218,ap?"HDG  ALT  AP1":"MANUAL",Cg,2);
        }
        // Share the same air-relative measurement as the slat-only logic.
        string eas=JetModel.HasSlatsOnly(type)?Mathf.RoundToInt(equivalentKnots).ToString("000"):null;
        if(eas!=null)Word(649,199,"EAS "+eas+" KT",Cc,2);
        if(enhancedDeck)CeoReadouts(n1,ap,setting);
        else{
            for(int s=0;s<2;s++){
                int x=360+80*s;
                Word(x-9,143,"N1",Cw,2);
                Arc(x,100,30,-.55f,Mathf.PI+.55f,Cw);
                float a=Mathf.Lerp(Mathf.PI+.54f,-.54f,n1);
                Trace(x,100,x+29*Mathf.Cos(a),100+29*Mathf.Sin(a),Cg);
                Word(x-12,74,Mathf.RoundToInt(n1*100).ToString("00"),Cg,2);
            }
            if(acf){
                Word(488,5,"EAS KT",Cw,2);
                Word(555,5,eas,Cg,2);
            }
            Word(330,50,enginesOn?"ENG RUN":"ENG OFF",enginesOn?Cg:Ca,2);
            Word(330,32,indicatedSpoilers>.03f?"SPEED BRK":"SPLR STOW",indicatedSpoilers>.03f?Ca:Cg,2);
            Word(330,13,parked?"PARK BRK":ap?"AP 1":"MANUAL",parked?Ca:Cw,2);
            Word(514,141,"F/CTL",Cw,2);
            Trace(496,132,623,132,Cc);
            // Gear, flaps, speed brakes and door state come from the same
            // controller telemetry as the moving geometry.
            bool travel=indicatedGear>.001f&&indicatedGear<.999f;
            Word(488,113,"GEAR",Cw,2);
            Word(555,113,travel?"TRANS":indicatedGear>.5f?"DOWN":"UP",travel?Ca:Cg,2);
            Word(488,91,"FLAPS",Cw,2);
            Word(555,91,setting,transit?Cc:Cg,2);
            Word(488,69,"SPLR",Cw,2);
            Word(555,69,Mathf.RoundToInt(100*indicatedSpoilers)+" PCT",Cg,2);
            Word(488,47,"DOOR",Cw,2);
            Word(555,47,indicatedDoor>.01f?"OPEN":"CLOSED",indicatedDoor>.01f?Ca:Cg,2);
            Word(488,23,lampsOn?"CABIN LIGHTS ON":"CABIN LIGHTS OFF",Cc,2);
        }
        Fill(962,244,89,60,caution=="STALL"?0xc52a22:0x471d1a);
        Word(971,279,"MASTER",Cw,3);
        Word(982,253,"WARN",Cw,3);
    }
}
