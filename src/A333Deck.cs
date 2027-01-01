using System;
using UnityEngine;

internal sealed partial class Jet
{
    const int BlueGray333=0x637489,Panel333=0x57687a,Button333=0x39444e,Ink333=0xd5dbe3;
    readonly Transform[] sticks333=new Transform[2];
    Transform thrust333,flaps333,brake333,gearLever333;
    internal Airbus333Fuel a333FuelDisplay;
    Command ecam333=Command.EcamFlight;

    internal void SelectEcam333(Command page){ecam333=page;nextInstrument=0;}

    void Ecam333()
    {
        Fill(320,0,160,160,Cb);
        Fill(480,0,160,160,Cb);
        for(int i=0;i<2;i++){
            int x=361+78*i;
            float rpm=N1757[i];
            float epr=enginesOn?1+.765f*rpm*rpm:1;
            Word(x-11,142,"EPR",Cw,2);
            Arc(x,102,28,-.57f,Mathf.PI+.54f,Cw);
            float angle=Mathf.Lerp(Mathf.PI+.52f,-.53f,rpm);
            Trace(x,102,x+27*Mathf.Cos(angle),102+27*Mathf.Sin(angle),Cg);
            Word(x-20,67,epr.ToString("0.00",System.Globalization.CultureInfo.InvariantCulture),Cg,2);
            Word(x-11,50,"N1",Cw,2);
            Word(x-13,33,Mathf.RoundToInt(100*rpm).ToString("00"),Cg,2);
        }
        int slot=FlapSelector<0?Mathf.Clamp(Mathf.RoundToInt(indicatedFlaps*5)-1,0,4):Mathf.Clamp(FlapSelector,0,4);
        string setting=slot==1&&indicatedFlaps>.3f?"1+F":Airbus333.Flaps[slot];
        Word(328,12,Reverse333>.02f?"REV "+(Reverse333>.94f?"DEPLOYED":"TRANS"):"FLAPS "+setting,
            Reverse333>.02f?Ca:Cg,2);
        if(ecam333==Command.EcamEng){
            Word(501,135,"ENGINE",Cw,2);
            Word(490,103,"FUEL FLOW KG/H",Cw,1);
            for(int i=0;i<2;i++)Word(506+75*i,74,Mathf.RoundToInt(FuelFlow757[i]).ToString("0000"),Cg,2);
            Word(491,45,"PW4168A",Cw,2);
        }else if(ecam333==Command.EcamDoor){
            Word(516,136,"DOOR",Cw,2);
            Word(491,89,indicatedDoor>.01f?"DOORS OPEN":"DOORS CLOSED",indicatedDoor>.01f?Ca:Cg,2);
        }else if(ecam333==Command.EcamWheel){
            Word(514,136,"WHEEL",Cw,2);
            Word(496,91,indicatedGear>=.998f?"GEAR DOWN":indicatedGear>.002f?"TRANSIT":"GEAR UP",Cg,2);
            Word(496,56,parked?"PARK BRAKE":"BRAKE OFF",parked?Ca:Cg,2);
        }else if(ecam333==Command.EcamStatus){
            Word(512,137,"STATUS",Cw,2);
            Word(491,95,"TRIM FUEL KG",Cw,2);
            Word(511,71,Mathf.RoundToInt((float)(a333FuelDisplay?.Trim??0)).ToString("0000"),Cg,2);
            Word(491,40,a333FuelDisplay?.Transfer??"AUTO",Cg,1);
        }else{
            Word(512,136,"F/CTL",Cw,2);
            Word(490,106,"SLAT "+Mathf.RoundToInt(Airbus333.Leading(indicatedFlaps)),Cg,2);
            Word(490,78,"FLAP "+Mathf.RoundToInt(Airbus333.Trailing(indicatedFlaps)),Cg,2);
            Word(490,50,"THS "+Trim333.ToString("0.0",System.Globalization.CultureInfo.InvariantCulture),Cg,2);
        }
    }

