using System.Collections.Generic;
using UnityEngine;

internal sealed partial class Jet
{
    internal bool sevenFiftySeven=>JetModel.Is757(type);
    internal bool long757=>type==Airliner.B753;
    internal string[] Doors757=>long757?Boeing757Long.Doors:Boeing757.Doors;
    float ShipStation757(float station)=>long757?Boeing757Long.StationFromBase(station):station;
    float Z757(float station)=>long757?Boeing757Long.Z(station):Boeing757.Z(station);
    float WingZ757(float station)=>Boeing757.Z(station)+(long757?Boeing757Long.WingShift:0);
    float TailZ757(float station)=>Boeing757.Z(station)+(long757?Boeing757Long.TailShift:0);
    float DoorStation757(int index)=>long757?Boeing757Long.Entry(index):Boeing757.Entry(index);
    int DoorSide757(int index)=>long757?Boeing757Long.Side(index):Boeing757.Side(index);
    float DoorWidth757(int index)=>long757?Boeing757Long.DoorWidth(index):Boeing757.DoorWidth(index);
    float DoorHeight757(int index)=>long757?Boeing757Long.DoorHeight(index):Boeing757.DoorHeight(index);
    float DoorSill757(int index)=>long757?Boeing757Long.Sill(index):Boeing757.PressureSill;
    readonly Transform[] exit757=new Transform[Boeing757Long.Doors.Length];

    // The lower cockpit radome rises into the double-lobe 757 body.
    // Entries are station, maximum half breadth, vertical datum, keel and crown.
    static readonly float[,] body757={
        {0,.004f,-.798f,-.802f,-.794f},{.095f,.32f,-.792f,-1.05f,-.50f},
        {.284f,.54f,-.781f,-1.23f,-.28f},{.671f,.768f,-.741f,-1.47f,-.02f},
        {1.13f,1.026f,-.62f,-1.641f,.454f},{1.68f,1.232f,-.405f,-1.786f,.986f},
        {2.30f,1.408f,-.216f,-1.873f,1.491f},{2.95f,1.572f,-.124f,-1.904f,1.727f},
        {3.76f,1.711f,-.019f,-1.931f,1.833f},{4.70f,1.818f,.041f,-1.953f,1.954f},
        {6.15f,1.878f,.061f,-1.982f,2.014f},{8.2f,1.88f,.065f,-1.994f,2.016f},
        {35.25f,1.88f,.065f,-1.994f,2.016f},{37.56f,1.849f,.110f,-1.951f,2.016f},
        {39.74f,1.648f,.293f,-1.745f,1.974f},{41.71f,1.317f,.542f,-1.353f,1.884f},
        {43.73f,.931f,.804f,-.752f,1.771f},{45.12f,.584f,1.022f,-.161f,1.657f},
        {46.26f,.295f,1.188f,.480f,1.515f},{46.965f,.127f,1.268f,1.131f,1.405f}
    };

    float Body757Value(float d,int channel)
    {
        float station=d;
        if(long757)d=Boeing757Long.BaseStation(d);
        if(channel!=2&&d<body757[4,0])return Dome(body757,d,channel,4,channel==1?1.07f:channel==4?.89f:1.19f);
        int last=body757.GetLength(0)-1,k=1;
        while(k<last&&d>body757[k,0])k++;
        int i=k-1;
        float a=body757[i,channel],b=body757[k,channel];
        if(a==b)return a;
        float span=body757[k,0]-body757[i,0];
        float u=Mathf.InverseLerp(body757[i,0],body757[k,0],d);
        float m=span*(b-body757[Mathf.Max(0,i-1),channel])/(body757[k,0]-body757[Mathf.Max(0,i-1),0]);
        float n=span*(body757[Mathf.Min(last,k+1),channel]-a)/(body757[Mathf.Min(last,k+1),0]-body757[i,0]);
        float profile=Mathf.Clamp(Mathf.Lerp(a,b,u*u*(3-2*u))+u*(1-u)*((1-u)*m-u*n),Mathf.Min(a,b),Mathf.Max(a,b));
        if(long757&&channel==3)
            profile+=.275f*Mathf.SmoothStep(0,1,1-Mathf.Abs(station-Boeing757Long.SkidStation)/3.47f);
        return profile;
    }

    Vector3 Skin757(int side,float station,float height,float inset=0)
    {
        float mid=Body757Value(station,2);
        float cap=Body757Value(station,height>mid?4:3);
        float level=Mathf.Clamp((height-mid)/(cap-mid),-1,1);
        float round=Mathf.Sqrt(Mathf.Max(0,1-level*level));
        float waist=.97f+.03f*Mathf.SmoothStep(0,1,Mathf.InverseLerp(-.62f,.51f,level));
        float breadth=Mathf.Max(.001f,Body757Value(station,1)-inset);
        return V(side*breadth*round*waist,Mathf.Lerp(mid,cap,Mathf.Abs(level))-inset*level,Z757(station));
    }

