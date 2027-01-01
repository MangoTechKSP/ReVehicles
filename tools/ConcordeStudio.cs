using System;
using System.Linq;
using UnityEngine;

public static partial class Studio
{
    static void CheckPassengerServices(Jet j)
    {
        var a=j.cabinC;
        void Click(int id,Vector3 from,Vector3 target){
            var ray=new Ray(from,target-from);
            if(!j.PickRoomC(ray,1.6f,out int k,out float hit,out var text)||k!=id||hit<=0||!a.Toggle(k))
                throw new Exception("Service "+id+" picked "+k+" "+text);
            a.Tick(1,true,from.x,from.z);j.UpdateRoomPoseC();
        }
        float z=ConcordeSystems.CabinAccess.LavZ,y=ConcordeSystems.Floor(z);
        for(int i=0;i<2;i++){
            int s=i==0?-1:1;
            Vector3 At(float x,float h,float u)=>new Vector3(s*x,y+h,z+u);
            var inRoom=At(.685f,1.34f,0);
            Click(i,At(0,1.35f,0),At(.4f,1.1f,.06f));
            if(i==0)Shot("washroom",At(-.203f,1.336f,.117f),At(1.25f,.79f,-.02f),81);
            Click(i,inRoom,At(.399f,1.11f,.42f));
            if(a.Occupant!=i||a.Leaves[i]!=0)throw new Exception("Occupied indicator");
            Click(i+2,inRoom,At(1.038f,.51f,-.24f));
            Click(i+4,inRoom,At(.982f,1.071f,.387f));
            if(a.Lid[i]<1||a.Water[i]<=0)throw new Exception("Lavatory fittings");
            if(i==0)Shot("basin",At(.623f,1.315f,-.265f),At(.977f,1.09f,.372f),66);
            Click(i+2,inRoom,At(1.038f,.66f,-.43f));
            Click(i,inRoom,At(.4f,1.12f,.06f));
            Click(i,At(0,1.35f,0),At(.399f,1.11f,.42f));
            a.Tick(4,false,0,0);j.UpdateRoomPoseC();
            if(a.Water[i]>0||a.Occupant>=0||a.Lid[i]>0||a.Leaves[i]>0)
                throw new Exception("Room reset");
        }
        float galley=ConcordeSystems.Z(14.78f);
        var observer=new Vector3(.023f,.761f,galley-.12f);
        Click(6,observer,new Vector3(.61f,.113f,galley));
        Click(7,observer,new Vector3(.508f,.05f,galley));
        if(a.Paper<1)throw new Exception("Folded souvenir");
        Shot("menu",observer,new Vector3(.482f,.115f,galley),43);
        Click(6,observer,new Vector3(.31f,.025f,galley));
        a.Tick(1,false,0,0);
        if(a.Paper>0||a.Drawer>0)throw new Exception("Cart return");
        Debug.Log("RVTEST Concorde both lavatories, occupied indication, sinks, lids, galley");
    }
    public static void StudyConcorde()
    {
        UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene);
        var ramp=SetupScene();
        ramp.transform.position=Vector3.up*(ConcordeSystems.Ground-.016f);
        prefix="Concorde-";
        var host=new GameObject("Concorde assembly");
        var jet=new Jet(host.transform,Airliner.Concorde);
        var wings=JetModel.WingResponse.Parked(Airliner.Concorde);
        jet.Pose(0,0,0,0,0,0,1,0,wings,0);
        float restY=jet.WingtipC(1).y;
        if(wings.left>-.24f||wings.right>-.24f)throw new Exception("Concorde at-rest wing droop");
        var loaded=wings;
        for(int i=0;i<250;i++)loaded.Step(1510,0,.02f,Airliner.Concorde);
        jet.Pose(0,0,0,0,0,0,1,0,loaded,0);
        if(loaded.left<.29f||jet.WingtipC(1).y-restY<.515f||Mathf.Abs(jet.WingtipC(1).y-jet.WingtipC(-1).y)>.001f)
            throw new Exception("Concorde load-dependent wing tip rise");
        jet.Pose(0,0,0,0,0,0,1,0,wings,0);
        var meshes=jet.root.GetComponentsInChildren<MeshFilter>();
        var extent=meshes[0].GetComponent<MeshRenderer>().bounds;
        foreach(var m in meshes)extent.Encapsulate(m.GetComponent<MeshRenderer>().bounds);
        Debug.Log("RVTEST Concorde dimensions "+extent.size.ToString("F4")+" exterior "+meshes.Sum(m=>m.sharedMesh.vertexCount));
        if(Mathf.Abs(extent.size.x-ConcordeSystems.Span)>.21f||Mathf.Abs(extent.size.z-ConcordeSystems.Length)>.20f||
           Mathf.Abs(extent.size.y-ConcordeSystems.Height)>.27f)throw new Exception("Concorde dimensions");
        jet.CollidersC();
        var assembly=jet.root.GetComponentsInChildren<Transform>(true);
        var elevons=assembly.Where(t=>t.name.StartsWith("Concorde elevon ")).ToArray();
        var buckets=assembly.Where(t=>t.name.StartsWith("Olympus TRA28 bucket ")).ToArray();
        if(elevons.Length!=12||buckets.Length!=8||assembly.Count(t=>t.name.StartsWith("Olympus intake ramp "))!=8||
            assembly.Count(t=>t.name=="Concorde upper rudder"||t.name=="Concorde lower rudder")!=2)
            throw new Exception("Concorde control surface or Olympus inventory");
        jet.Pose(.35f,.24f,0,0,0,0,1,0,wings,0);
        for(int i=0;i<elevons.Length;i+=2)
            if(Quaternion.Angle(elevons[i].localRotation,elevons[i+1].localRotation)>.05f)
                throw new Exception("Concorde coupled elevon pair");
        jet.Pose(0,0,0,0,0,0,1,0,wings,0);
        foreach(var e in elevons)
            foreach(var v in e.GetComponent<MeshFilter>().sharedMesh.vertices){
                float x=Mathf.Abs(e.TransformPoint(v).x);
                if(x>3.95f&&x<7.07f)throw new Exception("Elevon spans a nacelle");
            }
        // Ground jet-pump gap, supersonic divergence and full reverse stop.
        if(assembly.Count(t=>t.name.StartsWith("Olympus primary nozzle "))!=4||
            assembly.Count(t=>t.name=="Olympus pair collision")!=2)
            throw new Exception("Olympus primary nozzle or contact geometry missing");
        void BucketTest(float mach,float reverse,float expected){
            jet.MachC=mach;jet.ReverseC=reverse;
            jet.Pose(0,0,0,0,0,0,1,.12f,wings,.024f);
            for(int k=0;k<8;k++){
                var b=buckets[k];
                float sign=b.name.EndsWith(" 0")?1:-1;
                if(Quaternion.Angle(b.localRotation,Quaternion.Euler(-sign*expected,0,0))>.07f)
                    throw new Exception("Secondary nozzle schedule "+b.name);
                var vertices=b.GetComponent<MeshFilter>().sharedMesh.vertices;
                foreach(var vertex in vertices){
                    var wp=b.TransformPoint(vertex);
                    if(ConcordeSystems.Station(wp.z)>48.10f)
                        throw new Exception("Bucket beyond wing trailing edge");
                }
                var lip=b.TransformPoint(vertices[17*57+28]);
                float height=sign*(lip.y-b.position.y);
                if(reverse==1?Mathf.Abs(height)>.003f:height<.25f)
                    throw new Exception("Secondary nozzle opening "+b.name+" "+height);
            }
        }
        BucketTest(0,0,21);
        ramp.SetActive(false);cam.orthographic=true;cam.orthographicSize=8.91f;
        Shot("alignment",new Vector3(0,-34,-10.3f),new Vector3(0,-1,-10.302f),45);
        cam.orthographicSize=4.88f;
        Shot("profile",new Vector3(-26,-1.5f,-11.1f),new Vector3(0,-1.5f,-11.1f),44);
        cam.orthographic=false;ramp.SetActive(true);
        Shot("exhaust",new Vector3(-5.78f,-2.12f,-20.13f),new Vector3(-5.51f,-1.806f,-15.50f),35);
        Shot("buckets",new Vector3(-8.93f,-2.84f,-19.06f),new Vector3(-5.68f,-1.85f,-15.76f),32);
        Shot("intakes",new Vector3(-6.16f,-2.57f,.39f),new Vector3(-5.51f,-1.82f,-6.23f),35);
        Shot("nacelles",new Vector3(-12.34f,-7.56f,-7.51f),new Vector3(-4.43f,-1.83f,-11.61f),69);
        BucketTest(1.1f,0,0);
        Shot("divergent",new Vector3(-7.75f,-2.44f,-20.69f),new Vector3(-5.44f,-1.83f,-15.97f),33);
        BucketTest(0,1,37.5f);
        Shot("reverse",new Vector3(-5.78f,-2.12f,-20.13f),new Vector3(-5.51f,-1.806f,-15.50f),35);
        BucketTest(0,0,21);
        Debug.Log("RVTEST four primary nozzles, eight bucket angles and reverse lip closure");
        Shot("apron",new Vector3(-49,10.5f,66),new Vector3(0,.62f,1.2f),32);
        Shot("plan",new Vector3(-6,78,7.2f),new Vector3(0,-.33f,0),48);
        Shot("ground-wing",new Vector3(0,-2.01f,45),new Vector3(0,-1.06f,-4.4f),36);
        jet.Pose(0,0,0,0,0,0,0,0,loaded,0);
        Shot("loaded-wing",new Vector3(0,-2.01f,45),new Vector3(0,-1.06f,-4.4f),36);
        jet.Pose(0,0,0,0,0,0,1,0,wings,0);
        Shot("visor-up",new Vector3(-5.85f,.94f,39.08f),new Vector3(0,.35f,25.75f),47);
        jet.NoseC=5;jet.VisorC=1;
        jet.Pose(0,0,0,0,0,0,1,0,wings,.02f);
        Shot("taxi",new Vector3(-13.44f,-.96f,30.55f),new Vector3(0,-.98f,24.13f),62);
        // Check that forces and meshes use the same nose truck pivot.
        var truck=assembly.Single(t=>t.name=="Concorde bogie and steering 0");
        var wheels=assembly.Single(t=>t.name=="Concorde wheel pair 0 0");
        Vector3 axle=wheels.position;
        var aim=new Vector3(0,-4.57f,ConcordeSystems.NoseZ);
        var eye=aim+new Vector3(-.74f,.06f,2.93f);
        foreach(int angle in new[]{-60,-30,-10,0,10,30,60,0}){
            jet.ContactC(0,0,0,angle,0);
            jet.Pose(0,0,0,0,0,0,1,0,wings,.02f);
            var axis=Quaternion.AngleAxis(angle,Vector3.up)*Vector3.right;
            if((truck.right-axis).sqrMagnitude>.00001f||(wheels.right-axis).sqrMagnitude>.00001f||
                (wheels.position-axle).sqrMagnitude>.000001f)throw new Exception("Concorde handwheel angle "+angle);
            if(angle==10||angle==60)Shot("steer-"+angle,eye,aim,42);
            if(angle==60)Shot("turn",new Vector3(-8.9f,-3.8f,30.5f),new Vector3(0,-2.2f,21.65f),43);
        }
        Debug.Log("RVTEST steering mesh pivot and axle angles");
        var link=assembly.Single(t=>t.name=="Concorde torque link 1");
        var lowLink=assembly.Single(t=>t.name=="Concorde torque link 0");
        var head=assembly.Single(t=>t.name=="Concorde trunnion 0");
        Vector3 cap=link.TransformPoint(0,Jet.LinkC,0);
        for(int i=0;i<=19;i++){
            float stroke=-.24f+i*.025f;
            jet.ContactC(0,0,stroke,0,0);
            jet.Pose(0,0,0,0,0,0,1,0,wings,0);
            if((link.TransformPoint(0,Jet.LinkC,0)-cap).magnitude>.0002f||
                (lowLink.TransformPoint(0,Jet.LinkC,0)-link.position).magnitude>.0002f)
                throw new Exception("Steering link pin at stroke "+stroke);
        }
        var doors=assembly.Where(t=>t.name.StartsWith("Concorde gear door 0 ")||
            t.name.StartsWith("Concorde aft nose door ")).ToArray();
        if(doors.Length!=4)throw new Exception("Concorde nose doors");
        var leaves=doors.Select(t=>t.GetComponent<MeshFilter>().sharedMesh.vertices).ToArray();
        // A single box bridges the curved underside and reports collisions
        // in empty space. Bound each triangle on the moving door instead.
        Bounds[] Envelopes(Transform panel){
            var mesh=panel.GetComponent<MeshFilter>().sharedMesh;
            var points=mesh.vertices;
            var triangles=mesh.triangles;
            var boxes=new Bounds[triangles.Length/3];
            for(int i=0;i<boxes.Length;i++){
                var b=new Bounds(points[triangles[i*3]],Vector3.zero);
                b.Encapsulate(points[triangles[i*3+1]]);
                b.Encapsulate(points[triangles[i*3+2]]);
                boxes[i]=b;
            }
            return boxes;
        }
        var detail=doors.Select(Envelopes).ToArray();
        var moving=head.GetComponentsInChildren<MeshFilter>(true);
        var surfaces=moving.Select(t=>t.sharedMesh.vertices).ToArray();
        float gap=.0025f,ceiling=100,lateral=100,ends=100;
        string closest="";
        jet.ContactC(0,0,-.24f,0,0);
        for(int i=0;i<=100;i++){
            float t=i*.01f;
            jet.Pose(0,0,0,0,0,0,t,0,wings,0);
            var inverse=doors.Select(x=>x.worldToLocalMatrix).ToArray();
            var opening=new Bounds[4];
            for(int j=0;j<4;j++){
                var m=doors[j].localToWorldMatrix;
                var b=new Bounds(m.MultiplyPoint3x4(leaves[j][0]),Vector3.zero);
                foreach(var v in leaves[j])b.Encapsulate(m.MultiplyPoint3x4(v));
                opening[j]=b;
            }
            for(int k=0;k<moving.Length;k++){
                var m=moving[k].transform.localToWorldMatrix;
                foreach(var v in surfaces[k]){
                    var point=m.MultiplyPoint3x4(v);
                    if(i==0){
                        ceiling=Mathf.Min(ceiling,-.661f-point.y);
                        lateral=Mathf.Min(lateral,.5175f-Mathf.Abs(point.x));
                        float d=ConcordeSystems.Station(point.z);
                        ends=Mathf.Min(ends,Mathf.Min(d-Jet.BayFrontC,Jet.BayAftC-d));
                    }
                    for(int j=0;j<4;j++){
                        float square=opening[j].SqrDistance(point);
                        if(square>=gap)continue;
                        var local=inverse[j].MultiplyPoint3x4(point);
                        foreach(var box in detail[j]){
                            square=box.SqrDistance(local);
                            if(square>=gap)continue;
                            gap=square;
                            closest=moving[k].name+" near "+doors[j].name+" t "+t+" at "+point.ToString("F3");
                        }
                    }
                }
            }
            if(i==16||i==50){
                ramp.SetActive(false);
                Shot("stow-"+i,new Vector3(-4.5f,-5.33f,23.15f),new Vector3(0,-2.35f,21.15f),47);
                ramp.SetActive(true);
            }
        }
        Debug.Log($"RVTEST bay gap {Mathf.Sqrt(gap):F4} roof {ceiling:F4} side {lateral:F4} ends {ends:F4} closest {closest}");
        if(gap<.000004f||ceiling<0||lateral<0||ends<0)throw new Exception("Nose bay clearance "+closest);
        jet.ContactC(0,0,0,0,0);
        jet.Pose(0,0,0,0,0,0,1,0,wings,0);

