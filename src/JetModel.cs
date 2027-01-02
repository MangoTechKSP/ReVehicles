using System;

internal enum Airliner { Max9, Max8, A320Neo, A321Acf, B738, A320Ceo, B737, A319, B739, A321Ceo, B733, B734, B735, B736, B732, A318, A319Neo, A321Xlr, B744, B748, B752, B753, B763, B762, B77W, B772, B789, B788, B78X, A333, Concorde, A388 }

internal static class JetModel
{
    // The legacy flags are read only at the configuration boundary. Unknown
    // names fall back to those fields so pre-variant craft retain their model.
    internal static Airliner Resolve(string variant,bool airbus,bool max8,bool acf)
    {
        switch(variant){
            case nameof(Airliner.Max9):return Airliner.Max9;
            case nameof(Airliner.Max8):return Airliner.Max8;
            case nameof(Airliner.A320Neo):return Airliner.A320Neo;
            case nameof(Airliner.A321Ceo):return Airliner.A321Ceo;
            case nameof(Airliner.B744):return Airliner.B744;
            case nameof(Airliner.B748):return Airliner.B748;
            case nameof(Airliner.B752):return Airliner.B752;
            case nameof(Airliner.B753):return Airliner.B753;
            case nameof(Airliner.B77W):return Airliner.B77W;
            case nameof(Airliner.B772):return Airliner.B772;
            case nameof(Airliner.B789):return Airliner.B789;
            case nameof(Airliner.B788):return Airliner.B788;
            case nameof(Airliner.B78X):return Airliner.B78X;
            case nameof(Airliner.A388):return Airliner.A388;
            case nameof(Airliner.A333):return Airliner.A333;
            case nameof(Airliner.Concorde):return Airliner.Concorde;
            case nameof(Airliner.B762):return Airliner.B762;
            case nameof(Airliner.B763):return Airliner.B763;
            case nameof(Airliner.A321Xlr):return Airliner.A321Xlr;
            case nameof(Airliner.A321Acf):return Airliner.A321Acf;
            case nameof(Airliner.B738):return Airliner.B738;
            case nameof(Airliner.B732):return Airliner.B732;
            case nameof(Airliner.B736):return Airliner.B736;
            case nameof(Airliner.B735):return Airliner.B735;
            case nameof(Airliner.B734):return Airliner.B734;
            case nameof(Airliner.B733):return Airliner.B733;
            case nameof(Airliner.B737):return Airliner.B737;
            case nameof(Airliner.B739):return Airliner.B739;
            case nameof(Airliner.A318):return Airliner.A318;
            case nameof(Airliner.A319Neo):return Airliner.A319Neo;
            case nameof(Airliner.A319):return Airliner.A319;
            case nameof(Airliner.A320Ceo):return Airliner.A320Ceo;
            default:return acf?Airliner.A321Acf:airbus?Airliner.A320Neo:max8?Airliner.Max8:Airliner.Max9;
        }
    }
    internal static bool IsAirbus(Airliner type)=>type==Airliner.A388||type==Airliner.A333||type==Airliner.A319Neo||type==Airliner.A320Neo||type==Airliner.A321Acf||type==Airliner.A321Xlr||IsCeo(type);
    internal static bool HasSlatsOnly(Airliner type)=>IsAirbus(type);
    internal static bool LongBus(Airliner type)=>type==Airliner.A321Xlr||type==Airliner.A321Acf||type==Airliner.A321Ceo;
    internal static bool IsShortBus(Airliner type)=>type==Airliner.A318||type==Airliner.A319||type==Airliner.A319Neo;
    internal static bool IsCeo(Airliner type)=>type==Airliner.A320Ceo||type==Airliner.A318||type==Airliner.A319||type==Airliner.A321Ceo;
    internal static bool PlainNg(Airliner type)=>type==Airliner.B736||type==Airliner.B737;
    internal static bool IsNg(Airliner type)=>type==Airliner.B738||PlainNg(type)||type==Airliner.B739;
    internal static bool ClEis(Airliner type)=>type==Airliner.B734||type==Airliner.B735;
    internal static bool ClSeries(Airliner type)=>type==Airliner.B733||ClEis(type);
    internal static bool Vintage(Airliner type)=>ClSeries(type)||type==Airliner.B732;
    internal static bool ShortBoeing(Airliner type)=>Vintage(type)||type==Airliner.Max8||type==Airliner.B738||PlainNg(type);
    internal static string Title(Airliner type)
    {
        switch(type){
            case Airliner.Max8:return "737 MAX 8";
            case Airliner.A320Neo:return "A320neo";
            case Airliner.A318:return "A318-112";
            case Airliner.A319Neo:return "A319-151N";
            case Airliner.A319:return "A319-112";
            case Airliner.A320Ceo:return "A320-214";
            case Airliner.B744:return "747-400";
            case Airliner.B748:return "747-8 Intercontinental";
            case Airliner.B752:return "757-200";
            case Airliner.B753:return "757-300";
            case Airliner.B763:return "767-300ER";
            case Airliner.B762:return "767-200ER";
            case Airliner.B77W:return "777-300ER";
            case Airliner.B772:return "777-200ER";
            case Airliner.B789:return "787-9";
            case Airliner.B788:return "787-8";
            case Airliner.B78X:return "787-10";
            case Airliner.A333:return "A330-300";
            case Airliner.A388:return "A380-841";
            case Airliner.Concorde:return "Concorde";
            case Airliner.A321Xlr:return "A321-253NY";
            case Airliner.A321Acf:return "A321neo";
            case Airliner.A321Ceo:return "A321-231";
            case Airliner.B739:return "737-900ERW";
            case Airliner.B738:return "737-800W";
            case Airliner.B732:return "737-200 Advanced";
            case Airliner.B736:return "737-600";
            case Airliner.B735:return "737-500";
            case Airliner.B734:return "737-400";
            case Airliner.B733:return "737-300";
            case Airliner.B737:return "737-700";
            default:return "737 MAX 9";
        }
    }
    // Engineering estimates for the prototype, not certified flight data.
    internal const float Area = 127f;
    // 737-800 wing planform, m². EASA E.004 issue 07 p. 14: two CFM56-7B26
    // engines at 11,699 daN each, standard static takeoff rating.
    internal const float NgArea=124.6f, NgThrust=233.98f;
    // 737-900ERW, D6-58325-7 Rev C 2-6 and 2-16. Standard fuel tanks.
    // EASA E.004 issue 07 section 6, CFM56-7B27 SAC, 12,143 daN each.
    internal const float ErThrust=242.86f,ErWingShift=1.90f,ErSpan=35.79f,ErLength=42.11f;
    internal const float ErMain=-.20f,ErCenter=ErMain+17.17f/9,ErClearance=.56f;
    internal const float ErSkidTravel=.115f;
    internal static float ErSkidY(float extension)=>-.995f-.175f*extension;
    internal static float ErSkidZ(float extension)=>-15.58f-.13f*extension;
    // Two-position landing skid. Trigger, travel time and the reversible
    // spring/damper are estimates. Never drive the shoe into a loaded stop.
    internal static float ErSkidStep(float value,float gear,float flap,bool loaded,float dt) =>
        loaded?value:Approach(value,gear>=.99f&&flap>=FlapTarget(6)?1:0,dt,2.5f);
    internal static float ErSkidForce(float depth,float outwardSpeed)
    {
        if(!(depth>0))return 0;
        float force=1650*depth+2900*Math.Max(0,depth-ErSkidTravel)-160*outwardSpeed;
        return Math.Max(0,Math.Min(360,force));
    }
    // The dedicated skid lamp remains lit even when a flight warning
    // takes the shared annunciator and its associated audio cue.
    internal static string Annunciation(bool stall,bool gear,bool skid,bool door,bool engine)=>
        stall?"STALL":gear?"GEAR":skid?"TAIL SKID":door?"DOOR":engine?"RUN":"CUTOFF";
    internal static float ErSkidAlert(float previous,bool touch,float dt)=>
        touch?2.5f:Math.Max(0,previous-dt);
    // D6-58325-7 Rev C, 2-11. CFM56-7B24 SAC, EASA E.004 section 6:
    // two engines with 10,765 daN static takeoff thrust each.
    internal const float SevenMain=4.37f,SevenCenter=SevenMain+(BoeingNose-SevenMain)/9;
    internal const float SevenThrust=215.30f,SevenWingShift=6.27f,SevenTailShift=8.49f;
    internal const float SevenLength=33.63f,SevenSpan=34.32f,SevenClearance=.535f;
    // D6-58325-7 Rev C 2-2 column 3 and 3-12: CFM56-7B22 at 22,000 lbf per side.
    internal const float SixMain=5.74f,SixCenter=SixMain+(BoeingNose-SixMain)/9;
    internal const float SixLength=31.24f,SixSpan=SevenSpan,SixClearance=SevenClearance;
    internal const float SixTailShift=12.33f,SixWingShift=7.79f,SixThrust=44000*4.448221615f/1000;
    // Boeing D6-58325-6 Rev E 2-4 last column and 2-16. FAA E2EA Rev 31
    // gives 16,000 lbf per JT8D-17, distinct from the -17R.
    internal const float OriginalMain=5.72f,OriginalNose=17.10f,OriginalCenter=OriginalMain+(OriginalNose-OriginalMain)/9;
    internal const float OriginalLength=30.53f,OriginalSpan=28.35f,OriginalClearance=.545f,OriginalTailShift=12.58f;
    internal const float OriginalThrust=32000*4.448221615f/1000;
    // Boeing D6-58325-6 Rev E, 2-7 / 2-12 / 2-17. First weight option,
    // two CFM56-3B1 engines rated at 20,000 lbf each.
    internal const float ClNose=17.05f,ClMain=4.60f,ClHalfTrack=2.615f;
    internal const float ClLength=33.40f,ClSpan=28.88f,ClClearance=.495f;
    internal const float ClCenter=ClMain+(ClNose-ClMain)/9,ClThrust=40000*4.448221615f/1000;
    internal const float ClTailShift=9.94f,ClWingShift=6.50f;
    // Boeing D6-58325-6 Rev E, 2-8 and 2-14, first weight option.
    // Two CFM56-3B2 engines rated at 22,000 lbf each.
    internal const float FourMain=2.78f,FourCenter=FourMain+(ClNose-FourMain)/9;
    internal const float FourLength=36.40f,FourTailShift=6.89f,FourThrust=44000*4.448221615f/1000;
    // Boeing D6-58325-6 Rev E 2.1.8 first column, standard fuel.
    internal const float FiveMain=5.98f,FiveCenter=FiveMain+(ClNose-FiveMain)/9;
    internal const float FiveLength=31.01f,FiveTailShift=12.33f,FiveThrust=37000*4.448221615f/1000;
    // OpenAP maps B733 to the B734 wing reference and polar. Keep the
    // area and the dimensionless coefficients from that model together.
    internal const float ClArea=91.04f,ClCd0=.020f,ClK=.044f,ClGearDrag=.021f;
    internal static float DynamicLoad(float density,float speed,Airliner type)=>
        .0005f*Math.Max(0,density)*(type==Airliner.A388?Airbus380.Area:type==Airliner.Concorde?ConcordeSystems.Area:type==Airliner.A333?Airbus333.Area:Is787(type)?Boeing789.Area:type==Airliner.B772?Boeing772.Area:type==Airliner.B77W?Boeing777.Area:Is767(type)?Boeing767.Area:Is757(type)?Boeing757.Area:type==Airliner.B748?Intercontinental.Area:type==Airliner.B744?JumboModel.Area:Vintage(type)?ClArea:IsNg(type)?NgArea:IsAirbus(type)?NeoArea:Area)*speed*speed;
    // SI surface-relative velocity, metric tonnes, kN and kN m throughout.
    internal static float DynamicLoad(float density, float speed,bool neo=false) =>
        DynamicLoad(density,speed,neo?Airliner.A320Neo:Airliner.Max9);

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
    internal static float PitchMoment(Airliner type,float pitch,float alpha,float omega,float rate,float load,float mass)
    {
        // Keep the director's trimmed ratio. Size the low-speed elevator
        // moment against the CG to main gear arm, then taper it with qS/W.
        float arm=Center(type)-MainStation(type);
        float ratio=load/Math.Max(1,mass*9.81f);
        float low=Math.Max(1.32f,Math.Min(4.20f,arm*1.36f));
        float t=Math.Max(0,Math.Min(1,(ratio-.82f)/1.28f));
        if(type==Airliner.Concorde){
            // The CG sits 1.49 m ahead of the bogie. In the original
            // schedule the moment per unit dynamic pressure faded during
            // rotation, before a half input could unload the nose.
            low=2.04f;
            t=Math.Max(0,Math.Min(1,(ratio-1.68f)/1.19f));
        }
        float gain=low/.56f+((IsJumbo(type)?3.05f:1)-low/.56f)*t*t*(3-2*t);
        float damping=Math.Max(8,gain*15f);
        return gain*(-.56f*pitch+.95f*alpha)-damping*omega*rate;
    }
    internal static float YawMoment(float yaw, float beta, float omegaUp, float rate) =>
        .65f * yaw + 1.2f * beta - rate * 12 * omegaUp;

