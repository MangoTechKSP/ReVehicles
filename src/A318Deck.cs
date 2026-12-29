using UnityEngine;

// A318 with the optional steep approach installation. The ENG panel is
// on the first officer's side, below VENT and above the wiper selector.
internal sealed partial class Jet
{
    static Vector3 A318Isis=>V(-.162f,.196f,18.072f);
    static Vector3 A318Compass=>V(-.162f,.064f,18.075f);
    Vector3 A318SteepKey=>RoofPoint(.311f,17.292f,.017f);
    void A318EnginePanel(Vector3 p)
    {
        Box(BusBlue,p+V(0,.009f,0),V(.193f,.018f,.151f));
        for(int side=-1;side<=1;side+=2)for(int end=-1;end<=1;end+=2)
            Fastener(p+V(.089f*side,-.0006f,.068f*end),.0031f,-90);
        Box(Letter,p+V(0,-.0006f,.014f),V(.182f,.001f,.0014f));
        Box(Letter,p+V(.018f,-.0006f,-.03f),V(.0014f,.001f,.087f));
        Legend("ENG",p+V(-.039f,-.001f,-.065f),.007f,Letter,-90);
        Legend("1  MAN START  2",p+V(-.039f,-.001f,-.051f),.0058f,Letter,-90);
        for(int i=-1;i<=1;i+=2){
            var b=p+V(-.039f+.024f*i,0,-.018f);
            Box(Bakelite,b-V(0,.005f,0),V(.038f,.012f,.039f));
            Box(Plate,b-V(0,.012f,0),V(.031f,.004f,.031f));
            for(int t=-1;t<=1;t+=2)
                Box(Guard,b+V(.016f*t,-.016f,0),V(.003f,.009f,.035f));
            Rod(Chrome,b+V(-.019f,-.017f,-.017f),b+V(.019f,-.017f,-.017f),.0021f,10);
            for(int k=-1;k<=1;k+=2)
                Box(BusAmber,b+V(.012f*k,-.0193f,-.017f),V(.005f,.0011f,.0028f));
        }
        var key=A318SteepKey;
        Legend("STEEP APPR",key+V(0,.0157f,-.033f),.0064f,Letter,-90);
        Box(BusTrim,key+V(0,.012f,0),V(.043f,.01f,.043f));
        Box(Bakelite,key+V(0,.0073f,0),V(.04f,.011f,.04f));
        Box(Guard,key+V(0,.0014f,0),V(.034f,.004f,.034f));
        Box(Plate,key-V(0,.0011f,0),V(.032f,.0016f,.0014f));
        // FAULT has no connected failure model. Keep the amber lens unlit.
        Legend("FAULT",key+V(0,-.001f,-.008f),.0053f,0x584e35,-90);
        Hot(Command.SteepApproach,"STEEP APPR | select / cancel",key,V(.052f,.027f,.046f));
        var w=p+V(-.038f,0,.049f);
        Rod(Bakelite,w,w-V(0,.006f,0),.019f,24);
        Rod(Knob,w-V(0,.006f,0),w-V(0,.026f,0),.014f,16);
        Box(Knob,w-V(0,.025f,0),V(.016f,.013f,.033f));
        Box(Plate,w+V(0,-.032f,-.009f),V(.002f,.001f,.011f));
        Legend("WIPER",w+V(0,-.001f,-.026f),.0062f,Letter,-90);
        Legend("OFF",w+V(-.029f,-.001f,-.014f),.0047f,Letter,-90);
        Legend("SLOW",w+V(.031f,-.001f,-.007f),.0049f,Letter,-90);
        Legend("FAST",w+V(.031f,-.001f,.01f),.0049f,Letter,-90);
        var rain=p+V(.044f,0,.05f);
        Legend("RAIN RPLNT",rain+V(0,-.001f,-.023f),.0058f,Letter,-90);
        Rod(Trim,rain,rain-V(0,.004f,0),.012f,16);
        Rod(Guard,rain-V(0,.004f,0),rain-V(0,.012f,0),.0098f,16);
    }

    void A318Centre()
    {
        // ISIS above a separate round DDRMI, as fitted to the short A318.
        var p=A318Isis;
        CastPanel(BusFrame,p+V(0,0,.021f),V(.098f,.105f,.038f),Quaternion.identity,.006f);
        CastPanel(Guard,p+V(0,0,.003f),V(.079f,.083f,.005f),Quaternion.identity,.002f);
        for(int s=-1;s<=1;s+=2){
            for(int i=-1;i<=1;i+=2){
                Fastener(p+V(.042f*s,.045f*i,.0019f),.0027f);
                Box(Plate,p+V(s*.018f,.042f*i,.001f),V(.023f,.012f,.004f));
            }
            var key=p+V(-.044f,s*.016f,.001f);
            Box(Bakelite,key,V(.008f,.021f,.007f));
            Box(Knob,key-V(0,0,.004f),V(.0052f,.0011f,.0006f));
            if(s>0)Box(Knob,key-V(0,0,.004f),V(.0011f,.0052f,.0006f));
        }
        Legend("ATT RST",p+V(0,.043f,-.0015f),.0051f);
        Legend("BUGS",p+V(-.018f,-.043f,-.0015f),.0048f);
        var baro=p+V(.039f,-.043f,0);
        Rod(Plate,baro,baro-V(0,0,.008f),.011f,18);
        Rod(Knob,baro-V(0,0,.008f),baro-V(0,0,.019f),.009f,20);
        for(int k=0;k<14;k++){
            var q=Quaternion.Euler(0,0,k*360f/14);
            Box(Knob,baro+q*V(0,.009f,-.013f),V(.0013f,.001f,.009f),q);
        }
        Rod(BusTrim,baro-V(0,0,.019f),baro-V(0,0,.0197f),.0059f,18);
        var r=A318Compass;
        CastPanel(BusFrame,r+V(0,.009f,.019f),V(.096f,.115f,.034f),Quaternion.identity,.006f);
        Rod(BusTrim,r+V(0,0,.005f),r+V(0,0,.002f),.042f,32);
        Rod(Bakelite,r+V(0,0,.002f),r+V(0,0,.0005f),.04f,32);
        RoundMask(r,.036f);
        for(int s=-1;s<=1;s+=2){
            Fastener(r+V(.04f*s,.058f,.001f),.0025f);
            var selector=r+V(.037f*s,-.034f,0);
            Rod(Plate,selector,selector-V(0,0,.006f),.0085f,16);
            Rod(Trim,selector-V(0,0,.006f),selector-V(0,0,.013f),.006f,14);
            Box(Knob,selector-V(0,0,.014f),V(.0016f,.01f,.0012f),Quaternion.Euler(0,0,s*28));
        }
        Box(Bakelite,r+V(0,.049f,.001f),V(.074f,.017f,.004f));
        Legend("DME 1    DME 2",r+V(0,.049f,-.0014f),.0046f,Knob);
        var badge=V(-.162f,.276f,18.101f);
        Box(Guard,badge,V(.093f,.045f,.008f));
        Legend(CeoType,badge+V(0,.012f,-.0048f),.0079f,Knob);
        Legend(CeoEngineType,badge-V(0,.0001f,.0048f),.0064f);
        Legend("FULL 27 / 40",badge-V(0,.013f,.0048f),.0053f,Knob);
    }
}
