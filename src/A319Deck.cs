using UnityEngine;

// Early A319 cockpit. The individual standby instruments replace the ISIS
// installation. Positions are in the common flight deck reference frame.
internal sealed partial class Jet
{
    static Vector3 A319DialFace(int n)
    {
        if(n<2)return V(n==0?-.187f:-.137f,.271f,18.077f);
        return V(-.162f,n==2?.195f:.1f,18.07f);
    }
    void A319Standby()
    {
        for(int i=0;i<4;i++){
            var p=A319DialFace(i);
            float r=i<2?.021f:.038f;
            if(i>1){
                Box(BusFrame,p+V(0,0,.027f),V(.094f,.091f,.031f));
                for(int k=-1;k<=1;k+=2)for(int t=-1;t<=1;t+=2)
                    Fastener(p+V(.04f*k,.038f*t,.011f),.003f);
                var adjust=p+V(.033f,-.03f,.006f);
                Rod(Guard,adjust,adjust-V(0,0,.01f),.0088f,16);
                Rod(i==2?Knob:BusTrim,adjust-V(0,0,.01f),adjust-V(0,0,.019f),.0063f,12);
            }
            Rod(BusTrim,p+V(0,0,.032f),p+V(0,0,.007f),r+.0038f,32);
            Rod(Bakelite,p+V(0,0,.007f),p+V(0,0,.001f),r+.0026f,32);
            RoundMask(p,r);
        }
        Box(Plate,V(-.162f,.022f,18.102f),V(.09f,.046f,.014f));
        Legend(CeoType,V(-.162f,.03f,18.094f),.0098f);
        Legend(CeoEngineType,V(-.162f,.014f,18.094f),.0075f);
        // Radius the inside corners of the older, deep CRT hood.
        void Hood(float x,float y,float w,float h,float z,float r)
        {
            for(int s=-1;s<=1;s+=2)for(int k=-1;k<=1;k+=2){
                Grid(Bakelite,10,1,(u,v)=>{
                    float a=u*Mathf.PI*.5f,dx=Mathf.Cos(a),dy=Mathf.Sin(a);
                    float radius=Mathf.Lerp(r,r/Mathf.Max(dx,dy)+.001f,v);
                    return V(x+s*(w*.5f-r+radius*dx),y+k*(h*.5f-r+radius*dy),z-.0006f);
                },s*k<0);
            }
        }
        for(int s=-1;s<=1;s+=2){
            Hood(s*.662f,.161f,.249f,.211f,18.085f,.02f);
            Hood(s*.363f,.161f,.249f,.211f,18.085f,.02f);
        }
        Hood(0,CeoUpper,.16f,.132f,CeoDisplayZ,.013f);
        Hood(0,CeoLower,.16f,.132f,CeoDisplayZ,.013f);
    }

