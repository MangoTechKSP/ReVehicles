using UnityEngine;

internal sealed partial class Jet
{
    // Underside of the flight-deck canopy, looking up. Positive Z is forward.
    const float RoofY=1.145f;
    readonly Transform[] rockers=new Transform[7];
    Vector3 RoofPoint(float x,float z,float drop=0)=>V(x,RoofY-drop,z);
    void ToggleHead(Vector3 p,bool guarded=false)
    {
        Rod(Guard,p,p-Vector3.up*.006f,.012f,10);
        Rod(Chrome,p-Vector3.up*.006f,p-Vector3.up*.009f,.009f,10);
        Rod(Trim,p-Vector3.up*.008f,p+V(0,-.026f,.01f),.0036f,7);
        Rod(Knob,p+V(0,-.02f,.007f),p+V(0,-.033f,.014f),.005f,9);
        if(guarded){
            for(int a=-1;a<=1;a+=2)Box(Guard,p+V(a*.013f,-.018f,0),V(.003f,.036f,.038f));
            Box(0x8f392b,p+V(0,-.036f,-.011f),V(.03f,.005f,.02f));
        }
    }
    void CeilingDial(Vector3 p,bool instrument)
    {
        float r=instrument?.03f:.019f;
        Rod(Trim,p,p-V(0,.006f,0),r*1.12f,24);
        Rod(Guard,p-V(0,.004f,0),p-V(0,.011f,0),r,24);
        for(int i=-4;i<=4;i++){
            float a=i*.57f;
            Box(Letter,p+V(r*.81f*Mathf.Sin(a),-.012f,-r*.81f*Mathf.Cos(a)),
                V(.0013f,.0011f,.004f),Quaternion.Euler(0,-a*Mathf.Rad2Deg,0));
        }
        if(instrument){
            Rod(0xffb669,p-V(0,.013f,0),p+V(.016f,-.013f,-.013f),.0015f,6);
            Rod(Trim,p-V(0,.012f,0),p-V(0,.015f,0),.003f,8);
        }else{
            Rod(Knob,p-V(0,.011f,0),p-V(0,.029f,0),.011f,12);
            Box(Knob,p-V(0,.03f,0),V(.011f,.008f,.03f),Quaternion.Euler(0,23,0));
            Box(Plate,p-V(0,.0345f,0),V(.0018f,.001f,.025f),Quaternion.Euler(0,23,0));
        }
    }
    void CeilingPanel(float x,float z,float width,float depth,string title,int style)
    {
        var p=RoofPoint(x,z);
        Box(Guard,p+V(0,.013f,0),V(width,.018f,depth));
        Box(0x4a525b,p+V(0,.006f,0),V(width-.005f,.012f,depth-.005f));
        Legend(title,p+V(0,-.001f,-depth*.5f+.016f),.0075f,Letter,-90);
        for(int a=-1;a<=1;a+=2){
            Fastener(p+V(a*(width*.5f-.008f),0,a*(depth*.5f-.008f)),.0037f,-90);
            Box(0xabb6c1,p+V(a*(width*.5f-.004f),-.0004f,0),V(.001f,.001f,depth-.025f));
        }
        if(style==4){
            CeilingDial(p+V(0,0,.009f),true);
            return;
        }
        int cols=style==2?3:2;
        for(int i=0;i<cols;i++){
            float xx=(i-(cols-1)*.5f)*(width-.022f)/cols;
            var v=p+V(xx,0,depth*.16f);
            if(style==1)CeilingDial(v,false);
            else ToggleHead(v,style==3);
            if(depth>.126f){
                var lamp=p+V(xx,-.002f,-depth*.21f);
                Box(Guard,lamp,V(.034f,.005f,.016f));
                Legend(cols==3 && i==1?"CTR":i==0?"L":"R",lamp-V(0,.003f,0),.006f,0xb7c1cc,-90);
                Legend(style==1?"AUTO":"ON",p+V(xx,-.001f,depth*.389f),.0054f,Letter,-90);
            }
        }
    }
    void Overhead()
    {
        Box(Guard,V(0,1.216f,17.298f),V(.796f,.104f,1.24f));
        for(int s=-1;s<=1;s+=2){
            Box(Slate,V(s*.403f,1.201f,17.298f),V(.017f,.131f,1.25f));
            Rod(Guard,V(.43f*s,1.179f,17.538f),V(.43f*s,1.179f,17.825f),.012f);
            Rod(Trim,V(.43f*s,1.179f,17.538f),V(.405f*s,1.213f,17.538f),.009f);
            Rod(Trim,V(.43f*s,1.179f,17.825f),V(.405f*s,1.213f,17.825f),.009f);
        }
        if(ng||vintage)NGOverhead();
        else{
            string[,] names={
                {"FLT CONTROL","NAV TRANSFER","FUEL PUMPS","CROSSFEED","FUEL"},
                {"AC DC","BATTERY","STANDBY PWR","BUS TRANS","GEN 1  APU  2"},
                {"EQUIP COOL","EMER EXIT","CALL","WINDOW HEAT","WIPERS"},
                {"PROBE HEAT","ANTI ICE","HYD PUMPS","DOORS","AIR TEMP"},
                {"CABIN ALT","CABIN RATE","AIR COND","PACKS","BLEED AIR"}};
            int[,] kinds={{3,0,2,1,2},{1,3,3,0,2},{0,3,0,2,1},{0,0,0,0,4},{4,4,1,1,2}};
            for(int i=0;i<5;i++)for(int j=0;j<5;j++)
                CeilingPanel((i-2)*.157f,16.963f+j*.144f,.153f,.140f,names[i,j],kinds[i,j]);
            CeilingPanel(-.295f,16.786f,.192f,.198f,"IRS MODE",1);
            CeilingPanel(-.098f,16.786f,.194f,.198f,"OXYGEN",4);
            CeilingPanel(.098f,16.786f,.194f,.198f,"RECORDER",3);
            CeilingPanel(.295f,16.786f,.192f,.198f,"SERVICE",2);
            CeilingPanel(-.296f,17.676f,.192f,.126f,"RUNWAY TURNOFF",0);
            CeilingPanel(-.099f,17.676f,.192f,.126f,"APU",3);
            CeilingPanel(.099f,17.676f,.192f,.126f,"ENGINE START",1);
            CeilingPanel(.296f,17.676f,.192f,.126f,"POSITION",0);
        }
        // Clickable utility row. Each moving switch is tied to its own state.
        Box(Plate,RoofPoint(0,17.827f,-.009f),V(.784f,.018f,.15f));
        string[] caps={"LAND","CABIN","TAXI","DOOR","BEACON","ENGINE","NAV"};
        Command[] commands={Command.Landing,Command.Lights,Command.Taxi,Command.Door,Command.Beacon,Command.Engine,Command.Navigation};
        for(int i=0;i<7;i++){
            var p=RoofPoint((i-3)*.108f,17.823f);
            Legend(caps[i],p+V(0,-.001f,-.051f),.009f,Letter,-90);
            Legend("OFF",p+V(0,-.001f,-.029f),.006f,Letter,-90);
            Legend("ON",p+V(0,-.001f,.045f),.006f,Letter,-90);
            Rod(Guard,p,p-V(0,.005f,0),.019f,16);
            Rod(Al,p-V(0,.005f,0),p-V(0,.009f,0),.014f,12);
            Hot(commands[i],new[]{"Landing lights","Cabin lighting","Taxi light","Boarding doors","Anti-collision beacon","Engine start / cutoff","Position lights"}[i],p-V(0,.02f,0),V(.099f,.076f,.123f));
        }
    }
    void OverheadMotion(Transform parent)
    {
        for(int i=0;i<7;i++){
            var p=RoofPoint((i-3)*.108f,neo?17.703f:17.823f,.01f);
            rockers[i]=Begin("Utility "+i,parent,p);
            Rod(Chrome,p,p-V(0,.028f,0),.005f,10);
            Rod(Knob,p-V(0,.019f,0),p-V(0,.042f,0),.008f,12);
        }
    }
    void Indicate(int i,bool active,float dt){
        if(!rockers[i])return;
        var goal=Quaternion.Euler(active?-27:27,0,0);
        rockers[i].localRotation=Application.isPlaying?
            Quaternion.RotateTowards(rockers[i].localRotation,goal,540*dt):goal;
    }
}
