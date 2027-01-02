using System;
using System.Collections.Generic;
using UnityEngine;

internal sealed partial class Jet
{
    internal bool dreamliner=>JetModel.Is787(type);
    internal bool short787=>type==Airliner.B788;
    internal bool stretch787=>type==Airliner.B78X;
    internal float DreamlinerGround=>short787?Boeing788.Ground:Boeing789.Ground;
    internal float MainAxle787=>short787?Boeing788.Axle:Boeing789.Axle;
    internal float EndCabin787=>stretch787?Boeing78XSeats.AftWall:short787?Boeing788Seats.AftWall:Boeing789Seats.AftWall;
    float ShellStation787(float station)=>stretch787?Boeing78X.ShellStation(station):short787?Boeing788.ShellStation(station):station;
    float MainWingStation787(float station)=>stretch787?station+3.05f:short787?station-3.04f:station;
    float EntryStation787(int index)=>stretch787?Boeing78X.Entry(index):short787?Boeing788.Entry(index):Boeing789.Entry(index);
    const float TemplateHullEnd787=62.00f;
    float HullEnd789=>ShellStation787(TemplateHullEnd787);
    const float WindowY789=.858f,WindowHalf789=.204f,WindowRise789=.340f;
    static readonly float[,] sections789={
        {0,.004f,-.622f,-.626f,-.618f},{.24f,.508f,-.597f,-1.049f,-.151f},
        {.61f,.91f,-.518f,-1.394f,.373f},{1.09f,1.332f,-.414f,-1.786f,.912f},
        {1.67f,1.713f,-.301f,-2.144f,1.393f},{2.39f,2.064f,-.182f,-2.443f,1.805f},
        {3.21f,2.336f,-.101f,-2.657f,2.164f},{4.22f,2.585f,-.041f,-2.809f,2.504f},
        {5.42f,2.765f,-.006f,-2.913f,2.798f},{7.92f,2.885f,0,-2.970f,2.970f},
        {44.36f,2.885f,0,-2.970f,2.970f},{46.87f,2.858f,.039f,-2.878f,2.946f},
        {49.43f,2.717f,.146f,-2.617f,2.850f},{51.68f,2.423f,.315f,-2.165f,2.661f},
        {54.02f,2.026f,.532f,-1.57f,2.465f},{56.16f,1.552f,.787f,-.877f,2.234f},
        {58.25f,1.053f,1.056f,-.183f,2.027f},{60.19f,.623f,1.303f,.558f,1.847f},
        {61.55f,.354f,1.475f,1.132f,1.772f},{TemplateHullEnd787,.208f,1.502f,1.315f,1.681f}
    };
    const float Crown789=1.885f;
    static readonly float[,] glass789={{0,.811f,1.729f},{2.818f,.872f,1.769f},{3.815f,.960f,1.825f}};

    float Section789(float station,int column)
    {
        if(stretch787)station=Boeing78X.ShellTemplate(station);
        else if(short787)station=Boeing788.ShellTemplate(station);
        if(column!=2&&station<sections789[3,0])return Dome(sections789,station,column,3,column==1?1.05f:column==4?.85f:1.13f);
        int last=sections789.GetLength(0)-1,upper=1;
        while(upper<last&&station>sections789[upper,0])upper++;
        int lower=upper-1,previous=Math.Max(0,lower-1),next=Math.Min(last,upper+1);
        float a=sections789[lower,column],b=sections789[upper,column];
        if(a==b)return a;
        float s0=sections789[lower,0],s1=sections789[upper,0];
        float v0=(b-sections789[previous,column])*(s1-s0)/(s1-sections789[previous,0]);
        float v1=(sections789[next,column]-a)*(s1-s0)/(sections789[next,0]-s0);
        float t=Mathf.InverseLerp(s0,s1,station);
        return Mathf.Clamp(Mathf.Lerp(a,b,t*t*(3-2*t))+t*(1-t)*((1-t)*v0-t*v1),Math.Min(a,b),Math.Max(a,b));
    }

    Vector3 Skin789(int side,float station,float y,float inset=0)
    {
        float joint=Section789(station,2),cap=Section789(station,y<joint?3:4);
        float u=Mathf.Clamp01((y-joint)/(cap-joint));
        float width=Mathf.Max(0,Section789(station,1)-inset);
        float x=width*Mathf.Pow(Mathf.Max(0,1-u*u),station>ShellStation787(59.5f)?.402f:y<joint?.535f:.5f);
        return V(side*x,Mathf.Lerp(joint,cap,u)-Mathf.Sign(y-joint)*inset*u,Boeing789.Z(station));
    }