    // Positive roll lifts the port wing. Superimpose roll assist on speed
    // brake deployment, preserving differential authority at both stops.
    internal static float Spoiler(float lever,float roll,float side)
    {
        float assist=side*Math.Sign(roll)*Math.Max(0,Math.Abs(roll)-.075f)/.925f;
        return Math.Max(0,Math.Min(1,lever+.49f*assist));
    }
    // Panel number here is zero-based, from the fuselage to the wingtip.
    internal static float A318Panel(float lever,float roll,float side,int index,float extension)
    {
        float position=index==2||index==3?Math.Max(lever,extension*30/48):lever;
        return Spoiler(position,roll,side);
    }
    internal static float A318Differential(float lever,float roll,float extension,float ordinary)
    {
        float pair=A318Panel(lever,roll,1,2,extension)-A318Panel(lever,roll,-1,2,extension);
        return .6f*ordinary+.4f*pair;
    }
    internal static float Aileron(float roll,float side) =>
        roll*side*(roll*side>0?20:15);

    internal static float SpanRatio(Airliner type)=>
        type==Airliner.A388?Airbus380.Span/35.79f:type==Airliner.Concorde?ConcordeSystems.Span/35.79f:type==Airliner.A333?Airbus333.Span/35.79f:Is787(type)?Boeing789.Span/35.79f:type==Airliner.B772?Boeing772.Span/35.79f:type==Airliner.B77W?Boeing777.Span/35.79f:Is767(type)?Boeing767.WingSpan/35.79f:Is757(type)?(type==Airliner.B753?Boeing757Long.Span:Boeing757.Span)/35.79f:type==Airliner.A319Neo?Neo19Span/35.79f:type==Airliner.A318?A318Span/35.79f:type==Airliner.B732?OriginalSpan/35.79f:ClSeries(type)?ClSpan/35.79f:PlainNg(type)?SevenSpan/35.79f:1;
    // First vertical bending mode of each semispan. Units: kN, kN m,
    // metres, seconds. Stiffness, damping and lever arm are estimates.
    internal struct WingResponse
    {
        internal float left,right;
        float leftSpeed,rightSpeed;
        internal static WingResponse Parked(Airliner type)
        {
            var response=new WingResponse();
            for(int i=0;i<32;i++)response.Step(0,0,.05f,type);
            return response;
        }
        static void Integrate(ref float tip,ref float speed,float target,float dt,float omega)
        {
            const float damping=.33f;
            speed+=dt*(omega*omega*(target-tip)-2*damping*omega*speed);
            tip+=dt*speed;
        }
        internal void Step(float lift,float rollMoment,float seconds,Airliner type=Airliner.Max9)
        {
            if(IsJumbo(type)){JumboModel.WingStep(ref left,ref right,ref leftSpeed,ref rightSpeed,lift,rollMoment,seconds,type==Airliner.B748);return;}
            // Frequency scales inversely with the shorter Classic and plain NG semispans.
            float span=SpanRatio(type);
            float delta=rollMoment/(7.1f*span);
            float omega=10.05f/span;
            float l=span*Math.Max(-.98f,Math.Min(1.95f,(lift-delta)*.00116f-.14f));
            float r=span*Math.Max(-.98f,Math.Min(1.95f,(lift+delta)*.00116f-.14f));
            if(type==Airliner.A388){
                l=Math.Max(-1.24f,Math.Min(5.12f,(lift-delta)*.00083f-.42f));
                r=Math.Max(-1.24f,Math.Min(5.12f,(lift+delta)*.00083f-.42f));
            }else if(type==Airliner.Concorde){
                l=Math.Max(-.56f,Math.Min(.91f,(lift-delta)*.00039f-.257f));
                r=Math.Max(-.56f,Math.Min(.91f,(lift+delta)*.00039f-.257f));
            }else if(type==Airliner.A333){
                l=Math.Max(-1.31f,Math.Min(4.35f,(lift-delta)*.00103f-.216f));
                r=Math.Max(-1.31f,Math.Min(4.35f,(lift+delta)*.00103f-.216f));
            }else if(Is787(type)){
                l=Math.Max(-1.64f,Math.Min(6.08f,(lift-delta)*.00135f-.269f));
                r=Math.Max(-1.64f,Math.Min(6.08f,(lift+delta)*.00135f-.269f));
            }else if(Is777(type)){
                bool shorter=type==Airliner.B772;
                float gain=shorter?.00091f:.00101f,upper=shorter?4.41f:5.25f;
                l=Math.Max(-1.32f,Math.Min(upper,(lift-delta)*gain-.268f));
                r=Math.Max(-1.32f,Math.Min(upper,(lift+delta)*gain-.268f));
            }
            float dt=Math.Min(.25f,Math.Max(0,seconds));
            int steps=Math.Max(1,(int)Math.Ceiling(dt/.005f));
            for(int i=0;i<steps;i++){
                Integrate(ref left,ref leftSpeed,l,dt/steps,omega);
                Integrate(ref right,ref rightSpeed,r,dt/steps,omega);
            }
        }
    }

