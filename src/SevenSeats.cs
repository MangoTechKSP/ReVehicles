using System;

// Boeing D6-58325-7 Rev C, 2.4.2 upper drawing: 8 first, 120 economy.
// Coordinates are in metres before shifting the model to its support centre.
internal static class SevenSeats
{
    internal const int Capacity=130, Rows=22, FirstEconomy=10;
    internal const float FirstPitch=.9144f, EconomyPitch=.8128f;
    internal const float ForwardLeft=16.03f, ForwardRight=16.30f, RearDoor=-4.98f;
    internal const float Exit=6.20f, FrontBulkhead=16.98f;
    internal const float FrontGalley=15.44f, RearGalley=-5.68f;
    internal const float FrontLav=14.745f, RearLav=-3.55f;
    internal const float FrontPartition=15.432f, RearPartition=-4.092f, Divider=12.857f;
    internal const float RunnerStart=15.27f, RunnerEnd=-4.63f;

    internal static float Row(int row)
    {
        if(row<0||row>=Rows)throw new ArgumentOutOfRangeException(nameof(row));
        // Leave a single enlarged aisle between rows 10 and 11. A leaning
        // back extends further from the pan centre than the cushion nose.
        const float before=Exit+.5564f, after=Exit-.378f;
        if(row<2)return before+7*EconomyPitch+(2-row)*FirstPitch;
        return row<=9?before+(9-row)*EconomyPitch:after-(row-10)*EconomyPitch;
    }
    internal static int First(int row)=>row<2?2+4*row:FirstEconomy+6*(row-2);
    internal static int Columns(int row)=>row<2?2:3;
    internal static int RowOf(int index)
    {
        if(index<2||index>=Capacity)return -1;
        return index<FirstEconomy?(index-2)/4:2+(index-FirstEconomy)/6;
    }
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
        x=Math.Abs(x);
        if(!(z>=-5.46f&&z<=17.83f&&y>=.32f&&y<=1.45f))return false;
        if(z>=FrontBulkhead+.12f)
            return x<=.95f&&y>=.53f&&y<=1.025f&&(x<=.21f||y>=.94f);
        if(z>16.68f)return x<.30f&&y>=.53f&&y<=1.025f;
        if(z>=15.68f||z<=-4.35f)return x<1.34f&&(x<.58f||y<1.05f);
        return x<=.195f;
    }
}
