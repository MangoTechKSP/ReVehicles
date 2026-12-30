using UnityEngine;

internal sealed partial class Jet
{
    internal bool maxPanel=>type==Airliner.Max9||type==Airliner.Max8;
    internal bool dualVhf=>twinRmp||maxPanel;

    // Two independent tuning panels share the aircraft's selected transmitter.
    // Only a transfer or a change of transmitter can affect the tower bridge.
    void MaxRadio(int side)
    {
        bool left=side<0;
        string id=left?"VHF 1":"VHF 2";
        var origin=V(side*.084f,.119f,17.309f);
        Vector3 At(float dx,float y,float z)=>origin+V(dx,y,z);
        Box(Plate,At(0,-.019f,0),V(.162f,.038f,.184f));
        Box(Slate,At(0,.001f,0),V(.157f,.006f,.178f));
        for(int s=-1;s<=1;s+=2){
            Box(Guard,At(.039f*s,.006f,.044f),V(.072f,.008f,.031f));
            Legend(s<0?"ACTIVE":"STANDBY",At(.039f*s,.005f,.068f),.0077f,Letter,90);
            for(int j=-1;j<=1;j+=2)Fastener(At(s*.071f,.005f,.078f*j),.0038f,90);
        }
        var swap=At(0,.011f,.012f);
        Box(Bakelite,swap,V(.036f,.014f,.02f));
        for(int i=-1;i<=1;i+=2){
            var arrow=swap+V(0,.0077f,i*.003f);
            Box(Knob,arrow,V(.023f,.001f,.0013f));
            Box(Knob,arrow+V(.01f*i,0,.0016f*i),V(.006f,.001f,.0015f),Quaternion.Euler(0,32,0));
        }
        Hot(left?Command.Rmp1Swap:Command.Rmp2Swap,id+"  |  Transfer",swap,V(.041f,.022f,.026f));
        var tx=At(-.053f,.01f,.011f);
        Box(Guard,tx,V(.039f,.012f,.025f));
        Legend("MIC",tx+V(0,.0065f,-.004f),.007f,Letter,90);
        Hot(left?Command.Rmp1Tx:Command.Rmp2Tx,id+"  |  Select transmitter",tx,V(.042f,.019f,.03f));
        Legend(id,At(.049f,.005f,.011f),.009f,Letter,90);
        for(int k=-1;k<=1;k+=2){
            var p=At(k*.04f,.005f,-.042f);
            Rod(Guard,p,p+V(0,.008f,0),.022f,24);
            Rod(Trim,p+V(0,.008f,0),p+V(0,.029f,0),.017f,24);
            for(int j=0;j<16;j++){
                float angle=j*Tau/16;
                var ridge=p+V(.017f*Mathf.Cos(angle),.01f,.017f*Mathf.Sin(angle));
                Rod(Trim,ridge,ridge+V(0,.017f,0),.00135f,5);
            }
            Rod(Knob,p+V(0,.029f,0),p+V(0,.031f,0),.014f,20);
            Legend(k<0?"MHZ":"KHZ",p+V(0,.0006f,-.032f),.008f,Letter,90);
            var cmd=left?(k<0?Command.Rmp1Mhz:Command.Rmp1Khz):(k<0?Command.Rmp2Mhz:Command.Rmp2Khz);
            Hot(cmd,id+(k<0?" STBY  |  1 MHz":" STBY  |  25 kHz"),p+V(0,.018f,0),V(.053f,.04f,.052f));
        }
    }

    void MaxVhfReadouts(int frequency)
    {
        for(int n=0;n<2;n++){
            bool transmit=transmitTwo==(n==1);
            int active=transmit?frequency:otherVhf;
            int standby=n==0?standbyOne:standbyTwo;
            int y=138*n;
            Word(1293,y+13,(active/1000f).ToString("F3",System.Globalization.CultureInfo.InvariantCulture),Ca,5);
            Word(1293,y+63,(standby/1000f).ToString("F3",System.Globalization.CultureInfo.InvariantCulture),Ca,5);
            Fill(1285,y+104,144,14,transmit?Cg:0x17201f);
        }
    }
}
