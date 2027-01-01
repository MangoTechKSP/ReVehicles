using System;
using UnityEngine;

internal sealed partial class Jet
{
    internal sealed class Controls333 : FlightEntry
    {
        internal readonly bool[] Terrain=new bool[2],Metric=new bool[2],Track=new bool[2];
        internal int Ap=1,Rate,Extra,Accepted,Active;
        internal void Alarms(int mask)
        {
            Accepted&=mask;
            Active=mask;
        }
        internal void Accept(bool warning){Accepted|=Active&(warning?3:~3);}
        internal readonly bool[] Lighting=new bool[8];
        internal readonly int[] Brightness={10,10,10,10};
        internal bool Fuel,ValidTrack;
        internal float Bank,Path,Course;
        internal bool Thrust=true;
        internal int Line(int channel)
        {
            int seat=channel/12,line=channel%6;
            var station=Pilot[seat];
            if(channel%12==10){station.Input=station.Error="";return -1;}
            if(line>=3){
                station.ChangePage(channel%12<6?line-3:line==5?4:3);
                return -1;
            }
            if(station.Page!=0&&station.Page!=4)station.ChangePage(0);
            station.Field=line;
            station.Error="";
            return station.Input.Length==0?-1:seat*128+38;
        }
        internal void Mode(int id)
        {
            int i=id/32;
            var s=Pilot[i];
            switch(id%32){
                case 0:s.Standard=!s.Standard;break;
                case 1:s.Director=!s.Director;break;
                case 2:Terrain[i]=!Terrain[i];break;
                case 3:Metric[i]=!Metric[i];break;
                case 4:Track[i]=!Track[i];break;
                case 5:s.ChangePage(0);break;
                case 6:s.Mode=0;break;
                case 7:s.Mode=1;break;
                case 8:s.Mode=2;break;
                case 9:s.Range=2;break;
                case 10:s.Baro=1013;s.Standard=false;break;
                case 12:case 13:Brightness[i]=Mathf.Clamp(Brightness[i]+(id%32==12?-1:1),1,10);break;
                case 11:s.Clock=(s.Clock+1)%3;if(s.Clock==0)s.Time=0;break;
            }
        }
    }
    internal Controls333 avionics333;
    internal Airbus333Services services333;
    internal void Redraw333(){nextInstrument=0;}

