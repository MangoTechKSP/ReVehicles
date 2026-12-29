using UnityEngine;
using System.Globalization;

internal sealed partial class Jet
{
    // The Classic has one shared propulsion model but separate EFIS panels.
    // A negative fuel flow means the controller has supplied no sample yet.
    internal float clFuelKgPerHour=-1;
    int clAdiLeft=4,clAdiRight=4,clHsiLeft=4,clHsiRight=4;
    bool clRoseLeft,clRoseRight;
    internal void ClAction(Command action,int sign)
    {
        if(!clSeries)return;
        int step=sign<0?-1:1;
        switch(action){
            case Command.ClAdiL:clAdiLeft=Mathf.Clamp(clAdiLeft+step,0,4);break;
            case Command.ClAdiR:clAdiRight=Mathf.Clamp(clAdiRight+step,0,4);break;
            case Command.ClHsiL:clHsiLeft=Mathf.Clamp(clHsiLeft+step,0,4);break;
            case Command.ClHsiR:clHsiRight=Mathf.Clamp(clHsiRight+step,0,4);break;
            case Command.ClMapL:clRoseLeft=!clRoseLeft;break;
            case Command.ClMapR:clRoseRight=!clRoseRight;break;
            case Command.FourFuel:case Command.FourN1L:case Command.FourN1R:
                if(!ClEis)return;
                FourAction(action,step);
                break;
            case Command.FiveMapL:case Command.FiveMapR:
            case Command.FiveChartL:case Command.FiveChartR:case Command.FiveTest:
                if(!cl500)return;
                FiveAction(action,step);
                break;
            default:return;
        }
        nextInstrument=0;
    }

    void ClScreens(System.Action<Vector3,float,float,int,int,int,int,float> screen)
    {
        for(int s=-1;s<=1;s+=2){
            int offset=s<0?0:256;
            for(int row=0;row<2;row++)
                screen(ClTube(s,row),.146f,.136f,offset+128*row,0,128,128,0);
            for(int i=0;i<4;i++){
                float d=2*ClFlightRadius(i);
                screen(ClFlightFace(s,i),d,d,96*i,128,96,96,0);
            }
            screen(V(.87f*s,.29f,18.087f),.065f,.036f,s<0?3:109,276,96,42,0);
        }
        screen(ClSpare(0),.076f,.076f,1063,257,62,62,0);
        screen(ClSpare(1),.076f,.076f,384,128,96,96,0);
        screen(V(-.182f,.148f,ClGlass),.066f,.066f,1136,257,62,62,0);
        screen(ClFlapFace,.062f,.062f,1209,257,62,62,0);
        for(int i=0;i<2;i++)screen(ClLeadingLamp(i),.045f,.021f,1092+i*62,4,58,29,0);
        for(int i=-1;i<=1;i++)screen(NGGearLight(i),.024f,.014f,607,245,60,27,0);
        if(cl500)FiveScreens(screen);
        if(ClEis)FourScreens(screen);
        else for(int c=0;c<4;c++)for(int r=0;r<4;r++){
            // With a single set of engine signals the two needles coincide.
            // Share the secondary tiles, for which no live inputs exist.
            var p=ClEngineFace(c,r);
            if(c<2)screen(p,.0536f,.0536f,512+80*r,80*c,80,80,0);
            else screen(p,.05f,.05f,832+64*r,0,64,64,0);
        }
        for(int i=-1;i<=1;i++)
            screen(Mcp(i*.148f,.491f,17.966f),.078f,.024f,84*(i+2),243,84,30,0);
        screen(Mcp(.248f,.45f,17.9456f),.022f,.0035f,1062,244,35,10,0);
    }

