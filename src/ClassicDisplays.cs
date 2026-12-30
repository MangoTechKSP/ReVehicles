using UnityEngine;
using System.Globalization;

internal sealed partial class Jet
{
    int upperLight=4,lowerLight=4;
    float configUntil;
    float leftEpr,rightEpr,pressureUntil;

    internal void ClassicAction(Command action,int sign)
    {
        if(!classic)return;
        int step=sign<0?-1:1;
        switch(action){
            case Command.EcamToConfig:
                configUntil=Time.time+10;
                break;
            case Command.EcamAll:
                // Single-click traversal of the five SD pages we can populate.
                ceoPage=ceoPage==Command.EcamStatus?Command.EcamEng:(Command)((int)ceoPage+1);
                break;
            case Command.EcamUpper:upperLight=Mathf.Clamp(upperLight+step,0,4);break;
            case Command.EcamLower:lowerLight=Mathf.Clamp(lowerLight+step,0,4);break;
            default:return;
        }
        SetClassicDimmerAngles();
        nextInstrument=0;
    }

    // V2500 display input only. P5 is LP turbine exhaust total pressure,
    // P2 is inlet total pressure. Both must be absolute and in the same units.
    // The stock spool model supplies neither. A missing or stale feed must
    // never imply pressure measurements or change the simulation's thrust.
    internal void ClassicPressures(float p2Left,float p5Left,float p2Right,float p5Right)
    {
        if(!classic)return;
        float Ratio(float p2,float p5)
        {
            float ratio=p2>0&&p5>0?p5/p2:0;
            return ratio>0&&ratio<10?ratio:0;
        }
        leftEpr=Ratio(p2Left,p5Left);
        rightEpr=Ratio(p2Right,p5Right);
        pressureUntil=Time.time+1;
    }
    float ClassicEpr(int i)=>Time.time<pressureUntil?(i==0?leftEpr:rightEpr):0;
    float ClassicTravel(int i)=>individualEntries?entryTravel[i]:indicatedDoor;
    int commandedDoors;
    internal bool ClassicDoorOpen(int i)=>ClassicTravel(i)>0||(commandedDoors&(1<<i))!=0;
    internal bool ClassicOpen=>ClassicDoorOpen(0)||ClassicDoorOpen(1)||
        ClassicDoorOpen(2)||ClassicDoorOpen(3);

    string ClassicConfig(string flap)
    {
        if(ClassicOpen)return "DOOR OPEN";
        if(indicatedGear<.999f)return "GEAR";
        if(flap!="1+F"&&flap!="2"&&flap!="3")return "FLAPS";
        if(indicatedSpoilers>.03f)return "SPEED BRK";
        if(parked)return "PARK BRK";
        return null;
    }

