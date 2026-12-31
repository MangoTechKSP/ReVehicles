using UnityEngine;
using System.Linq;

public static partial class Studio
{
    static void JumboBaggage(Jet jet)
    {
        if(jet.JumboBinCount!=114)throw new System.Exception("747 rack count "+jet.JumboBinCount);
        for(int i=0;i<jet.JumboBinCount;i++){
            if(!jet.JumboBinProbe(i,out var ray)||!jet.JumboFindBin(ray,1.7f,out int pick,out _)||pick!=i)
                throw new System.Exception("Closed bin pick "+i);
        }
        foreach(int i in new[]{0,6,56,74,94,104}){
            jet.JumboToggleBin(i);
            for(int n=0;n<60;n++)jet.JumboStepBins(.02f);
            if(!jet.JumboBinProbe(i,out var ray)||!jet.JumboFindBin(ray,1.7f,out int pick,out _)||pick!=i||jet.JumboBinTravel(i)<.999f)
                throw new System.Exception("Open bin pick "+i);
            Shot("bin-"+i,ray.origin,ray.GetPoint(.85f),79);
            jet.JumboToggleBin(i);
            for(int n=0;n<60;n++)jet.JumboStepBins(.02f);
            if(jet.JumboBinTravel(i)!=0)throw new System.Exception("Hatch failed to close");
        }
        for(int i=0;i<jet.JumboBinCount;i++)jet.JumboToggleBin(i);
        jet.JumboStepBins(2);
        for(int i=0;i<jet.JumboBinCount;i++){
            if(!jet.JumboBinProbe(i,out var r)||!jet.JumboFindBin(r,1.7f,out int picked,out _)||picked!=i||jet.JumboBinTravel(i)!=1)
                throw new System.Exception("Open 747 locker "+i);
            jet.JumboToggleBin(i);
        }
        jet.JumboStepBins(2);
        for(int i=0;i<jet.JumboBinCount;i++)if(jet.JumboBinTravel(i)!=0)throw new System.Exception("747 locker relatch "+i);
        Debug.Log("RVTEST 747 114 overhead bins, simultaneous opening, pick and relatch");
    }

    static void JumboSlides(Jet jet)
    {
        if(jet.EvacMovingOrDeployed)throw new System.Exception("Slides already out");
        int[] stages={1,38,82,145,188};
        float last=0;
        foreach(int n in stages){
            float t=n*.04f;
            jet.EvacPose(1023,t-last);last=t;
            Shot("evac-"+n,new Vector3(-23.3f,9.7f,40f),new Vector3(-4.5f,-1.7f,17),41);
        }
        for(int i=0;i<10;i++){
            var leaf=jet.root.Find("Evacuation slide "+i);
            if(!leaf||jet.EvacTravel(i)<1||!leaf.gameObject.activeSelf)throw new System.Exception("747 door slide "+i);
            var m=leaf.GetComponent<MeshFilter>().sharedMesh;
            if(m.vertexCount<100||m.bounds.min.y> -5.37f||m.bounds.min.y< -5.76f)
                throw new System.Exception("747 slide contact "+i+" "+m.bounds.min.y);
        }
        Shot("evac-wing",new Vector3(-16,9,-14),new Vector3(-5,0,-2),39);
        Shot("evac-station",new Vector3(-16,-2,20),new Vector3(-6,-1.8f,17.5f),39);
        Shot("evac-all",new Vector3(-35,47,33),new Vector3(0,0,3),48);
        jet.EvacPose(0,.01f);
        jet.EvacRestore(2);
        if(jet.EvacTravel(1)!=1||jet.EvacTravel(0)!=0)throw new System.Exception("Slide restore");
        jet.EvacPose(0,0);
        Debug.Log("RVTEST 747 evacuation 10 doors, deployment, contact, removal and restore");
    }

