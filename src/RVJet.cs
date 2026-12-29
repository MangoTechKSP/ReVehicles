using System;
using UnityEngine;

public interface IRVTower
{
    // Implement on the game thread. Frequencies use integer kHz.
    void Transmit(Guid vesselId, int frequency, string message);
}

public sealed partial class RVJet : ModuleCommand
{
    public static IRVTower Tower { get; set; }
    [KSPField(isPersistant = true)] public int frequency = 118000;
    [KSPField(isPersistant = true)] public bool engine, open, spoilers, retract;
    [KSPField(isPersistant = true)] public int detent;
    [KSPField(isPersistant = true)] public float door, gear = 1, spool, flap, spoiler;
    [KSPField(guiActive = true, guiName = "Annunciator")] public string alert = "Standby";
    [KSPField(guiActive = true, guiName = "COM 1")] public string reply = "No clearance";
    readonly CabinView walk = new CabinView();
    [KSPField(isPersistant = true, guiActive = true, guiName = "View numpad keys")]
    [UI_Toggle(enabledText = "On", disabledText = "Off")]
    public bool viewKeys = true;
    float nextRefresh;
    [KSPEvent(guiActive = true, guiName = "Explore cabin")]
    public void Explore()
    {
        if (vessel == FlightGlobals.ActiveVessel) walk.Toggle(model);
    }
    protected override void OnDestroy()
    {
        if (AutopilotOn)director.Disconnect("Unload");
        CleanupUI();
        GameEvents.onVesselChange.Remove(ReleaseCabinOnVesselChange);
        CloseTutorial();
        walk.Close(true);
        Airframe.Remove(model);
        base.OnDestroy();
    }
    void ReleaseCabinOnVesselChange(Vessel active)
    {
        if (active != vessel) ReleaseCabinControls();
    }
    void ReleaseCabinControls()
    {
        if(AutopilotOn)director.Disconnect("Control released");
        walk.Close(true);
        CloseTutorial();
    }
    void OnApplicationFocus(bool focused) { if (!focused) ReleaseCabinControls(); }
    void OnDisable() => ReleaseCabinControls();
    Transform model, placementBounds;
    bool panel, contact, grounded, wheelContactReported;
    float load;
    Rect window = new Rect(32, 80, 290, 310);
    readonly RaycastHit[] hits = new RaycastHit[24];
    readonly System.Collections.Generic.List<MonoBehaviour> markers = new System.Collections.Generic.List<MonoBehaviour>();

    public void Receive(int khz, string message)
    {
        if (frequency == khz) reply = message;
    }

    public override void OnStart(StartState state)
    {
        base.OnStart(state);
        model = Airframe.Install(part);
        if (!model) alert = "Airframe unavailable";
        else Airframe.Pose(model, 0, 0, 0, flap, spoiler, door, gear, spool, 0, 0);
        if(model)placementBounds=model.Find("Gear placement bounds");
        SetupUI();
        if (HighLogic.LoadedSceneIsFlight)
        {
            GameEvents.onVesselChange.Remove(ReleaseCabinOnVesselChange);
            GameEvents.onVesselChange.Add(ReleaseCabinOnVesselChange);
        }
    }

    [KSPEvent(guiActive = true, guiName = "Flight deck")]
    public void Panel() => panel = !panel;
    [KSPEvent(guiActive = true, guiName = "Start / shut down engines")]
    public void Engines() { if (!open && door == 0) engine = !engine; }
    [KSPEvent(guiActive = true, guiName = "Open / close boarding door")]
    public void Boarding()
    {
        if (open || (!engine && CanOpen())) open = !open;
    }
    bool CanOpen() => JetModel.SafeDoor(contact, vessel.srfSpeed, spool, vessel.ctrlState.mainThrottle);
    [KSPEvent(guiActive = true, guiName = "Toggle landing gear")]
    public void Gear() { if (retract || (!contact && !vessel.Landed && !open && door == 0)) retract = !retract; }
    [KSPEvent(guiActive = true, guiName = "Toggle speed brakes")]
    public void SpeedBrakes() => spoilers = !spoilers;
    [KSPEvent(guiActive = true, guiName = "Extend flaps")]
    public void Extend() => detent = Math.Min(4, detent + 1);
    [KSPEvent(guiActive = true, guiName = "Retract flaps")]
    public void RetractFlaps() => detent = Math.Max(0, detent - 1);
    [KSPAction("Toggle landing gear", KSPActionGroup.Gear)]
    public void GearAction(KSPActionParam p) => Gear();

