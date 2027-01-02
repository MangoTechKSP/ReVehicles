using System.Collections.Generic;
using UnityEngine;

internal sealed partial class Jet
{
    internal bool b777=>JetModel.Is777(type);
    internal bool short777=>type==Airliner.B772;
    internal float Datum777=>short777?Boeing772.Datum:Boeing777.Datum;
    internal float Z777(float station)=>Datum777-station;
    internal float Station777(float z)=>Datum777-z;
    float ShortStation777(float station)=>short777?Boeing772.FromReference(station):station;
    float WingStation777(float station)=>short777?station-Boeing772.ForePlug:station;
    internal int ExitCount777=>short777?Boeing772.Doors.Length:Boeing777.Doors.Length;
    internal int ExitSide777(int i)=>short777?Boeing772.Side(i):Boeing777.Side(i);
    internal float ExitStation777(int i)=>short777?Boeing772.Entry(i):Boeing777.Entry(i);
    float ExitSill777(int i)=>short777
        ?Boeing777.Floor+(i==1||i==3?.18f:WingExit777(i)?.17f:.038f):Boeing777.Sill(i);
    internal bool WingExit777(int i)=>short777?Boeing772.WingExit(i):Boeing777.WingExit(i);
    float EndBody777=>short777?Boeing772.FromReference(73.08f):73.08f;
    readonly Transform[] entry77w=new Transform[10],grip77w=new Transform[10],link77w=new Transform[10];
    readonly Vector3[] shut77w=new Vector3[10];
    readonly float[] entryTravel77w=new float[10];
    internal bool EntryOpen77w=>System.Array.Exists(entryTravel77w,t=>t>.001f);

    // Radius, join height and the two lobes through the forward radome,
    // circular passenger barrel and the flattening APU/exhaust section.
    static readonly float[,] body77w={
        {0,.006f,-.702f,-.707f,-.698f},{.12f,.339f,-.68f,-.971f,-.421f},
        {.375f,.672f,-.655f,-1.289f,-.091f},{.773f,1.003f,-.56f,-1.616f,.27f},
        {1.19f,1.334f,-.42f,-1.925f,.685f},{1.74f,1.651f,-.271f,-2.239f,1.124f},
        {2.37f,1.963f,-.136f,-2.487f,1.588f},{3.06f,2.239f,-.051f,-2.722f,1.994f},
        {3.86f,2.474f,-.01f,-2.874f,2.32f},{4.77f,2.697f,.022f,-2.984f,2.615f},
        {5.84f,2.913f,.021f,-3.064f,2.865f},{8.82f,3.10f,0,-3.10f,3.10f},
        {57.47f,3.10f,0,-3.10f,3.10f},{59.75f,3.043f,.07f,-2.952f,3.084f},
        {62.25f,2.82f,.221f,-2.573f,2.952f},{64.68f,2.393f,.461f,-1.961f,2.768f},
        {67.14f,1.842f,.737f,-1.276f,2.502f},{69.31f,1.308f,.989f,-.518f,2.327f},
        {71.07f,.858f,1.298f,.348f,2.169f},{72.44f,.52f,1.487f,1.028f,2.012f},
        {73.08f,.339f,1.538f,1.297f,1.795f}
    };
    static readonly float[,] glazing77w={{0,.653f,1.485f},{2.722f,.707f,1.495f},{3.51f,.756f,1.526f},{4.38f,.798f,1.585f}};

    static float GlazingCenter77w(float height)
    {
        float low=.7f,high=2.66f;
        for(int i=0;i<20;i++){
            float middle=.5f*(low+high);
            if(Profile77w(middle,4)<height)low=middle;else high=middle;
        }
        return high;
    }

    static Vector3 GlazingPoint77w(int side,int pane,float u,float height,float inset,bool shorter=false)
    {
        float start=pane==0?GlazingCenter77w(height):glazing77w[pane,0];
        var point=Skin77w(side,Mathf.Lerp(start,glazing77w[pane+1,0],pane==0?u*u:u),height,inset,shorter);
        if(pane==0&&u==0)point.x=0;
        return point;
    }