    static void JumboScreens(Jet jet)
    {
        var owners=new System.Collections.Generic.HashSet<int>();
        int arms=0,reverse=0;
        float far=0;
        for(int i=2;i<JumboSeats.Capacity;i++){
            int owner=Jet.JumboScreenFor(i);
            if(!owners.Add(owner)||!JumboSeats.Seat(i,out float x,out float z)||
                !jet.DisplayAxis(i,out var panel,out var normal))
                throw new System.Exception("747 seat screen "+i);
            if(owner>=JumboSeats.Capacity)arms++;
            var eye=new Vector3(x,JumboSeats.Floor(i)+1.13f,z);
            var ray=new Ray(eye,(panel-eye).normalized);
            float yaw=JumboSeats.Yaw(i);
            if(yaw>179)reverse++;
            if(!jet.PassengerTouch(i,ray,1.45f,out float reach)||
                Vector3.Dot(Quaternion.Euler(0,yaw,0)*Vector3.forward,ray.direction)<.62f||
                Vector3.Dot(ray.direction,normal)>-.59f||
                jet.PassengerTouch(i,new Ray(panel-normal*.25f,normal),1.45f,out float behind))
                throw new System.Exception("747 viewing angle or back face "+JumboSeats.Label(i)+" "+reach);
            far=Mathf.Max(far,reach);
            string label=JumboSeats.Label(i);
            if(label!="62K"&&label!="29A"&&label!="43J"&&label!="1A"&&label!="51H")continue;
            jet.CyclePassengerDisplay(i);
            jet.RefreshPassengerDisplay(i,241,10110,274,1);
            Shot("screen-"+label,eye,panel,56);
            jet.CyclePassengerDisplay(i);
            jet.RefreshPassengerDisplay(i,241,10110,274,2);
            if(jet.PassengerMode!=2)throw new System.Exception("747 display off");
            jet.ClearPassengerDisplay();
        }
        if(owners.Count!=299||arms!=28||reverse!=35)throw new System.Exception("747 passenger display totals");
        Debug.Log("RVTEST 747 displays "+owners.Count+" unique, "+arms+" arm units, "+reverse+" rear-facing, maximum reach "+far);
    }

