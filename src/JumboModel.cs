using System;

// 747-400 passenger model. Mass in tonnes, force in kN, lengths in metres.
// +Z points forward. Angles are radians except steering and flap indications.
// Data sources:
// Boeing D6-58326-1 Rev F, sections 2.1.3, 2.2.1, 2.3.1, 4.1.1, 7.2.1, 7.3.
// FAA TCDS A20WE Rev 58 pp. 12, 30 (installed limits, not catalogue ratings).
// FAA GOVPUB-TD4-PURL-LPS64561 pp. 11, 27 (reference area and Table 6).
// The aerodynamic polar, engine transient, strut and elastic laws are estimates.
internal static class JumboModel
{
    internal const float Length=70.67f,Span=64.44f,Area=5650f*.3048f*.3048f;
    internal const float Dry=179.751f,MTW=397.800f,MTOW=396.893f,MLW=285.763f,MZFW=247.207f;
    internal const double Fuel=216847d*.785d/5d; // Includes the optional tail tank.
    const float PoundForce=.00444822161526f;
    internal const float Thrust=4*56870*PoundForce,Mct=4*47230*PoundForce;
    internal const float NoseZ=35.335f-7.75f,WingZ=NoseZ-24.07f,BodyZ=WingZ-3.07f;
    // At 877,000 lb ramp weight the forward-CG nose limit is 29 t and the
    // aft-CG single main strut limit is 92.8 t. A fixed 7% nose share lies
    // between those extremes. Use the resulting first moment as the datum.
    const float NoseShare=.07f,MainShare=(1-NoseShare)*.25f;
    internal const float Center=NoseShare*NoseZ+2*MainShare*(WingZ+BodyZ);
    internal const float BodyDrag=.0168f;
    internal const float Vmo=365,Mmo=.92f;
    const float Rad=(float)(Math.PI/180);

    static float Clip(float x,float lo=0,float hi=1)=>Math.Max(lo,Math.Min(hi,x));
    static float Smooth(float x)
    {
        float u=Clip(x);
        return u*u*(3-2*u);
    }

    // Contact order: nose, left and right wing, left and right body.
    internal static float Track(int i)=>i==1?-5.5f:i==2?5.5f:i==3?-1.92f:i==4?1.92f:0;
    internal static float Station(int i)=>i==0?NoseZ:i<=2?WingZ:BodyZ;
    internal static float Share(int i)=>i==0?NoseShare:i>=1&&i<=4?MainShare:0;
    internal static float Steer(int i,float input,float speed)
    {
        if(i<0||i>4||i==1||i==2)return 0;
        // Fade combined tiller/pedal authority into a small pedal range at
        // runway speed. The blend speed is a control mapping, not a switch
        // threshold from the hydraulic system. Both body trucks then lock.
        float v=Math.Abs(speed);
        float maxAngle=70-63*Smooth((v-2)/8.25f)-4*Smooth((v-10.25f)/25);
        float nose=Clip(input,-1,1)*maxAngle;
        if(i==0)return nose;
        float angle=Math.Abs(nose);
        if(angle<=20||v>=10.25f)return 0;
        // Boeing 4.1.1: 20-degree dead band, near truck at full lock by
        // 65 degrees. Reconstruct the shallower far-truck curve from the
        // body track and the separation between main gear rows.
        float inner=13*Clip((angle-20)/45);
        bool near=nose>0?i==4:i==3;
        double tangent=Math.Tan(inner*Rad);
        float outer=(float)Math.Atan(tangent/(1+3.84/3.07*tangent))/Rad;
        return (nose>0?-1:1)*(near?inner:outer);
    }

    // Nominal contact is 0.20 m into the ray stroke. Fit the difference
    // between the 0.93 and 0.71 m inner nacelle clearances, then engage a
    // progressive stop. This model does not assign the full weight to each
    // bogie. Split a bogie's share again if using one contact per axle.
    internal static float NormalForce(float share,float compression,float outwardSpeed,bool isEight=false)
    {
        if(!(share>0)||!(compression>0))return 0;
        float empty=isEight?Intercontinental.EmptyMass:Dry;
        float ramp=isEight?Intercontinental.RampMass:MTW;
        float light=empty*9.81f,slope=(ramp-empty)*9.81f/.22f;
        float spring=compression<.09f?light*compression/.09f:light+slope*(compression-.09f);
        float stop=Math.Max(0,compression-.31f);
        spring+=stop*(13900+39000*stop);
        return share*Clip(spring-2120*outwardSpeed,0,15200);
    }

