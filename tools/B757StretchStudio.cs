using System.Linq;
using UnityEngine;

public static partial class Studio
{
    public static void Study753()
    {
        UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene);
        var ground=SetupScene();
        ground.transform.position=Vector3.up*(Boeing757.Ground-.015f);
        prefix="757-300-";
        var parent=new GameObject("757-300 assembly");
        var jet=new Jet(parent.transform,Airliner.B753);
        jet.Pose(0,0,0,0,0,0,1,0,new JetModel.WingResponse(),0);
        var meshes=jet.root.GetComponentsInChildren<MeshFilter>();
        Bounds envelope=meshes[0].GetComponent<MeshRenderer>().bounds;
        foreach(var node in meshes)envelope.Encapsulate(node.GetComponent<MeshRenderer>().bounds);
        if(Mathf.Abs(envelope.size.z-Boeing757Long.Length)>.081f||
            Mathf.Abs(envelope.size.x-Boeing757Long.Span)>.09f||
            Mathf.Abs(envelope.size.y-Boeing757Long.Height)>.102f)
            throw new System.Exception("757-300 assembly envelope "+envelope.size.ToString("F3"));
        if(meshes.Count(m=>m.name.StartsWith("PW2043 fan rotor "))!=2)
            throw new System.Exception("757-300 fan count");
        if(jet.root.GetComponentsInChildren<Transform>().Count(t=>t.name.StartsWith("757 plug leaf "))!=12)
            throw new System.Exception("757-300 exit count");
        var nose=jet.root.GetComponentsInChildren<Transform>().First(t=>t.name=="757 bogie 0");
        var main=jet.root.GetComponentsInChildren<Transform>().First(t=>t.name=="757 bogie -1");
        if(Mathf.Abs(nose.position.z-main.position.z-22.35f)>.003f)
            throw new System.Exception("757-300 wheelbase");
        Shot("apron",new Vector3(-42,6.9f,59),new Vector3(-1,.2f,1),35);
        Shot("profile",new Vector3(-83,1.8f,0),new Vector3(0,1.8f,0),40);
        Shot("gear",new Vector3(-8.7f,-2.58f,-4.35f),new Vector3(-3.52f,-3.18f,-1.58f),49);
        var pod=jet.root.GetComponentsInChildren<Transform>().First(t=>t.name=="PW2043 fan rotor -1");
        Shot("engine",pod.position+new Vector3(-5.32f,.44f,6.15f),pod.position,54);
        var shoe=jet.root.GetComponentsInChildren<Transform>().First(t=>t.name=="757-300 skid wear shoe");
        var down=shoe.position;
        Shot("skid-down",down+new Vector3(-3.28f,-.39f,-1.43f),down+Vector3.up*.14f,48);
        jet.Pose(0,0,0,0,0,0,0,0,new JetModel.WingResponse(),0);
        if(shoe.position.y<down.y+.21f)throw new System.Exception("757-300 skid uplift");
        Shot("skid-up",down+new Vector3(-3.28f,-.39f,-1.43f),down+Vector3.up*.14f,48);
        jet.Pose(0,0,0,0,0,0,1,0,new JetModel.WingResponse(),0);
        for(int i=0;i<12;i++)jet.EntryPose757(i,1);
        if(!jet.EntryOpen757)throw new System.Exception("757-300 open exits");
        Shot("wing-exits",new Vector3(-7.72f,4.23f,2.65f),new Vector3(-.8f,.51f,1.92f),51);
        for(int i=0;i<12;i++)jet.EntryPose757(i,0);
        if(jet.EntryOpen757)throw new System.Exception("757-300 relatch");
        Debug.Log("RVTEST 757-300 exterior envelope "+envelope.size.ToString("F4")+", "+meshes.Length+" meshes; twelve exits, 22.35 m wheelbase and retractable skid");
        for(int i=0;i<Jet.Schemes.Length;i++)jet.Repaint(i);
        jet.Repaint(0);
        Night757(jet,new Vector3(-42,6.9f,59),new Vector3(-1,.2f,1),35);
        jet.EnsureCabin();
        jet.ShowCabin(true);
        float offset=Boeing757Long.NoseShift;
        jet.equivalentKnots=242;
        jet.PanelState(1,0,0,0,true,true,true,"",false);
        jet.N1757[0]=.43f;jet.N1757[1]=.46f;
        jet.DrawInstruments(137,7600,3.2f,3.4f,-7,276,137,7620,276,true,.45f,121500);
        Shot("deck",new Vector3(-.535f,.87f,Boeing757Long.PilotZ-.11f),new Vector3(-.20f,.435f,21.80f+offset),91);
        Shot("first",new Vector3(0,1.03f,Boeing757Long.Z(6.12f)),new Vector3(0,.63f,Boeing757Long.Z(11.22f)),78);
        Shot("economy",new Vector3(0,1.01f,Boeing757Long.Z(17.22f)),new Vector3(0,.68f,Boeing757Long.Z(22.82f)),76);
        Shot("aft-galley",new Vector3(0,.92f,Boeing757Long.Z(45.53f)),new Vector3(1.11f,.56f,Boeing757Long.Z(46.25f)),71);
        CheckPassage(jet);
        if(jet.JumboBinCount!=56)throw new System.Exception("757-300 bins "+jet.JumboBinCount);
        for(int i=2;i<Boeing757LongSeats.Capacity;i++){
            if(!Boeing757LongSeats.Seat(i,out float x,out float z)||!jet.DisplayAxis(i,out var screen,out _))
                throw new System.Exception("757-300 seat or screen "+i);
            var eye=new Vector3(x,.65f,z+.13f);
            if(!jet.PassengerTouch(i,new Ray(eye,(screen-eye).normalized),1.45f,out _))
                throw new System.Exception("757-300 seat display reach "+i);
        }
        Debug.Log("RVTEST 757-300 234 passenger positions, 56 overhead bins and separate galley and lavatory plan");
        for(int i=0;i<12;i++)jet.EntryPose757(i,1);
        jet.EvacRestore(4095);
        for(int i=0;i<12;i++){
            int visual=i>=8?i&~1:i;
            var slide=jet.root.Find("Evacuation slide "+visual);
            if(!slide||jet.EvacTravel(i)!=1)throw new System.Exception("757-300 exit slide "+i);
            var ext=slide.GetComponent<MeshFilter>().sharedMesh.bounds;
            if(Mathf.Abs(ext.min.y-Boeing757.Ground)>.25f)
                throw new System.Exception("757-300 slide grounding "+i+" "+ext.min.y);
            if(i>=8&&slide.GetComponent<MeshFilter>().sharedMesh.vertices.Any(p=>
                p.y<Boeing757.Ground+1f&&p.z<Boeing757Long.Z(35.99f)+1.01f))
                throw new System.Exception("757-300 overwing runout crosses door 3");
        }
        if(jet.root.Find("Evacuation slide 9")||jet.root.Find("Evacuation slide 11"))
            throw new System.Exception("757-300 should have one escape slide per wing");
        Shot("slides",new Vector3(-33,28,29),new Vector3(0,-.4f,0),58);
        Shot("wing-slide",new Vector3(-18,6,-12),new Vector3(-5,-.5f,-.4f),58);
        jet.EvacPose(0,0);
        jet.EvacRestore(512);
        if(jet.EvacTravel(8)!=1||jet.EvacTravel(9)!=1||jet.EvacTravel(10)!=0)
            throw new System.Exception("757-300 slide restored to the wrong wing");
        jet.EvacPose(0,0);
        jet.ConfigureView(false);
        var exteriorVertices=meshes.Sum(m=>m.sharedMesh.vertexCount);
        var cabinVertices=jet.root.Find("Cabin").GetComponentsInChildren<MeshFilter>().Sum(m=>m.sharedMesh.vertexCount);
        jet.Range(90,false);
        var far=jet.root.Find("Distant shell");
        if(!far||!far.gameObject.activeSelf)throw new System.Exception("757-300 distant geometry");
        int farVertices=far.GetComponentsInChildren<MeshFilter>().Sum(m=>m.sharedMesh.vertexCount);
        Debug.Log("RVTEST 757-300 twelve exits and ten distinct slides; vertices near "+exteriorVertices+", cabin "+cabinVertices+", distant "+farVertices);
        jet.Release();
        Object.DestroyImmediate(parent);
    }
}
