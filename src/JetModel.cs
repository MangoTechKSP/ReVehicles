using System;

internal static class JetModel
{
    // Engineering estimates for the prototype, not certified flight data.
    internal const float Area = 127f;
    // SI surface-relative velocity, metric tonnes, kN and kN m throughout.
    internal static float DynamicLoad(float density, float speed,bool neo=false) =>
        .0005f * Math.Max(0, density) * (neo?NeoArea:Area) * speed * speed;

    internal static float PitchDegrees(float forwardUp) =>
        (float)(Math.Asin(Math.Max(-1, Math.Min(1, forwardUp))) * 180 / Math.PI);

    internal static float BankDegrees(float rightUp, float topUp) =>
        (float)(Math.Atan2(-rightUp, topUp) * 180 / Math.PI);

    // Positive KSP roll raises the left wing. Positive torque about the
    // model's +Z (longitudinal) axis raises the right wing, hence the minus.
    internal static float RollMoment(float roll, float omegaForward, float rate) =>
        -.95f * roll - rate * 16 * omegaForward;
    internal static float PitchMoment(float pitch, float alpha, float omegaRight, float rate) =>
        -.56f * pitch + .95f * alpha - rate * 8 * omegaRight;
    internal static float YawMoment(float yaw, float beta, float omegaUp, float rate) =>
        .65f * yaw + 1.2f * beta - rate * 12 * omegaUp;

    // Positive roll lifts the port wing. Superimpose roll assist on speed
    // brake deployment, preserving differential authority at both stops.
    internal static float Spoiler(float lever,float roll,float side)
    {
        float assist=side*Math.Sign(roll)*Math.Max(0,Math.Abs(roll)-.075f)/.925f;
        return Math.Max(0,Math.Min(1,lever+.49f*assist));
    }
    internal static float Aileron(float roll,float side) =>
        roll*side*(roll*side>0?20:15);

    // First vertical bending mode of each semispan. Units: kN, kN m,
    // metres, seconds. Stiffness, damping and lever arm are estimates.
    internal struct WingResponse
    {
        internal float left,right;
        float leftSpeed,rightSpeed;
        static void Integrate(ref float tip,ref float speed,float target,float dt)
        {
            const float omega=10.05f,damping=.33f;
            speed+=dt*(omega*omega*(target-tip)-2*damping*omega*speed);
            tip+=dt*speed;
        }
        internal void Step(float lift,float rollMoment,float seconds)
        {
            float delta=rollMoment/7.1f;
            float l=Math.Max(-.98f,Math.Min(1.95f,(lift-delta)*.00116f-.14f));
            float r=Math.Max(-.98f,Math.Min(1.95f,(lift+delta)*.00116f-.14f));
            float dt=Math.Min(.25f,Math.Max(0,seconds));
            int steps=Math.Max(1,(int)Math.Ceiling(dt/.005f));
            for(int i=0;i<steps;i++){
                Integrate(ref left,ref leftSpeed,l,dt/steps);
                Integrate(ref right,ref rightSpeed,r,dt/steps);
            }
        }
    }

    internal static float Steering(float command, float speed) =>
        command * (3 + 37 / (1 + .014f * speed * speed));
    internal static float NormalForce(float share, float compression, float outwardSpeed) =>
        share * Math.Max(0, Math.Min(3200, 3532 * compression - 780 * outwardSpeed));

    // Engineering assumptions for two LEAP-class engines. Only a small part
    // of fuel power reaches the airframe. KSP integrates kW over the step.
    internal const float FuelKgPerKnSecond = .016f;
    internal static double HeatKw(double consumedUnits, float dt) =>
        dt > 0 ? consumedUnits * 5 * 43000 * .00045 / dt : 0;

    internal static float StallAngle(float flap) => (1.53f + .94f * flap - .26f - 1.08f * flap) / 5.1f;

