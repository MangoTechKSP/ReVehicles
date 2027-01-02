using UnityEngine;

// The cabin is already in world space. As in stock IVA, stop the orbit
// controller and drive the existing flight rig and scaled-space FOV together.
internal sealed class CabinView
{
    Camera camera;
    Transform owner;
    internal System.Action<Vector3> Seated;
    FlightCamera rig;
    Vector3 orbitPosition;
    Quaternion orbitRotation;
    float orbitField, orbitNear;
    float cabinNear;
    internal Quaternion Rotation { get; private set; }
    internal float Field { get; private set; }
    static bool FlightMode=>CameraManager.Instance!=null&&
        CameraManager.Instance.currentCameraMode==CameraManager.CameraMode.Flight;
    bool HasRig=>rig&&rig==FlightCamera.fetch&&camera&&camera==rig.mainCamera;
    bool OwnsView=>HasRig&&FlightMode&&!rig.updateActive;
    Vector3 eye;
    float heading, elevation;
    string lockName;
    string movementLock;
    internal bool HoldsMovement=>movementLock!=null;
    bool walking;
    internal bool Hints { get; private set; }
    int lookButton = -1, openedFrame, focusStep;
    bool waitForRelease, dragging;
    Vector2 lookStart;
    internal int Revision { get; private set; }
    internal bool CanPoint => Active && !waitForRelease && !dragging && !FlightDriver.Pause &&
        Application.isFocused && !ReVehiclesBridge.OtherUIBusy;
    const float BarHeight = 32;
    internal bool Active => camera != null;
    Airliner aircraft;
    DeckPassage passage;
    bool jumbo=>JetModel.IsJumbo(aircraft);
    bool b777=>JetModel.Is777(aircraft);
    bool concorde=>aircraft==Airliner.Concorde;
    bool a380=>aircraft==Airliner.A388;
    bool wideAirbus=>aircraft==Airliner.A333;
    bool dreamliner=>JetModel.Is787(aircraft);
    bool short777=>aircraft==Airliner.B772;
    bool b767=>JetModel.Is767(aircraft);
    bool short767=>aircraft==Airliner.B762;
    bool intercontinental=>aircraft==Airliner.B748;
    // The first main-deck cross aisle lies directly under the flight-deck
    // door. A lower-deck walker must never stop its swing on the upper deck.
    internal bool DoorwayOccupied=>Active&&Seat<0&&(!jumbo||eye.y>=JumboSeats.Upper);
    internal Vector3 Eye=>eye;
    bool airbus=>JetModel.IsAirbus(aircraft);
    internal Camera ViewCamera => camera;
    readonly NativeCrew visuals=new NativeCrew();
    internal bool Occupied(int i)=>visuals.Occupied(i);
    internal int Seat { get; private set; } = -1;
    internal Rect ViewRect=>new Rect(0,0,Screen.width,Screen.height);
    internal bool WorldContains(Vector2 p)=>ViewRect.Contains(p)&&p.y<Screen.height-BarHeight;
    internal Ray LocalRay(Vector2 pixel)
    {
        // Use the same projection that drew the handles, including lens
        // shifts. Retain the exact local origin at floating-origin distances.
        var ray=camera.ViewportPointToRay(new Vector3(pixel.x/Screen.width,1-pixel.y/Screen.height,0));
        return new Ray(eye,Rotation*camera.transform.InverseTransformDirection(ray.direction));
    }

    // Cache projections separately from cursor selection. A fast pointer
    // move must discard old markers immediately. Recheck occlusion in
    // small batches, nearest first, even over a dense overhead panel.
    internal const int HintBudget=12;
    internal int HintRays { get; private set; }
    struct HelpPoint
    {
        internal Vector2 pixel;
        internal int index;
        internal sbyte visibility;
        internal float distance;
    }
    readonly FlightDeckPointer.Targets hintTargets=new FlightDeckPointer.Targets();
    HelpPoint[] projected=System.Array.Empty<HelpPoint>();
    readonly int[] nearest=new int[HintBudget];
    Rect hintView;
    int hintRevision=-1,projectedCount;
    Vector3 hintEye;
    Quaternion hintRotation;
    float hintFov,hintTime;
    internal int Nearby(Jet jet,Vector2 pointer,float now,Vector2[] pixels)
    {
        var rot=Rotation;
        var view=ViewRect;
        if(hintRevision!=Revision||hintEye!=eye||rot!=hintRotation||hintView!=view||
           hintFov!=Field||now>=hintTime){
            hintRevision=Revision;hintEye=eye;hintRotation=rot;hintView=view;
            hintFov=Field;hintTime=now+.18f;
            var inverse=Quaternion.Inverse(rot);
            float focal=.5f*view.height/Mathf.Tan(.5f*hintFov*Mathf.Deg2Rad);
            projectedCount=0;
            hintTargets.Read(jet);
            if(projected.Length<hintTargets.Count)projected=new HelpPoint[hintTargets.Count];
            for(int i=0;i<hintTargets.Count;i++){
                var t=hintTargets.controls[i];
                if(FlightDeckPointer.Project(eye,inverse,focal,view.center,t.box.center,out var p)&&
                    view.Contains(p)&&p.y<view.yMax-BarHeight)
                    projected[projectedCount++]=new HelpPoint{pixel=p,index=t.index};
            }
        }
        int shown=0,pending=0;
        HintRays=0;
        for(int i=0;i<projectedCount&&shown<pixels.Length;i++){
            var point=projected[i];
            if(point.visibility<0)continue;
            float distance=(point.pixel-pointer).sqrMagnitude;
            if(distance>180*180)continue;
            if(point.visibility>0){pixels[shown++]=point.pixel;continue;}
            int k=pending;
            if(k==HintBudget&&distance>=projected[nearest[k-1]].distance)continue;
            projected[i].distance=distance;
            if(k==HintBudget)k--;else pending++;
            while(k>0&&distance<projected[nearest[k-1]].distance){
                nearest[k]=nearest[k-1];k--;
            }
            nearest[k]=i;
        }
        for(int k=0;k<pending&&shown<pixels.Length;k++){
            int i=nearest[k];
            var point=projected[i];
            Ray ray=FlightDeckPointer.LocalRay(eye,rot,hintFov,view,point.pixel);
            float limit=SightLimit(ray);
            if(jet.PickDeckDoor(ray,limit,out float leaf))limit=leaf;
            bool visible=hintTargets.Pick(ray,ref limit)==point.index;
            HintRays++;
            projected[i].visibility=(sbyte)(visible?1:-1);
            if(visible)pixels[shown++]=point.pixel;
        }
        return shown;
    }

