using UnityEngine;

// The CEO installations share a centre stack and ECAM control panel.
internal sealed partial class Jet
{
    string CeoType=>xlr?"A321-253NY":a319n?"A319-151N":acf?"A321-251NX":neoSystems?"A320-251N":
        classic?"A321-231":a318?"A318-112":a319?"A319-112":"A320-214";
    string CeoEngineType=>xlr?"LEAP-1A33X":a319n?"LEAP-1A24":acf?"LEAP-1A32":neoSystems?"LEAP-1A26":
        classic?"V2533-A5":a318?"CFM56-5B9/P":a319?"CFM56-5B6":"CFM56-5B4";
    const float CeoUpper=.221f,CeoLower=.053f,CeoDisplayZ=18.058f;
    static Vector3 CeoClock=>V(.167f,.178f,18.082f);
    static Vector3 CeoGear=>V(.144f,.083f,18.093f);
    static Vector3 CeoLamp(int j)=>V(.168f+.024f*j,.273f,18.104f);
    Vector3 CeoEcpKey(int j)=>BusFms(0,(j%6-2.5f)*.027f,.022f-(j/6)*.034f,.042f);

    void CeoCentrePanel()
    {
        foreach(float y in new[]{CeoUpper,CeoLower}){
            // The deep centre stack projects ahead of the two pilot panels.
            // Keep its lower edge clear of both MCDUs from the design eyes.
            Box(BusFrame,V(0,y,18.101f),V(.213f,.167f,.079f));
            Box(Bakelite,V(0,y,18.065f),V(.193f,.157f,.01f));
            Box(Guard,V(0,y,18.061f),V(.175f,.144f,.004f));
            for(int s=-1;s<=1;s+=2){
                Box(BusTrim,V(.099f*s,y,18.061f),V(.004f,.111f,.005f));
                Box(Plate,V(.098f*s,y-.053f,18.058f),V(.01f,.017f,.009f));
                Fastener(V(.091f*s,y+.071f,18.059f),.003f);
            }
        }
        // Raised separator rail, display latch and bezel shoulders.
        Box(BusFrame,V(0,.1375f,18.062f),V(.215f,.013f,.012f));
        Box(BusTrim,V(0,.138f,18.054f),V(.193f,.004f,.004f));
        for(int s=-1;s<=1;s+=2){
            Box(BusFrame,V(.162f*s,.135f,18.126f),V(.102f,.346f,.037f));
            for(int j=-1;j<=1;j+=2)Fastener(V(.204f*s,.132f+.162f*j,18.106f),.003f);
        }
        if(neoSystems)Neo19Centre();
        else if(classic)ClassicCentre();
        else if(a318)A318Centre();
        else if(a319)A319Standby();
        else{
            // ISIS and its caged barometric selector. The fitted blank below it
            // is removable on airframes with optional standby navigation gear.
            Box(Plate,V(-.162f,.206f,18.095f),V(.092f,.109f,.032f));
            Box(Guard,V(-.162f,.207f,18.078f),V(.08f,.083f,.007f));
            for(int i=0;i<3;i++)
                Box(Trim,V(-.204f,.183f+.023f*i,18.074f),V(.007f,.014f,.011f));
            Dial(-.131f,.164f,18.077f,.007f,Knob);
            Legend("STD",V(-.17f,.161f,18.077f),.0058f);
            Box(BusBlue,V(-.162f,.079f,18.101f),V(.085f,.107f,.016f));
            for(int i=-1;i<=1;i+=2)Fastener(V(-.162f+.035f*i,.079f+.045f*i,18.092f),.003f);
            Box(Bakelite,V(-.162f,.284f,18.103f),V(.092f,.037f,.008f));
            Legend(CeoType,V(-.162f,.291f,18.098f),.0095f);
            Legend(CeoEngineType,V(-.162f,.276f,18.098f),.0074f);
        }

        // Gear lights in one row, the auto-brake keys, and the elapsed-time
        // display. The lower lever and its live hit target share CeoGear.
        Legend("LDG GEAR",V(.168f,.294f,18.106f),.0067f);
        for(int j=-1;j<=1;j++){
            Box(Bakelite,CeoLamp(j)+V(0,0,.007f),V(.023f,.019f,.012f));
            var brake=V(.167f+.026f*j,.23f,18.1f);
            Box(Guard,brake,V(.023f,.026f,.017f));
            Box(Plate,brake-V(0,.005f,.009f),V(.02f,.012f,.003f));
            Legend(j<0?"LO":j==0?"MED":"MAX",brake-V(0,.005f,.011f),.0052f);
        }
        Legend("AUTO BRK",V(.167f,.253f,18.106f),.0067f);
        var clock=CeoClock;
        Box(BusTrim,clock+V(0,0,.016f),V(.089f,.072f,.029f));
        Box(Guard,clock+V(0,0,.003f),V(.071f,.064f,.005f));
        for(int j=-1;j<=1;j+=2){
            Rod(Plate,clock+V(.038f*j,.016f,.003f),clock+V(.038f*j,.016f,-.007f),.005f,8);
            Rod(Knob,clock+V(.038f*j,-.017f,.003f),clock+V(.038f*j,-.017f,-.008f),.005f,8);
        }
        Hot(Command.Chrono,"Chronometer | start / stop / reset",clock,V(.088f,.066f,.023f));
        Box(Guard,CeoGear+V(0,0,.008f),V(.022f,.107f,.019f));
        Legend("UP",CeoGear+V(.017f,.045f,0),.006f);
        Legend("DN",CeoGear+V(.017f,-.045f,0),.006f);
        var gauge=V(.186f,.081f,18.105f);
        Rod(BusTrim,gauge,gauge-V(0,0,.011f),.028f,18);
        Rod(Guard,gauge-V(0,0,.011f),gauge-V(0,0,.016f),.024f,20);
        Legend("BRAKES",gauge-V(0,.035f,.002f),.0058f);
        CeoEcamControls();
    }