    void Glareshield333()
    {
        var q=Quaternion.identity;
        const float z=28.946f;
        void Plate333(float x,float w)
        {
            CastPanel(BlueGray333,V(x,.830f,z+.002f),V(w,.160f,.022f),q,.007f);
            for(int k=-1;k<=1;k+=2)
            for(int j=-1;j<=1;j+=2)
                Fastener(V(x+k*(w*.5f-.009f),.830f+j*.069f,z-.0092f),.0053f);
        }
        void Engrave(float x,float y,string label,float h=.009f)=>Legend(label,V(x,y,z-.010f),h,Ink333);
        void Key(float x,float y,float width,string cap,Command cmd,int id,int lens=-1)=>
            Keycap388(V(x,y,z-.013f),width,.026f,cap,cmd,id,0,lens,Button333);
        void Rotary(float x,float y,float radius,string cap,Command cmd,int id){
            for(int j=-3;j<=3;j++){
                float a=j*.49f;
                var v=V(Mathf.Sin(a),Mathf.Cos(a),0);
                var p=V(x,y,z-.011f);
                Rod(Ink333,p+v*(radius+.008f),p+v*(radius+.011f),.0007f,6);
            }
            Encoder388(V(x,y,z-.011f),radius,cap,cmd,id);
        }
        Plate333(0,.744f);
        CastPanel(Black333,V(0,.885f,z-.011f),V(.678f,.038f,.008f),q,.003f);
        for(int k=0;k<4;k++){
            float x=k==0?-.276f:k==1?-.130f:k==2?.128f:.274f;
            string label=k==0?"GS":k==1?"HDG":k==2?"ALT":"V/S LIM";
            Engrave(x,.857f,label);
            Rotary(x,.818f,.0205f,label,k==0?Command.Speed:k==1?Command.Heading:k==2?Command.Altitude:Command.Dial333,7);
            Key(x,.770f,.072f,k==0?"GS HOLD":k==1?"HDG HOLD":k==2?"ALT HOLD":"LVL OFF",
                k==0?Command.HoldGroundSpeed:k==1?Command.HoldHeading:k==2?Command.HoldAltitude:Command.Mode333,68);
        }
        Key(-.033f,.819f,.049f,"AP1",Command.Mode333,64,0);
        Key(.033f,.819f,.049f,"AP2",Command.Mode333,65,1);
        Key(0,.772f,.074f,"A/THR",Command.Mode333,66,2);
        for(int side=-1;side<=1;side+=2){
            int seat=side<0?0:1,n=seat*32;
            Plate333(side*.587f,.417f);
            Plate333(side*.975f,.349f);
            CastPanel(Black333,V(side*.727f,.879f,z-.011f),V(.094f,.031f,.008f),q,.004f);
            Rotary(side*.727f,.821f,.018f,"QNH",Command.Dial333,seat);
            Engrave(side*.728f,.851f,"QNH");
            Rotary(side*.599f,.813f,.019f,"ND MODE",Command.Dial333,seat+2);
            Rotary(side*.466f,.813f,.019f,"ND RANGE",Command.Dial333,seat+16);
            Engrave(side*.598f,.851f,"ROSE ARC PLAN",.008f);
            Engrave(side*.466f,.851f,"10 40 160 640",.008f);
            for(int k=0;k<5;k++){
                Key(side*(.635f-k*.053f),.884f,.044f,
                    k==0?"ROSE":k==1?"ARC":k==2?"PLAN":k==3?"TRK":"TERR",
                    Command.Mode333,n+(k<3?6+k:k==3?4:2),3+seat*9+k);
            }
            Key(side*.754f,.771f,.048f,"STD",Command.Mode333,n,8+seat*9);
            Key(side*.687f,.771f,.057f,"1013",Command.Mode333,n+10);
            Key(side*.586f,.771f,.046f,"FD",Command.Mode333,n+1,9+seat*9);
            Key(side*.528f,.771f,.049f,"MTR",Command.Mode333,n+3,10+seat*9);
            Key(side*.449f,.771f,.060f,"40 NM",Command.Mode333,n+9);
            Engrave(side*.865f,.886f,"CHRONO");
            Key(side*.863f,.851f,.058f,"CHR",Command.Mode333,n+11);
            CastPanel(Black333,V(side*.875f,.799f,z-.011f),V(.105f,.030f,.008f),q,.005f);
            Engrave(side*1.019f,.883f,"MASTER");
            Key(side*1.019f,.844f,.117f,"WARN",Command.Mode333,73,24);
            Key(side*1.019f,.803f,.117f,"CAUT",Command.Mode333,74,25);
            Key(side*1.019f,.767f,.087f,"DISC",Command.Disconnect,0);
            Rod(Seal333,V(side*1.099f,.82f,z-.01f),V(side*1.099f,.82f,z-.021f),.013f,18);
        }
    }


