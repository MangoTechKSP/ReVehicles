using UnityEngine;
using System.Collections.Generic;

internal sealed partial class Jet
{
    // Preserve the forward end of each pedestal and the CDU mounting.
    // On the decks with an aft-opening door, the old common plinth
    // continued through the closed leaf. Stop under the radio shelf.
    void PedestalBase(float forward)
    {
        bool tight=passage.Direction<0;
        float rear=tight?17.212f:16.951f;
        float y=vintage?-.222f:-.195f,h=vintage?.516f:.57f;
        Box(0x343942,V(0,y,(forward+rear)*.5f),V(.416f,h,forward-rear));
        if(!tight)return;
        Box(Slate,V(0,y,rear-.004f),V(.394f,h-.027f,.008f));
        Box(Guard,V(0,y-.052f,rear-.01f),V(.29f,.135f,.005f));
        for(int j=0;j<6;j++)
            Box(Dark,V(0,y-.1f+j*.019f,rear-.013f),V(.261f,.009f,.002f));
        Box(Al,V(0,-.428f,rear-.009f),V(.383f,.062f,.003f));
        for(int s=-1;s<=1;s+=2)
            for(int j=-1;j<=1;j+=2){
                var p=V(.175f*s,y+j*(h*.5f-.055f),rear-.008f);
                Rod(Steel,p,p-Vector3.forward*.003f,.006f,8);
            }
    }

