using System;
using UnityEngine;

internal sealed partial class Jet
{
    const int DeckCasting388=0x586b80,Panel388=0x687e95,Glare388=0x222936,Ink388=0xe9eada,Key388=0x273442;
    readonly Transform[] sidestick388=new Transform[2],throttles388=new Transform[4],masters388=new Transform[4];
    Transform gearLever388,flaps388,spoiler388;
    static bool Lower388(int i)=>i==2||i==4||i==5;
    static Quaternion Face388(int i)=>Quaternion.Euler(Lower388(i)?39:6,0,0);
    static readonly float[] glassX388={-1.028f,-.701f,-.322f,0,0,.322f,.701f,1.028f};
    static Vector3 DisplayPosition388(int i)=>X388(glassX388[i],Lower388(i)?.294f:.656f,Lower388(i)?3.650f:3.453f);

    void Deck388()
    {
        Begin("A380 permanent bulkhead and steps",cabin,Vector3.zero);
        cockpitFinish=flightDeckFinish=true;
        float f=Airbus380.PilotFloor;
        float wall=Airbus380.Bulkhead;
        foreach(int side in new[]{-1,1}){
            CastPanel(0x87918b,V(side*1.294f,f+1.012f,wall),V(1.895f,2.034f,.087f),Quaternion.identity,.033f);
            Rod(0x9da9a5,V(side*.361f,f+1.613f,wall-.051f),V(side*.361f,f+1.054f,wall-.051f),.014f,18);
        }
        Box(0x87918b,V(0,f+2.088f,wall),V(4.72f,.319f,.094f));
        float baseY=Airbus380.MainFloor;
        for(int s=-1;s<=1;s+=2){
            CastPanel(Liner388,V(s*1.732f,baseY+1.098f,wall+.024f),V(2.773f,2.209f,.038f),Quaternion.identity,.018f);
            CastPanel(0x8a8c88,V(s*.377f,baseY+.566f,wall-.662f),V(.061f,1.145f,1.314f),Quaternion.identity,.024f);
            Rod(Al,V(s*.352f,f+.817f,wall-.141f),V(s*.352f,baseY+.856f,wall-1.368f),.024f,16);
        }
        Box(0x868989,V(0,(baseY+f)*.5f,wall),V(.697f,f-baseY,.065f));
        Box(Carpet388,V(0,baseY-.027f,wall-.101f),V(6.1f,.053f,.239f));
        for(int i=0;i<8;i++){
            float q=(i+.5f)/8f,y=Mathf.Lerp(f,Airbus380.MainFloor,(i+1)/8f);
            var tread=X388(0,y-.074f,Mathf.Lerp(6.36f,7.71f,q));
            CastPanel(0x636b6d,tread,V(.678f,.148f,.181f),Quaternion.identity,.018f);
            Box(Al,tread+V(0,.084f,-.071f),V(.667f,.011f,.026f));
        }
        var deck=flightInstruments388=Begin("A380 flight deck",cabin,Vector3.zero);
        Grid(0x444e54,22,24,(u,v)=>{
            float d=Mathf.Lerp(2.31f,6.47f,v);
            return X388((2*u-1)*Skin388(1,d,f,.133f).x,f,d);
        });
        for(int side=-1;side<=1;side+=2){
            Grid(0x8f9898,28,16,(u,v)=>{
                float d=Mathf.Lerp(2.02f,6.39f,u);
                return Skin388(side,d,Mathf.Lerp(f,DeckGlassLower388(d)-.01f,v),.133f);
            },side>0);
            Grid(0x869190,33,17,(u,v)=>{
                float d=Mathf.Lerp(2.028f,6.39f,u),cap=Shell388(d,4);
                return Skin388(side,d,Mathf.Lerp(DeckGlassUpper388(d)+.017f,cap-.01f,Mathf.Sin(v*Mathf.PI*.5f)),.117f);
            },side>0);
            Sidewall388(side);
        }

        Windshield388();
        MainPanel388();
        Glareshield388();
        DeckHardware388(deck);
        Begin("A380 centre pedestal",deck,Vector3.zero);
        Console388();
        Overhead388(deck);
        for(int i=0;i<4;i++){
            var h=X388((i-1.5f)*.067f,.163f,4.176f);
            throttles388[i]=Begin("A380 engine "+(i+1)+" thrust lever",deck,h);
            CastPanel(Bakelite,h+V(0,.093f,-.028f),V(.048f,.194f,.065f),Quaternion.Euler(-15,0,0),.012f);
            CastPanel(Steel,h+V(0,.115f,-.029f),V(.049f,.164f,.036f),Quaternion.Euler(-15,0,0),.006f);
            CastPanel(0x1f2228,h+V(0,.200f,-.053f),V(.065f,.056f,.127f),Quaternion.identity,.022f);
            Rod(0x282c31,h+V(-.032f,.203f,-.092f),h+V(.032f,.203f,-.092f),.027f,24);
            ThrottleGrip(throttles388[i],h+V(0,.201f,-.048f),V(.059f,.055f,.111f));
            if(Airbus380.Reverses(i)){
                Rod(Al,h+V(0,.206f,-.094f),h+V(0,.255f,-.128f),.011f,18);
                CastPanel(Bakelite,h+V(0,.251f,-.129f),V(.062f,.026f,.022f),Quaternion.identity,.008f);
                Hot(Command.OriginalReverse,"Inboard thrust reversers",h+V(0,.25f,-.13f),V(.06f,.048f,.042f),throttles388[i]);
            }else{
                var tip=h+V((i==0?-1:1)*.035f,.205f,-.056f);
                Ball(0xac2f28,tip,V(.009f,.014f,.015f),14);
                Hot(Command.Mode388,"Autothrust disconnect",tip,V(.025f,.038f,.056f),throttles388[i],3);
            }
            Legend((i+1).ToString(),h+V(0,.230f,-.058f),.017f,Ink388,90);
            var master=X388((i-1.5f)*.081f,.166f,4.538f);
            masters388[i]=Begin("Trent 900 engine master "+(i+1),deck,master);
            Rod(Al,master,master+V(0,.052f,0),.008f,14);
            CastPanel(Guard,master+V(0,.054f,0),V(.043f,.024f,.028f),Quaternion.identity,.006f);
            Legend((i+1).ToString(),master+V(0,.067f,0),.012f,Ink388,90);
            Hot((Command)((int)Command.JumboFuel1+i),"Engine "+(i+1)+" master",master+V(0,.052f,0),V(.056f,.04f,.043f),masters388[i]);
        }
        flaps388=Lever388(deck,"A380 flap selector",X388(.303f,.155f,4.972f),Command.FlapDown,false);
        spoiler388=Lever388(deck,"A380 speedbrake lever",X388(-.303f,.155f,4.972f),Command.Spoilers,true);
        gearLever388=Lever388(deck,"A380 landing gear selector",X388(.292f,.573f,3.541f),Command.Gear,true);
        for(int side=-1;side<=1;side+=2){
            var seat=X388(side*.824f,f,4.708f);
            Begin(side<0?"A380 captain seat":"A380 first officer seat",deck,Vector3.zero);
            for(int k=-1;k<=1;k+=2){
                Rod(Steel,seat+V(k*.287f,.018f,-.477f),seat+V(k*.287f,.018f,.429f),.023f,19);
                CastPanel(DeckCasting388,seat+V(k*.321f,.647f,.072f),V(.082f,.102f,.462f),Quaternion.identity,.031f);
                Rod(Al,seat+V(k*.3f,.324f,-.156f),seat+V(k*.3f,.622f,-.188f),.029f,22);
            }
            CastPanel(0x5d686b,seat+V(0,.242f,-.065f),V(.521f,.247f,.436f),Quaternion.identity,.067f);
            Restraints388(seat,side);
            var pivot=X388(side*1.495f,.354f,4.549f);
            var stick=sidestick388[side<0?0:1]=Begin("A380 sidestick "+side,deck,pivot);
            Ball(0x273139,pivot,V(.082f,.053f,.074f),25);
            Rod(0x39474d,pivot,pivot+V(-.047f*side,.198f,.036f),.029f,22);
            CastPanel(0x303943,pivot+V(-.065f*side,.235f,.044f),V(.102f,.111f,.081f),
                Quaternion.Euler(8,side*-15,side*11),.030f);
            FlightGrip(stick,pivot+V(-.061f*side,.208f,.043f),V(.092f,.091f,.075f),side);
            var cap=pivot+V(-.066f*side,.251f,-.002f);
            Ball(0xaa4047,cap,V(.020f,.016f,.012f),18);
            Hot(Command.Disconnect,"Sidestick autopilot disconnect",cap,V(.052f,.043f,.042f),stick);
        }
        Flush();cockpitFinish=flightDeckFinish=false;
        AddScreens(deck);
    }

