using UnityEngine;

internal sealed partial class Jet
{
    static Vector3 Neo19Isis=>V(-.162f,.188f,18.072f);
    void Neo19Centre()
    {
        var p=Neo19Isis;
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
        // Sealed position for the optional round radio magnetic indicator.
        var blank=p+V(0,-.116f,.015f);
        CastPanel(Plate,blank,V(.098f,.099f,.018f),Quaternion.identity,.012f);
        CastPanel(BusBlue,blank-V(0,0,.009f),V(.091f,.092f,.003f),Quaternion.identity,.014f);
        for(int s=-1;s<=1;s+=2)for(int j=-1;j<=1;j+=2)
            Fastener(blank+V(.035f*s,.036f*j,-.011f),.0029f);
        var badge=V(-.162f,.276f,18.101f);
        Box(Guard,badge,V(.093f,.045f,.008f));
        Legend(CeoType,badge+V(0,.012f,-.0048f),.0079f,Knob);
        Legend("CFM "+CeoEngineType,badge-V(0,.0001f,.0048f),.0064f);
        Legend("FULL "+Mathf.RoundToInt(NeoLeadingAngle(1))+" / "+Mathf.RoundToInt(NeoTrailingAngle(1,0)),
            badge-V(0,.013f,.0048f),.0053f,Knob);
    }

    void Neo19TransferPanel(int s)
    {
        var p=V(.838f*s,.2f,18.087f);
        CastPanel(BusFrame,p+V(0,0,.027f),V(.061f,.178f,.041f),Quaternion.identity,.005f);
        for(int j=-1;j<=1;j+=2){
            float y=p.y+.056f*j;
            Dial(p.x,y,18.092f,.012f,Knob);
            for(int k=-3;k<=3;k++){
                var q=Quaternion.Euler(0,0,32*k);
                Box(Letter,V(p.x,y,18.092f)+q*V(0,.017f,0),V(.0011f,.003f,.0006f),q);
            }
            Legend(j>0?"PFD":"ND",V(p.x,y+.024f,18.091f),.0062f);
            Fastener(p+V(.022f*j,.081f*j,.005f),.0025f);
        }
        Box(Plate,p+V(0,0,.002f),V(.034f,.026f,.01f));
        CastPanel(Bakelite,p-V(0,0,.003f),V(.029f,.021f,.008f),Quaternion.identity,.002f);
        Legend("PFD/ND",p+V(0,.02f,.004f),.0061f);
        Legend("XFR",p-V(0,0,.008f),.0075f);
        Hot(s<0?Command.Neo19TransferL:Command.Neo19TransferR,s<0?"CAPT PFD/ND XFR":"F/O PFD/ND XFR",p,V(.04f,.033f,.026f));
    }

    void Neo19Switching()
    {
        string[] labels={"ATT HDG","AIR DATA","EIS DMC","ECAM/ND XFR"};
        var q=Quaternion.Euler(BusTilt,0,0);
        for(int i=0;i<4;i++){
            float x=(i-1.5f)*.041f;
            Vector3 At(float dx,float dy,float d)=>BusFms(0,x+dx,.111f+dy,d);
            Rod(Plate,At(0,0,.032f),At(0,0,.036f),.014f,16);
            Rod(Knob,At(0,0,.036f),At(0,0,.055f),.011f,16);
            for(int k=-1;k<=1;k++){
                var a=q*Quaternion.Euler(0,0,-k*54);
                Box(Letter,At(0,0,.033f)+a*V(0,.016f,0),V(.0013f,.004f,.0007f),a);
            }
            Legend(labels[i],At(0,.027f,.033f),.0048f,Letter,BusTilt);
            Legend("NORM",At(0,.021f,.033f),.0036f,Letter,BusTilt);
            Legend(i==3?"CAPT     F/O":"CAPT 3   F/O 3",At(0,-.018f,.033f),.0037f,Letter,BusTilt);
            if(i==3)Hot(Command.Neo19EcamTransfer,"ECAM/ND XFR | CAPT / NORM / F/O",At(0,0,.055f),V(.029f,.022f,.024f));
            else Box(Plate,At(0,.004f,.0555f),V(.002f,.012f,.001f),q);
        }
    }
}
