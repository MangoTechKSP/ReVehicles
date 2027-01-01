using UnityEngine;

internal sealed partial class Jet
{
    const int BeamLensC=0x19bec7cc;
    readonly Transform[] podsC=new Transform[2],lightKeysC=new Transform[13];
    readonly float[] podTravelC=new float[2];
    readonly Vector3[] doorPivotC=new Vector3[2];
    readonly Material[] extensionLensC=new Material[2];
    internal int LandingExtendC=-1,LandingCircuitC=-1;
    internal bool TurnSelectedC,TaxiSelectedC,CabinSelectedC,FloodSelectedC,InspectionSelectedC;
    int luminousC;
    // Each pod, its projector and the point supplied to the cloud provider
    // share a local frame on the moving wing spar.
    void MainLampC(int index,Vector3 origin,Vector3 lens)
    {
        var hinge=lens+V(0,.088f,-.093f);
        lens-=Vector3.up*.061f;
        doorPivotC[index]=hinge-origin;
        Begin("Concorde lamp recess "+index,deltaC[index],hinge,origin);
        CastPanel(0x535a61,hinge+V(0,-.012f,.085f),V(.263f,.022f,.268f),Quaternion.identity,.010f);
        CastPanel(0x192129,hinge+V(0,-.019f,.085f),V(.238f,.017f,.248f),Quaternion.identity,.007f);
        var socket=podsC[index]=Begin("Concorde retractable landing lamp "+index,deltaC[index],hinge,origin);
        Rod(Steel,hinge-V(.121f,0,0),hinge+V(.121f,0,0),.016f,24);
        Rod(0x2c3033,lens-V(0,0,.069f),lens+V(0,0,.043f),.105f,36);
        Rod(0x858c91,lens+V(0,0,.043f),lens+V(0,0,.062f),.107f,40);
        Rod(Al,lens+V(0,0,.062f),lens+V(0,0,.071f),.099f,40);
        Rod(BeamLensC+index,lens+V(0,0,.071f),lens+V(0,0,.077f),.091f,40);
        for(int n=0;n<12;n++){
            var p=lens+V(.101f*Mathf.Cos(n*Tau/12),.101f*Mathf.Sin(n*Tau/12),.062f);
            Rod(Steel,p,p+V(0,0,.004f),.0033f,9);
        }
        for(int s=-1;s<=1;s+=2){
            Rod(Al,hinge+V(.098f*s,0,0),lens+V(.096f*s,0,-.019f),.014f,18);
            var bearing=lens+V(.104f*s,0,-.019f);
            Rod(Chrome,bearing-V(.011f,0,0),bearing+V(.011f,0,0),.022f,18);
        }
        CastPanel(0xdfdfdc,lens+V(0,-.104f,-.002f),V(.237f,.019f,.173f),Quaternion.identity,.006f);
        Beam(index,socket,lens-hinge+V(0,0,.105f),4.09f,0,178,23);
        // Boot flush. The spar still carries a sealed cover at zero travel.
        socket.gameObject.SetActive(false);
        Begin("Concorde landing light cover "+index,deltaC[index],hinge,origin);
        CastPanel(0xbfc3c4,hinge+V(0,-.031f,.085f),V(.219f,.010f,.233f),Quaternion.identity,.004f);
        for(int i=0;i<4;i++){
            var corner=hinge+V((i%2==0?1:-1)*.116f,-.024f,.085f+(i<2?1:-1)*.119f);
            Rod(Steel,corner,corner-Vector3.up*.004f,.007f,14);
        }
    }

    internal void DriveLandingC(bool master,float dt)
    {
        int extend=LandingExtendC<0?(master?3:0):LandingExtendC;
        int lamps=LandingCircuitC<0?(master?3:0):LandingCircuitC;
        for(int i=0;i<2;i++){
            var pod=podsC[i];
            if(!pod)continue;
            int bit=1<<i;
            float position=podTravelC[i]=Mathf.MoveTowards(podTravelC[i],(extend&bit)==0?0:1,dt*.66f);
            bool visible=position>.002f;
            if(pod.gameObject.activeSelf!=visible)pod.gameObject.SetActive(visible);
            float swing=1-Mathf.SmoothStep(0,1,position);
            pod.localRotation=Quaternion.Euler(-84*swing,0,0);
            pod.localPosition=doorPivotC[i]+Vector3.up*(.036f*swing);
            bool on=(lamps&bit)!=0&&position>=.99f&&!distant;
            if(((luminousC&bit)!=0)!=on){
                luminousC^=bit;
                Luminous(BeamLensC+i,on,2.1f);
            }
            if(approach[i]&&approach[i].enabled!=on)approach[i].enabled=on;
        }
    }

