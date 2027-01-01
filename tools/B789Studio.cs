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
        // Dormant exhaust effects extend below the runway, even at zero N1.
        var meters=jet.root.GetComponentsInChildren<MeshFilter>()
            .Where(item=>item.GetComponent<MeshRenderer>().enabled).ToArray();
        var extent=meters[0].GetComponent<MeshRenderer>().bounds;
        foreach(var m in meters)extent.Encapsulate(m.GetComponent<MeshRenderer>().bounds);
        Debug.Log("RVTEST "+title+" exterior "+extent.size.ToString("F4")+" vertices "+meters.Sum(m=>m.sharedMesh.vertexCount));
        // Rotating a local AABB can project empty corners below the tires
        // or above the fin. Measure actual world-space vertices at the limits.
        float bottom=float.PositiveInfinity,top=float.NegativeInfinity;
        string lowest="",highest="";
        foreach(var item in meters){
            var bounds=item.GetComponent<MeshRenderer>().bounds;
            if(bounds.min.y>=bottom&&bounds.max.y<=top)continue;
            var origin=item.transform.localToWorldMatrix;
            foreach(Vector3 local in item.sharedMesh.vertices){
                float y=origin.MultiplyPoint3x4(local).y;
                if(y<bottom){bottom=y;lowest=item.name;}
                if(y>top){top=y;highest=item.name;}
            }
        }
        Debug.Log($"RVTEST {title} vertical {lowest} {bottom:F4} to {highest} {top:F4} height {top-bottom:F4}");
        if(Mathf.Abs(extent.size.x-Boeing789.Span)>.09f||Mathf.Abs(extent.size.z-length)>.12f||
           Mathf.Abs(top-bottom-height)>.12f||Mathf.Abs(bottom-baseline)>.04f)throw new Exception(title+" outer dimensions "+extent.size);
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
        CheckDreamlinerInputs(jet,title);
        jet.equivalentKnots=258;
        jet.N1757[0]=.63f;jet.N1757[1]=.64f;
        jet.DrawInstruments(140,9900,.65f,1.2f,-2,256,140,9900,257,true,.64f,121700);
        Shot("deck",new Vector3(-.12f,1.43f,26.67f),new Vector3(0,.871f,28.52f),81);
        var captain=Jet.Eye789(-1);
        var firstOfficer=Jet.Eye789(1);
        var hud=new Jet.HudSample{Velocity=new Vector3(4,-2.28f,140),GroundSpeed=272,Speed=258,
            Altitude=32480,Radio=32000,Climb=128,Heading=256,Pitch=1.2f,Bank=-2,SelSpeed=272,
            SelAlt=32480,SelHdg=257,Mach=.795f,Command=true,Ambient=.86f,TargetBank=-1};
        jet.ShowHud789(captain,hud,0,true);
        jet.DrawInstruments(140,9900,.65f,1.2f,-2,256,140,9900,257,true,.64f,121700);
        if(!jet.Visible789(0)||jet.Visible789(1)||jet.Limit789(0)||
           (jet.Marker789(0)-new Vector2(28.57143f,-16.28571f)).magnitude>.01f)throw new Exception(title+" HUD velocity");
        CheckAperture789(jet,captain,hud);
        jet.CheckConformal789(hud);
        jet.ShowHud789(captain,hud,0,true);
        Shot("pilot",captain,captain+new Vector3(.007f,-.13f,1),69);
        Shot("hud",captain,captain+Vector3.forward,34);
        Shot("forward",captain,captain+new Vector3(-.024f,-.035f,1),48);
        var attitude=hud;
        attitude.Bank=35;attitude.Pitch=12.5f;attitude.GroundSpeed=263;
        jet.ShowHud789(firstOfficer,attitude,0,true);
        Shot("bank",firstOfficer,firstOfficer+Vector3.forward,35);
        attitude.Bank=0;attitude.Pitch=20;
        jet.ShowHud789(captain,attitude,0,true);
        Shot("high-attitude",captain,captain+Vector3.forward,35);
        jet.ShowHud789(captain,hud,0,true);
        var post=(jet.PostSocket789(-1,0)+jet.PostSocket789(-1,1))*.5f;
        Shot("post",captain,post,27);
        jet.HideHud789();
        if(jet.Visible789(0)||jet.Visible789(1))throw new Exception(title+" HUD outside view");
        Shot("efis",new Vector3(-1.141f,1.061f,27.875f),new Vector3(-.914f,.96f,28.43f),39);
        Shot("rail",new Vector3(-.899f,.858f,28.254f),new Vector3(-.843f,.809f,28.540f),27);
        Shot("combiner",new Vector3(-1.26f,1.242f,27.439f),new Vector3(-.698f,1.431f,28.251f),52);
        hud.Velocity=new Vector3(25,-3,140);
        jet.ShowHud789(captain,hud,0,true);
        if(!jet.Limit789(0))throw new Exception(title+" HUD drift limit");
        jet.AdjustHud789(Jet.Command.HudSimple789,0);
        jet.ShowHud789(captain,hud,0,true);
        if(jet.Limit789(0))throw new Exception(title+" HUD declutter limit");
        hud.Approach=true;hud.Altitude=476;hud.Radio=268;hud.Pitch=2;hud.Bank=3;hud.Climb=-654;
        hud.Velocity=new Vector3(3.5f,-6.1f,70);hud.Command=false;hud.Speed=137;hud.GroundSpeed=136;
        hud.Heading=91;hud.Mach=.208f;
        jet.ShowHud789(captain,hud,0,true);
        Shot("approach",captain,captain+Vector3.forward,36);
        jet.ShowHud789(firstOfficer,hud,0,true);
        if(jet.Visible789(0)||!jet.Visible789(1))throw new Exception(title+" independent projection");
        hud.Bank=-68;hud.Pitch=-24;
        jet.ShowHud789(firstOfficer,hud,0,true);
        Shot("recovery",firstOfficer,firstOfficer+Vector3.forward,36);
        jet.ShowHud789(Vector3.zero,hud,0,true);
        if(jet.Visible789(0)||jet.Visible789(1))throw new Exception(title+" HUD eye box");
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
        var lens=jet.root.Find("Cabin/787 flight deck/787 HUD hinge -1/787 combiner -1/787 optical combiner -1");
        var rim=lens.GetComponent<MeshFilter>().sharedMesh.vertices;
        float nearest=1;
        for(int step=0;step<114;step++){
            jet.ShowHud789(captain,hud,.01f,true);
            foreach(var v in rim){
                var p=jet.root.InverseTransformPoint(lens.TransformPoint(v));
                if(Mathf.Abs(p.x+.706f)<.16f&&p.z<28.119f&&p.z>27.533f)
                    nearest=Mathf.Min(nearest,1.656f-p.y);
            }
        }
        if(nearest<.025f||nearest>.99f)throw new Exception(title+" projection head clearance "+nearest);
        Debug.Log("RVTEST HUD swept rim at 114 stops, clearance "+nearest);
        jet.ToggleHud789(0);
        jet.ShowHud789(captain,hud,1.2f,true);
        jet.ToggleHud789(0);
        jet.ShowHud789(captain,hud,.5f,true);
        var heading=jet.root.Find("Cabin/787 flight deck/787 HUD hinge -1/787 combiner -1");
        if(!heading||jet.Visible789(0)||Quaternion.Angle(heading.localRotation,Quaternion.identity)>75||
            Quaternion.Angle(heading.localRotation,Quaternion.identity)<25)throw new Exception(title+" HUD latch");
        jet.ShowHud789(captain,hud,1,true);
        Shot("stowed",captain,captain+new Vector3(.03f,.22f,1),74);
        if(!heading||Quaternion.Angle(heading.localRotation,Quaternion.identity)<87)
            throw new Exception(title+" HUD hinge");
        jet.ToggleHud789(0);
        jet.ShowHud789(captain,hud,1.3f,true);
        if(!jet.Visible789(0))throw new Exception(title+" HUD return");
        jet.Select789(12,1);
        jet.Select789(32+10,1);
        jet.Select789(0,1);
        for(int page=0;page<8;page++){
            jet.Select789(page,1);
            jet.Select789(32+7-page,1);
            jet.DrawInstruments(140,9900,.65f,1.2f,-2,256,140,9900,257,true,.64f,121700);
        }
        jet.AdjustHud789(Jet.Command.HudManual789,0);
        jet.AdjustHud789(Jet.Command.HudDim789,0,-1);
        jet.HideHud789();
        Debug.Log("RVTEST "+title+" HUD projection, drift, declutter, eye box, latch and independent stations");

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
        CheckWindows789(jet,title);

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
    static void CheckWindows789(Jet jet,string title)
    {
        var panes=jet.root.Find("787 electrochromic panes");
        if(!panes||!panes.GetComponent<MeshRenderer>().enabled||
           panes.GetComponent<MeshFilter>().sharedMesh.vertexCount!=98*jet.WindowCount789)
            throw new Exception(title+" double glazing");
        var root=jet.root.Find("Cabin/787 electronic window controls");
        if(!root||root.GetComponentsInChildren<MeshRenderer>().Length>3)
            throw new Exception(title+" dimmer batch count");
        var target=new RenderTexture(160,100,24);
        var sample=new Texture2D(8,8,TextureFormat.RGB24,false);
        var prior=cam.targetTexture;var active=RenderTexture.active;
        float LightAt(Vector3 eye,Vector3 centre){
            cam.targetTexture=target;
            cam.transform.position=eye;cam.transform.LookAt(centre);
            cam.fieldOfView=39;
            cam.Render();RenderTexture.active=target;
            sample.ReadPixels(new Rect(76,46,8,8),0,0);
            sample.Apply();
            float sum=0;
            for(int i=0;i<8;i++)for(int j=0;j<8;j++)sum+=sample.GetPixel(i,j).grayscale;
            return sum/64;
        }
        try{
            for(int side=-1;side<=1;side+=2){
                int i=4+(side==1?jet.WindowCount789/2:0);
                var button=jet.WindowButton789(i);
                var centre=button+Vector3.up*.44f;
                var eye=centre-Vector3.right*side*.42f;
                if(!jet.PickTint789(new Ray(eye,Vector3.right*side),1,out int hit,out _)||hit!=i)
                    throw new Exception(title+" glazing pick "+hit);
                jet.RestoreTint789("");
                float before=LightAt(eye,centre),value=before;
                string levels=value.ToString("F3");
                bool descending=true;
                for(int n=1;n<=4;n++){
                    jet.AdjustTint789(i,1);
                    jet.AdvanceTint789(.25f);
                    if(Mathf.Abs(jet.TintDisplayed789(i)-(n-.6f))>.002f)
                        throw new Exception(title+" dimmer travel");
                    jet.AdvanceTint789(.5f);
                    float next=LightAt(eye,centre);
                    levels+=" "+next.ToString("F3");
                    descending&=next<value-.012f;value=next;
                }
                string save=jet.SaveTint789();
                jet.ShowCabin(false);
                var outside=centre+Vector3.right*side*1.3f;
                float dark=LightAt(outside,centre);
                jet.RestoreTint789("");
                float clear=LightAt(outside,centre);
                jet.RestoreTint789(save);
                jet.ShowCabin(true);jet.ConfigureView(false);
                Debug.Log($"RVTEST glass {title} side {side} cabin {levels} exterior {clear:F3} to {dark:F3}");
                if(!descending||value>=before*.25f||!(dark<clear-.003f))
                    throw new Exception(title+" glass transmission");
            }
        }finally{
            cam.targetTexture=prior;RenderTexture.active=active;
            target.Release();UnityEngine.Object.DestroyImmediate(target);UnityEngine.Object.DestroyImmediate(sample);
        }
        jet.ResetTint789(4);jet.AdvanceTint789(3);
        for(int i=0;i<jet.WindowCount789;i++){
            int side=i<jet.WindowCount789/2?-1:1;
            Vector3 p=jet.WindowButton789(i);
            for(int sign=-1;sign<=1;sign+=2){
                var ray=new Ray(p+new Vector3(-side*.46f,sign*.014f,0),Vector3.right*side);
                if(!jet.PickTint789(ray,1,out int hit,out _)||hit!=i||jet.UpperSwitch789(ray,i)!=(sign>0))
                    throw new Exception(title+" rocker "+i+" "+sign);
            }
            if(jet.TintDisplayed789(i)!=4)throw new Exception(title+" all dark "+i);
        }
        jet.ResetTint789(0);jet.AdvanceTint789(3);
        if(jet.SaveTint789()!="")throw new Exception(title+" all clear");
        for(int n=0;n<5;n++)jet.AdjustTint789(n+2,n);
        jet.AdvanceTint789(3);
        var window=jet.WindowButton789(4);
        var deep=jet.WindowButton789(6);

        Shot("rocker",deep+new Vector3(.187f,.049f,-.045f),deep+Vector3.up*.026f,52);
        jet.ShowCabin(false);
        Shot("outside-tint",window+new Vector3(-2.83f,.735f,-.35f),window+Vector3.up*.454f,40);
        jet.ShowCabin(true);jet.ConfigureView(false);
        jet.ResetTint789(4);jet.AdjustTint789(4,-4);jet.AdvanceTint789(3);
        var selection=jet.SaveTint789();
        jet.RestoreTint789("");jet.RestoreTint789(selection);
        for(int i=0;i<jet.WindowCount789;i++)
            if(jet.TintDisplayed789(i)!=(i==4?0:4))throw new Exception(title+" single exception to all dark");
        Shot("dimming",window+new Vector3(1.01f,.292f,-.309f),window+new Vector3(-.03f,.416f,.11f),75);
        jet.ResetTint789(0);jet.AdvanceTint789(3);
    }
    static void CheckAperture789(Jet jet,Vector3 eye,Jet.HudSample sample)
    {
        // Dimensions read from the projected lower edge, in units of the
        // half-width. Reference points are relative to the optical axis.
        float[] x={0,60,115,180,245,300,336,357,375,387,393,395};
        float[] y={260,257,251,240,227,212,195,171,139,96,59,-6};
        float largest=0;
        for(int i=0;i<x.Length;i++){
            Vector2 target=new Vector2(x[i],-y[i])/395f;
            float nearest=1;
            for(int j=0;j<=512;j++){
                Vector2 p=Jet.CombinerSection789(1+j/256f);
                var view=p*(.585f/(.219f*(.585f+p.y*.151f)));
                nearest=Mathf.Min(nearest,(view-target).magnitude);
            }
            largest=Mathf.Max(largest,nearest);
        }
        if(largest>.006f)throw new Exception("787 lower edge fit "+largest);
        for(float t=0;t<3;t++){
            Vector2 p=Jet.CombinerSection789(t);
            if(Vector2.Angle(p-Jet.CombinerSection789(t-.001f),Jet.CombinerSection789(t+.001f)-p)>.5f)
                throw new Exception("787 glass tangent at "+t);
        }
        var screen=jet.root.Find("Cabin/787 flight deck/787 HUD hinge -1/787 combiner -1/787 optical combiner -1/787 collimated projector -1");
        var mesh=screen.GetComponent<MeshFilter>().sharedMesh;
        var edge789=Enumerable.Range(0,65).Select(j=>Jet.CombinerSection789(-1+j/16f)).ToArray();
        int tested=0;
        for(int u=-1;u<=1;u++)
        for(int v=-1;v<=1;v++){
            jet.ShowHud789(eye+new Vector3(.113f*u,.096f*v,.047f*v),sample,0,true);
            if(!jet.Visible789(0)||mesh.vertexCount<4)throw new Exception("787 empty projected aperture");
            foreach(var point in mesh.vertices){
                Vector2 candidate=new Vector2(Mathf.Abs(point.x),point.y);
                // The visible stroke corners must remain inside the actual
                // perimeter even for an eye displaced towards either edge.
                for(int j=0;j<64;j++){
                    Vector2 a=edge789[j],e=edge789[j+1]-a;
                    if(e.x*(candidate.y-a.y)-e.y*(candidate.x-a.x)>1e-7f)
                        throw new Exception("787 projection escaped glass "+point);
                }
                tested++;
            }
        }
        jet.ShowHud789(eye,sample,0,true);
        Debug.Log("RVTEST HUD lower rim max sample error "+largest+" half widths, "+tested+" clipped vertices at nine eye positions");
    }

    static void CheckDreamlinerInputs(Jet jet,string title)
    {
        int invalid=0,verified=0;
        var eyes=new[]{Jet.Eye789(-1),Jet.Eye789(1),new Vector3(0,1.13f,Boeing789Seats.PilotZ-.55f)};
        for(int n=0;n<jet.switches.Count;n++){
            var sw=jet.switches[n];
            bool ok=false;
            foreach(var eye in eyes){
                if(ok)break;
                for(int z=-1;z<=1&&!ok;z++)
                for(int y=-1;y<=1&&!ok;y++)
                for(int x=-1;x<=1&&!ok;x++){
                    var offset=Vector3.Scale(sw.half,new Vector3(x,y,z))*.81f;
                    var ray=new Ray(eye,sw.Center+offset-eye);
                    float best=2.4f;
                    int picked=-1;
                    for(int j=0;j<jet.switches.Count;j++){
                        var key=jet.switches[j];
                        if(new Bounds(key.Center,key.half*2).IntersectRay(ray,out float distance)&&distance>=0&&distance<best){
                            picked=j;best=distance;
                        }
                    }
                    ok=picked==n;
                }
            }
            if(ok)verified++;
            else{
                Debug.Log($"RVTEST unreachable {sw.name} {sw.action} {sw.channel} {sw.Center}");
                invalid++;
            }
        }
        if(invalid>0)throw new Exception(title+" flight controls obstructed "+invalid);
        Debug.Log("RVTEST "+title+" "+verified+" cockpit targets reachable");
    }
}

