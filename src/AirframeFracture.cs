using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

internal sealed partial class Jet
{
    class ZoneBuffer
    {
        internal readonly List<Vector3> Positions=new List<Vector3>();
        internal readonly List<Vector3> Normals=new List<Vector3>();
        internal readonly List<Vector2> UV=new List<Vector2>();
        internal readonly Dictionary<Material,List<int>> Faces=new Dictionary<Material,List<int>>();
        internal Bounds Bounds;
    }

    internal bool WreckBounds(out Bounds local)
    {
        local=default(Bounds);
        bool found=false;
        if(highRenderers==null)return false;
        foreach(var rendered in highRenderers){
            if(!rendered||!rendered.gameObject.activeInHierarchy||!(rendered is MeshRenderer))continue;
            var filter=rendered.GetComponent<MeshFilter>();
            if(!filter||!filter.sharedMesh)continue;
            Bounds b=filter.sharedMesh.bounds;
            var m=root.worldToLocalMatrix*rendered.localToWorldMatrix;
            for(int k=0;k<8;k++){
                var p=m.MultiplyPoint3x4(new Vector3((k&1)!=0?b.max.x:b.min.x,
                    (k&2)!=0?b.max.y:b.min.y,(k&4)!=0?b.max.z:b.min.z));
                if(found)local.Encapsulate(p);
                else{local=new Bounds(p,Vector3.zero);found=true;}
            }
        }
        return found;
    }

