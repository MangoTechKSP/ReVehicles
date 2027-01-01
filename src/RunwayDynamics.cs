using UnityEngine;

// One set of gear stations for the live Part and the standalone PhysX test.
// X is across the runway. Z is measured from the aircraft construction datum.
internal sealed class RunwayDynamics
{
    internal struct Strut
    {
        internal float x,z,share,steering,baseline,length;
        internal int group,axle;
        internal bool skid;
    }
    internal readonly Strut[] points=new Strut[16];
    internal int Count {get;private set;}
    internal float MainShare {get;private set;}
    internal float Holding(float thrust,float slopeForce,float speed)=>MainShare>.01f?
        (thrust+slopeForce)/MainShare*Mathf.Clamp01(1.5f-Mathf.Abs(speed)):0;

    Airliner aircraft;
    float rotationBlend;
    // A keyboard can ask for full aft stick in one physics tick. While
    // supported, progressively unload the elevator near the aft envelope
    // and damp an excessive rotation rate. Never set attitude or velocity.
    // Release after liftoff, including brief losses of contact over seams.
    internal float Rotation(Airliner type,float elevator,bool wheels,float forward,float pitch,float rate,float dt)
    {
        rotationBlend=wheels&&forward>30?1:Mathf.MoveTowards(rotationBlend,0,dt/1.65f);
        if(rotationBlend<=0||elevator<=0)return elevator;
        // Conservative ground pitch references for the modeled colliders.
        // They are independent of the airborne stall AoA limit.
        // Concorde's tail roller, aft of the pressure shell, is the
        // limiting point on the runway. Begin easing the elevons before
        // the roller touches even with the main struts fully loaded.
        float stop=type==Airliner.Concorde?10.2f:type==Airliner.A388?8.2f:
            type==Airliner.Max9||type==Airliner.B739||type==Airliner.B78X?5.2f:
            JetModel.Is787(type)||JetModel.Is777(type)||JetModel.IsJumbo(type)||type==Airliner.A333?5.6f:
            JetModel.Is737(type)?5.8f:JetModel.LongBus(type)?6.5f:7.5f;
        float advance=Mathf.Max(0,rate)*.27f;
        float fraction=Mathf.SmoothStep(1,0,(pitch+advance-stop+1.8f)/1.8f);
        float command=Mathf.Max(0,elevator*fraction-.26f*Mathf.Max(0,rate-2.25f));
        return Mathf.Lerp(elevator,command,rotationBlend);
    }

