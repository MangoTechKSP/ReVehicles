using System;
using UnityEngine;

internal sealed partial class Jet
{
    const int Frame789=0x777d7b,ShellDeck789=0x9b9b90,Coaming789=0x353b38,HudGreen789=0x5ef0a3;
    readonly Transform[] columns789=new Transform[2];
    static readonly Vector3 GripArm789=V(0,.774f,-.114f);
    Transform gearHandle789;
    Material hudGlass789;

    void Liner789()
    {
        for(int side=-1;side<=1;side+=2){
            for(int pane=0;pane<2;pane++){
                int n=pane;
                Vector3 Lin(float u,float v,bool above)
                {
                    float edge=Mathf.Lerp(glass789[n,above?2:1],glass789[n+1,above?2:1],u);
                    float d=Mathf.Lerp(n==0?GlassCenter789(edge):Joint789(edge),n==0?Joint789(edge):glass789[2,0],u);
                    float y=above?Mathf.Lerp(edge,n==0?Crown789:Section789(d,4),v):
                        Mathf.Lerp(n==0?.432f:Boeing789.Floor,edge,v);
                    return GlassPoint789(side,n,u,y,.103f);
                }
                Grid(ShellDeck789,18,11,(u,v)=>Lin(u,v,false),side>0);
                Grid(0xaaa99e,18,10,(u,v)=>Lin(u,v,true),side>0);
                // Follow the double curvature at the edge of each pane instead
                // of a chord which cuts across the view from the design eye.
                for(int step=0;step<18;step++){
                    float u0=step/18f,u1=(step+1)/18f;
                    if(n==1){
                        Vector3 Edge(float t)=>GlassPoint789(side,1,1,Mathf.Lerp(glass789[2,1],glass789[2,2],t),.103f);
                        Rod(Bakelite,Edge(u0),Edge(u1),.042f,18);
                        var inset=V(-side*.030f,0,-.006f);
                        Rod(Frame789,Edge(u0)+inset,Edge(u1)+inset,.035f,18);
                    }
                    for(int lip=0;lip<2;lip++){
                        var v=lip==0?Lin(u0,1,false):Lin(u0,0,true);
                        var w=lip==0?Lin(u1,1,false):Lin(u1,0,true);
                        Rod(0x14181b,v,w,.018f,13);
                        var seam=V(-side*.012f,lip==0?-.027f:.027f,-.015f);
                        Rod(Frame789,v+seam,w+seam,.023f,13);
                    }
                }
            }
            Grid(0xb0b0a5,27,19,(u,v)=>{
                float station=Mathf.Lerp(GlassCenter789(Crown789),Joint789(Crown789),u);
                return Skin789(side,station,Mathf.Lerp(Crown789,Section789(station,4),Mathf.Sin(v*Mathf.PI*.5f)),.103f);
            },side>0);
            for(int j=0;j<2;j++){
                int section=j;
                Grid(0x484e52,21,17,(u,v)=>{
                    float station=Mathf.Lerp(section==0?Joint789(glass789[1,2]):glass789[2,0],section==0?glass789[2,0]:5.24f,u);
                    float edge=section==0?Mathf.Lerp(glass789[1,2],glass789[2,2],u):.746f;
                    return Skin789(side,station,Mathf.Lerp(edge,Section789(station,4),Mathf.Sin(v*Mathf.PI*.5f)),.147f);
                },side>0);
            }
            WindshieldPost789(side);
            Vents789(side);
        }
        WindshieldPost789(0);
    }

    // A swept moulding overlaps both pane seals. Its section is measured
    // in the plane normal to the curved joint, including the rolled returns.
    Vector3 Post789(int side,float t,float cross,float depth)
    {
        Vector3 Centre(float v){
            int n=side==0?0:1;
            return GlassPoint789(side==0?1:side,0,n,Mathf.Lerp(glass789[n,1],glass789[n,2],v),.103f);
        }
        Vector3 direction=(Centre(t+.001f)-Centre(t-.001f)).normalized;
        var inward=Vector3.ProjectOnPlane(V(-side*.64f,-.62f,-.52f),direction).normalized;
        Vector3 across=Vector3.Cross(inward,direction);
        float width=side==0?.065f:Mathf.Lerp(.106f,.085f,t);
        return Centre(t)+across*(width*cross)+inward*(.049f+depth-.005f*cross*cross);
    }

