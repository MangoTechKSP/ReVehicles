using UnityEngine;

// 747-400 upper deck. All moving pivots are in the pressure-vessel frame.
// The observer seats are outboard of the passage and the door's swept sector.
internal sealed partial class Jet
{
    const int JWalnut=0x8b705b,JUmber=0x534338,JSand=0xb89d80;
    const int JCoffee=0x211f1f,JBeige=0xcbb69b,JDark=0x41352f,JIvory=0xe4d8b9;
    const float JFloor=2.26f,JEyeZ=29.295f,JSeatX=.585f;
    static readonly int[] JumboStops={0,1,5,10,20,25,30};
    static Vector3 JColumn(int s)=>V(s*JSeatX,2.311f,29.761f);
    static Vector3 JHub(int s)=>V(s*JSeatX,2.759f,29.674f);
    static Vector3 JGear=>V(.179f,2.822f,30.013f);
    static Vector3 JThrust=>V(0,2.714f,29.462f);
    static Vector3 JFuel(int i)=>V((i-1.5f)*.051f,2.817f,29.236f);
    readonly Transform[] jColumns=new Transform[2],jWheels=new Transform[2],
        jPedals=new Transform[2],jFuelControls=new Transform[4];
    Transform jThrottle,jSpoiler,jFlaps,jGear,jPark;
    float jRoll,jPitch,jYaw,jFlapTravel,jSpoilerTravel,jGearTravel=1;

    internal void JumboDeck()
    {
        Begin(intercontinental?"747-8 / upper flight deck":"747-400 / upper flight deck",cabin,Vector3.zero);
        cockpitFinish=flightDeckFinish=true;
        // Continuous carpet and recessed heel plates up to the rudder pedals.
        for(int s=-1;s<=1;s+=2){
            Grid(0x494241,1,12,(u,v)=>{
                float z=Mathf.Lerp(26.335f,30.39f,v);
                return V(s*u*Mathf.Lerp(1.835f,1.205f,v*v),JFloor,z);
            },s>0);
            Rod(JUmber,V(.303f*s,JFloor+.002f,26.365f),V(.303f*s,JFloor+.002f,28.525f),.003f,6);
            Box(JDark,V(JSeatX*s,2.267f,29.815f),V(.445f,.013f,.458f));
            for(int k=-1;k<=1;k+=2){
                var p=V(JSeatX*s+k*.102f,2.275f,29.818f);
                Box(Steel,p,V(.152f,.007f,.394f));
                for(int i=-4;i<=4;i++)
                    Box(0x555352,p+V(.015f*i,.004f,0),V(.004f,.0016f,.316f));
            }
            JumboSidewall(s);
            JumboObserver(s);
        }
        JumboMainPanel();
        JumboPedestal();
        JumboCeiling();
        for(int s=-1;s<=1;s+=2){
            // Retain the tailored cushions, harnesses and plinth. Scale the
            // vertical seat dimension about the floor to keep both eyes at 3.42.
            var chair=Begin(s<0?"747 captain seat":"747 first officer seat",cabin,Vector3.zero);
            const float sy=1.16f/1.27f;
            chair.localPosition=V(s*(JSeatX-.52f),JFloor+.48f*sy,JEyeZ-17.52f);
            chair.localScale=V(1,sy,1);
            CrewChair(s);
            var back=V(.52f*s,.477f,17.012f);
            Box(JBeige,back,V(.238f,.078f,.004f),Quaternion.Euler(-8,0,0));
            Legend("CHECK LOCK",back+V(0,.014f,-.005f),.013f,JDark,-8);
            Legend("BEFORE FLIGHT",back+V(0,-.012f,-.002f),.009f,JDark,-8);
        }
        JumboMovingParts();
        Flush();
        JumboGlass();
        PoseJumboDeck(0,0,0,indicatedFlaps,indicatedSpoilers,indicatedGear,0,0);
        // Fill the atlas before the first telemetry sample or cabin preview.
        nextInstrument=0;
        DrawJumbo(0,0,0,0,0,0,0,0,0,false,0,118000);
        nextInstrument=0;
        cockpitFinish=flightDeckFinish=false;
    }

