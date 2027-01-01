using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
using System.Text.RegularExpressions;
using UnityEngine;

public static partial class RunwayHost
{
    // Run with an empty local scene. Treat +Z as north and +Y as vertical.
    // The engine models and control law are production code. Air density
    // and gravity are fixed and fuel routing is outside the scope of the host.
    sealed class Powerplant
    {
        internal readonly float[] n=new float[4];
        internal double burnt;
        internal float Step(Airliner t,float rho,float mach,float lever,float dt,bool start=true,bool reheat=false)
        {
            float total=0;
            bool olympus=t==Airliner.Concorde,jumbo=JetModel.IsJumbo(t),super=t==Airliner.A388;
            bool quad=olympus||jumbo||super;
            bool twin=JetModel.Is757(t)||JetModel.Is767(t)||JetModel.Is777(t)||JetModel.Is787(t)||t==Airliner.A333;
            for(int k=0;k<(quad?4:2);k++){
                if(!quad&&!twin){
                    total+=JetModel.MaxEngineStep(ref n[k],start,lever,rho,dt,t);
                    continue;
                }
                float rpm=n[k]=olympus?ConcordeSystems.Rotor(k,n[k],start,lever,dt):
                    super?JetModel.Approach(n[k],start?Airbus380.Target(k,lever,false):0,dt,7.4f):
                    JumboModel.Spool(twin?k+1:k,n[k],start,lever,dt);
                if(!start)continue;
                bool wet=olympus&&ConcordeSystems.Reheat(reheat,lever,rpm,mach);
                float force=olympus?ConcordeSystems.Thrust(rpm,rho,mach,wet):super?Airbus380.Thrust(rpm,rho,mach):
                    jumbo?JumboModel.EngineThrust(rpm,rho,mach,t==Airliner.B748):AircraftForces.Twin(t,rpm,rho,mach);
                total+=force;
                burnt+=olympus?ConcordeSystems.Fuel(force,wet,mach,dt):
                    super?Airbus380.Fuel(force,dt,mach):jumbo?JumboModel.FuelDemand(force,dt,mach,t==Airliner.B748):
                    t==Airliner.A333?Airbus333.Fuel(force,mach,dt):JetModel.Is787(t)?Boeing789.Fuel(force,mach,dt):
                    t==Airliner.B772?Boeing772.Fuel(force,mach,dt):JetModel.Is777(t)?Boeing777.Fuel(force,mach,dt):
                    JetModel.Is767(t)?Boeing767.Fuel(force,mach,dt):Boeing757.Fuel(force,mach,dt);
            }
            if(!quad&&!twin)burnt+=JetModel.FuelDemand(t,total,dt);
            return total;
        }
    }

