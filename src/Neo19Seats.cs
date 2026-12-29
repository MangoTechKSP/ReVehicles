using System;

// A319-100 / A319neo AC, May 2023, 2-4-1 Fig 002. The drawing defines
// the row count and 28/30 inch pitch options, not production LOPA stations.
internal static class Neo19Seats
{
    internal const int Capacity=158, Rows=26, FirstEconomy=2;
    internal const float FrontDoor=16.02f, RearDoor=-4.75f, ForwardExit=8.23f, AftExit=7.38f;
    internal const float FrontPartition=15.24f, RearPartition=-4.016f;
    internal const float FrontGalley=16.773f, RearGalley=-5.485f;
    internal const float EconomyPitch=.7112f, LongPitch=.762f;

    internal static float Row(int row)
    {
        if(row<0||row>=Rows)throw new ArgumentOutOfRangeException(nameof(row));
        // Nine rows ahead of the hatches, one between and sixteen aft.
        // Three 30-inch intervals at the nose, then 28 inches except for
        // the two wider passages centred on the Type III exits.
        if(row<9)return ForwardExit+.52f+(8-row)*EconomyPitch+
            Math.Max(0,3-row)*(LongPitch-EconomyPitch);
        if(row==9)return AftExit+.52f;
        return AftExit-.30f-(row-10)*EconomyPitch;
    }
    internal static int First(int row)=>FirstEconomy+row*6;
    internal static int Columns(int row,int side)=>3;
    internal static int RowOf(int index)=>index<2||index>=Capacity?-1:(index-2)/6;
    internal static string Letter(int index)=>RowOf(index)<0?"":"CDBEAF".Substring((index-2)%6,1);
    internal static bool Seat(int index,out float x,out float z)
    {
        x=z=0;
        int row=RowOf(index);
        if(row<0)return false;
        int n=index-First(row);
        x=((n&1)==0?-1:1)*(.554f+.5f*(n/2));
        z=Row(row);
        return true;
    }
    internal static bool HasTray(int index)
    {
        int row=RowOf(index);
        return row>=0&&row!=8&&row!=9&&row<Rows-1;
    }
    internal static bool Eye(float x,float y,float z)
    {
        if(!(z>=-5.25f&&z<=18.97f&&y>=.07f&&y<=1.45f))return false;
        if(z>16.52f)return JetModel.CeoEye(x,y,z);
        if(y<.32f)return false;
        float a=Math.Abs(x);
        if(a<.202f)return true;
        if(a>=1.46f||a>=.58f&&y>=1.07f)return false;
        if(z>=15.50f||z<=-4.237f&&z>=-5.13f)return true;
        // Preserve the default one-metre walk eye on both escape paths.
        // Near each low PSU keep the camera clear of the lens and grille.
        if(a>.69f&&y>1.006f)return false;
        float rearMargin=a>.69f&&y>.947f?.004f:.027f;
        return z>=ForwardExit-rearMargin&&z<=ForwardExit+.106f||
               z>=AftExit-rearMargin&&z<=AftExit+.106f;
    }
}
