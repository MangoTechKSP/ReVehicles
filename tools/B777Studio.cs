using System;
using System.Linq;
using UnityEngine;

public static partial class Studio
{
    public static void Study77w()=>Study777(false);
    public static void Study772()=>Study777(true);

    static void Study777(bool shorter)
    {
        UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene);
        var ground=SetupScene();
        ground.transform.position=Vector3.up*(Boeing777.Ground-.014f);
        var type=shorter?Airliner.B772:Airliner.B77W;
        string name=JetModel.Title(type);
        string engine=shorter?"PW4090 22-blade fan ":"GE90-115B 22-blade fan ";
        prefix=name+"-";
        var host=new GameObject(name+" assembly check");
        var jet=new Jet(host.transform,type);
        int exits=jet.ExitCount777,capacity=JetModel.Capacity(type);
        float wheelbase=shorter?25.88f:31.22f;
        Vector3 shift=shorter?-Boeing772.ForePlug*Vector3.forward:Vector3.zero;
        var flex=new JetModel.WingResponse();
        jet.Pose(0,0,0,0,0,0,1,0,flex,0);
        var meshes=jet.root.GetComponentsInChildren<MeshFilter>();
        var box=meshes[0].GetComponent<MeshRenderer>().bounds;
        foreach(var m in meshes)box.Encapsulate(m.GetComponent<MeshRenderer>().bounds);
        Debug.Log("RVTEST "+name+" exterior "+box.size.ToString("F4")+" vertices "+meshes.Sum(m=>m.sharedMesh.vertexCount));
        if(Mathf.Abs(box.size.x-(shorter?Boeing772.Span:Boeing777.Span))>.12f||Mathf.Abs(box.size.z-(shorter?Boeing772.Length:Boeing777.Length))>.13f||
            Mathf.Abs(box.size.y-(shorter?Boeing772.Height:Boeing777.Height))>.14f)throw new Exception(name+" envelope "+box.size);
        jet.Colliders77w();
        if(jet.root.GetComponentsInChildren<CapsuleCollider>().Length!=5||
            jet.root.GetComponentsInChildren<BoxCollider>().Length!=19)
            throw new Exception(name+" compound collider count");
        var nodes=jet.root.GetComponentsInChildren<Transform>();
        if(nodes.Count(n=>n.name.StartsWith(engine))!=2||
            nodes.Count(n=>n.name.StartsWith("777 spoiler "))!=14||
            nodes.Count(n=>n.name.StartsWith("777 slat "))!=14||
            nodes.Count(n=>n.name.StartsWith("777 wheel pair "))!=7||
            nodes.Count(n=>n.name.StartsWith("777 steerable aft axle "))!=2)
            throw new Exception(name+" engine, high-lift or undercarriage count");
        var nose=nodes.First(n=>n.name=="777 wheel pair 0 0");
        var mains=nodes.Where(n=>n.name=="777 wheel pair -1 1"||n.name=="777 wheel pair 1 1").ToArray();
        if(mains.Length!=2||mains.Any(m=>Mathf.Abs(nose.position.z-m.position.z-wheelbase)>.003f))
            throw new Exception(name+" wheelbase");
        Shot("apron",new Vector3(-64,11.1f,82),new Vector3(0,1.72f,-.65f),35);
        Shot("profile",new Vector3(-105,3.02f,0),new Vector3(0,2.91f,-1),39);
        Vector3 intake=nodes.First(n=>n.name==engine+"-1").position;
        Shot(shorter?"pw4090":"ge90",intake+new Vector3(-3.86f,.391f,6.73f),intake-Vector3.forward*.92f,55);
        Shot("truck",new Vector3(-10.1f,-2.87f,-5.18f),new Vector3(-5.31f,-3.86f,-.77f),55);
        Shot("radome",new Vector3(-7.9f,1.10f,43.50f)+shift,new Vector3(0,1.02f,32.48f)+shift,59);
        for(int i=0;i<=80;i++){
            float progress=i/80f;
            jet.Pose(.22f,.19f,.18f,progress,.32f,0,progress,0,new JetModel.WingResponse{left=1.44f,right=.91f},.02f);
            if(mains.Any(n=>float.IsNaN(n.position.y)))throw new Exception(name+" gear sweep");
        }
        Shot("high-lift",new Vector3(-31,12.7f,-25),new Vector3(-10.36f,-.39f,1.17f),53);
        for(int side=-1;side<=1;side+=2){
            var lamp=nodes.First(n=>n.name=="777 wing-root landing light "+side);
            if(!lamp.parent.name.StartsWith("777 flexible wing section")||lamp.position.y>1.2f)
                throw new Exception(name+" landing light must stay on the spar");
        }
        jet.Pose(0,0,0,0,0,0,1,0,flex,0);
        for(int i=0;i<exits;i++)jet.PoseEntry77w(i,1);
        if(!jet.EntryOpen77w)throw new Exception(name+" main plugs");
        Shot("boarding",new Vector3(-10,2.58f,35.95f)+shift,new Vector3(-2.03f,.41f,30.19f)+shift,57);
        for(int i=0;i<exits;i++)jet.PoseEntry77w(i,0);
        if(jet.EntryOpen77w)throw new Exception(name+" relatch");
        for(int i=0;i<Jet.Schemes.Length;i++)jet.Repaint(i);
        jet.Repaint(0);
        Night757(jet,new Vector3(-64,11.1f,82),new Vector3(0,1.72f,-.65f),35);
        Debug.Log("RVTEST "+name+" measured "+wheelbase+" m wheelbase, 14 tires, 14 slats, 14 spoilers, "+exits+" exits and 81 poses");
        jet.EnsureCabin();
        jet.ShowCabin(true);
        jet.equivalentKnots=248;
        jet.PanelState(1,0,0,0,true,true,true,"",false);
        jet.N1757[0]=.53f;jet.N1757[1]=.51f;
        jet.DrawInstruments(144,10000,1.6f,2.7f,-4,264,144,10000,270,true,.52f,121500);
        Shot("deck",new Vector3(-.11f,1.24f,32.20f)+shift,new Vector3(-.40f,.684f,33.905f)+shift,80);
        Shot("pilot",new Vector3(-.704f,.821f,33.187f)+shift,new Vector3(-.426f,.588f,33.97f)+shift,78);
        void CabinShot(string label,float s,float target,float x,float aim,float fov)
        {
            Shot(label,new Vector3(x,.978f,jet.Z777(s)),new Vector3(aim,.598f,jet.Z777(target)),fov);
        }
        if(shorter){
            CabinShot("business",8.09f,13.23f,-1.17f,-.25f,78);
            CabinShot("premium",24.74f,27.38f,-1.17f,.38f,78);
            CabinShot("economy",40.50f,44.01f,-1.16f,.39f,78);
            CabinShot("galley",51.14f,52.02f,-1.06f,.24f,80);
        }else{
            CabinShot("first",7.88f,11.66f,-1.16f,.202f,79);
            CabinShot("business",18.42f,23.66f,-1.17f,.18f,80);
            CabinShot("premium",40.17f,42.71f,-1.17f,.20f,82);
            CabinShot("economy",48.26f,51.62f,-1.17f,.45f,82);
            CabinShot("bar",32.21f,33.61f,.61f,.22f,74);
        }
        if(jet.JumboBinCount!=(shorter?112:118))throw new Exception(name+" bins "+jet.JumboBinCount);
        foreach(var m in jet.root.Find("Cabin").GetComponentsInChildren<MeshFilter>()){
            var local=jet.root.worldToLocalMatrix*m.transform.localToWorldMatrix;
            int protrusions=m.sharedMesh.vertices.Count(v=>!Jet.WithinCabin77w(local.MultiplyPoint3x4(v),shorter));
            if(protrusions!=0)throw new Exception(name+" cabin outside skin "+m.name+" "+protrusions);
        }
        CheckPassage(jet);
        jet.ConfigureView(false);
        for(int i=2;i<capacity;i++){
            JetModel.Seat(type,i,out float x,out float z);
            var head=new Vector3(x,Jet.Floor777(z,shorter)+1.13f,z)+
                Quaternion.Euler(0,JetModel.SeatYaw(type,i),0)*Vector3.forward*.13f;
            if(!jet.DisplayAxis(i,out var screen,out _)||
                !jet.PassengerTouch(i,new Ray(head,(screen-head).normalized),1.52f,out _))
                throw new Exception("777 seat screen "+JetModel.SeatLabel(type,i));
        }
        if(!shorter){
            var privacy=jet.root.Find("Cabin/777 suite privacy panels/777 suite privacy panel 1A");
            if(!privacy)throw new Exception("777 suite door");
            Vector3 start=privacy.localPosition;
            jet.ToggleSuite77w(2);
            jet.Pose(0,0,0,0,0,0,1,0,flex,.9f);
            if(!jet.SuiteClosed77w(2)||Vector3.Distance(privacy.localPosition,start)<.63f)
                throw new Exception("777 suite privacy panel travel");
            jet.ToggleSuite77w(2);
            jet.Pose(0,0,0,0,0,0,1,0,flex,1);
            if(jet.SuiteClosed77w(2)||Vector3.Distance(privacy.localPosition,start)>.01f)
                throw new Exception("777 suite privacy panel relatch");

        }