        jet.NoseC=12.5f;
        jet.Pose(.25f,.46f,.08f,0,0,0,1,0,new JetModel.WingResponse{left=.51f,right=.33f},.02f);
        Shot("approach",new Vector3(-44,5.7f,68),new Vector3(0,.99f,2.08f),35);
        Shot("olympus",new Vector3(-9.31f,-2.88f,1.91f),new Vector3(-5.51f,-1.82f,-6.19f),54);
        jet.MachC=1.3f;jet.ReheatC=15;
        for(int i=0;i<4;i++)jet.jumboN1[i]=.94f;
        jet.Pose(0,0,0,0,0,0,0,.94f,wings,.024f);
        if(!assembly.Where(t=>t.name.StartsWith("Olympus reheat plume ")).All(t=>t.gameObject.activeSelf))
            throw new Exception("Concorde reheat visual synchronization");
        Shot("reheat",new Vector3(-13.71f,-2.11f,-24.36f),new Vector3(-5.51f,-1.61f,-16.26f),68);
        jet.MachC=0;jet.ReheatC=0;
        jet.Pose(0,0,0,0,0,0,1,.12f,wings,.024f);
        Shot("main-gear",new Vector3(-9.1f,-3.42f,3.61f),new Vector3(-3.78f,-3.08f,.71f),53);
        jet.EnsureCabin();jet.ShowCabin(true);
        jet.MachC=.79f;jet.jumboFuelKg=52145;
        var systems=new ConcordeServices();
        for(int i=0;i<60;i++)systems.Step(.1f,true,false,0,101.325f,0,0,.80f,.78f,.81f,.78f);
        jet.ServicesC=systems;
        jet.DrawInstruments(103,5970,9.4f,7.1f,4.2f,246,128,7315,248,true,.80f,121725);
        int serviceCount=jet.switches.Count(s=>s.action==Jet.Command.ConcordeService);
        int afcsCount=jet.switches.Count(s=>s.action==Jet.Command.ConcordeAfcs);
        if(serviceCount!=29||afcsCount!=19)throw new Exception("Concorde interactive system controls "+serviceCount+" and "+afcsCount);
        if(jet.switches.Where(s=>s.action==Jet.Command.ConcordeService).Select(s=>s.channel).Distinct().Count()!=serviceCount)
            throw new Exception("Concorde duplicated system channel");
        var instruments=jet.readoutsC.Select(readout=>readout.text).ToArray();
        if(!new[]{"0.79","19587","248","249","52145","121.725"}.All(instruments.Contains))
            throw new Exception("Concorde cockpit readouts do not match supplied flight state");
        var flood=jet.root.GetComponentsInChildren<Light>(true).Where(light=>light.name=="Concorde instrument panel flood").ToArray();
        if(flood.Length!=2||!jet.switches.Any(s=>s.action==Jet.Command.ConcordeInstrumentDim)||
            !jet.switches.Any(s=>s.action==Jet.Command.ConcordeFlood))
            throw new Exception("Concorde cockpit lighting controls");
        jet.CabinLighting(false);
        jet.ConcordeLighting(.62f,true);
        if(flood.Any(light=>!light.enabled))throw new Exception("Concorde cabin lighting switches off flight deck flood");
        jet.CabinLighting(true);
        jet.ConcordeLighting(.67f,false);
        if(flood.Any(light=>light.enabled))throw new Exception("Concorde flight deck flood does not turn off");
        for(int i=0;i<6;i++){
            var sill=jet.EntrySill(i);
            float height=ConcordeSystems.DoorHeight(i);
            int side=ConcordeSystems.Side(i);
            var point=new Vector3(0,sill.y+height*.51f,sill.z);
            if(!jet.PickConcordeEntry(new Ray(point,Vector3.right*side),2,out int chosen,out _)||chosen!=i)
                throw new Exception("Concorde passenger door click "+i);
        }
        Debug.Log("RVTEST Concorde flight deck indications, independent lighting and six cabin door picks");
        var stand=new Vector3(0,ConcordeSystems.Floor(ConcordeSystems.Pilot)+1.49f,ConcordeSystems.Z(10.19f));
        Shot("deck",stand,new Vector3(0,.385f,ConcordeSystems.Pilot+.82f),82);
        var pilot=new Vector3(-.674f,.633f,ConcordeSystems.Pilot-.061f);
        var glance=new Vector3(-.41f,.440f,ConcordeSystems.Pilot+.981f);
        Shot("pilot",pilot,glance,76);
        Shot("first-officer",new Vector3(.674f,.633f,ConcordeSystems.Pilot-.061f),
            new Vector3(.425f,.421f,ConcordeSystems.Pilot+.974f),76);
        var suns=UnityEngine.Object.FindObjectsOfType<Light>().Where(light=>light.type==LightType.Directional).ToArray();
        var sky=RenderSettings.ambientSkyColor;var ambient=RenderSettings.ambientEquatorColor;
        var ground=RenderSettings.ambientGroundColor;var horizon=cam.backgroundColor;
        foreach(var sun in suns)sun.enabled=false;
        RenderSettings.ambientSkyColor=new Color(.092f,.105f,.127f);
        RenderSettings.ambientEquatorColor=new Color(.066f,.070f,.081f);
        RenderSettings.ambientGroundColor=new Color(.031f,.034f,.042f);
        cam.backgroundColor=new Color(.043f,.065f,.109f);
        Shot("pilot-night",pilot,glance,76);
        jet.ConcordeLighting(.67f,true);
        Shot("pilot-flood",pilot,glance,76);
        jet.ConcordeLighting(.67f,false);
        foreach(var sun in suns)sun.enabled=true;
        RenderSettings.ambientSkyColor=sky;RenderSettings.ambientEquatorColor=ambient;
        RenderSettings.ambientGroundColor=ground;cam.backgroundColor=horizon;
        Shot("engineer",new Vector3(.24f,.637f,ConcordeSystems.Engineer+.37f),
            new Vector3(1.01f,.647f,ConcordeSystems.Engineer-.064f),78);
        Shot("cabin",new Vector3(0,.705f,ConcordeSystems.Z(21.44f)),new Vector3(.052f,.650f,ConcordeSystems.Z(17.42f)),73);
        if(jet.JumboBinCount!=46||jet.TrayCount!=100)throw new Exception("Concorde stowage inventory");
        bool checkedTable=false;
        for(int i=ConcordeSystems.FlightCrew;i<ConcordeSystems.Capacity;i++){
            ConcordeSystems.Seat(i,out float x,out float z);
            float y=ConcordeSystems.Floor(z);
            var center=new Vector3(x,y+.65f,z-.281f);
            if(!jet.FindTray(new Ray(center-Vector3.forward*.51f,Vector3.forward),.90f,out var selected,out _)||selected!=i)
                throw new Exception("Concorde folding table click "+i);
            if(!checkedTable){
                jet.ToggleTray(i);jet.StepTrays(.65f);
                if(jet.TrayPosition(i)!=1)throw new Exception("Concorde folding table deployment");
                jet.ToggleTray(i);jet.StepTrays(.65f);
                if(jet.TrayPosition(i)!=0)throw new Exception("Concorde folding table stow");
                checkedTable=true;
            }
        }
        CheckPassage(jet);
        CheckPassengerServices(jet);
        jet.concordeDoors[0]=1;
        jet.Pose(0,0,0,0,0,0,1,0,wings,0);
        jet.SetMobileStairsC(true,false);
        float z1=ConcordeSystems.CabinAccess.DoorZ;
        if(!jet.cabinC.Stairs)throw new Exception("Concorde stairs missing");
        Shot("steps",new Vector3(-12.4f,-1.7f,28.3f),new Vector3(-4.6f,-2.4f,z1),41);
        Shot("exit",new Vector3(-.594f,.736f,z1),new Vector3(-4,-1.1f,z1),71);
        Shot("landing",new Vector3(-2.14f,.766f,z1),new Vector3(-6.9f,-3.1f,z1),69);
        BoardingTest.RVJet.Check(jet);
        jet.SetMobileStairsC(true,true);
        if(jet.cabinC.Stairs)throw new Exception("Slide stair overlap");
        for(int i=0;i<jet.concordeDoors.Length;i++)jet.concordeDoors[i]=1;
        jet.Pose(0,0,0,0,0,0,1,0,wings,0);
        jet.EvacRestore(63);
        for(int i=0;i<6;i++)
            if(jet.EvacTravel(i)!=1)throw new Exception("Concorde slide "+i);
        Shot("slides",new Vector3(-48,21,57),new Vector3(0,.09f,0),50);
        jet.EvacPose(0,0);
        for(int l=1;l<=3;l++){
            jet.Repaint(l);
            Shot("paint-"+l,new Vector3(-41,8,76),new Vector3(0,.84f,1.5f),34);
        }
        jet.Range(80,false);
        var low=jet.root.Find("Distant shell");
        if(!low||!low.gameObject.activeSelf)throw new Exception("Concorde LOD");
        Debug.Log("RVTEST Concorde 100 seats, 46 bins, six slides, cabin "+
            jet.root.Find("Cabin").GetComponentsInChildren<MeshFilter>(true).Sum(x=>x.sharedMesh.vertexCount)+
            " distant "+low.GetComponentsInChildren<MeshFilter>().Sum(x=>x.sharedMesh.vertexCount));
        jet.Release();UnityEngine.Object.DestroyImmediate(host);
        CheckAirframeBreakup();
        if(Environment.GetEnvironmentVariable("RV_CATALOGUE_MODEL")=="Concorde")ExportEditorModels();
    }

    static void CheckAirframeBreakup()
    {
        var host=new GameObject("Impact test airframe");
        host.transform.position=new Vector3(0,17.5f,0);
        var source=host.AddComponent<Rigidbody>();source.mass=142;
        source.velocity=new Vector3(0,-11,17);source.angularVelocity=Vector3.zero;
        var aircraft=new Jet(host.transform,Airliner.Concorde);
        aircraft.CollidersC();
        Vector3 impact=host.transform.TransformPoint(-6,-1.3f,-2.63f);
        var light=aircraft.BreakApart(impact,Vector3.up,9,142,source);
        var wreck=aircraft.BreakApart(impact,Vector3.up,62,142,source);
        if(!light||!wreck||wreck.bodies.Count<=light.bodies.Count||wreck.bodies.Count>ImpactDamage.Regions+28||
           wreck.bodies.Count(b=>b.name.Contains("Torn skin"))<4)
            throw new Exception("Airframe breakup fragment inventory "+(light?light.bodies.Count:-1)+"/"+(wreck?wreck.bodies.Count:-1));
        WreckEffects.Attach(light,impact,Vector3.up,Vector3.up,Vector3.zero,62,.78f,1.22f,false,true);
        if(light.effects.Count!=2||light.effects.Any(p=>p.name=="Flame"))throw new Exception("Oxygen-free impact particle routing");
        UnityEngine.Object.DestroyImmediate(light.gameObject);
        var sample=wreck.bodies.Select(b=>b.GetComponent<WreckSkin>()).First(panel=>panel);
        var testMesh=sample.GetComponent<MeshFilter>().sharedMesh;
        var initialSkin=testMesh.vertices;
        sample.MarkContact(initialSkin[0],testMesh.normals[0],19f);
        sample.Step(.04f);
        float peak=sample.BendMagnitude;
        for(int i=0;i<100;i++)sample.Step(.04f);
        if(peak<.012f||sample.BendMagnitude>.01f||Vector3.Distance(testMesh.vertices[0],initialSkin[0])<.035f)
            throw new Exception("Detached airframe skin did not bend, settle and retain a dent");
        var dry=aircraft.BreakApart(impact,Vector3.up,9,142,source);
        WreckEffects.Attach(dry,impact,Vector3.up,Vector3.up,Vector3.zero,62,0,1.22f,true,true);
        if(dry.effects.Count!=2||dry.effects.Any(p=>p.name=="Flame"))throw new Exception("Fuel-free impact particle routing");
        UnityEngine.Object.DestroyImmediate(dry.gameObject);
        if(Mathf.Abs(wreck.bodies.Sum(b=>b.mass)-source.mass)>.08f)throw new Exception("Airframe breakup mass budget");
        Vector3 momentum=wreck.bodies.Aggregate(Vector3.zero,(sum,b)=>sum+b.mass*b.velocity);
        if((momentum-source.mass*source.velocity).magnitude>.1f)throw new Exception("Airframe breakup momentum transfer");
        if(wreck.bodies.Any(b=>!b.GetComponent<BoxCollider>()||!b.GetComponent<MeshFilter>().sharedMesh||
            b.GetComponent<MeshFilter>().sharedMesh.vertexCount<15))throw new Exception("Airframe breakup render and contact geometry");
        var body=wreck.bodies.First(b=>b.name.EndsWith("CentreShell"));
        Vector3 before=body.position;
        host.SetActive(false);
        bool automatic=Physics.autoSimulation;
        try{
            Physics.autoSimulation=false;
            Physics.SyncTransforms();
            for(int i=0;i<24;i++){Physics.Simulate(.02f);wreck.ReleaseSeparatedContacts();}
            if(before.y-body.position.y<2.1f||body.position.z-before.z<1.4f)
                throw new Exception("Airframe breakup gravity and inherited velocity");
            var dustPoint=new Vector3(-6,ConcordeSystems.Ground+.18f,6);
            for(int i=0;i<18;i++){Physics.Simulate(.02f);wreck.ReleaseSeparatedContacts();}
            WreckEffects.Attach(wreck,dustPoint,Vector3.up,Vector3.up,new Vector3(4.2f,0,-1),62,.78f,1.22f,true,true);
            if(wreck.effects.Count!=7||wreck.effects.Count(p=>p.name=="Flame"&&p.transform.parent.GetComponent<Rigidbody>())!=2||
               wreck.effects.Sum(p=>p.main.maxParticles)>590)
                throw new Exception("Fueled impact dust, smoke, flame or particle budget");
            foreach(var p in wreck.effects)p.Simulate(0,false,true,false);
            for(int i=0;i<60;i++){
                Physics.Simulate(.02f);wreck.ReleaseSeparatedContacts();
                wreck.KeepPlumesUpright();
                foreach(var panel in wreck.bodies.Select(b=>b.GetComponent<WreckSkin>()))if(panel)panel.Step(.02f);
                foreach(var p in wreck.effects)p.Simulate(.02f,false,false,false);
                if(i==23)Shot("wreckage",new Vector3(-31,9.9f,33),new Vector3(0,3,12),57);
                if(i==53)Shot("impact-fire",new Vector3(-37,7.9f,46),new Vector3(-1,1.9f,24),58);
            }
            if(wreck.effects.Where(p=>p.name=="Dust"||p.name=="Smoke"||p.name=="Flame").Any(p=>p.particleCount==0))throw new Exception("Impact particles failed to emit");
            for(int i=0;i<160;i++){Physics.Simulate(.02f);wreck.ReleaseSeparatedContacts();}
            if(wreck.bodies.Any(b=>b.position.y<ConcordeSystems.Ground-2.5f))
                throw new Exception("Airframe breakup stable runway contact "+string.Join(", ",
                    wreck.bodies.Where(b=>b.position.y<ConcordeSystems.Ground-2.5f).Select(b=>b.name+" at "+b.position)));
            Debug.Log($"RVTEST severe crash {wreck.bodies.Count} contact bodies, {wreck.effects.Count} emitters, "+
                $"{wreck.effects.Sum(p=>p.particleCount)} live particles");
        }finally{
            Physics.autoSimulation=automatic;
            UnityEngine.Object.DestroyImmediate(wreck.gameObject);
            aircraft.Release();UnityEngine.Object.DestroyImmediate(host);
        }
        Debug.Log("RVTEST Airframe breakup conserved mass and linear momentum and collided with runway");
    }
}