    internal Vector3 PostSocket789(int side,int index)
    {
        return Post789(side,index==0?.439f:.600f,side*-.47f,.0033f);
    }

    void WindshieldPost789(int side)
    {
        const int segments=28;
        const int mould=0x70808c;
        Vector3 P(float width,float t,float depth=0)=>Post789(side,t,width,depth);
        Grid(mould,12,segments,(u,t)=>P(1.8f*u-.9f,t),true);
        foreach(int s in new[]{-1,1}){
            void Band(int colour,float a,float d0,float b,float d1){
                Grid(colour,2,segments,(u,t)=>P(s*Mathf.Lerp(a,b,u),t,Mathf.Lerp(d0,d1,u)),s>0);
            }
            Band(mould,.90f,0,.976f,-.002f);
            Band(mould,.976f,-.002f,1,-.009f);
            Band(Bakelite,1,-.009f,1.076f,-.012f);
            Band(0x14171b,1.076f,-.012f,1.113f,-.026f);
            Band(0x1a1c20,1.113f,-.026f,1.095f,-.103f);
            Band(0x16191e,1.095f,-.103f,.93f,-.111f);
            Band(0x16191e,.93f,-.111f,.90f,-.117f);
            Band(0x16191e,.90f,-.117f,.68f,-.126f);
            Band(0x16191e,.68f,-.126f,0,-.126f);
            for(int j=0;j<segments;j++){
                float a=j/(float)segments,b=(j+1)/(float)segments;
                Rod(0x15191b,P(s*1.062f,a,-.009f),P(s*1.062f,b,-.009f),.0058f,12);
                Rod(0x42474a,P(s*1.101f,a,-.045f),P(s*1.101f,b,-.045f),.0049f,12);
            }
        }
        for(int k=0;k<2;k++){
            float t=k==0?.294f:.726f;
            Grid(0x121619,18,1,(u,v)=>P(1.91f*u-.955f,t+.0021f*v,.00054f),true);
        }
        // End returns sit beneath the roof liner and instrument shroud.
        foreach(int edge in new[]{0,1}){
            for(int j=0;j<12;j++){
                float a=(j-6)*.18f,b=(j-5)*.18f;
                Panel(mould,P(a,edge,-.001f),P(b,edge,-.001f),P(b,edge,-.124f),P(a,edge,-.124f),true);
            }
            Rod(Frame789,P(-1.04f,edge),P(1.04f,edge),.013f,18);
        }
        if(side==0)return;
        // Recessed flanged fasteners with a six-sided drive on the forward
        // edge of the removable insert. Both seats use the same tooling.
        for(int i=0;i<2;i++){
            float y=i==0?.439f:.600f,w=side*-.47f;
            var p=P(w,y);
            var n=(P(w,y,.01f)-p).normalized;
            var x=Vector3.ProjectOnPlane(P(w+.01f,y)-p,n).normalized;
            var up=Vector3.Cross(n,x);
            void Ring(int ink,int count,float a,float r,float b,float q){
                Grid(ink,count,1,(u,v)=>{
                    var radius=x*Mathf.Cos(Tau*u)+up*Mathf.Sin(Tau*u);
                    return p+n*Mathf.Lerp(a,b,v)+radius*Mathf.Lerp(r,q,v);
                });
            }
            Ring(0x35393d,32,-.0003f,.0121f,.0012f,.0109f);
            Ring(0x868d91,32,.0012f,.0109f,.0021f,.0098f);
            Ring(0x19191b,32,.0021f,.0098f,.0008f,.0085f);
            Ring(0xaab3b6,32,.0008f,.0085f,.0032f,.0073f);
            Ring(Steel,32,.0032f,.0073f,.0034f,.0028f);
            Rod(0x121416,p+n*.0031f,p+n*.0037f,.0034f,6);
        }
    }

