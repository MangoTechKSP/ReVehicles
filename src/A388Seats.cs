using System;
using System.Globalization;

// British Airways 38A, original 469-passenger configuration. Stations and
// furnishing clearances are measured from the published layout and shell.
internal static class A388Seats
{
    internal enum Service { First,Club,Premium,Economy }
    internal const int Capacity=471,UpperStart=259;
    internal const float LowerAisle=1.33f,UpperAisle=1.301f,FrontStart=8.18f,FrontEnd=11.96f,AftStart=56.12f,AftEnd=53.59f;
    internal struct Place
    {
        internal string Label;
        internal float X,Y,Z,Yaw;
        internal Service Cabin;
        internal bool Upper;
        internal float Aisle=>(Upper?UpperAisle:LowerAisle)*(X<0?-1:1);
    }

    static readonly float[] first={-2.181f,-.462f,.462f,2.181f};
    static readonly float[] clubMain={-2.671f,-1.936f,-.838f,-.286f,.286f,.838f,1.936f,2.671f};
    static readonly float[] upperSeven={-2.379f,-1.814f,-.642f,0,.642f,1.814f,2.379f};
    static readonly float[] upperEight={-2.391f,-1.866f,-.794f,-.267f,.267f,.794f,1.866f,2.391f};
    static readonly float[] lowerTen={-2.812f,-2.296f,-1.780f,-.788f,-.263f,.263f,.788f,1.780f,2.296f,2.812f};
    static readonly Place[] seats=new Place[Capacity];

    static A388Seats()
    {
        int i=2;
        void Row(int number,float station,string arrangement,string occupied,float[] positions,Service cabin)
        {
            bool upper=number>=50;
            foreach(char label in occupied){
                bool rear=cabin==Service.Club&&(label=='A'||label=='E'||label=='K'||!upper&&label=='F');
                float x=positions[arrangement.IndexOf(label)];
                if(upper&&cabin==Service.Economy&&number>=81)x*=1-.041f*(number-80);
                // Bring the whole outboard triple inboard as the lower hull
                // closes. Keep a shared position for chair, screen, eye and crew.
                if(number>=39&&number<=42&&Math.Abs(x)>1.7f){
                    float offset=.080f+.042f*(Math.Abs(x)-1.780f)/.516f;
                    x-=Math.Sign(x)*offset*(number-38)/4;
                }
                // The centre pairs start under the high end of the stair.
                float rowStation=cabin==Service.First&&(label=='E'||label=='F')?11.92f+(number-2)*1.77f:station;
                seats[i++]=new Place{X=x,Y=Airbus380.Floor(upper),Z=Airbus380.Z(rowStation),Yaw=rear?180:0,
                    Upper=upper,Cabin=cabin,Label=number.ToString(CultureInfo.InvariantCulture)+label};
            }
        }
        for(int row=1;row<=4;row++)
            Row(row,8.11f+(row-1)*1.939f,"AEFK",row==1?"AK":"AEFK",first,Service.First);
        for(int row=10;row<=15;row++)
            Row(row,17.89f+(row-10)*1.99f,"ABDEFGJK",row==15?"ABJK":"ABDEFGJK",clubMain,Service.Club);
        for(int row=20;row<=31;row++)
            Row(row,34.02f+(row-20)*.794f,"ABCDEFGHJK",row==24?"ABCEFGHJK":"ABCDEFGHJK",lowerTen,Service.Economy);
        for(int row=35;row<=42;row++)
            Row(row,45.75f+(row-35)*.794f,"ABCDEFGHJK","ABCDEFGHJK",lowerTen,Service.Economy);

        if(i!=UpperStart)throw new InvalidOperationException("Expected 257 A380 main deck seats");
        for(int row=50;row<=59;row++){
            if(row==54||row==55)continue;
            float station=row<=53?13.37f+(row-50)*1.62f:22.09f+(row-56)*1.64f;
            Row(row,station,"ABDEFJK",row==50?"ABJK":"ABDEFJK",upperSeven,Service.Club);
        }
        for(int row=60;row<=68;row++)
            Row(row,29.64f+(row-60)*.9652f,"ABDEFJK",row==60||row==68?"DEF":"ABDEFJK",upperSeven,Service.Premium);
        for(int row=70;row<=83;row++){
            if(row==79)continue;
            float station=row<=78?41.41f+(row-70)*.7874f:50.13f+(row-80)*.7874f;
            Row(row,station,"ABDEFGJK","ABDEFGJK",upperEight,Service.Economy);
        }
        if(i!=Capacity)throw new InvalidOperationException("Expected 212 A380 upper deck seats");
    }

