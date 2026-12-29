using UnityEngine;

// 737-500 Classic: retain the two EIS units, with separate lighting at P21
// and P23. All four brightness channels start dark and belong to this Jet.
internal sealed partial class Jet
{
    int mapLeft,mapRight,chartLeft,chartRight;
    float fiveTestUntil;
    Light mapPort,mapStarboard;
    static Vector3 FiveKnob(int s,int i)=>V(s*(i==0?1.106f:1.208f),.379f,17.543f);
    static Vector3 FiveChart(int s)=>V(s*1.161f,.387f,17.163f);
    static Vector3 FiveLamp(int s)=>V(s*.488f,1.083f,17.36f);
    static Vector3 FiveTestKey=>V(-.197f,.355f,18.092f);
    bool FiveTesting=>cl500&&Time.time<fiveTestUntil;

    void FiveAction(Command action,int step)
    {
        switch(action){
            case Command.FiveMapL:mapLeft=Mathf.Clamp(mapLeft+step,0,4);SetFiveMap(mapPort,mapLeft);break;
            case Command.FiveMapR:mapRight=Mathf.Clamp(mapRight+step,0,4);SetFiveMap(mapStarboard,mapRight);break;
            case Command.FiveChartL:chartLeft=Mathf.Clamp(chartLeft+step,0,4);break;
            case Command.FiveChartR:chartRight=Mathf.Clamp(chartRight+step,0,4);break;
            case Command.FiveTest:fiveTestUntil=Time.time+3;break;
        }
    }
    static void SetFiveMap(Light source,int level)
    {
        if(!source)return;
        source.intensity=.26f*level*level;
        source.enabled=level>0;
    }
    void FiveBeam(int s,Vector3 origin,Vector3 axis)
    {
        var lamp=new GameObject(s<0?"Captain map light":"F/O map light").AddComponent<Light>();
        lamp.transform.SetParent(cabin,false);
        lamp.transform.localPosition=origin;
        lamp.transform.localRotation=Quaternion.LookRotation(axis);
        lamp.type=LightType.Spot;
        lamp.range=1.42f;
        lamp.spotAngle=38;
        lamp.color=new Color(1,.823f,.594f);
        lamp.shadows=LightShadows.None;
        if(s<0)mapPort=lamp;else mapStarboard=lamp;
        SetFiveMap(lamp,s<0?mapLeft:mapRight);
    }

