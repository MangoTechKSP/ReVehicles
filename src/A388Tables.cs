using System.Collections.Generic;
using UnityEngine;

internal sealed partial class Jet
{
    // One template for both decks. Only a bank with a moving latch or leaf
    // uploads vertices. The visibility of each bank follows its own deck.
    sealed class TableBank388
    {
        internal int first,end;
        internal Mesh mesh;
        internal Vector3[] points,normals;
    }
    List<TableBank388> banks388;
    int armStart388;
    static readonly Vector3 ArmBase388=V(0,.100f,.040f);
    static Quaternion ArmAngle388(float travel)=>
        Quaternion.Euler(129*Mathf.SmoothStep(0,1,Mathf.InverseLerp(.2f,1,travel)),0,0);
    internal Vector3 MovingHinge388(int id)=>
        trayStates[id].pivot+ArmBase388-ArmAngle388(trayStates[id].value)*ArmBase388;
    internal static bool HasTray388(int id)
    {
        var seat=A388Seats.Seat(id);
        return seat.Cabin==A388Seats.Service.Economy||seat.Cabin==A388Seats.Service.Premium;
    }
    static float Pitch388(A388Seats.Place p)=>p.Cabin==A388Seats.Service.Premium?.9652f:p.Upper?.7874f:.794f;
    internal static Vector3 TrayPivot388(int id)
    {
        var p=A388Seats.Seat(id);
        return V(p.X,p.Y+.509f,p.Z+Pitch388(p)-.302f);
    }
    void BuildTables388()
    {
        Flush();
        banks388=new List<TableBank388>(16);
        trayStates=new ErTray[A388Seats.Capacity];
        // Suite lighting ends at a lamp pivot. This template is reused
        // in seat coordinates, so it must not inherit the last lamp offset.
        offset=Vector3.zero;
        TrayTemplate();
        var shape=new Mesh{vertices=trayRest};
        var indices=new List<int[]>();
        var coats=new List<Material>();
        shape.subMeshCount=faces.Count;
        foreach(var f in faces){
            shape.SetTriangles(f.Value,indices.Count,false);
            indices.Add(f.Value.ToArray());
            coats.Add(Paint(f.Key));
        }
        shape.RecalculateNormals();
        trayNormals=shape.normals;
        if(Application.isPlaying)Object.Destroy(shape);else Object.DestroyImmediate(shape);
        vertices.Clear();faces.Clear();
        for(int deck=0;deck<2;deck++){
            int from=deck==0?2:A388Seats.UpperStart,until=deck==0?A388Seats.UpperStart:A388Seats.Capacity;
            const int group=24;
            for(int first=from;first<until;first+=group){
                int end=Mathf.Min(until,first+group),count=0;
                for(int id=first;id<end;id++)if(HasTray388(id)){
                    trayStates[id].pivot=TrayPivot388(id);
                    trayStates[id].start=count++*trayRest.Length;
                }
                if(count==0)continue;
                TrayCount+=count;
                var node=Begin("A380 meal tables "+first,seating388[deck],Vector3.zero);
                var bank=new TableBank388{first=first,end=end,mesh=new Mesh{name=node.name},
                    points=new Vector3[count*trayRest.Length],normals=new Vector3[count*trayRest.Length]};
                banks388.Add(bank);
                for(int id=first;id<end;id++)if(HasTray388(id))PoseTray(id,bank.points,bank.normals);
                var mesh=bank.mesh;
                mesh.MarkDynamic();
                mesh.vertices=bank.points;mesh.normals=bank.normals;
                mesh.subMeshCount=indices.Count;
                for(int i=0;i<indices.Count;i++){
                    var f=indices[i];
                    var tris=new int[f.Length*count];
                    for(int j=0;j<count;j++)for(int k=0;k<f.Length;k++)tris[j*f.Length+k]=f[k]+j*trayRest.Length;
                    mesh.SetTriangles(tris,i,false);
                }
                mesh.RecalculateBounds();
                var bounds=mesh.bounds;
                bounds.Expand(V(.02f,.20f,.66f));
                mesh.bounds=bounds;
                node.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
                node.gameObject.AddComponent<MeshRenderer>().sharedMaterials=coats.ToArray();
            }
        }
    }
    void StepTables388(float dt)
    {
        traysMoving=false;
        foreach(var bank in banks388){
            bool dirty=false;
            for(int id=bank.first;id<bank.end;id++){
                float target=trayStates[id].open?1:0;
                if(trayStates[id].value==target)continue;
                float travel=Mathf.MoveTowards(trayStates[id].value,target,dt/.61f);
                trayStates[id].value=travel;
                traysMoving|=travel!=target;
                PoseTray(id,bank.points,bank.normals);
                dirty=true;
            }
            if(dirty){bank.mesh.vertices=bank.points;bank.mesh.normals=bank.normals;}
        }
    }
}
