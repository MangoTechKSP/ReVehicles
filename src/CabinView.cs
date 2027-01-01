using UnityEngine;

// The cockpit fills the viewport. It never reparents a stock or third-party camera.
internal sealed class CabinView
{
    Camera camera;
    Transform owner;
    RenderTexture target;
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
    internal Ray LocalRay(Vector2 pixel)=>FlightDeckPointer.LocalRay(camera.transform.localPosition,
        camera.transform.localRotation,camera.fieldOfView,ViewRect,pixel);

    bool Resize()
    {
        int w=Mathf.Max(1,Screen.width),h=Mathf.Max(1,Screen.height);
        float scale=Mathf.Min(1,Mathf.Sqrt(2073600f/(w*(float)h)));
        int width=Mathf.Max(1,Mathf.RoundToInt(w*scale)),height=Mathf.Max(1,Mathf.RoundToInt(h*scale));
        if(target&&target.width==width&&target.height==height&&target.IsCreated())return true;
        var next=new RenderTexture(width,height,24){name="RV flight deck",filterMode=FilterMode.Bilinear};
        if(!next.Create()){Object.Destroy(next);return false;}
        camera.targetTexture=next;
        camera.aspect=w/(float)h;
        if(target){target.Release();Object.Destroy(target);}
        target=next;Revision++;
        return true;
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
            var outside=FlightCamera.fetch?FlightCamera.fetch.mainCamera:Camera.main;
            if(outside)camera.cullingMask=outside.cullingMask|(1<<owner.gameObject.layer)|1|(1<<15);
            // The external camera can cull the near runway through terrain
            // occluders when the user is seated inside a large single part.
            camera.useOcclusionCulling=false;
            camera.clearFlags = CameraClearFlags.Skybox;
            camera.backgroundColor = new Color(.56f,.71f,.84f);
            if(!Resize()){Close(true);return false;}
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
        Seat = seat;
        focusStep = 0;
        eye=DeckStation.Eye(aircraft,seat);
        heading=DeckStation.Heading(aircraft,seat);
        elevation=DeckStation.Pitch(aircraft,seat);
        camera.fieldOfView=DeckStation.Field(aircraft,seat);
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
    internal void FocusControls()
    {
        if(!Active||Seat<0||Seat>1||!Airframe.Find(owner,out var jet))return;
        int next=(focusStep+1)%(dreamliner?8:a380||b777?5:jet.maxPanel||wideAirbus?4:3);
        if(next==0){
            eye=DeckStation.Eye(aircraft,Seat);
            heading=DeckStation.Heading(aircraft,Seat);
            elevation=DeckStation.Pitch(aircraft,Seat);
            camera.fieldOfView=DeckStation.Field(aircraft,Seat);
        }else if(next==7&&dreamliner){
            eye=Jet.LightCentre789+jet.DeckOffset+new Vector3(0,-.726f,-.157f);
            heading=0;elevation=-78;
            camera.fieldOfView=Screen.width<Screen.height*1.5f?57:46;
        }else if(next==6&&dreamliner){
            eye=Jet.CduEye789(Seat);
            var vector=Jet.CduAim789(Seat)-eye;
            heading=Mathf.Atan2(vector.x,vector.z)*Mathf.Rad2Deg;
            elevation=-Mathf.Asin(vector.normalized.y)*Mathf.Rad2Deg;
            camera.fieldOfView=36;
        }else if(next==4&&(b777||dreamliner)||next==5&&dreamliner){
            eye=jet.StandView777(Seat);
            if(next==5)eye+=new Vector3(0,-.203f,-.39f);
            var vector=jet.StandAim777-eye;
            if(next==5)vector=new Vector3(0,.358f,27.31f)+jet.DeckOffset-eye;
            heading=Mathf.Atan2(vector.x,vector.z)*Mathf.Rad2Deg;
            elevation=-Mathf.Asin(vector.normalized.y)*Mathf.Rad2Deg;
            camera.fieldOfView=next==4&&dreamliner?51:Screen.width<Screen.height*1.5f?47:42;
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
            Vector3 d=aim/count-eye;
            heading=Mathf.Atan2(d.x,d.z)*Mathf.Rad2Deg;
            elevation=-Mathf.Asin(Mathf.Clamp(d.normalized.y,-1,1))*Mathf.Rad2Deg;
            camera.fieldOfView=next==1?43:next==2?56:31;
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
                camera.fieldOfView=Mathf.Clamp(2*Mathf.Atan(slope)*Mathf.Rad2Deg,24,80);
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
        float fov=Mathf.Clamp(camera.fieldOfView+deltaDegrees,18,94);
        if(fov==camera.fieldOfView)return;
        camera.fieldOfView=fov;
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
        if (!Resize()) { Close(true); return; }
        visuals.Prepare(part,owner,camera,Seat,aircraft);
        if(Seat>=2&&Occupied(Seat))Stand();
        if(Airframe.Find(owner,out var jet)){
            jet.CabinGlass(true);
            try{visuals.Render(camera);}
            finally{jet.CabinGlass(false);}
        }else visuals.Render(camera);
    }

    internal void Draw()
    {
        if (!Active) return;
        Rect rect = ViewRect;
        GUI.DrawTexture(rect,target,ScaleMode.StretchToFill,false);
        var jet = RVJet.ActiveAircraft;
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
            focusStep==2&&(a380||wideAirbus)?"FCU":focusStep==3&&a380?"Light switches":focusStep==3&&(b777||dreamliner)?"Pedestal":focusStep==4&&dreamliner?"Radios":focusStep==5&&dreamliner?"CDU":focusStep==6&&dreamliner?"Light switches":"Look ahead")))FocusControls();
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