    void JumboObserver(int s)
    {
        // Two forward-facing supernumerary stations behind the pilots.
        float x=s*.954f,z=s<0?27.248f:27.414f;
        var tilt=Quaternion.Euler(-9,0,0);
        CastPanel(JUmber,V(x,2.48f,z),V(.432f,.435f,.408f),Quaternion.identity,.036f);
        var pad=new SeatCut{centre=V(x,2.71f,z),frame=Quaternion.Euler(-90,0,0),
            w=.215f,h=.207f,depth=.044f,corner=.047f,bus=true};
        var back=new SeatCut{centre=V(x,3.067f,z-.201f),frame=tilt,
            w=.206f,h=.305f,depth=.046f,corner=.064f,bus=true,back=true};
        CastPanel(JSand,back.centre+tilt*V(0,.05f,-.069f),V(.453f,.742f,.082f),tilt,.037f);
        TailoredPad(pad);TailoredPad(back);
        TailoredPad(new SeatCut{centre=V(x,3.477f,z-.248f),frame=tilt,
            w=.157f,h=.092f,depth=.053f,corner=.041f,head=true,bus=true});
        for(int side=-1;side<=1;side+=2){
            CrewHarness(back,pad,side);
            var arm=V(x+side*.241f,2.979f,z-.006f);
            Box(JWalnut,arm,V(.049f,.051f,.384f));
            CastPanel(JDark,arm+V(0,.026f,0),V(.056f,.028f,.36f),Quaternion.identity,.012f);
            Rod(Al,arm-V(0,0,.144f),arm-V(0,.259f,.144f),.014f);
            Rod(Trim,V(x+side*.12f,3.346f,z-.283f),V(x+side*.12f,3.44f,z-.283f),.009f);
            Box(Trim,V(x+side*.173f,2.291f,z),V(.048f,.061f,.507f));
        }
        var kit=V(1.339f*s,2.669f,z+.052f);
        CastPanel(JSand,kit,V(.202f,.78f,.87f),Quaternion.identity,.015f);
        for(int i=0;i<4;i++){
            var p=kit+V(0,-.286f+i*.186f,.442f);
            Box(JWalnut,p,V(.188f,.16f,.013f));
            Rod(JIvory,p+V(-.054f,.041f,.021f),p+V(.054f,.041f,.021f),.007f);
        }
    }