    const float KeyTilt333=68;
    static Vector3 McduOrigin333(int side)=>V(.225f*side,.353f,28.522f);
    static Vector3 Radio333(int side)=>V(.229f*side,.276f,27.673f);
    void ConsoleKeys333()
    {
        var q=Quaternion.Euler(KeyTilt333,0,0);
        for(int side=-1;side<=1;side+=2){
            int seat=side<0?0:1,n=seat*128;
            var pos=McduOrigin333(side);
            Vector3 P(float x,float y,float z)=>pos+q*V(x,y,-z);
            CastPanel(BlueGray333,pos,V(.212f,.426f,.046f),q,.014f);
            CastPanel(Black333,P(0,.117f,.024f),V(.158f,.143f,.009f),q,.005f);
            for(int j=-1;j<=1;j+=2)
            for(int k=-1;k<=1;k+=2)
                Fastener(P(j*.094f,k*.201f,.0232f),.0053f,KeyTilt333);
            void Key(float x,float y,float w,string label,int id,float height=.019f)=>
                Keycap388(P(x,y,.025f),w,height,label,Command.Key333,n+id,KeyTilt333);
            for(int k=0;k<5;k++)
                Key(-.078f+k*.039f,.023f,.035f,FlightEntry.Shortcuts[k],40+k);
            for(int i=0;i<26;i++)
                Key(.0005f+(i%5)*.0215f,-.005f-(i/5)*.027f,.0175f,((char)('A'+i)).ToString(),i);
            for(int i=0;i<12;i++){
                int key=i<9?27+i:i==9?36:i==10?26:37;
                var p=P(-.085f+i%3*.027f,-.058f-(i/3)*.028f,.025f);
                string label=i<9?(i+1).ToString():i==9?".":i==10?"0":"CLR";
                var axis=q*Vector3.back;
                Rod(Seal333,p-axis*.002f,p+axis*.003f,.0122f,20);
                Rod(0x2c343c,p+axis*.003f,p+axis*.009f,.0106f,20);
                Rod(0x414b54,p+axis*.009f,p+axis*.010f,.0098f,20);
                Legend(label,p+axis*.0105f,i==11?.006f:.0105f,Ink333,KeyTilt333);
                Hot(Command.Key333,label,p+axis*.010f,V(.023f,.017f,.024f),null,n+key);
            }
            Key(.038f,-.140f,.043f,"CLR",37);
            Key(.078f,-.140f,.029f,"ENT",38);
            Key(-.057f,-.012f,.065f,"NEXT",39,.027f);
            for(int row=0;row<6;row++){
                float y=.171f-row*.0215f;
                for(int j=-1;j<=1;j+=2){
                    var key=P(j*.091f,y,.025f);
                    Keycap388(key,.019f,.014f,"-",Command.Line333,seat*12+row+(j==1?6:0),KeyTilt333);
                }
            }
            Legend("MCDU "+(seat+1),P(-.042f,.196f,.0236f),.009f,Ink333,KeyTilt333);
            Legend("FM",P(.063f,.196f,.0236f),.009f,Ink333,KeyTilt333);
            Legend("BRT",P(-.078f,-.180f,.024f),.008f,Ink333,KeyTilt333);
            Keycap388(P(-.04f,-.178f,.025f),.029f,.018f,"-",Command.Mode333,seat*32+12,KeyTilt333);
            Keycap388(P(.0f,-.178f,.025f),.029f,.018f,"+",Command.Mode333,seat*32+13,KeyTilt333);
            Key(.059f,-.178f,.064f,"EXEC",38);
            var radio=Radio333(side);
            CastPanel(Panel333,radio,V(.208f,.026f,.347f),Quaternion.identity,.009f);
            CastPanel(Black333,radio+V(0,.012f,.128f),V(.192f,.011f,.057f),Quaternion.identity,.003f);
            for(int k=0;k<12;k++)
                Keycap388(radio+V((k%3-1)*.038f,.016f,.063f-(k/3)*.032f),.031f,.024f,
                    k<9?(k+1).ToString():k==9?"CLR":k==10?"0":"XFR",Command.Key333,n+64+k,90);
            Keycap388(radio+V(-.073f,.016f,.04f),.027f,.075f,"-",Command.RadioDown,0,90);
            Keycap388(radio+V(.073f,.016f,.04f),.027f,.075f,"+",Command.RadioUp,0,90);
            Keycap388(radio+V(0,.016f,-.079f),.073f,.031f,"CALL",Command.Send,0,90);
            for(int j=-2;j<=2;j++){
                var dial=radio+V(j*.038f,.013f,-.130f);
                Rod(Seal333,dial,dial+Vector3.up*.012f,.015f,16);
                Rod(0xb9beba,dial+Vector3.up*.012f,dial+Vector3.up*.023f,.011f,22);
                Box(Black333,dial+V(0,.024f,.005f),V(.002f,.001f,.008f));
            }
        }
        var middle=V(0,.352f,28.521f);
        CastPanel(Panel333,middle,V(.224f,.411f,.046f),q,.009f);
        var pages=new[]{"ENG","DOOR","WHEEL","F/CTL","STS"};
        for(int i=0;i<pages.Length;i++){
            int row=i/3,col=i%3;
            Keycap388(middle+q*V((col-1)*.067f,.005f-.044f*row,-.025f),
                .058f,.032f,pages[i],(Command)((int)Command.EcamEng+i),0,KeyTilt333,26+i);
        }
        Keycap388(middle+q*V(.067f,-.039f,-.025f),.058f,.032f,"FUEL",Command.Mode333,69,KeyTilt333,31);
        Legend("ECAM",middle+q*V(0,.044f,-.024f),.012f,Ink333,KeyTilt333);
        Keycap388(middle+q*V(-.048f,-.121f,-.025f),.073f,.032f,"STATUS",Command.Panel,0,KeyTilt333);
        Keycap388(middle+q*V(.048f,-.121f,-.025f),.073f,.032f,"GUIDE",Command.Guide,0,KeyTilt333);
        for(int k=-1;k<=1;k+=2){
            var p=middle+q*V(k*.059f,.113f,-.025f);
            Rod(Bakelite,p,p+q*Vector3.back*.009f,.026f,24);
            var normal=q*Vector3.back;
            MovingRotor(p,q*Vector3.forward,()=>{
                Rod(0xa1a5a1,p+normal*.009f,p+normal*.036f,.020f,32);
                for(int i=0;i<18;i++){
                    var offset=q*V(Mathf.Sin(Tau*i/18),Mathf.Cos(Tau*i/18),0)*.020f;
                    Rod(0x858e97,p+offset+normal*.012f,p+offset+normal*.033f,.0015f,6);
                }
                Rod(0xd2d1c6,p+normal*.036f,p+normal*.038f,.0185f,32);
                Box(Black333,p+q*V(0,.010f,-.0386f),V(.003f,.014f,.0017f),q);
            });
            for(int i=-4;i<=4;i++){
                var offset=q*V(Mathf.Sin(i*.55f),Mathf.Cos(i*.55f),0);
                Rod(Ink333,p+offset*.030f,p+offset*.034f,.0008f,6);
            }
            Hot(Command.Dial333,k<0?"Upper ECAM intensity":"Lower ECAM intensity",
                p+q*Vector3.back*.025f,V(.053f,.044f,.051f),null,k<0?20:21);
            Legend(k<0?"UPPER":"LOWER",p+q*V(0,.051f,0),.010f,Ink333,KeyTilt333);
        }
    }

