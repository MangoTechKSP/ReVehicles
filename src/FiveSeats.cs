using System;

// Boeing D6-58325-6 Rev E, 2.4.9 upper layout. One 2+2 bank adjacent
// to the overwing hatches is economy, with the two window positions clear.
internal static class FiveSeats
{
    internal const int Capacity=110, Rows=19, FirstEconomy=10, ShortRow=8;
    internal const float FirstPitch=.9144f, EconomyPitch=.8128f;
    internal const float ForwardLeft=16.03f, ForwardRight=16.30f, RearDoor=-2.59f;
    internal const float Exit=7.83f, FrontBulkhead=16.98f, ExitAisle=7.145f;
    internal const float FrontGalley=16.739f, RearGalley=-3.29f;
    internal const float FrontLav=16.739f, RearLav=-1.12f;
    internal const float FrontPartition=15.432f, RearPartition=-1.745f, Divider=13.14f;
    internal const float RunnerStart=15.27f, RunnerEnd=-2.24f;

    internal static float Row(int row)
    {
        if(row<0||row>=Rows)throw new ArgumentOutOfRangeException(nameof(row));
        const float before=Exit+.726f;
        if(row<2)return before+5*EconomyPitch+(2-row)*FirstPitch;
        if(row<ShortRow)return before+(7-row)*EconomyPitch;
        if(row==ShortRow)return Exit-.167f;
        return Exit-1.077f-(row-9)*EconomyPitch;
    }
    internal static int First(int row)=>row<2?2+4*row:FirstEconomy+6*(row-2)-(row>ShortRow?2:0);
    internal static int Columns(int row)=>row<2||row==ShortRow?2:3;
    internal static int RowOf(int index)
    {
        if(index<2||index>=Capacity)return -1;
        if(index<FirstEconomy)return (index-2)/4;
        return 2+(index-FirstEconomy+(index>=First(ShortRow+1)?2:0))/6;
    }
    internal static string Letter(int index)
    {
        int row=RowOf(index);
        return row<0?"":(row<2?"CDAF":"CDBEAF").Substring(index-First(row),1);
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
        return row>=2&&row!=ShortRow&&row<Rows-1&&(index-First(row))/2<Columns(row+1);
    }
    internal static bool Eye(float x,float y,float z)
    {
        float a=Math.Abs(x);
        if(!(z>=-3.07f&&z<=17.83f&&y>=.32f&&y<=1.45f))return false;
        if(z>=FrontBulkhead+.12f)
            return a<=.95f&&y>=.53f&&y<=1.025f&&(a<=.21f||y>=.94f);
        if(z>16.64f)return a<.30f&&y>=.53f&&y<=1.025f;
        if(z>16.38f&&x<-.30f)return false;
        if(z>=15.68f||z<=-2.015f)return a<1.34f&&(a<.58f||y<1.05f);
        if(a<=.195f)return true;
        if(a>1.57f||y>.93f)return false;
        // Turn toward the hatch in the space left by seats 9A and 9F.
        return Math.Abs(z-ExitAisle)<.084f||a>=1.36f&&z>=ExitAisle&&z<=Exit+.117f;
    }
}
