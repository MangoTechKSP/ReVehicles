using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using Object = UnityEngine.Object;

// Only a renderer snapshot crosses from the KSP internal space to the walk
// camera. Never reparent a live Kerbal, clone a portrait camera or assign a
// second KerbalRef to a roster entry.
internal sealed class NativeCrew
{
    const int Limit=12;
    readonly SeatMap<ProtoCrewMember> seats=new SeatMap<ProtoCrewMember>();
    readonly List<Snapshot> active=new List<Snapshot>(Limit);
    readonly float[] retry=new float[JetModel.MaxCapacity];
    readonly float[] distances=new float[JetModel.MaxCapacity];
    readonly int[] nearest=new int[Limit];
    readonly Plane[] planes=new Plane[6];
    readonly List<Material> materials=new List<Material>();
    readonly MaterialPropertyBlock properties=new MaterialPropertyBlock();
    static bool warned;
    GameObject group;
    int count;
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

    void Select(Camera camera,Transform root,int hidden)
    {
        GeometryUtility.CalculateFrustumPlanes(camera,planes);
        count=0;
        int capacity=JetModel.Capacity(aircraft);
        var eye=camera.transform.position;
        bool jumbo=JetModel.IsJumbo(aircraft);
        bool doubleAirbus=aircraft==Airliner.A388;
        var local=jumbo||doubleAirbus?camera.transform.localPosition:Vector3.zero;
        float station388=Airbus380.Station(local.z);
        bool stair388=doubleAirbus&&(station388<12.42f||station388>53.17f);
        float station=JumboSeats.Nose-local.z;
        if(aircraft==Airliner.B748)station=Intercontinental.ReferenceStation(station);
        // While climbing, the stair opening can expose people on either
        // level. Elsewhere the intervening floor blocks their line of sight.
        bool stairs=jumbo&&Mathf.Abs(local.x-JumboSeats.StairX)<.455f&&
            station>=JumboSeats.StairStart-.18f&&station<=JumboSeats.StairEnd+.48f;
        bool upper=local.y>JumboSeats.Upper;
        for(int i=0;i<capacity;i++){
            distances[i]=float.PositiveInfinity;
            if(i==hidden||!Occupied(i))continue;
            if(doubleAirbus&&!stair388&&i>=2&&
                (local.y>Airbus380.UpperFloor)!=A388Seats.Seat(i).Upper)continue;
            if(jumbo&&!stairs&&upper!=(i<2||i>=(aircraft==Airliner.B748?IntercontinentalSeats.UpperStart:JumboSeats.UpperStart)))continue;
            var seat=Place(i);
            var center=root.TransformPoint(seat+Vector3.up*.31f);
            float d=(center-eye).sqrMagnitude;
            if(d>64||!GeometryUtility.TestPlanesAABB(planes,new Bounds(center,new Vector3(.68f,1.05f,.68f))))continue;
            distances[i]=d;
            int j=count;
            while(j>0&&distances[nearest[j-1]]>d){
                if(j<Limit)nearest[j]=nearest[j-1];
                j--;
            }
            if(j<Limit){nearest[j]=i;if(count<Limit)count++;}
        }
    }
    internal void Prepare(Part part,Transform root,Camera camera,int hidden,Airliner type)
    {
        aircraft=type;
        var crew=part.protoModuleCrew;
        seats.Assign(crew,p=>p.seatIdx,JetModel.Capacity(aircraft));
        if(!group){
            group=new GameObject("ReVehicles native IVA visuals");
            group.layer=root.gameObject.layer;
            group.SetActive(false);
            group.transform.SetParent(root,false);
        }
        Select(camera,root,hidden);
        Snapshot refresh=null;
        for(int i=active.Count-1;i>=0;i--){
            var a=active[i];
            if(!ReferenceEquals(seats[a.index],a.person)||Array.IndexOf(nearest,a.index,0,count)<0||
               a.suit!=a.person.suit||a.texture!=a.person.SuitTexturePath||
               (!ReferenceEquals(a.live,null)&&!a.live)||a.live!=Source(part,a.person)){
                a.Release();active.RemoveAt(i);
            }else if(a.live&&Time.unscaledTime>=a.refresh)refresh=a;
        }
        // Budget at most one new appearance or resample per rendered frame.
        for(int j=0;j<count;j++){
            int index=nearest[j];
            if(Time.unscaledTime<retry[index])continue;
            bool found=false;
            foreach(var a in active)if(a.index==index){found=true;break;}
            if(found)continue;
            Add(part,index);
            return;
        }
        if(refresh!=null){
            int index=refresh.index;
            active.Remove(refresh);
            refresh.Release();
            Add(part,index);
        }
    }
    void Add(Part part,int index)
    {
        var p=seats[index];
        var a=Capture(part,index,p,Source(part,p));
        if(a!=null)active.Add(a);
        else retry[index]=Time.unscaledTime+4;
    }
    internal void Render(Camera camera)
    {
        if(group&&active.Count>0)group.SetActive(true);
        try{camera.Render();}
        finally{if(group)group.SetActive(false);}
    }
    internal void Clear()
    {
        foreach(var a in active)a.Release();
        active.Clear();
        // Destroy is deferred. Detach now so Jet.Release cannot visit and
        // destroy any borrowed MeshFilter.sharedMesh on this frame.
        if(group){group.transform.SetParent(null,false);Object.Destroy(group);}
        group=null;
        seats.Clear();
        materials.Clear();
        Array.Clear(retry,0,retry.Length);
    }
}
