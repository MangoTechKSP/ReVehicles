using UnityEngine;
using System.Globalization;

// 737-400 EIS fit. The central units occupy the same P2 cut-out as the
// conventional -300 engine instruments. The EADI/EHSI tiles stay independent.
internal sealed partial class Jet
{
    internal double fourFuelUsedKg=-1;
    float fourFuelUntil,fourLastN1;
    float fourN1Left=-1,fourN1Right=-1;
    const int FourDigits=0xd9e86c,FourUnits=0x6bafdd,FourTrack=0x509c7f;
    static Vector3 FourFace(int side)=>V(side==0?-.06f:.078f,.204f,18.056f);
    static Vector3 FourButton(int i)=>V(i==0?-.117f:i==1?-.076f:i==2?-.035f:-.003f,.068f,18.058f);
    void FourEnginePanel()
    {
        for(int j=0;j<2;j++){
            var p=FourFace(j);
            float w=j==0?.151f:.12f;
            Box(Slate,p+V(0,-.011f,.062f),V(w,.284f,.087f));
            Box(Trim,p+V(0,-.011f,.015f),V(w-.002f,.282f,.024f));
            Box(Guard,p+V(0,0,.003f),V(w-.015f,.242f,.004f));
            // Cut corners, upper annunciator recess and the retaining screws.
            for(int a=-1;a<=1;a+=2){
                for(int b=-1;b<=1;b+=2){
                    Fastener(p+V(a*(w*.5f-.008f),-.011f+b*.132f,.0028f),.0038f);
                    float x=a*(w*.5f-.01f);
                    Vector3 At(float u,float v)=>p+V(x-a*u,b*(.119f-v),-.0005f);
                    Panel(Trim,At(0,0),At(.013f,0),At(.001f,.012f),At(0,.012f),true);
                }
                Box(Trim,p+V(a*(w*.25f+.005f),.116f,0),V(w*.5f-.026f,.006f,.0015f));
            }
        }
        // Two manual target knobs flank the spring-return fuel display key
        // and the smaller recessed reset. Neither knob commands the engines.
        for(int i=0;i<4;i++){
            var p=FourButton(i);
            if(i==0||i==3){
                Rod(Plate,p,p-V(0,0,.006f),.0108f,20);
                Rod(Guard,p-V(0,0,.006f),p-V(0,0,.018f),.0087f,18);
                for(int j=0;j<12;j++){
                    var turn=Quaternion.Euler(0,0,30*j);
                    Box(Plate,p+turn*V(0,.0086f,-.012f),V(.0014f,.0011f,.009f),turn);
                }
                Hot(i==0?Command.FourN1L:Command.FourN1R,i==0?"Left N1 reference | +/- 1 pct":"Right N1 reference | +/- 1 pct",
                    p-V(0,0,.012f),V(.024f,.023f,.019f));
            }else{
                bool used=i==1;
                Rod(Guard,p,p-V(0,0,.005f),used?.0079f:.0066f,16);
                Rod(used?Knob:Plate,p-V(0,0,.005f),p-V(0,0,used?.011f:.0055f),used?.0067f:.0048f,16);
                Legend(used?"FUEL USED":"RESET",p+V(0,.011f,.0007f),.0043f,Guard);
                Hot(used?Command.FourFuel:Command.FourReset,used?"Fuel used per engine | show for 10 s":"Reset fuel used | stopped, parked and engines off",
                    p-V(0,0,used?.008f:.004f),V(.021f,.019f,.012f));
            }
        }
        var p2=V(-.025f,.366f,18.121f);
        Box(Slate,p2,V(.203f,.06f,.04f));
        for(int i=-1;i<=1;i+=2){
            var p=p2+V(.045f*i,0,-.023f);
            Box(Guard,p,V(.082f,.02f,.008f));
            Legend("REVERSER",p-V(0,0,.0045f),.0065f,Trim);
            Legend(i<0?"ENG 1":"ENG 2",p+V(0,.019f,.002f),.0059f);
            Fastener(p2+V(.094f*i,.022f*i,-.0205f),.0028f);
        }
        ClCase(ClFlapFace,.031f);
    }
    void FourScreens(System.Action<Vector3,float,float,int,int,int,int,float> screen)
    {
        screen(FourFace(0),.132f,.236f,512,0,136,238,0);
        screen(FourFace(1),.101f,.236f,648,0,104,238,0);
    }
    void FourAction(Command action,int step)
    {
        // AAIB AAR 4/90 §1.6.3.1: the lower bezel button substitutes used
        // fuel for flow for ten seconds. Keep reset separate and interlocked.
        if(action==Command.FourFuel){fourFuelUntil=Time.time+10;return;}
        float Adjust(float v)=>Mathf.Clamp((v<0?Mathf.RoundToInt(fourLastN1):v)+step,0,120);
        if(action==Command.FourN1L)fourN1Left=Adjust(fourN1Left);
        if(action==Command.FourN1R)fourN1Right=Adjust(fourN1Right);
    }