    static float Profile77w(float station,int column,bool shorter=false)
    {
        if(shorter)station=Boeing772.Reference(station);
        if(column!=2&&station<body77w[4,0])return Dome(body77w,station,column,4,column==1?1.21f:column==4?1.07f:1.14f);
        int last=body77w.GetLength(0)-1,upper=1;
        while(upper<last&&station>body77w[upper,0])upper++;
        int lower=upper-1,back=Mathf.Max(0,lower-1),next=Mathf.Min(last,upper+1);
        float a=body77w[lower,column],b=body77w[upper,column];
        if(a==b)return a;
        float span=body77w[upper,0]-body77w[lower,0],t=Mathf.InverseLerp(body77w[lower,0],body77w[upper,0],station);
        float m=span*(b-body77w[back,column])/(body77w[upper,0]-body77w[back,0]);
        float n=span*(body77w[next,column]-a)/(body77w[next,0]-body77w[lower,0]);
        return Mathf.Clamp(Mathf.Lerp(a,b,t*t*(3-2*t))+t*(1-t)*((1-t)*m-t*n),Mathf.Min(a,b),Mathf.Max(a,b));
    }
    static Vector3 Skin77w(int side,float d,float y,float inset=0,bool shorter=false)
    {
        float center=Profile77w(d,2,shorter),cap=Profile77w(d,y>center?4:3,shorter);
        float u=Mathf.Clamp((y-center)/(cap-center),-1,1);
        float radius=Profile77w(d,1,shorter);
        float x=(radius-inset)*Mathf.Pow(Mathf.Max(0,1-u*u),d>(shorter?59.87f:70)?.415f:u>0?.50f:.53f);
        return V(side*Mathf.Max(0,x),Mathf.Lerp(center,cap,Mathf.Abs(u))-inset*u,shorter?Boeing772.Z(d):Boeing777.Z(d));
    }

    float BodyProfile777(float station,int column)=>Profile77w(station,column,short777);
    Vector3 BodySkin777(int side,float station,float height,float inset=0)=>Skin77w(side,station,height,inset,short777);

    Vector3 ShellFinish77w(int side,float station,Vector3 point)
    {
        if(station<.001f){
            flatNormals[vertices.Count]=Vector3.forward;
            return point;
        }

        float center=BodyProfile777(station,2);
        float cap=BodyProfile777(station,point.y>=center?4:3);
        float slope=Mathf.Clamp01((point.y-center)/(cap-center));
        if(slope>=.999999f){
            int end=point.y>=center?4:3;
            float from=Mathf.Max(0,station-.008f),to=Mathf.Min(EndBody777,station+.008f);
            float rate=(BodyProfile777(to,end)-BodyProfile777(from,end))/(to-from);
            flatNormals[vertices.Count]=(point.y>=center?1:-1)*V(0,1,rate).normalized;
            return point;
        }

        Vector3 OnLobe(float d,float t)
        {
            float mid=BodyProfile777(d,2);
            int end=point.y>=center?4:3;
            return BodySkin777(side,d,Mathf.Lerp(mid,BodyProfile777(d,end),t));
        }

        var tangent=OnLobe(station,Mathf.Min(1,slope+.003f))-OnLobe(station,Mathf.Max(0,slope-.003f));
        if(point.y<center)tangent=-tangent;
        var axis=OnLobe(Mathf.Min(EndBody777,station+.008f),slope)-OnLobe(Mathf.Max(0,station-.008f),slope);
        flatNormals[vertices.Count]=(side*Vector3.Cross(axis,tangent)).normalized;
        return point;
    }

    float[] Windows77w(int side)
    {
        var window=new List<float>();
        for(int i=0;8.06f+i*.559f<(short777?49.28f:59.35f);i++){
            float d=8.06f+i*.559f;
            bool nearExit=false;
            for(int k=0;k<ExitCount777;k++)
                if(ExitSide777(k)==side&&Mathf.Abs(d-ExitStation777(k))<.91f)nearExit=true;
            if(!nearExit)window.Add(d);
        }
        return window.ToArray();
    }

