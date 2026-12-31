using System;
using System.Linq;
using UnityEngine;

public static partial class Studio
{
    public static void Study789()=>StudyDreamliner(Airliner.B789);
    public static void Study788()=>StudyDreamliner(Airliner.B788);
    public static void Study78X()=>StudyDreamliner(Airliner.B78X);

    static void StudyDreamliner(Airliner type)
    {
        bool shortBody=type==Airliner.B788,stretch=type==Airliner.B78X;
        string title=JetModel.Title(type);
        float baseline=shortBody?Boeing788.Ground:Boeing789.Ground;
        float height=shortBody?Boeing788.Height:Boeing789.Height;
        float length=stretch?Boeing78X.Length:shortBody?Boeing788.Length:Boeing789.Length;
        int seats=JetModel.Capacity(type);
        UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene);
        var ground=SetupScene();
        ground.transform.position=Vector3.up*(baseline-.014f);
        prefix=title+"-";
        var host=new GameObject(title+" assembly");
        var jet=new Jet(host.transform,type);
        var idle=new JetModel.WingResponse();
        jet.Pose(0,0,0,0,0,0,1,0,idle,0);
        var meters=jet.root.GetComponentsInChildren<MeshFilter>();
        var extent=meters[0].GetComponent<MeshRenderer>().bounds;
        foreach(var m in meters)extent.Encapsulate(m.GetComponent<MeshRenderer>().bounds);
        Debug.Log("RVTEST "+title+" exterior "+extent.size.ToString("F4")+" vertices "+meters.Sum(m=>m.sharedMesh.vertexCount));
        if(Mathf.Abs(extent.size.x-Boeing789.Span)>.09f||Mathf.Abs(extent.size.z-length)>.12f||
           Mathf.Abs(extent.size.y-height)>.12f)throw new Exception(title+" outer dimensions "+extent.size);
        jet.Colliders789();
        var nodes=jet.root.GetComponentsInChildren<Transform>();
        if(nodes.Count(n=>n.name.StartsWith("GEnx-1B 18 composite blades"))!=2||
           nodes.Count(n=>n.name.StartsWith("787 slat "))!=12||
           nodes.Count(n=>n.name.StartsWith("787 flap "))!=12||
           nodes.Count(n=>n.name.StartsWith("787 spoiler "))!=14||
           nodes.Count(n=>n.name.StartsWith("787 axle "))!=5)
            throw new Exception(title+" fan, high lift or axle inventory");
        Vector3 nose=nodes.First(n=>n.name=="787 axle 0 0").position;
        for(int s=-1;s<=1;s+=2){
            Vector3 front=nodes.First(n=>n.name=="787 axle "+s+" 0").position;
            Vector3 back=nodes.First(n=>n.name=="787 axle "+s+" 1").position;
            if(Mathf.Abs(nose.z-(front.z+back.z)*.5f-(stretch?28.88f:shortBody?22.78f:25.83f))>.012f||
                Mathf.Abs(front.z-back.z-(shortBody?1.4605f:1.5113f))>.006f)
                throw new Exception(title+" wheelbase or bogie spacing");
        }
        Shot("apron",new Vector3(-55,12,69),new Vector3(0,1.33f,0),34);
        Shot("profile",new Vector3(-96,3.3f,0),new Vector3(0,2.3f,.26f),39);
        Shot("radome",new Vector3(-6.72f,1.48f,38.32f),new Vector3(0,.91f,26.41f),58);
        var intake=nodes.First(n=>n.name=="GEnx-1B 18 composite blades -1").position;
        Shot("genx",intake+new Vector3(-4.31f,.45f,6.43f),intake-Vector3.forward*.63f,50);
        Shot("chevrons",intake+new Vector3(-5.26f,1.03f,-9.89f),intake-Vector3.forward*4.54f,47);
        var gearShift=Vector3.forward*(stretch?-3.05f:shortBody?3.05f:0);
        Shot("truck",new Vector3(-8.6f,-2.90f,-5.54f)+gearShift,new Vector3(-4.91f,-3.41f,-.60f)+gearShift,56);
        var stressed=new JetModel.WingResponse{left=2.91f,right=2.34f};
        jet.Pose(0,0,0,0,0,0,0,0,idle,0);
        for(int side=-1;side<=1;side+=2)
        for(int axle=0;axle<2;axle++){
            var wheel=nodes.First(n=>n.name=="787 axle "+side+" "+axle).GetComponent<MeshFilter>();
            if(!wheel)throw new Exception(title+" missing stowed wheel mesh");
            float clearance=float.PositiveInfinity,roof=float.PositiveInfinity;
            foreach(var vertex in wheel.sharedMesh.vertices){
                var p=wheel.transform.TransformPoint(vertex);
                clearance=Mathf.Min(clearance,p.y-Jet.MainBaySkin787(p.x,stretch));
                roof=Mathf.Min(roof,(stretch?-.427f:-.443f)-p.y);
            }
            if(clearance<.008f||roof<.008f)
                throw new Exception(title+" wheel bay clearance "+clearance.ToString("F4")+" roof "+roof.ToString("F4"));
        }
        Shot("retracted",new Vector3(-13,-8,-4)+gearShift,new Vector3(-2.26f,-2.12f,-.44f)+gearShift,55);
        if(stretch){
            jet.SemiLeverTilt78X=Boeing78X.TakeoffTilt;
            jet.Pose(0,0,0,0,0,0,1,0,idle,0);
            Boeing78X.AxleOffsets(Boeing78X.TakeoffTilt,out float longitudinal,out float rise);
            for(int side=-1;side<=1;side+=2){
                var fore=nodes.First(n=>n.name=="787 axle "+side+" 0").position;
                var aft=nodes.First(n=>n.name=="787 axle "+side+" 1").position;
                var barrel=nodes.FirstOrDefault(n=>n.name=="787-10 SLG hydraulic barrel "+side);
                var piston=nodes.FirstOrDefault(n=>n.name=="787-10 SLG telescopic piston "+side);
                if(Mathf.Abs(fore.y-aft.y-2*rise)>.004f||Mathf.Abs(fore.z-aft.z-2*longitudinal)>.004f||
                    !barrel||!piston||piston.localScale.z<=barrel.localScale.z)
                    throw new Exception(title+" semi-levered landing gear");
            }
            var rear=nodes.First(n=>n.name=="787 axle -1 1").position;
            host.transform.position=Vector3.up*(Boeing789.Ground+Boeing789.MainRadius-rear.y);
            var axis=Vector3.right;
            host.transform.RotateAround(rear+host.transform.position-Vector3.up*Boeing789.MainRadius,axis,-8.3f);
            Shot("rotation",new Vector3(-11.9f,-2.79f,-5.64f)+gearShift,
                rear+new Vector3(0,.46f,-.092f),47);
            host.transform.SetPositionAndRotation(Vector3.zero,Quaternion.identity);
            jet.SemiLeverTilt78X=0;
        }
        for(int step=0;step<=80;step++){
            float progress=step/80f;
            jet.Pose(.18f,.16f,.14f,progress,.32f,0,progress,0,stressed,.02f);
        }
        Shot("high-lift",new Vector3(-31,14,-21),new Vector3(-8,.093f,-3),55);
        jet.Pose(0,0,0,0,0,0,1,0,idle,0);
        for(int i=0;i<8;i++)jet.PoseEntry789(i,1);
        if(!jet.EntryOpen789)throw new Exception("787 passenger exit links");
        Shot("boarding",new Vector3(-9.95f,1.81f,33.05f),new Vector3(-2.13f,.33f,24.9f),60);
        for(int i=0;i<8;i++)jet.PoseEntry789(i,0);
        if(jet.EntryOpen789)throw new Exception("787 door close");
        Night757(jet,new Vector3(-55,12,69),new Vector3(0,1.33f,0),34);
        jet.EnsureCabin();
        jet.ShowCabin(true);
        jet.equivalentKnots=258;
        jet.N1757[0]=.63f;jet.N1757[1]=.64f;
        jet.DrawInstruments(140,9900,.65f,1.2f,-2,256,140,9900,257,true,.64f,121700);
        Shot("deck",new Vector3(-.12f,1.43f,26.67f),new Vector3(0,.871f,28.52f),81);
        Shot("pilot",new Vector3(-.706f,1.019f,27.60f),new Vector3(-.480f,1.125f,28.74f),78);
        void CabinShot(string name,float a,float b,float x,float towards)
        {
            Shot(name,new Vector3(x,1.156f,Boeing789.Z(a)),new Vector3(towards,.859f,Boeing789.Z(b)),79);
        }
        CabinShot("business",8.31f,13.01f,-1.039f,-.34f);
        CabinShot("premium",stretch?22.76f:shortBody?18.88f:24.74f,stretch?26.33f:shortBody?21.82f:27.69f,-1.047f,.23f);
        CabinShot("economy",stretch?44.24f:shortBody?34.29f:41.46f,stretch?48.42f:shortBody?38.34f:45.31f,-1.047f,.39f);
        CabinShot("galley",stretch?56.36f:shortBody?44.95f:50.83f,stretch?58.11f:shortBody?46.82f:52.69f,-1.035f,.174f);
        if(jet.JumboBinCount!=(stretch?144:shortBody?108:122))throw new Exception(title+" overhead bin inventory "+jet.JumboBinCount);
        jet.ToggleHud789(0);
        var heading=jet.root.Find("Cabin/787 flight deck/787 HUD hinge -1/787 combiner -1");
        if(!heading||Quaternion.Angle(heading.localRotation,Quaternion.identity)<87)
            throw new Exception(title+" HUD hinge");
        jet.ToggleHud789(0);

