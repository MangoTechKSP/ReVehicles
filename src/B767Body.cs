using System.Collections.Generic;
using UnityEngine;

internal sealed partial class Jet
{
    internal bool b767=>JetModel.Is767(type);
    internal bool short767=>type==Airliner.B762;
    internal int ExitCount763=>short767?6:8;
    internal float ExitStation763(int i)=>short767?Boeing767Short.Entry(i):Boeing767.Entry(i);
    internal int ExitSide763(int i)=>short767?Boeing767Short.Side(i):Boeing767.Side(i);
    internal float ExitHeight763(int i)=>short767?Boeing767Short.DoorHeight(i):Boeing767.DoorHeight(i);
    float Z763(float station)=>short767?Boeing767Short.Z(station):Boeing767.Z(station);
    float Station763(float z)=>short767?Boeing767Short.Station(z):Boeing767.Station(z);
    float BodyStation763(float reference)=>short767?Boeing767Short.FromReference(reference):reference;
    float ReferenceStation763(float station)=>short767?Boeing767Short.Reference(station):station;
    float BodyProfile763(float station,int c)=>Profile763(ReferenceStation763(station),c);
    readonly Transform[] exits763=new Transform[8],handles763=new Transform[8];
    readonly Vector3[] closed763=new Vector3[8];
    readonly float[] entry763=new float[8];

    // Stations from the planning outline, with separate upper and lower
    // pressure-lobe radii and the long tapered aft service section.
    static readonly float[,] body763={
        {0,.003f,-.739f,-.743f,-.735f},{.091f,.303f,-.728f,-.952f,-.487f},
        {.316f,.584f,-.697f,-1.214f,-.265f},{.653f,.914f,-.608f,-1.528f,.036f},
        {1.16f,1.255f,-.466f,-1.833f,.495f},{1.85f,1.561f,-.259f,-2.139f,1.054f},
        {2.58f,1.859f,-.110f,-2.407f,1.623f},{3.31f,2.103f,-.024f,-2.614f,2.067f},
        {4.19f,2.281f,.014f,-2.719f,2.408f},{5.16f,2.434f,.026f,-2.774f,2.581f},
        {6.82f,2.515f,.033f,-2.787f,2.612f},{38.95f,2.515f,.033f,-2.787f,2.612f},
        {41.67f,2.459f,.083f,-2.654f,2.607f},{43.1f,2.263f,.256f,-2.378f,2.562f},
        {45.26f,1.939f,.506f,-1.918f,2.461f},{47.64f,1.485f,.801f,-1.313f,2.324f},
        {49.61f,.994f,1.021f,-.746f,2.199f},{51.75f,.598f,1.271f,-.018f,2.047f},
        {53.47f,.258f,1.419f,.687f,1.875f},{54.14f,.132f,1.447f,1.247f,1.647f},
        {54.24f,.093f,1.447f,1.356f,1.539f}
    };

    static float Profile763(float d,int c)
    {
        if(c!=2&&d<body763[4,0])return Dome(body763,d,c,4,c==1?1.14f:c==4?1f:1.15f);
        int last=body763.GetLength(0)-1,upper=1;
        while(upper<last&&d>body763[upper,0])upper++;
        int lower=upper-1,back=Mathf.Max(0,lower-1),next=Mathf.Min(last,upper+1);
        float a=body763[lower,c],b=body763[upper,c];
        if(a==b)return a;
        float span=body763[upper,0]-body763[lower,0],t=Mathf.InverseLerp(body763[lower,0],body763[upper,0],d);
        float m=span*(b-body763[back,c])/(body763[upper,0]-body763[back,0]);
        float n=span*(body763[next,c]-a)/(body763[next,0]-body763[lower,0]);
        return Mathf.Clamp(Mathf.Lerp(a,b,t*t*(3-2*t))+t*(1-t)*((1-t)*m-t*n),Mathf.Min(a,b),Mathf.Max(a,b));
    }
    Vector3 Skin763(int side,float station,float y,float inset=0)=>
        SampleSkin763(side,ReferenceStation763(station),Z763(station),y,inset);

    static Vector3 DeckSkin763(int side,float station,float y,float inset=0)=>
        SampleSkin763(side,station,Boeing767.Z(station),y,inset);