    void Deck333()
    {
        var deck=Begin("A330 flight deck",cabin,Vector3.zero);
        cockpitFinish=flightDeckFinish=true;
        float floor=Airbus333.Floor(Airbus333Seats.PilotZ);
        NoseInterior333(floor);
        for(int side=-1;side<=1;side+=2)
        for(int pane=0;pane<3;pane++){
            int k=pane;
            Vector3 Trim(float u,float v,bool top)
            {
                float edge=Mathf.Lerp(cockpitGlass333[k,top?2:1],cockpitGlass333[k+1,top?2:1],u);
                float station=k==0?Mathf.Lerp(1.53f,cockpitGlass333[1,0],u):
                    Mathf.Lerp(cockpitGlass333[k,0],cockpitGlass333[k+1,0],u);
                float y=top?Mathf.Lerp(edge,Section333(station,4)-.009f,v):Mathf.Lerp(floor,edge,v);
                return GlassPoint333(side,k,u,y,.121f);
            }
            Grid(0xa3a89f,24,14,(u,v)=>Trim(u,v,true),side>0);
            Grid(BlueGray333,24,12,(u,v)=>Trim(u,v,false),side>0);
            Rod(0x8c979a,Trim(1,1,false),Trim(1,0,true),.040f,18);
        }
        for(int side=-1;side<=1;side+=2)
            Grid(0xa7aba5,26,23,(u,v)=>{
                float station=Mathf.Lerp(1.83f,4.46f,u),cap=Section333(station,4);
                return Skin333(side,station,Mathf.Lerp(1.545f,cap,Mathf.Sin(v*Mathf.PI*.5f)),.125f);
            },side>0);
        for(int side=-1;side<=1;side+=2)
            Grid(0xaeb0a8,30,8,(u,v)=>{
                float edge=Mathf.Lerp(cockpitGlass333[0,2],cockpitGlass333[1,2],u);
                var lip=GlassPoint333(side,0,u,edge+.012f,.114f);
                float station=Mathf.Max(1.88f,Airbus333.Station(lip.z)+.29f);
                var crown=Skin333(side,station,Mathf.Min(Section333(station,4),edge+.220f),.124f);
                crown.x=Mathf.Lerp(0,crown.x,Mathf.Min(1,u*6));
                return Vector3.Lerp(lip,crown,v);
            },side>0);
        var bottom=GlassPoint333(1,0,0,.514f,.084f);
        var mullionTop=GlassPoint333(1,0,0,1.550f,.084f);
        Rod(0x87908f,bottom-Vector3.forward*.033f,mullionTop-Vector3.forward*.033f,.042f,19);
        CastPanel(BlueGray333,V(0,.389f,29.347f),V(3.147f,.97f,.224f),Quaternion.Euler(-4,0,0),.093f);
        CastPanel(Panel333,V(0,-.142f,29.404f),V(2.972f,.561f,.127f),Quaternion.identity,.074f);
        foreach(int side in new[]{-1,1})
            Grid(0x303940,29,18,(u,v)=>V(side*1.696f*u,.904f-.205f*u*u+.07f*v,
                29.116f+.485f*v-.252f*u*u),side<0);
        CastPanel(Panel333,V(0,.829f,29.047f),V(2.36f,.170f,.182f),Quaternion.identity,.034f);

        void Display(Vector3 p,float width,float height,int paint)
        {
            CastPanel(0x414c58,p+Vector3.forward*.034f,V(width+.060f,height+.054f,.073f),Quaternion.identity,.031f);
            CastPanel(paint,p,V(width+.014f,height+.015f,.023f),Quaternion.identity,.008f);
            for(int x=-1;x<=1;x+=2)
            for(int y=-1;y<=1;y+=2)
                Fastener(p+V(x*(width*.5f+.021f),y*(height*.5f+.019f),-.011f),.0065f);
        }
        foreach(int side in new[]{-1,1}){
            Display(V(side*1.125f,.483f,29.196f),.407f,.336f,0x1d2833);
            Display(V(side*.626f,.483f,29.196f),.407f,.336f,0x1d2833);
            var e=V(side*.780f,.818f,28.958f);
            Dial(e.x,e.y,e.z,.031f,0x9faab0);
            Legend("BARO",e+V(0,.047f,-.020f),.014f,Ink333);
            var w=V(side*1.002f,.801f,28.947f);
            Dial(w.x,w.y,w.z,.024f,0x8b9a9f);
            Legend("RANGE",w+V(0,.035f,-.016f),.012f,Ink333);
            Push757(V(side*.353f,.813f,28.947f),V(.078f,.043f,.040f),0x5c7769,"AP",Command.AP);
            Push757(V(side*.526f,.813f,28.955f),V(.091f,.041f,.040f),Button333,"DISC",Command.Disconnect);
            CastPanel(0x63798b,V(side*1.538f,-.178f,28.290f),V(.423f,.644f,1.441f),Quaternion.Euler(0,side*12,0),.059f);
            CastPanel(0x415666,V(side*1.564f,.148f,28.132f),V(.301f,.051f,1.171f),Quaternion.Euler(0,side*12,0),.028f);
            var tiller=V(side*1.575f,.205f,28.492f);
            Rod(0x4b555b,tiller,tiller+Vector3.up*.047f,.067f,19);
            CastPanel(0x2a363e,tiller+V(0,.059f,-.036f),V(.091f,.052f,.156f),Quaternion.Euler(side*13,0,0),.022f);
            for(int j=0;j<4;j++){
                var panel=V(side*1.531f,.188f,28.186f-.138f*j);
                CastPanel(0x70808c,panel,V(.148f,.028f,.106f),Quaternion.identity,.016f);
                Rod(Al,panel,panel+V(0,.045f,.012f),.008f,11);
            }
            for(int k=-1;k<=1;k+=2){
                var pedal=V(side*.761f+k*.144f,floor+.194f,29.247f);
                CastPanel(0x7b878e,pedal,V(.169f,.238f,.036f),Quaternion.Euler(22,0,0),.017f);
                for(int a=0;a<6;a++)Box(0x9ca9a8,pedal+Quaternion.Euler(22,0,0)*V(0,.086f-a*.033f,-.023f),V(.139f,.009f,.017f),Quaternion.Euler(22,0,0));
            }
        }
        Display(V(0,.512f,29.192f),.366f,.254f,0x202b32);
        Display(V(0,.225f,29.138f),.366f,.245f,0x203039);
        Display(V(-.304f,.566f,29.187f),.116f,.117f,0x1e2d32);
        for(int i=0;i<3;i++){
            float x=(i-1)*.219f;
            var p=V(x,.802f,28.925f);
            Dial(p.x,p.y,p.z,.031f,0xa0abb0);
            Hot(i==0?Command.Speed:i==1?Command.Heading:Command.Altitude,i==0?"Speed":i==1?"Heading":"Altitude",p-Vector3.forward*.029f,V(.086f,.088f,.071f));
        }
        Push757(V(.279f,.292f,29.102f),V(.089f,.046f,.059f),0x544d49,"BRK",Command.Brake);

        CastPanel(BlueGray333,V(0,-.150f,27.985f),V(.672f,.830f,1.620f),Quaternion.identity,.069f);
        CastPanel(BlueGray333,V(0,-.242f,28.907f),V(.661f,.651f,.406f),Quaternion.identity,.046f);
        for(int side=-1;side<=1;side+=2){
            var pos=V(.175f*side,.278f,28.465f);
            var q=Quaternion.Euler(53,0,0);
            CastPanel(Button333,pos,V(.296f,.362f,.041f),q,.016f);
            CastPanel(0x242d38,pos+q*V(0,.094f,-.025f),V(.184f,.122f,.012f),q,.010f);
            for(int row=0;row<5;row++)
            for(int col=0;col<5;col++){
                var key=pos+q*V((col-2)*.047f,-.135f+row*.034f,-.032f);
                CastPanel(0x565f68,key,V(.033f,.026f,.019f),q,.004f);
                if(row<=1||col==0)Legend(((col+3*row)%10).ToString(),key+q*Vector3.back*.010f,.011f,Ink333,53);
            }
            var radio=V(.161f*side,.306f,27.697f);
            CastPanel(0x293643,radio,V(.293f,.038f,.292f),Quaternion.identity,.013f);
            Push757(radio+V(-.063f,.029f,.044f),V(.091f,.032f,.079f),0x565e64,"COM -",Command.RadioDown);
            Push757(radio+V(.063f,.029f,.044f),V(.091f,.032f,.079f),0x565e64,"COM +",Command.RadioUp);
            Push757(radio+V(0,.027f,-.068f),V(.091f,.032f,.064f),0x514f51,"TX",Command.Send);
        }
        foreach(var key in new[]{
            new KeyValuePair333("ENG",Command.EcamEng),new KeyValuePair333("DOOR",Command.EcamDoor),
            new KeyValuePair333("WHEEL",Command.EcamWheel),new KeyValuePair333("F/CTL",Command.EcamFlight),
            new KeyValuePair333("STS",Command.EcamStatus)}){
            int i=(int)key.Command-(int)Command.EcamEng;
            Push757(V((i-2)*.116f,.285f,28.377f),V(.086f,.038f,.071f),Button333,key.Text,key.Command);
        }
        Push757(V(-.122f,.306f,27.403f),V(.086f,.041f,.063f),Button333,"FUEL L",Command.Fuel757L);
        Push757(V(.122f,.306f,27.403f),V(.086f,.041f,.063f),Button333,"FUEL R",Command.Fuel757R);
        Push757(V(0,.292f,27.216f),V(.103f,.042f,.065f),0x695f53,"PARK",Command.Brake);

        Overhead333();
        Flush();

        for(int side=-1;side<=1;side+=2){
            var chair=Begin("A330 pilot seat "+side,deck,Vector3.zero);
            CrewChair(side);Flush();chair.localPosition=V(side*.197f,floor+.428f,Airbus333Seats.PilotZ-17.55f);
            var ball=V(side*1.405f,.027f,28.035f);
            sticks333[side<0?0:1]=Begin("A330 sidestick "+side,deck,ball);
            Ball(0x29323b,ball,V(.102f,.076f,.103f),24);
            Rod(0x464f59,ball,ball+V(.043f*side,.224f,.027f),.034f,19);
            CastPanel(0x333e45,ball+V(side*.051f,.237f,.034f),V(.078f,.124f,.071f),
                Quaternion.Euler(13,side*15,side*8),.024f);
            Ball(0xa54546,ball+V(side*.047f,.281f,-.007f),V(.025f,.019f,.018f),16);
            Hot(Command.Disconnect,"Sidestick priority / disconnect",ball+V(side*.048f,.279f,-.019f),
                V(.065f,.057f,.043f),sticks333[side<0?0:1]);
        }

        Push757(V(0,.326f,28.013f),V(.100f,.039f,.062f),Button333,"REV",Command.OriginalReverse);
        var control=V(0,.306f,28.093f);
        thrust333=Begin("A330 thrust quadrant",deck,control);
        for(int i=-1;i<=1;i+=2){
            var p=control+V(i*.078f,.217f,-.028f);
            Rod(Al,control+V(i*.078f,0,0),p,.019f,17);
            CastPanel(0x575f63,p,V(.138f,.059f,.122f),Quaternion.identity,.022f);
            Rod(0xadada4,p+V(0,.024f,-.051f),p+V(0,.052f,-.070f),.012f,12);
        }
        var brake=control+V(-.254f,-.015f,0);
        brake333=Begin("A330 speedbrake handle",deck,brake);
        Rod(Al,brake,brake+V(0,.179f,-.083f),.017f,13);
        Ball(0xc3c1b6,brake+V(0,.188f,-.091f),V(.054f,.035f,.061f),20);
        Hot(Command.Spoilers,"Speed brake",brake+V(0,.185f,-.087f),V(.112f,.091f,.111f),brake333);
        var flap=control+V(.254f,-.015f,0);
        flaps333=Begin("A330 flap lever",deck,flap);
        Rod(Al,flap,flap+V(0,.171f,-.058f),.017f,15);
        CastPanel(0xc5c5bc,flap+V(0,.176f,-.059f),V(.096f,.041f,.073f),Quaternion.identity,.014f);
        Hot(Command.FlapDown,"Flaps extend",flap+V(0,.180f,-.062f),V(.113f,.083f,.096f),flaps333);
        Begin("A330 flap retract key",deck,Vector3.zero);
        Push757(flap+V(0,.024f,-.188f),V(.086f,.046f,.068f),Button333,"UP",Command.FlapUp);
        var gear=V(.328f,.507f,29.116f);
        gearLever333=Begin("A330 landing gear selector",deck,gear);
        Rod(Al,gear,gear+V(0,-.011f,-.092f),.013f,14);
        Rod(0xd0d1c2,gear+V(-.028f,-.013f,-.093f),gear+V(.028f,-.013f,-.093f),.031f,20);
        Hot(Command.Gear,"Landing gear",gear+V(0,-.018f,-.106f),V(.103f,.079f,.093f),gearLever333);
        Flush();
        cockpitFinish=flightDeckFinish=false;
        AddScreens(deck);
    }