        foreach(var m in jet.root.Find("Cabin").GetComponentsInChildren<MeshFilter>()){
            var local=jet.root.worldToLocalMatrix*m.transform.localToWorldMatrix;
            int failures=m.sharedMesh.vertices.Count(v=>!jet.WithinCabin789(local.MultiplyPoint3x4(v)));
            if(failures!=0)throw new Exception(title+" cabin outside shell "+m.name+" "+failures);
        }
        CheckPassage(jet);
        jet.ConfigureView(false);
        for(int i=2;i<seats;i++){
            JetModel.Seat(type,i,out float x,out float z);
            var eye=new Vector3(x,jet.Floor787(z)+1.13f,z)+Quaternion.Euler(0,JetModel.SeatYaw(type,i),0)*Vector3.forward*.13f;
            if(!jet.DisplayAxis(i,out var screen,out _)||!jet.PassengerTouch(i,new Ray(eye,(screen-eye).normalized),1.46f,out _))
                throw new Exception(title+" screen "+JetModel.SeatLabel(type,i));
        }
        var window=jet.WindowButton789(4);
        var ray=new Ray(window+Vector3.right*.54f,Vector3.left);
        if(!jet.PickTint789(ray,.8f,out int index,out _)||index!=4)
            throw new Exception(title+" window selection");
        for(int i=0;i<4;i++)jet.AdjustTint789(index,1);
        string record=jet.SaveTint789();
        jet.ResetTint789(0);
        jet.RestoreTint789(record);
        if(jet.WindowTint789(index)!=4||jet.WindowTint789(index+1)!=0)
            throw new Exception(title+" window tint save");
        var tint=jet.root.Find("Cabin/787 electronic window controls/787 variable tint "+index);
        if(!tint||!tint.GetComponent<MeshRenderer>().enabled)
            throw new Exception(title+" dimming state");
        Shot("dimming",window+new Vector3(1.01f,.292f,-.309f),window+new Vector3(-.03f,.416f,.11f),75);

