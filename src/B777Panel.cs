using System;
using UnityEngine;

internal sealed partial class Jet
{
    internal sealed class PilotStation777 : FlightEntry
    {
        internal readonly bool[] Fd=new bool[2];
        internal readonly int[] Level={10,10};
        internal int Rate,Alerts,Accepted,SystemPage;
        internal float Fuel;
        internal bool AutoThrust=true;
        internal int Line(int channel)
        {
            int i=channel/12,k=channel%12;
            var pilot=Pilot[i];
            if(k<3){
                if(pilot.Page!=0&&pilot.Page!=4)return -1;
                pilot.Field=k;
                return pilot.Input.Length==0?-1:i*128+38;
            }
            if(k==11){pilot.Input=pilot.Error="";return -1;}
            if(k>=6){pilot.ChangePage(k-6);return -1;}
            if(k==5)return i*128+38;
            pilot.Next(k==3?-1:1);return -1;
        }
    }
    internal PilotStation777 station777;
    internal void Refresh777(){nextInstrument=0;}
    const int Ink777=0xddd9c9,Bezel777=0x6d6256;
    const float McpFace777=33.657f;
    static readonly float[] Wheels777={-.298f,-.054f,.136f,.316f};
    static readonly string[] Cdu777={"RTE","LEGS","PROG","POS","MCP"};

