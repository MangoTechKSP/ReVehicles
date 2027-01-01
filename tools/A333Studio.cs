using System;
using System.Linq;
using UnityEngine;

public static partial class Studio
{
    public static void Study333()
    {
        UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene);
        var ramp=SetupScene();
        ramp.transform.position=Vector3.up*(Airbus333.Ground-.014f);
        prefix="A330-300-";
        var host=new GameObject("A330-323 assembly");
        var jet=new Jet(host.transform,Airliner.A333);
        var rest=new JetModel.WingResponse();
        jet.Pose(0,0,0,0,0,0,1,0,rest,0);
        var meshes=jet.root.GetComponentsInChildren<MeshFilter>();
        var extent=meshes[0].GetComponent<MeshRenderer>().bounds;
        foreach(var mesh in meshes)extent.Encapsulate(mesh.GetComponent<MeshRenderer>().bounds);
        Debug.Log("RVTEST A330-300 dimensions "+extent.size.ToString("F4")+" outside "+meshes.Sum(m=>m.sharedMesh.vertexCount));
        if(Mathf.Abs(extent.size.x-Airbus333.Span)>.075f||Mathf.Abs(extent.size.y-Airbus333.Height)>.10f||
            Mathf.Abs(extent.size.z-Airbus333.Length)>.085f)throw new Exception("A330-300 assembly tolerance");
        jet.Colliders333();
        Shot("apron",new Vector3(-57,12,70),new Vector3(0,1.39f,.08f),35);
        Shot("profile",new Vector3(-100,3.7f,0),new Vector3(0,2.87f,.08f),39);
        Shot("radome",new Vector3(-5.95f,1.05f,39.15f),new Vector3(.06f,.74f,26.85f),56);
        var props=jet.root.GetComponentsInChildren<Transform>();
        var intake=props.First(p=>p.name=="PW4168A 34 titanium blades -1").position;
        var sleeve=props.First(p=>p.name=="PW4168A translating reverser sleeve -1");
        if((sleeve.position-intake).sqrMagnitude>.001f)throw new Exception("A330 reverser sleeve missed closed nacelle station");
        jet.Reverse333=1;
        jet.Pose(0,0,0,0,0,0,1,0,rest,0);
        if(Mathf.Abs((intake-sleeve.position).z-.625f)>.002f)throw new Exception("A330 sleeve travel");
        jet.Reverse333=0;
        jet.Pose(0,0,0,0,0,0,1,0,rest,0);
        Shot("pw4168",intake+new Vector3(-3.86f,.492f,6.47f),intake-Vector3.forward*.477f,52);
        Shot("truck",new Vector3(-8.93f,-2.93f,-6.71f),new Vector3(-5.19f,-3.53f,-.72f),55);
        var stressed=new JetModel.WingResponse{left=2.57f,right=2.18f};
        jet.Pose(.18f,.16f,.14f,1,.28f,0,1,0,stressed,.02f);
        Shot("high-lift",new Vector3(-36,16,-26),new Vector3(-8,.26f,-4),55);
        jet.Pose(0,0,0,0,0,0,1,0,rest,0);
        for(int i=0;i<8;i++)jet.PoseEntry333(i,1);
        Shot("boarding",new Vector3(-9.68f,1.87f,34.44f),new Vector3(-2.13f,.71f,24.92f),60);
        for(int i=0;i<8;i++)jet.PoseEntry333(i,0);
        Night757(jet,new Vector3(-57,12,70),new Vector3(0,1.39f,.08f),35);
        jet.EnsureCabin();
        jet.ShowCabin(true);
        jet.equivalentKnots=253;
        jet.N1757[0]=.713f;jet.N1757[1]=.720f;
        jet.DrawInstruments(143,9850,.44f,1.8f,-1.2f,247,143,9850,246,true,.72f,120900);
        Shot("deck",new Vector3(-.09f,1.31f,27.35f),new Vector3(0,.589f,29.172f),77);
        var captain=new Vector3(-.727f,Airbus333.Floor(Airbus333Seats.PilotZ)+1.59f,Airbus333Seats.PilotZ);
        Shot("pilot",captain,captain+new Vector3(.264f,-.338f,1),74);
        Shot("fcu",new Vector3(-.251f,.884f,28.236f),new Vector3(-.195f,.766f,29.057f),56);
        Shot("pedestal",new Vector3(-.155f,1.259f,27.811f),new Vector3(.003f,.254f,28.317f),61);
        Shot("footwell",new Vector3(-.744f,.147f,28.301f),new Vector3(-.744f,-.204f,29.242f),73);
        void CabinShot(string name,float from,float to,float x,float aim)
        {
            float z=Airbus333.Z(from),end=Airbus333.Z(to);
            Shot(name,new Vector3(x,Airbus333.Floor(z)+1.43f,z),
                new Vector3(aim,Airbus333.Floor(end)+1.278f,end),80);
        }
        CabinShot("business",8.34f,12.13f,-1.239f,-.55f);
        CabinShot("premium",18.98f,22.38f,-1.247f,.13f);
        CabinShot("economy",38.11f,42.74f,-1.247f,.35f);
        CabinShot("galley",52.02f,54.41f,-1.247f,.30f);
        if(jet.JumboBinCount!=132)throw new Exception("A330 bin count "+jet.JumboBinCount);
        foreach(var mesh in jet.root.Find("Cabin").GetComponentsInChildren<MeshFilter>()){
            var local=jet.root.worldToLocalMatrix*mesh.transform.localToWorldMatrix;
            if(mesh.sharedMesh.vertices.Any(v=>!jet.WithinCabin333(local.MultiplyPoint3x4(v))))
                throw new Exception("A330 cabin outside shell "+mesh.name);
        }
        CheckPassage(jet);
        jet.ConfigureView(false);
        for(int i=2;i<Airbus333Seats.Capacity;i++){
            Airbus333Seats.Seat(i,out float x,out float z);
            var eye=new Vector3(x,Airbus333.Floor(z)+1.115f,z)+Quaternion.Euler(0,Airbus333Seats.Yaw(i),0)*Vector3.forward*.12f;
            if(!jet.DisplayAxis(i,out var panel,out _)||!jet.PassengerTouch(i,new Ray(eye,(panel-eye).normalized),1.49f,out _))
                throw new Exception("A330 seat screen "+Airbus333Seats.Label(i));
        }
        for(int i=0;i<8;i++)jet.PoseEntry333(i,1);
        jet.EvacRestore(255);
        for(int i=0;i<8;i++){
            var slide=jet.root.Find("Evacuation slide "+i);
            if(!slide||jet.EvacTravel(i)!=1||Mathf.Abs(slide.GetComponent<MeshFilter>().sharedMesh.bounds.min.y-Airbus333.Ground)>.30f)
                throw new Exception("A330 slide "+i);
        }
        Shot("slides",new Vector3(-48,24,42),new Vector3(0,.14f,.48f),62);
        jet.EvacPose(0,0);
        int cabin=jet.root.Find("Cabin").GetComponentsInChildren<MeshFilter>().Sum(m=>m.sharedMesh.vertexCount);
        jet.Range(80,false);
        var low=jet.root.Find("Distant shell");
        if(!low||!low.gameObject.activeSelf)throw new Exception("A330 distant shell");
        Debug.Log("RVTEST A330-300 282 seats and displays, "+jet.JumboBinCount+" bins, eight slides, cabin "+
            cabin+" distant "+low.GetComponentsInChildren<MeshFilter>().Sum(x=>x.sharedMesh.vertexCount));
        jet.Release();
        UnityEngine.Object.DestroyImmediate(host);
    }
}
