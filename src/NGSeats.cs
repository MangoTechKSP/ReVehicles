using System;

// Boeing D6-58325-7 Rev C, 2.4.4, mixed class 737-800/-800W.
// Index 0 and 1 are flight crew. Cabin seats pair outwards from the aisle.
internal static class NGSeats
{
    internal const int Capacity=162, Rows=28, FirstEconomy=14, ShortRow=12;
    internal const float FirstPitch=.9144f, EconomyPitch=.8128f;
    internal const float ForwardLeft=16.03f, ForwardRight=16.39f, RearDoor=-10.82f;
    internal const float ForwardExit=4.35f, AftExit=3.38f;
    internal const float FrontPartition=15.16f, RearPartition=-9.92f, FrontBulkhead=16.98f;
    internal const float FrontGalley=15.22f, RearGalley=-11.52f, Divider=11.536f;
    internal const float FrontLav=14.49f, RearLav=-8.71f;

    internal static float Row(int row)
    {
        if(row<0||row>=Rows)throw new ArgumentOutOfRangeException(nameof(row));
        // The short row sits between the two wing hatches. A small forward
        // bias allows for the greater rearward projection of the seat back.
        const float shortCenter=(ForwardExit+AftExit)*.5f+.0486f;
        const float firstCoach=shortCenter+(ShortRow-3)*EconomyPitch;
        return firstCoach+(3-row)*(row<3?FirstPitch:EconomyPitch);
    }
    internal static int First(int row)=>row<3?2+row*4:FirstEconomy+6*(row-3)-(row>ShortRow?2:0);
    internal static int Columns(int row)=>row<3||row==ShortRow?2:3;
    internal static int RowOf(int index)
    {
        if(index<2||index>=Capacity)return -1;
        if(index<FirstEconomy)return (index-2)/4;
        return 3+(index-FirstEconomy+(index>=First(ShortRow+1)?2:0))/6;
    }
    internal static bool Seat(int index,out float x,out float z)
    {
        int row=RowOf(index);
        x=z=0;
        if(row<0)return false;
        int col=(index-First(row))/2;
        x=((index&1)==0?-1:1)*(row<3?.69f+.69f*col:.535f+.49f*col);
        z=Row(row);
        return true;
    }
    internal static bool Eye(float x,float y,float z)
    {
        x=Math.Abs(x);
        if(!(z>=-11.30f&&z<=17.83f&&y>=.32f&&y<=1.45f))return false;
        if(z>=FrontBulkhead+.12f)
            return x<=.95f&&y>=.53f&&y<=1.025f&&(x<=.21f||y>=.94f);
        if(z>16.92f)return x<.30f&&y>=.53f&&y<=1.025f;
        if(z>=15.44f||z<=-10.19f)return x<1.34f&&(x<.58f||y<1.05f);
        return x<=.195f;
    }
}
