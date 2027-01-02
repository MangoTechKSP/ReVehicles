using UnityEngine;
using UnityEditor;
using System.IO;
using System.Linq;
using UnityEngine.Rendering;
public static partial class Studio
{
    static readonly string dest=Path.GetFullPath(System.Environment.GetEnvironmentVariable("RV_PREVIEW_OUTPUT")??Path.Combine(Application.dataPath,"../../../Pics"));
    static Camera cam;
    static string prefix="737-9-";
    static bool checksOnly;
    static void Shot(string name,Vector3 eye,Vector3 aim,float fov)
    {
        cam.transform.position=eye;cam.transform.LookAt(aim,name=="steep-key"?Vector3.back:Vector3.up);cam.fieldOfView=fov;
        if(checksOnly&&!(passageImages&&(name.StartsWith("door-")||name.StartsWith("locker-")||prefix=="A321XLR-")))return;
        var filter=System.Environment.GetEnvironmentVariable("RV_PREVIEW_SHOTS");
        if(!string.IsNullOrWhiteSpace(filter)){
            var views=filter.Split(',');
            if(!views.Contains(name)&&!views.Contains(prefix+name))return;
        }
        var rt=new RenderTexture(1440,900,24){antiAliasing=4};
        cam.targetTexture=rt;cam.Render();RenderTexture.active=rt;
        var px=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);
        px.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);px.Apply();
        File.WriteAllBytes(Path.Combine(dest,prefix+name+".png"),px.EncodeToPNG());
        Debug.Log("RVTEST "+name+" "+px.GetPixel(720,450));
        RenderTexture.active=null;cam.targetTexture=null;Object.DestroyImmediate(px);rt.Release();Object.DestroyImmediate(rt);
    }
    static void PaintChart(Jet jet)
    {
        const int w=680,h=254;
        if(checksOnly){
            int count=jet.root.GetComponentsInChildren<MeshFilter>(true).Length;
            for(int i=0;i<Jet.Schemes.Length;i++)jet.Repaint(i);
            jet.Repaint(0);
            if(count!=jet.root.GetComponentsInChildren<MeshFilter>(true).Length)
                throw new System.Exception("Livery rebuilt geometry");
            Debug.Log("RVTEST livery selection "+Jet.Schemes.Length+" schemes with stable mesh count");
            return;
        }
        var chart=new Texture2D(2*w,6*h,TextureFormat.RGB24,false);
        var rt=new RenderTexture(w,h,24){antiAliasing=4};
        cam.targetTexture=rt;
        cam.transform.position=jet.jumbo?new Vector3(-94,6,12):(jet.plainNg||jet.shortBus)?new Vector3(-54,4,8):new Vector3(-57,4,9);
        cam.transform.LookAt(new Vector3(0,2.8f,jet.original?5.795f:jet.six?5.44f:jet.clSeries?21.06f-.5f*(jet.cl500?31.01f:jet.cl400?36.40f:33.40f):jet.a318?5.335f:jet.a319?4.14f:jet.seven?4.245f:0));
        cam.fieldOfView=jet.jumbo?18.5f:jet.original||jet.six||jet.cl500?15.5f:jet.cl300?16.5f:jet.longBus?20.2f:18.4f;
        int meshes=jet.root.GetComponentsInChildren<MeshFilter>(true).Length;
        for(int i=0;i<Jet.Schemes.Length;i++){
            jet.Repaint(i);
            cam.Render();RenderTexture.active=rt;
            chart.ReadPixels(new Rect(0,0,w,h),w*(i%2),h*(5-i/2),false);
        }
        chart.Apply();
        File.WriteAllBytes(Path.Combine(dest,prefix+"liveries.png"),chart.EncodeToPNG());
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
    public static void A318Only()
    {
        UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene);
        AirbusStudio(SetupScene(),false,true,false,false,true);
    }
    public static void A318ChecksOnly()
    {
        checksOnly=true;
        try{A318Only();}finally{checksOnly=false;}
    }
    public static void A318AndChecks()
    {
        A318Only();
        checksOnly=true;
        try{OriginalAndChecks();}finally{checksOnly=false;}
    }
    public static void A319Only()
    {
        UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene);
        AirbusStudio(SetupScene(),false,true,true);
    }
    public static void A319ChecksOnly()
    {
        checksOnly=true;
        try{A319Only();}finally{checksOnly=false;}
    }
    public static void A319AndChecks()
    {
        A319Only();
        checksOnly=true;
        try{SevenOnly();PreviousAircraft();}finally{checksOnly=false;}
    }
    public static void ErOnly()=>BoeingStudio(Airliner.B739);
    public static void ErChecksOnly()
    {
        checksOnly=true;
        try{ErOnly();}finally{checksOnly=false;}
    }
    public static void ErAndChecks()
    {
        ErOnly();
        checksOnly=true;
        try{A319Only();SevenOnly();PreviousAircraft();}finally{checksOnly=false;}
    }
    public static void ClassicOnly()
    {
        UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene);
        AirbusStudio(SetupScene(),false,true,false,true);
    }
    public static void ClassicChecksOnly()
    {
        checksOnly=true;
        try{ClassicOnly();}finally{checksOnly=false;}
    }
    public static void ClassicAndChecks()
    {
        ClassicOnly();
        checksOnly=true;
        try{ErOnly();A319Only();SevenOnly();PreviousAircraft();}finally{checksOnly=false;}
    }
    public static void ClFamily()
    {
        FiveOnly();
        FourOnly();
        ClOnly();
    }
    public static void OriginalOnly()=>BoeingStudio(Airliner.B732);
    public static void OriginalChecksOnly()
    {
        checksOnly=true;
        try{OriginalOnly();}finally{checksOnly=false;}
    }
    public static void OriginalAndChecks()
    {
        OriginalOnly();
        checksOnly=true;
        try{SixAndChecks();}finally{checksOnly=false;}
    }
    public static void SixOnly()=>BoeingStudio(Airliner.B736);
    public static void SixChecksOnly()
    {
        checksOnly=true;
        try{SixOnly();}finally{checksOnly=false;}
    }
    public static void SixAndChecks()
    {
        SixOnly();
        checksOnly=true;
        try{FiveAndChecks();}finally{checksOnly=false;}
    }
    public static void FiveOnly()=>BoeingStudio(Airliner.B735);
    public static void FiveChecksOnly()
    {
        checksOnly=true;
        try{FiveOnly();}finally{checksOnly=false;}
    }
    public static void FiveAndChecks()
    {
        FiveOnly();
        checksOnly=true;
        try{FourAndChecks();}finally{checksOnly=false;}
    }
    public static void FourOnly()=>BoeingStudio(Airliner.B734);
    public static void FourChecksOnly()
    {
        checksOnly=true;
        try{FourOnly();}finally{checksOnly=false;}
    }
    public static void FourAndChecks()
    {
        FourOnly();
        checksOnly=true;
        try{ClAndChecks();}finally{checksOnly=false;}
    }
    public static void ClOnly()=>BoeingStudio(Airliner.B733);
    public static void ClChecksOnly()
    {
        checksOnly=true;
        try{ClOnly();}finally{checksOnly=false;}
    }
    public static void ClAndChecks()
    {
        ClOnly();
        checksOnly=true;
        try{ClassicAndChecks();}finally{checksOnly=false;}
    }
    static void PilotImages(Jet jet)
    {
        CheckPilotMaterials(jet);
        CheckPassage(jet);
        if(jet.maxPanel){
            VerifyDualVhf(jet);
            var sends=jet.switches.Where(k=>k.action==Jet.Command.Send).ToArray();
            if(sends.Length!=2||sends[0].Center.x*sends[1].Center.x>=0||
               jet.switches.Any(k=>k.action==Jet.Command.RadioDown||k.action==Jet.Command.RadioUp))
                throw new System.Exception("MAX CDU and EFIS click regions");
            for(int i=(int)Jet.Command.Rmp1Mhz;i<=(int)Jet.Command.Rmp2Tx;i++){
                var knob=jet.switches.Single(k=>(int)k.action==i);
                if(knob.Center.z>17.41f||knob.Center.z<17.21f||knob.Center.y>.17f)
                    throw new System.Exception("MAX VHF action outside pedestal");
            }
            Shot("vhf",new Vector3(0,.546f,17.21f),new Vector3(0,.12f,17.312f),36);
            Shot("clearance",new Vector3(-.233f,.288f,17.759f),new Vector3(-.302f,.024f,17.985f),46);
        }
        if(checksOnly)return;
        // The live camera restores the cabin as soon as it turns aft.
        jet.ConfigureView(false);
        var d=jet.DeckOffset;
        Shot("pilot-seat",d+new Vector3(-.096f,.706f,17.931f),d+new Vector3(-.53f,.337f,17.27f),72);
        Shot("pilot-cloth",d+new Vector3(-.356f,.498f,17.56f),d+new Vector3(-.505f,.38f,17.205f),42);
        Shot("pilot-base",d+new Vector3(-.891f,-.184f,17.833f),d+new Vector3(-.55f,-.234f,17.327f),57);
        jet.passage.Toggle();jet.passage.Step(1,false,0,0);jet.PoseDeckDoor();
        Shot("pilot-rear",d+new Vector3(-.054f,.573f,16.714f),d+new Vector3(-.51f,.404f,17.18f),81);
        jet.passage.Toggle();jet.passage.Step(1,false,0,0);jet.PoseDeckDoor();
        jet.ConfigureView(true);
    }
    static void CheckPilotMaterials(Jet jet)
    {
        int surfaces=0,points=0,texels=0;
        foreach(var filter in jet.root.GetComponentsInChildren<MeshFilter>(true)){
            var mr=filter.GetComponent<MeshRenderer>();
            if(!mr)continue;
            var materials=mr.sharedMaterials;
            for(int j=0;j<materials.Length;j++){
                var material=materials[j];
                if(!material||!material.mainTexture)continue;
                string key=material.mainTexture.name;
                if(key!="Crew sheepskin"&&key!="Crew moquette"&&key!="Harness twill"&&key!="Armrest leather")continue;
                // Passenger trim may share the same leather texture.
                // Count only the three named flight-deck materials.
                if(material.name!=key)continue;
                if(key.StartsWith("Crew ")&&key!=(jet.neo?"Crew moquette":"Crew sheepskin"))
                    throw new System.Exception("Wrong pilot cover for "+prefix);
                var tile=material.mainTexture as Texture2D;
                var relief=material.GetTexture("_BumpMap") as Texture2D;
                if(!tile||!relief||tile.width!=relief.width||tile.height!=relief.height||
                   tile.mipmapCount<8||tile.mipmapCount!=relief.mipmapCount||tile.isReadable||relief.isReadable||
                   tile.wrapMode!=TextureWrapMode.Repeat||tile.filterMode!=FilterMode.Trilinear||
                   !material.IsKeywordEnabled("_NORMALMAP"))
                    throw new System.Exception("Incomplete seat maps "+key);
                texels+=tile.width*tile.height*2;
                var mesh=filter.sharedMesh;
                var uv=mesh.uv;var tangents=mesh.tangents;var normals=mesh.normals;
                var bounds=new Bounds();int n=0;
                foreach(int index in mesh.GetTriangles(j).Distinct()){
                    Vector3 t=tangents[index],normal=normals[index];
                    if(!(Mathf.Abs(t.sqrMagnitude-1)<.002f&&Mathf.Abs(normal.sqrMagnitude-1)<.002f&&
                       Mathf.Abs(Vector3.Dot(t,normal))<.002f&&Mathf.Abs(uv[index].x)<200&&Mathf.Abs(uv[index].y)<200))
                        throw new System.Exception("Bad textile basis "+key+" "+index+" "+t+" "+normal+" "+uv[index]);
                    if(n++==0)bounds=new Bounds(uv[index],Vector3.zero);
                    else bounds.Encapsulate(uv[index]);
                }
                if(n<200||bounds.size.x<.8f||bounds.size.y<.95f)throw new System.Exception("Missing seat UV range "+key);
                surfaces++;points+=n;
            }
        }
        if(surfaces!=3||texels!=1114112)throw new System.Exception("Expected three seat materials "+surfaces+" "+texels);
        Debug.Log("RVTEST "+prefix+" crew chair basis "+points+" vertices, 3 materials, 6 mipmapped tiles");
    }
    public static void SeatStudy()
    {
        foreach(var type in new[]{Airliner.Max9,Airliner.A320Neo,Airliner.A319Neo}){
            UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene);
            var ramp=SetupScene();
            var jet=new Jet(null,type);
            prefix=jet.a319n?"A319neo-":jet.neo?"A320neo-":"737-9-";
            Debug.Log("RVTEST begin "+prefix);
            ramp.SetActive(false);
            jet.Pose(0,0,0,0,0,0,1,0,new JetModel.WingResponse(),0);
            jet.SetLights(false,false,true,true,0);
            jet.PanelState(1,0,0,0,false,true,true,"CUTOFF");
            jet.DrawInstruments(116,1480,3.2f,3,7,248,119,1800,268,true,.69f,118250);
            PilotImages(jet);
            if(jet.neo){
                VerifyDualVhf(jet);
                Shot("deck",new Vector3(0,.441f,18.17f),new Vector3(0,-.142f,19.33f),78);
                Neo19DeckShots(jet);
            }
        }
    }
    public static void Run()
    {
        Study757();
        Study753();
        Study763();
        Study762();
        Study77w();
        Study772();
        Study789();
        Study788();
        Study78X();
        Study333();
        JumboOnly();
        IntercontinentalStudy();
        XlrOnly();
        FourOnly();
        PreviousAircraft();
        ClOnly();
        ClassicOnly();
        ErOnly();
        A319Only();
        SevenOnly();
        OriginalOnly();
        FiveOnly();
        SixOnly();
        A318Only();
        Neo19Only();
    }
    public static void SevenAndChecks()
    {
        SevenOnly();
        checksOnly=true;
        try{PreviousAircraft();}finally{checksOnly=false;}
    }
    static void PreviousAircraft()
    {
        CeoOnly();
        BoeingStudio(Airliner.B738);
        EightOnly();
        BoeingStudio(Airliner.Max9);
    }
    public static void EightOnly()=>BoeingStudio(Airliner.Max8);
    public static void SevenOnly()=>BoeingStudio(Airliner.B737);
    public static void NgOnly()=>BoeingStudio(Airliner.B738);
    public static void CeoOnly()
    {
        UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene);
        AirbusStudio(SetupScene(),false,true);
    }
    public static void AcfOnly()
    {
        UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene);
        AirbusStudio(SetupScene(),true);
    }
    static GameObject SetupScene()
    {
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
        return ground;
    }
    static void VerifyDoors(Jet jet)
    {
        var wings=new JetModel.WingResponse();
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
    }
    static void BoeingStudio(Airliner type)
    {
        bool original=type==Airliner.B732,six=type==Airliner.B736,five=type==Airliner.B735,four=type==Airliner.B734,cl=JetModel.Vintage(type),er=type==Airliner.B739,seven=cl||JetModel.PlainNg(type),ng=JetModel.IsNg(type),eight=JetModel.ShortBoeing(type);
        prefix=original?"737-200-":six?"737-600-":five?"737-500-":four?"737-400-":cl?"737-300-":er?"737-900ER-":seven?"737-700-":ng?"737-800-":eight?"737-8-":"737-9-";
        Debug.Log("RVTEST begin "+prefix);
        UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene);
        var aircraft=new GameObject("Preview host").transform;
        var jet=new Jet(aircraft,type);
        float wing=original?7.61f:six?7.79f:five?7.87f:four?4.69f:cl?6.50f:er?1.90f:seven?6.27f:eight?3.27f:1.73f,main=original?5.72f:six?5.74f:five?5.98f:four?2.78f:cl?4.60f:seven?4.37f:eight?1.37f:-.2f;
        var engineOffset=six?new Vector3(0,-.025f,4.52f):er?Vector3.back*1.37f:seven?new Vector3(0,-.025f,3):Vector3.zero;
        float aft=original?10.79f:six||five?10.41f:four?4.98f:er?-.45f:seven?8.02f:eight?2.18f:0;
        var shift=Vector3.forward*wing;
        void Inventory(string name){
            var filters=jet.root.GetComponentsInChildren<MeshFilter>().Where(m=>m.GetComponent<Renderer>().enabled).ToArray();
            Debug.Log("RVTEST "+name+" meshes "+filters.Length+" tris "+filters.Sum(f=>f.sharedMesh.triangles.Length/3)+" submeshes "+filters.Sum(f=>f.sharedMesh.subMeshCount));
        }
        Inventory("outside");
        if(!cl)VerifyBoeingCovers(jet);
        if(er)VerifyErHulls(jet);
        if(seven&&!cl)VerifySevenHulls(jet);
        var bottom=Jet.CowlPoint(1.5f*Mathf.PI,1.135f,.95f,.119f);
        var shoulder=Jet.CowlPoint(1.5f*Mathf.PI+.38f,1.135f,.95f,.119f);
        if(Mathf.Abs(Jet.FanRadius-.8763f)>.0001f || Mathf.Abs(bottom.y+1.016f)>.001f ||
            shoulder.y<bottom.y || shoulder.y-bottom.y>.036f)throw new System.Exception("Nacelle profile");
        string engine=original?"JT8D-17":six?"CFM56-7B22":four?"CFM56-3B2":cl?"CFM56-3B1":er?"CFM56-7B27":seven?"CFM56-7B24":ng?"CFM56-7B26":"LEAP-1B";
        var nacelles=jet.root.GetComponentsInChildren<MeshFilter>().Where(m=>m.name==engine).ToArray();
        if(original)VerifyOriginal(jet,nacelles);
        else if(cl)VerifyCl(jet,nacelles);
        if(ng)VerifyCfm(jet,nacelles);
        if(nacelles.Length!=2)throw new System.Exception("Twin nacelles");
        foreach(var m in nacelles){
            var floor=m.sharedMesh.vertices.Min(p=>m.transform.TransformPoint(p).y)+(ng||cl?3.2f:3.21f);
            if(floor<.46f||floor>(ng?.64f:.55f))throw new System.Exception("Nacelle ground margin");
            Debug.Log("RVTEST nacelle clearance "+floor+" fan diameter "+(2*(original?Jet.OriginalFanRadius:cl?Jet.ClFanRadius:ng?Jet.NgFanRadius:Jet.FanRadius)));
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
        if(eight||er){
            var materials=jet.root.GetComponentsInChildren<MeshRenderer>(true).SelectMany(r=>r.sharedMaterials).Distinct().ToArray();
            jet.CabinLighting(true);
            var before=materials.Select(m=>m.HasProperty("_EmissionColor")?m.GetColor("_EmissionColor"):Color.black).ToArray();
            jet.CabinLighting(false);
            int changed=materials.Where((m,i)=>m.HasProperty("_EmissionColor")&&m.GetColor("_EmissionColor")!=before[i]).Count();
            if(changed<(ng||cl?3:4))throw new System.Exception("Cabin light controls merged into static palette");
            Debug.Log("RVTEST "+prefix+"dynamic light materials "+changed);
            jet.CabinLighting(true);
        }
        if(jet.switches.Count<15)throw new System.Exception("Not enough interactive controls");
        Inventory("empty cabin");
        Debug.Log("RVTEST "+prefix+"registered controls "+jet.switches.Count);
        jet.ConfigureView(true);
        Inventory("forward view");
        if(er||six){
            string name=six?"737-600":"737-900ER";
            var tables=jet.root.Find("Cabin/"+name+" folding tables");
            var shades=jet.root.Find("Cabin/"+name+" sliding shades");
            if(!tables||!shades||tables.gameObject.activeInHierarchy||shades.gameObject.activeInHierarchy)
                throw new System.Exception("Forward cabin culling failed");
            jet.ConfigureView(false);
            if(!tables.gameObject.activeInHierarchy||!shades.gameObject.activeInHierarchy)
                throw new System.Exception("Tables and shades not restored");
        }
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
        if(original){
            Bounds exact=new Bounds(Vector3.zero,Vector3.zero);
            foreach(var m in fs){
                Bounds b=new Bounds(m.transform.TransformPoint(m.sharedMesh.vertices[0]),Vector3.zero);
                foreach(var v in m.sharedMesh.vertices)b.Encapsulate(m.transform.TransformPoint(v));
                exact.Encapsulate(b);
                if(b.min.y< -3.203f||b.min.z< -9.47f||b.max.y>8.091f||b.max.z>21.061f)
                    Debug.Log("RVTEST B732 extremum "+m.name+" "+b.min.ToString("F4")+" "+b.max.ToString("F4"));
            }
            Debug.Log("RVTEST B732 exact bounds "+exact.size.ToString("F4"));
            bounds=exact;
        }
        var wheels=jet.root.GetComponentsInChildren<Transform>(true).Where(t=>t.name.StartsWith("Oleo ")).ToArray();
        if(wheels.Length!=3)throw new System.Exception("Three wheel pairs required");
        foreach(var leg in wheels){
            float expected=leg.name=="Oleo 0"?JetModel.NoseStation(type):main;
            if(Mathf.Abs(leg.position.z-expected)>.001f)throw new System.Exception("Axle station mismatch");
        }
        if(cl&&Mathf.Abs(bounds.size.y-(original?11.29f:11.11f))>.014f)throw new System.Exception("CL height");
        if(ng&&Mathf.Abs(bounds.size.y-(seven?12.57f:12.55f))>.016f)throw new System.Exception("NG fin height");
        if(Mathf.Abs(bounds.size.z-(original?30.53f:six?31.24f:five?31.01f:four?36.40f:cl?33.40f:seven?33.63f:eight?39.47f:42.11f))>.02f||Mathf.Abs(bounds.size.x-(original?28.35f:cl?28.88f:seven?34.32f:ng?35.79f:35.92f))>(ng?.02f:.085f))
            throw new System.Exception("Boeing envelope mismatch");
        foreach(var n in nacelles){
            float lip=n.sharedMesh.vertices.Max(v=>n.transform.TransformPoint(v).z);
            if(Mathf.Abs(21.06f-lip-(original?11.46f:six?8.84f:five?9.35f:four?12.55f:cl?11:er?14.73f:seven?10.36f:ng?13.36f:eight?13:14.58f))>(ng?.01f:.14f))throw new System.Exception("Intake station "+lip);
        }
        for(int k=0;k<4;k++){
            float expected=original?new[]{16.03f,-2.21f,16.30f,-2.21f}[k]:six||five?new[]{16.03f,-2.59f,16.30f,-2.59f}[k]:four?new[]{16.03f,-8.02f,16.30f,-8.02f}[k]:er?new[]{16.03f,-13.45f,16.30f,-13.45f}[k]:seven?new[]{16.03f,-4.98f,16.30f,-4.98f}[k]:k%2==1?(eight?-10.82f:-13):eight?(k==0?16.03f:16.39f):15;
            if(seven||er){
                int side=k<2?-1:1;
                if(Mathf.Abs(jet.OpeningHeight(side,expected)-(k<2?1.83f:1.65f))>.001f||
                   Mathf.Abs(2*jet.DoorHalf(side,expected)-(k==0||cl&&!original&&k==1?.86f:.76f))>.001f)
                    throw new System.Exception("Incorrect passenger/service aperture");
            }
            if(Mathf.Abs(jet.DoorPosition(k).z-expected)>.0001f)throw new System.Exception("Door station mismatch");
        }
        if(original){
            var windows=Jet.OriginalWindows().ToArray();
            if(windows.Length!=32||windows.Count(z=>Mathf.Abs(z-7.44f)<.001f)!=1||
               windows.Zip(windows.Skip(1),(a,b)=>b-a).Any(d=>Mathf.Abs(d-.508f)>.0001f))
                throw new System.Exception("737-200 glazing");
            Debug.Log("RVTEST B732 32 panes per side, single overwing exit");
        }else if(six){
            var windows=Jet.SixWindows().ToArray();
            if(windows.Length!=31||windows.Count(z=>Mathf.Abs(z-7.70f)<.001f)!=1||
               windows.Zip(windows.Skip(1),(a,b)=>b-a).Count(d=>Mathf.Abs(d-1.016f)<.001f)!=1||
               windows.Any(z=>z<-.937f||z>14.813f))throw new System.Exception("737-600 glazing");
            Debug.Log("RVTEST B736 31 glazed frames per side, single hatch, forward blank");
        }else if(five){
            var windows=jet.ClWindows().ToArray();
            if(windows.Length!=29||windows.Count(z=>Mathf.Abs(z-7.83f)<.001f)!=1||
                windows.Zip(windows.Skip(1),(a,b)=>b-a).Count(z=>Mathf.Abs(z-1.016f)<.001f)!=1||
                windows.Any(z=>z<-.31f||z>14.44f))throw new System.Exception("737-500 frame selection");
            if(jet.root.Find("737-400 tail skid shoe")||jet.root.Find("737-400 tail skid fairing"))
                throw new System.Exception("Skid on short Classic");
            Debug.Log("RVTEST 737-500 29 glazed bays on each side, one clear exit, no tail skid");
        }else if(four){
            var windows=jet.ClWindows().ToArray();
            var pitches=windows.Zip(windows.Skip(1),(a,b)=>b-a).ToArray();
            if(windows.Length!=40||pitches.Count(p=>Mathf.Abs(p-1.016f)<.001f)!=2||
               pitches.Count(p=>Mathf.Abs(p-.508f)<.001f)!=37||
               new[]{4.714f,5.222f,5.73f}.Any(p=>windows.Count(z=>Mathf.Abs(z-p)<.001f)!=1))
                throw new System.Exception("737-400 Type III window pattern");
            Debug.Log("RVTEST four door apertures, 40 windows per side including two separated exits");
        }else if(seven){
            var windows=Jet.SevenWindows().ToArray();
            if(windows.Length!=35||windows.Count(z=>Mathf.Abs(z-6.20f)<.001f)!=1||
               windows.Zip(windows.Skip(1),(a,b)=>b-a).Any(d=>d<.5079f))
                throw new System.Exception("737-700 window stations");
            Debug.Log("RVTEST four door apertures, 35 windows per side including single exit");
        }
        Debug.Log("RVTEST "+prefix+"wheelbase "+(JetModel.NoseStation(type)-main)+" and entry stations passed");
        var ground=SetupScene();
        jet.ShowCabin(false);
        jet.Range(100,false);
        if(!cl)Shot("distance",new Vector3(-169,52,188),new Vector3(0,1,0),45);
        jet.Range(350,false);
        jet.ShowCabin(true);
        var checkWings=new JetModel.WingResponse();
        jet.Pose(0,0,0,0,0,0,1,0,checkWings,0);
        SweepHighLift(jet);
        VerifyLinks(jet);
        PaintChart(jet);
        var oleo=jet.root.Find("Nose gear/Oleo 0");
        var neutral=oleo.localPosition;
        jet.Contact(1,.18f,17,12);
        if(Mathf.Abs(oleo.localPosition.y-neutral.y-.18f)>.001f||Mathf.Abs(oleo.localEulerAngles.y-17)>.01f)throw new System.Exception("Nose suspension");
        jet.ResetContacts(.02f);
        if(oleo.Find("Wheel pair 0").localEulerAngles.x<30||Mathf.Abs(oleo.localPosition.y-neutral.y+.2f)>.001f)throw new System.Exception("Tire rollout or unloaded oleo");
        for(int i=0;i<3;i++)jet.Contact(i,0,i==1?12:0,0);
        Shot("gear",new Vector3(-1.874f,-2.719f,19.464f),new Vector3(0,-2.39f,16.97f),35);
        Shot("main-gear",new Vector3(-4.785f,-2.476f,main-2.73f),new Vector3(-2.86f,-2.1f,main),43);
        if(er)Shot("wheel-cover",new Vector3(-4.98f,-2.42f,main-.55f),new Vector3(-3.22f,-2.35f,main),51);
        jet.Contact(1,0,0,0);
        if(original)Shot("apron",new Vector3(-29,7.45f,34),new Vector3(0,1,5.795f),31);
        else if(six)Shot("apron",new Vector3(-32,8.4f,37),new Vector3(0,1,5.44f),31);
        else if(five)Shot("apron",new Vector3(-28,8,35),new Vector3(0,1,5.555f),31);
        else if(four)Shot("apron",new Vector3(-32,9,36),new Vector3(0,1,2.86f),32);
        else if(seven)Shot("apron",new Vector3(-31,9,35),new Vector3(0,1,4.245f),31);
        else Shot("apron",new Vector3(-34,11,37),new Vector3(0,1,0),34);
        Shot("nose",new Vector3(-8,.19f,22.8f),new Vector3(0,.07f,18.26f),32);
        if(er||cl)CompareNose(jet);
        if(original)Shot("profile",new Vector3(-44,1.5f,5.795f),new Vector3(0,2.02f,5.795f),30);
        else if(six)Shot("profile",new Vector3(-45,1.42f,5.44f),new Vector3(0,2.1f,5.44f),30);
        else if(five)Shot("profile",new Vector3(-45,1.42f,5.555f),new Vector3(0,2.1f,5.555f),30);
        else if(four)Shot("profile",new Vector3(-52,1.42f,2.86f),new Vector3(0,2.1f,2.86f),30);
        else if(seven)Shot("profile",new Vector3(-49,1.42f,4.245f),new Vector3(0,2.1f,4.245f),30);
        else Shot("profile",new Vector3(-51,1.42f,eight?1.325f:0),new Vector3(0,2.1f,eight?1.325f:0),34);
        if(eight||er){
            Shot("belly",new Vector3(6,-3.13f,21.67f),new Vector3(0,-1.365f,17.35f),36);
            Shot("cargo",new Vector3(9,-1.4f,17.1f),new Vector3(1.76f,-.073f,13.91f),41);
            if(seven){
                Shot("exits",new Vector3(-6.45f,2.18f,original?6.26f:six?6.57f:five?6.69f:four?4:4.84f),new Vector3(-1.82f,.276f,original?7.44f:six?7.70f:five?7.83f:four?5.222f:6.20f),36);
                Shot("probes",new Vector3(-3.12f,-.1f,20.36f),new Vector3(-1.21f,-.29f,19.39f),31);
                Shot("service",new Vector3(5.76f,.69f,17.11f),new Vector3(1.57f,.31f,16.30f),41);
            }
            else if(er){
                Shot("exits",new Vector3(-6.85f,2.18f,1.63f),new Vector3(-1.82f,.276f,2.23f),37);
                Shot("mid-exit",new Vector3(-5.36f,.421f,-6.32f),new Vector3(-1.82f,.365f,-5.60f),39);
                Shot("probes",new Vector3(-3.12f,-.1f,20.36f),new Vector3(-1.21f,-.29f,19.39f),31);
                Shot("service",new Vector3(5.76f,.69f,17.11f),new Vector3(1.57f,.31f,16.30f),41);
                Shot("skid-retracted",new Vector3(-1.78f,-1.43f,-15.1f),new Vector3(0,-.671f,-15.58f),32);
                jet.ErSkidPose(1,0);
                Shot("skid-extended",new Vector3(-1.78f,-1.43f,-15.1f),new Vector3(0,-.671f,-15.58f),32);
                jet.ErSkidPose(0,0);
            }
            else Shot("exits",new Vector3(-7.3f,2.53f,1.61f),new Vector3(-1.82f,.276f,3.841f),39);
            if(six||cl)Shot("galley",new Vector3(-.375f,.729f,16.017f),new Vector3(.91f,.471f,16.83f),65);
            else Shot("galley",new Vector3(-.766f,.693f,16.299f),new Vector3(.867f,.363f,15.01f),68);
        }
        else Shot("galley",new Vector3(0,.77f,14.36f),new Vector3(0,.44f,15.73f),72);
        Shot("aft",new Vector3(0,.79f,-12.22f+aft),new Vector3(0,.4f,-13.68f+aft),72);
        if(original)OriginalExterior(jet);
        else if(cl)ClExterior(jet);
        else if(ng){
            if(six)Shot("wingtip",new Vector3(-19.78f,2.11f,5.46f),new Vector3(-16.67f,.831f,2.83f),39);
            else if(seven)Shot("wingtip",new Vector3(-19.78f,2.11f,3.94f),new Vector3(-16.67f,.831f,1.31f),39);
            else Shot("winglet",new Vector3(-22.15f,2.72f,2.12f)+engineOffset,new Vector3(-17.44f,1.92f,-1.99f)+engineOffset,38);
            Shot("inlet",new Vector3(-4.83f,-1.73f,10.55f)+engineOffset,new Vector3(-4.83f,-1.73f,6.23f)+engineOffset,39);
            Shot("fan",new Vector3(-4.946f,-1.65f,8.794f)+engineOffset,new Vector3(-4.83f,-1.73f,6.854f)+engineOffset,48);
            Shot("lower-cowl",new Vector3(-6.7f,-3.141f,9.41f)+engineOffset,new Vector3(-4.85f,-2.29f,6.55f)+engineOffset,42);
            if(six)Shot("exit-row",new Vector3(0,.86f,7.10f),new Vector3(-1.63f,.41f,7.70f),76);
            else if(seven)Shot("exit-row",new Vector3(0,.82f,6.2f),new Vector3(-1.63f,.41f,6.2f),76);
            else if(er){
                Shot("exit-row",new Vector3(.14f,.851f,2.22f),new Vector3(-1.63f,.472f,2.24f),76);
                Shot("mid-aisle",new Vector3(0,.867f,-5.85f),new Vector3(-1.67f,.364f,-5.60f),78);
            }
            else Shot("short-row",new Vector3(-.05f,.824f,3.68f),new Vector3(-1.62f,.373f,3.868f),77);
        }else Shot("inlet",new Vector3(-5.03f,-1.68f,8.48f)+shift,new Vector3(-5.03f,-1.68f,3.24f)+shift,39);
        if(original)Shot("exhaust",new Vector3(-7.47f,-1.24f,.71f),new Vector3(-4.83f,-1.98f,4.17f),35);
        else if(cl)Shot("exhaust",new Vector3(-7.49f,-1.18f,five?3.14f:four?-.06f:1.49f),new Vector3(-4.83f,-1.81f,five?8:four?4.8f:6.35f),33);
        else if(ng)Shot("exhaust",new Vector3(-7.17f,-1.51f,.937f)+engineOffset,new Vector3(-4.83f,-1.73f,4.86f)+engineOffset,38);
        else Shot("exhaust",new Vector3(-8.99f,-1.44f,-3.73f)+shift,new Vector3(-5.03f,-1.67f,2)+shift,32);
        if(original)Shot("engine",new Vector3(-10,-1.32f,13.71f),new Vector3(-4.83f,-1.8f,6.92f),34);
        else Shot("engine",new Vector3(-9,-.2f,10)+shift,new Vector3(-5,-1.6f,3)+shift,35);
        if(seven||er)Shot("cabin",new Vector3(0,1.05f,14.68f),new Vector3(0,.55f,-2),68);
        else Shot("cabin",new Vector3(0,1.015f,-10.9f+aft),new Vector3(0,.66f,8),68);
        Shot("bin",new Vector3(.03f,.861f,7.988f),new Vector3(-1.088f,1.284f,7.649f),55);
        if(cl||six)ClCabinShots(jet);
        else if(er)ErCabinShots(jet);
        else if(seven)Shot("seatback",new Vector3(.43f,.684f,5.896f),new Vector3(.73f,.355f,6.687f),61);
        else Shot("seatback",new Vector3(.59f,.615f,5.224f),new Vector3(.712f,.425f,6.195f),61);
        if(er)Shot("window",new Vector3(-1.24f,.63f,.842f),new Vector3(-2.31f,.46f,.996f),65);
        else if(original)Shot("window",new Vector3(-1.16f,.64f,2.286f),new Vector3(-2.31f,.45f,2.439f),63);
        else if(six)Shot("window",new Vector3(-1.21f,.61f,2.00f),new Vector3(-2.31f,.46f,2.17f),63);
        else if(seven)Shot("window",new Vector3(-1.28f,.63f,2.042f),new Vector3(-2.31f,.46f,2.173f),63);
        else Shot("window",new Vector3(-1.39f,.655f,1.376f),new Vector3(-2.31f,.46f,1.57f),67);
        Shot(er?"economy":"premium",new Vector3(.12f,.9f,14.58f),new Vector3(-.55f,.45f,11.25f),68);
        jet.ConfigureView(true);
        jet.PanelState(0,.25f,0,0,true,true,false,"RUN");
        jet.SetLights(false,false,true,true,0);
        jet.Pose(0,0,0,.25f,0,0,0,.68f,new JetModel.WingResponse(),.02f);
        if(six||original){
            jet.equivalentKnots=218;jet.leverThrust=.68f;jet.clFuelKgPerHour=1248;
            jet.DrawInstruments(112,1524,3.8f,4,6,251,115,2000,267,true,.68f,118250);
        }
        Shot("captain",new Vector3(-.52f,.79f,17.52f),new Vector3(-.43f,.36f,18.18f),84);
        Shot("overhead",new Vector3(0,.427f,17.275f),new Vector3(0,1.153f,17.297f),88);
        Shot("pedestal",new Vector3(.003f,.838f,17.197f),new Vector3(0,.035f,17.735f),57);
        jet.PanelState(.5f,.7f,0,0,true,true,false,"GEAR");
        if(seven||er){jet.equivalentKnots=154;jet.leverThrust=.42f;}
        jet.DrawInstruments(79,138,-3,5,3,255,82,300,257,false,.42f,118250);
        Shot("transit",new Vector3(-.19f,.425f,17.61f),new Vector3(0,.256f,18.08f),38);
        jet.PanelState(0,.25f,0,0,true,true,false,"RUN");
        if(seven||er){jet.equivalentKnots=218;jet.leverThrust=.68f;}
        jet.DrawInstruments(112,1524,3.8f,4,6,251,115,2000,267,true,.68f,118250);
        if(!cl&&(seven||er)){
            Shot("standby",new Vector3(-.214f,.24f,17.755f),new Vector3(-.128f,.208f,18.087f),51);
            int active=jet.NGAction(Jet.Command.NgTuneRight,118250);
            if(active!=118250||jet.NGAction(Jet.Command.NgSwap,active)!=118525||
               jet.NGAction(Jet.Command.NgSwap,118525)!=118250||
               jet.NGAction(Jet.Command.NgTuneLeft,118250)!=118250)
                throw new System.Exception("VHF 1 transfer");
            Debug.Log("RVTEST VHF 1 standby tune, transfer and return");
            jet.NGAction(Jet.Command.NgEng,118250);
            jet.DrawInstruments(112,1524,3.8f,4,6,251,115,2000,267,true,.68f,118250);
            Shot("eng",new Vector3(-.129f,.363f,17.763f),new Vector3(0,.016f,17.983f),47);
            jet.NGAction(Jet.Command.NgSys,118250);
            jet.DrawInstruments(112,1524,3.8f,4,6,251,115,2000,267,true,.68f,118250);
        }
        if(six){
            VerifySixDisplays(jet);
            Shot("normal-displays",new Vector3(-.31f,.54f,17.481f),new Vector3(-.22f,.204f,18.057f),61);
            jet.SixAction(Jet.Command.SixMainL,3);
            jet.SixAction(Jet.Command.SixLowerR,1);
            jet.SixAction(Jet.Command.SixCardL,4);
            jet.NGAction(Jet.Command.NgEng,118250);
            jet.DrawInstruments(112,1524,3.8f,4,6,251,115,2000,267,true,.68f,118250);
            Shot("alternate-displays",new Vector3(-.31f,.54f,17.481f),new Vector3(-.22f,.204f,18.057f),61);
            Shot("checklist",new Vector3(-.49f,.59f,17.46f),new Vector3(-.52f,.14f,17.777f),45);
            jet.SixAction(Jet.Command.SixMainL,-3);
            jet.SixAction(Jet.Command.SixLowerR,-1);
            jet.SixAction(Jet.Command.SixCardL,-4);
            jet.NGAction(Jet.Command.NgSys,118250);
            jet.DrawInstruments(112,1524,3.8f,4,6,251,115,2000,267,true,.68f,118250);
        }
        if(original)OriginalDeckShots(jet);
        else if(cl)ClDeckShots(jet);
        if(er)ErDeckShots(jet);
        if(ng){
            Shot("lower-du",new Vector3(-.129f,.363f,17.763f),new Vector3(0,.016f,17.983f),47);
            Shot("radio",new Vector3(-.014f,.598f,17.108f),new Vector3(.002f,.018f,17.336f),52);
        }
        if(five){
            Shot("rating",new Vector3(.08f,.286f,17.823f),new Vector3(0,.054f,17.933f),41);
            Shot("clipboard",new Vector3(-.638f,.886f,17.808f),new Vector3(-1.161f,.39f,17.297f),38);
        }
        Shot("mcp",new Vector3(-.109f,.575f,17.533f),new Vector3(-.012f,.408f,18.038f),52);
        PilotImages(jet);
        Shot("deck",new Vector3(0,.76f,17.19f),new Vector3(0,.245f,18.17f),73);
        jet.ConfigureView(false);
        jet.SetLights(false,false,false,true,1);
        jet.Pose(0,0,0,0,0,0,1,0,new JetModel.WingResponse(),0);
        var wings=new JetModel.WingResponse();
        jet.Pose(0,0,0,0,0,1,1,0,wings,0);
        VerifyDoors(jet);
        jet.SetEntries(1,0,0,0);
        jet.Pose(0,0,0,0,0,1,1,0,wings,0);
        if(eight||er)Shot("entry",new Vector3(-5,1.35f,14.57f),new Vector3(-1.43f,.38f,16.24f),47);
        else Shot("entry",new Vector3(-5,1.35f,13.6f),new Vector3(-1.3f,.4f,15.18f),48);
        jet.SetEntries(0,0,0,0);
        jet.Pose(0,0,0,0,0,0,1,0,wings,0);
        if(eight||er)Shot("vestibule",new Vector3(.104f,.624f,16.22f),new Vector3(-1.6f,.48f,16.03f),69);
        else Shot("vestibule",new Vector3(.14f,.58f,14.81f),new Vector3(-1.59f,.46f,15),69);
        var tips=jet.root.GetComponentsInChildren<Transform>().Where(t=>t.name==(cl?"CL tip":seven?"Plain tip":ng?"Blended winglet":"Advanced technology tip")).OrderBy(t=>t.position.x).ToArray();
        if(tips.Length!=2)throw new System.Exception("Wingtip count");
        // The reduced-order model predicts deflection at the spar end.
        // A canted winglet adds lateral reach and rotates about this point.
        Vector3 Tip(int index,int vertex=0){
            var tf=tips[index];var mesh=tf.GetComponent<MeshFilter>().sharedMesh;
            return tf.TransformPoint(mesh.vertices[vertex]);
        }
        var port=Tip(0);var starboard=Tip(1);
        var tipOffsets=ng?new[]{Tip(0,32)-port,Tip(1,32)-starboard}:null;
        if(six||cl){jet.ResetContacts(0);ground.SetActive(false);}
        float maxRodError=0,wellGap=1;
        var tread=six?jet.root.GetComponentsInChildren<MeshFilter>().Single(m=>m.name=="Wheel pair -1"):null;
        Vector3[] treadPoints=six?tread.sharedMesh.vertices:null;
        float lastZ=oleo.position.z;
        for(int i=0;i<=80;i++){
            float extension=1-i/80f;
            jet.Pose(0,0,0,0,0,0,extension,0,wings,.1f);
            CheckStays(jet);
            if(six){
                for(int j=0;j<4;j++)maxRodError=Mathf.Max(maxRodError,jet.SixLinkError(j));
                var frame=tread.transform.localToWorldMatrix;
                foreach(var vertex in treadPoints){
                    var p=frame.MultiplyPoint3x4(vertex);
                    if(p.y< -2.030f||p.x< -1.755f)continue;
                    float dx=Mathf.Max(0,jet.NgWheelX+p.x),dz=p.z-5.74f;
                    wellGap=Mathf.Min(wellGap,(Jet.NgThroat-.04f)-Mathf.Sqrt(dx*dx+dz*dz));
                }
                if(i%20==0)Shot("gear-"+Mathf.RoundToInt(extension*100),new Vector3(-3.76f,-4.14f,3.25f),
                    new Vector3(-2.04f,-1.57f,5.74f),51);
            }
            if(i<60 && oleo.position.z<lastZ-.002f)throw new System.Exception("Nose gear moved aft");
            lastZ=oleo.position.z;
        }
        if(oleo.gameObject.activeInHierarchy || oleo.position.z<18.65f ||
            Quaternion.Angle(Quaternion.identity,jet.root.Find("Nose bay 1").localRotation)>.01f)
            throw new System.Exception("Gear or bay closure");
        if(original)OriginalGearShots(jet);
        else if(cl)ClGearShots(jet);
        if(six){
            Debug.Log("RVTEST B736 minimum clearance to inboard seal "+wellGap);
            if(wellGap<.001f)throw new System.Exception("B736 seal clearance");
            if(!(maxRodError<.0001f))throw new System.Exception("B736 pushrod closure "+maxRodError);
            Debug.Log("RVTEST B736 four door pushrods at 81 positions, maximum error "+maxRodError);
            SixGearShots(jet);
        }
        Debug.Log("RVTEST forward retraction and bay closure at 81 positions");
        for(int i=0;i<160;i++){
            wings.Step(cl?710:1160,cl?-412:-740,.02f,type);
            jet.Pose(.45f,.3f,.4f,.85f,.58f,0,0,.6f,wings,.02f);
        }
        float portRise=Tip(0).y-port.y,starboardRise=Tip(1).y-starboard.y;
        Debug.Log("RVTEST measured wingtip rise "+portRise+" / "+starboardRise);
        if(cl){
            float ratio=(original?JetModel.OriginalSpan:JetModel.ClSpan)/35.79f;
            float target=ratio*((710+412/(7.1f*ratio))*.00116f-.14f);
            if(Mathf.Abs(portRise-target)>.007f||portRise<=starboardRise)
                throw new System.Exception("Wrong Classic span response "+portRise+" vs "+target);
            Debug.Log("RVTEST CL span-corrected asymmetric load "+target);
        }
        if(Mathf.Abs(portRise-wings.left)>.04f || Mathf.Abs(starboardRise-wings.right)>.04f)
            throw new System.Exception("Visual bend diverges from wing load");
        if(ng){
            for(int i=0;i<2;i++){
                Vector3 predicted=tips[i].rotation*tipOffsets[i];
                Vector3 measured=Tip(i,32)-Tip(i);
                if(Vector3.Distance(predicted,measured)>.0001f)
                    throw new System.Exception("Blended tip separated from end spar");
                Debug.Log("RVTEST NG fin rise "+(Tip(i,32).y-(i==0?port:starboard).y-tipOffsets[i].y));
            }
        }
        Debug.Log("RVTEST tip response "+wings.left+" / "+wings.right);
        if(Mathf.Abs(jet.DoorPosition(0).z-jet.DoorStation(0))>.001f)throw new System.Exception("Door did not return");
        jet.ShowCabin(false);
        ground.SetActive(false);
        Shot("stowed",new Vector3(-4,-4.5f,20.49f),new Vector3(0,-1.68f,18.02f),46);
        Shot("pylon",new Vector3(-8.62f,1.284f,8.73f)+shift,new Vector3(-5.03f,-.584f,2.161f)+shift,43);
        if(original)Shot("controls",new Vector3(-16,10,-19),new Vector3(-1.55f,.74f,4.7f),46);
        else Shot("controls",new Vector3(-24,12,-28),new Vector3(0,.6f,0),47);
        jet.root.gameObject.SetActive(false);
        if(!eight&&!er){
            AirbusStudio(ground);
            AcfOnly();
        }
    }
    // At this exterior angle a closed flight deck must not break through
    // the pressure shell. Check the same framebuffer with and without it.
    static void VerifyBoeingCovers(Jet jet)
    {
        float minimum=1;
        for(int sign=-1;sign<=1;sign+=2){
            var axle=jet.root.GetComponentsInChildren<Transform>().Single(t=>t.name=="Oleo "+sign);
            var door=axle.parent.GetComponent<MeshFilter>().sharedMesh.vertices
                .Where(p=>p.x*sign>.203f&&p.y<-.29f).ToArray();
            var wheel=axle.Find("Wheel pair "+sign).GetComponent<MeshFilter>().sharedMesh;
            float outer=wheel.vertices.Max(v=>sign*v.x);
            if(door.Length<100||outer<.638f||outer>.662f)
                throw new System.Exception("Boeing door or hub envelope "+door.Length+" / "+outer);
            for(int j=0;j<=18;j++){
                jet.Contact(sign+1,-.2f+.025f*j,0,0);
                var center=axle.localPosition;
                foreach(var p in door){
                    float gap=new Vector2(p.y-center.y,p.z-center.z).magnitude-(jet.six||jet.seven?.55245f:.56515f);
                    minimum=Mathf.Min(minimum,gap);
                }
            }
            jet.Contact(sign+1,0,0,0);
        }
        if(minimum<.025f)throw new System.Exception("Main gear cover contact "+minimum);
        Debug.Log("RVTEST Boeing main gear cover minimum radial clearance "+minimum);
    }

    static void VerifyErHulls(Jet jet)
    {
        jet.ErHulls();
        jet.ErHulls();
        Physics.SyncTransforms();
        var hulls=jet.root.GetComponentsInChildren<MeshCollider>();
        if(hulls.Length!=17||hulls.Any(h=>!h.convex||!h.sharedMesh||h.sharedMesh.vertexCount>120))
            throw new System.Exception("ER hull construction "+hulls.Length);
        int hits=0;
        void Hit(string name,Vector3 start,Vector3 direction,float distance,float tolerance){
            var h=hulls.Single(m=>m.name==name);
            if(!h.Raycast(new Ray(start,direction),out var result,distance+.35f)||
               Mathf.Abs(result.distance-distance)>tolerance)
                throw new System.Exception("ER contact "+name+" distance "+result.distance);
            hits++;
        }
        foreach(int s in new[]{-1,1}){
            Hit("Wing hull "+s,new Vector3(17.08f*s,3,-3.18f),Vector3.down,1.96f,.23f);
            Hit("Tailplane hull "+s,new Vector3(7.09f*s,3,-20.1f),Vector3.down,1.18f,.14f);
            Hit("Cowl hull "+s,new Vector3(4.83f*s,-3.2f,5.44f),Vector3.up,.56f,.024f);
            Hit("Cowl hull "+s,new Vector3(7*s,-1.717f,5.85f),Vector3.left*s,1.09f,.025f);
            for(int r=0;r<2;r++){
                var p=Jet.NgTip(s,r==0?.11f:.61f,.4f,0)+Vector3.forward*1.9f;
                Hit("ER winglet "+s+" "+r,p+Vector3.right*s,Vector3.left*s,1,.22f);
            }
        }
        Hit("Fin hull",new Vector3(0,10,-19.35f),Vector3.down,.675f,.035f);
        Hit("ER barrel",new Vector3(0,-3.2f,4),Vector3.up,1.26f,.01f);
        Hit("ER aft hold",new Vector3(0,-3.2f,-10),Vector3.up,1.53f,.065f);
        Hit("ER radome",new Vector3(0,-.52f,22),Vector3.back,.94f,.015f);
        var windows=Jet.ErWindows().ToArray();
        if(jet.classic){
            if(windows.Length!=52||!windows.Contains(7.22f)||!windows.Contains(-3.73f)||
               windows.Zip(windows.Skip(1),(a,b)=>b-a).Min()<.5339f)throw new System.Exception("A321-231 window stations");
        }else if(windows.Length!=50||windows.Zip(windows.Skip(1),(a,b)=>b-a).Any(d=>d<.5079f)||
           new[]{-5.60f,1.70f,2.78f}.Any(z=>!windows.Contains(z))||
           windows.First()-.254f< -13.07f||windows.Last()+.254f>15.60f)
            throw new System.Exception("ER window spacing");
        var shoe=jet.root.Find("Tail skid shoe");
        var sleeve=jet.root.Find("Tail skid sleeve");
        var ram=jet.root.Find("Tail skid ram");
        var bottom=shoe.GetComponent<MeshFilter>().sharedMesh.vertices.Min(v=>v.y);
        float first=hulls.SelectMany(h=>h.sharedMesh.vertices).Where(p=>p.z< -6.8f)
            .Min(p=>Mathf.Atan2(p.y+3.2f,-.2f-p.z)*Mathf.Rad2Deg);
        float angle(float e)=>Mathf.Atan2(JetModel.ErSkidY(e)+3.2f,-.2f-JetModel.ErSkidZ(e))*Mathf.Rad2Deg;
        Debug.Log("RVTEST ER convex hulls "+hulls.Length+" rays "+hits+" first shell / retracted / extended deg "+first+" / "+angle(0)+" / "+angle(1));
        if(first<=Mathf.Atan2(JetModel.ErSkidY(0)+3.2f+JetModel.ErSkidTravel,15.38f)*Mathf.Rad2Deg)throw new System.Exception("Tail cone precedes retracted skid contact");
        for(int step=0;step<=60;step++)for(int j=0;j<=4;j++){
            float e=step/60f,c=j/4f;
            jet.ErSkidPose(e,c);
            var gap=ram.position-sleeve.position;
            if(Mathf.Abs(shoe.position.y+bottom-(-.995f-.175f*e+.115f*c))>.0001f||
               Mathf.Abs(shoe.position.z+15.58f+.13f*e)>.0001f||
               Mathf.Abs(Vector3.Dot(gap.normalized,ram.forward)-1)>.0001f||
               Vector3.Distance(ram.position,shoe.position+new Vector3(0,.118f,.016f))>.0001f||
               gap.magnitude>.92f)throw new System.Exception("Tail skid separates "+gap.magnitude);
        }
        jet.ErSkidPose(0,0);
        Debug.Log("RVTEST ER 305 skid poses, 50 windows per side, three exit windows");
    }
    static void ErCabinShots(Jet jet)
    {
        if(jet.ShadeCount!=92||jet.TrayCount!=180)
            throw new System.Exception("ER shades / trays "+jet.ShadeCount+" / "+jet.TrayCount);
        var eye=new Vector3(-.535f,.65f,ErSeats.Row(2)+.13f);
        var aim=new Vector3(-.535f,.32f,ErSeats.Row(1)-.308f);
        if(!jet.FindTray(new Ray(eye,aim-eye),1,out var id,out var d)||id!=5||d>.9f)
            throw new System.Exception("Tray aim "+id+" / "+d);
        Shot("seatback",eye,aim,69);
        jet.ToggleTray(5);
        jet.StepTrays(.1f);
        if(jet.TrayPosition(5)<=0||jet.TrayPosition(5)>.2f||jet.TrayPosition(6)!=0)
            throw new System.Exception("Tray lock release");
        jet.StepTrays(1);
        if(jet.TrayPosition(5)!=1)throw new System.Exception("Tray open");
        Shot("table",eye,aim-Vector3.up*.132f,78);
        jet.ToggleTray(5);
        jet.StepTrays(1);
        if(jet.TrayPosition(5)!=0)throw new System.Exception("Tray stow");
        var pos=new Vector3(-1.19f,.644f,.862f);
        var window=new Vector3(-1.76f,.464f,.92f);
        if(!jet.FindShade(new Ray(pos,window-pos),1,out int shade,out float distance))
            throw new System.Exception("ER shade target");
        jet.ToggleShade(shade);
        jet.StepShades(1);
        if(jet.ShadePosition(shade)!=1||jet.ShadePosition((shade+1)%92)!=0)
            throw new System.Exception("Shade independence");
        Shot("window-closed",pos,window,72);
        jet.ToggleShade(shade);
        jet.StepShades(1);
        Debug.Log("RVTEST ER 180 folding tables, 92 shades, independent picks and return");
    }

    static void ErDeckShots(Jet jet)
    {
        if(jet.switches.Count<35)throw new System.Exception("ER click targets "+jet.switches.Count);
        void Draw()=>jet.DrawInstruments(112,1524,3.8f,4,6,251,115,2000,267,true,.68f,118250);
        void Act(Jet.Command op){
            if(jet.NGAction(op,118250)!=118250)throw new System.Exception("Unexpected tuning");
            jet.ErShadeMotion(1);
            Draw();
        }
        var left=jet.root.Find("Cabin/Captain visor");
        var right=jet.root.Find("Cabin/First officer visor");
        var parked=left.localRotation;
        var other=right.localRotation;
        Act(Jet.Command.ErVisorLeft);
        if(Quaternion.Angle(parked,left.localRotation)<89||Quaternion.Angle(other,right.localRotation)>.01f)
            throw new System.Exception("ER visor coupling");
        Shot("visor",new Vector3(-.52f,.79f,17.52f),new Vector3(-.525f,.909f,18.482f),67);
        Act(Jet.Command.ErVisorLeft);
        Act(Jet.Command.ErVisorRight);
        if(Quaternion.Angle(other,right.localRotation)<89||Quaternion.Angle(parked,left.localRotation)>.01f)
            throw new System.Exception("ER right visor");
        Act(Jet.Command.ErVisorRight);
        jet.PanelState(1,.25f,0,0,true,true,false,"RUN");
        jet.equivalentKnots=0;jet.leverThrust=0;
        jet.NGAction(Jet.Command.ErChecklistLeft,118250);
        jet.DrawInstruments(0,0,0,0,0,255,82,300,257,false,.21f,118250);
        Shot("checklist",new Vector3(-.183f,.268f,17.737f),new Vector3(-.296f,.043f,17.99f),39);
        Act(Jet.Command.ErChecklistLeft);
        Act(Jet.Command.ErChecklistRight);
        Act(Jet.Command.ErChecklistRight);
        jet.PanelState(1,.875f,0,0,true,true,false,"TAIL SKID");
        jet.equivalentKnots=136;jet.leverThrust=.08f;
        jet.DrawInstruments(70,1,0,8,0,255,82,300,257,false,.26f,118250);
        Shot("isfd",new Vector3(-.296f,.396f,17.646f),new Vector3(-.157f,.248f,18.084f),36);
        jet.PanelState(0,.25f,0,0,true,true,false,"RUN");
        jet.equivalentKnots=218;jet.leverThrust=.68f;
        Draw();
        Debug.Log("RVTEST ER left and right visor travel, checklist commands, standby display and skid indicator");
    }
    static void ClExterior(Jet jet)
    {
        var wingOffset=Vector3.forward*(jet.cl500?-1.37f:jet.cl400?1.81f:0);
        var gearOffset=Vector3.forward*(jet.cl500?-1.38f:jet.cl400?1.82f:0);
        var nacelleOffset=Vector3.forward*(jet.cl500?-1.65f:jet.cl400?1.55f:0);
        var tailOffset=Vector3.forward*(jet.cl500?-2.39f:jet.cl400?3:0);
        var hatchOffset=Vector3.forward*(jet.cl500?-1.63f:jet.cl400?.47f:0);
        Shot("inlet",new Vector3(-4.83f,-1.825f,13.37f)-nacelleOffset,new Vector3(-4.83f,-1.82f,8.83f)-nacelleOffset,37);
        Shot("fan",new Vector3(-4.93f,-1.722f,11.525f)-nacelleOffset,new Vector3(-4.83f,-1.85f,9.32f)-nacelleOffset,47);
        Shot("lower-cowl",new Vector3(-6.98f,-3.115f,10.76f)-nacelleOffset,new Vector3(-4.83f,-2.234f,9.2f)-nacelleOffset,47);
        Shot("wingtip",new Vector3(-17.6f,1.14f,3.39f)-wingOffset,new Vector3(-13.98f,-.11f,.875f)-wingOffset,37);
        Shot("exit-row",new Vector3(0,.82f,6.2f)-hatchOffset,new Vector3(-1.63f,.41f,6.2f)-hatchOffset,76);
        Shot("tail",new Vector3(-15,4,-19)-tailOffset,new Vector3(0,3.89f,-8.1f)-tailOffset,32);
        Shot("cowling",new Vector3(-10.41f,-1.52f,9.38f)-nacelleOffset,new Vector3(-4.83f,-1.7f,7.95f)-nacelleOffset,36);
        Shot("nose-bay",new Vector3(-.73f,-3.09f,18.623f),new Vector3(0,-1.55f,17.23f),59);
        Shot("rim",new Vector3(-4.329f,-2.465f,4.34f)-gearOffset,new Vector3(-3.04f,-2.516f,4.6f)-gearOffset,57);
        Shot("head-on",new Vector3(0,-.34f,42.8f),new Vector3(0,1.86f,5.09f),30);
        jet.Range(120,false);
        Shot("distance",new Vector3(-29,6,34)-tailOffset*.46f,new Vector3(0,1,4.245f)-tailOffset*.46f,31);
        jet.Range(310,false);jet.ShowCabin(true);
        if(jet.cl500){
            Shot("plugs",new Vector3(6.23f,.84f,-2.13f),new Vector3(1.77f,.31f,-1.42f),38);
            Shot("eyebrows",new Vector3(-3.52f,2.69f,19.67f),new Vector3(-1.14f,1.03f,18.01f),34);
            Shot("apu",new Vector3(.93f,1.62f,-10.18f),new Vector3(0,1.14f,-8.62f),35);
            Shot("cowl-panels",new Vector3(-8.01f,-2.81f,10.65f),new Vector3(-5.81f,-2.19f,10.31f),41);
            Shot("gear-id",new Vector3(-2.52f,-2.41f,18.57f),new Vector3(-.36f,-1.89f,18.26f),33);
            Shot("rear-hold",new Vector3(5.97f,-2.03f,.728f),new Vector3(1.35f,-1.02f,1.34f),38);
        }else if(jet.cl400){
            Shot("eyebrows",new Vector3(-2.84f,2.28f,19.77f),new Vector3(-1.14f,1.03f,18.01f),36);
            Shot("apu",new Vector3(.93f,1.62f,-15.62f),new Vector3(0,1.14f,-14.06f),35);
            Shot("scoop",new Vector3(4.96f,.66f,-10.68f),new Vector3(1.68f,.34f,-9.01f),39);
            Shot("rear-hold",new Vector3(6.72f,-2.28f,-5.53f),new Vector3(1.35f,-1.02f,-4.10f),36);
            Shot("skid",new Vector3(-.82f,-1.03f,-11.59f),new Vector3(0,-.536f,-10.37f),35);
            var shoe=jet.root.Find("737-400 tail skid shoe");
            var vertices=shoe.GetComponent<MeshFilter>().sharedMesh.vertices;
            float tangent=Mathf.Tan(11.4f*Mathf.Deg2Rad);
            float shoeGap=vertices.Select(p=>shoe.TransformPoint(p)).Min(p=>p.y+3.4f+(p.z-2.78f)*tangent);
            if(Mathf.Abs(shoeGap)>.0001f)throw new System.Exception("Tail shoe contact plane "+shoeGap);
            for(int i=0;i<=100;i++){
                jet.FourSkidPose(i*.01f);
                if(Mathf.Abs(shoe.localPosition.y-FourStrike.Y-.00125f*i)>.0001f)
                    throw new System.Exception("Tail skid stroke");
            }
            jet.FourSkidPose(FourStrike.Rest(1));
            if(Mathf.Abs(shoe.localPosition.y-FourStrike.Y-.106f)>.0001f)throw new System.Exception("Tail skid crush");
            Debug.Log("RVTEST 737-400 tail shoe 101 positions, 11.4 degree tangency, 106 mm residual stroke");
            jet.FourSkidPose(1);
            Shot("skid-crushed",new Vector3(-.82f,-1.03f,-11.59f),new Vector3(0,-.536f,-10.37f),35);
            jet.FourSkidPose(0);
        }
    }

    static void ClGearShots(Jet jet)
    {
        var wingOffset=Vector3.forward*(jet.cl500?-1.37f:jet.cl400?1.81f:0);
        var gearOffset=Vector3.forward*(jet.cl500?-1.38f:jet.cl400?1.82f:0);
        var w=new JetModel.WingResponse();
        var oleos=jet.root.GetComponentsInChildren<Transform>(true).Where(t=>t.name=="Oleo -1"||t.name=="Oleo 1").ToArray();
        int count=0;
        foreach(float g in new[]{1f,.8f,.5f,.2f,0f}){
            jet.Pose(0,0,0,0,0,0,g,0,w,0);
            foreach(var m in oleos){
                if(!m.gameObject.activeInHierarchy||Mathf.Abs(m.position.z-(jet.cl500?5.98f:jet.cl400?2.78f:4.6f))>.001f)
                    throw new System.Exception("Classic main gear exposure");
                if(g==0&&(Mathf.Abs(Mathf.Abs(m.position.x)-1.023f)>.001f||Mathf.Abs(m.position.y+1.30f)>.001f))
                    throw new System.Exception("Classic main wheel stow "+m.position);
                count++;
            }
            Shot("wells-"+Mathf.RoundToInt(100*g),new Vector3(-.294f,-7.4f,3.97f)-gearOffset,new Vector3(0,-1.56f,4.67f)-gearOffset,55);
        }
        if(count!=10)throw new System.Exception("Both Classic oleos required");
        jet.Pose(0,0,0,1,0,0,1,0,w,0);
        var all=jet.root.GetComponentsInChildren<Transform>(true);
        foreach(string label in new[]{"Fowler flap","CL main flap","CL aft flap"}){
            var panels=all.Where(t=>t.name==label).ToArray();
            float angle=label=="Fowler flap"?38:label=="CL main flap"?44:65;
            if(panels.Length!=10||panels.Any(x=>Mathf.Abs(Quaternion.Angle(Quaternion.identity,x.rotation)-angle)>.16f))
                throw new System.Exception("CL slot "+label+" "+string.Join(",",panels.Select(t=>Quaternion.Angle(Quaternion.identity,t.rotation))));
        }
        var tracks=jet.root.Find("Classic flap linkages").GetComponent<MeshFilter>().sharedMesh;
        var points=tracks.vertices;
        if(points.Length!=(jet.cl500?1632:1440)||points.Any(p=>float.IsNaN(p.sqrMagnitude)||p.sqrMagnitude>300))
            throw new System.Exception("Invalid CL track geometry");
        jet.Pose(0,0,0,0,0,0,1,0,w,0);
        var closed=tracks.vertices;
        for(int i=0;i<30;i++){
            int rear=i*48+4;
            if(Vector3.Distance(points[rear],closed[rear])<.20f)
                throw new System.Exception("Static CL track link "+i);
        }
        jet.Pose(0,0,0,1,0,0,1,0,w,0);
        if(jet.cl500){
            var gates=all.Where(t=>t.name=="CL exhaust gate").ToArray();
            if(gates.Length!=4||gates.Any(t=>t.parent.name!="CL main flap"))
                throw new System.Exception("Missing exhaust gate or wrong parent");
            float[] angles={0,7.77778f,30};
            float last=0,rodError=0;
            float RodLength(Vector3[] v,int j){
                int r=1440+j*48;
                return ((v[r+4]+v[r+6])-(v[r]+v[r+2])).magnitude*.5f;
            }
            for(int i=0;i<=100;i++){
                float travel=Mathf.Lerp(JetModel.FlapTarget(6),1,i*.01f);
                jet.Pose(0,0,0,travel,0,0,1,0,w,0);
                float a=Quaternion.Angle(Quaternion.identity,gates[0].localRotation);
                if(a+.01f<last||gates.Any(t=>Mathf.Abs(Quaternion.Angle(Quaternion.identity,t.localRotation)-a)>.08f))
                    throw new System.Exception("Gate travel mismatch "+i);
                last=a;
                var sample=tracks.vertices;
                for(int j=0;j<4;j++){
                    float length=RodLength(sample,j);
                    if(!(length>.20f&&length<.24f))throw new System.Exception("Invalid thrust gate link "+length);
                    rodError=Mathf.Max(rodError,Mathf.Abs(length-RodLength(closed,j)));
                }
            }
            if(rodError>.0001f)throw new System.Exception("Thrust gate link stretched "+rodError);
            Debug.Log("RVTEST 737-500 maximum gate rod error "+rodError);
            for(int i=6;i<=8;i++){
                jet.Pose(0,0,0,JetModel.FlapTarget(i),0,0,1,0,w,0);
                if(gates.Any(t=>Mathf.Abs(Quaternion.Angle(Quaternion.identity,t.localRotation)-angles[i-6])>.06f))
                    throw new System.Exception("Gate schedule "+i);
                Shot("gate-"+(i==6?"25":i==7?"30":"40"),new Vector3(5.35f,-.24f,1.60f),new Vector3(4.83f,-1.39f,4.18f),28);
            }
            Shot("gate-links",new Vector3(4.24f,-2.82f,2.04f),new Vector3(4.83f,-1.50f,4.18f),29);
            for(int i=0;i<4;i++)if(Vector3.Distance(points[1444+48*i],closed[1444+48*i])<.10f)
                throw new System.Exception("Control rod stuck "+i);
            Debug.Log("RVTEST 737-500 four exhaust gates, 101 poses, 25/30/40 detents and four control rods");
        }
        Debug.Log("RVTEST CL 38/44/65 degree triple slots, 30 moving links, 10 exposed wheel poses");
        Shot("flaps",new Vector3(-11.81f,.85f,-4.79f)-wingOffset,new Vector3(-7.24f,-1,3.4f)-wingOffset,42);
        Shot("slots",new Vector3(-12.146f,-1.786f,-.254f)-wingOffset,new Vector3(-9.284f,-1.398f,1.918f)-wingOffset,33);
        Shot("leading",new Vector3(-8.72f,-2.6f,9.34f)-wingOffset,new Vector3(-6.29f,-1.15f,5.94f)-wingOffset,48);
        Shot("approach",new Vector3(-34,-5,-23)-wingOffset,new Vector3(0,1.48f,4.2f)-wingOffset,32);
        Shot("krueger",new Vector3(-3.317f,-3.24f,12.5f)-wingOffset,new Vector3(-3.39f,-1,7.77f)-wingOffset,46);
        Shot("tracks",new Vector3(-6,-4.74f,.535f)-wingOffset,new Vector3(-5,-1.357f,3.515f)-wingOffset,55);
        jet.Pose(0,0,0,0,0,0,0,0,w,0);
    }

    static void VerifyCl(Jet jet,MeshFilter[] engines)
    {
        jet.ClHulls();jet.ClHulls();
        Physics.SyncTransforms();
        var hulls=jet.root.GetComponentsInChildren<MeshCollider>();
        if(hulls.Length!=(jet.cl400?13:12)||hulls.Any(h=>!h.convex||!h.sharedMesh||h.sharedMesh.vertexCount>120))
            throw new System.Exception("Classic hull count "+hulls.Length+" "+string.Join(",",hulls.Select(m=>m.name+"="+m.sharedMesh.vertexCount)));
        int rays=0;
        void Hit(string name,Vector3 start,Vector3 direction,float distance,float tolerance){
            var h=hulls.Single(m=>m.name=="CL "+name);
            if(!h.Raycast(new Ray(start,direction),out var hit,distance+.35f)||Mathf.Abs(hit.distance-distance)>tolerance)
                throw new System.Exception("Classic contact "+name+" "+hit.distance);
            rays++;
        }
        Hit("fin",new Vector3(0,10,jet.cl500?-8.30f:jet.cl400?-13.69f:-10.69f),Vector3.down,2.09f,.014f);
        Hit("tube",new Vector3(0,4,8),Vector3.down,2.06f,.013f);
        Hit("cone",new Vector3(0,1.19f,jet.cl500?-10.61f:jet.cl400?-16.05f:-13),Vector3.forward,1.88f,.025f);
        Hit("radome",new Vector3(0,-.52f,22),Vector3.back,.941f,.013f);
        foreach(int s in new[]{-1,1}){
            Hit("wing "+s,new Vector3(14.01f*s,3,jet.cl500?2.28f:jet.cl400?-.9f:.91f),Vector3.down,3.11f,.22f);
            Hit("tailplane "+s,new Vector3(6.21f*s,3,jet.cl500?-8.84f:jet.cl400?-14.23f:-11.23f),Vector3.down,1.14f,.09f);
            Hit("engine "+s,new Vector3(s*4.83f,-3.20f,jet.cl500?10.988f:jet.cl400?7.788f:9.338f),Vector3.up,.495f,.015f);
            Hit("engine "+s,new Vector3(s*7,-1.85f,jet.cl500?10.988f:jet.cl400?7.788f:9.338f),Vector3.left*s,1.08f,.02f);
        }
        if(jet.cl400){
            var reference=new Vector3(0,FourStrike.Y,FourStrike.Z);
            var gradient=Mathf.Tan(11.4f*Mathf.Deg2Rad);
            float gap=10;
            foreach(var h in hulls.Where(h=>h.name=="CL cone"||h.name=="CL tail"||h.name=="CL tube"||h.name=="CL upsweep"))
                foreach(var p in h.sharedMesh.vertices){
                    var d=h.transform.TransformPoint(p)-reference;
                    gap=Mathf.Min(gap,d.y+d.z*gradient);
                }
            Debug.Log("RVTEST 737-400 skid ahead of fuselage hulls by "+gap+" m vertically");
            if(gap<.01f)throw new System.Exception("Belly before skid "+gap);
        }
        var vessel=jet.root.Find("Pressure vessel").GetComponent<MeshFilter>().sharedMesh;
        float main=JetModel.MainStation(jet.type);
        var roofCorners=vessel.vertices.Where(p=>Mathf.Abs(Mathf.Abs(p.z-main)-.59f)<.0001f&&
            Mathf.Abs(Mathf.Abs(p.y+.626f)-.0165f)<.0001f&&Mathf.Abs(p.x)>1.5f).ToArray();
        if(roofCorners.Length<8||roofCorners.Any(p=>Mathf.Abs(p.x)>1.88f*Mathf.Sqrt(1-p.y*p.y/(1.94f*1.94f))-.025f))
            throw new System.Exception("CL main wheel bay outside shell, corners "+roofCorners.Length);
        Debug.Log("RVTEST CL main wheel bay roof contained, tested "+roofCorners.Length+" outer vertices");
        var leaves=jet.root.GetComponentsInChildren<MeshFilter>().Where(m=>m.name=="CL Krueger")
            .Select(m=>new {node=m.transform,points=m.sharedMesh.vertices}).ToArray();
        int samples=0;
        float margin=10;
        var wings=new JetModel.WingResponse();
        for(int i=0;i<=100;i++){
            jet.Pose(0,0,0,i*.00105f,0,0,1,0,wings,0);
            foreach(var leaf in leaves){
                int sign=leaf.node.position.x<0?-1:1;
                var mat=leaf.node.localToWorldMatrix;
                var centre=jet.ClCenter(sign);
                foreach(var p in leaf.points){
                    float gap=Jet.ClCrownMargin(mat.MultiplyPoint3x4(p)-centre);
                    if(gap<10){margin=Mathf.Min(margin,gap);samples++;}
                }
            }
        }
        jet.Pose(0,0,0,0,0,0,1,0,wings,0);
        Debug.Log("RVTEST CL Krueger "+samples+" crown samples, minimum margin "+margin);
        if(leaves.Length!=4||samples<2000||margin<.016f||margin>.4f)throw new System.Exception("Classic Krueger interference "+margin);
        float roof=10;
        foreach(var m in engines){
            var c=m.transform.position;
            foreach(var p in m.sharedMesh.vertices.Take(33*41)){
                float x=Mathf.Abs(c.x+p.x),z=c.z+p.z;
                var lead=jet.ClFoil(1,x,0,0);
                if(z>lead.z)continue;
                float t=(lead.z-z)/(lead.z-jet.ClFoil(1,x,1,0).z);
                roof=Mathf.Min(roof,jet.ClFoil(1,x,t,1).y-p.y-c.y);
            }
        }
        var rotors=jet.root.GetComponentsInChildren<MeshFilter>().Where(m=>m.name=="CFM56-3 fan").ToArray();
        if(rotors.Length!=2||roof<.024f||roof>.12f)throw new System.Exception("CL engine integration "+roof);
        foreach(var rotor in rotors){
            var v=rotor.sharedMesh.vertices;
            for(int i=0;i<38;i++){
                var p=Jet.ClBlade(i*2*Mathf.PI/38,0,1,1);
                if(!v.Any(x=>(x-p).sqrMagnitude<1e-9f))throw new System.Exception("CL fan blade "+i);
            }
            float radius=Mathf.Sqrt(v.Max(p=>p.x*p.x+p.y*p.y));
            if(Mathf.Abs(radius-.762f)>.0001f)throw new System.Exception("CL fan radius");
        }
        Debug.Log("RVTEST CL "+hulls.Length+" hulls "+rays+" contact rays, 38 blades each, pylon margin "+roof);
    }

    static void ClCabinShots(Jet jet)
    {
        if(jet.TrayCount!=(jet.original?74:jet.six||jet.cl500?88:jet.cl400?120:108)||jet.ShadeCount!=(jet.original?62:jet.six?60:jet.cl500?56:jet.cl400?76:68))throw new System.Exception("CL cabin inventory "+jet.TrayCount+" "+jet.ShadeCount);
        // Exercise the same per-frame path as the flight controller.
        var still=new JetModel.WingResponse();
        void Advance(){
            for(int n=0;n<50;n++)jet.Pose(0,0,0,0,0,0,1,0,still,.02f);
        }
        var eye=new Vector3(-.535f,.65f,(jet.original?OriginalSeats.Row(5):jet.six?SixSeats.Row(5):jet.cl500?FiveSeats.Row(5):jet.cl400?FourSeats.Row(5):SevenSeats.Row(5))+.13f);
        var aim=new Vector3(-.535f,.32f,(jet.original?OriginalSeats.Row(4):jet.six?SixSeats.Row(4):jet.cl500?FiveSeats.Row(4):jet.cl400?FourSeats.Row(4):SevenSeats.Row(4))-.308f);
        if(!jet.FindTray(new Ray(eye,aim-eye),1,out int id,out float d)||id!=(jet.original?OriginalSeats.First(4):jet.six?SixSeats.First(4):jet.cl500?FiveSeats.First(4):jet.cl400?FourSeats.First(4):SevenSeats.First(4))||d>.9f)
            throw new System.Exception("CL tray pick "+id+" d "+d);
        Shot("seatback",eye,aim,69);
        jet.ToggleTray(id);Advance();
        if(jet.TrayPosition(id)!=1||jet.TrayPosition(id+1)!=0)throw new System.Exception("CL tray motion");
        Shot("table",eye,aim-Vector3.up*.132f,78);
        jet.ToggleTray(id);Advance();
        if(jet.TrayPosition(id)!=0)throw new System.Exception("Tray failed to close via Pose");
        var pos=new Vector3(-1.19f,.644f,jet.original?2.286f:jet.six?2.025f:jet.cl500?2.155f:2.042f);
        var window=new Vector3(-1.76f,.464f,jet.original?2.36f:jet.six?2.112f:jet.cl500?2.242f:2.136f);
        if(!jet.FindShade(new Ray(pos,window-pos),1,out int shade,out float distance))throw new System.Exception("CL window pick");
        jet.ToggleShade(shade);Advance();
        if(jet.ShadePosition(shade)!=1||jet.ShadePosition((shade+1)%jet.ShadeCount)!=0)throw new System.Exception("CL shade motion");
        Shot("shade",pos,window,72);
        jet.ToggleShade(shade);Advance();
        if(jet.ShadePosition(shade)!=0)throw new System.Exception("Shade failed to reopen via Pose");
        Debug.Log("RVTEST "+prefix+"tray and shade round trips through Pose");
        if(jet.six){
            Shot("reveal",pos,window,72);
            Shot("first-screen",new Vector3(-.703f,.62f,SixSeats.Row(1)+.15f),
                new Vector3(-.703f,.435f,SixSeats.Row(0)-.255f),59);
        }
        Shot("aisle",new Vector3(0,.87f,4.6f),new Vector3(0,.56f,14.8f),65);
        Shot("forward-service",new Vector3(0,.82f,15.85f),new Vector3(0,.45f,17.4f),78);
        if(jet.original||jet.six||jet.cl400||jet.cl500){
            var lights=jet.root.GetComponentsInChildren<Light>(true).Where(l=>l.name=="Indirect light").ToArray();
            jet.SetCabinLevel(.42f);
            if(lights.Length!=(jet.original||jet.six||jet.cl500?7:9)||lights.Any(l=>!l.enabled||Mathf.Abs(l.intensity-.5628f)>.001f))
                throw new System.Exception("737-400 indirect lighting");
            Shot("dimmed",new Vector3(0,.88f,14.23f),new Vector3(0,.49f,-5),65);
            jet.CabinLighting(false);
            jet.SetCabinLevel(.72f);
            if(lights.Any(l=>l.enabled))throw new System.Exception("Cabin blackout override");
            jet.CabinLighting(true);
            if(lights.Any(l=>!l.enabled||Mathf.Abs(l.intensity-.9648f)>.001f))throw new System.Exception("Cabin level restore");
            jet.SetCabinLevel(1);
            Shot("bright",new Vector3(0,.88f,14.23f),new Vector3(0,.49f,-5),65);
            if(jet.original){
                Shot("exit-row",new Vector3(0,.85f,7.44f),new Vector3(-1.53f,.38f,7.44f),74);
                Shot("aft-pair",new Vector3(.124f,.85f,.898f),new Vector3(-.966f,.32f,-.705f),68);
                Shot("salon",new Vector3(0,.87f,4.12f),new Vector3(0,.56f,14.74f),69);
                Shot("divider",new Vector3(0,.84f,12.24f),new Vector3(.968f,.568f,11.25f),71);
            }else if(jet.six||jet.cl500){
                Shot("exit-access",new Vector3(0,.84f,7.145f),new Vector3(-1.56f,.39f,7.71f),75);
                Shot("short-row",new Vector3(0,1.04f,7.076f),new Vector3(-.872f,.36f,7.88f),72);
            }else Shot("exit-aft",new Vector3(0,.89f,4.714f),new Vector3(-1.63f,.41f,4.714f),76);
            Shot("bulkhead",new Vector3(0,.88f,3.78f),new Vector3(0,.60f,13.23f),66);
        }
        Debug.Log("RVTEST "+(jet.original?"B732":jet.six?"B736":"CL")+" "+jet.TrayCount+" trays "+jet.ShadeCount+" shades, individual ray picks");
    }

    static void ClDeckShots(Jet jet)
    {
        var eye=new Vector3(-.52f,.207f,17.914f);
        var target=new Vector3(-.52f,.192f,18.084f);
        Shot("efis",eye,target,97);
        Shot("eng",new Vector3(0,.432f,17.536f),new Vector3(0,.184f,18.078f),51);
        Shot("radio",new Vector3(-.014f,.598f,17.108f),new Vector3(.002f,.018f,17.336f),52);
        jet.ClAction(Jet.Command.ClMapL,1);
        jet.ClAction(Jet.Command.ClAdiL,-1);
        jet.clFuelKgPerHour=1142;
        if(jet.cl400||jet.cl500){
            jet.fourFuelUsedKg=536;
            jet.ClAction(Jet.Command.FourN1L,1);
            jet.ClAction(Jet.Command.FourN1R,-1);
        }
        jet.DrawInstruments(112,1524,3.8f,4,6,251,115,2000,267,true,.68f,118250);
        Shot("rose",eye,target,97);
        Shot("gauges",new Vector3(.001f,.221f,17.773f),new Vector3(0,.196f,18.078f),61);
        jet.ClAction(Jet.Command.ClMapL,1);
        jet.ClAction(Jet.Command.ClAdiL,1);
        if(jet.cl400||jet.cl500){
            jet.ClAction(Jet.Command.FourFuel,1);
            jet.DrawInstruments(112,1524,3.8f,4,6,251,115,2000,267,true,.68f,118250);
            Shot("fuel-used",new Vector3(-.009f,.195f,17.786f),new Vector3(-.009f,.195f,18.075f),57);
        }
        jet.DrawInstruments(112,1524,3.8f,4,6,251,115,2000,267,true,.68f,118250);
        if(jet.cl500){
            var lights=jet.root.GetComponentsInChildren<Light>(true);
            var left=lights.Single(l=>l.name=="Captain map light");
            var right=lights.Single(l=>l.name=="F/O map light");
            if(left.enabled||right.enabled)throw new System.Exception("Map lights should start dark");
            void Chart(string view){
                jet.DrawInstruments(112,1524,3.8f,4,6,251,115,2000,267,true,.68f,118250);
                Shot(view,new Vector3(-.804f,.856f,17.237f),new Vector3(-1.161f,.386f,17.233f),62);
            }
            Chart("chart-off");
            for(int i=0;i<3;i++){
                jet.ClAction(Jet.Command.FiveMapL,1);
                jet.ClAction(Jet.Command.FiveChartL,1);
            }
            if(right.enabled||!left.enabled||Mathf.Abs(left.intensity-2.34f)>.001f)
                throw new System.Exception("Map channel isolation");
            Chart("chart-on");
            jet.ClAction(Jet.Command.FiveMapR,1);
            for(int i=0;i<4;i++)jet.ClAction(Jet.Command.FiveMapL,-1);
            if(left.enabled||!right.enabled)throw new System.Exception("Opposite map channel");
            jet.ClAction(Jet.Command.FiveMapR,-1);
            jet.ClAction(Jet.Command.FiveTest,1);
            jet.DrawInstruments(112,1524,3.8f,4,6,251,115,2000,267,true,.68f,118250);
            Shot("lamp-test",new Vector3(-.231f,.409f,17.68f),new Vector3(-.12f,.33f,18.079f),54);
            Debug.Log("RVTEST 737-500 independent map lights, chart selection and panel light test");
        }
        Debug.Log("RVTEST CL EFIS selections, pressure-free preview and fuel flow fixture");
    }

    static void VerifyOriginal(Jet jet,MeshFilter[] engines)
    {
        jet.OriginalHulls();jet.OriginalHulls();
        Physics.SyncTransforms();
        var hulls=jet.root.GetComponentsInChildren<MeshCollider>();
        if(hulls.Length!=12||hulls.Any(h=>!h.convex||!h.sharedMesh||h.sharedMesh.vertexCount>120))throw new System.Exception("Original hull count");
        void Hit(string name,Vector3 p,Vector3 axis,float d,float gap){
            var hull=hulls.Single(h=>h.name=="Original "+name);
            if(!hull.Raycast(new Ray(p,axis),out var hit,d+.3f)||Mathf.Abs(hit.distance-d)>gap)
                throw new System.Exception("737-200 ray "+name+" "+hit.distance);
        }
        Hit("radome",new Vector3(0,-.52f,22),Vector3.back,.94f,.02f);
        Hit("tube",new Vector3(3,0,3),Vector3.left,1.12f,.02f);
        Hit("cone",new Vector3(0,1.19f,-10.36f),Vector3.forward,1.88f,.02f);
        Hit("fin",new Vector3(0,10,-8.61f),Vector3.down,1.91f,.02f);
        foreach(int s in new[]{-1,1}){
            Hit("wing "+s,new Vector3(13.98f*s,3,2.6f),Vector3.down,3.09f,.125f);
            Hit("stabilizer "+s,new Vector3(5.31f*s,3,-9.06f),Vector3.down,1.09f,.09f);
            Hit("cowl "+s,new Vector3(4.83f*s,-3.2f,6.65f),Vector3.up,.545f,.02f);
            Hit("cowl "+s,new Vector3(6*s,-1.85f,8.15f),Vector3.left*s,.469f,.02f);
        }
        var fans=jet.root.GetComponentsInChildren<MeshFilter>().Where(m=>m.name=="JT8D-17 fan").ToArray();
        if(engines.Length!=2||fans.Length!=2)throw new System.Exception("JT8D assemblies");
        foreach(var m in engines){
            var t=m.transform;
            float margin=m.sharedMesh.vertices.Min(v=>t.TransformPoint(v).y)+3.2f;
            if(Mathf.Abs(margin-.545f)>.004f||Mathf.Abs(t.position.z-8.53f)>.001f||Mathf.Abs(Mathf.Abs(t.position.x)-4.83f)>.001f)
                throw new System.Exception("JT8D reference station "+t.position+" margin "+margin);
        }
        Debug.Log("RVTEST B732 12 neutral hulls, 12 PhysX rays, two JT8D-17 engines");
    }

    static void OriginalExterior(Jet jet)
    {
        Shot("inlet",new Vector3(5.22f,-1.61f,12.25f),new Vector3(4.83f,-1.79f,9),31);
        Shot("fan",new Vector3(-4.87f,-1.776f,10.43f),new Vector3(-4.83f,-1.79f,8.59f),45);
        Shot("fairing",new Vector3(-8.7f,1.29f,11.4f),new Vector3(-4.83f,-.98f,7.69f),38);
        Shot("duct",new Vector3(-4.88f,-1.965f,2.17f),new Vector3(-4.83f,-1.98f,4.82f),36);
        Shot("jt8d",new Vector3(-12,-1.6f,6.4f),new Vector3(-4.83f,-1.61f,6.6f),34);
        Shot("wingtip",new Vector3(-16.74f,.81f,5.78f),new Vector3(-13.87f,-.124f,2.54f),35);
        Shot("tail",new Vector3(10.84f,5.94f,-16.56f),new Vector3(.568f,4.18f,-6.92f),47);
        Shot("tailplane",new Vector3(-6.76f,4.59f,-12.68f),new Vector3(-2.98f,1.59f,-7.02f),44);
        Shot("short-bank",new Vector3(.166f,.84f,13.56f),new Vector3(.974f,.385f,14.71f),71);
        Shot("rear-service",new Vector3(-.09f,.8f,-2.17f),new Vector3(-1.12f,.458f,-3.08f),78);
        var mf=jet.root.GetComponentsInChildren<MeshFilter>();
        var surfaces=mf.Where(m=>m.name=="Fowler flap"||m.name=="CL main flap"||m.name=="CL aft flap"||
            m.name=="CL Krueger"||m.name=="Slat").Select(m=>new {t=m.transform,v=m.sharedMesh.vertices}).ToArray();
        var doors=mf.Where(m=>m.name=="JT8D upper bucket"||m.name=="JT8D lower bucket")
            .Select(m=>new {t=m.transform,v=m.sharedMesh.vertices}).ToArray();
        var rails=mf.Where(m=>m.name=="JT8D reverser frame").ToArray();
        if(rails.Length!=2||rails.Any(m=>m.sharedMesh.bounds.center.sqrMagnitude>.01f||
            Mathf.Abs(Mathf.Abs(m.transform.position.x)-4.83f)>.001f||
            Mathf.Abs(m.transform.position.y+1.98f)>.001f||Mathf.Abs(m.transform.position.z-4.17f)>.001f))
            throw new System.Exception("JT8D fixed rail datum");
        if(doors.Length!=4||surfaces.Length!=38)throw new System.Exception("B732 moving panels "+doors.Length+" / "+surfaces.Length);
        float gap=10,ground=10,wing=10,inboard=10,outboard=10;
        var response=new JetModel.WingResponse();
        float left=0,right=20;
        int samples=0;
        for(int i=0;i<=100;i++){
            jet.Pose(0,0,0,i/100f,0,0,1,0,response,0);
            foreach(var panel in surfaces){
                var frame=panel.t.localToWorldMatrix;
                foreach(var pt in panel.v){
                    var p=frame.MultiplyPoint3x4(pt);
                    float x=Mathf.Abs(p.x);
                    if(x<3.7f||x>6)continue;
                    if(panel.t.name!="CL Krueger"&&panel.t.name!="Slat"){
                        if(x<4.83f)left=Mathf.Max(left,x);
                        else right=Mathf.Min(right,x);
                    }
                    gap=Mathf.Min(gap,Jet.OriginalCowlMargin(p));
                    samples++;
                }
            }
        }
        Shot("flaps",new Vector3(-9.14f,-.37f,.21f),new Vector3(-5.1f,-1.57f,4.14f),43);
        for(int i=0;i<=100;i++){
            jet.OriginalReversePose(i/100f);
            foreach(var panel in doors){
                var t=panel.t;
                var frame=t.localToWorldMatrix;
                if(i==100&&(Mathf.Abs(Quaternion.Angle(t.localRotation,Quaternion.identity)-60)>.01f||
                       Mathf.Abs(t.localPosition.z+.674f)>.002f))throw new System.Exception("JT8D target travel "+t.localPosition);
                foreach(var pt in panel.v){
                    var p=frame.MultiplyPoint3x4(pt);float x=Mathf.Abs(p.x);
                    ground=Mathf.Min(ground,p.y+3.2f);
                    inboard=Mathf.Min(inboard,x-left);outboard=Mathf.Min(outboard,right-x);
                    if(p.z<4.34f)continue;
                    float lead=Jet.OriginalFoil(1,x,0,0).z;
                    float chord=lead-Jet.OriginalFoil(1,x,1,0).z;
                    wing=Mathf.Min(wing,Jet.OriginalFoil(1,x,(lead-p.z)/chord,-1).y-p.y);
                }
            }
            if(i==0||i==25||i==50||i==58||i==75||i==100)
                Shot("reverse-"+i,new Vector3(7.92f,-1.66f,1.86f),new Vector3(4.83f,-1.98f,4.16f),35);
        }
        Debug.Log("RVTEST B732 "+samples+" high lift samples, nacelle gap "+gap+" bucket ground "+ground+" wing "+wing+" in/out flap gaps "+inboard+" / "+outboard);
        if(samples<10000||!(gap>.004f&&ground>.255f&&wing>.047f&&inboard>.01f&&outboard>.01f))
            throw new System.Exception("737-200 high-lift or bucket clearance");
        Shot("landing",new Vector3(-21,2.22f,-25),new Vector3(0,1.52f,5),34);
        jet.OriginalReversePose(0);
        jet.Pose(0,0,0,0,0,0,1,0,response,0);
    }

    static void OriginalDeckShots(Jet jet)
    {
        if(jet.switches.Count<30)throw new System.Exception("737-200 panel inventory");
        var w=new JetModel.WingResponse();
        void Draw(float f){
            bool rollout=f>0||jet.originalReverseRecovering;
            float rpm=jet.originalReverseRecovering?.37f:f==1?.713f:f>0?.18f:.56f;
            jet.PanelState(rollout?1:0,rollout?1:.25f,rollout?1:0,0,true,true,false,"RUN");
            jet.originalReverseExtension=f;jet.originalReverseRequested=f>0;jet.originalReversePower=f==1?.65f:0;
            jet.OriginalReversePose(f);
            jet.equivalentKnots=rollout?86:185;jet.leverThrust=f>0?0:.56f;
            jet.clFuelKgPerHour=rollout?JetModel.OriginalThrust*rpm*rpm*.021f*1800:1100;
            jet.Pose(.01f,.012f,.01f,rollout?1:.25f,rollout?1:0,0,rollout?1:0,rpm,w,.02f);
            jet.DrawInstruments(rollout?44:97,rollout?2:1450,rollout?0:1.1f,rollout?0:2,rollout?0:4,251,95,1800,267,false,rpm,118250);
        }
        Draw(0);
        Shot("steam",new Vector3(0,.48f,17.44f),new Vector3(0,.233f,18.086f),71);
        Shot("gauges",new Vector3(-.505f,.397f,17.77f),new Vector3(-.515f,.225f,18.085f),57);
        Shot("engine-panel",new Vector3(.004f,.334f,17.703f),new Vector3(0,.24f,18.08f),58);
        for(int j=0;j<12;j++)jet.OriginalAction(Jet.Command.OriginalBugL,1);
        Draw(0);
        Shot("speed-bug",new Vector3(-.505f,.397f,17.77f),new Vector3(-.515f,.225f,18.085f),57);
        foreach(float f in new[]{.5f,1}){
            Draw(f);
            Shot(f==1?"rev-indication":"rev-transit",new Vector3(-.039f,.428f,17.802f),new Vector3(-.021f,.344f,18.092f),39);
            if(f==1)Shot("reverse-handles",new Vector3(.28f,.63f,17.258f),new Vector3(0,.182f,17.73f),48);
        }
        // The buckets can stow before the spools reach idle. Even if the
        // pilot has already advanced the throttle, the quadrant must wait.
        jet.originalReverseRecovering=true;
        Draw(0);
        var lever=jet.root.GetComponentsInChildren<Transform>(true).Single(t=>t.name=="Thrust levers");
        if(Quaternion.Angle(lever.localRotation,Quaternion.Euler(-31,0,0))>.05f)
            throw new System.Exception("Forward lever moved during reverse recovery");
        Shot("rev-recovery",new Vector3(-.039f,.428f,17.802f),new Vector3(-.021f,.344f,18.092f),39);
        jet.originalReverseRecovering=false;
        Draw(0);
        if(Quaternion.Angle(lever.localRotation,Quaternion.Euler(-31+63*.56f,0,0))>.05f)
            throw new System.Exception("Forward lever held after reverse recovery");
        Debug.Log("RVTEST B732 forward lever held until idle recovery");
        jet.OriginalAction(Jet.Command.OriginalTest,1);Draw(0);
        Shot("lamp-test",new Vector3(.004f,.334f,17.703f),new Vector3(0,.24f,18.08f),58);
        jet.OriginalAction(Jet.Command.OriginalTest,-1);Draw(0);
    }

    static void OriginalGearShots(Jet jet)
    {
        var w=new JetModel.WingResponse();
        foreach(float g in new[]{0f,.5f,1f}){
            jet.Pose(0,0,0,0,0,0,g,0,w,0);
            Shot("wells-"+Mathf.RoundToInt(g*100),new Vector3(-.43f,-7.1f,4.91f),new Vector3(0,-1.51f,5.72f),53);
        }
        jet.Pose(0,0,0,1,0,0,1,0,w,0);
        foreach(var name in new[]{"Fowler flap","CL main flap","CL aft flap"}){
            var panels=jet.root.GetComponentsInChildren<Transform>().Where(t=>t.name==name).ToArray();
            float target=name=="Fowler flap"?38:name=="CL main flap"?44:65;
            if(panels.Length!=8||panels.Any(t=>Mathf.Abs(Quaternion.Angle(t.rotation,Quaternion.identity)-target)>.16f))
                throw new System.Exception("B732 slot motion "+name);
        }
        var track=jet.root.Find("Classic flap linkages").GetComponent<MeshFilter>().sharedMesh;
        if(track.vertexCount!=1152)throw new System.Exception("B732 carriage count");
        jet.Pose(0,0,0,0,0,0,0,0,w,0);
        Debug.Log("RVTEST B732 24 flap links and 38/44/65 degree triple slots");
    }

    static void VerifySixDisplays(Jet jet)
    {
        var display=jet.root.GetComponentsInChildren<MeshFilter>().Single(m=>m.name=="Flight displays").sharedMesh;
        int count=0;
        void Set(Jet.Command cmd,int step){
            jet.SixAction(cmd,-5);
            jet.SixAction(cmd,step+1);
        }
        void Check(int i,int page,Vector2[] uv){
            for(int j=0;j<4;j++){
                float x=page<0?1435.5f:320*page+.5f+(j>=2?319:0);
                float y=page<0?148.5f:.5f+(j==1||j==2?239:0);
                var p=uv[i*4+j];
                if(Mathf.Abs(p.x*1440-x)>.001f||Mathf.Abs(p.y*320-y)>.001f)
                    throw new System.Exception("B736 DU "+i+" expected page "+page+" got "+p);
            }
        }
        for(int l=-1;l<=3;l++)for(int r=-1;r<=3;r++)
        for(int a=-1;a<=1;a++)for(int b=-1;b<=1;b++){
            Set(Jet.Command.SixMainL,l);Set(Jet.Command.SixMainR,r);
            Set(Jet.Command.SixLowerL,a);Set(Jet.Command.SixLowerR,b);
            var uv=display.uv;
            int[] main={-1,2,1,0,-1};
            Check(0,l==2?-1:0,uv);Check(1,main[l+1],uv);
            Check(2,r==2?-1:0,uv);Check(3,main[r+1],uv);
            Check(4,a<0||b<0||l==1||r==1?-1:1,uv);
            Check(5,a<0||b<0?1:a>0||b>0?2:3,uv);
            count++;
        }
        jet.NGAction(Jet.Command.NgEng,118250);
        Check(1,3,display.uv);Check(3,3,display.uv);
        jet.NGAction(Jet.Command.NgSys,118250);
        Set(Jet.Command.SixMainL,0);Set(Jet.Command.SixMainR,0);
        Set(Jet.Command.SixLowerL,0);Set(Jet.Command.SixLowerR,0);
        Debug.Log("RVTEST B736 six displays "+count+" selector combinations and MFD transfer");
    }

    static void SixGearShots(Jet jet)
    {
        foreach(int sign in new[]{-1,1}){
            var pair=jet.root.GetComponentsInChildren<MeshFilter>().Single(t=>t.name=="Wheel pair "+sign);
            var hub=pair.transform.position;
            var points=pair.sharedMesh.vertices.Select(p=>pair.transform.TransformPoint(p)).ToArray();
            if(Mathf.Abs(hub.x*sign-1.055f)>.002f||Mathf.Abs(hub.z-5.74f)>.001f||
               points.Max(p=>p.y)>-.585f||points.Min(p=>p.y)<-2.025f)
                throw new System.Exception("737-600 wheel bay clearance "+hub+" "+points.Max(p=>p.y));
            Debug.Log("RVTEST B736 stowed wheel "+sign+" top "+points.Max(p=>p.y)+" bottom "+points.Min(p=>p.y));
        }
        Shot("wheel-wells",new Vector3(-.45f,-6.35f,4.65f),new Vector3(0,-1.53f,5.74f),48);
        var rudder=jet.root.Find("Rudder");
        var elevators=jet.root.GetComponentsInChildren<Transform>().Where(t=>t.name=="Elevator").ToArray();
        foreach(int direction in new[]{-1,1,0}){
            jet.Pose(0,direction,direction,0,0,0,0,0,new JetModel.WingResponse(),0);
            float Turn(Transform t)=>Quaternion.Angle(t.localRotation,Quaternion.identity);
            if(elevators.Length!=2||elevators.Any(t=>Mathf.Abs(Turn(t)-23*Mathf.Abs(direction))>.01f)||
               Mathf.Abs(Turn(rudder)-26*Mathf.Abs(direction))>.01f)
                throw new System.Exception("NG rudder or elevator travel");
            if(direction>=0)Shot(direction==0?"tail":"tail-travel",new Vector3(11.7f,7.05f,-17.3f),new Vector3(.82f,4.87f,-6.55f),45);
        }
        Debug.Log("RVTEST B736 two elevators +/-23 rudder +/-26 degrees");
    }

    static void VerifySevenHulls(Jet jet)
    {
        if(jet.six){jet.SixHulls();jet.SixHulls();}else{jet.SevenHulls();jet.SevenHulls();}
        Physics.SyncTransforms();
        var hulls=jet.root.GetComponentsInChildren<MeshCollider>();
        if(hulls.Length!=(jet.six?12:7)||hulls.Any(h=>!h.convex||!h.sharedMesh||h.sharedMesh.vertexCount>120))
            throw new System.Exception("Plain-tip NG hull construction "+hulls.Length);
        void Hit(string name,Vector3 start,Vector3 direction,float distance,float tolerance){
            var h=hulls.Single(m=>m.name==name);
            if(!h.Raycast(new Ray(start,direction),out var result,distance+.3f)||
               Mathf.Abs(result.distance-distance)>tolerance)
                throw new System.Exception("NG contact "+name+" distance "+result.distance);
        }
        if(jet.six){
            Hit("NG cone",new Vector3(0,1.19f,-10.61f),Vector3.forward,1.88f,.025f);
            Hit("NG tube",new Vector3(3,0,2),Vector3.left,1.12f,.022f);
            Hit("NG radome",new Vector3(0,-.36f,22),Vector3.back,.94f,.142f);
            Hit("Fin hull",new Vector3(0,10,-9.14f),Vector3.down,.63f,.025f);
            foreach(int sign in new[]{-1,1}){
                Hit("Wing hull "+sign,new Vector3(17.10f*sign,3,2.56f),Vector3.down,2.05f,.29f);
                Hit("Tailplane hull "+sign,new Vector3(7.05f*sign,3,-9.83f),Vector3.down,.69f,.09f);
                Hit("Cowl hull "+sign,new Vector3(4.83f*sign,-3.2f,11.32f),Vector3.up,.535f,.024f);
                Hit("Cowl hull "+sign,new Vector3(7*sign,-1.742f,11.74f),Vector3.left*sign,1.09f,.025f);
            }
            Debug.Log("RVTEST B736 12 neutral convex hulls, 12 PhysX rays");
            return;
        }
        foreach(int s in new[]{-1,1}){
            Hit("Wing hull "+s,new Vector3(17.10f*s,3,1.04f),Vector3.down,2.05f,.29f);
            Hit("Tailplane hull "+s,new Vector3(7.09f*s,3,-11.61f),Vector3.down,1.18f,.14f);
            Hit("Cowl hull "+s,new Vector3(4.83f*s,-3.2f,9.8f),Vector3.up,.535f,.024f);
            Hit("Cowl hull "+s,new Vector3(7*s,-1.742f,10.22f),Vector3.left*s,1.09f,.025f);
        }
        Hit("Fin hull",new Vector3(0,10,-10.84f),Vector3.down,.655f,.035f);
        Debug.Log("RVTEST 7 neutral convex hulls, 9 PhysX contact rays including tips and cowl clearances");
    }

    static void VerifyCfm(Jet jet,MeshFilter[] nacelles)
    {
        var fans=jet.root.GetComponentsInChildren<MeshFilter>().Where(m=>m.name=="CFM fan").ToArray();
        if(fans.Length!=2||nacelles.Length!=2)throw new System.Exception("CFM count");
        var shape=Jet.NgSection(1.5f*Mathf.PI,1.08f,.991f,.171f);
        var cheek=Jet.NgSection(1.5f*Mathf.PI+.46f,1.08f,.991f,.171f);
        if(Mathf.Abs(shape.y+.909f)>.0001f||cheek.y-shape.y>.04f||cheek.y<=shape.y)
            throw new System.Exception("CFM flattened keel");
        foreach(var core in nacelles){
            Vector3 pos=core.transform.position;
            if(Mathf.Abs(Mathf.Abs(pos.x)-4.83f)>.001f||Mathf.Abs(pos.z-(jet.six?10.75f:jet.er?4.86f:jet.seven?9.23f:6.23f))>.001f)
                throw new System.Exception("CFM station");
            float bottom=core.sharedMesh.vertices.Min(p=>p.y)+pos.y+3.2f;
            float travel=jet.plainNg?.075f:.08f;
            if(Mathf.Abs(bottom+travel-(jet.plainNg?.61f:.64f))>.002f||Mathf.Abs(bottom-travel-(jet.plainNg?.46f:.48f))>.002f)
                throw new System.Exception("NG landing envelope "+bottom);
        }
        foreach(var fan in fans){
            var vertices=fan.sharedMesh.vertices;
            float radius=vertices.Max(v=>new Vector2(v.x,v.y).magnitude);
            float inner=.784f*Mathf.Cos(Mathf.PI/96);
            // Check equal azimuths of the actual 24 blade roots.
            int stride=2*7*19+3*19+2*19+7*2;
            for(int i=0;i<24;i++){
                var at=Jet.NgBlade(i*Mathf.PI*2/24,0,0,-1);
                if(Vector3.Distance(vertices[i*stride],at)>.0001f)throw new System.Exception("CFM blade pitch");
            }
            if(Mathf.Abs(2*radius-1.5494f)>.0001f||inner-radius<.008f)
                throw new System.Exception("CFM fan envelope");
            Debug.Log("RVTEST 24 blades per fan, minimum radial liner margin "+(inner-radius));
        }
    }
    static void SweepHighLift(Jet jet)
    {
        string label=jet.xlr?"XLR inboard flap":jet.longBus?"ACF main flap":jet.neo?"Neo single-slot flap":"Fowler flap";
        var samples=jet.root.GetComponentsInChildren<MeshFilter>(true)
            .Where(m=>m.name==label&&Mathf.Abs(m.transform.position.x)<2.3f)
            .Select(m=>new {pivot=m.transform,points=m.sharedMesh.vertices}).ToArray();
        if(samples.Length!=2)throw new System.Exception("Inboard flap pair");
        float station=JetModel.MainStation(jet.type);
        float span=jet.neo?3.795f:jet.vintage?2.615f:2.86f;
        float gap=10;
        var response=new JetModel.WingResponse();
        int count=0;
        for(int k=0;k<=80;k++){
            jet.Pose(0,0,0,k/80f,0,0,1,0,response,0);
            foreach(var mesh in samples){
                var matrix=jet.root.worldToLocalMatrix*mesh.pivot.localToWorldMatrix;
                foreach(var p in mesh.points){
                    var v=matrix.MultiplyPoint3x4(p);
                    if(Mathf.Abs(Mathf.Abs(v.x)-span)>.402f)continue;
                    gap=Mathf.Min(gap,station-.565f-v.z);
                    count++;
                }
            }
        }
        jet.Pose(0,0,0,0,0,0,1,0,response,0);
        Debug.Log("RVTEST "+prefix+"flap vertex checks "+count+" minimum longitudinal gap to mount "+gap);
        if(count<1000||gap<.005f)throw new System.Exception("Flap trunnion clearance");
        if(jet.neo||jet.vintage)return;
        var pylons=jet.root.GetComponentsInChildren<MeshFilter>().Where(m=>m.name==(jet.six?"CFM56-7B22":jet.er?"CFM56-7B27":jet.seven?"CFM56-7B24":jet.ng?"CFM56-7B26":"LEAP-1B")).ToArray();
        var cuffs=jet.root.GetComponentsInChildren<MeshFilter>().Where(m=>m.name=="Fixed nacelle cuff").ToArray();
        if(pylons.Length!=2||cuffs.Length!=2)throw new System.Exception("Fixed pylon cuffs missing");
        float margin=10;
        foreach(var pylon in pylons){
            var vertices=pylon.sharedMesh.vertices;
            // CFM uses a continuous 46-ring grid, LEAP uses seven patches.
            int samplesOnPylon=jet.ng?33*46:7*7*29;
            for(int k=0;k<samplesOnPylon;k++){
                Vector3 local=vertices[k];
                float x=Mathf.Abs(pylon.transform.position.x+local.x),z=(jet.ng?Jet.NgEngineZ:3.24f)+local.z;
                float lead=Jet.Foil(1,x,0,1).z;
                if(z>lead)continue;
                float chord=lead-Jet.Foil(1,x,1,1).z;
                margin=Mathf.Min(margin,Jet.Foil(1,x,(lead-z)/chord,1).y-(local.y+pylon.transform.position.y));
            }
        }
        Debug.Log("RVTEST "+prefix+"minimum pylon-to-upper-skin margin "+margin);
        if(margin<.02f||margin>1)throw new System.Exception("Pylon through top skin");
    }
    static void CheckStays(Jet jet)
    {
        for(int sign=-1;sign<=1;sign+=2){
            var leg=jet.root.GetComponentsInChildren<Transform>(true).First(c=>c.name=="Oleo "+sign).parent;
            var top=leg.Find("Folding stay 0");var bottom=leg.Find("Folding stay 1");
            var pin=jet.root.TransformPoint(leg.localPosition+(jet.vintage?new Vector3(-sign*.865f,.12f,0):new Vector3(-sign*.969f,.069f,.029f)));
            // A321XLR has 1.270 m main tyres. At design compression the
            // lower pin is 989 mm above the axle, relative to the trunnion.
            float lugY=jet.type==Airliner.A321Xlr?-3.80f+.635f+.989f+.94f:
                jet.vintage?-.475f:jet.neo?-1.311f:-.631f;
            var lug=leg.TransformPoint(Vector3.up*lugY);
            if(Vector3.Distance(top.position,pin)>.0001f||
               Vector3.Distance(top.TransformPoint(Vector3.forward*(jet.vintage?.548f:jet.neo?.88f:.628f)),bottom.position)>.0001f||
               Vector3.Distance(bottom.TransformPoint(Vector3.forward*(jet.vintage?.548f:jet.neo?.88f:.628f)),lug)>.0001f)
                throw new System.Exception("Main stay pin alignment "+sign);
        }
    }
    static void VerifyLinks(Jet jet)
    {
        for(int s=-1;s<=1;s++){
            Transform oleo=null;
            foreach(var child in jet.root.GetComponentsInChildren<Transform>(true))
                if(child.name=="Oleo "+s)oleo=child;
            var upper=oleo.parent.Find("Torque link 0");
            var lower=oleo.parent.Find("Torque link 1");
            float l=s==0?.398f:.477f;
            for(int j=0;j<=18;j++){
                jet.Contact(s+1,-.2f+j*.025f,s==0?(j-9)*3:0,0);
                Vector3 pin=oleo.TransformPoint(new Vector3(0,s==0?.168f:.224f,-.112f));
                if(Vector3.Distance(upper.TransformPoint(Vector3.forward*l),lower.position)>.0001f||
                   Vector3.Distance(lower.TransformPoint(Vector3.forward*l),pin)>.0001f)
                    throw new System.Exception("Torque link separation");
            }
            jet.Contact(s+1,0,0,0);
        }
        Debug.Log("RVTEST 57 strut and steering poses, pin closure within 0.1 mm");
    }
    static void CompareNose(Jet jet)
    {
        var rt=new RenderTexture(720,450,24);
        var tex=new Texture2D(720,450,TextureFormat.RGB24,false);
        cam.targetTexture=rt;
        Color32[] Grab(){
            cam.Render();RenderTexture.active=rt;
            tex.ReadPixels(new Rect(0,0,720,450),0,0);tex.Apply();
            return tex.GetPixels32();
        }
        var deck=jet.root.Find(jet.er||jet.vintage?"Cabin":jet.longBus?"Cabin/A321 flight deck":"Cabin/A320 cockpit");
        var visible=deck.GetComponentsInChildren<Renderer>().Where(r=>r.enabled).ToArray();
        var shadows=visible.Select(r=>r.shadowCastingMode).ToArray();
        var panes=jet.root.GetComponentsInChildren<MeshRenderer>()
            .Where(r=>r.name.StartsWith("Flight deck pane ")).ToArray();
        var glass=panes.Select(r=>r.sharedMaterial).ToArray();
        var mask=new Material(Shader.Find("Unlit/Color"));
        Color32[] full,shell;
        try{
            // Measure geometry outside the skin. The panes block the expected
            // view into the cockpit and cockpit shadows must not alter either frame.
            foreach(var pane in panes)pane.sharedMaterial=mask;
            foreach(var r in visible)r.shadowCastingMode=ShadowCastingMode.Off;
            full=Grab();
            foreach(var r in visible)r.enabled=false;
            shell=Grab();
        }finally{
            for(int i=0;i<visible.Length;i++){
                visible[i].enabled=true;
                visible[i].shadowCastingMode=shadows[i];
            }
            for(int i=0;i<panes.Length;i++)panes[i].sharedMaterial=glass[i];
            cam.targetTexture=null;RenderTexture.active=null;rt.Release();
            Object.DestroyImmediate(tex);Object.DestroyImmediate(rt);Object.DestroyImmediate(mask);
        }
        int diff=0;
        for(int i=0;i<full.Length;i++){
            int change=Mathf.Abs(full[i].r-shell[i].r)+Mathf.Abs(full[i].g-shell[i].g)+Mathf.Abs(full[i].b-shell[i].b);
            if(change>65){
                if(diff<20)Debug.Log("RVTEST pixel "+i%720+" "+i/720+" "+full[i]+" vs "+shell[i]);
                diff++;
            }
        }
        Debug.Log("RVTEST "+(jet.original?"737-200":jet.er?"737-900ER":jet.cl500?"737-500":jet.cl400?"737-400":jet.clSeries?"737-300":"Airbus")+" exterior cockpit difference "+diff+" pixels of "+full.Length);
        if(diff>15)throw new System.Exception("Cockpit penetrates outside skin");
    }
    static void VerifyAirbus(Jet jet)
    {
        var all=jet.root.GetComponentsInChildren<Transform>(true);
        var wheels=all.Where(t=>t.name.StartsWith("Oleo ")).ToArray();
        if(wheels.Length!=3)throw new System.Exception("Airbus strut count");
        foreach(var leg in wheels){
            float expected=leg.name=="Oleo 0"?15.99f:jet.a318?5.74f:(jet.a319||jet.a319n)?4.95f:jet.xlr?-.916f:jet.longBus?-.91f:3.35f;
            if(Mathf.Abs(leg.position.z-expected)>.001f)throw new System.Exception("Airbus axle station");
        }
        for(int k=0;k<4;k++){
            float expected=jet.classic?(k%2==0?16.04f:-15.52f):(k%2==0)?16.02f:jet.a318?-2.35f:(jet.a319||jet.a319n)?-4.75f:jet.acf?-15.41f:-8.47f;
            if(Mathf.Abs(jet.DoorPosition(k).z-expected)>.001f)throw new System.Exception("Airbus door station");
        }
        Debug.Log("RVTEST "+prefix+"landing footprint and four door stations verified");
        if(!jet.longBus)return;
        var windows=jet.classic?Jet.ClassicWindows().ToArray():Jet.AcfWindows(jet.xlr).ToArray();
        if(jet.classic){
            if(windows.Length!=52||!windows.Contains(7.22f)||!windows.Contains(-3.73f)||
               windows.Zip(windows.Skip(1),(a,b)=>b-a).Min()<.5339f)throw new System.Exception("A321-231 window stations");
        }else if(jet.xlr){
            VerifyXlr(jet,all,windows);
        }else if(windows.Length!=50||windows.Zip(windows.Skip(1),(a,b)=>b-a).Min()<.5339f||
            !windows.Contains(2.36f)||!windows.Contains(1.52f)||!windows.Contains(-5.76f))
            throw new System.Exception("ACF window stations");
        var pairs=all.Where(t=>t.name=="ACF aft flap").ToArray();
        var slats=all.Where(t=>t.name.StartsWith("Neo slat ")).ToArray();
        if(pairs.Length!=(jet.xlr?6:10)||pairs.Any(t=>t.parent.name!="ACF main flap")||slats.Length!=14)
            throw new System.Exception("ACF high-lift hierarchy");
        var rest=pairs.Select(t=>t.localPosition).ToArray();
        var basePos=pairs.Select(t=>t.parent.localPosition).ToArray();
        var wings=new JetModel.WingResponse();
        void Set(float f,float clean){
            jet.acfCleanOne=clean;
            jet.Pose(0,0,0,f,0,0,1,0,wings,0);
        }
        Set(.25f,1);
        for(int i=0;i<pairs.Length;i++){
            var t=pairs[i];
            if((t.localPosition-rest[i]).magnitude>.0001f||(t.parent.localPosition-basePos[i]).magnitude>.0001f||
                Quaternion.Angle(t.parent.localRotation,Quaternion.identity)>.01f)
                throw new System.Exception("Airborne CONF 1 must retract both flap elements");
        }
        if(slats.Any(t=>Mathf.Abs(Quaternion.Angle(t.localRotation,Quaternion.identity)-18)>.01f))
            throw new System.Exception("Airborne CONF 1 slat angle");
        float minTravel=10;
        for(int step=0;step<=80;step++){
            Set(step/80f,0);
            for(int i=0;i<pairs.Length;i++){
                var t=pairs[i];
                float delta=rest[i].z-t.localPosition.z;
                if(delta<-.0001f||delta>.1231f)throw new System.Exception("ACF secondary track limits");
                if(step==80)minTravel=Mathf.Min(minTravel,delta);
                if(step%20==0){
                    float target=new float[]{0,10,14,jet.xlr?26:21,jet.classic?25:34}[step/20];
                    if(Mathf.Abs(Quaternion.Angle(t.parent.localRotation,Quaternion.identity)-target)>.02f)
                        throw new System.Exception("ACF detent angle");
                }
            }
        }
        if(minTravel<.1229f)throw new System.Exception("ACF slot failed to open");
        Debug.Log("RVTEST "+(jet.classic?"A321-231":"ACF")+" CONF 1, 1+F, 2, 3, FULL and second track travel "+minTravel);
        Set(0,0);
    }
    static void VerifyA318(Jet jet)
    {
        jet.A319FuselageHulls();jet.A319FuselageHulls();
        Physics.SyncTransforms();
        var hulls=jet.root.GetComponentsInChildren<MeshCollider>();
        if(hulls.Length!=15||hulls.Any(h=>!h.convex||!h.sharedMesh||h.sharedMesh.vertexCount>126))
            throw new System.Exception("A318 hull count or complexity");
        void Probe(string name,Vector3 from,Vector3 dir,float range,float tolerance){
            var target=hulls.Single(h=>h.name==name);
            if(!target.Raycast(new Ray(from,dir),out var contact,range+tolerance+.1f)||Mathf.Abs(contact.distance-range)>tolerance)
                throw new System.Exception("A318 ray "+name+" "+contact.distance);
        }
        foreach(int s in new[]{-1,1}){
            Probe("Wing hull "+s,new Vector3(16.82f*s,2,2.03f),Vector3.down,1.45f,.23f);
            Probe("Fence hull "+s,new Vector3(18*s,.44f,1.82f),Vector3.left*s,.97f,.045f);
            Probe("Tailplane hull "+s,new Vector3(3.35f*s,3,-7.15f),Vector3.down,1.51f,.13f);
            Probe("Cowl hull "+s,new Vector3(5.75f*s,-3.8f,10.914f),Vector3.up,.631f,.027f);
        }
        Probe("Fin hull",new Vector3(0,10,-9.12f),Vector3.down,1.01f,.062f);
        Probe("Fin hull",new Vector3(2,5.35f,-6.45f),Vector3.left,1.79f,.09f);
        Probe("A318 radome",new Vector3(0,-.963f,23),Vector3.back,1.941f,.014f);
        Probe("A318 pressure barrel",new Vector3(-3,0,10),Vector3.right,1.025f,.02f);
        Probe("A318 belly",new Vector3(0,-4,6.79f),Vector3.up,1.784f,.025f);
        Debug.Log("RVTEST A318 15 convex hulls and 13 PhysX contact rays");
        var windows=Jet.A318Windows().ToArray();
        if(windows.Length!=28||windows.Zip(windows.Skip(1),(a,b)=>b-a).Min()<.5339f||
            windows.Count(z=>Mathf.Abs(z-8.17f)<.001f)!=1||jet.ShadeCount!=54||jet.TrayCount!=87)
            throw new System.Exception("A318 cabin "+jet.ShadeCount+" / "+jet.TrayCount);
        int index=0;
        foreach(int side in new[]{-1,1})foreach(float z in windows){
            bool found=jet.FindShade(new Ray(new Vector3(1.554f*side,.65f,z),new Vector3(.243f*side,-.158f,0)),1,out int id,out float distance);
            if(Mathf.Abs(z-8.17f)<.001f){
                if(found)throw new System.Exception("A318 blocked escape hatch");
            }else if(!found||id!=index++||distance<=.1f||distance>.5f)
                throw new System.Exception("A318 shade "+z);
        }
        Debug.Log("RVTEST A318 28 windows per side, 54 shade picks and two clear exits");
    }
    static void A318CabinShots(Jet jet)
    {
        var response=new JetModel.WingResponse();
        void Advance(){for(int i=0;i<50;i++)jet.Pose(0,0,0,0,0,0,1,0,response,.02f);}
        Shot("cabin",new Vector3(.05f,.96f,12.60f),new Vector3(0,.52f,-1),70);
        Shot("curtain",new Vector3(0,.88f,14.92f),new Vector3(-.168f,.542f,12.76f),76);
        Shot("exits",new Vector3(.047f,.837f,7.97f),new Vector3(-1.89f,.383f,8.17f),68);
        Shot("cross-aisle",new Vector3(0,.87f,-2.37f),new Vector3(0,.47f,-.43f),85);
        Shot("row19",new Vector3(.12f,.95f,-.34f),new Vector3(-.947f,.43f,-1.27f),81);
        Shot("psu",new Vector3(.064f,.68f,7.66f),new Vector3(-1.12f,1.246f,7.83f),48);
        Shot("galley-aft",new Vector3(.055f,.77f,-2.24f),new Vector3(.938f,.38f,-3.085f),71);
        Shot("rear-phone",new Vector3(-.605f,.74f,-2.587f),new Vector3(-1.048f,.57f,-1.66f),55);
        int shade=System.Array.FindIndex(Jet.A318Windows().ToArray(),z=>Mathf.Abs(z-3.632f)<.01f);
        if(shade<0)throw new System.Exception("A318 window station");
        jet.ToggleShade(shade);Advance();
        if(jet.ShadePosition(shade)!=1||jet.ShadePosition(shade+27)!=0)
            throw new System.Exception("A318 shade independence");
        Shot("shade",new Vector3(-1.19f,.676f,3.562f),new Vector3(-2.245f,.396f,3.632f),65);
        jet.ToggleShade(shade);Advance();
        var eye=new Vector3(-.554f,.65f,A318Seats.Row(5)+.13f);
        var aim=new Vector3(-.554f,.32f,A318Seats.Row(4)-.308f);
        if(!jet.FindTray(new Ray(eye,aim-eye),1,out int seat,out float distance)||seat!=A318Seats.First(4)||distance>.95f)
            throw new System.Exception("A318 table ray "+seat);
        Shot("seatback",eye,aim,77);
        jet.ToggleTray(seat);Advance();
        if(jet.TrayPosition(seat)!=1||jet.TrayPosition(seat+1)!=0)throw new System.Exception("A318 independent tray");
        Shot("table",eye,aim,77);
        jet.ToggleTray(seat);Advance();
        if(jet.TrayPosition(seat)!=0||jet.ShadePosition(shade)!=0)throw new System.Exception("A318 cabin reset");
        foreach(float level in new[]{.18f,1f}){
            jet.SetCabinLevel(level);Advance();
            Shot(level<1?"dimmed":"bright",new Vector3(0,.886f,7.36f),new Vector3(0,.681f,14.82f),73);
        }
        Debug.Log("RVTEST A318 87 tables 54 shades via Pose, isolated open and close");
    }

    static void A318DeckShots(Jet jet)
    {
        var response=new JetModel.WingResponse();
        void Draw(bool mode,float extension,string cue){
            jet.steepActive=jet.steepSelected=mode;
            jet.steepExtension=extension;jet.steepCue=cue;
            jet.FlapSelector=4;jet.acfCleanOne=0;
            jet.equivalentKnots=131;jet.leverThrust=.29f;jet.clFuelKgPerHour=711;
            jet.PanelState(1,1,0,0,true,true,false,"RUN");
            jet.Pose(0,0,0,1,0,0,1,.42f,response,.02f);
            var handle=jet.root.GetComponentsInChildren<Transform>(true).Single(t=>t.name=="Airbus speed brake");
            if(Quaternion.Angle(handle.localRotation,Quaternion.Euler(mode?-36:36,0,0))>.05f)
                throw new System.Exception("A318 speed brake lever disagreement");
            jet.DrawInstruments(67,extension>0&&extension<1?21:267,-6.43f,3,0,91,68,900,91,false,.42f,118250);
        }
        jet.SelectCeoPage(Jet.Command.EcamFlight);
        Draw(false,0,"");
        Shot("normal",new Vector3(-.016f,.086f,18.684f),new Vector3(0,-.205f,19.195f),44);
        Draw(true,1,"");
        Shot("steep",new Vector3(-.016f,.086f,18.684f),new Vector3(0,-.205f,19.195f),44);
        Shot("steep-key",new Vector3(.233f,.72f,17.316f)+jet.DeckOffset,new Vector3(.254f,1.14f,17.283f)+jet.DeckOffset,46);
        Shot("isis",new Vector3(-.172f,.274f,18.925f),new Vector3(-.162f,-.202f,19.204f),39);
        Draw(true,8f/30,"FLARE");
        Shot("flare",new Vector3(-.016f,.086f,18.684f),new Vector3(0,-.205f,19.195f),44);
        Debug.Log("RVTEST A318 FULL speed brake handle at both 30 and 8 degrees");
        jet.FlapSelector=-1;jet.steepActive=jet.steepSelected=false;
        jet.steepExtension=0;jet.steepCue="";
        jet.PanelState(0,.25f,0,0,true,true,false,"RUN");
        jet.leverThrust=.68f;jet.acfCleanOne=1;jet.equivalentKnots=JetModel.EquivalentKnots(121,1.064f);
        jet.Pose(0,0,0,.25f,0,0,0,.69f,response,.02f);
        jet.DrawInstruments(116,1480,3.2f,3,7,248,119,1800,268,true,.69f,118250);
    }

    static void A318MainDoors(Jet jet)
    {
        var frame=new JetModel.WingResponse();
        var parts=jet.root.GetComponentsInChildren<MeshFilter>(true);
        float separation=10,headroom=10,web=10;
        foreach(int s in new[]{-1,1}){
            var door=parts.Single(m=>m.name==(jet.a319n?"A319neo main door ":"A318 main door ")+s);
            var wheel=parts.Single(m=>m.name=="Wheel pair "+s);
            var skin=door.sharedMesh.vertices;
            var rubber=wheel.sharedMesh.vertices;
            var strut=wheel.transform.parent.parent;
            jet.ResetContacts(0);
            for(int i=0;i<=160;i++){
                float g=i/160f;
                jet.Pose(0,0,0,0,0,0,g,0,frame,0);
                float angle=Quaternion.Angle(door.transform.localRotation,Quaternion.identity);
                float leg=Quaternion.Angle(strut.localRotation,Quaternion.identity);
                if((i==0||i==160)&&angle>.005f||g<.19f&&Mathf.Abs(leg-81.75f)>.01f||
                   g>.81f&&leg>.01f||g>=.19f&&g<=.81f&&Mathf.Abs(angle-102)>.01f)
                    throw new System.Exception("A318 gear timing "+g+" angle "+angle+" strut "+leg);
                // Distances to two conservative cylindrical envelopes, in
                // axle space. Include rivets, inner ribs and the door edges.
                var toWheel=wheel.transform.worldToLocalMatrix*door.transform.localToWorldMatrix;
                foreach(var v in skin){
                    Vector3 p=toWheel.MultiplyPoint3x4(v);
                    float axial=Mathf.Abs(Mathf.Abs(p.x)-.465f)-.196f;
                    float radial=Mathf.Sqrt(p.y*p.y+p.z*p.z)-.56f;
                    separation=Mathf.Min(separation,Mathf.Max(axial,radial));
                }
                if(i==0){
                    var toRoot=jet.root.worldToLocalMatrix*wheel.transform.localToWorldMatrix;
                    foreach(var v in rubber){
                        Vector3 p=toRoot.MultiplyPoint3x4(v);
                        headroom=Mathf.Min(headroom,-.562f-p.y);
                        web=Mathf.Min(web,Jet.BayHalf-Mathf.Abs(p.z-JetModel.MainStation(jet.type)));
                    }
                }
            }
        }
        Debug.Log("RVTEST "+(jet.a319n?"A319neo":"A318")+" main doors 322 samples, wheel envelope "+separation+" roof "+headroom+" web "+web);
        if(separation<.01f||headroom<.01f||web<.05f)throw new System.Exception("A318 wheel bay interference");
    }

    static void A318Surfaces(Jet jet)
    {
        var response=new JetModel.WingResponse();
        var parts=jet.root.GetComponentsInChildren<Transform>(true);
        var panels=parts.Where(t=>t.name.StartsWith("Neo spoiler ")).ToArray();
        var elevators=parts.Where(t=>t.name=="A318 elevator").ToArray();
        var rudder=parts.Single(t=>t.name=="A318 rudder");
        if(panels.Length!=10||elevators.Length!=2)throw new System.Exception("A318 actuator count");
        foreach(float angle in new[]{0f,30f,8f}){
            jet.steepExtension=angle/30;
            foreach(float roll in new[]{-1f,1f,0f}){
                jet.Pose(roll,roll,roll,1,0,0,1,.36f,response,0);
                foreach(var panel in panels){
                    bool pair=panel.name=="Neo spoiler 3"||panel.name=="Neo spoiler 4";
                    float expected=Mathf.Clamp((pair?angle:0)+roll*Mathf.Sign(panel.position.x)*23.52f,0,48);
                    if(Mathf.Abs(Quaternion.Angle(panel.localRotation,Quaternion.identity)-expected)>.05f)
                        throw new System.Exception("A318 roll mixing "+panel.name);
                }
                if(elevators.Any(t=>Mathf.Abs(Quaternion.Angle(t.localRotation,Quaternion.identity)-(roll>0?30:roll<0?15:0))>.05f)||
                   Mathf.Abs(Quaternion.Angle(rudder.localRotation,Quaternion.identity)-Mathf.Abs(roll)*30)>.05f)
                    throw new System.Exception("A318 empennage travel");
                if(roll==1&&angle==0)Shot("tail-travel",new Vector3(-13,5.77f,-17.44f),new Vector3(0,4.56f,-7.36f),43);
            }
            Shot("spoilers-"+angle,new Vector3(-15.31f,2.08f,.24f),new Vector3(-8.8f,-.26f,5.65f),34);
            if(angle==30){
                Shot("approach",new Vector3(-36,-3.3f,35.13f),new Vector3(0,1.61f,5.33f),33);
                Shot("flaps",new Vector3(-12.94f,.92f,-.72f),new Vector3(-8.67f,-.91f,4.41f),36);
            }
        }
        jet.steepExtension=0;
        jet.Pose(0,0,0,1,1,0,1,0,response,0);
        if(panels.Any(t=>Mathf.Abs(Quaternion.Angle(t.localRotation,Quaternion.identity)-48)>.04f))
            throw new System.Exception("A318 ground spoilers");
        Shot("spoilers-ground",new Vector3(-15.31f,2.08f,.24f),new Vector3(-8.8f,-.26f,5.65f),34);
        var logo=jet.root.GetComponentsInChildren<Light>(true).Where(l=>l.name.StartsWith("A318 logo beam")).ToArray();
        if(logo.Length!=2||logo.Any(l=>!l.enabled))throw new System.Exception("A318 approach logo lights");
        jet.ResetContacts(0);
        for(int i=0;i<2;i++)jet.Pose(0,0,0,0,0,0,0,0,response,.02f);
        if(logo.Any(l=>l.enabled))throw new System.Exception("A318 clean logo lights");
        jet.Contact(0,0,0,0);
        jet.Pose(0,0,0,0,0,0,1,0,response,.02f);
        if(logo.Any(l=>!l.enabled))throw new System.Exception("A318 ground logo lights");
        jet.ResetContacts(0);
        Debug.Log("RVTEST A318 two logo beams, landing configuration, clean flight and ground");
        Debug.Log("RVTEST A318 ten spoilers, 30 and 8 degree approach pairs, roll mixing, 48 ground, asymmetric elevators");
    }


    static void VerifyDualVhf(Jet jet)
    {
        bool radio2=false;
        int other=0,one=0,two=0,active=118250;
        void Save(bool tx,int alt,int stby1,int stby2){radio2=tx;other=alt;one=stby1;two=stby2;}
        jet.BindA319Radio(false,123450,118500,124000,Save);
        void Press(Jet.Command cmd)=>active=jet.A319Action(cmd,active,1);
        Press(Jet.Command.Rmp2Khz);Press(Jet.Command.Rmp2Swap);Press(Jet.Command.Rmp2Tx);
        if(!radio2||active!=124025||other!=118250||one!=118500||two!=123450)
            throw new System.Exception("Second radio transfer or save");
        jet.BindA319Radio(false,118000,118000,118000,null);
        jet.BindA319Radio(radio2,other,one,two,Save);
        Press(Jet.Command.Rmp1Tx);
        if(radio2||active!=118250||other!=124025||one!=118500||two!=123450)
            throw new System.Exception("Radio restoration");
        jet.BindA319Radio(false,123450,118500,124000,null);
        Debug.Log("RVTEST "+prefix+" dual VHF tune, transfer, save callback and restore");
    }
    static void VerifyA319(Jet jet)
    {
        if(jet.a319n){VerifyNeo19(jet);return;}
        if(jet.a318){VerifyA318(jet);return;}
        jet.A319FuselageHulls();
        jet.A319FuselageHulls();
        Physics.SyncTransforms();
        var hulls=jet.root.GetComponentsInChildren<MeshCollider>();
        if(hulls.Length!=15||hulls.Any(h=>!h.convex||!h.sharedMesh||h.sharedMesh.vertexCount>120))
            throw new System.Exception("A319 hull count or complexity");
        void Hit(string target,Vector3 o,Vector3 dir,float travel,float tolerance){
            var hull=hulls.Single(h=>h.name==target);
            if(!hull.Raycast(new Ray(o,dir),out var contact,travel+.41f)||Mathf.Abs(contact.distance-travel)>tolerance)
                throw new System.Exception(target+" coverage "+contact.distance);
        }
        foreach(int s in new[]{-1,1}){
            Hit("Wing hull "+s,new Vector3(16.82f*s,2,1.24f),Vector3.down,1.45f,.23f);
            Hit("Fence hull "+s,new Vector3(18*s,.44f,1.03f),Vector3.left*s,.97f,.045f);
            Hit("Tailplane hull "+s,new Vector3(6.16f*s,3,-11.14f),Vector3.down,1.43f,.14f);
            Hit("Cowl hull "+s,new Vector3(5.75f*s,-3.8f,10.124f),Vector3.up,.631f,.027f);
        }
        Hit("Fin hull",new Vector3(0,10,-10.85f),Vector3.down,2.069f,.04f);
        Hit("Fin hull",new Vector3(-1,1.85f,-12.06f),Vector3.right,.78f,.053f);
        Hit("A319 radome",new Vector3(0,-.963f,23),Vector3.back,1.941f,.014f);
        Hit("A319 pressure barrel",new Vector3(-3,0,10),Vector3.right,1.025f,.02f);
        Hit("A319 belly",new Vector3(0,-4,6),Vector3.up,1.784f,.025f);
        Debug.Log("RVTEST A319 15 convex hulls and 13 PhysX contact rays");
        var windows=Jet.A319Windows().ToArray();
        if(windows.Length!=31||windows.Zip(windows.Skip(1),(a,b)=>b-a).Min()<.5339f||
           windows.Count(x=>Mathf.Abs(x-7.38f)<.001f)!=1||jet.ShadeCount!=60)
            throw new System.Exception("A319 passenger window stations");
        int index=0;
        foreach(int s in new[]{-1,1})foreach(float z in windows){
            var ray=new Ray(new Vector3(1.554f*s,.65f,z),new Vector3(.243f*s,-.158f,0));
            bool found=jet.FindShade(ray,1,out int id,out float distance);
            if(Mathf.Abs(z-7.38f)<.001f){
                if(found)throw new System.Exception("Shade obstructing overwing exit");
                continue;
            }
            if(!found||id!=index||distance<=.1f||distance>.5f)throw new System.Exception("A319 shade pick "+index);
            index++;
        }
        int chosen=System.Array.FindIndex(windows,z=>Mathf.Abs(z-3.91f)<.01f);
        jet.ToggleShade(chosen);jet.StepShades(.21f);
        if(Mathf.Abs(jet.ShadePosition(chosen)-.5f)>.001f)throw new System.Exception("Shade midpoint");
        jet.StepShades(.21f);
        if(jet.ShadePosition(chosen)<.999f||jet.ShadePosition(chosen+30)!=0)throw new System.Exception("Shade isolation");
        Shot("shade",new Vector3(-1.19f,.676f,3.796f),new Vector3(-2.245f,.396f,3.897f),65);
        jet.ToggleShade(chosen);jet.StepShades(.5f);
        Debug.Log("RVTEST A319 60 shades, 2 exit exclusions, half and full travel");
        var wing=new JetModel.WingResponse();
        void Move(float f){
            jet.SetEntries(f,0,0,0);
            jet.Pose(0,0,0,0,0,0,1,0,wing,.02f);
        }
        var origin=jet.DoorPosition(0);
        jet.AirstairsSelected=true;
        jet.Contact(1,0,0,0);
        var stairs=jet.root.Find("Integral stairs");
        var flights=stairs.GetComponentsInChildren<MeshFilter>(true)
            .Select(m=>new{frame=m.transform,points=m.sharedMesh.vertices}).ToArray();
        var handles=flights.Where(f=>f.frame.name=="Stair grip").ToArray();
        if(handles.Length!=4)throw new System.Exception("A319 handrail count");
        float railGap=9,treadGap=9,slotGap=9;
        var normal=new Vector3(-3.25f,3.34f,0).normalized;
        for(int i=0;i<=240;i++){
            float f=1-Mathf.Abs(120-i)/120f;
            Move(f);
            if(jet.StairVisible&&(jet.DoorPosition(0)-origin).magnitude<1)
                throw new System.Exception("Door did not clear stairs");
            if(jet.StairVisible){
                foreach(var bar in handles){
                    // The handrail moves within a flight. Check both the
                    // centreline and the upper corners of the sawtooth treads.
                    var flight=bar.frame.parent.parent;
                    var top=flight==stairs?Vector3.zero:new Vector3(-.104f,.107f,0);
                    var local=flight.worldToLocalMatrix*bar.frame.localToWorldMatrix;
                    for(int n=0;n<=8;n++){
                        var p=local.MultiplyPoint3x4(new Vector3(-1.67f*n/8,.87f-1.625f*n/8,0))-top;
                        railGap=Mathf.Min(railGap,Mathf.Abs(p.z)-.025f);
                        treadGap=Mathf.Min(treadGap,Vector3.Dot(p,normal)-.025f-.153f);
                    }
                }
                if(f<.675f)foreach(var part in flights){
                    var m=jet.root.worldToLocalMatrix*part.frame.localToWorldMatrix;
                    foreach(var v in part.points){
                        var p=m.MultiplyPoint3x4(v);
                        if(p.x< -2.02f||p.x> -1.32f)continue;
                        slotGap=Mathf.Min(slotGap,Mathf.Min(p.y+1.466f,-.524f-p.y));
                    }
                }
            }
            if(i==94)Shot("unfold",new Vector3(-8,1.3f,20.45f),new Vector3(-3.62f,-.85f,16.02f),47);
            if(i==120){
                var foot=jet.StairFoot;
                if((foot-new Vector3(-5.288f,-3.8f,16.02f)).magnitude>.002f)
                    throw new System.Exception("Stair reach "+foot);
                Shot("stairs",new Vector3(-8.98f,-.22f,22.07f),new Vector3(-3.51f,-1.37f,16.02f),45);
                Shot("boarding",new Vector3(-6.18f,-2.15f,15.804f),new Vector3(-2.47f,-.47f,16.02f),65);
                foreach(float load in new[]{-.05f,.05f,0}){
                    jet.Contact(1,load,0,0);Move(f);
                    if(Mathf.Abs(jet.StairFoot.y+3.8f-load)>.002f)
                        throw new System.Exception("Stair suspension tracking");
                }
            }
        }
        Debug.Log("RVTEST A319 stair rail centre, tread and cassette margins "+railGap+" / "+treadGap+" / "+slotGap);
        if(railGap<.04f||treadGap<.005f||slotGap<.003f||slotGap==9)
            throw new System.Exception("Stair folding clearance");
        if(jet.StairVisible)throw new System.Exception("Stair stowage");
        jet.AirstairsSelected=false;Move(1);
        if(jet.StairVisible||(jet.DoorPosition(0)-origin).magnitude<1)throw new System.Exception("Jet bridge mode");
        Move(0);jet.AirstairsSelected=true;
        Debug.Log("RVTEST A319 241 boarding poses, jet bridge mode and three contact heights");
    }
    static void VerifyClassic(Jet jet,MeshFilter[] all,MeshFilter[] engines)
    {
        var fans=all.Where(m=>m.name=="V2500 fan").ToArray();
        if(fans.Length!=2||Jet.IaeBlades!=22||Mathf.Abs(Jet.IaeFanRadius-.80645f)>.0001f)
            throw new System.Exception("V2500 fan geometry");
        float[] z={.94f,2.10f,2.77f,3.22f,4.15f,5.26f};
        float[] width={2.01f,2.01f,1.98f,1.93f,1.64f,1.24f};
        float[] upper={.99f,1,.97f,.93f,.78f,.60f},lower={1.10f,1.11f,1.07f,1.03f,.86f,.64f};
        for(int i=0;i<6;i++)
            if(Mathf.Abs(Jet.IaeSection(0,z[i]).x*2-width[i])>.0001f||
               Mathf.Abs(Jet.IaeSection(Mathf.PI*.5f,z[i]).y-upper[i])>.0001f||
               Mathf.Abs(Jet.IaeSection(Mathf.PI*1.5f,z[i]).y+lower[i])>.0001f)
                throw new System.Exception("IAE station "+i);
        float gap=10;
        foreach(var e in engines){
            var center=e.transform.position;
            if(Mathf.Abs(Mathf.Abs(center.x)-5.75f)>.001f||Mathf.Abs(center.z-5.67f)>.001f)
                throw new System.Exception("IAE engine axis "+center);
            var f=fans.Single(m=>m.transform.position==center);
            var fan=f.sharedMesh.vertices;
            float radius=fan.Max(p=>new Vector2(p.x,p.y).magnitude);
            if(Mathf.Abs(radius-.80645f)>.0001f||.814f-radius<.007f)
                throw new System.Exception("V2500 running clearance "+radius);
            for(int n=0;n<22;n++){
                var tip=Jet.IaeBlade(n,0,1,1);
                if(!fan.Any(v=>(v-tip).sqrMagnitude<1e-9f))throw new System.Exception("V2500 fan sector "+n);
            }
            foreach(var v in e.sharedMesh.vertices.Take(33*61)){
                float x=Mathf.Abs(v.x+center.x),a=Jet.NeoFoil(1,x,0,0).z,b=Jet.NeoFoil(1,x,1,0).z;
                float t=(a-Jet.IaeLip-v.z)/(a-b);
                if(t>=0&&t<=1)gap=Mathf.Min(gap,Jet.NeoFoil(1,x,t,1).y-v.y-center.y);
            }
        }
        if(gap<.022f||gap>.18f)throw new System.Exception("V2500 pylon clearance "+gap);
        Debug.Log("RVTEST V2500 six cross sections, 22 blades each, radial gap 7.55 mm, pylon roof margin "+gap);
        // Test the actual painted triangles, not the collision proxy.
        // A narrow exit window used to leave the surrounding bay uncovered.
        var shell=jet.root.Find("Pressure vessel").GetComponent<MeshFilter>().sharedMesh;
        var vertices=shell.vertices;
        var tris=shell.triangles;
        int skinHits=0;
        foreach(float exitZ in new[]{7.22f,-3.73f})
        foreach(int side in new[]{-1,1})
        foreach(float dz in new[]{-.211f,.211f})
        foreach(float y in new[]{.299f,.474f,.688f}){
            Vector2 p=new Vector2(exitZ+dz,y);
            bool hit=false;
            for(int i=0;i<tris.Length;i+=3){
                var a=vertices[tris[i]];var b=vertices[tris[i+1]];var c=vertices[tris[i+2]];
                if(a.x*side<1.77f||Mathf.Abs(a.z-exitZ)>.42f)continue;
                float Edge(Vector3 x,Vector3 w)=>(w.z-x.z)*(p.y-x.y)-(w.y-x.y)*(p.x-x.z);
                float d=Edge(a,b),e=Edge(b,c),f=Edge(c,a);
                if(Mathf.Abs(d+e+f)<1e-7f)continue;
                if(d>=0&&e>=0&&f>=0||d<=0&&e<=0&&f<=0){hit=true;break;}
            }
            if(!hit)throw new System.Exception("Missing A321 exit surround "+side+" / "+p);
            skinHits++;
        }
        Debug.Log("RVTEST A321 painted exit surrounds "+skinHits+" skin hits");
        jet.ClassicHulls();jet.ClassicHulls();
        Physics.SyncTransforms();
        var hulls=jet.root.GetComponentsInChildren<MeshCollider>();
        if(hulls.Length!=15||hulls.Any(h=>!h.convex||!h.sharedMesh||h.sharedMesh.vertexCount>120))
            throw new System.Exception("A321 neutral hulls");
        int probes=0;
        void Hit(string name,Vector3 o,Vector3 dir,float travel,float tolerance){
            var hull=hulls.Single(h=>h.name==name);
            if(!hull.Raycast(new Ray(o,dir),out var hit,travel+.3f)||Mathf.Abs(hit.distance-travel)>tolerance)
                throw new System.Exception(name+" distance "+hit.distance);
            probes++;
        }
        foreach(int s in new[]{-1,1}){
            Hit("Wing hull "+s,new Vector3(16.82f*s,2,-4.62f),Vector3.down,1.45f,.23f);
            Hit("Fence hull "+s,new Vector3(18*s,.44f,-4.83f),Vector3.left*s,.97f,.045f);
            Hit("Tailplane hull "+s,new Vector3(6.16f*s,3,-21.81f),Vector3.down,1.43f,.14f);
            Hit("Cowl hull "+s,new Vector3(5.75f*s,-3.8f,3.57f),Vector3.up,.835f,.012f);
            Hit("Cowl hull "+s,new Vector3(7.75f*s,-1.91f,4.38f),Vector3.left*s,.995f,.026f);
        }
        Hit("Fin hull",new Vector3(0,10,-21.52f),Vector3.down,1.924f,.04f);
        Hit("A321 radome",new Vector3(0,-.963f,23),Vector3.back,1.941f,.014f);
        Hit("A321 pressure barrel",new Vector3(-3,0,10),Vector3.right,1.025f,.02f);
        Hit("A321 belly",new Vector3(0,-4,.14f),Vector3.up,1.784f,.025f);
        Debug.Log("RVTEST A321-231 15 convex hulls, "+probes+" ray hits");
    }
    static void ClassicCabinShots(Jet jet)
    {
        if(jet.TrayCount!=151||jet.ShadeCount!=98)
            throw new System.Exception("A321-231 tables / shades "+jet.TrayCount+" / "+jet.ShadeCount);
        Shot("cross-aisle",new Vector3(.045f,.773f,7.361f),new Vector3(-1.84f,.42f,7.22f),75);
        Shot("aisle3",new Vector3(.05f,.902f,-4.4f),new Vector3(1.719f,.42f,-3.81f),74);
        Shot("row9",new Vector3(-.029f,.875f,7.69f),new Vector3(1.041f,.29f,6.58f),76);
        Shot("cabin",new Vector3(0,1.059f,-13.313f),new Vector3(0,.64f,7.1f),69);
        Shot("curtain",new Vector3(0,1.057f,14.961f),new Vector3(0,.67f,10.7f),69);
        var eye=new Vector3(-.554f,.65f,ClassicSeats.Row(5)+.13f);
        var seat=new Vector3(-.554f,.32f,ClassicSeats.Row(4)-.308f);
        if(!jet.FindTray(new Ray(eye,seat-eye),1,out int id,out float d)||id!=18)
            throw new System.Exception("A321 table ray "+id+" / "+d);
        Shot("seatback",eye,seat,65);
        jet.ToggleTray(id);jet.StepTrays(.705f);
        if(jet.TrayPosition(id)!=1||jet.TrayPosition(id+1)!=0)throw new System.Exception("Table independence");
        Shot("tray",eye,seat-Vector3.up*.131f,75);
        jet.ToggleTray(id);jet.StepTrays(1);
        Vector3 here=new Vector3(-1.223f,.663f,1.322f),there=new Vector3(-1.81f,.48f,1.352f);
        if(!jet.FindShade(new Ray(here,there-here),1,out int shade,out float hit))
            throw new System.Exception("A321 shade ray "+hit);
        jet.ToggleShade(shade);jet.StepShades(1);
        if(jet.ShadePosition(shade)!=1||jet.ShadePosition((shade+1)%98)!=0)
            throw new System.Exception("A321 adjacent shade");
        Shot("shade",here,there,67);
        jet.ToggleShade(shade);jet.StepShades(1);
        Debug.Log("RVTEST A321-231 151 tables, 98 shades, individual picks and travel");
    }
    static void CheckEntryIndications(Jet jet)
    {
        for(int i=0;i<4;i++){
            jet.SetEntries(0,0,0,0,1<<i);
            if(!jet.ClassicOpen||!jet.ClassicDoorOpen(i)||jet.ClassicDoorOpen((i+1)%4))
                throw new System.Exception("Airbus open command is not monitored");
            float[] gap=new float[4];gap[i]=.005f;
            jet.SetEntries(gap[0],gap[1],gap[2],gap[3]);
            if(!jet.ClassicOpen||!jet.ClassicDoorOpen(i))
                throw new System.Exception("Airbus premature door indication");
        }
        jet.SetEntries(0,0,0,0);
        if(jet.ClassicOpen)throw new System.Exception("Airbus latched indication");
    }
    static void ClassicDeckShots(Jet jet)
    {
        if(jet.switches.Count<50)throw new System.Exception("A321-231 control count");
        CheckEntryIndications(jet);
        void Draw()=>jet.DrawInstruments(116,1480,3.2f,3,7,248,119,1800,268,true,.69f,118250);
        Shot("epr",new Vector3(-.081f,.047f,18.896f),new Vector3(0,-.12f,19.197f),41);
        jet.ClassicAction(Jet.Command.EcamAll,1);
        jet.ClassicAction(Jet.Command.EcamUpper,-1);
        jet.ClassicAction(Jet.Command.EcamLower,-1);
        Draw();
        jet.ClassicAction(Jet.Command.EcamUpper,1);
        jet.ClassicAction(Jet.Command.EcamLower,1);
        jet.PanelState(1,.5f,0,0,true,true,false,"RUN");
        jet.acfCleanOne=0;
        jet.equivalentKnots=0;jet.leverThrust=0;
        jet.ClassicAction(Jet.Command.EcamToConfig,1);
        jet.DrawInstruments(0,0,0,0,0,255,82,300,257,false,.21f,118250);
        Shot("config",new Vector3(0,.09f,18.685f),new Vector3(0,-.205f,19.195f),40);
        jet.acfCleanOne=1;jet.equivalentKnots=JetModel.EquivalentKnots(121,1.064f);
        jet.leverThrust=.68f;
        jet.PanelState(0,.25f,0,0,true,true,false,"RUN");
        Draw();
        Debug.Log("RVTEST A321-231 EPR fallback, takeoff check, ALL and separate ECAM dimmers");
    }
    static void VerifyCeo(Jet jet,MeshFilter[] all,MeshFilter[] shells)
    {
        var fans=all.Where(m=>m.name=="CFM56-5B fan").ToArray();
        var tips=all.Where(m=>m.name=="A320 wingtip fence").ToArray();
        if(fans.Length!=2||tips.Length!=2||all.Any(m=>m.name=="Neo blended sharklet"||m.name=="Neo LEAP-1A"))
            throw new System.Exception("Unexpected engine or wingtip equipment");
        foreach(var tip in tips){
            var b=tip.GetComponent<Renderer>().bounds;
            Debug.Log("RVTEST fence top and bottom "+(b.max.y+3.8f)+" / "+(b.min.y+3.8f));
            if(Mathf.Abs(b.max.y-.955f)>.002f||Mathf.Abs(b.min.y+.045f)>.002f||Mathf.Abs(tip.sharedMesh.vertices.Take(17*19+17*6+21*14).Min(p=>tip.transform.TransformPoint(p).z)+1.34f-(jet.a318?2.39f:jet.a319?1.60f:0))>.002f)
                throw new System.Exception("Fence height or aft station");
        }
        foreach(var fan in fans){
            var points=fan.sharedMesh.vertices;
            float radius=points.Max(v=>new Vector2(v.x,v.y).magnitude);
            float margin=.878f*Mathf.Cos(Mathf.PI/112)-radius;
            if(Mathf.Abs(radius-.86741f)>.0001f||margin<.009f)throw new System.Exception("CFM56-5B fan clearance");
            int stride=2*6*15+3*15+2*2*15+6*2;
            for(int i=0;i<36;i++){
                Vector3 b=Jet.CeoBlade(i*Mathf.PI*2/36,0,0,1);
                if((points[i*stride]-b).sqrMagnitude>1e-8f)throw new System.Exception("CFM56-5B blade root");
            }
            Debug.Log("RVTEST 36 root angles, fan diameter "+2*radius+" radial clearance "+margin);
        }
        float gap=10;
        foreach(var shell in shells){
            var pos=shell.transform.position;
            if(Mathf.Abs(Mathf.Abs(pos.x)-5.75f)>.001f||Mathf.Abs(pos.z-(jet.a318?11.34f:jet.a319?10.55f:8.95f))>.001f)throw new System.Exception("CFM56-5B station");
            var points=shell.sharedMesh.vertices;
            for(int i=0;i<33*61;i++){
                var p=shell.transform.TransformPoint(points[i]);
                if(jet.shortBus)p.z-=jet.a318?2.39f:1.60f;
                float x=Mathf.Abs(p.x);
                float lead=Jet.NeoFoil(1,x,0,0).z,trail=Jet.NeoFoil(1,x,1,0).z;
                if(p.z>lead||p.z<trail)continue;
                gap=Mathf.Min(gap,Jet.NeoFoil(1,x,(lead-p.z)/(lead-trail),1).y-p.y);
            }
        }
        if(gap<.02f||gap>1)throw new System.Exception("CFM56-5B pylon clearance "+gap);
        Debug.Log("RVTEST CFM56-5B minimum pylon roof margin "+gap);
        CheckSingleSlot(jet,all);
    }
    static void CheckSingleSlot(Jet jet,MeshFilter[] all)
    {
        var response=new JetModel.WingResponse();
        foreach(float clean in new[]{0f,1f}){
            jet.acfCleanOne=clean;
            for(int i=0;i<=4;i++){
                float target=new float[]{0,clean==0?10:0,15,20,jet.shortBus||jet.neoSystems?40:35}[i];
                jet.Pose(0,0,0,i*.25f,0,0,1,0,response,0);
                var flaps=all.Where(m=>m.name=="Neo single-slot flap").ToArray();
                if(flaps.Length!=10||flaps.Any(f=>Mathf.Abs(Quaternion.Angle(f.transform.localRotation,Quaternion.identity)-target)>.03f))
                    throw new System.Exception(prefix+" flap detent "+i+" count "+flaps.Length);
                if(i==1&&clean==1&&all.Where(m=>m.name=="Neo slat 1").Any(m=>Mathf.Abs(Quaternion.Angle(m.transform.localRotation,Quaternion.identity)-18)>.03f))
                    throw new System.Exception(prefix+" slats only");
            }
        }
        jet.acfCleanOne=0;
        jet.Pose(0,0,0,0,0,0,1,0,response,0);
        Debug.Log("RVTEST "+prefix+" 1, 1+F and full "+(jet.shortBus||jet.neoSystems?40:35)+" degree trailing schedule");
    }

    static void CheckCeoFlex(Jet jet,JetModel.WingResponse wings)
    {
        var tips=jet.root.GetComponentsInChildren<MeshFilter>().Where(m=>m.name=="A320 wingtip fence").ToArray();
        foreach(var tip in tips){
            int s=tip.transform.position.x<0?-1:1;
            var v=tip.sharedMesh.vertices;
            var attachment=tip.transform.TransformPoint(v[0]);
            var cap=tip.transform.TransformPoint(v[16]);
            var start=Jet.CeoCap(s,0,0,-1);
            float rise=attachment.y-start.y,target=s<0?wings.left:wings.right;
            if(Mathf.Abs(rise-target)>.018f||Mathf.Abs((cap-attachment).magnitude-(Jet.CeoCap(s,1,0,-1)-start).magnitude)>.0001f)
                throw new System.Exception("A320-214 wing load or tip mismatch "+rise+" / "+target);
            Debug.Log("RVTEST "+prefix+" spar rise "+rise+" and loaded end cap "+(cap.y-Jet.CeoCap(s,1,0,-1).y));
        }
    }
    static void AirbusStudio(GameObject ramp,bool acf=false,bool ceo=false,bool a319=false,bool classic=false,bool a318=false,bool neo19=false,bool xlr=false)
    {
        bool longBody=classic||acf;
        prefix=xlr?"A321XLR-":neo19?"A319neo-":a318?"A318-112-":classic?"A321-231-":a319?"A319-112-":ceo?"A320-214-":acf?"A321neo-":"A320neo-";
        Debug.Log("RVTEST begin "+prefix);
        var shift=Vector3.forward*(a318?2.39f:(a319||neo19)?1.60f:longBody?-4.26f:0);
        var aft=Vector3.forward*(a318?6.12f:(a319||neo19)?3.73f:longBody?-6.94f:0);
        ramp.SetActive(true);
        ramp.transform.position=Vector3.down*3.8f;
        var jet=new Jet(null,xlr?Airliner.A321Xlr:neo19?Airliner.A319Neo:a318?Airliner.A318:classic?Airliner.A321Ceo:a319?Airliner.A319:ceo?Airliner.A320Ceo:acf?Airliner.A321Acf:Airliner.A320Neo);
        jet.PanelState(1,0,0,0,false,true,true,"CUTOFF");
        var wings=new JetModel.WingResponse();
        void Pose(float gear,float f=0,float doors=0){
            jet.Pose(0,0,0,f,0,doors,gear,.5f,wings,0);
        }
        void Count(string name){
            var meshes=jet.root.GetComponentsInChildren<MeshFilter>().Where(m=>m.GetComponent<Renderer>().enabled).ToArray();
            Debug.Log("RVTEST Airbus "+name+" meshes "+meshes.Length+" tris "+meshes.Sum(t=>t.sharedMesh.triangles.Length/3)+" submeshes "+meshes.Sum(t=>t.sharedMesh.subMeshCount));
        }
        Pose(1);
        jet.ShowCabin(false);
        Count("outside");
        var all=jet.root.GetComponentsInChildren<MeshFilter>();
        var box=new Bounds(Vector3.zero,Vector3.zero);
        foreach(var m in all){
            var renderer=m.GetComponent<Renderer>();
            if(renderer.enabled)box.Encapsulate(renderer.bounds);
        }
        Debug.Log("RVTEST Airbus bounds "+box.size.ToString("F4")+" top "+(box.max.y+3.8f)+" base "+(box.min.y+3.8f));
        if(Mathf.Abs(box.size.z-(a318?31.45f:(a319||neo19)?33.84f:longBody?44.51f:37.57f))>.06f||Mathf.Abs(box.size.x-(ceo?34.10f:35.8f))>.012f)throw new System.Exception("Airbus planform");
        if(a318&&Mathf.Abs(box.size.y-12.79f)>.02f)throw new System.Exception("A318 height");
        if(a319&&Mathf.Abs(box.size.y-11.76f)>.02f)throw new System.Exception("A319 height");
        if(neo19&&Mathf.Abs(box.size.y-12)>.02f)throw new System.Exception("A319neo fin height");
        var shells=all.Where(m=>m.name==(xlr?"LEAP-1A33X":neo19?"LEAP-1A24":classic?"IAE V2533-A5":a318?"CFM56-5B9/P":a319?"CFM56-5B6":ceo?"CFM56-5B4":"Neo LEAP-1A")).ToArray();
        if(shells.Length!=2)throw new System.Exception("A320 engine count");
        foreach(var shell in shells){
            float inlet=21.06f-shell.sharedMesh.vertices.Max(v=>shell.transform.TransformPoint(v).z);
            if(Mathf.Abs(inlet-(neo19?9.54f:classic?15.39f:a318?8.81f:a319?9.59f:ceo?11.19f:acf?15.40f:11.14f))>.017f)throw new System.Exception("Airbus inlet station "+inlet);
            float floor=shell.sharedMesh.vertices.Min(v=>shell.transform.TransformPoint(v).y)+3.8f;
            Debug.Log("RVTEST Airbus intake clearance "+floor);
            if((neo19||xlr)?Mathf.Abs(floor-.51f)>.01f:classic?Mathf.Abs(floor-.835f)>.003f:ceo?Mathf.Abs(floor-.62225f)>.004f:floor<.41f||floor>.55f)throw new System.Exception("A320 engine floor");
        }
        if(jet.neoSystems&&!jet.acf)CheckSingleSlot(jet,all);
        else if(classic)VerifyClassic(jet,all,shells);
        else if(ceo)VerifyCeo(jet,all,shells);
        jet.Range(80,false);Count("distant");
        if(jet.root.GetComponentsInChildren<MeshRenderer>().Count(r=>r.enabled)!=2)throw new System.Exception("A320 distance shell");
        Shot("distance",new Vector3(-132,51,145),new Vector3(0,1,2),33);
        jet.Range(220,false);
        jet.ShowCabin(true);
        Count("complete");
        if(jet.switches.Count<15)throw new System.Exception("A320 cockpit switches");
        Debug.Log("RVTEST Airbus registered controls "+jet.switches.Count);
        jet.SetLights(false,false,false,true,1);
        jet.DrawInstruments(0,25,0,0,0,180,90,1200,200,false,0,118250);
        SweepHighLift(jet);
        VerifyLinks(jet);
        VerifyDoors(jet);
        VerifyAirbus(jet);
        if(jet.twinRmp)VerifyDualVhf(jet);
        if(a319||a318||neo19)VerifyA319(jet);
        PaintChart(jet);
        if(a318)Shot("apron",new Vector3(-29,8.8f,36),new Vector3(0,1.23f,5.335f),32);
        else if(a319||neo19)Shot("apron",new Vector3(-32,9,37),new Vector3(0,1,4.14f),31);
        else if(longBody)Shot("apron",new Vector3(-36,8.5f,41),new Vector3(0,.58f,.95f),33);
        else Shot("apron",new Vector3(-32,8,39),new Vector3(0,.38f,2.73f),32);
        Shot("nose",new Vector3(-8.8f,.67f,23.6f),new Vector3(0,.1f,18.33f),33);
        CompareNose(jet);
        if(classic){
            Shot("profile",new Vector3(-55,1.86f,-1.2f),new Vector3(0,1.78f,-1.2f),32);
            Shot("door2",new Vector3(-6.41f,.812f,8.608f),new Vector3(-1.88f,.331f,7.22f),37);
            Shot("door3",new Vector3(-6.92f,.583f,-6.13f),new Vector3(-1.88f,.311f,-3.73f),37);
            Shot("cargo",new Vector3(10.6f,-1.6f,-13.5f),new Vector3(1.71f,-.86f,-10.87f),38);
            Shot("nozzle",new Vector3(-6.37f,-2.15f,-2.17f),new Vector3(-5.75f,-1.857f,.546f),37);
            Shot("reverser",new Vector3(-9.12f,-1.61f,-2.66f),new Vector3(-5.75f,-1.855f,1.387f),38);
        }else if(acf){
            Shot("profile",new Vector3(-55,1.86f,-1.2f),new Vector3(0,1.78f,-1.2f),32);
            Shot("door3",new Vector3(-9.4f,1.63f,-10.88f),new Vector3(-1.67f,.27f,-5.77f),36);
            Shot("cargo",new Vector3(10.6f,-1.6f,-13.5f),new Vector3(1.71f,-.86f,-10.87f),38);
            Shot("exits",new Vector3(-7.92f,1.32f,3.16f),new Vector3(-1.88f,.23f,1.92f),34);
        }else if(a318){
            Shot("profile",new Vector3(-44,1.46f,5.335f),new Vector3(0,1.95f,5.335f),31);
            Shot("cargo",new Vector3(5.47f,-2.72f,14.75f),new Vector3(1.74f,-1.04f,13.17f),35);
            Shot("rear-cargo",new Vector3(5.18f,-2.3f,-.11f),new Vector3(1.68f,-1.06f,1.10f),35);
            Shot("hatch",new Vector3(-6.12f,2.14f,6.91f),new Vector3(-1.79f,.4f,8.17f),35);
            Shot("tail",new Vector3(-13,5.77f,-17.44f),new Vector3(0,4.56f,-7.36f),43);
            Shot("tailplane",new Vector3(5.18f,4.92f,-12.38f),new Vector3(3.12f,1.35f,-7.34f),50);
            Shot("leg-door",new Vector3(-6.78f,-2.23f,5.36f),new Vector3(-3.9f,-1.879f,5.74f),44);
        }else if(a319||neo19){
            Shot("profile",new Vector3(-48,1.86f,4.14f),new Vector3(0,1.78f,4.14f),31);
            Shot("cargo",new Vector3(9.2f,-2.42f,-3.95f),new Vector3(1.74f,-1f,-.64f),39);
            Shot("hatch",new Vector3(-6.12f,2.14f,6.34f),new Vector3(-1.79f,.4f,7.38f),35);
        }else Shot("profile",new Vector3(-49,1.86f,2.28f),new Vector3(0,1.78f,2.28f),33);
        Shot("engine",new Vector3(-10.6f,-.8f,14.56f)+shift,new Vector3(-5.75f,-1.94f,8.35f)+shift,33);
        Shot("inlet",new Vector3(-5.75f,-2,14.39f)+shift,new Vector3(-5.75f,-2,8.35f)+shift,37);
        if(neo19)Neo19Exterior();
        if(xlr)XlrExterior(jet);
        if(ceo){
            Shot("fence",new Vector3(-19.76f,.856f,-1.661f)+shift,new Vector3(-16.88f,.498f,-.48f)+shift,31);
            Shot("underwing",new Vector3(-9.817f,-2.933f,4.12f)+shift,new Vector3(-5.72f,-1.614f,6.612f)+shift,38);
            Shot("cowl",new Vector3(-12.15f,-1.63f,7.262f)+shift,new Vector3(-5.75f,-1.68f,7.381f)+shift,34);
            Shot("fan",new Vector3(-5.58f,-2.13f,11.56f)+shift,new Vector3(-5.75f,-2,8.696f)+shift,40);
            Shot("pylon",new Vector3(-9.91f,1.56f,9.68f)+shift,new Vector3(-5.80f,-.616f,6.56f)+shift,37);
            Shot("business",new Vector3(.05f,.873f,14.991f),new Vector3(1.082f,.368f,13.26f),69);
            Shot("economy",new Vector3(-.072f,.839f,1.621f),new Vector3(-1.11f,.364f,.16f),68);
        }
        Shot("gear",new Vector3(-1.753f,-3.166f,18.75f),new Vector3(0,-2.918f,15.99f),37);
        Shot("main-gear",new Vector3(-5.783f,-3.271f,.53f)+shift,new Vector3(-3.795f,-2.669f,3.35f)+shift,44);
        Shot("aft",new Vector3(0,.745f,-7.734f)+aft,new Vector3(0,.394f,-9.26f)+aft,76);
        Shot("galley",new Vector3(-.13f,.635f,15.466f),new Vector3(0,.42f,16.825f),77);
        if(classic){
            ClassicCabinShots(jet);
        }else if(xlr){
            XlrCabinStudy(jet);
        }else if(acf){
            Shot("cross-aisle",new Vector3(.16f,.71f,-5.54f),new Vector3(-1.86f,.53f,-5.76f),78);
            Shot("business",new Vector3(.08f,.97f,14.83f),new Vector3(1.11f,.38f,13.47f),75);
            Shot("economy",new Vector3(-.12f,.91f,-10.09f),new Vector3(-1.17f,.42f,-11.33f),68);
            Shot("cabin",new Vector3(0,1.01f,-14.29f),new Vector3(0,.66f,9.1f),66);
        }else if(a318){
            A318CabinShots(jet);
        }else if(neo19){
            Neo19CabinShots(jet);
        }else if(a319){
            Shot("cabin",new Vector3(0,1.095f,15.06f),new Vector3(0,.64f,-3f),67);
            Shot("curtain",new Vector3(0,1.12f,14.82f),new Vector3(0,.62f,12.13f),74);
            Shot("exits",new Vector3(0,.83f,7.38f),new Vector3(-1.89f,.363f,7.38f),66);
            Shot("cross-aisle",new Vector3(0,.91f,-4.72f),new Vector3(0,.47f,-2.74f),85);
            Shot("row22",new Vector3(.04f,.93f,-2.93f),new Vector3(.89f,.32f,-3.96f),80);
        }else if(ceo){
            Shot("cabin",new Vector3(0,1.08f,10.42f),new Vector3(0,.61f,-5.67f),68);
            Shot("curtain",new Vector3(0,1.12f,15.06f),new Vector3(0,.64f,10.91f),69);
            Shot("exits",new Vector3(-.072f,.842f,6.32f),new Vector3(-1.88f,.27f,6.08f),65);
            Shot("cross-aisle",new Vector3(0,.92f,-8.42f),new Vector3(0,.512f,-6.12f),85);
        }else Shot("cabin",new Vector3(0,1.01f,-7.292f),new Vector3(0,.77f,12.125f),66);
        Shot("seats",new Vector3(.13f,.831f,12.497f),new Vector3(-.991f,.337f,11.36f),67);
        if(classic)Shot("window",new Vector3(-1.305f,.672f,1.304f),new Vector3(-2.157f,.416f,1.371f),69);
        else if(a318)Shot("window",new Vector3(-1.19f,.676f,3.562f),new Vector3(-2.245f,.396f,3.632f),65);
        else if(a319||neo19)Shot("window",new Vector3(-1.19f,.676f,3.796f),new Vector3(-2.245f,.396f,3.897f),65);
        else if(acf)Shot("window",new Vector3(-1.39f,.602f,.717f),new Vector3(-2.38f,.45f,.697f),73);
        else Shot("window",new Vector3(-1.43f,.604f,3.478f),new Vector3(-2.321f,.442f,3.499f),71);
        Shot("bin",new Vector3(.086f,.9f,4.872f),new Vector3(-.912f,1.37f,4.33f),63);
        jet.SetEntries(1,0,0,0);Pose(1,0,1);
        Shot("entry",new Vector3(-5.46f,.97f,14.28f),new Vector3(-1.33f,.298f,16.24f),42);
        jet.SetEntries(0,0,0,0);Pose(1);
        jet.ConfigureView(true);Count("forward view");
        jet.PanelState(0,.25f,0,0,true,true,false,"RUN");
        jet.leverThrust=.68f;
        if(neo19)jet.clFuelKgPerHour=952;
        if(acf||ceo||neo19){
            jet.acfCleanOne=1;
            jet.equivalentKnots=JetModel.EquivalentKnots(121,1.064f);
        }
        Pose(0,.25f);
        jet.DrawInstruments(116,1480,3.2f,3,7,248,119,1800,268,true,.69f,118250);
        PilotImages(jet);
        Shot("deck",new Vector3(0,.441f,18.17f),new Vector3(0,-.142f,19.33f),78);
        Shot("captain",new Vector3(-.53f,.45f,18.65f),new Vector3(-.472f,.146f,19.305f),83);
        Shot("pedestal",new Vector3(0,.446f,18.34f),new Vector3(0,-.339f,18.714f),63);
        Shot("overhead",new Vector3(.03f,.036f,18.39f),new Vector3(.047f,.866f,18.543f),82);
        Shot("fcu",new Vector3(-.145f,.231f,18.462f),new Vector3(-.032f,.042f,19.109f),52);
        Shot("ecam",new Vector3(-.177f,.318f,18.605f),new Vector3(0,-.276f,19.165f),52);
        Shot("sidestick",new Vector3(-.481f,.269f,18.45f),new Vector3(-.931f,-.318f,18.805f),60);
        if(jet.enhancedDeck){
            if(jet.neoSystems)Neo19DeckShots(jet);
            if(xlr)XlrFuelStudy(jet);
            if(classic)ClassicDeckShots(jet);
            if(a318)A318DeckShots(jet);
            if(jet.twinRmp){
                jet.A319Action(Jet.Command.WxPower,118250,1);
                jet.A319Action(Jet.Command.WxTilt,118250,1);
                jet.DrawInstruments(116,1480,3.2f,3,7,248,119,1800,268,true,.69f,118250);
                Shot("rmp",new Vector3(-.214f,.075f,18.657f),new Vector3(-.184f,-.27f,18.807f),44);
                Shot("wx",new Vector3(-.175f,.065f,18.492f),new Vector3(-.183f,-.278f,18.567f),31);
                Shot("standby",new Vector3(-.265f,.16f,18.89f),new Vector3(-.21f,-.14f,19.21f),48);
                jet.A319Action(Jet.Command.WxPower,118250,1);
            }
            if(jet.neoSystems?jet.switches.Count<49:jet.twinRmp?jet.switches.Count<42:jet.switches.Count!=39)
                throw new System.Exception(prefix+" control count "+jet.switches.Count);
            foreach(var page in new[]{Jet.Command.EcamEng,Jet.Command.EcamDoor,Jet.Command.EcamWheel,Jet.Command.EcamStatus,Jet.Command.EcamFlight}){
                jet.SelectCeoPage(page);
                jet.DrawInstruments(116,1480,3.2f,3,7,248,119,1800,268,true,.69f,118250);
                Shot(page.ToString().ToLowerInvariant(),new Vector3(0,.09f,18.685f),new Vector3(0,-.205f,19.195f),40);
            }
            Shot("keys",new Vector3(0,.07f,18.83f),new Vector3(0,-.403f,19.045f),33);
            Transform tableDeck=jet.root.Find(longBody?"Cabin/A321 flight deck":"Cabin/A320 cockpit");
            var trays=new[]{tableDeck.Find("Captain sliding table"),tableDeck.Find("First officer sliding table")};
            if(trays.Any(t=>!t))throw new System.Exception("Missing sliding table beneath A320 cockpit");
            var stops=trays.Select(t=>t.localPosition.z).ToArray();
            void Slide(Jet.Command control,bool left,bool right){
                jet.SelectCeoPage(control);
                for(int i=0;i<32;i++)jet.Pose(0,0,0,.25f,0,0,0,.69f,wings,.02f);
                for(int j=0;j<2;j++){
                    float expected=(j==0?left:right)?.327f:0;
                    if(Mathf.Abs(stops[j]-trays[j].localPosition.z-expected)>.0001f)
                        throw new System.Exception("Incorrect independent sliding table travel "+j);
                }
            }
            Slide(Jet.Command.TableLeft,true,false);
            Slide(Jet.Command.TableRight,true,true);
            Shot("tables",new Vector3(0,.59f,18.204f),new Vector3(0,-.342f,18.941f),79);
            Slide(Jet.Command.TableLeft,false,true);
            Slide(Jet.Command.TableRight,false,false);
            Debug.Log("RVTEST captain and first officer tables 327 mm independent extension and retraction");
        }
        jet.ConfigureView(false);
        jet.ShowCabin(false);
        jet.acfCleanOne=0;
        for(int i=0;i<=80;i++){
            float g=i/80f;
            if(xlr)jet.ResetContacts(0);
            Pose(g,g);
            if(xlr&&i%20==0){
                ramp.SetActive(false);
                Shot("gear-"+(i*5/4),new Vector3(-6.3f,-4.74f,-4.15f),new Vector3(-2.18f,-1.91f,-.916f),58);
                ramp.SetActive(true);
            }
            if(neo19&&i%20==0){
                ramp.SetActive(false);
                Shot("gear-"+(i*5/4),new Vector3(-6.18f,-4.62f,1.48f),new Vector3(-2.12f,-2.12f,4.95f),52);
                ramp.SetActive(true);
            }
            if(a318&&i%20==0){
                ramp.SetActive(false);
                if(i==20||i==0)Shot(i==0?"belly":"bay",new Vector3(-3.36f,-5.22f,5.09f),new Vector3(-1.56f,-1.48f,5.74f),57);
                Shot("gear-"+(i*5/4),new Vector3(-5.7f,-4.28f,2.89f),new Vector3(-2.7f,-1.93f,5.74f),55);
                ramp.SetActive(true);
            }
            CheckStays(jet);
            if(i==0||i==80){
                var closed=jet.root.Find("Forward bay 1");
                if(Quaternion.Angle(closed.localRotation,Quaternion.identity)>.01f)
                    throw new System.Exception("Forward bay pair did not reclose");
            }
            if(i==1){
                foreach(var wheel in jet.root.GetComponentsInChildren<MeshFilter>(true)
                    .Where(m=>m.name.StartsWith("Wheel pair ")&&m.name!="Wheel pair 0")){
                    float lowest=wheel.sharedMesh.vertices.Min(v=>wheel.transform.TransformPoint(v).y);
                    Debug.Log("RVTEST Airbus near-stowed wheel bottom "+lowest);
                    if(lowest<(xlr?-2.171f:(a318||neo19)?-2.04f:-1.6f))throw new System.Exception("Airbus wheel below fairing");
                }
            }
            jet.Contact(1,.06f,9,14);
            jet.ResetContacts(.02f);
        }
        ramp.SetActive(false);
        if(neo19){CheckEntryIndications(jet);A318MainDoors(jet);Neo19Surfaces(jet);}
        if(a318){
            CheckEntryIndications(jet);
            A318MainDoors(jet);
            A318Surfaces(jet);
        }
        if(longBody){
            Pose(1,1);
            Shot("approach",new Vector3(-56,-3.3f,11.2f),new Vector3(0,1.5f,-.72f),32);
            Shot("flaps",new Vector3(-12.94f,.85f,-10.97f),new Vector3(-8.67f,-.91f,-3.74f),34);
            Shot("tracks",new Vector3(-8.2f,-3.97f,-7.03f),new Vector3(-8.13f,-1.2f,-3.03f),46);
        }
        for(int i=0;i<160;i++){
            wings.Step(1030,-628,.02f,jet.type);
            jet.Pose(.62f,.31f,.29f,.75f,.55f,0,0,.72f,wings,.02f);
        }
        if(ceo)CheckCeoFlex(jet,wings);
        if(neo19)CheckNeo19Flex(jet,wings);
        if(a318)Shot("controls",new Vector3(-21,12,-27),new Vector3(0,.6f,5.33f),39);
        else Shot("controls",new Vector3(-19,10,-28),new Vector3(0,.56f,2),49);
        Shot("wing",new Vector3(-12.04f,4.64f,-8.623f)+shift,new Vector3(-8.64f,-.578f,3.28f)+shift,53);
        Debug.Log("RVTEST Airbus complete gear and high-lift sweep, 81 positions");
    }
}