    void Panel777()
    {
        controls789=new[]{new Efis789(),new Efis789()};
        station777=new PilotStation777();
        const float z=McpFace777;
        void Plate(float x,float w)
        {
            CastPanel(Bezel777,V(x,.895f,z+.019f),V(w,.199f,.038f),Quaternion.identity,.008f);
            for(int i=-1;i<=1;i+=2)
            for(int j=-1;j<=1;j+=2)
                Fastener(V(x+i*(w*.5f-.009f),.895f+j*.089f,z-.0005f),.0052f);
        }
        void Label(float x,float y,string name,float height=.009f)=>Legend(name,V(x,y,z-.0008f),height,Ink777);
        void Key(float x,float y,float w,string name,Command op,int id=0,int lamp=-1)=>
            Keycap388(V(x,y,z-.003f),w,.030f,name,op,id,0,lamp,0x373633);
        void DialMcp(float x,float y,float radius,string title,Command cmd,int id)
        {
            var p=V(x,y,z-.002f);
            for(int k=-4;k<=4;k++){
                var r=V(Mathf.Sin(k*.53f),Mathf.Cos(k*.53f),0);
                Rod(Ink777,p+r*(radius+.007f),p+r*(radius+.011f),.0007f,6);
            }
            Encoder388(p,radius,title,cmd,id);
        }
        CastPanel(Shroud77w,V(0,1.018f,33.77f),V(2.528f,.047f,.295f),Quaternion.identity,.019f);
        Rod(0x191a1c,V(-1.238f,1.008f,33.628f),V(1.238f,1.008f,33.628f),.017f,20);
        Plate(0,.954f);
        for(int i=0;i<4;i++){
            float x=Wheels777[i];
            string name=i==0?"GS":i==1?"HDG":i==2?"V/S LIM":"ALT";
            CastPanel(0x111619,V(x,.942f,z-.002f),V(.127f,.038f,.009f),Quaternion.identity,.004f);
            Label(x,.977f,name);
            if(i==2){
                var p=V(x,.879f,z-.019f);
                CastPanel(Bakelite,p,V(.072f,.074f,.030f),Quaternion.identity,.006f);
                MovingRotor(p,Vector3.right,()=>{
                    Rod(0x9b978e,p+V(-.022f,0,0),p+V(.022f,0,0),.036f,28);
                    for(int j=0;j<26;j++){
                        float t=j*Tau/26;
                        Box(0x373632,p+V(0,.036f*Mathf.Sin(t),-.036f*Mathf.Cos(t)),V(.040f,.0022f,.0022f),
                            Quaternion.Euler(t*Mathf.Rad2Deg,0,0));
                    }
                });
                Hot(Command.Dial777,name,p,V(.064f,.076f,.072f),null,2);
            }else DialMcp(x,.880f,.023f,name,i==0?Command.Speed:i==1?Command.Heading:Command.Altitude,0);
            Key(x,i==2?.812f:.816f,.075f,i==2?"LVL OFF":"HOLD",i==0?Command.HoldGroundSpeed:i==1?Command.HoldHeading:i==2?Command.Mode777:Command.HoldAltitude,4);
        }
        Label(-.177f,.971f,"A/T");
        Key(-.177f,.932f,.073f,"ARM",Command.Mode777,2,2);
        Key(-.177f,.881f,.072f,"DISC",Command.Mode777,12);
        Key(-.177f,.820f,.072f,"PANEL",Command.Panel);
        Key(.222f,.879f,.059f,"GUIDE",Command.Guide);
        for(int side=-1;side<=1;side+=2){
            int i=side<0?0:1,n=i*32;
            Key(side*.422f,.936f,.067f,"A/P",Command.AP,0,3);
            Key(side*.422f,.874f,.067f,"F/D",Command.Mode777,i,i);
            Key(side*.422f,.818f,.067f,"DISC",Command.Disconnect);
            Plate(side*.650f,.333f);
            Plate(side*.944f,.244f);
            Plate(side*1.155f,.166f);
            void Efis(float x,float y,float w,string txt,int key)=>Key(side*x,y,w,txt,Command.Efis789Key,n+key);
            void Knob(float x,float y,string title,int channel){
                Label(side*x,y+.036f,title);
                DialMcp(side*x,y,.016f,title,Command.Efis789Dial,n+channel);
            }
            Knob(.758f,.940f,"MINS",11);Knob(.544f,.940f,"BARO",12);
            Knob(.758f,.864f,"MODE",9);Knob(.544f,.864f,"RANGE",10);
            Efis(.682f,.954f,.056f,"RST",22);Efis(.615f,.954f,.056f,"STD",13);
            Efis(.682f,.912f,.057f,"RAD",14);Efis(.615f,.912f,.057f,"IN",15);
            Efis(.682f,.865f,.056f,"MTRS",17);Efis(.615f,.865f,.056f,"CTR",16);
            for(int k=0;k<5;k++)
                Efis(.772f-.061f*k,.816f,.053f,k==0?"WXR":k==1?"TRK":k==2?"TERR":k==3?"HDG":"MAP",k==0?20:k==1?19:k==2?18:k==3?21:0);
            Label(.942f*side,.975f,"DISPLAY SELECT");
            for(int k=0;k<9;k++)
                Efis(.944f+(1-k%3)*.075f,.935f-.050f*(k/3),.068f,k==0?"ND":k==1?"SYS":k==2?"CHKL":k==3?"COMM":k==4?"INFO":k==5?"ENG":k==6?"FUEL":k==7?"DOOR":"MCP",k==8?23:k);
            Label(1.155f*side,.969f,"MASTER");
            Key(side*1.155f,.931f,.113f,"WARN",Command.Mode777,6,4);
            Key(side*1.155f,.883f,.113f,"CAUT",Command.Mode777,7,5);
            Key(side*1.155f,.833f,.115f,"STATUS",Command.Panel);
            // The display retaining strips sit behind the glareshield.
            for(int k=0;k<2;k++){
                float x=side*(k==0?.581f:1.087f);
                CastPanel(Bezel777,V(x,.254f,33.891f),V(.464f,.061f,.031f),Quaternion.identity,.009f);
                for(int a=-1;a<=1;a+=2)Fastener(V(x+a*.213f,.254f,33.874f),.0058f);
                Legend(k==0?"INBD DU":"OUTBD DU",V(x,.255f,33.874f),.011f,Ink777);
                Keycap388(V(x-.12f,.255f,33.873f),.057f,.031f,"BRT -",Command.Mode777,8+i*2);
                Keycap388(V(x+.12f,.255f,33.873f),.057f,.031f,"BRT +",Command.Mode777,9+i*2);
            }
        }
        Legend(short777?"777-200ER":"777-300ER",V(0,.259f,33.907f),.019f,Ink777);
        CastPanel(0x353639,V(.308f,.520f,33.845f),V(.072f,.259f,.035f),Quaternion.identity,.008f);
        for(int k=0;k<3;k++)
            Keycap388(V(.308f,.609f-k*.062f,33.825f),.057f,.043f,
                k==0?"STAT":k==1?"CAB":"NAV",k==0?Command.Panel:k==1?Command.Lights:Command.Navigation,0);
    }

