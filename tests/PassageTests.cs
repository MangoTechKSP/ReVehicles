using System;

internal static class PassageTests
{
    static void Require(bool ok, Airliner type, string reason)
    {
        if(!ok){
            string message=type+" passage: "+reason;
            Console.Error.WriteLine(message);
            throw new InvalidOperationException(message);
        }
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
            case Airliner.B752: return -15.78f;
            case Airliner.B753: return Boeing757Long.Z(46.54f);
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
            Require(JetModel.WalkClear(type,0,y,next),type,$"eye blocked {z}->{next} y={height}->{y} at {speed} m/s, {hz} Hz");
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

    static void JumboPassage(Airliner t)
    {
        bool eight=t==Airliner.B748;
        float Z(float station)=>eight?IntercontinentalSeats.WorldZ(JumboSeats.Nose-station):JumboSeats.Nose-station;
        float Reference(float z)=>eight?IntercontinentalSeats.ReferenceZ(z):z;
        var door=new DeckPassage(t);
        Require(!door.Admits(0,3.65f,door.Station)&&door.Admits(-1.35f,.91f,door.Station),t,"two separate decks");
        // The closed flight-deck door must not impede either main aisle.
        // The forward cross aisle also passes under the projected door leaf.
        for(int side=-1;side<=1;side+=2){
            for(int i=0;i<=5552;i++){
                float station=2.43f+i*.01f,z=Z(station);
                float aisle=side*(station<9.5f?JumboSeats.FirstPath(station):1.35f);
                Require(JetModel.WalkClear(t,aisle,.91f,z)&&door.Admits(aisle,.91f,z),t,"lower aisle");
            }
            foreach(float station in new[]{9.50f,18.8f,30.61f,40.74f,55.14f}){
                float z=Z(station);
                for(int i=0;i<=240;i++){
                    float aisle=side*i*.01f;
                    Require(JetModel.WalkClear(t,aisle,.91f,z)&&door.Admits(aisle,.91f,z),t,"lower cross aisle");
                }
            }
        }
        Require(JetModel.WalkClear(t,-1.45f,.91f,Z(18.8f))&&JetModel.WalkClear(t,0,3.65f,door.StandZ),t,"camera entry");
        Require(!JumboSeats.Eye(-.78f,.91f,JumboSeats.Nose-21.5f)&&
            !JumboSeats.Eye(-.78f,3.65f,JumboSeats.Nose-19.9f),t,"no flat shortcut across the stairs");
        door.Toggle();door.Step(2,false,0,0);
        float[] x={-1.45f,-.78f,-.78f,-.78f,-.78f,0,0,0,0};
        float[] d={18.8f,18.8f,19.55f,22.12f,22.55f,22.55f,15.45f,9,7.485f};
        for(int steps=30;steps<=100;steps+=10){
            float y=.91f,z=Z(d[0]);
            for(int k=1;k<=16;k++){
                int a=k<=8?k-1:17-k,b=k<=8?k:16-k;
                int n=1+(int)(Math.Max(Math.Abs(x[b]-x[a]),Math.Abs(d[b]-d[a]))*steps);
                for(int j=1;j<=n;j++){
                    float u=(float)j/n,px=x[a]+(x[b]-x[a])*u;
                    float next=Z(d[a]+(d[b]-d[a])*u);
                    y=JumboSeats.WalkHeight(px,y,Reference(z),Reference(next));z=next;
                    Require(JetModel.WalkClear(t,px,y,z)&&door.Admits(px,y,z),t,"stair "+px+" "+y+" "+z);
                }
                if(k==8)Require(Math.Abs(y-3.65f)<.001f,t,"upper floor");
            }
            Require(Math.Abs(y-.91f)<.001f,t,"main floor");
        }
        for(int i=2;i<JetModel.Capacity(t);i++){
            JetModel.Seat(t,i,out _,out float z);
            float aisle=eight?IntercontinentalSeats.Aisle(i):JumboSeats.Aisle(i);
            float floor=eight?IntercontinentalSeats.Floor(i):JumboSeats.Floor(i);
            Require(JetModel.WalkClear(t,aisle,floor+1.39f,z),t,"stand "+JetModel.SeatLabel(t,i));
        }
        Console.WriteLine(JetModel.Title(t)+": "+(JetModel.Capacity(t)-2)+
            " stand points, two aisles, five crossings, eight stair round trips and isolated flight deck door.");
    }
    static void Walk767(Airliner type)
    {
        bool shorter=type==Airliner.B762;
        float Z(float d)=>shorter?Boeing767Short.Z(d):Boeing767.Z(d);
        var door=new DeckPassage(type);
        float vestibule=Z(5.70f),forward=shorter?21.66f:24.73f;
        Walk(type,door,vestibule,door.StandZ,.94f,3.1f,20,true);
        Walk(type,door,door.StandZ,vestibule,.94f,3.1f,20,true);
        Motion(type,door,.94f);
        foreach(int hz in new[]{20,30,60,120}){
            float height=Walk(type,door,vestibule,forward,.94f,3.1f,hz);
            Walk(type,door,forward,vestibule,height,3.1f,hz);
        }
        for(int s=-1;s<=1;s+=2){
            for(int i=0;i<=(shorter?3284:3912);i++){
                float z=Z(5.70f+i*.01f);
                Require(JetModel.WalkClear(type,s*.963f,.94f,z)&&door.Admits(s*.963f,.94f,z),type,"aisle "+z);
            }
            foreach(float station in shorter?new[]{5.70f,13.68f,35.82f,37.71f}:new[]{5.70f,14.84f,18.65f,42.23f,44.11f}){
                float z=Z(station);
                for(int i=0;i<=97;i++)
                    Require(JetModel.WalkClear(type,s*i*.01f,.94f,z),type,"cross-aisle "+station);
            }
        }
        int capacity=JetModel.Capacity(type);
        for(int i=2;i<capacity;i++){
            JetModel.Seat(type,i,out _,out float z);
            float aisle=shorter?Boeing767Short.Aisle(i):Boeing767Seats.Aisle(i);
            Require(JetModel.WalkClear(type,aisle,.94f,z),type,"stand "+JetModel.SeatLabel(type,i));
        }
        Console.WriteLine(JetModel.Title(type)+": "+(capacity-2)+" stand points, two continuous aisles, cross-cabin routes and flight deck access.");
    }

    static void Walk777(Airliner type)
    {
        bool shorter=type==Airliner.B772;
        int capacity=JetModel.Capacity(type);
        var door=new DeckPassage(type);
        float Z(float d)=>shorter?Boeing772.Z(d):Boeing777.Z(d);
        float front=shorter?6.75f:6.74f,vestibule=Z(front),pilot=shorter?Boeing772.PilotZ:Boeing777Seats.PilotZ;
        Walk(type,door,vestibule,door.StandZ,.91f,3.1f,20,true);
        Walk(type,door,door.StandZ,vestibule,.91f,3.1f,20,true);
        Motion(type,door,.91f);
        foreach(int hz in new[]{20,30,60,120}){
            float y=Walk(type,door,vestibule,pilot,.91f,3.1f,hz);
            Walk(type,door,pilot,vestibule,y,3.1f,hz);
        }
        float[] cross=shorter?new[]{6.75f,17.07f,36.33f,49.54f}:new[]{6.74f,17.07f,32.92f,46.46f,59.67f};
        for(int s=-1;s<=1;s+=2){
            int length=shorter?4561:5650;
            for(int i=0;i<=length;i++){
                float z=Z(front+i*.01f);
                Require(JetModel.WalkClear(type,s*Boeing777Seats.AisleX,.94f,z),type,"cabin aisle "+z);
            }
            foreach(float station in cross){
                float z=Z(station);
                for(int i=0;i<117;i++)Require(JetModel.WalkClear(type,s*i*.01f,.94f,z),type,"crossing "+station);
            }
        }
        for(int i=2;i<capacity;i++){
            JetModel.Seat(type,i,out float x,out float z);
            Require(JetModel.WalkClear(type,Math.Sign(x)*Boeing777Seats.AisleX,.94f,z),type,"stand "+JetModel.SeatLabel(type,i));
        }
        Console.WriteLine(JetModel.Title(type)+": "+(capacity-2)+" stand points, two aisles, "+cross.Length+" crossings and flight deck access.");
    }

    static void Walk787(Airliner type)
    {
        bool shortBody=type==Airliner.B788,stretch=type==Airliner.B78X;
        var passage=new DeckPassage(type);
        float entry=Boeing789.Z(6.30f),stand=passage.StandZ;
        Walk(type,passage,entry,stand,1.11f,3.1f,20,true);
        Walk(type,passage,stand,entry,1.11f,3.1f,20,true);
        Motion(type,passage,1.11f);
        foreach(int hz in new[]{20,30,60,120}){
            float y=Walk(type,passage,entry,Boeing789Seats.PilotZ,1.11f,3.1f,hz);
            Walk(type,passage,Boeing789Seats.PilotZ,entry,y,3.1f,hz);
        }
        foreach(int side in new[]{-1,1}){
            for(int i=0;i<=(stretch?5210:shortBody?4090:4680);i++)
                Require(JetModel.WalkClear(type,side*Boeing789Seats.Aisle,1.11f,Boeing789.Z(6.30f+i*.01f)),
                    type,"787 continuous aisle");
            foreach(float station in stretch?new[]{6.30f,21.41f,38.48f,55.14f}:shortBody?new[]{6.30f,15.32f,32.39f,43.56f}:new[]{6.30f,18.36f,35.43f,49.66f})
                for(int i=0;i<=103;i++)Require(JetModel.WalkClear(type,side*i*.01f,1.13f,Boeing789.Z(station)),
                    type,"787 door crossing");
        }
        int capacity=JetModel.Capacity(type);
        for(int i=2;i<capacity;i++){
            JetModel.Seat(type,i,out _,out float z);
            float aisle=stretch?Boeing78XSeats.SeatAisle(i):shortBody?Boeing788Seats.SeatAisle(i):Boeing789Seats.SeatAisle(i);
            Require(JetModel.WalkClear(type,aisle,1.13f,z),type,"787 seat stand "+JetModel.SeatLabel(type,i));
        }
        Console.WriteLine(JetModel.Title(type)+": "+(capacity-2)+" stand points, two aisles, four crossings and flight deck access.");
    }

    static void WalkConcorde()
    {
        const Airliner type=Airliner.Concorde;
        var d=new DeckPassage(type);
        float aft=ConcordeSystems.Aft+.02f;
        float eye=ConcordeSystems.Floor(aft)+1.36f;
        Walk(type,d,aft,d.StandZ,eye,3.1f,20,true);
        Motion(type,d,ConcordeSystems.Floor(d.StandZ)+1.36f);
        foreach(int hz in new[]{20,30,60,120}){
            float h=Walk(type,d,aft,ConcordeSystems.Pilot,eye,2.4f,hz);
            Walk(type,d,ConcordeSystems.Pilot,aft,h,2.4f,hz);
        }
        for(int i=ConcordeSystems.FlightCrew;i<ConcordeSystems.Capacity;i++){
            ConcordeSystems.Seat(i,out _,out float z);
            Require(JetModel.WalkClear(type,0,ConcordeSystems.Floor(z)+1.36f,z),type,"Concorde aisle from seat");
        }
        Console.WriteLine("Concorde: both cabins, 100 stand points and both directions through the flight deck door.");
    }

    static void Walk333()
    {
        const Airliner type=Airliner.A333;
        var passage=new DeckPassage(type);
        float entry=Airbus333.Z(5.85f),eye=Airbus333.Floor(entry)+1.35f;
        Walk(type,passage,entry,passage.StandZ,eye,3.1f,20,true);
        Motion(type,passage,eye);
        foreach(int hz in new[]{20,30,60,120}){
            float y=Walk(type,passage,entry,Airbus333Seats.PilotZ,eye,3.1f,hz);
            Walk(type,passage,Airbus333Seats.PilotZ,entry,y,3.1f,hz);
        }
        foreach(int side in new[]{-1,1}){
            for(float station=5.85f;station<Airbus333Seats.AftWall;station+=.02f){
                float z=Airbus333.Z(station);
                Require(JetModel.WalkClear(type,side*Airbus333Seats.Aisle,Airbus333.Floor(z)+1.35f,z),type,"A330 aisle continuity");
            }
            foreach(float station in new[]{5.85f,17.74f,35.96f,50.96f})
                for(int i=0;i<=124;i++){
                    float z=Airbus333.Z(station);
                    Require(JetModel.WalkClear(type,side*i*.01f,Airbus333.Floor(z)+1.35f,z),type,"A330 crossing");
                }
        }
        for(int i=2;i<Airbus333Seats.Capacity;i++){
            Airbus333Seats.Seat(i,out _,out float z);
            Require(JetModel.WalkClear(type,Airbus333Seats.StandX(i),Airbus333.Floor(z)+1.35f,z),type,"A330 seat stand");
        }
        Console.WriteLine("A330-300: 282 stand points, two aisles, four crossings and flight deck access.");
    }

    internal static void Run()
    {
        int aircraft = 0, routes = 0, stops = 0, seats = 0, ramps = 0;
        foreach (Airliner type in Enum.GetValues(typeof(Airliner))) {
            if(JetModel.IsJumbo(type)){
                JumboPassage(type);
                continue;
            }
            if(JetModel.Is777(type)){Walk777(type);continue;}
            if(JetModel.Is787(type)){Walk787(type);continue;}
            if(type==Airliner.Concorde){WalkConcorde();continue;}
            if(type==Airliner.A333){Walk333();continue;}
            if(type==Airliner.A388){
                for(int i=2;i<A388Seats.Capacity;i++){
                    var place=A388Seats.Seat(i);
                    Require(JetModel.WalkClear(type,place.Aisle,place.Y+1.37f,place.Z),type,"38A passenger aisle");
                }
                for(int i=0;i<=80;i++){
                    float x=A388Seats.LowerAisle*(1-i/80f);
                    Require(A388Seats.Clear(x,Airbus380.MainFloor+1.39f,Airbus380.Z(7.89f)),type,"forward landing to aisle");
                }
                for(int i=0;i<=120;i++){
                    float flightStep=6.36f+1.35f*i/120;
                    float level=A388Seats.WalkHeight(0,Airbus380.PilotFloor+1.39f,6.36f,flightStep);
                    Require(A388Seats.Clear(0,level,Airbus380.Z(flightStep)),type,"flight deck steps");
                }
                foreach(bool rearStair in new[]{false,true}){
                    float start=rearStair?A388Seats.AftStart:A388Seats.FrontStart,end=rearStair?A388Seats.AftEnd:A388Seats.FrontEnd;
                    float y=Airbus380.MainFloor+1.39f,old=start;
                    for(int i=1;i<=120;i++){
                        float next=start+(end-start)*i/120f,x=A388Seats.StairX(rearStair,i/120f);
                        y=A388Seats.WalkHeight(x,y,old,next);
                        Require(A388Seats.Clear(x,y,Airbus380.Z(next)),type,"38A stair passage");
                        old=next;
                    }
                    Require(Math.Abs(y-Airbus380.UpperFloor-1.39f)<.004f,type,"38A stair vertical clearance");
                    for(int i=119;i>=0;i--){
                        float next=start+(end-start)*i/120f,x=A388Seats.StairX(rearStair,i/120f);
                        y=A388Seats.WalkHeight(x,y,old,next);
                        Require(A388Seats.Clear(x,y,Airbus380.Z(next)),type,"38A return passage");
                        old=next;
                    }
                    Require(Math.Abs(y-Airbus380.MainFloor-1.39f)<.004f,type,"38A stair descent");
                }
                Console.WriteLine("A380-841: 469 seat departures and two stair runs.");
                continue;
            }
            if(JetModel.Is767(type)){Walk767(type);continue;}
            aircraft++;
            var d = new DeckPassage(type);
            bool bus = JetModel.IsAirbus(type);
            float aft = Aft(type), front = type==Airliner.B753?20.75f+Boeing757Long.NoseShift:type==Airliner.B752?20.75f:bus?18.96f:17.82f, pilotY = bus ? .61f : 1;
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
            if(JetModel.Is757(type)){
                bool longJet=type==Airliner.B753;
                for(int exit=0;exit<(longJet?12:8);exit++){
                    float z=longJet?Boeing757Long.Z(Boeing757Long.Entry(exit)):Boeing757.Z(Boeing757.Entry(exit));
                    Walk(type,d,z,d.StandZ,.93f,1.45f,60);
                    if(exit<8)for(int i=0;i<=30;i++)
                        Require(JetModel.WalkClear(type,(longJet?Boeing757Long.Side(exit):Boeing757.Side(exit))*i*.05f,.93f,z),type,"exit vestibule "+exit);
                }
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
