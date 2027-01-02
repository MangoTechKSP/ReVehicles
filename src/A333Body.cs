using System;
using System.Collections.Generic;
using UnityEngine;

internal sealed partial class Jet
{
    internal bool a333=>type==Airliner.A333;
    const float ShellEnd333=62.89f,WindowRadius333=.166f,WindowHeight333=.245f;
    static readonly float[,] sections333={
        {0,.004f,-.362f,-.366f,-.358f},{.31f,.528f,-.367f,-.823f,.092f},
        {.73f,1.034f,-.335f,-1.228f,.563f},{1.18f,1.418f,-.259f,-1.675f,1.029f},
        {1.81f,1.925f,-.183f,-2.041f,1.533f},{2.58f,2.291f,-.093f,-2.359f,1.965f},
        {3.49f,2.530f,-.023f,-2.563f,2.318f},{4.62f,2.706f,.018f,-2.694f,2.591f},
        {6.04f,2.802f,.030f,-2.773f,2.768f},{7.86f,2.820f,.023f,-2.820f,2.820f},
        {43.45f,2.820f,.023f,-2.820f,2.820f},{46.78f,2.790f,.072f,-2.733f,2.819f},
        {49.61f,2.651f,.163f,-2.537f,2.811f},{52.58f,2.324f,.384f,-2.055f,2.746f},
        {55.12f,1.876f,.667f,-1.363f,2.641f},{57.41f,1.396f,.933f,-.608f,2.480f},
        {59.29f,.931f,1.187f,.023f,2.350f},{60.87f,.539f,1.436f,.667f,2.161f},
        {62.10f,.311f,1.642f,1.245f,2.038f},{ShellEnd333,.213f,1.676f,1.481f,1.871f}
    };
    static readonly float[,] cockpitGlass333={
        {0,.526f,1.352f},{2.208f,.634f,1.491f},{3.224f,.719f,1.575f},{4.087f,.788f,1.512f}
    };

