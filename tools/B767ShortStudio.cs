using UnityEngine;
using System.Linq;

public static partial class Studio
{
    public static void Study762()
    {
        UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene);
        var ground=SetupScene();
        ground.transform.position=Vector3.up*(Boeing767.Ground-.014f);
        prefix="767-200ER-";
        var host=new GameObject("767-200ER assembly check");
        var jet=new Jet(host.transform,Airliner.B762);
        var neutral=new JetModel.WingResponse();
        jet.Pose(0,0,0,0,0,0,1,0,neutral,0);
        var meshes=jet.root.GetComponentsInChildren<MeshFilter>();
        var bounds=meshes[0].GetComponent<MeshRenderer>().bounds;
        foreach(var mesh in meshes)bounds.Encapsulate(mesh.GetComponent<MeshRenderer>().bounds);
        if(Mathf.Abs(bounds.size.z-Boeing767Short.Length)>.1f||Mathf.Abs(bounds.size.x-Boeing767Short.Span)>.13f||
            Mathf.Abs(bounds.size.y-Boeing767.Height)>.14f)
            throw new System.Exception("767-200ER envelope "+bounds.size);
        var nodes=jet.root.GetComponentsInChildren<Transform>();
        var nose=nodes.First(n=>n.name=="767 bogie 0");
        var mains=nodes.Where(n=>n.name=="767 bogie -1"||n.name=="767 bogie 1").ToArray();
        if(mains.Length!=2||mains.Any(m=>Mathf.Abs(nose.position.z-m.position.z-19.69f)>.002f))
            throw new System.Exception("767-200ER wheelbase");
        if(nodes.Count(n=>n.name.StartsWith("767-200ER flush wing cap "))!=2||
            nodes.Any(n=>n.name.StartsWith("767 blended winglet "))||
            nodes.Count(n=>n.name.StartsWith("CF6-80C2B4F 38-blade rotor "))!=2)
            throw new System.Exception("767-200ER factory tips and CF6-80C2B4F installation");

