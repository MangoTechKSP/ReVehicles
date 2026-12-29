using UnityEngine;
using UnityEditor;
using System.IO;
using System.Linq;
using UnityEngine.Rendering;
public static class Studio
{
    static readonly string dest=Path.GetFullPath(Path.Combine(Application.dataPath,"../../../Pics"));
    static Camera cam;
    static void Shot(string name,Vector3 eye,Vector3 aim,float fov)
    {
        cam.transform.position=eye;cam.transform.LookAt(aim);cam.fieldOfView=fov;
        var rt=new RenderTexture(1440,900,24){antiAliasing=4};
        cam.targetTexture=rt;cam.Render();RenderTexture.active=rt;
        var px=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);
        px.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);px.Apply();
        File.WriteAllBytes(Path.Combine(dest,"737-9-"+name+".png"),px.EncodeToPNG());
        Debug.Log("RVTEST "+name+" "+px.GetPixel(720,450));
        RenderTexture.active=null;cam.targetTexture=null;Object.DestroyImmediate(px);rt.Release();Object.DestroyImmediate(rt);
    }
    static void PaintChart(Jet jet)
    {
        const int w=680,h=254;
        var chart=new Texture2D(2*w,6*h,TextureFormat.RGB24,false);
        var rt=new RenderTexture(w,h,24){antiAliasing=4};
        cam.targetTexture=rt;
        cam.transform.position=new Vector3(-57,4,9);
        cam.transform.LookAt(new Vector3(0,2.8f,0));
        cam.fieldOfView=18.4f;
        int meshes=jet.root.GetComponentsInChildren<MeshFilter>(true).Length;
        for(int i=0;i<Jet.Schemes.Length;i++){
            jet.Repaint(i);
            cam.Render();RenderTexture.active=rt;
            chart.ReadPixels(new Rect(0,0,w,h),w*(i%2),h*(5-i/2),false);
        }
        chart.Apply();
        File.WriteAllBytes(Path.Combine(dest,"737-9-liveries.png"),chart.EncodeToPNG());
        RenderTexture.active=null;cam.targetTexture=null;
        Object.DestroyImmediate(chart);rt.Release();Object.DestroyImmediate(rt);
        jet.Repaint(0);
        if(meshes!=jet.root.GetComponentsInChildren<MeshFilter>(true).Length)throw new System.Exception("Livery rebuilt geometry");
        Debug.Log("RVTEST livery chart "+Jet.Schemes.Length+" schemes with stable mesh count");
    }
    static void Sun(Vector3 dir,float intensity,Color color)
    {
        var l=new GameObject().AddComponent<Light>();l.type=LightType.Directional;
        l.color=color;l.intensity=intensity;l.transform.forward=dir;l.shadows=intensity>.4f?LightShadows.Soft:LightShadows.None;
    }
    // A studio environment for brushed metals. Keep game lighting untouched.
    static void Reflections()
    {
        const int size=64;
        var cube=new Cubemap(size,TextureFormat.RGBA32,true);
        for(int face=0;face<6;face++){
            var pixels=new Color[size*size];
            for(int y=0;y<size;y++)for(int x=0;x<size;x++){
                float u=(x+.5f)*2/size-1,v=(y+.5f)*2/size-1;
                var d=new Vector3(u,v,1).normalized;
                float h=face==2?d.z:face==3?-d.z:-d.y;
                var horizon=new Color(.84f,.89f,.97f);
                var lower=new Color(.36f,.38f,.41f);
                var sky=new Color(.41f,.58f,.81f);
                pixels[y*size+x]=h<-.018f?lower:Color.Lerp(horizon,sky,Mathf.Sqrt(Mathf.Max(0,h)));
            }
            cube.SetPixels(pixels,(CubemapFace)face);
        }
        cube.Apply(true,true);
        RenderSettings.defaultReflectionMode=UnityEngine.Rendering.DefaultReflectionMode.Custom;
        RenderSettings.customReflection=cube;
        RenderSettings.reflectionIntensity=.76f;
    }
    public static void Run()
    {
        UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene);
        var aircraft=new GameObject("Preview host").transform;
        var jet=new Jet(aircraft);
        void Inventory(string name){
            var filters=jet.root.GetComponentsInChildren<MeshFilter>().Where(m=>m.GetComponent<Renderer>().enabled).ToArray();
            Debug.Log("RVTEST "+name+" meshes "+filters.Length+" tris "+filters.Sum(f=>f.sharedMesh.triangles.Length/3)+" submeshes "+filters.Sum(f=>f.sharedMesh.subMeshCount));
        }
        Inventory("outside");
        var bottom=Jet.CowlPoint(1.5f*Mathf.PI,1.135f,.95f,.119f);
        var shoulder=Jet.CowlPoint(1.5f*Mathf.PI+.38f,1.135f,.95f,.119f);
        if(Mathf.Abs(Jet.FanRadius-.8763f)>.0001f || Mathf.Abs(bottom.y+1.016f)>.001f ||
            shoulder.y<bottom.y || shoulder.y-bottom.y>.036f)throw new System.Exception("Nacelle profile");
        var nacelles=jet.root.GetComponentsInChildren<MeshFilter>().Where(m=>m.name=="LEAP-1B").ToArray();
        if(nacelles.Length!=2)throw new System.Exception("Twin nacelles");
        foreach(var m in nacelles){
            var floor=m.sharedMesh.vertices.Min(p=>m.transform.TransformPoint(p).y)+3.21f;
            if(floor<.46f||floor>.55f)throw new System.Exception("Nacelle ground margin");
            Debug.Log("RVTEST nacelle clearance "+floor+" fan diameter "+(2*Jet.FanRadius));
        }
        jet.Range(120,false);
        Inventory("distant");
        if(jet.root.GetComponentsInChildren<MeshRenderer>().Count(r=>r.enabled)!=2)throw new System.Exception("LOD not active");
        jet.Range(165,false);
        if(jet.root.GetComponentsInChildren<MeshRenderer>().Count(r=>r.enabled)!=2)throw new System.Exception("LOD hysteresis");
        jet.Range(125,true);
        Inventory("close restored");
        if(jet.root.Find("Cabin"))throw new System.Exception("Cabin built before entry");
        jet.ShowCabin(true);
        if(jet.switches.Count<15)throw new System.Exception("Not enough interactive controls");
        Inventory("empty cabin");
        jet.ConfigureView(true);
        Inventory("forward view");
        jet.ConfigureView(false);
        jet.ShowCabin(false);
        Inventory("outside after exit");
        jet.ShowCabin(true);
        jet.PanelState(0,.25f,0,0,true,true,false,"RUN");
        jet.SetLights(true,true,true,true,0);
        jet.Pose(0,0,0,.25f,0,0,0,.68f,new JetModel.WingResponse(),.02f);
        if(jet.root.GetComponentsInChildren<Light>(true).Count(l=>l.type==LightType.Spot&&l.enabled)!=2)
            throw new System.Exception("Taxi light gear interlock");
        jet.SetLights(false,false,false,true,1);
        jet.Pose(0,0,0,0,0,0,1,0,new JetModel.WingResponse(),.02f);
        jet.DrawInstruments(112,1524,3.8f,4,6,251,115,2000,267,true,.68f,118250);
        var fs=jet.root.GetComponentsInChildren<MeshFilter>();
        Bounds bounds=new Bounds(Vector3.zero,Vector3.zero);
        foreach(var m in fs)bounds.Encapsulate(m.GetComponent<Renderer>().bounds);
        Debug.Log("RVTEST bounds "+bounds.size.ToString("F3")+" renderers "+fs.Length+" triangles "+fs.Sum(m=>m.sharedMesh.triangles.Length/3)+" passes "+fs.Sum(m=>m.sharedMesh.subMeshCount));
        QualitySettings.shadows=ShadowQuality.All;QualitySettings.shadowDistance=100;
        Reflections();
        RenderSettings.ambientMode=AmbientMode.Trilight;
        RenderSettings.ambientSkyColor=new Color(.68f,.76f,.88f);
        RenderSettings.ambientEquatorColor=new Color(.52f,.56f,.61f);
        RenderSettings.ambientGroundColor=new Color(.34f,.36f,.41f);
        Sun(new Vector3(.55f,-1,-.6f),.62f,new Color(1,.93f,.81f));
        Sun(new Vector3(-.7f,-.32f,.52f),.23f,new Color(.75f,.89f,1));
        cam=new GameObject().AddComponent<Camera>();cam.nearClipPlane=.035f;
        cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.69f,.77f,.86f);
        var ground=GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.transform.position=Vector3.down*3.21f;ground.transform.localScale=Vector3.one*60;
        ground.GetComponent<Renderer>().sharedMaterial=new Material(Shader.Find("Standard")){color=new Color(.36f,.38f,.41f)};
        jet.ShowCabin(false);
        jet.Range(100,false);
        Shot("distance",new Vector3(-169,52,188),new Vector3(0,1,0),45);
        jet.Range(350,false);
        jet.ShowCabin(true);
        var checkWings=new JetModel.WingResponse();
        jet.Pose(0,0,0,0,0,0,1,0,checkWings,0);
        PaintChart(jet);
        var oleo=jet.root.Find("Nose gear/Oleo 0");
        var neutral=oleo.localPosition;
        jet.Contact(1,.18f,17,12);
        if(Mathf.Abs(oleo.localPosition.y-neutral.y-.18f)>.001f||Mathf.Abs(oleo.localEulerAngles.y-17)>.01f)throw new System.Exception("Nose suspension");
        jet.ResetContacts(.02f);
        if(oleo.Find("Wheel pair 0").localEulerAngles.x<30||Mathf.Abs(oleo.localPosition.y-neutral.y+.2f)>.001f)throw new System.Exception("Tire rollout or unloaded oleo");
        for(int i=0;i<3;i++)jet.Contact(i,0,i==1?12:0,0);
        Shot("gear",new Vector3(-2.25f,-2.16f,17.2f),new Vector3(0,-2.45f,15.2f),37);
        jet.Contact(1,0,0,0);
        Shot("apron",new Vector3(-34,11,37),new Vector3(0,1,0),34);
        Shot("nose",new Vector3(-8,.19f,22.8f),new Vector3(0,.07f,18.26f),32);
        Shot("galley",new Vector3(0,.77f,14.36f),new Vector3(0,.44f,15.73f),72);
        Shot("aft",new Vector3(0,.79f,-12.22f),new Vector3(0,.4f,-13.68f),72);
        Shot("inlet",new Vector3(-5.03f,-1.68f,8.48f),new Vector3(-5.03f,-1.68f,3.24f),39);
        Shot("exhaust",new Vector3(-8.99f,-1.44f,-3.73f),new Vector3(-5.03f,-1.67f,2),32);
        Shot("engine",new Vector3(-9,-.2f,10),new Vector3(-5,-1.6f,3),35);
        Shot("cabin",new Vector3(0,1.015f,-10.9f),new Vector3(0,.66f,8),68);
        Shot("bin",new Vector3(.03f,.861f,7.988f),new Vector3(-1.088f,1.284f,7.649f),55);
        Shot("seatback",new Vector3(.59f,.615f,5.224f),new Vector3(.712f,.425f,6.195f),61);
        Shot("window",new Vector3(-1.39f,.655f,1.376f),new Vector3(-2.31f,.46f,1.57f),67);
        Shot("premium",new Vector3(.12f,.9f,14.58f),new Vector3(-.55f,.45f,11.25f),68);
        jet.ConfigureView(true);
        jet.PanelState(0,.25f,0,0,true,true,false,"RUN");
        jet.SetLights(false,false,true,true,0);
        jet.Pose(0,0,0,.25f,0,0,0,.68f,new JetModel.WingResponse(),.02f);
        Shot("captain",new Vector3(-.52f,.79f,17.52f),new Vector3(-.43f,.36f,18.18f),84);
        Shot("overhead",new Vector3(0,.427f,17.275f),new Vector3(0,1.153f,17.297f),88);
        Shot("pedestal",new Vector3(.003f,.838f,17.197f),new Vector3(0,.035f,17.735f),57);
        jet.PanelState(.5f,.7f,0,0,true,true,false,"GEAR");
        jet.DrawInstruments(79,138,-3,5,3,255,82,300,257,false,.42f,118250);
        Shot("transit",new Vector3(-.19f,.425f,17.61f),new Vector3(0,.256f,18.08f),38);
        jet.PanelState(0,.25f,0,0,true,true,false,"RUN");
        jet.DrawInstruments(112,1524,3.8f,4,6,251,115,2000,267,true,.68f,118250);
        Shot("mcp",new Vector3(-.109f,.575f,17.533f),new Vector3(-.012f,.408f,18.038f),52);
        Shot("deck",new Vector3(0,.76f,17.19f),new Vector3(0,.245f,18.17f),73);
        jet.ConfigureView(false);
        jet.SetLights(false,false,false,true,1);
        jet.Pose(0,0,0,0,0,0,1,0,new JetModel.WingResponse(),0);
        var wings=new JetModel.WingResponse();
        jet.Pose(0,0,0,0,0,1,1,0,wings,0);
        var neutralDoors=new Vector3[4];
        jet.SetEntries(0,0,0,0);
        jet.Pose(0,0,0,0,0,0,1,0,wings,0);
        for(int k=0;k<4;k++)neutralDoors[k]=jet.DoorPosition(k);
        for(int k=0;k<4;k++)for(int t=0;t<=100;t++){
            float f=1-Mathf.Abs(t-50)/50f;
            jet.SetEntries(k==0?f:0,k==1?f:0,k==2?f:0,k==3?f:0);
            jet.Pose(0,0,0,0,0,f,1,0,wings,0);
            for(int j=0;j<4;j++){
                float moved=(jet.DoorPosition(j)-neutralDoors[j]).magnitude;
                if((k!=j||f==0)&&moved>.0001f)throw new System.Exception("Unexpected leaf motion");
                if(k==j&&f==1&&moved<1)throw new System.Exception("Door obstructs opening");
            }
        }
        Debug.Log("RVTEST four independent doors at 404 poses");
        jet.SetEntries(1,0,0,0);
        jet.Pose(0,0,0,0,0,1,1,0,wings,0);
        Shot("entry",new Vector3(-5,1.35f,13.6f),new Vector3(-1.3f,.4f,15.18f),48);
        jet.SetEntries(0,0,0,0);
        jet.Pose(0,0,0,0,0,0,1,0,wings,0);
        Shot("vestibule",new Vector3(.14f,.58f,14.81f),new Vector3(-1.59f,.46f,15),69);
        var tips=jet.root.GetComponentsInChildren<Transform>().Where(t=>t.name=="Advanced technology tip").OrderBy(t=>t.position.x).ToArray();
        if(tips.Length!=2)throw new System.Exception("Wingtip count");
        Vector3 Tip(int index){
            var tf=tips[index];var mesh=tf.GetComponent<MeshFilter>().sharedMesh;
            return tf.TransformPoint(mesh.vertices[0]);
        }
        var port=Tip(0);var starboard=Tip(1);
        float lastZ=oleo.position.z;
        for(int i=0;i<=80;i++){
            float extension=1-i/80f;
            jet.Pose(0,0,0,0,0,0,extension,0,wings,.1f);
            if(i<60 && oleo.position.z<lastZ-.002f)throw new System.Exception("Nose gear moved aft");
            lastZ=oleo.position.z;
        }
        if(oleo.gameObject.activeInHierarchy || oleo.position.z<16.9f ||
            Quaternion.Angle(Quaternion.identity,jet.root.Find("Nose bay 1").localRotation)>.01f)
            throw new System.Exception("Gear or bay closure");
        Debug.Log("RVTEST forward retraction and bay closure at 81 positions");
        for(int i=0;i<160;i++){
            wings.Step(1160,-740,.02f);
            jet.Pose(.45f,.3f,.4f,.85f,.58f,0,0,.6f,wings,.02f);
        }
        float portRise=Tip(0).y-port.y,starboardRise=Tip(1).y-starboard.y;
        Debug.Log("RVTEST measured wingtip rise "+portRise+" / "+starboardRise);
        if(Mathf.Abs(portRise-wings.left)>.04f || Mathf.Abs(starboardRise-wings.right)>.04f)
            throw new System.Exception("Visual bend diverges from wing load");
        Debug.Log("RVTEST tip response "+wings.left+" / "+wings.right);
        if(Mathf.Abs(jet.DoorPosition(0).z-15)>.001f)throw new System.Exception("Door did not return");
        jet.ShowCabin(false);
        ground.SetActive(false);
        Shot("stowed",new Vector3(-4,-4.5f,18.72f),new Vector3(0,-1.68f,16.25f),46);
        Shot("controls",new Vector3(-24,12,-28),new Vector3(0,.6f,0),47);
    }
}
