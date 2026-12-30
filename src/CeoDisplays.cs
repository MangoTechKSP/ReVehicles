using UnityEngine;

internal sealed partial class Jet
{
    Command ceoPage=Command.EcamFlight;
    bool chronoRunning,chronoStopped;
    float chronoStart,chronoSeconds;
    float ceoRoll,ceoPitch;

    internal void SelectCeoPage(Command command)
    {
        if(!enhancedDeck)return;
        switch(command){
            case Command.XlrFuelPage:
                if(!xlr)return;
                ceoPage=command;
                break;
            case Command.EcamEng:case Command.EcamDoor:case Command.EcamWheel:
            case Command.EcamFlight:case Command.EcamStatus:
                ceoPage=command;
                break;
            case Command.TableLeft:case Command.TableRight:
                int i=command==Command.TableLeft?0:1;
                ceoTableOpen[i]=!ceoTableOpen[i];
                return;
            case Command.Chrono:
                if(chronoRunning){
                    chronoSeconds=Mathf.Max(0,Time.time-chronoStart);
                    chronoRunning=false;
                    chronoStopped=true;
                }else if(chronoStopped){
                    chronoStopped=false;
                    chronoSeconds=0;
                }else{
                    chronoRunning=true;
                    chronoStart=Time.time;
                }
                break;
            default:return;
        }
        nextInstrument=0;
    }

    void CeoScreenLayout(System.Action<Vector3,float,float,int,int,int,int,float> screen)
    {
        screen(V(0,CeoUpper,CeoDisplayZ),.16f,.132f,320,0,160,160,0);
        if(!neoSystems)screen(V(0,CeoLower,CeoDisplayZ),.16f,.132f,480,0,160,160,0);
        if(twinRmp)A319Screens(screen);
        else screen(V(-.162f,.207f,18.073f),.068f,.07f,96,72,128,123,0);
        for(int j=-1;j<=1;j++)screen(CeoLamp(j),.021f,.015f,607,245,60,27,0);
        screen(CeoClock,.064f,.059f,1102,248,81,65,0);
        screen(V(.186f,.081f,18.088f),.036f,.036f,1191,248,64,64,0);
        for(int i=0;i<(xlr?6:5);i++){
            int key=i==0?0:i==5?5:i+7;
            var p=i==4?BusFms(0,-.0195f,-.053f,.042f):CeoEcpKey(key);
            screen(p+Quaternion.Euler(BusTilt,0,0)*V(0,.006f,-.001f),
                .014f,.0025f,657+i*12,300,8,3,BusTilt);
        }
    }