    float[] Windows757(int side)
    {
        var windows=new List<float>();
        for(int i=0;i<(long757?78:65);i++){
            float d=5.96f+i*.502f;
            if(d>(long757?44.32f:37.2f))break;
            bool service=false;
            for(int j=0;j<Doors757.Length;j++)
                if(DoorSide757(j)==side&&Mathf.Abs(DoorStation757(j)-d)<(j<8?.74f:.415f)){service=true;break;}
            if(!service)windows.Add(d);
        }
        return windows.ToArray();
    }

    void Body757()
    {
        for(int s=-1;s<=1;s+=2){
            var windows=Windows757(s);
            float end=ShipStation757(46.965f),wellStart=TwinMainFore,wellEnd=TwinMainAft;
            var cut=new SortedSet<float>{0,end,1.45f,1.73f,2.12f,2.49f,2.994f,3.45f,
                4.42f,TwinNoseFore,TwinNoseAft,wellStart,wellEnd,ShipStation757(31.18f)};
            for(int n=1;n*.315f<end;n++)cut.Add(n*.315f);
            for(int n=0;n<body757.GetLength(0);n++)cut.Add(ShipStation757(body757[n,0]));
            foreach(float d in windows){cut.Add(d-.209f);cut.Add(d+.209f);}
            for(int j=0;j<8;j++)if(Boeing757.Side(j)==s){
                float d=Boeing757.Entry(j),w=Boeing757.DoorWidth(j)*.5f+.047f;
                cut.Add(d-w);cut.Add(d+w);
            }
            DomeCuts(cut,.477f,WindscreenLip757);
            float left=0;
            foreach(float right in cut){
                if(right-left<.00015f)continue;
                float a=left,b=right,d=(a+b)*.5f;
                left=right;
                float floor=Body757Value(d,3),top=Body757Value(d,4);
                int rings=a==0?10:d<1.6f?5:d<6||d>ShipStation757(36)?3:1;
                void Section(int paint,float bottom,float crown,int bands)
                {
                    if(floor>=crown||top<=bottom)return;
                    Vector3 Point(float u,float v,float inset){
                        float t=NoseSample(a,b,u);
                        float low=Body757Value(t,3),high=Body757Value(t,4);
                        float start=bottom;
                        if(paint==Belly&&d>TwinNoseFore&&d<TwinNoseAft)
                            start=LowerHullAt(t,TwinNoseHalf);
                        float h0=Mathf.Clamp(start,low,high),h1=Mathf.Clamp(crown,low,high);
                        float y=Mathf.Lerp(h0,h1,v);
                        if(h0==low)y=h1-(h1-h0)*Mathf.Sin((1-v)*Mathf.PI*.5f);
                        if(h1==high)y=h0+(h1-h0)*Mathf.Sin(v*Mathf.PI*.5f);
                        return Skin757(s,t,y,inset);
                    }
                    Grid(paint,rings,bands,(u,v)=>ForebodyNormal(s,NoseSample(a,b,u),Point(u,v,0)),s<0);
                    if(d>3.8f&&d<ShipStation757(39.52f)&&crown>Boeing757.Floor)
                        Grid(0xdadedf,rings,bands,(u,v)=>Point(u,v,.085f),s>0);
                }
                int door=-1;
                for(int j=0;j<Doors757.Length;j++)if(DoorSide757(j)==s&&Mathf.Abs(DoorStation757(j)-d)<DoorWidth757(j)*.5f+.047f)door=j;
                bool window=System.Array.Exists(windows,p=>Mathf.Abs(p-d)<.209f);
                bool cockpit=d<3.45f;
                if(d<=wellStart||d>=wellEnd)Section(Belly,-9,-1.403f,12);
                Section(StripePaint,-1.403f,-1.352f,2);
                Section(SkinPaint,-1.352f,Boeing757.PressureSill,8);
                if(door>=0){
                    if(door>=8)Section(SkinPaint,Boeing757.PressureSill,DoorSill757(door),5);
                    Section(SkinPaint,DoorSill757(door)+DoorHeight757(door)+.075f,8,12);
                }
                else{
                    Section(SkinPaint,Boeing757.PressureSill,.477f,5);
                    if(!window&&!cockpit)Section(SkinPaint,.477f,1.035f,5);
                    Section(SkinPaint,cockpit?WindscreenLip757:1.035f,8,12);
                }
            }
            foreach(float d in windows)Window757(s,d);
            TwinGlazing(s,false);
            for(int n=0;n<Doors757.Length;n++)if(DoorSide757(n)==s)BuildDoor757(n);
            Begin("757 skin markings "+s,root,Vector3.zero);
            Markings757(s);
            if(s>0){
                Cargo757(10.95f,1.40f,1.08f);
                Cargo757(long757?38.89f:31.78f,1.40f,1.14f);
            }
        }
        Begin("757 radome service and APU",root,Vector3.zero);
        Rod(Al,V(0,1.268f,TailZ757(46.965f)),V(0,1.268f,TailZ757(47.027f)),.127f,24);
        Rod(Dark,V(0,1.268f,TailZ757(47.027f)),V(0,1.268f,TailZ757(47.030f)),.106f,24);
        BeaconFixture(Skin757(1,13.02f,2.016f),1);
        BeaconFixture(Skin757(1,ShipStation757(16.38f),-1.994f),-1);
    }

