using System;

// 767-224ER with the 396,000 lb ramp weight and the plain 47.57 m wing.
// Keep the wing datum common with the -300ER. Each fuselage plug length
// comes from the ACAP overall length and nose-to-main wheelbase.
internal static class Boeing767Short
{
    internal const float Length=48.51f,Span=Boeing767.WingSpan;
    internal const float ForePlug=3.07f,AftPlug=Boeing767.Length-Length-ForePlug,Datum=Boeing767.Datum-ForePlug;
    internal const float Dry=82.376f,Ramp=179.622f,Takeoff=179.169f,Landing=136.077f,ZeroFuel=117.934f;
    internal const double FuelUnits=73378d/5d;
    internal const float NoseZ=Datum-Boeing767.NoseStation,MainZ=Boeing767.MainZ;
    internal const float Center=Boeing767.NoseShare*NoseZ+(1-Boeing767.NoseShare)*MainZ;
    internal const float EngineRating=57280*.00444822161526f;
    internal const float DeckWall=Boeing767Seats.DeckWall-ForePlug,PilotZ=Boeing767Seats.PilotZ-ForePlug,AftWall=38.56f;
    internal static readonly string[] Doors={"1L","2L","1R","2R","OWL","OWR"};

    // The removed plugs lie wholly within the constant pressure barrel.
    // Add the length back when sampling its reference cross section.
    const float ForeCut=13.5f,AftCut=31.83f;
    internal static float Reference(float d)=>d<ForeCut?d:d<AftCut-ForePlug?d+ForePlug:d+ForePlug+AftPlug;
    internal static float FromReference(float d)=>d-Math.Min(ForePlug,Math.Max(0,d-ForeCut))-
        Math.Min(AftPlug,Math.Max(0,d-AftCut));
    internal static float Z(float station)=>Datum-station;
    internal static float Station(float z)=>Datum-z;
    internal static float Entry(int index)=>index<4?index%2==0?5.70f:36.12f:19.71f;
    internal static int Side(int index)=>index==0||index==1||index==4?-1:1;
    internal static float DoorHeight(int index)=>index<4?(Side(index)<0?1.88f:1.83f):.914f;

    internal const int Capacity=176,FirstEconomy=27;
    struct Position
    {
        internal float X,Z;
        internal string Name;
    }
    static readonly Position[] seats=new Position[Capacity];

    static Boeing767Short()
    {
        int next=2;
        void Row(int number,string letters,float station,bool first=false)
        {
            foreach(char letter in letters){
                float x;
                switch(letter){
                    case 'A':x=first?-1.97f:-1.976f;break;
                    case 'B':x=first?-1.407f:-1.487f;break;
                    case 'D':x=first?0:-.486f;break;
                    case 'E':x=0;break;
                    case 'F':x=.486f;break;
                    case 'K':x=first?1.407f:1.487f;break;
                    default:x=first?1.97f:1.976f;break;
                }
                seats[next++]=new Position{X=x,Z=Z(station),Name=number.ToString(System.Globalization.CultureInfo.InvariantCulture)+letter};
            }
        }
        for(int r=1;r<=5;r++)Row(r,"ABDKL",7.01f+(r-1)*1.397f,true);
        for(int r=16;r<=18;r++)Row(r,"ABDEFKL",14.40f+(r-16)*.8128f);
        Row(19,"ABKL",19.68f);
        for(int r=20;r<=36;r++)Row(r,"ABDEFKL",20.82f+(r-20)*.8128f);
        Row(37,"DEFKL",34.638f);
        if(next!=Capacity)throw new InvalidOperationException("767-200ER 174-seat manifest");
    }

    internal static bool Seat(int i,out float x,out float z)
    {
        x=z=0;
        if(i<2||i>=Capacity)return false;
        x=seats[i].X;z=seats[i].Z;return true;
    }
    internal static string Label(int i)=>i>=2&&i<Capacity?seats[i].Name:"";
    internal static float Aisle(int i)=>seats[i].X<0?-.963f:.963f;
    internal static bool Clear(float x,float y,float z)
    {
        float a=Math.Abs(x),d=Station(z);
        if(d<2.41f||d>AftWall||y<.23f||y>1.51f)return false;
        if(z>DeckWall-.31f)return a<.225f&&y<1.30f;
        if(d<6.32f||d>35.11f&&d<36.71f)return a<1.99f&&y<1.43f;
        if(d>13.39f&&d<14.02f||d>37.66f&&d<37.78f)return a<1.12f&&y<1.44f;
        if(d>19.16f&&d<19.53f)return a>.72f&&a<2.10f;
        if(d>=37.78f)return a>.875f&&a<1.16f&&y<1.38f;
        return Math.Abs(a-.963f)<.226f;
    }
}
