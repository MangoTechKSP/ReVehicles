using System;

// Limited two-engine service model. The power sources and feed valves are
// owned by the part and continue to update without the cockpit meshes.
internal sealed class Airbus333Services
{
    internal const int Bat1=0,Bat2=1,Gen1=2,Gen2=3,External=4,Master=5,Start=6,ApuGen=7,
        ApuAir=8,Bleed1=9,Bleed2=10,Pack1=11,Pack2=12,Left1=13,Left2=14,Right1=15,Right2=16,
        Cross=17,GreenPump=18,YellowPump=19,Fire1=20,Fire2=21,Test=22,BluePump=23;
    internal const int Defaults=0x009fffff&~((1<<Master)|(1<<Start)|(1<<ApuAir)|(1<<Cross)|(1<<Fire1)|(1<<Fire2));
    internal int Selection=Defaults;
    internal float Apu,CabinFeet,Green,Blue,Yellow;
    internal bool Ground,AC,Bleed,Pressurized;
    internal int Generating,Armed;
    internal int Saved=>Selection&~(1<<Test);
    float guardLeft,testLeft;
    internal bool On(int id)=>(Selection&(1<<id))!=0;
    internal bool Battery=>On(Bat1)||On(Bat2);
    internal bool ApuReady=>On(Master)&&On(Start)&&Apu>=.95f;
    internal bool Essential=>Battery||AC;
    internal int Inhibited{
        get{
            bool left=On(Left1)||On(Left2),right=On(Right1)||On(Right2);
            bool shared=On(Cross)&&(left||right);
            return (On(Fire1)||!(left||shared)?1:0)|(On(Fire2)||!(right||shared)?2:0);
        }
    }
    internal bool CanGuide=>AC&&Inhibited==0&&Math.Max(Green,Math.Max(Blue,Yellow))>.4f;

    internal void Restore(int switches,float apu){
        Selection=switches<0?Defaults:switches&0xbfffff;
        if(!On(Master))Selection&=~(1<<Start);
        Apu=apu>=0&&apu<=1?apu:0;
        Armed=0;guardLeft=testLeft=0;
    }
    internal void Press(int id)
    {
        if(id<0||id>BluePump)return;
        int bit=1<<id;
        if(id==Fire1||id==Fire2){
            if(!On(id)&&(Armed&bit)==0){Armed=bit;guardLeft=5;return;}
            Armed&=~bit;
        }
        if(id==Start&&!On(id)&&(!On(Master)||!Essential))return;
        Selection^=bit;
        if(id==Test)testLeft=2;
        if(id==Master&&!On(id))Selection&=~(1<<Start);
    }
    static float Approach(float a,float b,float delta)=>Math.Max(a-delta,Math.Min(b,a+delta));
    internal void Step(float dt,int running,bool ground,bool fuel,float heightFeet)
    {
        if(!(dt>0)||float.IsInfinity(dt))return;
        if(Armed!=0&&(guardLeft-=dt)<=0)Armed=0;
        if(On(Test)&&(testLeft-=dt)<=0)Selection&=~(1<<Test);
        if(!fuel||!On(Master))Selection&=~(1<<Start);
        Apu=Approach(Apu,On(Start)?1:0,dt/(On(Start)?43:16));
        Ground=ground;
        running&=~Inhibited;
        bool left=(running&1)!=0,right=(running&2)!=0;
        Generating=(left&&On(Gen1)?1:0)|(right&&On(Gen2)?2:0);
        AC=Generating!=0||ApuReady&&On(ApuGen)||ground&&On(External);
        Bleed=left&&On(Bleed1)||right&&On(Bleed2)||ApuReady&&On(ApuAir);
        Pressurized=Bleed&&Essential&&(On(Pack1)||On(Pack2));
        Green=Approach(Green,running!=0&&On(GreenPump)?1:0,dt*.52f);
        Blue=Approach(Blue,left&&On(BluePump)?1:0,dt*.52f);
        Yellow=Approach(Yellow,right&&On(YellowPump)?1:0,dt*.52f);
        float outside=Math.Max(0,heightFeet);
        CabinFeet=Approach(CabinFeet,Pressurized?Math.Min(7900,outside*.22f):outside,dt*(Pressurized?9:90));
    }
}
