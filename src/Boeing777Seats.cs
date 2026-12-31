using System;
using System.Globalization;

// ANA 212-seat four-class cabin with alternating forward and aft suites.
internal static class Boeing777Seats
{
    internal const int Capacity=214,Business=10,Premium=74,Economy=98;
    internal const float AisleX=1.171f,DeckWall=31.848f,PilotZ=33.212f,AftWall=63.51f;
    internal const float CrossDoor1=6.74f,CrossDoor2=17.07f,CrossDoor3=32.92f,CrossDoor4=46.46f,CrossDoor5=59.67f;
    static readonly Position[] positions=new Position[Capacity];

    struct Position
    {
        internal float X,Z,Yaw;
        internal string Label;
    }
    static Boeing777Seats()
    {
        int next=2;
        void Row(int row,string names,float station,float[] x,bool backwards=false)
        {
            if(x.Length!=names.Length)throw new InvalidOperationException("777 row "+row);
            for(int i=0;i<names.Length;i++)
                positions[next++]=new Position{X=x[i],Z=Boeing777.Z(station),Yaw=backwards?180:0,
                    Label=row.ToString(CultureInfo.InvariantCulture)+names[i]};
        }
        float[] first={-2.01f,-.585f,.585f,2.01f},businessAft={-2.318f,-.387f,.387f,2.318f},
            businessForward={-2.03f,-.653f,.653f,2.03f};
        Row(1,"ADGK",9.07f,first);
        Row(2,"ADGK",11.80f,first);
        for(int row=5;row<=20;row++){
            float d=row<7?13.86f+(row-5)*1.419f:row<17?19.27f+(row-7)*1.291f:34.26f+(row-17)*1.435f;
            bool aft=row%2==1;
            Row(row,aft?"AEFK":"CDGH",d,aft?businessAft:businessForward,aft);
        }
        float[] premium={-2.627f,-2.104f,-.726f,-.245f,.245f,.726f,2.104f,2.627f};
        for(int row=25;row<=27;row++)Row(row,"ACDEFGHK",40.83f+(row-25)*.9652f,premium);

        float[] all={-2.635f,-2.152f,-1.664f,-.706f,-.24f,.24f,.706f,1.664f,2.152f,2.635f},
            reduced={-2.478f,-1.978f,-.706f,-.24f,.24f,.706f,1.978f,2.478f};
        Row(30,"ABCHJK",47.51f,new[]{-2.635f,-2.152f,-1.664f,1.664f,2.152f,2.635f});
        for(int row=31;row<=38;row++)Row(row,"ABCDEFGHJK",48.72f+(row-31)*.8128f,all);
        for(int row=39;row<=41;row++)Row(row,"ACDEFGHK",55.2224f+(row-39)*.8128f,reduced);
        Row(42,"ACDEFG",57.661f,new[]{-2.418f,-1.918f,-.706f,-.24f,.24f,.706f});
        if(next!=Capacity)throw new InvalidOperationException("777-300ER 212-seat manifest");
    }
    internal static string Label(int index)=>index>=2&&index<Capacity?positions[index].Label:"";
    internal static float Yaw(int index)=>index>=2&&index<Capacity?positions[index].Yaw:0;
    internal static float Aisle(int index)=>index>=2&&index<Capacity?Math.Sign(positions[index].X)*AisleX:0;
    internal static bool Seat(int index,out float x,out float z)
    {
        x=z=0;
        if(index<2||index>=Capacity)return false;
        x=positions[index].X;z=positions[index].Z;
        return true;
    }
    internal static bool Clear(float x,float y,float z)
    {
        float d=Boeing777.Station(z),a=Math.Abs(x);
        if(d<2.62f||d>AftWall||y<.16f||y>1.54f)return false;
        if(z>DeckWall-.33f)return a<.229f&&y<1.34f;
        if(d<7.48f||Math.Abs(d-CrossDoor2)<.48f||Math.Abs(d-CrossDoor3)<.51f||
            Math.Abs(d-CrossDoor4)<.64f||Math.Abs(d-CrossDoor5)<.70f)return a<2.4f&&y<1.49f;
        if(d>12.71f&&d<13.30f||d>39.26f&&d<40.14f||d>61.36f&&d<62.30f)return a<1.42f;
        return Math.Abs(a-AisleX)<.229f;
    }
}
