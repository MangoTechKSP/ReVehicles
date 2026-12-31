using System;
using System.Globalization;

// 77E, the United 276-passenger Polaris retrofit. The pair at row 9
// and the stagger around the aft lavatories preserve both main aisles.
internal static class Boeing772Seats
{
    internal const int Capacity=278,Premium=52,Economy=76;
    internal const float AftWall=52.43f,FirstExit=6.75f,SecondExit=17.07f,ThirdExit=36.33f,FourthExit=49.54f;
    static readonly Position[] positions=new Position[Capacity];

    struct Position
    {
        internal float X,Z,Yaw;
        internal int Row;
        internal char Letter;
        internal bool EconomyPlus;
    }

    static Boeing772Seats()
    {
        int next=2;
        void Row(int row,string letters,float station)
        {
            foreach(char letter in letters){
                float x,yaw=0;
                if(row<20){
                    bool window=letter=='A'||letter=='L';
                    bool privateSide=row%2==0;
                    float offset=window?(privateSide?2.269f:1.98f):(privateSide?.426f:.665f);
                    x=letter=='A'||letter=='D'?-offset:offset;
                    yaw=privateSide?0:Math.Sign(x)*(window?12:-10);
                }else{
                    const string wide="ABDEFGKL",standard="ABCDEFGJKL";
                    float[] width=row<30?premiumPositions:standardPositions;
                    x=width[(row<30?wide:standard).IndexOf(letter)];
                    if(row>=51&&Math.Abs(x)>1.3f)x*=.963f;
                }
                bool plus=row>=30&&(row<=32||row==40||(row==33||row==34)&&Math.Abs(x)>1.3f||
                    row==41&&Math.Abs(x)<1.3f);
                positions[next++]=new Position{X=x,Z=Boeing772.Z(station),Yaw=yaw,Row=row,Letter=letter,EconomyPlus=plus};
            }
        }
        for(int row=1;row<=8;row++)Row(row,"ADGL",7.91f+(row-1)*1.175f);
        Row(9,"AL",18.21f);
        Row(10,"ADGL",19.79f);
        Row(11,"ADGL",21.07f);
        Row(12,"ADGL",22.35f);
        Row(15,"ADGL",23.63f);
        for(int row=20;row<=22;row++)Row(row,"ABDEFGKL",25.01f+(row-20)*.9652f);
        Row(30,"DEFG",27.96f);
        for(int row=31;row<=37;row++)Row(row,"ABCDEFGJKL",28.90f+(row-31)*.838f);
        Row(38,"AB",34.78f);
        Row(40,"ABCJKL",37.31f);
        for(int row=41;row<=50;row++)Row(row,"ABCDEFGJKL",38.31f+(row-41)*.789f);
        Row(51,"ABDEFGKL",46.20f);
        Row(52,"ABDEFGKL",46.99f);
        Row(53,"DEFG",47.78f);
        if(next!=Capacity)throw new InvalidOperationException("777-200ER 276-seat manifest");
    }

    static readonly float[] premiumPositions={-2.632f,-2.105f,-.726f,-.245f,.245f,.726f,2.105f,2.632f};
    static readonly float[] standardPositions={-2.654f,-2.161f,-1.667f,-.712f,-.238f,.238f,.712f,1.667f,2.161f,2.654f};

    internal static string Label(int i)=>i>=2&&i<Capacity?positions[i].Row.ToString(CultureInfo.InvariantCulture)+positions[i].Letter:"";
    internal static float Yaw(int i)=>i>=2&&i<Capacity?positions[i].Yaw:0;
    internal static bool Plus(int i)=>i>=2&&i<Capacity&&positions[i].EconomyPlus;
    internal static bool Seat(int i,out float x,out float z)
    {
        x=z=0;
        if(i<2||i>=Capacity)return false;
        x=positions[i].X;z=positions[i].Z;
        return true;
    }
    internal static bool Clear(float x,float y,float z)
    {
        float d=Boeing772.Station(z),a=Math.Abs(x);
        if(d<2.62f||d>AftWall||y<.16f||y>1.54f)return false;
        if(z>Boeing772.DeckWall-.33f)return a<.229f&&y<1.34f;
        if(d<7.39f||Math.Abs(d-SecondExit)<.51f||Math.Abs(d-ThirdExit)<.63f||
            Math.Abs(d-FourthExit)<.69f)return a<2.4f&&y<1.49f;
        return Math.Abs(a-Boeing777Seats.AisleX)<.229f;
    }
}