    void Window757(int s,float d)
    {
        BeginStationWindow757(s,d,.756f,.209f,.279f);
    }

    void BeginStationWindow757(int s,float d,float y,float w,float h)
    {
        Vector3 Edge(float u,float v,float inset,bool rectangle){
            float x=Mathf.Cos(Tau*u),t=Mathf.Sin(Tau*u);
            if(rectangle){float div=Mathf.Max(Mathf.Abs(x),Mathf.Abs(t));x/=div;t/=div;}
            else{x=Mathf.Sign(x)*Mathf.Pow(Mathf.Abs(x),.56f);t=Mathf.Sign(t)*Mathf.Pow(Mathf.Abs(t),.64f);}
            return Skin757(s,d+w*v*x,y+h*v*t,inset);
        }
        void Return(int color,float a,float ia,bool square,float b,float ib,bool inner){
            Grid(color,32,2,(u,v)=>Vector3.Lerp(Edge(u,a,ia,square),Edge(u,b,ib,false),v),(s>0)==inner);
        }
        Return(SkinPaint,1,0,true,.83f,-.002f,false);
        Return(Al,.83f,-.002f,false,.766f,-.006f,false);
        Return(Rubber,.766f,-.006f,false,.728f,.033f,false);
        Return(0xdadedc,1,.085f,true,.745f,.105f,true);
        Return(0x88919a,.745f,.105f,false,.722f,.031f,true);
        Return(PassengerGlazing,.728f,.033f,false,.001f,.043f,false);
    }

    // The forward panes meet on the crown at a different body station
    // at each height. Re-use the same intersection for the gasket, inner
    // lining and the glazing so the design eye sees the outside world.
    static readonly float[,] framing757={{0,.754f,1.336f},{2.49f,.764f,1.312f},{2.994f,.818f,1.373f},{3.45f,.873f,1.394f}};
    static readonly float[,] framing767={{0,.745f,1.435f},{2.765f,.809f,1.455f},{3.207f,.829f,1.498f},{3.64f,.909f,1.526f}};
    const float WindscreenLip757=1.424f,WindscreenLip767=1.563f;

