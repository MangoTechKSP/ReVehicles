using System;
using System.Globalization;

// Delta 75Y, 24 First, 38 Comfort and 172 Main Cabin. Row numbers,
// missing places and vestibules follow the operator layout.
internal static class Boeing757LongSeats
{
    internal const int Capacity=236, ComfortStart=26, MainStart=64;
    struct Place
    {
        internal string Label;
        internal float X,Z;
    }
    static readonly Place[] manifest=new Place[Capacity];

    static Boeing757LongSeats()
    {
        int next=2;
        void Row(int number,string letters,float station,bool first=false)
        {
            foreach(char c in letters){
                bool left=first?c<='B':c<='C';
                float x=first?(c=='A'||c=='D'?1.197f:.599f):
                    c=='A'||c=='F'?1.403f:c=='B'||c=='E'?.951f:.499f;
                manifest[next++]=new Place{
                    Label=number.ToString(CultureInfo.InvariantCulture)+c,
                    X=left?-x:x,Z=Boeing757Long.Z(station)
                };
            }
        }
        for(int r=1;r<=6;r++)Row(r,"ABCD",6.51f+(r-1)*.954f,true);
        // Keep both overwing rows fixed and a full seat pitch ahead of row 27.
        Row(14,"DE",14.61f);
        for(int r=15;r<=20;r++)Row(r,"ABCDEF",15.43f+(r-15)*.800f);
        for(int r=21;r<=26;r++)Row(r,"ABCDEF",20.20f+(r-21)*.762f);
        Row(27,"ABCDEF",24.79f);
        Row(28,"BCDE",25.70f);
        for(int r=29;r<=40;r++)Row(r,"ABCDEF",26.68f+(r-29)*.764f);
        for(int r=41;r<=49;r++)Row(r,"ABCDEF",37.42f+(r-41)*.778f);
        if(next!=Capacity)throw new InvalidOperationException("757-300 seat plan");
    }

    internal static bool Seat(int i,out float x,out float z)
    {
        x=z=0;
        if(i<2||i>=Capacity)return false;
        x=manifest[i].X;z=manifest[i].Z;
        return true;
    }
    internal static string Label(int i)=>i>=2&&i<Capacity?manifest[i].Label:"";

    internal static bool Clear(float x,float y,float z)
    {
        float lateral=Math.Abs(x),station=Boeing757Long.Datum-z;
        if(y<.255f||y>1.486f||station<2.86f||station>Boeing757Long.AftWall)return false;
        if(z>=Boeing757Long.DeckWall-.31f)return lateral<=.228f&&y<1.283f;
        if(lateral<.237f)return true;
        for(int i=0;i<8;i++)
            if(Math.Abs(Boeing757Long.Entry(i)-station)<.30f&&x*Boeing757Long.Side(i)>=0&&lateral<1.53f&&y<1.34f)
                return true;
        return false;
    }
}
