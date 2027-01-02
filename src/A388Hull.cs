using System;
using System.Collections.Generic;
using UnityEngine;

internal sealed partial class Jet
{
    internal bool a388=>type==Airliner.A388;
    const float WindowX388=.155f,WindowY388=.215f;
    readonly Transform[] doors388=new Transform[Airbus380.ExitCount];
    readonly Vector3[] doorOrigin388=new Vector3[Airbus380.ExitCount];
    internal readonly float[] entryTravel388=new float[Airbus380.ExitCount];
    static readonly float[,] loft388={
        {0,.014f,-1.411f,-1.431f,-1.391f},{.36f,.867f,-1.388f,-2.104f,-.591f},
        {.89f,1.384f,-1.271f,-2.722f,.260f},{1.61f,1.952f,-1.093f,-3.144f,1.121f},
        {2.21f,2.331f,-.961f,-3.371f,1.821f},{3.11f,2.716f,-.745f,-3.648f,2.530f},
        {4.31f,2.971f,-.545f,-3.792f,3.103f},{5.76f,3.175f,-.329f,-3.911f,3.614f},
        {7.74f,3.388f,-.074f,-3.984f,4.033f},{10.06f,3.515f,.108f,-4.006f,4.284f},
        {13.34f,3.570f,.236f,-4.020f,4.449f},{26.89f,3.570f,.240f,-4.029f,4.474f},
        {44.28f,3.570f,.287f,-4.021f,4.501f},{48.06f,3.488f,.360f,-3.831f,4.509f},
        {51.89f,3.218f,.595f,-3.435f,4.521f},{55.12f,2.916f,.787f,-2.871f,4.461f},
        {58.68f,2.401f,.976f,-2.104f,4.256f},{62.08f,1.711f,1.199f,-1.147f,3.938f},
        {65.52f,1.078f,1.427f,-.182f,3.501f},{67.96f,.599f,1.654f,.711f,3.141f},
        {70.48f,.385f,1.882f,1.203f,2.727f},{72.24f,.228f,1.934f,1.517f,2.338f},
        {72.73f,.119f,1.943f,1.761f,2.128f}
    };

    static float Loft388(float[,] table,float station,int k)
    {
        int last=table.GetLength(0)-1,j=1;
        while(j<last&&station>table[j,0])j++;
        int i=j-1,a=Math.Max(0,i-1),b=Math.Min(last,j+1);
        float start=table[i,0],end=table[j,0],span=end-start,t=Mathf.InverseLerp(start,end,station);
        float p=table[i,k],q=table[j,k];
        float m=span*(q-table[a,k])/(end-table[a,0]);
        float n=span*(table[b,k]-p)/(table[b,0]-start);
        return Mathf.Clamp(Mathf.Lerp(p,q,t*t*(3-2*t))+t*(1-t)*(m*(1-t)-n*t),Math.Min(p,q),Math.Max(p,q));
    }
    static float Shell388(float d,int col)=>col!=2&&d<loft388[3,0]?
        Dome(loft388,d,col,3,col==1?1.02f:col==4?.76f:1.1f):Loft388(loft388,d,col);
    static Vector3 X388(float x,float y,float d)=>V(x,y,Airbus380.Z(d));
    static Vector3 Skin388(int side,float d,float height,float inset=0)
    {
        float waist=Shell388(d,2),cap=Shell388(d,height<waist?3:4);
        float t=Mathf.Clamp01((height-waist)/(cap-waist));
        float width=Mathf.Max(0,Shell388(d,1)-inset);
        float x=width*Mathf.Pow(Mathf.Max(0,1-t*t),height<waist?.523f:.476f);
        return X388(side*x,Mathf.Lerp(waist,cap,t)-Mathf.Sign(height-waist)*inset*t,d);
    }
    Vector3 Smooth388(int side,float d,float height)
    {
        var p=Skin388(side,d,height);
        float centre=Shell388(d,2);
        int cap=p.y<centre?3:4,sign=cap==3?-1:1;
        float t=Mathf.InverseLerp(centre,Shell388(d,cap),p.y);
        Vector3 At(float station,float sample)=>Skin388(side,station,Mathf.Lerp(Shell388(station,2),Shell388(station,cap),sample));
        var tangent=At(Mathf.Min(Airbus380.Length,d+.017f),t)-At(Mathf.Max(0,d-.017f),t);
        var radial=At(d,Mathf.Min(1,t+.013f))-At(d,Mathf.Max(0,t-.013f));
        flatNormals[vertices.Count]=(side*sign*Vector3.Cross(tangent,radial)).normalized;
        return p;
    }
    void Band388(int side,float from,float to,int paint,Func<float,float> bottom,Func<float,float> top,int bands,float inset=0,bool liner=false)
    {
        float mid=(from+to)*.5f;
        if(top(mid)<=Shell388(mid,3)||bottom(mid)>=Shell388(mid,4))return;
        Grid(paint,from==0?14:mid<3?Mathf.Max(3,Mathf.CeilToInt((to-from)*16)):Mathf.Max(1,Mathf.CeilToInt((to-from)*2.9f)),bands,(u,v)=>{
            float d=NoseSample(from,to,u),a=Mathf.Max(bottom(d),Shell388(d,3)),b=Mathf.Min(top(d),Shell388(d,4));
            if(a==Shell388(d,3))v=1-Mathf.Cos(v*Mathf.PI*.5f);
            if(b==Shell388(d,4))v=Mathf.Sin(v*Mathf.PI*.5f);
            float height=Mathf.Lerp(a,b,v);
            return inset==0&&!liner?Smooth388(side,d,height):Skin388(side,d,height,inset);
        },(side<0)!=liner);
    }