    void TwinGlazing(int side,bool inside)
    {
        bool wide=b767;
        var panes=wide?framing767:framing757;
        float lowBand=wide?.51f:.477f,highBand=wide?WindscreenLip767:WindscreenLip757;
        float Crown(float d)=>wide?Profile763(d,4):Body757Value(d,4);
        float Start(float y){
            float a=.56f,b=panes[1,0];
            for(int k=0;k<18;k++){
                float d=(a+b)*.5f;
                if(Crown(d)<y)a=d;else b=d;
            }
            return b;
        }
        Vector3 Skin(float station,float y,float inset){
            var p=wide?(inside?DeckSkin763(side,station,y,inset):Skin763(side,station,y,inset)):Skin757(side,station,y,inset);
            if(inside&&!wide&&long757)p.z-=Boeing757Long.NoseShift;
            return p;
        }
        for(int i=0;i<3;i++){
            float a=panes[i,0],b=panes[i+1,0];
            float Bottom(float u)=>Mathf.Lerp(panes[i,1],panes[i+1,1],u);
            float Top(float u)=>Mathf.Lerp(panes[i,2],panes[i+1,2],u);
            Vector3 At(float u,float y,float inset){
                var p=Skin(Mathf.Lerp(i==0?Start(y):a,b,i==0?u*u:u),y,inset);
                if(i==0&&u==0)p.x=0;
                return p;
            }
            Vector3 P(float u,float v,float inset)=>At(u,Mathf.Lerp(Bottom(u),Top(u),v),inset);
            if(inside){
                Grid(0x65605b,22,15,(u,v)=>At(u,Mathf.Lerp(i==0?.391f:-.45f,Bottom(u),v),.113f),side>0);
                // Join the lip and crown on the same station samples. The
                // forward pane uses a squared parameter near the centre post.
                Grid(0x756f66,22,12,(u,v)=>At(u,Mathf.Lerp(Top(u),highBand,v),.109f),side>0);
                float start=i==0?Start(highBand):a;
                Vector3 Vault(float station,float v){
                    var p=Skin(station,Mathf.Lerp(highBand,Crown(station),Mathf.Sin(v*Mathf.PI*.5f)),.109f);
                    if(v==1||station==start&&i==0)p.x=0;
                    return p;
                }
                Grid(0x756f66,22,18,(u,v)=>Vault(Mathf.Lerp(start,b,i==0?u*u:u),v),side>0);
                if(i==2)Grid(0x756f66,9,18,(u,v)=>Vault(Mathf.Lerp(b,wide?3.83f:3.68f,u),v),side>0);
                for(int n=0;n<17;n++){
                    float u=n/17f,v=(n+1)/17f;
                    var bottom=P(1,u,.109f);var top=P(1,v,.109f);
                    Rod(Bakelite,bottom,top,.046f,13);
                    var off=V(-side*.022f,0,-.012f);
                    Rod(0x544e49,bottom+off,top+off,.035f,13);
                    if(i==0&&side>0)Rod(0x5c5751,P(0,u,.109f),P(0,v,.109f),.036f,16);
                    for(int j=0;j<2;j++){
                        var p=P(u,j,.111f);var q=P(v,j,.111f);
                        Rod(Bakelite,p,q,.022f,12);
                        var seam=V(-side*.007f,j==0?-.031f:.031f,-.013f);
                        Rod(0x544e49,p+seam,q+seam,.026f,12);
                    }
                }
            }else{
                Grid(SkinPaint,38,12,(u,v)=>At(u,Mathf.Lerp(lowBand,Bottom(u),v),0),side<0);
                Grid(SkinPaint,38,10,(u,v)=>At(u,Mathf.Lerp(Top(u),highBand,v),0),side<0);
                ScreenTrim(side,P,.027f,.044f);
                Grid(DeckGlazing,26,16,(u,v)=>P(.026f+.948f*u,.042f+.916f*v,-.009f),side<0);
                for(int e=0;e<2;e++){
                    Grid(0x282c32,3,17,(u,v)=>P(e==0?.027f*u:1-.027f*u,v,-.011f),side<0);
                    Grid(0x30363a,22,3,(u,v)=>P(u,e==0?.044f*v:1-.044f*v,-.013f),side<0);
                }
                if(i==0){
                    var hub=P(.936f,.028f,-.019f);
                    Rod(0x34404a,hub,P(.534f,.10f,-.046f),.010f,13);
                    for(int j=0;j<12;j++)
                        Rod(0x23272d,P(.246f+.048f*j,.092f,-.028f),P(.246f+.048f*(j+1),.092f,-.028f),.006f,9);
                }
            }
        }
    }
    void Markings757(int side)
    {
        Titles(side);
        for(int i=0;i<(long757?26:22);i++){
            float d=6.72f+i*1.467f;
            Grid(0xc4cbd0,1,9,(u,v)=>Skin757(side,d+.0065f*u,-1.22f+2.241f*v,-.002f),side<0);
            for(int j=0;j<4;j++){
                var p=Skin757(side,d,-.98f+.155f*j,-.003f);
                Rod(0x778391,p,p+V(.004f*side,0,0),.0029f,5);
            }
        }
        for(int a=0;a<2;a++){
            var p=Skin757(side,a==0?9.82f:ShipStation757(36.61f),-1.315f,-.049f);
            Rod(Al,p,p+V(.059f*side,-.109f,-.175f),.014f,8);
        }
        var vent=Skin757(side,ShipStation757(44.28f),1.055f,-.004f);
        Ball(0x343d44,vent,V(.022f,.182f,.382f),16);
    }

    void Cargo757(float station,float width,float height)
    {
        Vector3 P(float u,float v,float depth)=>Skin757(1,station+u*width*.5f,-1.172f+height*.5f*v,depth);
        Grid(SkinPaint,15,9,(u,v)=>P(2*u-1,2*v-1,-.004f),false);
        for(int i=-1;i<=1;i+=2){
            Grid(0x4a5963,15,1,(u,v)=>P(2*u-1,i-i*v*.014f,-.007f),i>0);
            Grid(0x4a5963,1,14,(u,v)=>P(i-i*u*.014f,2*v-1,-.007f),i<0);
        }
        var handle=P(.78f,.11f,-.013f);
        Box(Steel,handle,V(.019f,.059f,.171f));
        Box(Dark,handle+V(.012f,0,0),V(.009f,.029f,.117f));
    }
}
