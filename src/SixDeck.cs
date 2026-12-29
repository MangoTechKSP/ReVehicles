using UnityEngine;
using System.Collections.Generic;

// 737-600 flight deck with ISFD above a separate heading card. The two
// lower selectors address one physical DU. PFD/ND inputs are common.
internal sealed partial class Jet
{
    int sixLeft,sixRight,sixLowerLeft,sixLowerRight;
    bool sixWaitLeft,sixWaitRight;
    Mesh sixMesh;
    List<Vector2> sixUv;
    Transform sixClipLeft,sixClipRight;
    int sixLineLeft,sixLineRight;
    static Vector3 SixRmi=>V(NGStandbyX,.126f,18.077f);
    static Vector3 SixKnob(int s,bool main)=>V((main?.608f:.51f)*s,.356f,18.102f);

    void SixCompass()
    {
        var p=SixRmi;
        CastPanel(Plate,p+V(0,0,.014f),V(.101f,.104f,.023f),Quaternion.identity,.006f);
        Rod(Trim,p+V(0,0,.005f),p+V(0,0,.0019f),.045f,28);
        Rod(Guard,p+V(0,0,.002f),p+V(0,0,.0003f),.043f,32);
        RoundMask(p,.039f);
        for(int s=-1;s<=1;s+=2){
            Fastener(p+V(.043f*s,.044f,.0018f),.003f);
            var knob=p+V(.039f*s,-.042f,.002f);
            Rod(Trim,knob,knob-V(0,0,.01f),.008f,14);
            Box(Knob,knob-V(0,0,.011f),V(.008f,.014f,.006f),Quaternion.Euler(0,0,s*24));
        }
        Legend("STANDBY",V(NGStandbyX,.352f,18.096f),.008f);
        Legend("ISFD    RMI",V(NGStandbyX,.333f,18.096f),.0066f);
    }

    void SixSelectors(int s,Vector3 panel)
    {
        for(int a=-1;a<=1;a+=2)for(int b=-1;b<=1;b+=2)
            Fastener(panel+V(.093f*a,.031f*b,-.0195f),.0027f);
        Box(Trim,panel-V(0,0,.0196f),V(.001f,.061f,.0008f));
        for(int i=0;i<2;i++){
            bool main=i==0;
            var k=SixKnob(s,main);
            Legend(main?"MAIN PANEL DUS":"LOWER DU",k+V(0,.0364f,0),.0055f);
            Legend("NORM",k+V(0,.0268f,0),.0048f);
            Legend(main?"OUTBD":"ENG",k+V(-.029f,.016f,0),.0048f);
            Legend(main?"PFD":"PRI",k+V(-.029f,.009f,0),.0048f);
            Legend(main?"ENG PRI":"ND",k+V(.031f,.016f,0),.0048f);
            if(main){
                Legend("PFD",k+V(.031f,-.008f,0),.0052f);
                Legend("MFD",k+V(.012f,-.024f,0),.0052f);
                Legend("INBD",k+V(.033f,-.021f,0),.0047f,Knob);
            }
            for(int n=-1;n<=(main?3:1);n++){
                var r=Quaternion.Euler(0,0,-55*n);
                Box(Letter,k+r*V(0,.02f,-.0004f),V(.0017f,.005f,.001f),r);
            }
            Rod(Guard,k,k-V(0,0,.004f),.017f,24);
            Rod(Trim,k-V(0,0,.004f),k-V(0,0,.009f),.014f,20);
            Rod(Knob,k-V(0,0,.009f),k-V(0,0,.027f),.0126f,20);
            for(int n=0;n<16;n++){
                var r=Quaternion.Euler(0,0,22.5f*n);
                Box(Knob,k+r*V(0,.0126f,-.017f),V(.0021f,.0014f,.014f),r);
            }
            var cmd=main?(s<0?Command.SixMainL:Command.SixMainR):(s<0?Command.SixLowerL:Command.SixLowerR);
            Hot(cmd,(s<0?"Captain ":"F/O ")+(main?"MAIN PANEL DUs":"LOWER DU"),
                k-V(0,0,.021f),V(.049f,.046f,.027f));
        }
    }

