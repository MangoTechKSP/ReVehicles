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
        if (!model || seat < -1 || seat > 1 || !Application.isFocused || FlightDriver.Pause ||
            ReVehiclesBridge.PositionOpen || (!fromToolbar && ReVehiclesBridge.OtherUIBusy)) return false;
        if (!Active || owner != model)
        {
            Close();
            owner = model;
            aircraft=Airframe.Find(owner,out var jet)?jet.type:Airliner.Max9;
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
        eye = seat < 0 ? new Vector3(0, 1, 13) : airbus ? new Vector3(seat==0?-.53f:.53f,.45f,18.65f) : new Vector3(seat == 0 ? -.52f : .52f, .79f, 17.52f);
        heading = seat < 0 ? 180 : 0;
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
            if (Airframe.Find(owner, out var jet)) jet.ConfigureView(false);
        }
        CancelLook();
        if (camera || target) Revision++;
        if (camera) { camera.targetTexture = null; Object.Destroy(camera.gameObject); }
        if (target) { target.Release(); Object.Destroy(target); }
        if(!ReferenceEquals(owner,null)||!ReferenceEquals(camera,null))visuals.Clear();
        camera = null;
        target = null;
        owner = null;
        Seat = -1;
    }

    internal bool Sit(Transform model, int index)
    {
        float x, z;
        if (!model || !JetModel.Seat(aircraft,index, out x, out z)) return false;
        if (Occupied(index)) return false;
        if (!Show(model, -1)) return false;
        Seat = index;
        eye = new Vector3(x, .65f, z + .13f);
        heading = elevation = 0;
        Position();
        return true;
    }

    internal void Stand()
    {
        if (!Active || Seat < 0) return;
        float pilotAisle=aircraft==Airliner.B739?ErSeats.FrontBulkhead+.19f:JetModel.ShortBoeing(aircraft)?MaxEightSeats.FrontBulkhead+.19f:16.65f;
        eye = airbus&&Seat<2?new Vector3(0,.61f,17.8f):new Vector3(0, 1, Seat < 2 ? pilotAisle : eye.z);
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

    bool Clear(float x, float y, float z)
    {
        if(aircraft==Airliner.A319Neo)return Neo19Seats.Eye(x,y,z);
        if(aircraft==Airliner.A318)return A318Seats.Eye(x,y,z);
        if(aircraft==Airliner.A319)return A319Seats.Eye(x,y,z);
        if(aircraft==Airliner.B739)return ErSeats.Eye(x,y,z);
        if(aircraft==Airliner.B732)return OriginalSeats.Eye(x,y,z);
        if(aircraft==Airliner.B736)return SixSeats.Eye(x,y,z);
        if(aircraft==Airliner.B735)return FiveSeats.Eye(x,y,z);
        if(aircraft==Airliner.B734)return FourSeats.Eye(x,y,z);
        if(aircraft==Airliner.B737||aircraft==Airliner.B733)return SevenSeats.Eye(x,y,z);
        if(aircraft==Airliner.B738)return NGSeats.Eye(x,y,z);
        if(aircraft==Airliner.A321Ceo)return ClassicSeats.Eye(x,y,z);
        if(aircraft==Airliner.A321Acf)return AcfSeats.Eye(x,y,z);
        if(aircraft==Airliner.A320Ceo)return JetModel.CeoEye(x,y,z);
        if(airbus)return JetModel.NeoEye(x,y,z);
        if(aircraft==Airliner.Max8)return JetModel.Max8Eye(x,y,z);
        // The galley behind the flight deck extends to 16.20 m. The rear
        // counter projects 0.13 m into the vestibule. Allow camera clearance.
        if (Mathf.Abs(x) > .30f && ((z > 15.53f && z < 16.28f) || z < -13.49f)) return false;
        return JetModel.ClearEye(x, y, z);
    }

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
                // Resolve one axis at a time, sliding along seats without teleporting through them.
                if (Clear(eye.x, eye.y + delta.y, eye.z)) eye.y += delta.y;
                if (Clear(eye.x + delta.x, eye.y, eye.z)) eye.x += delta.x;
                float nextZ=eye.z+delta.z;
                float nextY=airbus?JetModel.WalkHeight(eye.y,eye.z,nextZ):eye.y;
                if(Clear(eye.x,nextY,nextZ)){eye.y=nextY;eye.z=nextZ;}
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
        if (GUILayout.Button("Zoom +")) Zoom(-5);
        if (GUILayout.Button("Zoom -")) Zoom(5);
        if (rect.width > 990) GUILayout.Label(walking ? "WASD  Q/E height  Shift fast  RMB / MMB look" :
            movementLock != null ? "Release movement keys" : "Flight controls active  /  RMB or MMB drag");
        if (GUILayout.Button("Exit view")) Close();
        GUILayout.EndHorizontal();
        GUILayout.EndArea();
        GUI.enabled = enabled;
    }
}