    internal static float Steering(float command, float speed) =>
        command * (3 + 37 / (1 + .014f * speed * speed));
    internal static float NormalForce(float share, float compression, float outwardSpeed) =>
        share * Math.Max(0, Math.Min(3200, 3532 * compression - 780 * outwardSpeed));
    internal static float NormalForce(float share,float compression,float outwardSpeed,Airliner type)
    {
        if(Vintage(type)){
            // Both installations lose 70 mm of nacelle clearance from OEW
            // to MTW: .580 to .510 on the -200 and .530 to .460 on Classics.
            bool original=type==Airliner.B732;
            bool four=type==Airliner.B734,five=type==Airliner.B735;
            float light=(original?29.620f:five?31.311f:four?33.189f:31.479f)*9.81f;
            float rate=((original?58.332f:five?52.617f:four?63.049f:56.699f)*9.81f-light)/.070f;
            float strut=compression<.165f?light*compression/.165f:light+rate*(compression-.165f);
            strut+=Math.Max(0,compression-.235f)*4700;
            return share*Math.Max(0,Math.Min(2450,strut-550*outwardSpeed));
        }
        if(type==Airliner.A388)return Airbus380.Contact(share,compression,outwardSpeed);
        if(type==Airliner.Concorde)return ConcordeSystems.Support(share,compression,outwardSpeed);
        if(type==Airliner.A333)return Airbus333.Suspension(share,compression,outwardSpeed);
        if(type==Airliner.B78X)return Boeing78X.Suspension(share,compression,outwardSpeed);
        if(type==Airliner.B788)return Boeing788.Suspension(share,compression,outwardSpeed);
        if(type==Airliner.B789)return Boeing789.Suspension(share,compression,outwardSpeed);
        if(Is777(type))return Boeing777.Suspension(share,compression,outwardSpeed,type==Airliner.B772);
        if(Is767(type))return Boeing767.Suspension(share,compression,outwardSpeed,type==Airliner.B762);
        if(Is757(type))return Boeing757.Suspension(share,compression,outwardSpeed,type==Airliner.B753);
        if(IsJumbo(type))return JumboModel.NormalForce(share,compression,outwardSpeed,type==Airliner.B748);
        if(type==Airliner.A321Xlr){
            // Nacelle low point -3.29 m and ground -3.80 m at nominal
            // stroke. Estimated compression curve, not Airbus strut data.
            const float light=54.5f*9.81f,rate=(101.4f-54.5f)*9.81f/.11f;
            float strut=compression<.14f?light*compression/.14f:light+rate*(compression-.14f);
            strut+=Math.Max(0,compression-.25f)*4800;
            return share*Math.Max(0,Math.Min(3600,strut-940*outwardSpeed));
        }
        if(type==Airliner.A321Ceo){
            // Airbus A321 AC 2-3-0 fig 005 sheet 3: IAE N1 clearance.
            // Maintenance mass 51 t -> .890 m. Mean forward/aft CG
            // clearances at the 89.4 and 93.9 t ramp masses: .785/.775 m.
            const float light=51*9.81f,mid=89.4f*9.81f;
            float strut=compression<.145f?light*compression/.145f:
                compression<.25f?light+(mid-light)*(compression-.145f)/.105f:
                mid+4.5f*9.81f*(compression-.25f)/.01f;
            strut+=Math.Max(0,compression-.26f)*4300;
            return share*Math.Max(0,Math.Min(3200,strut-810*outwardSpeed));
        }
        if(type==Airliner.A318){
            // Airbus AC 2-3-0 fig 001 sheet 2. Use the 40 t maintenance point
            // and mean forward/aft CFM clearances at WV000 and WV008.
            // Continue the last slope to WV005 before the simulated bump stop.
            const float light=40*9.81f,mid=59.4f*9.81f;
            float strut=compression<.160f?light*compression/.160f:
                compression<.215f?light+(mid-light)*(compression-.160f)/.055f:
                mid+5f*9.81f*(compression-.215f)/.010f;
            strut+=Math.Max(0,compression-.233f)*4300;
            return share*Math.Max(0,Math.Min(3200,strut-750*outwardSpeed));
        }
        if(type==Airliner.A319Neo){
            // A319 AC 2-3-0 fig 031. CFM LEAP-1A nacelle: 560 mm at
            // maintenance weight, 460/470 mm at the ramp CG limits.
            // The reference geometry gives 510 mm at 200 mm compression.
            const float light=40*9.81f,rate=(75.9f-40)*9.81f/.095f;
            float strut=compression<.15f?light*compression/.15f:light+rate*(compression-.15f);
            strut+=Math.Max(0,compression-.245f)*4300;
            return share*Math.Max(0,Math.Min(3200,strut-760*outwardSpeed));
        }
        if(type==Airliner.A319){
            // A319 AC 2-3-0 fig 002, CFM56-5B, 0.620 m at 0.200 m stroke.
            // Interpolate OEW, WV000 and WV006 mean clearances, extrapolate
            // the last interval to WV002, then engage the bump stop.
            const float light=39.725f*9.81f,mid=64.4f*9.81f;
            float strut=compression<.152f?light*compression/.152f:
                compression<.2205f?light+(mid-light)*(compression-.152f)/.0685f:
                mid+9.50f*9.81f*(compression-.2205f)/.023f;
            strut+=Math.Max(0,compression-.249f)*4300;
            return share*Math.Max(0,Math.Min(3200,strut-760*outwardSpeed));
        }
        if(type==Airliner.A320Ceo){
            // Airbus AC A320 2-3-0 fig 004, fence and CFM56-5B. The rigid
            // model has .620 m nacelle clearance at .200 m compression.
            // Average the forward/aft CG measurements at the WV015 ramp mass.
            const float light=41.244f*9.81f,rate=(78.4f-41.244f)*9.81f/(.672f-.5725f);
            float strut=compression<.148f?light*compression/.148f:light+rate*(compression-.148f);
            strut+=Math.Max(0,compression-.2475f)*4300;
            return share*Math.Max(0,Math.Min(3200,strut-760*outwardSpeed));
        }
        if(!IsNg(type))return NormalForce(share,compression,outwardSpeed);
        // D6-58325-7, 2-17 and 2-19. Fit measured nacelle clearances at
        // empty and maximum taxi mass, then stiffen near bottom-out.
        bool six=type==Airliner.B736,seven=type==Airliner.B737,er=type==Airliner.B739;
        float empty=(six?36.378f:er?44.676f:seven?37.648f:41.412f)*9.81f;
        float loaded=(six?65.770f:er?85.366f:seven?70.306f:79.242f)*9.81f;
        float low=PlainNg(type)?.125f:.12f,high=PlainNg(type)?.275f:.28f;
        float spring=compression<low?empty*compression/low:empty+(loaded-empty)*(compression-low)/(high-low);
        spring+=Math.Max(0,compression-high)*5400;
        return share*Math.Max(0,Math.Min(3200,spring-710*outwardSpeed));
    }

    // Engineering assumptions for two LEAP-class engines. Only a small part
    // of fuel power reaches the airframe. KSP integrates kW over the step.
    internal const float FuelKgPerKnSecond = .016f;
    // Approximate JT8D fuel coefficient. Compute demand from unsigned gross
    // thrust, before redirecting the exhaust or applying the fuel shortage.
    internal static double FuelDemand(Airliner type,float gross,float dt)=>
        gross>0&&dt>0?gross*(type==Airliner.B732?.021f:FuelKgPerKnSecond)*dt/5:0;
    // Keep the paired MAX throttle separate from the two start levers.
    // N1 remains normalized to match the original fleet power curve.
    internal static bool Is737(Airliner id)=>IsMax(id)||IsNg(id)||Vintage(id);
    internal struct LandingSpoilers
    {
        internal bool Deployed {get;private set;}
        bool approach;
        float offGround,rollout;
        internal void Reset(){this=default(LandingSpoilers);}
        internal void Restore(int gate,bool automatic)
        {
            Reset();
            Deployed=automatic&&gate==3;
        }
        internal float Step(ref int gate,int mains,bool strut,float forward,float power,
            bool gearDown,bool blocked,float dt,bool limitFull)
        {
            if(blocked||gate<0||gate>3){
                gate=0;Reset();return 0;
            }
            if(!gearDown){approach=false;offGround=rollout=0;}
            bool valid=power>=0&&power<=1&&dt>0&&dt<.2f;
            // Model a fresh arrival. Arming beside a gate or during taxi
            // must not dump lift merely because the wheels are loaded.
            if(gearDown&&valid&&!strut&&mains==0){
                offGround+=dt;
                if(offGround>.75f){approach=true;rollout=0;}
            }else offGround=0;
            if(gate==1&&approach&&valid&&gearDown&&power<=.035f){
                bool spin=mains==3&&forward>60/1.9438445f&&forward<float.PositiveInfinity;
                if(spin||strut&&mains!=0&&forward>0&&forward<float.PositiveInfinity){
                    Deployed=true;gate=3;approach=false;
                }
            }
            if(Deployed&&gate!=3)Deployed=false;
            if(Deployed&&(power>.13f||!gearDown||offGround>.75f)){
                gate=0;Reset();return 0;
            }
            if(approach&&strut&&mains!=0){
                // The pilot can bring power back just after main-wheel
                // contact. Do not leave the arrival condition set into taxi.
                if(valid)rollout+=dt;
                if(!valid||rollout>=2.5f||forward<8||power>.6f)approach=false;
            }
            if(gate<2)return 0;
            // A single aerodynamic channel represents the flight and
            // ground spoiler banks. Only a loaded main permits full lift dump.
            return gate==3&&gearDown&&mains!=0&&!limitFull?1f:.66f;
        }
    }
    internal static bool IsMax(Airliner type)=>type==Airliner.Max9||type==Airliner.Max8;
    internal const float MaxEngineArm=5.03f;
    internal static float MaxEngineStep(ref float rpm,bool run,float demand,float density,float dt,Airliner type)
    {
        rpm=Approach(rpm,run?.18f+.82f*Math.Max(0,Math.Min(1,demand)):0,dt,6);
        return run?.5f*TakeoffThrust(type)*rpm*rpm*Math.Max(0,Math.Min(1,density/1.225f)):0;
    }
    internal static int MaxCutoff(int mask,bool engine,int side)=>
        ((engine?mask:3)^(1<<side))&3;
    internal static bool ReverseAllowed(int loadedMains,bool gearDown,bool running,bool closed,bool manual)=>
        loadedMains==3&&gearDown&&running&&closed&&manual;

