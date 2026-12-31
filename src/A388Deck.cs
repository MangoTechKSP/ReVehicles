using System;
using UnityEngine;

internal sealed partial class Jet
{
    const int DeckCasting388=0x465866,Panel388=0x354551,Glare388=0x262e34,Ink388=0xccd7d6,Key388=0x4d5961;
    readonly Transform[] sidestick388=new Transform[2],throttles388=new Transform[4];
    Transform gearLever388,flaps388,spoiler388;
    Command ecam388=Command.EcamFlight;
    internal void SelectEcam388(Command page){ecam388=page;nextInstrument=0;}

    Vector3 DisplayPosition388(int i)
    {
        bool lower=i==2||i==4||i==5;
        float x=i<3?(-1.240f+.412f*i):i<5?0:.418f+.412f*(i-5);
        return X388(x,lower?.279f:.720f,lower?3.442f:3.324f);
    }

    void Deck388()
    {
        var deck=Begin("A380 flight deck",cabin,Vector3.zero);
        cockpitFinish=true;
        float f=Airbus380.PilotFloor;
        float wall=Airbus380.Bulkhead;
        foreach(int side in new[]{-1,1}){
            CastPanel(0x87918b,V(side*1.061f,f+1.012f,wall),V(1.433f,2.034f,.087f),Quaternion.identity,.033f);
            Rod(0x9da9a5,V(side*.361f,f+1.613f,wall-.051f),V(side*.361f,f+1.054f,wall-.051f),.014f,18);
        }
        Box(0x87918b,V(0,f+2.088f,wall),V(3.58f,.319f,.094f));
        for(int i=0;i<8;i++){
            float q=(i+.5f)/8f,y=Mathf.Lerp(f,Airbus380.MainFloor,(i+1)/8f);
            var tread=X388(0,y-.074f,Mathf.Lerp(6.36f,7.71f,q));
            CastPanel(0x636b6d,tread,V(.678f,.148f,.181f),Quaternion.identity,.018f);
            Box(Al,tread+V(0,.084f,-.071f),V(.667f,.011f,.026f));
        }
        Grid(0x444e54,22,24,(u,v)=>{
            float d=Mathf.Lerp(2.74f,6.47f,v);
            return X388((2*u-1)*Mathf.Min(1.827f,Skin388(1,d,f,.17f).x),f,d);
        },true);
        for(int side=-1;side<=1;side+=2){
            Grid(0x8f9898,28,16,(u,v)=>{
                float d=Mathf.Lerp(2.02f,5.93f,u);
                return Skin388(side,d,Mathf.Lerp(f,DeckGlassLower388(d)-.01f,v),.133f);
            },side>0);
            Grid(0x869190,33,17,(u,v)=>{
                float d=Mathf.Lerp(2.028f,5.98f,u),cap=Shell388(d,4);
                return Skin388(side,d,Mathf.Lerp(DeckGlassUpper388(d)+.017f,cap-.01f,Mathf.Sin(v*Mathf.PI*.5f)),.117f);
            },side>0);
            for(int j=0;j<4;j++){
                float d=new[]{2.057f,2.78f,3.64f,4.52f}[j];
                float end=d+(d<3.2f?.147f:-.128f);
                Rod(0x8c9290,Skin388(side,d,DeckGlassLower388(d),.135f),
                    Skin388(side,end,DeckGlassUpper388(end),.135f),.047f,23);
            }
            CastPanel(DeckCasting388,X388(side*1.657f,.205f,4.62f),V(.437f,.769f,1.62f),
                Quaternion.Euler(0,side*10,0),.084f);
            CastPanel(Glare388,X388(side*1.57f,.612f,4.64f),V(.361f,.034f,1.143f),Quaternion.identity,.039f);
            var screen=X388(side*1.714f,.776f,3.79f);
            CastPanel(Panel388,screen,V(.339f,.314f,.071f),Quaternion.Euler(0,-side*22,0),.021f);
            CastPanel(0x111f28,screen+V(-side*.009f,0,-.041f),V(.294f,.254f,.020f),Quaternion.Euler(0,-side*22,0),.012f);
            Legend("OIT",screen+V(-side*.014f,.006f,-.057f),.043f,0x718795,0,-side*22);
            for(int j=-1;j<=1;j+=2){
                var p=X388(side*.811f+j*.154f,f+.211f,3.029f);
                CastPanel(0x87918e,p,V(.184f,.251f,.036f),Quaternion.Euler(23,0,0),.031f);
                for(int k=0;k<6;k++)Box(0xa0a4a0,p+V(0,-.095f+.036f*k,-.028f),V(.161f,.011f,.016f));
            }
        }

        float crossD=2.117f;
        Vector3 trimLeft=Skin388(-1,crossD,DeckGlassLower388(crossD),.136f);
        Vector3 trimRight=Skin388(1,crossD,DeckGlassLower388(crossD),.136f);
        var topLeft=Skin388(-1,crossD+.257f,DeckGlassUpper388(crossD+.257f),.140f);
        var topRight=Skin388(1,crossD+.257f,DeckGlassUpper388(crossD+.257f),.140f);
        Vector3 brow=(topLeft+topRight)*.5f+V(0,.091f,-.04f);
        Vector3 post=(trimLeft+trimRight)*.5f+V(0,.018f,.03f);
        Rod(0x6b7776,trimLeft,post,.045f,23);Rod(0x6b7776,post,trimRight,.045f,23);
        Rod(0x626e71,topLeft,brow,.048f,23);Rod(0x626e71,brow,topRight,.048f,23);
        Rod(0x7a8382,post,brow,.038f,24);
        Grid(0x899292,30,12,(u,v)=>{
            float d=Mathf.Lerp(2.285f,5.882f,v);
            float width=Skin388(1,d,DeckGlassUpper388(d)+.21f,.163f).x;
            return X388((2*u-1)*width,Mathf.Min(Shell388(d,4)-.160f,DeckGlassUpper388(d)+.272f)+.058f*Mathf.Sin(Mathf.PI*u),d);
        },true);
        CastPanel(DeckCasting388,X388(0,.485f,3.18f),V(3.284f,1.045f,.289f),Quaternion.identity,.119f);
        Grid(Glare388,63,22,(u,v)=>{
            float x=3.47f*(u-.5f),m=Mathf.Abs(x)/1.735f;
            return X388(x,1.092f-.172f*m*m+.041f*v,Mathf.Lerp(3.535f,2.97f,v)+.237f*m*m);
        },true);
        CastPanel(Panel388,X388(0,1.014f,3.559f),V(2.985f,.193f,.159f),Quaternion.identity,.024f);
        for(int i=0;i<8;i++){
            var p=DisplayPosition388(i);
            CastPanel(0x303d46,p+Vector3.forward*.019f,V(.390f,.357f,.080f),Quaternion.identity,.026f);
            CastPanel(0x101921,p,V(.348f,.316f,.023f),Quaternion.identity,.011f);
            for(int x=-1;x<=1;x+=2)
                for(int y=-1;y<=1;y+=2)Fastener(p+V(.180f*x,.164f*y,-.019f),.0051f);
        }
        foreach(int side in new[]{-1,1}){
            var shelf=X388(side*1.095f,.972f,3.665f);
            for(int j=0;j<3;j++){
                var p=shelf+V(side*(j-1)*.116f,0,0);
                Dial(p.x,p.y,p.z,.028f,0x728082);
                Legend(new[]{"BARO","MODE","RANGE"}[j],p+V(0,.052f,-.024f),.015f,Ink388);
            }
            Push757(shelf+V(side*.304f,.033f,0),V(.068f,.041f,.034f),0x72534e,
                side<0?"MASTER WARN":"MASTER CAUT",Command.MasterAcknowledge388);
        }
        for(int j=0;j<3;j++){
            var p=X388((j-1)*.244f,.969f,3.657f);
            Dial(p.x,p.y,p.z,.032f,0x9aa5a6);
            Hot(j==0?Command.Speed:j==1?Command.Heading:Command.Altitude,
                j==0?"Selected speed":j==1?"Selected heading":"Selected altitude",p-Vector3.forward*.028f,V(.075f,.066f,.060f));
            var screen=p+V(0,.081f,.021f);
            CastPanel(0x131e22,screen,V(.148f,.043f,.024f),Quaternion.identity,.005f);
        }
        Push757(X388(-.523f,.965f,3.653f),V(.081f,.043f,.036f),Key388,"AP1",Command.AP);
        Push757(X388(.523f,.965f,3.653f),V(.081f,.043f,.036f),Key388,"AP2",Command.AP);
        Push757(X388(.747f,.964f,3.653f),V(.111f,.043f,.036f),Key388,"AP DISC",Command.Disconnect);
        Push757(X388(-.747f,.964f,3.653f),V(.084f,.043f,.036f),Key388,"CHRONO",Command.Chrono);

        CastPanel(DeckCasting388,X388(0,.033f,4.647f),V(.835f,.727f,2.113f),Quaternion.identity,.051f);
        foreach(int side in new[]{-1,1}){
            var kccu=X388(side*.237f,.420f,4.155f);
            CastPanel(0x2a3740,kccu,V(.350f,.044f,.361f),Quaternion.identity,.026f);
            string[] rows={"123456","QWERTY","ASDFGH","ZXCVBN"};
            for(int r=0;r<rows.Length;r++)for(int q=0;q<rows[r].Length;q++){
                var p=kccu+V((q-2.5f)*.041f,.031f,.122f-r*.035f);
                CastPanel(Key388,p,V(.035f,.018f,.029f),Quaternion.identity,.006f);
                Legend(rows[r][q].ToString(),p+V(0,.013f,.007f),.011f,Ink388,90);
            }
            Ball(0x45535d,kccu+V(-.071f*side,.032f,-.111f),V(.046f,.029f,.046f),26);
            Push757(X388(side*.221f,.425f,5.189f),V(.101f,.038f,.086f),Key388,"COM -",Command.RadioDown);
            Push757(X388(side*.221f,.425f,5.299f),V(.101f,.038f,.086f),Key388,"COM +",Command.RadioUp);
        }
        for(int i=0;i<5;i++){
            var page=(Command)((int)Command.EcamEng+i);
            Push757(X388((i-2)*.139f,.423f,4.532f),V(.101f,.037f,.080f),Key388,
                new[]{"ENG","DOOR","WHEEL","F/CTL","STS"}[i],page);
        }
        Push757(X388(0,.443f,5.396f),V(.121f,.043f,.092f),0x635b51,"PARK BRK",Command.Brake);
        Push757(X388(.296f,.427f,4.981f),V(.091f,.031f,.081f),Key388,"FLAP UP",Command.FlapUp);
        Push757(X388(-.287f,.427f,4.981f),V(.113f,.031f,.081f),Key388,"REV",Command.OriginalReverse);
        Overhead388(deck);

        for(int i=0;i<4;i++){
            var h=X388((i-1.5f)*.108f,.441f,4.706f);
            throttles388[i]=Begin("A380 engine "+(i+1)+" thrust lever",deck,h);
            Rod(Al,h,h+V(0,.217f,-.044f),.021f,23);
            CastPanel(0x585d58,h+V(0,.217f,-.045f),V(.096f,.075f,.132f),Quaternion.identity,.032f);
            if(Airbus380.Reverses(i))Rod(Al,h+V(0,.218f,-.087f),h+V(0,.254f,-.106f),.017f,18);
            Legend((i+1).ToString(),h+V(0,.251f,-.088f),.019f,Ink388,90);
        }
        flaps388=Lever388(deck,"A380 flap selector",X388(.341f,.418f,4.733f),Command.FlapDown,false);
        spoiler388=Lever388(deck,"A380 speedbrake lever",X388(-.341f,.418f,4.733f),Command.Spoilers,true);
        gearLever388=Lever388(deck,"A380 landing gear selector",X388(.651f,.317f,3.518f),Command.Gear,true);
        for(int side=-1;side<=1;side+=2){
            var seat=X388(side*.824f,f,4.708f);
            Begin(side<0?"A380 captain seat":"A380 first officer seat",deck,Vector3.zero);
            var q=Quaternion.Euler(-9,0,0);
            for(int k=-1;k<=1;k+=2){
                Rod(Steel,seat+V(k*.287f,.018f,-.477f),seat+V(k*.287f,.018f,.429f),.023f,19);
                CastPanel(DeckCasting388,seat+V(k*.321f,.647f,.072f),V(.082f,.102f,.462f),Quaternion.identity,.031f);
                Rod(Al,seat+V(k*.3f,.324f,-.156f),seat+V(k*.3f,.622f,-.188f),.029f,22);
            }
            CastPanel(0x5d686b,seat+V(0,.242f,-.065f),V(.521f,.247f,.436f),Quaternion.identity,.067f);
            WovenPad(0xc4c1b2,seat+V(0,.406f,.077f),Quaternion.Euler(-90,0,0),.512f,.549f,.137f,.059f,.011f);
            WovenPad(0xcbc5b4,seat+V(0,.772f,-.179f),q,.504f,.711f,.148f,.064f,.012f);
            WovenPad(0xd2cbba,seat+V(0,1.131f,-.154f),q,.316f,.168f,.123f,.049f,.010f);
            CastPanel(0x646f75,seat+V(-.166f,.530f,.094f),V(.089f,.023f,.064f),Quaternion.identity,.008f);
            Box(0xb74a41,seat+V(-.171f,.544f,.097f),V(.031f,.008f,.029f));
            var pivot=X388(side*1.62f,.639f,4.878f);
            var stick=sidestick388[side<0?0:1]=Begin("A380 sidestick "+side,deck,pivot);
            Ball(0x273139,pivot,V(.113f,.069f,.102f),25);
            Rod(0x39474d,pivot,pivot+V(-.047f*side,.198f,.036f),.029f,22);
            CastPanel(0x303943,pivot+V(-.065f*side,.235f,.044f),V(.102f,.111f,.081f),
                Quaternion.Euler(8,side*-15,side*11),.030f);
            var cap=pivot+V(-.066f*side,.251f,-.002f);
            Ball(0xaa4047,cap,V(.020f,.016f,.012f),18);
            Hot(Command.Disconnect,"Sidestick autopilot disconnect",cap,V(.052f,.043f,.042f),stick);
        }
        Flush();cockpitFinish=false;
        AddScreens(deck);
    }