    // Same left/right alternation as the occupied seat manifest.
    // A320-251N common coordinates. The local +Z origin remains the 737
    // tooling datum. The part root is moved to the supported mass centre.
    internal const float NeoCenter=3.35f+12.64f/9;
    internal const float NeoArea=122.6f,NeoThrust=241.28f;
    // Stations in model metres. Keep the static nose-wheel load at 1/9.
    internal const float BoeingNose=16.97f, Max8Main=1.37f, Max9Main=-.20f;
    internal const float Max8Center=Max8Main+(BoeingNose-Max8Main)/9;
    internal const float Max9Center=Max9Main+(BoeingNose-Max9Main)/9;
    // Two LEAP-1B27 engines, EASA E.115 p. 7, 12,471 daN each at takeoff.
    internal const float Max8Thrust=249.42f;
    internal static float Center(bool airbus,bool max8)=>airbus?NeoCenter:max8?Max8Center:Max9Center;
    internal static float NoseStation(bool airbus)=>airbus?15.99f:BoeingNose;
    internal static float MainStation(bool airbus,bool max8)=>airbus?3.35f:max8?Max8Main:Max9Main;
    internal static float TakeoffThrust(bool airbus,bool max8)=>airbus?NeoThrust:max8?Max8Thrust:260f;
    internal static int Capacity(bool airbus,bool max8)=>airbus?176:max8?MaxEightSeats.Capacity:180;
    internal static int PremiumRows(bool airbus,bool max8)=>airbus?0:max8?(MaxEightSeats.FirstEconomy-2)/4:4;
    internal static readonly string[] AirbusPositions={"0","1","2","3","FULL"};
    internal static float NeoRow(int row)=>14.543f-row*.751f-(row>=11?.132f:0)-(row>=12?.106f:0);
    internal static float NeoSlat(float travel)
    {
        travel=Math.Max(0,Math.Min(1,travel));
        float[] pos=neoSlat;
        return Stage(pos,travel);
    }
    static readonly float[] neoSlat={0,18f/27,22f/27,22f/27,1};
    static readonly float[] neoFlap={0,10,15,20,40};
    static float Stage(float[] values,float t){
        float v=Math.Max(0,Math.Min(1,t))*4;
        int i=Math.Min(3,(int)v);
        return values[i]+(values[i+1]-values[i])*(v-i);
    }
    internal static float NeoTrailing(float travel)=>Stage(neoFlap,travel);

    // Follow the forward vestibule floor while preserving manual eye height.
    internal static float WalkHeight(float y,float from,float to)
    {
        float Drop(float z)=>.34f*Math.Max(0f,Math.Min(1f,(z-16.52f)/.843f));
        return Math.Max(.27f,Math.Min(1.45f,y+Drop(from)-Drop(to)));
    }

    internal static bool NeoEye(float x,float y,float z)
    {
        x=Math.Abs(x);
        if(z< -9.04f||z>18.97f||y>1.45f||y<.07f)return false;
        if(z>=17.363f)return x<=.93f&&y<.699f&&y>.204f&&(z<=18.06f||x<=.205f||y>.61f);
        if(z>16.52f)return x<.29f&&y>.26f&&y<1.08f;
        if(y<.32f)return false;
        if(z>=15.50f||z< -7.86f)return x<1.46f&&(x<.58f||y<1.07f);
        return x<.202f;
    }
    internal static bool Seat(bool airbus,bool max8,int index,out float x,out float z)=>
        !airbus&&max8?MaxEightSeats.Seat(index,out x,out z):Seat(airbus,index,out x,out z);
    internal static bool Seat(bool airbus,int index,out float x,out float z)
    {
        if(!airbus)return PassengerSeat(index,out x,out z);
        x=z=0;
        if(index<2||index>=176)return false;
        x=(index%2==0?-1:1)*(.554f+(index-2)/2%3*.5f);
        z=NeoRow((index-2)/6);
        return true;
    }
    internal static bool PassengerSeat(int index, out float x, out float z)
    {
        x = z = 0;
        if (index < 2 || index >= 180) return false;
        bool premium = index < 18;
        int n = index - (premium ? 2 : 18);
        int columns = premium ? 2 : 3;
        int row = n / (2 * columns), col = n / 2 % columns;
        x = (index % 2 == 0 ? -1 : 1) * (premium ? .69f + .69f * col : .535f + .49f * col);
        z = premium ? 13.55f - 1.05f * row : 9.2f - .79f * row;
        return true;
    }