    static Vector3 RmpBase(int s)=>V(.188f*s,.047f,17.711f);
    static Vector3 AcpTx(int s,int i)=>V(.188f*s+(i-2.5f)*.0185f,.06f,17.598f);
    static Vector3 WxSelector=>V(-.228f,.054f,17.408f);
    static Vector3 WxTiltKnob=>V(-.15f,.054f,17.408f);
    static Vector3 IntegKnob=>V(-.208f,.054f,17.469f);
    Transform wxSelector,wxTiltKnob,integKnob;
    void A319RadioPanel(int s)
    {
        // One RMP, audio control panel and light strip on each side of the
        // trim wheels. Keep the receiver pots below their transmit keys.
        var p=RmpBase(s);
        Box(BusFrame,p,V(.116f,.01f,.134f));
        Box(BusBlue,p+V(0,.006f,0),V(.112f,.003f,.13f));
        for(int k=-1;k<=1;k+=2){
            Box(Bakelite,p+V(.032f*k,.01f,.044f),V(.046f,.006f,.021f));
            Legend(k<0?"ACTIVE":"STBY",p+V(.032f*k,.0082f,.06f),.0046f,Letter,90);
            for(int j=-1;j<=1;j+=2)Fastener(p+V(.051f*k,.0078f,.059f*j),.00265f,90);
        }
        var swap=p+V(0,.014f,.044f);
        Box(Guard,swap,V(.0155f,.011f,.019f));
        for(int k=-1;k<=1;k+=2){
            var line=swap+V(0,.006f,.0024f*k);
            Box(Annun,line,V(.011f,.0007f,.0011f));
            for(int side=-1;side<=1;side+=2)
                Box(Annun,line+V(.004f*k,0,.001f*side),V(.0032f,.0008f,.001f),Quaternion.Euler(0,45*side*k,0));
        }
        string name=s<0?"VHF 1":"VHF 2";
        Hot(s<0?Command.Rmp1Swap:Command.Rmp2Swap,name+" | transfer active / standby",swap,V(.027f,.016f,.03f));
        string[] band={"VHF1","VHF2","VHF3","HF1","AM","HF2"};
        for(int i=0;i<6;i++){
            var key=p+V(-.043f+.019f*(i%3),.012f,.018f-.021f*(i/3));
            Box(Guard,key,V(.017f,.009f,.016f));
            Legend(band[i],key+V(0,.0049f,-.002f),.0041f,Letter,90);
            Box(i==(s<0?0:1)?Annun:Trim,key+V(0,.005f,.0045f),V(.009f,.0008f,.0016f));
        }
        // Split the concentric encoder into two non-overlapping pick regions.
        // The coarse knurled skirt is on the left, the fine cap on the right.
        var tune=p+V(.029f,.008f,.001f);
        Rod(Guard,tune,tune+V(0,.007f,0),.0215f,24);
        Rod(BusTrim,tune+V(0,.007f,0),tune+V(0,.016f,0),.019f,24);
        Rod(Knob,tune+V(0,.016f,0),tune+V(0,.027f,0),.012f,20);
        for(int i=0;i<22;i++){
            float a=i*Tau/22;
            Box(BusLight,tune+V(.019f*Mathf.Sin(a),.011f,.019f*Mathf.Cos(a)),
                V(.0016f,.007f,.0014f),Quaternion.Euler(0,a*Mathf.Rad2Deg,0));
        }
        for(int k=-1;k<=1;k+=2){
            var cmd=s<0?(k<0?Command.Rmp1Mhz:Command.Rmp1Khz):(k<0?Command.Rmp2Mhz:Command.Rmp2Khz);
            Hot(cmd,name+(k<0?" STBY | 1 MHz   L +  R -":" STBY | 25 kHz   L +  R -"),
                tune+V(.012f*k,.021f,0),V(.022f,.013f,.042f));
            Legend(k<0?"MHZ":"KHZ",tune+V(.013f*k,.0005f,-.027f),.0049f,Letter,90);
        }
        string[] nav={"NAV","VOR","ILS","MLS","ADF","BFO"};
        for(int i=0;i<6;i++){
            var key=p+V((i-2.5f)*.018f,.012f,-.044f);
            Box(Bakelite,key,V(.0165f,.009f,.015f));
            Legend(nav[i],key+V(0,.0049f,0),.0042f,Letter,90);
        }
        var acp=V(.188f*s,.047f,17.556f);
        Box(BusFrame,acp,V(.116f,.01f,.122f));
        string[] txNames={"1","2","3","HF","INT","PA"};
        for(int k=0;k<6;k++){
            var tx=acp+V((k-2.5f)*.0185f,.013f,.042f);
            Box(Guard,tx,V(.0174f,.013f,.017f));
            Legend(txNames[k],tx+V(0,.007f,-.002f),.0047f,Letter,90);
            for(int r=0;r<2;r++){
                var pot=tx+V(0,-.007f,-.026f-r*.048f);
                Rod(Bakelite,pot,pot+V(0,.012f,0),.0083f,12);
                Rod(BusLight,pot+V(0,.012f,0),pot+V(0,.018f,0),.0061f,12);
                Box(Plate,pot+V(0,.0185f,.002f),V(.0014f,.0007f,.006f));
            }
        }
        Legend("VOR  ILS  ADF  MKR  INT",acp+V(0,.0058f,-.006f),.005f,Letter,90);
        for(int i=0;i<2;i++)
            Hot(i==0?Command.Rmp1Tx:Command.Rmp2Tx,i==0?"VHF 1 | select transmitter":"VHF 2 | select transmitter",
                AcpTx(s,i),V(.017f,.013f,.022f));
        Box(BusBlue,V(.188f*s,.047f,17.469f),V(.116f,.012f,.045f));
        Box(BusFrame,V(.188f*s,.047f,17.411f),V(.116f,.012f,.063f));
        if(s<0){
            Legend("INTEG     FLOOD",V(-.188f,.054f,17.486f),.0056f,Letter,90);
            A319Pot(V(-.164f,.054f,17.469f));
            Hot(Command.PanelDim,"Display brightness | L +  R -",IntegKnob+V(0,.015f,0),V(.037f,.029f,.035f));
            Legend("SYS      GAIN      TILT",V(-.188f,.054f,17.433f),.0056f,Letter,90);
            Legend("OFF   WX RADAR   UP",V(-.188f,.054f,17.386f),.005f,Letter,90);
            A319Pot(V(-.189f,.054f,17.408f));
            Hot(Command.WxPower,"Weather radar | power",WxSelector+V(0,.014f,0),V(.032f,.03f,.033f));
            Hot(Command.WxTilt,"Radar tilt | L +  R -",WxTiltKnob+V(0,.014f,0),V(.032f,.03f,.033f));
        }else{
            Legend("FLOOD    ANN    CONSOLE",V(.188f,.054f,17.486f),.0052f,Letter,90);
            for(int i=-1;i<=1;i++)A319Pot(V(.188f+.036f*i,.054f,17.469f));
            Box(Bakelite,V(.212f,.056f,17.427f),V(.05f,.006f,.017f));
            Legend("ATC",V(.162f,.054f,17.433f),.006f,Letter,90);
            for(int j=0;j<8;j++){
                var key=V(.146f+.015f*(j%4),.054f,17.414f-.019f*(j/4));
                Rod(Bakelite,key,key+V(0,.007f,0),.0065f,12);
                Legend(j.ToString(),key+V(0,.0075f,0),.005f,Letter,90);
            }
            A319Pot(V(.222f,.054f,17.399f));
        }
    }