    void JumboSidewall(int s)
    {
        // Brown side ledge with a sloping forward return, map pocket,
        // tiller, stowage panels, headset hooks and oxygen-mask compartment.
        Vector3 Rim(float z,float inner,float y){
            // As the 747's nose narrows, the ledge tapers into the clock panel.
            float sweep=Mathf.InverseLerp(29.12f,29.953f,z);
            float x=Mathf.Lerp(1.31f-.129f*(z-29)-inner,.983f-.144f*inner,sweep*sweep);
            return V(s*x,y,z);
        }
        Grid(JSand,1,16,(u,v)=>Rim(27.95f+2.003f*v,.398f,2.26f+.656f*u),s>0);
        Grid(JWalnut,1,16,(u,v)=>Rim(27.95f+2.003f*v,.398f*u,2.916f),s<0);
        for(int k=0;k<2;k++)for(int i=0;i<16;i++){
            float x=k==0?.397f:.016f;
            Rod(k==0?JUmber:JSand,Rim(27.95f+2.003f*i/16,x,2.916f),
                Rim(27.95f+2.003f*(i+1)/16,x,2.916f),.01f,8);
        }
        var q=Quaternion.Euler(0,-7.24f*s,0);
        var box=Rim(28.94f,.242f,2.926f);
        CastPanel(JUmber,box,V(.251f,.019f,.455f),q,.007f);
        Box(JWalnut,box+q*V(0,.011f,.064f),V(.231f,.005f,.302f),q);
        Rod(JDark,box+q*V(0,.008f,-.152f),box+q*V(0,.014f,-.152f),.057f,28);
        Rod(Bakelite,box+q*V(0,.014f,-.152f),box+q*V(0,.015f,-.152f),.048f,28);
        for(int k=-1;k<=1;k+=2)
            Box(Al,box+q*V(.082f*k,.0145f,.205f),V(.044f,.003f,.012f),q);
        var nose=Rim(29.611f,.442f,2.748f);
        var rot=Quaternion.Euler(0,83*s,0);
        Rod(JDark,nose,nose+rot*V(0,0,-.045f),.057f,24);
        for(int k=-1;k<=1;k+=2){
            var tip=nose+rot*V(k*.101f,.065f,-.052f);
            Rod(Bakelite,nose+rot*V(0,0,-.036f),tip,.012f);
            Rod(Bakelite,tip,tip+rot*V(-k*.017f,.057f,0),.018f);
        }
        Rod(Bakelite,nose+rot*V(-.084f,.122f,-.052f),nose+rot*V(.084f,.122f,-.052f),.017f);
        var p=Rim(28.48f,.415f,2.696f);
        var side=Quaternion.Euler(0,83*s,0);
        CastPanel(JDark,p,V(.414f,.302f,.033f),side,.012f);
        for(int i=0;i<9;i++){
            var row=p+side*V(0,-.118f+.029f*i,-.018f);
            Box(JWalnut,row,V(.394f,.021f,.004f),side);
            for(int k=0;k<12;k++){
                var c=row+side*V(-.17f+.031f*k,0,-.003f);
                Rod((k+i*3)%17==2?JSand:JCoffee,c,c+side*V(0,0,-.009f),.006f,6);
            }
        }
        var mask=Rim(29.318f,.427f,2.927f);
        CastPanel(JDark,mask,V(.186f,.024f,.226f),q,.008f);
        for(int k=-1;k<=1;k+=2){
            Box(0x9d3224,mask+q*V(.048f*k,.018f,.013f),V(.025f,.023f,.094f),q);
            Box(JIvory,mask+q*V(.048f*k,.031f,.032f),V(.02f,.002f,.008f),q);
        }
        Legend("OXYGEN",mask+V(0,.013f,-.065f),.011f,Letter,90);
        var map=Rim(29.62f,.292f,2.944f);
        CastPanel(JWalnut,map,V(.159f,.054f,.294f),q,.011f);
        for(int k=-1;k<=1;k++){
            var u=map+q*V(0,.029f,k*.081f);
            Rod(JCoffee,u,u+V(0,.007f,0),.025f,16);
            Rod(JIvory,u+V(0,.007f,0),u+V(0,.027f,0),.018f);
            Box(JDark,u+V(0,.0275f,.006f),V(.003f,.001f,.017f));
        }
        var coat=V(1.156f*s,3.38f,28.13f);
        var baseTrim=Rim(28.13f,.043f,2.914f);
        CastPanel(JSand,(coat+baseTrim)*.5f,V(.045f,(coat-baseTrim).magnitude+.027f,.124f),
            Quaternion.Euler(0,0,28*s),.012f);
        Rod(JUmber,coat,coat-V(.049f*s,0,0),.015f,14);
        for(int i=0;i<20;i++){
            float t=i/20f,t1=(i+1)/20f;
            Vector3 Cord(float a)=>coat+V(-.059f*s,.073f*Mathf.Cos(Tau*a)-.074f,.088f*Mathf.Sin(Tau*a));
            Rod(JCoffee,Cord(t),Cord(t1),.007f,6);
        }
        for(int k=-1;k<=1;k+=2)
            Ball(JCoffee,coat+V(-.061f*s,-.119f,.071f*k),V(.026f,.049f,.031f),10);
    }
    void JumboMovingParts()
    {
        for(int i=0;i<2;i++){
            int s=i*2-1;
            var basePoint=JColumn(s);
            var hub=JHub(s);
            jColumns[i]=Begin("747 control column",cabin,basePoint);
            Rod(JCoffee,basePoint,hub+V(0,0,.049f),.036f,18);
            Rod(Bakelite,hub+V(0,0,.051f),hub,.048f,18);
            for(int k=0;k<6;k++){
                var p=basePoint+V(0,.014f*k,-.0012f*k);
                Rod(Rubber,p,p+V(0,.008f,0),.063f-.004f*k,18);
            }
            jWheels[i]=Begin("747 control wheel",cabin,hub);
            FlightGrip(jWheels[i],hub+V(0,.014f,-.023f),V(.284f,.091f,.082f),i==0?-1:1);
            Rod(JDark,hub+V(0,0,.012f),hub-V(0,0,.044f),.046f,24);
            for(int side=-1;side<=1;side+=2){
                Vector3 A(float x,float y,float z)=>hub+V(x*side,y,z);
                Rod(Bakelite,A(.008f,-.015f,-.043f),A(.126f,-.015f,-.041f),.0185f,14);
                Vector3 last=A(.126f,-.015f,-.041f);
                for(int k=1;k<=6;k++){
                    float a=k*Mathf.PI/12;
                    var pt=A(.126f+.045f*Mathf.Sin(a),.03f-.045f*Mathf.Cos(a),-.041f);
                    Rod(Bakelite,last,pt,.0185f,12);last=pt;
                }
                FlightGrip(jWheels[i],A(.165f,.077f,-.046f),V(.046f,.102f,.048f),s);
                var top=A(.159f,.146f,-.049f);
                Rod(Bakelite,last,top,.019f,16);
                for(int k=0;k<4;k++){
                    var p=Vector3.Lerp(last,top,.17f+.17f*k);
                    Rod(JCoffee,p,p+V(0,.008f,0),.0205f,12);
                }
                Ball(Bakelite,top,V(.029f,.032f,.028f),12);
                if(side==s){
                    var disc=top+V(.03f*s,.006f,-.008f);
                    Rod(0xbe3928,disc,disc+V(.01f*s,0,0),.011f,12);
                    Hot(Command.Disconnect,"Autopilot disconnect",disc,V(.053f,.05f,.05f),jWheels[i]);
                    for(int j=-1;j<=1;j+=2)
                        Box(Guard,top+V(.004f*j,.027f,-.014f),V(.007f,.019f,.02f));
                }else Rod(Guard,top+V(0,.017f,0),top+V(0,.032f,0),.009f,8);
            }
            var plate=hub+V(0,.021f,-.07f);
            CastPanel(JCoffee,plate,V(.084f,.155f,.014f),Quaternion.identity,.006f);
            Box(JSand,plate+V(0,.075f,-.009f),V(.075f,.009f,.006f));
            string[] rows={"BEFORE TAKEOFF","FLAPS     SET","TRIM      SET","TAKEOFF DATA","CABIN   READY","LANDING","GEAR    DOWN","FLAPS     SET"};
            for(int k=0;k<rows.Length;k++)
                Legend(rows[k],plate+V(0,.052f-.014f*k,-.0075f),.0054f,k==0||k==5?JBeige:Letter);
            jPedals[i]=Begin("747 rudder pedals",cabin,Vector3.zero);
            for(int pilot=-1;pilot<=1;pilot+=2){
                var toe=V(JSeatX*pilot+s*.102f,2.462f,29.966f);
                var rot=Quaternion.Euler(19,0,0);
                Rod(Steel,toe+V(0,-.135f,.096f),toe,.015f);
                CastPanel(Steel,toe,V(.143f,.168f,.025f),rot,.009f);
                for(int k=-4;k<=4;k++)
                    Box(Rubber,toe+rot*V(0,k*.016f,-.014f),V(.122f,.006f,.005f),rot);
                Rod(Al,toe+rot*V(-.07f,-.08f,-.015f),toe+rot*V(.07f,-.08f,-.015f),.011f);
            }
        }
        jThrottle=Begin("747 four thrust levers",cabin,JThrust);
        for(int i=0;i<4;i++){
            var p=JThrust+V((i-1.5f)*.044f,0,0);
            CastPanel(Bakelite,p+V(0,.171f,0),V(.025f,.227f,.04f),Quaternion.identity,.008f);
            Box(Trim,p+V(0,.157f,-.02f),V(.009f,.162f,.003f));
            var grip=p+V(0,.278f,0);
            ThrottleGrip(jThrottle,grip+V(0,.018f,0),V(.043f,.044f,.055f));
            Rod(JIvory,grip-V(.02f,0,0),grip+V(.02f,0,0),.028f,20);
            Rod(JIvory,grip+V(0,0,.017f),grip+V(0,.039f,.031f),.009f,12);
            Rod(JIvory,grip+V(-.019f,.039f,.03f),grip+V(.019f,.039f,.03f),.011f,14);
            Legend((i+1).ToString(),grip-V(0,.003f,.029f),.015f,JCoffee);
            if(i==0||i==3){
                float side=i==0?-1:1;
                Rod(Guard,grip+V(.019f*side,0,0),grip+V(.026f*side,0,0),.012f,12);
            }
        }
        var path=JThrust+V(.161f,0,0);
        jFlaps=Begin("747 flap selector",cabin,path);
        Rod(Al,path+V(0,.064f,0),path+V(0,.222f,0),.009f);
        Box(JIvory,path+V(0,.22f,0),V(.052f,.039f,.056f));
        for(int k=-1;k<=1;k+=2)
            Hot(k<0?Command.FlapDown:Command.FlapUp,k<0?"Extend flaps":"Retract flaps",
                path+V(0,.232f,.014f*k),V(.052f,.037f,.030f),jFlaps);
        var brake=JThrust-V(.161f,0,0);
        jSpoiler=Begin("747 speed brake",cabin,brake);
        Rod(Al,brake+V(0,.075f,0),brake+V(0,.236f,0),.009f);
        CastPanel(JIvory,brake+V(0,.235f,0),V(.034f,.048f,.066f),Quaternion.identity,.009f);
        Hot(Command.Spoilers,"Speed brake",brake+V(0,.23f,0),V(.06f,.078f,.085f),jSpoiler);
        for(int i=0;i<4;i++){
            var p=JFuel(i);
            jFuelControls[i]=Begin("Fuel control "+(i+1),cabin,p);
            Rod(Steel,p,p+V(0,.029f,0),.006f,12);
            Rod(JCoffee,p+V(0,.014f,0),p+V(0,.035f,0),.011f,14);
            Rod(JIvory,p+V(0,.035f,0),p+V(0,.037f,0),.006f,12);
            var action=i==0?Command.JumboFuel1:i==1?Command.JumboFuel2:
                i==2?Command.JumboFuel3:Command.JumboFuel4;
            Hot(action,"Engine "+(i+1)+" | RUN / CUTOFF",p+V(0,.025f,0),V(.04f,.043f,.047f),jFuelControls[i]);
        }
        jGear=Begin("747 landing gear selector",cabin,JGear);
        Rod(Steel,JGear,JGear+V(0,0,-.079f),.008f);
        Rod(Bakelite,JGear+V(-.017f,0,-.081f),JGear+V(.017f,0,-.081f),.023f,22);
        Rod(JBeige,JGear+V(-.018f,0,-.081f),JGear+V(.018f,0,-.081f),.014f,16);
        Hot(Command.Gear,"Landing gear",JGear+V(0,0,-.081f),V(.058f,.064f,.064f),jGear);
        var park=V(-.207f,2.807f,29.234f);
        jPark=Begin("747 parking brake",cabin,park);
        Rod(Al,park,park+V(0,.048f,0),.005f,10);
        Rod(JCoffee,park+V(-.02f,.048f,0),park+V(.02f,.048f,0),.012f,12);
        Hot(Command.Brake,"Parking brake",park+V(0,.047f,0),V(.059f,.044f,.053f),jPark);
    }

