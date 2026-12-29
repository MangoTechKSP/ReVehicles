using System;

internal static class ModelTests
{
    static void Check(bool ok, string name)
    {
        if (!ok) throw new InvalidOperationException(name);
    }
    static void Near(double actual, double expected, double tolerance, string name)
    {
        Check(Math.Abs(actual - expected) <= tolerance, name);
    }
    static void CheckFlex()
    {
        foreach(float dt in new[]{.01f,.02f,.04f,.125f}){
            var response=new JetModel.WingResponse();
            float max=0;
            for(int i=0;i<5/dt;i++){
                response.Step(706,0,dt);
                max=Math.Max(max,response.left);
                Near(response.left,response.right,1e-6,"symmetric wing load");
            }
            Near(response.left,.679,.002,"one-g reference displacement");
            Check(max>.75 && max<1.02,"bounded transient overshoot");
            for(int i=0;i<5/dt;i++)response.Step(706,-890,dt);
            Check(response.left>response.right+.26f,"right roll unloads right wing");
            for(int i=0;i<5/dt;i++)response.Step(0,0,dt);
            Near(response.left,-.14,.001,"left wing returns to ground droop");
            Near(response.right,-.14,.001,"right wing returns to ground droop");
            for(int i=0;i<200;i++){
                response.Step(9000*(i%2==0?1:-1),-10000,dt);
                Check(Math.Abs(response.left)<3.1&&Math.Abs(response.right)<3.1,"bounded flex response");
            }
        }
        for(int i=-100;i<=100;i++)for(int k=0;k<=20;k++){
            float roll=i*.01f,lever=k*.05f;
            float l=JetModel.Spoiler(lever,roll,-1),r=JetModel.Spoiler(lever,roll,1);
            Check(l>=0&&r>=0&&l<=1&&r<=1,"spoiler limits");
            Near(l,JetModel.Spoiler(lever,-roll,1),1e-5,"mirrored roll");
            if(Math.Abs(roll)>.08f)Check((r-l)*roll>0,"roll authority through full speed brake");
        }
        Near(JetModel.Aileron(1,1),20,.001,"up aileron");
        Near(JetModel.Aileron(1,-1),-15,.001,"down aileron");
        Console.WriteLine("PASS: 4221 spoiler combinations, differential ailerons, elastic response at four time steps");
    }
    static void CheckGear()
    {
        float nose = JetModel.NormalForce(1f / 9, .2f, 0);
        float main = JetModel.NormalForce(4f / 9, .2f, 0);
        Near(nose + 2 * main, 72 * 9.81, .1, "loaded weight, kN");
        Near(nose * 15.2 - main * 2 * 1.9, 0, .01, "ground pitch balance");
        Check(JetModel.NormalForce(1, .01f, 5) == 0, "no wheel suction");
        Check(JetModel.NormalForce(1, .2f, -30) == 3200, "strut load limit");
        Check(JetModel.Steering(1, 4) > JetModel.Steering(1, 60), "high-speed steering");
        Near(JetModel.Steering(1, 8), -JetModel.Steering(-1, 8), .001, "steering symmetry");
        // Vertical drop in SI units. Integrate the combined three-wheel reaction.
        foreach (float dt in new[] { .01f, .02f, .04f })
        {
            float compression = 0, descent = 1.8f;
            for (int i = 0; i < 5 / dt; i++)
            {
                float reaction = compression < 0 ? 0 : JetModel.NormalForce(1, compression, -descent);
                descent += (9.81f - reaction / 72) * dt;
                compression += descent * dt;
                Check(compression < .45f, "touchdown ground clearance");
            }
            Near(compression, .2, .001, "settled strut");
            Near(descent, 0, .001, "damped touchdown");
        }
    }
    static void CheckFlight()
    {
        Near(JetModel.PitchDegrees(.5f), 30, .001, "nose-up positive");
        Near(JetModel.PitchDegrees(1.00001f), 90, .001, "rounding at vertical");
        Near(JetModel.BankDegrees(-.5f, .8660254f), 30, .001, "right bank");
        Near(JetModel.BankDegrees(.5f, -.8660254f), -150, .001, "inverted bank");
        Check(JetModel.RollMoment(1, 0, 1) < 0, "right wing drops");
        Check(JetModel.PitchMoment(1, 0, 0, 1) < 0, "nose rises");
        Check(JetModel.YawMoment(1, 0, 0, 1) > 0, "nose turns right");
        foreach (float w in new[] { -1f, -.05f, .05f, 1f })
        {
            Check(w * JetModel.RollMoment(0, w, .2f) < 0, "roll damping");
            Check(w * JetModel.PitchMoment(0, 0, w, .2f) < 0, "pitch damping");
            Check(w * JetModel.YawMoment(0, 0, w, .2f) < 0, "yaw damping");
        }
        Near(JetModel.DynamicLoad(1.225f, 100), 777.875, .001, "dynamic pressure times area in kN");
        Near(JetModel.DynamicLoad(0, 200), 0, 0, "vacuum");
        Near(JetModel.DynamicLoad(1, 20), 4 * JetModel.DynamicLoad(1, 10), .001, "quadratic scaling");
        Near(JetModel.HeatKw(.02, .02f), JetModel.HeatKw(.04, .04f), .0001, "thermal power invariance");
        Near(JetModel.HeatKw(0, .02f), 0, 0, "no heat without fuel");
        Near(JetModel.HeatKw(1, 0), 0, 0, "paused heat");
        Check(JetModel.StallAngle(1) < JetModel.StallAngle(0), "flap-dependent stall");
    }
    static void CheckCabin()
    {
        float x, z;
        Check(!JetModel.PassengerSeat(1, out x, out z), "pilot is not a passenger");
        Check(!JetModel.PassengerSeat(180, out x, out z), "manifest end");
        var coordinates = new System.Collections.Generic.HashSet<Tuple<float,float>>();
        for (int index = 2; index < 180; index++)
        {
            Check(JetModel.PassengerSeat(index, out x, out z), "known manifest seat");
            Check(coordinates.Add(Tuple.Create(x, z)), "unique seat");
            Check((index % 2 == 0 ? x < 0 : x > 0), "alternating sides");
            Check(JetModel.ClearEye(0, 1, z + .13f), "stand in aisle");
            Check(!JetModel.ClearEye(x, .65f, z), "walking cannot intersect seat");
        }
        Near(x, 1.515, .001, "last window seat");
        Near(z, -11.34, .001, "last row");
        for (int i = -1360; i <= 1780; i++)
            Check(JetModel.ClearEye(0, 1, i * .01f), "continuous centre route");
        Check(JetModel.ClearEye(1.2f, .84f, 15), "forward galley");
        Check(JetModel.ClearEye(-1.2f, .84f, -13), "rear galley");
        Check(!JetModel.ClearEye(-1.2f, 1.26f, -13), "rear roof");
        Check(!JetModel.ClearEye(.72f, .82f, 17.4f), "pilot head");
        Check(JetModel.ClearEye(.72f, 1, 17.4f), "cockpit traverse");
        Check(!JetModel.ClearEye(0, .9f, 17.99f), "glareshield");
    }
    static void Main()
    {
        CheckCabin();
        CheckFlight();
        Near(JetModel.DragCredit(false,500,140),0,1e-6,"wind delta is additive");
        Near(JetModel.DragCredit(true,500,0),0,1e-6,"zero measured load");
        Near(JetModel.DragCredit(true,500,-20),0,1e-6,"tailwind");
        Near(JetModel.DragCredit(true,500,5),.01,1e-6,"partial body replacement");
        Near(JetModel.DragCredit(true,500,150),.021,1e-6,"protect wing drag");
        Near(JetModel.DragCredit(true,0,10),0,1e-6,"parked replacement");
        Near(JetModel.DragCredit(true,300,float.NaN),0,1e-6,"missing load");
        var map=new SeatMap<string>();
        map.Assign(new[]{"-1","7","7b","1","191","179"},p=>int.Parse(p.TrimEnd('b')));
        Check(map[0]=="-1"&&map[1]=="1"&&map[2]=="7b"&&map[3]=="191"&&map[4]==null&&map[7]=="7"&&map[179]=="179","preserve valid seat numbers");
        map.Assign(new[]{"179"},int.Parse);
        Check(map[7]==null&&map[0]==null&&map[179]=="179"&&map[-1]==null&&map[180]==null,"transfer clears old seats");
        map.Clear();
        Check(map[179]==null,"no stale seats");
        int[] oldSlots={0,3,5,7,8};
        for(int k=0;k<oldSlots.Length;k++)Check(JetModel.RestoreFlaps(k,false)==oldSlots[k],"legacy flap migration");
        float[] labels={0,1,2,5,10,15,25,30,40};
        for(int k=0;k<9;k++){
            float t=JetModel.FlapTarget(k);
            Near(JetModel.FlapPosition(t,false),k/8f,1e-6,"lever position");
            Near(JetModel.FlapPosition(t,true),labels[k],1e-5,"flap indication");
            Near(JetModel.Leading(t,true),k==0?0:1,1e-6,"inboard leading edge");
            Near(JetModel.Leading(t,false),k==0?0:k<7?.62:1,1e-5,"slat schedule");
        }
        CheckFlex();
        CheckGear();
        Check(JetModel.EntryMask(-1,true)==15&&JetModel.EntryMask(-1,false)==0,"migrate door commands");
        Check(JetModel.EntryMask(42,false)==10,"ignore high bits");
        for(int mask=0;mask<16;mask++)for(int i=0;i<4;i++){
            int bit=1<<i;
            Check(JetModel.SelectEntry(mask,i,true)==(mask^bit),"one door per command");
            Check(JetModel.SelectEntry(mask,i,false)==(mask&~bit),"must permit closing");
            float t=0;
            for(int tick=0;tick<251;tick++)t=JetModel.LeafStep(t,mask,i,.02f);
            Near(t,(mask&bit)==0?0:1,1e-5,"leaf travel");
            for(int tick=0;tick<251;tick++)t=JetModel.LeafStep(t,0,i,.02f);
            Near(t,0,1e-5,"automatic closure");
        }
        Check(JetModel.SafeDoor(true, 0, 0, 0), "parked");
        Check(!JetModel.SafeDoor(false, 0, 0, 0), "airborne");
        Check(!JetModel.SafeDoor(true, .5, 0, 0), "taxi");
        Check(!JetModel.SafeDoor(true, 0, .5f, 0), "running");
        Check(!JetModel.SafeDoor(true, 0, 0, .5f), "throttle applied");
        Check(JetModel.Lift(.45f, 0, 0) < JetModel.Lift(.25f, 0, 0), "stall");
        Check(JetModel.Lift(0, 1, 0) > JetModel.Lift(0, 0, 0), "flap lift");
        Check(JetModel.Lift(0, 0, 1) < JetModel.Lift(0, 0, 0), "spoiler dump");
        for (int i = -315; i <= 315; i++)
        for (int f = 0; f <= 10; f++)
        {
            float cl = JetModel.Lift(i * .01f, f * .1f, 0);
            Check(Math.Abs(cl) <= 2.48f, "lift envelope");
            Check(JetModel.Drag(cl, f * .1f, 0, 0, i * .01f) > 0, "positive drag");
        }
        float position = 0;
        for (int i = 0; i < 100; i++) position = JetModel.Approach(position, 1, .02f, 4);
        Check(Math.Abs(position - .5f) < .001, "actuator rate");
        Check(JetModel.Approach(position, 0, 12, 4) == 0, "actuator stop");
        Console.WriteLine("PASS: 178 seat coordinates, aisle and deck bounds, axes, air loads, rate damping, thermal power, landing balance and drops, steering, door interlocks, 6941 polar samples, stall, devices, actuator travel");
    }
}
