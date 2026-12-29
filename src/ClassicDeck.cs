using UnityEngine;

internal sealed partial class Jet
{
    static Vector3 ClassicIsis=>V(-.162f,.187f,18.073f);
    Transform upperPot,lowerPot;

    // A321-231 with the integrated standby instrument, blanked lower bay,
    // flap limit placard and two-piece retaining rail above the centre stack.
    void ClassicCentre()
    {
        var p=ClassicIsis;
        Box(Plate,p+V(0,0,.018f),V(.097f,.101f,.032f));
        Box(Guard,p+V(0,0,.003f),V(.082f,.081f,.005f));
        for(int s=-1;s<=1;s+=2){
            for(int j=-1;j<=1;j+=2)
                Fastener(p+V(.043f*s,.045f*j,.001f),.0026f);
            Box(Bakelite,p+V(0,.036f*s,.0002f),V(.074f,.002f,.002f));
            for(int i=-1;i<=1;i++){
                var key=p+V(.044f*s,.022f*i,-.0006f);
                Box(Bakelite,key,V(.008f,.016f,.006f));
                Box(BusTrim,key-V(0,0,.003f),V(.0046f,.001f,.0006f));
                if(i>0)Box(BusTrim,key-V(0,0,.003f),V(.001f,.0046f,.0006f));
            }
        }
        var baro=p+V(.03f,-.042f,.0014f);
        Rod(Bakelite,baro,baro-V(0,0,.005f),.0084f,20);
        Rod(Knob,baro-V(0,0,.005f),baro-V(0,0,.015f),.0068f,16);
        Rod(BusTrim,baro-V(0,0,.015f),baro-V(0,0,.016f),.0044f,16);
        Legend("STD",p+V(.006f,-.043f,.0006f),.005f);
        Legend("BUGS",p+V(-.026f,-.043f,.0006f),.0048f);
        Legend("ATT RST",p+V(0,.043f,.0006f),.0048f);
        Box(BusBlue,V(-.162f,.074f,18.102f),V(.091f,.106f,.016f));
        for(int j=-1;j<=1;j+=2){
            Fastener(V(-.162f+.035f*j,.074f+.043f*j,18.093f),.003f);
            Box(BusTrim,V(.052f*j,.321f,18.083f),V(.097f,.01f,.043f));
            Box(Bakelite,V(.052f*j,.321f,18.058f),V(.094f,.007f,.009f));
        }
        Legend(CeoType,V(-.175f,.296f,18.105f),.008f);
        Legend("IAE "+CeoEngineType,V(-.171f,.283f,18.105f),.006f);
        Box(Bakelite,V(-.162f,.258f,18.103f),V(.087f,.032f,.006f));
        Legend("FLAPS  DEG",V(-.162f,.267f,18.099f),.0048f);
        Legend("1F  2  3  FULL",V(-.162f,.258f,18.099f),.0046f);
        Legend("10 14 21 25",V(-.162f,.249f,18.099f),.0046f);
    }

    void ClassicEcp()
    {
        // Match the physical key caps on the tilted ECAM control panel.
        var q=Quaternion.Euler(BusTilt,0,0);
        Hot(Command.EcamToConfig,"T.O CONFIG | check simulated items",
            BusFms(0,-.027f,.061f,.041f),V(.04f,.014f,.019f));
        Hot(Command.EcamAll,"ECAM ALL | next available page",CeoEcpKey(11),V(.023f,.011f,.018f));
        for(int s=-1;s<=1;s+=2){
            var p=BusFms(0,.069f*s,.061f,.037f);
            Hot(s<0?Command.EcamUpper:Command.EcamLower,s<0?"Upper ECAM brightness":"Lower ECAM brightness",
                p+q*V(0,0,-.01f),V(.024f,.021f,.021f));
            for(int i=-2;i<=2;i++){
                var tick=q*Quaternion.Euler(0,0,-60*i);
                Box(Letter,p+tick*V(0,.0134f,.0038f),V(.001f,.0028f,.0008f),tick);
            }
        }
    }

    void ClassicDimmerKnobs()
    {
        for(int s=-1;s<=1;s+=2){
            var p=BusFms(0,.069f*s,.061f,.037f);
            var knob=Begin(s<0?"Upper ECAM brightness":"Lower ECAM brightness",cabin,p);
            if(s<0)upperPot=knob;else lowerPot=knob;
            // Construct in local axes so rotation is about the panel normal.
            Rod(Guard,p,p-V(0,0,.004f),.0105f,20);
            Rod(Knob,p-V(0,0,.004f),p-V(0,0,.015f),.009f,20);
            Box(Bakelite,p+V(0,.0044f,-.0154f),V(.0016f,.0084f,.0009f));
            for(int i=0;i<12;i++){
                var r=Quaternion.Euler(0,0,30*i);
                Box(BusLight,p+r*V(0,.009f,-.01f),V(.0014f,.0011f,.008f),r);
            }
        }
        SetClassicDimmerAngles();
    }
    void SetClassicDimmerAngles()
    {
        if(upperPot)upperPot.localRotation=Quaternion.Euler(BusTilt,0,120-60*upperLight);
        if(lowerPot)lowerPot.localRotation=Quaternion.Euler(BusTilt,0,120-60*lowerLight);
    }
}
