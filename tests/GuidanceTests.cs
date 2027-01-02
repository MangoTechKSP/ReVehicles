#if RV_GUIDANCE_TESTS
using System;

internal static class GuidanceTests
{
    const float Deg = 57.29578f;
    static void Require(bool ok, string label)
    {
        if(!ok){
            Console.Error.WriteLine(label);
            throw new InvalidOperationException(label);
        }
    }
    static RVGuidance.Sample Steady(float speed, float rho, float mass, Airliner type=Airliner.Max9,
        float flap=0,float gear=0)
    {
        float cl = mass * 9.81f / JetModel.DynamicLoad(rho, speed,type);
        float alpha = JetModel.IsJumbo(type)?JumboModel.TrimAlpha(cl,flap):type==Airliner.A388?Airbus380.Trim(cl,flap):type==Airliner.A333?Airbus333.Trim(cl,flap):JetModel.Is787(type)?Boeing789.Trim(cl,flap):JetModel.Is777(type)?Boeing777.Trim(cl,flap):JetModel.Is767(type)?Boeing767.Trim(cl,flap):JetModel.Is757(type)?Boeing757.Trim(cl,flap):(cl - .26f) / 5.1f;
        return new RVGuidance.Sample {
            Type=type, Height = 2200, Clearance = 1900, Speed = speed, Density = rho, Heading = 355,
            Weight = mass * 9.81f, Powered = true, Alpha = alpha, Pitch = alpha * Deg,
            AirSpeed = speed, AxialSpeed = speed * (float)Math.Cos(alpha), Mach = speed / 330, Gear = gear, Flap = flap
        };
    }
    // Point-mass longitudinal dynamics and coordinated turn. The roll and
    // pitch torques use the production aerodynamic model, with estimated
    // effective inertias. Not a substitute for testing the Unity rigidbody.
    static void Wind(ref RVGuidance.Sample s, float horizontalAir, float north, float east, float up)
    {
        float angle = s.Heading / Deg;
        s.AlongWind = (float)(north*Math.Cos(angle) + east*Math.Sin(angle));
        s.CrossWind = (float)(east*Math.Cos(angle) - north*Math.Sin(angle));
        s.UpWind = up;
        float along = horizontalAir+s.AlongWind;
        s.Speed = (float)Math.Sqrt(along*along+s.CrossWind*s.CrossWind);
        float verticalAir = s.Vertical-up;
        s.AirSpeed = (float)Math.Sqrt(horizontalAir*horizontalAir+verticalAir*verticalAir);
        s.Mach = s.AirSpeed/330;
        s.Alpha = s.Pitch/Deg-(float)Math.Atan2(verticalAir,horizontalAir);
        s.AxialSpeed = s.AirSpeed*(float)Math.Cos(s.Alpha)*(float)Math.Cos(s.Beta);
    }
    static float maxHeight, maxSpeed, maxHeading, maxRate, maxBank;
    static void Flight(float dt, float v, float density, float mass, int direction,
        float north = 0, float east = 0, float up = 0, bool variableStep = false, Airliner type=Airliner.Max9,
        float climbMetres=0,float flap=0,float gear=0,float sound=330)
    {
        bool jumbo=JetModel.IsJumbo(type);
        bool eight=type==Airliner.B748;
        bool b757=JetModel.Is757(type);
        bool b753=type==Airliner.B753,b767=JetModel.Is767(type),short767=type==Airliner.B762;
        bool b777=JetModel.Is777(type),b789=JetModel.Is787(type),a333=type==Airliner.A333,a388=type==Airliner.A388,twin=b757||b767||b777||b789||a333;
        var s = Steady(v, density, mass,type,flap,gear);
        float horizontalAir = v;
        s.Pitch -= Deg * (float)Math.Atan2(up,v);
        Wind(ref s,horizontalAir,north,east,up);
        if(jumbo||twin||a388)s.Mach=s.AirSpeed/sound;
        var ap = new RVGuidance();
        var cmd = new RVGuidance.Command { Throttle = .45f, Pitch = s.Alpha * .95f / .56f };
        ap.Engage(s, cmd);
        Require(ap.Active && ap.Speed == s.Speed && ap.Altitude == 2200 && ap.Heading == 355, type+" initial capture at "+v+" m/s: "+ap.Status);
        ap.Alt(climbMetres>0?climbMetres:direction*100);
        ap.Hdg(direction * 30);
        ap.Spd(direction * 5);
        float spool = .18f + .82f * cmd.Throttle;
        float[] engines=jumbo||a388?new[]{spool,spool,spool,spool}:twin?new[]{spool,spool}:null;
        float surfacePitch=cmd.Pitch,surfaceRoll=0;
        float lastPitch = cmd.Pitch, lastRoll = 0, lastLever = cmd.Throttle;
        float elapsed=0,peakClimb=0,heightAt60=0;
        if(climbMetres>0){
            Require(Math.Abs(s.AlongWind)<.01f&&Math.Abs(s.CrossWind-direction*20)<.01f,"initial wind normal to heading");
            Require(Math.Abs(ap.Altitude-2200-climbMetres)<.01f,"full climb target accepted");
        }
        for (int i=0; elapsed < 145; i++,elapsed+=dt)
        {
            if(variableStep) dt = i%3 == 0 ? .08f : i%3 == 1 ? .01f : .02f;
            ap.Step(s,dt);
            Require(ap.Active, type+" disconnected at "+v+" m/s (test speed): "+ap.Status);
            cmd = ap.Output;
            Require(Math.Abs(cmd.Roll-lastRoll) <= 1.701f*dt && Math.Abs(cmd.Pitch-lastPitch) <= 1.251f*dt
                && Math.Abs(cmd.Throttle-lastLever) <= .281f*dt, "slew rate");
            Require(cmd.Throttle >= 0 && cmd.Throttle <= 1 && Math.Abs(cmd.Pitch) <= .85f &&
                Math.Abs(cmd.Roll) <= .75f && Math.Abs(cmd.Yaw) <= .35f, "bounded commands");
            lastPitch = cmd.Pitch; lastRoll = cmd.Roll; lastLever = cmd.Throttle;
            float speed = s.AirSpeed;
            float qS = JetModel.DynamicLoad(s.Density,speed,s.Type);
            float axial = qS*(float)Math.Pow(Math.Cos(s.Alpha),2);
            float rate = 10/speed;
            surfaceRoll=JetModel.Approach(surfaceRoll,cmd.Roll,dt,.22f);
            surfacePitch=JetModel.Approach(surfacePitch,cmd.Pitch,dt,.21f);
            float l=a333?Airbus333.Spoiler(0,surfaceRoll,-1,s.Flap,false):b789?Boeing789.Spoiler(0,surfaceRoll,-1,false):b777?Boeing777.Spoiler(0,surfaceRoll,-1,false):b767?Boeing767.Spoiler(0,surfaceRoll,-1,false):twin?Boeing757.Spoiler(0,surfaceRoll,-1,false):JetModel.Spoiler(0,surfaceRoll,-1);
            float r=a333?Airbus333.Spoiler(0,surfaceRoll,1,s.Flap,false):b789?Boeing789.Spoiler(0,surfaceRoll,1,false):b777?Boeing777.Spoiler(0,surfaceRoll,1,false):b767?Boeing767.Spoiler(0,surfaceRoll,1,false):twin?Boeing757.Spoiler(0,surfaceRoll,1,false):JetModel.Spoiler(0,surfaceRoll,1);
            float mix=.8f*surfaceRoll+.2f*(r-l)/.49f;
            float cl = jumbo?JumboModel.Lift(s.Alpha,s.Flap,(l+r)*.5f):
                a388?Airbus380.Lift(s.Alpha,s.Flap,(l+r)*.5f):a333?Airbus333.Lift(s.Alpha,s.Flap,(l+r)*.5f):b789?Boeing789.Lift(s.Alpha,s.Flap,(l+r)*.5f):b777?Boeing777.Lift(s.Alpha,s.Flap,(l+r)*.5f):b767?Boeing767.Lift(s.Alpha,s.Flap,(l+r)*.5f):b757?Boeing757.Lift(s.Alpha,s.Flap,(l+r)*.5f):JetModel.Lift(s.Alpha,0,(l+r)*.5f);
            float drag = qS*(jumbo?JumboModel.Drag(cl,s.Flap,(l+r)*.5f,s.Gear,s.Alpha,s.Mach,eight):
                a388?Airbus380.Drag(cl,s.Flap,(l+r)*.5f,s.Gear,s.Alpha,s.Mach):a333?Airbus333.Drag(cl,s.Flap,(l+r)*.5f,s.Gear,s.Alpha,s.Mach):type==Airliner.B78X?Boeing78X.Drag(cl,s.Flap,(l+r)*.5f,s.Gear,s.Alpha,s.Mach):type==Airliner.B788?Boeing788.Drag(cl,s.Flap,(l+r)*.5f,s.Gear,s.Alpha,s.Mach):b789?Boeing789.Drag(cl,s.Flap,(l+r)*.5f,s.Gear,s.Alpha,s.Mach):b777?Boeing777.Drag(cl,s.Flap,(l+r)*.5f,s.Gear,s.Alpha,s.Mach,type==Airliner.B772):b767?Boeing767.Drag(cl,s.Flap,(l+r)*.5f,s.Gear,s.Alpha,s.Mach,short767):b757?Boeing757.Drag(cl,s.Flap,(l+r)*.5f,s.Gear,s.Alpha,s.Mach,b753):
                JetModel.Drag(cl,0,(l+r)*.5f,0,s.Alpha,s.Type));
            float thrust=0;
            if(a388){
                for(int j=0;j<4;j++){
                    engines[j]=JetModel.Approach(engines[j],.205f+.795f*cmd.Throttle,dt,7.4f);
                    thrust+=Airbus380.Thrust(engines[j],density,s.Mach);
                }
            }else if(jumbo){
                for(int j=0;j<4;j++){
                    engines[j]=JumboModel.Spool(j,engines[j],true,cmd.Throttle,dt);
                    thrust+=JumboModel.EngineThrust(engines[j],density,s.Mach,eight);
                }
            }else if(twin){
                for(int j=0;j<engines.Length;j++){
                    engines[j]=JumboModel.Spool(j+1,engines[j],true,cmd.Throttle,dt);
                    thrust+=a333?Airbus333.Thrust(engines[j],density,s.Mach):type==Airliner.B78X?Boeing78X.Thrust(engines[j],density,s.Mach):type==Airliner.B788?Boeing788.Thrust(engines[j],density,s.Mach):b789?Boeing789.Thrust(engines[j],density,s.Mach):type==Airliner.B772?Boeing772.Thrust(engines[j],density,s.Mach):b777?Boeing777.Thrust(engines[j],density,s.Mach):b767?Boeing767.Thrust(engines[j],density,s.Mach,short767):Boeing757.Thrust(engines[j],density,s.Mach,b753);
                }
            }else{
                spool = JetModel.Approach(spool,.18f+.82f*cmd.Throttle,dt,6);
                thrust = JetModel.TakeoffThrust(s.Type)*spool*spool*density/1.225f;
            }
            float path = (float)Math.Atan2(s.Vertical-up,horizontalAir);
            float lift = axial*cl;
            float verticalLift = lift*(float)Math.Cos(s.Bank/Deg);
            float rollScale=JetModel.SpanRatio(s.Type);
            if(jumbo)s.RollRate-=dt*Deg*axial*JumboModel.RollMoment(mix,-s.RollRate/Deg,rate)/(mass*75);
            else s.RollRate -= dt*Deg*axial*JetModel.RollMoment(mix,-s.RollRate/Deg,rate)/(mass*14*rollScale*rollScale);
            // Scale the reference longitudinal inertia by length squared.
            float scale=s.Type==Airliner.A319Neo?JetModel.A319Length/42.12f:s.Type==Airliner.A318?JetModel.A318Length/42.12f:s.Type==Airliner.B732?JetModel.OriginalLength/42.12f:s.Type==Airliner.B736?JetModel.SixLength/42.12f:s.Type==Airliner.B735?JetModel.FiveLength/42.12f:s.Type==Airliner.B734?JetModel.FourLength/42.12f:s.Type==Airliner.B733?JetModel.ClLength/42.12f:s.Type==Airliner.B739?JetModel.ErLength/42.12f:s.Type==Airliner.A319?JetModel.A319Length/42.12f:JetModel.LongBus(s.Type)?44.51f/42.12f:s.Type==Airliner.B737?JetModel.SevenLength/42.12f:1;
            if(a388)scale=Airbus380.Length/42.12f;
            if(a333)scale=Airbus333.Length/42.12f;
            if(b789)scale=(type==Airliner.B78X?Boeing78X.Length:type==Airliner.B788?Boeing788.Length:Boeing789.Length)/42.12f;
            if(b777)scale=(type==Airliner.B772?Boeing772.Length:Boeing777.Length)/42.12f;
            if(b767)scale=(short767?Boeing767Short.Length:Boeing767.Length)/42.12f;
            if(b757)scale=(b753?Boeing757Long.Length:Boeing757.Length)/42.12f;
            float pitchInertia=mass*80*(scale*scale);
            if(jumbo){
                float length=(eight?Intercontinental.Length:JumboModel.Length)/42.12f;
                pitchInertia=mass*80*length*length;
            }
            s.PitchRate-=dt*Deg*axial*JetModel.PitchMoment(s.Type,surfacePitch,s.Alpha,-s.PitchRate/Deg,rate,axial,mass)/pitchInertia;
            s.Bank += s.RollRate*dt;
            s.Pitch += s.PitchRate*dt;
            s.Heading = RVGuidance.Wrap(s.Heading+dt*Deg*lift*(float)Math.Sin(s.Bank/Deg)/(mass*horizontalAir));
            s.YawRate = Deg*9.81f*(float)Math.Sin(s.Bank/Deg)/horizontalAir;
            horizontalAir += dt*(thrust*(float)Math.Cos(s.Pitch/Deg)-drag*(float)Math.Cos(path)-verticalLift*(float)Math.Sin(path))/mass;
            s.Vertical += dt*((thrust*(float)Math.Sin(s.Pitch/Deg)+verticalLift*(float)Math.Cos(path)-drag*(float)Math.Sin(path))/mass-9.81f);
            s.Height += s.Vertical*dt;
            if(climbMetres>0){
                peakClimb=Math.Max(peakClimb,s.Vertical);
                if(elapsed<60)heightAt60=s.Height;
                Require(s.Alpha<JetModel.StallAngle(0)&&s.AxialSpeed>90,"clean climb margin");
            }
            s.Clearance = s.Height-300;
            Wind(ref s,horizontalAir,north,east,up);
            if(jumbo||twin||a388)s.Mach=s.AirSpeed/sound;
            maxRate = Math.Max(maxRate,Math.Abs(s.Vertical));
            maxBank = Math.Max(maxBank,Math.Abs(s.Bank));
        }
        if(climbMetres>0){
            Require(peakClimb>5&&heightAt60>2200+.80f*climbMetres,"positive climb and progress through 60 s");
            Console.WriteLine("A319neo MTOW crosswind={0} m/s, dt={1:F2}, gain at 60 s={2:F1} m, peak climb={3:F2} m/s",
                20*direction,dt,heightAt60-2200,peakClimb);
        }
        maxHeight = Math.Max(maxHeight,Math.Abs(ap.Altitude-s.Height));
        maxSpeed = Math.Max(maxSpeed,Math.Abs(ap.Speed-s.Speed));
        maxHeading = Math.Max(maxHeading,Math.Abs(RVGuidance.HeadingError(ap.Heading,s.Heading)));
        Console.WriteLine("{9} dt={0}, rho={1}, wind N/E/U={2}/{3}/{4}, GS={5:F2}, ALT={6:F2}, HDG={7:F2}, VS={8:F2}",
            dt,density,north,east,up,s.Speed,s.Height,s.Heading,s.Vertical,type);
        Require(Math.Abs(ap.Altitude-s.Height)<3 && Math.Abs(s.Vertical)<.35f, "altitude capture");
        Require(Math.Abs(ap.Speed-s.Speed)<1.0f, "speed capture");
        Require(Math.Abs(RVGuidance.HeadingError(ap.Heading,s.Heading))<.5f, "heading capture");
    }
    static void JumboChecks()
    {
        var ap=new RVGuidance();
        const Airliner type=Airliner.B744;
        var cruise=Steady(252,.38f,320,type);
        cruise.Mach=.85f;
        ap.Engage(cruise,new RVGuidance.Command());
        Require(ap.Active&&ap.Speed==252,"747 cruise Mach capture");
        ap.Spd(1000);
        Require(ap.Speed>260&&ap.Speed<266,"747 high-altitude Mach buffer");
        cruise.Mach=.93f;
        Require(!ap.Safe(cruise)&&ap.Status=="OVERSPEED","747 stop at MMO");
        var fast=Steady(190,1.225f,320,type);
        Require(!ap.Safe(fast)&&ap.Status=="OVERSPEED","747 low-altitude VMO");
        fast=Steady(156,1.225f,320,type,0,.5f);
        Require(!ap.Safe(fast)&&ap.Status=="GEAR VLO","747 gear transit limit");
        fast.Gear=1;
        Require(ap.Safe(fast),"747 fully extended gear limit");
        fast=Steady(170,1.225f,320,type,0,1);
        Require(!ap.Safe(fast)&&ap.Status=="GEAR VLE","747 gear extended overspeed");
        var approach=Steady(81,1.225f,275,type,1,1);
        ap.Engage(approach,new RVGuidance.Command());
        Require(ap.Active,"747 approach acceptance");
        ap.Spd(1000);
        Require(Math.Abs(ap.Speed-174/1.9438445f)<.15f,"747 flap 30 CAS buffer");
        approach.Powered=false;
        Require(!ap.Safe(approach)&&ap.Status=="No thrust","747 asymmetric power disengagement");
        approach=Steady(94,1.225f,275,type,1,1);
        Require(!ap.Safe(approach)&&ap.Status=="FLAP VFE","747 flap 30 overspeed");
        var marginal=Steady(100,1.225f,396.893f,type);
        Require(!ap.Safe(marginal),"747 clean heavy low axial margin");
        var slats=Steady(115,1.225f,375,type,1f/6);
        slats.Alpha=JumboModel.StallAngle(slats.Flap)-.01f;
        Require(!ap.Safe(slats)&&ap.Status=="Stall margin","747 raw first detent stall threshold");
        foreach(float tick in new[]{.01f,.02f,.04f,.08f})
        foreach(int turn in new[]{-1,1}){
            Flight(tick,144,.96f,396.893f,turn,type:type);
            Flight(tick,252,.38f,320,turn,type:type,sound:296.47f);
            Flight(tick,105,1.15f,310,turn,-5,10,1,false,type,flap:4f/6);
            Flight(tick,81,1.225f,275,turn,type:type,flap:1,gear:1);
        }
        Console.WriteLine("PASS 32 747-400 altitude, heading and speed trials, CAS limits, Mach, stall and power gates");
    }

