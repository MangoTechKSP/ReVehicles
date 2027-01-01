using System;
using UnityEngine;

internal sealed partial class Jet
{
    const int BlueGray333=0x637489,Panel333=0x57687a,Button333=0x39444e,Ink333=0xd5dbe3;
    readonly Transform[] sticks333=new Transform[2];
    Transform thrust333,flaps333,brake333,gearLever333;
    readonly Transform[] reverseLatch333=new Transform[2];
    readonly Vector3[] reversePin333=new Vector3[2];
    internal Airbus333Fuel a333FuelDisplay;
    Command ecam333=Command.EcamFlight;

    internal void SelectEcam333(Command page){ecam333=page;if(avionics333!=null){avionics333.Fuel=false;avionics333.Extra=0;}nextInstrument=0;}

    void Ecam333()
    {
        Fill(320,0,160,160,Cb);
        Fill(480,0,160,160,Cb);
        for(int i=0;i<2;i++){
            int x=361+78*i;
            float rpm=N1757[i];
            float epr=enginesOn&&(Power757Cutoff&(1<<i))==0?1+.765f*rpm*rpm:1;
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
        avionics333=new Controls333();
        if(services333==null)services333=new Airbus333Services();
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
        Glareshield333();
        Push757(V(.279f,.292f,29.102f),V(.089f,.046f,.059f),0x544d49,"BRK",Command.Brake);

        CastPanel(BlueGray333,V(0,-.150f,27.985f),V(.672f,.830f,1.620f),Quaternion.identity,.069f);
        CastPanel(BlueGray333,V(0,-.242f,28.907f),V(.661f,.651f,.406f),Quaternion.identity,.046f);
        ConsoleKeys333();
        CastPanel(Panel333,V(0,.266f,27.398f),V(.613f,.018f,.335f),Quaternion.identity,.007f);
        Keycap388(V(-.122f,.276f,27.403f),.086f,.046f,"FUEL L",Command.Fuel757L,0,90);
        Keycap388(V(.122f,.276f,27.403f),.086f,.046f,"FUEL R",Command.Fuel757R,0,90);
        Keycap388(V(0,.276f,27.288f),.103f,.052f,"PARK",Command.Brake,0,90,-1,0x695f53);
        CastPanel(Panel333,V(0,.267f,28.056f),V(.624f,.026f,.392f),Quaternion.identity,.011f);
        // Slotted quadrant with fixed idle, climb, flex and takeoff marks.
        for(int side=-1;side<=1;side+=2){
            var slot=V(.078f*side,.283f,28.067f);
            CastPanel(0x252a2d,slot,V(.054f,.009f,.333f),Quaternion.identity,.004f);
            for(int edge=-1;edge<=1;edge+=2)
                Box(0x778da0,slot+V(edge*.030f,.006f,0),V(.005f,.008f,.334f));
            var line=slot+V(side*.046f,.007f,.008f);
            Rod(Ink333,line-V(0,0,.118f),line+V(0,0,.134f),.001f,7);
            int index=0;
            foreach(string mark in new[]{"REV","0","CL","FLX","TO GA"}){
                float dz=new[]{-.118f,-.054f,.036f,.085f,.134f}[index++];
                var p=line+V(0,0,dz);
                Rod(Ink333,p,p+V(side*.009f,0,0),.0013f,8);
                Legend(mark,p+V(side*.032f,0,0),.009f,Ink333,90);
            }
        }
        Keycap388(V(.254f,.281f,27.905f),.086f,.046f,"UP",Command.FlapUp,0,90);

        Overhead333(deck);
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
            FlightGrip(sticks333[side<0?0:1],ball+V(.046f*side,.216f,.031f),V(.076f,.094f,.072f),side);
            Ball(0xa54546,ball+V(side*.047f,.281f,-.007f),V(.025f,.019f,.018f),16);
            Hot(Command.Disconnect,"Sidestick priority / disconnect",ball+V(side*.048f,.279f,-.019f),
                V(.065f,.057f,.043f),sticks333[side<0?0:1]);
        }

        var control=V(0,.306f,28.093f);
        thrust333=Begin("A330 thrust quadrant",deck,control);
        for(int i=-1;i<=1;i+=2){
            var p=control+V(i*.078f,.217f,-.028f);
            ThrottleGrip(thrust333,p,V(.128f,.062f,.112f));
            CastPanel(0x20262a,p+V(0,-.112f,.014f),V(.037f,.236f,.059f),Quaternion.Euler(-7,0,0),.011f);
            CastPanel(0x262a2d,p,V(.138f,.059f,.122f),Quaternion.identity,.022f);
            Rod(0x393b3a,p-V(.066f,0,0),p+V(.066f,0,0),.034f,28);
            Rod(0x792e29,p+V(i*.068f,.001f,0),p+V(i*.075f,.001f,0),.011f,18);
            for(int edge=-1;edge<=1;edge+=2)
                Rod(Steel,p+V(edge*.022f,-.054f,-.03f),p+V(edge*.025f,-.054f,-.03f),.006f,14);
        }
        // Both handles request the same paired reverser circuit. Give each
        // its own moving grip so either seat can pick the nearer handle.
        for(int index=0;index<2;index++){
            int side=index==0?-1:1;
            var pin=control+V(side*.078f,.184f,-.074f);
            reversePin333[index]=pin-control;
            var latch=reverseLatch333[index]=Begin("A330 reverse latch "+index,deck,pin);
            var grip=pin+V(0,.026f,-.066f);
            for(int edge=-1;edge<=1;edge+=2){
                var a=V(.039f*edge,0,0);
                Rod(0x353c3e,pin+a,grip+a,.006f,15);
                Rod(Al,pin+a,pin+a+V(edge*.006f,0,0),.008f,14);
            }
            CastPanel(0x242729,grip,V(.115f,.026f,.036f),Quaternion.Euler(14,0,0),.009f);
            for(int j=-5;j<=5;j++)
                Rod(0x46494a,grip+V(j*.009f,.011f,-.012f),grip+V(j*.009f,.015f,.008f),.0012f,8);
            Hot(Command.OriginalReverse,"Reverse thrust levers",grip,V(.118f,.042f,.046f),latch);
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
        var gear=V(.328f,.507f,29.116f);
        gearLever333=Begin("A330 landing gear selector",deck,gear);
        Rod(Al,gear,gear+V(0,-.011f,-.092f),.013f,14);
        Rod(0xd0d1c2,gear+V(-.028f,-.013f,-.093f),gear+V(.028f,-.013f,-.093f),.031f,20);
        Hot(Command.Gear,"Landing gear",gear+V(0,-.018f,-.106f),V(.103f,.079f,.093f),gearLever333);
        Flush();
        cockpitFinish=flightDeckFinish=false;
        AddScreens(deck);
    }

    static readonly float[] lampX333={-.159f,-.080f,0,.080f,.159f,-.158f,-.070f};
    readonly Transform[] lightSwitches333=new Transform[7];
    void Overhead333(Transform deck)
    {
        // Front edge is closest to the windshield. Pitch the whole rack,
        // including its hit areas, markings and annunciator strips, together.
        const float angle=-79;
        var q=Quaternion.Euler(angle,0,0);
        var centre=V(0,1.897f,28.519f);
        Vector3 P(float x,float y,float raised=0)=>centre+q*V(x,y,-raised);
        void Mark(float x,float y,string label,float size=.010f)=>Legend(label,P(x,y,.0182f),size,Ink333,angle);
        void Stroke(float x,float y,float w,float h=.0015f)=>Box(Ink333,P(x,y,.0179f),V(w,h,.0007f),q);
        void Face(float x,float y,float width,float height,string label)
        {
            CastPanel(Panel333,P(x,y,.006f),V(width,height,.023f),q,.006f);
            Mark(x,y+height*.5f-.017f,label,.0115f);
            for(int u=-1;u<=1;u+=2)
            for(int v=-1;v<=1;v+=2)
                Fastener(P(x+u*(width*.5f-.010f),y+v*(height*.5f-.010f),.0178f),.0046f,angle);
        }
        void Service(float x,float y,string text,int channel,float width=.056f)
        {
            Keycap388(P(x,y,.020f),width,.040f,text,Command.Service333,channel,angle,32+channel,Button333);
        }
        void Toggle(float x,float y,string label,Command command,int lens)
        {
            var p=P(x,y,.019f);
            Mark(x,y+.037f,label,.009f);
            Rod(Seal333,p,p+q*Vector3.back*.005f,.019f,24);
            Rod(Steel,p+q*Vector3.back*.005f,p+q*Vector3.back*.009f,.0148f,18);
            Rod(0x191a1e,p+q*Vector3.back*.009f,p+q*Vector3.back*.011f,.011f,16);
            // The target stays on the socket while the lever rocks about it.
            Lamp388(p+q*V(0,-.032f,-.001f),.028f,.006f,angle,lens);
            Hot(command,label,p+q*Vector3.back*.030f,V(.052f,.047f,.055f));
        }

        CastPanel(Seal333,P(0,0,-.061f),V(1.001f,1.703f,.104f),q,.035f);
        for(int side=-1;side<=1;side+=2){
            Rod(0x465260,P(side*.238f,-.817f,.012f),P(side*.238f,.815f,.012f),.006f,16);
            Rod(Bakelite,P(side*.477f,-.817f),P(side*.477f,.815f),.011f,16);
            // Breaker strips with stepped guard rails.
            float x=side*.357f;
            Face(x,.590f,.211f,.431f,"C/B");
            for(int row=0;row<6;row++){
                float y=.715f-.055f*row;
                Stroke(x,y+.022f,.178f);
                for(int col=-2;col<=2;col++){
                    var p=P(x+col*.037f,y,.019f);
                    Rod(Steel,p,p+q*Vector3.back*.006f,.0136f,15);
                    Rod(0x12171e,p+q*Vector3.back*.006f,p+q*Vector3.back*.021f,.0108f,16);
                    Legend(((row*5+col+3)%100).ToString("00"),p+q*Vector3.back*.0215f,.0076f,Ink333,angle);
                }
            }
            Face(x,.263f,.211f,.200f,"AUDIO");
            for(int k=-1;k<=1;k+=2){
                var p=P(x+k*.047f,.246f,.018f);
                Rod(Bakelite,p,p+q*Vector3.back*.012f,.036f,28);
                for(int n=-3;n<=3;n++)
                    Box(0x444e54,p+q*V(0,n*.007f,-.013f),V(.051f-.003f*Mathf.Abs(n),.0028f,.002f),q);
            }
        }
        Face(0,.578f,.455f,.455f,"");
        Stroke(0,.651f,.441f,.001f);
        Mark(0,.630f,"EMERGENCY",.010f);
        for(int j=-1;j<=1;j+=2){
            Fastener(P(j*.213f,.675f,.018f),.0046f,angle);
            Fastener(P(j*.213f,.659f,.018f),.0046f,angle);
            for(int k=0;k<3;k++){
                var p=P(j*(.107f+k*.044f),.610f,.021f);
                Box(Seal333,p,V(.037f,.031f,.007f),q);
                CastPanel(0x303944,p+q*Vector3.back*.006f,V(.030f,.024f,.011f),q,.002f);
                Box(0x121619,p+q*V(0,.004f,-.012f),V(.023f,.006f,.001f),q);
            }
        }
        Mark(0,.399f,"EVACUATION",.014f);
        for(int side=-1;side<=1;side+=2){
            var p=P(side*.139f,.525f,.024f);
            Rod(Seal333,p,p+q*Vector3.back*.012f,.055f,30);
            Rod(Steel,p+q*Vector3.back*.012f,p+q*Vector3.back*.016f,.048f,30);
            Rod(0x172024,p+q*Vector3.back*.016f,p+q*Vector3.back*.018f,.045f,30);
            for(int k=-4;k<=4;k++)
                Box(0x63798b,p+q*V(k*.008f,0,-.019f),V(.004f,.071f-.006f*Mathf.Abs(k),.002f),q);
        }
        Keycap388(P(0,.577f,.020f),.096f,.046f,"GUIDE",Command.Guide,0,angle);
        Keycap388(P(0,.492f,.020f),.096f,.046f,"STATUS",Command.Panel,0,angle);

        Face(0,.260f,.455f,.158f,"FIRE");
        for(int side=-1;side<=1;side+=2){
            float x=side*.144f;
            int fire=side<0?20:21;
            for(int s=-1;s<=1;s+=2)
                Box(0xb63128,P(x+s*.054f,.253f,.036f),V(.009f,.082f,.039f),q);
            Box(0xb63128,P(x,.293f,.037f),V(.112f,.008f,.039f),q);
            Keycap388(P(x,.250f,.020f),.086f,.056f,side<0?"ENG 1":"ENG 2",Command.Service333,fire,angle,32+fire,0x7a2017);
        }
        Service(0,.251f,"TEST",22);
        Face(0,.108f,.455f,.128f,"HYD");
        for(int side=-1;side<=1;side+=2){
            Stroke(.077f*side,.098f,.002f,.074f);
            Stroke(.074f*side,-.392f,.002f,.044f);
        }
        for(int j=-1;j<=1;j++){
            Service(.142f*j,.098f,j<0?"GREEN":j==0?"BLUE":"YELLOW",j<0?18:j==0?23:19,.078f);
            Stroke(j*.142f,.063f,.044f);
        }
        Face(0,-.046f,.455f,.163f,"FUEL");
        for(int k=0;k<4;k++){
            float x=(k<2?k-2:k-1)*.084f;
            Service(x,-.058f,k<2?"L "+(k+1):"R "+(k-1),13+k);
            Stroke(x,-.092f,.0015f,.026f);
        }
        Stroke(0,-.105f,.340f);Service(0,-.058f,"X FEED",17,.066f);
        Face(0,-.225f,.455f,.183f,"ELEC");
        Service(-.138f,-.194f,"BAT 1",0);Service(.138f,-.194f,"BAT 2",1);
        Service(0,-.194f,"EXT PWR",4,.083f);
        Stroke(0,-.229f,.337f);
        Service(-.138f,-.268f,"GEN 1",2);Service(.138f,-.268f,"GEN 2",3);
        Service(0,-.268f,"APU GEN",7,.083f);
        Face(0,-.426f,.455f,.202f,"AIR");
        Service(-.136f,-.392f,"PACK 1",11,.072f);Service(.136f,-.392f,"PACK 2",12,.072f);
        Stroke(0,-.428f,.278f);
        Service(-.136f,-.474f,"BLEED 1",9,.077f);Service(.136f,-.474f,"BLEED 2",10,.077f);
        Service(0,-.474f,"APU BLEED",8,.088f);
        Face(0,-.600f,.455f,.131f,"EXT LT");
        Toggle(lampX333[0],-.603f,"STROBE",Command.Strobe757,56);
        Toggle(lampX333[1],-.603f,"BEACON",Command.Beacon,57);
        Toggle(lampX333[2],-.603f,"WING",Command.Inspect757,58);
        Toggle(lampX333[3],-.603f,"NAV",Command.Navigation,59);
        Toggle(lampX333[4],-.603f,"LAND",Command.Landing,60);
        Face(0,-.744f,.455f,.136f,"INT LT");
        Toggle(lampX333[5],-.747f,"TAXI",Command.Taxi,61);
        Toggle(lampX333[6],-.747f,"CABIN",Command.Lights,62);
        Keycap388(P(.080f,-.748f,.02f),.109f,.044f,"ENG START",Command.Engine,0,angle,63);
        Face(-.357f,.050f,.211f,.201f,"APU");
        Service(-.357f,.078f,"MASTER",5,.081f);Service(-.357f,.004f,"START",6,.081f);
        Face(.357f,.050f,.211f,.201f,"SYSTEMS");
        for(int k=0;k<3;k++)
            Keycap388(P(.357f,.092f-.055f*k,.020f),.086f,.039f,k==0?"ELEC":k==1?"AIR":"HYD",Command.Mode333,70+k,angle);
        for(int side=-1;side<=1;side+=2){
            Face(side*.357f,-.279f,.211f,.439f,"C/B");
            Face(side*.357f,-.567f,.211f,.128f,side<0?"RADIO":"LIGHTS");
            Face(side*.357f,-.722f,.211f,.167f,side<0?"AUDIO":"PANEL");
            for(int k=-1;k<=1;k+=2){
                var p=P(side*.357f+k*.044f,-.580f,.018f);
                var n=q*Vector3.back;
                Rod(Seal333,p,p+n*.008f,.023f,22);
                Rod(0xabb2ac,p+n*.008f,p+n*.030f,.016f,24);
                Box(0xd3cbb7,p+n*.032f,V(.011f,.038f,.009f),q);
                for(int j=-3;j<=3;j++){
                    var v=q*V(Mathf.Sin(j*.595f),Mathf.Cos(j*.595f),0);
                    Rod(Ink333,p+v*.028f,p+v*.032f,.0008f,6);
                }
                for(int j=-1;j<=1;j++){
                    var f=P(side*.357f+k*.043f+j*.027f,-.708f,.019f);
                    Rod(Seal333,f,f+n*.009f,.0124f,16);
                    Rod(0x72808b,f+n*.009f,f+n*.017f,.0101f,16);
                }
            }
            Keycap388(P(side*.357f,-.765f,.020f),.054f,.029f,
                side<0?"VHF -":"BRT -",side<0?Command.RadioDown:Command.Mode333,12,angle);
            Keycap388(P(side*.357f+.066f,-.765f,.020f),.054f,.029f,
                side<0?"VHF +":"BRT +",side<0?Command.RadioUp:Command.Mode333,13,angle);
            Keycap388(P(side*.357f-.066f,-.765f,.020f),.054f,.029f,
                side<0?"CALL":"CAB",side<0?Command.Send:Command.Lights,0,angle);
            for(int i=0;i<6;i++){
                float y=-.155f-i*.064f;
                Stroke(side*.357f,y+.026f,.159f);
                for(int k=-2;k<=2;k++){
                    var p=P(side*.357f+k*.034f,y,.018f);
                    Rod(Seal333,p,p+q*Vector3.back*.012f,.012f,14);
                    Rod(0x30383f,p+q*Vector3.back*.012f,p+q*Vector3.back*.022f,.010f,13);
                }
            }
        }
        // The base and legends above stay in the fixed panel batch.
        for(int i=0;i<lightSwitches333.Length;i++){
            float x=lampX333[i];
            var socket=P(x,i<5?-.603f:-.747f,.029f);
            lightSwitches333[i]=Begin("A330 light selector "+i,deck,socket);
            Ball(0x838887,socket,V(.009f,.009f,.009f),14);
            var end=socket+q*Vector3.back*.032f;
            Rod(Al,socket,end,.0057f,14);
            Rod(0xd2cfc5,end-q*Vector3.back*.006f,end+q*Vector3.back*.009f,.0086f,16);
            Ball(0xbdbeb5,end+q*Vector3.back*.009f,V(.0086f,.0038f,.0086f),14);
        }
    }

    void Screens333(Action<Vector3,float,float,int,int,int,int,float> screen)
    {
        for(int side=-1;side<=1;side+=2){
            screen(V(side*1.125f,.483f,29.178f),.400f,.329f,side<0?0:960,0,320,240,0);
            screen(V(side*.626f,.483f,29.178f),.400f,.329f,side<0?640:1280,0,320,240,0);
        }
        screen(V(0,.512f,29.173f),.358f,.248f,320,0,160,160,0);
        screen(V(0,.225f,29.120f),.358f,.239f,480,0,160,160,0);
        screen(V(-.304f,.566f,29.172f),.108f,.108f,96,72,128,123,0);
        MapControls333(screen);
    }

    void PoseDeck333(float pitch,float roll,float gear,float flap,float brake)
    {
        for(int i=0;i<lightSwitches333.Length;i++)
            if(lightSwitches333[i])lightSwitches333[i].localRotation=Quaternion.Euler(avionics333.Lighting[i]?23:-23,0,0);
        for(int i=0;i<2;i++)if(sticks333[i])sticks333[i].localRotation=i==AirbusPilotSide?
            Quaternion.Euler(-19*pitch,0,-18*roll):Quaternion.identity;
        if(thrust333){
            var rotation=Quaternion.Euler(29*leverThrust-13*Reverse333,0,0);
            thrust333.localRotation=rotation;
            var lift=Quaternion.Euler(32*Mathf.SmoothStep(0,1,Reverse333*3.5f),0,0);
            for(int i=0;i<2;i++)if(reverseLatch333[i]){
                reverseLatch333[i].localPosition=thrust333.localPosition+rotation*reversePin333[i];
                reverseLatch333[i].localRotation=rotation*lift;
            }
        }
        if(flaps333)flaps333.localRotation=Quaternion.Euler(-38*flap,0,0);
        if(brake333)brake333.localRotation=Quaternion.Euler(-41*brake,0,0);
        if(gearLever333)gearLever333.localRotation=Quaternion.Euler(Mathf.Lerp(-39,39,gear),0,0);
    }
}
