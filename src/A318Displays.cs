using UnityEngine;
using System.Globalization;

internal sealed partial class Jet
{
    // Caption for the controller's height-triggered aural cues. The
    // supplemental text is for the player, not an Airbus FMA mode.
    internal string steepCue="";

    void A318Screens(System.Action<Vector3,float,float,int,int,int,int,float> screen)
    {
        screen(A318Isis,.066f,.067f,320,160,80,80,0);
        screen(A318Compass,.072f,.072f,400,160,80,80,0);
        screen(A318SteepKey+V(0,-.0012f,.008f),.029f,.012f,488,170,58,24,-90);
    }

    void A318Standby(int feet,float heading,float pitch,float sin,float cos)
    {
        ClassicStandby(feet,pitch,sin,cos);
        // Rotate the compass card, leaving bearing pointers absent without
        // a radio navigation feed. The source heading is true, not magnetic.
        const int x=440,y=200;
        for(int i=0;i<72;i++){
            float a=(i*5-heading)*Mathf.Deg2Rad;
            float u=Mathf.Sin(a),v=Mathf.Cos(a);
            int r=i%2==0?30:33;
            Trace(x+u*r,y+v*r,x+u*36,y+v*36,Knob);
            if(i%6!=0)continue;
            string t=i==0?"N":i==18?"E":i==36?"S":i==54?"W":(i/2).ToString();
            Word(x+Mathf.RoundToInt(u*24)-t.Length*2,y+Mathf.RoundToInt(v*24)-2,t,Cw);
        }
        Fill(439,230,3,8,Ca);
        Word(429,200,(Mathf.RoundToInt(heading)%360).ToString("000"),Knob,2);
        Word(432,190,"TRUE",Knob);
        Fill(488,170,58,24,0x121a20);
        Word(506,175,"ON",steepSelected?Cg:0x303b3b,3);
        if(steepCue=="STANDBY"||steepCue=="FLARE"){
            for(int s=0;s<2;s++){
                int left=s*960+228;
                Fill(left,216,90,23,0x181f2a);
                Word(left+46-6*steepCue.Length,220,steepCue,Cw,3);
            }
        }
    }

