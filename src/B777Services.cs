using System;

// Flight physics owns this state. The 777 panels are only one client.
internal sealed class TwinServices777
{
    internal const int Bat=0,Ext=1,LeftGen=2,RightGen=3,TieL=4,TieR=5,Apu=6,ApuGen=7,
        LeftFwd=8,LeftAft=9,RightFwd=10,RightAft=11,CrossFwd=12,CrossAft=13,
        PumpL=14,PumpC=15,PumpR=16,BleedL=17,BleedR=18,ApuAir=19,PackL=20,PackR=21,
        WingHeat=22,LeftHeat=23,RightHeat=24,Test=25,SeatBelts=26;
    const int Normal=(1<<22)-1-(1<<Apu)-(1<<CrossFwd)-(1<<CrossAft)-(1<<ApuAir);
    internal int Switches=Normal,Bus,Generators,Hydraulic,Air;
    internal float Aux,Cabin;
    internal bool Ground;
    internal readonly bool[] Light=new bool[9];
    float test;
    internal bool On(int k)=>(Switches&(1<<k))!=0;
    internal int Save=>Switches&~(1<<Test);
    internal int Cutoff{
        get{
            int a=(On(LeftFwd)||On(LeftAft)?0:1)|(On(RightFwd)||On(RightAft)?0:2);
            return a!=3&&(On(CrossFwd)||On(CrossAft))?0:a;
        }
    }
    internal bool Essential=>On(Bat)||Bus!=0;
    internal bool StationPower(int i)=>(Bus&(1<<i))!=0;
    internal bool Ready=>On(Apu)&&Aux>.95f;
    internal bool Guide=>Bus==3&&Hydraulic!=0&&Cutoff==0;
    internal bool PackAir=>Air!=0&&((Bus&1)!=0&&On(PackL)||(Bus&2)!=0&&On(PackR));
    internal float BleedCost(int side){
        if((Air&(1<<side))==0)return 0;
        return (On(WingHeat)?.012f:0)+(On(LeftHeat+side)?.008f:0);
    }
    internal void Restore(int s,float rpm,float cabin){
        Switches=s<0?Normal:s&((1<<27)-1-(1<<Test));
        Aux=rpm>=0&&rpm<=1?rpm:0;
        Cabin=cabin>=0&&cabin<150000?cabin:0;
        test=0;
    }
    internal void Toggle(int id)
    {
        if(id<0||id>SeatBelts)return;
        if(id==Apu&&!On(Apu)&&!Essential)return;
        Switches^=1<<id;
        if(id==Test)test=2;
    }
    internal void Step(float dt,int running,bool ground,bool hasFuel,float ft)
    {
        if(!(dt>0)||float.IsInfinity(dt))return;
        if(On(Test)&&(test-=dt)<=0)Switches&=~(1<<Test);
        if(!hasFuel)Switches&=~(1<<Apu);
        Ground=ground;
        Aux=On(Apu)?Math.Min(1,Aux+dt/46):Math.Max(0,Aux-dt/19);
        int supplied=running&~Cutoff;
        Generators=supplied&((On(LeftGen)?1:0)|(On(RightGen)?2:0));
        int ties=(On(TieL)?1:0)|(On(TieR)?2:0);
        Bus=Generators;
        if(Ready&&On(ApuGen)||ground&&On(Ext)||(Generators&ties)!=0)Bus|=ties;
        Hydraulic=((supplied&1)!=0&&On(PumpL)?1:0)|(Bus!=0&&On(PumpC)?2:0)|
            ((supplied&2)!=0&&On(PumpR)?4:0);
        Air=supplied&((On(BleedL)?1:0)|(On(BleedR)?2:0));
        if(Ready&&On(ApuAir))Air|=4;
        float height=Math.Max(0,ft);
        float target=PackAir?Math.Min(7900,height*.21f):height;
        float delta=dt*(PackAir?9:85);
        Cabin=Math.Min(Cabin+delta,Math.Max(Cabin-delta,target));
    }
}
