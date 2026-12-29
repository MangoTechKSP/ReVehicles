using UnityEngine;
using System.Globalization;

internal sealed partial class Jet
{
    void OriginalScreens(System.Action<Vector3,float,float,int,int,int,int,float> screen)
    {
        // Reserve y >= 240 for the radio, MCP drums, annunciators, flaps
        // and standby data. Common indications share glass tiles across P1/P3.
        for(int i=0;i<2;i++){
            int s=i*2-1;
            for(int r=0;r<2;r++)screen(OriginalAxis(s,r),.13f,.13f,160*r,0,160,160,0);
            for(int j=0;j<4;j++){
                float d=2*ClFlightRadius(j);
                screen(ClFlightFace(s,j),d,d,j==0?320+i*128:j==1?576:j==2?832:704,0,128,128,0);
            }
            screen(OriginalClock(s),.102f,.102f,960+100*i,0,100,100,0);
            screen(OriginalBadge(s)-V(0,0,.002f),.135f,.024f,664,165,135,24,0);
            for(int r=0;r<5;r++)screen(OriginalEngineDial(i,r),.053f,.053f,80*r,160,80,80,0);
            for(int r=0;r<4;r++)screen(OriginalOil(i,r),.048f,.048f,400+64*r,160,64,64,0);
            screen(OriginalRevLamp(i),.057f,.021f,808,164,89,32,0);
            screen(ClLeadingLamp(i),.045f,.021f,910+62*i,164,58,29,0);
        }
        screen(ClSpare(0),.076f,.076f,1063,257,62,62,0);
        screen(ClSpare(1),.076f,.076f,1160,0,96,96,0);
        screen(V(-.182f,.148f,ClGlass),.066f,.066f,1136,257,62,62,0);
        screen(V(-.264f,.148f,ClGlass),.066f,.066f,704,0,128,128,0);
        screen(ClFlapFace,.062f,.062f,1209,257,62,62,0);
        for(int i=-1;i<=1;i++){
            screen(NGGearLight(i),.024f,.014f,607,245,60,27,0);
            screen(Mcp(i*.148f,.491f,17.966f),.078f,.024f,84*(i+2),243,84,30,0);
        }
    }

    void OriginalDraw(int kt,int ft,int rate,float pitch,float sin,float cos,float heading,int bug,bool ap,float n1,int frequency)
    {
        SevenDials(ft,heading);
        ClHorizon(1208,48,pitch,sin,cos,true);
        OriginalAttitude(pitch,sin,cos);
        OriginalRose(240,80,heading,bug,true);
        OriginalRose(896,64,heading,bug,false);
        OriginalAirData(ft,rate);
        for(int i=0;i<2;i++){
            OriginalAirspeed(384+128*i,i==0?originalLeftBug:originalRightBug);
            OriginalChrono(1010+100*i,i==0?captainClock:officerClock);
        }
        for(int i=0;i<5;i++)OriginalPower(i,n1);
        for(int i=0;i<4;i++){
            int x=432+64*i;
            string title=i==0?"OIL P":i==1?"OIL T":i==2?"OIL Q":"VIB";
            for(int t=-10;t<=10;t++)ClTick(x,192,13*t,28,t%5==0?6:3,Knob);
            Word(x-title.Length*2,196,title,Knob);
            Word(x-6,181,"---",Ca);
        }
        OriginalLightsDraw(ap);
        // Retrofit radio/CDU, independent from the mechanical instruments.
        Fill(440,242,156,78,Cb);
        Word(445,305,"737-200    JT8D-17",Cg,2);
        Word(446,287,"VHF 1",Cg,2);
        Word(508,287,(frequency/1000f).ToString("F3",CultureInfo.InvariantCulture),Cg,2);
        Word(446,268,"ATC REQUEST",Cg,2);
        Word(446,249,"GS "+kt+" KT",Cg,2);
    }

    void OriginalAttitude(float pitch,float sin,float cos)
    {
        const int c=80;
        for(int y=-60;y<=60;y++)for(int x=-60;x<=60;x++){
            if(x*x+y*y>3600)continue;
            float h=y*cos-x*sin+pitch*1.88f;
            ink[(c+y)*W+c+x]=Mathf.Abs(h)<.92f?new Color32(235,224,193,255):
                h>0?new Color32(65,137,166,255):new Color32(96,62,39,255);
        }
        for(int i=-17;i<=17;i++){
            float d=(i*5-pitch)*1.88f;
            if(i==0||Mathf.Abs(d)>53)continue;
            float x=c-d*sin,y=c+d*cos,r=i%2==0?18:8;
            Trace(x-r*cos,y-r*sin,x+r*cos,y+r*sin,Cw);
            if(i%2==0&&Mathf.Abs(d)<40){
                var label=Mathf.Abs(i*5).ToString();
                for(int s=-1;s<=1;s+=2)Word(Mathf.RoundToInt(x+s*26*cos)-4,Mathf.RoundToInt(y+s*26*sin)-2,label,Cw);
            }
        }
        Arc(c,c,62,0,Tau,0x63605a);
        for(int i=-6;i<=6;i++)if(Mathf.Abs(i)<4||Mathf.Abs(i)==6)
            ClTick(c,c,10*i,71,i%3==0?9:5,Knob);
        float xx=80-65*sin,yy=80+65*cos;
        Trace(xx-4*cos,yy-4*sin,xx+6*sin,yy-6*cos,Ca);
        Trace(xx+4*cos,yy+4*sin,xx+6*sin,yy-6*cos,Ca);
        for(int s=-1;s<=1;s+=2){
            Trace(c+s*34,c,c+s*12,c,Ca);Trace(c+s*12,c,c+s*12,c-5,Ca);
            for(int k=-2;k<=2;k++)Fill(c+s*67-1,79+k*9,3,3,Knob);
        }
        Fill(78,78,5,5,Ca);
        Fill(56,17,48,9,Guard);Word(61,19,"ATTITUDE",Knob);
        if(caution=="STALL"){Fill(57,103,46,16,0xad231c);Word(61,106,"STALL",Cw,2);}
    }

