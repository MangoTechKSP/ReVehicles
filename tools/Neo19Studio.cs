using UnityEditor;
using UnityEngine;
using System.Linq;

public static partial class Studio
{
    public static void Neo19Only()
    {
        UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene);
        AirbusStudio(SetupScene(),neo19:true);
    }
    public static void Neo19ChecksOnly()
    {
        checksOnly=true;
        try{Neo19Only();}finally{checksOnly=false;}
    }
    public static void Neo19AndChecks()
    {
        Neo19Only();
        checksOnly=true;
        try{A318AndChecks();}finally{checksOnly=false;}
    }

    static void VerifyNeo19(Jet jet)
    {
        CheckNeo19Propulsion(jet);
        jet.A319FuselageHulls();jet.A319FuselageHulls();
        Physics.SyncTransforms();
        var hulls=jet.root.GetComponentsInChildren<MeshCollider>();
        if(hulls.Length!=21||hulls.Any(h=>!h.convex||!h.sharedMesh||h.sharedMesh.vertexCount>126))
            throw new System.Exception("A319neo contact geometry "+hulls.Length);
        var problems=new System.Collections.Generic.List<string>();
        void RayTest(string name,Vector3 from,Vector3 dir,float expected,float tolerance){
            var hit=hulls.Single(h=>h.name==name);
            if(!hit.Raycast(new Ray(from,dir),out var contact,expected+tolerance+.1f)||Mathf.Abs(contact.distance-expected)>tolerance)
                problems.Add(name+" distance "+contact.distance+" at "+from);
        }
        foreach(int s in new[]{-1,1}){
            RayTest("Wing hull "+s,new Vector3(12*s,2,3.83f),Vector3.down,2-Jet.NeoFoil(s,12,.338f,1).y,.09f);
            for(int k=0;k<4;k++){
                float u=(k+.5f)/4;
                var inner=Jet.SharkletPoint(s,u,.336f,1);
                var n=(inner-Jet.SharkletPoint(s,u,.336f,-1)).normalized;
                RayTest("Sharklet hull "+s+"."+k,inner+n*.5f+Vector3.forward*1.60f,-n,.5f,.091f);
            }
            RayTest("Tailplane hull "+s,new Vector3(3.35f*s,3,-9.54f),Vector3.down,1.51f,.13f);
            RayTest("Cowl hull "+s,new Vector3(5.75f*s,-4.1f,10.08f),Vector3.up,.81f,.055f);
            RayTest("Cowl hull "+s,new Vector3(5.75f*s,-2.04f,13),Vector3.back,1.57f,.12f);
        }
        RayTest("Fin hull",new Vector3(0,10,-11.55f),Vector3.down,1.80f,.062f);
        RayTest("Fin hull",new Vector3(2,5.35f,-8.84f),Vector3.left,1.79f,.09f);
        RayTest("A319 radome",new Vector3(0,-.963f,23),Vector3.back,1.941f,.014f);
        RayTest("A319 pressure barrel",new Vector3(-3,0,10),Vector3.right,1.025f,.02f);
        RayTest("A319 belly",new Vector3(0,-4,6),Vector3.up,1.784f,.025f);
        if(problems.Count!=0)throw new System.Exception("A319neo ray "+string.Join(", ",problems));
        Debug.Log("RVTEST A319neo 21 convex hulls and 21 PhysX rays");
        var windows=Jet.A319Windows().ToArray();
        if(windows.Length!=31||jet.ShadeCount!=58||jet.TrayCount!=138)
            throw new System.Exception("A319neo glazing and tables "+windows.Length+" "+jet.ShadeCount+" "+jet.TrayCount);
        int count=0;
        foreach(int side in new[]{-1,1})foreach(float z in windows){
            bool found=jet.FindShade(new Ray(new Vector3(1.554f*side,.65f,z),new Vector3(.243f*side,-.158f,0)),1,out int id,out float distance);
            if(Mathf.Abs(z-8.23f)<.001f||Mathf.Abs(z-7.38f)<.001f){
                if(found)throw new System.Exception("A319neo exit shade");
            }else if(!found||id!=count++||distance<=.1f||distance>.5f)
                throw new System.Exception("A319neo shade "+z);
        }
        if(count!=58)throw new System.Exception("A319neo missing escape windows");
        Debug.Log("RVTEST A319neo 62 windows, 58 shade picks and four clear hatches");
    }

    static void CheckNeo19Propulsion(Jet jet)
    {
        var meshes=jet.root.GetComponentsInChildren<MeshFilter>();
        var cowls=meshes.Where(m=>m.name=="LEAP-1A24").ToArray();
        var fans=meshes.Where(m=>m.name=="LEAP-1A24 fan").ToArray();
        if(cowls.Length!=2||fans.Length!=2)throw new System.Exception("LEAP-1A24 pair");
        foreach(var shell in cowls){
            Vector3 c=shell.transform.position;
            // Through the end of the 15-interval inner lip surface. The
            // ten grids use 113 vertices per station including the seam.
            const int stations=4+17+2+9+9+2+9+2+13+16;
            var normals=shell.sharedMesh.normals;
            int invalid=normals.Take(stations*113).Count(n=>!(n.sqrMagnitude>.99f&&n.sqrMagnitude<1.01f));
            if(invalid!=0)throw new System.Exception("LEAP invalid leading-edge normals "+invalid);
            Debug.Log("RVTEST LEAP-1A24 normal check "+stations*113);
            var fan=fans.Single(m=>Mathf.Sign(m.transform.position.x)==Mathf.Sign(c.x));
            if((fan.transform.position-c).sqrMagnitude>1e-8f||Mathf.Abs(c.z-10.85f)>.001f||
                Mathf.Abs(Mathf.Abs(c.x)-5.75f)>.001f||Mathf.Abs(c.y+2.04f)>.001f)
                throw new System.Exception("A319neo engine axis "+c);
            // The pylon trails the nozzle. Measure the plug on the fan axis only.
            float rear=shell.sharedMesh.vertices.Where(v=>v.x*v.x+v.y*v.y<.0025f).Min(v=>shell.transform.TransformPoint(v).z);
            if(Mathf.Abs(rear-6.31f)>.014f)throw new System.Exception("LEAP-1A24 cone "+rear);
            float radius=fan.sharedMesh.vertices.Max(v=>Mathf.Sqrt(v.x*v.x+v.y*v.y));
            float clearance=.998f*Mathf.Cos(Mathf.PI/112)-radius;
            if(Mathf.Abs(radius-.9906f)>.001f||clearance<.006f)throw new System.Exception("LEAP-1A24 fan tip clearance "+clearance);
            Debug.Log("RVTEST LEAP-1A24 rotor diameter "+radius*2+" radial gap "+clearance+" cone "+rear);
        }
        float half=Mathf.PI*.5f;
        float width=Jet.Neo19Skin(0,7).x-Jet.Neo19Skin(Mathf.PI,7).x;
        float height=Jet.Neo19Skin(half,7).y-Jet.Neo19Skin(-half,7).y;
        float rake=Jet.Neo19Skin(half,14).z-Jet.Neo19Skin(-half,14).z;
        if(Mathf.Abs(width-2.6f)>.001f||Mathf.Abs(height-2.52f)>.001f||Mathf.Abs(rake-.18f)>.001f)
            throw new System.Exception("A319neo cowl envelope");
        var old=fans.Select(m=>m.transform.localRotation).ToArray();
        jet.Pose(0,0,0,0,0,0,1,.76f,new JetModel.WingResponse(),.02f);
        for(int i=0;i<2;i++)if(Mathf.Abs(Quaternion.Angle(old[i],fans[i].transform.localRotation)-24.776f)>.03f)
            throw new System.Exception("LEAP-1A24 rotor drive");
    }

    static void Neo19Exterior()
    {
        Shot("sharklet",new Vector3(-21.72f,2.96f,-2.928f),new Vector3(-17.201f,1.401f,1.14f),37);
        Shot("nav",new Vector3(-18.32f,1.55f,3.241f),new Vector3(-16.73f,.748f,2.26f),34);
        Shot("tail",new Vector3(-14.14f,5.35f,-18.89f),new Vector3(0,4.25f,-9.55f),39);
        Shot("tailplane",new Vector3(-7.72f,4.12f,-14.94f),new Vector3(-3.22f,1.50f,-10.06f),36);
        Shot("apu",new Vector3(-1.26f,1.83f,-14.95f),new Vector3(0,1.12f,-12.673f),34);
        Shot("underwing",new Vector3(-9.82f,-2.933f,5.19f),new Vector3(-5.72f,-1.614f,8.26f),42);
        Shot("cowl",new Vector3(-11.59f,-1.67f,9.62f),new Vector3(-5.75f,-1.84f,9.204f),35);
        Shot("fan",new Vector3(-5.58f,-2.13f,13.06f),new Vector3(-5.75f,-2.04f,10.31f),39);
        Shot("pylon",new Vector3(-9.91f,1.56f,11.28f),new Vector3(-5.80f,-.616f,8.16f),36);
        Shot("nozzle",new Vector3(-7.06f,-2.26f,3.4f),new Vector3(-5.75f,-2.04f,7.32f),39);
        Shot("lip",new Vector3(-8.02f,-2.32f,12.61f),new Vector3(-6.48f,-1.88f,11.25f),43);
        Shot("gear-detail",new Vector3(-4.77f,-2.04f,6.76f),new Vector3(-3.745f,-2.29f,4.924f),52);
        Shot("rear-cargo",new Vector3(5.3f,-2.67f,.45f),new Vector3(1.62f,-1.19f,.50f),35);
        Shot("forward-cargo",new Vector3(5.352f,-2.02f,14.13f),new Vector3(1.657f,-1.11f,12.90f),36);
    }

    static void Neo19CabinShots(Jet jet)
    {
        var response=new JetModel.WingResponse();
        void Advance(){for(int i=0;i<50;i++)jet.Pose(0,0,0,0,0,0,1,0,response,.02f);}
        Shot("cabin",new Vector3(0,.92f,15.11f),new Vector3(0,.54f,-.302f),74);
        Shot("exits",new Vector3(.037f,.88f,7.64f),new Vector3(-1.853f,.371f,7.805f),69);
        Shot("exit-rows",new Vector3(.034f,1.03f,6.49f),new Vector3(-.728f,.63f,8.24f),77);
        Shot("cross-aisle",new Vector3(.05f,.84f,-4.7f),new Vector3(.617f,.501f,-3.85f),81);
        Shot("psu",new Vector3(.064f,.684f,7.66f),new Vector3(-1.12f,1.314f,7.83f),48);
        Shot("galley-aft",new Vector3(-.24f,.73f,-4.58f),new Vector3(.832f,.42f,-5.485f),81);
        Shot("forward-station",new Vector3(.22f,.712f,15.65f),new Vector3(-.905f,.382f,16.86f),67);
        Shot("row26",new Vector3(.149f,.931f,-2.876f),new Vector3(-.91f,.442f,-3.59f),75);
        Shot("economy",new Vector3(.016f,.861f,3.49f),new Vector3(1.13f,.342f,2.06f),68);
        int shade=System.Array.FindIndex(Jet.A319Windows().ToArray(),z=>Mathf.Abs(z-3.91f)<.01f);
        if(shade<0)throw new System.Exception("A319neo window station");
        jet.ToggleShade(shade);Advance();
        if(jet.ShadePosition(shade)!=1||jet.ShadePosition(shade+29)!=0)
            throw new System.Exception("A319neo shade independence");
        Shot("shade",new Vector3(-1.19f,.676f,3.796f),new Vector3(-2.245f,.396f,3.897f),65);
        jet.ToggleShade(shade);Advance();
        int found=0;
        for(int i=2;i<Neo19Seats.Capacity;i++){
            if(!Neo19Seats.HasTray(i))continue;
            Neo19Seats.Seat(i,out float x,out float z);
            var eye=new Vector3(x,.65f,Neo19Seats.Row(Neo19Seats.RowOf(i)+1)+.108f);
            var aim=new Vector3(x,.32f,z-.308f);
            if(!jet.FindTray(new Ray(eye,aim-eye),1,out int seat,out float d)||seat!=i||d>.95f)
                throw new System.Exception("A319neo tray target "+i+" picked "+seat);
            found++;
            if(i!=Neo19Seats.First(4))continue;
            Shot("seatback",eye,aim,80);
            jet.ToggleTray(i);Advance();
            if(jet.TrayPosition(i)!=1||jet.TrayPosition(i+1)!=0)throw new System.Exception("A319neo tray independence");
            Shot("table",eye,aim,80);
            jet.ToggleTray(i);Advance();
            if(jet.TrayPosition(i)!=0||jet.ShadePosition(shade)!=0)throw new System.Exception("A319neo cabin reset");
        }
        if(found!=138)throw new System.Exception("A319neo tray count "+found);
        foreach(float level in new[]{.18f,1f}){
            jet.SetCabinLevel(level);Advance();
            Shot(level<1?"dimmed":"bright",new Vector3(0,.886f,7.36f),new Vector3(0,.681f,14.82f),73);
        }
        Debug.Log("RVTEST A319neo 138 table picks, table and shade round trips via Pose");
    }

    static void Neo19DeckShots(Jet jet)
    {
        void Draw(string label){
            jet.DrawInstruments(116,1480,3.2f,3,7,248,119,1800,268,true,.69f,118250);
            Shot(label,new Vector3(-.42f,.172f,18.667f),new Vector3(-.344f,-.068f,19.242f),59);
        }
        jet.clFuelKgPerHour=952;
        jet.SelectCeoPage(Jet.Command.EcamFlight);
        Shot("switching",new Vector3(-.017f,-.102f,19.002f),new Vector3(0,-.36f,19.134f),31);
        Shot("captain-xfr",new Vector3(-.594f,.125f,18.845f),new Vector3(-.817f,-.124f,19.212f),34);
        Shot("isis",new Vector3(-.262f,.022f,18.883f),new Vector3(-.162f,-.15f,19.202f),31);
        Draw("normal");
        jet.Neo19Action(Jet.Command.Neo19TransferL,1);Draw("exchange");
        jet.Neo19Action(Jet.Command.Neo19TransferL,1);
        jet.Neo19Action(Jet.Command.Neo19EcamTransfer,-1);Draw("ecam-left");
        jet.Neo19Action(Jet.Command.Neo19EcamTransfer,1);
        jet.Neo19Action(Jet.Command.Neo19EcamTransfer,1);
        jet.DrawInstruments(116,1480,3.2f,3,7,248,119,1800,268,true,.69f,118250);
        Shot("ecam-right",new Vector3(.42f,.172f,18.667f),new Vector3(.344f,-.068f,19.242f),59);
        jet.Neo19Action(Jet.Command.Neo19EcamTransfer,-1);Draw("restored");
    }

    static void Neo19Surfaces(Jet jet)
    {
        var response=new JetModel.WingResponse();
        var parts=jet.root.GetComponentsInChildren<Transform>(true);
        var tabs=parts.Where(t=>t.name=="A319neo elevator").ToArray();
        var yaw=parts.Single(t=>t.name=="A319neo rudder");
        if(tabs.Length!=2)throw new System.Exception("A319neo elevator count");
        jet.SetLights(true,false,true,true,1);
        foreach(int sign in new[]{0,1,-1}){
            jet.Pose(sign,sign,sign,1,0,0,1,.46f,response,.02f);
            if(tabs.Any(e=>Mathf.Abs(Quaternion.Angle(e.localRotation,Quaternion.identity)-(sign==0?0:sign>0?30:15))>.05f)||
                Mathf.Abs(Quaternion.Angle(yaw.localRotation,Quaternion.identity)-Mathf.Abs(sign)*30)>.05f)
                throw new System.Exception("A319neo empennage travel");
            if(sign==0){
                Shot("approach",new Vector3(-36,-3.58f,35.13f),new Vector3(0,1.453f,4.14f),34);
                Shot("flaps",new Vector3(-12.74f,.97f,-1.52f),new Vector3(-8.68f,-.74f,3.62f),36);
            }
            if(sign==1)Shot("tail-travel",new Vector3(-14.14f,5.35f,-18.89f),new Vector3(0,4.25f,-9.55f),39);
        }
        var beams=jet.root.GetComponentsInChildren<Light>(true).Where(l=>l.name.StartsWith("A319neo logo beam")).ToArray();
        if(beams.Length!=2||beams.Any(l=>!l.enabled))throw new System.Exception("A319neo landing logo lights");
        jet.Pose(0,0,0,1,1,0,1,0,response,0);
        Shot("spoilers",new Vector3(-15.31f,2.08f,-.55f),new Vector3(-8.8f,-.26f,4.86f),34);
        jet.ResetContacts(0);
        for(int i=0;i<2;i++)jet.Pose(0,0,0,0,0,0,0,.66f,response,.02f);
        if(beams.Any(l=>l.enabled))throw new System.Exception("A319neo cruise logo lights");
        Shot("cruise",new Vector3(-36.5f,-11.17f,-25.32f),new Vector3(0,1.34f,4.14f),37);
        Debug.Log("RVTEST A319neo asymmetric elevators, rudder and logo lights");
    }

    static void CheckNeo19Flex(Jet jet,JetModel.WingResponse wings)
    {
        var tips=jet.root.GetComponentsInChildren<MeshFilter>().Where(m=>m.name=="Neo blended sharklet").ToArray();
        if(tips.Length!=2)throw new System.Exception("A319neo sharklet count");
        foreach(var tip in tips){
            int s=tip.transform.position.x<0?-1:1;
            var v=tip.sharedMesh.vertices;
            var root=tip.transform.TransformPoint(v[0]);
            var cap=tip.transform.TransformPoint(v[30]);
            float rise=root.y-Jet.NeoFoil(s,16.29f,0,1).y,target=s<0?wings.left:wings.right;
            if(Mathf.Abs(rise-target)>.018f||Mathf.Abs((cap-root).magnitude-(v[30]-v[0]).magnitude)>.0001f)
                throw new System.Exception("A319neo sharklet deformation "+rise+" / "+target);
            Debug.Log("RVTEST A319neo spar rise "+rise+" and loaded cap "+(cap.y-2.87f));
        }
    }
}