    Vector3 ShellNormal789(int side,float station,Vector3 p)
    {
        if(station<=.0001f){flatNormals[vertices.Count]=Vector3.forward;return p;}
        float center=Section789(station,2);
        int crown=p.y<center?3:4,sign=crown==3?-1:1;
        float height=Mathf.Clamp01((p.y-center)/(Section789(station,crown)-center));
        float before=Mathf.Max(0,station-.013f),after=Mathf.Min(HullEnd789,station+.013f);
        Vector3 Sample(float where,float t)=>Skin789(side,where,Mathf.Lerp(Section789(where,2),Section789(where,crown),t));
        var across=Sample(station,Mathf.Min(1,height+.004f))-Sample(station,Mathf.Max(0,height-.004f));
        var along=Sample(after,height)-Sample(before,height);
        flatNormals[vertices.Count]=height>.999999f?sign*V(0,1,(Section789(after,crown)-Section789(before,crown))/(after-before)).normalized:
            (sign*side*Vector3.Cross(along,across)).normalized;
        return p;
    }

    float GlassCenter789(float y)
    {
        float a=.55f,b=glass789[1,0];
        for(int j=0;j<20;j++){
            float p=(a+b)*.5f;
            if(Section789(p,4)<y)a=p;else b=p;
        }
        return b;
    }
    // The side windscreen joint rakes aft as it rises. The panes, seal,
    // wiper anchor and inner post all share this station at any given height.
    static float Joint789(float height)
    {
        float t=Mathf.InverseLerp(glass789[1,1],glass789[1,2],height);
        return Mathf.Lerp(1.884f,3.146f,t)-.194f*t*(1-t);
    }
    Vector3 GlassPoint789(int side,int panel,float u,float y,float inset)
    {
        float joint=Joint789(y);
        float start=panel==0?GlassCenter789(y):joint;
        var p=Skin789(side,Mathf.Lerp(start,panel==0?joint:glass789[2,0],panel==0?u*u:u),y,inset);
        if(panel==0&&u==0)p.x=0;
        return p;
    }

    static readonly float[] baseWindows787=BuildWindows789(49.12f,Boeing789.Entry),
        shortWindows787=BuildWindows789(43.01f,Boeing788.Entry),stretchWindows787=BuildWindows789(54.64f,Boeing78X.Entry);
    float[] Windows789=>stretch787?stretchWindows787:short787?shortWindows787:baseWindows787;
    static float[] BuildWindows789(float end,Func<int,float> entry)
    {
        var windows=new List<float>();
        for(int i=0;7.41f+i*.534f<end;i++){
            float station=7.41f+i*.534f;
            bool door=false;
            for(int j=0;j<8;j++)if(Math.Abs(station-entry(j))<.91f)door=true;
            if(!door)windows.Add(station);
        }
        return windows.ToArray();
    }

