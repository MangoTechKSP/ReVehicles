using System;
using System.Globalization;

// United configuration 78H. Beside door 2 there are two small
// Polaris sections. At the back the two lavatories stagger the final row.
internal static class Boeing788Seats
{
    internal const int Capacity=245,Premium=30,Economy=51;
    internal const float AftWall=47.27f;
    struct Place
    {
        internal float X,Z,Yaw;
        internal string Label;
        internal bool Plus;
    }
    static readonly Place[] manifest=new Place[Capacity];
    static readonly float[] premium={-2.478f,-1.928f,-.504f,0,.504f,1.928f,2.478f};
    static readonly float[] economy={-2.474f,-1.996f,-1.516f,-.491f,0,.491f,1.516f,1.996f,2.474f};

    static Boeing788Seats()
    {
        int next=2;
        void Row(int row,string seats,float station)
        {
            foreach(char letter in seats){
                float x,yaw=0;
                if(row<=7){
                    bool outer=letter=='A'||letter=='L',straight=(row&1)!=0;
                    float space=outer?(straight?2.107f:1.84f):(straight?.359f:.579f);
                    x=letter=='A'||letter=='D'?-space:space;
                    yaw=straight?0:Math.Sign(x)*(outer?12:-9);
                }else{
                    x=row<30?premium["ACDEFJL".IndexOf(letter)]:economy["ABCDEFJKL".IndexOf(letter)];
                    if(row>=51&&Math.Abs(x)>1)x*=row==51?.974f:.952f;
                }
                bool plus=row==30||row==31||row==42||(row==32||row==33)&&Math.Abs(x)<1||row==43&&x>1;
                manifest[next++]=new Place{X=x,Z=Boeing789.Z(station),Yaw=yaw,
                    Label=row.ToString(CultureInfo.InvariantCulture)+letter,Plus=plus};
            }
        }
        for(int row=1;row<=5;row++)Row(row,"ADFL",7.67f+(row-1)*1.305f);
        Row(6,"ADFL",16.54f);Row(7,"ADFL",17.845f);
        for(int row=20;row<=22;row++)Row(row,"ACDEFJL",19.29f+(row-20)*.9652f);
        for(int row=30;row<=39;row++)Row(row,"ABCDEFJKL",22.42f+(row-30)*.805f);
        Row(40,"ABCJKL",30.51f);
        for(int row=42;row<=51;row++)Row(row,"ABCDEFJKL",33.56f+(row-42)*.790f);
        Row(52,"BCDEF",41.456f);Row(53,"DEF",42.245f);
        if(next!=Capacity)throw new InvalidOperationException("787-8 243-seat manifest");
    }

    internal static bool Seat(int i,out float x,out float z)
    {
        x=z=0;
        if(i<2||i>=Capacity)return false;
        x=manifest[i].X;z=manifest[i].Z;
        return true;
    }
    internal static string Label(int i)=>i>=2&&i<Capacity?manifest[i].Label:"";
    internal static float Yaw(int i)=>i>=2&&i<Capacity?manifest[i].Yaw:0;
    internal static bool Plus(int i)=>i>=2&&i<Capacity&&manifest[i].Plus;
    internal static float SeatAisle(int i)=>i>=2&&i<Capacity?(manifest[i].X>0?Boeing789Seats.Aisle:-Boeing789Seats.Aisle):0;

    internal static bool Clear(float x,float y,float z)
    {
        float d=Boeing789.Station(z),a=Math.Abs(x);
        if(d<2.37f||d>AftWall||y<.28f||y>1.73f)return false;
        if(z>Boeing789Seats.DeckWall-.34f)return a<.234f&&y<1.51f;
        if(d<7.15f||Math.Abs(d-15.32f)<.61f||Math.Abs(d-32.39f)<.59f||Math.Abs(d-43.56f)<.56f)
            return a<2.323f&&y<1.58f;
        return Math.Abs(a-Boeing789Seats.Aisle)<.208f;
    }
}
