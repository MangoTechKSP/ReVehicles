using System;
using System.Collections.Generic;
using UnityEngine;

internal sealed partial class Jet
{
    internal void CheckFit()
    {
        PanelState(0,0,0,0,true,true,false,"NORMAL");
        DrawInstruments(142,4876,.2f,1.5f,0,244,142,4876,244,true,.74f,120900);
        int bad=0;
        CabinGlass(true);
        var eyes=new List<Vector3>();
        for(int i=0;i<(concorde?3:2);i++)eyes.Add(DeckStation.Eye(type,i));
        var eye=eyes[0];
        Studio.DetailC("pilot",eye,eye+V(.278f,-.317f,.8f),74);
        Studio.DetailC("roof",eye,eye+V(.47f,.60f,.09f),86);
        CabinGlass(false);
        int mid=JetModel.Capacity(type)/2;
        JetModel.Seat(type,mid,out _,out float zSeat);
        bool twin=a333||a388||b777||b767||dreamliner||jumbo;
        float xSeat=twin?(a388?-A388Seats.LowerAisle:jumbo?-1.44f:b767?-1.02f:-1.31f):0;
        float ySeat=a388?A388Seats.Seat(mid).Y+.45f:jumbo?(intercontinental?IntercontinentalSeats.Floor(mid):JumboSeats.Floor(mid))+.51f:
            a333?Airbus333.Floor(zSeat)+.5f:b777?Floor777(zSeat,short777)+.51f:dreamliner?Floor789(zSeat,type)+.5f:0;
        var aisle=V(xSeat,ySeat+.75f,zSeat+.75f);
        if(intercontinental)aisle.z-=4.8f;
        Studio.DetailC("aisle",aisle,aisle-Vector3.forward*4,68);
        Studio.DetailC("seats",aisle,aisle+V(-.94f,-.25f,-1.34f),79);
        if(a388){
            var upper=V(-1.30f,Airbus380.UpperFloor+1.33f,Airbus380.Z(42));
            Studio.DetailC("upper",upper,upper+V(-.62f,-.17f,-1.50f),75);
            var stairs=X388(.73f,Airbus380.UpperFloor+1.33f,53.1f);
            Studio.DetailC("stair",stairs,stairs+V(.40f,-.67f,-2.37f),85);
        }
        if(dreamliner)CheckPlugSeals();
        var probes=new List<MeshCollider>();
        foreach(var mf in cabin.GetComponentsInChildren<MeshFilter>()){
            var rend=mf.GetComponent<Renderer>();
            if(!rend||!rend.enabled||rend.bounds.max.z<passage.Wall-.1f||!mf.sharedMesh||mf.sharedMesh.vertexCount<3)continue;
            var mc=mf.gameObject.AddComponent<MeshCollider>();
            mc.sharedMesh=mf.sharedMesh;probes.Add(mc);
        }
        int states=roof737!=null||a388?2:1;
        for(int state=0;state<states;state++){
            if(state==1&&a388){
                systems388.Table[0]=systems388.Table[1]=true;
                PoseTables388(1);
                for(int j=0;j<toggles388.Length;j++)systems388.Light[j]=!systems388.Light[j];
                MoveLighting388(1);
            }
            if(state==1&&roof737!=null){
                for(int j=0;j<(int)RoofId.Oxygen;j++)roof737.Turn(j,1);
                PoseRoof737(0);
                var collider=roofBatch.GetComponent<MeshCollider>();
                collider.sharedMesh=null;
                collider.sharedMesh=roofMesh;
            }
            Physics.SyncTransforms();
            int misses=0,count=0;
            for(int index=0;index<switches.Count;index++){
                var sw=switches[index];
                if(a388&&!Exposed388(sw))continue;
                count++;
                float best=100;
                string why="no hit";
                var box=new Bounds(sw.Center,sw.half*2);
                foreach(var from in eyes){
                    var ray=new Ray(from,sw.Center-from);
                    float limit=2.45f;
                    int pick=FlightDeckPointer.Pick(this,ray,ref limit);
                    if(pick!=index){if(best==100)why="picked "+pick;continue;}
                    if(!Physics.Raycast(ray,out var hit,2.45f))continue;
                    float err=Mathf.Sqrt(box.SqrDistance(hit.point));
                    if(err<best){
                        best=err;
                        why=hit.collider.name+" "+(hit.point-sw.Center).ToString("F3");
                    }
                }
                if(best>=.003f){
                    Debug.Log("FITMISS "+type+" "+index+" "+sw.name+" @"+sw.Center.ToString("F3")+" err "+best.ToString("F3")+" "+why);
                    misses++;
                }
            }
            Debug.Log("FITPANEL "+type+" "+(count-misses)+"/"+count+" state "+state);
            bad+=misses;
        }
        foreach(var probe in probes)UnityEngine.Object.DestroyImmediate(probe);
        var section=new Dictionary<Vector2,float>();
        bad+=SkinAudit(cabin,"closed",section);
        CrewTest.Check.FullCabin(type,root,fixture=>bad+=SkinAudit(fixture,"crew",section));
        if(JumboBinCount>0){
            for(int j=0;j<JumboBinCount;j++)JumboToggleBin(j);
            JumboStepBins(2);
            Studio.DetailC("bins",aisle+Vector3.up*.19f,aisle+V(-.97f,.43f,-1.19f),78);
            if(trayStates!=null){
                for(int j=2;j<trayStates.Length;j++)if(CabinHasTray(j))ToggleTray(j);
                StepTrays(2);
            }
            bad+=SkinAudit(cabin,"open",section);
        }
        if(bad!=0)throw new Exception(type+" fit failures "+bad);
    }