    void Body789()
    {
        for(int side=-1;side<=1;side+=2){
            var cuts=new SortedSet<float>{NoseBayFore789,NoseBayAft789,0,glass789[1,0],glass789[2,0],HullEnd789,MainWingStation787(MainBayFore789),MainWingStation787(MainBayAft789)};
            for(int i=1;i*.38f<HullEnd789;i++)cuts.Add(i*.38f);
            for(int i=0;i<sections789.GetLength(0);i++)cuts.Add(ShellStation787(sections789[i,0]));
            foreach(float d in Windows789){cuts.Add(d-WindowHalf789);cuts.Add(d+WindowHalf789);}
            for(int i=0;i<8;i++)if(Boeing789.Side(i)==side){
                float door=EntryStation787(i);
                cuts.Add(door-Boeing789.DoorWidth*.5f-.036f);cuts.Add(door+Boeing789.DoorWidth*.5f+.036f);
            }

            Begin("787 molded pressure shell "+side,root,Vector3.zero);
            DomeCuts(cuts,WindowY789-WindowRise789,Crown789);
            float before=0;
            foreach(float next in cuts){
                float a=before,mid=(before+next)*.5f;
                if(next-a<.0001f)continue;
                before=next;
                void Band(int rgb,float low,float high,int cells)
                {
                    if(Section789(mid,4)<=low||Section789(mid,3)>=high)return;
                    Vector3 P(float u,float v,float inset)
                    {
                        float st=NoseSample(a,next,u);
                        float baseY=Section789(st,3),cap=Section789(st,4);
                        float start=rgb==Belly&&mid>NoseBayFore789&&mid<NoseBayAft789?LowerHullAt(st,NoseBayHalf789):low;
                        float bottom=Mathf.Max(start,baseY),top=Mathf.Min(high,cap);
                        float y=bottom==baseY?top-(top-bottom)*Mathf.Cos(v*Mathf.PI*.5f):
                            top==cap?bottom+(top-bottom)*Mathf.Sin(v*Mathf.PI*.5f):Mathf.Lerp(bottom,top,v);
                        var p=Skin789(side,st,y,inset);
                        return inset==0?ShellNormal789(side,st,p):p;
                    }
                    Grid(rgb,a==0?12:mid<1.6f?6:mid<6.5f||mid>ShellStation787(55f)?4:1,cells,(u,v)=>P(u,v,0),side<0);
                    if(mid>glass789[2,0]&&mid<ShellStation787(54.68f)&&high>Boeing789.Floor)
                        Grid(0xdddcd6,1,cells,(u,v)=>P(u,v,.146f),side>0);
                }
                int opening=-1;
                for(int i=0;i<8;i++)if(Boeing789.Side(i)==side&&
                    Math.Abs(mid-EntryStation787(i))<Boeing789.DoorWidth*.5f+.036f)opening=i;
                bool window=Array.Exists(Windows789,w=>Math.Abs(mid-w)<WindowHalf789);
                bool bay=mid>MainWingStation787(MainBayFore789)&&mid<MainWingStation787(MainBayAft789);
                if(!bay)Band(Belly,-6,-1.637f,13);
                Band(StripePaint,-1.637f,-1.595f,2);
                Band(SkinPaint,-1.595f,opening>=0?Boeing789.Sill(opening):WindowY789-WindowRise789,13);
                if(opening>=0)Band(SkinPaint,Boeing789.Sill(opening)+Boeing789.DoorHeight+.052f,6,16);
                else{
                    float top=mid<glass789[2,0]?Crown789:WindowY789+WindowRise789;
                    if(!window&&mid>=glass789[2,0])Band(SkinPaint,WindowY789-WindowRise789,top,12);
                    Band(SkinPaint,top,6,15);
                }
            }

            foreach(float station in Windows789)WindowFrame789(side,station);
            Windshield789(side);
            for(int i=0;i<8;i++)if(Boeing789.Side(i)==side)Entry789(i);
            Begin("787 composite shell paint and seams "+side,root,Vector3.zero);
            Titles(side);
            foreach(float template in new[]{2.51f,8.46f,11.89f,18.87f,30.74f,43.12f,49.98f,57.21f}){
                float station=ShellStation787(template);
                if(station<5.3f){
                    Grid(0x85919a,3,30,(u,v)=>Skin789(side,station+.007f*u,Mathf.Lerp(-2.20f,.624f,v),-.004f),side<0);
                    continue;
                }
                Grid(0xb8bfc1,1,22,(u,v)=>Skin789(side,station+.0035f*u,Mathf.Lerp(-1.588f,.456f,v),-.0029f),side<0);
            }
            if(side>0){
                Cargo789(1,11.00f,2.65f,1.702f);
                Cargo789(1,stretch787?46.36f:short787?37.21f:43.31f,2.65f,1.702f);
            }else Cargo789(-1,stretch787?53.24f:short787?41.66f:47.75f,1.17f,1.071f);
        }
        Begin("787 tailcone and beacons",root,Vector3.zero);
        float tail=Boeing789.Z(HullEnd789);
        Rod(0x7e8588,V(0,1.494f,tail+.095f),V(0,1.496f,tail-.035f),.178f,33);
        Rod(0x262e33,V(0,1.496f,tail-.033f),V(0,1.496f,tail-.042f),.128f,30);
        BeaconFixture(Skin789(1,MainWingStation787(22.66f),2.97f),1);
        BeaconFixture(Skin789(1,MainWingStation787(23.46f),-2.97f),-1);
    }

