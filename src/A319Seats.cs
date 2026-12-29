using System;

// Airbus A319 AC, May 2023, 2-4-1 Fig 008. Index 0/1 are pilots.
// The plan is nose-down: the two remaining aft seats are on starboard.
internal static class A319Seats
{
    internal const int Rows=22, FirstEconomy=10, ShortRow=21, Capacity=126;
    internal const float FirstPitch=.9144f, EconomyPitch=.8128f;
    internal const float Exit=7.38f, FrontDoor=16.02f, RearDoor=-4.75f;
    internal const float FrontPartition=15.24f, Divider=13.025f;
    internal const float RearPartition=-4.016f, RearLav=-3.206f;
    internal const float FrontGalley=16.773f, RearGalley=-5.485f;

    internal static float Row(int row)
    {
        if(row<0||row>=Rows)throw new ArgumentOutOfRangeException(nameof(row));
        if(row<2)return 14.59f-FirstPitch*row;
        // Six complete economy rows ahead of the hatch. The aisle
        // accounts for the rearward projection of the seatback tray.
        if(row<=7)return Exit+.575f+(7-row)*EconomyPitch;
        return Exit-.39f-(row-8)*EconomyPitch;
    }
    internal static int First(int row)=>row<2?2+4*row:row>=Rows?Capacity:FirstEconomy+6*(row-2);
    internal static int Columns(int row,int side)=>row<2?2:row==ShortRow?(side>0?2:0):3;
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
        int n=index-First(row);
        if(row==ShortRow)x=1.054f+.5f*n; // 22E, 22F. No aisle seat.
        else x=((n&1)==0?-1:1)*(row<2?.709f+.722f*(n/2):.554f+.5f*(n/2));
        z=Row(row);
        return true;
    }

    internal static bool Eye(float x,float y,float z)
    {
        x=Math.Abs(x);
        if(!(z>=-5.254f&&z<=18.97f&&y>=.07f&&y<=1.45f))return false;
        // The forward service modules and cockpit ramp are shared with the A320-214.
        if(z>16.52f)return JetModel.CeoEye(x,y,z);
        if(y<.32f)return false;
        if(z>=15.50f||z<=-4.237f)return x<1.46f&&(x<.58f||y<1.07f);
        return x<.202f;
    }
}