    const float CduTilt777=72;
    static Vector3 CduOrigin777(int side)=>V(side*.261f,.327f,33.516f);
    void Pedestal777()
    {
        CastPanel(Console77w,V(0,-.107f,32.974f),V(.719f,.725f,1.695f),Quaternion.identity,.048f);
        CastPanel(0x544c46,V(0,.261f,33.087f),V(.658f,.039f,.347f),Quaternion.identity,.009f);
        for(int side=-1;side<=1;side+=2){
            int seat=side<0?0:1,n=seat*128;
            var q=Quaternion.Euler(CduTilt777,0,0);
            var origin=CduOrigin777(side);
            Vector3 P(float x,float y,float d)=>origin+q*V(x,y,-d);
            CastPanel(Bezel777,origin,V(.215f,.409f,.046f),q,.010f);
            CastPanel(0x171919,P(0,.104f,.025f),V(.165f,.158f,.010f),q,.008f);
            for(int j=-1;j<=1;j+=2)
            for(int k=-1;k<=1;k+=2)Fastener(P(j*.094f,k*.190f,.0236f),.005f,CduTilt777);
            for(int k=0;k<12;k++)
                Keycap388(P(k<6?-.093f:.093f,.163f-(k%6)*.024f,.025f),.018f,.015f,"-",
                    Command.Line777,k+12*seat,CduTilt777);
            void Key(float x,float y,float width,string label,int id,int colour=0x413b34)=>
                Keycap388(P(x,y,.025f),width,.020f,label,Command.Key777,n+id,CduTilt777,-1,colour);
            for(int k=0;k<5;k++)Key((k-2)*.039f,.005f,.034f,Cdu777[k],40+k);
            for(int i=0;i<26;i++)
                Key(.002f+(i%5)*.022f,-.025f-.028f*(i/5),.018f,((char)('A'+i)).ToString(),i);
            Key(.048f,-.165f,.041f,"CLR",37);
            Key(.086f,-.165f,.027f,".",36);
            Key(-.069f,-.027f,.043f,"NEXT",39);
            Keycap388(P(-.026f,-.027f,.025f),.032f,.020f,"EXEC",Command.Key777,n+38,CduTilt777,6+seat);
            for(int j=0;j<12;j++){
                int id=j==9?36:j==10?26:j==11?37:j+27;
                var p=P(-.084f+j%3*.027f,-.067f-(j/3)*.030f,.025f);
                var axis=q*Vector3.back;
                Rod(0x252420,p,p+axis*.005f,.0125f,20);
                Rod(0x605852,p+axis*.005f,p+axis*.010f,.011f,20);
                string title=j<9?(j+1).ToString():j==9?".":j==10?"0":"CLR";
                Legend(title,p+axis*.0106f,j==11?.006f:.010f,Ink777,CduTilt777);
                Hot(Command.Key777,title,p+axis*.010f,V(.024f,.015f,.024f),null,n+id);
            }
            for(int k=-1;k<=1;k+=2){
                var foot=V(side*.234f+k*.073f,.265f,33.302f);
                Rod(0x393532,foot,foot+V(0,.043f,.034f),.012f,12);
            }
            CastPanel(0x5a5145,V(side*.254f,.281f,33.283f),V(.179f,.055f,.070f),Quaternion.identity,.021f);
            Box(0x181a1c,V(side*.069f,.282f,33.106f),V(.029f,.008f,.229f));
            for(int k=0;k<=8;k++)Box(Ink777,V(side*.108f,.282f,33.016f+k*.024f),V(k%2==0?.029f:.015f,.002f,.002f));
            CastPanel(Bezel777,V(side*.176f,.266f,32.613f),V(.317f,.026f,.471f),Quaternion.identity,.012f);
            Keycap388(V(side*.102f,.286f,32.897f),.094f,.047f,side<0?"FUEL L":"FUEL R",
                side<0?Command.Fuel757L:Command.Fuel757R,0,90,-1,0x653229);
            var radio=V(side*.18f,.281f,32.732f);
            CastPanel(Bakelite,radio+V(0,0,.063f),V(.288f,.012f,.058f),Quaternion.identity,.005f);
            for(int i=0;i<12;i++)
                Keycap388(radio+V((i%3-1)*.039f,.002f,.009f-.034f*(i/3)),.034f,.026f,
                    i<9?(i+1).ToString():i==9?"CLR":i==10?"0":"XFR",Command.Key777,n+64+i,90);
            for(int k=-1;k<=1;k+=2){
                Keycap388(radio+V(k*.113f,.003f,-.013f),.057f,.047f,k<0?"VHF -":"VHF +",
                    k<0?Command.RadioDown:Command.RadioUp,0,90);
                Keycap388(radio+V(k*.113f,.003f,-.081f),.057f,.042f,k<0?"CALL":"INFO",
                    k<0?Command.Send:Command.Panel,0,90);
            }
            for(int j=0;j<3;j++)
            for(int k=-3;k<=3;k++){
                var p=radio+V(k*.039f,0,-.167f-j*.052f);
                Box(0x252625,p,V(.036f,.006f,.044f));
                Rod(0x6a6257,p+Vector3.up*.003f,p+Vector3.up*.017f,.012f,16);
                Rod(0xc3bead,p+Vector3.up*.017f,p+Vector3.up*.020f,.009f,16);
                Box(0x3f3e3a,p+V(0,.021f,.004f),V(.002f,.001f,.009f));
            }
        }
        Keycap388(V(0,.285f,32.895f),.071f,.046f,"PARK",Command.Brake,0,90);
        Keycap388(V(0,.263f,32.291f),.110f,.052f,"ENG START",Command.Engine,0,90);
    }

