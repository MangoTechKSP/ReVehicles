using System;
using UnityEngine;

// Repeated touchdown, braking and rollout, including the transition from
// the elevated pitching moment on approach to weight on all three legs.
public static partial class RunwayHost
{
    public static void Landings()
    {
        UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene);
        bool was=Physics.autoSimulation;
        Physics.autoSimulation=false;
        var pad=new GameObject("Runway").AddComponent<BoxCollider>();
        pad.size=new Vector3(150,.6f,5500);
        pad.transform.position=new Vector3(0,-.3f,2000);
        int bad=0,good=0;
        try{
            Physics.SyncTransforms();
            FleetAction((type,dry,fuel)=>{
                for(int k=0;k<2;k++){
                    try{Arrival(type,dry+fuel*(k==0?.36f:.19f),k==0?.020f:.040f,k==0?1.30f:2.25f);good++;}
                    catch(Exception ex){bad++;Debug.Log("RVFAIL arrival "+type+" "+k+" "+ex.Message);}
                }
            });
            Debug.Log("RVTEST arrivals "+good+" passed, "+bad+" failed");
            Require(bad==0&&good>0,"arrival regressions "+bad);
        }finally{
            UnityEngine.Object.DestroyImmediate(pad.gameObject);
            Physics.autoSimulation=was;
        }
    }
    static void Arrival(Airliner type,float mass,float dt,float sink)
    {
        var rig=new RunwayDynamics();
        var body=new GameObject("Touchdown "+type).AddComponent<Rigidbody>();
        try{
            bool concorde=type==Airliner.Concorde;
            float deg=concorde?10.5f:3.4f;
            float flap=concorde?0:1;
            float radians=deg*Mathf.Deg2Rad;
            float speed=concorde?82:70;
            for(int i=0;i<5;i++){
                rig.Loads(type,radians+Mathf.Atan(sink/speed),flap,flap,0,0,1,speed/340,12.5f,out var cl,out _);
                speed=Mathf.Sqrt(.94f*mass*9.81f/(JetModel.DynamicLoad(1.225f,1,type)*cl));
            }
            float h=Height(type);
            float arm=JetModel.Center(type)-JetModel.MainStation(type);
            float clearance=h*Mathf.Cos(radians)+arm*Mathf.Sin(radians)+.18f;
            var model=body.transform;
            model.SetPositionAndRotation(new Vector3(0,clearance+.55f,0),Quaternion.Euler(-deg,0,0));
            model.SetParent(null);
            // Dynamics act at the mass centre. Wheel coordinates refer to the construction datum.
            body.useGravity=false;
            body.angularDrag=body.drag=body.sleepThreshold=0;
            body.mass=mass;
            body.centerOfMass=Vector3.zero;
            Physics.SyncTransforms();
            body.inertiaTensorRotation=Quaternion.identity;
            body.inertiaTensor=RunwayDynamics.MinimumInertia(type,mass)*1.29f;
            body.velocity=new Vector3(0,-sink,speed);
            float touch=-1,stopped=-1,peakSpeed=0,peakStroke=0,peakLoad=0,strokeNose=0;
            float minPitch=45,maxPitch=-45,freeTime=0,peakFree=0;
            var power=new Powerplant();
            for(int i=0;i<4;i++)power.n[i]=concorde?ConcordeSystems.Idle:type==Airliner.A388?Airbus380.Idle:.18f;
            bool contact=false;
            float tilt=Boeing78X.TakeoffTilt;
            float thrust=0,spoiler=0,pitch=.95f/.56f*(radians+Mathf.Atan(sink/speed));
            bool gated=JetModel.Is737(type)||JetModel.Is777(type)||JetModel.Is787(type);
            int gate=1;
            JetModel.LandingSpoilers dump=default;
            dump.Step(ref gate,0,false,0,0,true,false,.02f,false);
            for(int i=0;i<48;i++)dump.Step(ref gate,0,false,0,0,true,false,.02f,false);
            for(int j=0;j<(int)(52/dt);j++){
                float clock=j*dt;
                var v=body.velocity;
                var f=model.forward;
                float forward=Vector3.Dot(v,f),air=v.magnitude;
                if(type==Airliner.B78X)tilt=Boeing78X.AdvanceTilt(tilt,true,contact,false,JetModel.PitchDegrees(f.y),dt);
                rig.Layout(type,air,0,true,type==Airliner.B78X?tilt:0,false);
                int mains=0;
                bool wheels=false;
                bool brake=touch>=0&&clock-touch>2.5f;
                float weight=0;
                for(int n=0;n<rig.Count;n++){
                    var p=rig.points[n];
                    var from=model.TransformPoint(p.x,p.baseline,p.z-JetModel.Center(type));
                    if(!Physics.Raycast(from,-model.up,out RaycastHit hit,p.length,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))continue;
                    float stroke=p.length-hit.distance;
                    var local=body.GetPointVelocity(hit.point);
                    float load=RunwayDynamics.Support(type,p.share,stroke,local.y,mass,air,dt);
                    if(load<=0)continue;
                    weight+=load;
                    if(!p.skid){
                        wheels=true;
                        if(p.x!=0){
                            peakStroke=Mathf.Max(peakStroke,stroke);
                            peakSpeed=Mathf.Max(peakSpeed,-local.y);
                            mains|=p.x<0?1:2;
                            if(touch<0)touch=clock;
                        }else strokeNose=Mathf.Max(strokeNose,stroke);
                    }
                    var ahead=Vector3.ProjectOnPlane(f,hit.normal).normalized;
                    var tyre=RunwayDynamics.Tyre(local,ahead,hit.normal,load,p.x!=0&&brake,mass*p.share,dt,
                        rig.Holding(thrust*Vector3.Dot(f,ahead),0,Vector3.Dot(local,ahead))*p.share);
                    body.AddForceAtPosition(load*hit.normal+tyre,hit.point);
                }
                contact=wheels;
                peakLoad=Mathf.Max(peakLoad,weight/(9.81f*mass));
                if(touch>=0){
                    freeTime=wheels?0:freeTime+dt;
                    peakFree=Mathf.Max(peakFree,freeTime);
                }
                float shot=gated?dump.Step(ref gate,mains,wheels,forward,0,true,false,dt,false):touch>=0?1:0;
                spoiler=JetModel.Approach(spoiler,shot,dt,1.4f);
                float alpha=Mathf.Atan2(-Vector3.Dot(v,model.up),Mathf.Max(.1f,forward));
                if(touch>=0)pitch=JetModel.Approach(pitch,0,dt,.8f);
                float frac=AircraftForces.Spoiler(type,spoiler,0,-1,flap,mains==3);
                rig.Loads(type,alpha,flap,flap,frac,frac,1,air/340,12.5f,out var cl,out var drag);
                float q=JetModel.DynamicLoad(1.225f,Mathf.Max(0,forward),type),qS=JetModel.DynamicLoad(1.225f,air,type);
                thrust=power.Step(type,1.225f,air/340,0,dt);
                float elevator=rig.Rotation(type,pitch,wheels,forward,JetModel.PitchDegrees(f.y),
                    -Vector3.Dot(body.angularVelocity,model.right)*Mathf.Rad2Deg,dt);
                AircraftForces.Apply(type,body,model,v,thrust,q*cl,drag,qS,q,alpha,0,elevator,0,0,0,0);
                body.AddForce(Vector3.down*9.81f*mass);
                Physics.Simulate(dt);
                model.SetPositionAndRotation(body.position,body.rotation);
                float attitude=JetModel.PitchDegrees(f.y);
                maxPitch=Mathf.Max(maxPitch,attitude);minPitch=Mathf.Min(minPitch,attitude);
                if(brake&&forward<.25f&&stopped<0)stopped=clock;
                Require(attitude>-7&&attitude<17&&body.position.y>h-.80f,"lost support at "+clock+" pitch "+attitude+" height "+body.position.y);
                if(stopped>=0&&clock-stopped>=2)break;
            }
            Debug.Log($"RVTEST arrival {type} {dt} final {speed:F1} touchdown {peakSpeed:F2} g {peakLoad:F2} rebound {peakFree:F2} pitch {minPitch:F2} to {maxPitch:F2} stroke {peakStroke:F3} nose {strokeNose:F3} stop {body.position.z:F1} v {body.velocity.z:F3}");
            if(concorde)Require(Mathf.Max(peakStroke,strokeNose)<=ConcordeSystems.Droop+ConcordeSystems.Compression,
                "oleo beyond travel "+strokeNose);
            Require(peakSpeed<3.65f&&peakLoad<3.9f&&peakFree<.4f&&minPitch>-3&&touch>=0&&stopped>0&&
                Mathf.Abs(body.velocity.z)<.14f&&body.position.z<2500,"landing limits");
        }finally{UnityEngine.Object.DestroyImmediate(body.gameObject);}
    }
}
