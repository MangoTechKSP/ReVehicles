using System;

// D6-58325-6 Rev E, 2.4.3. The aircraft points left on the plan:
// first class starts on the right only, both short rear banks are port.
internal static class OriginalSeats
{
    internal const int Capacity=104, Rows=19, FirstEconomy=16;
    internal const float FirstPitch=.9652f, EconomyPitch=.8636f, AftPitch=.8128f;
    internal const float ForwardLeft=16.03f, ForwardRight=16.30f, RearDoor=-2.21f;
    internal const float Exit=7.44f, ExitAisle=Exit, FrontBulkhead=16.98f;
    internal const float FrontGalley=16.739f, FrontLav=16.739f, RearLav=-2.81f;
    internal const float FrontPartition=15.69f, LeftPartition=15.32f, RearPartition=-1.57f;
    internal const float Divider=11.25f, RunnerStart=15.69f, RunnerEnd=-2.69f;
    internal const float RearWall=-3.44f;
    internal static float Row(int row)
    {
        if(row<0||row>=Rows)throw new ArgumentOutOfRangeException(nameof(row));
        if(row<4)return 11.78f+(3-row)*FirstPitch;
        if(row<=7)return Exit+.576f+(7-row)*EconomyPitch;
        // The last eight intervals use 32 inches in this model. Extending
        // the nominal 34-inch pitch would foul the aft crew station.
        return Exit-.352f-Math.Min(2,row-8)*EconomyPitch-Math.Max(0,row-10)*AftPitch;
    }
    internal static int First(int row)=>row==0?2:row<4?4*row:row<=17?FirstEconomy+6*(row-4):94+5*(row-17);
    internal static int RowOf(int index)
    {
        if(index<2||index>=Capacity)return -1;
        if(index<FirstEconomy)return index/4;
        return index<94?4+(index-FirstEconomy)/6:17+(index-94)/5;
    }
    internal static int Columns(int row,int side)=>row==0&&side<0?0:row<4||row>=17&&side<0?2:3;
    static string Bank(int row)=>row==0?"DF":row<4?"CDAF":row>=17?"CDAEF":"CDBEAF";
    internal static string Letter(int index)
    {
        int row=RowOf(index);
        return row<0?"":Bank(row).Substring(index-First(row),1);
    }
    internal static bool Seat(int index,out float x,out float z)
    {
        x=z=0;
        int row=RowOf(index);
        if(row<0)return false;
        char letter=Bank(row)[index-First(row)];
        int side=letter<'D'?-1:1;
        int col=side<0?'C'-letter:letter-'D';
        if(row<4)x=side*(col==0?.69f:1.38f);
        else if(row>=17&&side<0)x=col==0?-.782f:-1.272f;
        else x=side*(.535f+.49f*col);
        z=Row(row);
        return true;
    }
    internal static bool HasTray(int index)
    {
        int row=RowOf(index);
        // No tray across the exit or ahead of the offset port-side pairs.
        if(row<4||row==7||row>=Rows-1)return false;
        return row!=16||Bank(row)[index-First(row)]>='D';
    }
    internal static bool Eye(float x,float y,float z)
    {
        float a=Math.Abs(x);
        if(!(z>=-2.72f&&z<=17.83f&&y>=.32f&&y<=1.45f))return false;
        if(z>=FrontBulkhead+.12f)
            return a<=.95f&&y>=.53f&&y<=1.025f&&(a<=.21f||y>=.94f);
        if(z>16.64f)return a<.30f&&y>=.53f&&y<=1.025f;
        if(z>16.38f&&x<-.30f)return false;
        if(z>=(x<0?15.40f:15.77f)||z<=-1.83f)return a<1.34f&&(a<.58f||y<1.05f);
        return a<=.195f||a<=1.39f&&y<=.93f&&Math.Abs(z-Exit)<.08f;
    }
}