    void CfmWarningDisplay(float n1,bool ap,string flap)
    {
        // The common engine model supplies one normalized fan speed. Keep
        // both indications coupled and avoid fictitious N2, EGT and fuel data.
        Word(363,145,CeoEngineType,Cw,2);
        Word(392,109,"N1",Cc,2);
        for(int j=0;j<2;j++){
            int x=358+84*j;
            Arc(x,102,30,-.54f,Mathf.PI+.54f,Cw);
            for(int i=0;i<=8;i++){
                float t=Mathf.Lerp(Mathf.PI+.54f,-.54f,i*.125f);
                Trace(x+26*Mathf.Cos(t),102+26*Mathf.Sin(t),x+30*Mathf.Cos(t),102+30*Mathf.Sin(t),Cw);
            }
            float a=Mathf.Lerp(Mathf.PI+.54f,-.54f,Mathf.Clamp01(n1));
            Trace(x,102,x+27*Mathf.Cos(a),102+27*Mathf.Sin(a),Cg);
            Word(x-17,72,(100*n1).ToString("F1",System.Globalization.CultureInfo.InvariantCulture),Cg,2);
        }
        Trace(326,64,473,64,0x405b74);
        Word(327,47,enginesOn?"ENG RUN":"ENG OFF",enginesOn?Cg:Ca,2);
        Word(411,47,"FLAPS",Cw,2);
        Word(412,30,flap,flap=="TRANS"?Cc:Cg,2);
        if(caution=="STALL"||caution=="GEAR")Word(327,29,caution,caution=="STALL"?0xc52a22:Ca,2);
        else if(indicatedDoor>.01f)Word(327,29,"DOOR OPEN",Ca,2);
        else if(indicatedSpoilers>.03f)Word(327,29,"SPEED BRK",Ca,2);
        Word(327,10,parked?"PARK BRK":ap?"AP 1":"MANUAL",parked?Ca:Cw,2);
    }
    void CeoReadouts(float n1,bool ap,string flap)
    {
        // At detents 2 and 3 the XLR's trailing edge can still be travelling
        // between its departure and approach schedules with the lever stationary.
        if(xlr&&(flap=="2"||flap=="3")&&xlrTakeoffMix>.001f&&xlrTakeoffMix<.999f)
            flap="TRANS";
        Fill(320,0,320,160,Cb);
        if(neoSystems)Neo19Warning(n1,ap,flap);
        else if(classic)ClassicWarningDisplay(n1,ap,flap);
        else if(a318)A318EngineWarning(n1,ap,flap);
        else CfmWarningDisplay(n1,ap,flap);
        // The XLR adds a sixth live lens after the five shared ones in the atlas.
        for(int i=0;i<5;i++)
            Fill(657+i*12,300,8,3,(int)ceoPage==(int)Command.EcamEng+i?Cg:0x232c33);
        bool fuelPage=xlr&&ceoPage==Command.XlrFuelPage;
        if(xlr)Fill(717,300,8,3,fuelPage?Cg:0x232c33);
        string title=fuelPage?"FUEL":ceoPage==Command.EcamDoor?"DOOR":ceoPage==Command.EcamWheel?"WHEEL":
            ceoPage==Command.EcamStatus?"STATUS":ceoPage==Command.EcamEng?"ENGINE":"F/CTL";
        Word(560-title.Length*4,143,title,Cw,2);
        Trace(526,136,593,136,Cw);
        string gear=indicatedGear>.999f?"DOWN":indicatedGear<.001f?"UP":"TRANS";
        if(fuelPage)XlrFuelReadouts();
        else if(classic&&ceoPage==Command.EcamDoor)ClassicDoors();
        else if(classic&&ceoPage==Command.EcamWheel)ClassicWheels(gear);
        else if(classic&&ceoPage==Command.EcamEng)ClassicEngine(n1);
        else if((a318||neoSystems)&&ceoPage==Command.EcamEng)A318EnginePage(n1);
        else if((a318||a319n)&&ceoPage==Command.EcamFlight)A318FlightPage(flap);
        else if(ceoPage==Command.EcamDoor){
            Trace(544,23,544,108,Cw);Trace(576,23,576,108,Cw);
            Arc(560,108,16,0,Mathf.PI,Cw);
            Trace(544,23,560,11,Cw);Trace(560,11,576,23,Cw);
            for(int i=0;i<4;i++){
                int x=i<2?541:569,y=i%2==0?96:acf?23:31;
                float fraction=individualEntries?entryTravel[i]:indicatedDoor;
                bool open=neoSystems?ClassicDoorOpen(i):fraction>.01f;
                int color=open?Ca:Cg;
                Fill(x,y,10,14,color);
                if(!open)Fill(x+2,y+2,6,10,Cb);
                Word(i<2?506:593,y+2,JetModel.EntryNames(type)[i],color,2);
            }
            Trace(544,74,516,57,Cw);Trace(576,74,604,57,Cw);
            // The overwing hatches and the ACF's aft auxiliary doors have
            // no travel sensor. Distinguish them from the four live entries.
            if(shortBus||neoSystems)for(int s=-1;s<=1;s+=2){
                int p=560+16*s;
                for(int k=0;k<(neoSystems?2:1);k++){
                    int y=neoSystems?55+13*k:61;
                    Fill(p-4,y,9,11,Cw);
                    Fill(p-2,y+2,5,7,Cb);
                }
                if(acf&&!xlr){
                    Fill(p-4,41,9,11,Cw);Fill(p-2,43,5,7,Cb);
                    Word(s<0?506:593,42,s<0?"3L":"3R",Cw,2);
                }
            }
        }else if(ceoPage==Command.EcamWheel){
            bool transit=gear=="TRANS";
            int color=transit?Ca:gear=="DOWN"?Cg:Cw;
            for(int j=-1;j<=1;j++){
                int x=560+j*42,y=j==0?103:62;
                Trace(x-10,y+9,x+10,y+9,color);
                Trace(x-10,y+9,x,y-9,color);Trace(x+10,y+9,x,y-9,color);
                if(gear=="DOWN")Fill(x-4,y-2,9,7,color);
            }
            Word(560-gear.Length*4,60,gear,color,2);
            Word(505,22,parked?"PARK BRK ON":"PARK BRK OFF",parked?Ca:Cg,2);
        }else if(ceoPage==Command.EcamEng){
            Word(504,109,"1     N1     2",Cw,2);
            for(int j=0;j<2;j++){
                int x=510+98*j;
                int h=Mathf.RoundToInt(57*Mathf.Clamp01(n1));
                Fill(x-6,41,14,59,0x344457);
                Fill(x-5,42,12,h,Cg);
                Word(x-11,20,Mathf.RoundToInt(n1*100).ToString("00"),Cg,2);
            }
            Word(541,72,"THR",Cc,2);
            Word(541,53,Mathf.RoundToInt(100*leverThrust).ToString("00"),Cg,2);
        }else if(ceoPage==Command.EcamStatus){
            Word(neoSystems?487:492,110,CeoType,Cw,2);
            if(a318)Word(569,110,"107 PAX",Cc,2);
            if(neoSystems)Word(575,110,(JetModel.Capacity(type)-2)+" PAX",Cc,2);
            if(a319)Word(569,110,"124 PAX",Cc,2);
            if(classic)Word(569,110,"185 PAX",Cc,2);
            Word(492,89,CeoEngineType,Cc,2);
            if(a318&&steepSelected)
                Word(492,66,steepActive?"ACTIVE VREF +8 KT":"STEEP SELECTED",steepActive?Cg:Cc,2);
            else Word(492,66,lampsOn?"CABIN LIGHTS ON":"CABIN LIGHTS OFF",Cg,2);
            bool open=classic||a318||neoSystems?ClassicOpen:indicatedDoor>.01f;
            Word(492,43,open?"DOOR OPEN":"DOORS CLOSED",open?Ca:Cg,2);
            Word(492,20,parked?"PARK BRK":"BRK RELEASED",parked?Ca:Cw,2);
        }else{
            for(int s=-1;s<=1;s+=2){
                int x=560+54*s;
                Word(x-12,114,"AIL",Cw,2);
                Trace(x,63,x,101,Cw);Trace(x-5,82,x+5,82,Cw);
                Fill(x-4,80+Mathf.RoundToInt(18*s*ceoRoll),9,4,Cg);
                for(int i=0;i<5;i++){
                    int k=560+s*(8+7*i);
                    int h=Mathf.RoundToInt(13*JetModel.Spoiler(indicatedSpoilers,ceoRoll,s));
                    Fill(k,97,5,2,Cw);Fill(k+2,99,1,h,Cg);
                }
            }
            Word(544,79,"ELEV",Cw,2);
            Trace(532,64,588,64,Cw);
            Fill(558+Mathf.RoundToInt(26*ceoPitch),60,5,9,Cg);
            if(neoSystems){
                int slat=Mathf.RoundToInt(NeoLeadingAngle(indicatedFlaps));
                int trail=Mathf.RoundToInt(NeoTrailingAngle(indicatedFlaps,acfCleanOne));
                Word(492,39,"S / F",Cw,2);Word(556,39,slat+" / "+trail,flap=="TRANS"?Cc:Cg,2);
            }else{
                Word(492,39,"FLAPS",Cw,2);Word(564,39,flap,flap=="TRANS"?Cc:Cg,2);
            }
            Word(492,17,"SPLR",Cw,2);Word(564,17,Mathf.RoundToInt(100*indicatedSpoilers)+" PCT",Cg,2);
        }
        // Elapsed scene time and the independent cockpit stopwatch use the
        // scaled simulation clock; neither advances while the game is paused.
        int elapsed=(int)Time.timeSinceLevelLoad;
        int chrono=(int)(chronoRunning?Mathf.Max(0,Time.time-chronoStart):chronoSeconds);
        Word(1108,301,"CHR",Cw);
        Word(1110,286,(chrono/60%100).ToString("00")+" "+(chrono%60).ToString("00"),chronoRunning?Cg:Ca,3);
        Word(1108,275,"ET",Cw);
        Word(1110,256,(elapsed/3600%100).ToString("00")+" "+(elapsed/60%60).ToString("00"),Ca,3);
        Fill(1136,261,3,3,Ca);Fill(1136,267,3,3,Ca);
        Fill(1136,290,3,3,chronoRunning?Cg:Ca);Fill(1136,296,3,3,chronoRunning?Cg:Ca);
        // Brake indication follows the actual brake command; no PSI scale.
        Arc(1223,280,29,0,Tau,Cw);
        for(int i=-1;i<=1;i+=2){
            int x=1223+12*i;
            Arc(x,275,10,0,Mathf.PI,Cw);
            Trace(x,275,x+(parked?7:-7),281,parked?Ca:Cg);
        }
    }
}
