using System;
using System.Globalization;
using UnityEngine;

internal sealed partial class Jet
{
    internal readonly DeckSystems388 systems388;
    internal int vsLimit388=0;
    internal void SelectEcam388(Command cmd)
    {
        systems388.Page=cmd==Command.EcamEng?0:cmd==Command.EcamDoor?8:cmd==Command.EcamWheel?9:cmd==Command.EcamStatus?11:10;
        nextInstrument=0;
    }
    internal void Refresh388()=>nextInstrument=0;
    internal int SurfaceCount388=>8+4+2*4+3+lenses388.Count;
    void Screens388(Action<Vector3,float,float,int,int,int,int,Quaternion> put)
    {
        int[] col={0,256,0,1024,1280,192,512,768};
        for(int i=0;i<8;i++){
            var q=Face388(i);
            bool mfd=i==2||i==5;
            put(DisplayPosition388(i)+q*V(0,0,-.0282f),.264f,.344f,col[i],mfd?312:0,mfd?192:256,mfd?232:304,q);
        }
        for(int j=0;j<4;j++)
            put(X388(fcuX388[j],1.038f,3.636f),.134f,.038f,896+j*105,312,104,38,Quaternion.identity);
        for(int i=0;i<2;i++){
            int side=i*2-1;
            var q=OitAngle388(side);
            put(Oit388(side)+q*V(0,0,-.0345f),.406f,.289f,384+256*i,312,256,172,q);
            put(X388(side*.81f,1.037f,3.63f),.083f,.034f,896+i*100,356,99,35,Quaternion.identity);
            put(X388(side*.619f,1.031f,3.630f),.202f,.029f,896+i*204,398,204,33,Quaternion.identity);
            put(X388(side*.322f,.157f,4.486f),.241f,.085f,384+256*i,490,256,66,Quaternion.Euler(90,0,0));
            put(X388(-.273f,.744f-.179f*i,3.539f+.018f*i)+Face388(0)*V(0,0,-.031f),.134f,.134f,1320+106*i,312,102,102,Face388(0));
        }
        put(X388(.429f,.58f,3.581f),.108f,.103f,1320,422,106,93,Quaternion.identity);
        foreach(var l in lenses388)put(l.p,l.w,l.h,896+l.id%16*24,442+l.id/16*14,22,11,Quaternion.Euler(l.tilt,0,0));
    }
    void Text388(int x,int y,string value,int color,int scale=1)
    {
        // Baseline-centred marks and avionics share a 5x7 cell design.
        int a=x-(value.Length*6-1)*scale/2;
        foreach(char c in value){
            int k=c>='0'&&c<='9'?c-'0':c>='A'&&c<='Z'?c-'A'+10:c=='-'?36:c=='/'?37:c=='.'?38:c=='+'?39:-1;
            if(k>=0)for(int j=0;j<7;j++){
                int bits=stencil[k][j];
                for(int i=0;i<5;i++)if((bits&(16>>i))!=0)Fill(a+i*scale,y+(6-j)*scale,scale,scale,color);
            }
            a+=6*scale;
        }
    }
    void Frame388(int x,int y,int w,int h,int color)
    {
        Fill(x,y,w,1,color);Fill(x,y+h-1,w,1,color);
        Fill(x,y,1,h,color);Fill(x+w-1,y,1,h,color);
    }
    static string Decimal388(float n)=>n.ToString("F1",CultureInfo.InvariantCulture);
    static string Time388(float s)=>((int)(s/60)%100).ToString("D2")+"."+((int)s%60).ToString("D2");
    static string Channel388(int khz)=>(khz*.001).ToString("F3",CultureInfo.InvariantCulture);
    void Tablet388(int i,int ground,int altitude,int bearing,int selected,int target,int heading,int frequency)
    {
        var systems=systems388;var s=systems.Pilot[i];int x=i*192;
        Fill(x,519,192,25,0x304961);
        Text388(x+96,527,"FMS "+(i+1)+"     "+DeckSystems388.Shortcuts[s.Page],Cw);
        for(int j=0;j<5;j++)Text388(x+18+j*38,504,DeckSystems388.Shortcuts[j],s.Page==j?Cg:Cc);
        Fill(x+4,499,184,1,Cw);
        if(s.Page==0||s.Page==4){
            bool init=s.Page==0;
            for(int j=0;j<3;j++){
                int y=463-j*42;
                string label=init?(j==0?"FLT NBR":j==1?"FROM":"TO"):(j==0?"GS KT":j==1?"HDG":"ALT FT");
                string value=init?systems.Route[j]:(j==0?selected:j==1?heading:target).ToString();
                Text388(x+42,y+5,label,Cw);
                Frame388(x+75,y-1,110,25,s.Field==j?Ca:0x526371);
                Text388(x+130,y+4,value.Length==0?"----":value,value.Length==0?Ca:Cc,2);
            }
        }else if(s.Page==1){
            Text388(x+90,474,"ACTIVE F-PLN",Cg,2);
            Text388(x+90,447,"FROM   "+systems.Route[1],Cg,2);
            Text388(x+90,415,"NO ROUTE LEGS",Ca);
            Text388(x+90,383,"DEST   "+systems.Route[2],Cg,2);
        }else{
            bool perf=s.Page==2;
            Text388(x+96,470,perf?"PERFORMANCE":"POSITION",Cg,2);
            Text388(x+96,443,perf?"FUEL "+Mathf.RoundToInt(jumboFuelKg)+" KG":"HDG "+bearing,Cw);
            Text388(x+96,415,perf?"FLAPS "+Airbus380.Positions[Mathf.Clamp(jumboLever,0,4)]:"ALT "+altitude+" FT",Cc,2);
            Text388(x+96,386,perf?"MMO 0.89":"GS "+ground+" KT",Cg,2);
        }
        Text388(x+96,352,s.Error.Length>0?s.Error:"KCCU     NEXT    ENT",s.Error.Length>0?Ca:Cw);
        Frame388(x+4,318,184,27,0x708498);
        Text388(x+96,324,s.Input,Cc,2);
        x=384+i*256;
        Fill(x,312,256,172,0x151e2c);
        Fill(x,454,256,30,0x314966);
        Text388(x+128,462,s.Oit==0?"A380-841":s.Oit==1?"CABIN":"AIRCRAFT",Cw,2);
        Text388(x+128,424,s.Oit==0?"FLIGHT "+systems.Route[0]:s.Oit==1?"MAIN 257  UPPER 212":"TRENT 970-84",Cc,2);
        Text388(x+128,396,s.Oit==0?"FROM "+systems.Route[1]+"   TO "+systems.Route[2]:s.Oit==1?
            (EntryOpen388?"EXIT OPEN":"EXITS CLOSED"):"FUEL "+Mathf.RoundToInt(jumboFuelKg)+" KG",Cg,2);
        Text388(x+128,363,s.Oit==0?"GS "+ground+" KT    ALT "+altitude+" FT":s.Oit==1?
            (passage.Travel>.01f?"FLIGHT DECK OPEN":"FLIGHT DECK CLOSED"):"ENGINE STATUS ON ECAM",Cw);
        Fill(x+6,346,244,1,0x92a5bd);Text388(x+128,327,"OIT "+(i+1)+"    SELECT NEXT PAGE",Cc);
        Text388(x+49,540,"VHF1 ACTIVE",Cw);Text388(x+186,540,"STBY ENTRY",Cc);
        Text388(x+58,509,Channel388(frequency),Cg,2);
        Text388(x+190,509,s.Radio.Length==0?"------":s.Radio,Cc,2);
    }
    void Horizon388(int x,int y,int radius,float pitch,float bank)
    {
        float sin=Mathf.Sin(bank*Mathf.Deg2Rad),cos=Mathf.Cos(bank*Mathf.Deg2Rad);
        float f=radius/22f;
        for(int a=-radius;a<=radius;a++)for(int b=-radius;b<=radius;b++){
            if(a*a+b*b>radius*radius)continue;
            float t=b*cos-a*sin+pitch*f;
            ink[(y+b)*W+x+a]=Mathf.Abs(t)<.8f?new Color32(235,241,243,255):t>0?
                new Color32(25,113,199,255):new Color32(146,83,36,255);
        }
        for(int j=-18;j<=18;j++){
            float t=(j*5-pitch)*f;
            if(Mathf.Abs(t)>radius*.83f)continue;
            float len=(j%2==0?.295f:.131f)*radius;
            Trace(x-sin*t-len*cos,y+t*cos-len*sin,x-sin*t+len*cos,y+t*cos+len*sin,Cw);
        }
        for(int i=-1;i<=1;i+=2)Fill(x+(i<0?-radius/2:radius/4),y-1,radius/4,3,0xffdc31);
        Fill(x-2,y-2,5,5,0xffdc31);
    }
    void Primary388(int i,int knots,int ft,int rate,float pitch,float bank,int bearing,int speed,int target,bool ap)
    {
        var s=systems388.Pilot[i];int x=i==0?0:768;
        if(!s.Standard)ft+=(s.Baro-1013)*27;
        for(int j=1;j<=4;j++)Fill(x+j*51,265,1,37,0x8693a0);
        Text388(x+25,286,ap&&systems388.AutoThrust?"SPEED":"MAN",ap?Cg:Cw);
        Text388(x+76,286,ap?(vsLimit388>0?"V/S":"ALT"):"",Cg);
        Text388(x+127,286,ap?"HDG":"",Cg);
        Text388(x+177,286,s.Director?"FD "+(i+1):"",Cw);
        Text388(x+226,286,ap?"AP "+systems388.Ap:"",Cw);
        Text388(x+226,269,ap&&systems388.AutoThrust?"A/THR":"",Cw);
        Horizon388(x+120,171,66,pitch,bank);
        for(int j=-6;j<=6;j++){
            float a=j*Mathf.PI/24;
            Trace(x+120+67*Mathf.Sin(a),171+67*Mathf.Cos(a),x+120+72*Mathf.Sin(a),171+72*Mathf.Cos(a),Cw);
        }
        for(int k=0;k<2;k++){
            int a=x+(k==0?3:191),w=k==0?46:53;
            Fill(a,103,w,138,0x32435a);
            int step=k==0?10:100,value=k==0?knots:ft;
            for(int j=-4;j<=4;j++){
                int n=value/step*step+j*step;int y=171+(n-value)*19/step;
                if(y<106||y>234||k==0&&n<0)continue;
                Text388(a+w/2,y-3,n.ToString(),Cw);
                Fill(a+(k==0?w-6:0),y,6,1,Cw);
            }
            Fill(a-2,162,w+4,19,Cb);
            Frame388(a-2,162,w+4,19,0xffdd26);
            Text388(a+w/2,168,value.ToString(),Cg);
            Text388(a+w/2,248,ap?(k==0?speed:target).ToString():"---",Cc);
        }
        if(ap&&s.Director){
            Fill(x+95,170+Mathf.Clamp((target-ft)/20,-30,30),50,2,Cg);
            Fill(x+120+Mathf.RoundToInt(Mathf.Clamp(Mathf.DeltaAngle(bearing,selectedBug388),-28,28)),148,2,46,Cg);
        }
        Fill(x+244,118,2,108,Cw);Trace(x+253,171,x+244,171+Mathf.Clamp(rate*.017f,-49,49),Cg);
        Text388(x+29,85,Decimal388(Mach388),Cg);
        Text388(x+211,85,s.Standard?"STD":"QNH "+s.Baro,Cc);
        Fill(x+54,56,133,19,0x32435a);
        for(int j=-3;j<=3;j++){
            int n=(bearing/10*10+j*10+360)%360;
            int b=x+120+Mathf.RoundToInt(Mathf.DeltaAngle(bearing,n)*1.85f);
            Text388(b,57,(n/10).ToString("D2"),Cw);Fill(b,66,1,7,Cw);
        }
        Fill(x+120,68,2,10,Ca);
        Text388(x+46,29,"VS "+rate,Cg);Text388(x+191,29,"SLAT "+Mathf.RoundToInt(Airbus380.Leading(indicatedFlaps)),Cg);
        Text388(x+194,11,"FLAP "+Mathf.RoundToInt(Airbus380.Trailing(indicatedFlaps)),Cg);
        if(caution=="STALL")Text388(x+120,206,"STALL",0xff3928,2);
    }
    int selectedBug388;
    void Navigation388(int i,int ground,int altitude,float heading,bool ap)
    {
        var s=systems388.Pilot[i];int x=256+256*i;
        int range=DeckSystems388.Ranges[s.Range];
        Text388(x+49,287,"GS "+ground,Cg);Text388(x+178,287,"HDG "+Mathf.RoundToInt(heading)%360,Cw);
        Text388(x+55,269,(s.Mode==0?"ROSE":s.Mode==1?"ARC":"PLAN")+" "+range+" NM",Cc);
        Text388(x+205,269,"TRUE",Cg);
        int cx=x+128,cy=s.Mode==1?(s.Profile?77:34):(s.Profile?170:147),r=s.Mode==1?163:s.Profile?86:106;
        float start=s.Mode==1?.796f:0,stop=s.Mode==1?2.345f:Tau;
        for(int j=1;j<=4;j++)Arc(cx,cy,r*j/4,start,stop,j==4?Cw:0x254363);
        float orient=s.Mode==2?0:heading;
        for(int j=0;j<360;j+=5){
            float deg=Mathf.DeltaAngle(orient,j);
            if(s.Mode==1&&Mathf.Abs(deg)>43)continue;
            float a=deg*Mathf.Deg2Rad,u=Mathf.Sin(a),v=Mathf.Cos(a);
            float len=j%10==0?8:4;
            Trace(cx+r*u,cy+r*v,cx+(r-len)*u,cy+(r-len)*v,Cw);
            if(j%30==0)Text388(cx+(int)((r+12)*u),cy+(int)((r+12)*v)-3,(j/10).ToString("D2"),Cw);
        }
        float error=Mathf.DeltaAngle(orient,selectedBug388);
        if(ap&&(s.Mode!=1||Mathf.Abs(error)<42)){
            float a=error*Mathf.Deg2Rad;
            for(int z=12;z<r-7;z+=11)Trace(cx+z*Mathf.Sin(a),cy+z*Mathf.Cos(a),
                cx+(z+6)*Mathf.Sin(a),cy+(z+6)*Mathf.Cos(a),Cc);
        }
        float track=(heading-orient)*Mathf.Deg2Rad;
        float dx=Mathf.Sin(track),dy=Mathf.Cos(track);
        Trace(cx-dx*9,cy-dy*9,cx+dx*12,cy+dy*12,Ca);
        Trace(cx-dy*10,cy+dx*10,cx+dy*10,cy-dx*10,Ca);
        Text388(x+30,cy+19,(range/2).ToString(),Cc);
        if(s.Clock>0)Text388(x+216,cy+16,Time388(s.Time),Cg,2);
        if(s.Profile){
            Frame388(x+7,4,242,52,0x607687);
            Text388(x+77,39,"ALT "+altitude+" FT",Cg);
            Fill(x+12,21,225,1,0x4c6d90);
            Trace(x+18,24,x+32,21,Ca);Trace(x+18,17,x+32,21,Ca);
            Text388(x+195,8,"VSD "+range+" NM",Cc);
        }
    }
}
