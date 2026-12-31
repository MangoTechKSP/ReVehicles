using System;
using System.Globalization;

// United 78P. Rows 42 and 43 retain just the two window-side groups
// around the lavatories. Row 56 and 57 narrow as the aft shell tapers.
internal static class Boeing789Seats
{
    internal const int Capacity=259,Premium=50,Economy=71;
    internal const float DeckWall=26.228f,PilotZ=27.598f,Aisle=1.034f,AftWall=53.22f;
    struct Place
    {
        internal float X,Z,Yaw;
        internal int Row;
        internal char Letter;
        internal bool Plus;
    }
    static readonly Place[] manifest=new Place[Capacity];
    static readonly float[] premium={-2.478f,-1.928f,-.504f,0,.504f,1.928f,2.478f};
    static readonly float[] economy={-2.474f,-1.996f,-1.516f,-.491f,0,.491f,1.516f,1.996f,2.474f};

    static Boeing789Seats()
    {
        int next=2;
        void Row(int row,string seats,float station)
        {
            foreach(char letter in seats){
                float x,yaw=0;
                if(row<=12){
                    bool outer=letter=='A'||letter=='L',straight=(row&1)!=0;
                    float space=outer?(straight?2.107f:1.84f):(straight?.359f:.579f);
                    x=letter=='A'||letter=='D'?-space:space;
                    yaw=straight?0:Math.Sign(x)*(outer?12:-9);
                }else{
                    x=row<30?premium["ACDEFJL".IndexOf(letter)]:economy["ABCDEFJKL".IndexOf(letter)];
                    if(row>=56&&Math.Abs(x)>1)x*=.957f;
                }
                bool plus=row==30||row==42||row>=31&&row<=33&&Math.Abs(x)>1||
                    row==34&&x< -1||row==44&&Math.Abs(x)<1;
                manifest[next++]=new Place{X=x,Z=Boeing789.Z(station),Yaw=yaw,Row=row,Letter=letter,Plus=plus};
            }
        }
        for(int row=1;row<=8;row++)Row(row,"ADFL",7.72f+(row-1)*1.302f);
        for(int row=9;row<=12;row++)Row(row,"ADFL",19.68f+(row-9)*1.302f);
        for(int row=20;row<=22;row++)Row(row,"ACDEFJL",25.23f+(row-20)*.9652f);
        for(int row=30;row<=35;row++)Row(row,"ABCDEFJKL",28.61f+(row-30)*.844f);
        Row(42,"ABCJKL",36.52f);
        Row(43,"ABCJKL",37.37f);
        for(int row=44;row<=55;row++)Row(row,"ABCDEFJKL",38.41f+(row-44)*.7874f);
        Row(56,"BCDEFJK",47.86f);
        Row(57,"BCDEFJK",48.64f);
        if(next!=Capacity)throw new InvalidOperationException("787-9 257-seat manifest");
    }
    internal static bool Seat(int i,out float x,out float z)
    {
        x=z=0;
        if(i<2||i>=Capacity)return false;
        x=manifest[i].X;z=manifest[i].Z;
        return true;
    }
    internal static string Label(int i)=>i>=2&&i<Capacity?manifest[i].Row.ToString(CultureInfo.InvariantCulture)+manifest[i].Letter:"";
    internal static float Yaw(int i)=>i>=2&&i<Capacity?manifest[i].Yaw:0;
    internal static bool Plus(int i)=>i>=2&&i<Capacity&&manifest[i].Plus;
    internal static float SeatAisle(int i)=>i>=2&&i<Capacity?(manifest[i].X>0?Aisle:-Aisle):0;

    internal static bool Clear(float x,float y,float z)
    {
        float d=Boeing789.Station(z),a=Math.Abs(x);
        if(d<2.37f||d>AftWall||y<.28f||y>1.73f)return false;
        if(z>DeckWall-.34f)return a<.234f&&y<1.51f;
        if(d<7.15f||Math.Abs(d-18.36f)<.61f||Math.Abs(d-35.43f)<.59f||Math.Abs(d-49.66f)<.56f)
            return a<2.323f&&y<1.58f;
        return Math.Abs(a-Aisle)<.208f;
    }
}
