using UnityEngine;

internal sealed partial class Jet
{
    enum LowerPage { Blank, Engine, System }
    LowerPage lowerPage=LowerPage.System;
    int standbyVhf=118500;
    internal int NGStandbyKHz { get=>standbyVhf; set=>standbyVhf=Mathf.Clamp(value,118000,136975); }
    struct NgTimer
    {
        int state;
        float value;
        internal void Push(float now)
        {
            value=state==0?now:state==1?Mathf.Max(0,now-value):0;
            state=(state+1)%3;
        }
        internal int Seconds(float now)=>(int)(state==1?Mathf.Max(0,now-value):value);
        internal string Label=>state==1?"RUN":state==2?"HLD":"CHR";
    }
    NgTimer captainClock,officerClock;
    internal int NGAction(Command action,int active)
    {
        if(!plainNg&&!er&&!vintage&&!jumbo)return active;
        if(six&&(action==Command.NgEng||action==Command.NgSys))SixMfd(action);
        else
        switch(action){
            case Command.NgEng:lowerPage=lowerPage==LowerPage.Engine?LowerPage.Blank:LowerPage.Engine;break;
            case Command.NgSys:lowerPage=lowerPage==LowerPage.System?LowerPage.Blank:LowerPage.System;break;
            case Command.NgClockLeft:captainClock.Push(Time.time);break;
            case Command.NgClockRight:officerClock.Push(Time.time);break;
            case Command.ErChecklistLeft:case Command.ErChecklistRight:
                if(er)ErSelectCheck(action);
                break;
            case Command.ErVisorLeft:case Command.ErVisorRight:
                if(er)erShadeMask^=action==Command.ErVisorLeft?1:2;
                break;
            case Command.NgTuneLeft:standbyVhf=Mathf.Max(118000,standbyVhf-25);break;
            case Command.NgTuneRight:standbyVhf=Mathf.Min(136975,standbyVhf+25);break;
            case Command.NgSwap:
                int previous=active;
                active=standbyVhf;
                standbyVhf=previous;
                break;
            default:return active;
        }
        nextInstrument=0;
        return active;
    }
    // Both pilot stations use the same flight and navigation inputs. Reuse
    // the two atlas tiles and allocate the freed right PFD to the lower DU.
    void NGScreens(System.Action<Vector3,float,float,int,int,int,int,float> screen)
    {
        if(six)SixScreens(screen);
        for(int s=-1;s<=1;s+=2){
            if(!six){
                screen(V(s*NGOut,NGRow,NGFace),.238f,.226f,0,0,320,240,0);
                screen(V(s*NGIn,NGRow,NGFace),.238f,.226f,640,0,320,240,0);
            }
            if(plainNg||er)screen(V(.87f*s,.29f,18.087f),.065f,.036f,s<0?3:109,276,96,42,0);
            else screen(V(.87f*s,.286f,18.087f),.071f,.026f,1183,248,94,36,0);
        }
        if(!six){
            screen(V(0,NGRow,NGFace),.238f,.206f,320,0,320,240,0);
            screen(NGLower(0,0,.043f),.21f,.191f,960,0,320,240,NGTilt);
        }
        if(plainNg||er){
            if(er)ErScreens(screen);
            else if(!six){
                screen(SevenRound(0),.077f,.077f,99,75,123,123,0);
                screen(SevenRound(1),.078f,.078f,1063,257,62,62,0);
                screen(SevenRound(2),.078f,.078f,1136,257,62,62,0);
            }
            screen(SevenFlap,.062f,.062f,1209,257,62,62,0);
            for(int i=0;i<2;i++)
                screen(SevenMfd(i)+V(0,.007f,-.0016f),.015f,.0023f,220+i*11,280,8,3,0);
        }else{
            screen(V(NGStandbyX,.261f,18.081f),.082f,.071f,96,72,128,123,0);
            screen(V(NGStandbyX,.132f,18.084f),.066f,.066f,1110,248,64,64,0);
        }
        for(int i=-1;i<=1;i++)screen(NGGearLight(i),.024f,.014f,607,245,60,27,0);
    }