    readonly struct KeyValuePair333
    {
        internal readonly string Text;
        internal readonly Command Command;
        internal KeyValuePair333(string text,Command command){Text=text;Command=command;}
    }

    void Overhead333()
    {
        var q=Quaternion.Euler(-79,0,0);
        CastPanel(0x72828a,V(0,1.958f,28.519f),V(1.001f,.102f,1.703f),Quaternion.Euler(11,0,0),.037f);
        string[,] panels={{"LDG L","EXT LT","LDG R"},{"FUEL","ELEC","FUEL"},
            {"HYD","APU","HYD"},{"ANTI ICE","AIR","ANTI ICE"},{"ENG","VENT","ENG"},{"CABIN","PRESS","SEAT BLT"}};
        for(int row=0;row<6;row++)
        for(int col=-1;col<=1;col++){
            var p=V(col*.285f,1.886f-row*.044f,27.853f+.221f*row);
            CastPanel(0x4a5d6c,p,V(.264f,.195f,.029f),q,.011f);
            Legend(panels[row,col+1],p+q*V(0,.067f,-.019f),.016f,Ink333,-79);
            for(int n=-1;n<=1;n++){
                var at=p+q*V(n*.067f,-.031f,-.023f);
                if(row==0||row==5){
                    Rod(Al,at,at+q*V(0,.009f,-.040f),.010f,13);
                    Ball(0xabb7b5,at+q*V(0,.009f,-.039f),V(.014f,.017f,.013f),12);
                }else{
                    CastPanel(Button333,at,V(.045f,.048f,.022f),q,.007f);
                    Box(n==0?0x90a7ad:0x819b8d,at+q*V(0,.009f,-.012f),V(.030f,.008f,.002f),q);
                }
            }
        }
        Push757(V(-.279f,1.779f,27.850f),V(.101f,.038f,.066f),0x69706e,"LAND",Command.Landing);
        Push757(V(.286f,1.778f,27.850f),V(.099f,.037f,.064f),0x6e7068,"TAXI",Command.Taxi);
        Push757(V(-.279f,1.734f,28.072f),V(.098f,.040f,.063f),0x6f6360,"BEACON",Command.Beacon);
        Push757(V(.286f,1.733f,28.071f),V(.100f,.039f,.064f),0x5e6663,"STROBE",Command.Strobe757);
        Push757(V(-.279f,1.692f,28.295f),V(.098f,.042f,.066f),0x606862,"WING",Command.Inspect757);
        Push757(V(.286f,1.690f,28.297f),V(.098f,.040f,.064f),0x6c6d69,"CABIN",Command.Lights);
    }

