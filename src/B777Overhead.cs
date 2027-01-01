using UnityEngine;

internal sealed partial class Jet
{
    internal TwinServices777 supply777;
    Vector3 compass777;
    void Post777(Vector3 low,Vector3 top)
    {
        var a=low+V(0,0,-.094f);
        var b=top+V(0,0,-.094f);
        var rot=Quaternion.LookRotation(Vector3.Cross(Vector3.right,b-a),b-a);
        float h=(b-a).magnitude;
        CastPanel(Panel77w,(a+b)*.5f,V(.124f,h,.034f),rot,.013f);
        for(int i=-1;i<=1;i+=2)
            Rod(Shroud77w,a+V(i*.065f,0,0),b+V(i*.065f,0,0),.009f,18);
        var card=Vector3.Lerp(a,b,.754f)+rot*V(0,0,-.018f);
        Box(0x22252a,card,V(.082f,.095f,.002f),rot);
        for(int i=0;i<9;i++)
            Box(0xaaa99d,card+rot*V(0,.039f-i*.0097f,-.0014f),V(.074f,.001f,.0006f),rot);
        for(int i=-2;i<=2;i++)
            Box(0xaaa99d,card+rot*V(i*.017f,0,-.0014f),V(.001f,.077f,.0006f),rot);
        var p=b+V(0,.014f,-.079f);
        CastPanel(Bezel777,p,V(.200f,.157f,.169f),Quaternion.identity,.031f);
        Rod(0x13161b,p+V(0,0,-.080f),p+V(0,0,-.115f),.063f,42);
        Rod(0x776c57,p+V(0,0,-.115f),p+V(0,0,-.119f),.055f,42);
        Rod(0x131518,p+V(0,0,-.119f),p+V(0,0,-.123f),.052f,42);
        compass777=p+V(0,0,-.1236f);
        for(int i=-1;i<=1;i+=2)
        for(int j=-1;j<=1;j+=2)
            Fastener(p+V(i*.075f,j*.048f,-.086f),.0058f);
    }