    void NGInstruments(float n1,int knots,int feet,string hdg,float heading)
    {
        // Primary engine indications: the single simulated spool supplies
        // both engines. No assumed exhaust temperature or fuel quantity.
        Word(331,218,NgPowerplant,Cw,2);
        Word(542,218,enginesOn?"ENG RUN":"CUTOFF",enginesOn?Cg:Ca,2);
        Word(472,177,"N1",Cw,2);
        for(int i=0;i<2;i++){
            int x=399+162*i;
            float start=.78f*Mathf.PI,scale=1.54f*Mathf.PI;
            Arc(x,157,49,start-scale,start,Cw);
            for(int j=0;j<=10;j++){
                float a=start-scale*j*.1f;
                Trace(x+43*Mathf.Cos(a),157+43*Mathf.Sin(a),x+49*Mathf.Cos(a),157+49*Mathf.Sin(a),j==10?Ca:Cw);
            }
            float needle=start-scale*Mathf.Clamp01(n1);
            Trace(x,157,x+42*Mathf.Cos(needle),157+42*Mathf.Sin(needle),Cg);
            Fill(x-29,111,58,20,0x344457);
            Word(x-22,116,(n1*100).ToString("F1",System.Globalization.CultureInfo.InvariantCulture),Cw,2);
        }
        Trace(335,96,625,96,0x536273);
        Word(336,73,"FLAPS",Cw,2);
        Word(406,73,Mathf.RoundToInt(JetModel.FlapPosition(indicatedFlaps,true)).ToString(),Cg,2);
        Word(495,73,"SPEED BRK",Cw,2);
        Word(584,73,indicatedSpoilers>.03f?"EXT":"DN",indicatedSpoilers>.03f?Ca:Cg,2);
        bool travel=indicatedGear>.001f&&indicatedGear<.999f;
        Word(336,48,"GEAR",Cw,2);
        Word(406,48,travel?"TRANS":indicatedGear>.5f?"DOWN":"UP",travel?Ca:Cg,2);
        if(parked)Word(495,48,"PARK BRAKE",Ca,2);
        if(caution=="STALL"||caution=="GEAR")Word(336,19,caution,caution=="STALL"?0xff3923:Ca,2);
        if(indicatedDoor>.01f)Word(495,19,"DOOR OPEN",Ca,2);

        if(plainNg||er){
            SevenDials(feet,heading);
            if(six)SixPointers();
            if(lowerPage==LowerPage.Engine){SevenEnginePage(n1);return;}
            if(lowerPage==LowerPage.Blank)return;
        }
        // The SYS page tracks the existing animated 737 mechanisms. During
        // first assembly the display mesh precedes the control transforms.
        var attitude=yokes[0]?yokes[0].localEulerAngles:Vector3.zero;
        float roll=-Mathf.DeltaAngle(0,attitude.z)/76;
        float pitch=-Mathf.DeltaAngle(0,attitude.x)/10;
        float yaw=rudder?-Mathf.Asin(Mathf.Clamp(rudder.localRotation.y/.9763f,-1,1))*Mathf.Rad2Deg/13:0;
        Word(1062,215,"FLT CONTROLS",Cw,2);
        Trace(1045,207,1193,207,Cw);
        for(int s=-1;s<=1;s+=2){
            int x=1120+s*112;
            Word(x-14,181,"AIL",Cw,2);
            NGTravelScale(x,134,s*roll);
            Word(x-19,69,"SPLR",Cw,2);
            Fill(x-7,24,15,34,0x344457);
            Fill(x-6,24,13,Mathf.RoundToInt(34*JetModel.Spoiler(indicatedSpoilers,roll,s)),Cg);
            NGTravelScale(1120+s*25,134,pitch);
        }
        Word(1104,181,"ELEV",Cw,2);
        Word(1096,68,"RUDDER",Cw,2);
        Trace(1052,41,1188,41,Cw);
        for(int j=-2;j<=2;j++)Trace(1120+j*34,36,1120+j*34,46,Cw);
        int r=1120+Mathf.RoundToInt(66*Mathf.Clamp(yaw,-1,1));
        Trace(r,42,r-6,53,Cg);Trace(r,42,r+6,53,Cg);
        Word(1050,12,"GS "+knots,Cc,2);
        Word(1134,12,"FT "+feet,Cc,2);
        if(plainNg||er)return;

        // Standby heading card and paired elapsed-time windows. Keep these
        // inside the unused upper-right strip of the common 1280x320 atlas.
        const int cx=1142,cy=280;
        Arc(cx,cy,29,0,Tau,Cw);
        for(int j=0;j<12;j++){
            float a=Tau*j/12;
            Trace(cx+23*Mathf.Sin(a),cy+23*Mathf.Cos(a),cx+28*Mathf.Sin(a),cy+28*Mathf.Cos(a),Cw);
        }
        Word(cx-11,cy-5,hdg,Cw,2);
        int seconds=(int)Time.timeSinceLevelLoad;
        Word(1195,259,(seconds/60%100).ToString("00")+" "+(seconds%60).ToString("00"),Cw,3);
        Fill(1221,262,3,3,Cw);Fill(1221,270,3,3,Cw);
    }

