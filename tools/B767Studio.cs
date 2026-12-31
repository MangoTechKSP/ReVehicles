using System.Linq;
using UnityEngine;

public static partial class Studio
{
    public static void Study763()
    {
        UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene);
        var ground=SetupScene();
        ground.transform.position=Vector3.up*(Boeing767.Ground-.014f);
        prefix="767-300ER-";
        var parent=new GameObject("767-300ER assembly check");
        var jet=new Jet(parent.transform,Airliner.B763);
        var neutral=new JetModel.WingResponse();
        jet.Pose(0,0,0,0,0,0,1,0,neutral,0);
        var meshes=jet.root.GetComponentsInChildren<MeshFilter>();
        var extent=meshes[0].GetComponent<MeshRenderer>().bounds;
        foreach(var mesh in meshes)extent.Encapsulate(mesh.GetComponent<MeshRenderer>().bounds);
        Debug.Log("RVTEST 767-300ER exterior "+extent.size.ToString("F4")+" vertices "+meshes.Sum(m=>m.sharedMesh.vertexCount));
        if(Mathf.Abs(extent.size.z-Boeing767.Length)>.13f||Mathf.Abs(extent.size.x-Boeing767.Span)>.16f||
            Mathf.Abs(extent.size.y-Boeing767.Height)>.15f)throw new System.Exception("767-300ER envelope "+extent.size);
        jet.Colliders763();
        if(jet.root.GetComponentsInChildren<CapsuleCollider>().Length!=5||
            jet.root.GetComponentsInChildren<BoxCollider>().Length!=17)
            throw new System.Exception("767 compound collision hull count");
        if(meshes.Count(m=>m.name.StartsWith("CF6-80C2B6F 38-blade rotor "))!=2)
            throw new System.Exception("767-300ER rotor count");
        var nodes=jet.root.GetComponentsInChildren<Transform>();
        var nose=nodes.First(n=>n.name=="767 bogie 0");
        var mains=nodes.Where(n=>n.name=="767 bogie -1"||n.name=="767 bogie 1").ToArray();
        if(mains.Length!=2||mains.Any(m=>Mathf.Abs(nose.position.z-m.position.z-22.76f)>.002f))
            throw new System.Exception("767-300ER wheelbase");
        if(nodes.Count(n=>n.name.StartsWith("767 slat "))!=12||nodes.Count(n=>n.name.StartsWith("767 spoiler "))!=12)
            throw new System.Exception("767-300ER wing surface count");
        Shot("apron",new Vector3(-47,7.9f,65),new Vector3(0,.9f,.1f),37);
        Shot("profile",new Vector3(-82,2.71f,0),new Vector3(0,2.71f,0),41);
        Shot("radome",new Vector3(-7.33f,.67f,33.70f),new Vector3(0,.75f,24.7f),54);
        Vector3 lip=nodes.First(n=>n.name=="CF6-80C2B6F 38-blade rotor -1").position;
        Shot("cf6",lip+new Vector3(-4.41f,.161f,5.98f),lip+Vector3.back*.64f,54);
        Shot("truck",new Vector3(-9.29f,-2.99f,-4.83f),new Vector3(-4.71f,-3.69f,-.82f),52);
        for(int i=0;i<=60;i++){
            float t=i/60f;
            jet.Pose(.17f,-.22f,.13f,t,.18f,0,t,0,neutral,.02f);
            if(mains.Any(n=>float.IsNaN(n.position.y)))throw new System.Exception("767 gear sweep");
        }
        jet.EnsureCabin();
        jet.ShowCabin(true);
        foreach(var interior in jet.root.Find("Cabin").GetComponentsInChildren<MeshFilter>()){
            var transform=jet.root.worldToLocalMatrix*interior.transform.localToWorldMatrix;
            int outside=interior.sharedMesh.vertices.Count(v=>!jet.WithinCabin763(transform.MultiplyPoint3x4(v)));
            if(outside>0)throw new System.Exception("767 interior breaks pressure shell "+interior.name+" "+outside);
        }
        for(int i=0;i<8;i++)jet.PoseEntry763(i,1);
        if(!jet.EntryOpen763)throw new System.Exception("767 passenger and wing exits");
        Shot("boarding",new Vector3(-9.1f,2.02f,27.2f),new Vector3(-1.9f,1.38f,21.75f),56);
        for(int i=0;i<8;i++)jet.PoseEntry763(i,0);
        if(jet.EntryOpen763)throw new System.Exception("767 relatch");
        var leftSpoiler=nodes.First(n=>n.name=="767 spoiler -1 0.0");
        var rightSpoiler=nodes.First(n=>n.name=="767 spoiler 1 0.0");
        jet.PoseEntry763(5,1);
        jet.Pose(0,0,0,0,1,0,1,0,neutral,.02f);
        if(Quaternion.Angle(leftSpoiler.localRotation,Quaternion.identity)>.1f||
            Quaternion.Angle(rightSpoiler.localRotation,Quaternion.identity)<37)
            throw new System.Exception("767 hatch must lock only its own inboard spoiler");
        jet.PoseEntry763(5,0);
        jet.AirKnots763=284;
        var outer=nodes.First(n=>n.name.StartsWith("767 outboard aileron -1"));
        jet.Pose(.6f,0,0,0,0,0,1,0,neutral,1);
        if(Quaternion.Angle(outer.localRotation,Quaternion.identity)>.1f)
            throw new System.Exception("767 outboard aileron lockout");
        jet.AirKnots763=267;
        jet.Pose(.6f,0,0,0,0,0,1,0,neutral,1);
        if(Quaternion.Angle(outer.localRotation,Quaternion.identity)<13)
            throw new System.Exception("767 outboard aileron unlock");
        jet.ShowCabin(false);
        jet.Pose(.21f,.13f,.14f,1,.33f,0,1,0,new JetModel.WingResponse{left=.94f,right=1.35f},.02f);
        Shot("high-lift",new Vector3(-26,8.3f,-16.8f),new Vector3(-7.1f,-.1f,-1.38f),53);
        Debug.Log("RVTEST 767-300ER 61 actuator positions, slats, spoilers, ten tires and eight exits");
        for(int i=0;i<Jet.Schemes.Length;i++)jet.Repaint(i);
        jet.Repaint(0);
        Night757(jet,new Vector3(-47,7.9f,65),new Vector3(0,.9f,.1f),37);
        jet.EnsureCabin();
        jet.ShowCabin(true);
        jet.equivalentKnots=245;
        jet.PanelState(1,0,0,0,true,true,true,"",false);
        jet.N1757[0]=.48f;jet.N1757[1]=.50f;
        jet.DrawInstruments(141,9120,2.8f,2.6f,-4,280,141,9140,280,true,.49f,146500);
        Shot("deck",new Vector3(0,1.31f,23.98f),new Vector3(0,.638f,25.306f),79);
        Shot("pilot",new Vector3(-.618f,.90f,24.61f),new Vector3(-.28f,.687f,25.251f),87);
        Shot("business",new Vector3(-.963f,.96f,Boeing767.Z(6.36f)),new Vector3(-.07f,.55f,Boeing767.Z(11.02f)),81);
        Shot("economy",new Vector3(-.963f,.97f,Boeing767.Z(25.10f)),new Vector3(.61f,.59f,Boeing767.Z(28.92f)),78);
        Shot("aft-galley",new Vector3(.96f,1.02f,Boeing767.Z(43.85f)),new Vector3(.08f,.61f,Boeing767.Z(44.43f)),73);
        CheckPassage(jet);
        for(int i=2;i<Boeing767Seats.Capacity;i++){
            if(!Boeing767Seats.Seat(i,out float x,out float z)||!jet.DisplayAxis(i,out var screen,out _))
                throw new System.Exception("767 seat or monitor "+i);
            var eye=new Vector3(x,.65f,z+.13f);
            if(!jet.PassengerTouch(i,new Ray(eye,(screen-eye).normalized),1.45f,out _))
                throw new System.Exception("767 screen pick "+i);
        }
        if(jet.JumboBinCount!=84)throw new System.Exception("767 overhead bin count "+jet.JumboBinCount);
        for(int i=0;i<8;i++)jet.PoseEntry763(i,1);
        jet.EvacRestore(255);
        for(int i=0;i<8;i++){
            var slide=jet.root.Find("Evacuation slide "+(i<4?i:i&~1));
            if(!slide||jet.EvacTravel(i)!=1||
                Mathf.Abs(slide.GetComponent<MeshFilter>().sharedMesh.bounds.min.y-Boeing767.Ground)>.25f)
                throw new System.Exception("767 slide deployment "+i);
        }
        if(jet.root.Find("Evacuation slide 5")||jet.root.Find("Evacuation slide 7"))
            throw new System.Exception("767 duplicate overwing slide");
        Shot("slides",new Vector3(-39,24,36),new Vector3(0,-1,0),60);
        Shot("wing-slide",new Vector3(-19,5.5f,-12.28f),new Vector3(-5,.19f,2.21f),62);
        jet.EvacPose(0,0);
        jet.EvacRestore(128);
        if(jet.EvacTravel(6)!=1||jet.EvacTravel(7)!=1||jet.EvacTravel(4)!=0)
            throw new System.Exception("767 restore slide by alternate hatch");
        jet.EvacPose(0,0);
        jet.ConfigureView(false);
        int cabin=jet.root.Find("Cabin").GetComponentsInChildren<MeshFilter>().Sum(m=>m.sharedMesh.vertexCount);
        jet.Range(90,false);
        var far=jet.root.Find("Distant shell");
        if(!far||!far.gameObject.activeSelf)throw new System.Exception("767 distant model");
        int low=far.GetComponentsInChildren<MeshFilter>().Sum(m=>m.sharedMesh.vertexCount);
        if(low>35000)throw new System.Exception("767 distant model budget "+low);
        Debug.Log("RVTEST 767-300ER 216 screens, 84 bins, six slides and two detail levels; vertices cabin "+cabin+", distant "+low);
        jet.Release();
        Object.DestroyImmediate(parent);
    }
}