    static float GlassY388(bool upper)=>Airbus380.Floor(upper)+1.114f;
    static readonly float[][] windowStations388={A380Windows(false),A380Windows(true)};
    static float[] A380Windows(bool upper)
    {
        var list=new List<float>();
        float from=upper?13.08f:7.54f,to=upper?53.10f:52.94f;
        for(float d=from;d<to;d+=.522f){
            bool omit=false;
            for(int i=0;i<Airbus380.ExitCount;i++)
                if(Airbus380.Upper(i)==upper&&Math.Abs(Airbus380.DoorStation(i)-d)<.736f){omit=true;break;}
            if(!omit)list.Add(d);
        }
        return list.ToArray();
    }
    static int Door388(int side,bool upper,float d)
    {
        for(int i=0;i<Airbus380.ExitCount;i++)
            if(Airbus380.Side(i)==side&&Airbus380.Upper(i)==upper&&Math.Abs(Airbus380.DoorStation(i)-d)<Airbus380.DoorWidth(i)*.5f+.011f)
                return i;
        return -1;
    }
    static bool Window388(bool upper,float d)=>Array.Exists(windowStations388[upper?1:0],w=>Mathf.Abs(w-d)<WindowX388);
    static float DeckGlassLower388(float d)=>Mathf.Lerp(.876f,1.158f,Mathf.InverseLerp(2.43f,4.56f,d));
    static float DeckGlassUpper388(float d)
    {
        float rise=Mathf.SmoothStep(.88f,.864f,Mathf.InverseLerp(2.43f,3.49f,d));
        float taper=Mathf.SmoothStep(0,.168f,Mathf.InverseLerp(3.72f,4.56f,d));
        return Mathf.Min(DeckGlassLower388(d)+rise-taper,Shell388(d,4)-.101f);
    }
    SortedSet<float> Cuts388()
    {
        var cuts=new SortedSet<float>{0,2.43f,2.55f,3.17f,3.62f,4.07f,4.56f,Airbus380.Length};
        for(float d=.278f;d<Airbus380.Length;d+=.429f)cuts.Add(d);
        foreach(int i in new[]{0,1,3}){
            cuts.Add(Airbus380.Station(BayFore388(i)));
            cuts.Add(Airbus380.Station(BayAft388(i)));
        }
        foreach(var row in windowStations388)
        foreach(float d in row){cuts.Add(d-WindowX388);cuts.Add(d+WindowX388);}
        for(int i=0;i<Airbus380.ExitCount;i++){
            float d=Airbus380.DoorStation(i),w=Airbus380.DoorWidth(i)*.5f+.011f;
            cuts.Add(d-w);cuts.Add(d+w);
        }
        return cuts;
    }