    Vector3 WindowPoint789(int side,float station,float angle,float radius,float inset,bool square)
    {
        float u,v;
        // Match the twelve vertical intervals in the shell. Trigonometric
        // spacing along the straight edges left pinholes beside the lining.
        if(square){
            float t=Mathf.Repeat(angle*4+.5f,4);
            float r=2*(t-Mathf.Floor(t))-1;
            u=t<1?1:t<2?-r:t<3?-1:r;
            v=t<1?r:t<2?1:t<3?-r:-1;
            return Skin789(side,station+WindowHalf789*u*radius,WindowY789+WindowRise789*v*radius,inset);
        }
        // Nearly straight side rails meet tangent elliptical shoulders.
        float q=Mathf.Repeat(angle*4,4);
        float phase=q<1?q:q<2?2-q:q<3?q-2:4-q;
        float arc=Mathf.Max(0,phase-.25f)*Mathf.PI/1.5f;
        u=(q>=1&&q<3?-1:1)*Mathf.Cos(arc);
        v=(q>=2?-1:1)*(.34f*Mathf.Min(phase*4,1)+.66f*Mathf.Sin(arc));
        return Skin789(side,station+WindowHalf789*u*radius,WindowY789+WindowRise789*v*radius,inset);
    }
    void WindowFrame789(int side,float station)
    {
        Vector3 P(float a,float radius,float inset,bool square=false)=>WindowPoint789(side,station,a,radius,inset,square);
        void Seal(int rgb,float from,float to,float d0,float d1,bool square,bool inside)
        {
            Grid(rgb,48,1,(u,v)=>v<.5f?P(u,from,d0,square):P(u,to,d1),(side<0)!=inside);
        }
        Seal(SkinPaint,1,.914f,0,0,true,false);
        Seal(0x70777a,.914f,.858f,-.004f,.037f,false,false);
        Seal(PassengerGlazing,.858f,.002f,.038f,.048f,false,false);
        Seal(0xdddcd6,1,.958f,.146f,.148f,true,true);
        Seal(0x9a9792,.958f,.951f,.148f,.148f,false,true);
        // Integrate the sill into each surround so it follows the skin and
        // stops at the jambs instead of crossing the seats and doorways.
        Grid(0xc3c9c8,12,6,(u,v)=>{
            float d=station+(u-.5f)*.369f;
            float ridge=.024f*Mathf.Sin(Mathf.PI*u)*Mathf.Sin(Mathf.PI*v);
            return Skin789(side,d,WindowY789-WindowRise789-.047f+.035f*v,.148f+ridge);
        },side>0);
        Grid(0xe9e7e1,48,3,(u,v)=>v<.15f?P(u,.951f,.148f):
            v<.49f?P(u,.901f,.151f):v<.82f?P(u,.861f,.142f):P(u,.823f,.054f),side>0);
    }

    void Windshield789(int side)
    {
        for(int pane=0;pane<2;pane++){
            int n=pane;
            Vector3 Point(float u,float v,float inset)
            {
                float low=Mathf.Lerp(glass789[n,1],glass789[n+1,1],u);
                float high=Mathf.Lerp(glass789[n,2],glass789[n+1,2],u);
                return GlassPoint789(side,n,u,Mathf.Lerp(low,high,v),inset);
            }
            Vector3 Border(float u,float y)
            {
                var p=GlassPoint789(side,n,u,y,0);
                return ShellNormal789(side,Boeing789.Station(p.z),p);
            }
            Grid(SkinPaint,36,12,(u,v)=>Border(u,Mathf.Lerp(WindowY789-WindowRise789,Point(u,0,0).y,v)),side<0);
            Grid(SkinPaint,36,11,(u,v)=>Border(u,Mathf.Lerp(Point(u,1,0).y,Crown789,v)),side<0);
            ScreenTrim(side,Point,.032f,.041f);
            Grid(DeckGlazing,34,26,(u,v)=>Point(.030f+.94f*u,.037f+.926f*v,-.015f),side<0);
            for(int edge=0;edge<2;edge++){
                int direction=edge;
                Grid(0x5d6669,3,17,(u,v)=>Point(direction==0?.032f*u:1-.032f*u,v,-.017f),side<0);
                Grid(0x5d6669,20,3,(u,v)=>Point(u,direction==0?.041f*v:1-.041f*v,-.017f),side<0);
            }
            if(pane==0){
                var hub=Point(.959f,.039f,-.038f);
                var ankle=Point(.637f,.119f,-.062f);
                var arm=Point(.531f,.102f,-.052f);
                Rod(0x242a2e,hub,ankle,.011f,16);
                Rod(0x333e47,ankle,arm,.009f,15);
                Rod(0x454c53,hub,hub+Vector3.up*.026f,.025f,18);
                Ball(0x24292e,arm,V(.021f,.013f,.018f),14);
                for(int step=0;step<16;step++){
                    Vector3 Blade(float u,float inset)=>Point(.265f+.532f*u,.082f+.020f*SectionRise(u,1),inset);
                    Rod(0x18191c,Blade(step/16f,-.023f),Blade((step+1)/16f,-.023f),.006f,10);
                    Rod(0x333e47,Blade(step/16f,-.037f),Blade((step+1)/16f,-.037f),.005f,10);
                }
                Rod(0x212d35,arm,Point(.531f,.102f,-.036f),.010f,10);
            }
        }
    }

    void Cargo789(int side,float station,float width,float height)
    {
        Vector3 P(float u,float v,float depth)=>Skin789(side,station+width*u,-1.32f+height*v,depth);
        for(int i=-1;i<=1;i+=2){
            Grid(0x8d979d,2,14,(u,v)=>P(i*.5f+u*.004f,v-.5f,-.009f),side<0);
            Grid(0x869197,17,2,(u,v)=>P(u-.5f,i*.5f+v*.007f,-.009f),side<0);
        }
        var handle=P(.368f,.31f,-.022f);
        CastPanel(0x839098,handle,V(.036f,.14f,.207f),Quaternion.identity,.019f);
        Rod(Al,handle+V(.027f*side,0,-.064f),handle+V(.027f*side,0,.064f),.012f,13);
    }
}
