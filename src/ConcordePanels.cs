using System.Globalization;
using UnityEngine;

internal sealed partial class Jet
{
    const int FrostedC=0x19201a,GuardC=0x67453b;
    static readonly string[] engineRowsC={"N2","N1","FUEL","EGT","AREA"};
    static readonly string[] warningCaptionC={"VISOR","NOSE","GEAR","STALL","O/SPEED","CAB ALT","HYD","DOOR","ELEC","ENG","AIR","STRUCT"};
    readonly Material[] warningLensC=new Material[12];
    int lastCautionC=-2;
    bool wasAcknowledgedC;

    void KeyC(Vector3 p,float w,float h,string text,Command command,int channel=0)
    {
        CastPanel(DialEdgeC,p+Vector3.forward*.005f,V(w+.007f,h+.006f,.017f),Quaternion.identity,.004f);
        CastPanel(FaceC,p,V(w,h,.019f),Quaternion.identity,.004f);
        Legend(text,p-Vector3.forward*.010f,Mathf.Min(h*.46f,w*1.04f/text.Length),ScaleC);
        Hot(command,text,p,V(w+.002f,h+.004f,.030f),null,channel);
    }

    ReadoutC DigitsC(Transform parent,Vector3 p,float width,string initial)
    {
        bool mode=width==.121f;
        return new ReadoutC(this,parent,p,mode?.089f:width*.89f,
            mode?.015f:.025f,initial,false);
    }

    void ConcordeGlareshield(Transform deck,float f,float z)
    {
        Begin("Concorde split AFCS glareshield",deck,Vector3.zero);
        CastPanel(DeckShadeC,V(0,f+1.233f,z+.981f),V(1.143f,.214f,.164f),Quaternion.identity,.027f);
        CastPanel(DeckPanelC,V(0,f+1.237f,z+.890f),V(1.089f,.179f,.013f),Quaternion.identity,.006f);
        foreach(int side in new[]{-1,1}){
            Quaternion tilt=Quaternion.Euler(7,-side*9,0);
            var p=V(side*.738f,f+1.191f,z+.958f);
            CastPanel(DeckShadeC,p,V(.337f,.131f,.228f),tilt,.027f);
            CastPanel(DeckTrimC,p+tilt*V(0,.007f,-.137f),V(.322f,.088f,.018f),tilt,.009f);
            for(int i=0;i<4;i++){
                var lens=p+tilt*V(side*(i-1.5f)*.073f,.014f,-.150f);
                CastPanel(0x21241e,lens,V(.067f,.035f,.016f),tilt,.005f);
                Legend(i==0?"LAND":i==1?"INS":i==2?"RDR":"WARN",lens+tilt*V(0,0,-.009f),.012f,ScaleC,7,-side*9);
            }
            for(int i=0;i<5;i++){
                var a=p+tilt*V(side*(.031f+i*.036f),.077f,-.099f);
                Rod(SatinC,a,a+tilt*V(0,0,.188f),.004f,11);
            }
        }
        AfcsHardwareC(deck,f,z);
    }