    internal float SightLimit(Ray ray)
    {
        float distance=2.45f;
        void Block(Vector3 center, Vector3 size)
        {
            if(new Bounds(center,size).IntersectRay(ray,out float d)&&d>0&&d<distance)distance=d;
        }
        if(lavatory9!=null){
            for(int edge=-1;edge<=1;edge+=2)
                Block(lavatory9.Lav9(.974f,.46f,edge*.327f),new Vector3(1.255f,1.79f,.027f));
            if(lavatory9.lavTravel9<.1f)
                Block(lavatory9.Lav9(.379f,.388f),new Vector3(.03f,1.65f,.534f));
        }
        if(a380){
            for(int side=-1;side<=1;side+=2)
                Block(new Vector3(side*1.294f,Airbus380.PilotFloor+1.012f,Airbus380.Bulkhead),new Vector3(1.895f,2.034f,.087f));
            return distance;
        }
        if(jumbo){
            bool upper=ray.origin.y>2.26f;
            if(upper){
                for(int side=-1;side<=1;side+=2){
                    Block(new Vector3(side*.996f,3.21f,26.335f),new Vector3(1.354f,1.91f,.055f));
                    Block(new Vector3(side*.585f,3.068f,29.006f),new Vector3(.422f,.75f,.11f));
                }
                Block(new Vector3(0,2.19f,20.71f),new Vector3(4,.10f,13.8f));
            }else Block(new Vector3(0,2.19f,22.71f),new Vector3(4,.10f,13.8f));
            return distance;
        }
        if(concorde){
            for(int s=-1;s<=1;s+=2)
                Block(new Vector3(s*.844f,ConcordeSystems.Floor(ConcordeSystems.Bulkhead)+.951f,ConcordeSystems.Bulkhead),
                    new Vector3(1.01f,1.903f,.089f));
            return distance;
        }
        if(wideAirbus){
            for(int side=-1;side<=1;side+=2)
                Block(new Vector3(side*1.284f,Airbus333.Floor(Airbus333Seats.DeckWall)+.989f,Airbus333Seats.DeckWall),new Vector3(1.840f,2.032f,.074f));
            Block(new Vector3(.056f,Airbus333.Floor(Airbus333.Z(33.91f))+1.076f,Airbus333.Z(33.91f)),new Vector3(1.66f,2.159f,1.264f));
            return distance;
        }
        if(dreamliner){
            for(int s=-1;s<=1;s+=2)
                Block(new Vector3(s*1.243f,.699f,Boeing789Seats.DeckWall),new Vector3(1.745f,1.979f,.069f));
            if(aircraft==Airliner.B78X){
                Block(new Vector3(.064f,.786f,Boeing789.Z(37.06f)),new Vector3(1.66f,2.159f,1.264f));
                var cabinet=new Vector3(1.243f,2.292f,.755f);
                Block(new Vector3(0,.852f,Boeing789.Z(22.34f)),cabinet);
                Block(new Vector3(0,.852f,Boeing789.Z(39.10f)),cabinet);
            }else Block(new Vector3(0,.731f,Boeing789.Z(aircraft==Airliner.B788?31.37f:18.89f)),new Vector3(.967f,2.273f,.745f));
            return distance;
        }
        if(b777){
            for(int s=-1;s<=1;s+=2)
                Block(new Vector3(s*1.417f,.562f,short777?Boeing772.DeckWall:Boeing777Seats.DeckWall),new Vector3(2.079f,2.10f,.065f));
            if(short777)Block(new Vector3(0,.58f,Boeing772.Z(18.26f)),new Vector3(1.24f,2.09f,.75f));
            else Block(new Vector3(0,.04f,Boeing777.Z(33.60f)),new Vector3(1.24f,1.06f,.52f));
            return distance;
        }
        if(b767){
            for(int s=-1;s<=1;s+=2)
                Block(new Vector3(s*1.162f,.51f,short767?Boeing767Short.DeckWall:Boeing767Seats.DeckWall),new Vector3(1.63f,1.89f,.055f));
            if(short767)Block(new Vector3(0,.51f,Boeing767Short.Z(17.98f)),new Vector3(1.43f,1.89f,1.02f));
            else{
                Block(new Vector3(0,.51f,Boeing767.Z(22.24f)),new Vector3(1.43f,1.89f,1.02f));
                Block(new Vector3(0,.51f,Boeing767.Z(23.49f)),new Vector3(1.43f,1.89f,1.02f));
            }
            return distance;
        }
        if(JetModel.Is757(aircraft)){
            for(int s=-1;s<=1;s+=2){
                Block(new Vector3(s*1.075f,.487f,aircraft==Airliner.B753?Boeing757Long.DeckWall:Boeing757Seats.DeckWall),new Vector3(1.42f,1.889f,.08f));
                Block(new Vector3(s*1.018f,.487f,aircraft==Airliner.B753?Boeing757Long.Z(5.91f):Boeing757.Z(5.91f)),new Vector3(1.54f,1.889f,.06f));
            }
            return distance;
        }
        for(int s=-1;s<=1;s+=2)
        {
            if(aircraft==Airliner.B739){
                Block(new Vector3(1.01f*s,.46f,ErSeats.FrontBulkhead),new Vector3(1.26f,1.77f,.05f));
                Block(new Vector3(.965f*s,.46f,s<0?15.324f:15.25f),new Vector3(1.18f,1.77f,s<0?.528f:.66f));
                Block(new Vector3(.965f*s,.46f,-12.4785f),new Vector3(1.18f,1.77f,.603f));
                Block(new Vector3(.965f*s,.46f,-14.295f),new Vector3(1.18f,1.77f,.63f));
                if(s<0)Block(new Vector3(-.902f,.32f,-12.91f),new Vector3(1.05f,1.42f,.205f));
            }else if(aircraft==Airliner.B732){
                Block(new Vector3(1.01f*s,.46f,16.98f),new Vector3(1.26f,1.77f,.05f));
                Block(new Vector3(.90f*s,.46f,16.815f),new Vector3(1.08f,1.77f,.27f));
                if(s<0)Block(new Vector3(-.93f,.36f,16.61f),new Vector3(1.09f,1.55f,.20f));
                Block(new Vector3(.91f*s,.46f,s<0?OriginalSeats.LeftPartition:OriginalSeats.FrontPartition),new Vector3(1.1f,1.77f,.052f));
                Block(new Vector3(.91f*s,.46f,OriginalSeats.RearPartition),new Vector3(1.1f,1.77f,.052f));
                if(s<0)Block(new Vector3(-.91f,.32f,-1.655f),new Vector3(1.09f,1.50f,.17f));
                Block(new Vector3(.91f*s,.46f,-3.125f),new Vector3(1.1f,1.77f,.63f));
                Block(new Vector3(.507f*s,.685f,OriginalSeats.Divider),new Vector3(.21f,1.333f,.044f));
                Block(new Vector3(1.261f*s,.717f,OriginalSeats.Divider),new Vector3(1.014f,.57f,.033f));
            }else if(aircraft==Airliner.B735||aircraft==Airliner.B736){
                bool six=aircraft==Airliner.B736;
                float divider=six?SixSeats.Divider:FiveSeats.Divider;
                float rearLav=six?SixSeats.RearLav:FiveSeats.RearLav;
                float galley=six?SixSeats.RearGalley:FiveSeats.RearGalley;
                Block(new Vector3(1.01f*s,.46f,six?SixSeats.FrontBulkhead:FiveSeats.FrontBulkhead),new Vector3(1.26f,1.77f,.05f));
                Block(new Vector3(.86f*s,.46f,16.815f),new Vector3(1,1.77f,.27f));
                if(s<0)Block(new Vector3(-.93f,.36f,16.61f),new Vector3(1.09f,1.55f,.20f));
                Block(new Vector3(.965f*s,.46f,15.355f),new Vector3(1.18f,1.77f,.37f));
                Block(new Vector3(.965f*s,.46f,galley-.15f),new Vector3(1.18f,1.77f,.62f));
                Block(new Vector3(.965f*s,.46f,(rearLav-1.965f)*.5f),new Vector3(1.18f,1.77f,rearLav+1.965f));
                Block(new Vector3(.507f*s,.685f,divider),new Vector3(.21f,1.333f,.044f));
                Block(new Vector3(1.261f*s,.717f,divider),new Vector3(1.014f,.57f,.033f));
            }else if(aircraft==Airliner.B734){
                Block(new Vector3(1.01f*s,.46f,FourSeats.FrontBulkhead),new Vector3(1.26f,1.77f,.05f));
                Block(new Vector3(.86f*s,.46f,16.815f),new Vector3(1,1.77f,.27f));
                Block(new Vector3(.965f*s,.46f,s<0?15.0975f:15.125f),new Vector3(1.18f,1.77f,s<0?.895f:.66f));
                Block(new Vector3(.965f*s,.46f,FourSeats.RearGalley-.15f),new Vector3(1.18f,1.77f,.62f));
                Block(new Vector3(.965f*s,.46f,(FourSeats.RearLav-7.40f)*.5f),new Vector3(1.18f,1.77f,FourSeats.RearLav+7.40f));
                Block(new Vector3(.507f*s,.685f,FourSeats.Divider),new Vector3(.21f,1.333f,.044f));
                Block(new Vector3(1.261f*s,.717f,FourSeats.Divider),new Vector3(1.014f,.57f,.033f));
            }else if(aircraft==Airliner.B737||aircraft==Airliner.B733){
                Block(new Vector3(1.01f*s,.46f,SevenSeats.FrontBulkhead),new Vector3(1.26f,1.77f,.05f));
                Block(new Vector3(.965f*s,.46f,SevenSeats.RearGalley-.15f),new Vector3(1.18f,1.77f,.62f));
                if(aircraft==Airliner.B733){
                    Block(new Vector3(.86f*s,.46f,16.815f),new Vector3(1,1.77f,.27f));
                    if(s<0)Block(new Vector3(-.965f,.46f,15.28f),new Vector3(1.18f,1.77f,.54f));
                }else{
                    if(s<0)Block(new Vector3(-.874f,.23f,SevenSeats.FrontBulkhead-.112f),new Vector3(.933f,1.40f,.17f));
                    Block(new Vector3(.965f*s,.46f,s<0?15.0885f:15.28f),new Vector3(1.18f,1.77f,s<0?.687f:.65f));
                }
                float divider=aircraft==Airliner.B733?12.97f:SevenSeats.Divider;
                Block(new Vector3(.965f*s,.46f,-3.938f),new Vector3(1.18f,1.77f,.776f));
                Block(new Vector3(.507f*s,.685f,divider),new Vector3(.21f,1.333f,.044f));
                Block(new Vector3(1.261f*s,.717f,divider),new Vector3(1.014f,.57f,.033f));
            }else if(aircraft==Airliner.B738){
                Block(new Vector3(1.01f*s,.46f,NGSeats.FrontBulkhead),new Vector3(1.26f,1.77f,.05f));
                Block(new Vector3(.965f*s,.46f,NGSeats.RearGalley),new Vector3(1.18f,1.77f,.34f));
                Block(new Vector3(.965f*s,.46f,s<0?14.935f:15.0625f),new Vector3(1.18f,1.77f,s<0?.89f:.655f));
                Block(new Vector3(.965f*s,.46f,-9.425f),new Vector3(1.18f,1.77f,1.43f));
                Block(new Vector3(.507f*s,.685f,NGSeats.Divider),new Vector3(.21f,1.333f,.044f));
                Block(new Vector3(1.261f*s,.717f,NGSeats.Divider),new Vector3(1.014f,.57f,.033f));
            }else if(aircraft==Airliner.Max8){
                Block(new Vector3(1.01f*s,.46f,MaxEightSeats.FrontBulkhead),new Vector3(1.26f,1.77f,.05f));
                Block(new Vector3(.965f*s,.46f,MaxEightSeats.RearGalley),new Vector3(1.18f,1.77f,.34f));
                Block(new Vector3(.965f*s,.46f,s<0?14.995f:15.0625f),new Vector3(1.18f,1.77f,s<0?.25f:.655f));
                Block(new Vector3(.965f*s,.46f,-10.015f),new Vector3(1.18f,1.77f,.25f));
                // Tied-back class divider and the opaque outboard screen.
                Block(new Vector3(.507f*s,.685f,11.42f),new Vector3(.21f,1.333f,.044f));
                Block(new Vector3(1.261f*s,.717f,11.42f),new Vector3(1.014f,.57f,.033f));
            }else if(aircraft==Airliner.A318){
                Block(new Vector3(.99f*s,.46f,s<0?17.0885f:A318Seats.FrontGalley+.157f),new Vector3(1.24f,1.77f,s<0?.603f:.638f));
                Block(new Vector3(1.019f*s,.44f,A318Seats.FrontPartition),new Vector3(1.271f,1.76f,.062f));
                Block(new Vector3(.5495f*s,.6955f,A318Seats.Divider),new Vector3(.301f,1.341f,.048f));
                Block(new Vector3(1.196f*s,.727f,A318Seats.Divider),new Vector3(.887f,.634f,.035f));
                Block(new Vector3(.99f*s,.46f,s<0?-3.3275f:A318Seats.RearGalley-.15f),new Vector3(1.18f,1.77f,s<0?.729f:.65f));
                // The short bank is on the left. The third lavatory is on the right.
                if(s>0)Block(new Vector3(.99f,.44f,(A318Seats.RearPartition+A318Seats.RearLav)*.5f),
                    new Vector3(1.24f,1.76f,A318Seats.RearLav-A318Seats.RearPartition));
                else Block(new Vector3(-.99f,.44f,A318Seats.RearPartition-.076f),new Vector3(1.24f,1.76f,.196f));
            }else if(aircraft==Airliner.A319Neo){
                Block(new Vector3(.99f*s,.46f,s<0?17.0885f:Neo19Seats.FrontGalley+.157f),new Vector3(1.24f,1.77f,s<0?.603f:.638f));
                if(s>0)Block(new Vector3(1.019f,.44f,Neo19Seats.FrontPartition),new Vector3(1.271f,1.76f,.062f));
                Block(new Vector3(.99f*s,.44f,Neo19Seats.RearPartition-(s>0?.076f:0)),new Vector3(1.24f,1.76f,s>0?.196f:.04f));
                if(s<0){
                    Block(new Vector3(-.99f,.44f,-5.7275f),new Vector3(1.24f,1.76f,.729f));
                    Block(new Vector3(-.95f,.30f,-5.286f),new Vector3(.44f,1.1f,.154f));
                }else Block(new Vector3(.925f,.46f,Neo19Seats.RearGalley-.15f),new Vector3(1.10f,1.77f,.65f));
            }else if(aircraft==Airliner.A319){
                Block(new Vector3(.99f*s,.46f,s<0?17.0885f:A319Seats.FrontGalley+.157f),new Vector3(1.24f,1.77f,s<0?.603f:.638f));
                Block(new Vector3(1.019f*s,.44f,A319Seats.FrontPartition),new Vector3(1.271f,1.76f,.062f));
                Block(new Vector3(.5495f*s,.6955f,A319Seats.Divider),new Vector3(.301f,1.341f,.048f));
                Block(new Vector3(1.196f*s,.727f,A319Seats.Divider),new Vector3(.887f,.634f,.035f));
                // The final row is starboard only. Keep the sightline to 22E/F.
                if(s<0){
                    Block(new Vector3(-.99f,.44f,(A319Seats.RearPartition+A319Seats.RearLav)*.5f),
                          new Vector3(1.24f,1.76f,A319Seats.RearLav-A319Seats.RearPartition));
                    Block(new Vector3(-.99f,.44f,-5.7275f),new Vector3(1.24f,1.76f,.729f));
                }else{
                    Block(new Vector3(.99f,.44f,A319Seats.RearPartition-.076f),new Vector3(1.24f,1.76f,.196f));
                    Block(new Vector3(.925f,.46f,A319Seats.RearGalley-.15f),new Vector3(1.10f,1.77f,.65f));
                }
            }else if(aircraft==Airliner.A321Ceo){
                Block(new Vector3(.99f*s,.46f,s<0?17.0885f:ClassicSeats.FrontGalley+.157f),new Vector3(1.24f,1.77f,s<0?.603f:.638f));
                Block(new Vector3(1.019f*s,.44f,ClassicSeats.FrontPartition),new Vector3(1.271f,1.76f,.062f));
                Block(new Vector3(.5495f*s,.6955f,ClassicSeats.Divider),new Vector3(.301f,1.341f,.048f));
                Block(new Vector3(1.196f*s,.727f,ClassicSeats.Divider),new Vector3(.887f,.634f,.035f));
                Block(new Vector3(.925f*s,.46f,ClassicSeats.RearGalley-.15f),new Vector3(1.10f,1.77f,.65f));
                if(s>0){
                    // The missing 9D and 22F positions carry attendant seats.
                    Block(new Vector3(.55f,.32f,6.65f),new Vector3(.43f,1.38f,.148f));
                    Block(new Vector3(1.53f,.32f,-3.546f),new Vector3(.369f,1.38f,.236f));
                }
                Block(new Vector3(.99f*s,.44f,(ClassicSeats.RearPartition+ClassicSeats.RearLav)*.5f),
                    new Vector3(1.24f,1.76f,ClassicSeats.RearLav-ClassicSeats.RearPartition));
            }else if(aircraft==Airliner.A320Ceo){
                Block(new Vector3(.99f*s,.46f,s<0?17.0885f:CeoSeats.FrontGalley+.157f),new Vector3(1.24f,1.77f,s<0?.603f:.638f));
                Block(new Vector3(.925f*s,.46f,CeoSeats.RearGalley-.15f),new Vector3(1.10f,1.77f,.65f));
                Block(new Vector3(1.019f*s,.44f,CeoSeats.FrontPartition),new Vector3(1.271f,1.76f,.062f));
                Block(new Vector3(.99f*s,.44f,CeoSeats.RearPartition+.165f),new Vector3(1.24f,1.76f,.75f));
                Block(new Vector3(.5495f*s,.6955f,CeoSeats.Divider),new Vector3(.301f,1.341f,.048f));
                Block(new Vector3(1.196f*s,.727f,CeoSeats.Divider),new Vector3(.887f,.634f,.035f));
            }else if(aircraft==Airliner.A321Xlr){
                Block(new Vector3(.99f*s,.46f,s<0?16.924f:XlrSeats.FrontGalley+.157f),new Vector3(1.24f,1.77f,.638f));
                Block(new Vector3(.98f*s,.44f,XlrSeats.FrontPartition),new Vector3(1.24f,1.76f,.06f));
                Block(new Vector3(.98f*s,.44f,XlrSeats.Divider),new Vector3(1.24f,1.76f,.06f));
                Block(new Vector3(.98f*s,.44f,(XlrSeats.RearLav+XlrSeats.RearPartition)*.5f),
                    new Vector3(1.24f,1.76f,XlrSeats.RearLav-XlrSeats.RearPartition));
                Block(new Vector3(.98f*s,.44f,-16.35f),new Vector3(1.24f,1.76f,.66f));
                for(int row=0;row<XlrSeats.BusinessRows;row++)
                    Block(new Vector3(.546f*s,.165f,XlrSeats.Row(row)+.731f),new Vector3(.43f,1.29f,.37f));
            }else if(aircraft==Airliner.A321Acf||aircraft==Airliner.A321Xlr){
                // Port lavatories and starboard catering units have different depths.
                Block(new Vector3(.99f*s,.46f,s<0?16.924f:AcfSeats.FrontGalley+.157f),new Vector3(1.24f,1.77f,.638f));
                Block(new Vector3(.99f*s,.46f,s<0?-6.50f:AcfSeats.MidGalley-.15f),new Vector3(1.24f,1.77f,.64f));
                Block(new Vector3(.925f*s,.46f,AcfSeats.RearGalley-.15f),new Vector3(1.10f,1.77f,.65f));
                Block(new Vector3(.956f*s,.44f,AcfSeats.FrontPartition+.10f),new Vector3(1.16f,1.76f,.26f));
                Block(new Vector3(.99f*s,.44f,AcfSeats.RearPartition+.184f),new Vector3(1.24f,1.76f,.85f));
                Block(new Vector3(1.555f*s,.25f,-5.07f),new Vector3(.43f,1.45f,.24f));
                Block(new Vector3(.509f*s,.697f,11.362f),new Vector3(.276f,1.366f,.046f));
                Block(new Vector3(1.201f*s,.742f,11.362f),new Vector3(.967f,.515f,.035f));
            }else{
                if(aircraft!=Airliner.Max9||s>0)Block(new Vector3(.925f*s,.46f,airbus?16.94f:15.91f),new Vector3(1.10f,1.77f,.59f));
                Block(new Vector3(.925f*s,.46f,airbus?-9.31f:-13.85f),new Vector3(1.10f,1.77f,.59f));
                Block(new Vector3(.956f*s,.44f,airbus?15.33f:14.32f),new Vector3(1.16f,1.76f,.21f));
                Block(new Vector3(.956f*s,.44f,airbus?-7.71f:-12.17f),new Vector3(1.16f,1.76f,.21f));
            }
            if(ray.origin.z>15.5f)
            {
                // Use the physical silhouette for clicks. Only the walking
                // camera needs extra room for the corners of its near plane.
                int pieces=JetModel.RaisedArm(aircraft)?4:3;
                for(int piece=0;piece<pieces;piece++){
                    var b=JetModel.ChairPart(airbus,piece);
                    Block(new Vector3(s*b.x,b.y,b.z),new Vector3(b.width,b.height,b.depth));
                }
                int pilot=s<0?0:1;
                if(pilot!=Seat && Occupied(pilot))
                    Block(airbus?new Vector3(.53f*s,.1f,18.56f):new Vector3(.52f*s,.44f,17.43f),new Vector3(.37f,.78f,.33f));
            }
        }
        // Seated passengers can reach shades and trays, but cannot reach
        // through an occupant or an intervening seatback.
        if((aircraft==Airliner.A321Xlr||JetModel.IsShortBus(aircraft)||aircraft==Airliner.B736||JetModel.Vintage(aircraft)||aircraft==Airliner.B739||aircraft==Airliner.A321Ceo)&&Seat>=2){
            int firstEconomy=JetModel.FirstEconomy(aircraft);
            for(int i=2;i<JetModel.Capacity(aircraft);i++){
                if(!JetModel.Seat(aircraft,i,out float x,out float z)||
                   Mathf.Abs(z-ray.origin.z)>distance+.27f)continue;
                // The viewer has no avatar, but their own seat back still
                // occludes the latch and passengers behind them.
                if(i!=Seat&&Occupied(i))
                    Block(new Vector3(x,.37f,z-.032f),new Vector3(i<firstEconomy?.53f:.42f,.94f,.47f));
                else if(aircraft==Airliner.A321Xlr||aircraft==Airliner.A318||aircraft==Airliner.A319Neo||aircraft==Airliner.B736||JetModel.Vintage(aircraft)||aircraft==Airliner.B739||aircraft==Airliner.A321Ceo)
                    Block(new Vector3(x,.345f,z-.204f),new Vector3(i<firstEconomy?.53f:.414f,.64f,.092f));
            }
        }
        return distance;
    }