    static void ConcordeEnvelope()
    {
        const Airliner type=Airliner.Concorde;
        foreach(float tick in new[]{.01f,.02f,.04f,.08f})
        foreach(float mach in new[]{.45f,.78f,1.45f,2.02f}){
            float speed=mach*302, density=mach<1?.65f:mach<1.9f?.280f:.135f;
            var sample=Steady(speed,density,mach<1?148:121,type);
            sample.Mach=mach;sample.Height=mach<1?5100:mach<1.9f?12400:16600;sample.Clearance=sample.Height-290;
            sample.Alpha=ConcordeSystems.TrimAlpha(sample.Weight/JetModel.DynamicLoad(density,speed,type),mach);
            sample.AxialSpeed=speed*(float)Math.Cos(sample.Alpha);
            sample.Pitch=sample.Alpha*Deg;
            var ap=new RVGuidance();
            ap.Engage(sample,new RVGuidance.Command{Throttle=.60f});
            Require(ap.Active,"Concorde capture Mach "+mach+": "+ap.Status);
            ap.Hdg(15);ap.Alt(70);ap.Spd(3);
            for(float t=0;t<2;t+=tick){
                ap.Step(sample,tick);
                Require(ap.Active&&ap.Output.Throttle>=0&&ap.Output.Throttle<=1&&Math.Abs(ap.Output.Pitch)<=.85f,"Concorde bounded hold Mach "+mach);
            }
            sample.Mach=2.06f;
            Require(!ap.Safe(sample)&&ap.Status=="OVERSPEED","Concorde Mach cutout");
        }
        // Sweep through the dry/augmented handoffs, including the last
        // dry sample before .95. Solve the axial lift balance at each step.
        foreach(float tonnes in new[]{135f,156f,175f})
        foreach(float entry in new[]{.35f,.48f,.70f}){
            float sound=entry>.6f?320:295;
            int last=entry==.48f?2020:1070;
            float worst=float.MaxValue,at=0;
            for(int k=800;k<=last;k++){
                float m=k*.001f;
                float density=entry==.48f?entry-.34f*ConcordeSystems.Unit((m-1)/1.02f):entry;
                float q=JetModel.DynamicLoad(density,sound*m,Airliner.Concorde);
                bool wet=ConcordeSystems.Reheat(true,1,1,m);
                float thrust=4*ConcordeSystems.Thrust(1,density,m,wet);
                float alpha=0;
                for(int i=0;i<7;i++)
                    alpha=ConcordeSystems.TrimAlpha((tonnes*9.81f-thrust*(float)Math.Sin(alpha))/
                        (q*(float)Math.Pow(Math.Cos(alpha),2)),m);
                float lift=ConcordeSystems.Lift(alpha,m);
                float net=thrust*(float)Math.Cos(alpha)-q*ConcordeSystems.Drag(lift,alpha,m,0,0);
                if(net<worst){worst=net;at=m;}
                Require(net>0&&alpha<ConcordeSystems.Stall,"Concorde acceleration "+tonnes+" t M"+m+" margin "+net);
            }
            Console.WriteLine($"PASS Concorde {last-799} trim points rho {entry} {tonnes} t, minimum {worst:F1} kN at M{at:F3}");
        }
        const float rho=.142f,speed2=594.0f,mach2=2.02f,mass=142;
        float qS=JetModel.DynamicLoad(rho,speed2,Airliner.Concorde), cl=mass*9.81f/qS;
        float trim=ConcordeSystems.TrimAlpha(cl,mach2);
        var drag=qS*ConcordeSystems.Drag(cl,trim,mach2,0,0);
        Require(4*ConcordeSystems.Thrust(1,rho,mach2,false)>drag&&mass*9.81f/drag>6,"Concorde dry Mach 2 cruise");
        Console.WriteLine("PASS Concorde hold capture, altitude-dependent speed limits and dry Mach 2 thrust margin");
    }