    // Seven-segment readouts use individual bars rather than the CDU font.
    static readonly byte[] fourSegments={63,6,91,79,102,109,125,7,127,111};
    void FourNumber(int x,int y,string value)
    {
        int width=0;
        foreach(char c in value)width+=c=='.'?2:6;
        x-=width/2;
        foreach(char c in value){
            if(c=='.'){Fill(x,y-4,1,1,FourDigits);x+=2;continue;}
            int bars=c>='0'&&c<='9'?fourSegments[c-'0']:64;
            if((bars&1)!=0)Fill(x+1,y+4,3,1,FourDigits);
            if((bars&2)!=0)Fill(x+4,y+1,1,3,FourDigits);
            if((bars&4)!=0)Fill(x+4,y-3,1,3,FourDigits);
            if((bars&8)!=0)Fill(x+1,y-4,3,1,FourDigits);
            if((bars&16)!=0)Fill(x,y-3,1,3,FourDigits);
            if((bars&32)!=0)Fill(x,y+1,1,3,FourDigits);
            if((bars&64)!=0)Fill(x+1,y,3,1,FourDigits);
            x+=6;
        }
    }
    void FourEis(float n1)
    {
        fourLastN1=100*Mathf.Clamp01(n1);
        bool used=Time.time<fourFuelUntil;
        double fuel=used?fourFuelUsedKg:clFuelKgPerHour;
        // The stock simulation has no independent left/right thrust channel,
        // compressor speed, EGT, TAT, oil, vibration or hydraulic telemetry.
        // Preserve empty arcs and dash flags instead of deriving these from N1.
        string consumption=fuel>=0&&fuel<99999.5?fuel.ToString("F0",CultureInfo.InvariantCulture):"---";
        string fan=fourLastN1.ToString("F1",CultureInfo.InvariantCulture);
        Word(567,222,fourN1Left>=0||fourN1Right>=0?"MAN SET":"N1 REF",Cw);
        Word(574,183,"N1",Cw);
        Word(574,197,"RPM",FourUnits);
        Word(575,139,"EGT",Cw);
        Word(578,150,"C",FourUnits);
        Word(576,94,"N2",Cw);
        Word(574,105,"RPM",FourUnits);
        Word(used?572:576,46,used?"USED":"FF",Cw);
        Word(used?576:572,35,used?"KG":"KG/H",FourUnits);
        Word(569,9,"FF/FU",Cw);
        for(int i=0;i<2;i++){
            int x=546+68*i;
            float target=i==0?fourN1Left:fourN1Right;
            FourNumber(x,224,target<0?"---":target.ToString("F1",CultureInfo.InvariantCulture));
            for(int row=0;row<4;row++){
                int y=186-row*47;
                Arc(x,y,20,2.13f,7.29f,row==3?Cw:FourTrack);
                for(int k=0;k<=6;k++){
                    float angle=33+49*k;
                    ClTick(x,y,angle,20,k%2==0?3:2,Cw);
                    if((row==0||row==3)&&k%3==0)
                        ClMark(x,y,angle,13,(row==0?k*2:k).ToString(),Cw);
                }
                if(row==0){
                    float a=33+294*fourLastN1/120;
                    ClTick(x,y,a,26,8,FourDigits);
                    if(target>=0)ClTick(x,y,33+294*target/120,21,6,Cm);
                    FourNumber(x,y,fan);
                }else if(row==3){
                    if(!used&&clFuelKgPerHour>=0)
                        ClTick(x,y,33+294*Mathf.Clamp01(clFuelKgPerHour/6000f),26,8,FourDigits);
                    FourNumber(x,y,consumption);
                }else FourNumber(x,y,"---");
            }
        }
        Word(680,223,"TAT",Cw);FourNumber(708,225,"--");
        for(int j=0;j<4;j++){
            int y=j==0?192:j==1?148:j==2?89:44;
            string name=j==0?"OIL PRESS":j==1?"OIL TEMP":j==2?"VIB":"HYD PRESS";
            Word(700-2*name.Length,y-19,name,Cw);
            if(j!=2)Word(694,y+8,j==1?" C":"PSI",FourUnits);
            for(int s=-1;s<=1;s+=2){
                int x=700+s*25;
                Arc(x,y,14,.81f,5.48f,j==2?Cw:FourTrack);
                for(int k=0;k<=5;k++){
                    float angle=138+k*53;
                    ClTick(x,y,angle,14,3,Cw);
                    if(j==2)ClMark(x,y,angle,9,k.ToString(),Cw);
                }
                FourNumber(x,y,"--");
            }
        }
        Word(686,115,"OIL QTY",Cw);Word(686,9,"HYD QTY",Cw);
        for(int s=-1;s<=1;s+=2){
            FourNumber(700+s*32,117,"---");
            FourNumber(700+s*32,11,"---");
        }
        Trace(659,66,740,66,0x818a8c);
        // Explicit simulation maintenance message. The real tail skid is
        // inspected externally; do not invent a certified tail-strike gauge.
        if(skidLamp){
            Fill(440,280,156,19,Cb);
            Word(445,286,caution=="TAIL SKID"?"SIM TAIL SKID":"SIM CHECK SKID",Ca,2);
        }
    }
    void FourSpeedTape(int left,float knots)
    {
        float speed=Mathf.Clamp(knots,0,999);
        int nearest=Mathf.RoundToInt(speed/10);
        Fill(left+21,19,1,91,0xb1b5ce);
        for(int i=-4;i<=4;i++){
            int tick=(nearest+i)*10;
            int y=64+Mathf.RoundToInt((tick-speed)*1.25f);
            if(y<21||y>107||tick<0||tick>999)continue;
            Fill(left+17,y,5,1,Cw);
            if(tick%20==0)Word(left+4,y-2,tick.ToString(),Cw);
        }
        Fill(left+3,58,21,13,Cw);Fill(left+4,59,19,11,Cb);
        Word(left+7,62,Mathf.RoundToInt(speed).ToString("000"),Cw);
    }
}