    void MapControls333(Action<Vector3,float,float,int,int,int,int,float> screen)
    {
        screen(V(0,.885f,28.930f),.665f,.029f,0,252,522,26,0);
        for(int side=-1;side<=1;side+=2){
            int seat=side<0?0:1;
            screen(V(side*.727f,.879f,28.930f),.085f,.025f,540+seat*82,252,80,26,0);
            screen(V(side*.875f,.799f,28.930f),.096f,.024f,714+seat*96,252,94,26,0);
            screen(McduOrigin333(side)+Quaternion.Euler(KeyTilt333,0,0)*V(0,.117f,-.0295f),.151f,.135f,
                seat*344,307,336,234,KeyTilt333);
            screen(Radio333(side)+V(0,.0184f,.128f),.181f,.049f,705+seat*242,329,236,64,90);
        }
        foreach(var lamp in lenses388)
            screen(lamp.p,lamp.w,lamp.h,960+lamp.id%32*18,280+lamp.id/32*10,16,6,lamp.tilt);
    }

    static readonly string[] Init333={"FLT NO","FROM","TO"},Targets333={"GS KT","HDG","ALT FT"};
    void ControlScreens333(float heading,int speed,int altitude,int rate,float bug,int gs,int target,int radio,bool ap,bool warn,bool amber)
    {
        var box=avionics333;
        void Dim(int x,int y,int w,int h,int level){
            if(level==10)return;
            for(int j=y;j<y+h;j++)
            for(int i=x;i<x+w;i++){
                int at=j*W+i;
                Color32 c=ink[at];
                ink[at]=new Color32((byte)(c.r*level/10),(byte)(c.g*level/10),(byte)(c.b*level/10),255);
            }
        }
        int selected=Mathf.RoundToInt(Mathf.Repeat(bug,360))%360;
        int brass=0xffb464;
        Fill(0,242,W,60,Cb);
        Word(20,255,gs.ToString("000"),brass,4);
        Word(134,255,selected.ToString("000"),brass,4);
        Word(323,255,target.ToString("00000"),brass,4);
        Word(434,255,box.Rate==0?"----":box.Rate.ToString("0000"),brass,4);
        var aux=services333;
        bool testing=aux.On(Airbus333Services.Test);
        void Light(int id,bool on,int color=Cg)=>Fill(960+id%32*18,280+id/32*10,16,6,
            aux.Essential&&(on||testing)?color:0x181b1e);
        for(int i=0;i<24;i++){
            bool selectedOn=aux.On(i);
            int color=Cg;
            if(i==Airbus333Services.Fire1||i==Airbus333Services.Fire2){
                bool guarded=(aux.Armed&(1<<i))!=0;
                color=guarded?Ca:0xff342b;
                selectedOn|=guarded;
            }else if(i==Airbus333Services.Start&&!aux.ApuReady)color=Ca;
            else if(i==Airbus333Services.External)selectedOn&=aux.Ground;
            else if(i==Airbus333Services.Gen1||i==Airbus333Services.Gen2)
                selectedOn=(aux.Generating&(1<<(i-Airbus333Services.Gen1)))!=0;
            else if(i==Airbus333Services.ApuGen||i==Airbus333Services.ApuAir)selectedOn&=aux.ApuReady;
            Light(32+i,selectedOn,color);
        }
        for(int i=0;i<8;i++)Light(56+i,box.Lighting[i]);
        Light(0,ap&&box.Ap==1);Light(1,ap&&box.Ap==2);Light(2,ap&&box.Thrust);
        box.Alarms((warn?1:0)|(aux.CabinFeet>=10000?2:0)|(amber?4:0)|(aux.Inhibited<<3)|(!aux.AC?32:0));
        int pending=box.Active&~box.Accepted;
        Light(24,(pending&3)!=0,0xff432c);
        Light(25,(pending&~3)!=0,Ca);
        if(aux.Inhibited!=0||aux.CabinFeet>=10000||!aux.AC){
            Fill(320,0,160,29,Cb);
            Word(325,10,aux.CabinFeet>=10000?"CAB ALT":aux.Inhibited!=0?"FUEL ISOL":"AC BUS OFF",aux.CabinFeet>=10000?0xff432c:Ca,2);
        }
        for(int k=0;k<5;k++)Light(26+k,!box.Fuel&&box.Extra==0&&(int)ecam333==(int)Command.EcamEng+k);
        Light(31,box.Fuel);
        if(box.Fuel){
            Fill(480,0,160,160,Cb);
            Word(544,139,"FUEL",Cw,2);
            int total=Mathf.RoundToInt((float)(a333FuelDisplay?.Total??0));
            int outer=Mathf.RoundToInt((float)(a333FuelDisplay?.Outer??0));
            int trim=Mathf.RoundToInt((float)(a333FuelDisplay?.Trim??0));
            Word(488,111,"OUTER "+outer,Cg,2);Word(488,88,"MAIN  "+(total-outer-trim),Cg,2);
            Word(488,65,"TRIM  "+trim,Cg,2);Word(488,42,"FOB   "+total+" KG",Cw,2);
            Word(488,19,a333FuelDisplay?.Transfer??"AUTO",Cc,1);
        }
        if(box.Extra!=0)ServicesDisplay333(aux,box.Extra);
        Dim(320,0,160,160,box.Brightness[2]);Dim(480,0,160,160,box.Brightness[3]);
        for(int seat=0;seat<2;seat++){
            var cfg=box.Pilot[seat];
            int x=640+seat*640,y=960*seat;
            int id=seat*9+3;
            for(int i=0;i<3;i++)Light(id+i,cfg.Mode==i);
            Light(id+3,box.Track[seat]);Light(id+4,box.Terrain[seat],Ca);
            Light(id+5,cfg.Standard);Light(id+6,cfg.Director);Light(id+7,box.Metric[seat]);
            int elapsed=(int)cfg.Time;
            var pressure=cfg.Standard?"STD":cfg.Baro.ToString("0000");
            Word(546+seat*82,255,pressure,brass,4);
            Word(719+seat*96,257,((elapsed/60)%100).ToString("00")+"."+ (elapsed%60).ToString("00"),cfg.Clock==1?Cg:Cw,3);
            Fill(y+100,215,220,25,Cb);
            Word(y+106,219,ap?"AP"+box.Ap+(cfg.Director?" FD":"")+(box.Thrust?" A/THR":" MAN THR"):
                cfg.Director?"FD STBY":"MANUAL",Cg,2);
            if(ap&&cfg.Director){
                float px=y+160+Mathf.Clamp(box.Bank*1.6f,-52,52);
                float py=135+Mathf.Clamp(box.Path*2.8f,-52,52);
                Trace(px,106,px,159,Cg);Trace(y+129,py,y+191,py,Cg);
            }
            Word(y+230,58,cfg.Standard?"STD":"QNH "+pressure,Cc,1);
            if(box.Metric[seat])Word(y+230,11,Mathf.RoundToInt(altitude*.3048f)+" M",Cg,2);
            Navigation333(seat,x,heading,selected,ap,speed);
            string[] active={gs.ToString(),selected.ToString("000"),target.ToString()};
            int b=seat*344,c=705+seat*242;
            Word(b+103,520,FlightEntry.Shortcuts[cfg.Page],Cw,3);
            for(int k=0;k<3;k++){
                int h=497-k*37;
                bool edit=cfg.Page==0||cfg.Page==4;
                string label,value;
                if(edit||cfg.Page==1){
                    label=cfg.Page==4?Targets333[k]:Init333[k];
                    value=cfg.Page==4?active[k]:box.Route[k];
                }else if(cfg.Page==2){
                    label=k==0?"GS KT":k==1?"V/S FPM":"ALT FT";
                    value=(k==0?speed:k==1?rate:altitude).ToString();
                }else{
                    label=k==0?"TRUE HDG":k==1?"BARO":"RANGE NM";
                    value=k==0?(Mathf.RoundToInt(heading)%360).ToString("000"):k==1?pressure:FlightEntry.Ranges[cfg.Range].ToString();
                }
                Word(b+14,h-7,(edit&&k==cfg.Field?"- ":"  ")+label,Cw,2);
                Word(b+171,h-10,value==""?"----":value,edit?Cc:Cg,3);
            }
            Word(b+10,386,"INIT                         POS",Cw,2);
            Word(b+10,354,"F-PLN                        CLR",Cw,2);
            Word(b+10,322,"PERF                         FCU",Cw,2);
            Word(b+92,321,cfg.Error.Length>0?cfg.Error:cfg.Input,cfg.Error.Length>0?Ca:Cc,2);
            Dim(b,307,336,234,box.Brightness[seat]);
            Word(c+4,374,"ACTIVE             STBY",Cw,2);
            Word(c+5,345,(radio/1000f).ToString("F3",System.Globalization.CultureInfo.InvariantCulture),brass,3);
            Word(c+137,345,cfg.Radio.Length==0?"------":cfg.Radio,Cc,3);
        }
        if(!aux.Essential)Fill(0,0,W,H,Cb);
    }