    static void MaxControlChecks()
    {
        foreach(var type in new[]{Airliner.Max8,Airliner.Max9}){
            var m=new MaxModes{Block=false,Right=true,FdLeft=false,FdRight=true};
            Require(m.Director&&m.Right&&!m.Block,"Independent right director");
            m.FdRight=false;
            Require(!m.Director,"Both flight directors off");
            m.Tune(MaxKey.CourseL,1,0,0,0,0);
            m.Tune(MaxKey.CourseR,-1,0,0,0,0);
            Require(m.CourseL==1&&m.CourseR==359,"Course independence");
            m.Tune(MaxKey.Heading,1,359,0,0,0);
            m.Tune(MaxKey.Altitude,1,0,2345,0,0);
            Require(m.Heading==0&&m.Altitude==2400,"Heading wrap / altitude preselect");
            for(int i=0;i<21;i++)m.Tune(MaxKey.Vertical,1,0,0,0,0);
            Require(m.Vertical==1100,"V/S two-rate detents");
            m.Tune(MaxKey.Vertical,-1,0,0,0,0);
            m.Tune(MaxKey.Vertical,-1,0,0,0,0);
            Require(m.Vertical==950,"V/S step below 1000");
            m.VerticalMode=true;
            Require(m.Climb(-100,-6)==0&&m.Climb(400,8)<5&&m.Climb(4,.31f)==.31f,"Vertical capture / direction");
            m.Climb(1,.04f);
            Require(!m.VerticalMode,"V/S capture");
            m.ResetSelections();
            var s=Steady(151,.94f,63,type);
            var a=new RVGuidance();
            s.AlongWind=-11;s.CrossWind=6;s.Speed=(float)Math.Sqrt(140*140+36);
            float cas=JetModel.CalibratedKnots(JetModel.EquivalentKnots(s.AirSpeed,s.Density),s.Mach);
            m.Tune(MaxKey.Speed,1,0,0,cas,s.Mach);
            float command=RVGuidance.MaxGroundTarget(s,m);
            Require(command>s.Speed&&command<s.Speed+1.2f,"IAS select with crosswind");
            m.Tune(MaxKey.Change,1,0,0,cas,s.Mach);
            Require(m.Mach>=40&&m.Knots<0,"Mach changeover");
            float tas=330*m.Mach*.01f;
            Require(Math.Abs(RVGuidance.MaxGroundTarget(s,m)-Math.Sqrt((tas-11)*(tas-11)+36))<.03,"Mach conversion");
            m.Tune(MaxKey.Change,1,0,0,cas,s.Mach);
            Require(m.Mach<0&&Math.Abs(m.Knots-cas)<5,"Back to IAS");
            m.Heading=30;m.Altitude=9400;m.VerticalMode=true;m.Vertical=400;
            a.Engage(s,new RVGuidance.Command{Throttle=.71f});
            a.Step(s,.02f,.43f,m);
            m.CaptureMissing(s.Height,s.Heading,cas);
            for(int i=0;i<30;i++)a.Step(s,.02f,.43f,m);
            Require(m.Altitude==9400&&m.Heading==30&&m.VerticalMode,"Panel selections survive capture and repeated steps");
            Require(a.Active&&a.Heading==30&&Math.Abs(a.Altitude-9400/MaxModes.Feet)<.01f&&
                a.Output.Throttle==.43f&&a.PathCue>0&&a.PathCue<1,"Manual power under CMD");
            a.Step(s,.02f,null,m);
            Require(Math.Abs(a.Output.Throttle-.43f)<.006f,"A/T tracking on re-arm");
            m.Vertical=-3600;m.Altitude=800;
            a.Step(s,.02f,null,m);
            Require(a.PathCue< -6&&!m.RateLimited,"MAX selected descent can exceed 1800 ft/min");
            m.Vertical=-7000;
            a.Step(s,.02f,null,m);
            Require(a.PathCue> -9&&m.RateLimited,"MAX V/S limit annunciation");
            m.VerticalMode=false;m.Mach=-1;m.Knots=-1;m.GroundMode=true;
            a.Spd(-5);a.Step(s,.02f,null,m);
            Require(m.GroundKnots==(int)Math.Round(a.Speed*1.943844f),"GS follows ground command");
            m.Tune(MaxKey.Speed,1,0,0,cas,s.Mach);
            Require(!m.GroundMode&&m.Knots>=100,"Knob exits GS mode");
            m.CaptureAltitude(s.Height);
            a.Step(s,.02f,null,m);
            Require(!m.VerticalMode&&Math.Abs(a.Altitude-s.Height)<.2f,"ALT HLD");
            s.Override=true;a.Step(s,.02f,null,m);
            Require(!a.Active,"MAX override");
            m.ResetSelections();m.CaptureMissing(s.Height,s.Heading,cas);
            Require(m.Altitude==7218&&m.Heading==355&&Math.Abs(m.Knots-cas)<.6f,"Hold captures current state");
        }
        Console.WriteLine("PASS MAX 8 and 9 MCP, speed conversion, V/S, ALT HLD and A/T transfer");
    }