    void ClDraw(int kt,int ft,int rate,float pitch,float sin,float cos,float heading,int bug,bool ap,float n1,int frequency)
    {
        SevenDials(ft,heading);
        // The mod's guidance target is ground speed even though the physical
        // Classic MCP window carries the historical IAS / MACH engraving.
        Word(143,256,"GS",Ca,2);
        Word(229,256,"T",Ca,2);
        // Read the same leading-edge schedule as the Krueger and slat joints.
        // Leading devices can be settled while the trailing flaps still move.
        float krueger=JetModel.Leading(indicatedFlaps,true),slat=JetModel.Leading(indicatedFlaps,false);
        bool settled=krueger>.999f&&(Mathf.Abs(slat-.62f)<.001f||slat>.999f);
        bool transit=krueger>.001f&&!settled;
        for(int i=0;i<2;i++){
            int x=1092+62*i;
            bool on=i==0?transit:settled;
            Fill(x,4,58,29,on?(i==0?0xe5921a:0x4bc868):0x161f22);
            Word(x+13,21,"LE FLAPS",on?Cb:0x5f6565);
            Word(x+(i==0?2:17),7,i==0?"TRANSIT":"EXT",on?Cb:0x5f6565,2);
        }
        Fill(440,242,156,78,Cb);
        Word(445,305,cl500?"737-500   CFM56-3B1":cl400?"737-400   CFM56-3B2":"737-300   CFM56-3B1",Cg,2);
        Word(446,287,"VHF 1",Cg,2);
        Word(508,287,(frequency/1000f).ToString("F3",CultureInfo.InvariantCulture),Cg,2);
        Word(446,268,"ATC REQUEST",Cg,2);
        Word(446,249,"CLEARANCE",Cg,2);
        int eas=Mathf.Clamp(Mathf.RoundToInt(equivalentKnots),0,999);
        for(int i=0;i<2;i++){
            int left=i*256;
            ClHorizon(left+(ClEis?71:64),64,pitch,sin,cos,false);
            if(ClEis)FourSpeedTape(left,equivalentKnots);
            Word(left+24,115,ap?"CMD  HDG  ALT":"MANUAL",Cg);
            Word(left+7,7,"EAS "+eas,Cw);
            Word(left+89,7,"FT",Cc);
            Word(left+100,7,Mathf.Clamp(ft,-9999,99999).ToString(),Cw);
            if(caution=="STALL"){
                Fill(left+42,77,44,14,0xce2514);
                Word(left+45,79,"STALL",Cw,2);
            }
            ClNavigation(left+192,heading,bug,kt,i==0?clRoseLeft:clRoseRight);
            DimRegion(left,0,128,128,i==0?clAdiLeft:clAdiRight);
            DimRegion(left+128,0,128,128,i==0?clHsiLeft:clHsiRight);
        }
        ClHorizon(432,176,pitch,sin,cos,true);
        ClAnalogue(eas,ft,rate,heading);
        if(cl500)FiveReadouts();
        if(ClEis)FourEis(n1);
        else for(int i=0;i<4;i++){
            for(int j=0;j<2;j++)ClPowerGauge(552+i*80,40+j*80,i,n1);
            ClSystemGauge(864+64*i,i);
        }
    }

    void ClHorizon(int cx,int cy,float pitch,float sin,float cos,bool standby)
    {
        int radius=standby?43:47;
        float scale=standby?1.38f:1.64f;
        for(int y=-radius;y<=radius;y++)for(int x=-radius;x<=radius;x++){
            if(x*x+y*y>radius*radius)continue;
            float h=y*cos-x*sin+pitch*scale;
            ink[(cy+y)*W+cx+x]=Mathf.Abs(h)<.84f?new Color32(233,235,216,255):
                h>0?new Color32(39,113,171,255):new Color32(121,68,34,255);
        }
        for(int k=-17;k<=17;k++){
            float d=(k*5-pitch)*scale;
            if(k==0||Mathf.Abs(d)>radius-9)continue;
            int r=k%2==0?16:8;
            float x=cx-d*sin,y=cy+d*cos;
            Trace(x-r*cos,y-r*sin,x+r*cos,y+r*sin,Cw);
            if(k%2==0&&Mathf.Abs(d)<radius-18){
                string mark=Mathf.Abs(k*5).ToString();
                Word(Mathf.RoundToInt(x-22*cos)-4,Mathf.RoundToInt(y-22*sin)-2,mark,Cw);
            }
        }
        for(int k=-6;k<=6;k++){
            float a=k*10*Mathf.Deg2Rad;
            int r=k%3==0?radius-8:radius-4;
            Trace(cx+r*Mathf.Sin(a),cy+r*Mathf.Cos(a),cx+radius*Mathf.Sin(a),cy+radius*Mathf.Cos(a),Cw);
        }
        float bx=cx-radius*sin,by=cy+radius*cos;
        Trace(bx,by,bx+8*sin-4*cos,by-8*cos-4*sin,Ca);
        Trace(bx,by,bx+8*sin+4*cos,by-8*cos+4*sin,Ca);
        for(int s=-1;s<=1;s+=2){
            Trace(cx+10*s,cy,cx+30*s,cy,Ca);
            Trace(cx+10*s,cy,cx+10*s,cy-5,Ca);
        }
        Fill(cx-2,cy-2,5,5,Ca);
    }

