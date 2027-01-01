using UnityEngine;

internal sealed partial class Jet
{
    sealed class Efis789
    {
        internal int Range=2,Minimum=200,Pressure=1013,Page,Mode,Pan;
        internal bool Radio=true,Std,Inches,Center,Metric,Terrain,Tracks=true,Weather,HeadingUp;
    }
    Efis789[] controls789;
    static readonly string[] pages789={"MAP","SYSTEMS","CHKL","COM","INFO","ENG","FUEL","DOORS","CDU"};
    static readonly int[] ranges789={10,20,40,80,160,320,640};
    internal void Select789(int channel,int sign)
    {
        if(controls789==null||channel<0||channel>=64)return;
        var ctl=controls789[channel/32];
        int key=channel%32;
        switch(key){
            case 0:case 1:case 2:case 3:case 4:case 5:case 6:case 7:
                ctl.Page=key;break;
            case 8:ctl.Pan=(ctl.Pan+sign+8)%8;ctl.Page=ctl.Pan;break;
            case 9:ctl.Page=0;ctl.Mode=(ctl.Mode+sign+3)%3;break;
            case 10:ctl.Page=0;ctl.Range=Mathf.Clamp(ctl.Range+sign,0,6);break;
            case 11:ctl.Minimum=Mathf.Clamp(ctl.Minimum+sign*(ctl.Radio?10:50),0,ctl.Radio?2500:15000);break;
            case 12:ctl.Pressure=Mathf.Clamp(ctl.Pressure+sign,745,1100);ctl.Std=false;break;
            case 13:ctl.Std=!ctl.Std;break;
            case 14:ctl.Radio=!ctl.Radio;ctl.Minimum=ctl.Radio?200:500;break;
            case 15:ctl.Inches=!ctl.Inches;break;
            case 16:ctl.Center=!ctl.Center;ctl.Page=0;break;
            case 17:ctl.Metric=!ctl.Metric;break;
            case 18:ctl.Terrain=!ctl.Terrain;ctl.Page=0;break;
            case 19:ctl.Tracks=!ctl.Tracks;ctl.Page=0;break;
            case 20:ctl.Weather=!ctl.Weather;ctl.Page=0;break;
            case 21:ctl.HeadingUp=!ctl.HeadingUp;ctl.Page=0;break;
            case 22:ctl.Minimum=ctl.Radio?200:500;break;
            case 23:ctl.Page=8;break;
        }
        nextInstrument=0;
    }
    void PilotPanels789()
    {
        controls789=new[]{new Efis789(),new Efis789()};
        const int plate=0x4e5966,edge=0x252929,grip=0xa4b6b4,letter=0xd9dfd8;
        var identity=Quaternion.identity;
        CastPanel(Coaming789,V(0,.986f,28.493f),V(2.62f,.204f,.159f),identity,.027f);
        CastPanel(0x1b2123,V(0,1.078f,28.51f),V(2.691f,.052f,.285f),identity,.025f);
        Rod(0x23272a,V(-1.309f,1.068f,28.369f),V(1.309f,1.068f,28.369f),.016f,22);
        for(int h=-1;h<=1;h+=2){
            int seat=h<0?0:1;
            int channel=seat*32;
            void Line(float x,float y,float w,float height=.0015f)=>
                Box(letter,V(x*h,y,28.3854f),V(w,height,.0007f));
            void Mark(float x,float y,string title,float size=.009f)=>
                Legend(title,V(x*h,y,28.384f),size,letter);
            void Key(float x,float y,float w,string label,int n,Command action=Command.Efis789Key)
            {
                var p=V(h*x,y,28.382f);
                CastPanel(0x17191c,p,V(w+.004f,.028f,.011f),identity,.004f);
                MovingKey(p+Vector3.back*.005f,w,.023f,label,0x30373b,0,-1);
                Hot(action,label,p+V(0,0,-.014f),V(w+.002f,.026f,.017f),null,n+channel);
            }
            void Knob(float x,float y,int n,string tip,string face,int press,bool upper)
            {
                var p=V(x*h,y,28.384f);
                float r=upper?.021f:.0155f;
                Rod(Bakelite,p,p+V(0,0,-.011f),r*1.12f,28);
                if(press>=0){
                    MovingKey(p+Vector3.back*.034f,r*1.04f,.017f,face,0x202426,0,-1);
                    Hot(Command.Efis789Key,tip+" "+face,p+V(0,0,-.046f),
                        V(.021f,.023f,.006f),null,press+channel);
                }
                MovingRotor(p,Vector3.forward,()=>{
                    Rod(grip,p+V(0,0,-.011f),p+V(0,0,-.028f),r,32);
                    Rod(grip,p+V(0,0,-.028f),p+V(0,0,-.039f),r*.71f,25);
                    for(int i=0;i<19;i++){
                        float a=i*Mathf.PI*2/19;
                        var d=V(Mathf.Sin(a)*r,Mathf.Cos(a)*r,-.012f);
                        Rod(0x829ca4,p+d,p+d+Vector3.back*.014f,.0014f,6);
                    }
                    Rod(Bakelite,p+V(0,0,-.039f),p+V(0,0,-.0395f),r*.56f,24);
                    Box(0xe7eae0,p+V(0,r*.83f,-.029f),V(.0026f,r*.25f,.002f));
                });
                Hot(Command.Efis789Dial,tip,p+V(0,0,-.021f),V(r*2.45f,r*2.45f,.037f),null,n+channel);
            }
            // The display control panel is outboard of the paired concentric
            // EFIS controls. Upper and lower countersunk fasteners sit in the flange.
            foreach(float x in new[]{1.116f,.918f,.729f,.515f}){
                float width=x>1?.199f:x>.9f?.188f:x>.7f?.181f:.238f;
                var p=V(h*x,.963f,28.400f);
                CastPanel(plate,p,V(width,.175f,.028f),identity,.007f);
                for(int u=-1;u<=1;u+=2)
                for(int v=-1;v<=1;v+=2)
                    Fastener(p+V(u*(width*.5f-.008f),v*.079f,-.0146f),.0059f);
            }
            // The retaining strip is separate from the glare shield. The
            // paired bright heads sit above the display seam and near each end.
            CastPanel(edge,V(h*.832f,.803f,28.586f),V(1.096f,.031f,.096f),identity,.009f);
            foreach(float x in new[]{1.314f,1.066f,.832f,.605f,.348f}){
                CastPanel(Bakelite,V(h*x,.803f,28.538f),V(.053f,.024f,.008f),identity,.004f);
                for(int j=-1;j<=1;j+=2){
                    var p=V(h*(x+j*.011f),.803f,28.534f);
                    Rod(0x16181a,p,p+Vector3.back*.0008f,.0082f,24);
                    Rod(Al,p+Vector3.back*.0008f,p+Vector3.back*.0015f,.0074f,24);
                    Rod(Steel,p+Vector3.back*.0015f,p+Vector3.back*.0030f,.0058f,22);
                    Rod(0xb9b6aa,p+Vector3.back*.0030f,p+Vector3.back*.0034f,.0049f,22);
                    var slot=Quaternion.Euler(0,0,x*90+j*14);
                    Box(0x15171a,p+V(0,0,-.0035f),V(.0075f,.0014f,.0002f),slot);
                    Box(0x15171a,p+V(0,0,-.0036f),V(.0016f,.0053f,.0002f),slot);
                }
            }
            CastPanel(Bakelite,V(h*1.173f,1.027f,28.384f),V(.046f,.012f,.006f),identity,.002f);
            Mark(1.132f,1.027f,"SEL",.008f);
            Line(1.117f,1.009f,.158f);
            Key(1.177f,.989f,.045f,"SYS",1);Key(1.118f,.989f,.048f,"CDU",23);Key(1.061f,.989f,.045f,"INFO",4);
            Key(1.177f,.953f,.045f,"CHKL",2);Key(1.118f,.953f,.048f,"COMM",3);Key(1.061f,.953f,.045f,"ND",0);
            Line(1.117f,.927f,.164f);
            Key(1.177f,.903f,.048f,"ENG",5);
            Key(1.116f,.903f,.046f,"FUEL",6);
            Key(1.059f,.903f,.045f,"DOOR",7);
            Knob(1.075f,1.028f,8,"Display select","",-1,false);
            Mark(.965f,1.039f,"MINS",.0085f);Mark(.873f,1.039f,"BARO",.0085f);
            Knob(.969f,1.006f,11,"Minimum","RST",22,true);
            Knob(.865f,1.006f,12,"Altimeter","STD",13,true);
            Key(.977f,.968f,.054f,"RAD/BARO",14);Key(.860f,.968f,.055f,"IN/HPA",15);
            Mark(.92f,.967f,"ND");Line(.948f,.961f,.036f);Line(.891f,.961f,.036f);
            Mark(.965f,.946f,"MAP PLAN",.0075f);Mark(.868f,.945f,"RANGE",.0075f);
            Mark(.836f,.924f,"+",.010f);Mark(.899f,.924f,"-",.010f);
            Knob(.971f,.923f,9,"ND mode","", -1,false);
            Knob(.867f,.923f,10,"ND range","CTR",16,false);
            for(int k=-3;k<=3;k++){
                var a=k*.39f;
                var at=V(h*.867f+Mathf.Sin(a)*.020f,.923f+Mathf.Cos(a)*.020f,28.384f);
                Rod(letter,at,at+V(Mathf.Sin(a)*.003f,Mathf.Cos(a)*.003f,0),.0008f,6);
            }
            Key(.969f,.894f,.039f,"WXR",20);Key(.921f,.894f,.040f,"TRK",19);Key(.873f,.894f,.042f,"TERR",18);
            Key(.777f,.911f,.043f,"A/P",-channel,Command.AP);
            Key(.728f,.911f,.042f,"F/D",seat-channel,Command.HudDirector789);
            Key(.677f,.911f,.042f,"DISC",-channel,Command.Disconnect);
            Key(.777f,.960f,.043f,"MTRS",17);Key(.728f,.960f,.042f,"HDG",21);
            Key(.677f,.960f,.042f,"MAP",0);
            Mark(.729f,1.028f,"FLIGHT DIRECTOR");
            CastPanel(Bakelite,V(.728f*h,.997f,28.378f),V(.110f,.024f,.016f),identity,.005f);
            Mark(.515f,1.016f,"FLIGHT CONTROL");
            if(seat==0){
                Key(.570f,.985f,.069f,"A/T ARM",0,Command.Thrust789);
                Key(.465f,.985f,.067f,"A/T DISC",12,Command.Thrust789);
            }
            Key(.570f,.946f,.069f,"STATUS",-channel,Command.Panel);
            Key(.465f,.946f,.067f,"GUIDE",-channel,Command.Guide);
        }
    }

