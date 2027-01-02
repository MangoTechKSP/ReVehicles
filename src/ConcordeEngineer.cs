using System.Globalization;
using UnityEngine;

internal sealed partial class Jet
{
    void BuildConcordeRat()
    {
        var spar=deltaC[0];
        var hinge=FoilC(-1,2.03f,.801f,-1);
        ratArmC=Begin("Concorde RAT swing arm",spar,hinge,FoilC(-1,1.48f,.47f,0));
        var axis=hinge+V(-.046f,-.706f,.096f);
        Rod(Steel,hinge,axis,.058f,22);
        Rod(Al,axis-Vector3.forward*.16f,axis+Vector3.forward*.15f,.072f,22);
        ratRotorC=Begin("Concorde RAT two-bladed rotor",ratArmC,axis,hinge);
        Ball(0x696c68,axis+Vector3.forward*.125f,V(.068f,.068f,.069f),22);
        foreach(int side in new[]{-1,1}){
            Grid(0x83867d,20,10,(u,v)=>{
                float radius=.067f+.298f*u,chord=.074f-.039f*u;
                return axis+V(chord*(v-.5f)+side*.047f*u,side*radius,.159f+chord*(.64f-.62f*u)*(v-.5f));
            },side<0);
            Grid(0x565952,20,10,(u,v)=>{
                float radius=.067f+.298f*u,chord=.074f-.039f*u;
                return axis+V(chord*(v-.5f)+side*.047f*u,side*radius,.153f+chord*(.64f-.62f*u)*(v-.5f));
            },side>0);
        }
        Flush();
        ratArmC.gameObject.SetActive(false);
    }

    void ConcordeEngineerServices(Transform deck,float floor,float z)
    {
        Begin("Concorde flight engineer systems panels",deck,Vector3.zero);
        // A rectangular backing forced against the curved crown used to
        // cut straight across the forward switches. Step the upper row
        // inboard and follow the same section with the support panel.
        Grid(DeckShadeC,44,48,(u,v)=>{
            float h=Mathf.Lerp(.54f,1.76f,v);
            float support=Mathf.Lerp(.958f,.826f,Mathf.SmoothStep(0,1,Mathf.InverseLerp(1.48f,1.535f,h)));
            return V(support,floor+h,z+.680f-u*1.636f);
        },true);
        for(int i=0;i<4;i++)
            GaugeC(deck,V(.941f,floor+1.223f,z+.59f-i*.120f),.042f,"N1",feC,i,0);
        GaugeC(deck,V(.941f,floor+.911f,z+.346f),.057f,"TRIM",feC,4,0);
        for(int i=0;i<3;i++)
            GaugeC(deck,V(.941f,floor+1.426f,z-.356f-i*.139f),.050f,i==0?"G":i==1?"B":"Y",feC,5+i,0);
        GaugeC(deck,V(.941f,floor+1.437f,z+.580f),.046f,"CAB",feC,8,0);
        GaugeC(deck,V(.941f,floor+1.437f,z+.453f),.046f,"DP",feC,9,0);

        const float x=.788f;
        ServicePlateC(deck,"Cabin-pressure control",x,floor+1.641f,z+.445f,.413f,.219f);
        WallSwitchC(deck,V(x,floor+1.65f,z+.596f),"SYS 1/2",ConcordeControl.PressSystem);
        WallSwitchC(deck,V(x,floor+1.65f,z+.488f),"FWD VALVE",ConcordeControl.ForwardDischarge);
        WallSwitchC(deck,V(x,floor+1.65f,z+.372f),"AFT VALVE",ConcordeControl.AftDischarge);
        WallSwitchC(deck,V(x,floor+1.65f,z+.270f),"GND RLIEF",ConcordeControl.GroundRelief);
        var target=V(x-.026f,floor+1.570f,z+.562f);
        WallSwitchC(deck,target+V(.026f,0,-.167f),"ALT SEL",ConcordeControl.CabinAltitude);
        Begin("Concorde cabin pressure indicators",deck,Vector3.zero);
        servicePressureC=WallDigitsC(deck,V(x,floor+1.348f,z+.579f),.108f,"0000");
        serviceDifferentialC=WallDigitsC(deck,V(x,floor+1.348f,z+.439f),.093f,"0.0");
        serviceTargetC=WallDigitsC(deck,target,.104f,"6500");

        ServicePlateC(deck,"Air conditioning and crossbleed",x,floor+1.641f,z-.049f,.558f,.219f);
        for(int i=0;i<4;i++)
            WallSwitchC(deck,V(x,floor+1.65f,z+.142f-i*.128f),"BLEED "+(i+1),
                (ConcordeControl)((int)ConcordeControl.Bleed1+i));
        WallSwitchC(deck,V(x,floor+1.561f,z+.067f),"X BLEED L",ConcordeControl.CrossBleedLeft);
        WallSwitchC(deck,V(x,floor+1.561f,z-.188f),"X BLEED R",ConcordeControl.CrossBleedRight);

        ServicePlateC(deck,"Engine hydraulic pumps",x,floor+1.641f,z-.650f,.582f,.219f);
        string[] pumps={"GREEN 1","GREEN 2","BLUE 3","BLUE 4","YEL 2","YEL 4"};
        for(int i=0;i<6;i++)
            WallSwitchC(deck,V(x,floor+1.65f-.089f*(i/3),z-.465f-.177f*(i%3)),pumps[i],
                (ConcordeControl)((int)ConcordeControl.Green1+i));

        EngineerRoutingC(deck,floor,z);
        LowerSystemsC(deck,floor,z);
    }

