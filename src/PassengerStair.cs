using System;

// Body coordinates in metres. One route belongs to one aircraft instance.
// The steps are a camera path. A stock EVA transfer is possible at the foot.
internal sealed class PassengerStair
{
    internal const float Going=.27f;
    internal readonly float DoorZ,Floor,Ground,Top,Sill,Inside,Edge,Foot,Rise;
    internal readonly int Steps;
    internal bool Deployed {get;private set;}

    internal static bool Supported(Airliner type)=>type==Airliner.Concorde||type==Airliner.Max9||JetModel.Is787(type)||JetModel.Is777(type);
    internal static PassengerStair Create(Airliner type)
    {
        switch(type){
            case Airliner.Concorde:
                float z=ConcordeSystems.Z(ConcordeSystems.Exit(0));
                float floor=ConcordeSystems.Floor(z);
                return new PassengerStair(z,floor,floor+.027f,ConcordeSystems.Ground,1.05f,1.294f,2.60f,28);
            case Airliner.Max9:
                return new PassengerStair(15,-.48f,-.48f,-3.20f,1.34f,1.827f,3.16f,15);
            case Airliner.B788:case Airliner.B789:case Airliner.B78X:
                return new PassengerStair(Boeing789.Z(Boeing789.Entry(0)),Boeing789.Floor,
                    Boeing789.Sill(0),type==Airliner.B788?Boeing788.Ground:Boeing789.Ground,
                    2.323f,2.821f,4.238f,24);
            case Airliner.B772:case Airliner.B77W:
                float station=type==Airliner.B772?Boeing772.Z(Boeing772.Entry(0)):Boeing777.Z(Boeing777.Entry(0));
                return new PassengerStair(station,Boeing777.Floor,Boeing777.Sill(0),Boeing777.Ground,
                    2.40f,2.959f,4.48f,27);
            default:return null;
        }
    }
    PassengerStair(float z,float floor,float sill,float ground,float inside,float edge,float top,int steps)
    {
        DoorZ=z;Floor=floor;Sill=sill;Ground=ground;Inside=inside;Edge=edge;Top=top;Steps=steps;
        Foot=top+steps*Going;
        Rise=(sill-ground)/steps;
    }
    internal float StartX=>Inside>2f?-.92f:0;
    internal void Deploy(bool parked,float travel,bool slide)
    {
        Deployed=parked&&!slide&&travel>=.995f;
    }
    internal float Drop(float x)=>Math.Max(0,Math.Min(Steps,(-x-Top)/Going))*Rise;
    internal bool Outside(float x,float z)=>x<=-Inside&&Math.Abs(z-DoorZ)<.55f;
    internal bool InDoor(float x,float z)=>x<.12f-Inside&&Math.Abs(z-DoorZ)<.55f;
    internal bool AtFoot(float x,float z)=>Deployed&&x<=-Foot+.14f&&x>=-Foot-1.55f&&Math.Abs(z-DoorZ)<.54f;
    internal bool Fits(float x,float y,float z)
    {
        if(!Deployed||x> .09f-Inside||x< -Foot-1.55f)return false;
        float dz=Math.Abs(z-DoorZ),height=y-Floor+Drop(x);
        return dz<(x< -Foot?.53f:x< -Edge-.28f?.426f:.283f)&&height>=.82f&&height<=1.53f;
    }
}
