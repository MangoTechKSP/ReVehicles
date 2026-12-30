using System;

internal static class PassageTests
{
    static void Require(bool ok, Airliner type, string reason)
    {
        if (!ok) throw new InvalidOperationException(type + " passage: " + reason);
    }

    // Points 1 cm inside the aft limit of each installation. Do not derive
    // these from WalkClear: a shortened aisle must fail the route test.
    static float Aft(Airliner type)
    {
        switch (type) {
            case Airliner.Max9: return -13.64f;
            case Airliner.Max8: case Airliner.B738: return -11.29f;
            case Airliner.B739: return -13.90f;
            case Airliner.B737: case Airliner.B733: return -5.45f;
            case Airliner.B734: return -8.49f;
            case Airliner.B735: case Airliner.B736: return -3.06f;
            case Airliner.B732: return -2.71f;
            case Airliner.A318: return -2.844f;
            case Airliner.A319: return -5.244f;
            case Airliner.A319Neo: return -5.24f;
            case Airliner.A320Neo: case Airliner.A320Ceo: return -9.03f;
            case Airliner.A321Ceo: return -15.98f;
            case Airliner.A321Acf: case Airliner.A321Xlr: return -15.93f;
            default: throw new InvalidOperationException("Missing aft limit: " + type);
        }
    }

    static bool Clear(Airliner type, DeckPassage door, float y, float z) =>
        JetModel.WalkClear(type, 0, y, z) && door.Admits(0, y, z);

    // Reproduce CabinView's frame clamp and 40 mm subdivision. In particular,
    // a closed route must come up against the leaf, not a preceding Eye limit.
    static float Walk(Airliner type, DeckPassage door, float from, float to, float height,
                      float speed, int hz, bool blocked = false)
    {
        Require(Clear(type, door, height, from), type, $"invalid start z={from} y={height}");
        float frame = speed * Math.Min(.05f, 1f / hz);
        float step = frame / (int)Math.Ceiling(frame / .04f);
        int direction = Math.Sign(to - from);
        float z = from;
        while (z != to) {
            float next = direction > 0 ? Math.Min(to, z + step) : Math.Max(to, z - step);
            float y = door.Height(height, z, next);
            if (!JetModel.WalkClear(type, 0, y, next))
                throw new InvalidOperationException($"{type} Eye blocked {z}->{next} y={height}->{y} at {speed} m/s, {hz} Hz");
            if (!door.Admits(0, y, next)) {
                Require(blocked && (door.Station - z) * direction > 0 &&
                        Math.Abs(next - door.Station) < .094f, type, $"unexpected stop z={next} y={y}");
                return height;
            }
            z = next;
            height = y;
        }
        Require(!blocked, type, "crossed a closed door");
        return height;
    }

    static void Motion(Airliner type, DeckPassage d, float pilotY)
    {
        Require(!d.Requested && !d.Waiting && d.Travel == 0 && d.Angle == 0, type, "initial state");
        Require(Clear(type, d, pilotY, d.StandZ), type, "pilot trapped at stand point");
        for (int i = -2; i <= 2; i++)
            Require(!d.Admits(i * .12f, pilotY, d.Station), type, "closed leaf bypass");
        d.Toggle();
        Require(!d.Step(0, false, 0, 0) && d.Travel == 0, type, "zero-time animation");
        d.Step(.195f, false, 0, 0);
        float partial = d.Travel;
        Require(Math.Abs(partial - .25f) < .001f && Math.Abs(d.Angle - d.Direction * 89 * .15625f) < .01f,
                type, "opening rate or eased angle");
        d.Toggle();
        Require(d.Travel == partial, type, "jump on reversal");
        d.Step(.078f, false, 0, 0);
        Require(d.Travel > 0 && d.Travel < partial, type, "reversal did not close");
        d.Step(1, false, 0, 0);
        Require(d.Travel == 0, type, "reversal did not settle");

        // A long frame would pass straight through this point without the
        // swept test. Exercise both directions and resume with the eye clear.
        float obstacle = d.Station + d.Direction * .315f;
        for (int i = 0; i < 2; i++) {
            bool opening = i == 0;
            d.Toggle();
            Require(d.Step(2, true, 0, obstacle) && d.Waiting && d.Travel > 0 && d.Travel < 1,
                    type, opening ? "opening pinch" : "closing pinch");
            float held = d.Travel;
            Require(d.Admits(0, pilotY, obstacle) && !d.Step(.05f, true, 0, obstacle) &&
                    d.Waiting && d.Travel == held, type, "leaf crept into the eye");
            d.Step(1, true, 0, d.StandZ);
            Require(!d.Waiting && d.Travel == (opening ? 1 : 0), type, "failed to resume from obstruction");
        }
        d.Toggle();
        d.Step(1, true, 0, d.StandZ);
        Require(d.Requested && d.Travel == 1 && !d.Waiting && d.Angle == d.Direction * 89,
                type, "pilot prevents full opening");
        Require(d.Admits(0, pilotY, d.Wall) && !d.Admits(-.26f, pilotY, d.Wall) &&
                !d.Admits(.26f, pilotY, d.Wall) && !d.Admits(0, d.Header - .05f, d.Wall) &&
                !d.Admits(0, d.Floor + .05f, d.Wall), type, "open frame clearance");
    }

    internal static void Run()
    {
        int aircraft = 0, routes = 0, stops = 0, seats = 0, ramps = 0;
        foreach (Airliner type in Enum.GetValues(typeof(Airliner))) {
            aircraft++;
            var d = new DeckPassage(type);
            bool bus = JetModel.IsAirbus(type);
            float aft = Aft(type), front = bus ? 18.96f : 17.82f, pilotY = bus ? .61f : 1;
            Walk(type, d, aft, d.StandZ, 1, 3.1f, 20, true);
            Walk(type, d, d.StandZ, aft, pilotY, 3.1f, 20, true);
            stops += 2;
            Motion(type, d, pilotY);
            foreach (int hz in new[] { 20, 30, 60, 120 })
                foreach (float speed in new[] { 1.45f, 3.1f }) {
                    foreach (float eye in new[] { .32f, 1f, 1.45f }) {
                        float y = Walk(type, d, aft, front, eye, speed, hz);
                        Walk(type, d, front, aft, y, speed, hz);
                        routes += 2;
                    }
                    Walk(type, d, d.StandZ, aft, pilotY, speed, hz);
                    Walk(type, d, d.StandZ, front, pilotY, speed, hz);
                    routes += 2;
                }
            if (bus) {
                // Manual crouch at the bottom of the legal ramp envelope.
                Walk(type, d, 16.54f, 16.48f, .27f, 1.45f, 60);
                ramps++;
            }
            for (int i = 2; i < JetModel.Capacity(type); i++) {
                Require(JetModel.Seat(type, i, out _, out float z), type, $"seat {i} missing");
                // Sit offsets the head along the actual seat heading. Stand
                // preserves that longitudinal position and returns to x=0.
                z += .13f * (float)Math.Cos(JetModel.SeatYaw(type, i) * Math.PI / 180);
                Walk(type, d, z, d.StandZ, 1, 3.1f, 20);
                seats++;
            }
        }
        Console.WriteLine($"Passage: {aircraft} aircraft, {routes} open routes, {stops} closed stops, " +
                          $"{2 * aircraft} pinch stops, {aircraft} reversals, {ramps} crouched ramp returns, {seats} seat departures.");
    }
}