    bool Is388=>aircraft==Airliner.A388;
    bool IsConcorde=>aircraft==Airliner.Concorde;
    bool IsJumbo=>JetModel.IsJumbo(aircraft);
    bool IsIntercontinental=>aircraft==Airliner.B748;
    bool Is333=>aircraft==Airliner.A333;
    bool Is787=>JetModel.Is787(aircraft);
    bool Is788=>aircraft==Airliner.B788;
    bool Is78X=>aircraft==Airliner.B78X;
    bool Is777=>JetModel.Is777(aircraft);
    bool Is767=>JetModel.Is767(aircraft);
    bool IsTwinBoeing=>Is767||JetModel.Is757(aircraft);
    bool airbus=>JetModel.IsAirbus(aircraft);
    internal void Layout(Airliner type,float speed,float yaw,bool steerEnabled,float semiLeverTilt,bool leverLocked,float? noseAngle=null)
    {
        aircraft=type;
        Count=0;MainShare=0;
        if(Is388){
            for(int station=0;station<5;station++)
                for(int axle=0;axle<Airbus380.Axles(station);axle++)
                    Wheel(Airbus380.GearX(station),Airbus380.GearZ(station)+Jet.AxleOffset388(station,axle),
                        Airbus380.Share(station)/Airbus380.Axles(station),yaw,station,axle);
        }else if(IsConcorde){
            float steer=steerEnabled?(noseAngle??ConcordeSystems.Pedals(yaw,speed)):0;
            Wheel(0,ConcordeSystems.NoseZ,ConcordeSystems.Share,steer,axle77w:0);
            for(int side=-1;side<=1;side+=2)
            for(int axle=0;axle<2;axle++)
                Wheel(side*ConcordeSystems.Track*.5f,
                    ConcordeSystems.MainZ+(axle==0?Jet.AxleC:-Jet.AxleC),(1-ConcordeSystems.Share)*.25f,0,axle77w:axle);
            Wheel(0,ConcordeSystems.Z(Jet.TailStationC),.104f,0,axle77w:2);
        }
        else if(IsJumbo){
            for(int i=0;i<5;i++)Wheel(IsIntercontinental?Intercontinental.GearX(i):JumboModel.Track(i),
                IsIntercontinental?Intercontinental.GearZ(i):JumboModel.Station(i),JumboModel.Share(i),yaw,i);
        }else if(Is333){
            float steer=Airbus333.NoseSteer(yaw,speed);
            Wheel(0,Airbus333.NoseZ,Airbus333.NoseShare,steer,axle77w:0);
            const float share=(1-Airbus333.NoseShare)*.25f;
            for(int side=-1;side<=1;side+=2){
                float track=side*Airbus333.Track*.5f;
                Wheel(track,Airbus333.MainZ+Airbus333.Axle,share,0,axle77w:0);
                Wheel(track,Airbus333.MainZ-Airbus333.Axle,share,0,axle77w:1);
            }
        }else if(Is787){
            float steer=Boeing789.NoseSteer(yaw,speed);
            float noseShare=Is78X?Boeing78X.NoseShare:Is788?Boeing788.NoseShare:Boeing789.NoseShare;
            Wheel(0,Boeing789.NoseZ,noseShare,steer,axle77w:0);
            float share=(1-noseShare)*.25f,main=JetModel.MainStation(aircraft);
            float axle=Is788?Boeing788.Axle:Boeing789.Axle,rise=0,transfer=0;
            if(Is78X){
                Boeing78X.AxleOffsets(semiLeverTilt,out axle,out rise);
                if(leverLocked)transfer=.48f*semiLeverTilt/Boeing78X.TakeoffTilt;
            }
            for(int side=-1;side<=1;side+=2){
                float x=side*Boeing789.MainTrack*.5f;
                Wheel(x,main+axle,share*(1-transfer),0,axle77w:0,height:rise);
                Wheel(x,main-axle,share*(1+transfer),0,axle77w:1,height:-rise);
            }
        }else if(Is777){
            float taxiSpeed=speed;
            float steer=Boeing777.NoseSteer(yaw,taxiSpeed);
            float rearSteer=Boeing777.RearSteer(steer);
            Wheel(0,JetModel.NoseStation(aircraft),Boeing777.NoseShare,steer,axle77w:0);
            const float load=(1-Boeing777.NoseShare)/6f;
            for(int side=-1;side<=1;side+=2){
                float track=side*Boeing777.MainTrack*.5f;
                Wheel(track,Boeing777.MainZ+Boeing777.FrontAxle,load,0,axle77w:0);
                Wheel(track,Boeing777.MainZ,load,0,axle77w:1);
                Wheel(track,Boeing777.MainZ-Boeing777.AftAxle,load,rearSteer,axle77w:2);
            }
        }else if(IsTwinBoeing){
            float halfTrack=(Is767?Boeing767.MainTrack:Boeing757.MainTrack)*.5f;
            float noseShare=Is767?Boeing767.NoseShare:Boeing757.NoseShare,share=(1-noseShare)*.5f;
            float main=JetModel.MainStation(aircraft),nose=JetModel.NoseStation(aircraft);
            Wheel(-halfTrack,main,share,0);
            Wheel(0,nose,noseShare,yaw);
            Wheel(halfTrack,main,share,0);
        }else
        {
            float main=JetModel.MainStation(aircraft),offset=airbus?3.795f:JetModel.Vintage(aircraft)?JetModel.ClHalfTrack:2.86f;
            Wheel(0, JetModel.NoseStation(aircraft), 1f/9, yaw);
            Wheel(-offset, main, 4f/9, 0);
            Wheel(offset, main, 4f/9, 0);
        }
    }

