using System;
using System.Collections.Generic;
using UnityEngine;

internal sealed partial class Jet
{
    struct Annunciator388
    {
        internal Vector3 p;
        internal float w,h,tilt;
        internal int id;
    }
    readonly List<Annunciator388> lenses388=new List<Annunciator388>();
    void Lamp388(Vector3 p,float w,float h,float tilt,int id)
    {
        lenses388.Add(new Annunciator388{p=p,w=w,h=h,tilt=tilt,id=id});
    }
    void Keycap388(Vector3 p,float w,float h,string text,Command command,int channel,float tilt=0,int lamp=-1,int paint=Key388)
    {
        var q=Quaternion.Euler(tilt,0,0);
        // Thin flanged bezel and separate cap. Use a single baked mesh and sample
        // only the live indicator strips from the shared display texture.
        Box(Seal388,p,V(w+.004f,h+.004f,.006f),q);
        CastPanel(paint,p+q*V(0,0,-.005f),V(w,h,.011f),q,.0021f);
        float size=Mathf.Min(.0125f,h*.42f,w*1.02f/Mathf.Max(1,text.Length));
        Legend(text,p+q*V(0,lamp<0?0:-h*.119f,-.0109f),size,Ink388,tilt);
        if(lamp>=0)Lamp388(p+q*V(0,h*.27f,-.0112f),w*.75f,h*.16f,tilt,lamp);
        var a=q*V(0,h,0);var b=q*V(0,0,.009f);
        Hot(command,text,p+q*V(0,0,-.011f),V(w+.001f,Mathf.Abs(a.y)+Mathf.Abs(b.y),
            Mathf.Abs(a.z)+Mathf.Abs(b.z)),null,channel);
    }

