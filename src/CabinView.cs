using UnityEngine;

// The inset has its own projection and clipping planes. Never reparent a game camera.
internal sealed class CabinView
{
    Camera camera;
    Transform owner;
    RenderTexture target;
    Vector3 eye;
    float heading, elevation;
    string lockName;
    string movementLock;
    bool walking;
    int lookButton = -1, openedFrame;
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
    internal Rect ViewRect
    {
        get
        {
            float width = Mathf.Min(Screen.width * .96f, (Screen.height * .96f - BarHeight) * 16 / 9);
            float height = width * 9 / 16;
            return new Rect((Screen.width - width) / 2, (Screen.height - height - BarHeight) / 2, width, height);
        }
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
            camera = new GameObject("ReVehicles walkthrough").AddComponent<Camera>();
            camera.enabled = false;
            camera.transform.SetParent(model, false);
            camera.nearClipPlane = .025f;
            camera.farClipPlane = 30000;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(.56f,.71f,.84f);
            target = new RenderTexture(1280, 720, 24);
            camera.targetTexture = target;
            lockName = "ReVehicles.View." + camera.GetInstanceID();
            InputLockManager.SetControlLock(ControlTypes.CAMERACONTROLS | ControlTypes.ACTIONS_ALL, lockName);
        }
        Revision++;
        waitForRelease = true;
        openedFrame = Time.frameCount;
        CancelLook();
        SetWalking(false);
        Seat = seat;
        if(jumbo)eye=seat<0?new Vector3(-1.45f,JumboSeats.Main+1.39f,JumboSeats.Nose-(intercontinental?Intercontinental.Door(1):18.8f)):
            new Vector3(seat==0?-.585f:.585f,3.42f,29.295f);
        else if(concorde){
            float z=seat<0?ConcordeSystems.Z(11.53f):seat==2?ConcordeSystems.Engineer:ConcordeSystems.Pilot;
            eye=new Vector3(seat<0?0:seat==0?-.674f:seat==1?.674f:.57f,ConcordeSystems.Floor(z)+(seat<0?1.37f:1.213f),z);
        }
        else if(a380)eye=seat<0?new Vector3(-A388Seats.LowerAisle,Airbus380.MainFloor+1.39f,Airbus380.Z(8.11f)):
            new Vector3(seat==0?-.824f:.824f,Airbus380.PilotFloor+1.471f,Airbus380.Z(4.58f));
        else if(wideAirbus){
            float z=seat<0?Airbus333.Z(5.93f):Airbus333Seats.PilotZ;
            eye=new Vector3(seat<0?-Airbus333Seats.Aisle:seat==0?-.727f:.727f,Airbus333.Floor(z)+(seat<0?1.45f:1.289f),z);
        }else if(dreamliner)eye=seat<0?new Vector3(-Boeing789Seats.Aisle,1.159f,Boeing789.Z(6.30f)):
            new Vector3(seat==0?-.706f:.706f,1.008f,Boeing789Seats.PilotZ);
        else if(b777)eye=seat<0?new Vector3(-Boeing777Seats.AisleX,.94f,short777?Boeing772.Z(6.75f):Boeing777.Z(6.74f)):
            new Vector3(seat==0?-.704f:.704f,.774f,short777?Boeing772.PilotZ:Boeing777Seats.PilotZ);
        else if(b767)eye=seat<0?new Vector3(-.963f,.94f,short767?Boeing767Short.Z(5.70f):Boeing767.Z(5.70f)):
            new Vector3(seat==0?-.618f:.618f,.85f,short767?Boeing767Short.PilotZ:Boeing767Seats.PilotZ);
        else if(JetModel.Is757(aircraft)){
            float shift=aircraft==Airliner.B753?Boeing757Long.NoseShift:0;
            eye=seat<0?new Vector3(0,.93f,Boeing757.Z(5.05f)+shift):
                new Vector3(seat==0?-.535f:.535f,.815f,Boeing757Seats.PilotZ+shift);
        }
        else eye = seat < 0 ? new Vector3(0, 1, 13) : airbus ? new Vector3(seat==0?-.53f:.53f,.45f,18.65f) : new Vector3(seat == 0 ? -.52f : .52f, .79f, 17.52f);
        heading = seat < 0 ? 180 : concorde&&seat==2?90:0;
        elevation = seat < 0 ? 0 : 9;
        camera.fieldOfView = seat < 0 ? 66 : 72;
        Position();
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
            if (Airframe.Find(owner, out var jet)) { jet.ClearPassengerDisplay(); jet.ConfigureView(false); }
        }
        CancelLook();
        if (camera || target) Revision++;
        if (camera) { camera.targetTexture = null; Object.Destroy(camera.gameObject); }
        if (target) { target.Release(); Object.Destroy(target); }
        if(!ReferenceEquals(owner,null)||!ReferenceEquals(camera,null))visuals.Clear();
        camera = null;
        target = null;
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

    internal void Zoom(float deltaDegrees)
    {
        if (Active) camera.fieldOfView = Mathf.Clamp(camera.fieldOfView + deltaDegrees, 27, 94);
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
        float sensitivity = camera.fieldOfView / 33;
        heading = Mathf.Repeat(heading + Input.GetAxis("Mouse X") * sensitivity, 360);
        elevation = Mathf.Clamp(elevation - Input.GetAxis("Mouse Y") * sensitivity, -90, 90);
    }

    bool Clear(float x,float y,float z)=>passage.Admits(x,y,z)&&JetModel.WalkClear(aircraft,x,y,z);

    internal void InputStep(Transform model, bool allowed, bool keys)
    {
        if (!allowed || ReVehiclesBridge.PositionOpen || (lockName != null && (!Active || !owner || !target)))
        { Close(true); return; }
        ReleaseMovement(false);
        // Backspace triggers stock Abort. IJKL and H/N control spacecraft translation.
        // KEYBOARDINPUT includes CAMERACONTROLS, which this inset itself locks.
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
        if (accept && !waitForRelease && ViewRect.Contains(pointer) && jet && !jet.PanelContains(pointer))
            Look(pointer);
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
                    if(Clear(eye.x+delta.x,eye.y,eye.z))eye.x+=delta.x;
                    float nextZ=eye.z+delta.z;
                    float nextY=a380?A388Seats.WalkHeight(eye.x,eye.y,Airbus380.Station(eye.z),Airbus380.Station(nextZ)):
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
        camera.transform.localPosition = eye;
        camera.transform.localRotation = Quaternion.Euler(elevation, heading, 0);
    }

    internal void Render(Part part)
    {
        if (!Active) return;
        if (!target || (!target.IsCreated() && !target.Create())) { Close(true); return; }
        visuals.Prepare(part,owner,camera,Seat,aircraft);
        if(Seat>=2&&Occupied(Seat))Stand();
        visuals.Render(camera);
    }

    internal void Draw()
    {
        if (!Active) return;
        Rect rect = ViewRect;
        GUI.DrawTexture(rect, target);
        var jet = RVJet.ActiveAircraft;
        bool enabled = GUI.enabled;
        GUI.enabled = enabled && CanPoint && jet && !jet.GuideCapturesInput && !jet.PanelContains(Event.current.mousePosition);
        GUILayout.BeginArea(new Rect(rect.x, rect.yMax, rect.width, BarHeight), GUI.skin.box);
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("Captain")) Show(owner, 0);
        if (GUILayout.Button("First officer")) Show(owner, 1);
        if (GUILayout.Button("Cabin")) Show(owner, -1);
        if (GUILayout.Button(walking ? "Flight controls" : Seat >= 0 ? "Stand & walk" : "Walk")) SetWalking(!walking);
        if (GUILayout.Button(passage.Waiting?"Step clear":passage.Requested?"Shut door":"Open door")) passage.Toggle();
        if (GUILayout.Button("Zoom +")) Zoom(-5);
        if (GUILayout.Button("Zoom -")) Zoom(5);
        if (rect.width > 1150) GUILayout.Label(walking ? "WASD  Q/E height  Shift fast  RMB / MMB look" :
            movementLock != null ? "Release movement keys" : "Flight controls active  /  RMB or MMB drag");
        if (GUILayout.Button("Exit view")) Close();
        GUILayout.EndHorizontal();
        GUILayout.EndArea();
        GUI.enabled = enabled;
    }
}
