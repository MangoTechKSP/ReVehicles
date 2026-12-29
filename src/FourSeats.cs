using System;

// Boeing D6-58325-6 Rev E 2.4.8 upper plan. Indices 0 and 1 belong
// to the flight crew. The passenger pairs run from the aisle outwards.
internal static class FourSeats
{
    internal const int Capacity=148, Rows=25, FirstEconomy=10;
    internal const float FirstPitch=.9144f, EconomyPitch=.8128f;
    internal const float ForwardLeft=16.03f, ForwardRight=16.30f, RearDoor=-8.02f;
    internal const float ForwardExit=5.73f, AftExit=4.714f, FrontBulkhead=16.98f;
    internal const float FrontGalley=15.28f, RearGalley=-8.72f;
    internal const float FrontLav=16.739f, RearLav=-6.676f;
    internal const float FrontPartition=15.432f, RearPartition=-7.185f, Divider=12.558f;
    internal const float RunnerStart=15.27f, RunnerEnd=-7.67f;

    internal static float Row(int row)
    {
        if(row<0||row>=Rows)throw new ArgumentOutOfRangeException(nameof(row));
        // One bank sits between the hatches. The seats recline aft of
        // the pan reference, so the clear aisles are not at mid-pitch.
        const float before=ForwardExit+.662f;
        if(row<2)return before+7*EconomyPitch+(2-row)*FirstPitch;
        if(row<=9)return before+(9-row)*EconomyPitch;
        if(row==10)return ForwardExit-.42f;
        return AftExit-.384f-(row-11)*EconomyPitch;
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
    internal static bool HasTray(int index)
    {
        int row=RowOf(index);
        return row>=2&&row!=9&&row!=10&&row<Rows-1;
    }
    internal static bool Eye(float x,float y,float z)
    {
        x=Math.Abs(x);
        if(!(z>=-8.50f&&z<=17.83f&&y>=.32f&&y<=1.45f))return false;
        if(z>=FrontBulkhead+.12f)
            return x<=.95f&&y>=.53f&&y<=1.025f&&(x<=.21f||y>=.94f);
        if(z>16.64f)return x<.30f&&y>=.53f&&y<=1.025f;
        if(z>=15.68f||z<=-7.45f)return x<1.34f&&(x<.58f||y<1.05f);
        if(x<=.195f)return true;
        if(x>1.36f||y>.93f)return false;
        return Math.Abs(z-ForwardExit)<.108f||Math.Abs(z-AftExit)<.083f;
    }
}