    void ServicesDisplay333(Airbus333Services a,int page)
    {
        Fill(480,0,160,160,Cb);
        void Row(int id,string label,string value,bool ok=true)
        {
            Word(488,112-22*id,label,Cw,2);
            Word(634-value.Length*10,112-22*id,value,ok?Cg:Ca,2);
        }
        string Pair(bool left,bool right)=>(left?"1":"-")+" "+(right?"2":"-");
        string Pct(float n)=>Mathf.RoundToInt(n*100).ToString()+"%";
        if(page==1){
            Word(538,138,"ELEC",Cw,2);
            Row(0,"AC BUS",a.AC?"ON":"OFF",a.AC);
            Row(1,"BAT",Pair(a.On(0),a.On(1)),a.Battery);
            Row(2,"GEN",Pair((a.Generating&1)!=0,(a.Generating&2)!=0),a.Generating==3);
            Row(3,"EXT PWR",a.Ground?(a.On(4)?"ON":"AVAIL"):"---");
            Row(4,"APU",Pct(a.Apu),a.ApuReady||!a.On(6));
        }else if(page==2){
            Word(545,138,"AIR",Cw,2);
            Row(0,"BLEED",a.Bleed?"ON":"OFF",a.Bleed);
            Row(1,"PACK",Pair(a.On(11),a.On(12)),a.Pressurized);
            Row(2,"APU AIR",a.ApuReady&&a.On(8)?"ON":"OFF");
            Row(3,"CAB FT",Mathf.RoundToInt(a.CabinFeet).ToString(),a.CabinFeet<10000);
            Row(4,"PRESS",a.Pressurized?"AUTO":"OFF",a.Pressurized);
        }else{
            Word(545,138,"HYD",Cw,2);
            Row(0,"GREEN",Pct(a.Green),a.Green>.4f);
            Row(1,"BLUE",Pct(a.Blue),a.Blue>.4f);
            Row(2,"YELLOW",Pct(a.Yellow),a.Yellow>.4f);
            Row(4,"AP PWR",a.CanGuide?"OK":"INHIB",a.CanGuide);
        }
    }