    void Body77w()
    {
        for(int side=-1;side<=1;side+=2){
            var windows=Windows77w(side);
            var cuts=new SortedSet<float>{0,1.93f,2.66f,3.41f,4.38f,TwinNoseFore,TwinNoseAft,TwinMainFore,TwinMainAft,EndBody777};
            for(int i=1;i*.319f<EndBody777;i++)cuts.Add(i*.319f);
            for(int i=0;i<body77w.GetLength(0);i++)cuts.Add(ShortStation777(body77w[i,0]));
            foreach(float d in windows){cuts.Add(d-.213f);cuts.Add(d+.213f);}
            for(int i=0;i<ExitCount777;i++)if(ExitSide777(i)==side){
                float d=ExitStation777(i),half=Boeing777.DoorWidth*.5f+.037f;
                cuts.Add(d-half);cuts.Add(d+half);
            }
            DomeCuts(cuts,.546f,1.625f);
            float last=0;
            Begin("777 lobed pressure shell "+side,root,Vector3.zero);
            foreach(float b in cuts){
                float a=last,d=(a+b)*.5f;
                if(b-a<.0001f)continue;
                last=b;
                int slices=a==0?10:d<1.6f?5:d<7.8f||d>ShortStation777(57.4f)?3:1;
                void Strip(int color,float low,float high,int cells)
                {
                    if(BodyProfile777(d,4)<=low||BodyProfile777(d,3)>=high)return;
                    Vector3 Point(float u,float v,float inset)
                    {
                        float station=NoseSample(a,b,u);
                        float baseY=BodyProfile777(station,3),top=BodyProfile777(station,4);
                        float bottom=low;
                        if(color==Belly&&d>TwinNoseFore&&d<TwinNoseAft)
                            bottom=LowerHullAt(station,TwinNoseHalf);
                        float min=Mathf.Max(bottom,baseY),max=Mathf.Min(high,top);
                        float y=Mathf.Lerp(min,max,v);
                        if(min==baseY)y=max-(max-min)*Mathf.Cos(v*Mathf.PI*.5f);
                        if(max==top)y=min+(max-min)*Mathf.Sin(v*Mathf.PI*.5f);
                        return BodySkin777(side,station,y,inset);
                    }
                    Grid(color,slices,cells,(u,v)=>ShellFinish77w(side,NoseSample(a,b,u),Point(u,v,0)),side<0);
                    if(high>Boeing777.Floor&&d>4.38f&&d<ShortStation777(63.57f))
                        Grid(0xe1dfd9,slices,cells,(u,v)=>Point(u,v,.167f),side>0);
                }
                int door=-1;
                for(int i=0;i<ExitCount777;i++)
                    if(ExitSide777(i)==side&&Mathf.Abs(d-ExitStation777(i))<Boeing777.DoorWidth*.5f+.037f)door=i;
                bool windowsHere=System.Array.Exists(windows,n=>Mathf.Abs(d-n)<.213f);
                bool cockpit=d<4.38f;
                bool bay=d>TwinMainFore&&d<TwinMainAft;
                if(!bay)Strip(Belly,-7,-1.84f,12);
                Strip(StripePaint,-1.84f,-1.797f,2);
                Strip(SkinPaint,-1.797f,door>=0?ExitSill777(door):.546f,11);
                if(door>=0)Strip(SkinPaint,ExitSill777(door)+Boeing777.DoorHeight+.062f,8,13);
                else{
                    if(!windowsHere&&!cockpit)Strip(SkinPaint,.546f,1.434f,7);
                    Strip(SkinPaint,windowsHere?1.136f:cockpit?1.625f:1.434f,8,13);
                }
            }
            foreach(float d in windows)Window77w(side,d);
            Windshield77w(side);
            for(int i=0;i<ExitCount777;i++)if(ExitSide777(i)==side)Door77w(i);
            Begin("777 hull fixtures and titles "+side,root,Vector3.zero);
            Titles(side);
            Grid(0xb7c4cc,5,33,(u,v)=>BodySkin777(side,3.91f+.011f*u,-2.51f+4.31f*v,-.002f),side<0);
            for(int i=0;i<27;i++){
                float d=8.96f+i*1.856f;
                if(d>EndBody777-12.6f)break;
                Grid(0xc9cdd0,1,12,(u,v)=>BodySkin777(side,d+.006f*u,-1.789f+3.41f*v,-.003f),side<0);
                for(int k=0;k<4;k++){
                    Vector3 point=BodySkin777(side,d,-1.685f+.152f*k,-.006f);
                    Rod(0x7b8690,point,point+V(.006f*side,0,0),.0031f,7);
                }
            }
            if(side>0){
                Cargo77w(11.99f,2.69f,1.70f);
                Cargo77w(ShortStation777(50.81f),2.69f,1.70f);
                Cargo77w(ShortStation777(56.20f),1.11f,1.02f);
            }
        }
        Begin("777 flat aft cap and APU",root,Vector3.zero);
        var tail=Z777(EndBody777);
        Rod(0x69747a,V(0,1.54f,tail+.14f),V(0,1.54f,tail-.013f),.211f,38);
        Rod(0x2d363e,V(0,1.54f,tail-.012f),V(0,1.54f,tail-.019f),.151f,31);
        BeaconFixture(BodySkin777(1,WingStation777(22.82f),3.10f),1);
        BeaconFixture(BodySkin777(1,WingStation777(23.29f),-3.10f),-1);
    }

