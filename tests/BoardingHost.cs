// Real Unity transforms and PhysX, simulated KSP crew and EVA dispatch.
// The editor project lacks KSP's Airlock tag. The harness supplies Untagged.
namespace BoardingTest
{
    using System;
    using System.Collections.Generic;
    using UnityEngine;

    static class HighLogic {internal const bool LoadedSceneIsFlight=true;}
    static class FlightDriver {internal static bool Pause=false;}
    static class ReVehiclesBridge {internal static bool OtherUIBusy=false;}
    static class Application {internal static bool isFocused=true;}
    static class Time {internal static float unscaledTime,deltaTime=.02f;}
    static class ScreenMessages {internal static void PostScreenMessage(string msg,int seconds){}}
    static class RVText {internal static string T(string text)=>text;}
    enum ControlTypes {EVA_INPUT,GROUP_BRAKES}
    enum KSPActionGroup {Brakes}
    enum SpaceCenterFacility {AstronautComplex}
    static class ScenarioUpgradeableFacilities {internal static float GetFacilityLevel(SpaceCenterFacility f)=>1;}
    static class InputLockManager {
        internal static bool locked;
        internal static bool IsLocked(ControlTypes t)=>locked;
    }
    class GameVariables {
        internal static readonly GameVariables Instance=new GameVariables();
        internal bool unlocked=true;
        internal bool UnlockedEVA(float level)=>unlocked;
        internal bool EVAIsPossible(bool allowed,Ship v)=>allowed;
    }
    class ProtoCrewMember {
        internal enum KerbalType {Crew,Tourist}
        internal enum RosterStatus {Assigned,Available}
        internal string name="Passenger";
        internal bool inactive;
        internal KerbalType type;
        internal RosterStatus rosterStatus=RosterStatus.Assigned;
    }
    class FlightEVA {
        internal static readonly FlightEVA fetch=new FlightEVA();
        public static implicit operator bool(FlightEVA instance)=>instance!=null;
        internal static bool blocked,fairing,refuse;
        internal static int requests;
        internal static bool HatchIsObstructedMore(Part p,Transform t)=>blocked;
        internal static bool hatchInsideFairing(Part p)=>fairing;
        internal bool spawnEVA(ProtoCrewMember crew,Part p,Transform t,bool retry){
            if(crew!=p.protoModuleCrew[0]||t!=p.airlock||retry)throw new Exception("EVA parameters");
            requests++;return !refuse;
        }
    }
    class Part {
        public static implicit operator bool(Part part)=>part!=null;
        internal Transform airlock;
        internal bool NoAutoEVA;
        internal readonly List<ProtoCrewMember> protoModuleCrew=new List<ProtoCrewMember>();
    }
    class Ship {
        public static implicit operator bool(Ship ship)=>ship!=null;
        internal bool packed,Splashed;
        internal bool IsControllable=true;
        internal float srfSpeed;
        internal Ship ActionGroups=>this;
        internal bool brakes=true;
        internal bool this[KSPActionGroup group]=>brakes;
        internal void SetGroup(KSPActionGroup group,bool b)=>brakes=b;
    }
    class Observer {
        internal bool Active=true,CanPoint=true;
        internal Vector3 Eye;
        internal int Seat=-1;
        internal void Close(bool release)=>Active=false;
        internal void ReturnToAisleC()=>Eye=new Vector3(0,.76f,Eye.z);
    }
    public sealed partial class RVJet
    {
        readonly Part part=new Part();
        readonly Ship vessel=new Ship();
        readonly Observer walk=new Observer();
        Transform model;
        bool panel=false,tutorialVisible=false,engine,retract,SlidesOut;
        bool contact=true,grounded=true;
        float gear=1;
        int entryMask=1;
        bool Requested(int i)=>(entryMask&(1<<i))!=0;
        bool OwnsActiveCommand()=>true;
        void ToggleEntry(int index){}
        bool CanOpen()=>true;
        void Destroy(GameObject g)=>UnityEngine.Object.DestroyImmediate(g);

        internal static void Check(Jet jet){
            var test=new RVJet{model=jet.root};
            test.Run(jet);
        }
        void Run(Jet jet){
            void Assert(bool ok,string why){if(!ok)throw new Exception("1L "+why);}
            var pad=new GameObject("Runway").AddComponent<BoxCollider>();
            pad.gameObject.layer=15;
            pad.size=new Vector3(40,1,60);
            pad.transform.position=Vector3.up*(jet.stair.Ground-.5f);
            walk.Eye=new Vector3(-jet.stair.Foot-.32f,jet.stair.Ground+1.32f,jet.stair.DoorZ);
            var block=new GameObject("Obstacle").AddComponent<BoxCollider>();
            block.size=Vector3.one*.5f;
            block.transform.position=Vector3.up*100;
            var crew=new ProtoCrewMember();
            part.protoModuleCrew.Add(crew);
            try{
                var old=part.airlock=model;
                PassengerServicesC(jet);
                Assert(GuardDoorC()&&boardingPortC&&part.airlock!=old&&boardingPortC.GetComponent<Collider>().isTrigger,"door protection");
                Assert(Vector3.Dot(boardingPortC.forward,model.right)>.999f,"port direction");
                void Request(){Physics.SyncTransforms();Time.unscaledTime+=2;RequestEvaC();}
                FlightEVA.requests=0;
                foreach(Action<bool> set in new Action<bool>[]{
                    b=>engine=b,b=>contact=!b,b=>grounded=!b,b=>gear=b?.7f:1,b=>retract=b,b=>SlidesOut=b,
                    b=>vessel.Splashed=b,b=>vessel.packed=b,b=>vessel.srfSpeed=b?.6f:0,b=>vessel.brakes=!b,
                    b=>crew.inactive=b,b=>crew.type=b?ProtoCrewMember.KerbalType.Tourist:ProtoCrewMember.KerbalType.Crew,
                    b=>part.NoAutoEVA=b,b=>FlightEVA.blocked=b,b=>FlightEVA.fairing=b,
                    b=>GameVariables.Instance.unlocked=!b,b=>InputLockManager.locked=b,b=>Application.isFocused=!b,
                    b=>pad.enabled=!b,b=>block.transform.position=b?boardingPortC.position-Vector3.right*.48f:Vector3.up*100,
                    b=>walk.Seat=b?1:-1,b=>walk.Active=!b,b=>entryMask=b?0:1
                }){
                    set(true);Request();set(false);
                    Assert(FlightEVA.requests==0,"rejected request reached KSP");
                }
                part.protoModuleCrew.Clear();Request();Assert(FlightEVA.requests==0,"empty crew");
                part.protoModuleCrew.Add(crew);
                FlightEVA.refuse=true;Request();
                Assert(FlightEVA.requests==1&&walk.Active,"declined request preserves camera");
                RequestEvaC();Assert(FlightEVA.requests==1,"debounce");
                FlightEVA.refuse=false;Request();
                Assert(FlightEVA.requests==2&&!walk.Active,"hand-off after success");
                walk.Active=true;
                walk.Eye.z+=.52f;
                Assert(GuardDoorC()&&StepOffC,"landing edge");
                SlidesOut=true;PassengerServicesC(jet);
                Assert(!boardingPortC&&part.airlock==old&&walk.Eye.x==0&&!jet.stair.Deployed,"restore port and observer");
                Debug.Log("RVTEST EVA 1L "+jet.type+" trigger, 24 guards, refusal, repeat, hand-off, restoration");
            }finally{
                RemovePortC();
                Destroy(pad.gameObject);Destroy(block.gameObject);
            }
        }
    }
}