    void CeoEcamControls()
    {
        var q=Quaternion.Euler(BusTilt,0,0);
        Vector3 At(float x,float y,float d)=>BusFms(0,x,y,d);
        Box(BusFrame,At(0,0,0),V(.184f,.319f,.056f),q);
        Box(BusBlue,At(0,.022f,.028f),V(.18f,.239f,.008f),q);
        Box(Plate,At(0,.086f,.033f),V(.178f,.002f,.003f),q);
        Box(Plate,At(0,-.094f,.033f),V(.179f,.002f,.003f),q);
        string[] lights={"FLOOD","PED","INTEG","FLOOR"};
        if(neoSystems)Neo19Switching();
        else for(int j=0;j<4;j++){
            float x=(j-1.5f)*.041f;
            Rod(Plate,At(x,.113f,.032f),At(x,.113f,.036f),.014f,12);
            Rod(Knob,At(x,.113f,.036f),At(x,.113f,.055f),.011f,10);
            Box(Plate,At(x,.117f,.0555f),V(.0017f,.011f,.001f),q);
            Legend(lights[j],At(x,.135f,.033f),.0053f,Letter,BusTilt);
        }
        for(int j=-1;j<=1;j+=2){
            Rod(Plate,At(.069f*j,.061f,.032f),At(.069f*j,.061f,.037f),.012f,10);
            if(!classic)Rod(Knob,At(.069f*j,.061f,.037f),At(.069f*j,.061f,.052f),.009f,10);
            Legend(j<0?"UPPER":"LOWER",At(.069f*j,.078f,.033f),.0052f,Letter,BusTilt);
            Box(j<0?Guard:BusRed,At(.027f*j,.061f,.036f),V(.041f,.022f,.009f),q);
            Legend(j<0?"TO CONFIG":"EMER CANC",At(.027f*j,.061f,.0415f),.0046f,Letter,BusTilt);
        }
        if(classic)ClassicEcp();
        string[] keyNames={"ENG","BLEED","PRESS","ELEC","HYD","FUEL",
                           "APU","COND","DOOR","WHEEL","F CTL","ALL"};
        for(int i=0;i<keyNames.Length;i++){
            var key=CeoEcpKey(i);
            Box(Plate,key+q*V(0,0,.006f),V(.026f,.024f,.009f),q);
            Box(Bakelite,key+q*V(0,0,.002f),V(.024f,.022f,.004f),q);
            Legend(keyNames[i],key+q*V(0,-.002f,-.0008f),.0048f,Letter,BusTilt);
            if(i==0||i==8||i==9||i==10||(xlr&&i==5)){
                var action=i==0?Command.EcamEng:i==5?Command.XlrFuelPage:
                    i==8?Command.EcamDoor:i==9?Command.EcamWheel:Command.EcamFlight;
                Hot(action,"ECAM | "+keyNames[i],key,V(.023f,.011f,.018f));
            }
        }
        for(int i=0;i<4;i++){
            var p=At((i-1.5f)*.039f,-.053f,.042f);
            Box(Bakelite,p+q*V(0,0,.005f),V(.032f,.022f,.01f),q);
            Legend(i==1?"STS":i==2?"RCL":"CLR",p-q*V(0,.002f,.0007f),.0059f,Letter,BusTilt);
            if(i==1)Hot(Command.EcamStatus,"ECAM | STATUS",p,V(.031f,.011f,.018f));
        }
        for(int j=-1;j<=1;j+=2)for(int i=-1;i<=1;i+=2)
            Fastener(At(.084f*j,.02f+.11f*i,.032f),.0031f,BusTilt);
        Box(Guard,At(0,-.125f,.029f),V(.148f,.036f,.005f),q);
        Legend(CeoType+"   "+CeoEngineType,At(0,-.125f,.0325f),.0067f,Letter,BusTilt);
    }

    readonly Transform[] ceoTables=new Transform[2],ceoTillers=new Transform[2];
    readonly bool[] ceoTableOpen=new bool[2];
    readonly float[] ceoTravel=new float[2];
    static Vector3 CeoTablePoint(int s)=>V(.53f*s,-.004f,18.056f);
    static Vector3 CeoTillerPoint(int s)=>V(1.119f*s,.199f,17.576f);

