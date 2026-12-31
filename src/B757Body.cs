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
        {0,.009f,-.956f,-.965f,-.944f},{.095f,.315f,-.934f,-1.115f,-.724f},
        {.284f,.508f,-.907f,-1.248f,-.527f},{.671f,.729f,-.798f,-1.457f,-.245f},
        {1.13f,.981f,-.667f,-1.641f,.073f},{1.68f,1.159f,-.485f,-1.786f,.596f},
        {2.30f,1.385f,-.270f,-1.873f,1.124f},{2.95f,1.572f,-.124f,-1.904f,1.657f},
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
            float end=ShipStation757(46.965f),wellStart=ShipStation757(22.23f),wellEnd=ShipStation757(25.71f);
            var cut=new SortedSet<float>{0,end,1.45f,1.73f,2.12f,2.51f,2.96f,3.45f,
                4.42f,6.6f,wellStart,wellEnd,ShipStation757(31.18f)};
            for(int n=1;n*.315f<end;n++)cut.Add(n*.315f);
            for(int n=0;n<body757.GetLength(0);n++)cut.Add(ShipStation757(body757[n,0]));
            foreach(float d in windows){cut.Add(d-.209f);cut.Add(d+.209f);}
            for(int j=0;j<8;j++)if(Boeing757.Side(j)==s){
                float d=Boeing757.Entry(j),w=Boeing757.DoorWidth(j)*.5f+.047f;
                cut.Add(d-w);cut.Add(d+w);
            }
            float left=0;
            foreach(float right in cut){
                if(right-left<.00015f)continue;
                float a=left,b=right,d=(a+b)*.5f;
                left=right;
                float floor=Body757Value(d,3),top=Body757Value(d,4);
                int rings=d<6||d>ShipStation757(36)?3:1;
                void Section(int paint,float bottom,float crown,int bands)
                {
                    if(floor>=crown||top<=bottom)return;
                    Vector3 Point(float u,float v,float inset){
                        float t=Mathf.Lerp(a,b,u);
                        float low=Body757Value(t,3),high=Body757Value(t,4);
                        float h0=Mathf.Clamp(bottom,low,high),h1=Mathf.Clamp(crown,low,high);
                        float y=Mathf.Lerp(h0,h1,v);
                        if(h0==low)y=h1-(h1-h0)*Mathf.Sin((1-v)*Mathf.PI*.5f);
                        if(h1==high)y=h0+(h1-h0)*Mathf.Sin(v*Mathf.PI*.5f);
                        return Skin757(s,t,y,inset);
                    }
                    Grid(paint,rings,bands,(u,v)=>Point(u,v,0),s<0);
                    if(d>3.8f&&d<ShipStation757(39.52f)&&crown>Boeing757.Floor)
                        Grid(0xdadedf,rings,bands,(u,v)=>Point(u,v,.085f),s>0);
                }
                int door=-1;
                for(int j=0;j<Doors757.Length;j++)if(DoorSide757(j)==s&&Mathf.Abs(DoorStation757(j)-d)<DoorWidth757(j)*.5f+.047f)door=j;
                bool window=System.Array.Exists(windows,p=>Mathf.Abs(p-d)<.209f);
                bool cockpit=d>1.73f&&d<3.45f;
                if(!(d>3.26f&&d<6.72f||d>wellStart&&d<wellEnd))Section(Belly,-9,-1.403f,12);
                else Section(Belly,-1.694f,-1.403f,3);
                Section(StripePaint,-1.403f,-1.352f,2);
                Section(SkinPaint,-1.352f,Boeing757.PressureSill,8);
                if(door>=0){
                    if(door>=8)Section(SkinPaint,Boeing757.PressureSill,DoorSill757(door),5);
                    Section(SkinPaint,DoorSill757(door)+DoorHeight757(door)+.075f,8,12);
                }
                else{
                    Section(SkinPaint,Boeing757.PressureSill,.477f,5);
                    if(!window&&!cockpit)Section(SkinPaint,.477f,1.035f,5);
                    Section(SkinPaint,1.035f,8,12);
                }
            }
            foreach(float d in windows)Window757(s,d);
            Windscreen757(s);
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
        Return(Glass,.728f,.033f,false,.001f,.043f,false);
    }

    void Windscreen757(int s)
    {
        // Three separately framed panes. Lower rail follows the radome;
        // the back pane turns inward with the taper above the door.
        float[,] pane={{1.73f,.477f,.08f},{2.265f,.485f,1.036f},{2.908f,.561f,1.118f},{3.45f,.657f,1.035f}};
        for(int j=0;j<3;j++){
            float front=pane[j,0],aft=pane[j+1,0];
            Vector3 P(float u,float v,float inset){
                float d=Mathf.Lerp(front,aft,u);
                float low=Mathf.Lerp(pane[j,1],pane[j+1,1],u);
                float high=Mathf.Max(low+.035f,Mathf.Lerp(pane[j,2],pane[j+1,2],u));
                return Skin757(s,d,Mathf.Lerp(low,high,v),inset);
            }
            Grid(SkinPaint,5,3,(u,v)=>Skin757(s,Mathf.Lerp(front,aft,u),Mathf.Lerp(.477f,P(u,0,0).y,v)),s<0);
            Grid(Glass,11,8,(u,v)=>P(.035f+.93f*u,.061f+.878f*v,-.005f),s<0);
            foreach(int edge in new[]{0,1}){
                Grid(0x23303a,3,9,(u,v)=>P(edge==0?u*.035f:1-u*.035f,v,-.009f),s<0);
                Grid(0x25313c,8,2,(u,v)=>P(u,edge==0?v*.065f:1-v*.065f,-.011f),s<0);
            }
            Vector3 arm=P(.21f,.018f,-.026f),wiper=P(.693f,.537f,-.028f);
            if(j==1){Rod(Steel,arm,wiper,.012f,10);Rod(0x31353b,wiper,P(.844f,.712f,-.026f),.009f,8);}
            Grid(SkinPaint,8,3,(u,v)=>Skin757(s,Mathf.Lerp(front,aft,u),Mathf.Lerp(P(u,1,0).y,1.035f,v)),s<0);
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
