using System;
using UnityEngine;

public interface IRVTower
{
    // Implement on the game thread. Frequencies use integer kHz.
    void Transmit(Guid vesselId, int frequency, string message);
}

public sealed class RVJet : ModuleCommand
{
    public static IRVTower Tower { get; set; }
    [KSPField(isPersistant = true)] public int frequency = 118000;
    [KSPField(isPersistant = true)] public bool engine, open, spoilers, retract;
    [KSPField(isPersistant = true)] public int detent;
    [KSPField(isPersistant = true)] public float door, gear = 1, spool, flap, spoiler;
    [KSPField(guiActive = true, guiName = "Annunciator")] public string alert = "Standby";
    [KSPField(guiActive = true, guiName = "COM 1")] public string reply = "No clearance";
    readonly CabinView walk = new CabinView();
    float nextRefresh;
    [KSPEvent(guiActive = true, guiName = "Explore cabin")]
    public void Explore()
    {
        if (vessel == FlightGlobals.ActiveVessel) walk.Toggle(model);
    }
    protected override void OnDestroy()
    {
        walk.Close();
        Airframe.Remove(model);
        base.OnDestroy();
    }
    Transform model;
    bool panel, contact;
    float load;
    Rect window = new Rect(32, 80, 290, 310);
    readonly RaycastHit[] hits = new RaycastHit[24];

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
    public void Gear() { if (!contact && !vessel.Landed && !open && door == 0) retract = !retract; }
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
        if (GUILayout.Button("Explore cabin")) { Explore(); panel = false; }
        if (GUILayout.Button("Close")) panel = false;
        GUI.DragWindow();
    }

    public override void OnUpdate()
    {
        base.OnUpdate();
        if (!model || !HighLogic.LoadedSceneIsFlight || vessel == null) return;
        if (Time.unscaledTime >= nextRefresh || walk.Active)
        {
            nextRefresh = Time.unscaledTime + .4f;
            Airframe.Refresh(model, part.protoModuleCrew.Count, walk.Active);
        }
        walk.Step(vessel == FlightGlobals.ActiveVessel && !MapView.MapIsEnabled);
        var c = vessel.ctrlState;
        Airframe.Pose(model, c.roll, c.pitch, c.yaw, flap, spoiler, door, gear, spool, load, Time.deltaTime);
    }

    public override void OnFixedUpdate()
    {
        base.OnFixedUpdate();
        if (!model || !HighLogic.LoadedSceneIsFlight || !vessel || vessel.packed || !part.Rigidbody) return;
        var rb = part.Rigidbody;
        var c = vessel.ctrlState;
        float dt = TimeWarp.fixedDeltaTime;
        Vector3 v = vessel.srf_velocity;
        Vector3 f = part.transform.up, r = part.transform.right, u = -part.transform.forward;
        contact = false;
        if (gear > .99f)
        {
            Wheel(rb, v, f, r, u, 0, 15.2f, .111f, c.yaw);
            Wheel(rb, v, f, r, u, -2.86f, -1.9f, .4445f, 0);
            Wheel(rb, v, f, r, u, 2.86f, -1.9f, .4445f, 0);
        }
        if (!CanOpen() || engine) open = false;
        door = JetModel.Approach(door, open ? 1 : 0, dt, 5);
        gear = JetModel.Approach(gear, retract ? 0 : 1, dt, 8);
        flap = JetModel.Approach(flap, detent * .25f, dt, 24);
        spoiler = JetModel.Approach(spoiler, spoilers ? 1 : 0, dt, 1.4f);
        float rho = (float)vessel.atmDensity;
        if (!vessel.mainBody.atmosphereContainsOxygen || rho < .02f) engine = false;
        spool = JetModel.Approach(spool, engine ? .18f + .82f * c.mainThrottle : 0, dt, 6);
        float thrust = 260 * spool * spool * Mathf.Clamp01(rho / 1.225f);
        if (thrust > 0)
        {
            double demand = thrust * .016 * dt / 5; // kg per kN s, 5 kg per fuel unit
            double supplied = part.RequestResource("LiquidFuel", demand);
            if (supplied < demand * .999) engine = false;
            thrust *= (float)(supplied / demand);
            part.AddThermalFlux(0.3 * thrust);
        }
        float speed = v.magnitude;
        float forward = Vector3.Dot(f, v);
        float alpha = Mathf.Atan2(-Vector3.Dot(v, u), Mathf.Max(.1f, forward));
        float beta = Mathf.Atan2(Vector3.Dot(v, r), Mathf.Max(.1f, forward));
        float qS = .0005f * rho * JetModel.Area * speed * speed; // kN
        float cl = JetModel.Lift(alpha, flap, spoiler);
        float drag = JetModel.Drag(cl, flap, spoiler, gear, alpha);
        float lift = forward > 0 ? qS * cl : 0;
        load = lift / Mathf.Max(1, (float)vessel.GetTotalMass() * 9.81f);
        rb.AddForce(f * thrust + Vector3.Cross(v, r).normalized * lift
            - qS * (v.normalized * drag + r * (.34f * beta)));
        var w = rb.angularVelocity;
        float rate = 10 / Mathf.Max(30, speed);
        rb.AddTorque(qS * (f * (.95f * c.roll - rate * 16 * Vector3.Dot(w, f))
            - r * (.56f * c.pitch - .95f * alpha + rate * 8 * Vector3.Dot(w, r))
            + u * (.65f * c.yaw + 1.2f * beta - rate * 12 * Vector3.Dot(w, u))));
        alert = alpha > .25f && forward > 25 ? "STALL" :
            !contact && vessel.radarAltitude < 150 && vessel.verticalSpeed < -2 && gear < .99f
                ? "GEAR" : door > 0 ? "DOOR" : engine ? "RUN" : "CUTOFF";
    }

    void Wheel(Rigidbody rb, Vector3 velocity, Vector3 f, Vector3 r, Vector3 u,
        float x, float y, float share, float steering)
    {
        Vector3 origin = part.transform.position + x * r + y * f - 1.7f * u;
        int n = Physics.RaycastNonAlloc(origin, -u, hits, 1.7f, ~0, QueryTriggerInteraction.Ignore);
        float d = 1.7f;
        int nearest = -1;
        for (int i = 0; i < n; i++)
        {
            if (hits[i].rigidbody == rb || hits[i].distance >= d) continue;
            nearest = i;
            d = hits[i].distance;
        }
        if (nearest < 0) return;
        contact = true;
        var hit = hits[nearest];
        Vector3 local = velocity + Vector3.Cross(rb.angularVelocity, hit.point - rb.worldCenterOfMass);
        // At design mass, 0.20 m of compression puts the axle at the authored pose.
        float normal = share * Mathf.Clamp(3532 * (1.7f - d) - 780 * Vector3.Dot(local, hit.normal), 0, 3200);
        float angle = steering * Mathf.Lerp(40, 3, velocity.magnitude / 35);
        Vector3 ahead = Vector3.ProjectOnPlane(Quaternion.AngleAxis(angle, hit.normal) * f, hit.normal).normalized;
        Vector3 side = Vector3.Cross(ahead, hit.normal);
        bool brake = x != 0 && vessel.ActionGroups[KSPActionGroup.Brakes];
        Vector3 friction = -side * Vector3.Dot(local, side) * .68f
            - ahead * Mathf.Clamp(Vector3.Dot(local, ahead), -1, 1) * (brake ? .65f : .012f);
        rb.AddForceAtPosition(normal * (hit.normal + Vector3.ClampMagnitude(friction, .78f)), hit.point);
    }
}
