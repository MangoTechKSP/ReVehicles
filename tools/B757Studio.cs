using System.Linq;
using UnityEngine;

public static partial class Studio
{
    public static void Study757()
    {
        UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene);
        var ground=SetupScene();
        ground.transform.position=Vector3.up*(Boeing757.Ground-.015f);
        prefix="757-200-";
        var parent=new GameObject("757-200 assembly check");
        var jet=new Jet(parent.transform,Airliner.B752);
        jet.Pose(0,0,0,0,0,0,1,0,new JetModel.WingResponse(),.02f);
        var meshes=jet.root.GetComponentsInChildren<MeshFilter>();
        Bounds extent=meshes.First().GetComponent<MeshRenderer>().bounds;
        foreach(var mesh in meshes)extent.Encapsulate(mesh.GetComponent<MeshRenderer>().bounds);
        Debug.Log("RVTEST 757 exterior envelope "+extent.size.ToString("F4")+", "+meshes.Length+" meshes");
        if(Mathf.Abs(extent.size.x-Boeing757.Span)>.11f||Mathf.Abs(extent.size.z-Boeing757.Length)>.15f)
            throw new System.Exception("757 planform envelope "+extent.size);
        if(meshes.Count(m=>m.name.StartsWith("PW2037 fan rotor "))!=2)
            throw new System.Exception("757 engine rotor count");
        var moving=jet.root.GetComponentsInChildren<Transform>();
        var slats=moving.Where(t=>t.name.StartsWith("757 slat ")).ToArray();
        var spoilers=moving.Where(t=>t.name.StartsWith("757 spoiler ")).ToArray();
        var flaps=moving.Where(t=>t.name.StartsWith("757 flap ")&&
            !t.name.StartsWith("757 flap vane ")&&!t.name.StartsWith("757 flap track ")).ToArray();
        if(slats.Length!=10||spoilers.Length!=12||flaps.Length!=8)
            throw new System.Exception("757 high lift panel count");
        var seal=slats.Select(t=>t.localPosition).ToArray();
        var stowed=flaps.Select(t=>t.localPosition).ToArray();
        jet.Pose(0,0,0,1f/6,0,0,1,0,new JetModel.WingResponse(),0);
        if(slats.Zip(seal,(t,p)=>Vector3.Distance(t.localPosition,p)).Any(d=>d<.04f)||
            flaps.Where((t,i)=>t.localPosition!=stowed[i]).Any())
            throw new System.Exception("757 detent 1 slats and flap stow");
        seal=slats.Select(t=>t.localPosition).ToArray();
        jet.Pose(0,0,0,4f/6,1,0,1,0,new JetModel.WingResponse(),0);
        if(slats.Where((t,i)=>t.localPosition!=seal[i]).Any()||
            spoilers.Count(t=>Quaternion.Angle(t.localRotation,Quaternion.identity)>.1f)!=10)
            throw new System.Exception("757 intermediate slats or airborne spoiler count");
        jet.Ground757=true;
        jet.Pose(0,0,0,5f/6,1,0,1,0,new JetModel.WingResponse(),0);
        if(slats.Zip(seal,(t,p)=>Vector3.Distance(t.localPosition,p)).Any(d=>d<.04f)||
            spoilers.Any(t=>Quaternion.Angle(t.localRotation,Quaternion.identity)<50f))
            throw new System.Exception("757 fully extended slats or ground spoiler count");
        jet.Ground757=false;
        jet.Pose(0,0,0,0,0,0,1,0,new JetModel.WingResponse(),0);
        var trucks=jet.root.GetComponentsInChildren<Transform>().Where(t=>t.name.StartsWith("757 bogie ")).ToArray();
        if(trucks.Length!=3)throw new System.Exception("757 three gear positions");
        var originalHeight=trucks.Select(t=>t.localToWorldMatrix.MultiplyPoint3x4(Vector3.zero).y).ToArray();
        Shot("apron",new Vector3(-36,6.5f,53),new Vector3(-1,.1f,1),36);
        Shot("profile",new Vector3(-77,1.4f,0),new Vector3(0,1.4f,0),42);
        Shot("radome",new Vector3(-6.33f,.48f,29.25f),new Vector3(0,.50f,21),55);
        Shot("pylon",new Vector3(-11,-.57f,15),new Vector3(-6.14f,-1.48f,5.43f),51);
        Shot("main-gear",new Vector3(-6.8f,-3.02f,-3.85f),new Vector3(-3.45f,-3.38f,-.52f),58);
        jet.Colliders757();
        if(jet.root.GetComponentsInChildren<Collider>().Length!=20)
            throw new System.Exception("757 broad collision hull count");
        jet.Range(70,false);
        var far=jet.root.Find("Distant shell");
        if(!far||!far.gameObject.activeSelf||far.GetComponentsInChildren<MeshFilter>().Sum(m=>m.sharedMesh.vertexCount)>6000)
            throw new System.Exception("757 distant mesh");
        int farVertices=far.GetComponentsInChildren<MeshFilter>().Sum(m=>m.sharedMesh.vertexCount);
        jet.Range(180,false);
        if(!far.gameObject.activeSelf)throw new System.Exception("757 distance hysteresis");
        jet.Range(220,false);
        if(far.gameObject.activeSelf)throw new System.Exception("757 close rendering");
        Debug.Log("RVTEST 757 exterior vertices "+meshes.Sum(m=>m.sharedMesh.vertexCount)+", distant vertices "+farVertices);
        for(int i=0;i<Jet.Schemes.Length;i++)jet.Repaint(i);
        jet.Repaint(0);
        Shot("aft",new Vector3(-22,4.79f,-36),new Vector3(0,1.02f,-11),53);
        for(int i=0;i<=60;i++){
            float travel=i/60f;
            jet.Pose(.13f,-.17f,.14f,travel,.27f,0,travel,.55f,new JetModel.WingResponse(),.02f);
            for(int j=0;j<3;j++)
                if(float.IsNaN(trucks[j].position.y)||i==0&&trucks[j].position.y-originalHeight[j]<1.6f)
                    throw new System.Exception("757 landing gear sweep "+i+" "+j);
        }
        jet.Pose(0,0,0,1,0,0,1,0,new JetModel.WingResponse{left=.94f,right=1.28f},.02f);
        var tips=jet.root.GetComponentsInChildren<Transform>().Where(t=>t.name.StartsWith("757 blended winglet ")).ToArray();
        var deflection=tips.Select(t=>t.position.y).ToArray();
        jet.Pose(0,0,0,1,0,0,1,0,new JetModel.WingResponse(),.02f);
        if(tips.Length!=2||deflection.Zip(tips,(old,t)=>old-t.position.y).Any(bend=>bend<.77f))
            throw new System.Exception("757 independent wing bending");
        jet.Pose(0,0,0,1,0,0,1,0,new JetModel.WingResponse{left=.94f,right=1.28f},.02f);
        Shot("high-lift",new Vector3(-23,4.5f,-16),new Vector3(-6.2f,-.30f,-2.1f),58);
        for(int j=0;j<8;j++)jet.EntryPose757(j,1);
        if(!jet.EntryOpen757)throw new System.Exception("757 main deck exits");
        Shot("boarding",new Vector3(-15,1.12f,24.4f),new Vector3(-.53f,-.03f,13.21f),62);
        for(int j=0;j<8;j++)jet.EntryPose757(j,0);
        if(jet.EntryOpen757)throw new System.Exception("757 relatch");
        Debug.Log("RVTEST 757 eight exit leaves, 61 gear and Fowler poses");
        Night757(jet,new Vector3(-36,6.5f,53),new Vector3(-1,.1f,1),36);
        jet.EnsureCabin();
        jet.ShowCabin(true);
        jet.ConfigureView(false);
        jet.N1757[0]=.49f;jet.N1757[1]=.53f;
        jet.FuelFlow757[0]=1046;jet.FuelFlow757[1]=1232;
        jet.equivalentKnots=238;
        jet.PanelState(1,1,0,0,true,true,true,"",false);
        jet.DrawInstruments(132,7600,3,3.5f,-7,276,248,7620,276,true,.51f,121500);
        Shot("deck",new Vector3(-.535f,.87f,Boeing757Seats.PilotZ-.11f),new Vector3(-.20f,.435f,21.80f),91);
        Shot("deck-overhead",new Vector3(.467f,.57f,20.15f),new Vector3(0,1.223f,21.42f),79);
        Shot("cabin",new Vector3(0,1.04f,Boeing757.Z(6.1f)),new Vector3(0,.8f,Boeing757.Z(11.2f)),83);
        Shot("economy",new Vector3(0,.93f,Boeing757.Z(20.89f)),new Vector3(0,.54f,Boeing757.Z(29.05f)),73);
        Shot("galley",new Vector3(0,.9f,Boeing757.Z(38.25f)),new Vector3(1.17f,.54f,Boeing757.Z(39.11f)),76);
        CheckPassage(jet);
        var labels=new System.Collections.Generic.HashSet<string>();
        for(int i=2;i<Boeing757Seats.Capacity;i++){
            if(!labels.Add(JetModel.SeatLabel(Airliner.B752,i))||
                !Boeing757Seats.Seat(i,out float x,out float z)||!jet.DisplayAxis(i,out var panel,out var normal))
                throw new System.Exception("757 passenger seat or display "+i);
            var eye=new Vector3(x,.65f,z+.13f);
            if(!jet.PassengerTouch(i,new Ray(eye,(panel-eye).normalized),1.45f,out _)||
                jet.PassengerTouch(i,new Ray(panel-normal*.2f,normal),1.45f,out _))
                throw new System.Exception("757 display pick "+i);
            if(i!=35)continue;
            jet.CyclePassengerDisplay(i);
            jet.RefreshPassengerDisplay(i,132,7600,276,1);
            Shot("screen",eye,panel,58);
            jet.ClearPassengerDisplay();
        }
        if(jet.JumboBinCount!=50)throw new System.Exception("757 bin count "+jet.JumboBinCount);
        for(int i=0;i<jet.JumboBinCount;i++){
            if(!jet.JumboBinProbe(i,out var probe)||!jet.JumboFindBin(probe,1.7f,out int pick,out _)||pick!=i)
                throw new System.Exception("757 closed locker pick "+i);
            jet.JumboToggleBin(i);
        }
        jet.JumboStepBins(2);
        for(int i=0;i<jet.JumboBinCount;i++){
            if(jet.JumboBinTravel(i)!=1||!jet.JumboBinProbe(i,out var probe)||
                !jet.JumboFindBin(probe,1.7f,out int pick,out _)||pick!=i)
                throw new System.Exception("757 open locker pick "+i);
            if(i==6)Shot("bins",probe.origin,probe.GetPoint(.85f),80);
            jet.JumboToggleBin(i);
        }
        jet.JumboStepBins(2);
        for(int i=0;i<jet.JumboBinCount;i++)
            if(jet.JumboBinTravel(i)!=0)throw new System.Exception("757 locker relatch "+i);
        for(int i=0;i<8;i++)jet.EntryPose757(i,1);
        jet.EvacRestore(255);
        for(int i=0;i<8;i++){
            var slide=jet.root.Find("Evacuation slide "+i);
            float groundY=slide.GetComponent<MeshFilter>().sharedMesh.bounds.min.y;
            if(jet.EvacTravel(i)!=1||Mathf.Abs(groundY-Boeing757.Ground)>.23f)
                throw new System.Exception("757 slide deployment "+i+" "+groundY);
        }
        Shot("slides",new Vector3(-26,29,25),new Vector3(.2f,-1,1.6f),59);
        jet.EvacPose(0,0);
        if(jet.EvacMovingOrDeployed)throw new System.Exception("757 slide repack");
        jet.ConfigureView(false);
        int cabinVertices=jet.root.Find("Cabin").GetComponentsInChildren<MeshFilter>().Sum(m=>m.sharedMesh.vertexCount);
        Debug.Log("RVTEST 757 interior vertices "+cabinVertices);
        Debug.Log("RVTEST 757 "+labels.Count+" passenger positions and displays, "+jet.JumboBinCount+" bins and eight slides");
        jet.Release();
        Object.DestroyImmediate(parent);
    }
    static void Night757(Jet jet,Vector3 eye,Vector3 aim,float fov)
    {
        var sun=Object.FindObjectsOfType<Light>().Where(l=>l.type==LightType.Directional).ToArray();
        var sky=RenderSettings.ambientSkyColor;
        var equator=RenderSettings.ambientEquatorColor;
        var soil=RenderSettings.ambientGroundColor;
        var back=cam.backgroundColor;
        var powers=sun.Select(l=>l.intensity).ToArray();
        for(int i=0;i<sun.Length;i++)sun[i].intensity*=.15f;
        RenderSettings.ambientSkyColor=sky*.19f;
        RenderSettings.ambientEquatorColor=equator*.17f;
        RenderSettings.ambientGroundColor=soil*.14f;
        cam.backgroundColor=new Color(.03f,.045f,.072f);
        jet.ExtendedLights(true,true,true,true,1);jet.SetLights(true,true,true,true,1);
        jet.Pose(0,0,0,0,0,0,1,0,new JetModel.WingResponse(),.54f);
        Shot("night",eye,aim,fov);
        jet.ExtendedLights(false,false,false,false,1);jet.SetLights(false,false,false,false,1);
        jet.Pose(0,0,0,0,0,0,1,0,new JetModel.WingResponse(),0);
        cam.backgroundColor=back;
        RenderSettings.ambientSkyColor=sky;RenderSettings.ambientEquatorColor=equator;RenderSettings.ambientGroundColor=soil;
        for(int i=0;i<sun.Length;i++)sun[i].intensity=powers[i];
    }

}