    void OriginalRose(int x,int y,float heading,int bug,bool hsi)
    {
        int r=hsi?69:56;
        Arc(x,y,r,0,Tau,0x626565);
        for(int i=0;i<72;i++){
            float a=i*5-heading;
            ClTick(x,y,a,r-1,i%2==0?8:4,Knob);
            if(i%6==0)ClMark(x,y,a,r-16,i==0?"N":i==18?"E":i==36?"S":i==54?"W":(i/2).ToString(),Cw);
        }
        Fill(x-1,y+r-6,3,12,Ca);
        if(hsi){
            var angle=(bug-heading)*Mathf.Deg2Rad;
            float dx=Mathf.Sin(angle),dy=Mathf.Cos(angle);
            float u=x+68*dx,v=y+68*dy;
            Trace(u-7*dy,v+7*dx,u-6*dx,v-6*dy,Ca);
            Trace(u+7*dy,v-7*dx,u-6*dx,v-6*dy,Ca);
            Trace(u-7*dy,v+7*dx,u+7*dy,v-7*dx,Ca);
            Fill(x-2,y-20,5,42,Knob);Fill(x-17,y+1,35,4,Knob);
            Fill(x-7,y-15,15,3,Knob);
            for(int k=-2;k<=2;k++)if(k!=0)Fill(x+k*14-1,y-2,3,3,Cw);
            Fill(x-18,y+25,37,12,Guard);Word(x-11,y+26,bug.ToString("000"),Ca,2);
            Word(x-14,y-35,"HDG SEL",Knob);
        }else{
            // No tuned bearing source in KSP: no ADF/VOR pointers.
            Word(x-12,y+6,(Mathf.RoundToInt(heading)%360).ToString("000"),Cw,2);
            Word(x-8,y-9,"TRUE",Knob);
            Fill(x-15,y-24,30,10,0x62322d);Word(x-12,y-22,"NO NAV",Knob);
        }
    }

    void OriginalAirspeed(int x,int bug)
    {
        const int y=64;
        int eas=Mathf.Clamp(Mathf.RoundToInt(equivalentKnots),0,999);
        Arc(x,y,58,0,Tau,0x50565a);
        for(int j=0;j<=50;j++){
            float a=-148+296*j/50f;
            ClTick(x,y,a,55,j%5==0?9:4,Knob);
            if(j%5==0)ClMark(x,y,a,39,(j*10).ToString(),Cw);
        }
        Word(x-12,y+16,"EAS KT",Knob);
        if(bug!=0){
            float a=-148+296*bug/500f;
            for(int k=-2;k<=2;k++)ClTick(x,y,a+k,58,9-Mathf.Abs(k),Ca);
            Word(x-6,y-34,bug.ToString(),Ca);
        }
        ClHand(x,y,-148+296*Mathf.Clamp01(eas/500f),54);
        Fill(x-15,y-21,31,14,Guard);Word(x-11,y-19,eas.ToString("000"),Cw,2);
    }

    void OriginalAirData(int feet,int rate)
    {
        const int y=64,x=640,v=768;
        for(int i=0;i<50;i++){
            ClTick(x,y,7.2f*i,56,i%5==0?9:4,Knob);
            if(i%5==0)ClMark(x,y,7.2f*i,40,(i/5).ToString(),Cw);
        }
        Word(x-12,y+15,"ALT FT",Knob);
        ClHand(x,y,360*Mathf.Repeat(feet/1000f,1),55);
        Fill(x-22,y-23,45,15,0x333738);
        Word(x-19,y-20,Mathf.Clamp(feet,-9999,99999).ToString(feet<0?"0000":"00000"),Cw,2);
        // High sensitivity near level flight, compressed at high rates.
        float ArcRate(float f)=>Mathf.Sign(f)*(Mathf.Min(Mathf.Abs(f),1000)*.049f+
            Mathf.Clamp(Mathf.Abs(f)-1000,0,5000)*.0188f);
        for(int i=-24;i<=24;i++){
            float a=-90+ArcRate(i*250);
            ClTick(v,y,a,55,i%4==0?8:3,Knob);
            if(i%4==0)ClMark(v,y,a,39,(Mathf.Abs(i)/4).ToString(),Cw);
        }
        Word(v-4,y+24,"UP",Knob);Word(v-8,y-27,"DOWN",Knob);
        Word(v+8,y+8,"FT/MIN",Knob);Word(v+8,y-12,"X1000",Knob);
        ClHand(v,y,-90+ArcRate(rate),53);
    }