    public static void IntercontinentalStudy()
    {
        UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene);
        var ground = SetupScene();
        ground.transform.position = Vector3.down*5.49f;
        prefix = "747-8I-";
        var parent = new GameObject("747-8 exterior study");
        var jet = new Jet(parent.transform, Airliner.B748);
        jet.ResetContacts(0);
        for(int i=0;i<5;i++)jet.JumboContact(i,0,0,0);
        jet.Pose(0,0,0,0,0,0,1,0,new JetModel.WingResponse(),.02f);
        var meshes = jet.root.GetComponentsInChildren<MeshFilter>();
        Debug.Log("RVTEST 747-8 exterior meshes "+meshes.Length+" vertices "+meshes.Sum(m=>m.sharedMesh.vertexCount));
        Bounds envelope = meshes[0].GetComponent<MeshRenderer>().bounds;
        foreach (var mesh in meshes) envelope.Encapsulate(mesh.GetComponent<MeshRenderer>().bounds);
        if (Mathf.Abs(envelope.size.x-Intercontinental.Span)>.12f ||
            Mathf.Abs(envelope.size.z-Intercontinental.Length)>.08f)
            throw new System.Exception("747-8 envelope "+envelope.size.ToString("F3"));
        for (int i=1;i<=4;i++){
            if (!meshes.Any(m=>m.name=="GEnx-2B67 nacelle "+i) ||
                !meshes.Any(m=>m.name=="GEnx 18-blade fan "+i))
                throw new System.Exception("Missing GEnx engine or rotor "+i);
        }
        if (jet.root.GetComponentsInChildren<Transform>().Count(t=>t.name.StartsWith("747-8 raked tip "))!=2)
            throw new System.Exception("Raked tips");
        var front=meshes.OrderByDescending(m=>m.GetComponent<MeshRenderer>().bounds.max.z).First();
        var aft=meshes.OrderBy(m=>m.GetComponent<MeshRenderer>().bounds.min.z).First();
        Debug.Log("RVTEST length pins "+front.name+" "+front.GetComponent<MeshRenderer>().bounds.max.z+
            " to "+aft.name+" "+aft.GetComponent<MeshRenderer>().bounds.min.z);
        Debug.Log("RVTEST 747-8 assembled envelope "+envelope.size.ToString("F3")+", four GEnx rotors and two raked tips");
        Shot("apron",new Vector3(-52,9,66),new Vector3(-2,1.5f,-1),38);
        Shot("profile",new Vector3(-114,2,-2.8f),new Vector3(0,2,-2.8f),40);
        Shot("engine",new Vector3(-24,-.50f,16f),new Vector3(-11.9f,-2.44f,5.7f),47);
        Shot("nozzle",new Vector3(-20,-3.82f,-7.2f),new Vector3(-14,-2.72f,-1.55f),64);
        Shot("tip",new Vector3(-37,9,-9.4f),new Vector3(-31,1.4f,-15.9f),40);
        var lamps=Object.FindObjectsOfType<Light>().Where(l=>l.type==LightType.Directional).ToArray();
        var power=lamps.Select(l=>l.intensity).ToArray();
        var sky=RenderSettings.ambientSkyColor;
        var equator=RenderSettings.ambientEquatorColor;
        var soil=RenderSettings.ambientGroundColor;
        var back=cam.backgroundColor;
        jet.ExtendedLights(true,true,true,true,1);jet.SetLights(true,true,true,true,1);
        foreach(var lamp in lamps)lamp.intensity*=.13f;
        RenderSettings.ambientSkyColor=sky*.23f;
        RenderSettings.ambientEquatorColor=equator*.183f;
        RenderSettings.ambientGroundColor=soil*.17f;
        cam.backgroundColor=new Color(.027f,.046f,.085f);
        Shot("night",new Vector3(-43,8.5f,63),new Vector3(-5,0,3),45);
        cam.backgroundColor=back;
        RenderSettings.ambientSkyColor=sky;
        RenderSettings.ambientEquatorColor=equator;
        RenderSettings.ambientGroundColor=soil;
        for(int i=0;i<lamps.Length;i++)lamps[i].intensity=power[i];
        jet.ExtendedLights(false,false,false,false,1);jet.SetLights(false,false,false,false,1);
        Shot("plan",new Vector3(-.01f,108,-5),new Vector3(0,.1f,-4.99f),42);
        jet.EnsureCabin();
        jet.ShowCabin(true);
        jet.ConfigureView(false);
        var complete=jet.root.GetComponentsInChildren<MeshFilter>();
        Debug.Log("RVTEST 747-8 complete meshes "+complete.Length+" vertices "+complete.Sum(m=>m.sharedMesh.vertexCount));
        var labels=new System.Collections.Generic.HashSet<string>();
        for(int i=2;i<IntercontinentalSeats.Capacity;i++){
            if(!labels.Add(IntercontinentalSeats.Label(i))||!jet.DisplayAxis(i,out var c,out var normal) ||
                !IntercontinentalSeats.Seat(i,out var sx,out var sz) || c.z<sz ||
                Mathf.Abs(c.x-sx)>.15f || normal.z>-.88f)
                throw new System.Exception("747-8 row or display "+i);
            float floor=IntercontinentalSeats.Floor(i);
            if(!JetModel.WalkClear(Airliner.B748,IntercontinentalSeats.Aisle(i),floor+1.39f,sz))
                throw new System.Exception("747-8 aisle "+IntercontinentalSeats.Label(i));
        }
        if(jet.JumboBinCount<115)throw new System.Exception("747-8 locker count "+jet.JumboBinCount);
        for(int i=0;i<jet.JumboBinCount;i++)jet.JumboToggleBin(i);
        jet.JumboStepBins(2);
        for(int i=0;i<jet.JumboBinCount;i++){
            if(jet.JumboBinTravel(i)!=1)throw new System.Exception("747-8 locker travel "+i);
            jet.JumboToggleBin(i);
        }
        jet.JumboStepBins(2);
        CheckPassage(jet);
        jet.ConfigureView(false);
        jet.EvacRestore(1023);
        for(int i=0;i<10;i++){
            if(jet.EvacTravel(i)!=1||Mathf.Abs(jet.EntrySill(i).z-jet.JumboExitZ(i))>.001f)
                throw new System.Exception("747-8 slide "+i);
        }
        Shot("slides",new Vector3(-37,11,-32),new Vector3(-1,-.9f,-4),67);
        jet.EvacPose(0,0);
        Debug.Log("RVTEST 747-8 "+labels.Count+" seats and displays, "+jet.JumboBinCount+" overhead bins, ten slides");
        Shot("first",new Vector3(0,.867f,33),new Vector3(.25f,.509f,28.5f),82);
        Shot("business",new Vector3(-1.28f,.875f,24.7f),new Vector3(-.88f,.52f,17.1f),79);
        Shot("economy",new Vector3(1.28f,.875f,-13.1f),new Vector3(.81f,.62f,-24.3f),76);
        Shot("upper",new Vector3(0,3.66f,25.75f),new Vector3(.22f,3.34f,13.65f),83);
        Shot("deck",new Vector3(.065f,3.652f,27.37f),new Vector3(0,3.36f,29.65f),82);
        jet.ShowCabin(false);
        var tips=jet.root.GetComponentsInChildren<Transform>().Where(t=>t.name.StartsWith("747-8 raked tip ")).ToArray();
        float leftBefore=tips[0].position.y,rightBefore=tips[1].position.y;
        var trucks=jet.root.GetComponentsInChildren<Transform>().Where(t=>t.name.EndsWith(" bogie")).ToArray();
        if(trucks.Length!=5)throw new System.Exception("747-8 five gear groups");
        var height=trucks.Select(t=>t.position.y).ToArray();
        for(int k=0;k<=64;k++){
            float travel=k/64f;
            jet.Pose(0,0,0,k/64f,0,0,travel,0,new JetModel.WingResponse(),.02f);
            for(int i=0;i<trucks.Length;i++){
                float y=trucks[i].position.y;
                if(float.IsNaN(y)||float.IsInfinity(y)||(k==0&&y-height[i]<1.3f))
                    throw new System.Exception("Invalid or unraised gear transform at "+travel+" : "+trucks[i].name);
            }
        }
        jet.Pose(0,0,0,1,0,0,1,0,new JetModel.WingResponse{left=2.1f,right=2.7f},.08f);
        float leftRise=tips[0].position.y-leftBefore,rightRise=tips[1].position.y-rightBefore;
        if(leftRise<.8f||rightRise<1.1f||Mathf.Abs(rightRise-leftRise)<.12f)
            throw new System.Exception("747-8 wing bending response "+leftRise+" "+rightRise);
        Debug.Log("RVTEST 747-8 asymmetric tip displacement "+leftRise+" and "+rightRise+" m after 65 gear/flap positions");
        Shot("flaps",new Vector3(-35,7,-24),new Vector3(-14,0,-9),58);
        jet.Release();
        Object.DestroyImmediate(parent);
    }

    public static void JumboOnly()
    {
        UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene);
        var ground=SetupScene();
        ground.transform.position=Vector3.down*5.49f;
        prefix="747-400-";
        var jet=new Jet(null,Airliner.B744);
        var root=jet.root;
        jet.ShowCabin(false);
        jet.ResetContacts(0);
        for(int i=0;i<5;i++)jet.JumboContact(i,0,0,0);
        var parked=new JetModel.WingResponse();
        jet.SetEntries(0,0,0,0);
        jet.Pose(0,0,0,0,0,0,1,0,parked,.02f);
        void Stats(string label){
            var m=root.GetComponentsInChildren<MeshFilter>().Where(b=>b.GetComponent<Renderer>().enabled).ToArray();
            Debug.Log("RVTEST "+label+" meshes "+m.Length+" vertices "+m.Sum(b=>b.sharedMesh.vertexCount)+" submeshes "+m.Sum(b=>b.sharedMesh.subMeshCount));
        }
        Stats("747 exterior");
        jet.JumboHulls();
        if(root.GetComponentsInChildren<Collider>().Length<20)throw new System.Exception("747 collision coverage");
        Debug.Log("RVTEST 747 cockpit controls "+jet.switches.Count);
        jet.ExtendedLights(true,true,true,true,1);jet.SetLights(true,true,true,true,1);
        jet.Pose(0,0,0,0,0,0,1,0,parked,.005f);
        int spot=0,flash=0;
        int accepted=jet.SubmitCloudLights((anchor,slot,position,direction,color,intensity,range,angle)=>{
            if(!anchor||range<=0||intensity<=0||color.maxColorComponent<=0)throw new System.Exception("Invalid lamp signal");
            if(angle>0)spot++;else flash++;
            return true;
        });
        if(accepted!=6||flash!=3||spot!=3)throw new System.Exception("747 emitter priority "+accepted+"/"+flash+"/"+spot);
        var lights=Object.FindObjectsOfType<Light>();
        var powers=lights.Select(l=>l.intensity).ToArray();
        var sky=RenderSettings.ambientSkyColor;
        var eq=RenderSettings.ambientEquatorColor;
        var bottom=RenderSettings.ambientGroundColor;
        var bg=cam.backgroundColor;
        foreach(var l in lights)if(l.type==LightType.Directional)l.intensity*=.135f;
        cam.backgroundColor=new Color(.04f,.071f,.144f);
        RenderSettings.ambientSkyColor=sky*.27f;RenderSettings.ambientEquatorColor=eq*.205f;RenderSettings.ambientGroundColor=bottom*.14f;
        Shot("taxi-lights",new Vector3(-29,10,54),new Vector3(0,0,13),46);
        Shot("logo-lights",new Vector3(-26,7,-26),new Vector3(0,7,-25),39);
        cam.backgroundColor=bg;
        RenderSettings.ambientSkyColor=sky;RenderSettings.ambientEquatorColor=eq;RenderSettings.ambientGroundColor=bottom;
        for(int i=0;i<lights.Length;i++)lights[i].intensity=powers[i];
        jet.ExtendedLights(false,false,false,false,1);jet.SetLights(false,false,false,false,1);
        jet.Pose(0,0,0,0,0,0,1,0,parked,.01f);
        if(jet.SubmitCloudLights((a,b,c,d,e,f,g,h)=>true)!=0)throw new System.Exception("Stale lights");
        Debug.Log("RVTEST 747 clouds 3 strobes, 3 beam candidates, zero after switch-off");
        Shot("apron",new Vector3(-46,8,65),new Vector3(-2,1.94f,3),38);
        Shot("starboard",new Vector3(10,1.8f,21.1f),new Vector3(0,1.35f,21.1f),41);
        Shot("wordmark",new Vector3(-10,1.8f,21.1f),new Vector3(0,1.35f,21.1f),41);
        Shot("windscreen",new Vector3(-3.61f,3.88f,35.23f),new Vector3(0,3.44f,29.53f),24);
        Shot("profile",new Vector3(-97,2,0),new Vector3(0,2.35f,0),33);
        Shot("front",new Vector3(-3,-1,80),new Vector3(0,1,0),32);
        Shot("nose",new Vector3(-12.5f,3.9f,43),new Vector3(0,1,28.75f),36);
        Shot("engines",new Vector3(-12.8f,-3.02f,16.45f),new Vector3(-11.68f,-3.365f,11.285f),37);
        Shot("exhaust",new Vector3(-13.2f,-3.8f,1.3f),new Vector3(-11.68f,-3.35f,6.65f),42);
        Shot("pylon",new Vector3(-19,-3.35f,10.5f),new Vector3(-11.68f,-2.60f,7.4f),38);
        Shot("trucks",new Vector3(-9.6f,-4.08f,-4.71f),new Vector3(-2.8f,-4.06f,1.2f),34);
        Shot("nose-gear",new Vector3(-3.46f,-4.02f,30.56f),new Vector3(0,-3.75f,27.585f),49);
        PaintChart(jet);
        jet.ShowCabin(true);
        jet.ConfigureView(false);
        Stats("747 complete");
        jet.jumboFuelKg=102084;
        jet.DrawJumbo(0,18,0,0,0,274,135,3200,275,false,0,118700);
        Shot("horizon",new Vector3(-.585f,3.42f,29.295f),new Vector3(-.585f,3.324f,30.15f),72);
        Shot("flight-deck",new Vector3(0,3.61f,28.20f),new Vector3(0,2.93f,29.98f),67);
        Shot("captain",new Vector3(-.585f,3.42f,29.295f),new Vector3(-.47f,2.89f,30.04f),71);
        Shot("console",new Vector3(0,3.81f,28.84f),new Vector3(0,2.74f,29.43f),61);
        Shot("overhead",new Vector3(0,3.10f,28.25f),new Vector3(0,3.835f,28.58f),74);
        Shot("first",new Vector3(0,.95f,32.65f),new Vector3(0,.63f,29.15f),74);
        Shot("upper",new Vector3(0,3.69f,19.88f),new Vector3(0,3.26f,24.5f),70);
        Shot("stair-landing",new Vector3(-.78f,3.64f,12.795f),new Vector3(-.78f,1.44f,15.768f),68);
        Shot("stairs",new Vector3(-.78f,.95f,16.535f),new Vector3(-.78f,2.34f,13.5f),73);
        Shot("economy",new Vector3(-1.28f,.96f,-6.38f),new Vector3(-.71f,.6f,-10.5f),71);
        Shot("club",new Vector3(1.45f,.97f,4.73f),new Vector3(.72f,.59f,8.27f),69);
        Shot("plus",new Vector3(-1.35f,.975f,4.70f),new Vector3(-.33f,.50f,1.55f),71);
        JumboScreens(jet);
        JumboBaggage(jet);
        CheckPassage(jet);
        jet.SetEntries(1,1,1,1,1023);
        for(int i=0;i<6;i++)jet.jumboExtraTravel[i]=1;
        jet.Pose(0,0,0,0,0,1,1,0,parked,.02f);
        Shot("boarding",new Vector3(-9.25f,1.62f,22.41f),new Vector3(0,.22f,20.82f),51);
        Shot("2L",new Vector3(-1.12f,.91f,16.31f),new Vector3(-3.12f,.54f,16.535f),74);
        JumboSlides(jet);
        jet.SetEntries(0,0,0,0);
        for(int i=0;i<6;i++)jet.jumboExtraTravel[i]=0;
        jet.ShowCabin(false);
        ground.SetActive(false);
        jet.Range(112,false);jet.Pose(0,0,0,0,0,0,0,0,parked,0);
        Stats("747 distant");
        Shot("distant",new Vector3(-44,25,56),new Vector3(0,1.5f,4),36);
        jet.Range(220,false);
        var flying=new JetModel.WingResponse();
        for(int i=0;i<250;i++)flying.Step(3210,-320,.02f,Airliner.B744);
        jet.Pose(.28f,.1f,.09f,.833333f,.2f,0,0,.65f,flying,1);
        Shot("bank",new Vector3(-30,51,59),new Vector3(0,1.2f,3),41);
        Shot("aft",new Vector3(-30,15,-49),new Vector3(0,1,-8),41);
        Shot("flaps",new Vector3(-23,5,-24),new Vector3(-13,-1,-4),37);
        ReVehicles.CloudLightBridge.Unregister(root);
        Object.DestroyImmediate(root.gameObject);
    }
}
