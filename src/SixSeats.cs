using System;

// Boeing D6-58325-7 Rev C, 2.4.1 upper plan. Seat order, passenger
// classes and shortened bank match 2.4.9 of the Classic planning guide.
// The NG hatch, seat reference points and class break are independent.
internal static class SixSeats
{
    internal const int Capacity=110, Rows=19, FirstEconomy=10, ShortRow=8;
    internal const float FirstPitch=.9144f, EconomyPitch=.8128f;
    internal const float ForwardLeft=16.03f, ForwardRight=16.30f, RearDoor=-2.59f;
    internal const float Exit=7.70f, FrontBulkhead=16.98f, ExitAisle=7.095f;
    internal const float FrontGalley=16.739f, RearGalley=-3.29f;
    internal const float FrontLav=16.739f, RearLav=-1.16f;
    internal const float FrontPartition=15.432f, RearPartition=-1.745f, Divider=13.026f;
    internal const float RunnerStart=15.27f, RunnerEnd=-2.24f;

    internal static float Row(int row)
    {
        if(row<0||row>=Rows)throw new ArgumentOutOfRangeException(nameof(row));
        const float before=Exit+.806f;
        if(row<2)return before+5*EconomyPitch+(2-row)*FirstPitch;
        if(row<ShortRow)return before+(7-row)*EconomyPitch;
        if(row==ShortRow)return Exit-.087f;
        return Exit-.997f-(row-9)*EconomyPitch;
    }
    internal static int First(int row)=>FiveSeats.First(row);
    internal static int Columns(int row)=>FiveSeats.Columns(row);
    internal static int RowOf(int index)=>FiveSeats.RowOf(index);
    internal static string Letter(int index)=>FiveSeats.Letter(index);
    internal static bool HasTray(int index)=>FiveSeats.HasTray(index);
    internal static bool Seat(int index,out float x,out float z)
    {
        x=z=0;
        int row=RowOf(index);
        if(row<0)return false;
        int col=(index-First(row))/2;
        x=((index&1)==0?-1:1)*(row<2?.69f+.69f*col:.535f+.49f*col);
        z=Row(row);
        return true;
    }
    internal static bool Eye(float x,float y,float z)
    {
        // Shared entry, flight deck and rear service geometry. Recompute
        // only the branch of the walking envelope beside the NG wing.
        if(z<6.8f||z>8.3f)return FiveSeats.Eye(x,y,z);
        if(!(z>=6.8f&&z<=8.3f&&y>=.32f&&y<=1.45f))return false;
        float a=Math.Abs(x);
        if(a<=.195f)return true;
        if(!(a<=1.57f&&y<=.93f))return false;
        return Math.Abs(z-ExitAisle)<.084f||a>=1.36f&&z>=ExitAisle&&z<=Exit+.117f;
    }
}
