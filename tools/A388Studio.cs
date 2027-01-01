using System;
using System.Linq;
using UnityEngine;

public static partial class Studio
{
    static Vector3 XForStudio388(float x,float y,float station)=>new Vector3(x,y,Airbus380.Z(station));

    static void TestKeys388(Jet jet,bool extended)
    {
        int unreachable=0,visible=0;
        for(int n=0;n<jet.switches.Count;n++){
            var sw=jet.switches[n];
            if(sw.shift.sqrMagnitude>.000001f)throw new Exception("A380 offset "+sw.name);
            if(!jet.Exposed388(sw))continue;
            visible++;
            bool ok=false;
            foreach(float eye in new[]{-.824f,.824f,0}){
                var p=XForStudio388(eye,1.15f,eye==0?5.43f:4.58f);
                var ray=new Ray(p,sw.Center-p);
                float best=2.45f;
                int picked=-1;
                for(int j=0;j<jet.switches.Count;j++){
                    var other=jet.switches[j];
                    if(!jet.Exposed388(other))continue;
                    if(new Bounds(other.Center,other.half*2).IntersectRay(ray,out var distance)&&distance>0&&distance<best){
                        picked=j;best=distance;
                    }
                }
                if(picked==n){ok=true;break;}
            }
            if(!ok){Debug.Log($"RVTEST obscured {sw.name} {sw.channel} {sw.Center}");unreachable++;}
        }
        if(visible!=jet.switches.Count-(extended?0:82)||unreachable!=0)
            throw new Exception($"A380 deck inputs {visible} exposed, {unreachable} unreachable");
        Debug.Log($"RVTEST A380 {(extended?"extended":"stowed")} trays, {visible} selectable controls");
    }
    static void TestInteriors388(Jet jet)
    {
        for(int i=2;i<A388Seats.Capacity;i++){
            var seat=A388Seats.Seat(i);
            var q=Quaternion.Euler(0,seat.Yaw,0);
            var eye=new Vector3(seat.X,seat.Y+1.115f,seat.Z)+q*Vector3.forward*.13f;
            if(!Jet.SeatLevel388(eye,i)||Jet.SeatLevel388(eye+Vector3.up*(seat.Upper?-2.76f:2.76f),i)||
                !jet.DisplayAxis(i,out var display,out _)||!jet.PassengerTouch(i,new Ray(eye,display-eye),1.45f,out _))
                throw new Exception("A380 seat display "+seat.Label);
        }
        for(int i=2;i<16;i++){
            var lens=jet.root.Find("Cabin/A380 main passenger deck/A380 passenger furnishings/A380 reading lamp "+A388Seats.Seat(i).Label);
            var seat=A388Seats.Seat(i);
            var eye=new Vector3(seat.X,seat.Y+1.115f,seat.Z+.13f);
            var ray=new Ray(eye,lens.localPosition-eye);
            for(int j=0;j<3;j++){
                if(!jet.PickReading388(i,ray,1.45f,out bool active)||active!=(j==1))
                    throw new Exception("A380 suite light "+seat.Label);
                if(j<2)jet.ToggleReading388(i);
            }
        }
        Debug.Log("RVTEST A380 14 individual reading lights");
        int tables=0;
        for(int i=2;i<A388Seats.Capacity;i++){
            if(!Jet.HasTray388(i))continue;
            tables++;
            var seat=A388Seats.Seat(i);
            var eye=new Vector3(seat.X,seat.Y+1.115f,seat.Z+.13f);
            for(int step=0;step<3;step++){
                var tilt=Quaternion.Euler(step==1?-90:-8,0,0);
                var ray=new Ray(eye,jet.MovingHinge388(i)+tilt*Vector3.up*.141f-eye);
                if(!jet.FindTray(ray,1.45f,out var id,out _)||id!=i||jet.TrayPosition(i)!=(step==1?1:0))
                    throw new Exception("A380 tray "+seat.Label+" pose "+step);
                if(step==1&&Mathf.Abs(jet.MovingHinge388(i).y-seat.Y-.703f)>.005f)throw new Exception("A380 tray clearance");
                if(step!=2){jet.ToggleTray(i);jet.StepTrays(.73f);}
            }
        }
        if(tables!=jet.TrayCount||tables!=358)throw new Exception("A380 table count "+tables);
        Debug.Log("RVTEST A380 "+tables+" seatback tables stowed, deployed, latched");
        for(int i=0;i<Airbus380.ExitCount;i++){
            foreach(float travel in new[]{1f,0f}){
                jet.entryTravel388[i]=travel;
                var eye=XForStudio388(Airbus380.Side(i)*(Airbus380.Upper(i)?1.301f:1.33f),
                    Airbus380.Floor(Airbus380.Upper(i))+1.39f,Airbus380.DoorStation(i));
                var ray=new Ray(eye,jet.EntryTarget388(i)-eye);
                if(!jet.PickEntry388(ray,2.45f,out var entry,out _)||entry!=i)throw new Exception("A380 door pick "+i);
            }
        }
        for(int step=0;step<3;step++){
            for(int i=0;i<jet.JumboBinCount;i++){
                if(!jet.JumboBinProbe(i,out var r)||!jet.JumboFindBin(r,2.45f,out var picked,out _)||picked!=i||
                    Mathf.Abs(jet.JumboBinTravel(i)-(step==1?1:0))>.01f)throw new Exception($"A380 bin {i} step {step}");
                if(step<2)jet.JumboToggleBin(i);
            }
            if(step==1)Shot("lockers",XForStudio388(-1.326f,.022f,39.285f),XForStudio388(-.62f,.516f,38.112f),70);
            jet.JumboStepBins(2);
        }
        Debug.Log($"RVTEST A380 469 passenger screen rays, 16 entry targets and {jet.JumboBinCount} moving lockers");
    }