    void ClassicWarningDisplay(float n1,bool ap,string flap)
    {
        Word(326,148,"IAE "+CeoEngineType,Cw);
        bool noPressure=ClassicEpr(0)==0||ClassicEpr(1)==0;
        Word(434,148,noPressure?"EPR XX":"EPR",noPressure?Ca:Cg);
        Word(389,122,"EPR",Cc,2);
        Word(393,84,"N1",Cc,2);
        for(int i=0;i<2;i++){
            int x=354+92*i;
            float epr=ClassicEpr(i);
            Arc(x,110,29,-.28f,Mathf.PI+.28f,Cw);
            for(int j=0;j<9;j++){
                float t=Mathf.Lerp(Mathf.PI+.28f,-.28f,j*.125f);
                float r=j%2==0?24:26;
                Trace(x+r*Mathf.Cos(t),110+r*Mathf.Sin(t),x+29*Mathf.Cos(t),110+29*Mathf.Sin(t),Cw);
            }
            if(epr>0){
                float a=Mathf.Lerp(Mathf.PI+.28f,-.28f,Mathf.Clamp01((epr-1)/.8f));
                Trace(x,110,x+26*Mathf.Cos(a),110+26*Mathf.Sin(a),Cg);
            }
            Fill(x-22,98,45,14,0x3e525d);
            Fill(x-21,99,43,12,Cb);
            Word(x-(epr>0?19:7),100,epr>0?epr.ToString("F3",CultureInfo.InvariantCulture):"XX",epr>0?Cg:Ca,2);
            Word(x-16,82,(100*n1).ToString("F1",CultureInfo.InvariantCulture),Cg,2);
            Fill(x-23,76,46,2,0x435164);
            Fill(x-23,76,Mathf.RoundToInt(46*Mathf.Clamp01(n1)),2,Cg);
        }
        // Slats extend left, trailing flaps right. Draw actual travel during
        // the change between clean detent 1 and 1+F.
        float slat=JetModel.AcfSlat(indicatedFlaps),trailing=JetModel.ClassicTrailing(indicatedFlaps,acfCleanOne);
        Word(326,58,"S",Cw,2);Word(466,58,"F",Cw,2);
        for(int i=0;i<=4;i++){
            Fill(373-Mathf.RoundToInt(33*JetModel.AcfSlat(i*.25f)),61,3,3,Cw);
            Fill(424+Mathf.RoundToInt(33*JetModel.ClassicTrailing(i*.25f,0)/25),61,3,3,Cw);
        }
        Fill(372-Mathf.RoundToInt(33*slat),57,5,6,Cg);
        Fill(423+Mathf.RoundToInt(33*trailing/25),57,5,6,Cg);
        Word(400-4*flap.Length,58,flap,flap=="TRANS"?Cc:Cg,2);
        Trace(325,51,473,51,0x405b74);
        if(caution=="STALL"||caution=="GEAR")Word(326,33,caution,caution=="STALL"?0xf52719:Ca,2);
        else if(ClassicOpen)Word(326,33,"DOOR OPEN",Ca,2);
        else if(indicatedSpoilers>.03f)Word(326,33,"SPEED BRK",Ca,2);
        else Word(326,33,enginesOn?"ENG RUN":"ENG OFF",enginesOn?Cg:Ca,2);
        Word(407,33,parked?"PARK BRK":ap?"AP 1":"MANUAL",parked?Ca:Cw,2);
        if(Time.time<configUntil){
            string item=ClassicConfig(flap);
            Word(326,12,"SIM T.O",Cc,2);
            Word(393,12,item??"CHECKS OK",item==null?Cg:Ca,2);
        }else if(noPressure)Word(326,12,"EPR N/A  N1 REF",Ca,2);
    }

    void ClassicDoors()
    {
        // Only doors 1 and 4 have independent travel. Pairs 2 and 3 are
        // structural outlines, never green indications of a sensor state.
        Arc(560,111,16,0,Mathf.PI,Cw);
        for(int s=-1;s<=1;s+=2){
            int x=560+s*16;
            Trace(x,111,x,27,Cw);Trace(x,27,560,15,Cw);
            Trace(x,77,x+s*31,65,Cw);Trace(x,69,x+s*31,63,Cw);
            for(int j=0;j<4;j++){
                int y=j==0?107:j==1?88:j==2?50:31;
                bool monitored=j==0||j==3;
                bool open=monitored&&ClassicDoorOpen((s<0?0:2)+(j==0?0:1));
                int col=!monitored?Cw:open?Ca:Cg;
                Fill(x-5,y-6,11,13,col);
                if(!open)Fill(x-3,y-4,7,9,Cb);
                Word(s<0?510:594,y-4,(j+1)+(s<0?"L":"R"),col,2);
            }
        }
        Word(519,3,"2/3 FIXED - NO SENSOR",Cw);
    }

