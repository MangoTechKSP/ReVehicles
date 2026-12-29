using System;

// A318-100 Airbus AC, 01 July 2026, 2-4-1 Fig 007. The nose points
// down on the drawing. The last three seats are on aircraft left.
internal static class A318Seats
{
    internal const int Rows=19, FirstEconomy=10, ShortRow=18, Capacity=109;
    internal const float FirstPitch=.9652f, EconomyPitch=.8128f;
    internal const float FrontDoor=16.02f, Exit=8.17f, RearDoor=-2.35f;
    internal const float FrontPartition=15.24f, Divider=12.945f;
    internal const float RearPartition=-1.63f, RearLav=-.808f;
    internal const float FrontGalley=16.773f, RearGalley=-3.085f;
    internal static float Row(int row)
    {
        if(row<0||row>=Rows)throw new ArgumentOutOfRangeException(nameof(row));
        if(row<2)return 14.59f-FirstPitch*row;
        // Five full Y rows ahead of the hatch. Extra clearance here and at
        // the class divider, with 32-inch centres within both Y blocks.
        if(row<=6)return Exit+.645f+(6-row)*EconomyPitch;
        return Exit-.405f-(row-7)*EconomyPitch;
    }
    internal static int First(int row)=>row<2?2+4*row:row>=Rows?Capacity:FirstEconomy+6*(row-2);
    internal static int Columns(int row,int side)=>row<2?2:row==ShortRow&&side>0?0:3;
    internal static int RowOf(int index)=>index<2||index>=Capacity?-1:
        index<FirstEconomy?(index-2)/4:2+(index-FirstEconomy)/6;
    internal static string Letter(int index)
    {
        int row=RowOf(index);
        if(row<0)return "";
        return (row<2?"CDAF":row==ShortRow?"CBA":"CDBEAF").Substring(index-First(row),1);
    }
    internal static bool Seat(int index,out float x,out float z)
    {
        x=z=0;
        int row=RowOf(index);
        if(row<0)return false;
        int n=index-First(row);
        x=row==ShortRow?-.554f-.5f*n:((n&1)==0?-1:1)*(row<2?.709f+.722f*(n/2):.554f+.5f*(n/2));
        z=Row(row);
        return true;
    }
    // A tray belongs to the supporting seatback, not to the user behind it.
    internal static bool HasTray(int index)
    {
        int row=RowOf(index);
        return row>=2&&row!=6&&row<ShortRow&&(row!=ShortRow-1||(index&1)==0);
    }
    internal static bool Eye(float x,float y,float z)
    {
        if(!(z>=-2.854f&&z<=18.97f&&y>=.07f&&y<=1.45f))return false;
        if(z>16.52f)return JetModel.CeoEye(x,y,z);
        if(y<.32f)return false;
        float a=Math.Abs(x);
        if(a<.202f)return true;
        if(a>=1.46f||a>=.58f&&y>=1.07f)return false;
        if(z>=15.50f||z<=-1.85f)return true;
        return z>=Exit-.07f&&z<=Exit+.18f;
    }
}