    void Vents789(int side)
    {
        var q=Quaternion.Euler(0,side*12,0);
        var console=V(side*1.521f,.144f,27.884f);
        CastPanel(0x7a837f,console,V(.385f,.757f,1.79f),q,.064f);
        CastPanel(0x404b49,console+V(0,.348f,.119f),V(.274f,.061f,1.402f),q,.026f);
        for(int j=0;j<6;j++){
            var p=console+q*V(-.023f*side,.384f,-.468f+.164f*j);
            CastPanel(0x616765,p,V(.177f,.024f,.109f),q,.013f);
            Rod(Al,p,q*V(.01f,.052f,.013f)+p,.009f,12);
            Box(0xc7c8be,q*V(.011f,.054f,.013f)+p,V(.034f,.026f,.031f),q);
        }
        var tiller=console+q*V(.008f,.408f,.414f);
        Rod(0x3d4544,tiller,tiller+V(0,.045f,0),.065f,18);
        Ball(0x333b3c,tiller+q*V(0,.072f,.046f),V(.059f,.031f,.085f),21);
    }

    void Deck789()
    {
        var deck=Begin("787 flight deck",cabin,Vector3.zero);
        cockpitFinish=flightDeckFinish=true;
        Box(0x434c54,V(0,Boeing789.Floor-.031f,27.687f),V(3.47f,.071f,2.62f));
        Liner789();
        CastPanel(Frame789,V(0,.615f,28.743f),V(3.146f,.804f,.182f),Quaternion.Euler(-4,0,0),.072f);
        CastPanel(0x555d5b,V(0,.197f,28.884f),V(2.828f,.750f,.160f),Quaternion.identity,.058f);
        for(int side=-1;side<=1;side+=2)
            Grid(Coaming789,27,17,(u,v)=>V(side*1.577f*u,1.056f-.184f*u*u+.061f*v,
                28.584f+.387f*v-.191f*u*u),side<0);
        PilotPanels789();

        void Frame(Vector3 p,float w,float h,Quaternion q)
        {
            CastPanel(0x454f4d,p+q*V(0,0,.040f),V(w+.056f,h+.054f,.074f),q,.028f);
            CastPanel(0x202c30,p+q*V(0,0,.017f),V(w+.023f,h+.019f,.026f),q,.012f);
            if(w==.47f){
                // The primary glass is 34 mm aft of the moulding datum.
                // Carry the reveal out to the glass with a rolled rubber gasket.
                CastPanel(0x272a2d,p+V(0,0,-.009f),V(.494f,.347f,.045f),q,.012f);
                CastPanel(Bakelite,p+V(0,0,-.031f),V(.464f,.315f,.005f),q,.002f);
                for(int side=-1;side<=1;side+=2)
                for(int row=-1;row<=1;row+=2)
                    Fastener(p+V(side*.239f,row*.154f,-.0316f),.0041f);
            }else{
                for(int s=-1;s<=1;s+=2)
                    Rod(Al,p+q*V(s*(w*.5f+.020f),h*.45f,.005f),
                        p+q*V(s*(w*.5f+.020f),h*.45f,-.001f),.0045f,16);
            }
        }
        foreach(int side in new[]{-1,1}){
            Frame(V(side*1.13f,.619f,28.626f),.47f,.336f,Quaternion.identity);
            Frame(V(side*.535f,.619f,28.626f),.47f,.336f,Quaternion.identity);
            var efb=EfbPosition789(side);
            var angle=EfbRotation789(side);
            Rod(0x64716d,efb+angle*V(0,-.17f,.051f),efb+angle*V(0,-.083f,.026f),.033f,14);
            Frame(efb,.226f,.181f,angle);
        }
        Frame(CduOrigin789,.422f,.363f,CduTilt789);
        Frame(V(-.198f,.710f,28.64f),.126f,.111f,Quaternion.identity);
        Frame(V(0,.610f,28.577f),.189f,.311f,Quaternion.identity);

        for(int knob=0;knob<3;knob++){
            float x=(knob-1)*.307f;
            var p=V(x,.941f,28.393f);
            CastPanel(0x30373b,p+V(0,.038f,.010f),V(.223f,.134f,.026f),Quaternion.identity,.007f);
            CastPanel(Bakelite,p+V(0,.057f,-.004f),V(.126f,.035f,.005f),Quaternion.identity,.002f);
            MovingRotor(p,Vector3.forward,()=>{
                Dial(p.x,p.y,p.z-.006f,.023f,0xaeb5ad);
                Box(0x292e36,p+V(0,.014f,-.047f),V(.0032f,.010f,.002f));
            });
            string label=knob==0?"GS":knob==1?"HDG":"ALT";
            Legend(label,p+V(0,.091f,-.006f),.012f,Letter);
            Hot(knob==0?Command.Speed:knob==1?Command.Heading:Command.Altitude,label,p+V(0,0,-.026f),V(.083f,.076f,.054f));
        }
        Keycap388(V(-.367f,.436f,28.394f),.071f,.038f,"STAT",Command.Panel,0,0,-1,0x465451);
        Keycap388(V(.361f,.436f,28.394f),.073f,.038f,"GUIDE",Command.Guide,0,0,-1,0x544e48);
        CastPanel(Frame789,V(0,.023f,27.548f),V(.729f,.652f,1.405f),Quaternion.identity,.059f);
        CduKeys789();
        // Raised support below the integrated lower display.
        CastPanel(0x43494c,V(0,.235f,28.273f),V(.748f,.279f,.430f),Quaternion.Euler(10,0,0),.027f);
        // The pedestal's hard surface is 0.349 m above the cabin datum.
        // The switch caps and lettering face up and clear it at full stroke.
        void Pad(float x,float z,float w,string name,Command action,int channel=0){
            var p=V(x,.358f,z);
            CastPanel(0x252d30,p-Vector3.up*.004f,V(w+.009f,.013f,.045f),Quaternion.identity,.003f);
            MovingKey(p,w,.036f,name,0x424b51,90,-1);
            Hot(action,name,p+Vector3.up*.0105f,V(w+.002f,.016f,.039f),null,channel);
        }
        CastPanel(0x353e42,V(0,.347f,27.309f),V(.572f,.014f,.221f),Quaternion.identity,.005f);
        for(int side=-1;side<=1;side+=2){
            PanelFast789(side);
            Pad(side*.107f,27.351f,.070f,side<0?"COM -":"COM +",side<0?Command.RadioDown:Command.RadioUp);
        }
        Pad(0,27.351f,.102f,"ATC SEND",Command.Send);
        for(int k=0;k<3;k++)Pad(-.122f+k*.054f,27.269f,.044f,"M"+(k+1),Command.Memory789,k);
        Pad(.107f,27.269f,.079f,"START",Command.Engine);
        Legend("ENG",V(.107f,.355f,27.305f),.010f,Letter,90);
        CastPanel(Bakelite,V(-.067f,.357f,27.225f),V(.145f,.006f,.037f),Quaternion.identity,.0029f);
        Legend("RADIO CONTROL",V(-.067f,.355f,27.395f),.012f,Letter,90);
        void PanelFast789(int side){
            for(int row=-1;row<=1;row+=2)Fastener(V(side*.273f,.355f,27.309f+row*.09f),.005f,90);
            var dial=V(side*.201f,.355f,27.343f);
            Rod(Bakelite,dial,dial+Vector3.up*.011f,.032f,32);
            MovingRotor(dial,Vector3.up,()=>{
                Rod(0x5e6669,dial,dial+Vector3.up*.034f,.024f,32);
                for(int k=0;k<24;k++){
                    var v=dial+V(Mathf.Cos(Tau*k/24)*.024f,.014f,Mathf.Sin(Tau*k/24)*.024f);
                    Rod(0x888e8e,v,v+Vector3.up*.018f,.0015f,8);
                }
                Box(Letter,dial+V(0,.034f,.013f),V(.003f,.001f,.016f));
            });
            Legend(side<0?"MHZ":"KHZ",dial+V(0,.0004f,-.057f),.009f,Letter,90);
            Hot(Command.Tune789,side<0?"VHF MHz":"VHF kHz",dial+Vector3.up*.023f,V(.054f,.034f,.055f),null,side<0?0:1);
        }
        TrimPanels789();
        Overhead789();
        BuildLighting789(deck);
        Flush();

        for(int side=-1;side<=1;side+=2){
            var chair=Begin("787 pilot chair "+side,deck,Vector3.zero);
            CrewChair(side);Flush();
            chair.localPosition=V(.174f*side,.213f,Boeing789Seats.PilotZ-17.52f);
            var baseColumn=V(side*.706f,-.218f,28.098f);
            var column=columns789[side<0?0:1]=Begin("787 control column "+side,deck,baseColumn);
            var grip=baseColumn+GripArm789;
            Rod(Coaming789,baseColumn,grip,.046f,23);
            var wheel=TwinWheel(side,deck,grip,"787");
            for(int hand=-1;hand<=1;hand+=2)FlightGrip(wheel,grip+V(hand*.159f,.077f,-.009f),V(.058f,.089f,.055f),side);
            Ball(0x535f60,grip,V(.101f,.066f,.058f),23);
            for(int hand=-1;hand<=1;hand+=2){
                var joint=grip+V(hand*.131f,.036f,0);
                Rod(0x454c49,grip,joint,.041f,18);
                Rod(0x3f4948,joint,joint+V(hand*.037f,.105f,.023f),.036f,19);
            }
            ColumnPlate(grip,.059f,.132f);
            var hat=grip+V(side*.196f,.080f,-.016f);
            CastPanel(0x15191b,hat,V(.040f,.031f,.038f),Quaternion.Euler(0,0,side*-11),.008f);
            Legend("HUD",hat+V(0,0,-.021f),.009f,Letter);
            Hot(Command.HudSimple789,"HUD full / declutter",hat+Vector3.back*.017f,V(.044f,.036f,.049f),wheel,side<0?0:1);
            RedPlunger(wheel,grip+V(side*.169f,.134f,-.024f),Vector3.back,.016f,Command.Disconnect,"Autopilot disconnect",0);
            Begin("787 footwell "+side,deck,Vector3.zero);
            CastPanel(Frame789,V(side*1.026f,.194f,28.986f),V(1.537f,1.023f,.137f),Quaternion.identity,.044f);
            CastPanel(0x212528,V(side*.706f,Boeing789.Floor+.024f,28.274f),V(.698f,.046f,1.086f),Quaternion.identity,.014f);
            for(int k=-13;k<=13;k++)Box(Frame789,V(side*.706f+k*.023f,Boeing789.Floor+.05f,28.307f),V(.004f,.006f,.971f));
            for(int pedal=-1;pedal<=1;pedal+=2){
                var p=baseColumn+V(pedal*.148f,.059f,.559f);
                Rod(Steel,p,p+V(0,-.075f,.156f),.019f,16);
                Rod(0x484e53,p+V(0,-.075f,.156f),p+V(0,.072f,.301f),.027f,18);
                CastPanel(0x677378,p,V(.165f,.235f,.037f),Quaternion.Euler(21,0,0),.017f);
                for(int j=0;j<6;j++)Box(0x8e9999,p+Quaternion.Euler(21,0,0)*V(0,.084f-.034f*j,-.022f),V(.141f,.009f,.015f),Quaternion.Euler(21,0,0));
            }
        }

        BuildStand777(deck);
        var gear=V(.211f,.683f,28.609f);
        Begin("787 gear selector gate",deck,Vector3.zero);
        CastPanel(Frame789,gear,V(.138f,.233f,.068f),Quaternion.identity,.011f);
        CastPanel(0x262b31,gear+Vector3.back*.036f,V(.122f,.211f,.012f),Quaternion.identity,.006f);
        CastPanel(0x0e1011,gear+Vector3.back*.044f,V(.033f,.158f,.007f),Quaternion.identity,.005f);
        foreach(int end in new[]{-1,1}){
            Legend(end<0?"DN":"UP",gear+V(-.038f,end*.074f,-.043f),.012f,Letter);
            for(int h=-1;h<=1;h+=2)Fastener(gear+V(h*.053f,end*.094f,-.043f),.004f);
            Box(Letter,gear+V(-.022f,end*.073f,-.043f),V(.009f,.002f,.001f));
        }
        gearHandle789=Begin("787 gear handle",deck,gear);
        var axle=gear+V(0,0,-.131f);
        CastPanel(0x525b60,gear+Vector3.back*.078f,V(.021f,.026f,.120f),Quaternion.identity,.005f);
        Rod(Steel,axle-V(.039f,0,0),axle+V(.039f,0,0),.016f,28);
        foreach(int h in new[]{-1,1}){
            Vector3 G(float t)=>axle+Vector3.right*t*h;
            Rod(0x747a7c,G(.013f),G(.018f),.027f,36);
            Rod(0xc6c7c4,G(.018f),G(.038f),.033f,42);
            Rod(0x737c80,G(.038f),G(.0384f),.021f,36);
            Rod(0x989c9c,G(.0384f),G(.0389f),.014f,36);
            Rod(0x3f4546,G(.0389f),G(.0397f),.005f,20);
            Rod(0x888b8d,G(.0275f),G(.0286f),.0332f,42);
        }
        Hot(Command.Gear,"Landing gear",axle,V(.089f,.073f,.073f),gearHandle789);
        Flush();
        AssembleConsole(deck);
        cockpitFinish=flightDeckFinish=false;
        BuildHud789(deck);
        AddScreens(deck);
    }