    static readonly float[] fcuX388={-.314f,-.159f,.156f,.315f};
    void Encoder388(Vector3 p,float radius,string name,Command cmd,int channel)
    {
        var step=Vector3.back;
        Rod(Seal388,p,p+step*.009f,radius*1.25f,24);
        Rod(Steel,p+step*.009f,p+step*.018f,radius*1.06f,20);
        Rod(0xc0c2b7,p+step*.018f,p+step*.044f,radius,20);
        Rod(0xabaea7,p+step*.044f,p+step*.047f,radius*.88f,20);
        for(int i=0;i<14;i++){
            var u=V(Mathf.Sin(i*Tau/14),Mathf.Cos(i*Tau/14),0);
            Rod(0x94988f,p+u*radius+step*.020f,p+u*radius+step*.042f,.0014f,5);
        }
        Box(Glare388,p+step*.048f+Vector3.up*radius*.5f,V(.0035f,radius*.74f,.0012f));
        Hot(cmd,name,p+step*.031f,V(radius*2.55f,radius*2.55f,.041f),null,channel);
    }
    void Glareshield388()
    {
        // Raised centre FCU flanked by sloped shoulders, twin master warning
        // packs and padded black outboard shelves.
        const float raised=.062f;
        Vector3 G(float x,float y,float d)=>X388(x,y+raised,d);
        float Crown(float x)=>1.036f-.097f*Mathf.SmoothStep(0,1,Mathf.InverseLerp(.88f,1.15f,Mathf.Abs(x)));
        Grid(Glare388,95,11,(u,v)=>{
            float x=(u-.5f)*3.12f;
            return G(x,Mathf.Lerp(Crown(x),.86f,v),Mathf.Lerp(3.61f,2.67f+.31f*x*x,v));
        },true);
        for(int k=0;k<60;k++){
            float a=(k-30)*.052f,b=a+.052f;
            Rod(Seal388,G(a,Crown(a),3.609f),G(b,Crown(b),3.609f),.021f,10);
        }
        CastPanel(Glare388,G(0,.928f,3.517f),V(2.191f,.157f,.184f),Quaternion.identity,.022f);
        CastPanel(Panel388,G(0,.946f,3.613f),V(.821f,.148f,.026f),Quaternion.identity,.008f);
        CastPanel(Seal388,G(0,.853f,3.580f),V(2.061f,.031f,.107f),Quaternion.identity,.014f);
        for(int i=0;i<4;i++){
            float x=fcuX388[i];
            var p=G(x,.920f,3.629f);
            string label=new[]{"SPD","HDG","ALT","V/S"}[i];
            CastPanel(Guard,p+V(0,.056f,0),V(.141f,.043f,.013f),Quaternion.identity,.005f);
            Legend(label,p+V(0,.087f,-.004f),.012f,Ink388);
            Encoder388(p,.023f,label,i==0?Command.Speed:i==1?Command.Heading:i==2?Command.Altitude:Command.Rotary388,7);
        }
        foreach(int side in new[]{-1,1}){
            int k=side<0?0:1;
            Keycap388(G(.035f*side,.967f,3.629f),.051f,.042f,"AP"+(k+1),Command.Mode388,k,0,k);
            var efis=G(side*.641f,.947f,3.613f);
            CastPanel(Panel388,efis,V(.450f,.148f,.026f),Quaternion.identity,.008f);
            float baro=side*.81f;
            Legend("QNH",G(baro,1.006f,3.629f),.009f,Ink388);
            Encoder388(G(baro,.92f,3.628f),.021f,"QNH hPa",Command.Rotary388,k);
            Encoder388(G(side*.664f,.92f,3.628f),.021f,"ND mode",Command.Rotary388,k+2);
            Encoder388(G(side*.544f,.92f,3.628f),.021f,"Range",Command.Rotary388,k+16);
            Keycap388(G(side*.458f,.982f,3.629f),.055f,.039f,"FD",Command.Panel388,k,0,4+k);
            Keycap388(G(side*.458f,.913f,3.629f),.055f,.039f,"STD",Command.Panel388,k+2,0,6+k);
            for(int j=0;j<4;j++){
                float x=.523f+j*.063f;
                string label=new[]{"ROSE","ARC","PLAN","VSD"}[j];
                Keycap388(G(side*x,1.002f,3.629f),.049f,.022f,label,Command.Panel388,20+k*4+j,0,30+k*4+j);
            }
            for(int j=0;j<4;j++)
                Fastener(G(side*(j<2?.405f:.861f),j%2==0?.883f:1.01f,3.628f),.0036f);
            var wing=G(side*.954f,.941f,3.605f);
            CastPanel(DeckCasting388,wing,V(.166f,.147f,.054f),Quaternion.identity,.01f);
            Keycap388(wing+V(-side*.035f,.028f,-.031f),.069f,.042f,"WARN",Command.MasterAcknowledge388,0,0,8,0x753636);
            Keycap388(wing+V(-side*.035f,-.028f,-.031f),.069f,.041f,"CAUT",Command.MasterAcknowledge388,1,0,9,0x78512e);
            Keycap388(wing+V(side*.042f,-.022f,-.031f),.055f,.034f,"CHRONO",Command.Panel388,4+k,0,10+k);
            var cheek=G(side*1.284f,.891f,3.538f);
            CastPanel(Glare388,cheek,V(.506f,.104f,.160f),Quaternion.identity,.025f);
            CastPanel(DeckCasting388,cheek+V(0,0,-.076f),V(.409f,.076f,.018f),Quaternion.identity,.007f);
            Legend(side<0?"A380-841":"TRENT 970",cheek+V(0,0,-.088f),.018f,Ink388);
            Keycap388(cheek+V(side*.146f,0,-.089f),.066f,.039f,"GUIDE",Command.Guide,0);
        }
        Keycap388(G(0,.911f,3.629f),.072f,.040f,"A/THR",Command.Mode388,2,0,2);
        Keycap388(G(.236f,.916f,3.629f),.050f,.028f,"LVL",Command.Mode388,4);
        Keycap388(G(-.236f,.916f,3.629f),.054f,.028f,"DISC",Command.Disconnect,0);
    }

