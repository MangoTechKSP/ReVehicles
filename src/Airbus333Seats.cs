using System;
using System.Globalization;

// Delta 3M3. The first row is center-only. The aft middle groups narrow
// to three seats, leaving the two main aisles continuous.
internal static class Airbus333Seats
{
    internal const int Capacity=284,Premium=36,Economy=57;
    internal const float Aisle=1.247f,DeckWall=Airbus333.Datum-4.89f,PilotZ=Airbus333.Datum-3.58f,AftWall=54.88f;
    struct Place
    {
        internal float X,Z,Yaw;
        internal string Label;
        internal bool Comfort;
    }
    static readonly Place[] manifest=new Place[Capacity];
    static readonly float[] standard={-2.301f,-1.813f,-.722f,-.239f,.239f,.722f,1.813f,2.301f};
    static readonly float[] aft={-2.133f,-1.646f,-.487f,0,.487f,1.646f,2.133f};
    static readonly float[] premium={-2.305f,-1.831f,-.472f,0,.472f,1.831f,2.305f};

    static Airbus333Seats()
    {
        int next=2;
        void Row(int row,string letters,float station)
        {
            foreach(char label in letters){
                float x,yaw=0;
                if(row<10){
                    bool window=label=='A'||label=='J';
                    int side=label=='A'||label=='C'?-1:1;
                    x=side*(window?1.965f:.490f);
                    yaw=side*(window?29:-26);
                }else if(row<=22)x=premium["ABCDGHJ".IndexOf(label)];
                else if(row>=55)x=aft["ABCDGHJ".IndexOf(label)];
                else x=standard["ABCDFGHJ".IndexOf(label)];
                manifest[next++]=new Place{X=x,Z=Airbus333.Z(station),Yaw=yaw,
                    Label=row.ToString(CultureInfo.InvariantCulture)+label,Comfort=row>=30&&row<=32};
            }
        }
        Row(1,"CG",7.38f);
        for(int row=2;row<=9;row++)Row(row,"ACGJ",8.50f+(row-2)*1.128f);
        for(int row=20;row<=22;row++)Row(row,"ABCDGHJ",19.35f+(row-20)*.9652f);
        for(int row=30;row<=32;row++)Row(row,"ABCDFGHJ",22.98f+(row-30)*.8636f);
        for(int row=33;row<=41;row++)Row(row,"ABCDFGHJ",25.54f+(row-33)*.804f);
        Row(42,"ABHJ",32.78f);
        for(int row=43;row<=54;row++)Row(row,"ABCDFGHJ",36.95f+(row-43)*.803f);
        for(int row=55;row<=58;row++)Row(row,"ABCDGHJ",46.72f+(row-55)*.802f);
        Row(59,"CDG",49.93f);
        if(next!=Capacity)throw new InvalidOperationException("A330-300 3M3 282-seat manifest");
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
    internal static bool Comfort(int i)=>i>=2&&i<Capacity&&manifest[i].Comfort;
    internal static float StandX(int i)=>i>=2&&i<Capacity?(manifest[i].X>0?Aisle:-Aisle):0;

    internal static bool Clear(float x,float y,float z)
    {
        float d=Airbus333.Station(z),a=Math.Abs(x),relative=y-Airbus333.Floor(z);
        if(d<2.68f||d>AftWall||relative<.56f||relative>1.96f)return false;
        if(z>DeckWall-.35f)return a<.232f&&relative<1.86f;
        if(d<6.78f||Math.Abs(d-17.74f)<.635f||Math.Abs(d-35.96f)<.58f||Math.Abs(d-50.96f)<.61f)
            return a<2.260f&&relative<1.82f;
        return Math.Abs(a-Aisle)<.231f;
    }
}