    // A PhysX ray exactly on a shared edge can miss both faces. Check
    // the original triangles for a front-facing hit before reporting a gap.
    static bool OnSeam(MeshCollider probe,Ray ray,float length)
    {
        var origin=probe.transform.InverseTransformPoint(ray.origin);
        var direction=probe.transform.InverseTransformVector(ray.direction*length);
        var points=probe.sharedMesh.vertices;
        var indices=probe.sharedMesh.triangles;
        for(int i=0;i<indices.Length;i+=3){
            var a=points[indices[i]];
            var b=points[indices[i+1]]-a;
            var c=points[indices[i+2]]-a;
            var h=Vector3.Cross(direction,c);
            float det=Vector3.Dot(b,h);
            if(det<1e-10f)continue;
            var q=Vector3.Cross(origin-a,b);
            float u=Vector3.Dot(origin-a,h)/det,v=Vector3.Dot(direction,q)/det;
            if(u<-.00001f||v<-.00001f||u+v>1.00001f)continue;
            float t=Vector3.Dot(c,q)/det;
            if(t>=0&&t<=1)return true;
        }
        return false;
    }

    void CheckPlugSeals()
    {
        int total=0;
        for(int i=0;i<doors789.Length;i++){
            int side=Boeing789.Side(i);
            float station=EntryStation787(i);
            var leaf=doors789[i].Leaf.gameObject;
            var probe=leaf.AddComponent<MeshCollider>();
            try{
                probe.sharedMesh=leaf.GetComponent<MeshFilter>().sharedMesh;
                Physics.SyncTransforms();
                void Trace(float u,float v){
                    float d=station+Boeing789.DoorWidth*(u-.5f);
                    var p=Skin789(side,d,Boeing789.Sill(i)+Boeing789.DoorHeight*v);
                    var delta=Skin789(side,d,Boeing789.Sill(i)+Boeing789.DoorHeight*v,.146f)-p;
                    var ray=new Ray(root.TransformPoint(p-delta),root.TransformDirection(delta));
                    if(!probe.Raycast(ray,out _,delta.magnitude*3)&&!OnSeam(probe,ray,delta.magnitude*3))
                        throw new Exception(type+" door "+i+" unsealed at "+u+", "+v);
                    total++;
                }
                // Include exact edge midpoints as well as staggered samples.
                const int samples=64;
                for(int j=0;j<=samples;j++){
                    float t=j==samples?.5f:(j+.5f)/samples;
                    foreach(float margin in new[]{.002f,.006f,.013f,.024f}){
                        Trace(margin,t);Trace(1-margin,t);
                        Trace(t,margin);Trace(t,1-margin);
                    }
                }
            }finally{UnityEngine.Object.DestroyImmediate(probe);}
        }
        Debug.Log("RVTEST door perimeter "+type+" "+total+" rays");
    }

    int SkinAudit(Transform group,string state,Dictionary<Vector2,float> section)
    {
        int total=0,failed=0;
        bool small=!a388&&!a333&&!b777&&!b767&&!sevenFiftySeven&&!jumbo&&!dreamliner&&!concorde;
        foreach(var model in group.GetComponentsInChildren<MeshFilter>(true)){
            if(!model.sharedMesh)continue;
            var matrix=root.worldToLocalMatrix*model.transform.localToWorldMatrix;
            float max=0;
            int n=0;
            Vector3 worst=Vector3.zero;
            foreach(var v in model.sharedMesh.vertices){
                var p=matrix.MultiplyPoint3x4(v);
                float d=TipStation-p.z;
                total++;
                var key=new Vector2(p.z,p.y);
                if(!section.TryGetValue(key,out float span)){
                    if(intercontinental)d=Intercontinental.ReferenceStation(d);
                    if(small){
                        var center=Skin(1,p.z,0);
                        float h=Skin(1,p.z,Mathf.PI*.5f).y-center.y;
                        float r=(p.y-center.y)/h;
                        if((er||cl400)&&r<-.24f){
                            float lo=-Mathf.PI*.5f,hi=0;
                            for(int i=0;i<17;i++){
                                float a=(lo+hi)*.5f;
                                if(Skin(1,p.z,a).y>p.y)hi=a;else lo=a;
                            }
                            r=Mathf.Sin(lo);
                        }
                        span=center.x*Mathf.Sqrt(Mathf.Max(0,1-r*r));
                        if(p.y>center.y+h)span=center.y+h-p.y;
                        if(r<=-1||er||cl400){
                            float bottom=Skin(1,p.z,-Mathf.PI*.5f).y;
                            if(p.y<bottom)span=p.y-bottom;
                        }
                    }else{
                        float top=concorde?SectionC(d,4):ForwardProfile(d,4),bottom=concorde?SectionC(d,3):ForwardProfile(d,3);
                        span=p.y>top?top-p.y:p.y<bottom?p.y-bottom:concorde?SkinC(1,d,p.y).x:ForwardSkin(1,d,p.y,0).x;
                    }
                    section.Add(key,span);
                }
                float error=Mathf.Abs(p.x)-span;
                if(float.IsNaN(error)||float.IsInfinity(error))throw new Exception("Non-finite vertex "+model.name);
                if(error>.0005f)n++;
                if(error>max){max=error;worst=p;}
            }
            if(max>.0005f){
                failed++;
                Debug.Log("FITOUT "+type+" "+state+" "+model.name+" "+n+" "+max.ToString("F4")+" "+worst.ToString("F3"));
            }
        }
        Debug.Log("FITSKIN "+type+" "+state+" "+total+" outside "+failed);
        return failed;
    }
}