    void TrimPanels789()
    {
        // Capture targets from the actual aircraft at the instant of a press.
        var hold=new[]{Command.HoldGroundSpeed,Command.HoldHeading,Command.HoldAltitude};
        for(int i=0;i<3;i++){
            var at=V((i-1)*.307f,.894f,28.391f);
            CastPanel(0x383f3c,at,V(.210f,.033f,.020f),Quaternion.identity,.005f);
            Keycap388(at+Vector3.back*.012f,.086f,.023f,i==0?"SPD HOLD":i==1?"HDG HOLD":"ALT HOLD",hold[i],0,0,-1,0x333c3b);
            for(int h=-1;h<=1;h+=2)Fastener(at+V(h*.091f,0,-.0105f),.0045f);
        }
    }

    void Overhead789()
    {
        const float tilt=-78;
        const int ink=0xd1d3bd;
        var panelAngle=Quaternion.Euler(tilt,0,0);
        CastPanel(0x6c7571,V(0,2.033f,28.125f),V(1.020f,.094f,1.577f),Quaternion.Euler(12,0,0),.039f);
        CastPanel(0x22282b,V(0,1.890f,28.077f),V(.929f,.133f,1.476f),Quaternion.Euler(12,0,0),.019f);
        string[,] labels={
            {"L BUS","APU","R BUS"}, {"GEN L","ELEC","GEN R"},
            {"HYD L","HYD","HYD R"}, {"FUEL L","FUEL","FUEL R"},
            {"HYD L","HYD","HYD R"}, {"ENG L","ANTI ICE","ENG R"},
            {"AIR L","AIR","AIR R"}, {"TEMP","PRESS","VENT"}
        };
        for(int row=0;row<8;row++)
        for(int col=-1;col<=1;col++){
            if(row==4||row==5)continue;
            var panel=V(col*.294f,1.954f-.037f*row,27.443f+.176f*row);
            Vector3 At(float x,float y,float depth)=>panel+panelAngle*V(x,y,depth);
            CastPanel(0x434d49,panel,V(.272f,.158f,.027f),panelAngle,.012f);
            Box(0x758175,At(0,.032f,-.015f),V(.224f,.0025f,.001f),panelAngle);
            Legend(labels[row,col+1],At(0,.051f,-.016f),.018f,ink,tilt);
            if(row>=4||(col==0&&row>0)){
                for(int k=-1;k<=1;k+=2){
                    var dial=At(k*.061f,-.021f,-.014f);
                    Rod(0x293230,dial,At(k*.061f,-.021f,-.034f),.022f,16);
                    Box(ink,At(k*.061f,-.011f,-.035f),V(.004f,.014f,.002f),panelAngle);
                    Rod(0x99a196,At(k*.104f,-.056f,-.012f),At(k*.104f,-.056f,-.017f),.005f,8);
                }
            }else{
                for(int k=-1;k<=1;k++){
                    var basePoint=At(k*.063f,-.019f,-.010f);
                    Rod(0x858e82,basePoint,At(k*.063f,-.019f,-.023f),.014f,14);
                    Rod(Al,basePoint,At(k*.063f,-.032f,-.058f),.008f,12);
                    Box(0xa5aaa0,At(k*.063f,-.032f,-.057f),V(.016f,.021f,.017f),panelAngle);
                }
            }
        }
        foreach(int side in new[]{-1,1}){
            var p=V(side*.09f,1.891f,27.600f);
            CastPanel(0x6c4c42,p,V(.076f,.045f,.053f),panelAngle,.007f);
            Legend(side<0?"L":"R",p+V(0,-.029f,-.010f),.015f,ink,tilt);
        }
    }