    static Vector3 SixTab(int line)=>V(.048f,.064f-.016f*line,-.075f);
    void SixCardSlider(int i,Vector3 hub)
    {
        var p=hub+SixTab(0);
        var clip=Begin(i==0?"Captain checklist marker":"First officer checklist marker",yokes[i],p,hub);
        if(i==0)sixClipLeft=clip;else sixClipRight=clip;
        Rod(Guard,p+V(0,0,.005f),p-V(0,0,.002f),.0083f,16);
        Rod(0xffc021,p-V(0,0,.002f),p-V(0,0,.007f),.007f,16);
        Box(0xffc021,p+V(-.009f,0,-.004f),V(.009f,.002f,.004f));
    }

    // The six display quads are emitted first. Remap just their UVs after
    // a switch movement, with no texture copies or per-frame mesh rebuilds.
    void SixScreens(System.Action<Vector3,float,float,int,int,int,int,float> screen)
    {
        for(int s=-1;s<=1;s+=2){
            screen(V(s*NGOut,NGRow,NGFace),.238f,.226f,0,0,320,240,0);
            screen(V(s*NGIn,NGRow,NGFace),.238f,.226f,640,0,320,240,0);
        }
        screen(V(0,NGRow,NGFace),.238f,.206f,320,0,320,240,0);
        screen(NGLower(0,0,.043f),.21f,.191f,960,0,320,240,NGTilt);
        screen(ErIsfd,.077f,.082f,1284,162,152,154,0);
        screen(SixRmi,.078f,.078f,1136,257,62,62,0);
        for(int j=0;j<4;j++)
            screen(SixKnob(j<2?-1:1,j%2==0)-V(0,0,.0273f),.017f,.017f,1284+j*39,5,34,34,0);
    }

    enum SixPage { Off=-1, Pfd, Primary, Nd, Mfd }
    SixPage SixSource(int unit)
    {
        bool engineBelow=sixLowerLeft<0||sixLowerRight<0;
        if(unit==4)return engineBelow||sixLeft==1||sixRight==1?SixPage.Off:SixPage.Primary;
        if(unit==5)return engineBelow?SixPage.Primary:
            sixLowerLeft>0||sixLowerRight>0?SixPage.Nd:SixPage.Mfd;
        int main=unit<2?sixLeft:sixRight;
        if(unit%2==0)return main==2?SixPage.Off:SixPage.Pfd;
        switch(main){
            case -1:return SixPage.Off;
            case 0:return SixPage.Nd;
            case 1:return SixPage.Primary;
            case 2:return SixPage.Pfd;
            default:return (unit<2?sixWaitLeft:sixWaitRight)?SixPage.Off:SixPage.Mfd;
        }
    }
    void SixRoute()
    {
        if(!sixMesh)return;
        for(int i=0;i<6;i++){
            var page=SixSource(i);
            for(int j=0;j<4;j++){
                int u=j/2,v=j==1||j==2?1:0;
                sixUv[4*i+j]=page==SixPage.Off?new Vector2(1435.5f/W,148.5f/H):
                    new Vector2((320*(int)page+.5f+319*u)/W,(.5f+239*v)/H);
            }
        }
        sixMesh.SetUVs(0,sixUv);
    }

