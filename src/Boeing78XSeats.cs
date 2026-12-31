using System;
using System.Globalization;

// United configuration 78J. All 11 Polaris rows are before door 2.
// The center block is interrupted at the two overwing door crossings.
internal static class Boeing78XSeats
{
    internal const int Capacity=320,Premium=46,Economy=67;
    internal const float AftWall=58.67f;
    struct Place
    {
        internal float X,Z,Yaw;
        internal string Label;
        internal bool Plus;
    }
    static readonly Place[] manifest=new Place[Capacity];
    static readonly float[] premium={-2.478f,-1.928f,-.504f,0,.504f,1.928f,2.478f};
    static readonly float[] economy={-2.474f,-1.996f,-1.516f,-.491f,0,.491f,1.516f,1.996f,2.474f};

    static Boeing78XSeats()
    {
        int next=2;
        void Row(int row,string seats,float station)
        {
            foreach(char letter in seats){
                float x,yaw=0;
                if(row<=11){
                    bool outer=letter=='A'||letter=='L',straight=(row&1)!=0;
                    float space=outer?(straight?2.107f:1.84f):(straight?.359f:.579f);
                    x=letter=='A'||letter=='D'?-space:space;
                    yaw=straight?0:Math.Sign(x)*(outer?12:-9);
                }else{
                    x=row<30?premium["ACDEFJL".IndexOf(letter)]:economy["ABCDEFJKL".IndexOf(letter)];
                    if(row>=58&&Math.Abs(x)>1)x*=.962f;
                }
                bool plus=row>=30&&row<=34||row==42||row==44&&Math.Abs(x)<1;
                manifest[next++]=new Place{X=x,Z=Boeing789.Z(station),Yaw=yaw,
                    Label=row.ToString(CultureInfo.InvariantCulture)+letter,Plus=plus};
            }
        }
        for(int row=1;row<=11;row++)Row(row,"ADFL",7.71f+(row-1)*1.194f);
        for(int row=20;row<=22;row++)Row(row,"ACDEFJL",23.18f+(row-20)*.9652f);
        for(int row=30;row<=39;row++)Row(row,"ABCDEFJKL",27.69f+(row-30)*.831f);
        Row(40,"ABCJKL",35.99f);
        Row(42,"ABCJKL",39.63f);Row(43,"ABCJKL",40.468f);
        for(int row=44;row<=58;row++)Row(row,"ABCDEFJKL",41.30f+(row-44)*.786f);
        Row(59,"BCDEFJK",53.094f);Row(60,"DEF",53.88f);
        if(next!=Capacity)throw new InvalidOperationException("787-10 318-seat manifest");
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
        if(d<7.15f||Math.Abs(d-21.41f)<.61f||Math.Abs(d-38.48f)<.59f||Math.Abs(d-55.14f)<.56f)
            return a<2.323f&&y<1.58f;
        return Math.Abs(a-Boeing789Seats.Aisle)<.208f;
    }
}
