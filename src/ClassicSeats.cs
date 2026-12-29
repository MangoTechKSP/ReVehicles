using System;

// Airbus AC A321 2-4-1 Fig 006. The drawing has the nose down, so the
// D2 attendant occupies passenger position D on the starboard bank.
// Indices 0 and 1 are the pilots. Passenger rows below are zero-based.
internal static class ClassicSeats
{
    internal const int Capacity=187, Rows=33, FirstEconomy=18;
    internal const float FrontDoor=16.04f, ForwardExit=7.22f, AftExit=-3.73f, RearDoor=-15.52f;
    internal const float FirstPitch=.9144f, EconomyPitch=.8128f;
    internal const float FrontPartition=15.24f, RearPartition=-14.825f, Divider=11.339f;
    internal const float FrontGalley=16.773f, RearGalley=-16.27f, RearLav=-13.48f;
    internal static float Row(int row)
    {
        if(row<0||row>=Rows)throw new ArgumentOutOfRangeException(nameof(row));
        if(row<4)return 14.59f-row*FirstPitch;
        if(row<8)return 8.17f+(7-row)*EconomyPitch;
        if(row<=21)return 6.705f-(row-8)*EconomyPitch;
        return -4.857f-(row-22)*EconomyPitch;
    }
    internal static int First(int row)=>row<4?2+row*4:
        FirstEconomy+6*(row-4)-(row>8?1:0)-(row>21?2:0)-(row>22?2:0);
    internal static int RowOf(int index)
    {
        if(index<2||index>=Capacity)return -1;
        if(index<FirstEconomy)return (index-2)/4;
        int extra=(index>=First(9)?1:0)+(index>=First(22)?2:0)+(index>=First(23)?2:0);
        return 4+(index-FirstEconomy+extra)/6;
    }
    internal static int Columns(int row,int side)=>row<4||row==21||row==22||row==8&&side>0?2:3;
    static string Bank(int row)=>row<4?"CDAF":row==8?"CBEAF":row==21||row==22?"CDBE":"CDBEAF";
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
        char seat=Bank(row)[index-First(row)];
        int side=seat<'D'?-1:1;
        int col=side<0?'C'-seat:seat-'D';
        x=side*(row<4?col==0?.709f:1.431f:.554f+.5f*col);
        z=Row(row);
        return true;
    }
    // A tray is indexed by the seat carrying it. Only a matching place
    // in the following row can receive one. The cross-aisles stay clear.
    internal static bool HasTray(int index)
    {
        int row=RowOf(index);
        if(row<4||row==7||row==21||row>=Rows-1)return false;
        return Bank(row+1).IndexOf(Bank(row)[index-First(row)])>=0;
    }
    internal static bool Eye(float x,float y,float z)
    {
        if(!(z>=-15.99f&&z<=18.97f&&y>=.07f&&y<=1.45f))return false;
        if(z>16.52f)return JetModel.CeoEye(x,y,z);
        if(y<.32f)return false;
        float a=Math.Abs(x);
        if(a<=.202f)return true;
        if(a>=.58f&&y>=1.05f)return false;
        if(z>=15.32f||z<=-15.075f||(z>=7.08f&&z<=7.68f))return a<1.44f;
        // Two pairs of two-seat banks beside D3 leave the outboard
        // passage open. Keep the right-hand foldaway crew seat clear.
        if(a>=1.58f)return false;
        if(z>=-4.51f&&z<=-4.31f)return true;
        return a>1.36f&&z>=-4.51f&&z<=(x>0?-3.725f:-3.39f);
    }
}