    void LowerSystemsC(Transform deck,float floor,float z)
    {
        const float x=.927f;
        ServicePlateC(deck,"Ground hydraulics",x,floor+1.288f,z-.601f,.468f,.152f);
        WallSwitchC(deck,V(x,floor+1.259f,z-.448f),"GROUND G",ConcordeControl.GroundGreen);
        WallSwitchC(deck,V(x,floor+1.259f,z-.602f),"GROUND Y",ConcordeControl.GroundYellow);
        WallSwitchC(deck,V(x,floor+1.259f,z-.756f),"RAT",ConcordeControl.Rat);

        ServicePlateC(deck,"Electrical services and transfer",x,floor+.986f,z-.522f,.845f,.340f);
        for(int i=0;i<4;i++)
            WallSwitchC(deck,V(x,floor+1.046f,z-.154f-i*.153f),"GEN "+(i+1),
                (ConcordeControl)((int)ConcordeControl.Generator1+i));
        WallSwitchC(deck,V(x,floor+.916f,z-.154f),"BAT",ConcordeControl.Battery);
        WallSwitchC(deck,V(x,floor+.916f,z-.307f),"EXT PWR",ConcordeControl.GroundPower);
        WallSwitchC(deck,V(x,floor+.916f,z-.460f),"BUS TIE 1",ConcordeControl.BusTieLeft);
        WallSwitchC(deck,V(x,floor+.916f,z-.613f),"BUS TIE 2",ConcordeControl.BusTieRight);
        Begin("Concorde main and essential bus indication",deck,Vector3.zero);
        serviceBusC=WallDigitsC(deck,V(x,floor+.986f,z-.782f),.196f,"GND");
        ServicePlateC(deck,"Fuel transfer",x,floor+1.012f,z+.079f,.342f,.137f);
    }

    void ServicePlateC(Transform deck,string title,float x,float y,float z,float width,float height)
    {
        Begin("Concorde "+title,deck,Vector3.zero);
        var p=V(x+.018f,y,z);
        CastPanel(DeckTrimC,p,V(.026f,height,width),Quaternion.identity,.008f);
        for(int i=-1;i<=1;i+=2)
            for(int j=-1;j<=1;j+=2){
                var bolt=p+V(-.014f,(height*.5f-.012f)*i,(width*.5f-.012f)*j);
                Rod(SatinC,bolt,bolt-Vector3.right*.003f,.0041f,12);
            }
        Legend(title.ToUpperInvariant(),p+V(-.017f,height*.5f-.016f,0),.011f,ScaleC,0,90);
    }

    ReadoutC WallDigitsC(Transform deck,Vector3 p,float width,string initial)
    {
        CastPanel(FrostedC,p,V(.018f,.035f,width),Quaternion.identity,.004f);
        var digits=DigitsC(deck,p-Vector3.right*.011f,width,initial);
        digits.transform.localRotation=Quaternion.Euler(0,90,0);
        return digits;
    }