    void Wheel(float x,float y,float share,float steering,int group=-1,int axle77w=-1,float height=0)
    {
        float baseline=Is388?Airbus380.Ground+2.65f:group>=0?-3.98f:IsConcorde?(axle77w==2?Jet.TailBottomC+.523f:ConcordeSystems.Ground+2.40f):Is333?Airbus333.Ground+2.213f:Is787?(Is788?Boeing788.Ground:Boeing789.Ground)+2.11f:
            Is777?Boeing777.Ground+2.33f:Is767?Boeing767.Ground+1.94f:IsTwinBoeing?Boeing757.Ground+1.78f:airbus?-2.30f:-1.7f;
        float rayLength = Is388?2.78f:IsConcorde?(axle77w==2?.523f:2.40f+ConcordeSystems.Droop):Is333?2.337f:Is787?2.222f:Is777?2.465f:Is767?2.06f:IsTwinBoeing?1.89f:1.7f;
        if(x!=0)MainShare+=share;
        points[Count++]=new Strut{x=x,z=y,share=share,steering=steering,baseline=baseline+height,
            length=rayLength,group=group,axle=axle77w,skid=IsConcorde&&axle77w==2};
    }
    internal float Steer(Strut wheel,float speed)
    {
        int group=wheel.group,axle77w=wheel.axle;
        float steering=wheel.steering;
        return Is388?Airbus380.Steer(group,axle77w,steering,speed):group>=0?JumboModel.Steer(group,steering,speed):
            axle77w>=0?steering:JetModel.Steering(steering,speed);
    }

    // KSP can restore a prefab's inertia on the next physics tick. The editor
    // mesh can be collider-free at that point. These are lower bounds in the
    // aircraft axes, derived from the wheelbase and span in metres. The Part
    // frame has +Y forward, while the visual frame has +Z forward.
    internal static bool Ready(float mass,float dryMass,bool packed,bool kinematic)=>
        !packed&&!kinematic&&mass>=Mathf.Max(.01f,dryMass*.95f)&&mass<float.PositiveInfinity;

    internal static Vector3 MinimumInertia(Airliner type,float mass)
    {
        float span=35.79f*JetModel.SpanRatio(type);
        float baseLength=JetModel.NoseStation(type)-JetModel.MainStation(type);
        float pitch=Mathf.Max(.46f*baseLength,.168f*span);
        float roll=.143f*span;
        if(type==Airliner.Concorde)pitch=Mathf.Max(pitch,12f);
        return mass*new Vector3(pitch*pitch,pitch*pitch+roll*roll,roll*roll);
    }
    internal static bool EnsureInertia(Rigidbody body,Transform model,Airliner type)
    {
        var limit=MinimumInertia(type,body.mass);
        var inertia=body.inertiaTensor;
        Quaternion axes=Quaternion.Inverse(body.rotation)*model.rotation;
        Quaternion basis=Quaternion.Inverse(body.inertiaTensorRotation)*axes;
        // Project each principal inverse inertia onto the model axes.
        float Effective(Vector3 direction){
            var a=basis*direction;
            return 1/(a.x*a.x/inertia.x+a.y*a.y/inertia.y+a.z*a.z/inertia.z);
        }
        var actual=new Vector3(Effective(Vector3.right),Effective(Vector3.up),Effective(Vector3.forward));
        if(actual.x>=limit.x*.999f&&actual.y>=limit.y*.999f&&actual.z>=limit.z*.999f)return false;
        float Bound(float value,float min)=>value>=min&&value<float.PositiveInfinity?value:min;
        body.inertiaTensorRotation=axes;
        body.inertiaTensor=new Vector3(Bound(actual.x,limit.x),Bound(actual.y,limit.y),Bound(actual.z,limit.z));
        return true;
    }