    void ClassicWheels(string gear)
    {
        // Common extension channel. No individual brake temperatures or
        // hydraulic pressures are available on the single-part vehicle.
        bool down=gear=="DOWN",moving=gear=="TRANS";
        int col=down?Cg:moving?Ca:Cw;
        for(int j=-1;j<=1;j++){
            int x=560+46*j,y=j==0?115:76;
            for(int s=-1;s<=1;s+=2){
                int tx=x+s*8;
                Fill(tx-5,y-24,10,17,0x516576);Fill(tx-3,y-22,6,13,Cb);
                Trace(x+s*11,y+9,x,y-6,col);
                Trace(x+s*19,y-2,x+s*(moving?19:12),y-(moving?15:2),col);
            }
            Trace(x-11,y+9,x+11,y+9,col);
            if(down)for(int i=0;i<9;i++)Fill(x-6+i/2,y+5-i,13-i,1,Cg);
        }
        Word(560-4*gear.Length,72,gear,col,2);
        Word(527,49,"EXT "+Mathf.RoundToInt(100*indicatedGear)+" PCT",Cc);
        Word(508,19,parked?"PARK BRK ON":"PARK BRK OFF",parked?Ca:Cg,2);
    }

    void ClassicEngine(float n1)
    {
        Word(518,116,"IAE "+CeoEngineType,Cc,2);
        Word(549,87,"EPR",Cw,2);Word(553,61,"N1",Cw,2);
        for(int i=0;i<2;i++){
            int x=490+i*100;
            float epr=ClassicEpr(i);
            Word(x,87,epr>0?epr.ToString("F3",CultureInfo.InvariantCulture):"XX",epr>0?Cg:Ca,2);
            Word(x,61,(n1*100).ToString("F1",CultureInfo.InvariantCulture),Cg,2);
        }
        Trace(488,49,631,49,0x405b74);
        Word(499,26,"THR CMD "+Mathf.RoundToInt(leverThrust*100)+" PCT",Cc,2);
    }

    void ClassicStandby(int feet,float pitch,float sin,float cos)
    {
        // Dedicated 80x80 ISIS tile with its own attitude and tape data.
        for(int y=-29;y<=29;y++)for(int x=-24;x<=24;x++){
            float h=y*cos-x*sin+pitch*1.23f;
            ink[(200+y)*W+360+x]=Mathf.Abs(h)<1?new Color32(245,245,243,255):
                h>0?new Color32(37,119,185,255):new Color32(136,76,31,255);
        }
        for(int i=-17;i<=17;i++){
            float h=(5*i-pitch)*1.23f;
            if(Mathf.Abs(h)>20)continue;
            int w=i%2==0?10:5;
            Trace(360-h*sin-w*cos,200+h*cos-w*sin,360-h*sin+w*cos,200+h*cos+w*sin,Cw);
        }
        Fill(343,199,12,2,Ca);Fill(366,199,12,2,Ca);Fill(359,199,3,3,Ca);
        for(int i=0;i<2;i++){
            int x=i==0?321:385;
            int interval=i==0?10:100;
            float reading=i==0?Mathf.Clamp(equivalentKnots,0,999):Mathf.Clamp(feet,-9999,99999);
            int center=Mathf.RoundToInt(reading/interval);
            Fill(x,172,14,57,0x364755);
            for(int j=-3;j<=3;j++){
                int tick=(center+j)*interval;
                if(i==0&&tick<0)continue;
                int y=200+Mathf.RoundToInt(12*(tick-reading)/interval);
                if(y<174||y>226)continue;
                Fill(x+(i==0?11:0),y,3,1,Cw);
                if(y<193||y>207){
                    string number=i==0?tick.ToString():(Mathf.Abs(tick/100)%100).ToString("00");
                    Word(i==0?x:x+5,y-2,number,Cw);
                }
            }
        }
        Fill(321,195,16,10,Cb);Fill(378,195,22,10,Cb);
        Word(322,198,Mathf.Clamp(Mathf.RoundToInt(equivalentKnots),0,999).ToString("000"),Cg);
        Word(379,198,Mathf.Clamp(feet,-9999,99999).ToString("0000"),Cg);
        Word(322,232,xlr?"CAS":"EAS",Cc);Word(389,232,"FT",Cc);
    }
}