    static float Section333(float station,int column)
    {
        if(column!=2&&station<sections333[3,0])return Dome(sections333,station,column,3,column==1?1.08f:column==4?.97f:1.03f);
        int last=sections333.GetLength(0)-1,next=1;
        while(next<last&&station>sections333[next,0])next++;
        int from=next-1,left=Math.Max(0,from-1),right=Math.Min(last,next+1);
        float a=sections333[from,column],b=sections333[next,column];
        if(a==b)return a;
        float start=sections333[from,0],end=sections333[next,0];
        float m0=(b-sections333[left,column])*(end-start)/(end-sections333[left,0]);
        float m1=(sections333[right,column]-a)*(end-start)/(sections333[right,0]-start);
        float t=Mathf.InverseLerp(start,end,station);
        return Mathf.Clamp(Mathf.Lerp(a,b,t*t*(3-2*t))+t*(1-t)*((1-t)*m0-t*m1),Math.Min(a,b),Math.Max(a,b));
    }
    static Vector3 Skin333(int side,float station,float y,float inset=0)
    {
        float center=Section333(station,2),limit=Section333(station,y<center?3:4);
        float t=Mathf.Clamp01((y-center)/(limit-center));
        float width=Mathf.Max(0,Section333(station,1)-inset);
        float x=width*Mathf.Pow(Mathf.Max(0,1-t*t),y<center?.508f:.475f);
        return V(side*x,Mathf.Lerp(center,limit,t)-Mathf.Sign(y-center)*inset*t,Airbus333.Z(station));
    }
    Vector3 SmoothSkin333(int side,float station,float y)
    {
        var p=Skin333(side,station,y);
        if(station<.0001f){flatNormals[vertices.Count]=Vector3.forward;return p;}
        float mid=Section333(station,2);
        int cap=p.y<mid?3:4,sign=cap==3?-1:1;
        float f=Mathf.Clamp01((p.y-mid)/(Section333(station,cap)-mid));
        Vector3 At(float s,float t)=>Skin333(side,s,Mathf.Lerp(Section333(s,2),Section333(s,cap),t));
        float before=Mathf.Max(0,station-.018f),after=Mathf.Min(ShellEnd333,station+.018f);
        var along=At(after,f)-At(before,f);
        var around=At(station,Mathf.Min(1,f+.006f))-At(station,Mathf.Max(0,f-.006f));
        flatNormals[vertices.Count]=f>.99999f?sign*V(0,1,(Section333(after,cap)-Section333(before,cap))/(after-before)).normalized:
            (side*sign*Vector3.Cross(along,around)).normalized;
        return p;
    }
    static float WindowLine333(float station)=>Airbus333.Floor(Airbus333.Z(station))+1.216f;
    static Vector3 CabinWindow333(int side,float station,float angle,float scale,float inset,bool square=false)
    {
        float t=Tau*angle,c=Mathf.Cos(t),s=Mathf.Sin(t);
        float q=square?Mathf.Max(Mathf.Abs(c),Mathf.Abs(s)):
            Mathf.Pow(Mathf.Pow(Mathf.Abs(c),3.1f)+Mathf.Pow(Mathf.Abs(s),3.1f),1/3.1f);
        return Skin333(side,station+WindowRadius333*scale*c/q,WindowLine333(station)+WindowHeight333*scale*s/q,inset);
    }
    static readonly float[] Windows333=BuildWindows333();
    static float[] BuildWindows333()
    {
        var list=new List<float>();
        for(float station=7.045f;station<50.29f;station+=.518f){
            bool exit=false;
            for(int i=0;i<8;i++)
                if(Math.Abs(station-Airbus333.Entry(i))<Airbus333.DoorWidth(i)*.5f+.244f)exit=true;
            if(!exit)list.Add(station);
        }
        return list.ToArray();
    }
    void Body333()
    {
        for(int side=-1;side<=1;side+=2){
            var cuts=new SortedSet<float>{GearNoseFore333,GearNoseAft333,0,1.68f,4.087f,GearMainFore333,GearMainAft333,ShellEnd333};
            for(int i=1;i*.39f<ShellEnd333;i++)cuts.Add(i*.39f);
            foreach(float s in Windows333){cuts.Add(s-WindowRadius333);cuts.Add(s+WindowRadius333);}
            for(int i=0;i<sections333.GetLength(0);i++)cuts.Add(sections333[i,0]);
            for(int i=0;i<8;i++)if(Airbus333.Side(i)==side){
                float at=Airbus333.Entry(i),w=Airbus333.DoorWidth(i)*.5f+.030f;
                cuts.Add(at-w);cuts.Add(at+w);
            }
            Begin("A330 riveted pressure shell "+side,root,Vector3.zero);
            DomeCuts(cuts,.475f,1.63f);
            float last=0;
            foreach(float next in cuts){
                float a=last,b=next,mid=(a+b)*.5f;
                if(b-a<.0001f)continue;
                last=b;
                void Band(int paint,Func<float,float> low,Func<float,float> high,int height)
                {
                    if(Section333(mid,4)<=low(mid)||Section333(mid,3)>=high(mid))return;
                    Vector3 P(float u,float v,float inset)
                    {
                        float s=NoseSample(a,b,u);
                        float baseY=Section333(s,3),topY=Section333(s,4);
                        float lo=Mathf.Max(baseY,low(s)),hi=Mathf.Min(topY,high(s));
                        float y=lo==baseY?hi-(hi-lo)*Mathf.Cos(v*Mathf.PI*.5f):
                            hi==topY?lo+(hi-lo)*Mathf.Sin(v*Mathf.PI*.5f):Mathf.Lerp(lo,hi,v);
                        return inset==0?SmoothSkin333(side,s,y):Skin333(side,s,y,inset);
                    }
                    Grid(paint,a==0?12:mid<1.6f?6:mid<8||mid>53?4:1,height,(u,v)=>P(u,v,0),side<0);
                    if(mid>4.087f&&mid<55.1f&&high(mid)>Airbus333.Floor(Airbus333.Z(mid)))
                        Grid(0xdeddda,1,height,(u,v)=>P(u,v,.147f),side>0);
                }
                int door=-1;
                for(int i=0;i<8;i++)
                    if(Airbus333.Side(i)==side&&Math.Abs(mid-Airbus333.Entry(i))<Airbus333.DoorWidth(i)*.5f+.030f)door=i;
                bool window=Array.Exists(Windows333,s=>Math.Abs(s-mid)<WindowRadius333);
                bool noseBay=mid>GearNoseFore333&&mid<GearNoseAft333;
                bool mainBay=mid>GearMainFore333&&mid<GearMainAft333;
                if(!mainBay)Band(Belly,d=>noseBay?LowerHullAt(d,GearNoseHalf333):-7,_=>-1.615f,11);
                Band(StripePaint,_=>-1.615f,_=>-1.574f,2);
                Band(SkinPaint,_=>-1.574f,s=>door>=0?Airbus333.Sill(door):s<4.087f?.475f:WindowLine333(s)-WindowHeight333,16);
                if(door>=0)Band(SkinPaint,_=>Airbus333.Sill(door)+Airbus333.DoorHeight(door)+.023f,_=>7,18);
                else if(mid<4.087f)Band(SkinPaint,_=>1.63f,_=>7,14);
                else{
                    if(!window)Band(SkinPaint,s=>WindowLine333(s)-WindowHeight333,s=>WindowLine333(s)+WindowHeight333,7);
                    Band(SkinPaint,s=>WindowLine333(s)+WindowHeight333,_=>7,16);
                }
            }
            foreach(float s in Windows333){
                void Gasket(int paint,float wide,float narrow,float outer,float inner,bool square,bool inward)
                {
                    Grid(paint,32,2,(u,v)=>Vector3.Lerp(CabinWindow333(side,s,u,wide,outer,square),
                        CabinWindow333(side,s,u,narrow,inner),v),(side<0)!=inward);
                }
                Gasket(SkinPaint,1,.936f,0,0,true,false);
                Gasket(0xa4a4a0,.936f,.842f,-.004f,.032f,false,false);
                Gasket(PassengerGlazing,.842f,.002f,.033f,.042f,false,false);
                Gasket(0xe0dfd8,1,.824f,.148f,.127f,true,true);
                Gasket(0xc2bfb7,.824f,.769f,.127f,.059f,false,true);
            }
            Windshield333(side);
            for(int i=0;i<8;i++)if(Airbus333.Side(i)==side)BuildEntry333(i);
            Begin("A330 markings and cargo sills "+side,root,Vector3.zero);
            Titles(side);
            foreach(float d in new[]{2.67f,6.54f,11.18f,16.61f,25.78f,43.28f,48.10f,55.66f}){
                int n=d<3?38:23;
                Grid(d<3?0x7f8992:0xb5bec2,1,n,(u,v)=>Skin333(side,d+.003f*u,Mathf.Lerp(-1.574f,.466f,v),-.004f),side<0);
            }
            if(side>0){
                Cargo333(9.53f,2.70f,1.70f);
                Cargo333(44.36f,2.57f,1.68f);
                Cargo333(47.35f,.998f,.944f);
            }
        }
        Begin("A330 APU fairing and skin beacons",root,Vector3.zero);
        float z=Airbus333.Z(ShellEnd333);
        Rod(Steel,V(0,1.673f,z+.04f),V(0,1.675f,z-.029f),.166f,29);
        Rod(Dark,V(0,1.675f,z-.023f),V(0,1.675f,z-.034f),.129f,29);
        BeaconFixture(Skin333(1,22.44f,2.82f),1);
        BeaconFixture(Skin333(1,22.61f,-2.82f),-1);
    }
    static Vector3 GlassPoint333(int side,int pane,float u,float y,float inset)
    {
        float nose=.51f;
        if(pane==0){
            float tail=2.21f;
            for(int j=0;j<18;j++){
                float st=(tail+nose)*.5f;
                if(Section333(st,4)<y)nose=st;else tail=st;
            }
            nose=tail;
        }else nose=cockpitGlass333[pane,0];
        var p=Skin333(side,Mathf.Lerp(nose,cockpitGlass333[pane+1,0],pane==0?u*u:u),y,inset);
        if(pane==0&&u==0)p.x=0;
        return p;
    }
    void Windshield333(int side)
    {
        for(int i=0;i<3;i++){
            int pane=i;
            Vector3 P(float u,float v,float inset)
            {
                float lo=Mathf.Lerp(cockpitGlass333[pane,1],cockpitGlass333[pane+1,1],u);
                float hi=Mathf.Lerp(cockpitGlass333[pane,2],cockpitGlass333[pane+1,2],u);
                return GlassPoint333(side,pane,u,Mathf.Lerp(lo,hi,v),inset);
            }
            ScreenTrim(side,P,.029f,.044f);
            Grid(DeckGlazing,25,16,(u,v)=>P(.026f+u*.948f,.041f+.918f*v,-.012f),side<0);
            Grid(SkinPaint,38,12,(u,v)=>GlassPoint333(side,pane,u,Mathf.Lerp(.475f,P(u,0,0).y,v),-.001f),side<0);
            Grid(SkinPaint,38,12,(u,v)=>GlassPoint333(side,pane,u,Mathf.Lerp(P(u,1,0).y,1.63f,v),-.001f),side<0);
            for(int edge=0;edge<2;edge++){
                int dir=edge;
                Grid(0x4b5359,4,16,(u,v)=>P(dir==0?u*.029f:1-u*.029f,v,-.017f),side<0);
                Grid(0x4b5359,20,3,(u,v)=>P(u,dir==0?v*.044f:1-v*.044f,-.017f),side<0);
            }
            if(pane==0){
                Rod(0x232c35,P(.23f,.076f,-.031f),P(.817f,.732f,-.034f),.013f,16);
                Rod(0x2b303e,P(.712f,.625f,-.039f),P(.856f,.779f,-.039f),.008f,12);
            }
        }
    }
    void Cargo333(float station,float width,float height)
    {
        Vector3 P(float u,float v)=>Skin333(1,station+width*u,-1.17f+height*v,-.009f);
        for(int s=-1;s<=1;s+=2){
            Grid(0x89949a,2,13,(u,v)=>P(s*.5f+u*.0038f,v-.5f),false);
            Grid(0x89949a,20,2,(u,v)=>P(u-.5f,s*.5f+v*.0058f),false);
        }
        CastPanel(0x777f84,P(.393f,.246f),V(.046f,.164f,.236f),Quaternion.identity,.024f);
        Rod(Al,P(.364f,.264f)+V(.034f,0,0),P(.424f,.264f)+V(.034f,0,0),.015f,17);
    }
}