    bool TakeView()
    {
        var flight=FlightCamera.fetch;
        if(!FlightMode||!flight||!flight.updateActive||!flight.mainCamera||!flight.mainCamera.enabled)return false;
        rig=flight;
        camera=flight.mainCamera;
        orbitPosition=rig.transform.localPosition;
        orbitRotation=rig.transform.localRotation;
        orbitField=rig.FieldOfView;
        orbitNear=camera.nearClipPlane;
        cabinNear=Mathf.Min(.025f,orbitNear);
        rig.DeactivateUpdate();
        camera.nearClipPlane=cabinNear;
        Camera.onPreCull+=PreserveCabinNearPlane;
        return true;
    }

    // PRE can write the stock near plane after the cockpit update.
    // Apply the cabin limit on the camera that is about to draw it.
    void PreserveCabinNearPlane(Camera rendering)
    {
        if(rendering!=camera||!owner||!OwnsView||rendering.nearClipPlane==cabinNear)return;
        orbitNear=rendering.nearClipPlane;
        cabinNear=Mathf.Min(.025f,orbitNear);
        rendering.nearClipPlane=cabinNear;
    }

    void ReturnView()
    {
        Camera.onPreCull-=PreserveCabinNearPlane;
        if(camera&&camera.nearClipPlane==cabinNear)camera.nearClipPlane=orbitNear;
        if(HasRig){
            if(OwnsView){
                rig.transform.localPosition=orbitPosition;
                rig.transform.localRotation=orbitRotation;
                rig.ActivateUpdate();
                rig.SetFoV(orbitField);
            }else if(!FlightMode&&CameraManager.Instance!=null){
                // Map and IVA save the current zoom before taking control.
                CameraManager.Instance.existingFlightFoV=orbitField;
            }
        }
        camera=null;
        rig=null;
    }

