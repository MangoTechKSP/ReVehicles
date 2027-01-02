using System;
using System.Collections.Generic;
using UnityEngine;

internal sealed partial class Jet
{
    internal bool concorde=>type==Airliner.Concorde;
    const float TipStationC=ConcordeSystems.Length;
    const float NoseJointC=6.85f;
    const int CreamC=0xa4a39c,DeckGrayC=0x585d58,NacelleC=0xeff0ed;
    const int WindshieldInsideC=0x953696f,VisorInsideC=0x848626c;
    const float CabinWindowC=.141f,WindowHalfHeightC=.167f;
    Transform noseC,visorC,ratArmC,ratRotorC;
    float ratTravelC,ratTurnC;
    readonly Transform[] concordeTips=new Transform[2];
    readonly Transform[] ruddersC=new Transform[2];
    readonly Transform[] deltaC=new Transform[2],elevonC=new Transform[12];
    readonly Transform[] exitC=new Transform[6];
    readonly float[] exitTravelC=new float[6];
    internal readonly float[] concordeDoors=new float[6];
    internal float NoseC,VisorC,MachC;
    internal bool ConcordeOpen=>Array.Exists(exitTravelC,t=>t>.025f);
    static Vector3 C(float x,float y,float d)=>V(x,y,ConcordeSystems.Z(d));
    static readonly float[,] fuselageC={
        {0,.014f,-.686f,-.701f,-.673f},{.55f,.095f,-.644f,-.748f,-.534f},
        {2,.286f,-.528f,-.863f,-.182f},{4,.553f,-.372f,-1.103f,.227f},
        {5.72f,.809f,-.221f,-1.372f,.617f},{6.85f,1.028f,-.104f,-1.530f,.913f},
        {7.78f,1.145f,-.066f,-1.581f,1.290f},{8.92f,1.287f,-.012f,-1.595f,1.574f},
        {10.24f,1.391f,.018f,-1.591f,1.591f},{12.38f,1.44f,.024f,-1.580f,1.568f},
        {22.5f,1.44f,.025f,-1.585f,1.565f},{31.7f,1.417f,.021f,-1.541f,1.548f},
        {41.5f,1.440f,.042f,-1.549f,1.563f},{49.1f,1.400f,.055f,-1.474f,1.559f},
        {51.50f,1.293f,.075f,-1.263f,1.485f},{53.18f,1.166f,.148f,-.987f,1.388f},
        {55.28f,.956f,.221f,-.724f,1.200f},{57.20f,.686f,.227f,-.443f,.961f},
        {59.12f,.442f,.187f,-.247f,.690f},{61.35f,.179f,.207f,-.006f,.412f},
        {62.10f,.056f,.192f,.136f,.248f}
    };
    static float SectionC(float d,int k)=>StationCurveC(fuselageC,d,k);
    static float StationCurveC(float[,] table,float d,int k)
    {
        int j=1,last=table.GetLength(0)-1;
        while(j<last&&d>table[j,0])j++;
        int i=j-1,a=Math.Max(0,i-1),b=Math.Min(last,j+1);
        float span=table[j,0]-table[i,0],t=Mathf.InverseLerp(table[i,0],table[j,0],d);
        float from=table[i,k],to=table[j,k];
        float m=(to-table[a,k])*span/(table[j,0]-table[a,0]);
        float n=(table[b,k]-from)*span/(table[b,0]-table[i,0]);
        return Mathf.Lerp(from,to,t*t*(3-2*t))+t*(1-t)*((1-t)*m-t*n);
    }
    static Vector3 SkinC(int side,float d,float y,float inset=0)
    {
        float mid=SectionC(d,2),end=SectionC(d,y>=mid?4:3),f=Mathf.Clamp01((y-mid)/(end-mid));
        return C(side*Mathf.Max(0,SectionC(d,1)-inset)*Mathf.Pow(1-f*f,.489f),
            Mathf.Lerp(mid,end,f)-Mathf.Sign(y-mid)*inset*f,d);
    }
    Vector3 SmoothSkinC(int side,float d,float y)
    {
        var p=SkinC(side,d,y);
        float mid=SectionC(d,2);
        int cap=y>=mid?4:3,dir=cap==4?1:-1;
        float span=Mathf.Abs(SectionC(d,cap)-mid);
        float t=Mathf.Clamp01(Mathf.Abs(p.y-mid)/span);
        float lo=Mathf.Max(0,d-.013f),hi=Mathf.Min(TipStationC,d+.013f);
        Vector3 At(float station,float level)=>SkinC(side,station,
            Mathf.Lerp(SectionC(station,2),SectionC(station,cap),level));
        var fore=At(hi,t)-At(lo,t);
        var around=At(d,Mathf.Min(1,t+.009f))-At(d,Mathf.Max(0,t-.009f));
        flatNormals[vertices.Count]=(side*dir*Vector3.Cross(fore,around)).normalized;
        return p;
    }
    static float CenterWindowC(float d)=>ConcordeSystems.Floor(ConcordeSystems.Z(d))+1.087f;
    static readonly float[] DeckFrameStationsC={7.04f,7.16f,7.29f,7.34f,7.76f,7.79f,7.92f,8.05f,8.12f,8.24f,8.45f,8.92f,9.64f};
    static float DeckSillC(float d)=>Mathf.Lerp(.57f,.792f,Mathf.InverseLerp(7.04f,9.64f,d));
    static float DeckHeaderC(float d)
    {
        float side=Mathf.Lerp(.862f,1.328f,Mathf.InverseLerp(7.04f,8.92f,d));
        float windscreen=Mathf.SmoothStep(0,1,Mathf.InverseLerp(7.04f,7.34f,d))*
            (1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(7.79f,8.12f,d)));
        return Mathf.Lerp(side,SectionC(d,4)-.0068f,windscreen);
    }
    static readonly float[] windowsC=WindowsC();
    static float[] WindowsC()
    {
        var list=new List<float>();
        for(float d=15.82f;d<43.81f;d+=.535f)
            if(Math.Abs(d-ConcordeSystems.Exit(4))>.66f)list.Add(d);
        return list.ToArray();
    }
    static bool AtWindowC(float d)=>Array.Exists(windowsC,w=>Mathf.Abs(w-d)<CabinWindowC);
    int ExitAtC(int side,float d)
    {
        for(int i=0;i<exitC.Length;i++)
            if(ConcordeSystems.Side(i)==side&&Mathf.Abs(ConcordeSystems.Exit(i)-d)<ConcordeSystems.DoorWidth(i)*.5f+.016f)return i;
        return -1;
    }
    float SillC(int i)=>ConcordeSystems.Floor(ConcordeSystems.Z(ConcordeSystems.Exit(i)))+.027f;

    void BandC(int side,float a,float b,int paint,Func<float,float> lower,Func<float,float> upper,int n=11,
        float inset=0,bool inner=false,bool roundBottom=false)
    {
        float at=(a+b)*.5f;
        if(upper(at)<=SectionC(at,3)||lower(at)>=SectionC(at,4))return;
        Grid(paint,Mathf.Max(1,Mathf.CeilToInt((b-a)*(a<10?36:6))),n,(u,v)=>{
            float d=Mathf.Lerp(a,b,u);
            float low=Mathf.Max(SectionC(d,3),lower(d)),high=Mathf.Min(SectionC(d,4),upper(d));
            if(roundBottom||low==SectionC(d,3))v=1-Mathf.Cos(v*Mathf.PI*.5f);
            if(high==SectionC(d,4))v=Mathf.Sin(v*Mathf.PI*.5f);
            float y=v<=0?low:v>=1?high:Mathf.Lerp(low,high,v);
            return inset==0&&!inner?SmoothSkinC(side,d,y):SkinC(side,d,y,inset);
        },(side<0)!=inner);
    }

    void BodyC()
    {
        var pivot=C(0,-.517f,NoseJointC);
        noseC=Begin("Concorde droop nose and radome",root,pivot);
        foreach(int side in new[]{-1,1}){
            Grid(SkinPaint,116,64,(u,v)=>NoseRingC(side,NoseLipC*u,v),side<0);
            BandC(side,.076f,.106f,0x929da2,_=>-2,_=>4,30,.0001f);
            BandC(side,1.09f,1.100f,0xaeb9ba,_=>-2,_=>4,32,-.002f);
            for(int j=0;j<16;j++){
                float d=1.41f+.036f*j;
                Rod(0x959ea2,SkinC(side,d,-.622f,-.004f),SkinC(side,d+.036f,-.622f,-.004f),.0042f,7);
            }
            for(int j=0;j<12;j++){
                float t=(j+.5f)*Mathf.PI/12;
                float y=Mathf.Lerp(SectionC(1.12f,3),SectionC(1.12f,4),.5f-.5f*Mathf.Cos(t));
                Rod(0x737c83,SkinC(side,1.12f,y),SkinC(side,1.12f,y,-.005f),.003f,7);
            }
        }
        Rod(0x78838a,C(0,-.688f,0),C(0,-.687f,.19f),.021f,19);
        BuildCollarC(pivot);
        visorC=Begin("Concorde visor rail carriage",noseC,pivot,pivot);
        MakeConcordePane(WindshieldInsideC,.145f);
        MakeConcordePane(VisorInsideC,.234f);
        BuildVisorC();
        Begin("Concorde fixed pressure shell and flight deck glazing",root,Vector3.zero);
        var cuts=new SortedSet<float>(DeckFrameStationsC){NoseJointC,BayFrontC,BayAftC,MainFrontC,MainRearC,TipStationC};
        for(float d=NoseJointC+.371f;d<TipStationC;d+=.371f)cuts.Add(d);
        foreach(float d in windowsC){
            cuts.Add(d-CabinWindowC);
            cuts.Add(d+CabinWindowC);
        }
        for(int j=0;j<exitC.Length;j++){
            float d=ConcordeSystems.Exit(j),w=ConcordeSystems.DoorWidth(j)*.5f+.016f;
            cuts.Add(d-w-.08f);cuts.Add(d-w);cuts.Add(d+w);cuts.Add(d+w+.08f);
        }
        foreach(int side in new[]{-1,1}){
            float a=7.04f;
            foreach(float b in cuts){
                if(!(b>a))continue;
                float d=(a+b)*.5f;
                int door=ExitAtC(side,d);
                bool wind=d<9.64f&&d>7.04f,window=AtWindowC(d),bay=d>BayFrontC&&d<BayAftC;
                Func<float,float> lo=s=>s<=9.64f?DeckSillC(s):CenterWindowC(s)-WindowHalfHeightC;
                Func<float,float> hi=s=>s<=9.64f?DeckHeaderC(s):CenterWindowC(s)+WindowHalfHeightC;
                // Give the shared edge identical vertical samples on
                // either side of a well, window or passenger-door cut.
                float Bottom(float s){
                    float noseCut=Mathf.Clamp01(1-Mathf.Max(BayFrontC-s,s-BayAftC)/.49f);
                    float mainCut=Mathf.Clamp01(1-Mathf.Max(MainFrontC-s,s-MainRearC)/.55f);
                    if(noseCut>0)return BellyC(s,noseCut*BayHalfC);
                    return Mathf.Lerp(SectionC(s,3),-.91f,mainCut*mainCut);
                }
                float FrameHeight(float s,bool top){
                    float y=top?hi(s):lo(s);
                    if(s<10||s>50)return y;
                    for(int j=0;j<exitC.Length;j++){
                        if(ConcordeSystems.Side(j)!=side)continue;
                        float gap=Mathf.Abs(s-ConcordeSystems.Exit(j))-.5f*ConcordeSystems.DoorWidth(j)-.016f;
                        if(gap<.08f)return Mathf.Lerp(SillC(j)+(top?ConcordeSystems.DoorHeight(j):0),y,gap/.08f);
                    }
                    return y;
                }
                if(!bay&&(d<MainFrontC||d>MainRearC))
                    BandC(side,a,b,SkinPaint,_=>-5,Bottom,12);
                BandC(side,a,b,SkinPaint,Bottom,s=>FrameHeight(s,false),24,roundBottom:true);
                BandC(side,a,b,SkinPaint,s=>FrameHeight(s,true),_=>5,14);
                if(door<0&&!window){
                    BandC(side,a,b,wind?DeckGlazing:SkinPaint,s=>FrameHeight(s,false),s=>FrameHeight(s,true),24);
                    if(wind){
                        BandC(side,a,b,WindshieldInsideC,lo,hi,14,.014f,true);
                        BandC(side,a,b,0x363938,lo,s=>lo(s)+.028f,4,-.010f);
                        BandC(side,a,b,0x363938,s=>hi(s)-.020f,hi,5,-.010f);
                        DeckWindowSealC(side,a,b,lo,false);
                        DeckWindowSealC(side,a,b,hi,true);
                    }
                }
                a=b;
            }
            foreach(float d in windowsC){
                Vector3 Pane(float t,float scale,float inset){
                    float angle=Tau*t,c=Mathf.Cos(angle),s=Mathf.Sin(angle);
                    float r=Mathf.Pow(Mathf.Pow(Mathf.Abs(c),3.4f)+Mathf.Pow(Mathf.Abs(s),3.4f),1/3.4f);
                    float at=d+CabinWindowC*scale*c/r;
                    return SkinC(side,at,CenterWindowC(at)+WindowHalfHeightC*scale*s/r,inset);
                }
                Grid(SkinPaint,48,3,(u,v)=>{
                    float angle=Tau*u;
                    float edge=1/Mathf.Max(Mathf.Abs(Mathf.Sin(angle)),Mathf.Abs(Mathf.Cos(angle)));
                    float at=d+CabinWindowC*Mathf.Cos(angle)*edge;
                    return Vector3.Lerp(SkinC(side,at,CenterWindowC(at)+WindowHalfHeightC*Mathf.Sin(angle)*edge),
                        Pane(u,1,0),v);
                },side<0);
                Grid(0x959da0,48,4,(u,v)=>Pane(u,1-.189f*v,.035f*v),side<0);
                Grid(PassengerGlazing,48,4,(u,v)=>Pane(u,.811f*(1-v),.035f),side<0);
            }
            FrameC(side,7.062f,7.111f,.033f);
            FrameC(side,7.88f,8.231f,.043f);
            FrameC(side,9.605f,9.594f,.035f);
            WiperC(side);
        }
        for(int i=0;i<exitC.Length;i++)BuildExitC(i);
        PaintConcordeTitles();
        Flush();
    }

    void DeckWindowSealC(int side,float a,float b,Func<float,float> height,bool upper)
    {
        int n=Mathf.Max(2,Mathf.CeilToInt((b-a)*28));
        Vector3 P(float u,float v)
        {
            float d=Mathf.Lerp(a,b,u),y=height(d);
            float thickness=upper?Mathf.Lerp(-.018f,.030f,v):Mathf.Lerp(.026f,-.057f,v);
            return SkinC(side,d,y+thickness,Mathf.Lerp(-.011f,.091f,v));
        }
        Grid(DeckShadeC,n,7,P,(side<0)==upper);
        Grid(DeckShadeC,n,7,P,(side<0)!=upper);
    }

    void MakeConcordePane(int key,float alpha)
    {
        Glazing(Paint(key),alpha);
    }

    void FrameC(int side,float foot,float crown,float width)
    {
        Vector3 At(float t,float u,float inset)
        {
            float d=Mathf.Lerp(foot,crown,t)+width*(u-.5f);
            float y=Mathf.Lerp(DeckSillC(d)+.006f,DeckHeaderC(d)-.006f,t);
            return SkinC(side,d,y,inset);
        }
        Grid(0x454740,5,24,(u,v)=>At(v,u,-.014f),side<0);
        Grid(DeckShadeC,5,24,(u,v)=>At(v,u,.067f),side>0);
        foreach(float edge in new[]{0,1})
            Grid(0x2a2a25,4,24,(u,v)=>At(v,edge,Mathf.Lerp(-.014f,.067f,u)),(side<0)==(edge==0));
    }

    void BuildExitC(int i)
    {
        int side=ConcordeSystems.Side(i);
        float d=ConcordeSystems.Exit(i),width=ConcordeSystems.DoorWidth(i),bottom=SillC(i),height=ConcordeSystems.DoorHeight(i);
        Vector3 P(float u,float v,float inset)=>SkinC(side,d+(u-.5f)*width,bottom+height*v,inset);
        // Continue the jamb through the full wall depth. The rebate
        // stays fixed when the leaf swings clear of the opening.
        Begin("Concorde door jamb "+i,root,Vector3.zero);
        for(int k=0;k<2;k++){
            float x=k==0?-.016f/width:1+.016f/width;
            float inner=k==0?.016f:.984f,top=k==0?.013f:.986f;
            Grid(0x454942,3,28,(u,v)=>P(Mathf.Lerp(x,inner,u),v,0),side<0!=(k==1));
            Grid(0x454942,15,2,(u,v)=>P(u,Mathf.Lerp(k,top,v),0),side<0!=(k==1));
            Grid(CreamC,3,28,(u,v)=>P(inner,v,u*.126f),side<0!=(k==0));
            Grid(CreamC,15,3,(u,v)=>P(u,top,.126f*v),side<0!=(k==0));
        }
        var hinge=P(.014f,.5f,-.006f);
        exitC[i]=Begin("Concorde pressure door "+ConcordeSystems.Doors[i],root,hinge);
        Grid(SkinPaint,12,19,(u,v)=>P(.014f+.972f*u,.011f+.977f*v,-.006f),side<0);
        Grid(0xd0c9b8,12,19,(u,v)=>P(.020f+.96f*u,.013f+.969f*v,.052f),side>0);
        foreach(float top in new[]{.012f,.989f})Grid(0x777d7c,15,3,(u,v)=>P(u,top+.006f*v,-.009f),side<0);
        foreach(float edge in new[]{.010f,.990f})Grid(0x777d7c,3,18,(u,v)=>P(edge+.006f*u,v,-.009f),side<0);
        // Join pressure panel and cabin lining with an edge strip. Its
        // thickness is visible from the stair as the hatch swings out.
        for(int edge=0;edge<2;edge++){
            float u=edge==0?.014f:.986f,v=edge==0?.011f:.988f;
            Grid(0x666b6c,19,2,(a,b)=>P(u,.011f+.977f*a,Mathf.Lerp(-.006f,.059f,b)),(side<0)!=(edge==0));
            Grid(0x868782,12,2,(a,b)=>P(.014f+.972f*a,v,Mathf.Lerp(-.006f,.059f,b)),(side<0)==(edge==0));
        }
        var grip=P(.779f,.525f,-.040f);
        Box(0x61717a,grip,V(.032f,.095f,.215f));
        Rod(Al,grip+V(-.032f*side,.081f,0),grip+V(-.032f*side,-.053f,0),.012f,14);
        Rod(Al,P(.743f,.560f,.092f),P(.743f,.449f,.092f),.018f,12);
        Rod(0x9d681e,P(.2f,.118f,.10f),P(.8f,.118f,.10f),.021f,12);
    }

    internal bool PickConcordeEntry(Ray ray,float maximum,out int picked,out float distance)
    {
        picked=-1;distance=maximum;
        for(int i=0;i<exitC.Length;i++){
            float d=ConcordeSystems.Exit(i),z=ConcordeSystems.Z(d);
            int side=ConcordeSystems.Side(i);
            if(Mathf.Abs(ray.origin.z-z)>1.14f||ray.direction.x*side<.002f)continue;
            float floor=SillC(i),width=ConcordeSystems.DoorWidth(i),height=ConcordeSystems.DoorHeight(i);
            var panel=SkinC(side,d,floor+height*.52f,.098f);
            if(exitTravelC[i]>.55f)
                panel=SkinC(side,d-width*.45f,floor+height*.56f,.095f);
            Vector3 size=exitTravelC[i]>.55f?V(.23f,.43f,.23f):V(.27f,height,width);
            if(!new Bounds(panel,size).IntersectRay(ray,out float hit)||hit<0||hit>=distance)continue;
            picked=i;distance=hit;
        }
        return picked>=0;
    }

    // Six surfaces in three pairs. The fixed nacelle bridge separates
    // the inner pair from the middle pair on each wing.
    static readonly float[] ElevonStationsC={1.47f,2.67f,3.886f,7.134f,8.66f,10.10f,11.48f,12.56f};
    static int PairStartC(int pair)=>pair==0?0:2*pair+1;
    static readonly float[,] wingC={
        {0,13.79f,49.30f,-.75f,.700f},{1.40f,15.89f,48.58f,-.84f,.641f},
        {2.2f,21.59f,48.49f,-.888f,.557f},{3.65f,28.64f,48.31f,-.938f,.414f},
        {5.18f,33.04f,48.28f,-.952f,.309f},{7.0f,36.74f,48.21f,-.988f,.226f},
        {9.2f,40.17f,47.36f,-1.031f,.136f},{11.14f,43.39f,46.81f,-1.089f,.081f},
        {12.20f,44.76f,46.47f,-1.147f,.051f},{12.78f,45.74f,46.16f,-1.190f,.021f}
    };
    static Vector3 FoilC(int side,float x,float chord,int face)
    {
        float lead=StationCurveC(wingC,x,1),end=StationCurveC(wingC,x,2);
        float depth=StationCurveC(wingC,x,4),baseY=StationCurveC(wingC,x,3);
        float section=Mathf.Sin(Mathf.PI*chord);
        return C(x*side,baseY+.112f*section+depth*face*Mathf.Pow(Mathf.Max(0,section),.77f),Mathf.Lerp(lead,end,chord));
    }

    void WingC(int side)
    {
        int index=side<0?0:1;
        var origin=FoilC(side,1.48f,.47f,0);
        deltaC[index]=Begin("Concorde ogival delta spar "+side,root,origin);
        float Hinge(float x)=>Mathf.Lerp(.826f,.718f,Mathf.InverseLerp(1.47f,12.56f,x));
        for(int face=-1;face<=1;face+=2){
            int beam=face;
            if(beam<0){LowerWingC(side);continue;}
            Grid(Al,78,11,(u,v)=>FoilC(side,Mathf.Lerp(.88f,12.78f,u),.12f*v,beam),side*face<0);
            Grid(SkinPaint,90,53,(u,v)=>{
                float x=Mathf.Lerp(.88f,12.78f,u);
                float end=x<1.47f||x>12.56f?1:Hinge(x);
                var p=FoilC(side,x,Mathf.Lerp(.12f,end,v),beam);
                if(beam>0&&x<1.45f){
                    // Terminate the upper root behind the outer skin, outside the
                    // cabin liner. The old full-depth section crossed the cabin.
                    float at=ConcordeSystems.Station(p.z);
                    p.x=side*Mathf.Max(x,Mathf.Abs(SkinC(side,at,p.y,.043f).x));
                }
                return p;
            },side*face<0);
        }
        for(int i=0;i<10;i++){
            float x=1.48f+i*1.076f;
            Grid(0xa3acad,1,24,(u,v)=>FoilC(side,x+u*.008f,Mathf.Lerp(.132f,Hinge(x)-.02f,v),1)+V(0,.008f,0),side<0);
        }
        foreach(int face in new[]{-1,1})
            Grid(SkinPaint,32,15,(u,v)=>{
                float x=Mathf.Lerp(ElevonStationsC[2],ElevonStationsC[3],u);
                return FoilC(side,x,Mathf.Lerp(Hinge(x),1,v),face);
            },side*face<0);
        for(int pair=0;pair<3;pair++){
            float from=ElevonStationsC[PairStartC(pair)],to=ElevonStationsC[PairStartC(pair)+2];
            var hinge=FoilC(side,from,Hinge(from),0);
            var end=FoilC(side,to,Hinge(to),0);
            for(int member=0;member<2;member++){
                int station=2*pair+member;
                float lo=ElevonStationsC[PairStartC(pair)+member],hi=ElevonStationsC[PairStartC(pair)+member+1];
                elevonC[6*index+station]=Begin("Concorde elevon "+side+" "+(station+1),deltaC[index],hinge,origin);
                foreach(int face in new[]{-1,1})
                    Grid(SkinPaint,23,15,(u,v)=>{
                        float x=Mathf.Lerp(lo+.008f,hi-.009f,u);
                        return FoilC(side,x,Mathf.Lerp(Hinge(x)+.0018f,1,v),face);
                    },side*face<0);
                foreach(int endpoint in new[]{0,1}){
                    float x=endpoint==0?lo+.008f:hi-.009f;
                    Grid(0xa8aca7,13,4,(u,v)=>Vector3.Lerp(FoilC(side,x,Mathf.Lerp(Hinge(x),1,u),-1),
                        FoilC(side,x,Mathf.Lerp(Hinge(x),1,u),1),v),(endpoint==0)==(side<0));
                }
                if(member==0)Rod(0x778184,hinge,end,.016f,14);
            }
        }
        Begin("Concorde servo and RAT fairings "+side,deltaC[index],origin,origin);
        foreach(float x in new[]{2.42f,8.56f,11.38f}){
            float width=x<3?.274f:x<8?.247f:.141f;
            float length=x<3?3.78f:x<8?2.66f:1.682f;
            var datum=FoilC(side,x,.755f,-1);
            Grid(0xacb2b1,23,27,(u,v)=>{
                float a=u*Tau;
                float contour=Mathf.Pow(Mathf.Clamp01(Mathf.Sin(Mathf.PI*v)),.78f);
                return datum+V(Mathf.Cos(a)*width*contour,-.048f+.169f*Mathf.Sin(a)*contour,
                    length*(.69f-v));
            },true);
            for(int f=0;f<5;f++){
                float pz=datum.z+length*(.255f-.103f*f);
                Rod(0x9aa3a4,V(datum.x-width*.89f,datum.y-.03f,pz),V(datum.x+width*.89f,datum.y-.03f,pz),.007f,10);
            }
        }
        var tip=FoilC(side,12.73f,.63f,0);
        concordeTips[index]=Begin("Concorde tip sockets "+side,deltaC[index],tip,origin);
        Ball(side<0?RedLens:GreenLens,tip+V(side*.010f,.020f,0),V(.060f,.043f,.100f),18);
        Ball(WingStrobe,tip+V(0,.014f,-.112f),V(.046f,.037f,.065f),17);
        var light=FoilC(side,2.96f,.082f,-1)+V(0,-.06f,.035f);
        MainLampC(index,origin,light);
        EnginesC(side);
    }

    static float FinFrontC(float u)=>48.41f+7.18f*u-.72f*u*u;
    static float FinBackC(float u)=>60.12f-1.14f*u-1.17f*u*u;
    static Vector3 TailC(int f,float u,float v)
    {
        float y=Mathf.Lerp(.74f,5.94f,u);
        float w=.511f*(1-.92f*u)*Mathf.Pow(Mathf.Max(0,Mathf.Sin(Mathf.PI*v)),.70f);
        float d=Mathf.Lerp(FinFrontC(u),FinBackC(u),v);
        if(d<50.35f)y=Mathf.Max(y,SectionC(d,4)-.045f);
        return C(w*f,y,d);
    }
    void FinC()
    {
        Begin("Concorde vertical stabilizer",root,Vector3.zero);
        foreach(int f in new[]{-1,1}){
            Grid(Al,43,5,(u,v)=>TailC(f,u,.094f*v),f>0);
            Grid(Fin,52,38,(u,v)=>TailC(f,u,Mathf.Lerp(.094f,.733f,v)),f>0);
        }
        for(int part=0;part<2;part++){
            float a=part==0?.072f:.549f,b=part==0?.545f:.989f;
            var pivot=TailC(0,a,.735f);
            ruddersC[part]=Begin("Concorde "+(part==0?"lower":"upper")+" rudder",root,pivot);
            foreach(int f in new[]{-1,1})
                Grid(Fin,32,19,(u,v)=>TailC(f,Mathf.Lerp(a,b,u),Mathf.Lerp(.739f,1,v)),f>0);
        }
        Ball(Al,TailC(0,.998f,.54f),V(.062f,.010f,.121f),19);
        Begin("Concorde top and belly beacons",root,Vector3.zero);
        BeaconFixture(SkinC(1,20.24f,1.567f),1);
        BeaconFixture(SkinC(1,28.27f,-1.552f),-1);
        Flush();
    }

    internal Vector3 WingtipC(int side)=>concordeTips[side<0?0:1].position;

    void PoseC(float elevator,float roll,float yaw,JetModel.WingResponse response,float dt)
    {
        if(ratArmC){
            bool outboard=ServicesC!=null&&ServicesC.RatOut;
            ratTravelC=Mathf.MoveTowards(ratTravelC,outboard?1:0,dt*1.2f);
            if(ratArmC.gameObject.activeSelf!=(ratTravelC>.005f))ratArmC.gameObject.SetActive(ratTravelC>.005f);
            ratArmC.localRotation=Quaternion.Euler(0,0,-78*(1-ratTravelC));
            ratTurnC=Mathf.Repeat(ratTurnC+Mathf.Clamp(equivalentKnots,0,345)*28*dt*ratTravelC,360);
            ratRotorC.localRotation=Quaternion.Euler(0,0,ratTurnC);
        }
        noseC.localRotation=Quaternion.Euler(NoseC,0,0);
        FitCollarC();
        SlideVisorC();
        for(int i=0;i<2;i++){
            int side=i==0?-1:1;
            deltaC[i].localRotation=Quaternion.Euler(0,0,side*(i==0?response.left:response.right)*Mathf.Rad2Deg/11.6f);
            for(int pair=0;pair<3;pair++){
                float inboard=ElevonStationsC[PairStartC(pair)],outboard=ElevonStationsC[PairStartC(pair)+2];
                float h(float x)=>Mathf.Lerp(.826f,.718f,Mathf.InverseLerp(1.47f,12.56f,x));
                Vector3 axis=FoilC(side,outboard,h(outboard),0)-FoilC(side,inboard,h(inboard),0);
                float stop=pair==0?9f:23.5f;
                float demand=ConcordeSystems.Incidence(elevator,pair==0?0:roll,side,MachC);
                float angle=side*Mathf.Clamp(demand*(pair==0?.429f:1),-stop,stop);
                var rotation=Quaternion.AngleAxis(angle,axis.normalized);
                elevonC[6*i+2*pair].localRotation=rotation;
                elevonC[6*i+2*pair+1].localRotation=rotation;
            }
        }
        foreach(var rudder in ruddersC)
            rudder.localRotation=Quaternion.AngleAxis(yaw*(MachC>1.3f?13:27),V(0,1,-.38f).normalized);
        for(int i=0;i<exitC.Length;i++){
            float t=exitTravelC[i]=Mathf.Clamp01(concordeDoors[i]);
            exitC[i].localRotation=Quaternion.Euler(0,-ConcordeSystems.Side(i)*103*ConcordeSystems.Smooth(t),0);
        }
        PoseOlympusC(dt);
    }
}