    static int InspectGeometry(Jet jet)
    {
        int vertices=0,invalid=0;
        var points=new System.Collections.Generic.List<Vector3>();
        foreach(var item in jet.root.GetComponentsInChildren<MeshFilter>(true)){
            var m=item.sharedMesh;
            if(m==null)continue;
            vertices+=m.vertexCount;
            m.GetVertices(points);
            foreach(var p in points)if(!(p.sqrMagnitude<50000)){
                Debug.LogError("RVTEST invalid vertex in "+jet.root.name+" "+m.name+" "+p);
                invalid++;
                break;
            }
            m.GetNormals(points);
            foreach(var n in points)if(!(n.sqrMagnitude<2)){
                Debug.LogError("RVTEST invalid normal in "+jet.root.name+" "+m.name+" "+n);
                invalid++;
                break;
            }
        }
        if(invalid>0)return -1;
        return vertices;
    }

    public static void GeometryFleet()
    {
        UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene);
        int invalid=0,count=0;
        foreach(Airliner type in Enum.GetValues(typeof(Airliner))){
            var parent=new GameObject("Geometry "+type);
            var jet=new Jet(parent.transform,type);
            try{
                jet.EnsureCabin();
                jet.Pose(0,0,0,0,0,0,1,0,JetModel.WingResponse.Parked(type),.02f);
                int vertices=InspectGeometry(jet);
                if(vertices<=0)invalid++;
                Debug.Log($"RVTEST geometry {type} {vertices}");
                count++;
            }finally{
                jet.Release();UnityEngine.Object.DestroyImmediate(parent);
            }
            if(count%4==0){UnityEditor.EditorUtility.UnloadUnusedAssetsImmediate();GC.Collect();}
        }
        if(invalid>0)throw new Exception($"Invalid geometry on {invalid} aircraft");
        Debug.Log($"RVTEST finite geometry across {count} airframes");
    }

    public static void Study380()
    {
        UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene);
        var ramp=SetupScene();
        ramp.transform.position=Vector3.up*(Airbus380.Ground-.016f);
        prefix="A380-841-";
        var parent=new GameObject("A380 exterior study");
        var jet=new Jet(parent.transform,Airliner.A388);
        var wings=JetModel.WingResponse.Parked(Airliner.A388);
        jet.Pose(0,0,0,0,0,0,1,0,wings,0);
        var meshes=jet.root.GetComponentsInChildren<MeshFilter>();
        var extent=meshes[0].GetComponent<MeshRenderer>().bounds;
        foreach(var filter in meshes)extent.Encapsulate(filter.GetComponent<MeshRenderer>().bounds);
        Debug.Log($"RVTEST A380 exterior width, height, length {extent.size:F3}; {meshes.Sum(x=>x.sharedMesh.vertexCount)} vertices");
        if(Mathf.Abs(extent.size.z-Airbus380.Length)>.35f||Mathf.Abs(extent.size.x-Airbus380.Span)>.39f||
           Mathf.Abs(extent.size.y-Airbus380.Height)>.31f)throw new Exception("A380 external dimensions");
        var nodes=jet.root.GetComponentsInChildren<Transform>();
        int Nodes(string name)=>nodes.Count(t=>t.name.StartsWith(name,StringComparison.Ordinal));
        if(Nodes("A380 plug door")!=16||Nodes("A380 tire pair")!=11||Nodes("A380 aileron")!=6||
           Nodes("A380 spoiler ")!=16||Nodes("A380 elastic wing station")!=8||Nodes("A380 droop nose")!=2)
            throw new Exception("A380 doors, tires and controls inventory");
        if(nodes.Count(t=>t.name.StartsWith("Trent 900 24-blade rotor",StringComparison.Ordinal))!=4)
            throw new Exception("A380 engines inventory");
        Shot("external-study",new Vector3(-71,16,70),new Vector3(0,1,0),42);
        Shot("landing-gear-study",new Vector3(-12,-3.8f,16),new Vector3(0,-3.61f,1),64);
        Shot("top-study",new Vector3(0,143,8),new Vector3(.07f,0,0),36);
        jet.EnsureCabin();
        var cabins=jet.root.Find("Cabin");
        if(InspectGeometry(jet)<=0)throw new Exception("A380 invalid geometry");
        Debug.Log("RVTEST A380 finite geometry");
        int verts=cabins.GetComponentsInChildren<MeshFilter>().Sum(x=>x.sharedMesh.vertexCount);
        if(A388Seats.Seat(258).Label!="42K"||A388Seats.Seat(259).Label!="50A"||
           A388Seats.Seat(470).Label!="83K"||jet.JumboBinCount<90)
            throw new Exception("A380 38A cabin and stowage inventory");
        Debug.Log($"RVTEST A380 cabin 257 main and 212 upper seats, {jet.JumboBinCount} bins, {verts} vertices");
        int Visible()=>cabins.GetComponentsInChildren<MeshFilter>().Sum(x=>x.sharedMesh.vertexCount);
        jet.View388(XForStudio388(.03f,1.19f,4.49f),false);
        int pilot=Visible();
        jet.View388(XForStudio388(1.32f,.04f,34),false);
        int main=Visible();
        jet.View388(XForStudio388(1.32f,2.69f,34),false);
        int upper=Visible();
        jet.View388(XForStudio388(1.32f,1.29f,10.46f),false);
        int stair=Visible();
        if(pilot>=verts*.33f||main>=verts*.78f||upper>=verts*.78f||stair<main||stair<upper)
            throw new Exception($"A380 culling {pilot}, {main}, {upper}, {stair}");
        Debug.Log($"RVTEST A380 cabin vertices flight deck {pilot}, main {main}, upper {upper}, stair {stair}");
        jet.ConfigureView(false);
        Shot("stairs",XForStudio388(0,.069f,7.48f),XForStudio388(0,1.64f,10.72f),78);
        jet.ToggleReading388(4);
        var suite=A388Seats.Seat(4);
        var suiteEye=new Vector3(suite.X,suite.Y+1.155f,suite.Z-.016f);
        Shot("suite",suiteEye,suiteEye+new Vector3(-.331f,-.276f,.638f),79);
        Shot("first",XForStudio388(-1.326f,-.124f,14.44f),XForStudio388(-1.65f,-.648f,12.44f),74);
        Shot("main-study",new Vector3(-1.35f,.226f,Airbus380.Z(43.5f)),new Vector3(-1.35f,.45f,Airbus380.Z(38.2f)),63);
        Shot("upper-study",new Vector3(1.303f,Airbus380.UpperFloor+1.71f,Airbus380.Z(47.2f)),
            new Vector3(1.301f,Airbus380.UpperFloor+1.38f,Airbus380.Z(44.1f)),61);
        jet.ToggleReading388(4);
        int viewer=Enumerable.Range(2,A388Seats.Capacity-2).Single(i=>A388Seats.Seat(i).Label=="29B");
        var place=A388Seats.Seat(viewer);
        var eye388=new Vector3(place.X,place.Y+1.136f,place.Z+.027f);
        jet.CyclePassengerDisplay(viewer);
        jet.RefreshPassengerDisplay(viewer,247,10580,179,1);
        Shot("seatback",eye388,Jet.TrayPivot388(viewer)+Vector3.up*.267f,77);
        jet.ToggleTray(viewer);jet.StepTrays(1);
        Shot("table",eye388,Jet.TrayPivot388(viewer)+Vector3.up*.207f,82);
        jet.ToggleTray(viewer);jet.StepTrays(1);
        jet.ClearPassengerDisplay();
        for(int i=0;i<Airbus380.ExitCount;i++)jet.entryTravel388[i]=1;
        jet.Pose(0,0,0,0,0,0,1,0,wings,0);
        jet.EvacPose(65535,10);
        for(int i=0;i<Airbus380.ExitCount;i++)
            if(jet.EvacTravel(i)<.99f)throw new Exception("A380 escape slide "+Airbus380.Doors[i]);
        Shot("escape-study",new Vector3(-73,31,58),new Vector3(0,-.4f,6),47);
        jet.EvacPose(0,0);
        jet.Range(60,false);
        var distant=jet.root.Find("Distant shell");
        int low=distant.GetComponentsInChildren<MeshFilter>().Sum(x=>x.sharedMesh.vertexCount);
        if(low>18000||!distant.gameObject.activeSelf)throw new Exception("A380 distant geometry budget");
        jet.Range(220,true);
        jet.ShowCabin(true);
        Debug.Log($"RVTEST A380 16 escape slides and {low} distant vertices");
        for(int i=0;i<Airbus380.ExitCount;i++)jet.entryTravel388[i]=0;
        for(int j=0;j<4;j++){jet.jumboN1[j]=.764f+.001f*j;jet.jumboFlow[j]=6380+7*j;}
        jet.jumboFuelKg=113823;jet.equivalentKnots=151;jet.Mach388=.249f;
        jet.systems388.Step(3,15,false,1436,true);
        jet.systems388.Page=8;
        jet.systems388.Route[0]="MT380";jet.systems388.Route[1]="KSCX";jet.systems388.Route[2]="ISLD";
        jet.systems388.Pilot[1].Page=2;
        jet.systems388.Pilot[1].Mode=0;
        jet.systems388.Light[0]=jet.systems388.Light[1]=jet.systems388.Light[3]=true;
        jet.jumboLever=2;
        jet.PanelState(1,.6f,0,0,true,true,false,"NORMAL");
        jet.Pose(.02f,0,0,.6f,0,0,1,.76f,wings,.01f);
        jet.DrawInstruments(82,1436,5,.9f,-2,213,95,2350,218,true,.76f,121600);
        var deck=cabins.Find("A380 flight deck");
        var displays=deck.Find("Flight displays").GetComponent<MeshFilter>();
        var door=cabins.Find("Flight deck door");
        if(displays.sharedMesh.vertexCount!=jet.SurfaceCount388*4||jet.passage.Travel!=0||!door)
            throw new Exception("A380 flight deck displays and closed door");
        jet.passage.Toggle();
        for(int i=0;i<90;i++)jet.passage.Step(.02f,false,0,0);
        jet.PoseDeckDoor();
        if(jet.passage.Travel<.97f)throw new Exception("A380 flight deck door opening");
        jet.passage.Toggle();
        for(int i=0;i<90;i++)jet.passage.Step(.02f,false,0,0);
        jet.PoseDeckDoor();
        if(jet.passage.Travel>.01f)throw new Exception("A380 flight deck door relatch");
        Shot("flight-deck-study",XForStudio388(0,1.167f,5.587f),XForStudio388(0,.679f,3.5f),57);
        Shot("captain",XForStudio388(-.824f,1.15f,4.58f),XForStudio388(-.564f,.77f,3.452f),69);
        Shot("ecam",XForStudio388(0,.807f,4.56f),XForStudio388(0,.519f,3.51f),54);
        Shot("pedestal",XForStudio388(0,1.366f,4.794f),XForStudio388(0,.147f,4.415f),70);
        Shot("overhead",XForStudio388(0,.585f,4.563f),XForStudio388(0,1.762f,4.463f),77);
        Shot("console",XForStudio388(-.29f,.621f,4.532f),XForStudio388(-.227f,.22f,4.00f),49);
        Debug.Log($"RVTEST A380 flight deck {jet.switches.Count} inputs, {jet.SurfaceCount388} atlas surfaces");

        TestKeys388(jet,false);
        jet.systems388.Select(6);jet.systems388.Select(7);
        for(int n=0;n<55;n++)jet.Pose(0,0,0,.6f,0,0,1,.76f,wings,.02f);
        Shot("keyboard",XForStudio388(-.765f,1.106f,4.589f),XForStudio388(-.88f,.477f,3.784f),54);
        Shot("seat",XForStudio388(-.348f,1.11f,3.768f),XForStudio388(-.82f,.327f,4.76f),58);
        TestKeys388(jet,true);
        jet.systems388.Select(6);jet.systems388.Select(7);
        jet.Pose(0,0,0,.6f,0,0,1,.76f,wings,1);
        TestInteriors388(jet);
        foreach(var lamp in UnityEngine.Object.FindObjectsOfType<Light>())if(lamp.type==LightType.Directional)lamp.intensity*=.028f;
        cam.backgroundColor=new Color(.012f,.019f,.042f);
        RenderSettings.ambientSkyColor=new Color(.067f,.103f,.163f);
        RenderSettings.ambientEquatorColor=new Color(.055f,.061f,.102f);
        RenderSettings.ambientGroundColor=new Color(.042f,.038f,.052f);
        jet.ConfigureView(true);
        jet.Refresh388();
        jet.DrawInstruments(82,1436,5,.9f,-2,213,95,2350,218,true,.76f,121600);
        Shot("night",XForStudio388(-.367f,1.154f,5.230f),XForStudio388(-.165f,.569f,3.583f),66);
        Shot("night-overhead",XForStudio388(0,.585f,4.563f),XForStudio388(0,1.762f,4.463f),77);
        jet.ConfigureView(false);
        jet.Release();UnityEngine.Object.DestroyImmediate(parent);
    }
}
