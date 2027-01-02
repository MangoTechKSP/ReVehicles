using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using Object = UnityEngine.Object;

// Only a renderer snapshot crosses from the KSP internal space to the
// aircraft. Never reparent a live Kerbal, clone a portrait camera or assign a
// second KerbalRef to a roster entry.
internal sealed class NativeCrew
{
    readonly SeatMap<ProtoCrewMember> seats=new SeatMap<ProtoCrewMember>();
    readonly Snapshot[] active=new Snapshot[JetModel.MaxCapacity];
    readonly float[] retry=new float[JetModel.MaxCapacity];
    float nextEditorPoll;
    int hiddenSeat=-1;
    readonly List<Material> materials=new List<Material>();
    readonly MaterialPropertyBlock properties=new MaterialPropertyBlock();
    static bool warned;
    GameObject group;
    internal bool Occupied(int index)=>seats[index]!=null;

    sealed class Snapshot
    {
        internal int index;
        internal ProtoCrewMember person;
        internal Kerbal live;
        internal GameObject model;
        internal float refresh;
        internal ProtoCrewMember.KerbalSuit suit;
        internal string texture;
        internal readonly List<Mesh> baked=new List<Mesh>();
        internal int copied;
        internal void Release()
        {
            if(model){model.SetActive(false);model.transform.SetParent(null,false);Object.Destroy(model);}
            foreach(var m in baked)if(m)Object.Destroy(m);
        }
    }
    static Kerbal Source(Part part,ProtoCrewMember person)
    {
        var k=person.KerbalRef;
        if(!k&&person.seat!=null)k=person.seat.kerbalRef;
        return k&&k.InPart==part&&ReferenceEquals(k.protoCrewMember,person)?k:null;
    }
    Airliner aircraft;
    Vector3 Place(int seat)
    {
        // Match the vertical scale and longitudinal shift of the 747 chair
        // about its deck. The Kerbal snapshot itself retains its native scale.
        if(aircraft==Airliner.A388&&seat<2)
            return new Vector3(seat==0?-.824f:.824f,Airbus380.PilotFloor+.451f,Airbus380.Z(4.71f));
        if(aircraft==Airliner.Concorde&&seat<3){
            float p=seat==2?ConcordeSystems.Engineer:ConcordeSystems.Pilot;
            return new Vector3(seat==0?-.674f:seat==1?.674f:.481f,ConcordeSystems.Floor(p)+.463f,p-(seat==2?0:.115f));
        }
        if(aircraft==Airliner.A333&&seat<2)return new Vector3(seat==0?-.727f:.727f,Airbus333.Floor(Airbus333Seats.PilotZ)+.477f,Airbus333Seats.PilotZ-.135f);
        if(JetModel.Is787(aircraft)&&seat<2)
            return new Vector3(seat==0?-.706f:.706f,.266f,Boeing789Seats.PilotZ-.132f);
        if(JetModel.Is777(aircraft)&&seat<2)
            return new Vector3(seat==0?-.704f:.704f,.008f,(aircraft==Airliner.B772?Boeing772.PilotZ:Boeing777Seats.PilotZ)-.13f);
        if(JetModel.Is767(aircraft)&&seat<2)
            return new Vector3(seat==0?-.618f:.618f,.077f,(aircraft==Airliner.B762?Boeing767Short.PilotZ:Boeing767Seats.PilotZ)-.13f);
        if(JetModel.Is757(aircraft)&&seat<2)
            return new Vector3(seat==0?-.535f:.535f,.07f,(aircraft==Airliner.B753?Boeing757Long.PilotZ:Boeing757Seats.PilotZ)-.13f);
        if(JetModel.IsJumbo(aircraft)&&seat<2)
            return new Vector3(seat==0?-.585f:.585f,JumboSeats.Upper+.573f*(1.16f/1.27f),29.175f);
        if(seat<2)return JetModel.IsAirbus(aircraft)?new Vector3(seat==0?-.53f:.53f,-.247f,18.53f):new Vector3(seat==0?-.52f:.52f,.093f,17.4f);
        JetModel.Seat(aircraft,seat,out float x,out float z);
        if(aircraft==Airliner.A388)return new Vector3(x,A388Seats.Seat(seat).Y+.451f,z);
        if(aircraft==Airliner.Concorde)return new Vector3(x,ConcordeSystems.Floor(z)+.451f,z);
        if(aircraft==Airliner.A333)return new Vector3(x,Airbus333.Floor(z)+.498f,z);
        if(JetModel.Is787(aircraft))return new Vector3(x,Jet.Floor789(z,aircraft)+.501f,z);
        if(JetModel.Is777(aircraft))return new Vector3(x,Jet.Floor777(z,aircraft==Airliner.B772)+.513f,z);
        return new Vector3(x,JetModel.IsJumbo(aircraft)?(aircraft==Airliner.B748?IntercontinentalSeats.Floor(seat):JumboSeats.Floor(seat))+.513f:.033f,z);
    }
    static void Warn(Exception e)
    {
        if(warned)return;
        warned=true;
        Debug.LogWarning("[ReVehicles] Native IVA appearance unavailable. Leaving seat empty ("+e.GetType().Name+").");
    }

