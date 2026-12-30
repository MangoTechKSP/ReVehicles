using System;

// Iberia 32Q, 14 individual inward-facing suites and 168 economy seats.
// Stations are a reconstruction from the published cabin plan, not a LOPA.
internal static class XlrSeats
{
    internal const int Capacity=184, Rows=35, FirstEconomy=16, BusinessRows=7;
    internal const float FrontDoor=16.02f, RearDoor=-15.41f, ThirdDoor=-5.76f;
    internal const float ForwardExit=2.36f, AftExit=1.52f;
    internal const float FrontPartition=15.225f, RearPartition=-14.765f, Divider=8.065f;
    internal const float FrontGalley=16.773f, RearGalley=-16.18f, RearLav=-13.79f;
    internal const float BusinessPitch=.902f, SeatPitch=.762f, SuiteAngle=43f;
    internal static int RowOf(int index)=>index<2||index>=Capacity?-1:
        index<FirstEconomy?(index-2)/2:BusinessRows+(index-FirstEconomy)/6;
    internal static int First(int row)=>row<BusinessRows?2+2*row:FirstEconomy+(row-BusinessRows)*6;
    internal static int Columns(int row)=>row<BusinessRows?1:3;
    internal static int Number(int index){
        int r=RowOf(index);
        return r<0?0:r<BusinessRows?r+1:r+14;
    }
    internal static string Letter(int index){
        int row=RowOf(index);
        return row<0?"":(row<BusinessRows?"AF":"CDBEAF").Substring(index-First(row),1);
    }
    internal static float Yaw(int index)=>index>=2&&index<FirstEconomy?
        ((index&1)==0?SuiteAngle:-SuiteAngle):0;
    internal static float Row(int row)
    {
        if(row<0||row>=Rows)throw new ArgumentOutOfRangeException(nameof(row));
        if(row<BusinessRows)return 14.145f-BusinessPitch*row;
        if(row<=13)return ForwardExit+.50f+(13-row)*SeatPitch;
        if(row==14)return AftExit+.50f;
        return AftExit-.34f-(row-15)*SeatPitch;
    }
    internal static bool Seat(int index,out float x,out float z)
    {
        x=z=0;
        int r=RowOf(index);
        if(r<0)return false;
        x=((index&1)==0?-1:1)*(r<BusinessRows?1.228f:.554f+.5f*((index-First(r))/2));
        z=Row(r);
        return true;
    }
    // Indexed by the supporting seat. Users in 21, 28 and 29 have
    // armrest tables. There is no seatback table in either escape route.
    internal static bool HasTray(int index)
    {
        int row=RowOf(index);
        return row>=BusinessRows&&row!=13&&row!=14&&row<Rows-1;
    }
    internal static bool Eye(float x,float y,float z)
    {
        if(!(z>=-15.94f&&z<=18.97f&&y>=.07f&&y<=1.45f))return false;
        if(z>16.52f)return JetModel.CeoEye(x,y,z);
        if(y<.32f)return false;
        float a=Math.Abs(x);
        if(a<.202f)return true;
        if(a>=1.44f||a>=.58f&&y>=1.05f)return false;
        if(z>=15.52f||z<=-15.075f)return true;
        if(a>.69f&&y>1.006f)return false;
        return z>=ForwardExit-.04f&&z<=ForwardExit+.1f||
               z>=AftExit-.04f&&z<=AftExit+.1f;
    }
}
