using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
using System.Text.RegularExpressions;
using UnityEngine;

// Isolated, manually stepped Unity 2019 PhysX scene. All distances and
// velocities are in a local runway frame. No game process is involved.
public static partial class RunwayHost
{
    static void Require(bool ok,string why){if(!ok)throw new Exception(why);}
    internal static float Height(Airliner t)
    {
        if(t==Airliner.Concorde)return -ConcordeSystems.Ground;
        if(t==Airliner.A388)return -Airbus380.Ground;
        if(t==Airliner.A333)return -Airbus333.Ground;
        if(JetModel.IsJumbo(t))return 5.48f;
        if(JetModel.Is787(t))return t==Airliner.B788?-Boeing788.Ground:-Boeing789.Ground;
        if(JetModel.Is777(t))return -Boeing777.Ground;
        if(JetModel.Is767(t))return -Boeing767.Ground;
        if(JetModel.Is757(t))return -Boeing757.Ground;
        return JetModel.IsAirbus(t)?3.80f:3.20f;
    }
    public static void Run()=>Run(false);
    public static void Hulls()=>Run(true);
    public static void Keyboard()=>Run(true,true);
    public static void Departures()
    {
        Keyboard();
        Landings();
    }
    // A real turn, a brake application after reducing to idle, then a
    // second taxi start. Keep all hull colliders and use the same wheel
    // heading, brake and tyre forces as the Part.
    sealed class TaxiTrial
    {
        internal readonly int side;
        internal TaxiTrial(int side){this.side=side;}
        internal const float Release=12,Turn=21,Straight=31,Brake=34,Park=41,Restart=46,End=52;
        internal bool Braking(float t)=>t<Release||t>=Brake&&t<Restart;
        internal float Throttle(float t)=>Braking(t)?0:.15f;
        internal float Yaw(float t)=>t>=Turn&&t<Straight?side:0;
        internal ConcordeSystems.GroundSteering steering;
        float heading,entry,stopDistance,parkSpeed,drift,secondStart,bank,turnRate,maxSteer;
        Vector3 brakeAt,parked;
        internal void Check(float t,Rigidbody frame,Transform model,bool wheels)
        {
            if(t<Release)return;
            Require(wheels,"loss of support at "+t);
            Vector3 v=frame.velocity;
            bank=Mathf.Max(bank,Mathf.Abs(model.right.y)*Mathf.Rad2Deg);
            maxSteer=Mathf.Max(maxSteer,Mathf.Abs(steering.Angle));
            if(t<Turn)entry=Vector3.Dot(model.forward,v);
            if(t>=Turn&&t<Straight)turnRate=Mathf.Max(turnRate,side*frame.angularVelocity.y*Mathf.Rad2Deg);
            if(t<Brake){
                heading=side*Mathf.Atan2(model.forward.x,model.forward.z)*Mathf.Rad2Deg;
                brakeAt=frame.position;
            }else if(t<Park){
                stopDistance=Vector3.Distance(brakeAt,frame.position);
                parked=frame.position;
            }else if(t<Restart){
                drift=Mathf.Max(drift,Vector3.Distance(parked,frame.position));
                parkSpeed=Mathf.Max(parkSpeed,v.magnitude);
            }else secondStart=Vector3.Dot(frame.position-parked,model.forward);
        }
        internal void Finish(Airliner type,float dt)
        {
            Debug.Log($"RVTEST turn {type} dt {dt} side {side} entry {entry:F2} m/s tiller {maxSteer:F2} heading {heading:F2} deg rate {turnRate:F2} deg/s bank {bank:F2} stop {stopDistance:F2} m residual {parkSpeed:F4} m/s drift {drift:F4} m restart {secondStart:F2} m");
            if(type==Airliner.Concorde)
                Require(maxSteer>59.9f&&maxSteer<=60&&heading>65&&heading<85&&
                    !steering.Tiller&&Mathf.Abs(steering.Angle)<.01f,"tiller travel and return");
            Require(entry>.45f&&heading>1&&turnRate>.1f&&bank<4,"steering response");
            Require(stopDistance<18&&parkSpeed<.03f&&drift<.05f&&secondStart>.45f,"stop and restart");
        }
    }
    public static void TaxiChecks()=>Run(true,false,true);
    public static void PilotChecks()
    {
        RunConcorde(true);
    }
    public static void ConcordeChecks()
    {
        RunConcorde(false);
    }
    static void RunConcorde(bool guided)
    {
        UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene);
        bool was=Physics.autoSimulation;
        Physics.autoSimulation=false;
        var pad=new GameObject("Concorde test strip").AddComponent<BoxCollider>();
        pad.gameObject.layer=15;
        pad.size=new Vector3(300,1,10000);
        pad.transform.position=new Vector3(0,-.5f,4000);
        int total=0,bad=0;
        try{
            Physics.SyncTransforms();
            const float dry=ConcordeSystems.Dry;
            float tank=(float)(ConcordeSystems.FuelKg*.001);
            if(guided){
                foreach(float dt in new[]{.02f,.04f})
                foreach(float mass in new[]{102.7f,dry+77,dry+tank,ConcordeSystems.Takeoff}){
                    try{Test(Airliner.Concorde,mass,dt,0,true,true,true,0,true,true,false,true);}
                    catch(Exception e){bad++;Debug.LogError("RVFAIL pilot "+mass+" dt "+dt+" "+e.Message);}
                    total++;
                }
                Debug.Log($"RVTEST pilot cases {total} failed {bad}");
                Require(bad==0,"Concorde guided departure checks");
                return;
            }
            foreach(float dt in new[]{.02f,.04f})
            foreach(float mass in new[]{dry+.1f*tank,dry+.25f*tank,dry+.5f*tank,dry+77,
                ConcordeSystems.DryRunLimit,dry+tank,ConcordeSystems.Takeoff}){
                // Keep the heavy dry runs as comparisons with reheat.
                // Report their measured distances separately from the advised setup.
                foreach(bool wet in new[]{false,true}){
                    try{Test(Airliner.Concorde,mass,dt,0,true,true,true,0,true,wet);}
                    catch(Exception e){bad++;Debug.LogError("RVFAIL weight "+mass+" dt "+dt+" wet "+wet+" "+e.Message);}
                    total++;
                    if(!wet&&mass>ConcordeSystems.DryRunLimit)continue;
                    try{Test(Airliner.Concorde,mass,dt,0,true,true,true,0,true,wet,true);}
                    catch(Exception e){bad++;Debug.LogError("RVFAIL taps "+mass+" dt "+dt+" wet "+wet+" "+e.Message);}
                    total++;
                }
            }
            Debug.Log($"RVTEST weight cases {total} failed {bad}");
            Require(bad==0,"Concorde departure checks");
        }finally{
            UnityEngine.Object.DestroyImmediate(pad.gameObject);
            Physics.autoSimulation=was;
        }
    }
    static void Run(bool hulls,bool keyboard=false,bool turning=false)
    {
        UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene);
        bool was=Physics.autoSimulation;
        Physics.autoSimulation=false;
        var pad=new GameObject("Static runway").AddComponent<BoxCollider>();
        pad.gameObject.layer=15;
        pad.size=new Vector3(300,1,10000);
        pad.transform.position=new Vector3(0,-.5f,4000);
        int bad=0;
        try{
            Physics.SyncTransforms();
            int trials=0;
            FleetAction((type,mass,fuel)=>{
                try{
                    if(turning){
                        foreach(float dt in new[]{.02f,.04f})
                        foreach(int sign in new[]{-1,1}){
                            Test(type,mass+fuel,dt,0,false,true,turn:new TaxiTrial(sign));
                            trials++;
                        }
                        return;
                    }
                    Test(type,mass+fuel,.020f,0,true,hulls,keyboard);
                    if(keyboard&&type==Airliner.Concorde){
                        Test(type,mass+fuel,.020f,0,false,true,false,1);
                        Test(type,mass+fuel,.020f,0,false,true,false,2);
                        Test(type,mass+fuel,.040f,0,false,true,false,3);
                    }
                    if(hulls){trials++;return;}
                    Test(type,mass,.020f,-.18f,false);
                    Test(type,mass+fuel,.040f,.22f,false);
                    Test(type,mass+fuel,.080f,-.08f,false);
                    trials++;
                }catch(Exception e){Debug.Log("RUNWAY FAIL "+type+" "+e.Message);bad++;}
            });
            Require(bad==0,"Runway failures "+bad);
            Require(trials>0,"empty runway suite");
            if(turning)Debug.Log("RVTEST turns "+trials+" stop and restart trials");
            else if(keyboard)Debug.Log("RVTEST keyboard "+trials+" departures");
            else if(hulls)Debug.Log("RVTEST full hulls "+trials+" departures");
            else Debug.Log("RVTEST runway "+trials+" departures and "+(3*trials)+" additional stability cases");
        }finally{
            UnityEngine.Object.DestroyImmediate(pad.gameObject);
            Physics.autoSimulation=was;
        }
    }
    static void Test(Airliner type,float mass,float dt,float offset,bool depart,bool hulls=false,bool keyboard=false,int taxi=0,bool weightTest=false,bool wet=false,bool taps=false,bool briefed=false,TaxiTrial turn=null)
    {
        var frame=new GameObject("Body").AddComponent<Rigidbody>();
        Jet visual=null;
        Collider[] colliders=null;
        float height=Height(type);
        float clearance=1000;
        string closest="";
        try{
            frame.useGravity=false;
            frame.angularDrag=frame.drag=0;
            frame.mass=mass;
            frame.sleepThreshold=0;
            frame.transform.SetPositionAndRotation(new Vector3(0,height+offset,0),Quaternion.Euler(90,0,0));
            frame.centerOfMass=Vector3.zero;
            var model=new GameObject("model").transform;
            model.SetParent(frame.transform,false);
            model.localRotation=Quaternion.Euler(-90,0,0);
            model.localPosition=Vector3.down*JetModel.Center(type);
            if(hulls){
                visual=new Jet(null,type);
                AircraftHulls.Install(visual,type,true);
                var bounds=visual.root.Find("Gear placement bounds");
                Require(bounds!=null,"missing gear envelope");
                float bottom=100;
                Physics.SyncTransforms();
                foreach(var c in bounds.GetComponentsInChildren<Collider>())bottom=Mathf.Min(bottom,c.bounds.min.y);
                Require(Mathf.Abs(bottom+height)<.01f,"placement "+bottom+" design "+height);
                bounds.gameObject.SetActive(false);
                colliders=visual.root.GetComponentsInChildren<Collider>();
                Require(colliders.Length>=3,"no hull");
                // Run all attached collision shapes, without dragging the
                // renderer hierarchy through thousands of simulation ticks.
                foreach(var c in colliders)c.transform.SetParent(model,false);
            }
            Physics.SyncTransforms();
            if(hulls)frame.ResetInertiaTensor();
            Require(!RunwayDynamics.Ready(1,mass,false,false)&&!RunwayDynamics.Ready(mass,mass,true,false)&&
                !RunwayDynamics.Ready(mass,mass,false,true)&&RunwayDynamics.Ready(mass,mass,false,false),"mass gate");
            Require(Vector3.Dot(model.forward,Vector3.forward)>.999f&&Vector3.Dot(model.up,Vector3.up)>.999f,"initial axes");
            var rig=new RunwayDynamics();
            rig.Layout(type,0,0,true,0,false);
            float fraction=0;
            for(int i=0;i<rig.Count;i++)if(!rig.points[i].skid)fraction+=rig.points[i].share;
            Require(Mathf.Abs(fraction-1)<.001f,"axle shares "+fraction);
            float cruise=type==Airliner.Concorde?ConcordeSystems.RotateEas(mass):JetModel.IsJumbo(type)||JetModel.Is787(type)||JetModel.Is777(type)||type==Airliner.A388?86:81;
            float climb=0,angle=0,peak=0,staticSpeed=0,travel=0,strokeMax=0;
            float throttle=0,control=0,thrust=0,gear=1;
            var power=new Powerplant();
            float groundDistance=0,speedOff=0,liftTime=0,peakPitch=0;
            float release=keyboard||taxi==1?5:taxi==2?12:18;
            float firstMetre=-1,tailCompression=0;
            // Old-save trial starts with an extreme aft trim load. Let the
            // measured CG migrate under pump control while the brakes hold.
            bool recovery=briefed&&mass<110;
            float aft=recovery?ConcordeSystems.RestoreTrim(19800,(mass-ConcordeSystems.Dry)*1000,true):0;
            int transfer=recovery?2:0;
            float positive=0,gearDelay=-1,lowPowerDistance=0,initialTrim=0;
            bool gearSelected=false;
            var services=new ConcordeServices();
            var nose=new ConcordeSystems.NoseDrive();
            if(briefed)release=recovery?90:16;
            if(turn!=null)release=TaxiTrial.Release;
            float distanceAtRelease=0;
            float key=0,nextPress=0,cueAt=-1;
            bool bigTwin=JetModel.Is777(type)||JetModel.Is757(type)||JetModel.Is767(type);
            bool lifted=false,contact=false;
            float tilt=0;
            int detent=JetModel.InitialFlaps(type,-1,false,true);
            float flap=JetModel.FlapCommand(type,detent,false);
            float takeoffMix=type==Airliner.A321Xlr?1:0;
            for(int step=0;step<(turn!=null?TaxiTrial.End:depart?111+(recovery?90:0):22)/dt;step++){
                float clock=step*dt;
                var body=frame.transform;
                // Challenge the callback with an undersized, rotated inertia
                // during unpack and again on the engine activation frame.
                if(!hulls&&(step==0||step==Mathf.RoundToInt(5/dt))){
                    frame.inertiaTensor=Vector3.one*mass;
                    frame.inertiaTensorRotation=Quaternion.Euler(50,31,12);
                    Require(RunwayDynamics.EnsureInertia(frame,model,type),"inertia recovery");
                }
                RunwayDynamics.EnsureInertia(frame,model,type);
                if(briefed){
                    transfer=ConcordeSystems.TrimMode(transfer,!lifted);
                    aft=ConcordeSystems.TrimFuel(aft,(mass-ConcordeSystems.Dry)*1000,0,transfer,dt);
                    float shift=ConcordeSystems.TrimOffset(aft,mass);
                    if(step==0)initialTrim=shift;
                    if(aft>0||frame.centerOfMass.y!=0)frame.centerOfMass=Vector3.up*shift;
                }
                bool brake=briefed?clock<release:!keyboard&&(clock<release||!depart&&taxi==0);
                var v=frame.velocity;
                var f=model.forward;
                float forward=Vector3.Dot(v,f);
                float speed=v.magnitude;
                bool locked=false;
                if(type==Airliner.B78X){
                    locked=Boeing78X.RotationLock(contact,!lifted,true,brake,forward,throttle);
                    tilt=Boeing78X.AdvanceTilt(tilt,!lifted,contact,locked,JetModel.PitchDegrees(f.y),dt);
                }
                float yaw=0;
                bool steerEnabled=true;
                if(turn!=null){
                    yaw=turn.Yaw(clock);
                    brake=turn.Braking(clock);
                    if(type==Airliner.Concorde){
                        services.Step(dt,brake,false,forward*1.9438445f,101.325f,throttle,clock<5?15:0,
                            power.n[0],power.n[1],power.n[2],power.n[3]);
                        brake&=services.Brakes;
                        steerEnabled=services.Steer;
                    }
                }
                if(turn!=null&&type==Airliner.Concorde)
                    turn.steering.Advance(yaw,yaw,speed,turn.Throttle(clock),steerEnabled&&contact,dt);
                rig.Layout(type,speed,yaw,steerEnabled,tilt,locked,turn?.steering.Angle);
                int wheels=0;
                if(gear>.99f)for(int i=0;i<rig.Count;i++){
                    var p=rig.points[i];
                    var from=model.TransformPoint(p.x,p.baseline,p.z);
                    if(!Physics.Raycast(from,-model.up,out RaycastHit hit,p.length,1<<15,QueryTriggerInteraction.Ignore))continue;
                    float stroke=p.length-hit.distance;
                    strokeMax=Mathf.Max(strokeMax,stroke);
                    if(p.skid&&clock>=release)tailCompression=Mathf.Max(tailCompression,stroke);
                    var local=frame.GetPointVelocity(hit.point);
                    float load=RunwayDynamics.Support(type,p.share,stroke,local.y,mass,speed,dt);
                    if(load<=0)continue;
                    if(!p.skid)wheels++;
                    float steer=rig.Steer(p,local.magnitude);
                    var ahead=Vector3.ProjectOnPlane(Quaternion.AngleAxis(steer,hit.normal)*f,hit.normal).normalized;
                    var tyre=RunwayDynamics.Tyre(local,ahead,hit.normal,load,p.x!=0&&brake,mass*p.share,dt,
                        rig.Holding(thrust*Vector3.Dot(f,ahead),0,Vector3.Dot(local,ahead))*p.share);
                    frame.AddForceAtPosition(load*hit.normal+tyre,hit.point);
                }
                contact=wheels>0;
                // Use idle through the starter interval, then test a powered brake hold.
                throttle=keyboard?(clock<5?0:1):clock<16?0:clock<release?.5f:depart?1:0;
                if(turn!=null)throttle=turn.Throttle(clock);
                if(taxi!=0)throttle=taxi==2&&clock>=release?.15f:0;
                if(briefed){
                    throttle=clock<release?0:clock<release+4?.15f:1;
                    if(clock<release+4)lowPowerDistance=body.position.z;
                    services.Step(dt,brake,false,forward*1.9438445f,101.325f,throttle,clock<5?15:0,
                        power.n[0],power.n[1],power.n[2],power.n[3]);
                    if(clock>=5&&services.Essential&&services.Nose(true))nose.Advance(2,dt);
                    if(clock>=release&&clock<release+dt){
                        Require(!ConcordeSystems.AwaitTrim(aft)&&services.Brakes&&services.Steer&&
                            nose.Degrees>4.99f&&nose.Visor==1&&power.n[0]>=ConcordeSystems.Idle,"taxi configuration");
                    }
                    positive=ConcordeSystems.ClimbTime(positive,!contact,frame.velocity.y,dt);
                    if(!gearSelected&&positive>=ConcordeSystems.ConfirmClimb){
                        gearSelected=true;gearDelay=positive;
                    }
                }
                thrust=power.Step(type,1.225f,speed/340,throttle,dt,clock>=5,wet&&(!briefed||clock>=11));
                if(lifted){
                    bool twin=bigTwin||JetModel.Is787(type)||type==Airliner.A333;
                    if(!briefed||gearSelected&&services.Gear(true))gear=JetModel.GearTravel(type,gear,true,dt);
                    if(clock>liftTime+6){
                        flap=JetModel.Approach(flap,0,dt,JetModel.IsJumbo(type)?36:twin?30:24);
                        takeoffMix=JetModel.Approach(takeoffMix,0,dt,3);
                    }
                }
                float pitchAngle=Mathf.Asin(Mathf.Clamp(f.y,-1,1))*Mathf.Rad2Deg;
                float targetPitch=type==Airliner.Concorde?13:10;
                float request=forward>cruise?Mathf.Clamp((targetPitch-pitchAngle)*.19f+.19f,-1,1):0;
                if(keyboard){
                    // Stage into full power with brakes off, use the new part's flap preset.
                    // Approximate discrete pilot decisions every 180 ms.
                    if(clock>=nextPress){
                        nextPress=clock+.18f;
                        if(briefed&&!gearSelected){
                            // Read the cue on the next decision and allow
                            // a reaction. Release S at ten degrees.
                            if(forward>=cruise&&cueAt<0)cueAt=clock;
                            key=cueAt>=0&&clock-cueAt>=.3f&&pitchAngle<ConcordeSystems.ReleasePitch?1:0;
                        }else if(taps&&!lifted){
                            // Allow a pilot reaction and release every other
                            // sample until the pitch cue, then establish climb.
                            if(forward>=cruise&&cueAt<0)cueAt=clock;
                            key=cueAt>=0&&clock-cueAt>=.30f&&key<=0&&
                                pitchAngle<ConcordeSystems.ReleasePitch?1:0;
                        }else key=forward<cruise?0:pitchAngle<targetPitch?1:pitchAngle>targetPitch+3?-1:0;
                    }
                    request=key;
                }
                peakPitch=Mathf.Max(peakPitch,pitchAngle);
                control=Mathf.MoveTowards(control,request,dt/.21f);
                float alpha=Mathf.Atan2(-Vector3.Dot(v,model.up),Mathf.Max(.1f,forward));
                rig.Loads(type,alpha,flap,JetModel.HighLift(type,flap,0,takeoffMix),0,0,gear,speed/340,5,out var cl,out var drag);
                float q=JetModel.DynamicLoad(1.225f,Mathf.Max(0,forward),type);
                float beta=Mathf.Asin(Mathf.Clamp(Vector3.Dot(v,model.right)/Mathf.Max(.1f,speed),-1,1));
                float qS=JetModel.DynamicLoad(1.225f,speed,type);
                float elevator=rig.Rotation(type,control,contact,forward,pitchAngle,
                    -Vector3.Dot(frame.angularVelocity,model.right)*Mathf.Rad2Deg,dt);
                AircraftForces.Apply(type,frame,model,v,thrust,q*cl,drag,qS,q,alpha,beta,elevator,0,yaw,0,0);
                frame.AddForce(Vector3.down*(9.81f*mass));
                Physics.Simulate(dt);
                frame.transform.SetPositionAndRotation(frame.position,frame.rotation);
                if(hulls&&body.position.y<height+4&&
                    (step==0||speed>40||Mathf.Abs(frame.velocity.y)>.05f)){
                    foreach(var c in colliders){
                        float gap=c.bounds.min.y;
                        if(gap<clearance){clearance=gap;closest=c.name;}
                    }
                }
                if(taxi!=0&&clock>=release&&firstMetre<0&&body.position.z-distanceAtRelease>=1)firstMetre=clock-release;
                turn?.Check(clock,frame,model,contact);
                if(clock<release||!depart&&taxi==0&&turn==null){
                    distanceAtRelease=body.position.z;
                    angle=Mathf.Max(angle,Mathf.Abs(pitchAngle),Mathf.Abs(model.right.y)*57.3f);
                    peak=Mathf.Max(peak,body.position.y-height-Mathf.Max(0,offset));
                    if(clock>4)staticSpeed=Mathf.Max(staticSpeed,Mathf.Abs(frame.velocity.y));
                    travel=Mathf.Max(travel,Mathf.Abs(body.position.z));
                    Require(Mathf.Abs(body.position.y-height)<.68f&&angle<5,"unstable t="+clock+" dt="+dt+" y="+body.position.y+" attitude="+angle);
                }
                if(!lifted&&clock>release&&depart&&wheels==0&&body.position.y>height+1){
                    climb=frame.velocity.y;
                    if(climb>1){
                        lifted=true;groundDistance=frame.position.z;speedOff=forward;liftTime=clock;
                    }
                }
                if(lifted){
                    Require(frame.position.y>height&&wheels==0,"runway recontact");
                    if(clock-liftTime>=30)break;
                }else if(forward>145||body.position.z>3000)break;
            }
            turn?.Finish(type,dt);
            if(taxi!=0){
                Debug.Log($"RVTEST taxi {type} case {taxi} brake travel {travel:F3} m first metre {firstMetre:F2} s distance {frame.position.z:F2} m speed {frame.velocity.z:F2} m/s force {thrust:F2} kN");
                Require(firstMetre>=0&&firstMetre<(taxi==1?10:5)&&frame.velocity.z>.3f&&frame.velocity.z<5,"taxi thrust");
                Require(contact&&travel<.15f&&clearance>.02f&&power.burnt>0,"taxi continuity");
            }
            Debug.Log($"RVTEST roll {type} dt {dt} offset {offset} static {staticSpeed:F4} m/s pitch {angle:F2} travel {travel:F3} rise {peak:F3} stroke {strokeMax:F3} runway {groundDistance:F0} speed {speedOff:F1} climb {climb:F2} peak pitch {peakPitch:F2} height {frame.position.y-height:F1} end speed {frame.velocity.z:F1}");
            if(hulls){
                Debug.Log($"RVTEST hull {type} shapes {colliders.Length} lowest AABB {clearance:F3} {closest}");
                Require(clearance>.025f,"runway contact "+clearance+" "+closest);
            }
            Require(staticSpeed<.35f&&peak<.26f&&angle<3,"rebound "+staticSpeed+" dt="+dt);
            Require(travel<.15f,"parking drift "+travel);
            Require(!depart||lifted,"no rotation before "+frame.position.z+" at "+frame.velocity.z);
            if(weightTest)Debug.Log($"RVTEST weight {mass:F2} dt {dt} wet {wet} taps {taps} target {cruise} pitch {peakPitch:F2} runway {groundDistance:F1} speed {speedOff:F1} hull {clearance:F3} tail {tailCompression:F3} climb {climb:F2} stroke {strokeMax:F3}");
            if(briefed){
                Debug.Log($"RVTEST pilot {mass:F2} dt {dt} start CG {initialTrim:F3} taxi {lowPowerDistance:F2} pitch {peakPitch:F2} positive {gearDelay:F2} runway {groundDistance:F1} hull {clearance:F3}");
                Require(lowPowerDistance>.5f&&gearSelected&&gearDelay>=ConcordeSystems.ConfirmClimb,"pilot sequence");
            }
            if(weightTest)Require(tailCompression<.001f,"tail roller compressed "+tailCompression);
            if(keyboard)Require(groundDistance<2450,"runway length "+groundDistance);
            if(depart)Require(gear==0&&flap<.01f&&frame.position.y-height>100&&frame.velocity.y>2,
                "climb lost "+frame.position.y+" vs "+frame.velocity.y+" flap "+flap);
        }finally{
            UnityEngine.Object.DestroyImmediate(frame.gameObject);
            visual?.Release();
        }
    }
}
