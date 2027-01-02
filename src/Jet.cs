using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Aircraft coordinates in metres. Z points toward the nose and Y is up.
internal sealed partial class Jet
{
    const int White=0xe9eff3, Navy=0x102743, Aqua=0x11b9ad, Glass=0x173247,
        Al=0xa9b5c2, Dark=0x212831, Rubber=0x15171b, Steel=0x657584;
    const int InletMetal=0xcdd4db;
    const float Tau=2*Mathf.PI;
    static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
    readonly Dictionary<int,Vector3> flatNormals=new Dictionary<int,Vector3>();
    readonly List<Vector3> vertices=new List<Vector3>();
    readonly Dictionary<int,List<int>> faces=new Dictionary<int,List<int>>();
    readonly Dictionary<int,Material> mats=new Dictionary<int,Material>();
    internal readonly Transform root;
    Transform current;
    Vector3 offset;
    internal readonly Airliner type;
    internal readonly PassengerStair stair;
    internal bool xlr=>type==Airliner.A321Xlr;
    internal float xlrTakeoffMix;
    internal XlrFuel xlrFuel;
    internal bool a319n=>type==Airliner.A319Neo;
    internal bool keelDoors=>a318||a319n||xlr;
    internal bool a318=>type==Airliner.A318;
    internal bool shortBus=>JetModel.IsShortBus(type);
    internal bool steepSelected,steepActive,steepLever;
    internal float steepExtension;
    internal bool a319=>type==Airliner.A319;
    internal bool classic=>type==Airliner.A321Ceo;
    internal bool longBus=>acf||classic;
    internal bool ceo=>JetModel.IsCeo(type);
    internal bool er=>type==Airliner.B739;
    internal bool cl500=>type==Airliner.B735;
    internal bool cl400=>type==Airliner.B734;
    internal bool clSeries=>JetModel.ClSeries(type);
    internal bool cl300=>type==Airliner.B733;
    internal bool original=>type==Airliner.B732;
    internal bool vintage=>JetModel.Vintage(type);
    internal bool six=>type==Airliner.B736;
    internal bool plainNg=>JetModel.PlainNg(type);
    internal bool seven=>type==Airliner.B737;
    internal bool ng=>JetModel.IsNg(type);
    internal bool shortBoeing=>JetModel.ShortBoeing(type);