    void ClNavigation(int cx,float heading,int bug,int kt,bool rose)
    {
        int cy=rose?62:19,r=rose?47:82;
        // No radio navigation source. The course pointer follows only the
        // selected heading, never a fabricated airway, waypoint or beacon.
        float sweep=rose?Mathf.PI:43*Mathf.Deg2Rad;
        Arc(cx,cy,r,Mathf.PI*.5f-sweep,Mathf.PI*.5f+sweep,Cw);
        if(!rose)Arc(cx,cy,r/2,.56f,Mathf.PI-.56f,0x465760);
        for(int j=0;j<72;j++){
            float a=Mathf.DeltaAngle(heading,5*j)*Mathf.Deg2Rad;
            if(Mathf.Abs(a)>sweep)continue;
            float dx=Mathf.Sin(a),dy=Mathf.Cos(a);
            int end=r-(j%2==0?6:3);
            Trace(cx+r*dx,cy+r*dy,cx+end*dx,cy+end*dy,Cw);
            if(j%6!=0)continue;
            string label=(j==0?36:j/2).ToString();
            Word(cx+Mathf.RoundToInt((r-12)*dx)-label.Length*2,cy+Mathf.RoundToInt((r-12)*dy)-2,label,Cw);
        }
        float target=Mathf.DeltaAngle(heading,bug)*Mathf.Deg2Rad;
        if(Mathf.Abs(target)<=sweep){
            float dx=Mathf.Sin(target),dy=Mathf.Cos(target);
            for(int i=14;i<r-6;i+=8)Trace(cx+i*dx,cy+i*dy,cx+(i+4)*dx,cy+(i+4)*dy,Cm);
            int x=cx+Mathf.RoundToInt(r*dx),y=cy+Mathf.RoundToInt(r*dy);
            Trace(x-4*dy,y+4*dx,x-6*dx,y-6*dy,Cm);Trace(x+4*dy,y-4*dx,x-6*dx,y-6*dy,Cm);
        }
        Trace(cx,cy+9,cx-5,cy-6,Cw);Trace(cx,cy+9,cx+5,cy-6,Cw);Trace(cx-5,cy-6,cx+5,cy-6,Cw);
        Word(cx-12,114,(Mathf.RoundToInt(heading)%360).ToString("000"),Cw,2);
        Word(cx-55,115,"GS "+kt,Cg);Word(cx+30,115,"TRUE",Cg);
        Word(cx-55,5,"HDG "+bug.ToString("000"),Cm);
        Word(cx+30,5,rose?"ROSE":"ARC",Cg);
    }

