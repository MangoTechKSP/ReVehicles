using System;

// British Airways high-J 747-400. D is the longitudinal station from the nose,
// increasing aft. The two pilot positions are owned by the flight deck.
internal static class JumboSeats
{
    internal const int Capacity=301, ClubStart=16, PlusStart=66, EconomyStart=96, UpperStart=281;
    internal const float Nose=35.335f, Main=-.48f, Upper=2.26f, StairX=-.78f,
        StairStart=19.55f, StairEnd=22.12f, StairHalf=.39f;
    struct Place
    {
        internal int row;
        internal char letter;
        internal float x,d,yaw,aisle;
        internal string label;
    }
    static readonly Place[] places=new Place[Capacity];

    static JumboSeats()
    {
        int i=2;
        void Add(int r,string columns,float d)
        {
            foreach(char c in columns){
                bool port=c<='E';
                float side=port?-1:1;
                float station=d,yaw=0,x,aisle;
                if(r<6){
                    bool centre=c=='E'||c=='F';
                    x=centre?.39f:r==1?.97f:r==2?1.33f:r==3?1.66f:r==4?1.89f:2.035f;
                    yaw=centre?0:-side*(r==1?15:r==2?12:r==3?10:7);
                    aisle=FirstPath(d);
                }else if(r<28||r>=60){
                    bool window=c=='A'||c=='K', middle=c=='E'||c=='F';
                    bool reversed=window||middle;
                    if(r>=60){x=window?1.195f:.585f;aisle=0;}
                    else{
                        x=window?2.62f:c=='B'||c=='J'?2.005f:middle?.296f:.888f;
                        aisle=1.45f;
                    }
                    station+=reversed?-.326f:.326f;
                    yaw=reversed?180:0;
                }else if(r<=31){
                    x=c=='A'||c=='K'?2.55f:c=='B'||c=='J'?1.952f:c=='E'||c=='F'?.28f:.84f;
                    aisle=1.35f;
                }else{
                    bool right=c=='H'||c=='J'||c=='K';
                    x=c=='A'||c=='K'?2.775f:c=='B'||c=='J'?2.282f:
                        c=='C'||c=='H'?1.789f:c=='E'||c=='F'?.2465f:.7395f;
                    // The aft starboard bank starts half a pitch before the
                    // rest of row 40 and then carries one more triple (39HJK).
                    if(right&&r>=40)station+=.394f;
                    // At the taper the pairs move slightly outboard. In
                    // particular 51J is offset from the backrest of 50J.
                    if(r>=51&&(right||c=='B'||c=='C'))x+=right?.101f:.067f;
                    aisle=1.28f;
                }
                places[i++]=new Place{row=r,letter=c,x=x*side,d=station,yaw=yaw,
                    aisle=side*aisle,label=r.ToString(System.Globalization.CultureInfo.InvariantCulture)+c};
            }
        }
        for(int r=1;r<=5;r++)Add(r,r<4?"AK":"AEFK",3.50f+(r-1)*1.26f);
        Add(12,"JK",12.02f);
        for(int r=13;r<=14;r++){
            Add(r,"ABDEFG",13.06f+(r-13)*1.78f);
            Add(r,"JK",13.78f+(r-13)*1.76f);
        }
        for(int r=17;r<=20;r++)Add(r,"ABDEFGJK",23.58f+(r-17)*1.77f);
        for(int r=28;r<=31;r++)Add(r,r==28?"BDEFGJ":"ABDEFGJK",31.85f+(r-28)*.9652f);
        for(int r=33;r<=36;r++)Add(r,"ABCDEFGHJK",35.67f+(r-33)*.7874f);
        Add(39,"HJK",42.01f);
        for(int r=40;r<=55;r++)Add(r,r<=50?"ABCDEFGHJK":r<=53?"BCDEFGHJ":"DEFG",42.4034f+(r-40)*.7874f);
        for(int r=60;r<=64;r++)Add(r,"ABJK",r<=62?10.99f+(r-60)*1.584f:16.714f+(r-63)*1.584f);
        if(i!=Capacity)throw new InvalidOperationException("747 seating plan");
    }

