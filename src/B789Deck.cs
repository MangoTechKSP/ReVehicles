using System;
using UnityEngine;

internal sealed partial class Jet
{
    const int Frame789=0x777d7b,ShellDeck789=0x9b9b90,Coaming789=0x353b38,HudGreen789=0x5ef0a3;
    readonly Transform[] columns789=new Transform[2];
    static readonly Vector3 GripArm789=V(0,.774f,-.114f);
    Transform throttle789,gearHandle789,speedBrake789,flapHandle789;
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
        Frame(V(0,.408f,28.306f),.482f,.303f,Quaternion.Euler(29,0,0));
        Frame(V(0,.685f,28.645f),.161f,.138f,Quaternion.identity);

        for(int knob=0;knob<3;knob++){
            float x=(knob-1)*.307f;
            var p=V(x,.941f,28.393f);
            CastPanel(0x30373b,p+V(0,.038f,.010f),V(.223f,.134f,.026f),Quaternion.identity,.007f);
            CastPanel(Bakelite,p+V(0,.057f,-.004f),V(.126f,.035f,.005f),Quaternion.identity,.002f);
            Dial(p.x,p.y,p.z-.006f,.023f,0xaeb5ad);
            string label=knob==0?"GS":knob==1?"HDG":"ALT";
            Legend(label,p+V(0,.091f,-.006f),.012f,Letter);
            Hot(knob==0?Command.Speed:knob==1?Command.Heading:Command.Altitude,label,p+V(0,0,-.026f),V(.083f,.076f,.054f));
        }
        Push757(V(-.367f,.436f,28.413f),V(.075f,.047f,.044f),0x667572,"STAT",Command.Panel);
        Push757(V(.361f,.436f,28.409f),V(.077f,.044f,.048f),0x655c53,"NAV",Command.Navigation);
        CastPanel(Frame789,V(0,.064f,27.653f),V(.729f,.733f,1.616f),Quaternion.identity,.059f);
        foreach(int side in new[]{-1,1}){
            var p=V(side*.159f,.427f,28.014f);
            var q=Quaternion.Euler(19,0,0);
            CastPanel(0x505a58,p,V(.287f,.090f,.242f),q,.029f);
            CastPanel(0x838c86,p+q*V(0,.053f,.028f),V(.109f,.043f,.111f),q,.019f);
            for(int j=0;j<5;j++)Box(0x91988c,p+q*V((j-2)*.044f,.056f,-.065f),V(.031f,.016f,.045f),q);
            Push757(V(side*.090f,.444f,27.539f),V(.106f,.051f,.062f),0x71695a,
                side<0?"FUEL L":"FUEL R",side<0?Command.Fuel757L:Command.Fuel757R);
            Push757(V(side*.161f,.393f,27.298f),V(.074f,.038f,.065f),0x637a79,
                side<0?"COM -":"COM +",side<0?Command.RadioDown:Command.RadioUp);
        }
        Push757(V(0,.389f,27.306f),V(.124f,.038f,.069f),0x657d79,"ATC SEND",Command.Send);
        Push757(V(0,.389f,27.146f),V(.105f,.041f,.068f),0x7a6857,"PARK",Command.Brake);
        Push757(V(0,.389f,26.979f),V(.106f,.042f,.062f),0x596d66,"START",Command.Engine);

        TrimPanels789();
        Overhead789();
        Push757(V(-.293f,1.855f,27.451f),V(.106f,.041f,.061f),0x665f51,"BEACON",Command.Beacon);
        Push757(V(.294f,1.855f,27.455f),V(.109f,.042f,.059f),0x6b6354,"STROBE",Command.Strobe757);
        Push757(V(-.293f,1.832f,27.658f),V(.106f,.041f,.059f),0x6d6658,"LAND",Command.Landing);
        Push757(V(.294f,1.832f,27.661f),V(.112f,.040f,.064f),0x6c6c61,"TAXI",Command.Taxi);
        Push757(V(.294f,1.812f,27.848f),V(.115f,.040f,.069f),0x696961,"WING",Command.Inspect757);
        Push757(V(.294f,1.785f,28.038f),V(.119f,.043f,.061f),0x656d65,"CABIN",Command.Lights);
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
            Ball(0x9c3f35,grip+V(side*.169f,.134f,-.021f),V(.019f,.016f,.016f),16);
            Hot(Command.Disconnect,"Autopilot disconnect",grip+V(side*.172f,.129f,-.026f),V(.065f,.062f,.052f),wheel);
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