    // Stock and modded Spawn delegates are allowed to select a model for an
    // isolated appearance record. Never use the actual roster entry as input.
    static ProtoCrewMember Appearance(ProtoCrewMember p)
    {
        return new ProtoCrewMember(p.type,p.name){
            gender=p.gender,suit=p.suit,trait=p.trait,veteran=p.veteran,
            SuitTexturePath=p.SuitTexturePath,NormalTexturePath=p.NormalTexturePath,
            UseStockTexture=p.UseStockTexture,ComboId=p.ComboId,hasHelmetOn=false,
            courage=p.courage,stupidity=p.stupidity,isBadass=p.isBadass
        };
    }
    static MethodInfo personalise;
    static PropertyInfo instance;
    static bool scanned;
    static void Dress(Kerbal k)
    {
        if(!scanned){
            scanned=true;
            foreach(var assembly in AppDomain.CurrentDomain.GetAssemblies()){
                var t=assembly.GetType("TextureReplacer.Personaliser",false);
                if(t==null)continue;
                instance=t.GetProperty("Instance",BindingFlags.Public|BindingFlags.Static);
                personalise=t.GetMethod("PersonaliseIva",new[]{typeof(Kerbal)});
                break;
            }
        }
        if(personalise==null||instance==null)return;
        var service=instance.GetValue(null,null);
        if(service!=null)personalise.Invoke(service,new object[]{k});
    }
    static bool Enabled(Transform t,Transform root)
    {
        for(;t&&t!=root;t=t.parent)if(!t.gameObject.activeSelf)return false;
        return t==root;
    }
    bool Copy(Snapshot snapshot,Kerbal k)
    {
        var root=k.transform;
        var target=snapshot.model.transform;
        target.localScale=root.localScale;
        var occupied=new Bounds(Vector3.zero,Vector3.zero);
        foreach(var r in root.GetComponentsInChildren<Renderer>(true)){
            if(!r.enabled||!Enabled(r.transform,root)||r.shadowCastingMode==UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly)continue;
            if(k.helmetTransform&&r.transform.IsChildOf(k.helmetTransform))continue;
            materials.Clear();r.GetSharedMaterials(materials);
            if(materials.Count==0||!materials.Exists(m=>m))continue;
            Mesh mesh;
            if(r is SkinnedMeshRenderer skin){
                if(!skin.sharedMesh)continue;
                mesh=new Mesh();snapshot.baked.Add(mesh);
                skin.BakeMesh(mesh);
            }else if(r is MeshRenderer){
                var mf=r.GetComponent<MeshFilter>();
                if(!mf||!mf.sharedMesh)continue;
                mesh=mf.sharedMesh;
            }else continue;
            if(mesh.vertexCount==0)continue;
            var rel=root.worldToLocalMatrix*r.transform.localToWorldMatrix;
            // Measure the captured mesh, including alternate heads and
            // suits. Fit about the seat pin, never the live crew transform.
            var size=mesh.bounds;
            for(int n=0;n<8;n++){
                var corner=new Vector3((n&1)==0?size.min.x:size.max.x,
                    (n&2)==0?size.min.y:size.max.y,(n&4)==0?size.min.z:size.max.z);
                occupied.Encapsulate(Vector3.Scale(root.localScale,rel.MultiplyPoint3x4(corner)));
            }
            var t=new GameObject("IVA mesh").transform;
            t.gameObject.layer=target.gameObject.layer;
            t.SetParent(target,false);
            t.localPosition=rel.MultiplyPoint3x4(Vector3.zero);
            t.localRotation=Quaternion.Inverse(root.rotation)*r.transform.rotation;
            t.localScale=rel.lossyScale;
            t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            var copy=t.gameObject.AddComponent<MeshRenderer>();
            copy.sharedMaterials=r.sharedMaterials;
            snapshot.copied++;
            if(r.HasPropertyBlock()){
                r.GetPropertyBlock(properties);
                if(!properties.isEmpty)copy.SetPropertyBlock(properties);
                for(int slot=0;slot<materials.Count;slot++){
                    r.GetPropertyBlock(properties,slot);
                    if(!properties.isEmpty)copy.SetPropertyBlock(properties,slot);
                }
            }
        }
        bool pilot=snapshot.index<(aircraft==Airliner.Concorde?3:2);
        float width=Mathf.Max(-occupied.min.x,occupied.max.x);
        float fit=1;
        void Fit(float extent,float room){if(extent>room)fit=Mathf.Min(fit,room/extent);}
        Fit(width,pilot?.238f:.202f);
        Fit(-occupied.min.y,.423f);
        Fit(occupied.max.y,aircraft==Airliner.Concorde?.914f:1.04f);
        Fit(occupied.max.z,pilot?.465f:.507f);
        if(pilot&&JetModel.IsJumbo(aircraft)){
            // The upper deck crown curves down towards the windscreens.
            Fit(occupied.max.y,.758f);
            Fit(occupied.max.z,.292f);
        }
        if(!pilot&&aircraft==Airliner.Concorde){
            // Outboard head clearance decreases rapidly above the sill.
            float side=Mathf.Abs(target.localPosition.x);
            if(side>.9f){
                Fit(occupied.max.y,.762f);
                Fit(width,.172f);
            }
        }
        target.localScale*=fit;
        return snapshot.copied>0;
    }
    Snapshot Capture(Part part,int index,ProtoCrewMember person,Kerbal live)
    {
        var snapshot=new Snapshot{person=person,index=index,live=live,refresh=Time.unscaledTime+2,suit=person.suit,texture=person.SuitTexturePath};
        Kerbal own=null;
        ProtoCrewMember record=null;
        bool success=false;
        try{
            var k=live;
            if(!k){
                if(ProtoCrewMember.Spawn==null||person.KerbalRef||person.seat?.kerbalRef)return null;
                record=Appearance(person);
                k=ProtoCrewMember.Spawn(record);
                if(!k||!ReferenceEquals(k.protoCrewMember,record))return null;
                own=k;
                own.enabled=false;
                if(k.InPart||k.transform.parent)return null;
                foreach(var b in k.GetComponentsInChildren<Behaviour>(true))b.enabled=false;
                if(record.suit!=person.suit)return null;
                Dress(k);
            }
            snapshot.model=new GameObject("Seat "+index);
            snapshot.model.layer=group.layer;
            snapshot.model.transform.SetParent(group.transform,false);
            snapshot.model.transform.localPosition=Place(index);
            snapshot.model.transform.localRotation=Quaternion.Euler(0,JetModel.SeatYaw(aircraft,index),0);
            success=Copy(snapshot,k);
            return success?snapshot:null;
        }
        catch(Exception e){Warn(e);return null;}
        finally{
            // A replacement may bind the isolated record and then throw.
            // Never destroy a model that belongs to a different roster entry.
            if(!own&&record!=null&&record.KerbalRef&&ReferenceEquals(record.KerbalRef.protoCrewMember,record))
                own=record.KerbalRef;
            if(own&&ReferenceEquals(own.protoCrewMember,record)){
                own.gameObject.SetActive(false);
                Object.Destroy(own.gameObject);
            }
            if(!success)snapshot.Release();
        }
    }