        for(int i=0;i<8;i++)jet.PoseEntry789(i,1);
        jet.EvacRestore(255);
        for(int i=0;i<8;i++){
            var slide=jet.root.Find("Evacuation slide "+i);
            if(!slide||jet.EvacTravel(i)!=1||Mathf.Abs(slide.GetComponent<MeshFilter>().sharedMesh.bounds.min.y-baseline)>.30f)
                throw new Exception(title+" slide "+i);
        }
        Shot("slides",new Vector3(-46,23,35),new Vector3(0,-.45f,.334f),61);
        jet.EvacPose(0,0);
        int cabin=jet.root.Find("Cabin").GetComponentsInChildren<MeshFilter>().Sum(m=>m.sharedMesh.vertexCount);
        jet.Range(80,false);
        var low=jet.root.Find("Distant shell");
        if(!low||!low.gameObject.activeSelf)throw new Exception(title+" distant geometry");
        int far=low.GetComponentsInChildren<MeshFilter>().Sum(m=>m.sharedMesh.vertexCount);
        Debug.Log("RVTEST "+title+" "+(seats-2)+" passenger places, "+jet.JumboBinCount+" bins, "+jet.WindowCount789+
            " window dimmers and eight slides; cabin "+cabin+" distant "+far+" vertices");
        jet.Release();
        UnityEngine.Object.DestroyImmediate(host);
    }
}