    internal void Toggle(Transform model)
    {
        if (Active) Close();
        else Show(model, -1);
    }

    internal bool Show(Transform model, int seat, bool fromToolbar = false)
    {
        // The ReCam toolbar calls us while its pointer guard is still held.
        // Accept that command but never replay the press into the cabin.
        if (!model || seat < -1 || seat > (Airframe.Find(model,out var installed)&&installed.concorde?2:1) || !Application.isFocused || FlightDriver.Pause ||
            ReVehiclesBridge.PositionOpen || (!fromToolbar && ReVehiclesBridge.OtherUIBusy)) return false;
        if (!Active || owner != model)
        {
            Close();
            owner = model;
            if(!Airframe.Find(owner,out var jet)){Close();return false;}
            aircraft=jet.type;
            passage=jet.passage;
            lavatory9=jet.HasForwardLav?jet:null;
            stair=jet.stair;
            accessC=jet.concorde?jet.cabinC:null;
            if(!TakeView()){Close(true);return false;}
            jet.CabinGlass(true);
            jet.Range(float.PositiveInfinity,true);
            jet.ShowCabin(true);
            lockName = "ReVehicles.View." + camera.GetInstanceID();
            InputLockManager.SetControlLock(ControlTypes.CAMERACONTROLS | ControlTypes.ACTIONS_SHIP | ControlTypes.ACTIONS_EXTERNAL, lockName);
        }
        Revision++;
        waitForRelease = true;
        openedFrame = Time.frameCount;
        CancelLook();
        SetWalking(false);
        bool entering=seat>=0&&Seat!=seat;
        Seat = seat;
        focusStep = 0;
        eye=DeckStation.Eye(aircraft,seat);
        heading=DeckStation.Heading(aircraft,seat);
        elevation=DeckStation.Pitch(aircraft,seat);
        Field=DeckStation.Field(aircraft,seat);
        Position();
        if(entering){
            // The cushion stays at the chair even as the player changes views.
            var cushion=JetModel.Is737(aircraft)&&seat<=1
                ?new Vector3(eye.x,.012f,17.397f):eye-Vector3.up*.66f;
            Seated?.Invoke(cushion);
        }
        return true;
    }