    void ConcordePilotAuxiliary(Transform deck,float f,float z,int side)
    {
        Begin("Concorde pilot lower and outer instruments "+side,deck,Vector3.zero);
        var lower=V(side*.705f,f+.538f,z+.914f);
        CastPanel(DeckPanelC,lower,V(.806f,.094f,.054f),Quaternion.identity,.015f);
        for(int i=0;i<4;i++){
            var p=V(side*((side>0?.455f:.395f)+i*.168f),f+.591f,z+.892f);
            CastPanel(FaceC,p,V(.153f,.062f,.021f),Quaternion.identity,.007f);
            Legend(i==0?"DME":i==1?"FD":i==2?"ADF":"NAV",p+V(-.016f,.011f,-.011f),.014f,ScaleC);
            Dial(p.x+.040f,p.y-.008f,p.z-.013f,.014f,SatinC);
        }
        for(int i=0;i<2;i++){
            var p=V(side*(.75f+i*.138f),f+.530f,z+.883f);
            CastPanel(FrostedC,p,V(.101f,.029f,.016f),Quaternion.identity,.004f);
            Legend(i==0?"VOR":"ILS",p-Vector3.forward*.009f,.012f,ScaleC);
        }
        for(int i=0;i<2;i++){
            var strip=V(side*(.562f+i*.255f),f+.879f,z+.889f);
            Box(DeckPanelC,strip+V(0,0,.013f),V(.023f,.171f,.008f));
            CastPanel(FaceC,strip,V(.026f,.178f,.022f),Quaternion.identity,.004f);
            for(int k=0;k<9;k++){
                var p=strip+V(0,(k-4)*.016f,-.012f);
                Box(ScaleC,p,V(k%4==0?.023f:.013f,.0012f,.0014f));
            }
            int index=(side>0?2:0)+i;
            tapeOriginC[index]=strip;
            tapeC[index]=Begin("Concorde vertical indicator "+index,deck,strip);
            Panel(NeedleC,strip+V(-.012f,.006f,-.015f),strip+V(.012f,0,-.015f),
                strip+V(-.012f,-.006f,-.015f),strip+V(-.012f,.006f,-.015f));
            Begin("Concorde standby instruments "+index,deck,Vector3.zero);
        }
        var outer=V(side*1.034f,f+.682f,z+.876f);
        CastPanel(DeckPanelC,outer+V(0,0,.021f),V(.099f,.101f,.019f),Quaternion.identity,.006f);
        CastPanel(DeckShadeC,outer,V(.091f,.091f,.035f),Quaternion.identity,.009f);
        Legend(side<0?"TCAS":"NAV",outer+V(0,.036f,-.018f),.010f,ScaleC);
        CastPanel(0x171f1b,outer+V(0,-.005f,-.019f),V(.081f,.048f,.008f),Quaternion.identity,.010f);
        for(int i=0;i<3;i++)
            Box(0x626a58,outer+V((i-1)*.013f,-.006f+i*.006f,-.024f),V(.0044f,.0025f,.002f));
        if(side<0){
            var standby=V(-.367f,f+.916f,z+.889f);
            Rod(DialEdgeC,standby+Vector3.forward*.017f,standby,.044f,24);
            Rod(0x242a28,standby,standby-Vector3.forward*.004f,.038f,24);
            standbyHorizonC=Begin("Concorde standby horizon card",deck,standby);
            Grid(0x3c4b55,24,4,(u,v)=>standby+V(.033f*Mathf.Cos(Mathf.PI*u)*v,
                .033f*Mathf.Sin(Mathf.PI*u)*v,-.005f));
            Grid(0x302b20,24,4,(u,v)=>standby+V(.033f*Mathf.Cos(Mathf.PI*u)*v,
                -.033f*Mathf.Sin(Mathf.PI*u)*v,-.005f),true);
            Begin("Concorde standby aircraft reference",deck,Vector3.zero);
            Rod(NeedleC,standby+V(-.022f,0,-.007f),standby+V(.022f,0,-.007f),.0016f,8);
        }
    }

    void ConcordeEnginePanel(Transform deck,float f,float z)
    {
        Begin("Concorde centre dash brake and fuel panels",deck,Vector3.zero);
        var fuel=V(.060f,f+1.080f,z+.908f);
        CastPanel(DialEdgeC,fuel,V(.244f,.075f,.027f),Quaternion.identity,.009f);
        CastPanel(FrostedC,fuel-Vector3.forward*.014f,V(.161f,.030f,.009f),Quaternion.identity,.004f);
        Legend("FUEL CONTENTS KG",fuel+V(0,.025f,-.016f),.013f,ScaleC);
        fuelDisplayC=DigitsC(deck,fuel-Vector3.forward*.021f,.17f,"00000");
        var brake=V(-.193f,f+1.069f,z+.909f);
        CastPanel(FaceC,brake,V(.096f,.098f,.023f),Quaternion.identity,.007f);
        Legend("BRAKES",brake+V(0,.034f,-.012f),.012f,ScaleC);
        Dial(brake.x,brake.y-.005f,brake.z-.019f,.027f,SatinC);
        OlympusGauges(deck,f,z);
        for(int i=0;i<4;i++){
            float x=(i-1.5f)*.105f;
            Begin("Concorde thrust management lights "+(i+1),deck,Vector3.zero);
            AnnunciatorC(i,V(x-.020f,f+.999f,z+.894f),V(.035f,.024f,.018f),"CON");
            AnnunciatorC(4+i,V(x+.019f,f+.999f,z+.894f),V(.034f,.024f,.018f),"REV");
            Legend((i+1).ToString(),V(x,f+.484f,z+.874f),.012f,ScaleC);
        }
    }