    internal enum Command { Gear, Fuel757L, Fuel757R, Strobe757, Inspect757, JumboFuel1, JumboFuel2, JumboFuel3, JumboFuel4, FlapDown, FlapUp, Spoilers, Engine, Door, RadioDown, RadioUp, Send, Panel, Lights, Brake, AP, Speed, Altitude, Heading, Guide, Disconnect, Landing, Taxi, Beacon, Navigation,
        EcamEng, EcamDoor, EcamWheel, EcamFlight, EcamStatus, Chrono, TableLeft, TableRight,
        NgEng, NgSys, NgClockLeft, NgClockRight, NgSwap, NgTuneLeft, NgTuneRight,
        Rmp1Mhz, Rmp1Khz, Rmp1Swap, Rmp1Tx, Rmp2Mhz, Rmp2Khz, Rmp2Swap, Rmp2Tx,
        WxPower, WxTilt, PanelDim, ErChecklistLeft, ErChecklistRight, ErVisorLeft, ErVisorRight,
        EcamToConfig, EcamAll, EcamUpper, EcamLower,
        ClAdiL, ClAdiR, ClHsiL, ClHsiR, ClMapL, ClMapR,
        FourFuel, FourReset, FourN1L, FourN1R,
        FiveMapL, FiveMapR, FiveChartL, FiveChartR, FiveTest,
        SixMainL, SixMainR, SixLowerL, SixLowerR, SixCardL, SixCardR,
        OriginalReverse, OriginalBugL, OriginalBugR, OriginalTest, SteepApproach,
        Neo19TransferL, Neo19TransferR, Neo19EcamTransfer, XlrFuelPage, Hud789L, Hud789R, HudDim789, HudManual789, HudSimple789, HudDirector789, Efis789Key, Efis789Dial, NoseCPrev, NoseCNext, ReheatC1, ReheatC2, ReheatC3, ReheatC4, TrimCForward, TrimCAuto, TrimCAft, ConcordeInstrumentDim, ConcordeFlood, ConcordeService, ConcordeAfcs, ConcordeWarningReset, MasterAcknowledge388, Key388, Panel388, Rotary388, Service388, Page388, Mode388, HoldGroundSpeed, HoldHeading, HoldAltitude,
        Key333, Dial333, Line333, Mode333, Service333, Key777, Line777, Mode777, Dial777, Service777, DragColumn, DragThrottle, MaxFuel, MaxTrim, ConcordeTrim, ConcordeTest, ThrustRelease, NeutralC, GearTestC, LampC, MaxMode, YokeTrim, YokeRelease, Stab777, Thrust789, Tune789, Memory789, Turnoff789, Logo789, Roof737 }
    internal struct Switch
    {
        internal Command action;
        internal string name;
        internal int channel;
        internal Vector3 center, half, shift, pivot;
        internal Transform moving;
        internal Vector3 Center=>shift+(moving ? moving.localPosition+moving.localRotation*(center-pivot) : center);
    }
    internal readonly List<Switch> switches=new List<Switch>();
    readonly Transform[] yokes=new Transform[2];
    Transform quadrant,flapLever,brakeLever,gearLever;
    const int Slate=0x4e5966, Trim=0x7c858c, Bakelite=0x191d23, Knob=0xd6d3bd, Annun=0x70eac2;
    void Hot(Command action,string name,Vector3 p,Vector3 size,Transform moving=null,int channel=0)
    {
        switches.Add(new Switch{action=action,name=name,center=p,half=size*.5f,moving=moving,shift=DeckOffset,
            pivot=moving?moving.localPosition:Vector3.zero,channel=channel});
    }
    void ThrottleGrip(Transform node,Vector3 center,Vector3 size)
    {
        Hot(Command.DragThrottle,"Thrust levers | Drag along the track or vertically",center,size,node);
    }
    void FlightGrip(Transform node,Vector3 center,Vector3 size,int side)
    {
        Hot(Command.DragColumn,"Drag to fly | Pull down to pitch up",center,size,node,side<0?0:1);
    }
    // Columns drive pitch around the floor pin. Handwheels turn around the
    // moving hub. Both are deck children so moving switch pivots stay valid.
    readonly Transform[] columns737=new Transform[2];
    Transform[] twinWheels;
    Transform TwinWheel(int hand,Transform deck,Vector3 grip,string name)
    {
        if(twinWheels==null)twinWheels=new Transform[2];
        var node=twinWheels[hand<0?0:1]=Begin(name+" handwheel "+hand,deck,grip);
        // The exposed cap sits aft of the column pivot.
        var face=concorde?V(0,0,-.027f):V(0,.017f,-.025f);
        FlightGrip(node,grip+face,V(.268f,b777?.111f:.093f,.071f),hand);
        return node;
    }
    void TwinColumnPose(Transform[] shafts,Vector3 arm,float pitch,float roll)
    {
        if(twinWheels==null)return;
        var rake=Quaternion.Euler(pitch,0,0);
        var turn=rake*Quaternion.Euler(0,0,roll);
        for(int i=0;i<2;i++){
            if(!shafts[i]||!twinWheels[i])continue;
            shafts[i].localRotation=rake;
            twinWheels[i].localPosition=shafts[i].localPosition+rake*arm;
            twinWheels[i].localRotation=turn;
        }
    }
    void ColumnPlate(Vector3 hub,float depth,float width)
    {
        var p=hub+V(0,0,-depth);
        CastPanel(0x20242a,p,V(width,.102f,.012f),Quaternion.identity,.006f);
        for(int h=-1;h<=1;h+=2){
            Fastener(p+V(h*(width*.5f-.008f),.043f,-.0062f),.004f);
            Fastener(p+V(h*(width*.5f-.008f),-.043f,-.0062f),.004f);
        }
        CastPanel(0x46494b,p+V(0,.037f,-.010f),V(.061f,.015f,.007f),Quaternion.identity,.003f);
        Rod(Al,p+V(-.025f,.037f,-.014f),p+V(.025f,.037f,-.014f),.0034f,12);
        Box(0xbfbcae,p+V(0,-.004f,-.007f),V(width*.69f,.070f,.0016f));
        for(int row=0;row<5;row++){
            Box(0x343c42,p+V(0,.012f-.009f*row,-.008f),V(width*.59f,.0006f,.0004f));
        }
        Legend("CHECK",p+V(0,.019f,-.0084f),.008f,Bakelite);
    }
    void Dial(float x,float y,float z,float r,int col=Knob)
    {
        var p=V(x,y,z);
        Rod(Bakelite,p,p-V(0,0,.007f),r*1.26f,26);
        Rod(Trim,p-V(0,0,.007f),p-V(0,0,.0085f),r*1.09f,24);
        // Cut a fluted grip and a rolled edge into one continuous surface.
        Grid(col,72,4,(u,v)=>{
            float theta=u*Mathf.PI*2;
            float cut=Mathf.Sin(18*theta);
            float radius=r*(v>=1?.807f:v<=0?.936f:.977f+.045f*cut);
            float depth=v<=0?.008f:v<=.25f?.010f:v<=.50f?.022f:v<1?.0256f:.028f;
            return p+V(Mathf.Cos(theta)*radius,Mathf.Sin(theta)*radius,-depth);
        },true);
        Rod(col,p-V(0,0,.0276f),p-V(0,0,.0282f),r*.811f,32);
        Box(Bakelite,p+V(0,r*.49f,-.0287f),V(.0024f,r*.79f,.0012f));
    }
    void FlightDeck()
    {
        var shell=cabin;
        FlightDeckLiner();
        Box(0x393e46,V(0,-.51f,17.4f),V(2.55f,.06f,3.06f));
        Box(0x343a41,V(0,.095f,18.34f),V(2.26f,.76f,.32f));
        Box(Slate,V(0,.154f,18.194f),V(1.97f,.55f,.075f));
        Box(Bakelite,V(0,.478f,18.255f+McpDepth*.5f),V(1.99f,.106f,.48f-McpDepth));
        // Anti-glare pad, fasteners, centre reference and side hand grips.
        for(int s=-1;s<=1;s+=2){
            Rod(0x30353b,Mcp(.008f*s,.552f,18.019f),Mcp(.939f*s,.552f,18.019f),.014f,12);
            for(int i=0;i<4;i++)Fastener(Mcp((.146f+.22f*i)*s,.556f,18.108f),.007f,90);
            Rod(Guard,V(.795f*s,.562f,18.194f),V(.795f*s,.627f,18.194f),.01f);
            Rod(Guard,V(.795f*s,.627f,18.194f),V(.647f*s,.627f,18.194f),.011f);
            Rod(Guard,V(.647f*s,.627f,18.194f),V(.647f*s,.562f,18.194f),.01f);
        }
        Box(0x14191d,V(0,.542f,18.225f+McpDepth*.5f),V(1.79f,.024f,.48f-McpDepth));
        // Mode control strip and twin EFIS panels.
        if(original)OriginalModePanel();
        else if(clSeries)ClModePanel();else ModePanel();
        if(!maxPanel){
            float mcp=17.948f+McpDepth;
            var selection=V(.13f,.115f,.055f);
            Hot(Command.Heading,"Selected heading",V(0,.463f,mcp),selection);
            Hot(Command.Speed,"Selected speed",V(-.148f,.463f,mcp),selection);
            Hot(Command.Altitude,"Selected altitude",V(.148f,.463f,mcp),selection);
            Hot(Command.AP,"CMD  |  Autopilot",V(.274f,.463f,mcp),V(.092f,.115f,.055f));
            Hot(Command.Disconnect,"CMD disconnect",V(.348f,.441f,17.95f+McpDepth),V(.043f,.047f,.036f));
            Hot(Command.Panel,"Flight deck controls",V(-.296f,.463f,mcp),selection);
        }
        for(int s=-1;s<=1;s+=2){
            float x=s*.52f;
            CrewChair(s);
            if(!vintage&&!maxPanel){
                Box(Slate,Mcp(.492f*s,.472f,18.013f),V(.208f,.113f,.07f));
                for(int j=-1;j<=1;j++){
                    Dial(.492f*s+j*.063f,.481f,17.976f+McpDepth,.015f);
                    for(int k=0;k<2;k++)Box(Dark,Mcp(.492f*s+j*.063f+k*.027f-.014f,.434f,17.967f),V(.022f,.015f,.013f));
                }
            }
            for(int j=0;j<2;j++){
                if(!ng&&!vintage)MaxDisplay(s*(.268f+.416f*j));
                var warn=Mcp(s*((vintage?.493f:.684f)+.054f*j),.466f,18.001f);
                Box(Dark,warn,V(.053f,.05f,.033f));
                Box(j==0?0xb03c18:0x8a1f23,warn-Vector3.forward*.019f,V(.043f,.036f,.014f));
            }
            Box(Slate,V(1.104f*s,.036f,17.973f),V(.32f,.69f,.68f),Quaternion.Euler(0,27*s,0));
            Box(0x343941,V(1.174f*s,.287f,cl500?17.518f:17.35f),V(.32f,.17f,cl500?1.024f:1.36f));

            for(int j=-1;j<=1;j+=2){
                Box(Dark,V(x+j*.106f,-.298f,18.029f),V(.153f,.116f,.071f),Quaternion.Euler(-21,0,0));
                for(int k=0;k<5;k++)Box(Steel,V(x+j*.106f,-.34f+.019f*k,17.982f+.007f*k),V(.131f,.005f,.01f));
            }
        }
        if(original)OriginalPanel();
        else if(clSeries)ClMainPanel();
        else if(ng)NGMainPanel();
        else MaxStandbyPanel();
        // Angled control display units flank the thrust pedestal.
        if(ng)NGLowerDisplay();
        else{
            PedestalBase(18.201f);
            Box(Slate,V(0,.061f,17.548f),V(.433f,.105f,.64f));
        }
        for(int s=-1;s<=1;s+=2){
            float x=.302f*s;
            var tilt=Quaternion.Euler(50,0,0);
            var p=V(x,-.04f,17.967f);
            Box(Slate,p,V(.218f,.31f,.053f),tilt);
            Box(Bakelite,p+tilt*V(0,.071f,-.033f),V(.16f,.119f,.015f),tilt);
            for(int r=0;r<6;r++){
                for(int col=-3;col<=3;col++){
                    Vector3 key=p+tilt*V(.026f*col,-.018f-.023f*r,-.033f);
                    Box(r<2?0x424850:Bakelite,key,V(.022f,.019f,.016f),tilt);

                }
                for(int k=-1;k<=1;k+=2)Box(Dark,p+tilt*V(k*.092f,.117f-r*.018f,-.032f),V(.015f,.01f,.017f),tilt);
            }
            if(maxPanel)continue;
            var wheel=V(.168f*s,.08f,17.619f);
            Rod(Rubber,wheel,wheel+V(.031f*s,0,0),.15f,40);
            Rod(Slate,wheel,wheel+V(.036f*s,0,0),.084f,28);
            for(int k=0;k<6;k++){
                float a=k*Tau/6;
                Box(White,wheel+V(s*.017f,.15f*Mathf.Cos(a),.15f*Mathf.Sin(a)),V(.025f,.005f,.038f),Quaternion.Euler(a*57.296f,0,0));
            }
        }
        Overhead();
        if(er){
            erCduIndex=switches.Count;
            for(int s=-1;s<=1;s+=2)
                Hot(Command.Send,"Request ATC clearance",V(s*.302f,.039f,17.994f),V(.157f,.066f,.082f));
        }else if(maxPanel||original){
            var tilt=Quaternion.Euler(50,0,0);
            for(int s=-1;s<=1;s+=2){
                bool left=original&&s>0;
                var lsk=V(.302f*s,-.04f,17.967f)+tilt*V(left?-.092f:.092f,.027f,-.041f);
                if(original){
                    // Mark the line-select key with its own raised ivory cap.
                    lsk+=tilt*V(0,0,-.006f);
                    Box(Knob,lsk,V(.017f,.012f,.014f),tilt);
                }
                Hot(Command.Send,left?"CDU 6L  |  Request ATC clearance":"CDU 6R  |  Request ATC clearance",lsk,V(.026f,.018f,.018f));
            }
        }else Hot(Command.Send,"Request ATC clearance",V(-.302f,-.024f,17.926f),V(.224f,.202f,.164f));
        if(!maxPanel){
        Hot(Command.Brake,"Parking brake",V(-.121f,.137f,17.432f),V(.065f,.077f,.075f));
        Rod(0xb63427,V(-.12f,.111f,17.43f),V(-.12f,.161f,17.43f),.019f);
        }
        LowerPanel();
        AddScreens(shell);
    }
    void MaxDisplay(float xc)
    {
        Box(0x606974,V(xc,.205f,18.14f),V(.413f,.348f,.061f));
        Box(0x14191d,V(xc,.205f,18.106f),V(.392f,.301f,.012f));
        for(int a=-1;a<=1;a+=2)for(int b=-1;b<=1;b+=2)
            Rod(Dark,V(xc+.19f*a,.205f+.161f*b,18.11f),V(xc+.19f*a,.205f+.161f*b,18.104f),.004f,8);
        Dial(xc-.148f,.045f,18.105f,.008f,Dark);
    }
    void MaxStandbyPanel()
    {
        // Standby stack, gear annunciators and braking selector.
        Box(Slate,V(0,.196f,18.104f),V(.115f,.347f,.041f));
        Box(Bakelite,V(0,.322f,18.079f),V(.1f,.098f,.026f));
        for(int j=-1;j<=1;j++){
            float y=.222f+(j==0?.03f:0);
            Box(Bakelite,V(j*.034f,y,18.075f),V(.031f,.023f,.014f));
            Legend(j==0?"NOSE":j<0?"LEFT":"RIGHT",V(j*.034f,y-.0156f,18.066f),.0056f);
        }
        Legend("LANDING GEAR",V(0,.190f,18.066f),.0075f);
        Legend("UP",V(-.03f,.174f,18.061f),.009f);
        Legend("DN",V(-.03f,.115f,18.061f),.009f);
        Box(Guard,V(.017f,.143f,18.074f),V(.034f,.092f,.019f));
        Box(0x080b0f,V(.017f,.143f,18.063f),V(.019f,.082f,.004f));
        for(int side=-1;side<=1;side+=2){
            Box(Trim,V(.017f+side*.013f,.143f,18.063f),V(.002f,.088f,.003f));
            Box(Letter,V(-.008f,.145f+side*.029f,18.063f),V(.013f,.0018f,.002f));
            for(int end=-1;end<=1;end+=2)
                Fastener(V(.017f+side*.023f,.144f+end*.037f,18.076f),.0038f,0);
        }
        Dial(-.03f,.145f,18.079f,.010f);
    }
    void DeckMotion()
    {
        Transform shell=root.Find("Cabin");
        OverheadMotion(shell);
        for(int i=0;i<2;i++){
            float x=i==0?-.52f:.52f;
            var hub=V(x,.129f,17.837f);
            var basePoint=V(x,-.48f,17.96f);
            columns737[i]=Begin("Control column",shell,basePoint);
            Rod(Slate,basePoint,hub,.047f,24);
            var shaft=(hub-basePoint).normalized;
            for(int j=0;j<7;j++){
                var boot=basePoint+shaft*(j*.018f);
                Rod(Rubber,boot,boot+.014f*shaft,.101f-.007f*j,24);
            }
            Rod(Guard,hub-shaft*.093f,hub-shaft*.061f,.055f,24);
            Rod(Trim,hub-shaft*.061f,hub-shaft*.054f,.054f,24);
            Rod(Bakelite,hub,hub+V(0,0,.066f),.057f,24);
            yokes[i]=Begin("Control wheel",shell,hub);
            FlightGrip(yokes[i],hub+V(0,.014f,-.020f),V(.282f,.092f,.072f),i==0?-1:1);
            Rod(HornEnamel737,hub-V(.122f,0,0),hub+V(.122f,0,0),.022f,32);
            Box(Bakelite,hub+V(0,.022f,-.016f),V(.109f,.11f,.066f));
            Box(0x51555c,hub+V(0,.018f,-.053f),V(.08f,.052f,.009f));
            if(er||six)ErChecklist(i,hub);
            else if(cl500||original)FiveYokeCard(hub);
            else Clip737(hub);
            for(int s=-1;s<=1;s+=2){
                MaxGrip(s,hub,s==(i==0?-1:1));
                FlightGrip(yokes[i],hub+V(.166f*s,.075f,-.006f),V(.052f,.117f,.056f),i==0?-1:1);
            }
            if(six)SixCardSlider(i,hub);
            HornKeys737(i,hub);
        }
        var pivot=V(0,.115f,17.64f);
        quadrant=Begin("Thrust levers",shell,pivot);
        if(maxPanel)MaxLevers(shell,pivot);
        else for(int s=-1;s<=1;s+=2){
            ThrottleGrip(quadrant,pivot+V(.045f*s,.156f,0),V(.081f,.055f,.056f));
            Rod(Al,pivot+V(.027f*s,0,0),pivot+V(.027f*s,.154f,0),.014f);
            Rod(Knob,pivot+V(.006f*s,.156f,0),pivot+V(.088f*s,.156f,0),.027f,24);
            Rod(Guard,pivot+V(.088f*s,.156f,0),pivot+V(.094f*s,.156f,0),.012f);
            Legend(s<0?"1":"2",pivot+V(.045f*s,.161f,-.0275f),.014f,Marker);
            Legend("A/T",pivot+V(.045f*s,.145f,-.0265f),.007f,Marker);
            if(!original){
                Rod(Chrome,pivot+V(.013f*s,.197f,.051f),pivot+V(.068f*s,.197f,.051f),.013f);
                Rod(Dark,pivot+V(.026f*s,.12f,.005f),pivot+V(.026f*s,.194f,.052f),.01f);
            }
        }
        if(original)OriginalHandle(pivot);
        flapLever=Begin("Flap detent",shell,pivot+V(.117f,0,0));
        if(maxPanel)MaxFlapGrip(pivot+V(.117f,0,0));
        else if(original){
            // Raise the handle and offset it outward for clearance over the
            // tall JT8D reverse paddles throughout the selection arc.
            var stem=pivot+V(.117f,.123f,0);
            var top=pivot+V(.127f,.17f,0);
            Rod(Chrome,pivot+V(.117f,0,0),stem,.0086f,18);
            Rod(Chrome,stem,top,.0086f,18);
            CastPanel(Knob,top,V(.055f,.035f,.048f),Quaternion.identity,.007f);
            Legend("FLAP",top+V(0,.018f,0),.0097f,Marker,90);
        }
        else{
        Rod(Steel,pivot+V(.117f,0,0),pivot+V(.117f,.126f,0),.011f);
        Box(Knob,pivot+V(.117f,.135f,0),V(.058f,.033f,.049f));
        }
        brakeLever=Begin("Speedbrake",shell,pivot-V(.115f,0,0));
        if(maxPanel)MaxBrakeGrip(pivot-V(.115f,0,0));
        else{
        Rod(Al,pivot-V(.115f,0,0),pivot+V(-.115f,.145f,0),.008f);
        Box(Knob,pivot+V(-.115f,.145f,0),V(.044f,.049f,.028f));
        }
        var gearAxis=ng||vintage?NGGearAxis:V(.017f,.157f,18.066f);
        if(ClEis||original)gearAxis+=V(0,0,.02f); // Keep the F/O sight line to the lower engine indications.
        gearLever=Begin("Undercarriage selector",shell,gearAxis);
        Rod(Al,gearAxis,gearAxis-V(0,0,.067f),.009f);
        if(maxPanel){
            Rod(Chrome,gearAxis-V(0,0,.015f),gearAxis-V(0,0,.039f),.0102f,32);
            Rod(Guard,gearAxis-V(0,0,.039f),gearAxis-V(0,0,.054f),.011f,28);
            var center=gearAxis-V(0,0,.067f);
            Rod(Rubber,center-V(.017f,0,0),center+V(.017f,0,0),.020f,48);
            for(int side=-1;side<=1;side+=2){
                Vector3 across=Vector3.right*side;
                Rod(0x202429,center+across*.017f,center+across*.019f,.0182f,48);
                Rod(0x101317,center+across*.019f,center+across*.0196f,.0128f,36);
                Rod(Trim,center+across*.0196f,center+across*.020f,.007f,32);
                Rod(0x252934,center+across*.020f,center+across*.021f,.0049f,8);
                Rod(Al,center+across*.021f,center+across*.0216f,.002f,10);
            }
        }else Rod(Dark,gearAxis+V(-.022f,0,-.067f),gearAxis+V(.022f,0,-.067f),.023f,16);
        if(ng||vintage){
            for(int side=-1;side<=1;side+=2)
                Rod(Chrome,gearAxis+V(.022f*side,0,-.067f),gearAxis+V(.025f*side,0,-.067f),.012f,10);
        }
        Hot(Command.Gear,"Landing gear",gearAxis-V(0,0,.067f),V(.074f,.066f,.073f),gearLever);
        var brakeHead=pivot+V(maxPanel?-.136f:-.115f,maxPanel?.161f:.145f,0);
        Hot(Command.Spoilers,"Speedbrake",brakeHead,V(.046f,.046f,.054f),brakeLever);
        var flapHead=pivot+V(maxPanel?.137f:original?.127f:.117f,maxPanel?.163f:original?.17f:.135f,0);
        Hot(Command.FlapDown,"Extend flaps",flapHead+V(0,.011f,-.013f),V(.057f,.042f,.029f),flapLever);
        Hot(Command.FlapUp,"Retract flaps",flapHead+V(0,.011f,.013f),V(.057f,.042f,.029f),flapLever);
    }
}