    internal void HideSeat(int index)
    {
        if(index==hiddenSeat)return;
        if(hiddenSeat>=0&&active[hiddenSeat]?.model)active[hiddenSeat].model.SetActive(true);
        hiddenSeat=index;
        if(index>=0&&active[index]?.model)active[index].model.SetActive(false);
    }

    internal void Prepare(Part part,Transform root,int hidden,Airliner type)
    {
        aircraft=type;
        int capacity=JetModel.Capacity(type);
        float now=Time.unscaledTime;
        if(HighLogic.LoadedSceneIsEditor){
            if(now<nextEditorPoll)return;
            nextEditorPoll=now+.25f;
            // In the VAB the assignment dialog owns seat order. Roster
            // seatIdx can still refer to a previous launch.
            var manifest=ShipConstruction.ShipManifest?.GetPartCrewManifest(part.craftID);
            var roster=manifest?.GetPartCrew();
            seats.AssignSlots(roster,capacity);
        }else seats.Assign(part.protoModuleCrew,p=>p.seatIdx,capacity);
        HideSeat(hidden);
        bool refreshed=false;
        for(int i=0;i<capacity;i++){
            var person=seats[i];
            var a=active[i];
            if(person==null){
                if(a!=null){a.Release();active[i]=null;}
                retry[i]=0;
                continue;
            }
            var live=Source(part,person);
            if(a!=null&&ReferenceEquals(a.person,person)&&a.suit==person.suit&&
                a.texture==person.SuitTexturePath&&ReferenceEquals(a.live,live)&&a.model){
                if(!live||now<a.refresh||refreshed)continue;
                refreshed=true;
            }else if(a!=null){
                a.Release();
                active[i]=null;
                retry[i]=0;
            }
            if(now<retry[i])continue;
            if(!group){
                group=new GameObject("ReVehicles seated crew");
                group.layer=root.gameObject.layer;
                group.transform.SetParent(root,false);
            }
            // Keep the previous mesh visible until a pose refresh succeeds.
            var next=Capture(part,i,person,live);
            if(next==null){retry[i]=now+4;continue;}
            active[i]?.Release();
            active[i]=next;
            if(i==hiddenSeat)next.model.SetActive(false);
        }
    }
    internal void Clear()
    {
        foreach(var a in active)a?.Release();
        Array.Clear(active,0,active.Length);
        hiddenSeat=-1;
        // Detach borrowed meshes before Jet.Release visits the hierarchy.
        if(group){group.transform.SetParent(null,false);Object.Destroy(group);}
        group=null;
        seats.Clear();
        materials.Clear();
        Array.Clear(retry,0,retry.Length);
    }
}