    internal void SixAction(Command action,int step)
    {
        if(!six)return;
        switch(action){
            case Command.SixMainL:
                if(sixLeft<3&&sixLeft+step>=3)sixWaitLeft=true;
                sixLeft=Mathf.Clamp(sixLeft+step,-1,3);break;
            case Command.SixMainR:
                if(sixRight<3&&sixRight+step>=3)sixWaitRight=true;
                sixRight=Mathf.Clamp(sixRight+step,-1,3);break;
            case Command.SixLowerL:sixLowerLeft=Mathf.Clamp(sixLowerLeft+step,-1,1);break;
            case Command.SixLowerR:sixLowerRight=Mathf.Clamp(sixLowerRight+step,-1,1);break;
            case Command.SixCardL:
                sixLineLeft=Mathf.Clamp(sixLineLeft+step,0,5);
                if(sixClipLeft)sixClipLeft.localPosition=SixTab(sixLineLeft);
                return;
            case Command.SixCardR:
                sixLineRight=Mathf.Clamp(sixLineRight+step,0,5);
                if(sixClipRight)sixClipRight.localPosition=SixTab(sixLineRight);
                return;
            default:return;
        }
        SixRoute();
        nextInstrument=0;
    }
    void SixMfd(Command action)
    {
        var page=action==Command.NgEng?LowerPage.Engine:LowerPage.System;
        bool waiting=(sixLeft==3&&sixWaitLeft)||(sixRight==3&&sixWaitRight);
        lowerPage=lowerPage==page&&!waiting?LowerPage.Blank:page;
        sixWaitLeft=sixWaitRight=false;
        SixRoute();
    }
    void SixPointers()
    {
        for(int j=0;j<4;j++){
            int n=j==0?sixLeft:j==1?sixLowerLeft:j==2?sixRight:sixLowerRight;
            int x=1301+j*39;
            float a=n*55*Mathf.Deg2Rad;
            Fill(x-17,5,34,34,Knob);
            for(int u=-1;u<=1;u++)
                Trace(x+u,22,x+u+15*Mathf.Sin(a),22+15*Mathf.Cos(a),Cb);
        }
    }
    void SixNavigation(float heading,int bug,int knots,bool ap)
    {
        // Heading-up, true reference. No invented fixes, bearings or track.
        const int x=800,y=30;
        int actual=Mathf.RoundToInt(Mathf.Repeat(heading,360))%360;
        Word(659,216,"GS "+knots,Cw,2);
        Word(746,216,"HDG "+actual.ToString("000"),Cw,2);
        Word(821,216,"TRUE",Cg,2);
        Trace(773,211,805,211,Cw);
        for(int i=1;i<=3;i++)Arc(x,y,47*i,.53f,Mathf.PI-.53f,i==3?Cw:0x35546c);
        for(int n=0;n<72;n++){
            float delta=Mathf.DeltaAngle(heading,n*5);
            if(Mathf.Abs(delta)>59)continue;
            float a=delta*Mathf.Deg2Rad,dx=Mathf.Sin(a),dy=Mathf.Cos(a);
            int radius=n%2==0?132:136;
            Trace(x+radius*dx,y+radius*dy,x+141*dx,y+141*dy,Cw);
            if(n%2==0)Word(x+Mathf.RoundToInt(155*dx)-7,y+Mathf.RoundToInt(155*dy)-4,(n/2).ToString("00"),Cw,2);
        }
        for(int r=48;r<132;r+=12)Trace(x,r,x,r+5,Cw);
        Trace(x,171,x-5,178,Cw);Trace(x,171,x+5,178,Cw);
        float diff=Mathf.DeltaAngle(heading,bug);
        if(Mathf.Abs(diff)<59){
            float t=diff*Mathf.Deg2Rad,dx=Mathf.Sin(t),dy=Mathf.Cos(t);
            float u=x+141*dx,v=y+141*dy;
            Trace(u-7*dy,v+7*dx,u-5*dx,v-5*dy,Cm);
            Trace(u+7*dy,v-7*dx,u-5*dx,v-5*dy,Cm);
            if(ap)for(int r=18;r<128;r+=14)Trace(x+r*dx,y+r*dy,x+(r+8)*dx,y+(r+8)*dy,Cm);
        }
        Trace(x,y+11,x-7,y-7,Cw);Trace(x,y+11,x+7,y-7,Cw);Trace(x-7,y-7,x+7,y-7,Cw);
        Word(661,9,"SEL "+bug.ToString("000"),Cm,2);
        if(ap)Word(862,9,"HDG HOLD",Cg,2);
    }
}