    void FiveFittings()
    {
        // The light-test switch has a collar, a slotted gate and a sprung
        // paddle. It never changes the simulated position of a system.
        var p=FiveTestKey;
        Box(Slate,p+V(-.024f,0,.024f),V(.134f,.087f,.031f));
        for(int j=-1;j<=1;j+=2)Fastener(p+V(-.024f+.06f*j,.037f*j,.0078f),.0027f);
        Legend("LIGHTS",p+V(-.039f,.014f,.007f),.0065f);
        Legend("TEST",p+V(0,.028f,.007f),.0061f);
        Legend("BRT",p+V(.024f,0,.007f),.0054f);
        Legend("DIM",p+V(0,-.027f,.007f),.0054f);
        Box(Guard,p+V(0,0,.005f),V(.027f,.04f,.007f));
        Rod(Trim,p+V(0,0,.002f),p-V(0,0,.003f),.011f,12);
        Rod(Al,p,p-V(0,0,.016f),.0036f,10);
        Box(Knob,p-V(0,0,.017f),V(.017f,.009f,.013f));
        Hot(Command.FiveTest,"Main panel light test | 3 seconds",p-V(0,0,.012f),V(.044f,.042f,.028f));
        // Type placard on the sloping face between the CDUs.
        var q=Quaternion.Euler(50,0,0);
        var plate=V(0,.054f,17.933f);
        Box(Slate,V(0,.042f,17.94f),V(.187f,.014f,.042f));
        Box(Plate,plate+q*V(0,0,.005f),V(.19f,.04f,.012f),q);
        Box(0xd2d1c3,plate-q*V(0,0,.0015f),V(.17f,.028f,.002f),q);
        Legend("THRUST 18500 LB",plate-q*V(0,0,.0029f),.0106f,0x732e27,50);
        for(int s=-1;s<=1;s+=2){
            var hub=FiveLamp(s);
            var rootBall=V(.439f*s,1.141f,17.327f);
            var axis=(V(.52f*s,.172f,17.776f)-hub).normalized;
            // Adjustable reading head on a short joint off the P5 side rail.
            Rod(Plate,V(.401f*s,1.169f,17.327f),rootBall,.027f,16);
            Ball(Bakelite,rootBall,V(.025f,.025f,.025f),12);
            Rod(Trim,rootBall,hub-axis*.022f,.012f,14);
            Rod(Guard,hub-axis*.029f,hub+axis*.014f,.033f,24);
            for(int k=0;k<4;k++){
                var start=hub+axis*(.006f*k-.019f);
                Rod(Plate,start,start+axis*.0023f,.0345f,20);
            }
            Rod(Trim,hub+axis*.014f,hub+axis*.019f,.031f,22);
            Rod(Bakelite,hub+axis*.019f,hub+axis*.021f,.026f,22);
            Rod(Knob,hub+axis*.021f,hub+axis*.022f,.02f,22);
            FiveBeam(s,hub+axis*.025f,axis);
            // Thin chart pack, hinged sprung clip and guide channels. The
            // aft edge stays forward of the cockpit bulkhead at z=17.0025.
            var chart=FiveChart(s);
            Box(0xbeb8a5,chart-V(0,.0016f,0),V(.168f,.0029f,.233f));
            for(int a=-1;a<=1;a+=2){
                var hinge=chart+V(a*.052f,.004f,.117f);
                Box(Guard,hinge,V(.013f,.011f,.026f));
                Fastener(hinge+V(0,.0059f,.005f),.003f,90);
                Box(Trim,chart+V(a*.089f,-.001f,0),V(.004f,.004f,.25f));
            }
            Rod(Steel,chart+V(-.06f,.009f,.119f),chart+V(.06f,.009f,.119f),.0042f,12);
            Box(Plate,chart+V(0,.006f,.109f),V(.096f,.007f,.016f),Quaternion.Euler(-19,0,0));
            for(int i=0;i<2;i++){
                var k=FiveKnob(s,i);
                for(int j=0;j<16;j++){
                    var r=Quaternion.Euler(0,j*22.5f,0);
                    Box(Plate,k+r*V(0,.024f,.017f),V(.0017f,.019f,.0014f),r);
                }
                Rod(Guard,k+V(0,.036f,0),k+V(0,.037f,0),.016f,20);
                for(int j=-2;j<=2;j++){
                    var r=Quaternion.Euler(0,j*57,0);
                    Box(Letter,k+r*V(0,.0007f,.029f),V(.0016f,.001f,.005f),r);
                }
                var action=i==0?(s<0?Command.FiveMapL:Command.FiveMapR):(s<0?Command.FiveChartL:Command.FiveChartR);
                Hot(action,(s<0?"Captain ":"F/O ")+(i==0?"map light":"chart light")+" | brightness",
                    k+V(0,.029f,0),V(.043f,.019f,.043f));
            }
        }
    }
    void FiveYokeCard(Vector3 hub)
    {
        // Black check card and spring clip follow the control wheel pivot.
        var p=hub+V(0,.023f,-.063f);
        Box(Plate,p+V(0,0,.005f),V(.108f,.164f,.009f));
        Box(Bakelite,p,V(.098f,.156f,.0026f));
        Rod(Trim,p+V(-.041f,.074f,-.005f),p+V(.041f,.074f,-.005f),.0046f,12);
        Box(Guard,p+V(0,.067f,-.006f),V(.065f,.013f,.008f));
        for(int s=-1;s<=1;s+=2)Fastener(p+V(.029f*s,.067f,-.0105f),.0023f);
        Legend(original?"737-200":"737-500",p+V(0,.051f,-.0018f),.0073f,Knob);
        string[] items={"CONTROLS","FLAPS","STAB TRIM","SPEED BRAKE","LANDING GEAR","LIGHTS"};
        for(int i=0;i<items.Length;i++){
            float y=.033f-.017f*i;
            Legend(items[i],p+V(0,y,-.0018f),.0052f);
            Box(Trim,p+V(0,y-.007f,-.0017f),V(.081f,.0007f,.0005f));
        }
        Box(0xc79b3c,p+V(0,-.069f,-.002f),V(.076f,.003f,.0011f));
    }