    void Console388()
    {
        CastPanel(DeckCasting388,X388(0,-.102f,4.621f),V(.983f,.452f,2.077f),Quaternion.identity,.035f);
        for(int side=-1;side<=1;side+=2){
            var edge=X388(side*.478f,.125f,4.695f);
            CastPanel(Edge388,edge,V(.034f,.046f,1.788f),Quaternion.identity,.012f);
            Box(Trim,edge+V(-side*.014f,.023f,0),V(.004f,.003f,1.753f));
            Keyboard388(side);
            var panel=X388(side*.322f,.133f,4.567f);
            CastPanel(Panel388,panel,V(.284f,.028f,.362f),Quaternion.identity,.011f);
            for(int j=0;j<3;j++)Keycap388(panel+V((j-1)*.081f,.017f,.153f),.069f,.028f,
                j==0?"COM -":j==1?"CALL":"COM +",j==0?Command.RadioDown:j==1?Command.Send:Command.RadioUp,0,90);
            Box(Guard,panel+V(0,.017f,.081f),V(.251f,.010f,.091f));
            for(int i=0;i<4;i++)for(int j=0;j<3;j++){
                float dx=(j-1)*.043f;
                Keycap388(panel+V(dx,.017f,.006f-i*.042f),.033f,.03f,i<3?(i*3+j+1).ToString():
                    j==0?"CLR":j==1?"0":"XFR",Command.Key388,(side<0?0:128)+64+i*3+j,90);
            }
            for(int i=-1;i<=1;i+=2)
            for(int j=0;j<3;j++){
                var p=panel+V(i*.104f,.016f,-.015f-j*.060f);
                Rod(Guard,p,p+V(0,.019f,0),.022f,14);
                Rod(0x939899,p+V(0,.019f,0),p+V(0,.035f,0),.015f,12);
            }
            var slot=X388(side*.303f,.144f,4.986f);
            CastPanel(Panel388,slot,V(.301f,.036f,.43f),Quaternion.identity,.014f);
            Box(Guard,slot+V(0,.022f,0),V(.035f,.011f,.340f));
            for(int k=0;k<5;k++){
                var p=slot+V(-side*.056f,.021f,.143f-.071f*k);
                Box(Ink388,p,V(.036f,.002f,.003f));
                Legend(side>0?Airbus380.Positions[k]:k==0?"RET":k==4?"FULL":"-",p+V(-side*.039f,0,0),.013f,Ink388,90);
            }
            if(side>0)Keycap388(slot+V(.092f,.023f,.122f),.070f,.048f,"FLAP UP",Command.FlapUp,0,90);
            Legend(side>0?"FLAPS":"SPEED BRAKE",slot+V(0,.023f,.19f),.014f,Ink388,90);
        }
        CastPanel(Panel388,X388(0,.136f,4.16f),V(.335f,.042f,.458f),Quaternion.identity,.015f);
        for(int i=0;i<4;i++){
            var p=X388((i-1.5f)*.067f,.158f,4.16f);
            Box(Seal388,p,V(.049f,.008f,.312f));
            for(int j=0;j<5;j++)Box(Ink388,p+V(.031f,.002f,.119f-j*.060f),V(.010f,.004f,.003f));
            Legend("ENG "+(i+1),X388((i-1.5f)*.081f,.157f,4.45f),.011f,Ink388,90);
            Box(Edge388,X388((i-1.5f)*.081f,.154f,4.536f),V(.058f,.023f,.12f));
            Legend("OFF",X388((i-1.5f)*.081f,.158f,4.612f),.010f,Ink388,90);
        }
        CastPanel(Panel388,X388(0,.135f,4.536f),V(.341f,.037f,.212f),Quaternion.identity,.012f);
        var ec=X388(0,.136f,4.799f);
        CastPanel(Panel388,ec,V(.334f,.033f,.279f),Quaternion.identity,.013f);
        for(int i=0;i<DeckSystems388.PageNames.Length;i++){
            var key=ec+V((i%5-2)*.063f,.019f,.074f-i/5*.054f);
            Keycap388(key,.055f,.043f,DeckSystems388.PageNames[i],Command.Page388,i,90,40+i);
        }
        Legend("ECAM",ec+V(0,.019f,.12f),.013f,Ink388,90);
        Keycap388(ec+V(-.09f,.018f,-.095f),.10f,.049f,"T.O CONFIG",Command.Panel388,8,90,14);
        Keycap388(ec+V(.011f,.018f,-.095f),.061f,.049f,"C/L",Command.Panel388,9,90,15);
        Keycap388(ec+V(.103f,.018f,-.095f),.082f,.049f,"CLR",Command.Panel388,12,90);
        Keycap388(X388(0,.148f,5.072f),.13f,.087f,"PARK BRK",Command.Brake,0,90,12,0x544c48);
        Keycap388(X388(0,.148f,5.214f),.109f,.063f,"ENG RUN",Command.Engine,0,90,13);
        for(int side=-1;side<=1;side+=2){
            var box=X388(side*.301f,.145f,5.408f);
            CastPanel(Panel388,box,V(.26f,.042f,.300f),Quaternion.identity,.016f);
            Legend("AUDIO",box+V(0,.024f,.122f),.015f,Ink388,90);
            for(int i=-1;i<=1;i++)for(int j=-1;j<=1;j++){
                var pt=box+V(i*.078f,.021f,j*.072f);
                Rod(Guard,pt,pt+V(0,.012f,0),.024f);
                Rod(Key388,pt+V(0,.012f,0),pt+V(0,.037f,0),.018f);
                Box(Knob,pt+V(0,.037f,.008f),V(.003f,.002f,.014f));
            }
        }
    }