    static readonly int[] rotaries777={6,14,15,16,26,22,23,24};
    Transform[] selectors777;
    void MoveOverhead777()
    {
        if(selectors777==null||supply777==null)return;
        var q=Quaternion.Euler(-79,0,0);
        for(int i=0;i<selectors777.Length;i++){
            int id=i-rotaries777.Length;
            if(!selectors777[i])continue;
            if(id<0)selectors777[i].localRotation=Quaternion.AngleAxis(supply777.On(rotaries777[i])?-43:43,q*Vector3.forward);
            else selectors777[i].localRotation=Quaternion.Euler(supply777.Light[id==0?0:id+4]?23:-23,0,0);
        }
    }
    void Overhead777(Transform deck)
    {
        if(supply777==null)supply777=new TwinServices777();
        selectors777=new Transform[rotaries777.Length+4];
        var axes=new Vector3[selectors777.Length];
        const float tilt=-79;
        var q=Quaternion.Euler(tilt,0,0);
        var origin=V(0,1.675f,33.234f);
        var n=q*Vector3.back;
        const int ink=0xd0cf98;
        Vector3 P(float x,float y,float depth=0)=>origin+q*V(x,y,-depth);
        void Label(float x,float y,string t,float size=.009f)=>Legend(t,P(x,y,.0188f),size,ink,tilt);
        void Stripe(float x,float y,float w,float h=.0015f)=>Box(ink,P(x,y,.0184f),V(w,h,.0006f),q);
        void Panel(float x,float y,float w,float h,string name)
        {
            CastPanel(Bezel777,P(x,y,.005f),V(w,h,.026f),q,.006f);
            Label(x,y+h*.5f-.016f,name,.011f);
            for(int i=-1;i<=1;i+=2)
            for(int j=-1;j<=1;j+=2)
                Fastener(P(x+i*(w*.5f-.010f),y+j*(h*.5f-.010f),.0185f),.005f,tilt);
        }
        void Button(float x,float y,string t,int index,float width=.068f)=>
            Keycap388(P(x,y,.022f),width,.036f,t,Command.Service777,index,tilt,8+index,0x292827);
        void Knob(float x,float y,string text,int id)
        {
            var p=P(x,y,.019f);
            Label(x,y+.040f,text,.0085f);
            for(int i=-1;i<=1;i++){
                var v=q*V(Mathf.Sin(i*.84f),Mathf.Cos(i*.84f),0);
                Rod(ink,p+v*.024f,p+v*.030f,.0008f,7);
            }
            Rod(0x282727,p,p+n*.008f,.022f,22);
            Rod(0xb3a88d,p+n*.008f,p+n*.033f,.018f,22);
            axes[System.Array.IndexOf(rotaries777,id)]=p+n*.033f;
            Lamp388(p+q*V(0,-.036f,-.001f),.027f,.004f,tilt,id+8);
            Hot(Command.Service777,text,p+n*.023f,V(.049f,.051f,.048f),null,id);
        }
        void Light(float x,float y,string title,int index)
        {
            var p=P(x,y,.020f);
            Label(x,y+.031f,title,.008f);
            Rod(0x252524,p,p+n*.007f,.016f,18);
            Rod(Steel,p+n*.007f,p+n*.011f,.013f,18);
            Rod(0x141519,p+n*.011f,p+n*.013f,.009f,18);
            axes[rotaries777.Length+(index==0?0:index-4)]=p+n*.011f;
            Lamp388(p+q*V(0,-.023f,-.001f),.027f,.005f,tilt,40+index);
            Hot(Command.Service777,title,p+n*.028f,V(.046f,.052f,.044f),null,32+index);
        }

        CastPanel(Shroud77w,P(0,0,-.062f),V(.960f,1.392f,.126f),q,.033f);
        for(int side=-1;side<=1;side+=2){
            float x=side*.375f;
            Panel(x,.337f,.172f,.641f,"C/B");
            for(int row=0;row<10;row++){
                float y=.581f-.057f*row;
                Stripe(x,y+.024f,.143f);
                for(int i=0;i<4;i++){
                    var p=P(x+(i-1.5f)*.035f,y,.019f);
                    Rod(0x292421,p,p+n*.009f,.0145f,16);
                    Rod(row==0&&i==1?0x6d2a21:0x16161a,p+n*.009f,p+n*.024f,.0114f,16);
                    Legend((row*4+i+1).ToString("00"),p+n*.0243f,.0065f,Ink777,tilt);
                }
            }
            Panel(x,-.129f,.172f,.278f,"AUDIO");
            for(int j=-1;j<=1;j+=2){
                var p=P(x,-.136f+.057f*j,.019f);
                Rod(0x272623,p,p+n*.005f,.048f,26);
                for(int i=-4;i<=4;i++)
                    Box(0x554f46,p+n*.006f+q*V(0,i*.008f,0),V(.078f-.008f*Mathf.Abs(i),.003f,.001f),q);
            }
            Panel(x,-.474f,.172f,.386f,side<0?"CAPT":"F/O");
            Keycap388(P(x,-.388f,.021f),.098f,.042f,"BRT +",Command.Mode777,side<0?9:11,tilt);
            Keycap388(P(x,-.456f,.021f),.098f,.042f,"BRT -",Command.Mode777,side<0?8:10,tilt);
            Keycap388(P(x,-.544f,.021f),.094f,.040f,side<0?"GUIDE":"STATUS",side<0?Command.Guide:Command.Panel,0,tilt);
            Keycap388(P(x,-.611f,.021f),.094f,.040f,side<0?"VHF -":"VHF +",side<0?Command.RadioDown:Command.RadioUp,0,tilt);
        }

        Panel(0,.531f,.562f,.255f,"ELECTRICAL");
        Button(-.214f,.575f,"BAT",0);
        Button(-.114f,.575f,"EXT",1);
        Knob(.010f,.557f,"APU",6);Button(.164f,.575f,"APU GEN",7,.097f);
        Stripe(0,.503f,.489f);
        Button(-.211f,.453f,"GEN L",2);Button(.211f,.453f,"GEN R",3);
        Button(-.071f,.453f,"TIE L",4);Button(.071f,.453f,"TIE R",5);
        Panel(0,.286f,.562f,.217f,"AIR");
        Button(-.179f,.306f,"PACK L",20,.088f);Button(.179f,.306f,"PACK R",21,.088f);
        Stripe(0,.271f,.443f);
        Button(-.179f,.218f,"BLEED L",17,.088f);Button(.179f,.218f,"BLEED R",18,.088f);
        Button(0,.218f,"APU AIR",19,.086f);

        Panel(-.143f,.010f,.275f,.311f,"HYDRAULIC");
        Button(-.143f,.092f,"HYD PAGE",28,.102f);
        Stripe(-.143f,.049f,.233f);
        Knob(-.228f,-.038f,"LEFT",14);Knob(-.143f,-.038f,"CTR",15);Knob(-.058f,-.038f,"RIGHT",16);
        Panel(.143f,.010f,.275f,.311f,"FUEL");
        for(int i=0;i<2;i++){
            float x=.046f+i*.194f;
            Label(x,.102f,i==0?"L MAIN":"R MAIN");
            Button(x,.055f,"FWD",8+2*i,.055f);
            Button(x,-.018f,"AFT",9+2*i,.055f);
            Stripe(x,.018f,.0016f,.029f);
        }
        Label(.143f,.107f,"XFEED");
        Button(.143f,.055f,"FWD",12,.057f);Button(.143f,-.018f,"AFT",13,.057f);
        Stripe(.143f,.018f,.196f);
        Button(.143f,-.096f,"FUEL PAGE",29,.118f);

        Panel(-.143f,-.240f,.275f,.173f,"SIGNS");
        Knob(-.209f,-.260f,"BELTS",26);
        Button(-.094f,-.243f,"CABIN",40,.088f);
        Panel(.143f,-.240f,.275f,.173f,"ANTI-ICE");
        Knob(.058f,-.262f,"WING",22);Knob(.143f,-.262f,"L ENG",23);Knob(.228f,-.262f,"R ENG",24);
        Panel(-.143f,-.500f,.275f,.327f,"LIGHTING");
        Button(-.203f,-.411f,"ELEC",27);Button(-.090f,-.411f,"AIR",30);
        Stripe(-.142f,-.476f,.224f);
        Button(-.208f,-.547f,"TEST",25);
        Light(-.094f,-.574f,"LANDING",0);
        Panel(.143f,-.500f,.275f,.327f,"EXTERIOR");
        for(int i=0;i<4;i++)
            Button(.044f+i*.066f,-.421f,i==0?"BCN":i==1?"NAV":i==2?"LOGO":"WING",33+i,.055f);
        Stripe(.143f,-.482f,.235f);
        Light(.061f,-.574f,"TURNOFF",5);Light(.143f,-.574f,"TAXI",6);Light(.226f,-.574f,"STROBE",7);
        for(int i=0;i<axes.Length;i++){
            var p=axes[i];
            selectors777[i]=Begin("777 overhead selector "+i,deck,p);
            if(i<rotaries777.Length){
                CastPanel(0xb1a48c,p+n*.003f,V(.013f,.046f,.019f),q,.005f);
                Box(0x262528,p+n*.013f,V(.005f,.040f,.0015f),q);
                Box(0xe3db9a,p+n*.014f+q*Vector3.up*.010f,V(.0025f,.017f,.001f),q);
            }else{
                var tip=p+n*.034f;
                Ball(Steel,p,V(.007f,.007f,.007f),14);
                Rod(Al,p,tip,.0049f,14);
                Ball(0xb7b6a7,tip,V(.007f,.007f,.007f),14);
            }
        }
        MoveOverhead777();
    }

