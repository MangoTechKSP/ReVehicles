using UnityEngine;

internal sealed partial class Jet
{
    internal MaxModes maxModes;
    internal float MaxCas, MaxMach, MaxDrift, MaxRadioFeet, MaxPitchCue, MaxBankCue;
    internal bool MaxGuided;
    Transform[] maxControls;
    Vector3[] maxRest;
    float[] maxTurns,maxPress;
    Transform[] maxAT;
    float[] maxATTime;
    internal void TapMax(MaxKey key,int sign)
    {
        int i=(int)key;
        if(maxControls==null||(uint)i>=maxControls.Length)return;
        if(MaxModes.Dial(key))maxTurns[i]=Mathf.Repeat(maxTurns[i]+sign*18,360);
        else maxPress[i]=Time.unscaledTime+.18f;
        if(key>=MaxKey.MinL)MaxEfisInput(key,sign);
    }
    internal void TapReleaseMax(int side)
    {
        if(maxATTime!=null&&(uint)side<2)maxATTime[side]=Time.unscaledTime+.2f;
    }
    static readonly float[] maxGlassX={-.318f,-.194f,-.065f,.056f,.158f,.321f};
    static readonly float[] maxGlassW={.045f,.081f,.044f,.078f,.08f,.045f};
    const int MaxMetal=0x414953,MaxInk=0xeeeade,MaxCase=0x191c21;
    const float MaxFace=17.970f;
    Vector3 MaxP(float x,float y,float d=0)=>V(x,y,MaxFace-d);
    void MaxFrame(MaxKey key,string title,Vector3 p,Vector3 hit)
    {
        int i=(int)key;
        var k=maxControls[i]=Begin("737 MAX "+key,cabin,p);
        maxRest[i]=p;
        Hot(Command.MaxMode,title,p,hit,k,i);
    }
    void MaxKeyCap(MaxKey key,float x,float y,string title,string name,float w=.033f,float h=.032f)
    {
        var p=MaxP(x,y,.009f);
        MaxFrame(key,name,p,V(w+.002f,h+.002f,.022f));
        if(key==MaxKey.VectorL||key==MaxKey.VectorR||key==MaxKey.MetricL||key==MaxKey.MetricR){
            Rod(0xa2a59e,p+V(0,0,.009f),p+V(0,0,.004f),.0103f,24);
            Rod(MaxCase,p+V(0,0,.004f),p-V(0,0,.005f),.0089f,24);
            return;
        }
        CastPanel(MaxCase,p,V(w,h,.014f),Quaternion.identity,.0026f);
        bool mcp=key<MaxKey.MinL;
        Legend(title,p+V(0,mcp?.004f:0,-.0074f),Mathf.Min(.0076f,w/(1.01f*title.Length)),MaxInk);
        if(mcp)Box(0x233e2c,p+V(0,-.008f,-.0074f),V(.022f,.004f,.0006f));
    }
    void MaxDial(MaxKey key,float x,float y,string name,float r=.014f,bool ivory=true)
    {
        var p=MaxP(x,y);
        MaxFrame(key,name,p-V(0,0,.016f),V(2*r+.005f,2*r+.005f,.036f));
        Dial(x,y,MaxFace,r,ivory?0xbcbbae:0x696964);
    }
    void MaxToggle(MaxKey key,float x,float y,string name)
    {
        var p=MaxP(x,y,.005f);
        MaxFrame(key,name,p,V(.023f,.028f,.026f));
        Rod(0xabb0b1,p,p-V(0,0,.016f),.0031f,18);
        Rod(0xe0e2df,p-V(0,0,.011f),p-V(0,0,.021f),.0044f,22);
        Rod(0xcaccbd,p-V(0,0,.021f),p-V(0,0,.022f),.0038f,22);
    }
    void MaxSelectors()
    {
        var n=(int)MaxKey.Count;
        maxModes=new MaxModes();
        maxControls=new Transform[n];maxRest=new Vector3[n];
        maxTurns=new float[n];maxPress=new float[n];
        maxAT=new Transform[2];maxATTime=new float[2];
        CastPanel(MaxMetal,MaxP(0,.464f,-.026f),V(.764f,.129f,.052f),Quaternion.identity,.004f);
        string[] title={"COURSE","IAS/MACH","HEADING","ALTITUDE","VERT SPEED","COURSE"};
        for(int i=0;i<6;i++){
            float x=maxGlassX[i];
            Legend(title[i],MaxP(x,.522f,.0008f),.0071f,MaxInk);
            CastPanel(0x21262c,MaxP(x,.502f,.002f),V(maxGlassW[i]+.008f,.028f,.006f),Quaternion.identity,.0026f);
        }
        void Fixed(float x,float y,string label,float w=.033f,float h=.032f)
        {
            var p=MaxP(x,y,.005f);
            CastPanel(MaxCase,p,V(w,h,.01f),Quaternion.identity,.002f);
            Legend(label,p+V(0,.004f,-.0055f),Mathf.Min(.0074f,w/(1.01f*label.Length)),0xb7b8b2);
            Box(0x26382d,p+V(0,-.008f,-.0054f),V(.021f,.004f,.0008f));
        }
        Fixed(-.114f,.503f,"VNAV");Fixed(-.114f,.425f,"LVL CHG");
        Fixed(-.012f,.503f,"LNAV");Fixed(-.012f,.464f,"VOR LOC");Fixed(-.012f,.425f,"APP");
        Fixed(-.269f,.425f,"N1");Fixed(.235f,.457f,"CWS");Fixed(.274f,.457f,"CWS");
        Legend("A/P ENGAGE",MaxP(.254f,.522f,.001f),.0066f,MaxInk);
        Legend("A",MaxP(.214f,.521f,.001f),.0064f,MaxInk);
        Legend("B",MaxP(.29f,.521f,.001f),.0064f,MaxInk);
        Legend("DISENGAGE",MaxP(.254f,.433f,.001f),.0069f,MaxInk);
        Box(0x242934,MaxP(.254f,.415f,.002f),V(.091f,.024f,.005f));
        for(int s=-1;s<=1;s+=2){
            for(int i=-1;i<=1;i+=2)Fastener(MaxP(.37f*s,.464f+i*.052f,.001f),.0053f);
            float x=s<0?-.3f:.306f;
            Legend("F/D",MaxP(x,.447f,.001f),.0073f,MaxInk);
            Legend("ON",MaxP(x,.438f,.001f),.0053f,MaxInk);
            Legend("OFF",MaxP(x,.406f,.001f),.0056f,MaxInk);
            Box(Trim,MaxP(x,.423f,.001f),V(.013f,.019f,.004f));
            Box(MaxCase,MaxP(x,.423f,.003f),V(.01f,.016f,.003f));
            var ma=MaxP(x,.475f);
            Rod(MaxCase,ma,ma-V(0,0,.002f),.0067f,20);
            Legend("MA",ma-V(0,0,.0024f),.0054f,0xb4ba6b);
            Box(MaxMetal,MaxP(.493f*s,.464f,-.025f),V(.213f,.124f,.05f));
        }
        Legend("A/T",MaxP(-.268f,.521f,.001f),.0082f,MaxInk);
        Legend("ARM",MaxP(-.268f,.511f,.001f),.007f,MaxInk);
        Legend("OFF",MaxP(-.268f,.452f,.001f),.0066f,MaxInk);
        var at=MaxP(-.268f,.476f);
        Rod(0x772f27,at,at-V(0,0,.006f),.0081f,20);
        Legend("C/O",MaxP(-.215f,.479f,.0006f),.0069f,MaxInk);
        foreach(float x in new[]{-.215f,-.143f,.1f}){
            var p=MaxP(x,.464f);
            Rod(Trim,p,p-V(0,0,.003f),.011f,24);
            Rod(MaxCase,p-V(0,0,.003f),p-V(0,0,.004f),.0089f,24);
        }
        Legend("SPD",MaxP(-.123f,.467f,.001f),.0057f,MaxInk);
        Legend("INTV",MaxP(-.123f,.46f,.001f),.0057f,MaxInk);
        Legend("ALT",MaxP(.12f,.467f,.001f),.0057f,MaxInk);
        Legend("INTV",MaxP(.12f,.46f,.001f),.0057f,MaxInk);
        Legend("DN",MaxP(.181f,.471f,.001f),.007f,MaxInk);
        Legend("UP",MaxP(.181f,.421f,.001f),.007f,MaxInk);
        Box(Guard,MaxP(.158f,.443f,.001f),V(.018f,.069f,.003f));
        for(int i=-1;i<=1;i++){
            float a=i*.73f;
            Box(MaxInk,MaxP(-.065f+.019f*Mathf.Sin(a),.464f+.019f*Mathf.Cos(a),.001f),
                V(.0012f,.006f,.001f),Quaternion.Euler(0,0,-a*Mathf.Rad2Deg));
        }
        MaxToggle(MaxKey.Arm,-.268f,.476f,"A/T ARM");
        MaxToggle(MaxKey.FdL,-.3f,.423f,"Flight director");
        MaxToggle(MaxKey.FdR,.306f,.423f,"Flight director");
        MaxFrame(MaxKey.Bar,"A/P disengage bar",MaxP(.254f,.415f,.011f),V(.082f,.022f,.021f));
        CastPanel(0xbbbbb2,MaxP(.254f,.415f,.011f),V(.075f,.019f,.017f),Quaternion.identity,.003f);
        MaxFrame(MaxKey.Change,"IAS / Mach changeover",MaxP(-.215f,.464f,.007f),V(.022f,.022f,.015f));
        Rod(0x101218,MaxP(-.215f,.464f,.003f),MaxP(-.215f,.464f,.011f),.0075f,24);
        MaxKeyCap(MaxKey.SelectSpeed,-.23f,.425f,"SPEED","MCP speed");
        MaxKeyCap(MaxKey.SelectHeading,-.065f,.425f,"HDG SEL","Selected heading");
        MaxKeyCap(MaxKey.HoldAlt,.046f,.425f,"ALT HLD","Hold current altitude");
        MaxKeyCap(MaxKey.Vs,.101f,.425f,"V/S","Vertical speed mode");
        MaxKeyCap(MaxKey.CmdA,.235f,.496f,"CMD","CMD A");
        MaxKeyCap(MaxKey.CmdB,.274f,.496f,"CMD","CMD B");
        MaxDial(MaxKey.CourseL,-.337f,.463f,"Left course");
        MaxDial(MaxKey.CourseR,.343f,.463f,"Right course");
        MaxDial(MaxKey.Speed,-.18f,.454f,"IAS / Mach selector",.0146f,false);
        MaxDial(MaxKey.Heading,-.065f,.464f,"Selected heading",.013f);
        MaxDial(MaxKey.Altitude,.046f,.464f,"Selected altitude");
        var hub=MaxP(.158f,.443f,-.018f);
        MaxFrame(MaxKey.Vertical,"Vertical speed wheel",hub,V(.023f,.063f,.069f));
        Rod(0xb9bcb8,hub-V(.006f,0,0),hub+V(.006f,0,0),.033f,52);
        for(int i=0;i<52;i++){
            var q=Quaternion.Euler(360f*i/52,0,0);
            Box(0xe0e0d4,hub+q*V(0,0,-.033f),V(.012f,.0019f,.001f),q);
        }
        BuildMaxEfis();
        Begin("MAX glareshield wings",cabin,Vector3.zero);
    }