    internal void Close(bool forceRelease = false)
    {
        walking = false;
        ReleaseMovement(forceRelease);
        if (lockName != null)
        {
            InputLockManager.RemoveControlLock(lockName);
            lockName = null;
        }
        if (owner)
        {
            if (Airframe.Find(owner, out var jet)) { jet.ClearPassengerDisplay(); jet.CabinGlass(false); if(jet.dreamliner)jet.HideHud789(); }
        }
        CancelLook();
        if (!ReferenceEquals(rig,null)){
            Revision++;
            visuals.HideSeat(-1);
            ReturnView();
        }
        accessC=null;stair=null;lavatory9=null;
        owner = null;
        passage = null;
        Seat = -1;
    }

    internal bool Sit(Transform model, int index)
    {
        float x, z;
        if (!model || !JetModel.Seat(aircraft,index, out x, out z)) return false;
        if (Occupied(index)) return false;
        if (!Show(model, -1)) return false;
        Seat = index;
        heading=JetModel.SeatYaw(aircraft,index);
        float seatedHeight=a380?A388Seats.Seat(index).Y+1.115f:concorde?ConcordeSystems.Floor(z)+1.16f:jumbo?(intercontinental?IntercontinentalSeats.Floor(index):JumboSeats.Floor(index))+1.13f:wideAirbus?Airbus333.Floor(z)+1.115f:dreamliner?Jet.Floor789(z,aircraft)+1.13f:b777?Jet.Floor777(z,short777)+1.13f:.65f;
        eye = new Vector3(x,seatedHeight,z)+Quaternion.Euler(0,heading,0)*Vector3.forward*.13f;
        elevation = jumbo?9:0;
        Position();
        Seated?.Invoke(new Vector3(x,seatedHeight-.66f,z));
        return true;
    }