    void Navigation333(int seat,int x,float heading,int selected,bool ap,int kt)
    {
        var box=avionics333;
        var p=box.Pilot[seat];
        bool arc=p.Mode==1,plan=p.Mode==2;
        float up=plan?0:box.Track[seat]&&box.ValidTrack?box.Course:heading;
        float range=FlightEntry.Ranges[p.Range],radius=arc?149:85;
        int cx=x+160,cy=arc?43:114;
        Fill(x,0,320,240,Cb);
        Vector2 At(float direction,float r){
            float a=Mathf.DeltaAngle(up,direction)*Mathf.Deg2Rad;
            return new Vector2(cx+Mathf.Sin(a)*r,cy+Mathf.Cos(a)*r);
        }
        void Segment(Vector2 a,Vector2 b,int c)=>Trace(a.x,a.y,b.x,b.y,c);
        Word(x+9,221,"GS "+kt,Cg,2);
        Word(cx-54,221,plan?"PLAN NORTH":(box.Track[seat]&&box.ValidTrack?"TRK ":"HDG ")+(Mathf.RoundToInt(up)%360).ToString("000"),Cw,2);
        Word(x+245,221,(int)range+" NM",Cc,2);
        for(int i=1;i<=4;i++){
            int r=Mathf.RoundToInt(radius*i/4);
            Arc(cx,cy,r,arc?.279f:0,arc?2.862f:Tau,i==4?Cw:0x375270);
            if(i%2==0)Word(cx+8,cy+r-13,(range*i*.25f).ToString("0"),Cc,1);
        }
        for(int tick=0;tick<360;tick+=5){
            if(arc&&Mathf.Abs(Mathf.DeltaAngle(up,tick))>74)continue;
            Segment(At(tick,radius),At(tick,radius-(tick%10==0?6:3)),Cw);
            var label=At(tick,radius-15);
            if(tick%30==0)Word((int)label.x-7,(int)label.y-5,(tick/10).ToString("00"),Cw,2);
        }
        Segment(At(heading,9),At(heading+153,8),0xffcf20);
        Segment(At(heading,9),At(heading-153,8),0xffcf20);
        if(box.ValidTrack&&(!arc||Mathf.Abs(Mathf.DeltaAngle(up,box.Course))<=74))
            Segment(At(box.Course,12),At(box.Course,radius*Mathf.Min(1,kt/(30*range))),Cg);
        if(ap&&(!arc||Mathf.Abs(Mathf.DeltaAngle(up,selected))<=74)){
            for(int j=1;j<10;j++)Segment(At(selected,radius*j*.1f),At(selected,radius*(j+.55f)*.1f),Cc);
            var tick=At(selected,radius);
            Fill((int)tick.x-2,(int)tick.y-2,5,5,Cc);
        }
        if(box.Terrain[seat])Word(x+10,9,"TERR NO DATA",Ca,2);
    }
}