    void SevenEnginePage(float n1)
    {
        Word(1060,214,NgPowerplant,Cw,3);
        Trace(992,203,1248,203,0x536273);
        Word(1112,158,"N1",Cc,2);
        Word(1093,93,"THR CMD",Cc,2);
        Word(six?1080:1104,38,six?"FF KG/H":"FUEL",Cc,2);
        for(int i=0;i<2;i++){
            int x=1024+i*192;
            Word(x-19,181,i==0?"ENG 1":"ENG 2",Cw,2);
            Word(x-27,153,(n1*100).ToString("F1",System.Globalization.CultureInfo.InvariantCulture),Cw,3);
            Fill(x-44,132,88,6,0x344457);
            Fill(x-44,132,Mathf.RoundToInt(88*Mathf.Clamp01(n1)),6,Cg);
            Word(x-17,89,Mathf.RoundToInt(leverThrust*100).ToString("000"),Cw,3);
            Fill(x-44,70,88,6,0x344457);
            Fill(x-44,70,Mathf.RoundToInt(88*Mathf.Clamp01(leverThrust)),6,Cc);
            if(six)Word(x-23,38,clFuelKgPerHour>=0?Mathf.RoundToInt(clFuelKgPerHour).ToString():"---",clFuelKgPerHour>=0?Cw:Ca,2);
            else Word(x-23,38,enginesOn?" IDLE":"CUTOFF",enginesOn?Cg:Ca,2);
        }
    }

    void SevenDials(int feet,float heading)
    {
        Word(707,293,(standbyVhf/1000f).ToString("F3",System.Globalization.CultureInfo.InvariantCulture),Ca,4);
        for(int i=0;i<2;i++){
            var timer=i==0?captainClock:officerClock;
            int sec=timer.Seconds(Time.time),x=i==0?3:109;
            Word(x+36,304,timer.Label,Cw,2);
            Word(x+19,281,(sec/60%100).ToString("00")+" "+(sec%60).ToString("00"),Ca,3);
            Fill(x+46,283,3,3,Ca);Fill(x+46,291,3,3,Ca);
            Fill(220+11*i,280,8,3,lowerPage==(i==0?LowerPage.Engine:LowerPage.System)?Cg:0x263436);
        }
        // The combined standby instrument uses equivalent airspeed. No
        // simulated ADF or VOR signal is available to drive RMI pointers.
        const int y=288;
        for(int k=0;k<3;k++){
            int cx=1094+73*k;
            Arc(cx,y,29,0,Tau,Cw);
            if(k==2)break;
            for(int j=0;j<36;j++){
                float a=(j*10-(k==0?0:heading))*Mathf.Deg2Rad;
                float dx=Mathf.Sin(a),dy=Mathf.Cos(a),r=j%3==0?23:26;
                Trace(cx+r*dx,y+r*dy,cx+28*dx,y+28*dy,Knob);
                if(k==1&&j%3==0){
                    string mark=j==0?"N":j==9?"E":j==18?"S":j==27?"W":j.ToString();
                    Word(cx+Mathf.RoundToInt(19*dx)-mark.Length*2,y+Mathf.RoundToInt(19*dy)-2,mark,Cw);
                }
            }
        }
        Word(1075,295,Mathf.Clamp(feet,-9999,99999).ToString("00000"),Cw,2);
        Word(1081,286,"ALT FT",Cc);
        Word(1083,273,Mathf.Clamp(Mathf.RoundToInt(equivalentKnots),0,999).ToString("000"),Cw,2);
        Word(1081,266,"EAS KT",Cc);
        Fill(1166,310,3,7,Ca);
        Word(1156,283,(Mathf.RoundToInt(heading)%360).ToString("000"),Cw,2);
        // Indexed flap travel is nonlinear in degrees. Interpolate through
        // actual detents, keeping both pointers coupled to one mechanism.
        for(int i=0;i<=8;i++){
            float angle=(i*36-144)*Mathf.Deg2Rad;
            float dx=Mathf.Sin(angle),dy=Mathf.Cos(angle);
            Trace(1240+24*dx,y+24*dy,1240+28*dx,y+28*dy,Cw);
            var label=JetModel.Positions[i];
            Word(1240+Mathf.RoundToInt(19*dx)-label.Length*2,y+Mathf.RoundToInt(19*dy)-2,label,Cw);
        }
        Word(1231,265,"FLAPS",Knob);
        float aFlap=(JetModel.FlapPosition(indicatedFlaps,false)*288-144)*Mathf.Deg2Rad;
        Trace(1240,y,1240+24*Mathf.Sin(aFlap),y+24*Mathf.Cos(aFlap),Ca);
        Fill(1238,y-2,5,5,Cw);
    }

    void NGTravelScale(int x,int y,float input)
    {
        Trace(x,y-33,x,y+33,Cw);
        for(int j=-1;j<=1;j++)Trace(x-7,y+33*j,x+7,y+33*j,Cw);
        int h=y+Mathf.RoundToInt(32*Mathf.Clamp(input,-1,1));
        Trace(x+1,h,x+11,h+5,Cg);Trace(x+1,h,x+11,h-5,Cg);
    }
}
