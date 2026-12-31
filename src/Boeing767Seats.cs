using System;
using System.Globalization;

// Delta 76K published positions. Aisle, row and seat dimensions refer
// to the cabin coordinate system, with positive z toward the nose.
internal static class Boeing767Seats
{
    internal const int Capacity=218,PremiumStart=28,ComfortStart=46,MainStart=75;
    internal const float DeckWall=23.692f,PilotZ=24.727f,AftWall=44.96f;
    struct Position
    {
        internal string Label;
        internal float X,Z,Aisle;
    }
    static readonly Position[] seats=new Position[Capacity];
    static readonly float[] business={-1.72f,-.47f,.47f,1.72f};
    static readonly float[] premium={-1.966f,-1.421f,-.292f,.292f,1.421f,1.966f};
    static readonly float[] economy={-1.976f,-1.487f,-.486f,0,.486f,1.487f,1.976f};

    static Boeing767Seats()
    {
        int next=2;
        void Row(int number,string letters,float station,float[] offsets)
        {
            foreach(char letter in letters){
                float x=offsets[letter-'A'];
                float aisle=x<0?-.963f:.963f;
                if(x==0)aisle=number%2==0?-.963f:.963f;
                if(number<8&&number%2==0)x+=x>0?.145f:-.145f;
                seats[next++]=new Position{
                    Label=number.ToString(CultureInfo.InvariantCulture)+letter,
                    X=x,Z=Boeing767.Z(station),Aisle=aisle
                };
            }
        }
        for(int row=1;row<=6;row++)Row(row,"ABCD",7.31f+(row-1)*1.127f,business);
        Row(7,"BC",14.072f,business);
        for(int row=20;row<=22;row++)Row(row,"ABCDEF",16.04f+(row-20)*.971f,premium);
        for(int row=30;row<=32;row++)Row(row,"ABCDEFG",19.37f+(row-30)*.862f,economy);
        Row(33,"ABFG",22.28f,economy);
        Row(34,"ABFG",23.36f,economy);
        for(int row=35;row<=54;row++)Row(row,"ABCDEFG",24.89f+(row-35)*.805f,economy);
        Row(55,"CDE",42.87f,economy);
        if(next!=Capacity)throw new InvalidOperationException("767-300ER 76K manifest");
    }
    internal static bool Seat(int i,out float x,out float z)
    {
        x=z=0;
        if(i<2||i>=Capacity)return false;
        x=seats[i].X;z=seats[i].Z;
        return true;
    }
    internal static string Label(int i)=>i>=2&&i<Capacity?seats[i].Label:"";
    internal static float Aisle(int i)=>i>=2&&i<Capacity?seats[i].Aisle:0;
    internal static bool Clear(float x,float y,float z)
    {
        float s=Boeing767.Station(z),a=Math.Abs(x);
        if(s<2.41f||s>AftWall||y<.23f||y>1.51f)return false;
        if(z>DeckWall-.31f)return a<.225f&&y<1.30f;
        if(s>44.20f)return a>.875f&&a<1.16f&&y<1.38f;
        if(s>44.03f)return a<1.14f&&y<1.42f;
        if(s<6.32f||s>41.52f&&s<42.48f)return a<2.01f&&y<1.43f;
        if(s>14.55f&&s<15.36f||s>18.39f&&s<18.92f)return a<1.08f;
        if(s>21.72f&&s<22.14f||s>22.75f&&s<23.06f)return a>.72f&&a<2.12f;
        return Math.Abs(a-.963f)<.226f;
    }
}