    // Local eye clearance in metres. Keep the centre route continuous
    // between the seat rows, galleys, centre pedestal and overhead console.
    internal static bool Max8Eye(float x,float y,float z)
    {
        // Include a full 155 mm sprint step in the partition clearance.
        if(z>=MaxEightSeats.FrontBulkhead+.12f)return ClearEye(x,y,z);
        x=Math.Abs(x);
        if(z< -11.30f||y<.32f||y>1.45f)return false;
        if(z>16.92f)return x<.30f&&y>=.53f&&y<=1.025f;
        if(z>=15.44f||z<= -10.19f)return x<1.34f&&(x<.58f||y<1.05f);
        return x<=.195f;
    }
    internal static bool ClearEye(float x, float y, float z)
    {
        x = Math.Abs(x);
        if (z < -13.65f || z > 17.83f || y < .32f || y > 1.45f) return false;
        if (z >= 15.9f)
        {
            if (x > .95f || y > 1.025f || y < .53f) return false;
            if (z > 16.93f && x > .21f && y < .94f) return false;
            return true;
        }
        if (z > 15.53f) return x < .30f && y <= 1.03f;
        if (z >= 14.49f || z < -12.32f) return x < 1.34f && (x < .58f || y < 1.05f);
        return x <= .195f;
    }
    // The detent label, physical flap travel and high-lift force fraction
    // are separate. Travel times and deflections remain engineering estimates.
    internal static readonly string[] Positions={"UP","1","2","5","10","15","25","30","40"};
    static readonly float[] travel={0,.105f,.164f,.25f,.367f,.5f,.645f,.75f,1};
    static readonly float[] trailing={0,1,2,5,10,15,25,30,40};
    internal static int RestoreFlaps(int saved,bool modern)
    {
        if(modern)return Math.Max(0,Math.Min(8,saved));
        return saved<=0?0:saved==1?3:saved==2?5:saved==3?7:8;
    }
    internal static float FlapTarget(int slot)=>travel[Math.Max(0,Math.Min(8,slot))];
    internal static float FlapPosition(float v,bool degrees)
    {
        v=Math.Max(0,Math.Min(1,v));
        int i=1;
        while(i<8&&v>travel[i])i++;
        float t=(v-travel[i-1])/(travel[i]-travel[i-1]);
        return degrees?trailing[i-1]+t*(trailing[i]-trailing[i-1]):(i-1+t)/8;
    }
    internal static float Leading(float v,bool inboard)
    {
        float smooth(float t){t=Math.Max(0,Math.Min(1,t));return t*t*(3-2*t);}
        float outboard=smooth(v/travel[1]);
        return inboard?outboard:.62f*outboard+.38f*smooth((v-travel[6])/(travel[7]-travel[6]));
    }
    // Bits 0..3 map to L1, L2, R1 and R2. A negative mask is a linked-door save.
    internal static int EntryMask(int stored,bool legacyOpen) =>
        stored<0 ? (legacyOpen?15:0) : stored&15;
    internal static int SelectEntry(int mask,int index,bool permitOpen)
    {
        if(index<0||index>3)return mask;
        int bit=1<<index;
        if((mask&bit)!=0)return mask&~bit;
        return permitOpen?mask|bit:mask;
    }
    internal static float LeafStep(float value,int mask,int index,float dt) =>
        Approach(value,(mask&(1<<index))==0?0:1,dt,5);
    internal static bool SafeDoor(bool landed, double speed, float spool, float throttle) =>
        landed && speed < 0.5 && spool < 0.02f && throttle < 0.01f;

    internal static float Lift(float alpha, float flap, float spoiler)
    {
        float demand = 0.26f + 5.1f * alpha + 1.08f * flap;
        float peak = demand >= 0 ? 1.53f + 0.94f * flap : 1.12f;
        float excess = Math.Max(0, Math.Abs(demand) - peak);
        return Math.Sign(demand) * Math.Min(peak, Math.Abs(demand))
            * (1 - 0.64f * spoiler) / (1 + 0.75f * excess);
    }

    // DynamicLoad is q * S in kN. Only credit an observed opposing force
    // within the baseline parasite term. Wind deltas retain their sign.
    internal const float BodyDrag=.021f;
    internal static float DragCredit(bool replaced,float load,float opposingKn)
    {
        if(!replaced || !(load>1e-5f) || !(opposingKn>0) || float.IsInfinity(opposingKn))return 0;
        return Math.Min(BodyDrag,opposingKn/load);
    }
    internal static float Drag(float cl, float flap, float spoiler, float gear, float alpha) =>
        BodyDrag + 0.045f * cl * cl + 0.095f * flap * flap + 0.11f * spoiler
        + 0.019f * gear + 0.52f * (float)Math.Pow(Math.Sin(alpha), 2);

    internal static float Approach(float current, float target, float dt, float seconds)
    {
        float step = dt / seconds;
        return current + Math.Max(-step, Math.Min(step, target - current));
    }
}

// Keep explicit seat assignments, even after an EVA or a transfer leaves a
// hole in the manifest. Place duplicates and legacy indices in unused seats.
internal sealed class SeatMap<T> where T:class
{
    readonly T[] assigned=new T[180];
    readonly T[] pending=new T[180];
    internal T this[int i]=>i>=0&&i<assigned.Length?assigned[i]:null;
    internal void Clear()=>System.Array.Clear(assigned,0,assigned.Length);
    internal void Assign(System.Collections.Generic.IList<T> crew,System.Func<T,int> seat,int capacity=180)
    {
        Clear();
        capacity=System.Math.Max(0,System.Math.Min(assigned.Length,capacity));
        int n=0;
        for(int i=0;i<crew.Count&&i<capacity;i++){
            var p=crew[i];
            if(p==null)continue;
            int index=seat(p);
            if(index>=0&&index<capacity&&assigned[index]==null)assigned[index]=p;
            else pending[n++]=p;
        }
        int j=0;
        for(int i=0;i<n;i++){
            while(assigned[j]!=null)j++;
            assigned[j]=pending[i];
            pending[i]=null;
        }
    }
}