    Transform Lever388(Transform deck,string title,Vector3 p,Command command,bool round)
    {
        var handle=Begin(title,deck,p);
        Rod(Al,p,p+V(0,.154f,-.071f),.016f,18);
        if(round)Ball(0xb6c0bb,p+V(0,.159f,-.078f),V(.061f,.034f,.052f),23);
        else CastPanel(0xc3c3b9,p+V(0,.159f,-.078f),V(.116f,.052f,.069f),Quaternion.identity,.020f);
        Hot(command,title,p+V(0,.159f,-.078f),V(.144f,.088f,.109f),handle);
        return handle;
    }

    void Overhead388(Transform deck)
    {
        Begin("A380 overhead electrical, fuel and environment panel",deck,Vector3.zero);
        var mounting=X388(0,1.915f,4.446f);
        var angle=Quaternion.Euler(-14,0,0);
        Vector3 P(float x,float y,float z)=>mounting+angle*V(x,y,z);
        CastPanel(DeckCasting388,mounting,V(1.291f,.13f,1.793f),angle,.068f);
        string[] groups={"ELEC","FUEL","HYD","AIR","APU","LIGHTS"};
        for(int j=0;j<groups.Length;j++){
            float z=.616f-(j/2)*.522f,x=(j%2==0?-1:1)*.321f;
            var p=P(x,-.091f,z);
            CastPanel(Panel388,p,V(.598f,.033f,.454f),angle,.018f);
            Legend(groups[j],P(x,-.118f,z+.191f),.023f,Ink388,-104);
            for(int row=0;row<3;row++)
            for(int i=0;i<4;i++){
                var key=P(x+(i-1.5f)*.119f,-.128f,z+.095f-row*.120f);
                CastPanel(row==0?0x4f626b:0x27353e,key,V(.069f,.038f,.056f),angle,.008f);
                Box(row==0?0x9ba899:0x536567,key-angle*Vector3.up*.019f,V(.049f,.008f,.013f),angle);
            }
        }
        Hot(Command.Landing,"Landing lights",P(.235f,-.135f,-.543f),V(.091f,.055f,.083f));
        Hot(Command.Taxi,"Nose taxi light",P(.357f,-.135f,-.543f),V(.091f,.055f,.083f));
        Hot(Command.Beacon,"Beacon light",P(.480f,-.135f,-.543f),V(.091f,.055f,.083f));
        Hot(Command.Navigation,"Navigation lights",P(.480f,-.135f,-.660f),V(.091f,.055f,.083f));
        Hot(Command.Lights,"Cabin lighting",P(.357f,-.135f,-.660f),V(.091f,.055f,.083f));
    }