    void OriginalChrono(int x,NgTimer timer)
    {
        const int y=50;
        int elapsed=timer.Seconds(Time.time);
        for(int n=0;n<60;n++){
            ClTick(x,y,n*6,45,n%5==0?7:3,Knob);
            if(n%5==0)ClMark(x,y,n*6,32,n.ToString("00"),Cw);
        }
        Word(x-6,y+12,timer.Label,Knob);
        ClTick(x,y,(elapsed%3600)*.1f,24,28,Ca);
        ClHand(x,y,elapsed%60*6,40);
        Fill(x-14,y-20,29,9,0x2d3639);
        Word(x-11,y-18,(elapsed/60%100).ToString("00")+" "+(elapsed%60).ToString("00"),Knob);
    }

    void OriginalPower(int row,float n1)
    {
        // Only N1 and actual fuel consumption have a simulation source.
        // The pressure ratio cannot be inferred from a fan-speed percentage.
        int x=40+row*80;
        const int y=200;
        string legend=row==0?"EPR":row==1?"N1":row==2?"EGT":row==3?"N2":"KG/H";
        for(int i=0;i<=20;i++){
            float a=-138+13.8f*i;
            bool major=i%(row==0?4:5)==0;
            ClTick(x,y,a,35,major?7:3,Knob);
            if(major){
                string mark=row==0?(1+i*.05f).ToString("F1",CultureInfo.InvariantCulture):
                    row==2?(i*40).ToString():row==4?(i/5).ToString():(i*5).ToString();
                ClMark(x,y,a,23,mark,Cw);
            }
        }
        Word(x-legend.Length*2,y+9,legend,Knob);
        float sample=row==1?Mathf.Clamp01(n1)*100:row==4?clFuelKgPerHour:-1;
        if(row==4)Word(x-10,y-27,"X1000",Knob);
        if(sample>=0){
            ClHand(x,y,-138+276*Mathf.Clamp01(sample/(row==1?100:4000)),33);
            var value=row==1?sample.ToString("F1",CultureInfo.InvariantCulture):Mathf.RoundToInt(sample).ToString();
            Fill(x-14,y-15,29,9,0x232a2b);Word(x-2*value.Length,y-13,value,Cw);
        }else{
            Fill(x-11,y-11,22,9,0x482823);Word(x-6,y-9,"---",Ca);
        }
    }

    void OriginalLightsDraw(bool ap)
    {
        bool test=Time.time<originalTestEnd;
        if(test){
            Fill(862,244,89,60,0xffa020);Fill(962,244,89,60,0xe63826);
            Word(871,279,"MASTER",Cb,3);Word(866,253,"CAUTION",Cb,3);
            Word(984,279,"FIRE",Cw,3);Word(984,253,"WARN",Cw,3);
        }
        for(int j=0;j<3;j++){
            int x=664+45*j;
            bool lit=test||(j==0?ap:j==1?caution=="STALL":indicatedSpoilers>.03f);
            Fill(x+1,166,43,22,lit?(j==0?Cg:j==1?0xfe4728:Ca):0x252727);
            Word(x+4,173,j==0?"A / P":j==1?"STALL":"SPLR",lit?Cb:0x9c9c90,2);
        }
        bool moving=originalReverseExtension>.001f&&(!originalReverseRequested||originalReverseExtension<1);
        bool rev=test||originalReverseRequested||originalReverseRecovering||originalReverseExtension>.001f;
        bool active=originalReverseRequested&&originalReverseExtension>=1;
        Fill(808,164,89,32,rev?(active&&!test?0x67d791:Ca):0x252727);
        Word(821,183,"REVERSER",rev?Cb:0x97958e,2);
        if(rev)Word(826,169,test?"TEST":active?"DEPLOY":moving?"TRANS":originalReverseRecovering?"WAIT":"ARMED",Cb,2);
        float k=JetModel.Leading(indicatedFlaps,true),slat=JetModel.Leading(indicatedFlaps,false);
        bool settled=k>.999f&&(Mathf.Abs(slat-.62f)<.001f||slat>.999f);
        for(int i=0;i<2;i++){
            int x=910+i*62;
            bool on=i==0?k>.001f&&!settled:settled;
            Fill(x,164,58,29,on?(i==0?Ca:Cg):0x161f22);
            Word(x+13,181,"LE FLAPS",on?Cb:0x5f6565);
            Word(x+(i==0?2:17),167,i==0?"TRANSIT":"EXT",on?Cb:0x5f6565,2);
        }
    }
}