    void Window77w(int side,float station)
    {
        Vector3 Point(float angle,float radius,float inset,bool edge)
        {
            float a=Tau*angle,u=Mathf.Cos(a),v=Mathf.Sin(a);
            if(edge){
                float q=Mathf.Max(Mathf.Abs(u),Mathf.Abs(v));u/=q;v/=q;
            }else{
                float q=1/Mathf.Pow(Mathf.Pow(Mathf.Abs(u),3.55f)+Mathf.Pow(Mathf.Abs(v),3.55f),1/3.55f);
                u*=q;v*=q;
            }
            return BodySkin777(side,station+.213f*u*radius,.841f+.295f*v*radius,inset);
        }
        void Rim(int color,float outer,float inner,float a,float b,bool square,bool inside)
        {
            Grid(color,40,2,(u,v)=>Vector3.Lerp(Point(u,outer,a,square),Point(u,inner,b,false),v),(side<0)!=inside);
        }
        Rim(SkinPaint,1,.822f,0,0,true,false);
        Rim(0x5d6b73,.822f,.775f,-.003f,.033f,false,false);
        Rim(PassengerGlazing,.775f,.002f,.035f,.041f,false,false);
        Rim(0xd8d9d5,1,.79f,.166f,.15f,true,true);
    }

    void Windshield77w(int side)
    {
        for(int i=0;i<3;i++){
            int k=i;
            Vector3 Edge(float u,float v,float inset)
            {
                float low=Mathf.Lerp(glazing77w[k,1],glazing77w[k+1,1],u);
                float high=Mathf.Lerp(glazing77w[k,2],glazing77w[k+1,2],u);
                return GlazingPoint77w(side,k,u,Mathf.Lerp(low,high,v),inset,short777);
            }
            Vector3 Border(float u,float height)
            {
                var point=GlazingPoint77w(side,k,u,height,0,short777);
                return ShellFinish77w(side,Station777(point.z),point);
            }
            Grid(SkinPaint,36,10,(u,v)=>Border(u,Mathf.Lerp(.546f,Edge(u,0,0).y,v)),side<0);
            Grid(SkinPaint,36,10,(u,v)=>Border(u,Mathf.Lerp(Edge(u,1,0).y,1.625f,v)),side<0);
            ScreenTrim(side,Edge,.037f,.06f);
            Grid(DeckGlazing,24,17,(u,v)=>Edge(.037f+.926f*u,.058f+.884f*v,-.02f),side<0);
            foreach(int boundary in new[]{0,1}){
                Grid(0x4b5359,3,10,(u,v)=>Edge(boundary==0?.037f*u:1-.037f*u,v,-.022f),side<0);
                Grid(0x4b5359,10,3,(u,v)=>Edge(u,boundary==0?.062f*v:1-.062f*v,-.022f),side<0);
            }
            if(i==0){
                Rod(0x414950,Edge(.15f,.075f,-.044f),Edge(.69f,.109f,-.043f),.011f,11);
                Rod(0x303840,Edge(.37f,.082f,-.047f),Edge(.872f,.129f,-.047f),.007f,9);
            }
        }
    }

    void Cargo77w(float station,float width,float height)
    {
        Vector3 Point(float u,float v,float inset)=>BodySkin777(1,station+width*.5f*u,-1.532f+height*.5f*v,inset);
        Grid(SkinPaint,14,14,(u,v)=>Point(2*u-1,2*v-1,-.002f));
        foreach(int edge in new[]{-1,1}){
            Grid(0x849097,2,16,(u,v)=>Point(edge+(.008f/width)*u,2*v-1,-.008f));
            Grid(0x879095,15,2,(u,v)=>Point(2*u-1,edge+(.010f/height)*v,-.008f));
        }
        var handle=Point(.584f,.516f,-.015f);
        CastPanel(0x7d8891,handle,V(.024f,.15f,.31f),Quaternion.Euler(0,8,0),.011f);
        Rod(Al,handle+V(.029f,0,-.084f),handle+V(.029f,0,.084f),.013f,12);
    }
}