    void Eicas777(TwinServices777 a)
    {
        // Dedicated upper display. Keep alerts alongside engine indications.
        Fill(1248,308,350,233,Cb);
        for(int i=0;i<2;i++){
            float rpm=N1757[i];
            int x=1300+i*92;
            bool off=(Power757Cutoff&(1<<i))!=0||!enginesOn;
            Word(x-13,519,Reverse777>.001f?"REV":short777?"EPR":"N1",
                Reverse777>=.999f?Cg:Reverse777>.001f?Ca:Cw,2);
            Arc(x,469,37,-.53f,Mathf.PI+.46f,Cw);
            float ang=Mathf.Lerp(Mathf.PI+.46f,-.53f,rpm);
            Trace(x,469,x+Mathf.Cos(ang)*36,469+Mathf.Sin(ang)*36,Cg);
            for(int k=0;k<=10;k++){
                float t=Mathf.Lerp(Mathf.PI+.46f,-.53f,k*.10f);
                Trace(x+Mathf.Cos(t)*33,469+Mathf.Sin(t)*33,x+Mathf.Cos(t)*37,469+Mathf.Sin(t)*37,k==10?0xfc4125:Cw);
            }
            Word(x-25,435,off?"OFF":short777?Boeing772.Epr(rpm).ToString("0.00",System.Globalization.CultureInfo.InvariantCulture):
                (100*rpm).ToString("0.0",System.Globalization.CultureInfo.InvariantCulture),off?Ca:Cg,3);
            Word(x-23,410,"KG/H",Cw,2);
            Word(x-23,388,Mathf.RoundToInt(FuelFlow757[i]).ToString("0000"),Cg,2);
            Word(x-18,360,i==0?"L GEN":"R GEN",Cw,2);
            bool gen=(a.Generators&(1<<i))!=0;
            Word(x-15,337,gen?"ON":"OFF",gen?Cg:Ca,2);
        }
        int y=515;
        void Note(string line,int tone=Cw){Word(1447,y,line,tone,2);y-=22;}
        if(!string.IsNullOrEmpty(caution)&&caution!="NORMAL")Note(caution,caution=="STALL"?0xff402d:Ca);
        if(!Boeing777.TrimAvailable(StabMask777))Note("STABILIZER CUTOUT",Ca);
        if(a.Cabin>10000)Note("CABIN ALT",0xff402d);
        if(a.Bus!=3)Note("ELEC BUS",Ca);
        if(a.Hydraulic!=7)Note("HYD SYS",Ca);
        if(a.Cutoff!=0)Note("FUEL PUMP",Ca);
        if(EntryOpen77w)Note("DOORS OPEN",Ca);
        if(parked)Note("PARK BRAKE",Ca);
        if(a.On(26))Note("SEAT BELTS");
        if(a.On(22)||a.On(23)||a.On(24))Note("ANTI ICE SEL");
        if(y>333)Note("APU "+Mathf.RoundToInt(100*a.Aux)+"%",a.Ready?Cg:Cw);
        if(y>333)Note("CAB "+Mathf.RoundToInt(a.Cabin)+" FT");
        if(y>333)Note("FLAPS "+Boeing777.Flaps[Mathf.Clamp(Mathf.RoundToInt(indicatedFlaps*6),0,6)],Cg);
        if(y>333)Note("FOB "+Mathf.RoundToInt(station777.Fuel)+" KG");
        int page=station777.SystemPage;
        if(page>0){
            Fill(320,0,160,200,Cb);
            void Row(int k,string key,string value,bool ok=true){
                Word(328,148-26*k,key,Cw,2);
                Word(472-value.Length*8,148-26*k,value,ok?Cg:Ca,2);
            }
            string S(bool on)=>on?"ON":"OFF";
            Word(364,178,page==1?"ELEC":page==2?"HYD":page==3?"FUEL":"AIR",Cw,2);
            if(page==1){
                Row(0,"L BUS",S((a.Bus&1)!=0),(a.Bus&1)!=0);
                Row(1,"R BUS",S((a.Bus&2)!=0),(a.Bus&2)!=0);
                Row(2,"BAT",S(a.On(0)));Row(3,"EXT",a.Ground?S(a.On(1)):"---");
                Row(4,"APU",Mathf.RoundToInt(100*a.Aux)+"%");
            }else if(page==2){
                for(int k=0;k<3;k++){
                    bool active=(a.Hydraulic&(1<<k))!=0;
                    Row(k,k==0?"LEFT":k==1?"CENTER":"RIGHT",active?"NORM":"LOW",active);
                }
                Row(4,"AP PWR",a.Guide?"OK":"INHIB",a.Guide);
            }else if(page==3){
                Row(0,"FOB KG",Mathf.RoundToInt(station777.Fuel).ToString());
                Row(1,"XFEED",S(a.On(12)||a.On(13)));
                Row(2,"FEED L",S((a.Cutoff&1)==0),(a.Cutoff&1)==0);
                Row(3,"FEED R",S((a.Cutoff&2)==0),(a.Cutoff&2)==0);
                Row(4,"KG/H",Mathf.RoundToInt(FuelFlow757[0]+FuelFlow757[1]).ToString());
            }else{
                Row(0,"L BLEED",S((a.Air&1)!=0));Row(1,"R BLEED",S((a.Air&2)!=0));
                Row(2,"APU AIR",S((a.Air&4)!=0));Row(3,"PACKS",S(a.PackAir),a.PackAir);
                Row(4,"CAB FT",Mathf.RoundToInt(a.Cabin).ToString(),a.Cabin<10000);
            }
        }
        // Standby compass on the central windshield post, true reference.
        int h=Mathf.RoundToInt(Mathf.Repeat(telemetry789.Heading,360))%360;
        Word(827,470,h.ToString("000"),Ca,4);
        for(int i=-6;i<=6;i++){
            int x=850+i*9-(h%5)*2;
            if(x>790&&x<906)Fill(x,502,2,(h/5+i)%2==0?10:5,Ca);
        }
        Fill(850,462,2,7,Cw);
        if(!a.Essential){
            Fill(0,0,W,455,Cb);Fill(0,455,790,89,Cb);Fill(915,455,W-915,89,Cb);
            Fill(790,516,125,28,Cb);
        }
    }
}
