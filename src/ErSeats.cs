using System;

// D6-58325-7 Rev C, 2.4.8, middle 30-inch layout. Zero-based rows,
// passenger indices after two pilots. Read each bank from the aisle out.
internal static class ErSeats
{
    internal const int Capacity=206, Rows=35, FirstEconomy=2;
    internal const float ForwardLeft=16.03f, ForwardRight=16.30f, RearDoor=-13.45f;
    internal const float ForwardExit=2.78f, AftExit=1.70f, MidExit=-5.60f;
    internal const float EconomyPitch=.762f, FrontBulkhead=16.98f;
    internal const float FrontGalley=15.41f, RearGalley=-14.14f;
    internal const float FrontLav=15.06f, RearLav=-12.177f;
    internal const float FrontPartition=15.588f, RearPartition=-12.805f;

    internal static float Row(int row)
    {
        if(row<0||row>=Rows)throw new ArgumentOutOfRangeException(nameof(row));
        if(row<16)return ForwardExit+.505f+(15-row)*EconomyPitch;
        if(row==16)return 2.32f;
        if(row<=26)return AftExit-.38f-(row-17)*EconomyPitch;
        return MidExit-.83f-(row-27)*EconomyPitch;
    }
    internal static int First(int row)
    {
        if(row==0)return 2;
        if(row<=26)return 5+6*(row-1);
        return row==27?159:164+6*(row-28);
    }
    internal static int RowOf(int index)
    {
        if(index<2||index>=Capacity)return -1;
        if(index<5)return 0;
        if(index<155)return 1+(index-5)/6;
        if(index<159)return 26;
        if(index<164)return 27;
        return 28+(index-164)/6;
    }
    internal static int Columns(int row,int side)
    {
        if(row==0&&side>0)return 0;
        if(row==26||(row==27&&side>0))return 2;
        return 3;
    }
    internal static string Letter(int index)
    {
        int row=RowOf(index);
        if(row<0)return "";
        return (row==0?"CBA":"CDBEAF").Substring(index-First(row),1);
    }
    internal static bool Seat(int index,out float x,out float z)
    {
        x=z=0;
        int row=RowOf(index);
        if(row<0)return false;
        int n=index-First(row);
        int side=row==0||(n&1)==0?-1:1;
        x=side*(.535f+.49f*(row==0?n:n/2));
        z=Row(row);
        return true;
    }
    // No table projects into an exit path or an empty seat position.
    internal static bool HasTray(int index)
    {
        int row=RowOf(index);
        if(row<0||row==15||row==16||row==26||row==Rows-1)return false;
        int n=index-First(row);
        return (row==0?n:n/2)<Columns(row+1,row==0||(n&1)==0?-1:1);
    }
    internal static bool Eye(float x,float y,float z)
    {
        x=Math.Abs(x);
        if(!(z>=-13.91f&&z<=17.83f&&y>=.32f&&y<=1.45f))return false;
        if(z>=FrontBulkhead+.12f)
            return x<=.95f&&y>=.53f&&y<=1.025f&&(x<=.21f||y>=.94f);
        if(z>16.69f)return x<.30f&&y>=.53f&&y<=1.025f;
        if(z>=15.67f||z<=-13.075f||(z>=-6.12f&&z<=-5.98f))
            return x<1.34f&&(x<.58f||y<1.05f);
        return x<=.195f;
    }
}