    internal void Stand()
    {
        if (!Active || Seat < 0) return;
        if(jumbo){
            // Use the actual row reference rather than the seated eye offset:
            // several Club places face aft, and First follows the nose taper.
            if(Seat<2)eye=new Vector3(0,JumboSeats.Upper+1.39f,passage.StandZ);
            else if(JetModel.Seat(aircraft,Seat,out _,out float z)){
                float aisle=intercontinental?IntercontinentalSeats.Aisle(Seat):JumboSeats.Aisle(Seat);
                float floor=intercontinental?IntercontinentalSeats.Floor(Seat):JumboSeats.Floor(Seat);
                eye=new Vector3(aisle,floor+1.39f,z);
            }
        }else if(concorde){
            float z=Seat<3?passage.StandZ:JetModel.Seat(aircraft,Seat,out _,out float row)?row:passage.StandZ;
            eye=new Vector3(0,ConcordeSystems.Floor(z)+1.37f,z);
        }else if(a380){
            if(Seat<2)eye=new Vector3(0,Airbus380.PilotFloor+1.37f,passage.StandZ);
            else{
                var place=A388Seats.Seat(Seat);
                eye=new Vector3(place.Aisle,place.Y+1.37f,place.Z);
            }
        }else if(wideAirbus){
            if(Seat<2)eye=new Vector3(0,Airbus333.Floor(passage.StandZ)+1.43f,passage.StandZ);
            else if(Airbus333Seats.Seat(Seat,out _,out float z))eye=new Vector3(Airbus333Seats.StandX(Seat),Airbus333.Floor(z)+1.39f,z);
        }else if(dreamliner){
            if(Seat<2)eye=new Vector3(0,1.11f,passage.StandZ);
            else if(JetModel.Seat(aircraft,Seat,out _,out float z))
                eye=new Vector3(aircraft==Airliner.B78X?Boeing78XSeats.SeatAisle(Seat):aircraft==Airliner.B788?Boeing788Seats.SeatAisle(Seat):Boeing789Seats.SeatAisle(Seat),
                    Jet.Floor789(z,aircraft)+1.39f,z);
        }else if(b777){
            if(Seat<2)eye=new Vector3(0,.88f,passage.StandZ);
            else if(JetModel.Seat(aircraft,Seat,out float x,out float z))
                eye=new Vector3(Mathf.Sign(x)*Boeing777Seats.AisleX,Jet.Floor777(z,short777)+1.39f,z);
        }else if(b767){
            if(Seat<2)eye=new Vector3(0,.94f,passage.StandZ);
            else if(JetModel.Seat(aircraft,Seat,out _,out float z))eye=new Vector3(short767?Boeing767Short.Aisle(Seat):Boeing767Seats.Aisle(Seat),.94f,z);
        }else if(JetModel.Is757(aircraft))eye=new Vector3(0,.93f,Seat<2?passage.StandZ:eye.z);
        else eye = Seat<2 ? new Vector3(0,airbus?.61f:1,passage.StandZ) : new Vector3(0,1,eye.z);
        Seat = -1;
        Revision++;
        Position();
    }

    void SetWalking(bool enable)
    {
        walking = enable;
        if (!enable) { ReleaseMovement(false); return; }
        Stand();
        if (movementLock != null) return;
        movementLock = lockName + ".Walk";
        InputLockManager.SetControlLock(ControlTypes.PITCH | ControlTypes.YAW | ControlTypes.ROLL
            | ControlTypes.THROTTLE | ControlTypes.THROTTLE_CUT_MAX | ControlTypes.WHEEL_STEER | ControlTypes.WHEEL_THROTTLE, movementLock);
    }