        Shot("apron",new Vector3(-44,7.8f,57),new Vector3(0,.8f,.1f),36);
        Shot("profile",new Vector3(-78,2.71f,0),new Vector3(0,2.71f,0),39);
        var tip=nodes.First(n=>n.name=="767-200ER flush wing cap -1").position;
        Shot("wingtip",tip+new Vector3(-3.60f,1.58f,5.1f),tip+new Vector3(.28f,.02f,-.65f),57);
        for(int i=0;i<=80;i++){
            float progress=i/80f;
            jet.Pose(.21f,-.17f,.13f,progress,.38f,0,progress,0,
                new JetModel.WingResponse{left=1.08f,right=.71f},.02f);
            if(mains.Any(n=>float.IsNaN(n.position.y)))throw new System.Exception("767-200ER gear sweep");
        }
        jet.Pose(0,0,0,0,0,0,1,0,neutral,.02f);
        for(int i=0;i<Jet.Schemes.Length;i++)jet.Repaint(i);
        jet.Repaint(0);
        Night757(jet,new Vector3(-44,7.8f,57),new Vector3(0,.8f,.1f),36);
        jet.EnsureCabin();
        jet.ShowCabin(true);
        var cmd=jet.switches.Single(s=>s.action==Jet.Command.AP);
        var gearLever=jet.switches.Single(s=>s.action==Jet.Command.Gear);
        if(Mathf.Abs(cmd.Center.z-(24.982f-Boeing767Short.ForePlug))>.06f||
            Mathf.Abs(gearLever.Center.z-(25.079f-Boeing767Short.ForePlug))>.07f)
            throw new System.Exception("767-200ER cockpit switches did not follow the shorter fuselage");
        foreach(var interior in jet.root.Find("Cabin").GetComponentsInChildren<MeshFilter>()){
            var matrix=jet.root.worldToLocalMatrix*interior.transform.localToWorldMatrix;
            if(interior.sharedMesh.vertices.Any(v=>!jet.WithinCabin763(matrix.MultiplyPoint3x4(v))))
                throw new System.Exception("767-200ER interior breaks shell "+interior.name);
        }
        for(int i=0;i<6;i++)jet.PoseEntry763(i,1);
        if(!jet.EntryOpen763)throw new System.Exception("767-200ER independent exits");
        Shot("boarding",new Vector3(-9.1f,2.02f,24.13f),new Vector3(-1.9f,1.38f,18.68f),56);
        for(int i=0;i<6;i++)jet.PoseEntry763(i,0);
        if(jet.EntryOpen763)throw new System.Exception("767-200ER latched exits");
        jet.equivalentKnots=243;
        jet.PanelState(1,0,0,0,true,true,true,"",false);
        jet.N1757[0]=.46f;jet.N1757[1]=.48f;
        jet.DrawInstruments(140,10900,1.84f,2.6f,-4,278,140,10900,278,true,.49f,142500);
        Shot("deck",new Vector3(0,1.21f,23.98f-Boeing767Short.ForePlug),
            new Vector3(0,.638f,25.306f-Boeing767Short.ForePlug),79);
        Shot("pilot",new Vector3(-.618f,.86f,24.61f-Boeing767Short.ForePlug),
            new Vector3(-.41f,.675f,25.251f-Boeing767Short.ForePlug),75);
        Shot("business",new Vector3(-.963f,.97f,Boeing767Short.Z(6.25f)),
            new Vector3(.11f,.58f,Boeing767Short.Z(10.9f)),80);
        Shot("economy",new Vector3(-.963f,.97f,Boeing767Short.Z(21.20f)),
            new Vector3(.61f,.59f,Boeing767Short.Z(25.15f)),78);
        Shot("aft-galley",new Vector3(.96f,1.02f,Boeing767Short.Z(37.15f)),
            new Vector3(.08f,.61f,Boeing767Short.Z(38.10f)),73);
        if(jet.JumboBinCount!=70)throw new System.Exception("767-200ER overhead bin count "+jet.JumboBinCount);
        CheckPassage(jet);
        for(int i=2;i<Boeing767Short.Capacity;i++){
            Boeing767Short.Seat(i,out float x,out float z);
            if(!jet.DisplayAxis(i,out var screen,out _))throw new System.Exception("767-200ER missing screen "+i);
            var eye=new Vector3(x,.65f,z+.13f);
            if(!jet.PassengerTouch(i,new Ray(eye,(screen-eye).normalized),1.45f,out _))
                throw new System.Exception("767-200ER screen pick "+i);
        }
        jet.ConfigureView(false);
        for(int i=0;i<6;i++)jet.PoseEntry763(i,1);
        jet.EvacRestore(63);
        for(int i=0;i<6;i++){
            var slide=jet.root.Find("Evacuation slide "+i);
            if(!slide||jet.EvacTravel(i)!=1||
                Mathf.Abs(slide.GetComponent<MeshFilter>().sharedMesh.bounds.min.y-Boeing767.Ground)>.25f)
                throw new System.Exception("767-200ER escape slide "+i);
        }
        Shot("slides",new Vector3(-35,24,31),new Vector3(0,-1,0),60);
        jet.EvacPose(0,0);
        jet.EvacRestore(32);
        if(jet.EvacTravel(4)!=0||jet.EvacTravel(5)!=1)
            throw new System.Exception("767-200ER right hatch should not deploy left slide");
        jet.EvacPose(0,0);
        int near=meshes.Sum(m=>m.sharedMesh.vertexCount);
        int interiorCount=jet.root.Find("Cabin").GetComponentsInChildren<MeshFilter>().Sum(m=>m.sharedMesh.vertexCount);
        jet.Range(90,false);
        var low=jet.root.Find("Distant shell");
        if(!low||!low.gameObject.activeSelf)throw new System.Exception("767-200ER distant model");
        int far=low.GetComponentsInChildren<MeshFilter>().Sum(m=>m.sharedMesh.vertexCount);
        Debug.Log("RVTEST 767-200ER measured "+bounds.size.ToString("F4")+"; wheelbase 19.69, 81 poses, 174 seats, 70 bins and six independent slides. Vertices "+near+" exterior "+interiorCount+" cabin "+far+" distant.");
        jet.Release();
        Object.DestroyImmediate(host);
    }
}