    void Screens333(Action<Vector3,float,float,int,int,int,int,float> screen)
    {
        for(int side=-1;side<=1;side+=2){
            screen(V(side*1.125f,.483f,29.178f),.400f,.329f,side<0?0:960,0,320,240,0);
            screen(V(side*.626f,.483f,29.178f),.400f,.329f,640,0,320,240,0);
            screen(V(side*.175f,.278f,28.465f)+Quaternion.Euler(53,0,0)*V(0,.094f,-.032f),
                .177f,.116f,440,242,156,78,53);
        }
        screen(V(0,.512f,29.173f),.358f,.248f,320,0,160,160,0);
        screen(V(0,.225f,29.120f),.358f,.239f,480,0,160,160,0);
        screen(V(-.304f,.566f,29.172f),.108f,.108f,96,72,128,123,0);
        for(int i=0;i<3;i++)
            screen(V((i-1)*.219f,.877f,28.941f),.112f,.026f,84*(i+1),243,84,30,0);
    }

    void PoseDeck333(float pitch,float roll,float gear,float flap,float brake)
    {
        foreach(var stick in sticks333)if(stick)stick.localRotation=Quaternion.Euler(-19*pitch,0,18*roll);
        if(thrust333)thrust333.localRotation=Quaternion.Euler(29*leverThrust-13*Reverse333,0,0);
        if(flaps333)flaps333.localRotation=Quaternion.Euler(-38*flap,0,0);
        if(brake333)brake333.localRotation=Quaternion.Euler(-41*brake,0,0);
        if(gearLever333)gearLever333.localRotation=Quaternion.Euler(Mathf.Lerp(-39,39,gear),0,0);
    }
}