    void ReleaseMovement(bool force)
    {
        if (movementLock == null || walking) return;
        if (!force && (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift) ||
            Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl) ||
            Input.GetKey(KeyCode.X) || Input.GetKey(KeyCode.Z) ||
            Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.A) ||
            Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.Q) || Input.GetKey(KeyCode.E))) return;
        InputLockManager.RemoveControlLock(movementLock);
        movementLock = null;
    }

    // Normal presets rotate in the pilot seat. A separate 777/787 overhead
    // view of the pedestal moves the eye inside the gap between both seats.
    internal static bool InPanelView(Jet j,Jet.Switch sw,int page)
    {
        var c=sw.action;
        if(page==7)return j.dreamliner&&Jet.LightSwitch789(c);
        if(page==4)return j.a388&&(c==Jet.Command.Landing||c==Jet.Command.Taxi||
            c==Jet.Command.Strobe757||c==Jet.Command.Navigation||c==Jet.Command.Inspect757||c==Jet.Command.Beacon);
        if(j.maxPanel)return c==Jet.Command.MaxMode&&sw.channel<(int)MaxKey.MinL;
        if(c==Jet.Command.Altitude||c==Jet.Command.Speed||c==Jet.Command.Heading||
            c==Jet.Command.HoldAltitude||c==Jet.Command.HoldGroundSpeed||c==Jet.Command.HoldHeading)return true;
        // The two A330 DISC buttons are on the outboard warning panels,
        // a metre from the centre of the FCU. Keep them in the wide view.
        if(c==Jet.Command.Disconnect)return !j.a333&&!sw.moving;
        if(j.a388)return c==Jet.Command.Mode388&&sw.channel!=3||c==Jet.Command.Rotary388&&sw.channel==7;
        if(j.a333)return c==Jet.Command.Mode333&&(sw.channel>=64&&sw.channel<=66||sw.channel==68)||
            c==Jet.Command.Dial333&&sw.channel==7;
        if(j.dreamliner)return c==Jet.Command.AP||c==Jet.Command.HudDirector789||
            c==Jet.Command.Thrust789&&!sw.moving;
        return j.b777&&(c==Jet.Command.AP||c==Jet.Command.Dial777||
            c==Jet.Command.Mode777&&!sw.moving&&(sw.channel<=2||sw.channel==4||sw.channel==12));
    }
    // From either pilot seat, frame the selector and its annunciators
    // together. Lean toward the aisle where the pedestal masks the lever.
    internal void FocusGear()
    {
        if(!Active||Seat<0||Seat>1||!Airframe.Find(owner,out var jet))return;
        foreach(var sw in jet.switches){
            if(sw.action!=Jet.Command.Gear)continue;
            eye=DeckStation.Eye(aircraft,Seat);
            Vector3 center=sw.moving?sw.shift+sw.moving.localPosition:sw.Center;
            if(jet.maxPanel)eye.x=Mathf.Lerp(eye.x,center.x,.62f);
            // On the 777 the FMS keypad sits between the pilot's right
            // shoulder and the lower part of the gear gate.
            if(b777)eye=new Vector3(center.x-.135f,eye.y,center.z-.545f);
            if(b767)eye.x=.19f; // Inboard of the first officer's wheel.
            Vector3 d=center-eye;
            heading=Mathf.Atan2(d.x,d.z)*Mathf.Rad2Deg;
            elevation=-Mathf.Asin(Mathf.Clamp(d.normalized.y,-1,1))*Mathf.Rad2Deg;
            Field=Mathf.Clamp(2*Mathf.Atan2(.236f,d.magnitude)*Mathf.Rad2Deg,23,59);
            focusStep=0;Revision++;
            waitForRelease=true;openedFrame=Time.frameCount;
            CancelLook();Position();return;
        }
    }
    internal void FocusControls()
    {
        if(!Active||Seat<0||Seat>1||!Airframe.Find(owner,out var jet))return;
        int next=(focusStep+1)%(dreamliner?8:JetModel.Is737(aircraft)?(jet.maxPanel?5:4):a380||b777?5:wideAirbus?4:3);
        if(next==0){
            eye=DeckStation.Eye(aircraft,Seat);
            heading=DeckStation.Heading(aircraft,Seat);
            elevation=DeckStation.Pitch(aircraft,Seat);
            Field=DeckStation.Field(aircraft,Seat);
        }else if(JetModel.Is737(aircraft)&&next==(jet.maxPanel?4:3)){
            // Centre the view under the roof so neither chair nor the
            // glare shield hides the switch rows. Forward is screen down.
            eye=jet.DeckOffset+new Vector3(0,.498f,jet.RoofStation737);
            heading=0;elevation=-90;
            Field=75;
        }else if(next==7&&dreamliner){
            eye=Jet.LightCentre789+jet.DeckOffset+new Vector3(0,-.726f,-.157f);
            heading=0;elevation=-78;
            Field=Screen.width<Screen.height*1.5f?57:46;
        }else if(next==6&&dreamliner){
            eye=Jet.CduEye789(Seat);
            var vector=Jet.CduAim789(Seat)-eye;
            heading=Mathf.Atan2(vector.x,vector.z)*Mathf.Rad2Deg;
            elevation=-Mathf.Asin(vector.normalized.y)*Mathf.Rad2Deg;
            Field=36;
        }else if(next==4&&(b777||dreamliner)||next==5&&dreamliner){
            eye=jet.StandView777(Seat);
            if(next==5)eye+=new Vector3(0,-.203f,-.39f);
            var vector=jet.StandAim777-eye;
            if(next==5)vector=new Vector3(0,.358f,27.31f)+jet.DeckOffset-eye;
            heading=Mathf.Atan2(vector.x,vector.z)*Mathf.Rad2Deg;
            elevation=-Mathf.Asin(vector.normalized.y)*Mathf.Rad2Deg;
            Field=next==4&&dreamliner?51:Screen.width<Screen.height*1.5f?47:42;
        }else{
            int count=0;
            Vector3 aim=Vector3.zero;
            foreach(var sw in jet.switches){
                if(next>=3?!InPanelView(jet,sw,next):
                    next==1?sw.action!=Jet.Command.DragThrottle:
                    sw.action!=Jet.Command.DragColumn||sw.channel!=Seat)continue;
                aim+=sw.Center;count++;
            }
            if(count==0)return;
            eye=DeckStation.Eye(aircraft,Seat);
            Vector3 d=aim/count-eye;
            heading=Mathf.Atan2(d.x,d.z)*Mathf.Rad2Deg;
            elevation=-Mathf.Asin(Mathf.Clamp(d.normalized.y,-1,1))*Mathf.Rad2Deg;
            Field=next==1?43:next==2?56:31;
            if(next>=3&&!jet.maxPanel){
                // Keep these controls inside the glass at both seats, with
                // room below the row for the toolbar on narrow screens.
                Quaternion inverse=Quaternion.Inverse(Quaternion.LookRotation(d));
                float slope=.18f;
                foreach(var key in jet.switches){
                    if(!InPanelView(jet,key,next))continue;
                    var v=inverse*(key.Center-eye);
                    if(v.z<=.01f)continue;
                    slope=Mathf.Max(slope,Mathf.Max((Mathf.Abs(v.x)+.055f)*Screen.height/Screen.width,
                        (Mathf.Abs(v.y)+.052f)*1.13f)/v.z);
                }
                Field=Mathf.Clamp(2*Mathf.Atan(slope)*Mathf.Rad2Deg,24,80);
            }
        }
        focusStep=next;
        Revision++;
        waitForRelease=true;openedFrame=Time.frameCount;
        CancelLook();Position();
    }

    internal void Zoom(float deltaDegrees)
    {
        if(!Active)return;
        float fov=Mathf.Clamp(Field+deltaDegrees,18,94);
        if(fov==Field)return;
        Field=fov;
        Follow();
        Revision++;
    }

    static float Axis(KeyCode plus, KeyCode minus) => (Input.GetKey(plus) ? 1 : 0) - (Input.GetKey(minus) ? 1 : 0);

    void CancelLook()
    {
        lookButton = -1;
        dragging = false;
    }

    void Look(Vector2 pointer)
    {
        if (lookButton >= 0 && !Input.GetMouseButton(lookButton)) CancelLook();
        if (lookButton < 0)
        {
            if (Input.GetMouseButtonDown(2)) lookButton = 2;
            else if (Input.GetMouseButtonDown(1)) lookButton = 1;
            lookStart = pointer;
            return;
        }
        if (!dragging && (pointer - lookStart).sqrMagnitude < 16) return;
        if (!dragging) Revision++; // Invalidate a pending right-click on an instrument.
        dragging = true;
        float sensitivity = Field / 33;
        heading = Mathf.Repeat(heading + Input.GetAxis("Mouse X") * sensitivity, 360);
        elevation = Mathf.Clamp(elevation - Input.GetAxis("Mouse Y") * sensitivity, -90, 90);
    }

    ConcordeSystems.CabinAccess accessC;
    PassengerStair stair;
    Jet lavatory9;
    bool Clear(float x,float y,float z)=>passage.Admits(x,y,z)&&
        (lavatory9!=null&&lavatory9.InForwardRoom(x,z)?lavatory9.FitsLav9(x,y,z):
            (accessC!=null?accessC.Fits(x,y,z):JetModel.WalkClear(aircraft,x,y,z))||
            stair!=null&&stair.Fits(x,y,z));
    internal bool WalkToEntryC(Transform model)
    {
        if(!Show(model,-1))return false;
        ReturnToAisleC();
        SetWalking(true);
        return true;
    }
    internal void ReturnToAisleC()
    {
        if(!Active||stair==null||Seat>=0)return;
        eye=new Vector3(stair.StartX,stair.Floor+1.34f,stair.DoorZ);
        heading=-90;elevation=0;Revision++;
        Position();
    }
    void WalkAcross(float dx)
    {
        float x=eye.x+dx,y=eye.y;
        if(stair!=null&&stair.Deployed&&Mathf.Abs(eye.z-stair.DoorZ)<.64f)
            y+=stair.Drop(eye.x)-stair.Drop(x);
        if(Clear(x,y,eye.z)){eye.x=x;eye.y=y;}
    }

    internal void InputStep(Transform model, bool allowed, bool keys)
    {
        if (!allowed || ReVehiclesBridge.PositionOpen || (lockName != null && (!OwnsView || !owner)))
        { Close(true); return; }
        ReleaseMovement(false);
        // Backspace triggers stock Abort. IJKL and H/N control spacecraft translation.
        // Test the entire keyboard mask separately from the camera axis lock.
        var jet = RVJet.ActiveAircraft;
        if (ReVehiclesBridge.OtherUIBusy || jet?.GuideCapturesInput == true || FlightDriver.Pause)
        {
            CancelLook();
            if (walking && jet?.GuideCapturesInput == true) SetWalking(false);
            return;
        }
        bool accept = !InputLockManager.IsLocked(ControlTypes.CAMERAMODES) &&
            !InputLockManager.IsAllLocked(ControlTypes.KEYBOARDINPUT) && GUIUtility.keyboardControl == 0;
        keys &= accept;
        if (keys)
        {
            if (Input.GetKeyDown(KeyCode.Keypad0)) { Close(); return; }
            if (Input.GetKeyDown(KeyCode.Keypad1)) Show(model, 0);
            if (Input.GetKeyDown(KeyCode.Keypad3)) Show(model, 1);
            if (Input.GetKeyDown(KeyCode.Keypad5)) Show(model, -1);
        }
        if (!Active) return;
        bool shift = walking && (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift));
        if (waitForRelease && openedFrame != Time.frameCount && !Input.GetMouseButton(0) &&
            !Input.GetMouseButton(1) && !Input.GetMouseButton(2)) waitForRelease = false;
        var pointer = new Vector2(Input.mousePosition.x, Screen.height - Input.mousePosition.y);
        if (accept && !waitForRelease && WorldContains(pointer) && jet && !jet.PanelContains(pointer)){
            Look(pointer);
            if(Input.mouseScrollDelta.y!=0)Zoom(-Input.mouseScrollDelta.y*4);
        }
        else CancelLook();
        if (accept && (walking || keys))
        {
            float dt = Mathf.Min(.05f, Time.unscaledDeltaTime);
            Vector3 delta = walking
                ? new Vector3(Axis(KeyCode.D, KeyCode.A), Axis(KeyCode.E, KeyCode.Q), Axis(KeyCode.W, KeyCode.S))
                : Vector3.zero;
            if (keys)
                delta += new Vector3(Axis(KeyCode.Keypad6, KeyCode.Keypad4), Axis(KeyCode.Keypad9, KeyCode.Keypad7),
                    Axis(KeyCode.Keypad8, KeyCode.Keypad2));
            if (delta.sqrMagnitude > 0)
            {
                Stand();
                Revision++;
                delta = Quaternion.Euler(0, heading, 0) * Vector3.ClampMagnitude(delta, 1) * dt * (shift ? 3.1f : 1.45f);
                // A sprint can advance 155 mm per frame. Keep each test
                // inside the near-plane allowance when turning past a seat.
                int steps=Mathf.Max(1,Mathf.CeilToInt(delta.magnitude/.04f));
                delta/=steps;
                for(int i=0;i<steps;i++){
                    if(Clear(eye.x,eye.y+delta.y,eye.z))eye.y+=delta.y;
                    WalkAcross(delta.x);
                    float nextZ=eye.z+delta.z;
                    float nextY=stair!=null&&stair.Outside(eye.x,eye.z)?eye.y:a380?A388Seats.WalkHeight(eye.x,eye.y,Airbus380.Station(eye.z),Airbus380.Station(nextZ)):
                        jumbo?JumboSeats.WalkHeight(eye.x,eye.y,
                        intercontinental?IntercontinentalSeats.ReferenceZ(eye.z):eye.z,
                        intercontinental?IntercontinentalSeats.ReferenceZ(nextZ):nextZ):
                        passage.Height(eye.y,eye.z,nextZ);
                    if(Clear(eye.x,nextY,nextZ)){eye.y=nextY;eye.z=nextZ;}
                }
            }
        }
        Position();
    }

    void Position()
    {
        Rotation=Quaternion.Euler(elevation,heading,0);
        Follow();
    }

    // Repeat after physics/interpolation and any floating origin shift.
    internal void Follow()
    {
        if(ReferenceEquals(rig,null))return;
        if(!owner||!OwnsView){Close(true);return;}
        rig.transform.SetPositionAndRotation(owner.TransformPoint(eye),owner.rotation*Rotation);
        if(rig.FieldOfView!=Field||camera.fieldOfView!=Field)rig.SetFoV(Field);
    }

    internal void UpdateCrew(Part part,Transform root,Airliner type)
    {
        visuals.Prepare(part,root,Active?Seat:-1,type);
        if(!Active)return;
        if(Seat>=(concorde?3:2)&&Occupied(Seat))Stand();
        if(lavatory9!=null)lavatory9.Mirror9(eye,Rotation*Vector3.forward);
    }
    internal void ClearCrew()=>visuals.Clear();

    internal void Draw()
    {
        if (!Active) return;
        Rect rect = ViewRect;
        var jet = RVJet.ActiveAircraft;
        if(JetModel.Is737(aircraft)&&focusStep==(JetModel.IsMax(aircraft)?4:3)&&
            Airframe.Find(owner,out var deck737)&&deck737.roof737!=null&&rect.width>=950){
            var panel=deck737.roof737;
            bool zh=RVText.Chinese;
            GUI.Box(new Rect(rect.x+8,rect.y+12,184,130),
                (zh?"辅助动力  ":"APU  ")+panel.ApuSpeed.ToString("P0")+"   "+panel.BusVolts.ToString("0")+" V\n"+
                (zh?"交流汇流条  ":"AC BUS  ")+(panel.Left?"L ":"– ")+(panel.Right?"R":"–")+"   "+panel.Load.ToString("0.0")+" kW\n"+
                (zh?"液压  ":"HYD  ")+panel.PressureA.ToString("0")+" / "+panel.PressureB.ToString("0")+" psi\n"+
                (zh?"引气  ":"AIR  ")+panel.Air.ToString("0")+" psi    "+panel.Temperature.ToString("0.0")+" °C\n"+
                (zh?"座舱  ":"CAB  ")+panel.Level.ToString("0")+" ft\n"+
                (zh?"燃油  ":"FUEL  ")+panel.Fuel.ToString("0")+" psi");
        }
        bool enabled = GUI.enabled;
        GUI.enabled = enabled && CanPoint && jet && !jet.GuideCapturesInput && !jet.PanelContains(Event.current.mousePosition);
        GUILayout.BeginArea(new Rect(rect.x, rect.yMax-BarHeight, rect.width, BarHeight), GUI.skin.box);
        GUILayout.BeginHorizontal();
        if (GUILayout.Button(RVText.T("Captain"))) Show(owner, 0);
        if (GUILayout.Button(RVText.T("First officer"))) Show(owner, 1);
        if (GUILayout.Button(RVText.T("Cabin"))) Show(owner, -1);
        if (GUILayout.Button(walking ? RVText.T("Flight controls") : Seat >= 0 ? RVText.T("Stand & walk") : RVText.T("Walk"))) SetWalking(!walking);
        if (GUILayout.Button(passage.Waiting?RVText.T("Step clear"):passage.Requested?RVText.T("Shut door"):RVText.T("Open door"))) passage.Toggle();
        if(Seat>=0&&Seat<2&&rect.width>=800&&GUILayout.Button(RVText.T(
            focusStep==0?"Throttles":focusStep==1?(airbus?"Sidestick":"Yoke"):focusStep==2&&(JetModel.IsMax(aircraft)||b777||dreamliner)?"MCP":
            focusStep==2&&(a380||wideAirbus)?"FCU":JetModel.Is737(aircraft)&&focusStep==(JetModel.IsMax(aircraft)?3:2)?"Overhead panel":focusStep==3&&a380?"Light switches":focusStep==3&&(b777||dreamliner)?"Pedestal":focusStep==4&&dreamliner?"Radios":focusStep==5&&dreamliner?"CDU":focusStep==6&&dreamliner?"Light switches":"Look ahead")))FocusControls();
        if(Seat>=0&&Seat<2&&rect.width>=940&&GUILayout.Button(RVText.T("Gear view")))FocusGear();
        if (GUILayout.Button(RVText.T("Zoom +"))) Zoom(-5);
        if (GUILayout.Button(RVText.T("Zoom -"))) Zoom(5);
        if (GUILayout.Button(RVText.T("Flight deck"))) jet?.Panel();
        if (rect.width>1020&&GUILayout.Button(RVText.T(Hints?"Hide controls":"Show controls")))Hints=!Hints;
        if (rect.width>1190&&GUILayout.Button(RVText.Chinese?"EN":"中文"))RVText.Set(!RVText.Chinese);
        if (rect.width > 1340&&GUILayout.Button(RVText.T(jet&&jet.engine?"Engine cutoff":"Engine start")))jet?.Engines();
        if (rect.width>1470&&jet)GUILayout.Label("N1 "+jet.spool.ToString("P0"));
        if (rect.width > 1660) GUILayout.Label(walking ? RVText.T("WASD  Q/E height  Shift fast  RMB / MMB look") :
            movementLock != null ? RVText.T("Release movement keys") : RVText.T("Flight controls active  /  RMB or MMB drag"));
        if (GUILayout.Button(RVText.T("Exit view"))) Close();
        GUILayout.EndHorizontal();
        GUILayout.EndArea();
        GUI.enabled = enabled;
    }
}