    void OnGUI()
    {
        walk.Draw();
        CockpitGUI();
        if (panel && HighLogic.LoadedSceneIsFlight && vessel == FlightGlobals.ActiveVessel)
            window = GUILayout.Window(GetInstanceID(), window, Draw, "ReVehicles | 737-9");
    }
    void Draw(int id)
    {
        GUILayout.Label(alert + "   N1 " + spool.ToString("P0"));
        if (GUILayout.Button(engine ? "Engine cutoff" : "Engine start")) Engines();
        if (GUILayout.Button(open ? "Close door" : "Open door (parked, engines off)")) Boarding();
        if (GUILayout.Button("Gear " + gear.ToString("P0"))) Gear();
        if (GUILayout.Button("Speed brakes " + spoiler.ToString("P0"))) SpeedBrakes();
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("-")) RetractFlaps();
        GUILayout.Label("Flaps " + flap.ToString("P0"));
        if (GUILayout.Button("+")) Extend();
        GUILayout.EndHorizontal();
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("-")) frequency = Math.Max(118000, frequency - 25);
        GUILayout.Label((frequency / 1000f).ToString("F3") + " MHz");
        if (GUILayout.Button("+")) frequency = Math.Min(136975, frequency + 25);
        GUILayout.EndHorizontal();
        if (GUILayout.Button("Request clearance"))
        {
            reply = Tower == null ? "Tower offline" : "Transmitting";
            Tower?.Transmit(vessel.id, frequency, "REQUEST_CLEARANCE");
        }
        GUILayout.Label(reply);
        GuidancePanel();
        if (GUILayout.Button("Captain seat")) { walk.Show(model,0);panel=false; }
        if (ReVehiclesBridge.HasAirports && GUILayout.Button("ReCivil airports")) OpenAirports();
        if (GUILayout.Button("Aircraft tutorial")) { OpenTutorial();panel=false; }
        if (GUILayout.Button("Explore cabin")) { Explore(); panel = false; }
        if (GUILayout.Button("Close")) panel = false;
        GUI.DragWindow();
    }

    public override void OnUpdate()
    {
        base.OnUpdate();
        if (!model || !HighLogic.LoadedSceneIsFlight || vessel == null) { ReleaseCabinControls(); return; }
        bool allowed = Application.isFocused && OwnsActiveCommand() && !vessel.packed;
        if (!allowed && AutopilotOn) director.Disconnect("Control unavailable");
        if (walk.Seat >= 2 && walk.Seat < part.protoModuleCrew.Count) walk.Stand();
        walk.InputStep(model, allowed, viewKeys);
        if (Time.unscaledTime >= nextRefresh || (walk.Active && !viewWasActive))
        {
            nextRefresh = Time.unscaledTime + .4f;
            Airframe.Refresh(model, part.protoModuleCrew.Count, walk.Active);
            if (walk.Active) Airframe.SetPilotView(model, walk.Seat < 2 ? walk.Seat : -1);
        }
        viewWasActive = walk.Active;
        var c = vessel.ctrlState;
        c = GuidedControls(c);
        Airframe.Pose(model, c.roll, c.pitch, c.yaw, flap, spoiler, door, gear, spool, load, Time.deltaTime);
        Vector3 up = vessel.upAxis;
        Airframe.Instruments(model, (float)vessel.srfSpeed, (float)vessel.altitude, (float)vessel.verticalSpeed,
            JetModel.PitchDegrees(Vector3.Dot(model.forward, up)),
            JetModel.BankDegrees(Vector3.Dot(model.right, up), Vector3.Dot(model.up, up)));
        if(walk.Active)walk.Render();
    }
    bool viewWasActive;

    public override void OnFixedUpdate()
    {
        base.OnFixedUpdate();
        if (!model || !HighLogic.LoadedSceneIsFlight || !vessel || vessel.packed || !part.Rigidbody) return;
        if(placementBounds){
            placementBounds.gameObject.SetActive(false);
            Destroy(placementBounds.gameObject);
            placementBounds=null;
        }
        var rb = part.Rigidbody;
        var c = vessel.ctrlState;
        c = GuidedControls(c);
        float dt = TimeWarp.fixedDeltaTime;
        if (dt <= 0) return;
        Vector3 v = vessel.srf_velocity;
        Vector3 f = model.forward, r = model.right, u = model.up;
        contact = grounded = false;
        if (gear > .99f)
        {
            Wheel(rb, v, f, u, 0, 15.2f, 1f/9, c.yaw);
            Wheel(rb, v, f, u, -2.86f, -1.9f, 4f/9, 0);
            Wheel(rb, v, f, u, 2.86f, -1.9f, 4f/9, 0);
        }
        ReportGroundContact();
        if (!CanOpen() || engine) open = false;
        door = JetModel.Approach(door, open ? 1 : 0, dt, 5);
        gear = JetModel.Approach(gear, retract ? 0 : 1, dt, 8);
        flap = JetModel.Approach(flap, detent * .25f, dt, 24);
        spoiler = JetModel.Approach(spoiler, spoilers ? 1 : 0, dt, 1.4f);
        float rho = (float)vessel.atmDensity;
        if (!vessel.mainBody.atmosphereContainsOxygen || rho < .02f) engine = false;
        spool = JetModel.Approach(spool, engine ? .18f + .82f * c.mainThrottle : 0, dt, 6);
        float thrust = engine ? 260 * spool * spool * Mathf.Clamp01(rho / 1.225f) : 0;
        if (thrust > 0)
        {
            double demand = thrust * JetModel.FuelKgPerKnSecond * dt / 5;
            double supplied = part.RequestResource("LiquidFuel", demand);
            if (supplied < demand * .999) engine = false;
            thrust *= (float)(supplied / demand);
            part.AddThermalFlux(JetModel.HeatKw(supplied, dt));
        }
        float speed = v.magnitude;
        float forward = Vector3.Dot(f, v);
        float alpha = Mathf.Atan2(-Vector3.Dot(v, u), Mathf.Max(.1f, forward));
        float beta = Mathf.Asin(Mathf.Clamp(Vector3.Dot(v, r) / Mathf.Max(.1f, speed), -1, 1));
        float qS = JetModel.DynamicLoad(rho, speed);
        float axialLoad = JetModel.DynamicLoad(rho, Mathf.Max(0, forward));
        float cl = JetModel.Lift(alpha, flap, spoiler);
        float drag = JetModel.Drag(cl, flap, spoiler, gear, alpha);
        float lift = axialLoad * cl;
        load = lift / Mathf.Max(1, (float)vessel.GetTotalMass() * 9.81f);
        rb.AddForce(f * thrust + Vector3.Cross(v, r).normalized * lift
            - qS * (v.normalized * drag + r * (.34f * beta)));
        var w = rb.angularVelocity;
        float rate = 10 / Mathf.Max(30, speed);
        rb.AddTorque(axialLoad * (f * JetModel.RollMoment(c.roll, Vector3.Dot(w, f), rate)
            + r * JetModel.PitchMoment(c.pitch, alpha, Vector3.Dot(w, r), rate)
            + u * JetModel.YawMoment(c.yaw, beta, Vector3.Dot(w, u), rate)));
        alert = alpha > JetModel.StallAngle(flap) && forward > 25 ? "STALL" :
            !contact && vessel.radarAltitude < 150 && vessel.verticalSpeed < -2 && gear < .99f
                ? "GEAR" : door > 0 ? "DOOR" : engine ? "RUN" : "CUTOFF";
    }

    // Follow the stock wheel contract without forcing the vessel situation.
    // Preserve collision-owned ground state during a belly landing.
    void ReportGroundContact()
    {
        if (vessel.GroundContacts == null) return;
        if (grounded && (!wheelContactReported || !part.GroundContact || !vessel.GroundContacts.Contains(part)))
        {
            wheelContactReported = true;
            part.GroundContact = true;
            if (!vessel.GroundContacts.Contains(part)) vessel.GroundContacts.Add(part);
            vessel.checkLanded();
        }
        else if (!grounded && wheelContactReported)
        {
            wheelContactReported = false;
            if (part.PermanentGroundContact || (part.currentCollisions != null && part.currentCollisions.Count > 0)) return;
            part.GroundContact = false;
            vessel.GroundContacts.Remove(part);
            vessel.checkLanded();
        }
    }

    bool IsWheelSurface(Collider surface, Rigidbody body)
    {
        if (!surface || surface.transform.IsChildOf(part.transform)) return false;
        var candidate = body ? body.GetComponentInParent<Part>() : null;
        if (candidate && candidate.vessel == vessel) return false;
        // ReCivil runways and building contacts share terrain layer 15.
        // Inspect the collider's optional marker without a DLL dependency.
        surface.GetComponents(markers);
        for (int i = 0; i < markers.Count; i++)
            if (markers[i] && markers[i].GetType().FullName == "ReCivil.BuildingSurface") return false;
        int layer = surface.gameObject.layer;
        return layer == 15 || !Physics.GetIgnoreLayerCollision(part.gameObject.layer, layer);
    }

    void Wheel(Rigidbody rb, Vector3 velocity, Vector3 f, Vector3 u,
        float x, float y, float share, float steering)
    {
        Vector3 origin = model.TransformPoint(x, -1.7f, y);
        float scale = Mathf.Abs(model.lossyScale.y);
        float d = 1.7f * scale;
        int n = Physics.RaycastNonAlloc(origin, -u, hits, d, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        int nearest = -1;
        for (int i = 0; i < n; i++)
        {
            if (hits[i].rigidbody == rb || hits[i].distance >= d || Vector3.Dot(hits[i].normal, u) < .45f) continue;
            if (!IsWheelSurface(hits[i].collider, hits[i].rigidbody)) continue;
            nearest = i;
            d = hits[i].distance;
        }
        if (nearest < 0) return;
        var hit = hits[nearest];
        var support = hit.rigidbody;
        // Both dynamic bodies are in the same floating frame. For static
        // surfaces use planet-relative motion to avoid frame velocity offsets.
        Vector3 local = support
            ? rb.GetPointVelocity(hit.point) - support.GetPointVelocity(hit.point)
            : velocity + Vector3.Cross(rb.angularVelocity, hit.point - rb.worldCenterOfMass);
        // At design mass, 0.20 m of compression puts the axle at the authored pose.
        float normal = JetModel.NormalForce(share, 1.7f - d / scale, Vector3.Dot(local, hit.normal));
        if (normal <= 0) return;
        contact = true;
        var deck = support ? support.GetComponentInParent<Part>() : null;
        grounded |= !support || (deck && deck.vessel && deck.vessel.LandedOrSplashed);
        float angle = JetModel.Steering(steering, local.magnitude);
        Vector3 ahead = Vector3.ProjectOnPlane(Quaternion.AngleAxis(angle, hit.normal) * f, hit.normal).normalized;
        Vector3 side = Vector3.Cross(ahead, hit.normal);
        bool brake = x != 0 && vessel.ActionGroups[KSPActionGroup.Brakes];
        Vector3 friction = -side * Vector3.Dot(local, side) * .68f
            - ahead * Mathf.Clamp(Vector3.Dot(local, ahead), -1, 1) * (brake ? .65f : .012f);
        var force = normal * (hit.normal + Vector3.ClampMagnitude(friction, .78f));
        rb.AddForceAtPosition(force, hit.point);
        if (support && !support.isKinematic) support.AddForceAtPosition(-force, hit.point);
    }
}