    // Hard switches track the pilot's selection independent of load shedding
    // and nose gear interlocks. Both pilot views share the same hardware.
    static readonly Command[] lightActions789={Command.Beacon,Command.Navigation,Command.Inspect757,
        Command.Logo789,Command.Strobe757,Command.Landing,Command.Turnoff789,Command.Taxi,Command.Lights};
    Transform[] lightHandles789;
    int lightMask789;
    internal static Vector3 LightCentre789=>V(0,1.7875f,28.235f);
    internal static bool LightSwitch789(Command command)=>Array.IndexOf(lightActions789,command)>=0;
    internal void SetLighting789(bool beacon,bool nav,bool wing,bool logo,bool strobe,bool land,bool turn,bool taxi,bool cabin)
    {
        lightMask789=(beacon?1:0)|(nav?2:0)|(wing?4:0)|(logo?8:0)|(strobe?16:0)|
                     (land?32:0)|(turn?64:0)|(taxi?128:0)|(cabin?256:0);
    }
    void PoseLighting789(float dt)
    {
        if(lightHandles789==null)return;
        for(int i=0;i<lightHandles789.Length;i++)
            MoveLever737(lightHandles789[i],(lightMask789&(1<<i))==0?24:-24,dt,525);
    }
    void BuildLighting789(Transform deck)
    {
        const float tilt=-78;
        const int ink=0xd8d6bd;
        var q=Quaternion.Euler(tilt,0,0);
        Vector3 P(float x,float y,float d)=>LightCentre789+q*V(x,y,-d);
        var label=new[]{"BEACON","POSITION","WING","LOGO","STROBE","LANDING","RWY TURNOFF","TAXI","CABIN"};
        float X(int k)=>k<5?(k-2)*.153f:k==5?-.302f:k==6?-.067f:k==7?.120f:.308f;
        float Y(int k)=>k<5?.077f:-.101f;
        CastPanel(0x21272b,P(0,0,-.004f),V(.878f,.353f,.028f),q,.008f);
        for(int row=0;row<2;row++){
            float y=row==0?.0875f:-.0875f;
            CastPanel(0x373f43,P(0,y,.013f),V(.866f,.171f,.014f),q,.005f);
            foreach(int j in new[]{-1,1})foreach(int h in new[]{-1,1})
                Fastener(P(.414f*j,y+h*.066f,.0205f),.0065f,tilt);
        }
        for(int i=0;i<label.Length;i++){
            float x=X(i),y=Y(i);
            Legend(label[i],P(x,y+.067f,.021f),.014f,ink,tilt);
            // Put the legends on the inboard side, clear of the cap at both stops.
            float dx=x<=0?.047f:-.047f;
            Legend("OFF",P(x+dx,y+.023f,.021f),.009f,ink,tilt);
            Legend("ON",P(x+dx,y-.023f,.021f),.009f,ink,tilt);
            Box(ink,P(x+dx,y,.021f),V(.0012f,.020f,.0007f),q);
            Rod(0x26282e,P(x,y,.020f),P(x,y,.024f),.025f,32);
            Rod(0xbdbcb5,P(x,y,.024f),P(x,y,.028f),.020f,6);
            Rod(0x15191b,P(x,y,.028f),P(x,y,.031f),.016f,30);
            if(i==5||i==8){
                var u=x+(i==5?.109f:-.099f);
                Box(ink,P(u,y+.013f,.021f),V(.002f,.129f,.0008f),q);
            }
        }
        lightHandles789=new Transform[label.Length];
        for(int i=0;i<label.Length;i++){
            float x=X(i),y=Y(i);
            var pivot=P(x,y,.032f);
            var handle=lightHandles789[i]=Begin("787 light "+label[i],deck,pivot);
            Ball(0x54595b,pivot,V(.013f,.013f,.013f),20);
            Rod(0xbabcd0,pivot,P(x,y,.066f),.006f,18);
            Rod(0x343636,P(x,y,.055f),P(x,y,.064f),.008f,20);
            if(i>=5&&i<=7){
                CastPanel(0xdcdad3,P(x,y,.076f),V(.044f,.017f,.032f),q,.004f);
                for(int n=-2;n<=2;n++)Box(0xa5a69c,P(x+n*.006f,y,.0923f),V(.0014f,.010f,.0009f),q);
            }else{
                int paint=i==0||i==4?0x282e32:0xc0c0b9;
                Rod(paint,P(x,y,.062f),P(x,y,.084f),.012f,28);
                Rod(0x64666a,P(x,y,.084f),P(x,y,.085f),.011f,28);
                Rod(paint,P(x,y,.085f),P(x,y,.089f),.010f,28);
            }
            Hot(lightActions789[i],label[i],P(x,y,.074f),V(.063f,.061f,.055f),handle);
        }
        PoseLighting789(1);
    }