    static void FleetAction(Action<Airliner,float,float> test)
    {
        string path=Path.GetFullPath(Path.Combine(Application.dataPath,"../../../GameData/ReVehicles/Parts"));
        var fleet=new HashSet<Airliner>();
        string focus=Environment.GetEnvironmentVariable("RV_DECK_FOCUS");
        foreach(var cfg in Directory.GetFiles(path,"*.cfg")){
            string source=File.ReadAllText(cfg);
            string Get(string key)=>Regex.Match(source,@"(?m)^\s*"+key+@"\s*=\s*([^\s]+)").Groups[1].Value;
            float Number(string key)=>float.Parse(Get(key),CultureInfo.InvariantCulture);
            var type=JetModel.Resolve(Get("variant"),Get("airbus")=="true",Get("max8")=="true",Get("acf")=="true");
            Require(fleet.Add(type),"Duplicate aircraft "+type);
            if(!string.IsNullOrEmpty(focus)&&Array.IndexOf(focus.Split(','),type.ToString())<0)continue;
            test(type,Number("mass"),Number("amount")*.005f);
        }
        Require(fleet.Count==32,"Fleet inventory");
    }
    public static void Flights()
    {
        UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene);
        bool was=Physics.autoSimulation;
        Physics.autoSimulation=false;
        try{
            int bad=0,tests=0;
            FleetAction((type,dry,fuel)=>{
                for(int k=0;k<2;k++){
                    try{Flight(type,dry,fuel,k==0?.02f:.04f,k==0?1:-1);tests++;}
                    catch(Exception ex){Debug.Log("RVFAIL flight "+type+" "+k+" "+ex.Message);bad++;}
                }
            });
            Debug.Log("RVTEST flight dynamics "+tests+" passed, "+bad+" failed");
            Require(bad==0&&tests>0,"flight regressions "+bad);
        }finally{Physics.autoSimulation=was;}
    }
    static void Flight(Airliner type,float dry,float fuel,float dt,int turn)
    {
        var body=new GameObject("Airborne "+type).AddComponent<Rigidbody>();
        try{
            var rig=new RunwayDynamics();
            const float rho=1.09f;
            float speed=type==Airliner.Concorde?164:142;
            body.useGravity=false;
            body.angularDrag=body.drag=body.sleepThreshold=0;
            body.mass=dry+fuel;
            var t=body.transform;
            float low=0,high=.26f;
            for(int i=0;i<16;i++){
                float a=(low+high)*.5f;
                rig.Loads(type,a,0,0,0,0,0,speed/338,0,out var cl,out _);
                if(cl*JetModel.DynamicLoad(rho,speed*Mathf.Cos(a),type)<body.mass*9.81f)low=a;
                else high=a;
            }
            float trim=low*Mathf.Rad2Deg;
            t.SetPositionAndRotation(new Vector3(0,1200,0),Quaternion.Euler(-trim,0,0));
            body.centerOfMass=Vector3.zero;
            Physics.SyncTransforms();
            body.inertiaTensorRotation=Quaternion.identity;
            body.inertiaTensor=RunwayDynamics.MinimumInertia(type,body.mass)*(turn<0?1.65f:1);
            body.velocity=Vector3.forward*speed;
            var power=new Powerplant();
            const float initial=.57f;
            for(int i=0;i<4;i++)power.n[i]=.18f+.82f*initial;
            var law=new RVGuidance();
            float pitch=.95f/.56f*low,roll=0,yaw=0;
            float bankMax=0,minHeight=1200,peakVs=0,maxBeta=0;
            float lastH=0,lastV=0,lastHeading=0;
            bool targeted=false;
            for(int j=0;j<(int)(145/dt);j++){
                float clock=j*dt;
                var v=body.velocity;
                if(clock>=44&&clock<44+dt)v+=Vector3.right*(turn*2.5f);
                float air=v.magnitude,axial=Vector3.Dot(v,t.forward);
                var omega=body.angularVelocity*Mathf.Rad2Deg;
                var s=new RVGuidance.Sample{
                    Type=type,Powered=true,Density=rho,Mach=air/338,AirSpeed=air,AxialSpeed=axial,
                    Pitch=JetModel.PitchDegrees(t.forward.y),Bank=JetModel.BankDegrees(t.right.y,t.up.y),
                    PitchRate=-Vector3.Dot(omega,t.right),RollRate=-Vector3.Dot(omega,t.forward),YawRate=Vector3.Dot(omega,t.up),
                    Height=t.position.y,Clearance=t.position.y,Speed=Vector3.ProjectOnPlane(body.velocity,Vector3.up).magnitude,
                    Vertical=body.velocity.y,Weight=body.mass*9.81f,Heading=Mathf.Atan2(t.forward.x,t.forward.z)*Mathf.Rad2Deg,
                    Alpha=Mathf.Atan2(-Vector3.Dot(v,t.up),axial),Beta=Mathf.Asin(Mathf.Clamp(Vector3.Dot(v,t.right)/air,-1,1))};
                if(j==0)law.Engage(s,new RVGuidance.Command{Throttle=initial,Pitch=pitch});
                if(!targeted&&clock>=4){
                    law.Alt(145);law.Hdg(33*turn);law.Spd(6);targeted=true;
                }
                law.Step(s,dt);
                if(!law.Active)throw new Exception($"disconnected {law.Status} at {clock:F1} bank {s.Bank:F2} pitch {s.Pitch:F2} speed {s.Speed:F1}");
                var cmd=law.Output;
                pitch=JetModel.Approach(pitch,cmd.Pitch,dt,.21f);
                roll=JetModel.Approach(roll,cmd.Roll,dt,.22f);
                yaw=JetModel.Approach(yaw,cmd.Yaw,dt,.29f);
                float l=AircraftForces.Spoiler(type,0,roll,-1,0,false);
                float r=AircraftForces.Spoiler(type,0,roll,1,0,false);
                float avg=(l+r)*.5f;
                rig.Loads(type,s.Alpha,0,0,avg,avg,0,s.Mach,0,out var cl,out var cd);
                float thrust=power.Step(type,rho,s.Mach,cmd.Throttle,dt);
                float q=JetModel.DynamicLoad(rho,air,type),qf=JetModel.DynamicLoad(rho,Mathf.Max(0,axial),type);
                AircraftForces.Apply(type,body,t,v,thrust,qf*cl,cd,q,qf,s.Alpha,s.Beta,pitch,roll,yaw,r-l,0);
                body.AddForce(Vector3.down*(9.81f*body.mass));
                Physics.Simulate(dt);
                t.SetPositionAndRotation(body.position,body.rotation);
                body.mass=dry+fuel-(float)(power.burnt*.005);
                Require(body.mass>dry,"fuel depletion");
                minHeight=Mathf.Min(minHeight,s.Height);
                bankMax=Mathf.Max(bankMax,Mathf.Abs(s.Bank));
                maxBeta=Mathf.Max(maxBeta,Mathf.Abs(s.Beta)*Mathf.Rad2Deg);
                peakVs=Mathf.Max(peakVs,Mathf.Abs(s.Vertical));
                if(clock>135){
                    lastH=Mathf.Max(lastH,Mathf.Abs(s.Height-law.Altitude));
                    lastV=Mathf.Max(lastV,Mathf.Abs(s.Speed-law.Speed));
                    lastHeading=Mathf.Max(lastHeading,Mathf.Abs(RVGuidance.HeadingError(law.Heading,s.Heading)));
                }
            }
            Debug.Log($"RVTEST airborne {type} {dt} height {lastH:F2} speed {lastV:F2} heading {lastHeading:F2} peak bank {bankMax:F2} beta {maxBeta:F2} climb {peakVs:F2} min {minHeight:F1} burn {power.burnt:F2}");
            Require(bankMax>10&&bankMax<36&&peakVs<19&&minHeight>1185&&lastH<7&&lastV<2&&lastHeading<2.5f&&maxBeta<9,"settling or envelope");
        }finally{UnityEngine.Object.DestroyImmediate(body.gameObject);}
    }
}
