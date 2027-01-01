using UnityEngine;
using System;

internal sealed partial class Jet
{
    // Six button lamps share the main atlas. Move their quads only while
    // a key travels. Keeping them on the fixed panel makes a light float
    // off the side of its cap when viewed from a pilot seat.
    int maxLensIndex;
    Mesh maxLensMesh;
    System.Collections.Generic.List<Vector3> maxLensPoints;
    static readonly MaxKey[] maxLampKey={MaxKey.SelectSpeed,MaxKey.SelectHeading,
        MaxKey.HoldAlt,MaxKey.Vs,MaxKey.CmdA,MaxKey.CmdB};
    void MoveMaxLenses()
    {
        if(!maxLensMesh||maxLensPoints==null)return;
        bool changed=false;
        for(int i=0;i<maxLampKey.Length;i++){
            int index=maxLensIndex+4*i;
            float z=maxControls[(int)maxLampKey[i]].localPosition.z-.00776f;
            if(Mathf.Abs(maxLensPoints[index].z-z)<.000004f)continue;
            for(int j=0;j<4;j++){
                Vector3 p=maxLensPoints[index+j];
                p.z=z;maxLensPoints[index+j]=p;
            }
            changed=true;
        }
        if(changed)maxLensMesh.SetVertices(maxLensPoints);
    }
    void MaxWindows(Action<Vector3,float,float,int,int,int,int,float> screen)
    {
        for(int i=0;i<6;i++){
            int slot=i<3?i:i-3;
            screen(MaxP(maxGlassX[i],.502f,.0057f),maxGlassW[i],.021f,slot*140,243+36*(i/3),136,34,0);
        }
        float[] x={-.268f,-.23f,-.065f,.046f,.101f,.235f,.274f};
        for(int i=0;i<x.Length;i++){
            float y=i==0?.5f:i>4?.488f:.417f;
            screen(MaxP(x[i],y,i==0?.0012f:.01676f),i==0?.015f:.022f,.0045f,1070+i*28,268,25,8,0);
        }
    }
    // Segmented white displays. Digit strokes share the instrument atlas
    // and do not require any per-digit renderers or additional materials.
    void MaxNumber(int pane,string value)
    {
        int left=pane%3*140,row=243+36*(pane/3);
        Fill(left,row,136,34,0x0c0d10);
        int w=pane==0||pane==2||pane==5?30:17;
        int start=left+68-value.Length*(w+5)/2;
        for(int i=0;i<value.Length;i++){
            int x=start+i*(w+5);
            char c=value[i];
            const int lit=0xfff7ed;
            if(c=='.'){Fill(x+w-6,row+3,5,5,lit);continue;}
            if(c=='-'||c=='+'){
                Fill(x,row+15,w,3,lit);
                if(c=='+')Fill(x+w/2-1,row+9,3,15,lit);
                continue;
            }
            if(c<'0'||c>'9')continue;
            int mask=MaxSegments[c-'0'];
            for(int k=0;k<7;k++){
                int color=(mask&(1<<k))==0?0x191a1b:lit;
                if(k==0||k==3||k==6)
                    Fill(x+3,row+(k==0?28:k==3?3:15),w-6,3,color);
                else Fill(x+(k==1||k==2?w-3:0),row+(k==1||k==5?18:5),3,10,color);
            }
        }
    }
    static readonly int[] MaxSegments={63,6,91,79,102,109,125,7,127,111};
    static readonly string[] MaxPages={"APP","VOR","MAP","PLN"};
    void MaxIndications(float pitch,float bank,float climb,int kt,int ft,bool ap,int bug,float targetHeight)
    {
        var m=maxModes;
        int course=m.Heading<0?bug:m.Heading;
        int altitude=m.Altitude<0?Mathf.RoundToInt(targetHeight*MaxModes.Feet):m.Altitude;
        int cas=m.Knots<0?Mathf.Clamp(Mathf.RoundToInt(MaxCas),100,340):m.Knots;
        string speed=m.GroundMode?m.GroundKnots.ToString("000"):m.Mach>=0?"."+m.Mach.ToString("00"):cas.ToString("000");
        MaxNumber(0,m.CourseL.ToString("000"));
        MaxNumber(1,speed);
        MaxNumber(2,course.ToString("000"));
        MaxNumber(3,Mathf.Clamp(altitude,0,99999).ToString("00000"));
        MaxNumber(4,m.VerticalMode?(m.Vertical<0?"-":"+")+Math.Abs(m.Vertical).ToString("0000"):"");
        MaxNumber(5,m.CourseR.ToString("000"));
        for(int i=0;i<7;i++){
            bool active=i==0?m.Arm:i==1?ap&&m.Arm:i==2?ap:i==3?ap&&!m.VerticalMode&&Mathf.Abs(ft-altitude)<100:
                i==4?ap&&m.VerticalMode:ap&&(i==6)==m.Right;
            Fill(1070+i*28,268,25,8,active?0x92fc67:0x29312d);
            if(active)for(int n=0;n<6;n++)Fill(1072+i*28+n*4,268,1,8,0x579949);
        }
        for(int i=0;i<2;i++){
            var e=maxEfis[i];
            int x=960*i;
            bool fd=i==0?m.FdLeft:m.FdRight;
            bool active=ap||fd&&MaxGuided;
            if(active){
                Word(x+85,218,ap&&m.Arm?(m.GroundMode?"GS HOLD":m.SpeedLimited?"SPD LIM":"MCP SPD"):"",m.SpeedLimited?Ca:Cg,2);
                Word(x+154,218,"HDG SEL",Cg,2);
                Word(x+221,218,m.VerticalMode?(m.RateLimited?"V/S LIM":"V/S"):Mathf.Abs(ft-altitude)<100?"ALT HOLD":"ALT ACQ",m.VerticalMode&&m.RateLimited?Ca:Cg,2);
            }
            Word(x+27,202,m.GroundMode?"GS "+speed:speed,Cm,2);
            Word(x+243,202,altitude.ToString("00000"),Cm,2);
            if(active)Word(x+149,202,ap?"CMD":"F/D",Cg,2);
            if(fd&&MaxGuided){
                int px=x+160+Mathf.RoundToInt(Mathf.Clamp((MaxBankCue-bank)*1.22f,-45,45));
                int py=136+Mathf.RoundToInt(Mathf.Clamp((MaxPitchCue-pitch)*3,-42,42));
                Fill(px-1,95,3,82,Cm);Fill(x+116,py-1,88,3,Cm);
            }
            if(e.Fpv&&kt>5){
                var path=Mathf.Atan2(climb,kt/1.943844f)*Mathf.Rad2Deg;
                float a=bank*Mathf.Deg2Rad;
                float u=MaxDrift*3,v=(path-pitch)*3;
                int h=x+160+Mathf.RoundToInt(Mathf.Clamp(u*Mathf.Cos(a)-v*Mathf.Sin(a),-54,54));
                int y=136+Mathf.RoundToInt(Mathf.Clamp(u*Mathf.Sin(a)+v*Mathf.Cos(a),-50,50));
                Arc(h,y,5,0,Mathf.PI*2,Cw);
                Fill(h-13,y,8,2,Cw);Fill(h+6,y,8,2,Cw);Fill(h,y+5,2,6,Cw);
            }
            int baro=ft+(e.Baro-1013)*27;
            Word(x+236,44,e.Baro+" HPA",Cg,2);
            if(e.Metric)Word(x+178,202,Mathf.RoundToInt(baro/MaxModes.Feet)+" M",Cc,2);
            Word(x+15,22,"RADIO "+e.Minimum,MaxRadioFeet<e.Minimum?Ca:Cg,2);
            if(MaxRadioFeet<2500)Word(x+142,69,Mathf.RoundToInt(MaxRadioFeet).ToString(),Cw,2);
        }
    }
    void MaxNavigation(int i,float heading,int bug,int kt,int ft,bool ap)
    {
        int x=i==0?407:800;
        var e=maxEfis[i];
        int course=i==0?maxModes.CourseL:maxModes.CourseR;
        int range=maxRanges[e.Range];
        bool plan=e.Mode==3,rose=e.Mode!=2;
        int radius=i==0?75:rose?85:136,cy=rose?116:46;
        float reference=plan?0:heading;
        Word(x-74,221,MaxPages[e.Mode],Cg,2);
        Word(x-31,221,(Mathf.RoundToInt(heading)%360).ToString("000"),Cw,2);
        Word(x+16,221,"TRUE",Cg,2);
        for(int j=1;j<=3;j++)Arc(x,cy,j*radius/3,rose?0:.4f,rose?6.284f:2.74f,j==3?Cw:0x445267);
        for(int n=0;n<36;n++){
            float a=Mathf.DeltaAngle(reference,n*10);
            if(!rose&&Mathf.Abs(a)>65)continue;
            float u=Mathf.Sin(a*Mathf.Deg2Rad),v=Mathf.Cos(a*Mathf.Deg2Rad);
            int h=n%3==0?9:4;
            Trace(x+u*radius,cy+v*radius,x+u*(radius-h),cy+v*(radius-h),Cw);
            if(n%3==0)Word(x-4+Mathf.RoundToInt(u*(radius-16)),cy-2+Mathf.RoundToInt(v*(radius-16)),n.ToString("00"),Cw);
        }
        void Line(float target,float length,int c)
        {
            float a=Mathf.DeltaAngle(reference,target);
            if(!rose&&Mathf.Abs(a)>64)return;
            float b=a*Mathf.Deg2Rad;
            Trace(x,cy,x+Mathf.Sin(b)*length,cy+Mathf.Cos(b)*length,c);
        }
        if(e.Mode<=1){
            Line(course,radius-3,Cc);Line(course+180,radius-3,0x408095);
            Word(x-78,203,"CRS "+course.ToString("000"),Cc);
            Word(x+25,203,"NO NAV",Ca);
        }
        int selected=maxModes.Heading<0?bug:maxModes.Heading;
        if(ap||maxModes.Heading>=0)Line(selected,radius-2,Cm);
        if(e.Position||e.Mode==2)Line(heading+MaxDrift,Mathf.Clamp(kt/60f/range,0,1)*radius,Cg);
        float t=(heading-reference)*Mathf.Deg2Rad;
        float dx=Mathf.Sin(t),dy=Mathf.Cos(t);
        for(int sign=-1;sign<=1;sign+=2)
            Trace(x+dx*10,cy+dy*10,x-6*dx+5*sign*dy,cy-6*dy-5*sign*dx,Cw);
        Word(x-77,7,"GS "+kt,Cc,2);
        Word(x+9,7,range+" NM",Cw,2);
        if(e.Data)Word(x-74,21,"ALT "+ft+" FT",Cg,1);
        if(e.Position)Word(x+8,21,"TRK "+Mathf.RoundToInt(Mathf.Repeat(heading+MaxDrift,360))%360,Cg,1);
    }
}