    // Cockpit selections stay visible even when a gear or ground interlock
    // prevents the lamp from shining.
    void ConcordeLightRail(Transform deck,float f,float z)
    {
        string[] labels={"EXT L","EXT R","LAND L","LAND R","NAV","BCN","STRB","LOGO","WING","CAB","FLOOD","TAXI","TURN"};
        Command[] keys={Command.LampC,Command.LampC,Command.LampC,Command.LampC,
            Command.Navigation,Command.Beacon,Command.Strobe757,Command.LampC,
            Command.Inspect757,Command.Lights,Command.ConcordeFlood,Command.Taxi,Command.LampC};
        string[] tips={"Left landing light | Extend / retract","Right landing light | Extend / retract",
            "Left landing light | On / off","Right landing light | On / off","Position","Anti-collision",
            "White strobe","Tail logo","Wing inspection","Cabin lights","Flood","Taxi","Runway turnoff"};
        Begin("Concorde forward overhead light selectors",deck,Vector3.zero);
        var rail=V(0,f+1.746f,z+.279f);
        CastPanel(PlateOlympic,rail,V(.945f,.032f,.154f),Quaternion.identity,.010f);
        Vector3 P(int i)=>rail+V((i-6)*.071f,-.020f,0);
        for(int i=0;i<keys.Length;i++){
            var p=P(i);
            var down=Vector3.down;
            Rod(0x756a56,p,p+down*.005f,.018f,20);
            Rod(FaceC,p+down*.005f,p+down*.011f,.015f,20);
            Legend(labels[i],p+V(0,.0025f,-.053f),.010f,ScaleC,-90);
            Legend(i<2?"RETR":"OFF",p+V(0,.0025f,.053f),.008f,ScaleC,-90);
            if(i==0||i==4||i==9||i==11||i==12){
                var guard=p+V(i==12?.031f:-.032f,0,0);
                for(int s=-1;s<=1;s+=2)Rod(SatinC,guard+V(0,0,s*.04f),guard+V(0,-.048f,s*.04f),.0036f,12);
                Rod(SatinC,guard+V(0,-.048f,-.04f),guard+V(0,-.048f,.04f),.0036f,12);
            }
            if(i<2){
                int lens=0x16141e33+i;
                extensionLensC[i]=Paint(lens);
                extensionLensC[i].EnableKeyword("_EMISSION");
                CastPanel(lens,p+V(0,0,-.033f),V(.051f,.010f,.014f),Quaternion.identity,.003f);
                Legend("EXT",p+V(0,-.006f,-.033f),.008f,ScaleC,-90);
            }
        }
        for(int i=0;i<keys.Length;i++){
            var pivot=P(i)-Vector3.up*.010f;
            var tip=pivot-Vector3.up*.033f;
            var key=lightKeysC[i]=Begin("Concorde light toggle "+labels[i],deck,pivot);
            Rod(Chrome,pivot,tip,.005f,14);
            Rod(0xafa58e,tip+Vector3.up*.014f,tip-Vector3.up*.008f,.0082f,16);
            Ball(0xbdb6a4,tip-Vector3.up*.008f,V(.0083f,.004f,.0083f),16);
            Hot(keys[i],tips[i],tip,V(.043f,.040f,.043f),key,i);
        }
    }

    void MoveLightRailC(float dt)
    {
        float travel=Application.isPlaying?dt*410:360;
        int extend=LandingExtendC<0?(landingOn?3:0):LandingExtendC;
        int lamps=LandingCircuitC<0?(landingOn?3:0):LandingCircuitC;
        for(int i=0;i<lightKeysC.Length;i++){
            bool selected=i<2?(extend&(1<<i))!=0:i<4?(lamps&(1<<(i-2)))!=0:i==4?navigationOn:
                i==5?beaconOn:i==6?strobesSelected:i==7?logoSelected:i==8?InspectionSelectedC:
                i==9?CabinSelectedC:i==10?FloodSelectedC:i==11?TaxiSelectedC:TurnSelectedC;
            var lever=lightKeysC[i];
            lever.localRotation=Quaternion.RotateTowards(lever.localRotation,Quaternion.Euler(selected?32:-32,0,0),travel);
            if(i<2)extensionLensC[i].SetColor("_EmissionColor",podTravelC[i]>.001f?new Color(.05f,.22f,.68f):Color.black);
        }
    }
}
