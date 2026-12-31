using System;

// Coordinates are in the pressure vessel, before the Airbus deck translation.
// One state per aircraft. This inner door never participates in boarding,
// pressurisation, engine or gear interlocks and starts shut on vessel load.
internal sealed class DeckPassage
{
    internal const float Half=.316f, Width=2*Half;
    internal readonly float Wall, Floor, Header, Direction, Station;
    readonly bool wideDeck;
    internal bool Requested { get; private set; }
    internal float Travel { get; private set; }
    internal bool Waiting { get; private set; }
    internal float Angle=>Direction*89*Travel*Travel*(3-2*Travel);
    internal float Mid=>(Header+Floor)*.5f;
    internal float StandZ=>Floor>2?27.85f:Wall+(Direction>0?.695f:.156f);

    internal DeckPassage(Airliner type)
    {
        if(JetModel.IsJumbo(type)){
            Wall=26.335f;Floor=2.26f;Header=4.14f;Direction=1;Station=Wall+.006f;
            return;
        }
        if(type==Airliner.Concorde){
            wideDeck=true;
            Wall=ConcordeSystems.Bulkhead;Floor=ConcordeSystems.Floor(Wall);Header=Floor+1.903f;
            Direction=1;Station=Wall+.006f;
            return;
        }
        if(type==Airliner.A388){
            wideDeck=true;
            Wall=Airbus380.Bulkhead;Floor=Airbus380.PilotFloor;Header=Floor+1.908f;
            Direction=1;Station=Wall+.006f;
            return;
        }
        if(type==Airliner.A333){
            wideDeck=true;
            Wall=Airbus333Seats.DeckWall;Floor=Airbus333.Floor(Wall);Header=Floor+1.932f;
            Direction=-1;Station=Wall-.026f;
            return;
        }
        if(JetModel.Is787(type)){
            wideDeck=true;
            Wall=Boeing789Seats.DeckWall;Floor=Boeing789.Floor;Header=1.684f;Direction=-1;Station=Wall-.026f;
            return;
        }
        if(JetModel.Is777(type)){
            wideDeck=true;
            Wall=type==Airliner.B772?Boeing772.DeckWall:Boeing777Seats.DeckWall;Floor=Boeing777.Floor;Header=1.467f;Direction=-1;Station=Wall-.026f;
            return;
        }
        if(JetModel.Is767(type)){
            wideDeck=true;
            Wall=type==Airliner.B762?Boeing767Short.DeckWall:Boeing767Seats.DeckWall;Floor=Boeing767.Floor;Header=1.46f;Direction=-1;Station=Wall-.026f;
            return;
        }
        if(JetModel.Is757(type)){
            Wall=type==Airliner.B753?Boeing757Long.DeckWall:Boeing757Seats.DeckWall;Floor=Boeing757.Floor;Header=1.418f;Direction=-1;Station=Wall-.026f;
            return;
        }
        bool bus=JetModel.IsAirbus(type);
        bool tight=JetModel.ShortBoeing(type)||type==Airliner.B739;
        Wall=bus?17.437f:tight?17.014f:16.244f;
        Floor=bus?-.824f:-.484f;
        Header=bus?1.076f:1.396f;
        // Short 737 deck backs meet the bulkhead. Swing into the galley
        // instead. The Airbus leaf must open away from the sloped ramp.
        Direction=tight?-1:1;
        Station=Wall+(tight?-.026f:.006f);
    }

    // Blend the eye height into the low forward vestibule without
    // trapping a viewer who previously crouched or stood tall in the aisle.
    internal float Height(float y,float from,float to)
    {
        if(Floor>2)return y;
        bool airbus=Floor<-.6f;
        float limit=wideDeck||Wall>23?Wall-.24f:airbus?16.52f:Direction<0?16.56f:15.5f;
        float level=airbus?JetModel.WalkHeight(y,from,to):y;
        if(to<=from){
            // Crouching on the ramp must not leave the camera below
            // the minimum passenger-cabin eye height on the return trip.
            if(airbus&&from>limit&&to<limit+.15f)
                return Math.Max(level,.325f-.4f*Math.Max(0,to-limit));
            return level;
        }
        if(to<limit-1)return level;
        float ramp=airbus?.34f*Math.Max(0,Math.Min(1,(to-16.52f)/.843f)):0;
        float remaining=Math.Max(0,limit-to);
        return Math.Max(.645f-ramp-.5f*remaining,Math.Min(1.01f-ramp+.5f*remaining,level));
    }

    internal void Toggle(){Requested=!Requested;Waiting=false;}

    // The camera has a 25 mm near plane. Include its furthest corner,
    // the lip of the recessed pull and a little clearance at the hinge.
    bool Touch(float x,float z,float travel)
    {
        double a=Direction*89*travel*travel*(3-2*travel)*(Math.PI/180);
        double c=Math.Cos(a),s=Math.Sin(a);
        double dx=x-Half,dz=z-Station;
        double along=dx*c-dz*s,perp=dx*s+dz*c;
        double tip=Math.Max(0,Math.Max(along,-Width-along));
        return tip*tip+perp*perp<.093*.093;
    }

    internal bool Admits(float x,float y,float z)
    {
        if(Floor>2&&y<2.26f)return true;
        if(Math.Abs(z-Wall)<.104f&&(Math.Abs(x)>.248f||y>Header-.075f||y<Floor+.075f))return false;
        if(Math.Abs(z-Station)>Width+.1f||Math.Abs(x)>Half+.1f)return true;
        return !Touch(x,z,Travel);
    }

    internal bool Step(float seconds,bool occupied,float x,float z)
    {
        float end=Requested?1:0;
        Waiting=false;
        if(end==Travel||seconds<=0)return false;
        float start=Travel;
        // Even at very low frame rates the free edge advances by at most
        // 24 mm per test. Do not jump through a viewer during a reversal.
        float amount=Math.Min(1,seconds/.78f);
        while(amount>0&&Travel!=end){
            float step=Math.Min(.016f,amount);
            float next=Requested?Math.Min(end,Travel+step):Math.Max(end,Travel-step);
            if(occupied&&Touch(x,z,next)){Waiting=true;break;}
            Travel=next;
            amount-=step;
        }
        return start!=Travel;
    }
}