    void PoseDeck388(float roll,float pitch,float gear,float flap,float spoiler)
    {
        foreach(var stick in sidestick388)if(stick)stick.localRotation=Quaternion.Euler(-18*pitch,0,18*roll);
        for(int i=0;i<throttles388.Length;i++)if(throttles388[i])
            throttles388[i].localRotation=Quaternion.Euler(31*leverThrust-(Airbus380.Reverses(i)?25*Reverse388:0),0,0);
        if(gearLever388)gearLever388.localRotation=Quaternion.Euler(Mathf.Lerp(34,-34,gear),0,0);
        if(flaps388)flaps388.localRotation=Quaternion.Euler(-44*flap,0,0);
        if(spoiler388)spoiler388.localRotation=Quaternion.Euler(-42*spoiler,0,0);
    }

    void Screens388(Action<Vector3,float,float,int,int,int,int,float> screen)
    {
        int[] columns={0,640,0,320,480,160,640,960};
        for(int i=0;i<8;i++){
            bool fms=i==2||i==5,monitor=i==3||i==4;
            int column=fms?(i==2?1280:1440):columns[i];
            screen(DisplayPosition388(i)-V(0,0,.032f),.339f,.302f,column,fms?244:0,
                fms||monitor?160:320,fms?74:monitor?160:240,0);
        }
        for(int i=0;i<3;i++)screen(X388((i-1)*.244f,1.050f,3.688f),.135f,.036f,84*(i+1),243,84,30,0);
    }