        jet.Contact77w(0,2,.08f,5.1f,3.6f);
        jet.Pose(0,0,0,0,0,0,1,0,flex,.02f);
        var steer=nodes.First(n=>n.name=="777 steerable aft axle -1");
        if(Mathf.Abs(Quaternion.Angle(steer.localRotation,Quaternion.identity)-5.1f)>.1f)
            throw new Exception("777 aft axle steering");
        jet.ClearGearContacts77w(.1f);
        for(int i=0;i<exits;i++)jet.PoseEntry77w(i,1);
        jet.EvacRestore((1<<exits)-1);
        for(int i=0;i<exits;i++){
            var slide=jet.root.Find("Evacuation slide "+i);
            if(!slide||jet.EvacTravel(i)!=1||
                Mathf.Abs(slide.GetComponent<MeshFilter>().sharedMesh.bounds.min.y-Boeing777.Ground)>.30f)
                throw new Exception("777 evacuation slide "+i);
        }
        Shot("slides",new Vector3(-48,30,39),new Vector3(0,-.4f,-1.57f),64);
        Shot("wing-slide",new Vector3(-23,7.11f,-17.26f),new Vector3(-6.46f,.023f,-4.39f),61);
        jet.EvacPose(0,0);
        int interior=jet.root.Find("Cabin").GetComponentsInChildren<MeshFilter>().Sum(m=>m.sharedMesh.vertexCount);
        jet.Range(80,false);
        var low=jet.root.Find("Distant shell");
        if(!low||!low.gameObject.activeSelf)throw new Exception(name+" distant geometry");
        int far=low.GetComponentsInChildren<MeshFilter>().Sum(m=>m.sharedMesh.vertexCount);
        Debug.Log("RVTEST "+name+" "+(capacity-2)+" passenger places, "+jet.JumboBinCount+" bins, "+exits+" slides; cabin "+interior+" distant "+far+" vertices");
        jet.Release();
        UnityEngine.Object.DestroyImmediate(host);
    }
}