    // Model assumptions: 1.4 s bucket travel, 42% reverse effectiveness.
    // Do not carry high reverse RPM into forward thrust after cancellation.
    // Tyre overspeed uses absolute peak speed. Reverser deployment needs
    // forward travel on every loaded main axle, including during a turn.
    internal static float SlowestMain(float current,float sample)=>
        float.IsInfinity(sample)||float.IsNaN(sample)?0:Math.Min(current,sample);
    internal struct OriginalReverse
    {
        internal bool Requested {get;private set;}
        internal float Extension {get;private set;}
        internal float Power {get;private set;}
        internal bool Recovering {get;private set;}
        internal bool Active=>Requested||Recovering;
        // Forward lever position must never follow a reverse spool request.
        // Keep the new pilot demand in stock input until recovery is complete.
        internal float Lever(float demand)=>Active?0:demand;
        internal string Status=>Recovering?(Extension>0?"STOWING":"WAIT IDLE"):!Requested?"STOWED":
            Extension>=1?"REVERSE":Extension>0?"DEPLOYING":"WAIT IDLE";
        internal void Cancel()
        {
            Recovering|=Extension>0;
            Requested=false;
            Power=0;
        }
        internal bool Toggle(bool permitted,float speed,float throttle)
        {
            if(Requested){Cancel();return true;}
            if(Recovering||!permitted||!(speed>=18&&speed<float.PositiveInfinity&&throttle>=0&&throttle<=.03f))return false;
            Requested=true;
            return true;
        }
        internal float Step(bool permitted,float speed,float throttle,float spool,float dt,float idle=.18f)
        {
            if(Requested&&(!permitted||!(speed>12&&speed<float.PositiveInfinity&&throttle>=0&&throttle<=.03f)))Cancel();
            bool deploy=Requested&&(Extension>0||spool<=.30f);
            Extension=Approach(Extension,deploy?1:0,dt,1.4f);
            if(Recovering&&Extension==0&&spool<=idle+.02f)Recovering=false;
            Power=Requested&&Extension>=1?.80f*Math.Min(1,(speed-12)/19):0;
            return Active?Power:throttle;
        }
        internal float Axial(float gross)
        {
            if(!(gross>0))return 0;
            if(!Active)return gross;
            if(Recovering)return 0;
            // Before the buckets start to move the engines still make
            // forward thrust while spooling down. Mask only the intercepted jet.
            if(Extension<1)return gross*(1-Extension);
            return -.42f*gross;
        }
    }
    // KSP LiquidFuel is 5 kg/unit, split evenly between the paired engines.
    internal static double FuelUsedPerEngine(double units)=>units>0&&!double.IsInfinity(units)?units*2.5:0;
    internal static float FuelPerEngine(double units,float dt)=>dt>0&&units>=0?(float)(FuelUsedPerEngine(units)*3600/dt):-1;
    internal static bool FourInspection(bool saved,float crush,bool touch)=>saved||crush>0||touch;
    internal static bool FourService(bool wheelContact,double speed,float spool,float throttle,bool engine,bool brakes,bool skidLoaded)=>
        !engine&&brakes&&!skidLoaded&&speed<.1&&SafeDoor(wheelContact,speed,spool,throttle);
    internal static double HeatKw(double consumedUnits, float dt) =>
        dt > 0 ? consumedUnits * 5 * 43000 * .00045 / dt : 0;

    internal static float StallAngle(float flap) => (1.53f + .94f * flap - .26f - 1.08f * flap) / 5.1f;