    Transform Lever388(Transform deck,string title,Vector3 p,Command command,bool round)
    {
        var handle=Begin(title,deck,p);
        if(command==Command.Gear){
            Rod(Al,p,p+V(0,0,-.066f),.009f,16);
            Rod(Guard,p+V(-.022f,0,-.071f),p+V(.022f,0,-.071f),.026f,25);
            Rod(Trim,p+V(-.023f,0,-.071f),p+V(.023f,0,-.071f),.016f,20);
            Hot(command,title,p+V(0,0,-.071f),V(.063f,.064f,.055f),handle);
            return handle;
        }
        Rod(Al,p,p+V(0,.154f,-.071f),.016f,18);
        if(round)Ball(0xb6c0bb,p+V(0,.159f,-.078f),V(.061f,.034f,.052f),23);
        else CastPanel(0xc3c3b9,p+V(0,.159f,-.078f),V(.116f,.052f,.069f),Quaternion.identity,.020f);
        Hot(command,title,p+V(0,.159f,-.078f),V(.144f,.088f,.109f),handle);
        return handle;
    }

    void PoseDeck388(float roll,float pitch,float gear,float flap,float spoiler,float dt)
    {
        PoseTables388(dt);
        for(int i=0;i<2;i++)if(sidestick388[i])sidestick388[i].localRotation=i==AirbusPilotSide?
            Quaternion.Euler(-18*pitch,0,-18*roll):Quaternion.identity;
        for(int i=0;i<throttles388.Length;i++)if(throttles388[i])
            throttles388[i].localRotation=Quaternion.Euler(31*leverThrust-(Airbus380.Reverses(i)?25*Reverse388:0),0,0);
        for(int i=0;i<4;i++)if(masters388[i])
            masters388[i].localRotation=Quaternion.Euler(enginesOn&&(jumboCutoff&(1<<i))==0?29:-29,0,0);
        if(gearLever388)gearLever388.localRotation=Quaternion.Euler(Mathf.Lerp(34,-34,gear),0,0);
        if(flaps388)flaps388.localRotation=Quaternion.Euler(Mathf.Lerp(62,-23,flap),0,0);
        if(spoiler388)spoiler388.localRotation=Quaternion.Euler(Mathf.Lerp(62,-23,spoiler),0,0);
    }

}