    static Vector3 SampleSkin763(int side,float d,float z,float y,float inset)
    {
        float center=Profile763(d,2),cap=Profile763(d,y>center?4:3);
        float u=Mathf.Clamp((y-center)/(cap-center),-1,1);
        float shape=Mathf.Pow(Mathf.Max(0,1-u*u),u>0?.50f:.55f);
        float x=(Profile763(d,1)-inset)*shape;
        return V(side*Mathf.Max(0,x),Mathf.Lerp(center,cap,Mathf.Abs(u))-inset*u,z);
    }

    float[] Windows763(int side)
    {
        var d=new List<float>();
        for(int i=0;i<70;i++){
            float station=6.87f+.56f*i;
            if(station>BodyStation763(41.67f))break;
            bool clear=true;
            for(int exit=0;exit<ExitCount763;exit++)
                if(ExitSide763(exit)==side&&Mathf.Abs(station-ExitStation763(exit))<Boeing767.DoorWidth(exit)*.5f+.34f)
                    clear=false;
            if(clear)d.Add(station);
        }
        return d.ToArray();
    }

    void Body763()
    {
        for(int side=-1;side<=1;side+=2){
            var windows=Windows763(side);
            float bayStart=TwinMainFore,bayEnd=TwinMainAft,tail=BodyStation763(54.24f);
            var cuts=new SortedSet<float>{0,1.93f,2.765f,3.207f,3.64f,TwinNoseFore,TwinNoseAft,bayStart,bayEnd,tail};
            for(int k=1;k*.29f<tail;k++)cuts.Add(k*.29f);
            for(int k=0;k<body763.GetLength(0);k++)cuts.Add(BodyStation763(body763[k,0]));
            foreach(float d in windows){cuts.Add(d-.218f);cuts.Add(d+.218f);}
            for(int i=0;i<ExitCount763;i++)if(ExitSide763(i)==side){
                float d=ExitStation763(i),width=Boeing767.DoorWidth(i)*.5f+.043f;
                cuts.Add(d-width);cuts.Add(d+width);
            }
            DomeCuts(cuts,.51f,WindscreenLip767);
            float prior=0;
            Begin("767 double-lobe pressure shell "+side,root,Vector3.zero);
            foreach(float b in cuts){
                if(b-prior<.0001f)continue;
                float a=prior,station=(a+b)*.5f;
                prior=b;
                int profileBands=a==0?10:station<1.6f?5:station<6.7f||station>BodyStation763(39.5f)?3:1;
                void Band(int color,float min,float max,int rings)
                {
                    if(BodyProfile763(station,4)<=min||BodyProfile763(station,3)>=max)return;
                    Vector3 P(float u,float v,float inset){
                        float d=NoseSample(a,b,u);
                        float low=BodyProfile763(d,3),high=BodyProfile763(d,4);
                        float start=min;
                        if(color==Belly&&station>TwinNoseFore&&station<TwinNoseAft)
                            start=LowerHullAt(d,TwinNoseHalf);
                        float y0=Mathf.Max(start,low),y1=Mathf.Min(max,high);
                        float y=Mathf.Lerp(y0,y1,v);
                        if(y0==low)y=y1-(y1-y0)*Mathf.Cos(v*Mathf.PI*.5f);
                        if(y1==high)y=y0+(y1-y0)*Mathf.Sin(v*Mathf.PI*.5f);
                        return Skin763(side,d,y,inset);
                    }
                    Grid(color,profileBands,rings,(u,v)=>ForebodyNormal(side,NoseSample(a,b,u),P(u,v,0)),side<0);
                    if(max>Boeing767.Floor&&station>3.78f&&station<BodyStation763(45.16f))
                        Grid(0xe1e0dc,profileBands,rings,(u,v)=>P(u,v,.155f),side>0);
                }
                int exit=-1;
                for(int i=0;i<ExitCount763;i++)
                    if(ExitSide763(i)==side&&Mathf.Abs(station-ExitStation763(i))<Boeing767.DoorWidth(i)*.5f+.043f)exit=i;
                bool glass=System.Array.Exists(windows,d=>Mathf.Abs(station-d)<.218f)||station<3.64f;
                bool mainWell=station>bayStart&&station<bayEnd;
                if(!mainWell)Band(Belly,-8,-1.594f,14);
                Band(StripePaint,-1.594f,-1.55f,2);
                Band(SkinPaint,-1.55f,Boeing767.Sill(0),7);
                if(exit>=0){
                    if(exit>=4)Band(SkinPaint,Boeing767.Sill(0),Boeing767.Sill(exit),6);
                    Band(SkinPaint,Boeing767.Sill(exit)+ExitHeight763(exit)+.065f,9,13);
                }else{
                    Band(SkinPaint,Boeing767.Sill(0),.51f,7);
                    if(!glass)Band(SkinPaint,.51f,1.12f,5);
                    Band(SkinPaint,station<3.64f?WindscreenLip767:1.12f,9,13);
                }
            }
            foreach(float d in windows)PassengerWindow763(side,d);
            TwinGlazing(side,false);
            for(int i=0;i<ExitCount763;i++)if(ExitSide763(i)==side)Door763(i);
            Begin("767 titles and access plates "+side,root,Vector3.zero);
            Titles(side);
            for(int frame=0;frame<26;frame++){
                float d=7.37f+frame*1.52f;
                if(d>BodyStation763(45.37f))break;
                Grid(0xc5cbd0,1,9,(u,v)=>Skin763(side,d+.006f*u,-1.421f+2.77f*v,-.0038f),side<0);
                for(int i=0;i<5;i++){
                    var p=Skin763(side,d,-1.391f+.148f*i,-.005f);
                    Rod(0x6d7982,p,p+V(.004f*side,0,0),.0033f,6);
                }
            }
            if(side>0){
                Cargo763(12.08f,1.79f,1.69f);
                Cargo763(BodyStation763(37.19f),1.79f,1.69f);
                Cargo763(BodyStation763(40.64f),.96f,1.08f);
            }
            var pitot=Skin763(side,3.66f,.276f,-.048f);
            Rod(Al,pitot,pitot+V(side*.154f,-.067f,.189f),.015f,10);
            Rod(Steel,pitot+V(side*.154f,-.067f,.189f),pitot+V(side*.151f,-.066f,.387f),.011f,9);
        }
        Begin("767 APU and anti-collision fixtures",root,Vector3.zero);
        Rod(0x889297,V(0,1.447f,Z763(BodyStation763(54.24f))),V(0,1.447f,Z763(BodyStation763(54.301f))),.093f,24);
        Rod(0x28323c,V(0,1.447f,Z763(BodyStation763(54.3f))),V(0,1.447f,Z763(BodyStation763(54.306f))),.066f,24);
        BeaconFixture(Skin763(1,short767?11.44f:14.51f,2.612f),1);
        BeaconFixture(Skin763(1,BodyStation763(17.14f),-2.787f),-1);
    }

