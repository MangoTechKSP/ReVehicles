using System;

// Four-class 74H cabin based on Lufthansa's 364-seat seat map.
// Measurements within each room are fitted. All stations are from the radome.
internal static class IntercontinentalSeats
{
    internal const int Capacity=366, BusinessStart=10, PlusStart=58, EconomyStart=90, UpperStart=334;
    const float Nose=JumboSeats.Nose;
    struct Place
    {
        internal string Label;
        internal int Row;
        internal float X,Z;
    }
    static readonly Place[] places=new Place[Capacity];

    static IntercontinentalSeats()
    {
        int index=2;
        void Add(int row,string letters,float station,int layout)
        {
            foreach(char c in letters){
                bool port=c<='E';
                float sign=port?-1:1;
                float x;
                switch(layout){
                    case 0:
                        x=c=='D'||c=='G'?.43f:row==1?.99f:row==2?1.49f:1.94f;
                        break;
                    case 1:
                        x=c=='A'||c=='K'?2.55f:c=='C'||c=='H'?1.904f:.342f;
                        break;
                    case 2:
                        x=c=='A'||c=='K'?2.54f:c=='C'||c=='H'?1.94f:
                            c=='D'||c=='G'?.858f:.286f;
                        break;
                    case 3:
                        x=c=='A'||c=='K'?2.747f:c=='B'||c=='J'?2.248f:
                            c=='C'||c=='H'?1.749f:c=='D'||c=='G'?.747f:.249f;
                        break;
                    default:
                        x=c=='A'||c=='K'?1.205f:.585f;
                        break;
                }
                places[index++]=new Place{Label=row.ToString(System.Globalization.CultureInfo.InvariantCulture)+c,
                    Row=row,X=sign*x,Z=Nose-station};
            }
        }

        Add(1,"AK",3.48f,0);
        Add(2,"ADGK",5.25f,0);
        Add(3,"AK",7.21f,0);
        for(int r=4;r<=9;r++)Add(r,"ACDGHK",11.83f+(r-4)*1.59f,1);
        Add(10,"ACDGHK",25.08f,1);
        Add(11,"ACDGHK",26.68f,1);
        for(int r=22;r<=25;r++)Add(r,"ACDEFGHK",35.97f+(r-22)*.9652f,2);
        Add(16,"ABCHJK",29.22f,3);
        for(int r=18;r<=20;r++)Add(r,"ABCDEFGHJK",30.03f+(r-18)*.7874f,3);
        for(int r=27;r<=33;r++)Add(r,r>=32?"ABCHJK":"ABCDEFGHJK",40.71f+(r-27)*.7874f,3);
        for(int r=34;r<=49;r++){
            string columns=r<=43?"ABCDEFGHJK":r<=48?"BCDEFGHJ":"CDEFGH";
            Add(r,columns,47.13f+(r-34)*.7874f,3);
        }
        for(int r=81;r<=88;r++){
            float station=r<=83?11.34f+(r-81)*1.60f:17.08f+(r-84)*1.60f;
            Add(r,"ACHK",station,4);
        }
        if(index!=Capacity)throw new InvalidOperationException("747-8 seating plan");
    }

    internal static bool Seat(int index,out float x,out float z)
    {
        x=z=0;
        if(index<2||index>=Capacity)return false;
        x=places[index].X;z=places[index].Z;
        return true;
    }

    internal static string Label(int index)=>index>=2&&index<Capacity?places[index].Label:"";
    internal static int Row(int index)=>index>=2&&index<Capacity?places[index].Row:0;
    internal static float Floor(int index)=>index<2||index>=UpperStart?JumboSeats.Upper:JumboSeats.Main;

    internal static float Aisle(int index)
    {
        if(index<2||index>=UpperStart)return 0;
        Place place=places[index];
        float reference=Intercontinental.ReferenceStation(Nose-place.Z);
        if(index<BusinessStart) return Math.Sign(place.X)*JumboSeats.FirstPath(reference);
        return Math.Sign(place.X)*(reference<11.9f?1.24f:reference<31.09f?1.45f:
            reference<35.21f?1.35f:1.28f);
    }

    internal static float ReferenceZ(float z)=>Nose-Intercontinental.ReferenceStation(Nose-z);
    internal static float WorldZ(float z)=>Nose-Intercontinental.Station(Nose-z);
}