    void ConcordePedestal(Transform deck,float f,float z)
    {
        Begin("Concorde throttle quadrant and radio stack",deck,Vector3.zero);
        var radio=V(0,f+.549f,z-.774f);
        var rotation=Quaternion.Euler(73,0,0);
        CastPanel(DeckPanelC,radio,V(.347f,.227f,.036f),rotation,.012f);
        CastPanel(FrostedC,radio+rotation*V(0,.055f,-.020f),V(.225f,.043f,.011f),rotation,.004f);
        radioDisplayC=DigitsC(deck,radio+rotation*V(0,.055f,-.027f),.20f,"118.000");
        radioDisplayC.transform.localRotation=rotation;
        Legend("VHF 1",radio+rotation*V(0,.091f,-.020f),.012f,ScaleC,73);
    }

    void ConcordeOverhead(Transform deck,float f,float z)
    {
        Begin("Concorde forward and aft overhead systems",deck,Vector3.zero);
        for(int bank=0;bank<3;bank++){
            var center=V(0,f+1.854f+(1-bank)*.032f,z+.528f-bank*.348f);
            CastPanel(DeckShadeC,center,V(.985f,.077f,.328f),Quaternion.Euler(5,0,0),.014f);
            for(int column=0;column<5;column++){
                var group=center+V(.181f*(column-2),-.047f,0);
                CastPanel(DeckPanelC,group,V(.171f,.022f,.294f),Quaternion.identity,.010f);
                OverheadFaceC(group,bank,column);
                for(int row=0;row<4;row++){
                    var p=group+V(0,-.015f,(row-1.5f)*.065f);
                    if(p.z-z>.193f&&p.z-z<.379f||Mathf.Abs(p.z-z+.035f)<.111f&&column>0&&column<4)continue;
                    OverheadCellC(p,bank,column,row);
                }
            }
        }
        ConcordeWarningPanel(deck,f,z);
        ConcordeLightRail(deck,f,z);
        Begin("Concorde overhead side rails",deck,Vector3.zero);
        for(int side=-1;side<=1;side+=2){
            var p=V(side*.555f,f+1.832f,z-.147f);
            CastPanel(DeckTrimC,p,V(.129f,.158f,1.339f),Quaternion.Euler(3,0,side*12),.015f);
            for(int i=0;i<10;i++){
                var a=p+V(0,-.069f,(i-4.5f)*.118f);
                Rod(SatinC,a,a-Vector3.up*.013f,.019f,16);
                Rod(FaceC,a-Vector3.up*.013f,a-Vector3.up*.029f,.010f,16);
            }
        }
    }

    void ConcordeEngineerRacks(Transform deck,float f,float z)
    {
        Begin("Concorde engineer fuel synoptic and aft breakers",deck,Vector3.zero);
        // Breaker strips below the live hydraulic and power panels.
        for(int i=0;i<3;i++){
            var rack=V(.94f,f+.693f,z+.537f-i*.318f);
            CastPanel(DeckPanelC,rack,V(.03f,.211f,.304f),Quaternion.identity,.008f);
            Legend(i==0?"FUEL":i==1?"AIR":"AC BUS",rack+V(-.016f,.083f,0),.014f,ScaleC,0,90);
            for(int row=0;row<3;row++)
            for(int col=0;col<6;col++){
                var p=rack+V(-.014f,.040f-.052f*row,(col-2.5f)*.045f);
                Rod(SatinC,p,p-Vector3.right*.006f,.014f,15);
                Rod(FaceC,p-Vector3.right*.006f,p-Vector3.right*.018f,.011f,15);
            }
        }
        var centre=V(.965f,f+.676f,z-.701f);
        CastPanel(FaceC,centre,V(.091f,.243f,.309f),Quaternion.identity,.012f);
        Legend("FUEL TRIM",centre+V(-.056f,.098f,0),.020f,ScaleC,0,90);
        for(int i=0;i<6;i++){
            var a=centre+V(-.054f,Mathf.Abs(i-2.5f)*-.019f+.054f,(i-2.5f)*.044f);
            CastPanel(DialEdgeC,a,V(.013f,.054f,.034f),Quaternion.identity,.003f);
            Rod(ScaleC,a+V(-.008f,-.028f,0),centre+V(-.062f,-.048f,0),.0017f,9);
            Rod(0x8c8878,a-Vector3.up*.094f,a+V(-.017f,-.073f,.002f),.0057f,11);
        }
        var breakers=V(.832f,f+1.285f,z-.976f);
        CastPanel(DeckPanelC,breakers,V(.812f,.553f,.062f),Quaternion.identity,.011f);
        for(int row=0;row<6;row++)
        for(int col=0;col<12;col++){
            var p=breakers+V((col-5.5f)*.056f,(row-2.5f)*.074f,.036f);
            Rod(DialEdgeC,p,p+Vector3.forward*.009f,.013f,15);
            Rod(FaceC,p+Vector3.forward*.009f,p+Vector3.forward*.022f,.009f,15);
        }
    }