    void PassengerWindow763(int side,float d)
    {
        Vector3 Edge(float a,float radius,float inset,bool square){
            float u=Mathf.Cos(Tau*a),v=Mathf.Sin(Tau*a);
            if(square){
                float n=Mathf.Max(Mathf.Abs(u),Mathf.Abs(v));u/=n;v/=n;
            }else{
                u=Mathf.Sign(u)*Mathf.Pow(Mathf.Abs(u),.57f);
                v=Mathf.Sign(v)*Mathf.Pow(Mathf.Abs(v),.57f);
            }
            return Skin763(side,d+.218f*u*radius,.815f+.305f*v*radius,inset);
        }
        void Ring(int color,float a,float insetA,bool square,float b,float insetB,bool inner)
        {
            Grid(color,40,2,(u,v)=>Vector3.Lerp(Edge(u,a,insetA,square),Edge(u,b,insetB,false),v),(side<0)!=inner);
        }
        Ring(SkinPaint,1,0,true,.864f,0,false);
        Ring(0x3e4c58,.864f,-.004f,false,.812f,.032f,false);
        Ring(PassengerGlazing,.812f,.035f,false,.002f,.053f,false);
        Ring(0xd9dcda,1,.155f,true,.875f,.164f,true);
    }



    void Cargo763(float d,float width,float height)
    {
        Vector3 P(float u,float v,float inset)=>Skin763(1,d+width*.5f*u,-1.351f+height*.5f*v,inset);
        Grid(SkinPaint,20,18,(u,v)=>P(2*u-1,2*v-1,-.005f));
        for(int end=-1;end<=1;end+=2){
            int e=end;
            Grid(0x5f6e79,20,2,(u,v)=>P(2*u-1,e*(1-.013f*v),-.009f));
            Grid(0x5f6e79,2,18,(u,v)=>P(e*(1-.013f*u),2*v-1,-.009f));
        }
        var p=P(.80f,.31f,-.018f);
        Box(0x657480,p,V(.016f,.073f,.182f));
        Box(Al,p+V(.012f,.004f,0),V(.011f,.028f,.139f));
    }
}