    internal Jet(Transform parent,Airliner type=Airliner.Max9)
    {
        this.type=type;
        stair=PassengerStair.Create(type);
        tint789=dreamliner?new byte[Windows789.Length*2]:Array.Empty<byte>();
        passage=new DeckPassage(type);
        acf=xlr||type==Airliner.A321Acf;
        neo=JetModel.IsAirbus(type);
        max8=type==Airliner.Max8;
        loft=vintage||six?ClSections():MaxSections(AftShift);
        root=new GameObject(a388||concorde||a333||b777||dreamliner?JetModel.Title(type):short767?"767-200ER":b767?"767-300ER":long757?"757-300":sevenFiftySeven?"757-200":intercontinental?"747-8 Intercontinental":jumbo?"747-400":original?"737-200 Advanced":six?"737-600":cl500?"737-500":cl400?"737-400":cl300?"737-300":classic?"A321-231":er?"737-900ER":a318?"A318-112":a319n?"A319-151N":a319?"A319-112":seven?"737-700":ceo?"A320-214":xlr?"A321XLR":acf?"A321neo":neo?"A320neo":ng?"737-800":max8?"737-8":"737-9").transform;
        root.SetParent(parent,false);
        if(a388){
            systems388=new DeckSystems388();
            Build388Body();
            for(int side=-1;side<=1;side+=2)Build388Wing(side);
            A380Tail();Build388Gear();ExteriorFixtures();Flush();Repaint(0);
            RadomeTrim();
            highRenderers=root.GetComponentsInChildren<Renderer>(true);
            BuildJetExhaust();
            return;
        }
        if(concorde){
            BodyC();
            for(int side=-1;side<=1;side+=2)WingC(side);
            BuildConcordeRat();
            FinC();
            BuildGearC();
            ExteriorFixtures();
            RepaintConcorde(0);
            highRenderers=root.GetComponentsInChildren<Renderer>(true);
            BuildJetExhaust();
            return;
        }
        if(a333){
            Body333();RootFairing333();
            for(int side=-1;side<=1;side+=2)BuildWing333(side);
            Tail333();Gear333();ExteriorFixtures();Flush();
            RadomeTrim();
            highRenderers=root.GetComponentsInChildren<Renderer>(true);
            BuildJetExhaust();
            return;
        }
        if(dreamliner){
            Body789();WingFairing789();
            for(int side=-1;side<=1;side+=2)Wing789(side);
            Tail789();BuildGear789();InstallTint789();
            ExteriorFixtures();Flush();
            RadomeTrim();
            highRenderers=root.GetComponentsInChildren<Renderer>(true);
            BuildJetExhaust();
            return;
        }
        if(b777){
            Body77w();
            WingRootFairing77w();
            for(int side=-1;side<=1;side+=2)Wing77w(side);
            Tail77w();
            Gear77w();
            ExteriorFixtures();
            Flush();
            RadomeTrim();
            highRenderers=root.GetComponentsInChildren<Renderer>(true);
            BuildJetExhaust();
            return;
        }
        if(b767){
            Body763();
            WingRootFairing763();
            for(int side=-1;side<=1;side+=2)Wing763(side);
            Tail763();
            Undercarriage757();
            ExteriorFixtures();
            Flush();
            RadomeTrim();
            highRenderers=root.GetComponentsInChildren<Renderer>(true);
            BuildJetExhaust();
            return;
        }
        if(sevenFiftySeven){
            Begin("757 pressure shell",root,Vector3.zero);
            Body757();
            for(int side=-1;side<=1;side+=2)Wing757(side);
            Empennage757();
            Undercarriage757();
            if(long757)BuildSkid753();
            ExteriorFixtures();
            Flush();
            RadomeTrim();
            highRenderers=root.GetComponentsInChildren<Renderer>(true);
            BuildJetExhaust();
            return;
        }
        if(jumbo){
            Begin(intercontinental?"747-8 pressurised shell":"747-400 pressurised shell",root,Vector3.zero);
            JumboBody();
            for(int s=-1;s<=1;s+=2)JumboWing(s);
            JumboTail();JumboGear();ExteriorFixtures();Flush();
            RadomeTrim();
            highRenderers=root.GetComponentsInChildren<Renderer>(true);
            BuildJetExhaust();
            if(!parent)EnsureCabin();
            return;
        }
        Begin("Pressure vessel",root,Vector3.zero);
        if(neo)AirbusBody();else{Shell();BuildWipers737();Begin("737 wings and gear",root,Vector3.zero);}
        foreach(int s in new[]{-1,1}) {
            if(neo){AirbusWing(s);if(a318||a319n)A318Tail(s);else AirbusTail(s);}
            else if(vintage){ClWing(s);if(original)OriginalTail(s);else ClTail(s);}
            else {Wing(s);if(six)SixTail(s);else Tail(s);}
            Gear(s);
        }
        Gear(0);
        if(er)ErSkid();
        if(cl400)FourSkid();
        Flush();
        ExteriorFixtures();
        if(vintage)BuildClTracks();
        highRenderers=root.GetComponentsInChildren<Renderer>(true);
        BuildJetExhaust();
        if(!parent)EnsureCabin();
    }
    internal void EnsureCabin()
    {
        if(cabin)return;
        cabin=Begin("Cabin",root,Vector3.zero);
        if(a388)Cabin388();else if(concorde)ConcordeCabin();else if(a333)Cabin333();else if(jumbo){JumboCabin();JumboDisplays();JumboDeck();JumboBulkhead();}else if(dreamliner)Cabin789();else if(short777)Cabin772();else if(b777)Cabin77w();else if(b767)Cabin763();else if(sevenFiftySeven)Cabin757();else if(classic)ClassicCabin();else if(xlr)XlrCabin();else if(acf)AcfCabin();else if(neo)AirbusCabin();else Interior();
        int lightCount=a388?32:jumbo?23:concorde?12:a333?19:dreamliner?19:short777?18:b777?22:short767?14:b767?16:long757?15:sevenFiftySeven?13:a318||original||six||cl500?7:cl400?9:er?11:(a319||a319n)?8:(seven||cl300)?8:longBus?12:10;
        for(int i=0;i<lightCount;i++){
            var lamp=new GameObject("Indirect light").AddComponent<Light>();
            lamp.transform.SetParent(cabin,false);
            lamp.transform.localPosition=V(0,i==lightCount-1?.9f:1.41f,a318?-2.21f+i*3.28f:original||six||cl500?-1.87f+i*3.27f:cl400?-7.2f+i*3.13f:er?-12.7f+i*3.32f:(a319||a319n)?-4.53f+i*3.15f:(seven||cl300)?-4.42f+i*3.12f:longBus?-15.13f+i*3.06f:neo?-8.64f+i*2.99f:shortBoeing?-10.11f+i*3.06f:-11.7f+i*3.25f);
            if(sevenFiftySeven){
                bool deck=i==lightCount-1;
                float start=long757?45.8f:38.6f;
                lamp.transform.localPosition=V(0,deck?1.31f:1.51f,Z757(deck?2.65f:start-3.1f*i));
            }
            if(concorde){
                bool deck=i==lightCount-1;
                float z=deck?ConcordeSystems.Pilot:ConcordeSystems.Z(12.71f+3.415f*i);
                lamp.transform.localPosition=V(0,deck?1.077f:1.188f,z);
            }
            if(a388){
                bool upper=i>=17;
                float d=i<17?7.14f+i*2.93f:12.04f+(i-17)*3.02f;
                lamp.transform.localPosition=X388(0,Airbus380.Floor(upper)+2.18f,d);
                lamp.transform.SetParent(decks388[upper?1:0],false);
            }
            if(a333){
                bool deck=i==lightCount-1;
                float z=Airbus333.Z(deck?3.58f:Mathf.Lerp(53.71f,7.21f,(float)i/(lightCount-2)));
                lamp.transform.localPosition=V(0,Airbus333.Floor(z)+(deck?1.71f:2.054f),z);
            }
            if(dreamliner)lamp.transform.localPosition=i==lightCount-1?V(0,1.61f,Boeing789.Z(3.42f)):
                V(0,1.79f,Boeing789.Z(Mathf.Lerp(EndCabin787-1.14f,7.20f,(float)i/(lightCount-2))));
            if(b777)lamp.transform.localPosition=i==lightCount-1?V(0,1.47f,Z777(3.17f)):
                V(0,1.54f,Z777((short777?51.47f:62.46f)-i*2.83f));
            if(b767)lamp.transform.localPosition=i==lightCount-1?V(0,1.27f,Z763(2.70f)):V(0,1.51f,Z763((short767?37.9f:44.2f)-i*2.80f));
            if(jumbo)lamp.transform.localPosition=i<17?V(0,1.78f,JumboZ(JumboDatum-31.35f+i*3.31f)):
                V(0,4.15f,JumboZ(JumboDatum-28.52f+(i-17)*3.52f));
            lamp.range=jumbo?5.7f:4.8f;lamp.intensity=1.34f;lamp.color=new Color(.75f,.855f,1);
            if(concorde)lamp.color=new Color(1,.898f,.719f);
            if(concorde&&i==lightCount-1){
                lamp.range=2.28f;
                lamp.intensity=.44f;
                lamp.color=new Color(1,.799f,.538f);
            }
            if(roof737!=null&&i==lightCount-1){
                dome737=lamp;
                lamp.transform.localPosition=V(0,.95f,17.5f);
                lamp.range=2.2f;
            }
            lamp.renderMode=LightRenderMode.ForceVertex;
        }
        if(!a388&&!concorde&&!neo&&!jumbo&&!sevenFiftySeven&&!b767&&!b777&&!dreamliner)DeckMotion();
        Flush();flightDeckFinish=false;
        BuildDeckDoor();
        Flush();cockpitFinish=false;
        if(!jumbo&&!a388&&JumboBinCount>0)JumboFinishBins(0,upperCabin?upperCabin:cabin);
        CabinLighting(true);
        foreach(var child in cabin.GetComponentsInChildren<Transform>(true))child.gameObject.layer=root.gameObject.layer;
        Flush();
    }
    Transform Begin(string name,Transform parent,Vector3 pivot,Vector3 origin=default(Vector3))
    {
        Flush();
        current=new GameObject(name).transform;
        current.SetParent(parent,false);
        current.localPosition=pivot-origin;
        offset=pivot;
        return current;
    }
    // Keep flight-deck panes separate from cabin windows and opaque LOD paint.
    const int DeckGlazing=0x12507186,InsideGlazing=0x135b8290;
    bool Glazing(Material m,float alpha)
    {
        // Use a transparent pass even if a player build stripped Standard's
        // fade variant. Omit just the pane faces if every pass is missing.
        Shader glass=null;
        foreach(string name in new[]{"KSP/Alpha/Translucent Specular","KSP/Alpha/Translucent",
            "Legacy Shaders/Transparent/Specular","Standard"}){
            var candidate=Shader.Find(name);
            if(candidate&&candidate.isSupported){glass=candidate;break;}
        }
        if(!glass)return false;
        m.shader=glass;
        m.color=new Color(.22f,.36f,.41f,alpha);
        if(m.HasProperty("_Glossiness"))m.SetFloat("_Glossiness",.84f);
        if(m.HasProperty("_Metallic"))m.SetFloat("_Metallic",.08f);
        m.SetOverrideTag("RenderType","Transparent");
        if(glass.name=="Standard"){
            m.SetFloat("_Mode",2);
            m.SetInt("_SrcBlend",(int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            m.SetInt("_DstBlend",(int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            m.SetInt("_ZWrite",0);
            m.DisableKeyword("_ALPHATEST_ON");m.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            m.EnableKeyword("_ALPHABLEND_ON");
        }
        m.renderQueue=(int)UnityEngine.Rendering.RenderQueue.Transparent;
        return true;
    }
    // A cockpit camera draws the world through real openings. A shader
    // variant stripped by KSP therefore cannot turn the inside opaque.
    // Keep seals, pillars, rain wipers and the separate HUD optical path.
    readonly List<MeshRenderer> cockpitWindows=new List<MeshRenderer>();
    internal void CabinGlass(bool entering)
    {
        foreach(var pane in cockpitWindows)if(pane)pane.forceRenderingOff=entering;
    }
    internal bool HasVisibleWindows=>cockpitWindows.Exists(r=>r&&!r.forceRenderingOff);
    void WindowSurface(int key,Material glass,List<int> triangles)
    {
        if(glass.renderQueue<3000||triangles.Count==0)return;
        var map=new Dictionary<int,int>();
        var coords=new List<Vector3>();
        var indices=new int[triangles.Count];
        for(int i=0;i<indices.Length;i++){
            int n=triangles[i];
            if(!map.TryGetValue(n,out int local)){
                local=coords.Count;
                coords.Add(vertices[n]);map.Add(n,local);
            }
            indices[i]=local;
        }
        var node=new GameObject("Flight deck pane "+key);
        node.transform.SetParent(current,false);
        node.layer=current.gameObject.layer;
        var skin=new Mesh{name=node.name,indexFormat=coords.Count<65535?IndexFormat.UInt16:IndexFormat.UInt32};
        skin.SetVertices(coords);skin.triangles=indices;skin.RecalculateNormals();
        node.AddComponent<MeshFilter>().sharedMesh=skin;
        var pane=node.AddComponent<MeshRenderer>();
        pane.sharedMaterial=glass;
        pane.shadowCastingMode=ShadowCastingMode.Off;
        pane.receiveShadows=false;
        cockpitWindows.Add(pane);
        if(Application.isPlaying)skin.UploadMeshData(true);
    }
    internal bool HasDeckGlass=>mats.TryGetValue(DeckGlazing,out var pane)&&
        pane.renderQueue>=3000&&pane.color.a>0&&pane.color.a<1;
    internal void DeckVisibility(float distance)
    {
        if(!mats.TryGetValue(DeckGlazing,out var pane))return;
        var color=pane.color;
        color.a=Mathf.Lerp(concorde?.25f:.34f,.96f,Mathf.InverseLerp(12,22,distance));
        pane.color=color;
    }
    Material Paint(int rgb)
    {
        Material m;
        if(mats.TryGetValue(rgb,out m))return m;
        var shader=Shader.Find("Standard")??Shader.Find("KSP/Specular")??Shader.Find("Diffuse");
        m=new Material(shader);
        m.color=new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
        bool metal=rgb==Al||rgb==Steel;
        m.SetFloat("_Metallic",rgb==InletMetal?.39f:metal?.54f:.04f);
        m.SetFloat("_Glossiness",rgb==HornEnamel737?.68f:rgb==InletMetal?.61f:metal||rgb==Glass?.76f:rgb==White||rgb==Navy||rgb>0xffffff?.51f:.23f);
        if(rgb==0xe8e9ea||rgb==0xdbe1e6||rgb==0xd8dce1||rgb==0x203248||rgb==0x343a41||rgb==0x4e5966){
            m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",m.color*(rgb==0x203248?.26f:.17f));
        }
        if(rgb==Letter||rgb==HudGreen789||rgb==0xfff4cd||rgb==0x8deaff||rgb==0x70eac2||rgb==0xfff4dd||rgb==0xaddcfb||rgb==0x65da9c||rgb==0x6bd8ee||rgb==0x3179ae){
            m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",m.color*.8f);
        }
        if(rgb==DeckGlazing||rgb==InsideGlazing)Glazing(m,rgb==DeckGlazing?.34f:.085f);
        mats.Add(rgb,m);
        return m;
    }
    const int PaletteWidth=256;
    readonly Dictionary<int,Vector2> swatches=new Dictionary<int,Vector2>();
    Texture2D palette;
    Material matteMaterial;
    bool CanBatch(int key,Material material)
    {
        return key<=0xffffff&&key!=Al&&key!=Steel&&key!=Glass&&key!=InletMetal&&key!=White&&key!=Navy&&
            key!=WingStrobe&&key!=LandingLens&&key!=TaxiLens&&key!=BeaconLens&&key!=RedLens&&key!=GreenLens&&
            key!=Cove&&key!=CoveEdge&&key!=Diffuser&&key!=Reading&&key!=CrownWhite&&
            key!=EightLens&&key!=EightEdge&&key!=EightCove&&
            !material.IsKeywordEnabled("_EMISSION")&&!material.mainTexture&&material.HasProperty("_MainTex")&&
            (swatches.Count<PaletteWidth||swatches.ContainsKey(key));
    }
    void EnsurePalette(Material source)
    {
        if(palette)return;
        palette=new Texture2D(PaletteWidth,1,TextureFormat.RGBA32,false){
            name="ReVehicles static paint",filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
        matteMaterial=new Material(source){name="ReVehicles matte batch",color=Color.white,mainTexture=palette};
    }
    void Flush()
    {
        if(vertices.Count==0)return;
        if(cabin&&current.IsChildOf(cabin)){
            if(concorde||sevenFiftySeven||a388)FitForwardLiner();
            else if(a333)FitCabin333();
            else if(b767)FitCabin763();
            else if(b777)FitCabin77w();
            else if(dreamliner)FitCabin789();
        }
        var mesh=new Mesh {name=current.name, indexFormat=vertices.Count<65535?IndexFormat.UInt16:IndexFormat.UInt32};
        mesh.SetVertices(vertices);
        var materials=new List<Material>();
        // Multiple static enamel colours can share a single draw. Preserve
        // separate materials for animated lamps, repaints, metal and grain.
        var batches=new List<List<int>>();
        int matte=-1;
        Vector2[] paletteUV=null;
        bool update=false;
        foreach(var f in faces){
            int key=f.Key;
            var material=cockpitFinish?InteriorCoat(key):Paint(key);
            if(key==DeckGlazing||key==InsideGlazing||key==WindshieldInsideC||key==VisorInsideC){
                WindowSurface(key,material,f.Value);continue;
            }
            if(flightDeckFinish){
                int existing=materials.IndexOf(material);
                if(existing>=0&&existing!=matte){
                    batches[existing].AddRange(f.Value);
                    continue;
                }
            }
            if(faces.Count>1 && CanBatch(key,material)){
                if(matte<0){
                    matte=batches.Count;
                    EnsurePalette(material);
                    materials.Add(matteMaterial);
                    batches.Add(new List<int>());
                    paletteUV=new Vector2[vertices.Count];
                }
                if(!swatches.TryGetValue(key,out var uv)){
                    int i=swatches.Count;
                    uv=new Vector2((i+.5f)/PaletteWidth,.5f);
                    swatches.Add(key,uv);
                    palette.SetPixel(i,0,new Color32((byte)(key>>16),(byte)(key>>8),(byte)key,255));
                    update=true;
                }
                batches[matte].AddRange(f.Value);
                foreach(int index in f.Value)paletteUV[index]=uv;
            }else{
                batches.Add(f.Value);
                materials.Add(material);
            }
        }
        if(update)palette.Apply(false,false);
        mesh.subMeshCount=batches.Count;
        for(int j=0;j<batches.Count;j++)mesh.SetTriangles(batches[j],j,false);
        mesh.RecalculateNormals();
        ApplyFlatNormals(mesh);
        if(cockpitFinish)SurfaceUV(mesh,paletteUV);
        else if(patches.Count>0||a388&&(faces.ContainsKey(Carpet388)||faces.ContainsKey(Veneer388))){
            var clothUV=paletteUV??new Vector2[vertices.Count];
            var tangent=new Vector4[vertices.Count];
            if(a388)CabinUV388(clothUV);
            DressPanels(clothUV,tangent,mesh.normals);
            mesh.uv=clothUV;mesh.tangents=tangent;
        }
        else if(paletteUV!=null)mesh.uv=paletteUV;
        mesh.RecalculateBounds();
        current.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
        current.gameObject.AddComponent<MeshRenderer>().sharedMaterials=materials.ToArray();
        if(writingSheet!=null)writingSheet.Attach(mesh,vertices);
        else if(roofBatch&&current==roofBatch)mesh.MarkDynamic();
        else if(Application.isPlaying)mesh.UploadMeshData(true);
        vertices.Clear();faces.Clear();
    }
    void ApplyFlatNormals(Mesh mesh)
    {
        if(flatNormals.Count==0)return;
        var normals=mesh.normals;
        foreach(var item in flatNormals)normals[item.Key]=item.Value;
        mesh.normals=normals;
        flatNormals.Clear();
    }
    // sin(PI) is slightly negative in single precision. Cap both ends
    // explicitly before applying a non-integral section exponent.
    static float SectionRise(float station,float power)=>
        station<=0||station>=1?0:Mathf.Pow(Mathf.Max(0,Mathf.Sin(station*Mathf.PI)),power);

    List<int> Indices(int c)
    {
        List<int> f;
        if(!faces.TryGetValue(c,out f))faces[c]=f=new List<int>();
        return f;
    }
    void Panel(int c,Vector3 a,Vector3 b,Vector3 d,Vector3 e,bool both=false)
    {
        int i=vertices.Count;
        vertices.Add(a-offset);vertices.Add(b-offset);vertices.Add(d-offset);vertices.Add(e-offset);
        var f=Indices(c);f.Add(i);f.Add(i+1);f.Add(i+2);f.Add(i);f.Add(i+2);f.Add(i+3);
        if(both)Panel(c,e,d,b,a);
    }
    void Grid(int c,int u,int v,Func<float,float,Vector3> point,bool reverse=false)
    {
        if(c==DeckGlazing&&!concorde)Grid(InsideGlazing,u,v,point,!reverse);
        int start=vertices.Count;var f=Indices(c);
        for(int j=0;j<=v;j++)for(int i=0;i<=u;i++){
            vertices.Add(point((float)i/u,(float)j/v)-offset);
            if(i*j==0)continue;
            int k=start+j*(u+1)+i,a=k-u-2,b=reverse?k-1:a+1,d=reverse?a+1:k-1;
            f.Add(a);f.Add(b);f.Add(k);f.Add(k);f.Add(d);f.Add(a);
        }
    }
    void Box(int rgb,Vector3 center,Vector3 size,Quaternion rotation=default(Quaternion))
    {
        if(rotation.Equals(default(Quaternion)))rotation=Quaternion.identity;
        if(cockpitFinish){
            float small=Mathf.Min(size.x,Mathf.Min(size.y,size.z));
            float large=Mathf.Max(size.x,Mathf.Max(size.y,size.z));
            if(small>=.008f&&large>=.046f){
                float radius=Mathf.Min(small*.32f,large>.22f?.012f:.0045f);
                CastPanel(rgb,center,size,rotation,radius);
                return;
            }
        }
        var x=rotation*V(size.x*.5f,0,0);var y=rotation*V(0,size.y*.5f,0);var z=rotation*V(0,0,size.z*.5f);
        for(int k=0;k<3;k++){
            var p=center+z;Panel(rgb,p-x-y,p+x-y,p+x+y,p-x+y);
            p=center-z;Panel(rgb,p-x+y,p+x+y,p+x-y,p-x-y);
            var t=x;x=y;y=z;z=t;
        }
    }
    void Rod(int rgb,Vector3 a,Vector3 b,float radius,int sides=12)
    {
        var q=Quaternion.FromToRotation(Vector3.forward,b-a);
        // Separate normal islands at the two cap edges. The previous collapsed
        // rings duplicated the centre and generated two empty faces per side.
        int start=vertices.Count;
        var f=Indices(rgb);
        vertices.Add(a-offset);vertices.Add(b-offset);
        for(int i=0;i<sides;i++){
            var radial=q*V(Mathf.Cos(Tau*i/sides),Mathf.Sin(Tau*i/sides),0)*radius;
            var p=a+radial-offset;
            var r=b+radial-offset;
            vertices.Add(p);vertices.Add(r);vertices.Add(p);vertices.Add(r);
            int j=start+2+i*4,k=start+2+((i+1)%sides)*4;
            f.Add(j);f.Add(k);f.Add(j+1);
            f.Add(j+1);f.Add(k);f.Add(k+1);
            f.Add(start);f.Add(k+2);f.Add(j+2);
            f.Add(start+1);f.Add(j+3);f.Add(k+3);
        }
    }
    void Ball(int rgb,Vector3 center,Vector3 radii,int sides=16)
    {
        if(rgb==WingStrobe||rgb==RedLens||rgb==GreenLens)RememberLens(rgb,center);
        Grid(rgb,sides,sides/2,(u,v)=>{
            float l=(v-.5f)*Mathf.PI;
            return center+Vector3.Scale(radii,V(Mathf.Cos(l)*Mathf.Cos(u*Tau),Mathf.Sin(l),Mathf.Cos(l)*Mathf.Sin(u*Tau)));
        },true);
    }
    internal void Release()
    {
        void ReleaseAsset(UnityEngine.Object asset)
        {
            if(!asset)return;
            if(Application.isPlaying)UnityEngine.Object.Destroy(asset);
            else UnityEngine.Object.DestroyImmediate(asset);
        }
        ReleaseJetExhaust();
        ReVehicles.CloudLightBridge.Unregister(root);
        foreach(var mesh in contactMeshes)if(mesh)ReleaseAsset(mesh);
        contactMeshes.Clear();
        if(root)foreach(var mf in root.GetComponentsInChildren<MeshFilter>(true))ReleaseAsset(mf.sharedMesh);
        if(glyphPaintC)ReleaseAsset(glyphPaintC);
        if(glyphSheetC)ReleaseAsset(glyphSheetC);
        readoutsC.Clear();
        foreach(var coat in deckSurfaces.Values)if(coat)ReleaseAsset(coat);
        if(matteMaterial)ReleaseAsset(matteMaterial);
        if(palette)ReleaseAsset(palette);
        if(grain)ReleaseAsset(grain);
        if(grainNormal)ReleaseAsset(grainNormal);
        foreach(var map in seatMaps)if(map)ReleaseAsset(map);
        if(passengerPage)ReleaseAsset(passengerPage);
        if(passengerGlass)ReleaseAsset(passengerGlass);
        if(atlas)ReleaseAsset(atlas);
        if(glassMat)ReleaseAsset(glassMat);
        if(vanityCamera9)vanityCamera9.targetTexture=null;
        if(mirrorImage9){mirrorImage9.Release();ReleaseAsset(mirrorImage9);}
        if(mirrorPaint9)ReleaseAsset(mirrorPaint9);
        if(canopyGlass)ReleaseAsset(canopyGlass);
        if(hudGlass789)ReleaseAsset(hudGlass789);
        if(optics789!=null)foreach(var projector in optics789)
            if(projector!=null&&projector.Phosphor)ReleaseAsset(projector.Phosphor);
        if(tintMap789)ReleaseAsset(tintMap789);
        if(tintGlass789)ReleaseAsset(tintGlass789);
        foreach(var m in mats.Values)ReleaseAsset(m);
        if(root)ReleaseAsset(root.gameObject);
    }
}