    void FiveScreens(System.Action<Vector3,float,float,int,int,int,int,float> screen)
    {
        for(int s=-1;s<=1;s+=2){
            int i=s<0?0:1;
            screen(FiveChart(s),.164f,.23f,754+140*i,0,136,192,90);
            for(int k=0;k<2;k++)
                screen(FiveKnob(s,k)+V(0,.0374f,0),.022f,.022f,1034+30*(2*i+k),54,26,26,90);
            for(int k=0;k<3;k++)screen(ClCaution(s,k)-V(0,0,.0006f),.031f,.023f,1034+48*k,90,44,29,0);
            screen(V(.522f*s,.38f,18.1018f),.124f,.0155f,1034+116*i,124,111,15,0);
        }
    }

    void FiveReadouts()
    {
        bool test=FiveTesting;
        if(test){
            Fill(862,244,89,60,0xffa020);
            Word(871,279,"MASTER",Cb,3);Word(866,253,"CAUTION",Cb,3);
            Fill(962,244,89,60,0xe63826);
            Word(984,279,"FIRE",Cw,3);Word(984,253,"WARN",Cw,3);
        }
        for(int k=0;k<3;k++){
            int x=1034+48*k;
            Fill(x,90,44,29,test?(k==2?Ca:0xdf3020):0x1c2021);
            Word(x+11,99,k==0?"A/P":k==1?"A/T":"FMC",test?Cb:0x929593,2);
        }
        for(int i=0;i<2;i++){
            bool lit=test||i==1&&indicatedSpoilers>.03f;
            int xx=1034+116*i;
            Fill(xx,124,111,15,lit?(i==0?Cg:Ca):0x191d20);
            Word(xx+22,129,i==0?"SPEED BRAKE ARMED":"SPEED BRAKE EXT",lit?Cb:0x898f94);
            int level=i==0?chartLeft:chartRight;
            FiveReferenceCard(754+140*i,level);
            for(int k=0;k<2;k++){
                int x=1034+30*(2*i+k);
                int step=k==1?level:i==0?mapLeft:mapRight;
                Fill(x,54,26,26,0x14191d);
                ClTick(x+13,67,57*step-114,11,10,step==0?0xaba99f:0xffe8b0);
            }
        }
    }
    // Derive the printed simulation aid from the same cam schedule as the
    // gate geometry. Format once, outside the instrument refresh loop.
    static readonly string[] FiveGateTable=System.Array.ConvertAll(JetModel.Positions,
        key=>FiveGateAngle(key=="UP"?0:int.Parse(key,System.Globalization.CultureInfo.InvariantCulture))
            .ToString("0.#",System.Globalization.CultureInfo.InvariantCulture));
    void FiveReferenceCard(int x,int level)
    {
        // Independent chart illumination is baked into these small tiles.
        // This avoids two additional real-time lights when both seats are in use.
        const int text=0x2c3035,rule=0x7b7d76;
        int red=130+level*29,green=132+level*25,blue=132+level*17;
        Fill(x,0,136,192,(red<<16)|(green<<8)|blue);
        Word(x+8,167,"737-500",text,2);
        Word(x+76,169,"CFM56-3B1",text);
        Trace(x+7,160,x+127,160,rule);
        Word(x+8,148,"FLAP LEVER",text);
        Word(x+82,148,"GATE DEG",text);
        for(int j=0;j<9;j++){
            int y=134-j*11;
            Word(x+14,y,JetModel.Positions[j],text);
            Word(x+96,y,FiveGateTable[j],text);
            Fill(x+9,y-3,115,1,rule);
        }
        Word(x+10,27,"STATIC RATING PER ENGINE",text);
        Word(x+10,11,"18500 LB",text,2);
    }
}
