using UnityEngine;

// Work in aircraft coordinates. No world-space subtraction at altitude, no
// dependence on the render texture resolution or the stock external camera.
internal static class FlightDeckPointer
{
    internal static Ray LocalRay(Vector3 eye,Quaternion attitude,float fov,Rect viewport,Vector2 pixel)
    {
        float focal=.5f*viewport.height/Mathf.Tan(.5f*fov*Mathf.Deg2Rad);
        var direction=new Vector3(pixel.x-viewport.center.x,viewport.center.y-pixel.y,focal);
        return new Ray(eye,attitude*direction.normalized);
    }
    internal static bool Project(Vector3 eye,Quaternion inverse,float focal,Vector2 mid,Vector3 point,out Vector2 pixel)
    {
        Vector3 v=inverse*(point-eye);
        pixel=Vector2.zero;
        if(v.z<=.025f||v.sqrMagnitude>2.45f*2.45f)return false;
        pixel=mid+new Vector2(v.x,-v.y)*(focal/v.z);
        return true;
    }
    internal static bool OnDeck(Jet jet,Vector3 eye)=>
        (!jet.jumbo||eye.y>2.26f)&&eye.z>jet.passage.Wall;
    internal static int Pick(Jet jet,Ray ray,ref float limit)
    {
        // Clicks always see the current transforms, even between repaints.
        jet.pointerTargets.Read(jet);
        return jet.pointerTargets.Pick(ray,ref limit);
    }

    // Snapshot the moving control volumes once per set of visibility rays.
    // Only the handful of intersected boxes need a second pass for ties.
    internal sealed class Targets
    {
        internal struct Target
        {
            internal Bounds box;
            internal int index;
        }
        struct Hit
        {
            internal int index;
            internal float depth;
            internal Vector3 center;
        }
        internal Target[] controls=System.Array.Empty<Target>();
        Hit[] hits=System.Array.Empty<Hit>();
        internal int Count { get; private set; }

        internal void Read(Jet jet)
        {
            int n=jet.switches.Count;
            if(controls.Length<n){controls=new Target[n];hits=new Hit[n];}
            Count=0;
            for(int i=0;i<n;i++){
                var sw=jet.switches[i];
                if(jet.a388&&!jet.Exposed388(sw))continue;
                controls[Count++]=new Target{index=i,box=new Bounds(sw.Center,sw.half*2)};
            }
        }
        internal int Pick(Ray ray,ref float limit)
        {
            float front=limit;
            int count=0;
            for(int i=0;i<Count;i++){
                var t=controls[i];
                if(!t.box.IntersectRay(ray,out float d)||d<0||d>=limit||d>front+.105f)continue;
                if(d<front)front=d;
                hits[count++]=new Hit{index=t.index,depth=d,center=t.box.center};
            }
            int result=-1;
            float score=float.PositiveInfinity,hit=limit;
            for(int i=0;i<count;i++){
                var t=hits[i];
                if(t.depth>front+.105f)continue;
                Vector3 v=t.center-ray.origin;
                float z=Vector3.Dot(v,ray.direction);
                if(z<=0)continue;
                float error=Vector3.Cross(v,ray.direction).sqrMagnitude/(z*z);
                if(error>score||(error==score&&t.depth>=hit))continue;
                score=error;hit=t.depth;result=t.index;
            }
            limit=hit;
            return result;
        }
    }
}

internal sealed partial class Jet
{
    internal readonly FlightDeckPointer.Targets pointerTargets=new FlightDeckPointer.Targets();
}

// Studio and the flight controller use the same eye point and default sight line.
internal static class DeckStation
{
    internal static float Heading(Airliner type,int seat)=>seat<0?180:
        type==Airliner.Concorde?(seat==2?90:0):JetModel.Is787(type)?0:JetModel.Is737(type)?(seat==0?7:-7):seat==0?5:-5;
    internal static float Pitch(Airliner type,int seat)=>seat<0?0:
        type==Airliner.Concorde?(seat==2?9:7):JetModel.Is787(type)?12:JetModel.Is737(type)?22:13;
    internal static float Field(Airliner type,int seat)=>seat<0?66:JetModel.Is787(type)?76:
        JetModel.Is737(type)?(Screen.width<Screen.height*1.5f?92:87):79;

    internal static Vector3 Eye(Airliner aircraft,int seat)
    {
        bool jumbo=JetModel.IsJumbo(aircraft),intercontinental=aircraft==Airliner.B748;
        bool concorde=aircraft==Airliner.Concorde,a380=aircraft==Airliner.A388;
        bool wideAirbus=aircraft==Airliner.A333,airbus=JetModel.IsAirbus(aircraft);
        bool dreamliner=JetModel.Is787(aircraft),b777=JetModel.Is777(aircraft);
        bool b767=JetModel.Is767(aircraft),short767=aircraft==Airliner.B762,short777=aircraft==Airliner.B772;
        Vector3 eye;
        if(jumbo)eye=seat<0?new Vector3(-1.45f,JumboSeats.Main+1.39f,JumboSeats.Nose-(intercontinental?Intercontinental.Door(1):18.8f)):
            new Vector3(seat==0?-.585f:.585f,3.42f,29.295f);
        else if(concorde){
            float z=seat<0?ConcordeSystems.Z(11.53f):seat==2?ConcordeSystems.Engineer:ConcordeSystems.Pilot;
            eye=new Vector3(seat<0?0:seat==0?-.674f:seat==1?.674f:.57f,ConcordeSystems.Floor(z)+(seat<0?1.37f:seat==2?1.213f:1.414f),z);
        }
        else if(a380)eye=seat<0?new Vector3(-A388Seats.LowerAisle,Airbus380.MainFloor+1.39f,Airbus380.Z(8.11f)):
            new Vector3(seat==0?-.824f:.824f,Airbus380.PilotFloor+1.471f,Airbus380.Z(4.58f));
        else if(wideAirbus){
            float z=seat<0?Airbus333.Z(5.93f):Airbus333Seats.PilotZ;
            eye=new Vector3(seat<0?-Airbus333Seats.Aisle:seat==0?-.727f:.727f,Airbus333.Floor(z)+(seat<0?1.45f:1.59f),z);
        }else if(dreamliner)eye=seat<0?new Vector3(-Boeing789Seats.Aisle,1.159f,Boeing789.Z(6.30f)):
            Jet.Eye789(seat==0?-1:1);
        else if(b777)eye=seat<0?new Vector3(-Boeing777Seats.AisleX,.94f,short777?Boeing772.Z(6.75f):Boeing777.Z(6.74f)):
            new Vector3(seat==0?-.704f:.704f,1.033f,short777?Boeing772.PilotZ:Boeing777Seats.PilotZ);
        else if(b767)eye=seat<0?new Vector3(-.963f,.94f,short767?Boeing767Short.Z(5.70f):Boeing767.Z(5.70f)):
            new Vector3(seat==0?-.618f:.618f,.94f,short767?Boeing767Short.PilotZ:Boeing767Seats.PilotZ);
        else if(JetModel.Is757(aircraft)){
            float shift=aircraft==Airliner.B753?Boeing757Long.NoseShift:0;
            eye=seat<0?new Vector3(0,.93f,Boeing757.Z(5.05f)+shift):
                new Vector3(seat==0?-.535f:.535f,.914f,Boeing757Seats.PilotZ+shift);
        }
        else eye = seat < 0 ? new Vector3(0, 1, 13) : airbus ? new Vector3(seat==0?-.53f:.53f,.45f,18.65f) : new Vector3(seat == 0 ? -.52f : .52f, .817f, 17.339f);
        return eye;
    }
}
