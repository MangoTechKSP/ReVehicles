// Standard 737-8, not the high-density 8-200. Keep the rendering,
// walkthrough and seat manifest on the same metre-based station table.
internal static class MaxEightSeats
{
    internal const int Rows=28, FirstEconomy=14, Capacity=164;
    internal const float ForwardExit=4.35f, AftExit=3.38f;
    internal const float ForwardLeft=16.03f, ForwardRight=16.39f, RearDoor=-10.82f;
    internal const float FrontPartition=14.90f, RearPartition=-9.92f;
    internal const float FrontGalley=15.22f, RearGalley=-11.52f;
    internal const float FrontBulkhead=16.98f;

    internal static float Row(int row)
    {
        if(row<0 || row>=Rows)throw new System.ArgumentOutOfRangeException(nameof(row));
        if(row<3)return 14.03f-1.08f*row;
        // Two extra-pitch bays. The tray extends farther behind the
        // seat reference than the cushion extends ahead of it.
        const float before=ForwardExit+.54f, between=AftExit+.54f;
        const float after=between-(ForwardExit-AftExit);
        if(row<=10)return 10.75f-(row-3)*((10.75f-before)/7);
        if(row==11)return between;
        return after-(row-12)*((after+9.05f)/15);
    }

    internal static bool Seat(int index,out float x,out float z)
    {
        x=z=0;
        if(index<2 || index>=Capacity)return false;
        bool first=index<FirstEconomy;
        int n=index-(first?2:FirstEconomy), cols=first?2:3;
        int col=n/2%cols;
        x=(n%2==0?-1:1)*(first ? .69f+.69f*col : .535f+.49f*col);
        z=Row((first?0:3)+n/(2*cols));
        return true;
    }
}