    float Baro789(int seat,float feet)
    {
        var cfg=controls789[seat];
        return cfg.Std?feet:feet+(cfg.Pressure-1013)*27;
    }
    HudSample telemetry789;
    void Displays789(float heading,int kt,int ft,int frequency,bool ap)
    {
        for(int seat=0;seat<2;seat++){
            if(dreamliner)CduDisplay789(seat,Mathf.RoundToInt(equivalentKnots),ft,frequency);
            int x=seat==0?640:1280,y=seat*960;
            var cfg=controls789[seat];var hud=dreamliner?optics789[seat]:null;
            bool fd=dreamliner?hud.Director:station777.Fd[seat];
            Fill(x,0,320,240,Cb);
            Fill(x,214,320,25,0x233041);
            for(int k=0;k<3;k++){
                int a=x+k*70;
                Fill(a+2,216,65,21,(cfg.Page==0?cfg.Mode:2)==k?0x37685d:0x413552);
                Word(a+10,221,k==0?"MAP":k==1?"PLAN":cfg.Page==0?"ROSE":"MENU",Cw,2);
            }
            Word(x+220,221,pages789[cfg.Page],Cc,2);
            int lamp=1502+seat*46;
            Fill(lamp,254,42,8,0x111915);
            Fill(lamp+(cfg.Page==0?22:1),255,19,6,0x56f547);
            Fill(1280+seat*110,254,108,25,0x182326);
            Word(1291+seat*110,260,fd?ap||telemetry789.ManualCue?"FD ON":"FD ARM":"FD OFF",fd?Cg:Cw,2);
            string pressure=cfg.Std?"STD":cfg.Inches?(cfg.Pressure*.02952998f).ToString("0.00",System.Globalization.CultureInfo.InvariantCulture)+" IN":cfg.Pressure+" HPA";
            Word(y+237,59,pressure,Cg,1);
            int corrected=Mathf.RoundToInt(Baro789(seat,ft));
            if(cfg.Metric)Word(y+241,14,Mathf.RoundToInt(corrected*.3048f)+" M",Cc,2);
            bool below=(cfg.Radio?telemetry789.Radio:corrected)<=cfg.Minimum&&!telemetry789.Ground&&telemetry789.Climb<0;
            Word(y+16,19,(cfg.Radio?"RAD ":"BARO ")+cfg.Minimum,below?Ca:Cg,2);
            if(below)Word(y+116,85,"MINIMUMS",Ca,2);
            if(cfg.Page!=0){
                int row=172;
                void Row(string label,string value,int paint=Cg){
                    Word(x+18,row,label,Cw,2);Word(x+153,row,value,paint,2);row-=29;
                }
                Word(x+17,194,pages789[cfg.Page],Cc,2);
                switch(cfg.Page){
                    case 1:
                        Row("GEAR",indicatedGear>.99f?"DOWN":indicatedGear<.01f?"UP":"TRANSIT");
                        Row("FLAPS",b777?Boeing777.Flaps[Mathf.Clamp(Mathf.RoundToInt(indicatedFlaps*6),0,6)].ToString():Boeing789.Flaps[Mathf.Clamp(Mathf.RoundToInt(indicatedFlaps*9),0,9)].ToString());
                        if(dreamliner)Row("FLAP LEVER",Boeing789.Flaps[Mathf.Clamp(FlapSelector,0,9)],Cc);
                        Row("SPEED BRAKE",indicatedSpoilers>.01f?"EXTENDED":brakeRequest737==1?"ARM":"STOWED");
                        Row("AUTOPILOT",ap?"CMD":"OFF");Row("CABIN",lampsOn?"LIGHTS ON":"DARK");break;
                    case 2:
                        Row("DOORS",indicatedDoor<.01f?"CLOSED":"CHECK",indicatedDoor<.01f?Cg:Ca);
                        Row("ENGINES",enginesOn?"RUN":"CUTOFF");Row("BRAKE",parked?"SET":"OFF");
                        Row("GEAR",indicatedGear>.99f?"DOWN":"CHECK");Row("SPEED BRAKE",indicatedSpoilers>.01f?"CHECK":"DOWN");break;
                    case 3:
                        Row("VHF",(frequency/1000f).ToString("0.000",System.Globalization.CultureInfo.InvariantCulture));
                        Row("ATC","PEDESTAL TX",Cc);break;
                    case 4:
                        Row("AIRCRAFT",JetModel.Title(type));
                        if(b777){
                            Row("ENGINE",short777?"PW4090":"GE90-115B");
                            Row("FLIGHT",station777.Route[0]);Row("FROM",station777.Route[1]);Row("TO",station777.Route[2]);break;
                        }
                        Row("ENGINE","GENX-1B");Row("HUD",hud.Up?"STOWED":"DOWN");
                        Row("BRIGHTNESS",(hud.Manual?"MAN ":"AUTO ")+hud.Bright);
                        Row("FORMAT",hud.Declutter?"DECLUTTER":"FULL");break;
                    case 5:
                        for(int k=0;k<2;k++){
                            int a=x+86+143*k;
                            float power=N1757[k];
                            Arc(a,119,44,-.32f,Mathf.PI+.34f,Cw);
                            float ang=Mathf.Lerp(Mathf.PI+.33f,-.32f,power);
                            Trace(a,119,a+Mathf.Cos(ang)*43,119+Mathf.Sin(ang)*43,Cg);
                            Word(a-18,76,Mathf.RoundToInt(power*100).ToString("00"),Cg,3);
                            Word(a-12,54,"N1",Cw,2);
                            if(Reverse777>0)Word(a-16,31,"REV",Reverse777<1?Ca:Cg,2);
                        }
                        break;
                    case 6:
                        Row("FLOW","KG/H",Cw);
                        Row("LEFT",Mathf.RoundToInt(FuelFlow757[0]).ToString());
                        Row("RIGHT",Mathf.RoundToInt(FuelFlow757[1]).ToString());
                        Row("TOTAL",Mathf.RoundToInt(FuelFlow757[0]+FuelFlow757[1]).ToString());break;
                    case 7:
                        bool open=b777?EntryOpen77w:EntryOpen789;
                        Row("ENTRY DOORS",open?"OPEN":"CLOSED",open?Ca:Cg);break;
                    case 8:
                        Row("AFDS",ap?"CMD":"OFF");
                        if(ap){
                            Row("SEL GS",Mathf.RoundToInt(telemetry789.SelSpeed)+" KT");
                            Row("HDG",Mathf.RoundToInt(telemetry789.SelHdg)+" TRUE");
                            Row("ALT",Mathf.RoundToInt(telemetry789.SelAlt)+" FT");
                        }
                        break;
                }
                continue;
            }
            float drift=telemetry789.Drift;
            bool north=cfg.Mode==1,full=cfg.Mode!=0||cfg.Center;
            float refHdg=north?0:Mathf.Repeat(heading+(cfg.HeadingUp?0:drift),360);
            int cx=x+160,cy=full?100:36;float radius=full?77:136;
            Word(x+94,195,(north?"NORTH ":cfg.HeadingUp?"HDG ":"TRK ")+
                (Mathf.RoundToInt(refHdg)%360).ToString("000")+" TRUE",Cg,2);
            Word(x+8,194,"GS "+kt,Cw,2);Word(x+252,193,ranges789[cfg.Range]+" NM",Cc,2);
            for(int k=1;k<=2;k++)Arc(cx,cy,Mathf.RoundToInt(radius*k*.5f),full?0:.33f,full?Mathf.PI*2:2.81f,k==2?Cw:0x516575);
            for(int k=0;k<72;k++){
                float a=Mathf.DeltaAngle(refHdg,k*5)*Mathf.Deg2Rad;
                if(!full&&Mathf.Abs(a)>1.22f)continue;
                float dx=Mathf.Sin(a),dy=Mathf.Cos(a);
                float r=radius-(k%2==0?6:3);
                Trace(cx+dx*r,cy+dy*r,cx+dx*radius,cy+dy*radius,Cw);
                if(k%6==0)Word(cx+(int)(dx*(radius-14))-4,cy+(int)(dy*(radius-14))-2,(k/2).ToString("00"),Cw);
            }
            float axis=Mathf.DeltaAngle(refHdg,heading)*Mathf.Deg2Rad;
            Vector2 Point(float a,float r)=>new Vector2(cx+r*Mathf.Sin(a),cy+r*Mathf.Cos(a));
            void Vector(Vector2 a,Vector2 b,int inkColor)=>Trace(a.x,a.y,b.x,b.y,inkColor);
            Vector(Point(axis,9),Point(axis+2.62f,8),Cw);Vector(Point(axis,9),Point(axis-2.62f,8),Cw);
            Vector(Point(axis+2.62f,8),Point(axis-2.62f,8),Cw);
            if(cfg.Tracks)
                Vector(Point(axis,0),Point(axis+drift*Mathf.Deg2Rad,radius*Mathf.Min(1,kt/30f/ranges789[cfg.Range])),Cg);
            if(ap||telemetry789.ManualCue&&fd){
                float target=Mathf.DeltaAngle(refHdg,telemetry789.SelHdg)*Mathf.Deg2Rad;
                if(full||Mathf.Abs(target)<1.22f)Vector(Point(target,12),Point(target,radius),Cm);
            }
            if(cfg.Weather)Word(x+8,15,"WXR NO DATA",Ca,2);
            if(cfg.Terrain)Word(x+184,15,"TERR NO DATA",Ca,2);
        }
    }
}
