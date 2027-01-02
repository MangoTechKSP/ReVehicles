// Editor-only roster and renderer doubles. No KSP assets are used.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace CrewTest
{
    static class HighLogic { internal static bool LoadedSceneIsEditor; }
    static class ShipConstruction { internal static Part ShipManifest; }
    sealed class Part
    {
        internal uint craftID=>15;
        internal readonly List<ProtoCrewMember> protoModuleCrew=new List<ProtoCrewMember>();
        internal Part GetPartCrewManifest(uint id)=>id==craftID?this:null;
        internal ProtoCrewMember[] GetPartCrew()=>protoModuleCrew.ToArray();
        public static implicit operator bool(Part p)=>p!=null;
    }
    sealed class Kerbal:MonoBehaviour
    {
        internal Part InPart;
        internal ProtoCrewMember protoCrewMember;
        internal Transform helmetTransform=>null;
    }
    sealed class ProtoCrewMember
    {
        internal enum KerbalSuit { Standard }
        internal string name,trait,SuitTexturePath,NormalTexturePath;
        internal int type,gender,ComboId,seatIdx;
        internal bool veteran,UseStockTexture,hasHelmetOn,isBadass;
        internal float courage,stupidity;
        internal KerbalSuit suit;
        internal Kerbal KerbalRef;
        internal Kerbal kerbalRef=>KerbalRef;
        internal ProtoCrewMember seat=>null;
        internal static Func<ProtoCrewMember,Kerbal> Spawn;
        internal ProtoCrewMember(int kind,string id){type=kind;name=id;}
    }

    internal static class Check
    {
        // One oversized torso per manifest seat, with the origin at the
        // cushion. Test the same snapshot and transfer path as the runtime.
        internal static void FullCabin(Airliner type,Transform parent,Action<Transform> check)
        {
            var crew=new NativeCrew();
            var fixture=new GameObject("Crew clearance").transform;
            fixture.SetParent(parent,false);
            var part=ShipConstruction.ShipManifest=new Part();
            ProtoCrewMember.Spawn=record=>{
                var k=new GameObject("Fixture").AddComponent<Kerbal>();
                var body=GameObject.CreatePrimitive(PrimitiveType.Cube);
                body.transform.SetParent(k.transform,false);
                body.transform.localPosition=new Vector3(0,.48f,.086f);
                body.transform.localScale=new Vector3(.72f,1.51f,.61f);
                k.protoCrewMember=record;
                return k;
            };
            try{
                int count=JetModel.Capacity(type);
                for(int i=0;i<count;i++)part.protoModuleCrew.Add(new ProtoCrewMember(0,"Seat "+i){seatIdx=i});
                HighLogic.LoadedSceneIsEditor=true;
                crew.Prepare(part,fixture,-1,type);
                if(fixture.GetComponentsInChildren<MeshRenderer>().Length!=count)throw new Exception(type+" editor crew");
                HighLogic.LoadedSceneIsEditor=false;
                crew.Prepare(part,fixture,0,type);
                if(fixture.GetComponentsInChildren<MeshRenderer>().Length!=count-1)throw new Exception(type+" seated crew");
                crew.HideSeat(-1);
                var bodies=fixture.GetComponentsInChildren<MeshRenderer>();
                if(bodies.Length!=count)throw new Exception(type+" flight crew");
                for(int i=0;i<count;i++){
                    var box=bodies[i].bounds;
                    for(int j=0;j<i;j++){
                        if(box.Intersects(bodies[j].bounds))throw new Exception(type+" occupants "+i+" and "+j+" overlap");
                    }
                }
                check(fixture);
                Debug.Log("FITCREW "+type+" "+count);
            }finally{
                HighLogic.LoadedSceneIsEditor=false;
                crew.Clear();
                UnityEngine.Object.DestroyImmediate(fixture.gameObject);
            }
        }

        internal static void Run()
        {
            var crew=new NativeCrew();
            var root=new GameObject("Roster fixture").transform;
            var part=ShipConstruction.ShipManifest=new Part();
            int spawned=0;
            ProtoCrewMember.Spawn=record=>{
                spawned++;
                var k=GameObject.CreatePrimitive(PrimitiveType.Cube).AddComponent<Kerbal>();
                k.protoCrewMember=record;
                return k;
            };
            void Count(int n){
                if(root.GetComponentsInChildren<MeshRenderer>().Length!=n)
                    throw new Exception("Expected "+n+" seated renderers");
            }
            try{
                int capacity=JetModel.Capacity(Airliner.A388);
                for(int i=0;i<capacity;i++)
                    part.protoModuleCrew.Add(new ProtoCrewMember(0,"Crew "+i){seatIdx=i});
                HighLogic.LoadedSceneIsEditor=true;
                crew.Prepare(part,root,-1,Airliner.A388);Count(capacity);
                HighLogic.LoadedSceneIsEditor=false;
                for(int i=-1;i<3;i++){
                    root.position=Vector3.one*(i+1)*100;
                    root.rotation=Quaternion.Euler(10,120*i,45);
                    crew.Prepare(part,root,i,Airliner.A388);
                    Count(i<0?capacity:capacity-1);
                }
                crew.HideSeat(-1);Count(capacity);
                if(spawned!=capacity)throw new Exception("Unchanged occupants rebuilt");
                part.protoModuleCrew.RemoveAt(14);
                crew.Prepare(part,root,-1,Airliner.A388);Count(capacity-1);
                if(crew.Occupied(14)||!crew.Occupied(capacity-1))throw new Exception("Seat transfer");
                crew.Clear();
                part.protoModuleCrew.RemoveRange(ConcordeSystems.Capacity,part.protoModuleCrew.Count-ConcordeSystems.Capacity);
                for(int j=0;j<part.protoModuleCrew.Count;j++)part.protoModuleCrew[j].seatIdx=j;
                root.SetPositionAndRotation(Vector3.zero,Quaternion.identity);
                crew.Prepare(part,root,-1,Airliner.Concorde);Count(ConcordeSystems.Capacity);
                foreach(var r in root.GetComponentsInChildren<MeshRenderer>()){
                    if(r.bounds.size.x>.477f)throw new Exception("Crew exceeds chair width");
                    foreach(var other in root.GetComponentsInChildren<MeshRenderer>())
                        if(other!=r&&other.bounds.Intersects(r.bounds))throw new Exception("Occupant overlap");
                }
                Debug.Log("RVTEST Concorde crew 103 oversized fixtures seated without overlap");
                Debug.Log("RVTEST crew "+capacity+" seated, exterior, three eye positions, transfer");
            }finally{
                crew.Clear();Count(0);
                UnityEngine.Object.DestroyImmediate(root.gameObject);
            }
        }
    }
}