    void ScreenMap777(Action<Vector3,float,float,int,int,int,int,float> screen)
    {
        for(int i=0;i<4;i++)
            screen(V(Wheels777[i],.942f,McpFace777-.0074f),.117f,.033f,700+i*116,271,111,28,0);
        for(int i=0;i<2;i++){
            int side=i==0?-1:1;
            screen(CduOrigin777(side)+Quaternion.Euler(CduTilt777,0,0)*V(0,.104f,-.0306f),
                .156f,.148f,i*344,307,336,234,CduTilt777);
            screen(V(.18f*side,.2877f,32.795f),.277f,.049f,705+i*265,329,257,64,90);
        }
        foreach(var lamp in lenses388)
            screen(lamp.p,lamp.w,lamp.h,700+lamp.id%12*20,405+lamp.id/12*12,17,7,lamp.tilt);
    }

    void Displays777(int kt,int feet,int radio,bool ap,int speed,int heading,int altitude)
    {
        var box=station777;
        Fill(0,302,W,242,Cb);
        Fill(700,265,464,36,Cb);
        void Indicator(int n,bool value,int color=Cg)=>Fill(700+n%12*20,405+n/12*12,17,7,value||supply777.On(TwinServices777.Test)?color:0x191914);
        var state=supply777;
        for(int i=0;i<27;i++){
            bool on=state.On(i);
            if(i==1)on&=state.Ground;
            if(i==2||i==3)on=(state.Generators&(1<<(i-2)))!=0;
            if(i==7)on&=state.Ready;
            Indicator(8+i,on,i==6&&!state.Ready?Ca:Cg);
        }
        for(int k=1;k<=4;k++)Indicator(34+k,box.SystemPage==k);
        for(int k=0;k<9;k++){
            bool groundOnly=k==5||k==6;
            Indicator(40+k,state.Light[k]&&(!groundOnly||state.Ground&&indicatedGear>.98f));
        }
        int warnings=(caution=="STALL"?1:0)|(indicatedDoor>.01f?2:0)|(Power757Cutoff<<2)|(caution=="GEAR"?16:0)|(state.Bus!=3?32:0)|(state.Cabin>=10000?64:0);
        box.Accepted&=warnings;box.Alerts=warnings;
        Indicator(4,(warnings&~box.Accepted&65)!=0,0xff3424);
        Indicator(5,(warnings&~box.Accepted&~65)!=0,Ca);
        Indicator(2,box.AutoThrust);Indicator(3,ap);
        for(int i=0;i<4;i++){
            string value=i==0?speed.ToString("000"):i==1?heading.ToString("000"):
                i==2?(box.Rate>0?box.Rate.ToString("0000"):"----"):altitude.ToString("00000");
            Word(755+i*116-8*value.Length,275,value,Cw,4);
        }
        Fill(320,0,160,200,Cb);
        Word(337,178,"FLIGHT CONTROLS",Cw,2);
        Word(327,151,"GEAR",Cw,2);
        Word(402,151,indicatedGear>.99f?"DOWN":indicatedGear<.01f?"UP":"TRANS",Cg,2);
        Word(327,125,"FLAPS",Cw,2);
        Word(402,125,Boeing777.Flaps[Mathf.Clamp(Mathf.RoundToInt(indicatedFlaps*6),0,6)].ToString(),Cg,2);
        Word(327,98,"SPEED BRK",Cw,2);
        Fill(330,79,135,4,0x373d45);Fill(330,79,Mathf.RoundToInt(135*indicatedSpoilers),4,Cg);
        Word(327,49,"BRK",Cw,2);Word(402,49,parked?"SET":"OFF",parked?Ca:Cg,2);
        Word(328,19,EntryOpen77w?"DOORS OPEN":"DOORS CLOSED",EntryOpen77w?Ca:Cg,2);
        for(int i=0;i<2;i++){
            int x=i*344,y=i*960,r=705+i*265;
            var s=box.Pilot[i];
            bool fd=box.Fd[i];
            Indicator(i,fd);Indicator(6+i,s.Input.Length!=0,Ca);
            Fill(y+99,215,220,25,Cb);
            Word(y+104,219,(ap?box.AutoThrust?"SPD CMD":"MAN CMD":"MANUAL")+(fd?" FD":""),Cg,2);
            if(fd&&(ap||telemetry789.ManualCue)){
                float dx=Mathf.Clamp((telemetry789.TargetBank-telemetry789.Bank)*1.3f,-61,61);
                float path=Mathf.Atan2(telemetry789.Climb/196.85f,Mathf.Max(.5f,telemetry789.GroundSpeed/1.943844f))*Mathf.Rad2Deg;
                float dz=Mathf.Clamp((telemetry789.TargetPath-path)*2.8f,-50,50);
                Trace(y+160+dx,107,y+160+dx,157,Cm);
                Trace(y+130,136+dz,y+190,136+dz,Cm);
            }
            Word(x+126,520,Cdu777[s.Page],Cw,3);
            for(int k=0;k<3;k++){
                int row=491-38*k;
                bool route=s.Page==0||s.Page==1,mcp=s.Page==4;
                string name=route?Init333[k]:mcp?Targets333[k]:s.Page==2?k==0?"GS KT":k==1?"ALT FT":"V/S FPM":
                    k==0?"TRUE HDG":k==1?"QNH":"NM";
                string val=route?box.Route[k]:mcp?(k==0?speed:k==1?heading:altitude).ToString():
                    s.Page==2?(k==0?kt:k==1?feet:Mathf.RoundToInt(telemetry789.Climb)).ToString():
                    (k==0?Mathf.RoundToInt(telemetry789.Heading):k==1?controls789[i].Pressure:ranges789[controls789[i].Range]).ToString();
                Word(x+6,row,((mcp||s.Page==0)&&s.Field==k?"- ":"  ")+name,Cw,2);
                Word(x+102,row,val==""?"----":val,mcp||s.Page==0?Cc:Cg,2);
            }
            for(int k=0;k<5;k++)Word(x+272,491-38*k,Cdu777[k],Cw,2);
            Word(x+6,377,"-PREV",Cw,2);Word(x+6,339,"-NEXT",Cw,2);
            Word(x+6,316,"-EXEC",Cw,2);Word(x+272,316,"CLR-",Cw,2);
            Word(x+81,316,s.Error.Length>0?s.Error:s.Input,s.Error.Length>0?Ca:Cc,2);
            Word(r+5,376,"ACTIVE           STBY",Cw,2);
            Word(r+7,345,(radio/1000f).ToString("F3",System.Globalization.CultureInfo.InvariantCulture),Ca,3);
            Word(r+146,345,s.Radio==""?"------":s.Radio,Cc,3);
            if(!state.StationPower(i)){
                Fill(i==0?640:1280,0,320,240,Cb);
                Fill(x,307,336,234,Cb);
                Fill(r,329,257,64,Cb);
                if(i!=0||!state.Essential)Fill(y,0,320,240,Cb);
            }
            if(box.Level[i]!=10)for(int k=0;k<240;k++){
                Dim777(y,k,box.Level[i]);Dim777(i==0?640:1280,k,box.Level[i]);
            }
        }
        Eicas777(state);
    }

    void Dim777(int x,int row,int level)
    {
        for(int j=0;j<320;j++){
            int at=row*W+x+j;
            var c=ink[at];
            ink[at]=new Color32((byte)(c.r*level/10),(byte)(c.g*level/10),(byte)(c.b*level/10),255);
        }
    }
}