    internal AirframeDebris BreakApart(Vector3 impact,Vector3 normal,float impulse,float totalMass,Rigidbody original)
    {
        if(!WreckBounds(out var bounds)||!original)return null;
        var zones=new ZoneBuffer[ImpactDamage.Regions];
        for(int i=0;i<zones.Length;i++)zones[i]=new ZoneBuffer();
        MeshRenderer[] planes=distant&&lowShell?lowShell.GetComponentsInChildren<MeshRenderer>():null;
        IEnumerable<Renderer> geometry=planes!=null?(IEnumerable<Renderer>)planes:highRenderers;
        foreach(var rendered in geometry){
            if(!rendered||!rendered.gameObject.activeInHierarchy||!(rendered is MeshRenderer))continue;
            var filter=rendered.GetComponent<MeshFilter>();
            if(!filter||!filter.sharedMesh||!filter.sharedMesh.isReadable)continue;
            var source=filter.sharedMesh;
            var vertices=source.vertices;var normals=source.normals;var uv=source.uv;
            var materials=rendered.sharedMaterials;
            var local=root.worldToLocalMatrix*rendered.localToWorldMatrix;
            var normalBasis=local.inverse.transpose;
            for(int i=0;i<vertices.Length;i++){
                vertices[i]=local.MultiplyPoint3x4(vertices[i]);
                if(i<normals.Length)normals[i]=normalBasis.MultiplyVector(normals[i]).normalized;
            }
            var remaps=new Dictionary<int,int>[zones.Length];
            for(int sub=0;sub<source.subMeshCount&&sub<materials.Length;sub++){
                var m=materials[sub];
                if(!m||m.renderQueue>=3000||source.GetTopology(sub)!=MeshTopology.Triangles)continue;
                var triangles=source.GetTriangles(sub);
                for(int j=0;j+2<triangles.Length;j+=3){
                    Vector3 centre=(vertices[triangles[j]]+vertices[triangles[j+1]]+vertices[triangles[j+2]])/3;
                    int n=(int)ImpactDamage.Locate(centre.x,centre.z,bounds.max.z,bounds.min.z,bounds.extents.x);
                    var zone=zones[n];
                    var indices=remaps[n]??(remaps[n]=new Dictionary<int,int>());
                    if(!zone.Faces.TryGetValue(m,out var faces))zone.Faces.Add(m,faces=new List<int>());
                    for(int k=0;k<3;k++){
                        int from=triangles[j+k];
                        if(!indices.TryGetValue(from,out int index)){
                            index=zone.Positions.Count;indices.Add(from,index);
                            var p=vertices[from];
                            if(index==0)zone.Bounds=new Bounds(p,Vector3.zero);
                            else zone.Bounds.Encapsulate(p);
                            zone.Positions.Add(p);
                            zone.Normals.Add(from<normals.Length?normals[from]:Vector3.up);
                            zone.UV.Add(from<uv.Length?uv[from]:Vector2.zero);
                        }
                        faces.Add(index);
                    }
                }
            }
        }
        var cluster=new GameObject("ReVehicles wreckage").AddComponent<AirframeDebris>();
        var wreckMaterials=new Dictionary<Material,Material>();
        Texture2D wreckPalette=null;
        float weight=0;
        foreach(var zone in zones)if(zone.Positions.Count>=18)weight+=WreckWeight(zone.Bounds.size);
        var colliders=new List<Collider>();
        var separation=new List<Vector3>();
        Vector3 weightedScatter=Vector3.zero;
        float totalAssigned=0;
        var scale=root.lossyScale;
        for(int i=0;i<zones.Length;i++){
            var zone=zones[i];
            if(zone.Positions.Count<18)continue;
            Vector3 centre=zone.Bounds.center;
            var debris=new GameObject("Airframe debris "+((ImpactDamage.Region)i));
            debris.layer=root.gameObject.layer;
            debris.transform.SetParent(cluster.transform,false);
            debris.transform.position=root.TransformPoint(centre);
            debris.transform.rotation=root.rotation;
            for(int k=0;k<zone.Positions.Count;k++)zone.Positions[k]=Vector3.Scale(zone.Positions[k]-centre,scale);
            var mesh=new Mesh{name=debris.name,indexFormat=zone.Positions.Count>65535?IndexFormat.UInt32:IndexFormat.UInt16};
            cluster.Retain(mesh);
            mesh.SetVertices(zone.Positions);mesh.SetNormals(zone.Normals);mesh.SetUVs(0,zone.UV);mesh.subMeshCount=zone.Faces.Count;
            var mats=new Material[mesh.subMeshCount];int sub=0;
            foreach(var f in zone.Faces){
                mesh.SetTriangles(f.Value,sub,false);
                if(!wreckMaterials.TryGetValue(f.Key,out var copy)){
                    copy=new Material(f.Key);
                    if(palette&&f.Key.mainTexture==palette){
                        if(!wreckPalette){wreckPalette=Object.Instantiate(palette);cluster.Retain(wreckPalette);}
                        copy.mainTexture=wreckPalette;
                    }
                    cluster.Retain(copy);wreckMaterials.Add(f.Key,copy);
                }
                mats[sub++]=copy;
            }
            mesh.RecalculateBounds();
            debris.AddComponent<MeshFilter>().sharedMesh=mesh;
            debris.AddComponent<MeshRenderer>().sharedMaterials=mats;
            var box=debris.AddComponent<BoxCollider>();
            box.center=mesh.bounds.center;
            var width=mesh.bounds.size;
            box.size=new Vector3(Mathf.Max(.11f,width.x*.81f),Mathf.Max(.09f,width.y*.70f),Mathf.Max(.12f,width.z*.79f));
            foreach(var other in colliders)Physics.IgnoreCollision(box,other,true);
            colliders.Add(box);
            var body=debris.AddComponent<Rigidbody>();
            cluster.bodies.Add(body);
            body.mass=Mathf.Max(.025f,totalMass*WreckWeight(zone.Bounds.size)/weight);
            body.drag=.21f;body.angularDrag=.15f;
            body.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;
            Vector3 arm=body.position-original.worldCenterOfMass;
            float scatter=Mathf.Clamp(impulse*.21f,.28f,20);
            Vector3 offset=body.position-impact;
            Vector3 direction=offset.sqrMagnitude>.05f?offset.normalized:normal;
            Vector3 inherit=original.velocity+Vector3.Cross(original.angularVelocity,arm);
            var extra=scatter*(.81f*direction+.19f*normal);
            separation.Add(extra);
            weightedScatter+=body.mass*extra;
            totalAssigned+=body.mass;
            body.velocity=inherit;
            body.angularVelocity=original.angularVelocity+Vector3.Cross(direction,normal)*(.28f+scatter*.11f);
        }
        if(cluster.bodies.Count==0){Object.Destroy(cluster.gameObject);return null;}
        var net=weightedScatter/totalAssigned;
        for(int i=0;i<cluster.bodies.Count;i++)cluster.bodies[i].velocity+=separation[i]-net;
        cluster.Configure(31);
        return cluster;
    }

    static float WreckWeight(Vector3 size)=>Mathf.Sqrt(Mathf.Max(.1f,size.x*size.y*size.z));
}