    internal static bool Seat(int index,out float x,out float z)
    {
        x=z=0;
        if(index<2||index>=Capacity)return false;
        x=places[index].x;z=Nose-places[index].d;return true;
    }
    internal static int Row(int index)=>index>=2&&index<Capacity?places[index].row:0;
    internal static float Floor(int index)=>index<2||index>=UpperStart?Upper:Main;
    internal static float Yaw(int index)=>index>=2&&index<Capacity?places[index].yaw:0;
    internal static string Label(int index)=>index>=2&&index<Capacity?places[index].label:"";
    internal static float Aisle(int index)=>index>=2&&index<Capacity?places[index].aisle:0;
    internal static float FirstPath(float d)=>Math.Min(1.24f,Math.Max(0,(d-3.4f)*.395f));
    static float Grade(float d)=>Math.Max(0,Math.Min(1,(d-StairStart)/(StairEnd-StairStart)))*(Upper-Main);
    // The upper crown drops towards both sides. Blend into the signed
    // exit header and the cockpit vestibule before reaching either lintel.
    static float UpperLimit(float x,float d)
    {
        float roof=Math.Min(4.208f,4.243f-.26f*x*x);
        float vestibule=4.03f+.46f*Math.Max(0,d-9.17f);
        float exit=3.985f+.49f*Math.Max(0,Math.Abs(d-15.45f)-.49f);
        return Math.Min(roof,Math.Min(vestibule,exit));
    }

    internal static float WalkHeight(float x,float y,float fromZ,float toZ)
    {
        float from=Nose-fromZ,to=Nose-toZ;
        float cap=UpperLimit(x,to);
        if(Math.Abs(x-StairX)>=.312f||Math.Max(from,to)<StairStart||Math.Min(from,to)>StairEnd)
            return Math.Min(y,cap);
        // Don't carry a walker off the upper forward landing onto the ramp.
        float old=Grade(from);
        if(y-old<.2599f||y-old>1.4701f)return Math.Min(y,cap);
        float level=Math.Min(1.47f,Math.Max(.26f,y-old));
        return Math.Min(level+Grade(to),cap);
    }

    internal static bool Eye(float x,float y,float z)
    {
        float d=Nose-z,a=Math.Abs(x);
        if(d>=StairStart&&d<=StairEnd&&Math.Abs(x-StairX)<.312f)
            return y-Grade(d)>=.2599f&&y-Grade(d)<=1.4701f&&y<=UpperLimit(x,d);
        if(y>2.3f){
            if(y<2.9999f||y>UpperLimit(x,d)||d<7.154f||d>25.41f)return false;
            if(d<9.15f)return a<=.24f;
            if(d<10.25f)return a<=.34f;
            if(Math.Abs(d-15.45f)<.49f)return a<=1.51f;
            if(d<19.1f)return a<=.205f;
            if(d<StairEnd)return x>=-.268f&&x<=.44f;
            if(d<22.96f)return x>=-1.30f&&x<=.44f;
            return a<=.425f;
        }
        if(y<.2599f||y>1.47f||d<2.42f||d>57.96f)return false;
        if(a>2.30f&&y>Math.Max(1.27f,1.47f-(a-2.30f)))return false;
        if(Math.Abs(d-9.5f)<.47f)return a<=2.47f;
        if(Math.Abs(d-18.80f)<.48f||Math.Abs(d-30.61f)<.47f||
            Math.Abs(d-40.74f)<.47f)return a<=2.89f;
        if(Math.Abs(d-55.14f)<.47f)return a<=2.56f;
        if(d<9.03f){
            if(d<6.22f)return a<=FirstPath(d)+.245f;
            return a>=.908f&&a<=FirstPath(d)+.164f;
        }
        if(d<12.10f)return a>=1.09f&&a<=1.565f;
        if(d<19.55f&&d>=19.27f&&x<0)return a>=.473f&&a<=1.58f;
        if(d>=19.55f&&d<22.72f)return a>=1.295f&&a<=1.61f;
        if(d<31.09f)return a>=1.282f&&a<=1.595f;
        if(d<35.21f)return a>=1.221f&&a<=1.555f;
        if(d<55.66f)return a>=1.093f&&a<=1.433f;
        return a>=1.14f&&a<=(d<56.90f?1.645f:1.47f);
    }
}