    internal static readonly string[] Positions={"UP","1","5","10","20","25","30"};
    static readonly float[] trailing={0,0,5,10,20,25,30};
    static readonly int[] limits={0,280,260,240,230,205,180};
    static float Table(float[] values,float travel)
    {
        float q=Clip(travel)*6;
        int k=Math.Min(5,(int)q);
        return values[k]+(values[k+1]-values[k])*(q-k);
    }
    internal static float FlapTarget(int detent)=>Math.Max(0,Math.Min(6,detent))/6f;
    internal static float FlapPosition(float travel,bool degrees=true)=>degrees?Table(trailing,travel):Clip(travel);
    // At 1 the inboard and midspan leading-edge groups deploy, while the
    // trailing edge stays up. The outboard group deploys between 1 and 5.
    internal static float Leading(float travel,bool inboard)=>Smooth(6*travel-(inboard?0:1));
    internal static int Vfe(float flap)
    {
        int detent=(int)Math.Ceiling(6*Clip(flap)-.00001f);
        return limits[detent];
    }
    // Both directions have the same VLO/MLO. A 235 mph tyre option is
    // modelled at a conservative 204 kt, using wheel rolling speed, not CAS.
    internal static string SpeedAlert(float cas,float mach,float gear,bool retract,
        float flap,int loadedMains,float groundKnots,bool isEight=false)
    {
        if(loadedMains!=0&&Math.Abs(groundKnots)>204)return "TYRE SPD";
        if(gear>.001f){
            if(gear<.999f&&(cas>270||mach>.82f))return "GEAR VLO";
            if(cas>320||mach>.82f)return "GEAR VLE";
        }
        int vfe=Vfe(flap);
        if(vfe>0&&cas>vfe)return "FLAP VFE";
        return cas>Vmo||mach>(isEight?Intercontinental.MaxMach:Mmo)?"OVERSPEED":null;
    }

    // The dimensional wing reference stays fixed. Changes in effective area
    // and camber as the Fowler elements travel are included in the polar.
    static readonly float[] clZero={.235f,.254f,.461f,.676f,.948f,1.101f,1.226f};
    static readonly float[] peakLift={1.38f,1.61f,1.82f,2.005f,2.22f,2.36f,2.47f};
    static readonly float[] extraDrag={0,.0034f,.009f,.017f,.035f,.060f,.093f};
    const float LiftSlope=5.12f;
    // Oswald efficiency is estimated. Account for the swept wing using the
    // actual reference aspect ratio, rather than the narrow-body drag polar.
    const float Induced=Area/((float)Math.PI*.823f*Span*Span);
    internal static float DynamicLoad(float rho,float speed)=>.0005f*Math.Max(0,rho)*Area*speed*speed;
    internal static float MaxLift(float flap)=>Table(peakLift,flap);
    internal static float TrimAlpha(float cl,float flap)=>(cl-Table(clZero,flap))/LiftSlope;
    internal static float StallAngle(float flap)=>TrimAlpha(MaxLift(flap),flap);
    internal static float HighLift(float travel)=>(Table(clZero,travel)-clZero[0])/(clZero[6]-clZero[0]);
    internal static float Lift(float alpha,float flap,float spoiler)
    {
        float demand=Table(clZero,flap)+LiftSlope*alpha;
        float peak=demand>=0?MaxLift(flap):1.05f;
        float excess=Math.Max(0,Math.Abs(demand)-peak);
        return Clip(demand,-peak,peak)*(1-.72f*Clip(spoiler))/(1+.76f*excess);
    }

    internal static float Drag(float cl,float flap,float spoiler,float gear,float alpha,float mach=0,bool isEight=false)
    {
        float incidence=(float)Math.Sin(alpha);
        float divergence=Clip(mach-.835f,0,.35f);
        float induced=isEight?Intercontinental.Area/((float)Math.PI*.85f*Intercontinental.Span*Intercontinental.Span):Induced;
        return (isEight?.0161f:BodyDrag)+induced*cl*cl+Table(extraDrag,flap)+.122f*Clip(spoiler)+.020f*Clip(gear)
            +.50f*incidence*incidence+1.36f*divergence*divergence;
    }

