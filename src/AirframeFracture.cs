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

    sealed class FractureLayout
    {
        internal readonly Vector3 Hit,Normal;
        internal readonly float Severity,Radius;
        readonly float nose,tail,span;
        readonly Vector3[] patches;
        readonly float[] patchSize;
        internal const int SectionCount=ImpactDamage.Regions+4;
        internal int Count=>SectionCount+patches.Length;

        internal FractureLayout(Bounds bounds,Vector3 hit,Vector3 normal,float speed)
        {
            Hit=hit;Normal=normal.normalized;
            Severity=Mathf.InverseLerp(7,63,speed);
            nose=bounds.max.z;tail=bounds.min.z;span=bounds.extents.x;
            Radius=Mathf.Lerp(1.7f,8.8f,Severity)*Mathf.Clamp((nose-tail)/55,.57f,1.38f);
            int pieces=Severity<.12f?0:Mathf.RoundToInt(Mathf.Lerp(6,24,Severity));
            patches=new Vector3[pieces];patchSize=new float[pieces];
            var tangent=Vector3.Cross(Normal,Vector3.forward).normalized;
            if(tangent.sqrMagnitude<.08f)tangent=Vector3.right;
            var along=Vector3.Cross(Normal,tangent).normalized;
            for(int i=0;i<pieces;i++){
                float t=(i+.45f)/pieces,a=i*2.399963f+hit.z*.231f;
                float reach=Radius*Mathf.Sqrt(t)*(.571f+.185f*Mathf.Sin(a*2.6f));
                patches[i]=hit+reach*(Mathf.Cos(a)*tangent+1.23f*Mathf.Sin(a)*along)+
                    Normal*(.36f*Mathf.Sin(a*1.4f)*reach);
                patchSize[i]=Mathf.Lerp(.35f,1.26f,Severity)*(.671f+.76f*Mathf.Abs(Mathf.Sin(a*1.17f)));
            }
        }

        internal int Zone(Vector3 p)
        {
            var toward=p-Hit;
            float closeness=1-Mathf.Clamp01(toward.sqrMagnitude/(Radius*Radius));
            float z=p.z+.233f*p.x+1.11f*Mathf.Sin(p.y*.87f+p.x*.66f)*(.47f+Severity*.65f);
            z+=closeness*(Hit.z-p.z)*.23f+closeness*.62f*Mathf.Sin(p.x*3.15f+p.y*2.17f);
            float x=p.x+.34f*Mathf.Sin(z*.58f+p.y*.21f)+closeness*.62f*Mathf.Sin(p.z*1.92f-p.y*2.85f);
            var region=ImpactDamage.Locate(x,z,nose,tail,span);
            if(closeness>0){
                int selected=-1;float score=1;
                for(int i=0;i<patches.Length;i++){
                    var offset=p-patches[i];
                    float cross=Vector3.Dot(offset,Normal);
                    float metric=(offset.sqrMagnitude-cross*cross*.77f)/(patchSize[i]*patchSize[i]);
                    if(metric<score){score=metric;selected=i;}
                }
                if(selected>=0)return SectionCount+selected;
            }
            if(Severity>=.34f){
                if(region==ImpactDamage.Region.ForwardShell&&z>Mathf.Lerp(tail,nose,.701f)+p.x*.43f)
                    return ImpactDamage.Regions;
                if(region==ImpactDamage.Region.CentreShell&&x>.18f+.77f*Mathf.Sin(p.z*.39f)+p.y*.61f)
                    return ImpactDamage.Regions+1;
                if(region==ImpactDamage.Region.Tail&&p.y>2.68f+.86f*Mathf.Sin(z*.217f))
                    return ImpactDamage.Regions+2;
                if(region==ImpactDamage.Region.AftShell&&z<Mathf.Lerp(tail,nose,.281f)+p.x*.34f+p.y*.62f)
                    return ImpactDamage.Regions+3;
            }
            return (int)region;
        }

        internal Vector3 Bend(Vector3 p,int zone)
        {
            float radius=Radius*(zone<SectionCount?.79f:1.11f);
            float u=1-Mathf.Clamp01((p-Hit).magnitude/radius);
            float wrinkle=.67f+.31f*Mathf.Sin(p.z*1.77f+p.x*2.85f+p.y*2.33f);
            return p+Normal*(Severity*u*u*Radius*.265f*wrinkle);
        }
    }

    struct SkinVertex
    {
        internal Vector3 Position,Normal;
        internal Vector2 UV;
        internal static SkinVertex Half(SkinVertex a,SkinVertex b)=>new SkinVertex{
            Position=(a.Position+b.Position)*.5f,Normal=(a.Normal+b.Normal).normalized,UV=(a.UV+b.UV)*.5f
        };
    }

    static void AddZoneVertex(ZoneBuffer zone,SkinVertex vertex,float thickness=0)
    {
        var p=vertex.Position-thickness*vertex.Normal;
        if(zone.Positions.Count==0)zone.Bounds=new Bounds(p,Vector3.zero);
        else zone.Bounds.Encapsulate(p);
        zone.Positions.Add(p);
        zone.Normals.Add(thickness==0?vertex.Normal:-vertex.Normal);
        zone.UV.Add(vertex.UV);
    }

    static List<int> ZoneFaces(ZoneBuffer zone,Material material)
    {
        if(!zone.Faces.TryGetValue(material,out var faces))zone.Faces.Add(material,faces=new List<int>());
        return faces;
    }

    static void AddCutTriangle(ZoneBuffer[] zones,FractureLayout layout,Material material,Material alloy,
        SkinVertex a,SkinVertex b,SkinVertex c)
    {
        Vector3 centre=(a.Position+b.Position+c.Position)/3;
        int index=layout.Zone(centre);
        var zone=zones[index];
        Vector3 ap=a.Position,bp=b.Position,cp=c.Position;
        a.Position=layout.Bend(a.Position,index);
        b.Position=layout.Bend(b.Position,index);
        c.Position=layout.Bend(c.Position,index);
        int start=zone.Positions.Count;
        AddZoneVertex(zone,a);AddZoneVertex(zone,b);AddZoneVertex(zone,c);
        var faces=ZoneFaces(zone,material);
        faces.Add(start);faces.Add(start+1);faces.Add(start+2);
        bool skin=index>=FractureLayout.SectionCount;
        if(skin){
            AddZoneVertex(zone,a,.027f);AddZoneVertex(zone,b,.027f);AddZoneVertex(zone,c,.027f);
            var underside=ZoneFaces(zone,alloy);
            underside.Add(start+3);underside.Add(start+5);underside.Add(start+4);
        }
        void Flange(Vector3 from,Vector3 to,SkinVertex outerA,SkinVertex outerB)
        {
            Vector3 middle=(from+to)*.5f;
            Vector3 away=middle-centre;
            if(away.sqrMagnitude<.000015f||layout.Zone(middle+.61f*away)==index)return;
            Vector3 faceNormal=Vector3.Cross(outerB.Position-outerA.Position,outerA.Normal).normalized;
            if(faceNormal.sqrMagnitude<.001f)return;
            float width=skin?.027f:Mathf.Clamp((to-from).magnitude*.17f,.026f,.18f);
            var innerA=outerA;var innerB=outerB;
            innerA.Position-=width*outerA.Normal;innerB.Position-=width*outerB.Normal;
            outerA.Normal=outerB.Normal=innerA.Normal=innerB.Normal=faceNormal;
            int k=zone.Positions.Count;
            AddZoneVertex(zone,outerA);AddZoneVertex(zone,outerB);
            AddZoneVertex(zone,innerA);AddZoneVertex(zone,innerB);
            var lip=ZoneFaces(zone,alloy);
            lip.Add(k);lip.Add(k+1);lip.Add(k+2);lip.Add(k+1);lip.Add(k+3);lip.Add(k+2);
        }
        Flange(ap,bp,a,b);Flange(bp,cp,b,c);Flange(cp,ap,c,a);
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
        var layout=new FractureLayout(bounds,root.InverseTransformPoint(impact),root.InverseTransformDirection(normal),impulse);
        var zones=new ZoneBuffer[layout.Count];
        for(int i=0;i<zones.Length;i++)zones[i]=new ZoneBuffer();
        var exposedAlloy=Paint(0x74777b);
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
            var vertexZone=new int[vertices.Length];
            for(int i=0;i<vertices.Length;i++){
                vertices[i]=local.MultiplyPoint3x4(vertices[i]);
                vertexZone[i]=layout.Zone(vertices[i]);
                if(i<normals.Length)normals[i]=normalBasis.MultiplyVector(normals[i]).normalized;
            }
            var remaps=new Dictionary<int,int>[zones.Length];
            for(int sub=0;sub<source.subMeshCount&&sub<materials.Length;sub++){
                var m=materials[sub];
                if(!m||m.renderQueue>=3000||source.GetTopology(sub)!=MeshTopology.Triangles)continue;
                var triangles=source.GetTriangles(sub);
                SkinVertex Vertex(int i)=>new SkinVertex{Position=vertices[i],
                    Normal=i<normals.Length?normals[i]:Vector3.up,UV=i<uv.Length?uv[i]:Vector2.zero};
                for(int j=0;j+2<triangles.Length;j+=3){
                    var a=Vertex(triangles[j]);var b=Vertex(triangles[j+1]);var c=Vertex(triangles[j+2]);
                    int first=vertexZone[triangles[j]],second=vertexZone[triangles[j+1]],third=vertexZone[triangles[j+2]];
                    int n=first==second&&first==third?first:layout.Zone((a.Position+b.Position+c.Position)/3);
                    if(first!=n||second!=n||third!=n||n>=FractureLayout.SectionCount){
                        var ab=SkinVertex.Half(a,b);var bc=SkinVertex.Half(b,c);var ca=SkinVertex.Half(c,a);
                        AddCutTriangle(zones,layout,m,exposedAlloy,a,ab,ca);
                        AddCutTriangle(zones,layout,m,exposedAlloy,ab,b,bc);
                        AddCutTriangle(zones,layout,m,exposedAlloy,ca,bc,c);
                        AddCutTriangle(zones,layout,m,exposedAlloy,ab,bc,ca);
                        continue;
                    }
                    var zone=zones[n];
                    var indices=remaps[n]??(remaps[n]=new Dictionary<int,int>());
                    var faces=ZoneFaces(zone,m);
                    for(int k=0;k<3;k++){
                        int from=triangles[j+k];
                        if(!indices.TryGetValue(from,out int index)){
                            index=zone.Positions.Count;
                            indices.Add(from,index);
                            var vertex=Vertex(from);
                            vertex.Position=layout.Bend(vertex.Position,n);
                            AddZoneVertex(zone,vertex);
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
        for(int i=0;i<zones.Length;i++)if(zones[i].Positions.Count>=15)
            weight+=WreckWeight(zones[i].Bounds.size,i>=FractureLayout.SectionCount);
        var colliders=new List<Collider>();
        var separation=new List<Vector3>();
        Vector3 weightedScatter=Vector3.zero;
        float totalAssigned=0;
        var scale=root.lossyScale;
        for(int i=0;i<zones.Length;i++){
            var zone=zones[i];
            if(zone.Positions.Count<15)continue;
            bool skin=i>=FractureLayout.SectionCount;
            Vector3 centre=zone.Bounds.center;
            string section=i<ImpactDamage.Regions?((ImpactDamage.Region)i).ToString():skin?"Torn skin "+i:"Detached structure "+i;
            var debris=new GameObject("Airframe debris "+section);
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
            colliders.Add(box);
            var body=debris.AddComponent<Rigidbody>();
            cluster.bodies.Add(body);
            body.mass=totalMass*WreckWeight(zone.Bounds.size,skin)/weight;
            body.drag=skin?.54f:.21f;body.angularDrag=skin?.24f:.15f;
            if(skin)debris.AddComponent<WreckSkin>().Bind(mesh,body);
            body.collisionDetectionMode=skin?CollisionDetectionMode.ContinuousSpeculative:CollisionDetectionMode.ContinuousDynamic;
            Vector3 arm=body.position-original.worldCenterOfMass;
            float scatter=Mathf.Clamp(impulse*(skin?.25f:.135f),.25f,17);
            Vector3 offset=body.position-impact;
            Vector3 direction=offset.sqrMagnitude>.05f?offset.normalized:normal;
            Vector3 inherit=original.velocity+Vector3.Cross(original.angularVelocity,arm);
            var extra=scatter*(.81f*direction+.19f*normal);
            separation.Add(extra);
            weightedScatter+=body.mass*(inherit-original.velocity+extra);
            totalAssigned+=body.mass;
            body.velocity=inherit;
            var axial=Vector3.Cross(direction,normal);
            body.angularVelocity=original.angularVelocity+axial*(.26f+scatter*(skin?.25f:.055f))+
                body.transform.forward*(skin?Mathf.Sin(i*2.43f)*2.07f:0);
        }
        if(cluster.bodies.Count==0){
            if(Application.isPlaying)Object.Destroy(cluster.gameObject);
            else Object.DestroyImmediate(cluster.gameObject);
            return null;
        }
        Physics.SyncTransforms();
        for(int i=1;i<colliders.Count;i++)
            for(int j=0;j<i;j++)cluster.SuppressOverlap(colliders[i],colliders[j]);
        var net=weightedScatter/totalAssigned;
        for(int i=0;i<cluster.bodies.Count;i++)cluster.bodies[i].velocity+=separation[i]-net;
        cluster.Configure(31);
        return cluster;
    }

    static float WreckWeight(Vector3 size,bool skin)
    {
        float shell=size.x*size.y+size.y*size.z+size.z*size.x;
        return Mathf.Max(.009f,shell*(skin?.045f:1));
    }
}
