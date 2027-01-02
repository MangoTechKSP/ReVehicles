using UnityEngine;

internal sealed partial class Jet
{
    void NGDetailPass()
    {
        // Both generations have the same 737 captain's tiller, No. 2 window,
        // grip loops, side consoles and pedal mounting points.
        MaxDetailPass();
        for(int s=-1;s<=1;s+=2){
            var p=V(.87f*s,.282f,18.126f);
            Box(Plate,p,V(.119f,.159f,.055f));
            if(plainNg||er)SevenClock(s,p);
            else{
                Rod(Trim,p+V(0,.008f,-.027f),p+V(0,.008f,-.033f),.053f,10);
                Rod(Guard,p+V(0,.008f,-.033f),p+V(0,.008f,-.037f),.048f,16);
                Legend("ET",p+V(0,.033f,-.038f),.0064f);
                for(int a=-1;a<=1;a+=2)Dial(p.x+.034f*a,.225f,18.098f,.008f,Dark);
                Legend("CHR     SET",p+V(0,-.041f,-.029f),.006f);
            }
            // Outboard display source and local brightness controls.
            var source=V(.871f*s,.135f,18.126f);
            Box(Plate,source,V(.12f,.116f,.055f));
            Legend("DISPLAYS",source+V(0,.042f,-.029f),.007f);
            Dial(source.x,.135f,18.098f,.014f);
            Legend("AUTO",source+V(0,.024f,-.029f),.006f);
            Legend("ALL 1   ALL 2",source+V(0,-.034f,-.029f),.0064f);
        }
        if(er)ErWindowDetails();
    }

    void SevenClock(int s,Vector3 plate)
    {
        var dial=plate+V(0,.008f,-.038f);
        Rod(Trim,dial+V(0,0,.011f),dial+V(0,0,.006f),.055f,12);
        Rod(Bakelite,dial+V(0,0,.006f),dial,.051f,28);
        for(int k=0;k<60;k++){
            float a=k*Tau/60;
            float length=k%5==0?.006f:.0024f;
            Box(k%5==0?Knob:Trim,dial+V(.045f*Mathf.Sin(a),.045f*Mathf.Cos(a),-.0004f),
                V(.0014f,length,.0006f),Quaternion.Euler(0,0,-6*k));
        }
        for(int a=-1;a<=1;a+=2)for(int b=-1;b<=1;b+=2)
            Fastener(plate+V(.05f*a,.069f*b,-.0276f),.0033f);
        var key=plate+V(-.031f,-.059f,-.029f);
        Rod(Trim,key,key-V(0,0,.007f),.012f,16);
        Rod(Knob,key-V(0,0,.007f),key-V(0,0,.016f),.009f,12);
        Legend("CHR",key+V(.025f,0,-.001f),.008f);
        Hot(s<0?Command.NgClockLeft:Command.NgClockRight,s<0?"Captain CHR | start / stop / reset":"F/O CHR | start / stop / reset",
            key-V(0,0,.013f),V(.042f,.032f,.024f));
        Dial(plate.x+.028f,.223f,18.098f,.0075f,Dark);
    }

    void SevenRadio()
    {
        // A single COM receiver feeds the tower bridge. The transfer key is
        // the only operation on this panel that changes the active frequency.
        var p=V(0,.119f,17.309f);
        Box(Slate,p-V(0,.017f,0),V(.357f,.034f,.192f));
        Box(Plate,p,V(.338f,.012f,.177f));
        for(int s=-1;s<=1;s+=2){
            Box(Guard,p+V(.09f*s,.01f,.041f),V(.125f,.01f,.034f));
            Legend(s<0?"ACTIVE":"STANDBY",p+V(.09f*s,.007f,.071f),.008f,Letter,90);
            for(int k=-1;k<=1;k+=2)Fastener(p+V(.16f*s,.0065f,.08f*k),.0045f,90);
        }
        var swap=p+V(0,.016f,.041f);
        Box(Trim,swap-V(0,.007f,0),V(.045f,.011f,.036f));
        Box(Guard,swap,V(.039f,.008f,.031f));
        for(int k=-1;k<=1;k+=2){
            var a=swap+V(.011f*k,.0047f,.004f*k);
            Box(Knob,a-V(.011f*k,0,0),V(.024f,.001f,.0016f));
            for(int t=-1;t<=1;t+=2)
                Box(Knob,a+V(-.002f*k,0,.002f*t),V(.0065f,.001f,.0016f),Quaternion.Euler(0,45*k*t,0));
            var knob=p+V(.102f+.034f*k,.007f,-.032f);
            Rod(Guard,knob,knob+V(0,.012f,0),.026f,20);
            Rod(Trim,knob+V(0,.012f,0),knob+V(0,.026f,0),.021f,14);
            Rod(Knob,knob+V(0,.026f,0),knob+V(0,.034f,0),.016f,14);
            Legend(k<0?"-":"+",knob+V(0,.0345f,0),.016f,Marker,90);
            Hot(k<0?Command.NgTuneLeft:Command.NgTuneRight,k<0?"VHF 1 standby -25 kHz":"VHF 1 standby +25 kHz",
                knob+V(0,.024f,0),V(.056f,.025f,.055f));
        }
        Hot(Command.NgSwap,"VHF 1 | transfer active / standby",swap,V(.047f,.023f,.041f));
        Legend("VHF 1",p+V(-.086f,.007f,.005f),.009f,Letter,90);
        Legend("25 KHZ",p+V(.101f,.007f,-.07f),.007f,Letter,90);
        for(int i=0;i<3;i++){
            var key=p+V(-.13f+.047f*i,.011f,-.03f);
            Box(Guard,key,V(.039f,.013f,.033f));
            Legend(i==0?"VHF 1":i==1?"VHF 2":"VHF 3",key+V(0,.007f,0),.0065f,Letter,90);
            Box(i==0?Annun:Trim,key+V(0,.007f,.011f),V(.018f,.001f,.002f));
        }
    }