    // All dial angles are measured clockwise from the top of the case.
    void ClTick(int x,int y,float degrees,int radius,int length,int color)
    {
        float a=degrees*Mathf.Deg2Rad,dx=Mathf.Sin(a),dy=Mathf.Cos(a);
        Trace(x+radius*dx,y+radius*dy,x+(radius-length)*dx,y+(radius-length)*dy,color);
    }
    void ClMark(int x,int y,float degrees,int radius,string mark,int color)
    {
        float a=degrees*Mathf.Deg2Rad;
        Word(x+Mathf.RoundToInt(radius*Mathf.Sin(a))-2*mark.Length,y+Mathf.RoundToInt(radius*Mathf.Cos(a))-2,mark,color);
    }
    void ClHand(int x,int y,float degrees,int radius)
    {
        ClTick(x,y,degrees,radius,radius+6,Knob);
        ClTick(x,y,degrees,radius,radius/2,Cw);
        Fill(x-3,y-3,7,7,0x69737a);Fill(x-1,y-1,3,3,0x283339);
    }
    void ClAnalogue(int eas,int ft,int rate,float heading)
    {
        const int y=176;
        // EAS, a drum altimeter, a heading card with parked bearing pointers,
        // and the two-sided rate-of-climb scale.
        for(int i=0;i<4;i++){
            int x=48+i*96;
            Arc(x,y,44,0,Tau,0x606970);
            if(i<2){
                for(int j=0;j<50;j++){
                    float a=i==0?-148+296*j/50f:7.2f*j;
                    ClTick(x,y,a,42,j%5==0?7:3,Knob);
                    if(j%5==0)ClMark(x,y,a,29,(i==0?j*10:j/5).ToString(),Cw);
                }
                if(i==0){
                    ClTick(x,y,148,42,7,Knob);
                    ClMark(x,y,148,29,"500",Cw);
                    Word(x-12,y+12,"EAS KT",Knob);
                    ClHand(x,y,-148+296*Mathf.Clamp01(eas/500f),40);
                    Word(x-12,y-18,eas.ToString("000"),Cw,2);
                }else{
                    Word(x-6,y+12,"ALT",Knob);
                    ClHand(x,y,360*Mathf.Repeat(ft/1000f,1),41);
                    Fill(x-21,y-18,43,13,0x273035);
                    Word(x-19,y-16,Mathf.Clamp(ft,-9999,99999).ToString(ft<0?"0000":"00000"),Cw,2);
                }
            }else if(i==2){
                for(int j=0;j<72;j++){
                    float a=j*5-heading;
                    ClTick(x,y,a,42,j%6==0?7:3,Knob);
                    if(j%6==0)ClMark(x,y,a,29,j==0?"N":j==18?"E":j==36?"S":j==54?"W":(j/2).ToString(),Cw);
                }
                Fill(x-1,y+35,3,9,Ca);
                Word(x-11,y-5,(Mathf.RoundToInt(heading)%360).ToString("000"),Cw,2);
                Word(x-8,y-17,"TRUE",Knob);
            }else{
                for(int j=-24;j<=24;j++){
                    float a=-90+j*6;
                    ClTick(x,y,a,42,j%4==0?7:3,Knob);
                    if(j%4==0)ClMark(x,y,a,29,(Mathf.Abs(j)/4).ToString(),Cw);
                }
                Word(x-11,y+12,"X1000",Knob);Word(x-12,y-16,"FT/MIN",Knob);
                ClHand(x,y,-90+144*Mathf.Clamp(rate/6000f,-1,1),40);
            }
        }
    }

    void ClPowerGauge(int x,int y,int i,float n1)
    {
        string label=i==0?"N1":i==1?"EGT":i==2?"N2":"KG/H";
        int limit=i==1?1000:i==3?6000:120;
        int count=i==1?25:30;
        for(int j=0;j<=count;j++){
            float a=-140+282f*j/count;
            ClTick(x,y,a,35,j%5==0?6:2,Knob);
            if(j%5==0)ClMark(x,y,a,23,(j*limit/(i==3?30000:count)).ToString(),Cw);
        }
        Word(x-label.Length*2,y+9,label,Knob);
        if(i==3)Word(x-10,y-27,"X1000",Knob);
        float v=i==0?Mathf.Clamp01(n1)*100:i==3?clFuelKgPerHour:-1;
        if(v>=0){
            ClHand(x,y,-140+282*Mathf.Clamp01(v/limit),34);
            string value=i==0?v.ToString("F1",CultureInfo.InvariantCulture):Mathf.RoundToInt(v).ToString();
            Fill(x-14,y-14,29,9,0x202628);Word(x-value.Length*2,y-12,value,Cw);
        }else Word(x-6,y-9,"---",Ca);
    }
    void ClSystemGauge(int x,int i)
    {
        const int y=32;
        string label=i==0?"OIL P":i==1?"OIL T":i==2?"QTY":"VIB";
        for(int j=0;j<=20;j++)ClTick(x,y,-136+13.6f*j,27,j%5==0?6:2,Knob);
        Word(x-2*label.Length,y+3,label,Knob);
        Word(x-6,y-8,"---",Ca);
    }
}
