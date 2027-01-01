using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
using System.Text.RegularExpressions;
using UnityEngine;

// Isolated, manually stepped Unity 2019 PhysX scene. All distances and
// velocities are in a local runway frame. No game process is involved.
public static class RunwayHost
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
    public static void Run()
    {
        bool was=Physics.autoSimulation;
        Physics.autoSimulation=false;
        var pad=new GameObject("Static runway").AddComponent<BoxCollider>();
        pad.size=new Vector3(300,1,10000);
        pad.transform.position=new Vector3(0,-.5f,4000);
        int bad=0;
        try{
            Physics.SyncTransforms();
            string path=Path.GetFullPath(Path.Combine(Application.dataPath,"../../../GameData/ReVehicles/Parts"));
            var fleet=new HashSet<Airliner>();
            foreach(var cfg in Directory.GetFiles(path,"*.cfg")){
                string source=File.ReadAllText(cfg);
                string Get(string key)=>Regex.Match(source,@"(?m)^\s*"+key+@"\s*=\s*([^\s]+)").Groups[1].Value;
                float Number(string key)=>float.Parse(Get(key),CultureInfo.InvariantCulture);
                var type=JetModel.Resolve(Get("variant"),Get("airbus")=="true",Get("max8")=="true",Get("acf")=="true");
                Require(fleet.Add(type),"Duplicate aircraft "+type);
                float mass=Number("mass"),fuel=Number("amount")*.005f;
                try{
                    Test(type,mass+fuel,.020f,0,true);
                    Test(type,mass,.020f,-.18f,false);
                    Test(type,mass+fuel,.040f,.22f,false);
                    Test(type,mass+fuel,.080f,-.08f,false);
                }catch(Exception e){Debug.Log("RUNWAY FAIL "+type+" "+e.Message);bad++;}
            }
            Require(fleet.Count==32,"Fleet coverage "+fleet.Count);
            Require(bad==0,"Runway failures "+bad);
            Debug.Log("RVTEST runway 32 departures and 96 additional stability cases");
        }finally{
            UnityEngine.Object.DestroyImmediate(pad.gameObject);
            Physics.autoSimulation=was;
        }
    }
    static void Test(Airliner type,float mass,float dt,float offset,bool depart)
    {
        var frame=new GameObject("Body").AddComponent<Rigidbody>();
        float height=Height(type);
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
            Physics.SyncTransforms();
            Require(!RunwayDynamics.Ready(1,mass,false,false)&&!RunwayDynamics.Ready(mass,mass,true,false)&&
                !RunwayDynamics.Ready(mass,mass,false,true)&&RunwayDynamics.Ready(mass,mass,false,false),"mass gate");
            Require(Vector3.Dot(model.forward,Vector3.forward)>.999f&&Vector3.Dot(model.up,Vector3.up)>.999f,"initial axes");
            var rig=new RunwayDynamics();
            rig.Layout(type,0,0,true,0,false);
            float fraction=0;
            for(int i=0;i<rig.Count;i++)if(!rig.points[i].skid)fraction+=rig.points[i].share;
            Require(Mathf.Abs(fraction-1)<.001f,"axle shares "+fraction);
            float cruise=type==Airliner.Concorde?101:JetModel.IsJumbo(type)||JetModel.Is787(type)||JetModel.Is777(type)||type==Airliner.A388?86:81;
            float climb=0,angle=0,peak=0,staticSpeed=0,travel=0,strokeMax=0;
            float throttle=0,spool=0,control=0,thrust=0;
            bool lifted=false;
            float flap=type==Airliner.Concorde?0:.36f;
            for(int step=0;step<(depart?70:13)/dt;step++){
                float clock=step*dt;
                var body=frame.transform;
                // Challenge the callback with an undersized, rotated inertia
                // during unpack and again on the engine activation frame.
                if(step==0||step==Mathf.RoundToInt(5/dt)){
                    frame.inertiaTensor=Vector3.one*mass;
                    frame.inertiaTensorRotation=Quaternion.Euler(50,31,12);
                    Require(RunwayDynamics.EnsureInertia(frame,model,type),"inertia recovery");
                }
                RunwayDynamics.EnsureInertia(frame,model,type);
                bool brake=clock<9||!depart;
                var v=frame.velocity;
                var f=model.forward;
                float forward=Vector3.Dot(v,f);
                float speed=v.magnitude;
                rig.Layout(type,speed,0,true,0,false);
                int wheels=0;
                for(int i=0;i<rig.Count;i++){
                    var p=rig.points[i];
                    var from=model.TransformPoint(p.x,p.baseline,p.z);
                    if(!Physics.Raycast(from,-model.up,out RaycastHit hit,p.length,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))continue;
                    float stroke=p.length-hit.distance;
                    strokeMax=Mathf.Max(strokeMax,stroke);
                    var local=frame.GetPointVelocity(hit.point);
                    float load=RunwayDynamics.Support(type,p.share,stroke,local.y,mass,speed,dt);
                    if(load<=0)continue;
                    if(!p.skid)wheels++;
                    var ahead=Vector3.ProjectOnPlane(f,hit.normal).normalized;
                    var tyre=RunwayDynamics.Tyre(local,ahead,hit.normal,load,p.x!=0&&brake,mass*p.share,dt,
                        rig.Holding(thrust*Vector3.Dot(f,ahead),0,Vector3.Dot(local,ahead))*p.share);
                    frame.AddForceAtPosition(load*hit.normal+tyre,hit.point);
                }
                // Idle at stage, hold half throttle against the brakes, then release.
                throttle=clock<5?0:clock<9?.5f:depart?1:0;
                spool=Mathf.MoveTowards(spool,clock<5?0:.18f+.82f*throttle,dt/6);
                thrust=JetModel.TakeoffThrust(type)*spool*spool;
                float pitchAngle=Mathf.Asin(Mathf.Clamp(f.y,-1,1))*Mathf.Rad2Deg;
                float request=forward>cruise?Mathf.Clamp(((type==Airliner.Concorde?13:10)-pitchAngle)*.19f+.19f,-1,1):0;
                control=Mathf.MoveTowards(control,request,dt/.21f);
                float alpha=Mathf.Atan2(-Vector3.Dot(v,model.up),Mathf.Max(.1f,forward));
                rig.Loads(type,alpha,flap,flap,0,0,1,speed/340,5,out var cl,out var drag);
                float q=JetModel.DynamicLoad(1.225f,Mathf.Max(0,forward),type);
                float rate=10/Mathf.Max(30,speed);
                float m=RunwayDynamics.Pitch(type,control,alpha,Vector3.Dot(frame.angularVelocity,model.right),rate,q,mass);
                frame.AddTorque(model.right*(q*m));
                frame.AddForce(f*thrust+Vector3.Cross(v,model.right).normalized*(q*cl)-v.normalized*(q*drag)+Vector3.down*(9.81f*mass));
                Physics.Simulate(dt);
                frame.transform.SetPositionAndRotation(frame.position,frame.rotation);
                if(clock<9||!depart){
                    angle=Mathf.Max(angle,Mathf.Abs(pitchAngle),Mathf.Abs(model.right.y)*57.3f);
                    peak=Mathf.Max(peak,body.position.y-height-Mathf.Max(0,offset));
                    if(clock>4)staticSpeed=Mathf.Max(staticSpeed,Mathf.Abs(frame.velocity.y));
                    travel=Mathf.Max(travel,Mathf.Abs(body.position.z));
                    Require(Mathf.Abs(body.position.y-height)<.68f&&angle<5,"unstable t="+clock+" dt="+dt+" y="+body.position.y+" attitude="+angle);
                }
                if(clock>9&&depart&&wheels==0&&body.position.y>height+1){
                    climb=frame.velocity.y;
                    if(climb>1){lifted=true;break;}
                }
                if(forward>145||body.position.z>3700)break;
            }
            Debug.Log($"RVTEST roll {type} dt {dt} offset {offset} static {staticSpeed:F4} m/s pitch {angle:F2} travel {travel:F3} rise {peak:F3} stroke {strokeMax:F3} runway {frame.position.z:F0} speed {frame.velocity.z:F1} climb {climb:F2}");
            Require(staticSpeed<.35f&&peak<.26f&&angle<3,"rebound "+staticSpeed+" dt="+dt);
            Require(!depart||lifted,"no rotation");
        }finally{UnityEngine.Object.DestroyImmediate(frame.gameObject);}
    }
}