    // Return moment / (q*S) in metres. The caller supplies signed body
    // angular rates in rad/s and scale = 10 / max(30, TAS). Positive stick
    // pitch raises the nose (-X), positive roll raises the port wing (-Z).
    internal static float RollMoment(float roll,float rate,float scale)=>-1.49f*roll-47*scale*rate;
    // Retain the director's trim ratio. Size the net elevator moment so a
    // heavy flap-20 departure can unload the nose against the main trucks.
    internal static float PitchMoment(float pitch,float alpha,float rate,float scale)=>
        3.05f*(-.56f*pitch+.95f*alpha)-32*scale*rate;
    internal static float YawMoment(float yaw,float beta,float rate,float scale)=>
        1.28f*yaw+2.36f*beta-41*scale*rate;

    // Index 0..3 is engine 1..4 from port to starboard. Call once per engine
    // with its own previous spool, fuel switch and throttle. Symmetric pairs
    // have matching time constants to avoid an artificial start-up yaw.
    internal static float EngineX(int i)=>i==0?-21:i==1?-11.68f:i==2?11.68f:i==3?21:0;
    internal static float Spool(int i,float current,bool running,float throttle,float dt)
    {
        float n=Clip(current);
        if(!(dt>0))return n;
        bool outer=i==0||i==3;
        const float idle=.18f;
        if(running&&n<idle){
            // A compressed starter interval precedes power-lever response.
            float slope=idle/(outer?10.5f:10);
            float start=(idle-n)/slope;
            if(dt<start)return n+dt*slope;
            n=idle;
            dt-=start;
        }
        float target=running?idle+(1-idle)*Clip(throttle):0;
        float tau=(!running?4.3f:target>n?2.05f:1.62f)*(outer?1.04f:1);
        float next=target+(n-target)*(float)Math.Exp(-dt/tau);
        return Math.Abs(target-next)<.0001f?target:next;
    }
    // One running engine. The controller must cut commanded thrust and fuel
    // immediately when its fuel switch closes, even while the rotor coasts.
    internal static float EngineThrust(float spool,float rho,float mach=0,bool isEight=false)
    {
        float n=Clip(spool);
        float lapse=(float)Math.Pow(Clip(rho/1.225f),.84);
        return .25f*(isEight?Intercontinental.Thrust:Thrust)*n*n*lapse*(1-.32f*Clip(mach));
    }
    // One engine's LiquidFuel request. Divide available fuel in proportion
    // to these demands before computing thrust and indicated flow.
    internal static double FuelDemand(float thrust,float dt,float mach=0,bool isEight=false)
    {
        if(!(thrust>0)||!(dt>0))return 0;
        double tsfc=isEight?.01095+.0060*Clip(mach):.01225+.0065*Clip(mach);
        // Approximate low-power accessory/combustor demand without a nonzero
        // intercept at shutdown. No consumption when the engine is off.
        double idle=.051*Math.Min(1,thrust/7.5)*Math.Max(0,1-thrust/55);
        return (thrust*tsfc+idle)*dt/5;
    }
    internal static float FuelFlow(double supplied,float dt)=>
        supplied>0&&dt>0?(float)(supplied*18000/dt):0;

    // First symmetric/antisymmetric bending response. A zero-load wing is
    // the modelled parked shape. Integrate the damped oscillator analytically
    // at a constant load per physics tick to avoid a time-warp instability.
    internal static void WingStep(ref float left,ref float right,ref float leftSpeed,ref float rightSpeed,
        float lift,float rollMoment,float seconds,bool isEight=false)
    {
        if(!(seconds>0))return;
        // Elliptic lift puts each semispan resultant at 4/(3*pi) of b/2.
        float arm=2*(isEight?Intercontinental.Span:Span)/(3*(float)Math.PI);
        float delta=rollMoment/arm;
        float compliance=isEight?.00067f:.00058f;
        const double omega=5.15,damping=.35;
        double t=Math.Min(8f,seconds),decay=omega*damping;
        double frequency=omega*Math.Sqrt(1-damping*damping);
        double envelope=Math.Exp(-t*decay);
        float cos=(float)(envelope*Math.Cos(frequency*t));
        float sin=(float)(envelope*Math.Sin(frequency*t)/frequency);
        float a=cos+(float)decay*sin,b=cos-(float)decay*sin,c=(float)(omega*omega)*sin;
        void Step(ref float tip,ref float velocity,float load){
            float target=Clip(load*compliance,-1.45f,3.58f);
            float error=tip-target;
            tip=target+a*error+sin*velocity;
            velocity=b*velocity-c*error;
        }
        Step(ref left,ref leftSpeed,lift-delta);
        Step(ref right,ref rightSpeed,lift+delta);
    }
}