    internal void PoseJumboDeck(float roll,float pitch,float yaw,float flap,float spoiler,float gear,float spool,float dt)
    {
        jRoll=Mathf.Clamp(roll,-1,1);jPitch=Mathf.Clamp(pitch,-1,1);jYaw=Mathf.Clamp(yaw,-1,1);
        jFlapTravel=Mathf.Clamp01(flap);jSpoilerTravel=Mathf.Clamp01(spoiler);jGearTravel=Mathf.Clamp01(gear);
        if(!jThrottle)return;
        var rake=Quaternion.Euler(-jPitch*10,0,0);
        for(int i=0;i<2;i++){
            int s=2*i-1;
            jColumns[i].localRotation=rake;
            jWheels[i].localPosition=JColumn(s)+rake*(JHub(s)-JColumn(s));
            jWheels[i].localRotation=rake*Quaternion.Euler(0,0,-88*jRoll);
            jPedals[i].localPosition=V(0,0,s*.049f*jYaw);
        }
        float lever=Mathf.Clamp01(leverThrust);
        jThrottle.localRotation=Quaternion.Euler(Mathf.Lerp(-19,28,lever),0,0);
        jFlaps.localRotation=Quaternion.Euler(32-64*Mathf.Clamp(jumboLever,0,6)/6f,0,0);
        jSpoiler.localRotation=Quaternion.Euler(Mathf.Lerp(31,-28,jSpoilerTravel),0,0);
        GearLeverPose(jGear,47,-47,jGearTravel);
        jPark.localRotation=Quaternion.Euler(parked?-12:48,0,0);
        for(int i=0;i<4;i++)
            jFuelControls[i].localRotation=Quaternion.Euler((jumboCutoff&(1<<i))==0?24:-24,0,0);
    }
}