        var throttle=V(0,.460f,27.865f);
        throttle789=Begin("787 thrust levers",deck,throttle);
        for(int s=-1;s<=1;s+=2){
            var p=throttle+V(s*.062f,.144f,-.021f);
            ThrottleGrip(throttle789,p,V(.115f,.061f,.109f));
            Rod(Al,throttle+V(s*.062f,0,0),p,.018f,15);
            CastPanel(0x525b57,p,V(.117f,.061f,.109f),Quaternion.identity,.019f);
            Rod(0xa6ada7,p+V(0,.028f,.028f),p+V(0,.068f,.020f),.010f,14);
        }
        var brake=V(-.239f,.438f,27.865f);
        speedBrake789=Begin("787 speed brake lever",deck,brake);
        Rod(Al,brake,brake+V(0,.149f,-.060f),.016f,13);
        CastPanel(0x83908a,brake+V(0,.151f,-.061f),V(.087f,.043f,.047f),Quaternion.identity,.013f);
        Hot(Command.Spoilers,"Speed brake",brake+V(0,.153f,-.064f),V(.087f,.072f,.088f),speedBrake789);
        var flap=V(.239f,.438f,27.865f);
        flapHandle789=Begin("787 flap selector",deck,flap);
        Rod(Al,flap,flap+V(0,.142f,-.041f),.016f,15);
        CastPanel(0xc9c9bb,flap+V(0,.145f,-.041f),V(.093f,.042f,.055f),Quaternion.identity,.013f);
        Hot(Command.FlapDown,"Extend flaps",flap+V(0,.151f,-.043f),V(.098f,.062f,.071f),flapHandle789);
        Begin("787 flap retract key",deck,Vector3.zero);
        Push757(flap+V(.027f,.001f,-.219f),V(.080f,.036f,.054f),0xa3aaa3,"UP",Command.FlapUp);
        var gear=V(.332f,.566f,28.614f);
        gearHandle789=Begin("787 gear handle",deck,gear);
        Rod(Al,gear,gear+V(0,-.041f,-.126f),.017f,17);
        Rod(0xbabcb1,gear+V(-.041f,-.043f,-.128f),gear+V(.041f,-.043f,-.128f),.036f,23);
        Hot(Command.Gear,"Landing gear",gear+V(0,-.043f,-.128f),V(.112f,.089f,.086f),gearHandle789);
        Flush();
        cockpitFinish=flightDeckFinish=false;
        BuildHud789(deck);
        AddScreens(deck);
    }

    void TrimPanels789()
    {
        const int plate=0x414a49, key=0x333c3b, ink=0xd4d8ce;
        var q=Quaternion.Euler(77,0,0);
        for(int side=-1;side<=1;side+=2){
            var p=V(side*.249f,.421f,27.493f);
            CastPanel(plate,p,V(.196f,.237f,.030f),q,.018f);
            CastPanel(0x293f43,p+q*V(0,-.067f,-.019f),V(.141f,.051f,.012f),q,.009f);
            Legend(side<0?"VHF L":"VHF R",p+q*V(0,-.073f,-.026f),.014f,0x9bc0b4,77);
            for(int row=0;row<2;row++)
            for(int col=-1;col<=1;col++){
                var at=p+q*V(col*.049f,.008f+row*.047f,-.019f);
                CastPanel(key,at,V(.035f,.032f,.017f),q,.006f);
                Legend((3*row+col+2).ToString(),at+q*V(0,0,-.009f),.011f,ink,77);
            }
            var control=V(side*.239f,.416f,27.694f);
            CastPanel(plate,control,V(.182f,.165f,.031f),q,.019f);
            var rest=control+q*V(0,-.007f,-.022f);
            Ball(0x64716b,rest,V(.052f,.020f,.034f),19);
            CastPanel(0x515b56,rest+q*V(0,.050f,-.006f),V(.115f,.022f,.015f),q,.007f);
            var trim=V(side*.277f,.894f,28.392f);
            CastPanel(0x383f3c,trim,V(.264f,.031f,.017f),Quaternion.identity,.006f);
            for(int n=-1;n<=1;n++){
                var at=trim+V(n*.070f,0,-.013f);
                CastPanel(key,at,V(.054f,.025f,.018f),Quaternion.identity,.004f);
                Legend(n==-1?"LNAV":n==0?"VNAV":"HOLD",at+V(0,0,-.010f),.010f,ink);
            }
        }
        var rail=V(0,.448f,27.863f);
        CastPanel(plate,rail,V(.295f,.071f,.344f),Quaternion.identity,.020f);
        for(int side=-1;side<=1;side+=2){
            var at=rail+V(side*.061f,.039f,0);
            CastPanel(0x1d2828,at,V(.027f,.011f,.295f),Quaternion.identity,.005f);
            foreach(float z in new[]{-.121f,-.083f,.104f,.133f})
                Box(ink,at+V(side*.027f,.006f,z),V(.026f,.0015f,.0027f));
        }
    }

    void Overhead789()
    {
        const float tilt=-78;
        const int ink=0xd1d3bd;
        var panelAngle=Quaternion.Euler(tilt,0,0);
        CastPanel(0x6c7571,V(0,2.033f,28.125f),V(1.020f,.094f,1.577f),Quaternion.Euler(12,0,0),.039f);
        string[,] labels={
            {"EXT LT","APU","EXT LT"}, {"LAND","ELEC","TAXI"},
            {"GEN L","ELEC","WING"}, {"FUEL L","FUEL","CABIN"},
            {"HYD L","HYD","HYD R"}, {"ENG L","ANTI ICE","ENG R"},
            {"AIR L","AIR","AIR R"}, {"TEMP","PRESS","VENT"}
        };
        for(int row=0;row<8;row++)
        for(int col=-1;col<=1;col++){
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
        screen(V(0,.411f,28.286f),.466f,.289f,492,6,145,194,29);
        screen(V(0,.685f,28.609f),.139f,.120f,96,72,128,123,0);
        for(int i=0;i<3;i++)screen(V((i-1)*.307f,.998f,28.385f),.117f,.028f,84*(i+1),243,84,30,0);
    }

    void PoseDeck789(float pitch,float roll,float gear,float brake,float flap)
    {
        TwinColumnPose(columns789,GripArm789,-12*pitch,-75*roll);
        if(throttle789)throttle789.localRotation=Quaternion.Euler(29*leverThrust,0,0);
        if(gearHandle789)gearHandle789.localRotation=Quaternion.Euler(Mathf.Lerp(-34,36,gear),0,0);
        if(speedBrake789)speedBrake789.localRotation=Quaternion.Euler(-43*brake,0,0);
        if(flapHandle789)flapHandle789.localRotation=Quaternion.Euler(-46*flap,0,0);
    }
}
