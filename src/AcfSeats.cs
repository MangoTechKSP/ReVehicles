using System;

// Local metres, positive Z forward. Passenger indices follow the two pilots.
// Airbus AC A321 (Jun 2024), 2-4-1 Fig 012: representative 206-seat ACF.
internal static class AcfSeats
{
    internal const int Capacity=208, Rows=36, FirstEconomy=18, ShortRow=25;
    internal const float FrontDoor=16.02f, RearDoor=-15.41f, ThirdDoor=-5.76f;
    internal const float ForwardExit=2.36f, AftExit=1.52f;
    internal const float FrontPartition=15.225f, RearPartition=-14.765f;
    internal const float FrontGalley=16.773f, RearGalley=-16.18f, MidGalley=-6.35f;
    internal const float BusinessPitch=.9144f, SeatPitch=.7366f;

    internal static float Row(int row)
    {
        if(row<0||row>=Rows)throw new ArgumentOutOfRangeException(nameof(row));
        if(row<4)return 14.59f-BusinessPitch*row;
        // Reference points are seat-pan centres. Offset the two hatches
        // towards the rear of each bay to clear the leaning tray above.
        if(row<=15)return ForwardExit+.49f+(15-row)*SeatPitch;
        if(row==16)return AftExit+.49f;
        if(row<=ShortRow)return AftExit-.35f-(row-17)*.754f;
        // The third door breaks the regular pitch; the cabin resumes
        // behind a port lavatory and starboard service unit.
        return -7.105f-(row-ShortRow-1)*SeatPitch;
    }

    internal static int Columns(int row)=>row<4||row==ShortRow?2:3;
    internal static int First(int row)=>row<4?2+4*row:FirstEconomy+6*(row-4)-(row>ShortRow?2:0);
    internal static int RowOf(int index)
    {
        if(index<2||index>=Capacity)return -1;
        if(index<FirstEconomy)return (index-2)/4;
        return 4+(index-FirstEconomy+(index>=First(ShortRow+1)?2:0))/6;
    }

    internal static bool Seat(int index,out float x,out float z)
    {
        int row=RowOf(index);
        x=z=0;
        if(row<0)return false;
        int column=(index-First(row))/2;
        x=((index&1)==0?-1:1)*(row<4?.709f+.722f*column:.554f+.5f*column);
        z=Row(row);
        return true;
    }

    internal static bool Eye(float x,float y,float z)
    {
        x=Math.Abs(x);
        if(!(z>=-15.94f&&z<=18.97f&&y>=.07f&&y<=1.45f))return false;
        // Same lowered flight deck and ramp as the A320, independent
        // of Unity and of the shorter airframe's aft walking boundary.
        if(z>=17.363f)return x<=.93f&&y<.699f&&y>.204f&&(z<=18.06f||x<=.205f||y>.61f);
        if(z>16.52f)return x<.29f&&y>.26f&&y<1.08f;
        if(y<.32f)return false;
        if(z>=15.52f||z<=-15.075f||(z>=-6.07f&&z<=-5.45f))
            return x<1.44f&&(x<.58f||y<1.05f);
        return x<.202f;
    }
}