    // Same left/right alternation as the occupied seat manifest.
    // A320-251N common coordinates. The local +Z origin remains the 737
    // tooling datum. The part root is moved to the supported mass centre.
    internal const float NeoCenter=3.35f+12.64f/9;
    internal const float NeoArea=122.6f,NeoThrust=241.28f;
    // EASA E.003, section 6.1, two CFM56-5B4 at 12,010 daN each.
    internal const float CeoThrust=240.20f;
    // Airbus AC A318, WV005 and 2-2-0. EASA E.003 section 6.1 assigns
    // 10,364 daN takeoff thrust to each CFM56-5B9/P.
    internal const float A318Thrust=207.28f,A318WingShift=2.39f,A318Cut=6.12f;
    internal const float A318Main=5.74f,A318Center=A318Main+10.25f/9;
    internal const float A318Length=31.45f,A318Span=34.10f,A318Clearance=.620f;
    // A319-112 with CFM56-5B6. EASA E.003 section 6.1, 10,453 daN per engine.
    internal const float A319Thrust=209.06f,A319WingShift=1.60f,A319Cut=3.73f;
    internal const float A319Main=4.95f,A319Center=A319Main+11.04f/9;
    internal const float A319Length=33.84f,A319Span=34.10f,A319Clearance=.620f;
    // Same gear stations as the A319-112. EASA E.110 issue 13, section 6:
    // each LEAP-1A24 produces 10,680 daN at rated takeoff.
    internal const float Neo19Thrust=213.60f,Neo19Span=35.80f,Neo19Clearance=.510f;
    // A321-231 with IAE V2533-A5, EASA IM.E.069 issue 05 section 6.
    internal const float ClassicThrust=281.12f,ClassicClearance=.835f;
    // A321-251NX. EASA E.110, section 6, LEAP-1A32 takeoff 14305 daN per engine.
    internal const float XlrClearance=.51f;
    internal const float XlrMain=15.99f-16.906f,XlrCenter=XlrMain+16.906f/9,XlrThrust=286.10f,XlrMct=221.08f;
    internal const float AcfMain=-.91f,AcfCenter=AcfMain+16.90f/9,AcfThrust=286.10f;
    internal const float AcfStretch=6.94f,AcfWingShift=-4.26f;
    internal const int MaxCapacity=A388Seats.Capacity;
    // Stations in model metres. Keep the static nose-wheel load at 1/9.
    internal const float BoeingNose=16.97f, Max8Main=1.37f, Max9Main=-.20f;
    internal const float Max8Center=Max8Main+(BoeingNose-Max8Main)/9;
    internal const float Max9Center=Max9Main+(BoeingNose-Max9Main)/9;
    // Two LEAP-1B27 engines, EASA E.115 p. 7, 12,471 daN each at takeoff.
    internal const float Max8Thrust=249.42f;
    internal static bool Is777(Airliner type)=>type==Airliner.B77W||type==Airliner.B772;
    internal static float Center(Airliner type)=>type==Airliner.A388?Airbus380.Center:type==Airliner.Concorde?ConcordeSystems.Center:type==Airliner.A333?Airbus333.Center:type==Airliner.B78X?Boeing78X.Center:type==Airliner.B788?Boeing788.Center:type==Airliner.B789?Boeing789.Center:type==Airliner.B772?Boeing772.Center:type==Airliner.B77W?Boeing777.Center:type==Airliner.B762?Boeing767Short.Center:type==Airliner.B763?Boeing767.Center:type==Airliner.B753?Boeing757Long.Center:type==Airliner.B752?Boeing757.Center:type==Airliner.B748?Intercontinental.Center:type==Airliner.B744?JumboModel.Center:type==Airliner.A318?A318Center:type==Airliner.B732?OriginalCenter:type==Airliner.B736?SixCenter:type==Airliner.B735?FiveCenter:type==Airliner.B734?FourCenter:type==Airliner.B733?ClCenter:type==Airliner.B739?ErCenter:(type==Airliner.A319||type==Airliner.A319Neo)?A319Center:type==Airliner.B737?SevenCenter:type==Airliner.A321Xlr?XlrCenter:LongBus(type)?AcfCenter:IsAirbus(type)?NeoCenter:ShortBoeing(type)?Max8Center:Max9Center;
    internal static float NoseStation(Airliner type)=>type==Airliner.A388?Airbus380.NoseZ:type==Airliner.Concorde?ConcordeSystems.NoseZ:type==Airliner.A333?Airbus333.NoseZ:Is787(type)?Boeing789.NoseZ:type==Airliner.B772?Boeing772.NoseZ:type==Airliner.B77W?Boeing777.NoseZ:type==Airliner.B762?Boeing767Short.NoseZ:type==Airliner.B763?Boeing767.NoseZ:type==Airliner.B753?Boeing757Long.NoseZ:type==Airliner.B752?Boeing757.NoseZ:type==Airliner.B748?Intercontinental.GearZ(0):type==Airliner.B744?JumboModel.NoseZ:type==Airliner.B732?OriginalNose:ClSeries(type)?ClNose:IsAirbus(type)?15.99f:BoeingNose;
    internal static float MainStation(Airliner type)=>type==Airliner.A388?(2*(.184f*Airbus380.WingZ+.273f*Airbus380.BodyZ)/.914f):type==Airliner.Concorde?ConcordeSystems.MainZ:type==Airliner.A333?Airbus333.MainZ:type==Airliner.B78X?Boeing78X.MainZ:type==Airliner.B788?Boeing788.MainZ:type==Airliner.B789?Boeing789.MainZ:Is777(type)?Boeing777.MainZ:Is767(type)?Boeing767.MainZ:type==Airliner.B753?Boeing757Long.MainZ:type==Airliner.B752?Boeing757.MainZ:type==Airliner.B748?Intercontinental.GearZ(1)-1.535f:type==Airliner.B744?1.98f:type==Airliner.A318?A318Main:type==Airliner.B732?OriginalMain:type==Airliner.B736?SixMain:type==Airliner.B735?FiveMain:type==Airliner.B734?FourMain:type==Airliner.B733?ClMain:type==Airliner.B739?ErMain:(type==Airliner.A319||type==Airliner.A319Neo)?A319Main:type==Airliner.B737?SevenMain:type==Airliner.A321Xlr?XlrMain:LongBus(type)?AcfMain:IsAirbus(type)?3.35f:ShortBoeing(type)?Max8Main:Max9Main;
    internal static float TakeoffThrust(Airliner type)
    {
        switch(type){
            case Airliner.A388:return 4*Airbus380.EngineRating;
            case Airliner.Max8:return Max8Thrust;
            case Airliner.A320Neo:return NeoThrust;
            case Airliner.A318:return A318Thrust;
            case Airliner.A319Neo:return Neo19Thrust;
            case Airliner.A319:return A319Thrust;
            case Airliner.A320Ceo:return CeoThrust;
            case Airliner.B744:return JumboModel.Thrust;
            case Airliner.B748:return Intercontinental.Thrust;
            case Airliner.B752:return 2*Boeing757.EngineRating;
            case Airliner.B753:return 2*Boeing757Long.EngineRating;
            case Airliner.B77W:return 2*Boeing777.EngineRating;
            case Airliner.B772:return 2*Boeing772.EngineRating;
            case Airliner.B789:return 2*Boeing789.EngineRating;
            case Airliner.B788:return 2*Boeing788.EngineRating;
            case Airliner.B78X:return 2*Boeing78X.EngineRating;
            case Airliner.A333:return 2*Airbus333.EngineRating;
            case Airliner.Concorde:return 4*ConcordeSystems.EngineWet;
            case Airliner.B763:return 2*Boeing767.EngineRating;
            case Airliner.B762:return 2*Boeing767Short.EngineRating;
            case Airliner.A321Xlr:return XlrThrust;
            case Airliner.A321Acf:return AcfThrust;
            case Airliner.A321Ceo:return ClassicThrust;
            case Airliner.B739:return ErThrust;
            case Airliner.B738:return NgThrust;
            case Airliner.B732:return OriginalThrust;
            case Airliner.B736:return SixThrust;
            case Airliner.B735:return FiveThrust;
            case Airliner.B734:return FourThrust;
            case Airliner.B733:return ClThrust;
            case Airliner.B737:return SevenThrust;
            default:return 260;
        }
    }
    internal static int Capacity(Airliner type)
    {
        switch(type){
            case Airliner.Max8:return MaxEightSeats.Capacity;
            case Airliner.A320Neo:return 176;
            case Airliner.A318:return A318Seats.Capacity;
            case Airliner.A319Neo:return Neo19Seats.Capacity;
            case Airliner.A319:return A319Seats.Capacity;
            case Airliner.A320Ceo:return CeoSeats.Capacity;
            case Airliner.B744:return JumboSeats.Capacity;
            case Airliner.B748:return IntercontinentalSeats.Capacity;
            case Airliner.B752:return Boeing757Seats.Capacity;
            case Airliner.B753:return Boeing757LongSeats.Capacity;
            case Airliner.B77W:return Boeing777Seats.Capacity;
            case Airliner.B772:return Boeing772Seats.Capacity;
            case Airliner.B789:return Boeing789Seats.Capacity;
            case Airliner.B788:return Boeing788Seats.Capacity;
            case Airliner.B78X:return Boeing78XSeats.Capacity;
            case Airliner.A333:return Airbus333Seats.Capacity;
            case Airliner.A388:return A388Seats.Capacity;
            case Airliner.Concorde:return ConcordeSystems.Capacity;
            case Airliner.B763:return Boeing767Seats.Capacity;
            case Airliner.B762:return Boeing767Short.Capacity;
            case Airliner.A321Xlr:return XlrSeats.Capacity;
            case Airliner.A321Acf:return AcfSeats.Capacity;
            case Airliner.A321Ceo:return ClassicSeats.Capacity;
            case Airliner.B739:return ErSeats.Capacity;
            case Airliner.B738:return NGSeats.Capacity;
            case Airliner.B732:return OriginalSeats.Capacity;
            case Airliner.B736:return SixSeats.Capacity;
            case Airliner.B735:return FiveSeats.Capacity;
            case Airliner.B734:return FourSeats.Capacity;
            case Airliner.B733:case Airliner.B737:return SevenSeats.Capacity;
            default:return 180;
        }
    }
    internal static bool Is787(Airliner type)=>type==Airliner.B789||type==Airliner.B788||type==Airliner.B78X;
    internal static int FirstEconomy(Airliner type)=>type==Airliner.Concorde?ConcordeSystems.FlightCrew:type==Airliner.A333?Airbus333Seats.Economy:type==Airliner.B78X?Boeing78XSeats.Economy:type==Airliner.B788?Boeing788Seats.Economy:type==Airliner.B789?Boeing789Seats.Economy:type==Airliner.B772?Boeing772Seats.Economy:type==Airliner.B77W?Boeing777Seats.Economy:type==Airliner.B762?Boeing767Short.FirstEconomy:type==Airliner.B763?Boeing767Seats.ComfortStart:type==Airliner.B753?Boeing757LongSeats.ComfortStart:type==Airliner.B752?Boeing757Seats.ComfortStart:type==Airliner.B748?IntercontinentalSeats.EconomyStart:type==Airliner.B744?JumboSeats.EconomyStart:type==Airliner.A321Xlr?XlrSeats.FirstEconomy:type==Airliner.B732?OriginalSeats.FirstEconomy:2+4*PremiumRows(type);
    internal static int PremiumRows(Airliner type)=>type==Airliner.B744?16:type==Airliner.A321Xlr?7:type==Airliner.B732?4:type==Airliner.A320Neo||type==Airliner.A319Neo||type==Airliner.B739?0:ClSeries(type)||PlainNg(type)||IsShortBus(type)?2:ShortBoeing(type)||type==Airliner.A320Ceo?3:4;
    internal static float Center(bool airbus,bool max8,bool acf=false)=>Center(Resolve(null,airbus,max8,acf));
    internal static float NoseStation(bool airbus)=>NoseStation(airbus?Airliner.A320Neo:Airliner.Max9);
    internal static float MainStation(bool airbus,bool max8,bool acf=false)=>MainStation(Resolve(null,airbus,max8,acf));
    internal static float TakeoffThrust(bool airbus,bool max8,bool acf=false)=>TakeoffThrust(Resolve(null,airbus,max8,acf));
    internal static int Capacity(bool airbus,bool max8,bool acf=false)=>Capacity(Resolve(null,airbus,max8,acf));
    internal static int PremiumRows(bool airbus,bool max8,bool acf=false)=>PremiumRows(Resolve(null,airbus,max8,acf));
    internal static readonly string[] AirbusPositions={"0","1","2","3","FULL"};
    internal static float NeoRow(int row)=>14.543f-row*.751f-(row>=11?.132f:0)-(row>=12?.106f:0);
    internal static float NeoSlat(float travel)
    {
        travel=Math.Max(0,Math.Min(1,travel));
        float[] pos=neoSlat;
        return Stage(pos,travel);
    }
    static readonly float[] neoSlat={0,18f/27,22f/27,22f/27,1};
    // UK.TC.A.00010 issue 7, page 45, note **. A320 LEAP-1A uses 40 at FULL.
    static readonly float[] neoFlap={0,10,15,20,40};
    static float Stage(float[] values,float t){
        float v=Math.Max(0,Math.Min(1,t))*4;
        int i=Math.Min(3,(int)v);
        return values[i]+(values[i+1]-values[i])*(v-i);
    }
    internal static float NeoTrailing(float travel,float cleanOne=0)=>Trailing(neoFlap,travel,cleanOne);
    // UK.TC.A.00010, section 3, A321-251NX. Lever detent 1 can be slats only.
    static readonly float[] acfFlap={0,10,14,21,34};
    internal static float AcfSlat(float travel)=>Stage(neoSlat,travel);
    internal static float AcfTrailing(float travel)=>Stage(acfFlap,travel);
    internal static float AcfTrailing(float travel,float cleanOne)=>Trailing(acfFlap,travel,cleanOne);
    // EASA.A.064 A321-253NY. Select the optional 16-degree takeoff
    // setting at 2, and 23 at 3. Approach uses 14 and 26 respectively.
    static readonly float[] xlrApproach={0,10,14,26,34},xlrTakeoff={0,10,16,23,34};
    // UK.TC.A.00010 issue 7, p.109. Use the current angle rather than
    // the selected lever setting so retraction does not lift a limit early.
    internal static int XlrVfe(float travel,float cleanOne,float takeoffMix)
    {
        if(travel<=.0001f)return 0;
        float angle=XlrTrailing(travel,cleanOne,takeoffMix);
        if(angle<=.001f)return 260;
        if(angle<=10.001f)return 218;
        if(angle<=14.001f)return 206;
        if(angle<=16.001f)return 201;
        if(angle<=23.001f)return 196;
        return angle<=26.001f?191:180;
    }
    internal static string XlrSpeedAlert(float calibrated,float mach,float gear,bool retract,
        float flap,float cleanOne,float takeoffMix,int mains,float groundKnots)
    {
        if(mains!=0&&Math.Abs(groundKnots)>204.2f)return "TYRE SPD";
        if(gear>.001f){
            if(gear<.999f&&calibrated>(retract?220:250))return "GEAR VLO";
            if(calibrated>280||mach>.67f)return "GEAR VLE";
        }
        int limit=XlrVfe(flap,cleanOne,takeoffMix);
        return limit!=0&&calibrated>limit?"FLAP VFE":null;
    }