    void ConcordeWarningPanel(Transform deck,float f,float z)
    {
        Begin("Concorde master warning captions",deck,Vector3.zero);
        var plate=V(0,f+1.723f,z-.371f);
        CastPanel(DeckShadeC,plate+Vector3.forward*.023f,V(.902f,.128f,.071f),Quaternion.identity,.011f);
        for(int i=0;i<warningCaptionC.Length;i++){
            var p=plate+V(((i%6)-2.5f)*.143f,(i/6==0?.032f:-.024f),-.019f);
            int slot=(i<5?0xaa52519:0xab5552a)+i;
            var lens=warningLensC[i]=Paint(slot);
            lens.EnableKeyword("_EMISSION");lens.SetColor("_EmissionColor",Color.black);
            CastPanel(slot,p,V(.127f,.043f,.029f),Quaternion.identity,.005f);
            Legend(warningCaptionC[i],p-Vector3.forward*.015f,.014f,ScaleC);
            Hot(Command.ConcordeWarningReset,warningCaptionC[i]+" acknowledge",p,V(.129f,.046f,.046f),null,i);
        }
    }

    internal void ConcordeCaution(int index,bool acknowledged)
    {
        if(!warningLensC[0]||index==lastCautionC&&wasAcknowledgedC==acknowledged)return;
        if(lastCautionC>=0)warningLensC[lastCautionC].SetColor("_EmissionColor",Color.black);
        if(index>=0)warningLensC[index].SetColor("_EmissionColor",(index<5?new Color(.87f,.070f,.031f):
            new Color(.65f,.297f,.030f))*(acknowledged?.29f:1));
        lastCautionC=index;wasAcknowledgedC=acknowledged;
    }

    void RefreshConcordePanel(float speed,float altitude,float heading,bool ap,int frequency)
    {
        if(!afcsValuesC[0])return;
        string speedText=AfcsC!=null&&AfcsC.SpeedMode==ConcordeSpeedControl.MachHold?
            AfcsC.Mach.ToString("0.00",CultureInfo.InvariantCulture):Mathf.RoundToInt(speed*1.943844f).ToString("000",CultureInfo.InvariantCulture);
        string headingText=(Mathf.RoundToInt(heading+360)%360).ToString("000",CultureInfo.InvariantCulture);
        string altitudeText=Mathf.RoundToInt(altitude*3.28084f).ToString("00000",CultureInfo.InvariantCulture);
        string radioText=(frequency*.001f).ToString("000.000",CultureInfo.InvariantCulture);
        string fuelText=Mathf.RoundToInt(jumboFuelKg).ToString("00000",CultureInfo.InvariantCulture);
        string speedMode=AfcsC==null?"AT":AfcsC.SpeedMode==ConcordeSpeedControl.MachHold?"MACH":"IAS";
        string lateralMode=AfcsC==null?"HDG":AfcsC.Lateral==ConcordeLateralControl.Roll?"ROLL":"HDG";
        string verticalMode=AfcsC==null?"ALT":AfcsC.Vertical==ConcordeVerticalControl.Pitch?"PITCH":
            AfcsC.Vertical==ConcordeVerticalControl.VerticalSpeed?"V/S":"ALT";
        string apMode=ap?"AP "+(AfcsC==null?1:AfcsC.Autopilot):"AP";
        bool autoThrust=AfcsC!=null&&AfcsC.Throttles!=0;
        string state=speedText+headingText+altitudeText+radioText+fuelText+speedMode+lateralMode+verticalMode+apMode+(autoThrust?"1":"0");
        if(state==afcsSignatureC)return;
        afcsSignatureC=state;
        afcsValuesC[0].text=speedText;afcsValuesC[1].text=headingText;afcsValuesC[2].text=altitudeText;
        radioDisplayC.text=radioText;fuelDisplayC.text=fuelText;
        afcsModeC[0].text=speedMode;afcsModeC[1].text=lateralMode;afcsModeC[2].text=verticalMode;afcsModeC[3].text=apMode;
        for(int i=0;i<modeLampsC.Length;i++)
            modeLampsC[i].SetColor("_EmissionColor",(i==0?autoThrust:ap)?new Color(.062f,.265f,.111f):Color.black);
    }
}