    void CeoTableSlot(int s)
    {
        var p=CeoTablePoint(s);
        Box(BusFrame,p+V(0,0,.069f),V(.492f,.061f,.032f));
        Box(Guard,p+V(0,0,.045f),V(.452f,.038f,.021f));
        for(int i=-1;i<=1;i+=2){
            Fastener(p+V(.233f*i,.016f,.052f),.0038f);
            Box(Trim,p+V(.213f*i,0,.038f),V(.012f,.035f,.009f));
        }
        // Two dual-concentric brightness controls at the outer return.
        if(neoSystems){Neo19TransferPanel(s);return;}
        var knobs=V(.838f*s,.225f,18.114f);
        Box(BusFrame,knobs,V(.061f,.126f,.041f));
        for(int i=-1;i<=1;i+=2){
            float y=knobs.y+i*.03f;
            Dial(knobs.x,y,18.092f,.012f,Knob);
            Legend(i>0?"PFD":"ND",V(knobs.x,y+.021f,18.091f),.0062f);
        }
    }

    void CeoChartClip(int s)
    {
        // Spring-loaded chart clip on the side sill, clear of stick travel.
        var p=V(1.104f*s,.179f,17.41f);
        Box(BusFrame,p,V(.186f,.008f,.121f));
        Box(Plate,p+V(0,.005f,0),V(.17f,.004f,.104f));
        Rod(Chrome,p+V(-.064f,.013f,.034f),p+V(.064f,.013f,.034f),.004f,8);
        for(int i=-1;i<=1;i+=2)
            Box(Trim,p+V(.059f*i,.011f,.031f),V(.012f,.01f,.022f));
        var wheel=CeoTillerPoint(s);
        Rod(BusFrame,wheel-V(0,.026f,0),wheel-V(0,.012f,0),.074f,22);
        Rod(Guard,wheel-V(0,.012f,0),wheel,.066f,22);
        Legend("N/W STRG",wheel+V(0,-.023f,.085f),.009f,Letter,90);
    }

    void CeoSideMechanisms(int s)
    {
        int index=s<0?0:1;
        var p=CeoTablePoint(s);
        ceoTables[index]=Begin(s<0?"Captain sliding table":"First officer sliding table",cabin,p);
        Box(BusFrame,p+V(0,0,.189f),V(.391f,.019f,.367f));
        Box(BusTrim,p+V(0,.01f,.178f),V(.378f,.004f,.338f));
        Box(Plate,p+V(0,.0125f,.178f),V(.354f,.002f,.322f));
        Box(BusFrame,p,V(.4f,.029f,.024f));
        Box(Guard,p-V(0,0,.013f),V(.138f,.023f,.009f));
        Rod(Trim,p+V(-.072f,.004f,-.019f),p+V(.072f,.004f,-.019f),.004f,8);
        Legend("PULL",p-V(0,.004f,.018f),.007f);
        for(int j=-1;j<=1;j+=2){
            Rod(Chrome,p+V(.182f*j,-.011f,.016f),p+V(.182f*j,-.011f,.366f),.005f,8);
            Fastener(p+V(.181f*j,0,-.012f),.0038f);
        }
        Hot(s<0?Command.TableLeft:Command.TableRight,s<0?"Captain table | slide":"First officer table | slide",
            p-V(0,0,.009f),V(.369f,.039f,.034f),ceoTables[index]);

        var wheel=CeoTillerPoint(s);
        ceoTillers[index]=Begin("Steering tiller",cabin,wheel);
        Rod(Plate,wheel,wheel+V(0,.034f,0),.023f,14);
        Rod(Bakelite,wheel+V(0,.034f,0),wheel+V(0,.05f,0),.027f,14);
        Rod(Trim,wheel+V(0,.05f,0),wheel+V(0,.054f,0),.014f,10);
        for(int j=-1;j<=1;j+=2){
            var end=wheel+V(j*.053f,.048f,-.018f);
            Rod(Guard,wheel+V(0,.04f,0),end,.013f,10);
            Rod(Guard,end,end+V(j*.007f,.006f,-.029f),.014f,10);
        }
    }

    void CeoSideMotion(float dt)
    {
        // The visual tillers mirror the physical nose axle, including the
        // return to centre after the wheel loses runway contact.
        float steer=axles[1]?Mathf.DeltaAngle(0,axles[1].localEulerAngles.y):0;
        for(int i=0;i<2;i++){
            float t=Mathf.MoveTowards(ceoTravel[i],ceoTableOpen[i]?1:0,Mathf.Max(0,dt)*1.9f);
            if(t!=ceoTravel[i]){
                ceoTravel[i]=t;
                ceoTables[i].localPosition=CeoTablePoint(i==0?-1:1)-Vector3.forward*(.327f*Mathf.SmoothStep(0,1,t));
            }
            ceoTillers[i].localRotation=Quaternion.Euler(0,steer,0);
        }
    }
}
