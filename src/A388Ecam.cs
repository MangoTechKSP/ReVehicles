using System;
using System.Globalization;
using UnityEngine;

internal sealed partial class Jet
{
    const int Alarm388=0xff3333;
    bool Warn388=>caution=="STALL"||caution=="GEAR"||caution=="OVERSPEED";
    bool Caut388=>caution=="ENG SHUTDOWN"||caution=="STRUCTURAL"||caution=="DOOR"||
        caution=="ELEC"||caution=="HYD PRESS"||caution=="CABIN ALT"||caution=="FLAP VFE"||caution=="GEAR VLO"||caution=="GEAR VLE";
    void EngineDisplay388()
    {
        var s=systems388;
        Text388(1152,287,Reverse388>.01f?"REV":"N1     PCT",Cc);
        for(int i=0;i<4;i++){
            int x=1056+i*63;
            float rpm=jumboN1[i];
            bool cut=!enginesOn||(jumboCutoff&(1<<i))!=0;
            int col=cut?Ca:Cg;
            int y=251;
            for(int j=0;j<2;j++){
                float value=j==0?rpm:Mathf.Clamp01(rpm*.684f+(rpm>.15f?.205f:0));
                Arc(x,y,24,-.44f,3.59f,Cw);
                for(int k=0;k<=5;k++){
                    float a=3.58f-.8f*k;
                    Trace(x+19*Mathf.Cos(a),y+19*Mathf.Sin(a),x+23*Mathf.Cos(a),y+23*Mathf.Sin(a),Cw);
                }
                float angle=3.58f-4*value;
                Trace(x,y,x+22*Mathf.Cos(angle),y+22*Mathf.Sin(angle),col);
                Text388(x,y-14,j==0?Decimal388(rpm*100):Mathf.RoundToInt(20+value*900).ToString(),col);
                y-=64;
            }
            Text388(x,146,cut?"OFF":Reverse388>.01f&&Airbus380.Reverses(i)?"REV":"ENG "+(i+1),col);
        }
        Text388(1152,219,"EGT   C",Cc);
        Fill(1031,134,242,1,0x95a3ae);
        if(!Warn388&&!Caut388&&s.Test){Text388(1152,99,"FIRE TEST",Alarm388,2);return;}
        if(!Warn388&&!Caut388&&(s.Check||s.Config)){
            Text388(1152,114,s.Check?"BEFORE TAKEOFF":"T.O CONFIG",Cw);
            void Item(int y,string name,bool ok){
                Text388(1090,y,name,Cw);
                Text388(1236,y,ok?"OK":"CHECK",ok?Cg:Ca);
            }
            Item(93,"DOORS",!EntryOpen388);
            Item(75,"ENGINES",s.Running==15);
            Item(57,"FLAPS",indicatedFlaps>.18f&&indicatedFlaps<.9f);
            Item(39,"PARK BRK",!parked);
            Item(21,"SPEED BRAKE",indicatedSpoilers<.05f);
            return;
        }
        if(Warn388||Caut388)Text388(1152,102,caution,Warn388?Alarm388:Ca,2);
        else Text388(1152,111,"FOB  "+Mathf.RoundToInt(jumboFuelKg)+"  KG",Cg);
        if(EntryOpen388)Text388(1093,78,"DOOR OPEN",Ca);
        if(parked)Text388(1215,78,"PARK BRK",Cg);
        if(s.Available)Text388(1093,58,"APU AVAIL",Cg);
        if(s.GroundSupply)Text388(1215,58,"EXT PWR",Cg);
        Text388(1093,34,"L/G "+(indicatedGear>.99f?"DOWN":indicatedGear<.01f?"UP":"TRANS"),Cw);
        Text388(1215,34,"FLAPS "+Airbus380.Positions[Mathf.Clamp(jumboLever,0,4)],Cg);
        if(indicatedSpoilers>.03f)Text388(1152,13,"SPEED BRK",Ca);
    }
    void SystemDisplay388(int ft,int ground,int rate)
    {
        var s=systems388;
        Text388(1408,276,DeckSystems388.PageNames[s.Page],Cw,2);
        Fill(1355,271,106,1,Cw);
        void Metric(int n,string key,string value,int color=Cg){
            int y=228-n*34;
            Text388(1341,y,key,Cw);Text388(1463,y,value,color);
            Fill(1298,y-8,219,1,0x223549);
        }
        string State(bool b)=>b?"ON":"OFF";
        void Feed(int i,string label,bool active)=>Metric(i,label,State(active),active?Cg:Ca);
        switch(s.Page){
            case 0:
                Text388(1408,238,"N1 PCT       FUEL KG/H",Cc);
                for(int i=0;i<4;i++){
                    int y=202-i*42;
                    Text388(1316,y,"ENG "+(i+1),Cw);
                    Text388(1380,y,Decimal388(jumboN1[i]*100),Cg,2);
                    Text388(1480,y,Mathf.RoundToInt(jumboFlow[i]).ToString(),Cg,2);
                    Fill(1297,y-10,Mathf.RoundToInt(221*jumboN1[i]),3,Cg);
                }
                break;
            case 1:
                for(int i=0;i<4;i++)Feed(i,"ENG "+(i+1),(s.Bleeds&(1<<i))!=0);
                Feed(4,"APU",s.Available&&s.On[15]);Feed(5,"PACKS",s.Packs);break;
            case 2:
                Metric(0,"CAB ALT",Mathf.RoundToInt(s.CabinAltitude*3.28084f)+" FT");
                Metric(1,"AIRCRAFT",ft+" FT");Feed(2,"PACKS",s.Packs);
                Metric(3,"CABIN",EntryOpen388?"OPEN":"SEALED",EntryOpen388?Ca:Cg);break;
            case 3:
                for(int i=0;i<4;i++)Feed(i,"GEN "+(i+1),(s.Generators&(1<<i))!=0);
                Feed(4,"EXT PWR",s.GroundSupply);Feed(5,"APU GEN",s.Auxiliary);break;
            case 4:
                for(int i=0;i<4;i++)Feed(i,new[]{"BAT 1","ESS BAT","BAT 2","APU BAT"}[i],s.On[i]);
                Feed(4,"ESS BUS",s.Essential);break;
            case 5:
                for(int j=0;j<2;j++){
                    int x=1343+127*j;float f=j==0?s.Green:s.Yellow;
                    Text388(x,236,j==0?"GREEN":"YELLOW",j==0?Cg:Ca,2);
                    Frame388(x-17,90,34,120,Cw);
                    Fill(x-14,93,28,Mathf.RoundToInt(f*114),f>.36f?Cg:Ca);
                    Text388(x,60,Mathf.RoundToInt(5000*f)+" PSI",Cw);
                    Text388(x,35,"ELEC "+State(s.On[18+j]),Cc);
                }break;
            case 6:
                Metric(0,"FOB",Mathf.RoundToInt(jumboFuelKg)+" KG");
                float total=0;
                for(int i=0;i<4;i++){
                    total+=jumboFlow[i];
                    Feed(i+1,"FEED "+(i+1),(s.Inhibited&(1<<i))==0);
                }
                Metric(5,"FLOW",Mathf.RoundToInt(total)+" KG/H");break;
            case 7:case 14:
                Feed(0,"BLEED",s.Air);Feed(1,"PACK 1",s.Air&&s.On[16]);
                Feed(2,"PACK 2",s.Air&&s.On[17]);
                if(s.Page==7)Feed(3,"APU BLD",s.Available&&s.On[15]);
                else {Feed(3,"CABIN LT",lampsOn);Metric(4,"CAB ALT",Mathf.RoundToInt(s.CabinAltitude)+" M");}
                break;
            case 8:
                for(int k=0;k<2;k++){
                    int x=1347+122*k;
                    Frame388(x-21,52,42,169,Cw);Arc(x,221,21,0,Mathf.PI,Cw);
                    Text388(x,249,k==0?"MAIN":"UPPER",Cc);
                }
                for(int i=0;i<Airbus380.ExitCount;i++){
                    int sign=Airbus380.Side(i);
                    int x=(Airbus380.Upper(i)?1469:1347)+20*sign;
                    int y=235-Mathf.RoundToInt(Airbus380.DoorStation(i)*3.1f);
                    int col=entryTravel388[i]>.01f?Ca:Cg;
                    Frame388(x-6,y-8,13,16,col);if(col==Ca)Fill(x-4,y-6,9,12,Ca);
                    Text388(x+sign*22,y-3,Airbus380.Doors[i],col);
                }
                Text388(1408,27,EntryOpen388?"EXIT OPEN":"ALL CLOSED",EntryOpen388?Ca:Cg);
                break;
            case 9:
                for(int i=0;i<5;i++){
                    int x=i==0?1408:i==1?1325:i==2?1491:i==3?1375:1441;
                    int y=i==0?232:i<3?164:112;
                    int color=indicatedGear>.997f?Cg:indicatedGear<.003f?Cw:Ca;
                    for(int axle=0;axle<(i==0?1:i<3?2:3);axle++)
                    for(int k=-1;k<=1;k+=2)Frame388(x+k*10-6,y-axle*24,13,21,color);
                }
                Text388(1408,33,parked?"PARK BRK":"BRK OFF",parked?Ca:Cg);break;
            case 10:
                for(int side=-1;side<=1;side+=2){
                    Trace(1408,230,1408+side*112,163,Cw);Trace(1408,154,1408+side*112,156,Cw);
                    for(int j=0;j<8;j++)Fill(1408+side*(16+12*j),142,7,2+(int)(indicatedSpoilers*17),Cg);
                    for(int j=0;j<3;j++)Fill(1401+side*(19+j*30),123,22,2+(int)(indicatedFlaps*12),Cg);
                }
                Metric(4,"SLATS",Decimal388(Airbus380.Leading(indicatedFlaps)));
                Metric(5,"FLAPS",Decimal388(Airbus380.Trailing(indicatedFlaps)));break;
            case 11:
                Metric(0,"STATUS",caution??"",Warn388?Alarm388:Caut388?Ca:Cg);
                Feed(1,"AC POWER",s.Ac);Feed(2,"ESS BUS",s.Essential);
                Feed(3,"BLEED",s.Air);Feed(4,"FG AVAIL",s.FlightReady);break;
            case 12:
                Metric(0,"ALTITUDE",ft+" FT");Metric(1,"GS",ground+" KT");
                Metric(2,"V/S",rate+" FT/MIN");Metric(3,"MACH",Mach388.ToString("F3",CultureInfo.InvariantCulture));break;
            case 13:
                Feed(0,"MASTER",s.On[12]);Metric(1,"N",Decimal388(s.AuxSpeed*100)+" PCT");
                Feed(2,"GEN",s.Auxiliary);Feed(3,"BLEED",s.On[15]&&s.Available);break;
        }
        Text388(1408,6,"FOB "+Mathf.RoundToInt(jumboFuelKg)+" KG     GS "+ground+" KT",Cg);
    }