    // Complete the front panes on the section that rolls across the
    // centreline. The outboard edge shares the existing side pane grid.
    void FrontGlass388(int side,bool distance=false)
    {
        const float end=2.43f;
        float lo=DeckGlassLower388(end),hi=DeckGlassUpper388(end);
        Vector3 Point(float u,float v,float lift){
            float y=Mathf.Lerp(lo,hi,v);
            float left=1.05f,right=end;
            for(int j=0;j<19;j++){
                float d=.5f*(left+right);
                if(Shell388(d,4)>y)right=d;else left=d;
            }
            var p=Skin388(side,Mathf.Lerp(right,end,u*u),y);
            if(u==0)p.x=0;
            return p+V(0,.65f,.76f)*lift;
        }
        if(distance){
            Grid(0x29434f,14,7,(u,v)=>Point(u,v,.026f),side<0);
            return;
        }
        Grid(DeckGlazing,26,18,(u,v)=>Point(u,v,0),side<0);
        Grid(Seal388,3,22,(u,v)=>Point(.042f*u,v,.008f),side<0);
        Grid(Seal388,3,22,(u,v)=>Point(.042f*u,v,-.012f),side>0);
        for(int edge=0;edge<2;edge++){
            float t=edge==0?.012f:.985f;
            Grid(Seal388,26,3,(u,v)=>Point(u,edge==0?.055f*v:1-.055f*v,.009f),(side<0)!=(edge==1));
            for(int k=0;k<22;k++)Rod(Seal388,Point(k/22f,t,-.01f),Point((k+1)/22f,t,-.01f),.017f,8);
        }
        var hub=Point(.14f,.019f,.021f);
        Rod(Guard,hub,Point(.42f,.131f,.034f),.009f,12);
        for(int k=0;k<16;k++)
            Rod(Dark,Point(.23f+k*.04f,.117f,.028f),Point(.23f+(k+1)*.04f,.117f,.028f),.007f,9);
    }

    void Build388Body()
    {
        Begin("A380 full length double-deck pressure hull",root,Vector3.zero);
        var cuts=Cuts388();
        DomeCuts(cuts,GlassY388(false)-WindowY388,GlassY388(false)+WindowY388,
            DeckGlassLower388(2.43f),DeckGlassUpper388(2.43f));
        for(int k=1;k<=19;k++)cuts.Add(k*.099f);
        foreach(int side in new[]{-1,1}){
            float from=0;
            foreach(float to in cuts){
                if(to<=from)continue;
                float d=(from+to)*.5f;
                bool front=d<2.43f,deck=d>2.43f&&d<4.56f;
                int low=Door388(side,false,d),high=Door388(side,true,d);
                float groundWin=GlassY388(false);
                float topWin=GlassY388(true);
                Func<float,float> lowBottom=s=>low>=0?Airbus380.Sill(low):groundWin-WindowY388;
                Func<float,float> lowTop=s=>low>=0?Airbus380.Sill(low)+Airbus380.DoorHeight(low):groundWin+WindowY388;
                Func<float,float> highBottom=s=>front?DeckGlassLower388(2.43f):deck?DeckGlassLower388(s):high>=0?Airbus380.Sill(high):topWin-WindowY388;
                Func<float,float> highTop=s=>front?DeckGlassUpper388(2.43f):deck?DeckGlassUpper388(s):high>=0?Airbus380.Sill(high)+Airbus380.DoorHeight(high):topWin+WindowY388;
                if(BetweenBayEnds388(d,0)){
                    Band388(side,from,to,SkinPaint,s=>LowerHullAt(s,NoseBayHalf388),lowBottom,21);
                }else if(BetweenBayEnds388(d,3)||BetweenBayEnds388(d,1)){
                    bool body=BetweenBayEnds388(d,3);
                    float inner=body?BodyBayInner388:WingBayInner388,outer=body?BodyBayOuter388:WingBayOuter388;
                    Band388(side,from,to,SkinPaint,_=>-8,s=>LowerHullAt(s,inner),15);
                    Band388(side,from,to,SkinPaint,s=>Mathf.Min(lowBottom(s),LowerHullAt(s,outer)),lowBottom,12);
                }else Band388(side,from,to,SkinPaint,_=>-8,lowBottom,21);
                if(low<0&&!Window388(false,d))Band388(side,from,to,SkinPaint,lowBottom,lowTop,5);
                Band388(side,from,to,SkinPaint,lowTop,highBottom,8);
                if(!front&&high<0&&!Window388(true,d))Band388(side,from,to,deck?DeckGlazing:SkinPaint,highBottom,highTop,deck?14:5);
                Band388(side,from,to,SkinPaint,highTop,_=>8,21);
                if(deck){
                    Band388(side,from,to,0x333b40,highBottom,s=>highBottom(s)+.043f,4,-.018f);
                    Band388(side,from,to,0x333b40,s=>highTop(s)-.037f,highTop,4,-.018f);
                }
                from=to;
            }
            for(int row=0;row<2;row++){
                float y=GlassY388(row==1);
                foreach(float d in windowStations388[row])Window388Exterior(side,d,y);
            }
            FrontGlass388(side);
            foreach(float d in new[]{2.467f,3.108f,3.794f,4.52f}){
                float skew=d<3.2f?.147f:-.128f;
                Grid(0x4b555b,5,17,(u,v)=>{
                    float station=Mathf.Clamp(d+skew*v+.074f*(u-.5f),2.43f,4.56f);
                    return Skin388(side,station,Mathf.Lerp(DeckGlassLower388(station),DeckGlassUpper388(station),v),-.021f);
                },side<0);
                Grid(SkinPaint,3,20,(u,v)=>{
                    float station=Mathf.Clamp(d+skew*v+.042f*(u-.5f),2.43f,4.56f);
                    return Skin388(side,station,Mathf.Lerp(DeckGlassLower388(station),DeckGlassUpper388(station),v),-.028f);
                },side<0);
            }
        }
        foreach(int side in new[]{-1,1})Titles(side);
        for(int k=0;k<Airbus380.ExitCount;k++)Build388Door(k);
        Build388Fairing();
        Flush();
    }