    void A319Pot(Vector3 p)
    {
        Rod(Guard,p,p+V(0,.004f,0),.0125f,16);
        Rod(BusLight,p+V(0,.004f,0),p+V(0,.012f,0),.0105f,16);
        Rod(Knob,p+V(0,.012f,0),p+V(0,.017f,0),.009f,16);
        Box(Plate,p+V(0,.0175f,.004f),V(.0016f,.0008f,.009f));
    }
    void A319Dials()
    {
        wxSelector=Begin("WX system selector",cabin,WxSelector);
        Rod(Guard,WxSelector,WxSelector+V(0,.009f,0),.011f,16);
        Box(Knob,WxSelector+V(0,.015f,0),V(.009f,.015f,.022f));
        Box(Plate,WxSelector+V(0,.023f,.006f),V(.002f,.001f,.008f));
        wxTiltKnob=Begin("Antenna tilt",cabin,WxTiltKnob);
        A319Pot(WxTiltKnob);
        integKnob=Begin("Instrument lighting",cabin,IntegKnob);
        A319Pot(IntegKnob);
        A319DialMotion();
    }
    void A319DialMotion()
    {
        if(wxSelector)wxSelector.localRotation=Quaternion.Euler(0,wxPower?0:180,0);
        if(wxTiltKnob)wxTiltKnob.localRotation=Quaternion.Euler(0,wxTilt*8,0);
        if(integKnob)integKnob.localRotation=Quaternion.Euler(0,brightness*60-120,0);
    }

    void A319AftConsole()
    {
        // Recessed gravity-extension handle and capped maintenance sockets.
        var p=V(0,.047f,17.09f);
        Box(BusFrame,p,V(.444f,.012f,.145f));
        for(int s=-1;s<=1;s+=2){
            var panel=p+V(.135f*s,.008f,0);
            Box(BusBlue,panel,V(.163f,.008f,.137f));
            for(int t=-1;t<=1;t+=2)
                Fastener(panel+V(t*.071f,.0042f,t*.059f),.0033f,90);
            if(s>0){
                Box(Plate,panel+V(0,.005f,.035f),V(.138f,.007f,.022f));
                Box(Guard,panel+V(0,.009f,.035f),V(.13f,.003f,.006f));
                for(int a=-1;a<=1;a+=2)Rod(Guard,panel+V(.051f*a,.005f,-.031f),panel+V(.051f*a,.023f,-.031f),.005f,10);
                Rod(Guard,panel+V(-.051f,.023f,-.031f),panel+V(.051f,.023f,-.031f),.005f,12);
            }else{
                Box(Guard,panel+V(0,.006f,-.021f),V(.109f,.006f,.047f));
                for(int j=-1;j<=1;j+=2)A319Pot(panel+V(.038f*j,.005f,.033f));
            }
        }
        Box(Guard,p+V(0,.009f,0),V(.088f,.011f,.123f));
        Box(BusRed,p+V(0,.017f,0),V(.032f,.013f,.101f));
        Box(BusRed,p+V(0,.025f,.035f),V(.06f,.013f,.029f));
        Legend("GRAVITY",p+V(0,.032f,.035f),.007f,Letter,90);
        Legend("PULL",p+V(0,.024f,-.017f),.007f,Letter,90);
        for(int i=0;i<3;i++)Rod(Guard,p+V(-.229f,.009f+.006f*i,-.074f),p+V(.229f,.009f+.006f*i,-.074f),.0034f,10);
    }
}