    internal static Place Seat(int i)=>i>=2&&i<Capacity?seats[i]:default(Place);

    internal static float StairX(bool aft,float fraction)
    {
        if(!aft)return 0;
        float t=Math.Max(0,Math.Min(1,fraction));
        return .73f+.58f*(float)Math.Sin(Math.PI*t);
    }
    internal static float StairHalf(bool aft)=>aft?.425f:.587f;

    internal static float StairFraction(bool aft,float station)
    {
        float a=aft?AftStart:FrontStart,b=aft?AftEnd:FrontEnd;
        return (station-a)/(b-a);
    }

    internal static float WalkHeight(float x,float current,float from,float to)
    {
        if(Math.Abs(x)<.362f&&Math.Min(from,to)<=7.71f&&Math.Max(from,to)>=6.36f){
            float Ramp(float d)=>Math.Max(0,Math.Min(1,(d-6.36f)/1.35f));
            return current+(Airbus380.MainFloor-Airbus380.PilotFloor)*(Ramp(to)-Ramp(from));
        }
        foreach(bool aft in new[]{false,true}){
            float f=StairFraction(aft,from),t=StairFraction(aft,to);
            if(Math.Max(f,t)<-.014f||Math.Min(f,t)>1.014f||Math.Abs(x-StairX(aft,t))>StairHalf(aft))continue;
            float height=Airbus380.MainFloor+(Airbus380.UpperFloor-Airbus380.MainFloor)*Math.Max(0,Math.Min(1,f));
            if(Math.Abs(current-height)<1.96f)return current+
                (Airbus380.UpperFloor-Airbus380.MainFloor)*(Math.Max(0,Math.Min(1,t))-Math.Max(0,Math.Min(1,f)));
        }
        return current;
    }

    internal static bool Clear(float x,float y,float z)
    {
        float d=Airbus380.Station(z),a=Math.Abs(x);
        if(d>=3.90f&&d<=6.46f){
            float maxX=d>5.37f?1.29f:.353f;
            float minEye=d>5.37f?.58f:1.14f;
            if(a<maxX&&y>Airbus380.PilotFloor+minEye&&y<Airbus380.PilotFloor+1.92f)return true;
        }
        if(d>=6.36f&&d<=7.71f&&a<.362f){
            float floor388=Airbus380.PilotFloor+(Airbus380.MainFloor-Airbus380.PilotFloor)*((d-6.36f)/1.35f);
            if(y>floor388+.54f&&y<floor388+1.93f)return true;
        }
        foreach(bool aft in new[]{false,true}){
            float t=StairFraction(aft,d);
            if(t<0||t>1||Math.Abs(x-StairX(aft,t))>StairHalf(aft)-.055f)continue;
            float above=y-Airbus380.MainFloor-(Airbus380.UpperFloor-Airbus380.MainFloor)*t;
            if(above>.50f&&above<1.95f)return true;
        }
        bool upper=y>Airbus380.UpperFloor+.45f;
        float floor=Airbus380.Floor(upper);
        if(y<floor+.55f||y>floor+1.97f||d<(upper?11.55f:6.40f)||d>(upper?54.35f:56.31f))return false;
        for(int i=0;i<Airbus380.ExitCount;i++)
            if(upper==Airbus380.Upper(i)&&Math.Abs(d-Airbus380.DoorStation(i))<.59f&&a<(upper?2.81f:3.11f))return true;
        if(upper&&(d<13.09f||d>53.54f)||!upper&&(d<FrontStart||d>53.33f||Math.Abs(d-14.82f)<.55f))
            return a<(upper?2.32f:2.73f);
        return Math.Abs(a-(upper?UpperAisle:LowerAisle))<.225f;
    }
}