    static Vector3 EfbPosition789(int side)=>V(side*1.438f,.643f,28.227f);
    static Quaternion EfbRotation789(int side)=>Quaternion.Euler(9,side*-23,0);

    void Maps789(Action<Vector3,float,float,int,int,int,int,float> screen)
    {
        foreach(int side in new[]{-1,1}){
            screen(V(side*1.13f,.619f,28.592f),.453f,.304f,side<0?0:960,0,320,240,0);
            screen(V(side*.535f,.619f,28.592f),.453f,.304f,side<0?640:1280,0,320,240,0);
            screen(V(side*1.173f,1.027f,28.3805f),.041f,.007f,side<0?1502:1548,254,42,8,0);
            screen(V(side*.728f,.997f,28.368f),.079f,.017f,side<0?1280:1390,254,108,25,0);
        }
        screen(V(-.067f,.3604f,27.225f),.135f,.030f,678,247,160,41,90);
        for(int seat=0;seat<2;seat++)
            screen(CduOrigin789+CduTilt789*V((seat*2-1)*.104f,0,-.0302f),.204f,.358f,
                1600+seat*224,0,220,306,CduAngle789);
        screen(V(0,.630f,28.548f),.174f,.251f,492,6,145,194,0);
        screen(V(-.198f,.710f,28.620f),.121f,.104f,96,72,128,123,0);
        for(int i=0;i<3;i++)screen(V((i-1)*.307f,.998f,28.385f),.117f,.028f,84*(i+1),243,84,30,0);
    }

    void PoseDeck789(float pitch,float roll,float gear,float brake,float dt)
    {
        TwinColumnPose(columns789,GripArm789,-12*pitch,-75*roll);
        MoveStand777(brake,dt);
        PoseLighting789(Application.isPlaying?Mathf.Min(.1f,dt):1);
        if(gearHandle789)MoveLever737(gearHandle789,Mathf.Lerp(31,-31,gearRequest737<0?gear:gearRequest737),
            Application.isPlaying?Mathf.Min(.1f,dt):1,198);
    }
}