    void Window388Exterior(int side,float d,float y)
    {
        Vector3 Pane(float t,float scale,float inset,bool square=false)
        {
            float a=Tau*t,c=Mathf.Cos(a),s=Mathf.Sin(a);
            float n=square?Math.Max(Math.Abs(c),Math.Abs(s)):Mathf.Pow(Mathf.Pow(Math.Abs(c),2.9f)+Mathf.Pow(Mathf.Abs(s),2.9f),1/2.9f);
            return Skin388(side,d+WindowX388*c*scale/n,y+WindowY388*s*scale/n,inset);
        }
        Grid(SkinPaint,28,4,(u,v)=>Vector3.Lerp(Pane(u,1.028f,0,true),Pane(u,1.005f,-.0005f),v),side<0);
        Grid(0x7f929c,28,6,(u,v)=>Pane(u,1-.17f*v,Mathf.Lerp(-.004f,.065f,v)),side<0);
        Grid(PassengerGlazing,31,6,(u,v)=>Pane(u,.827f*(1-v)+.001f,.057f),side<0);
    }

    void Build388Door(int index)
    {
        float d=Airbus380.DoorStation(index),y=Airbus380.Sill(index),width=Airbus380.DoorWidth(index),height=Airbus380.DoorHeight(index);
        int side=Airbus380.Side(index);
        Vector3 Panel388(float u,float v,float inset)=>Skin388(side,d+(u-.5f)*width,y+height*v,inset);
        var pivot=Panel388(.48f,.53f,.022f);
        var t=doors388[index]=Begin("A380 plug door "+Airbus380.Doors[index],root,pivot);
        doorOrigin388[index]=t.localPosition;
        Grid(SkinPaint,21,26,(u,v)=>Panel388(.009f+u*.984f,.018f+v*.976f,-.004f),side<0);
        Grid(0xc9c8bd,21,26,(u,v)=>Panel388(.017f+u*.967f,.025f+v*.955f,.078f),side>0);
        foreach(float edge in new[]{.014f,.987f})
            Grid(0x747e80,4,21,(u,v)=>Panel388(edge+u*.006f,v,-.008f),side<0);
        var outer=Panel388(.745f,.468f,-.039f);
        CastPanel(0x8d9da2,outer,V(.051f,.105f,.197f),Quaternion.identity,.018f);
        Rod(Steel,outer+V(side*.026f,.028f,-.072f),outer+V(side*.026f,.028f,.072f),.011f,17);
        var inner=Panel388(.722f,.578f,.108f);
        CastPanel(0x738088,inner,V(.062f,.191f,.274f),Quaternion.identity,.029f);
        Rod(0xd9d4c1,inner+V(-side*.046f,.043f,-.093f),inner+V(-side*.047f,.043f,.089f),.016f,21);
        Legend("EXIT",Panel388(.48f,.842f,.096f),.053f,0x816153,0,90*side);
        CastPanel(0xd5d0c5,Panel388(.5f,.111f,.154f),V(.308f,.325f,.907f),Quaternion.identity,.052f);
    }

    internal Vector3 EntrySill388(int i)=>Skin388(Airbus380.Side(i),Airbus380.DoorStation(i),Airbus380.Sill(i));
    internal static bool SeatLevel388(Vector3 origin,int index)
    {
        var seat=A388Seats.Seat(index);
        float height=origin.y-seat.Y;
        return height>.50f&&height<2.15f;
    }