    void A318EngineWarning(float n1,bool ap,string flap)
    {
        Word(329,148,CeoEngineType,Cw);
        if(!enginesOn)Word(420,148,"ENG OFF",Ca);
        Word(393,112,"N1",Cc,2);
        for(int i=0;i<2;i++){
            int x=355+i*90;
            Arc(x,105,30,-.38f,Mathf.PI+.38f,Cw);
            for(int j=0;j<=10;j++){
                float a=Mathf.Lerp(Mathf.PI+.38f,-.38f,j*.1f);
                int r=j%2==0?25:28;
                Trace(x+r*Mathf.Cos(a),105+r*Mathf.Sin(a),x+30*Mathf.Cos(a),105+30*Mathf.Sin(a),j==10?Ca:Cw);
            }
            float needle=Mathf.Lerp(Mathf.PI+.38f,-.38f,Mathf.Clamp01(n1));
            Trace(x,105,x+28*Mathf.Cos(needle),105+28*Mathf.Sin(needle),Cg);
            Fill(x-21,86,44,15,0x334555);Fill(x-20,87,42,13,Cb);
            string value=(n1*100).ToString("F1",CultureInfo.InvariantCulture);
            Word(x-value.Length*4,89,value,Cg,2);
        }
        Word(328,63,"S",Cw,2);Word(465,63,"F",Cw,2);
        for(int k=0;k<5;k++){
            Fill(375-Mathf.RoundToInt(32*JetModel.NeoSlat(k*.25f)),67,3,3,Cw);
            Fill(420+Mathf.RoundToInt(.8f*JetModel.A318Trailing(k*.25f)),67,3,3,Cw);
        }
        int slat=375-Mathf.RoundToInt(32*JetModel.NeoSlat(indicatedFlaps));
        int trail=420+Mathf.RoundToInt(.8f*JetModel.A318Trailing(indicatedFlaps,acfCleanOne));
        int color=flap=="TRANS"?Cc:Cg;
        Trace(376,61,slat,61,color);Trace(slat,61,slat-4,56,color);
        Trace(420,61,trail,61,color);Trace(trail,61,trail+4,56,color);
        Word(400-flap.Length*4,63,flap,color,2);
        Trace(324,51,475,51,0x506270);
        // The green memo confirms selection. Deployment is shown separately
        // by the speed-brake line and measured travel on the F/CTL page.
        if(steepSelected)Word(395,36,"STEEP APPR",Cg,2);
        if(steepActive)Word(404,22,"SPEED BRK",Cg,2);
        else if(indicatedSpoilers>.03f)Word(404,22,"SPEED BRK",Ca,2);
        if(caution=="STALL"||caution=="GEAR")Word(325,36,caution,caution=="STALL"?0xe73828:Ca,2);
        else if(ClassicOpen)Word(325,36,"DOOR",Ca,2);
        else if(steepSelected)Word(325,36,indicatedGear>.999f?"GEAR DN":"GEAR",indicatedGear>.999f?Cg:Cc,2);
        if(steepSelected)Word(325,22,flap=="FULL"?"FLAP FULL":"FLAPS",flap=="FULL"?Cg:Cc,2);
        Word(325,7,parked?"PARK BRK":ap?"AP 1":"MANUAL",parked?Ca:Cw,2);
    }
    void A318EnginePage(float n1)
    {
        bool valid=clFuelKgPerHour>=0&&clFuelKgPerHour<float.PositiveInfinity;
        string flow=valid?Mathf.RoundToInt(clFuelKgPerHour).ToString():"---";
        for(int i=0;i<2;i++){
            int x=510+i*100;
            Word(x-19,114,i==0?"ENG 1":"ENG 2",Cw,2);
            string value=(n1*100).ToString("F1",CultureInfo.InvariantCulture);
            Word(x-value.Length*4,89,value,Cg,2);
            Word(x-flow.Length*4,61,flow,valid?Cg:Ca,2);
            Word(x-11,29,Mathf.RoundToInt(100*leverThrust).ToString("000"),Cg,2);
        }
        Word(553,89,"N1",Cc,2);
        Word(553,61,"FF",Cc,2);
        Word(552,50,"KG/H",Cw);
        Word(549,29,"THR",Cc,2);
    }
    void A318FlightPage(string flap)
    {
        for(int s=-1;s<=1;s+=2){
            int x=560+64*s;
            Word(x-10,114,"AIL",Cw,2);
            Trace(x,65,x,105,Cw);Trace(x-5,85,x+5,85,Cw);
            Fill(x-4,83+Mathf.RoundToInt(18*s*ceoRoll),9,4,Cg);
            for(int i=0;i<5;i++){
                int k=560+s*(10+9*i);
                // Same 48-degree mechanical stop and roll assistance as
                // Jet's inboard-to-outboard spoiler linkages on each side.
                int h=Mathf.RoundToInt(21*JetModel.A318Panel(indicatedSpoilers,ceoRoll,s,i,steepExtension));
                Fill(k-3,94,7,2,Cw);Word(k-1,85,(i+1).ToString(),Cw);
                if(h==0)continue;
                Trace(k,96,k,96+h,Cg);
                Trace(k-2,94+h,k,96+h,Cg);Trace(k+2,94+h,k,96+h,Cg);
            }
        }
        Word(545,69,"ELEV",Cw,2);
        Trace(532,60,588,60,Cw);
        Fill(558+Mathf.RoundToInt(26*ceoPitch),57,5,8,Cg);
        Word(490,39,"S / F",Cw,2);
        int slat=Mathf.RoundToInt(27*JetModel.NeoSlat(indicatedFlaps));
        int trail=Mathf.RoundToInt(JetModel.A318Trailing(indicatedFlaps,acfCleanOne));
        Word(551,39,slat+" / "+trail,flap=="TRANS"?Cc:Cg,2);
        if(steepSelected||steepExtension>.001f){
            Word(490,16,"STEEP 3+4",Cw,2);
            Word(577,16,Mathf.RoundToInt(steepExtension*30)+" DEG",steepActive?Cg:Cc,2);
        }else{
            Word(490,16,"SPLR",Cw,2);
            Word(566,16,Mathf.RoundToInt(100*indicatedSpoilers)+" PCT",Cg,2);
        }
    }
}