    // Preserve the calibrated static spring at zero shaft velocity. Set
    // damping from the local tangent of the load curve and the actual mass.
    // A stationary, already compressed strut must ease out on unpack, even
    // if the ground is initially above the uncompressed tyre position.
    internal static float Support(Airliner type,float share,float stroke,float vertical,float mass,float speed,float dt)
    {
        if(!(stroke>0&&share>0&&mass>0&&dt>0))return 0;
        float spring=JetModel.NormalForce(1,stroke,0,type);
        float tangent=(spring-JetModel.NormalForce(1,Mathf.Max(0,stroke-.003f),0,type))/Mathf.Min(stroke,.003f);
        float damping=Mathf.Min(1.78f*Mathf.Sqrt(mass*Mathf.Max(0,tangent)),1.12f*mass/dt);
        // The long nose gear supports only 8.2% of static weight but
        // absorbs the pitch energy of much more than that at touchdown.
        // Convert the pitch inertia at the nose contact to point mass
        // before applying critical damping to the compressed oleo.
        if(type==Airliner.Concorde&&share==ConcordeSystems.Share&&vertical<0){
            const float arm=ConcordeSystems.NoseZ-ConcordeSystems.Center;
            const float radius=12f;
            const float effective=1/(1+arm*arm/(radius*radius));
            float ratio=effective/share;
            float extra=Mathf.Min(damping*Mathf.Sqrt(ratio),mass*ratio*.83f/dt);
            damping=Mathf.Lerp(damping,extra,Mathf.SmoothStep(0,1,(speed-3)/6));
        }
        float normal=Mathf.Max(0,spring-damping*vertical);
        float sink=Mathf.Max(0,-vertical);
        // Braking transfers weight to the nose. A cap too close to the
        // nominal nose share makes the body pitch through the runway.
        float limit=mass*(9.81f+Mathf.Clamp((1.24f-vertical)/.067f,0,23));
        limit+=mass*Mathf.Clamp01((speed-3f)*.2f)*21;
        float structural=JetModel.NormalForce(1,stroke,-sink,type);
        if(vertical<0){
            // Tyre deflection precedes full hydraulic resistance. Feed the
            // damper in over the first 15 cm, leaving static support intact.
            float onset=Mathf.SmoothStep(.58f,1f,stroke/.15f);
            normal=spring+onset*(Mathf.Max(normal,structural)-spring);
        }
        // The long Concorde leg has only 235 mm left above its design
        // stance. Engage the end buffer progressively before it bottoms.
        if(type==Airliner.Concorde&&stroke>.405f){
            float end=(stroke-.405f)/.07f;
            normal+=mass*(16*end*end+9*end*sink);
        }
        return share*Mathf.Min(normal,Mathf.Min(limit,JetModel.NormalForce(1,stroke,-50f,type)));
    }
    internal static Vector3 Tyre(Vector3 local,Vector3 ahead,Vector3 surface,float normal,bool brake,float loadMass,float dt,float hold)
    {
        var side=Vector3.Cross(ahead,surface);
        float lateral=Vector3.Dot(local,side),rolling=Vector3.Dot(local,ahead);
        float budget=loadMass*.50f/Mathf.Max(.001f,dt);
        float grip=brake?Mathf.Lerp(.65f,.42f,Mathf.Clamp01((Mathf.Abs(rolling)-1.5f)/8.5f)):.012f;
        var force=-side*(lateral*Mathf.Min(.68f*normal,budget))-
            ahead*(Mathf.Clamp(rolling,-1,1)*Mathf.Min(normal*grip,budget));
        if(brake)force-=ahead*hold;
        return Vector3.ClampMagnitude(force,normal*(brake?.74f:.78f));
    }
    internal void Loads(Airliner type,float alpha,float flap,float highLift,float liftSpoiler,float symmetric,
        float gear,float mach,float noseDegreesC,out float cl,out float drag)
    {
        aircraft=type;
        cl = Is388?Airbus380.Lift(alpha,flap,liftSpoiler):IsConcorde?ConcordeSystems.Lift(alpha,mach):IsJumbo?JumboModel.Lift(alpha,flap,liftSpoiler):Is333?Airbus333.Lift(alpha,flap,liftSpoiler):Is787?Boeing789.Lift(alpha,flap,liftSpoiler):Is777?Boeing777.Lift(alpha,flap,liftSpoiler):Is767?Boeing767.Lift(alpha,flap,liftSpoiler):IsTwinBoeing?Boeing757.Lift(alpha,flap,liftSpoiler):JetModel.Lift(alpha, highLift, liftSpoiler);
        drag = Is388?Airbus380.Drag(cl,flap,symmetric,gear,alpha,mach):IsConcorde?ConcordeSystems.Drag(cl,alpha,mach,gear,noseDegreesC):IsJumbo?JumboModel.Drag(cl,flap,symmetric,gear,alpha,mach,IsIntercontinental):
            Is333?Airbus333.Drag(cl,flap,symmetric,gear,alpha,mach):Is78X?Boeing78X.Drag(cl,flap,symmetric,gear,alpha,mach):Is788?Boeing788.Drag(cl,flap,symmetric,gear,alpha,mach):Is787?Boeing789.Drag(cl,flap,symmetric,gear,alpha,mach):Is777?Boeing777.Drag(cl,flap,symmetric,gear,alpha,mach,aircraft==Airliner.B772):Is767?Boeing767.Drag(cl,flap,symmetric,gear,alpha,mach,aircraft==Airliner.B762):
            IsTwinBoeing?Boeing757.Drag(cl,flap,symmetric,gear,alpha,mach,aircraft==Airliner.B753):JetModel.Drag(cl, highLift, symmetric, gear, alpha,aircraft);
    }
}