internal sealed partial class Jet
{
    internal void CheckConformal789(HudSample s)
    {
        int rays=0,hidden=0,cases=0;
        float worst=0;
        for(int i=0;i<2;i++)
        foreach(float pitch in new[]{-20f,-12.5f,-5f,0f,5f,12.5f,20f})
        foreach(float bank in new[]{-35f,0f,35f})
        foreach(float shift in new[]{-.051f,0f,.051f}){
            var head=Eye789(i*2-1)+V(shift,shift*.8f,shift*.4f);
            s.Pitch=pitch;s.Bank=bank;
            ShowHud789(head,s,0,true);
            var projector=optics789[i];
            if(!projector.Visible)throw new Exception("Inactive HUD in eye box");
            cases++;
            int v=projector.horizonVertex;
            if(v<0){
                if(shift==0&&Mathf.Abs(pitch)<10)throw new Exception("Lost conformal horizon");
                hidden++;
                continue;
            }
            if(bank==0&&shift==0&&Mathf.Abs(pitch)==20)throw new Exception("Compressed zero line");
            var p=projector.Mesh.vertices;
            // Reconstruct the two optical rays from the actual clipped stroke.
            // Rays lying on the level plane must be orthogonal to local up.
            float b=bank*Mathf.Deg2Rad,t=pitch*Mathf.Deg2Rad;
            var up=V(-Mathf.Sin(b)*Mathf.Cos(t),Mathf.Cos(b)*Mathf.Cos(t),Mathf.Sin(t));
            for(int edge=0;edge<2;edge++){
                int k=v+edge*2;
                var ray=projector.Glass+(p[k]+p[k+1])*.5f-head;
                float error=Mathf.Abs(Vector3.Dot(up,ray.normalized));
                if(error>.00001f)throw new Exception("HUD horizon ray "+error+" "+pitch+" "+bank);
                worst=Mathf.Max(worst,error);rays++;
            }
        }
        if(hidden<4||rays<120)throw new Exception("Horizon sample coverage");
        Debug.Log("RVTEST HUD horizon "+type+" "+cases+" views, "+rays+" rays, "+hidden+" clipped, max sine "+worst);
    }
}
