using System;

// Delta 193-seat cabin, four full-height main entries plus the other exits.
// The seat map defines row labels and missing seats. Stations are fitted.
internal static class Boeing757Seats
{
    internal const int Capacity=195, ComfortStart=22, MainStart=75;
    internal const float DeckWall=20.084f, PilotZ=21.225f, AftWall=39.45f;
    struct RowSeat
    {
        internal string Label;
        internal float X,Z;
    }
    static readonly RowSeat[] seats=new RowSeat[Capacity];
    static Boeing757Seats()
    {
        int index=2;
        void Row(int number,string labels,float station,bool first){
            foreach(char c in labels){
                bool left=first?c<='B':c<='C';
                float x=first?(c=='A'||c=='D'?1.197f:.599f):
                    c=='A'||c=='F'?1.403f:c=='B'||c=='E'?.951f:.499f;
                seats[index++]=new RowSeat{Label=number.ToString(System.Globalization.CultureInfo.InvariantCulture)+c,
                    X=(left?-1:1)*x,Z=Boeing757.Z(station)};
            }
        }
        for(int r=1;r<=5;r++)Row(r,"ABCD",6.49f+(r-1)*.924f,true);
        for(int r=15;r<=17;r++)Row(r,r==17?"ABC":"ABCDEF",11.23f+.849f*(r-15),false);
        Row(18,"DE",14.933f,false);
        for(int r=19;r<=24;r++)Row(r,"ABCDEF",15.849f+.842f*(r-19),false);
        for(int r=25;r<=35;r++)Row(r,"ABCDEF",21.015f+.786f*(r-25),false);
        for(int r=36;r<=44;r++)Row(r,"ABCDEF",31.618f+.752f*(r-36),false);
        if(index!=Capacity)throw new InvalidOperationException("757 seat plan");
    }

    internal static string Label(int index)=>index>=2&&index<Capacity?seats[index].Label:"";
    internal static bool Seat(int index,out float x,out float z)
    {
        x=z=0;
        if(index<2||index>=Capacity)return false;
        x=seats[index].X;z=seats[index].Z;
        return true;
    }

    internal static bool Clear(float x,float y,float z)
    {
        float a=Math.Abs(x),d=Boeing757.Station(z);
        if(y<.255f||y>1.486f||d<2.86f||d>AftWall)return false;
        if(z>=DeckWall-.31f)return a<=.228f&&y<1.283f;
        for(int i=0;i<8;i++){
            if(Math.Abs(Boeing757.Entry(i)-d)>.30f)continue;
            if(a<.223f||x*Boeing757.Side(i)>=0&&a<1.53f&&y<1.34f)return true;
        }
        return a<.237f;
    }

    internal static bool HasForwardBackrest(int index,out int previous)
    {
        previous=-1;
        if(index<2||index>=Capacity)return false;
        string text=seats[index].Label;
        bool first=index<ComfortStart;
        for(int i=index-1;i>=2;i--){
            if(seats[i].Z-seats[index].Z>1.07f)break;
            if(seats[i].Z-seats[index].Z<.63f||(i<ComfortStart)!=first)continue;
            string other=seats[i].Label;
            if(text[text.Length-1]!=other[other.Length-1])continue;
            previous=i;
            return true;
        }
        return false;
    }
}