    void Dim388(int x,int y,int w,int h,int level)
    {
        if(level>=10)return;
        if(level<=0){Fill(x,y,w,h,0x030507);return;}
        for(int row=y;row<y+h;row++)for(int a=row*W+x;a<row*W+x+w;a++){
            Color32 c=ink[a];
            ink[a]=new Color32((byte)(c.r*level/10),(byte)(c.g*level/10),(byte)(c.b*level/10),255);
        }
    }
    void Draw388(float speed,float alt,float vs,float pitch,float bank,float heading,
        float selectedSpeed,float selectedAlt,float selectedHeading,bool ap,int frequency)
    {
        var s=systems388;
        int kt=Mathf.RoundToInt(speed*1.943844f),ft=Mathf.RoundToInt(alt*3.28084f),rate=Mathf.RoundToInt(vs*196.85f);
        int bug=selectedBug388=Mathf.RoundToInt(Mathf.Repeat(selectedHeading,360))%360;
        int sel=Mathf.RoundToInt(selectedSpeed*1.943844f),level=Mathf.RoundToInt(selectedAlt*3.28084f);
        int bearing=Mathf.RoundToInt(Mathf.Repeat(heading,360))%360;
        int cas=Mathf.Clamp(Mathf.RoundToInt(equivalentKnots),0,999);
        Fill(0,0,W,H,Cb);
        for(int i=0;i<2;i++){
            var st=s.Pilot[i];
            Primary388(i,cas,ft,rate,pitch,bank,bearing,sel,level,ap);
            Navigation388(i,kt,ft,heading,ap);
            Tablet388(i,kt,ft,bearing,sel,level,bug,frequency);
            Text388(945+100*i,365,st.Standard?"STD":st.Baro.ToString(),Cw,3);
            Text388(998+204*i,405,(st.Mode==0?"ROSE":st.Mode==1?"ARC":"PLAN")+"    "+DeckSystems388.Ranges[st.Range]+" NM",Cw,2);
            Dim388(i*768,0,256,304,st.Bright[0]);Dim388(256+i*256,0,256,304,st.Bright[1]);
            Dim388(i*192,312,192,232,st.Bright[2]);Dim388(384+i*256,312,256,172,st.Bright[3]);
        }
        EngineDisplay388();SystemDisplay388(ft,kt,rate);
        Text388(948,319,ap?sel.ToString("D3"):"---",Cw,3);
        Text388(1053,319,ap?bug.ToString("D3"):"---",Cw,3);
        Text388(1158,319,ap?level.ToString("D5"):"-----",Cw,3);
        Text388(1263,319,ap&&vsLimit388>0?vsLimit388.ToString():"----",Cw,3);
        Horizon388(1371,363,41,pitch,bank);
        Text388(1477,378,cas+" KT",Cg,2);Text388(1477,339,ft+" FT",Cg);
        Text388(1373,488,"ELAPSED",Cc);Text388(1373,457,Time388(s.Clock),Cg,2);
        Text388(1373,434,"MIN  SEC",Cw);
        int Lens(int id){
            if(id==0||id==1)return ap&&s.Ap==id+1?Cg:0;
            if(id==2)return ap&&s.AutoThrust?Cg:0;
            if(id==4||id==5)return s.Pilot[id-4].Director?Cg:0;
            if(id==6||id==7)return s.Pilot[id-6].Standard?Cg:0;
            if(id==8)return Warn388||s.Test?Alarm388:0;
            if(id==9)return Caut388&&!s.Accepted?Ca:0;
            if(id==10||id==11)return s.Pilot[id-10].Clock>0?Cg:0;
            if(id==12)return parked?Ca:0;
            if(id==13)return enginesOn?Cg:0;
            if(id==14)return s.Config?Cg:0;
            if(id==15)return s.Check?Cg:0;
            if(id==16)return EntryOpen388?Ca:0;
            if(id>=20&&id<25)return indicatedGear>.995f?Cg:indicatedGear>.005f?Alarm388:0;
            if(id>=30&&id<38){var st=s.Pilot[(id-30)/4];int m=(id-30)%4;return (m==3?st.Profile:m==st.Mode)?Cg:0;}
            if(id>=40&&id<55)return s.Page==id-40?Cg:0;
            if(id>=55&&id<62)return s.Light[id-55]?Cc:0;
            if(id>=104)return s.Test?Alarm388:id==108?0:(s.FireMask&(1<<(id-104)))!=0?Alarm388:s.On[id-64]?Ca:0;
            if(id==77&&s.Available)return Cg;
            if(id>=84&&id<=99)return s.On[id-64]?0:Ca;
            if(id>=68&&id<=71&&s.On[id-64]&&(s.Generators&(1<<(id-68)))!=0)return 0;
            if(id>=68&&id<72&&s.On[id-64]&&(s.Generators&(1<<(id-68)))==0)return Ca;
            if(id>=72&&id<76&&!s.Ground)return 0;
            return s.On[id-64]?Cc:0;
        }
        foreach(var lens in lenses388){
            int color=Lens(lens.id);
            Fill(896+lens.id%16*24,442+lens.id/16*14,22,11,color==0?0x142029:color);
        }
        if(!s.Essential)Fill(0,0,W,H,0x050709);
        else Dim388(896,312,420,120,3+s.Lighting[2]);
        if(deckSurfaces.TryGetValue(Ink388,out var lettering)){
            float glow=s.Essential?s.Lighting[2]*.1f:0;
            lettering.SetColor("_EmissionColor",new Color(.80f,.61f,.385f)*(glow*glow));
        }
        for(int j=0;j<3;j++)if(floods388[j]){
            floods388[j].enabled=s.Essential&&s.Lighting[j==2?1:0]>0;
            floods388[j].intensity=s.Lighting[j==2?1:0]*(j==2?.172f:.119f);
        }
    }
}