    // Only a deliberate increase of the handle on both loaded main
    // trucks can arm the departure schedule. Slowing down after landing
    // must not change an approach setting. Retain it through lift-off.
    internal static bool XlrDepartureMode(bool active,int from,int to,int mains,double speed)
    {
        if(to!=2&&to!=3)return false;
        return active||(to>from&&mains==3&&speed>=0&&speed<12);
    }
    internal static float XlrTrailing(float travel,float cleanOne,float takeoffMix=0)
    {
        float normal=Trailing(xlrApproach,travel,cleanOne);
        return normal+(Trailing(xlrTakeoff,travel,cleanOne)-normal)*Math.Max(0,Math.Min(1,takeoffMix));
    }
    // UK.TC.A.00010 issue 5 section 3 paragraph 10: A321-231, VFE 190 kt at FULL.
    static readonly float[] classicFlap={0,10,14,21,25};
    internal static float ClassicTrailing(float travel,float cleanOne=0)=>Trailing(classicFlap,travel,cleanOne);
    // EASA.A.064 issue 63, A319 (p.150) and A318 (p.173): FULL is 27/40.
    static readonly float[] a318Flap={0,10,15,20,40};
    internal static float A318Trailing(float travel,float cleanOne=0)=>Trailing(a318Flap,travel,cleanOne);
    // UK.TC.A.00010 section 2, CFM56-powered A320. FULL is 27/35.
    static readonly float[] ceoFlap={0,10,15,20,35};
    internal static float CeoTrailing(float travel,float cleanOne=0)=>Trailing(ceoFlap,travel,cleanOne);
    static float Trailing(float[] schedule,float travel,float cleanOne)
    {
        float weight=Math.Max(0,1-Math.Abs(4*travel-1));
        return Math.Max(0,Stage(schedule,travel)-10*weight*Math.Max(0,Math.Min(1,cleanOne)));
    }
    // Display and selector use the same air-relative speed, including wind.
    internal static float EquivalentKnots(float airspeed,float density)=>
        Math.Max(0,airspeed)*(float)Math.Sqrt(Math.Max(0,density)/1.225f)*1.9438445f;
    // Isentropic subsonic pitot relation for dry air. Recover impact
    // pressure from the same dynamic pressure and air-relative Mach that
    // drive the model. Limit the correction above the subsonic envelope.
    internal static float CalibratedKnots(float equivalent,float mach)
    {
        if(!(equivalent>0))return 0;
        if(!(mach>.001f))return equivalent;
        const double sound=661.4788; // ISA sea-level knots
        double m2=Math.Min(1.0,(double)mach*mach);
        double impactRatio=(Math.Pow(1+.2*m2,3.5)-1)/m2;
        double normalized=equivalent/sound;
        return (float)(sound*Math.Sqrt(5*(Math.Pow(1+normalized*normalized*impactRatio,2.0/7)-1)));
    }
    // Equivalent airspeed approximates IAS. Retain the previous selection
    // between thresholds, including after a save/reload.
    internal static bool AcfSlatsOnly(int lever,int previous,bool latched,float knots)
    {
        if(lever!=1||knots<=100)return false;
        if(knots>=210||previous==0)return true;
        return previous==1&&latched;
    }
    // High-lift effectiveness is an engineering estimate. Feed the same
    // fraction to lift, drag, the stall warning and the autopilot.
    internal static float AcfHighLift(float travel,float cleanOne)=>
        .25f*AcfSlat(travel)+.75f*AcfTrailing(travel,cleanOne)/34;
    internal static float HighLift(Airliner type,float travel,float cleanOne,float takeoffMix=0)=>
        type==Airliner.A321Xlr?.25f*AcfSlat(travel)+.75f*XlrTrailing(travel,cleanOne,takeoffMix)/34:
        type==Airliner.A321Ceo?.25f*AcfSlat(travel)+.75f*ClassicTrailing(travel,cleanOne)/25:
        type==Airliner.A321Acf?AcfHighLift(travel,cleanOne):
        IsShortBus(type)?.25f*NeoSlat(travel)+.75f*A318Trailing(travel,cleanOne)/40:
        IsCeo(type)?.25f*NeoSlat(travel)+.75f*CeoTrailing(travel,cleanOne)/35:
        type==Airliner.A320Neo?.25f*NeoSlat(travel)+.75f*NeoTrailing(travel,cleanOne)/neoFlap[4]:travel;

    // Airbus OLM FBW 2006, A318 Steep Approach Operation, slides 4, 7 and 8.
    // There is no autoland or Airbus flare law in this model. Thresholds for
    // throttle, panel transit and the projected area fraction are estimates.
    internal struct SteepApproach
    {
        internal bool Selected {get;private set;}
        internal bool Active {get;private set;}
        internal bool Ground {get;private set;}
        internal bool Flare {get;private set;}
        internal float Extension {get;private set;}
        internal string Cue=>cueTime>0?(stage==3?"FLARE":"STANDBY"):"";
        internal string Status=>Ground?"GROUND":Flare?"FLARE 8°":Active?"ACTIVE 30°":Selected?"ARMED":"OFF";
        float cueTime,previousFeet;
        int stage;
        internal void Select(bool value,ref bool lever)
        {
            Selected=value;
            Active=Flare=Ground=lever=false;
            stage=0;
            previousFeet=cueTime=0;
        }
        // The return value controls the normal symmetric brake panels. When
        // SAL is selected, FULL only commands the dedicated panels until landing.
        internal bool Step(float dt,float radioMetres,bool available,bool landingConfig,
            float throttle,int loadedMains,ref bool lever)
        {
            float feet=radioMetres/.3048f;
            cueTime=Math.Max(0,cueTime-dt);
            if(Ground&&(!lever||loadedMains==0||throttle>.15f))Select(false,ref lever);
            if(Selected){
                if(!available||!(feet>=0&&feet<float.PositiveInfinity)||!(throttle>=0&&throttle<.90f)||
                   (Active&&(!lever||!landingConfig))){
                    Select(false,ref lever);
                }else if(loadedMains==3){
                    bool deploy=Active&&lever&&throttle<=.10f;
                    Select(false,ref lever);
                    Ground=lever=deploy;
                }else if(!Active){
                    if(lever&&landingConfig&&loadedMains==0&&feet>85){
                        Active=true;
                        previousFeet=feet;
                    }
                }else{
                    // Latch threshold crossings to avoid a second cue on a bounce.
                    if(feet<=85)Flare=true;
                    int next=feet<=63?3:feet<=90?2:feet<=117?1:0;
                    if(next>stage&&feet<previousFeet){
                        float trigger=next==3?63:next==2?90:117;
                        if(previousFeet>trigger)cueTime=1.1f;
                        stage=next;
                    }
                    previousFeet=feet;
                }
            }
            Extension=Approach(Extension,Active?(Flare?8f/30:1):0,dt,1.05f);
            return !Selected&&lever;
        }
        // Two of five panels at 30 deg vs a 48 deg ground dump.
        // An extra lift loss of about 12% is consistent with a roughly 8 kt
        // change in reference speed. Avoid double-counting roll/ground travel.
        internal bool InhibitsGuidance=>Extension>.05f;
        internal float AerodynamicFraction(float ordinary)=>
            ordinary+(1-ordinary)*.19f*Extension;
        // Drag of the two exposed surfaces is independent of the wing's
        // reduced lift. Estimate a 0.035 increment at full SAL deflection.
        internal float ExtraDrag(float ordinary)=>.035f*Extension*(1-ordinary);
    }