    void WallSwitchC(Transform deck,Vector3 p,string label,ConcordeControl control)
    {
        Begin("Concorde engineer "+label,deck,Vector3.zero);
        CastPanel(DeckShadeC,p,V(.028f,.061f,.078f),Quaternion.identity,.006f);
        Legend(label,p+V(-.018f,.038f,0),.011f,ScaleC,0,90);
        int channel=(int)control;
        if(control==ConcordeControl.CabinAltitude){
            Rod(DialEdgeC,p-Vector3.right*.010f,p-Vector3.right*.035f,.019f,24);
            Hot(Command.ConcordeService,label,p-Vector3.right*.018f,V(.053f,.062f,.071f),null,channel);
            return;
        }
        int slot=0x8102820+channel;
        var status=serviceStatusC[channel]=Paint(slot);
        status.EnableKeyword("_EMISSION");
        status.SetColor("_EmissionColor",Color.black);
        CastPanel(slot,p+V(-.016f,-.020f,.025f),V(.007f,.014f,.021f),Quaternion.identity,.003f);
        serviceHandleC[channel]=Begin("Concorde moving "+label+" lever",deck,p);
        Rod(SatinC,p,p-Vector3.right*.019f,.014f,21);
        Rod(0xa5a194,p-Vector3.right*.013f,p-Vector3.right*.049f+Vector3.up*.011f,.005f,15);
        Ball(control==ConcordeControl.Rat?GuardC:0x9a9589,p-Vector3.right*.051f+Vector3.up*.011f,V(.010f,.008f,.008f),16);
        Hot(Command.ConcordeService,label,p+V(-.046f,.010f,0),V(.055f,.044f,.054f),serviceHandleC[channel],channel);
    }

    void ConcordeStandbyControls(Transform deck,float f,float z)
    {
        Begin("Concorde standby nose guard on center pedestal",deck,Vector3.zero);
        var p=V(.006f,f+.562f,z-.337f);
        CastPanel(GuardC,p,V(.099f,.034f,.112f),Quaternion.identity,.007f);
        Legend("STBY NOSE",p+V(0,.018f,0),.012f,ScaleC,90);
        var lever=p+V(0,.030f,-.036f);
        serviceHandleC[(int)ConcordeControl.StandbyNose]=Begin("Concorde standby lowering switch",deck,lever);
        Rod(0xad9a80,lever,lever+V(0,.025f,.013f),.008f,17);
        Hot(Command.ConcordeService,"Standby nose lowering",lever,V(.094f,.065f,.074f),null,(int)ConcordeControl.StandbyNose);
    }

    void RefreshConcordeServices()
    {
        var state=ServicesC;
        if(state==null||!serviceBusC)return;
        float Rotation(float value,float maximum)=>130-258*Mathf.Clamp01(value/maximum);
        feC[5].localRotation=Quaternion.AngleAxis(Rotation(state.Green,4500),Vector3.right);
        feC[6].localRotation=Quaternion.AngleAxis(Rotation(state.Blue,4500),Vector3.right);
        feC[7].localRotation=Quaternion.AngleAxis(Rotation(state.Yellow,4500),Vector3.right);
        feC[8].localRotation=Quaternion.AngleAxis(Rotation(state.CabinFeet,17000),Vector3.right);
        feC[9].localRotation=Quaternion.AngleAxis(Rotation(state.DifferentialPsi,12),Vector3.right);
        servicePressureC.text=Mathf.RoundToInt(state.CabinFeet).ToString("0000",CultureInfo.InvariantCulture);
        serviceDifferentialC.text=state.DifferentialPsi.ToString("0.0",CultureInfo.InvariantCulture);
        serviceTargetC.text=state.CabinTarget.ToString(CultureInfo.InvariantCulture);
        serviceBusC.text=state.External!=0?"EXT 115V":state.MainAc?"AC "+state.OnlineBuses+" 115V":state.Essential?"ESS":"OFF";
        for(int i=0;i<serviceHandleC.Length;i++){
            var handle=serviceHandleC[i];
            if(!handle)continue;
            bool selected=state.On((ConcordeControl)i);
            handle.localRotation=Quaternion.Euler(0,0,selected?-22:27);
            var status=serviceStatusC[i];
            if(!status)continue;
            bool lit=selected&&state.Essential;
            if(i<=3)lit=(state.Generators&(1<<i))!=0;
            else if(i>=18&&i<=21)lit=(state.AirGroups&(1<<(i-18)))!=0;
            else if(i==(int)ConcordeControl.GroundPower)lit=state.External!=0;
            status.SetColor("_EmissionColor",lit?new Color(.082f,.285f,.101f):Color.black);
        }
    }
}
