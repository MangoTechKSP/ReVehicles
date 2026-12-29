using System;

// Airbus AC A320, 2-4-1 Fig. 009 (May 2023). The two flight crew precede
// the passenger manifest. Each row pairs seats from the aisle outwards.
internal static class CeoSeats
{
    internal const int Capacity=152, Rows=26, FirstEconomy=14;
    internal const float FirstPitch=.9144f, EconomyPitch=.8128f;
    internal const float ForwardExit=6.63f, AftExit=5.78f;
    internal const float FrontPartition=15.24f, RearPartition=-7.665f;
    internal const float Divider=11.936f, RearLav=-7.125f;
    internal const float FrontGalley=16.773f, RearGalley=-9.236f;

    internal static float Row(int row)
    {
        if(row<0||row>=Rows)throw new ArgumentOutOfRangeException(nameof(row));
        if(row<3)return 14.59f-FirstPitch*row;
        // A class break and two 850 mm emergency exit pitches interrupt
        // the 32-inch run. The backs lean aft of the pan reference.
        if(row<=8)return ForwardExit+.53f+(8-row)*EconomyPitch;
        if(row==9)return AftExit+.53f;
        return AftExit-.32f-(row-10)*EconomyPitch;
    }
    internal static int First(int row)=>row<3?2+4*row:FirstEconomy+6*(row-3);
    internal static int Columns(int row)=>row<3?2:3;
    internal static int RowOf(int index)
    {
        if(index<2||index>=Capacity)return -1;
        return index<FirstEconomy?(index-2)/4:3+(index-FirstEconomy)/6;
    }
    internal static bool Seat(int index,out float x,out float z)
    {
        x=z=0;
        int row=RowOf(index);
        if(row<0)return false;
        int col=(index-First(row))/2;
        x=((index&1)==0?-1:1)*(row<3?.709f+.722f*col:.554f+.5f*col);
        z=Row(row);
        return true;
    }
}
