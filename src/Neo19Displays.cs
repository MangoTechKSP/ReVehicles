using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

internal sealed partial class Jet
{
    Mesh neo19Mesh;
    List<Vector2> neo19Uv;
    bool neo19Left,neo19Right;
    int neo19Ecam;

    internal void Neo19Action(Command action,int sign)
    {
        if(!neoSystems)return;
        switch(action){
            case Command.Neo19TransferL:neo19Left=!neo19Left;break;
            case Command.Neo19TransferR:neo19Right=!neo19Right;break;
            case Command.Neo19EcamTransfer:neo19Ecam=Mathf.Clamp(neo19Ecam+sign,-1,1);break;
            default:return;
        }
        Neo19Route();
        nextInstrument=0;
    }

    void Neo19PrimaryScreens(System.Action<Vector3,float,float,int,int,int,int,float> screen)
    {
        // First five quads can change their sources without rebuilding any instruments.
        for(int s=-1;s<=1;s+=2){
            screen(V(s*.662f,.161f,18.085f),.249f,.211f,s<0?0:960,0,320,240,0);
            screen(V(s*.363f,.161f,18.085f),.249f,.211f,640,0,320,240,0);
        }
        screen(V(0,CeoLower,CeoDisplayZ),.16f,.132f,480,0,160,160,0);
        screen(BusFms(0,.0615f,.111f,.0556f),.015f,.015f,566,166,32,32,BusTilt);
    }

    void Neo19Route()
    {
        if(!neo19Mesh)return;
        void Route(int unit,int x,int y,int w,int h){
            for(int j=0;j<4;j++){
                int u=j/2,v=j==1||j==2?1:0;
                neo19Uv[4*unit+j]=new Vector2((x+.5f+u*(w-1))/W,(y+.5f+v*(h-1))/H);
            }
        }
        for(int side=0;side<2;side++){
            int pfd=(side==0?neo19Left:neo19Right)?1:0;
            Route(2*side+pfd,960*side,0,320,240);
            int nd=2*side+1-pfd;
            if(neo19Ecam==2*side-1)Route(nd,480,0,160,160);
            else Route(nd,640,0,320,240);
        }
        if(neo19Ecam!=0)Route(4,400,160,160,80);
        else Route(4,480,0,160,160);
        neo19Mesh.SetUVs(0,neo19Uv);
    }

    void Neo19Readouts(int feet,float heading,float pitch,float sin,float cos)
    {
        ClassicStandby(feet,pitch,sin,cos);
        if(neo19Ecam!=0)Word(441,195,"ECAM ON ND",Cw,2);
        Fill(566,166,32,32,Knob);
        float a=neo19Ecam*54*Mathf.Deg2Rad;
        int dx=Mathf.RoundToInt(15*Mathf.Sin(a)),dy=Mathf.RoundToInt(15*Mathf.Cos(a));
        for(int k=-2;k<=2;k++)Trace(582+k,182,582+k+dx,182+dy,Cb);
    }

    float NeoLeadingAngle(float travel)=>27*(acf?JetModel.AcfSlat(travel):JetModel.NeoSlat(travel));
    float NeoTrailingAngle(float travel,float cleanOne)=>acf?JetModel.AcfTrailing(travel,cleanOne):
        a319n?JetModel.A318Trailing(travel,cleanOne):JetModel.NeoTrailing(travel,cleanOne);

    void Neo19Warning(float n1,bool ap,string flap)
    {
        Word(328,148,CeoEngineType,Cw);
        if(!enginesOn)Word(437,148,"ENG OFF",Ca);
        Word(393,117,"N1",Cc,2);
        Word(393,77,"FF",Cc,2);
        Word(393,69,"KG/H",Cw);
        bool valid=clFuelKgPerHour>=0&&clFuelKgPerHour<float.PositiveInfinity;
        string flow=valid?Mathf.RoundToInt(clFuelKgPerHour).ToString():"---";
        string fan=(100*n1).ToString("F1",CultureInfo.InvariantCulture);
        // Both engines use the same spool and an equal share of measured flow.
        for(int i=0;i<2;i++){
            int x=356+i*88;
            Arc(x,111,30,-.38f,Mathf.PI+.38f,Cw);
            for(int j=0;j<=10;j++){
                float a=Mathf.Lerp(Mathf.PI+.38f,-.38f,j*.1f);
                int r=j%2==0?25:28;
                Trace(x+r*Mathf.Cos(a),111+r*Mathf.Sin(a),x+30*Mathf.Cos(a),111+30*Mathf.Sin(a),Cw);
            }
            float needle=Mathf.Lerp(Mathf.PI+.38f,-.38f,Mathf.Clamp01(n1));
            Trace(x,111,x+29*Mathf.Cos(needle),111+29*Mathf.Sin(needle),Cg);
            Fill(x-21,92,44,15,0x334555);Fill(x-20,93,42,13,Cb);
            Word(x-fan.Length*4,95,fan,Cg,2);
            Word(x-flow.Length*4,74,flow,valid?Cg:Ca,2);
        }
        Word(327,55,"S",Cw,2);Word(465,55,"F",Cw,2);
        float slatScale=32/NeoLeadingAngle(1),flapScale=32/NeoTrailingAngle(1,0);
        for(int i=0;i<5;i++){
            Fill(375-Mathf.RoundToInt(slatScale*NeoLeadingAngle(i*.25f)),60,3,3,Cw);
            Fill(420+Mathf.RoundToInt(flapScale*NeoTrailingAngle(i*.25f,0)),60,3,3,Cw);
        }
        int slat=375-Mathf.RoundToInt(slatScale*NeoLeadingAngle(indicatedFlaps));
        int trail=420+Mathf.RoundToInt(flapScale*NeoTrailingAngle(indicatedFlaps,acfCleanOne));
        int color=flap=="TRANS"?Cc:Cg;
        Trace(376,54,slat,54,color);Trace(slat,54,slat-4,49,color);
        Trace(420,54,trail,54,color);Trace(trail,54,trail+4,49,color);
        Word(400-flap.Length*4,53,flap,color,2);
        Trace(324,44,475,44,0x506270);
        if(caution=="STALL"||caution=="GEAR")Word(325,28,caution,caution=="STALL"?0xe73828:Ca,2);
        else if(ClassicOpen)Word(325,28,"DOOR",Ca,2);
        if(indicatedSpoilers>.03f)Word(404,28,"SPEED BRK",Ca,2);
        Word(325,8,parked?"PARK BRK":ap?"AP 1":"MANUAL",parked?Ca:Cw,2);
    }
}