    // Shared between the walking camera and cockpit picking. These are
    // aircraft-space boxes on the right. Mirror X to test the captain.
    // Separate the tapered shoulders from the headrest so controls remain
    // visible over the back, particularly from the centre aisle.
    internal struct ChairBox
    {
        internal readonly float x,y,z,width,height,depth;
        internal ChairBox(bool bus,float x,float y,float z,float width,float height,float depth)
        {
            this.x=x;this.y=y-(bus?.34f:0);this.z=z+(bus?1.13f:0);
            this.width=width;this.height=height;this.depth=depth;
        }
        internal bool Near(float sideX,float eyeY,float eyeZ)
        {
            // At 94 degrees vertical and 16:9 the corners of a 25 mm near
            // plane lie 60.2 mm from the eye. Round rather than square the
            // safety margin so one can still pass the end of the armrest.
            float dx=Math.Max(0,Math.Abs(sideX-x)-width*.5f);
            float dy=Math.Max(0,Math.Abs(eyeY-y)-height*.5f);
            float dz=Math.Max(0,Math.Abs(eyeZ-z)-depth*.5f);
            return dx*dx+dy*dy+dz*dz<.062f*.062f;
        }
    }
    internal static bool RaisedArm(Airliner type)=>type!=Airliner.A320Ceo;
    internal static ChairBox ChairPart(bool bus,int piece)
    {
        float x=bus?.53f:.52f;
        switch(piece){
            case 0:return new ChairBox(bus,x,.156f,17.158f,.45f,.388f,.256f);
            case 1:return new ChairBox(bus,x,.463f,17.136f,.446f,.39f,.232f);
            case 2:return new ChairBox(bus,x,.718f,17.16f,bus?.314f:.338f,.214f,.14f);
            default:return new ChairBox(bus,x-.247f,.36f,17.234f,.072f,.36f,.112f);
        }
    }

    internal static bool WalkClear(Airliner type,float x,float y,float z)
    {
        bool bus=IsAirbus(type);
        if(type==Airliner.B744)return JumboSeats.Eye(x,y,z);
        if(type==Airliner.B748)return JumboSeats.Eye(x,y,IntercontinentalSeats.ReferenceZ(z));
        if(type==Airliner.B752)return Boeing757Seats.Clear(x,y,z);
        if(type==Airliner.B753)return Boeing757LongSeats.Clear(x,y,z);
        if(type==Airliner.A388)return A388Seats.Clear(x,y,z);
        if(type==Airliner.Concorde)return ConcordeSystems.Clear(x,y,z);
        if(type==Airliner.A333)return Airbus333Seats.Clear(x,y,z);
        if(type==Airliner.B78X)return Boeing78XSeats.Clear(x,y,z);
        if(type==Airliner.B788)return Boeing788Seats.Clear(x,y,z);
        if(type==Airliner.B789)return Boeing789Seats.Clear(x,y,z);
        if(type==Airliner.B772)return Boeing772Seats.Clear(x,y,z);
        if(type==Airliner.B77W)return Boeing777Seats.Clear(x,y,z);
        if(type==Airliner.B762)return Boeing767Short.Clear(x,y,z);
        if(type==Airliner.B763)return Boeing767Seats.Clear(x,y,z);
        if(z>(bus?18.08f:16.95f)&&z<(bus?18.49f:17.36f)){
            int count=RaisedArm(type)?4:3;
            for(int i=0;i<count;i++)
                if(ChairPart(bus,i).Near(Math.Abs(x),y,z))return false;
        }
        switch(type){
            case Airliner.A319Neo:return Neo19Seats.Eye(x,y,z);
            case Airliner.A318:return A318Seats.Eye(x,y,z);
            case Airliner.A319:return A319Seats.Eye(x,y,z);
            case Airliner.B739:return ErSeats.Eye(x,y,z);
            case Airliner.B732:return OriginalSeats.Eye(x,y,z);
            case Airliner.B736:return SixSeats.Eye(x,y,z);
            case Airliner.B735:return FiveSeats.Eye(x,y,z);
            case Airliner.B734:return FourSeats.Eye(x,y,z);
            case Airliner.B737:case Airliner.B733:return SevenSeats.Eye(x,y,z);
            case Airliner.B738:return NGSeats.Eye(x,y,z);
            case Airliner.A321Ceo:return ClassicSeats.Eye(x,y,z);
            case Airliner.A321Xlr:return XlrSeats.Eye(x,y,z);
            case Airliner.A321Acf:return AcfSeats.Eye(x,y,z);
            case Airliner.A320Ceo:return CeoEye(x,y,z);
            case Airliner.A320Neo:return NeoEye(x,y,z);
            case Airliner.Max8:return Max8Eye(x,y,z);
            default:
                // The MAX 9 forward and aft galley corners narrow the aisle.
                if(Math.Abs(x)>.30f&&((z>15.53f&&z<16.28f)||z< -13.49f))return false;
                return ClearEye(x,y,z);
        }
    }

    // Follow the forward vestibule floor while preserving manual eye height.
    internal static float WalkHeight(float y,float from,float to)
    {
        float Drop(float z)=>.34f*Math.Max(0f,Math.Min(1f,(z-16.52f)/.843f));
        return Math.Max(.27f,Math.Min(1.45f,y+Drop(from)-Drop(to)));
    }