    void Ecam388()
    {
        Fill(320,0,320,160,Cb);Fill(1280,244,320,74,Cb);
        for(int side=0;side<2;side++){
            int x=1280+side*160;
            Word(x+12,305,side==0?"FMS 1":"FMS 2",Cc,2);
            Word(x+12,283,"ACTIVE FLIGHT PLAN",Cg,1);
            Word(x+12,260,"FROM      TO",Cw,1);
        }
        for(int i=0;i<4;i++){
            int a=343+i*38;
            float speed=jumboN1[i];
            Word(a-3,143,(i+1).ToString(),Cw);
            Arc(a,102,15,-.43f,3.55f,Cw);
            float angle=Mathf.Lerp(3.54f,-.41f,speed);
            Trace(a,102,a+13*Mathf.Cos(angle),102+13*Mathf.Sin(angle),Cg);
            Word(a-8,71,Mathf.RoundToInt(speed*100).ToString("D2"),Cg,2);
        }
        Word(329,47,"TRENT 970 N1",Cw,2);
        Word(329,26,Reverse388>.01f?"REV 2 3":"ENG",Reverse388>.01f?Ca:Cg,2);
        string page=ecam388==Command.EcamDoor?"DOOR":ecam388==Command.EcamWheel?"WHEEL":
            ecam388==Command.EcamEng?"ENGINE":ecam388==Command.EcamStatus?"STATUS":"F/CTL";
        Word(506,139,page,Cw,2);
        Word(491,104,indicatedGear>.995f?"GEAR DOWN":"GEAR UP / TRANS",Cg,2);
        Word(491,77,"SLAT "+Mathf.RoundToInt(Airbus380.Leading(indicatedFlaps)),Cg,2);
        Word(491,54,"FLAP "+Mathf.RoundToInt(Airbus380.Trailing(indicatedFlaps)),Cg,2);
        Word(491,31,indicatedDoor>.01f?"DOOR OPEN":"DOORS CLOSED",indicatedDoor>.01f?Ca:Cg,2);
    }
}