    void Keyboard388(int side)
    {
        var p=X388(side*.321f,.136f,4.111f);
        int key=side<0?0:128;
        CastPanel(Panel388,p,V(.293f,.041f,.519f),Quaternion.identity,.016f);
        for(int i=0;i<5;i++)
            Keycap388(p+V((i-2)*.055f,.024f,.222f),.049f,.024f,DeckSystems388.Shortcuts[i],Command.Key388,key+40+i,90);
        for(int j=0;j<3;j++){
            string row=DeckSystems388.Rows[j];
            for(int i=0;i<row.Length;i++)
                Keycap388(p+V((i-(row.Length-1)*.5f)*.027f,.024f,.181f-j*.036f),.021f,.026f,
                    row[i].ToString(),Command.Key388,key+row[i]-'A',90);
        }
        for(int j=0;j<4;j++)for(int i=0;i<3;i++){
            int n=j*3+i;
            string label=n<9?(n+1).ToString():n==9?".":n==10?"0":"CLR";
            Keycap388(p+V(-side*.092f+(i-1)*.030f,.024f,.061f-j*.039f),.024f,.028f,label,
                Command.Key388,key+(n<9?27+n:n==9?36:n==10?26:37),90);
        }
        Keycap388(p+V(-side*.091f,.024f,-.101f),.079f,.035f,"ENT",Command.Key388,key+38,90);
        Keycap388(p+V(-side*.092f,.024f,-.153f),.079f,.035f,"NEXT",Command.Key388,key+39,90);
        var wrist=p+V(side*.041f,.038f,-.122f);
        CastPanel(Edge388,wrist,V(.163f,.056f,.219f),Quaternion.identity,.025f);
        Ball(0x7b8997,wrist+V(0,.026f,-.014f),V(.083f,.050f,.105f),24);
        Ball(Bakelite,wrist+V(0,.041f,.113f),V(.035f,.031f,.033f),16);
        Hot(Command.Rotary388,"MFD field",wrist+V(0,.057f,.113f),V(.079f,.045f,.073f),null,side<0?18:19);
        for(int j=-1;j<=1;j+=2)Keycap388(wrist+V(j*.062f,.031f,.14f),.033f,.040f,j<0?"SEL":"CLR",Command.Key388,key+(j<0?38:37),90);
    }
}