    internal static bool CeoEye(float x,float y,float z)
    {
        // Forward port lavatory ends at 17.39 m. Allow 5 cm for the near plane.
        if(z>=17.363f&&z<17.44f&&Math.Abs(x)>=.29f)return false;
        return NeoEye(x,y,z);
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
    internal static bool Seat(bool airbus,bool max8,int index,out float x,out float z,bool acf=false)=>
        Seat(Resolve(null,airbus,max8,acf),index,out x,out z);
    internal static bool Seat(Airliner type,int index,out float x,out float z)
    {
        switch(type){
            case Airliner.B739:return ErSeats.Seat(index,out x,out z);
            case Airliner.B738:return NGSeats.Seat(index,out x,out z);
            case Airliner.B732:return OriginalSeats.Seat(index,out x,out z);
            case Airliner.B736:return SixSeats.Seat(index,out x,out z);
            case Airliner.B735:return FiveSeats.Seat(index,out x,out z);
            case Airliner.B734:return FourSeats.Seat(index,out x,out z);
            case Airliner.B733:case Airliner.B737:return SevenSeats.Seat(index,out x,out z);
            case Airliner.A318:return A318Seats.Seat(index,out x,out z);
            case Airliner.A319Neo:return Neo19Seats.Seat(index,out x,out z);
            case Airliner.A319:return A319Seats.Seat(index,out x,out z);
            case Airliner.A320Ceo:return CeoSeats.Seat(index,out x,out z);
            case Airliner.A321Ceo:return ClassicSeats.Seat(index,out x,out z);
            case Airliner.B744:return JumboSeats.Seat(index,out x,out z);
            case Airliner.B748:return IntercontinentalSeats.Seat(index,out x,out z);
            case Airliner.B752:return Boeing757Seats.Seat(index,out x,out z);
            case Airliner.B753:return Boeing757LongSeats.Seat(index,out x,out z);
            case Airliner.B77W:return Boeing777Seats.Seat(index,out x,out z);
            case Airliner.B772:return Boeing772Seats.Seat(index,out x,out z);
            case Airliner.B789:return Boeing789Seats.Seat(index,out x,out z);
            case Airliner.B788:return Boeing788Seats.Seat(index,out x,out z);
            case Airliner.B78X:return Boeing78XSeats.Seat(index,out x,out z);
            case Airliner.Concorde:return ConcordeSystems.Seat(index,out x,out z);
            case Airliner.A333:return Airbus333Seats.Seat(index,out x,out z);
            case Airliner.A388:
                var place=A388Seats.Seat(index);
                x=place.X;z=place.Z;
                return place.Label!=null;
            case Airliner.B763:return Boeing767Seats.Seat(index,out x,out z);
            case Airliner.B762:return Boeing767Short.Seat(index,out x,out z);
            case Airliner.A321Xlr:return XlrSeats.Seat(index,out x,out z);
            case Airliner.A321Acf:return AcfSeats.Seat(index,out x,out z);
            case Airliner.Max8:return MaxEightSeats.Seat(index,out x,out z);
            default:return Seat(type==Airliner.A320Neo,index,out x,out z);
        }
    }
    internal static string SeatLabel(bool airbus,bool max8,int index,bool acf=false)=>
        SeatLabel(Resolve(null,airbus,max8,acf),index);
    internal static float SeatYaw(Airliner type,int index)=>type==Airliner.A388?A388Seats.Seat(index).Yaw:type==Airliner.Concorde&&index==2?90:type==Airliner.A333?Airbus333Seats.Yaw(index):type==Airliner.B78X?Boeing78XSeats.Yaw(index):type==Airliner.B788?Boeing788Seats.Yaw(index):type==Airliner.B789?Boeing789Seats.Yaw(index):type==Airliner.B772?Boeing772Seats.Yaw(index):type==Airliner.B77W?Boeing777Seats.Yaw(index):type==Airliner.B744?JumboSeats.Yaw(index):type==Airliner.A321Xlr?XlrSeats.Yaw(index):0;
    internal static string SeatLabel(Airliner type,int index)
    {
        if(type==Airliner.Concorde)return ConcordeSystems.Label(index);
        if(type==Airliner.A388)return A388Seats.Seat(index).Label??"";
        if(index<2||index>=Capacity(type))return "";
        if(type==Airliner.B744)return JumboSeats.Label(index);
        if(type==Airliner.B748)return IntercontinentalSeats.Label(index);
        if(type==Airliner.B752)return Boeing757Seats.Label(index);
        if(type==Airliner.B753)return Boeing757LongSeats.Label(index);
        if(type==Airliner.A333)return Airbus333Seats.Label(index);
        if(type==Airliner.B78X)return Boeing78XSeats.Label(index);
        if(type==Airliner.B788)return Boeing788Seats.Label(index);
        if(type==Airliner.B789)return Boeing789Seats.Label(index);
        if(type==Airliner.B772)return Boeing772Seats.Label(index);
        if(type==Airliner.B77W)return Boeing777Seats.Label(index);
        if(type==Airliner.B762)return Boeing767Short.Label(index);
        if(type==Airliner.B763)return Boeing767Seats.Label(index);
        if(type==Airliner.A321Xlr)return XlrSeats.Number(index).ToString()+XlrSeats.Letter(index);
        if(type==Airliner.B732)return (1+OriginalSeats.RowOf(index)).ToString()+OriginalSeats.Letter(index);
        if(type==Airliner.B736)return (1+SixSeats.RowOf(index)).ToString()+SixSeats.Letter(index);
        if(type==Airliner.B735)return (1+FiveSeats.RowOf(index)).ToString()+FiveSeats.Letter(index);
        if(type==Airliner.A321Ceo)return (1+ClassicSeats.RowOf(index)).ToString()+ClassicSeats.Letter(index);
        if(type==Airliner.B739)return (1+ErSeats.RowOf(index)).ToString()+ErSeats.Letter(index);
        if(type==Airliner.A318)return (1+A318Seats.RowOf(index)).ToString()+A318Seats.Letter(index);
        if(type==Airliner.A319&&index>=A319Seats.First(A319Seats.ShortRow))
            return index==A319Seats.Capacity-2?"22E":"22F";
        int premium=PremiumRows(type);
        bool front=index<2+premium*4;
        int n=index-2-(front?0:premium*4),cols=front?2:3;
        int row=type==Airliner.B738?NGSeats.RowOf(index):type==Airliner.A321Acf?AcfSeats.RowOf(index):(front?0:premium)+n/(2*cols);
        // Economy seats keep their original letters in a reduced-width row.
        int pos=type==Airliner.B738?index-NGSeats.First(row):type==Airliner.A321Acf?index-AcfSeats.First(row):n%(2*cols);
        int col=pos/2;
        return (row+1).ToString()+(front?"ACDF":"ABCDEF")[pos%2==0?cols-1-col:cols+col];
    }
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
    // Only a newly placed aircraft carries the -1 sentinel. Zero is a
    // deliberate clean configuration, including in legacy craft.
    internal static int InitialFlaps(Airliner type,int saved,bool modern,bool fresh)
    {
        if(type==Airliner.Concorde)return 0;
        if(saved<0)return fresh?(IsAirbus(type)?2:Is787(type)?4:3):0;
        if(Is787(type))return Math.Min(saved,Boeing789.LastFlap);
        if(IsAirbus(type))return Math.Min(saved,4);
        if(IsJumbo(type)||Is757(type)||Is767(type)||Is777(type))return Math.Min(saved,6);
        return RestoreFlaps(saved,modern);
    }
    internal static float FlapCommand(Airliner t,int slot,bool slatsOnly)=>
        t==Airliner.Concorde?0:t==Airliner.A388?Airbus380.FlapTarget(slot,slatsOnly):
        t==Airliner.A333?Airbus333.FlapTarget(slot,slatsOnly):Is787(t)?Boeing789.Target(slot):
        IsJumbo(t)||Is757(t)||Is767(t)||Is777(t)?JumboModel.FlapTarget(slot):
        IsAirbus(t)?slot*.25f:FlapTarget(slot);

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
    static readonly string[] boeingExits={"L1","L2","R1","R2"},airbusExits={"1L","4L","1R","4R"};
    static readonly string[] jumboExits={"1L","2L","1R","2R","3L","4L","5L","3R","4R","5R"};
    internal static bool Is767(Airliner type)=>type==Airliner.B763||type==Airliner.B762;
    internal static bool Is757(Airliner type)=>type==Airliner.B752||type==Airliner.B753;
    internal static bool IsJumbo(Airliner type)=>type==Airliner.B744||type==Airliner.B748;
    internal static string[] EntryNames(Airliner type)=>type==Airliner.A388?Airbus380.Doors:type==Airliner.Concorde?ConcordeSystems.Doors:type==Airliner.A333?Airbus333.Doors:Is787(type)?Boeing789.Doors:type==Airliner.B772?Boeing772.Doors:type==Airliner.B77W?Boeing777.Doors:type==Airliner.B762?Boeing767Short.Doors:type==Airliner.B763?Boeing767.Doors:type==Airliner.B753?Boeing757Long.Doors:type==Airliner.B752?Boeing757.Doors:IsJumbo(type)?jumboExits:IsAirbus(type)?airbusExits:boeingExits;
    // Bits 0..3 map to L1, L2, R1 and R2. A negative mask is a linked-door save.
    internal static int EntryMask(int stored,bool legacyOpen) =>
        stored<0 ? (legacyOpen?15:0) : stored&15;
    internal static int SelectEntry(int mask,int index,bool permitOpen,int count=4)
    {
        if(index<0||index>=count||index>=Airbus380.ExitCount)return mask;
        int bit=1<<index;
        if((mask&bit)!=0)return mask&~bit;
        return permitOpen?mask|bit:mask;
    }
    internal static bool CanSelectStairs(Airliner type,int mask,float l1) =>
        type==Airliner.A319&&(mask&1)==0&&l1==0;
    internal static float LeafStep(float value,int mask,int index,float dt,bool stairs=false,bool emergency=false) =>
        Approach(value,emergency||(mask&(1<<index))==0?0:1,dt,stairs&&index==0?(emergency?3:12):5);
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
    // Approximate changes in barrel friction from pi*D*deltaLength*Cf/S
    // with Cf ~0.003. Use the shorter plain-tip span for induced drag.
    static float Parasite(Airliner type)=>type==Airliner.Concorde?.0187f:type==Airliner.A388?Airbus380.BodyDrag:type==Airliner.A333?Airbus333.BodyDrag:type==Airliner.B78X?Boeing78X.BodyDrag:type==Airliner.B788?Boeing788.BodyDrag:type==Airliner.B789?Boeing789.BodyDrag:type==Airliner.B772?Boeing772.BodyDrag:type==Airliner.B77W?Boeing777.BodyDrag:type==Airliner.B762?Boeing767.ShortDrag:type==Airliner.B763?Boeing767.BodyDrag:type==Airliner.B753?Boeing757Long.BodyDrag:type==Airliner.B752?Boeing757.BodyDrag:type==Airliner.B744?JumboModel.BodyDrag:type==Airliner.B732?.0215f:ClSeries(type)?ClCd0:LongBus(type)?BodyDrag+.0021f:
        type==Airliner.A318?BodyDrag-.00185f:(type==Airliner.A319||type==Airliner.A319Neo)?BodyDrag-.00113f:type==Airliner.B736?BodyDrag-.00233f:type==Airliner.B737?BodyDrag-.00166f:BodyDrag;
    internal static float DragCredit(bool replaced,float load,float opposingKn,bool acf=false)=>
        DragCredit(replaced,load,opposingKn,acf?Airliner.A321Acf:Airliner.Max9);
    internal static float DragCredit(bool replaced,float load,float opposingKn,Airliner type)
    {
        if(!replaced || !(load>1e-5f) || !(opposingKn>0) || float.IsInfinity(opposingKn))return 0;
        return Math.Min(Parasite(type),opposingKn/load);
    }
    internal static float Drag(float cl, float flap, float spoiler, float gear, float alpha,bool acf=false) =>
        Drag(cl,flap,spoiler,gear,alpha,acf?Airliner.A321Acf:Airliner.Max9);
    internal static float Drag(float cl,float flap,float spoiler,float gear,float alpha,Airliner type)
    {
        float spanFactor=type==Airliner.A319?35.8f/A319Span:type==Airliner.A318?35.8f/A318Span:type==Airliner.B732?ClSpan/OriginalSpan:PlainNg(type)?35.79f/SevenSpan:1;
        float induced=(Vintage(type)?ClK:.045f)*spanFactor*spanFactor;
        return Parasite(type) + induced*cl*cl + .095f*flap*flap + .11f*spoiler
            + (Vintage(type)?ClGearDrag:.019f)*gear + .52f * (float)Math.Pow(Math.Sin(alpha), 2);
    }

    internal static float GearTravel(Airliner type,float travel,bool up,float dt)
    {
        if(travel==(up?0:1))return travel;
        bool twin=Is757(type)||Is767(type)||Is777(type)||Is787(type)||type==Airliner.A333;
        float seconds=type==Airliner.A388?16.8f:type==Airliner.Concorde?12.6f:IsJumbo(type)?14:twin?11:8;
        return Approach(travel,up?0:1,dt,seconds);
    }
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
    readonly T[] assigned=new T[JetModel.MaxCapacity];
    readonly T[] pending=new T[JetModel.MaxCapacity];
    internal T this[int i]=>i>=0&&i<assigned.Length?assigned[i]:null;
    internal void Clear()=>System.Array.Clear(assigned,0,assigned.Length);
    internal void AssignSlots(T[] crew,int capacity)
    {
        Clear();
        if(crew!=null)System.Array.Copy(crew,assigned,System.Math.Min(crew.Length,System.Math.Min(capacity,assigned.Length)));
    }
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