    sealed class EfisMax
    {
        internal int Range=2,Mode=2,Baro=1013,Minimum=200;
        internal bool Fpv,Metric,Position,Data;
    }
    EfisMax[] maxEfis;
    static readonly int[] maxRanges={5,10,20,40,80,160,320,640};
    void BuildMaxEfis()
    {
        maxEfis=new[]{new EfisMax(),new EfisMax()};
        string[] labels={"WXR","STA","WPT","ARPT","DATA","POS","TERR"};
        for(int i=0;i<2;i++){
            float x=i==0?-.493f:.493f;
            Begin("MAX EFIS "+i,cabin,Vector3.zero);
            Legend("MINS",MaxP(x-.066f,.516f,.0008f),.007f,MaxInk);
            Legend("BARO",MaxP(x+.066f,.516f,.0008f),.007f,MaxInk);
            Legend("FPV",MaxP(x-.021f,.516f,.0008f),.0062f,MaxInk);
            Legend("MTRS",MaxP(x+.021f,.516f,.0008f),.0062f,MaxInk);
            Legend("APP VOR MAP PLN",MaxP(x-.027f,.475f,.0008f),.0046f,MaxInk);
            Legend("RANGE",MaxP(x+.031f,.475f,.0008f),.0056f,MaxInk);
            for(int j=-1;j<=1;j+=2){
                var a=MaxP(x+.088f*j,.453f,.002f);
                Box(MaxCase,a,V(.013f,.023f,.004f));
                Rod(0xb5b3a9,a,a-V(0,0,.011f),.0042f,16);
                Legend(j<0?"VOR1":"VOR2",a+V(0,.016f,0),.005f,MaxInk);
                Legend(j<0?"ADF1":"ADF2",a-V(0,.016f,0),.005f,MaxInk);
                Legend("OFF",MaxP(x+.065f*j,.453f,.001f),.005f,MaxInk);
            }
            for(int j=0;j<7;j++)if(j!=4&&j!=5){
                var p=MaxP(x+(j-3)*.028f,.418f,.007f);
                CastPanel(MaxCase,p,V(.021f,.018f,.011f),Quaternion.identity,.002f);
                Legend(labels[j],p-V(0,0,.006f),.0055f,0xa8a7a1);
            }
            MaxDial(i==0?MaxKey.MinL:MaxKey.MinR,x-.066f,.493f,"Radio minimums",.013f);
            MaxDial(i==0?MaxKey.BaroL:MaxKey.BaroR,x+.066f,.493f,"Altimeter pressure",.013f);
            MaxDial(i==0?MaxKey.MapL:MaxKey.MapR,x-.031f,.452f,"Navigation display mode",.0128f,false);
            MaxDial(i==0?MaxKey.RangeL:MaxKey.RangeR,x+.031f,.452f,"Map range",.0128f,false);
            MaxKeyCap(i==0?MaxKey.VectorL:MaxKey.VectorR,x-.021f,.497f,"FPV","Flight path vector",.019f,.017f);
            MaxKeyCap(i==0?MaxKey.MetricL:MaxKey.MetricR,x+.021f,.497f,"MTRS","Metric altitude",.022f,.017f);
            MaxKeyCap(i==0?MaxKey.PosL:MaxKey.PosR,x+.056f,.418f,"POS","Position overlay",.021f,.018f);
            MaxKeyCap(i==0?MaxKey.DataL:MaxKey.DataR,x+.028f,.418f,"DATA","Navigation data",.021f,.018f);
        }
    }
    void MaxEfisInput(MaxKey key,int sign)
    {
        int index=(int)key-(int)MaxKey.MinL;
        var e=maxEfis[(index>>2)&1];
        switch(index&11){
            case 0:e.Minimum=Mathf.Clamp(e.Minimum+sign*10,0,2500);break;
            case 1:e.Mode=Mathf.Clamp(e.Mode+sign,0,3);break;
            case 2:e.Range=Mathf.Clamp(e.Range+sign,0,7);break;
            case 3:e.Baro=Mathf.Clamp(e.Baro+sign,745,1100);break;
            case 8:e.Fpv=!e.Fpv;break;
            case 9:e.Metric=!e.Metric;break;
            case 10:e.Position=!e.Position;break;
            case 11:e.Data=!e.Data;break;
        }
    }
    void MaxMotion(float dt)
    {
        float t=Time.unscaledTime;
        if(!Application.isPlaying)dt=1;
        for(int i=0;i<maxControls.Length;i++){
            var part=maxControls[i];
            if(!part)continue;
            var key=(MaxKey)i;
            if(key==MaxKey.Bar){
                part.localPosition=Vector3.MoveTowards(part.localPosition,maxRest[i]-V(0,maxModes.Block?.013f:0,0),dt*.18f);
            }else if(MaxModes.Dial(key)||key==MaxKey.Arm||key==MaxKey.FdL||key==MaxKey.FdR){
                var turn=key==MaxKey.Vertical?Quaternion.Euler(maxTurns[i],0,0):
                    MaxModes.Dial(key)?Quaternion.Euler(0,0,-maxTurns[i]):
                    Quaternion.Euler((key==MaxKey.Arm?maxModes.Arm:key==MaxKey.FdL?maxModes.FdLeft:maxModes.FdRight)?28:-28,0,0);
                part.localRotation=Quaternion.RotateTowards(part.localRotation,turn,dt*510);
            }else{
                float travel=t<maxPress[i]?.0039f:0;
                part.localPosition=Vector3.MoveTowards(part.localPosition,maxRest[i]+V(0,0,travel),dt*.095f);
            }
        }
        MoveMaxLenses();
        for(int side=0;side<2;side++){
            var node=maxAT[side];
            if(!node)continue;
            node.localPosition=V((side==0?-1:1)*(.093f-(t<maxATTime[side]?.0038f:0)),.156f,0);
        }
    }
}