    // A moving plug is commanded at the fixed jamb as soon as it unseats.
    // Do not make the user point through the pressure shell at a stowed leaf.
    internal Vector3 EntryTarget388(int i)
    {
        int side=Airbus380.Side(i);
        if(entryTravel388[i]>.02f)return EntryJamb388(i);
        return Skin388(side,Airbus380.DoorStation(i)+.222f*Airbus380.DoorWidth(i),
            Airbus380.Sill(i)+.578f*Airbus380.DoorHeight(i)+.043f,.157f);
    }
    Vector3 EntryJamb388(int i)
    {
        return Skin388(Airbus380.Side(i),Airbus380.DoorStation(i)+.5f*Airbus380.DoorWidth(i)+.09f,
            Airbus380.Sill(i)+1.175f,.18f);
    }
    internal bool PickEntry388(Ray ray,float limit,out int index,out float distance)
    {
        index=-1;distance=limit;
        for(int i=0;i<Airbus380.ExitCount;i++){
            float above=ray.origin.y-Airbus380.Floor(Airbus380.Upper(i));
            if(above<.45f||above>2.15f||ray.direction.x*Airbus380.Side(i)<=0)continue;
            var p=EntryTarget388(i);
            if(Mathf.Abs(p.z-ray.origin.z)>1.35f)continue;
            var size=entryTravel388[i]>.02f?V(.285f,.50f,.226f):V(.36f,1.26f,.575f);
            if(new Bounds(p,size).IntersectRay(ray,out float hit)&&hit>0&&hit<distance){index=i;distance=hit;}
        }
        return index>=0;
    }

    internal bool EntryOpen388
    {
        get{foreach(float travel in entryTravel388)if(travel>.045f)return true;return false;}
    }
    void Pose388Doors()
    {
        for(int i=0;i<doors388.Length;i++){
            float travel=entryTravel388[i],s=Airbus380.Side(i);
            float outboard=Mathf.SmoothStep(0,1,Mathf.InverseLerp(0,.43f,travel));
            float across=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.22f,1,travel));
            doors388[i].localPosition=doorOrigin388[i]+V(s*.513f*outboard,.047f*Mathf.Sin(travel*Mathf.PI),1.37f*across);
            doors388[i].localRotation=Quaternion.Euler(0,s*11f*Mathf.Sin(Mathf.PI*travel),0);
        }
    }

    internal Vector3 HullSection388(float station)
    {
        float bottom=Shell388(station,3),top=Shell388(station,4),waist=Shell388(station,2);
        return V(1.51f*Shell388(station,1),waist+.11f*(top+bottom-2*waist),.67f*(top-bottom));
    }

    void Build388Fairing()
    {
        Begin("A380 blended center wing fairing",root,Vector3.zero);
        var breaks=new SortedSet<float>{14.37f,50.78f};
        for(int i=1;i<105;i++)breaks.Add(Mathf.Lerp(14.37f,50.78f,i/105f));
        foreach(int i in new[]{1,3}){
            breaks.Add(Airbus380.Station(BayFore388(i)));
            breaks.Add(Airbus380.Station(BayAft388(i)));
        }
        foreach(int side in new[]{-1,1}){
            float from=14.37f;
            foreach(float to in breaks){
                if(from==to)continue;
                float d0=from;
                float d=(to+from)*.5f;
                from=to;
                void SkinStrip(int face,float lo,float hi){
                    Grid(SkinPaint,1,25,(u,v)=>{
                        float station=Mathf.Lerp(d0,to,u),span=FairingSpan388(station);
                        float x=Mathf.Lerp(Mathf.Min(lo,span),Mathf.Min(hi,span),v);
                        float fullness=SectionRise(Mathf.InverseLerp(14.37f,50.78f,station),1.46f);
                        return X388(side*x,-2.61f+face*.692f*fullness*
                            Mathf.Sqrt(Mathf.Max(0,1-x*x/(span*span))),station);
                    },side*face<0);
                }
                SkinStrip(1,0,8);
                bool body=BetweenBayEnds388(d,3);
                if(body||BetweenBayEnds388(d,1)){
                    SkinStrip(-1,0,body?BodyBayInner388:WingBayInner388);
                    SkinStrip(-1,body?BodyBayOuter388:WingBayOuter388,8);
                }else SkinStrip(-1,0,8);
            }
        }
    }
}