    static void Main()
    {
        MaxControlChecks();
        JumboChecks();
        ConcordeEnvelope();
        const Airliner b752=Airliner.B752;
        var sevenFive=Steady(160,1.08f,105,b752);
        var b752Ap=new RVGuidance();
        sevenFive.Mach=.865f;
        Require(!b752Ap.Safe(sevenFive)&&b752Ap.Status=="OVERSPEED","757 upper limit");
        foreach(float tick in new[]{.01f,.02f,.04f,.08f})
        foreach(int turn in new[]{-1,1}){
            Flight(tick,148,1f,Boeing757.Takeoff,turn,type:b752);
            Flight(tick,231,.43f,101,turn,type:b752,sound:297f);
            Flight(tick,93,1.16f,95,turn,-5,9,.5f,false,b752,flap:3f/6);
            Flight(tick,72,1.225f,88,turn,type:b752,flap:1,gear:1);
        }
        const Airliner eight=Airliner.B748;
        var jumbo8=Steady(251,.40f,355,eight);
        var limit8=new RVGuidance();
        jumbo8.Mach=.905f;
        Require(!limit8.Safe(jumbo8)&&limit8.Status=="OVERSPEED","747-8 Mach limit");
        foreach(float tick in new[]{.01f,.02f,.04f,.08f})
        foreach(int turn in new[]{-1,1}){
            Flight(tick,151,.99f,Intercontinental.TakeoffMass,turn,type:eight);
            Flight(tick,249,.41f,355,turn,type:eight,sound:296.47f);
            Flight(tick,102,1.16f,307,turn,type:eight,flap:4f/6);
            Flight(tick,83,1.225f,302,turn,type:eight,flap:1,gear:1);
        }
        const Airliner long757=Airliner.B753;
        foreach(float tick in new[]{.01f,.02f,.04f,.08f})
        foreach(int turn in new[]{-1,1}){
            Flight(tick,151,1f,Boeing757Long.Takeoff,turn,type:long757);
            Flight(tick,234,.43f,103,turn,type:long757,sound:297f);
            Flight(tick,97,1.16f,102,turn,-5,9,.5f,false,long757,flap:3f/6);
            Flight(tick,74,1.225f,94,turn,type:long757,flap:1,gear:1);
        }
        const Airliner b763=Airliner.B763;
        foreach(float tick in new[]{.01f,.02f,.04f,.08f})
        foreach(int turn in new[]{-1,1}){
            Flight(tick,154,1f,Boeing767.Takeoff,turn,type:b763);
            Flight(tick,237,.43f,148,turn,type:b763,sound:297f);
            Flight(tick,98,1.16f,145,turn,-5,9,.5f,false,b763,flap:3f/6);
            Flight(tick,75,1.225f,134,turn,type:b763,flap:1,gear:1);
        }
        const Airliner b762=Airliner.B762;
        foreach(float tick in new[]{.01f,.02f,.04f,.08f})
        foreach(int turn in new[]{-1,1}){
            Flight(tick,152,1f,Boeing767Short.Takeoff,turn,type:b762);
            Flight(tick,236,.43f,143,turn,type:b762,sound:297f);
            Flight(tick,96,1.16f,136,turn,-5,9,.5f,false,b762,flap:3f/6);
            Flight(tick,71,1.225f,125,turn,type:b762,flap:1,gear:1);
        }
        const Airliner b77w=Airliner.B77W;
        foreach(float tick in new[]{.01f,.02f,.04f,.08f})
        foreach(int turn in new[]{-1,1}){
            Flight(tick,159,1f,Boeing777.Takeoff,turn,type:b77w);
            Flight(tick,250,.43f,283,turn,type:b77w,sound:296.5f);
            Flight(tick,108,1.16f,255,turn,-5,9,.5f,false,b77w,flap:3f/6);
            Flight(tick,83,1.225f,238,turn,type:b77w,flap:1,gear:1);
        }
        const Airliner b772=Airliner.B772;
        foreach(float tick in new[]{.01f,.02f,.04f,.08f})
        foreach(int turn in new[]{-1,1}){
            Flight(tick,155,1f,Boeing772.Takeoff,turn,type:b772);
            Flight(tick,246,.43f,237,turn,type:b772,sound:296.5f);
            Flight(tick,101,1.16f,215,turn,-5,9,.5f,false,b772,flap:3f/6);
            Flight(tick,77,1.225f,198,turn,type:b772,flap:1,gear:1);
        }
        const Airliner b789=Airliner.B789;
        foreach(float tick in new[]{.01f,.02f,.04f,.08f})
        foreach(int turn in new[]{-1,1}){
            Flight(tick,149,1f,Boeing789.Takeoff,turn,type:b789);
            Flight(tick,248,.43f,208,turn,type:b789,sound:296.5f);
            Flight(tick,98,1.16f,181,turn,-5,9,.5f,false,b789,flap:4f/9);
            Flight(tick,77,1.225f,171,turn,type:b789,flap:1,gear:1);
            Flight(tick,146,1f,Boeing788.Takeoff,turn,type:Airliner.B788);
            Flight(tick,246,.43f,188,turn,type:Airliner.B788,sound:296.5f);
            Flight(tick,95,1.16f,166,turn,-5,9,.5f,false,Airliner.B788,flap:4f/9);
            Flight(tick,73,1.225f,158,turn,type:Airliner.B788,flap:1,gear:1);
            Flight(tick,152,1f,Boeing78X.Takeoff,turn,type:Airliner.B78X);
            Flight(tick,247,.43f,217,turn,type:Airliner.B78X,sound:296.5f);
            Flight(tick,101,1.16f,191,turn,-5,9,.5f,false,Airliner.B78X,flap:4f/9);
            Flight(tick,79,1.225f,184,turn,type:Airliner.B78X,flap:1,gear:1);
            Flight(tick,148,1f,Airbus380.Takeoff,turn,type:Airliner.A388);
            Flight(tick,242,.43f,429,turn,type:Airliner.A388,sound:298.5f);
            Flight(tick,99,1.16f,375,turn,-5,9,.5f,false,Airliner.A388,flap:.6f);
            Flight(tick,80,1.225f,356,turn,type:Airliner.A388,flap:1,gear:1);
            Flight(tick,147,1f,Airbus333.Takeoff,turn,type:Airliner.A333);
            Flight(tick,239,.43f,204,turn,type:Airliner.A333,sound:298.5f);
            Flight(tick,94,1.16f,180,turn,-5,9,.5f,false,Airliner.A333,flap:.6f);
            Flight(tick,76,1.225f,169,turn,type:Airliner.A333,flap:1,gear:1);
        }
        Require(RVGuidance.HeadingError(1,359)==2 && RVGuidance.HeadingError(359,1)==-2, "wrap");
        var ap = new RVGuidance();
        for (int i=0;i<18;i++)
        {
            var s=Steady(120,1,70);
            ap.Engage(s,new RVGuidance.Command());
            Require(ap.Active,"initial engage");
            switch(i)
            {
                case 0:s.Ground=true;break;
                case 1:s.Clearance=45;break;
                case 2:s.Alpha=JetModel.StallAngle(0);break;
                case 3:s.Bank=55;break;
                case 4:s.Mach=.87f;break;
                case 5:s.Powered=false;break;
                case 6:s.Override=true;break;
                case 7:s.AxialSpeed=42;break;
                case 8:s.Vertical=float.NaN;break;
                case 9:s.Spoilers=true;break;
                case 10:s.Density=0;break;
                case 11:s.Beta=.4f;break;
                case 12:s.UpWind=19;break;
                case 13:s.Vertical=-26;break;
                case 14:s.Clearance=93;s.Vertical=-16;break;
                case 15:s.AirSpeed=float.NaN;break;
                case 16:s.Vertical=26;break;
                case 17:s.AlongWind=-116;break;
            }
            ap.Step(s,.02f);Require(!ap.Active,"fault "+i);
            ap.Engage(s,new RVGuidance.Command());Require(!ap.Active,"reengagement lockout "+i);
        }
        var nominal=Steady(120,1,70);
        // A high ground speed with a tailwind does not guarantee enough
        // dynamic pressure. A strong headwind alone is not a stall either.
        var slow=Steady(80,1,70);
        Wind(ref slow,80,60,25,0);
        Require(slow.Speed>130 && !ap.Safe(slow),"tailwind cannot mask low airspeed");
        var head=Steady(120,1,70);
        Wind(ref head,120,-72,0,0);
        Require(head.Speed<53 && ap.Safe(head),"safe airspeed with low groundspeed");
        var cross=Steady(120,1,70);
        Wind(ref cross,120,0,48,0);
        ap.Engage(cross,new RVGuidance.Command());
        Require(ap.Active && ap.Speed==cross.Speed, "horizontal ground speed capture");
        ap.Spd(-15);
        float selection = ap.Speed;
        var gust = cross;
        Wind(ref gust,120,55,48,0);
        ap.Step(gust,.02f);
        Require(ap.Speed>selection,"temporary wind envelope");
        ap.Step(cross,.02f);
        Require(ap.Speed==selection,"gust releases target clamp");
        foreach(int direction in new[]{-1,1})
        {
            var s=nominal;
            ap.Engage(s,new RVGuidance.Command());
            ap.Hdg(direction*10);
            ap.Step(s,.02f);
            Require(direction*ap.Output.Roll>0 && direction*JetModel.RollMoment(ap.Output.Roll,0,.1f)<0,"bank and torque signs");
            s.Beta=direction*.20f;
            ap.Step(s,.02f);
            Require(direction*ap.Output.Yaw>0, "rudder reduces sideslip");
            s.Override=RVGuidance.OverrideInput(0,direction*.401f,0,.55f);
            ap.Step(s,.02f);
            Require(!ap.Active && ap.Status=="Manual override","immediate stick priority in crosswind");
            Require(!RVGuidance.OverrideInput(.4f,-.4f,.4f,.55f) && RVGuidance.OverrideInput(direction*.41f,0,0,.55f)
                && RVGuidance.OverrideInput(0,0,direction*.41f,.55f),"axis thresholds");
            Require(RVGuidance.OverrideInput(-direction*.2f,0,0,.5f,direction*.5f,0)
                && RVGuidance.OverrideInput(0,direction*.5f,0,.5f,0,-direction*.25f)
                && RVGuidance.OverrideInput(0,0,0,.5f,0,float.NaN)
                && !RVGuidance.OverrideInput(.21f,0,0,.5f,.21f,0)
                && !RVGuidance.OverrideInput(0,0,0,.5f,.4f,-.4f),"independent hand override");
        }
        ap.Engage(nominal,new RVGuidance.Command());
        ap.Step(nominal,.15f);
        Require(!ap.Active && ap.Status=="Physics timestep","large timestep disconnect");
        ap.Engage(nominal, new RVGuidance.Command { Throttle = .58f });
        ap.Alt(float.NaN); ap.Hdg(float.PositiveInfinity); ap.Spd(float.NegativeInfinity);
        Require(ap.Altitude==2200 && ap.Heading==355 && ap.Speed==120,"reject invalid adjustments");
        ap.Hdg(725);ap.Alt(90000);ap.Spd(90000);
        Require(ap.Heading==0 && ap.Altitude==12500 && ap.Speed<=270,"upper setpoint limits");
        ap.Spd(-90000);ap.Alt(-90000);
        Require(ap.Speed>80 && ap.Altitude==45,"lower setpoint limits");
        ap.Step(nominal,0); Require(ap.Output.Throttle==.58f,"paused controls");
        foreach(float lever in new[]{.01f,.91f,.25f,.79f}){
            for(int k=0;k<60;k++)ap.Step(nominal,.02f,lever);
            Require(ap.Active&&ap.Output.Throttle==lever,"manual thrust tracking");
            ap.Step(nominal,.02f);
            Require(Math.Abs(ap.Output.Throttle-lever)<=.005601f,"autothrust re-engagement slew");
        }
        ap.Disconnect("Manual"); Require(!ap.Active,"manual disconnect");
        foreach(float dt in new[]{.01f,.02f,.04f,.08f})
        foreach(int d in new[]{-1,1})
        {
            Flight(dt,115,1.15f,72,d);
            Flight(dt,150,.80f,63,d);
            Flight(dt,205,.50f,56,d);
        }
        foreach(int direction in new[]{-1,1})
        foreach(float east in new[]{-35f,35f})
        {
            Flight(.02f,150,.8f,63,direction,0,east);
            Flight(.08f,150,.8f,63,direction,-12,east,2);
            Flight(.04f,150,.8f,63,direction,12,east,-2,true);
        }
        foreach(float tick in new[]{.01f,.02f,.04f,.08f})
        foreach(int turn in new[]{-1,1}){
            Flight(tick,120,1.08f,68,turn,type:Airliner.Max8);
            Flight(tick,128,1.02f,58,turn,-8,15,1.5f,true,Airliner.Max8);
            Flight(tick,120,1.08f,67,turn,type:Airliner.A320Neo);
            Flight(tick,128,1.02f,60,turn,-8,15,1.5f,true,Airliner.A320Neo);
            Flight(tick,120,1.08f,67.1045f,turn,type:Airliner.A321Ceo);
            Flight(tick,146,.95f,93.5f,turn,-8,15,1.5f,type:Airliner.A321Ceo);
            Flight(tick,195,.54f,64,turn,12,-23,-2,true,type:Airliner.A321Ceo);
            Flight(tick,120,1.08f,70.51f,turn,type:Airliner.A321Acf);
            Flight(tick,133,1.08f,81.7f,turn,type:Airliner.A321Xlr);
            Flight(tick,151,.95f,101f,turn,-8,15,1.5f,type:Airliner.A321Xlr);
            Flight(tick,195,.54f,79.2f,turn,12,-23,-2,true,type:Airliner.A321Xlr);
            Flight(tick,143,.95f,87,turn,-8,15,1.5f,type:Airliner.A321Acf);
            Flight(tick,195,.54f,66,turn,12,-23,-2,true,type:Airliner.A321Acf);
            Flight(tick,120,1.10f,65.573f,turn,type:Airliner.B739);
            Flight(tick,148,.94f,85.139f,turn,-9,17,1.6f,type:Airliner.B739);
            Flight(tick,190,.54f,57,turn,12,-23,-2,true,type:Airliner.B739);
            Flight(tick,117,1.12f,62.309f,turn,type:Airliner.B738);
            Flight(tick,145,.93f,79.015f,turn,-9,17,1.6f,type:Airliner.B738);
            Flight(tick,190,.54f,54,turn,12,-23,-2,true,type:Airliner.B738);
            Flight(tick,116,1.13f,60.248065f,turn,type:Airliner.A320Ceo);
            Flight(tick,146,.92f,78,turn,-9,18,1.4f,type:Airliner.A320Ceo);
            Flight(tick,191,.54f,53,turn,12,-24,-2,true,type:Airliner.A320Ceo);
            Flight(tick,115,1.12f,57.822065f,turn,type:Airliner.A318);
            Flight(tick,143,.94f,68,turn,-9,18,1.4f,type:Airliner.A318);
            Flight(tick,186,.54f,49,turn,12,-24,-2,true,type:Airliner.A318);
            Flight(tick,115,1.12f,60.2609f,turn,type:Airliner.A319Neo);
            Flight(tick,144,.94f,75.5f,turn,-9,18,1.4f,type:Airliner.A319Neo);
            Flight(tick,187,.54f,50,turn,12,-24,-2,true,type:Airliner.A319Neo);
            // Start with a pure 20 m/s crosswind to either side. The controller
            // holds heading and groundspeed, not ground track.
            float lateralWind=20*turn;
            Flight(tick,143,.96f,75.5f,turn,-lateralWind*(float)Math.Sin(355/Deg),
                lateralWind*(float)Math.Cos(355/Deg),0,false,Airliner.A319Neo,300);
            Flight(tick,115,1.12f,58.729065f,turn,type:Airliner.A319);
            Flight(tick,144,.94f,75.5f,turn,-9,18,1.4f,type:Airliner.A319);
            Flight(tick,187,.54f,50,turn,12,-24,-2,true,type:Airliner.A319);
            Flight(tick,113,1.12f,47.763f,turn,type:Airliner.B732);
            Flight(tick,137,.94f,58.105f,turn,-9,18,1.4f,type:Airliner.B732);
            Flight(tick,175,.54f,38,turn,12,-24,-2,true,type:Airliner.B732);
            Flight(tick,115,1.12f,57.275f,turn,type:Airliner.B736);
            Flight(tick,143,.94f,65.544f,turn,-9,18,1.4f,type:Airliner.B736);
            Flight(tick,185,.54f,48,turn,12,-24,-2,true,type:Airliner.B736);
            Flight(tick,114,1.12f,47.452f,turn,type:Airliner.B735);
            Flight(tick,139,.94f,52.390f,turn,-9,18,1.4f,type:Airliner.B735);
            Flight(tick,183,.54f,38,turn,12,-24,-2,true,type:Airliner.B735);
            Flight(tick,116,1.12f,49.330f,turn,type:Airliner.B734);
            Flight(tick,143,.94f,62.823f,turn,-9,18,1.4f,type:Airliner.B734);
            Flight(tick,184,.54f,41,turn,12,-24,-2,true,type:Airliner.B734);
            Flight(tick,115,1.12f,47.620f,turn,type:Airliner.B733);
            Flight(tick,141,.94f,56.472f,turn,-9,18,1.4f,type:Airliner.B733);
            Flight(tick,184,.54f,39,turn,12,-24,-2,true,type:Airliner.B733);
            Flight(tick,115,1.12f,58.545f,turn,type:Airliner.B737);
            Flight(tick,144,.94f,70.080f,turn,-9,18,1.4f,type:Airliner.B737);
            Flight(tick,187,.54f,50,turn,12,-24,-2,true,type:Airliner.B737);
        }
        Console.WriteLine("Worst absolute final error ALT {0:F3} m GS {1:F3} m/s HDG {2:F3} deg. Peak VS {3:F3} m/s bank {4:F3} deg",maxHeight,maxSpeed,maxHeading,maxRate,maxBank);
        Console.WriteLine("PASS 36 MAX 9, 16 MAX 8, 16 A320neo, 24 A321neo, 24 A321XLR, 24 737-800W, 24 A320-214, 24 737-700, 24 A319-112, 24 737-900ERW, 24 A321-231, 24 737-300, 24 737-400, 24 737-500, 24 737-600, 24 737-200 Advanced, 24 A318-112, 32 A319neo, 32 B744, 32 B748, 32 B752, 32 B753, 32 B763, 32 B762, 32 B77W, 32 B772, 32 B789, 32 B788, 32 B78X, 32 A388 and 32 A333 reduced-order trials, 18 envelope faults, gusts, manual override and timestep protection");
    }
}
#endif
