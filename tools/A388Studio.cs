using System;
using System.Linq;
using UnityEngine;

public static partial class Studio
{
    static Vector3 XForStudio388(float x,float y,float station)=>new Vector3(x,y,Airbus380.Z(station));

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
        int verts=cabins.GetComponentsInChildren<MeshFilter>().Sum(x=>x.sharedMesh.vertexCount);
        if(A388Seats.Seat(258).Label!="42K"||A388Seats.Seat(259).Label!="50A"||
           A388Seats.Seat(470).Label!="83K"||jet.JumboBinCount<90)
            throw new Exception("A380 38A cabin and stowage inventory");
        Debug.Log($"RVTEST A380 cabin 257 main and 212 upper seats, {jet.JumboBinCount} bins, {verts} vertices");
        Shot("main-study",new Vector3(-1.35f,.226f,Airbus380.Z(43.5f)),new Vector3(-1.35f,.45f,Airbus380.Z(38.2f)),63);
        Shot("upper-study",new Vector3(1.303f,Airbus380.UpperFloor+1.71f,Airbus380.Z(47.2f)),
            new Vector3(1.301f,Airbus380.UpperFloor+1.38f,Airbus380.Z(44.1f)),61);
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
        jet.DrawInstruments(82,1436,5,.9f,-2,213,95,2350,218,true,.76f,121600);
        var deck=cabins.Find("A380 flight deck");
        var displays=deck.Find("Flight displays").GetComponent<MeshFilter>();
        var door=cabins.Find("Flight deck door");
        if(displays.sharedMesh.vertexCount!=44||jet.passage.Travel!=0||!door)
            throw new Exception("A380 flight deck displays and closed door");
        jet.passage.Toggle();
        for(int i=0;i<90;i++)jet.passage.Step(.02f,false,0,0);
        jet.PoseDeckDoor();
        if(jet.passage.Travel<.97f)throw new Exception("A380 flight deck door opening");
        jet.passage.Toggle();
        for(int i=0;i<90;i++)jet.passage.Step(.02f,false,0,0);
        jet.PoseDeckDoor();
        if(jet.passage.Travel>.01f)throw new Exception("A380 flight deck door relatch");
        Shot("flight-deck-study",XForStudio388(-.716f,1.09f,5.41f),XForStudio388(-.25f,.83f,3.43f),72);
        jet.Release();UnityEngine.Object.DestroyImmediate(parent);
    }
}