    // P5 forward overhead: flight controls and fuel on the left, electrical
    // meters inboard, a narrow services rail, heat and hydraulics, then air.
    // Preserve the seven live switches on their common forward utility rail.
    void NGOverhead()
    {
        CeilingPanel(-.295f,16.786f,.192f,.198f,original?"COMPASS":"IRS MODE",1);
        CeilingPanel(-.098f,16.786f,.194f,.198f,"OXYGEN",4);
        CeilingPanel(.098f,16.786f,.194f,.198f,"RECORDER",3);
        CeilingPanel(.295f,16.786f,.192f,.198f,"SERVICE",2);
        void PlateAt(float x,float z,float w,float h,string title){
            var p=RoofPoint(x,z);
            Box(Guard,p+V(0,.011f,0),V(w,.018f,h));
            Box(0x4b545d,p+V(0,.003f,0),V(w-.003f,.006f,h-.004f));
            for(int i=-1;i<=1;i+=2){
                Box(0x87939d,p+V(i*(w*.5f-.004f),-.0006f,0),V(.0012f,.001f,h-.032f));
                Fastener(p+V(i*(w*.5f-.009f),-.0006f,-(h*.5f-.009f)*i),.0032f,-90);
            }
            Legend(title,p+V(0,-.0012f,-h*.5f+.013f),.007f,Letter,-90);
            for(int i=-1;i<=1;i+=2)
                Fastener(p+V(i*(w*.5f-.009f),-.0006f,(h*.5f-.009f)*i),.0032f,-90);
        }
        void Lights(float x,float z,float pitch,int n){
            for(int i=0;i<n;i++){
                var p=RoofPoint(x+(i-(n-1)*.5f)*pitch,z);
                Box(Guard,p-V(0,.003f,0),V(pitch*.87f,.007f,.021f));
                Box(0x262729,p-V(0,.007f,0),V(pitch*.74f,.002f,.015f));
            }
        }
        void Switches(float x,float z,float pitch,int n,bool guarded=false){
            for(int i=0;i<n;i++)ToggleHead(RoofPoint(x+(i-(n-1)*.5f)*pitch,z),guarded);
        }
        const float left=-.307f,electric=-.149f,service=-.026f,heat=.103f,air=.292f;
        PlateAt(left,17.008f,.166f,.232f,"FLT CONTROL");
        Switches(left-.03f,16.956f,.045f,2,true);
        Lights(left+.043f,16.957f,.045f,1);
        Legend("A    B     STBY HYD",RoofPoint(left,16.922f,.0014f),.006f,Letter,-90);
        Legend("SPOILER    ALT FLAPS",RoofPoint(left,17.011f,.0014f),.006f,Letter,-90);
        Switches(left-.03f,17.047f,.045f,2,true);
        ToggleHead(RoofPoint(left+.045f,17.047f));
        Lights(left,17.091f,.045f,3);
        CeilingPanel(left,17.206f,.166f,.155f,"NAVIGATION",0);
        PlateAt(left,17.446f,.166f,.315f,"FUEL");
        CeilingDial(RoofPoint(left,17.353f),true,RoofId.Fuel);
        CeilingDial(RoofPoint(left,17.428f),false);
        Legend("CROSSFEED",RoofPoint(left,17.391f,.001f),.006f,Letter,-90);
        Lights(left,17.472f,.036f,4);
        Switches(left,17.505f,.036f,4);
        Legend("AFT FWD    FWD AFT",RoofPoint(left,17.548f,.001f),.007f,Letter,-90);
        Switches(left,17.568f,.058f,2);

        PlateAt(electric,17.026f,.143f,.268f,"DC AMPS    CPS FREQ");
        if(vintage)ClElectricMeters(electric);
        else Box(Guard,RoofPoint(electric,16.965f,.004f),V(.114f,.009f,.058f));
        Legend("DC VOLTS   AC AMPS",RoofPoint(electric,17.007f,.001f),.0062f,Letter,-90);
        for(int i=-1;i<=1;i+=2)CeilingDial(RoofPoint(electric+.033f*i,17.049f),false);
        Legend("BAT    GALLEY",RoofPoint(electric,17.095f,.001f),.0062f,Letter,-90);
        Switches(electric,17.119f,.062f,2);
        PlateAt(electric,17.246f,.143f,.163f,"STANDBY POWER");
        Lights(electric,17.211f,.044f,3);
        Switches(electric,17.26f,.045f,3,true);
        Legend("DRIVE    DISC",RoofPoint(electric,17.311f,.001f),.006f,Letter,-90);
        PlateAt(electric,17.468f,.143f,.272f,"BUS TRANSFER");
        ToggleHead(RoofPoint(electric,17.386f),true);
        Lights(electric,17.437f,.04f,3);
        Lights(electric,17.464f,.04f,3);
        Switches(electric,17.502f,.032f,4);
        Legend("GEN 1  APU  GEN 2",RoofPoint(electric,17.544f,.001f),.0064f,Letter,-90);
        Lights(electric,17.57f,.045f,2);

        PlateAt(service,17.248f,.095f,.712f,"LIGHTS");
        for(int i=0;i<2;i++){
            CeilingDial(RoofPoint(service,16.964f+.1f*i),false);
            Legend(i==0?"CB PANEL":"PANEL",RoofPoint(service,17.004f+.1f*i,.001f),.0064f,Letter,-90);
        }
        string[] labels={"EQUIP COOL","EXIT LIGHTS","SIGNS","CALL"};
        for(int i=0;i<4;i++){
            float z=17.17f+i*.106f;
            Legend(labels[i],RoofPoint(service,z-.036f,.001f),.0067f,Letter,-90);
            Switches(service,z,.04f,i==1?1:2,i==1);
            if(i==0||i==3)Lights(service,z+.039f,.035f,2);
        }
        Legend("DOME",RoofPoint(service,17.532f,.001f),.006f,Letter,-90);
        CeilingDial(RoofPoint(service,17.565f),false);

        PlateAt(heat,16.979f,.157f,.174f,"WINDOW HEAT");
        Lights(heat,16.937f,.035f,4);
        Switches(heat,16.969f,.035f,4);
        Legend("PROBE HEAT",RoofPoint(heat,17.009f,.001f),.0063f,Letter,-90);
        Switches(heat,17.03f,.046f,2);
        CeilingPanel(heat,17.135f,.157f,.13f,"WING ENG ANTI ICE",2);
        PlateAt(heat,17.281f,.157f,.153f,"HYD PUMPS");
        Lights(heat,17.248f,.035f,4);
        Switches(heat,17.283f,.035f,4);
        Legend("ENG 1 ELEC  ELEC ENG 2",RoofPoint(heat,17.329f,.001f),.006f,Letter,-90);
        PlateAt(heat,17.483f,.157f,.241f,"DOORS");
        for(int i=0;i<4;i++)Lights(heat,17.406f+i*.031f,.039f,3);
        CeilingDial(RoofPoint(heat,17.548f),true,RoofId.Diff);

        PlateAt(air,17.015f,.212f,.246f,"AIR TEMP");
        CeilingDial(RoofPoint(air-.048f,16.972f),true,RoofId.Temp);
        CeilingDial(RoofPoint(air+.048f,16.972f),false);
        Legend("CONT CAB    FWD    AFT",RoofPoint(air,17.031f,.0012f),.0068f,Letter,-90);
        for(int i=-1;i<=1;i++)CeilingDial(RoofPoint(air+.061f*i,17.077f),false);
        PlateAt(air,17.275f,.212f,.266f,"PACKS   DUCT PRESS");
        CeilingDial(RoofPoint(air,17.209f),true,RoofId.Duct);
        Switches(air,17.27f,.062f,3);
        Lights(air,17.315f,.057f,3);
        Switches(air,17.352f,.062f,3);
        Legend("ENG 1  APU  ENG 2",RoofPoint(air,17.394f,.0012f),.0068f,Letter,-90);
        PlateAt(air,17.508f,.212f,.191f,"CABIN PRESS");
        CeilingDial(RoofPoint(air-.054f,17.48f),true,RoofId.Feet);
        CeilingDial(RoofPoint(air-.054f,17.558f),true,RoofId.Rate);
        CeilingDial(RoofPoint(air+.051f,17.538f),false);
        if(vintage)ClPressureRollers(air+.046f);
        else Box(Guard,RoofPoint(air+.046f,17.469f,.004f),V(.076f,.009f,.026f));
        Legend("FLT ALT",RoofPoint(air+.046f,17.493f,.001f),.006f,Letter,-90);

        CeilingPanel(-.296f,17.676f,.192f,.126f,"RUNWAY TURNOFF",0);
        CeilingPanel(-.099f,17.676f,.192f,.126f,"APU",3);
        CeilingPanel(.099f,17.676f,.192f,.126f,"ENGINE START",1);
        CeilingPanel(.296f,17.676f,.192f,.126f,"POSITION",0);
        string[] ids={"L","R","MASTER","START","1","2","NAV","STROBE"};
        for(int i=0;i<8;i++){
            float x=(i/2-1.5f)*.197f+(i%2==0?-.042f:.042f);
            Legend(ids[i],RoofPoint(x,17.73f,.001f),.006f,Letter,-90);
        }
        Legend("ARM",RoofPoint(left+.05f,17.01f,.002f),.0058f,0xffbd76,-90);
    }
}
