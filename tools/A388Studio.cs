using System;
using System.Linq;
using UnityEngine;

public static partial class Studio
{
    static Vector3 XForStudio388(float x,float y,float station)=>new Vector3(x,y,Airbus380.Z(station));

    static void TestKeys388(Jet jet,bool extended)
    {
        int unreachable=0,visible=0;
        for(int n=0;n<jet.switches.Count;n++){
            var sw=jet.switches[n];
            if(sw.shift.sqrMagnitude>.000001f)throw new Exception("A380 offset "+sw.name);
            if(!jet.Exposed388(sw))continue;
            visible++;
            bool ok=false;
            foreach(float eye in new[]{-.824f,.824f,0}){
                var p=XForStudio388(eye,1.15f,eye==0?5.43f:4.58f);
                var ray=new Ray(p,sw.Center-p);
                float best=2.45f;
                int picked=-1;
                for(int j=0;j<jet.switches.Count;j++){
                    var other=jet.switches[j];
                    if(!jet.Exposed388(other))continue;
                    if(new Bounds(other.Center,other.half*2).IntersectRay(ray,out var distance)&&distance>0&&distance<best){
                        picked=j;best=distance;
                    }
                }
                if(picked==n){ok=true;break;}
            }
            if(!ok){Debug.Log($"RVTEST obscured {sw.name} {sw.channel} {sw.Center}");unreachable++;}
        }
        if(visible!=jet.switches.Count-(extended?0:82)||unreachable!=0)
            throw new Exception($"A380 deck inputs {visible} exposed, {unreachable} unreachable");
        Debug.Log($"RVTEST A380 {(extended?"extended":"stowed")} trays, {visible} selectable controls");
    }
    static void TestInteriors388(Jet jet)
    {
        for(int i=2;i<A388Seats.Capacity;i++){
            var seat=A388Seats.Seat(i);
            var q=Quaternion.Euler(0,seat.Yaw,0);
            var eye=new Vector3(seat.X,seat.Y+1.115f,seat.Z)+q*Vector3.forward*.13f;
            if(!Jet.SeatLevel388(eye,i)||Jet.SeatLevel388(eye+Vector3.up*(seat.Upper?-2.76f:2.76f),i)||
                !jet.DisplayAxis(i,out var display,out _)||!jet.PassengerTouch(i,new Ray(eye,display-eye),1.45f,out _))
                throw new Exception("A380 seat display "+seat.Label);
        }
        for(int i=2;i<16;i++){
            var lens=jet.root.Find("Cabin/A380 main passenger deck/A380 passenger furnishings/A380 reading lamp "+A388Seats.Seat(i).Label);
            var seat=A388Seats.Seat(i);
            var eye=new Vector3(seat.X,seat.Y+1.115f,seat.Z+.13f);
            var ray=new Ray(eye,lens.localPosition-eye);
            for(int j=0;j<3;j++){
                if(!jet.PickReading388(i,ray,1.45f,out bool active)||active!=(j==1))
                    throw new Exception("A380 suite light "+seat.Label);
                if(j<2)jet.ToggleReading388(i);
            }
        }
        Debug.Log("RVTEST A380 14 individual reading lights");
        int tables=0;
        for(int i=2;i<A388Seats.Capacity;i++){
            if(!Jet.HasTray388(i))continue;
            tables++;
            var seat=A388Seats.Seat(i);
            var eye=new Vector3(seat.X,seat.Y+1.115f,seat.Z+.13f);
            for(int step=0;step<3;step++){
                var tilt=Quaternion.Euler(step==1?-90:-8,0,0);
                var ray=new Ray(eye,jet.MovingHinge388(i)+tilt*Vector3.up*.141f-eye);
                if(!jet.FindTray(ray,1.45f,out var id,out _)||id!=i||jet.TrayPosition(i)!=(step==1?1:0))
                    throw new Exception("A380 tray "+seat.Label+" pose "+step);
                if(step==1&&Mathf.Abs(jet.MovingHinge388(i).y-seat.Y-.703f)>.005f)throw new Exception("A380 tray clearance");
                if(step!=2){jet.ToggleTray(i);jet.StepTrays(.73f);}
            }
        }
        if(tables!=jet.TrayCount||tables!=358)throw new Exception("A380 table count "+tables);
        Debug.Log("RVTEST A380 "+tables+" seatback tables stowed, deployed, latched");
        for(int i=0;i<Airbus380.ExitCount;i++){
            foreach(float travel in new[]{1f,0f}){
                jet.entryTravel388[i]=travel;
                var eye=XForStudio388(Airbus380.Side(i)*(Airbus380.Upper(i)?1.301f:1.33f),
                    Airbus380.Floor(Airbus380.Upper(i))+1.39f,Airbus380.DoorStation(i));
                var ray=new Ray(eye,jet.EntryTarget388(i)-eye);
                if(!jet.PickEntry388(ray,2.45f,out var entry,out _)||entry!=i)throw new Exception("A380 door pick "+i);
            }
        }
        for(int step=0;step<3;step++){
            for(int i=0;i<jet.JumboBinCount;i++){
                if(!jet.JumboBinProbe(i,out var r)||!jet.JumboFindBin(r,2.45f,out var picked,out _)||picked!=i||
                    Mathf.Abs(jet.JumboBinTravel(i)-(step==1?1:0))>.01f)throw new Exception($"A380 bin {i} step {step}");
                if(step<2)jet.JumboToggleBin(i);
            }
            if(step==1)Shot("lockers",XForStudio388(-1.326f,.022f,39.285f),XForStudio388(-.62f,.516f,38.112f),70);
            jet.JumboStepBins(2);
        }
        Debug.Log($"RVTEST A380 469 passenger screen rays, 16 entry targets and {jet.JumboBinCount} moving lockers");
    }

    static int InspectGeometry(Jet jet)
    {
        int vertices=0,invalid=0;
        var points=new System.Collections.Generic.List<Vector3>();
        foreach(var item in jet.root.GetComponentsInChildren<MeshFilter>(true)){
            var m=item.sharedMesh;
            if(m==null)continue;
            vertices+=m.vertexCount;
            m.GetVertices(points);
            foreach(var p in points)if(!(p.sqrMagnitude<50000)){
                Debug.LogError("RVTEST invalid vertex in "+jet.root.name+" "+m.name+" "+p);
                invalid++;
                break;
            }
            m.GetNormals(points);
            foreach(var n in points)if(!(n.sqrMagnitude<2)){
                Debug.LogError("RVTEST invalid normal in "+jet.root.name+" "+m.name+" "+n);
                invalid++;
                break;
            }
        }
        if(invalid>0)return -1;
        return vertices;
    }

    static void CheckColumnMotion(Jet jet,Airliner type)
    {
        string prefix=jet.dreamliner?"787":jet.b777?"777":jet.b767?"767":jet.sevenFiftySeven?"757":"";
        if(prefix.Length==0)return;
        jet.ShowCabin(true);
        var parts=jet.root.GetComponentsInChildren<Transform>(true);
        var wheels=parts.Where(t=>t.name.StartsWith(prefix+" handwheel ")).ToArray();
        if(wheels.Length!=2)throw new Exception("Missing handwheels "+type);
        var foot=parts.First(t=>t.name==prefix+" toe brakes -1"||t.name==prefix+" footwell -1");
        var centre=wheels[0].localPosition;
        var feet=foot.localToWorldMatrix;
        var neutral=wheels[0].localRotation;
        var response=JetModel.WingResponse.Parked(type);
        for(int i=-1;i<=1;i+=2){
            jet.Pose(i,0,0,0,0,0,1,0,response,.02f);
            if((wheels[0].localPosition-centre).sqrMagnitude>1e-7f||
               Quaternion.Angle(neutral,wheels[0].localRotation)<68||foot.localToWorldMatrix!=feet)
                throw new Exception(type+" incorrect handwheel axis");
        }
        jet.Pose(0,1,0,0,0,0,1,0,response,.02f);
        if((wheels[0].localPosition-centre).sqrMagnitude<.003f||foot.localToWorldMatrix!=feet)
            throw new Exception(type+" pitch column");
        jet.Pose(0,0,0,0,0,0,1,0,response,.02f);
        Debug.Log("RVTEST "+type+" independent wheel roll, column pitch and fixed pedals");
    }

    // Check the actual triangle surfaces. Bounding boxes cannot distinguish
    // a free sight line through a frame from a screen hidden by an overhang.
    static void CheckBoeingSightlines(Jet jet,Airliner type)
    {
        if(!(jet.sevenFiftySeven||jet.b767||jet.b777||jet.dreamliner))return;
        string family=jet.dreamliner?"787":jet.b777?"777":jet.b767?"767":"757";
        var deck=jet.root.Find("Cabin/"+family+" flight deck");
        if(!deck)throw new Exception(type+" missing deck");
        var traces=new System.Collections.Generic.List<Ray>();
        var target=new System.Collections.Generic.List<float>();
        void Inspect(Vector3 eye,Vector3 point){
            eye=jet.root.TransformPoint(eye);
            point=deck.TransformPoint(point);
            traces.Add(new Ray(eye,point-eye));
            target.Add(Vector3.Distance(eye,point));
        }
        for(int s=-1;s<=1;s+=2){
            if(jet.dreamliner){
                for(int j=-1;j<=1;j+=2)
                    Inspect(Jet.Eye789(s),new Vector3(s*(.832f+j*.011f),.803f,28.5304f));
                for(int k=0;k<2;k++)
                    Inspect(Jet.Eye789(s),jet.PostSocket789(s,k));
            }else if(jet.b777){
                var eye=DeckStation.Eye(type,s<0?0:1);
                for(int k=-1;k<=1;k++){
                    Inspect(eye,new Vector3(s*1.087f+k*.147f,.628f,33.858f));
                    Inspect(eye,new Vector3(s*.581f+k*.145f,.628f,33.858f));
                    Inspect(eye,new Vector3(k*.155f,.628f,33.858f));
                }
            }else{
                var eye=DeckStation.Eye(type,s<0?0:1);
                for(int k=-1;k<=1;k++){
                    Inspect(eye,jet.b767?new Vector3(s*.711f+k*.121f,.669f,25.258f):new Vector3(s*.603f+k*.112f,.671f,21.765f));
                    Inspect(eye,jet.b767?new Vector3(s*.999f+k*.053f,.577f,25.208f):new Vector3(s*.868f+k*.053f,.549f,21.615f));
                    Inspect(eye,jet.b767?new Vector3(k*.142f,.629f,25.272f):new Vector3(k*.142f,.620f,21.764f));
                }
            }
        }
        float[] first=target.Select(d=>float.PositiveInfinity).ToArray();
        foreach(var filter in deck.GetComponentsInChildren<MeshFilter>()){
            var r=filter.GetComponent<Renderer>();
            if(!r||!r.enabled||!r.sharedMaterial||r.sharedMaterial.renderQueue>2500)continue;
            Vector3[] p=null;
            int[] t=null;
            for(int i=0;i<traces.Count;i++){
                var ray=traces[i];
                if(!r.bounds.IntersectRay(ray,out var bound)||bound>target[i]+.003f)continue;
                if(p==null){
                    p=filter.sharedMesh.vertices;t=filter.sharedMesh.triangles;
                    var m=filter.transform.localToWorldMatrix;
                    for(int k=0;k<p.Length;k++)p[k]=m.MultiplyPoint3x4(p[k]);
                }
                for(int k=0;k<t.Length;k+=3){
                    var a=p[t[k]];var e1=p[t[k+1]]-a;var e2=p[t[k+2]]-a;
                    var h=Vector3.Cross(ray.direction,e2);float det=Vector3.Dot(e1,h);
                    if(Mathf.Abs(det)<1e-10f)continue;
                    var q=ray.origin-a;float u=Vector3.Dot(q,h)/det;
                    // Include shared triangle edges even when roundoff puts
                    // a ray through a dial spoke just beyond barycentric zero.
                    const float eps=.00003f;
                    if(u< -eps||u>1+eps)continue;
                    var v=Vector3.Cross(q,e1);float w=Vector3.Dot(ray.direction,v)/det;
                    if(w< -eps||u+w>1+eps)continue;
                    float d=Vector3.Dot(e2,v)/det;
                    if(d>.02f&&d<first[i])first[i]=d;
                }
            }
        }
        for(int i=0;i<traces.Count;i++)
            if(Mathf.Abs(first[i]-target[i])>.001f)
                throw new Exception($"{type} sightline {i} expected {target[i]} first surface {first[i]} at {traces[i].GetPoint(first[i]).ToString("F5")}");
        Debug.Log($"RVTEST {type} {first.Length} unobstructed deck sightlines");
    }

    public static void GeometryFleet()
    {
        if(Environment.GetEnvironmentVariable("RV_EXPORT_EDITOR_MODELS")=="1"){ExportEditorModels();return;}
        if(Environment.GetEnvironmentVariable("RV_STUDY_777")=="1"){
            Study77w();
            Study772();
        }
        if(Environment.GetEnvironmentVariable("RV_STUDY_787")=="1")Study789();
        UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene);
        bool cockpit=Environment.GetEnvironmentVariable("RV_DECK_STUDY")=="1";
        if(cockpit)SetupScene().transform.position=Vector3.down*7.05f;
        int invalid=0,count=0;
        var models=Enum.GetValues(typeof(Airliner)).Cast<Airliner>();
        string focus=Environment.GetEnvironmentVariable("RV_DECK_FOCUS");
        if(!string.IsNullOrEmpty(focus))models=focus.Split(',').Select(id=>(Airliner)Enum.Parse(typeof(Airliner),id.Trim()));
        if(cockpit)models=models.OrderBy(m=>m==Airliner.B789?0:m==Airliner.B763?1:m==Airliner.B752?2:3);
        foreach(Airliner type in models){
            var parent=new GameObject("Geometry "+type);
            var jet=new Jet(parent.transform,type);
            try{
                jet.EnsureCabin();
                jet.Pose(0,0,0,0,0,0,1,0,JetModel.WingResponse.Parked(type),.02f);
                CheckColumnMotion(jet,type);
                int vertices=InspectGeometry(jet);
                if(vertices<=0)invalid++;
                if(type!=Airliner.Concorde&&(jet.DeckPaintCount<3||jet.DeckPaintCount>8)){
                    Debug.LogError($"RVTEST missing cockpit finish {type}");
                    invalid++;
                }
                Debug.Log($"RVTEST geometry {type} {vertices}, coats {jet.DeckPaintCount}, switches {jet.switches.Count}");
                if(cockpit){
                    try{FleetCockpit(jet,type);}
                    catch(Exception ex){invalid++;Debug.LogError("RVTEST cockpit failure "+type+" "+ex);}
                }
                CheckBoeingSightlines(jet,type);
                count++;
            }finally{
                jet.Release();UnityEngine.Object.DestroyImmediate(parent);
            }
            if(count%4==0){UnityEditor.EditorUtility.UnloadUnusedAssetsImmediate();GC.Collect();}
        }
        if(invalid>0)throw new Exception($"Failed geometry or cockpit checks: {invalid}");
        Debug.Log($"RVTEST finite geometry across {count} airframes");
        if(Environment.GetEnvironmentVariable("RV_STUDY_787")=="1"){
            Study788();
            Study78X();
        }
    }

    static void FleetCockpit(Jet jet,Airliner type)
    {
        jet.ConfigureView(true);
        jet.equivalentKnots=227;
        if(jet.b777){
            jet.supply777.Step(400,3,false,true,16000);
            jet.station777.Fuel=30150;
            jet.ShowHud789(Vector3.zero,new Jet.HudSample{Heading=244,SelHdg=244,SelSpeed=276,SelAlt=15997,Command=true},0);
        }
        if(jet.a333)jet.services333.Step(3,3,false,true,16000);
        if(jet.a333||jet.sevenFiftySeven||jet.b767||jet.b777||jet.dreamliner){
            jet.N1757[0]=.74f;jet.N1757[1]=.73f;
            jet.FuelFlow757[0]=1685;jet.FuelFlow757[1]=1640;
        }
        jet.PanelState(0,0,0,0,true,true,false,"NORMAL");
        if(jet.jumbo)jet.DrawJumbo(142,4876,.2f,1.5f,0,244,142,4876,244,true,.74f,120900);
        else jet.DrawInstruments(142,4876,.2f,1.5f,0,244,142,4876,244,true,.74f,120900);
        var eye=DeckStation.Eye(type,0);
        if(jet.dreamliner){
            jet.ShowHud789(eye,new Jet.HudSample{Velocity=new Vector3(2,-3.5f,142),GroundSpeed=276,Speed=227,
                Altitude=15997,Radio=14521,Heading=244,Pitch=1.5f,SelSpeed=276,SelAlt=15997,SelHdg=244,
                Command=true,Ambient=.83f},0,true);
        }
        if(jet.a388||jet.a333||jet.b777||jet.dreamliner)StudyControls(jet,type);
        if(JetModel.Is737(type))Check737Hands(jet,type,eye);
        if(jet.maxPanel)CheckMaxLevers(jet,type,eye);
        if(jet.concorde)CheckOlympus(jet);
        CheckPilotInput(jet,type,eye);
        CheckFlightGrips(jet,type);
        prefix=type+"-";
        jet.CheckExhaust(Shot);
        prefix="FlightDeck-";
        Shot(type.ToString(),eye,eye+new Vector3(.264f,-.338f,1),74);
    }

    static void StudyControls(Jet jet,Airliner type)
    {
        prefix=type+"-";
        jet.CheckConsole(type);
        if(jet.b777||jet.dreamliner)jet.CheckStand777(Shot);
        if(jet.dreamliner)jet.CheckCdu789(Shot);
        var grip=jet.switches.First(k=>k.action==Jet.Command.DragColumn);
        var power=jet.switches.Where(k=>k.action==Jet.Command.DragThrottle).ToArray();
        Vector3 centre=(power[0].Center+power[power.Length-1].Center)*.5f;
        if(!jet.b777)Shot("stick",grip.Center+new Vector3(.322f,.284f,-.279f),grip.Center,44);
        Shot("quadrant",centre+new Vector3(-.44f,.395f,-.424f),centre,45);
        int probes=0;
        var wings=JetModel.WingResponse.Parked(type);
        var handles=jet.switches.Where(k=>k.name=="Autothrust disconnect").ToArray();
        if(handles.Length!=2)throw new Exception("Expected paired lever disconnects");
        for(int side=0;side<2;side++){
            var origin=DeckStation.Eye(type,side);
            var stick=jet.switches.Where(k=>k.action==Jet.Command.Disconnect&&k.moving).ElementAt(side);
            jet.AirbusPilotSide=side;
            void Test(Jet.Switch sw,string phase){
                float limit=2.45f;
                var ray=new Ray(origin,sw.Center-origin);
                int pick=FlightDeckPointer.Pick(jet,ray,ref limit);
                if(pick<0||!jet.switches[pick].Equals(sw))
                    throw new Exception("Moving release occluded "+type+" "+side+" "+phase+" hit "+
                        (pick<0?"none":jet.switches[pick].name));
                jet.PushConsole(pick);
                jet.MoveConsole(-1,.3f);
                probes++;
            }
            foreach(float step in new[]{-1f,0,1f}){
                jet.leverThrust=(step+1)*.5f;
                jet.Pose(0,step,0,0,0,0,1,0,wings,.05f);
                Test(handles[side],"power "+step);
                Test(stick,"pitch "+step);
                jet.Pose(step,0,0,0,0,0,1,0,wings,.05f);
                Test(stick,"bank "+step);
            }
        }
        jet.leverThrust=0;
        jet.AirbusPilotSide=0;
        jet.Pose(0,0,0,0,0,0,1,0,wings,.05f);
        Debug.Log("RVTEST moving releases "+type+" "+probes+" picks");
        int key=jet.switches.FindIndex(k=>jet.a388?k.action==Jet.Command.Mode388&&k.channel==0:
            jet.a333?k.action==Jet.Command.Mode333&&k.channel==64:k.action==Jet.Command.AP);
        var target=jet.switches[key].Center;
        var look=target+new Vector3(-.165f,.116f,-.336f);
        Shot("panel",look,target,30);
        jet.PushConsole(key);
        Shot("stroke",look,target,30);
        jet.MoveConsole(-1,.5f);
        if(jet.a388){
            Vector3 lamps=jet.switches.First(k=>k.action==Jet.Command.Navigation).Center;
            var station=lamps+new Vector3(-.20f,-.534f,-.189f);
            Shot("lights",station,lamps,49);
            for(int k=0;k<7;k++)jet.systems388.Light[k]=true;
            jet.MoveConsole(-1,1);
            jet.Refresh388();
            jet.DrawInstruments(142,4876,.2f,1.5f,0,244,142,4876,244,true,.74f,120900);
            Shot("switches",station,lamps,49);
            for(int k=0;k<7;k++)jet.systems388.Light[k]=false;
            jet.MoveConsole(-1,1);
            void Tables(){
                jet.systems388.Select(6);jet.systems388.Select(7);
                jet.Pose(0,0,0,0,0,0,1,0,wings,1);
                jet.Refresh388();
                jet.DrawInstruments(142,4876,.2f,1.5f,0,244,142,4876,244,true,.74f,120900);
            }
            Tables();
            int count=0;
            for(int id=0;id<jet.switches.Count;id++){
                var sw=jet.switches[id];
                if(!sw.name.StartsWith("Keyboard "))continue;
                int side=sw.channel>=128?1:0;
                var origin=DeckStation.Eye(type,side);
                float reach=2.45f;
                if(!jet.Exposed388(sw)||FlightDeckPointer.Pick(jet,new Ray(origin,sw.Center-origin),ref reach)!=id)
                    throw new Exception("Unreachable sliding "+sw.name+" "+side);
                count++;
            }
            if(count!=80)throw new Exception("Incomplete sliding keyboards");
            Debug.Log("RVTEST both OIT trays, 80 selections");
            int index=jet.switches.FindIndex(k=>k.name=="Keyboard G");
            var typing=jet.switches[index].Center;
            jet.PushConsole(index);
            Shot("typing",typing+new Vector3(.051f,.381f,-.314f),typing,45);
            jet.MoveConsole(-1,1);
            Tables();
        }
    }

    static void CheckOlympus(Jet jet)
    {
        const Airliner type=Airliner.Concorde;
        prefix="Olympus-";
        var w=JetModel.WingResponse.Parked(type);
        float z=ConcordeSystems.Pilot,f=ConcordeSystems.Floor(z);
        Vector3 C(float x,float h,float dz)=>new Vector3(x,f+h,z+dz);
        void Pose(float thrust,int cut,int rht,float reverse,bool brake){
            jet.leverThrust=thrust;
            jet.jumboCutoff=cut;
            jet.SelectedReheatC=rht;
            jet.ReverseC=reverse;
            jet.ReversePowerC=reverse*.8f;
            jet.PanelState(1,0,0,0,true,true,brake,"RUN");
            jet.Pose(0,0,0,0,0,0,1,.6f,w,.02f);
        }
        void Frame(string name)=>Shot(name,C(-.055f,1.232f,-.229f),C(0,.613f,.087f),44);
        Pose(0,0,0,0,true);
        Frame("idle");
        Pose(.77f,4,5,0,false);
        Frame("climb");
        Shot("valves",C(-.058f,1.238f,-.178f),C(0,1.696f,-.035f),35);
        Shot("controls",DeckStation.Eye(type,0),C(-.048f,.634f,.091f),46);
        Pose(0,0,0,1,false);
        Frame("reverse");
        Pose(0,0,0,0,true);
        Jet.Switch[] Controls(Jet.Command start)=>jet.switches
            .Where(k=>(int)k.action>=(int)start&&(int)k.action<(int)start+4).ToArray();
        var hp=Controls(Jet.Command.JumboFuel1);
        var rh=Controls(Jet.Command.ReheatC1);
        if(hp.Length!=4||rh.Length!=4)throw new Exception("Olympus engine switch count");
        var openings=hp.Select(k=>k.Center.z).ToArray();
        var idle=rh.Select(k=>k.Center.z).ToArray();
        int hits=0;
        for(int n=0;n<16;n++){
            Pose(0,n,n,0,false);
            for(int i=0;i<4;i++){
                bool set=(n&(1<<i))!=0;
                if((openings[i]-hp[i].Center.z>.02f)!=set||(rh[i].Center.z-idle[i]>.02f)!=set)
                    throw new Exception("Olympus independent HP / RHT travel "+i+" mask "+n);
            }
        }
        for(int step=0;step<6;step++){
            Pose(step<3?.5f*step:0,step%2==0?5:10,step%2==0?10:5,step<3?0:(step-3)*.5f,step%2==0);
            for(int k=0;k<jet.switches.Count;k++){
                var key=jet.switches[k];
                if(key.action!=Jet.Command.ThrustRelease&&key.action!=Jet.Command.Brake&&key.action!=Jet.Command.OriginalReverse&&
                    key.action!=Jet.Command.ConcordeTest&&key.action!=Jet.Command.ConcordeTrim&&
                    !hp.Any(x=>x.action==key.action)&&!rh.Any(x=>x.action==key.action))continue;
                bool found=false;
                for(int side=0;side<2;side++){
                    var from=DeckStation.Eye(type,side);
                    float limit=2.45f;
                    if(FlightDeckPointer.Pick(jet,new Ray(from,key.Center-from),ref limit)==k)found=true;
                }
                if(!found)throw new Exception("Olympus unreachable "+key.action+" #"+key.channel+" step "+step);
                hits++;
            }
        }
        var keys=jet.switches.Where(k=>k.action==Jet.Command.ConcordeAfcs).OrderBy(k=>k.channel).ToArray();
        if(keys.Length!=19||keys.Select(k=>k.channel).Distinct().Count()!=19)throw new Exception("AFCS control inventory");
        Pose(.41f,0,0,0,false);
        var rest=keys.Select(k=>k.Center).ToArray();
        Vector3 ap=C(0,1.236f,.842f);
        Shot("afcs-off",C(.007f,1.266f,-.084f),ap,43);
        jet.jumboFuelKg=42512;
        var computer=jet.AfcsC=new ConcordeAfcs();
        var frame=new ConcordeAfcs.Input{Mach=.77f,Powered=true,Height=3048,Heading=259,Clearance=3000};
        void Select(ConcordeMode mode)=>computer.Configure(mode,frame,295,.41f,1);
        Select(ConcordeMode.Autopilot1);
        Select(ConcordeMode.Autothrottle1);
        Select(ConcordeMode.Autothrottle2);
        Select(ConcordeMode.IasHold);
        Select(ConcordeMode.HeadingSelect);
        Select(ConcordeMode.AltitudeHold);
        Pose(.41f,0,0,0,false);
        jet.DrawInstruments(150,3048,.2f,1.5f,0,259,295/1.943844f,3048,259,true,.55f,120900);
        float[] rpm={.37f,.43f,.71f,.89f};
        for(int i=0;i<4;i++){
            jet.jumboN1[i]=rpm[i];
            jet.jumboFlow[i]=1000*(i+1)*3.75f;
        }
        jet.DrawInstruments(150,3048,.2f,1.5f,0,259,295/1.943844f,3048,259,true,.55f,120900);
        var counters=jet.root.GetComponentsInChildren<MeshFilter>(true)
            .Single(t=>t.name=="Olympus sixteen drum counters").sharedMesh;
        if(counters.vertexCount!=320||!counters.uv.Any(uv=>uv.x>0))throw new Exception("Olympus engine counters");
        if(Jet.PointerAngleC(0,100)!=-90||Jet.PointerAngleC(2,15)!=0||Jet.PointerAngleC(4,0)!=120)
            throw new Exception("Olympus dial axes");
        Shot("engines",C(-.01f,1.063f,.235f),C(0,.721f,.88f),49);
        Shot("core",C(-.118f,.889f,.54f),C(-.105f,.841f,.879f),43);
        Debug.Log("RVTEST Olympus instruments 20 pointers and 16 live drums");
        Shot("afcs",C(.007f,1.266f,-.084f),ap,43);
        Shot("latch",C(-.22f,1.192f,.441f),C(-.283f,1.228f,.824f),48);
        for(int i=0;i<4;i++){
            bool moved=(keys[i].Center-rest[i]).magnitude>.025f;
            if(moved!=(i!=3))throw new Exception("Concorde AP/AT piano key "+i);
        }
        Select(ConcordeMode.Autopilot2);
        Pose(.41f,0,0,0,false);
        if((keys[2].Center-rest[2]).magnitude>.001f||(keys[3].Center-rest[3]).magnitude<.025f)
            throw new Exception("AP transfer");
        for(int i=4;i<19;i++){
            jet.PressAfcsC(i,1);
            Pose(.41f,0,0,0,false);
            if(i>=14&&i<=17){
                if(Quaternion.Angle(keys[i].moving.localRotation,Quaternion.identity)<15)throw new Exception("Selector rotation "+i);
            }else if(keys[i].Center.z-rest[i].z<.005f)throw new Exception("Key press "+i);
        }
        computer.LoseAuthority();
        jet.AfcsC=null;
        Debug.Log("RVTEST AFCS 4 channel keys, 11 button strokes, 4 dial turns and channel transfer");
        var gear=jet.switches.Single(k=>k.action==Jet.Command.Gear);
        var up=Vector3.zero;
        var down=Vector3.zero;
        for(int i=0;i<3;i++){
            jet.GearNeutralC=i==1;
            jet.GearUpC=i==0;
            jet.Pose(0,0,0,0,0,0,.5f*i,.25f,w,.02f);
            if(i==0)up=gear.Center;
            if(i==2)down=gear.Center;
            if(i==1&&up.y-gear.Center.y<.032f)throw new Exception("Concorde gear neutral travel");
            float reach=2.45f;
            var ray=new Ray(DeckStation.Eye(type,1),gear.Center-DeckStation.Eye(type,1));
            int index=FlightDeckPointer.Pick(jet,ray,ref reach);
            if(index<0||jet.switches[index].action!=Jet.Command.Gear)
                throw new Exception("Concorde gear selection "+i);
            Shot(i==0?"gear-up":i==1?"gear-travel":"gear-down",C(.393f,.807f,.354f),C(.316f,.734f,.858f),45);
        }
        if(up.y-down.y<.085f)throw new Exception("Concorde gear selector travel");
        Debug.Log("RVTEST gear selector up, neutral and down picks");
        var lamps=jet.root.GetComponentsInChildren<Light>(true)
            .Where(l=>l.name=="Landing beam").OrderBy(l=>l.transform.position.x).ToArray();
        if(lamps.Length!=2)throw new Exception("Olympus wing lamp count");
        int cases=0;
        void CheckLights(int expected){
            int mask=0;
            jet.SubmitCloudLights((anchor,slot,position,direction,color,strength,range,angle)=>{
                if(slot<0||slot>1)return false;
                if(lamps[slot].transform!=anchor||anchor.TransformDirection(direction)!=lamps[slot].transform.forward||
                    strength<=0||range<=0||angle<=0)throw new Exception("Olympus cloud projector pose "+slot);
                mask|=1<<slot;
                return true;
            });
            if(mask!=expected)throw new Exception("Olympus light mask "+mask+" expected "+expected);
            cases++;
        }
        jet.LandingCircuitC=3;
        jet.LandingExtendC=0;
        jet.DriveLandingC(true,2);
        CheckLights(0);
        var off=lamps[0].transform.position;
        jet.LandingExtendC=1;
        jet.DriveLandingC(true,.4f);
        CheckLights(0);
        jet.DriveLandingC(true,2);
        CheckLights(1);
        if((off-lamps[0].transform.position).magnitude<.09f)throw new Exception("Lamp remained fixed");
        var beam=jet.root.InverseTransformPoint(lamps[0].transform.position);
        Shot("landing",beam+new Vector3(-.82f,-.46f,1.12f),beam,26);
        for(int extend=0;extend<4;extend++)
        for(int lit=0;lit<4;lit++){
            jet.LandingCircuitC=lit;
            jet.LandingExtendC=extend;
            jet.SetLights(lit!=0,false,false,false,1);
            CheckLights(extend&lit);
        }
        jet.DriveLandingC(true,2);
        jet.Pose(0,0,0,0,0,0,1,.23f,w,.02f);
        Shot("lamps",C(-.03f,1.035f,-.175f),C(0,1.692f,.276f),46);
        jet.LandingExtendC=0;
        jet.DriveLandingC(true,.04f);
        CheckLights(0);
        jet.LandingCircuitC=jet.LandingExtendC=-1;
        jet.SetLights(false,false,false,false,1);
        Debug.Log("RVTEST Concorde wing lights "+cases+" masks and motion with simulated cloud submission");
        Debug.Log("RVTEST Olympus 16 individual masks and "+hits+" actuator selections");
        Pose(0,0,0,0,false);
    }

    static void Check737Hands(Jet jet,Airliner type,Vector3 eye)
    {
        var w=JetModel.WingResponse.Parked(type);
        var a=jet.switches;
        var column=new Vector3(-.52f,.195f,17.79f);
        var close=new Vector3(-.522f,.282f,17.35f);
        var stand=new Vector3(-.028f,.79f,17.36f);
        var gates=new Vector3(0,.195f,17.623f);
        int successful=0,attempts=0;
        void Move(int flap,int brake,int gear,float roll=0,float pitch=0){
            jet.brakeRequest737=brake;jet.FlapSelector=flap;jet.GearSelection=gear;
            jet.Pose(roll,pitch,0,0,0,0,1,0,w,.02f);
        }
        void Pick(Jet.Command action,int channel,int slot)
        {
            int i=a.FindIndex(k=>k.action==action&&k.channel==channel);
            if(i<0||!a[i].moving)throw new Exception(type+" missing 737 "+action);
            bool reached=false;
            for(int seat=0;seat<2;seat++){
                if((action==Jet.Command.YokeTrim||action==Jet.Command.YokeRelease)&&channel!=seat)continue;
                float range=2.45f;
                var from=DeckStation.Eye(type,seat);
                var ray=new Ray(from,a[i].Center-from);
                if(jet.PickDeckDoor(ray,range,out var distance))range=distance;
                int hit=FlightDeckPointer.Pick(jet,ray,ref range);
                attempts++;
                if(hit==i){reached=true;successful++;}
                else Debug.Log("RV737BLOCK "+type+" "+action+" "+channel+" "+slot+" seat "+seat+" by "+(hit<0?"none":a[hit].name));
            }
            if(!reached)throw new Exception(type+" 737 "+action+" "+channel+" "+slot+" unreachable");
        }
        jet.leverThrust=0;
        Move(0,0,1);
        if(jet.maxPanel){
            jet.MaxRadioFeet=7000;jet.MaxCas=247;jet.MaxMach=.47f;
            jet.maxModes.Knots=251;jet.maxModes.Heading=246;jet.maxModes.Altitude=16000;
            jet.DrawInstruments(142,4876,.2f,1.5f,0,244,142,4876,244,true,.74f,120900);
        }
        prefix="Yoke-";Shot(type.ToString(),close,column,42);
        prefix="Gate-clean-";Shot(type.ToString(),stand,gates,47);
        var rocker=jet.root.GetComponentsInChildren<Transform>(true).Single(t=>t.name=="737 coupled thumb switches 0");
        var disc=jet.root.GetComponentsInChildren<Transform>(true).Single(t=>t.name=="737 disconnect 0");
        var rest=disc.localPosition;
        jet.Thumb737(0,1);jet.Thumb737(0,0);Move(0,0,1);
        if(Quaternion.Angle(rocker.localRotation,Quaternion.identity)<20||
           Vector3.Distance(rest,disc.localPosition)<.004f)throw new Exception("737 thumb travel "+type);
        prefix="Yoke-thumb-";
        Shot(type.ToString(),new Vector3(-.59f,.365f,17.54f),new Vector3(-.67f,.282f,17.79f),37);
        Move(5,1,0,.41f,.24f);
        prefix="Yoke-bank-";Shot(type.ToString(),eye,column,45);
        Move(8,3,1);
        prefix="Gate-landing-";Shot(type.ToString(),stand,gates,47);
        for(int n=0;n<=8;n++){
            jet.leverThrust=(n%3)*.5f;
            Move(n,n%4,n%2,Mathf.Lerp(-.9f,.9f,n/8f),Mathf.Cos(n*.83f)*.95f);
            Pick(Jet.Command.FlapUp,0,n);
            Pick(Jet.Command.FlapDown,0,n);
            Pick(Jet.Command.Spoilers,0,n);
            Pick(Jet.Command.Gear,0,n);
            for(int station=0;station<2;station++){
                Pick(Jet.Command.YokeTrim,station,n);
                Pick(Jet.Command.YokeRelease,station,n);
            }
        }
        if(successful!=attempts)throw new Exception(type+" incomplete 737 grip coverage");
        Debug.Log($"RVTEST 737 quadrant {type} {successful}/{attempts} rays including trim and disconnect");
        Move(0,0,1);
        jet.GearSelection=jet.brakeRequest737=jet.FlapSelector=-1;
        jet.leverThrust=0;
    }

    static void CheckMaxLevers(Jet jet,Airliner type,Vector3 eye)
    {
        prefix=type==Airliner.Max9?"MAX-":"Max8-";
        var wings=JetModel.WingResponse.Parked(type);
        var console=new Vector3(0,.177f,17.598f);
        var close=new Vector3(-.028f,.79f,17.36f);
        var casing=new Vector3(-5.03f,-1.68f,3.04f+(type==Airliner.Max8?1.54f:0));
        var fuel=jet.switches.Where(x=>x.action==Jet.Command.MaxFuel).ToArray();
        int hits=0;
        if(fuel.Length!=2)throw new Exception("MAX start levers");
        void Set(float power,float reverse,int cuts,bool brake,float roll=0,float pitch=0)
        {
            jet.leverThrust=power;
            jet.MaxEngines(cuts,(cuts&1)==0?.6f:0,(cuts&2)==0?.6f:0,reverse,.8f*reverse);
            jet.PanelState(1,0,0,0,cuts!=3,true,brake,cuts==1?"ENG SHUTDOWN":"RUN");
            jet.Pose(roll,pitch,0,0,0,0,1,.6f,wings,.02f);
            jet.DrawInstruments(0,83,0,0,0,244,0,0,0,false,.6f,120900);
        }
        var trim=jet.root.GetComponentsInChildren<Transform>(true)
            .Single(t=>t.name=="MAX stabilizer wheels");
        var pointers=jet.root.GetComponentsInChildren<Transform>(true)
            .Single(t=>t.name=="MAX matched trim pointers");
        jet.maxTrim=0;
        Set(0,0,3,true);
        var startRotation=trim.localRotation;
        var startIndex=pointers.localRotation;
        jet.maxTrim=.05f;
        Set(0,0,3,true);
        if(Quaternion.Angle(startRotation,trim.localRotation)<105||Quaternion.Angle(startIndex,pointers.localRotation)<1.9f)
            throw new Exception(type+" pitch trim linkage");
        jet.maxTrim=0;
        Set(0,0,3,true);
        var baseFuel=fuel.Select(x=>x.Center).ToArray();
        Shot("idle",close,console,47);
        Shot("stowed",casing+new Vector3(-5.3f,.114f,-1.46f),casing,35);
        jet.maxTrim=-.19f;
        Set(.65f,0,0,false,.48f,.5f);
        Shot("levers",close,console,47);
        Shot("captain",eye,new Vector3(-.14f,.2f,17.748f),63);
        Shot("controls",eye,new Vector3(-.51f,.235f,17.83f),56);
        jet.maxTrim=0;
        Set(0,0,1,true);
        Shot("fuel",new Vector3(-.106f,.527f,17.255f),new Vector3(0,.168f,17.492f),34);
        Set(0,1,0,false);
        Shot("reverse",close,console,47);
        Shot("nacelle",casing+new Vector3(-5.3f,.114f,-1.46f),casing,35);
        for(int cut=0;cut<4;cut++){
            Set(0,0,cut,true);
            for(int i=0;i<2;i++){
                float dz=fuel[i].Center.z-baseFuel[i].z;
                if((cut&(1<<i))==0?dz<.03f:Mathf.Abs(dz)>.001f)throw new Exception("MAX lever state "+cut);
            }
        }
        foreach(float reverse in new[]{0f,.45f,1f,0f}){
            Set(0,reverse,0,false);
            for(int i=0;i<jet.switches.Count;i++){
                var key=jet.switches[i];
                if(key.action!=Jet.Command.MaxFuel&&key.action!=Jet.Command.OriginalReverse&&key.action!=Jet.Command.Brake)continue;
                bool ok=false;
                for(int n=0;n<2;n++){
                    var from=DeckStation.Eye(type,n);
                    float limit=2.45f;
                    if(FlightDeckPointer.Pick(jet,new Ray(from,key.Center-from),ref limit)==i)ok=true;
                }
                if(!ok)throw new Exception(type+" "+key.name+" blocked at "+reverse);
                hits++;
            }
        }
        Debug.Log($"RVTEST {type} independent start levers, parking brake and reverse lift {hits} selections");
        Set(0,0,0,false);
        if(jet.maxModes==null)throw new Exception("Missing MAX mode controls");
        var m=jet.maxModes;
        var panel=new Vector3(0,.463f,17.95f);
        void Panel(bool active){
            m.Arm=active;m.Right=active;m.Block=!active;m.FdLeft=m.FdRight=active;
            m.Altitude=17000;m.Heading=257;m.Knots=265;m.Vertical=900;m.VerticalMode=active;
            jet.MaxRadioFeet=active?7200:0;jet.MaxCas=active?247:0;jet.MaxMach=active?.47f:0;
            jet.MaxPitchCue=4;jet.MaxBankCue=7;jet.MaxGuided=active;
            Set(active?.7f:0,0,active?0:3,!active);
            jet.DrawInstruments(active?142:0,active?4876:83,active?3.4f:0,1.5f,0,244,142,4876,244,active,active?.74f:0,120900);
        }
        Panel(false);
        var keys=jet.switches.Where(k=>k.action==Jet.Command.MaxMode).OrderBy(k=>k.channel).ToArray();
        if(keys.Length!=(int)MaxKey.Count||keys.Any(k=>!k.moving))throw new Exception(type+" MAX hardware count");
        var atlas=jet.root.GetComponentsInChildren<MeshFilter>(true).Single(t=>t.sharedMesh&&t.sharedMesh.name=="Display atlas");
        var lampRest=atlas.sharedMesh.vertices;
        Shot("mcp-off",new Vector3(0,.474f,17.18f),panel,35);
        var oldRot=keys.Select(k=>k.moving.localRotation).ToArray();
        var oldPos=keys.Select(k=>k.moving.localPosition).ToArray();
        for(int i=0;i<keys.Length;i++)jet.TapMax((MaxKey)i,1);
        Panel(true);
        for(int i=0;i<keys.Length;i++){
            var obj=keys[i].moving;
            if(keys[i].channel!=i||Quaternion.Angle(obj.localRotation,oldRot[i])<4&&
                Vector3.Distance(obj.localPosition,oldPos[i])<.0029f)
                throw new Exception(type+" MAX movement "+(MaxKey)i);
        }
        var lampIn=atlas.sharedMesh.vertices;
        if(lampRest.Where((v,n)=>Mathf.Abs(lampIn[n].z-v.z-.0039f)<.00002f).Count()!=24)
            throw new Exception(type+" MAX mode lights separated from caps");
        Shot("mcp",new Vector3(0,.474f,17.18f),panel,35);
        Shot("efis",new Vector3(-.509f,.46f,17.39f),new Vector3(-.495f,.442f,17.96f),26);
        Shot("pfd",new Vector3(-.535f,.394f,17.54f),new Vector3(-.54f,.297f,18.04f),62);
        int disconnects=0;
        foreach(float power in new[]{0f,.5f,1f}){
            Set(power,0,0,false);
            for(int i=0;i<jet.switches.Count;i++){
                var key=jet.switches[i];
                if(key.action!=Jet.Command.ThrustRelease)continue;
                bool ok=false;
                for(int seat=0;seat<2;seat++){
                    var from=DeckStation.Eye(type,seat);float limit=2.45f;
                    if(FlightDeckPointer.Pick(jet,new Ray(from,key.Center-from),ref limit)==i)ok=true;
                }
                if(!ok)throw new Exception(type+" disconnect blocked "+power);
                disconnects++;
            }
        }
        if(disconnects!=6)throw new Exception(type+" autothrottle buttons");
        Debug.Log($"RVTEST {type} MCP/EFIS {keys.Length} movements and {disconnects} moving A/T selections");
        for(int i=(int)MaxKey.MinL;i<keys.Length;i++)jet.TapMax((MaxKey)i,-1);
        Panel(true);
        jet.PanelState(0,0,0,0,true,true,false,"RUN");
        jet.MaxEngines(0,.74f,.73f,0,0);
        jet.DrawInstruments(142,4876,.2f,1.5f,0,244,142,4876,244,true,.74f,120900);
    }

    // Exercise both physical travel and the moving hit boxes. Apply the same
    // gestures used by the cabin pointer instead of directly setting angles.
    static void CheckFlightGrips(Jet jet,Airliner type)
    {
        var wings=JetModel.WingResponse.Parked(type);
        bool bus=JetModel.IsAirbus(type);
        int count=0,probes=0;
        var levers=jet.switches.Where(k=>k.action==Jet.Command.DragThrottle).ToArray();
        bool quad=jet.a388||jet.jumbo||jet.concorde;
        if(levers.Length!=(quad?4:2))throw new Exception("Throttle count "+type);
        var drag=new AircraftInput.Drag();
        void Move(float pitch,float roll,float throttle){
            jet.leverThrust=throttle;
            jet.Pose(roll,pitch,0,0,0,0,1,0,wings,.02f);
        }
        int CheckAim(Jet.Switch grip,int seat)
        {
            Vector3 from=DeckStation.Eye(type,seat);
            float reach=2.45f;
            var ray=new Ray(from,(grip.Center-from).normalized);
            if(jet.PickDeckDoor(ray,reach,out float leaf))reach=leaf;
            int hit=FlightDeckPointer.Pick(jet,ray,ref reach);
            probes++;
            return hit;
        }
        for(int seat=0;seat<2;seat++){
            jet.AirbusPilotSide=seat;
            Move(0,0,0);
            var handles=jet.switches.Where(k=>k.action==Jet.Command.DragColumn&&k.channel==seat).ToArray();
            if(handles.Length!=(bus?1:3))throw new Exception("Grip count "+type);
            if(!bus){
                var hub=handles.Single(h=>h.half.x>.10f);
                int id=CheckAim(hub,seat);
                if(id<0||jet.switches[id].action!=Jet.Command.DragColumn||jet.switches[id].channel!=seat)
                    throw new Exception("Unreachable yoke hub "+type+" "+seat);
            }
            var rest=handles[0].Center;
            var other=jet.switches.First(k=>k.action==Jet.Command.DragColumn&&k.channel!=seat);
            var far=other.Center;
            drag.Begin(AircraftInput.Grip.Column,seat,3,600,400,1000,0);
            foreach(float value in new[]{-1f,0,1f}){
                drag.Sample(seat,3,600,400+value*160);
                Move(drag.Pitch,drag.Roll,0);
                if(value!=0&&(rest.z-handles[0].Center.z)*value<.019f)
                    throw new Exception(type+" reversed or frozen column "+seat);
                if(bus&&(other.Center-far).sqrMagnitude>1e-7f)
                    throw new Exception(type+" inactive sidestick moved "+seat);
                if(!handles.Any(g=>{int hit=CheckAim(g,seat);return hit>=0&&jet.switches[hit].action==Jet.Command.DragColumn&&jet.switches[hit].channel==seat;}))
                    throw new Exception(type+" inaccessible column "+seat+" pitch "+value);
            }
            drag.Sample(seat,3,760,400);
            Move(drag.Pitch,drag.Roll,0);
            if(bus?handles[0].Center.x-rest.x<.02f:Vector3.Dot(handles[0].moving.localRotation*Vector3.up,Vector3.right)<.8f)
                throw new Exception(type+" incorrect right roll "+seat);
            drag.Cancel();Move(0,0,0);
            if((handles[0].Center-rest).sqrMagnitude>1e-7f)throw new Exception(type+" column reset "+seat);
            var start=levers.Select(k=>k.Center).ToArray();
            drag.Begin(AircraftInput.Grip.Throttle,seat,3,700,400,1000,0);
            foreach(float value in new[]{0f,.5f,1f}){
                drag.Sample(seat,3,700,400-value*240);
                Move(0,0,drag.Lever);
                bool reachable=false;
                for(int i=0;i<levers.Length;i++){
                    if(value>0&&levers[i].Center.z-start[i].z<.037f*value)
                        throw new Exception(type+" reversed or frozen lever "+i);
                    int hit=CheckAim(levers[i],seat);
                    if(hit>=0&&jet.switches[hit].action==Jet.Command.DragThrottle)reachable=true;
                }
                if(!reachable)throw new Exception(type+" inaccessible thrust group "+seat+" travel "+value);
            }
            drag.Cancel();
            count+=handles.Length;
        }
        jet.AirbusPilotSide=0;
        Move(0,0,0);
        Debug.Log($"RVTEST flight grips {type} {count} steering grips / {levers.Length} power levers / {probes} rays");
    }

    static void CheckPilotInput(Jet jet,Airliner type,Vector3 eye)
    {
        jet.CabinGlass(true);
        if(jet.HasVisibleWindows)throw new Exception("Windscreen still renders from pilot seat "+type);
        jet.CabinGlass(false);
        if(!jet.HasDeckGlass||!jet.HasVisibleWindows)throw new Exception("Missing transparent cockpit material "+type);
        // Try the same switch from both seats. A physical lever can hide an
        // opposite-side key, even though it is reachable from its own seat.
        int reachable=0,visible=0;
        var stations=new Vector3[jet.concorde?3:2];
        for(int k=0;k<stations.Length;k++){
            stations[k]=DeckStation.Eye(type,k);
            if(!FlightDeckPointer.OnDeck(jet,stations[k]))throw new Exception("Seat behind bulkhead "+type+" "+k);
        }
        int firstCount=0;
        foreach(var viewport in new[]{new Rect(0,0,1920,1080),new Rect(0,0,1280,960),new Rect(0,0,3440,1440)}){
            float fov=viewport.width==1920?DeckStation.Field(type,0):viewport.width==1280?36:94;
            cam.aspect=viewport.width/viewport.height;
            cam.fieldOfView=fov;
            visible=reachable=0;
            for(int i=0;i<jet.switches.Count;i++){
                var control=jet.switches[i];
                Vector3 pos=control.Center;
                if(jet.a388&&!jet.Exposed388(control))continue;
                bool near=false,matched=false;
                foreach(var seat in stations){
                    if((pos-seat).sqrMagnitude>2.45f*2.45f||(pos-seat).sqrMagnitude<.0004f)continue;
                    near=true;
                    var orientation=Quaternion.LookRotation(pos-seat)*Quaternion.Euler(fov*.16f,-fov*.26f,0);
                    cam.transform.SetPositionAndRotation(seat,orientation);
                    var uv=cam.WorldToViewportPoint(pos);
                    var pixel=new Vector2(uv.x*viewport.width,(1-uv.y)*viewport.height);
                    float focal=.5f*viewport.height/Mathf.Tan(.5f*fov*Mathf.Deg2Rad);
                    if(!FlightDeckPointer.Project(seat,Quaternion.Inverse(orientation),focal,viewport.center,pos,out var hint)
                        ||(hint-pixel).sqrMagnitude>.04f)throw new Exception("Control marker projection "+type);
                    var ray=FlightDeckPointer.LocalRay(seat,orientation,fov,viewport,pixel);
                    if(!viewport.Contains(pixel)||Vector3.Cross(ray.direction,pos-seat).magnitude>.0003f||Vector3.Dot(ray.direction,pos-seat)<0)
                        throw new Exception("Input projection "+type+" "+control.name);
                    float max=2.45f;
                    if(jet.PickDeckDoor(ray,max,out float leaf))max=leaf;
                    int pick=FlightDeckPointer.Pick(jet,ray,ref max);
                    if(pick!=i)continue;
                    float wall=max*.5f;
                    if(FlightDeckPointer.Pick(jet,ray,ref wall)==i)
                        throw new Exception("Selection behind wall "+type+" "+control.name);
                    var press=new AircraftInput.Press();
                    press.Begin(0,pick,4,pixel.x,pixel.y);
                    if(!press.End(0,pick,4,pixel.x,pixel.y))throw new Exception("Lost press");
                    matched=true;
                    break;
                }
                if(!near)continue;
                visible++;
                if(matched)reachable++;
                else if(viewport.width==1920)Debug.Log($"RVMISS {type} #{i} {control.name} {pos.ToString("F3")}");
            }
            if(viewport.width==1920)firstCount=reachable;
            if(firstCount!=reachable||reachable==0)throw new Exception("Inconsistent screen mapping "+type);
        }
        cam.ResetAspect();
        if(reachable!=visible)throw new Exception("Unreachable control centre "+type);
        if(jet.a333){
            int selected=0;
            var origin=new Vector3[2];
            foreach(float amount in new[]{0f,.3f,1f,0f}){
                jet.Reverse333=amount;
                jet.Pose(0,0,0,0,0,0,1,0,JetModel.WingResponse.Parked(type),.02f);
                int side=0;
                for(int i=0;i<jet.switches.Count;i++){
                    var sw=jet.switches[i];
                    if(sw.action!=Jet.Command.OriginalReverse)continue;
                    var point=sw.Center;
                    var from=stations[side];
                    float limit=2.45f;
                    if(FlightDeckPointer.Pick(jet,new Ray(from,(point-from).normalized),ref limit)!=i)
                        throw new Exception("A330 lever hidden "+side+" "+amount);
                    if(selected<2)origin[side]=point;
                    else if(amount==0?(origin[side]-point).magnitude>.001f:(origin[side]-point).magnitude<.018f)
                        throw new Exception("A330 reverse motion "+amount);
                    side++;selected++;
                }
                if(side!=2)throw new Exception("A330 reverse lever count");
                if(amount==1){
                    prefix="Pilot-";
                    Shot("A333-reverse",new Vector3(-.445f,.85f,27.63f),new Vector3(0,.409f,28.043f),52);
                }
            }
            Debug.Log($"RVTEST A330 paired reverse levers {selected} picks at idle, lift, reverse and stowed");
        }
        Debug.Log($"RVTEST cockpit ray {type} {reachable}/{visible} selectable at 3 screen ratios + glazing");
        if(type==Airliner.Concorde||type==Airliner.Max9||type==Airliner.A388||type==Airliner.B789){
            prefix="Glass-";
            Shot(type.ToString(),eye+new Vector3(-3,.86f,4.58f),eye,39);
            prefix="Pilot-";
            Shot(type.ToString(),eye,eye+Quaternion.Euler(DeckStation.Pitch(type,0),DeckStation.Heading(type,0),0)*Vector3.forward,DeckStation.Field(type,0));
        }
    }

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
        if(InspectGeometry(jet)<=0)throw new Exception("A380 invalid geometry");
        Debug.Log("RVTEST A380 finite geometry");
        int verts=cabins.GetComponentsInChildren<MeshFilter>().Sum(x=>x.sharedMesh.vertexCount);
        if(A388Seats.Seat(258).Label!="42K"||A388Seats.Seat(259).Label!="50A"||
           A388Seats.Seat(470).Label!="83K"||jet.JumboBinCount<90)
            throw new Exception("A380 38A cabin and stowage inventory");
        Debug.Log($"RVTEST A380 cabin 257 main and 212 upper seats, {jet.JumboBinCount} bins, {verts} vertices");
        int Visible()=>cabins.GetComponentsInChildren<MeshFilter>().Sum(x=>x.sharedMesh.vertexCount);
        jet.View388(XForStudio388(.03f,1.19f,4.49f),false);
        int pilot=Visible();
        jet.View388(XForStudio388(1.32f,.04f,34),false);
        int main=Visible();
        jet.View388(XForStudio388(1.32f,2.69f,34),false);
        int upper=Visible();
        jet.View388(XForStudio388(1.32f,1.29f,10.46f),false);
        int stair=Visible();
        if(pilot>=verts*.33f||main>=verts*.78f||upper>=verts*.78f||stair<main||stair<upper)
            throw new Exception($"A380 culling {pilot}, {main}, {upper}, {stair}");
        Debug.Log($"RVTEST A380 cabin vertices flight deck {pilot}, main {main}, upper {upper}, stair {stair}");
        jet.ConfigureView(false);
        Shot("stairs",XForStudio388(0,.069f,7.48f),XForStudio388(0,1.64f,10.72f),78);
        jet.ToggleReading388(4);
        var suite=A388Seats.Seat(4);
        var suiteEye=new Vector3(suite.X,suite.Y+1.155f,suite.Z-.016f);
        Shot("suite",suiteEye,suiteEye+new Vector3(-.331f,-.276f,.638f),79);
        Shot("first",XForStudio388(-1.326f,-.124f,14.44f),XForStudio388(-1.65f,-.648f,12.44f),74);
        Shot("main-study",new Vector3(-1.35f,.226f,Airbus380.Z(43.5f)),new Vector3(-1.35f,.45f,Airbus380.Z(38.2f)),63);
        Shot("upper-study",new Vector3(1.303f,Airbus380.UpperFloor+1.71f,Airbus380.Z(47.2f)),
            new Vector3(1.301f,Airbus380.UpperFloor+1.38f,Airbus380.Z(44.1f)),61);
        jet.ToggleReading388(4);
        int viewer=Enumerable.Range(2,A388Seats.Capacity-2).Single(i=>A388Seats.Seat(i).Label=="29B");
        var place=A388Seats.Seat(viewer);
        var eye388=new Vector3(place.X,place.Y+1.136f,place.Z+.027f);
        jet.CyclePassengerDisplay(viewer);
        jet.RefreshPassengerDisplay(viewer,247,10580,179,1);
        Shot("seatback",eye388,Jet.TrayPivot388(viewer)+Vector3.up*.267f,77);
        jet.ToggleTray(viewer);jet.StepTrays(1);
        Shot("table",eye388,Jet.TrayPivot388(viewer)+Vector3.up*.207f,82);
        jet.ToggleTray(viewer);jet.StepTrays(1);
        jet.ClearPassengerDisplay();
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
        for(int i=0;i<Airbus380.ExitCount;i++)jet.entryTravel388[i]=0;
        for(int j=0;j<4;j++){jet.jumboN1[j]=.764f+.001f*j;jet.jumboFlow[j]=6380+7*j;}
        jet.jumboFuelKg=113823;jet.equivalentKnots=151;jet.Mach388=.249f;
        jet.systems388.Step(3,15,false,1436,true);
        jet.systems388.Page=8;
        jet.systems388.Route[0]="MT380";jet.systems388.Route[1]="KSCX";jet.systems388.Route[2]="ISLD";
        jet.systems388.Pilot[1].Page=2;
        jet.systems388.Pilot[1].Mode=0;
        jet.systems388.Light[0]=jet.systems388.Light[1]=jet.systems388.Light[3]=true;
        jet.jumboLever=2;
        jet.PanelState(1,.6f,0,0,true,true,false,"NORMAL");
        jet.Pose(.02f,0,0,.6f,0,0,1,.76f,wings,.01f);
        jet.DrawInstruments(82,1436,5,.9f,-2,213,95,2350,218,true,.76f,121600);
        var deck=cabins.Find("A380 flight deck");
        var displays=deck.Find("Flight displays").GetComponent<MeshFilter>();
        var door=cabins.Find("Flight deck door");
        if(displays.sharedMesh.vertexCount!=jet.SurfaceCount388*4||jet.passage.Travel!=0||!door)
            throw new Exception("A380 flight deck displays and closed door");
        jet.passage.Toggle();
        for(int i=0;i<90;i++)jet.passage.Step(.02f,false,0,0);
        jet.PoseDeckDoor();
        if(jet.passage.Travel<.97f)throw new Exception("A380 flight deck door opening");
        jet.passage.Toggle();
        for(int i=0;i<90;i++)jet.passage.Step(.02f,false,0,0);
        jet.PoseDeckDoor();
        if(jet.passage.Travel>.01f)throw new Exception("A380 flight deck door relatch");
        Shot("flight-deck-study",XForStudio388(0,1.167f,5.587f),XForStudio388(0,.679f,3.5f),57);
        Shot("captain",XForStudio388(-.824f,1.15f,4.58f),XForStudio388(-.564f,.77f,3.452f),69);
        Shot("ecam",XForStudio388(0,.807f,4.56f),XForStudio388(0,.519f,3.51f),54);
        Shot("pedestal",XForStudio388(0,1.366f,4.794f),XForStudio388(0,.147f,4.415f),70);
        Shot("overhead",XForStudio388(0,.585f,4.563f),XForStudio388(0,1.762f,4.463f),77);
        Shot("console",XForStudio388(-.29f,.621f,4.532f),XForStudio388(-.227f,.22f,4.00f),49);
        Debug.Log($"RVTEST A380 flight deck {jet.switches.Count} inputs, {jet.SurfaceCount388} atlas surfaces");

        TestKeys388(jet,false);
        jet.systems388.Select(6);jet.systems388.Select(7);
        for(int n=0;n<55;n++)jet.Pose(0,0,0,.6f,0,0,1,.76f,wings,.02f);
        Shot("keyboard",XForStudio388(-.765f,1.106f,4.589f),XForStudio388(-.88f,.477f,3.784f),54);
        Shot("seat",XForStudio388(-.348f,1.11f,3.768f),XForStudio388(-.82f,.327f,4.76f),58);
        TestKeys388(jet,true);
        jet.systems388.Select(6);jet.systems388.Select(7);
        jet.Pose(0,0,0,.6f,0,0,1,.76f,wings,1);
        TestInteriors388(jet);
        foreach(var lamp in UnityEngine.Object.FindObjectsOfType<Light>())if(lamp.type==LightType.Directional)lamp.intensity*=.028f;
        cam.backgroundColor=new Color(.012f,.019f,.042f);
        RenderSettings.ambientSkyColor=new Color(.067f,.103f,.163f);
        RenderSettings.ambientEquatorColor=new Color(.055f,.061f,.102f);
        RenderSettings.ambientGroundColor=new Color(.042f,.038f,.052f);
        jet.ConfigureView(true);
        jet.Refresh388();
        jet.DrawInstruments(82,1436,5,.9f,-2,213,95,2350,218,true,.76f,121600);
        Shot("night",XForStudio388(-.367f,1.154f,5.230f),XForStudio388(-.165f,.569f,3.583f),66);
        Shot("night-overhead",XForStudio388(0,.585f,4.563f),XForStudio388(0,1.762f,4.463f),77);
        jet.ConfigureView(false);
        jet.Release();UnityEngine.Object.DestroyImmediate(parent);
    }
}

internal sealed partial class Jet
{
    // This partial class is compiled only by the Unity editor harness.
    internal void CheckStand777(System.Action<string,Vector3,Vector3,float> shot)
    {
        int selects=0,misses=0,seated=0;
        var preview=JetModel.WingResponse.Parked(type);
        int Pick(Jet.Switch key,int station,string state){
            var eye=DeckStation.Eye(type,station);
            float limit=2.45f;
            int normal=FlightDeckPointer.Pick(this,new Ray(eye,key.Center-eye),ref limit);
            if(normal>=0&&switches[normal].Equals(key))seated++;
            eye=StandView777(station);
            if(!FlightDeckPointer.OnDeck(this,eye))throw new Exception("Pedestal behind deck");
            var ray=new Ray(eye,key.Center-eye);
            limit=2.45f;
            int index=FlightDeckPointer.Pick(this,ray,ref limit);
            selects++;
            if(index>=0&&switches[index].Equals(key))return index;
            Debug.Log("RV777BLOCK "+type+" seat "+station+" "+state+" "+key.name+" "+key.Center.ToString("F3")+" behind "+(index<0?"none":switches[index].name));
            misses++;
            return -1;
        }
        var forward=Stand777+DeckOffset;
        var flap=switches.Single(k=>k.action==Command.FlapDown);
        var brake=switches.Single(k=>k.action==Command.Spoilers);
        var trim=switches.Single(k=>k.action==Command.YokeTrim);
        var park=switches.Single(k=>k.action==Command.Brake);
        var fuel=switches.Where(k=>k.action==Command.Fuel757L||k.action==Command.Fuel757R).ToArray();
        var reverses=switches.Where(k=>k.action==Command.OriginalReverse).ToArray();
        if(reverses.Length!=2||fuel.Length!=2)throw new Exception("Missing 777 control pair");
        var stab=switches.Where(k=>k.action==Command.Stab777).ToArray();
        if(stab.Length!=2)throw new Exception("Missing cutouts");
        var ready=forward+V(.027f,.758f,-.377f);
        var centre=forward+V(0,.236f,-.033f);
        var origin=reversers777[0].shell.parent.TransformPoint(reversers777[0].home);
        Vector3 camera=origin+V(-7.15f,.43f,1.21f),engine=origin+V(0,.005f,-3.14f);
        void ShowEngine(string name){
            ConfigureView(false);
            shot(name,camera,engine,37);
            shot(name+"-aft",origin+V(-.9f,-.58f,dreamliner?-8.8f:short777?-9f:-10.7f),origin+V(0,0,-5.4f),short777||dreamliner?48:42);
            shot(name+"-duct",origin+V(short777||dreamliner?-1.12f:-1.24f,.15f,short777||dreamliner?-6.33f:-7.1f),
                origin+V(short777||dreamliner?-1.36f:-1.59f,.28f,-3.12f),38);
            ConfigureView(true);
        }
        int steps=StandNotches.Length;
        for(int n=0;n<steps;n++){
            StabMask777=n==1?1:n==2?5:n==3?7:n==4?15:n==5?11:0;
            FuelSelected777=n%4;
            parked=n%2!=0;
            FlapSelector=n;
            brakeRequest737=Mathf.Min(n,3);
            leverThrust=n<3?n*.5f:0;
            Reverse777=n<=3?0:n==4?.4f:n==5?1:0;
            Pose(0,0,0,n/(float)(steps-1),n>=3?1:0,0,1,.36f,preview,.05f);
            foreach(var rig in reversers777){
                float dx=Vector3.Distance(rig.shell.localPosition,rig.home);
                if(rig.lapEnd-(rig.sleeveInlet+dx)<.0379f)throw new Exception("Bypass liner open "+dx);
                if(Mathf.Abs(dx-rig.stroke*Reverse777)>.00002f)throw new Exception("Sleeve stroke "+dx);
                foreach(var door in rig.blocker){
                    float angle=Quaternion.Angle(door.localRotation,Quaternion.identity);
                    if(Mathf.Abs(angle-rig.angle*Mathf.SmoothStep(0,1,Reverse777))>.12f)
                        throw new Exception("Blocker travel "+angle);
                }
            }
            if(!SelectorEnds(flap,out var front,out var back)||front.z-back.z<.33f||
                !SelectorEnds(brake,out _,out _))throw new Exception("Gate projection");
            if(n==0&&(front-flap.Center).magnitude>.001f||n==steps-1&&(back-flap.Center).magnitude>.001f)
                throw new Exception("Flap pivot");
            for(int seat=0;seat<=1;seat++){
                Pick(flap,seat,"flap "+n);
                Pick(brake,seat,"brake "+n);
                Pick(trim,seat,"trim "+n);
                Pick(park,seat,"parking "+n);
                foreach(var lever in fuel)Pick(lever,seat,"fuel "+n);
                Pick(reverses[seat],seat,"reverse "+n);
            }
            int baseSeated=seated;
            for(int j=0;j<2;j++){
                bool open=(StabMask777&(1<<j))!=0;
                bool cut=(StabMask777&(4<<j))!=0;
                if(Quaternion.Angle(stabGuards777[j].localRotation,Quaternion.Euler(open?-91:0,0,0))>.1f||
                   Quaternion.Angle(stabSwitch777[j].localRotation,Quaternion.Euler(cut?-27:27,0,0))>.1f)
                    throw new Exception("Guard sequence "+j);
                Pick(stab[j],0,"stabilizer "+n);
                Pick(stab[j],1,"stabilizer "+n);
            }
            seated=baseSeated;
            if(n==4)shot("cutout",forward+V(-.176f,.388f,-.516f),forward+V(-.053f,.166f,-.204f),35);
            // Freeze a matching powered electrical and engine page for the photograph.
            if(n==0||n==2||n==5){
                StabMask777=FuelSelected777=0;
                parked=false;
                Refresh777();
                PanelState(1,n/(float)(steps-1),n>=3?1:n==2?.66f:0,0,true,true,false,"NORMAL");
                DrawInstruments(n==5?55:0,0,0,0,0,244,142,4876,244,false,n==0?.18f:.79f,120900);
                Pose(0,0,0,n/(float)(steps-1),n>=3?1:0,0,1,.36f,preview,.05f);
            }
            if(n==0&&dreamliner){
                shot("radios",forward+V(-.099f,.422f,-.689f),forward+V(0,.080f,-.495f),41);
                foreach(var sw in switches.Where(k=>k.action==Command.Send||k.action==Command.RadioDown||k.action==Command.RadioUp||k.action==Command.Engine)){
                    if(sw.Center.y<.363f)throw new Exception("Buried 787 radio button "+sw.name);
                }
            }
            if(n==0){shot("stand",ready,centre,49);ShowEngine("cowl");}
            if(n==2)shot("power",ready,centre,49);
            if(n==5){
                shot("reverse",ready,centre,49);
                ShowEngine("cascade");
                shot("reverse-detail",forward+V(-.365f,.538f,-.57f),forward+V(0,.344f,-.111f),39);
            }
        }
        parked=false;FuelSelected777=0;FlapSelector=0;brakeRequest737=-1;
        Refresh777();
        PanelState(0,0,0,0,true,true,false,"NORMAL");
        DrawInstruments(142,4876,.2f,1.5f,0,244,142,4876,244,true,.74f,120900);
        leverThrust=Reverse777=0;
        Pose(0,0,0,0,0,0,1,0,preview,.05f);
        if(misses!=0||selects!=steps*18)throw new Exception("777 stand "+type+" missed "+misses+" / "+selects);
        if(seated<80)throw new Exception("Seated access regressed "+seated);
        Debug.Log("RVTEST "+StandFamily+" stand "+type+" "+selects+"/"+selects+" picks, 2 sleeves and 24 blocker doors, seated "+seated+"/"+(steps*14));
    }

    internal void CheckExhaust(System.Action<string,Vector3,Vector3,float> shot)
    {
        int engines=jumbo||a388||concorde?4:2;
        if(ExhaustCount!=engines)throw new Exception("Exhaust outlets "+type);
        for(int i=0;i<engines;i++){
            UpdateJetExhaust(.07f,1<<i,0,1,1,1,1);
            if(ExhaustActiveCount!=1||!exhaustPorts[i].core.enabled||!exhaustPorts[i].wake.enabled)
                throw new Exception("Exhaust fuel valve "+type+" "+i);
        }
        UpdateJetExhaust(.07f,15,1,1,1,1,1);
        if(ExhaustActiveCount!=(a388?2:0))throw new Exception("Reverse exhaust mask "+type);
        UpdateJetExhaust(.07f,15,0,.95f,.95f,.95f,.95f);
        if(ExhaustActiveCount!=engines)throw new Exception("Exhaust missing "+type);
        var p=root.InverseTransformPoint(exhaustPorts[0].anchor.position);
        float r=exhaustPorts[0].radius;
        shot("exhaust",p+V(-9f,1.05f,-9f)*r,p+V(0,0,-1.5f)*r,38);
        UpdateJetExhaust(.07f,0,0,.8f,.8f,.8f,.8f);
        if(ExhaustActiveCount!=0)throw new Exception("Exhaust cutoff "+type);
        Debug.Log("RVTEST exhaust "+type+" independent, high power, reverse, cutoff");
    }

    internal void CheckCdu789(System.Action<string,Vector3,Vector3,float> shot)
    {
        var preview=JetModel.WingResponse.Parked(type);
        var box=station777;
        var gearKey=switches.Single(k=>k.action==Command.Gear);
        GearSelection=0;PoseDeck789(0,0,1,0,1);float high=gearKey.Center.y;
        GearSelection=1;PoseDeck789(0,0,0,0,1);float low=gearKey.Center.y;
        if(high-low<.128f)throw new Exception("787 gear command direction");
        GearSelection=-1;
        var top=LightCentre789+V(0,-.726f,-.157f)+DeckOffset;
        for(int j=0;j<11;j++){
            int mask=j==0?0:j==10?511:1<<(j-1);
            bool On(int n)=>(mask&(1<<n))!=0;
            SetLighting789(On(0),On(1),On(2),On(3),On(4),On(5),On(6),On(7),On(8));
            PoseLighting789(.13f);
            for(int k=0;k<9;k++){
                int n=switches.FindIndex(s=>s.action==lightActions789[k]);
                var sw=switches[n];
                float range=2.45f;
                var off=Quaternion.Euler(On(k)?-24:24,0,0);
                if(Quaternion.Angle(sw.moving.localRotation,off)>.05f||
                    FlightDeckPointer.Pick(this,new Ray(top,sw.Center-top),ref range)!=n)
                    throw new Exception("787 light travel "+j+" "+k);
            }
            if(j==7)shot("overhead",top-DeckOffset,LightCentre789,41);
        }
        lightMask789=0;
        Debug.Log("RVTEST 787 overhead "+type+" 99 independent switch checks and gear direction");
        int hits=0;
        for(int power=0;power<3;power++){
            leverThrust=power*.5f;
            Pose(0,0,0,0,0,0,1,leverThrust,preview,.05f);
            for(int n=0;n<switches.Count;n++){
                var key=switches[n];
                if(key.action!=Command.Line777&&key.action!=Command.Key777)continue;
                int index=key.channel/(key.action==Command.Line777?12:128);
                var eye=CduEye789(index);
                float range=2.45f;
                int picked=FlightDeckPointer.Pick(this,new Ray(eye,key.Center-eye),ref range);
                if(picked!=n||!motion.keys.ContainsKey(n))throw new Exception("787 lost CDU key "+key.name+" "+power);
                hits++;
            }
        }
        if(hits!=288)throw new Exception("787 CDU inventory "+hits);
        void Press(int seat,string value){
            foreach(char c in value)box.Key(128*seat+(c>='A'?c-'A':26+c-'0'),true,out _);
        }
        Press(0,"RV789");Press(1,"ZSPD");
        if(box.Pilot[0].Input!="RV789"||box.Pilot[1].Input!="ZSPD")throw new Exception("Merged scratchpads");
        box.Key(38,true,out _);box.Key(box.Line(13),true,out _);
        if(box.Route[0]!="RV789"||box.Route[1]!="ZSPD")throw new Exception("Shared route data");
        Press(1,"ZBAA");box.Key(166,true,out _);
        if(box.Route[2]!="ZBAA")throw new Exception("Route destination");
        box.Key(172,true,out _);
        Press(1,"259");
        if(box.Key(166,false,out _)!=0||box.Pilot[1].Error!="AP OFF")throw new Exception("Inactive guidance accepted");
        if(box.Key(166,true,out var target)!=2||target!=259)throw new Exception("CDU speed entry");
        leverThrust=0;
        Pose(0,0,0,0,0,0,1,0,preview,.05f);
        Refresh777();DrawInstruments(142,4876,.2f,1.5f,0,244,142,4876,244,true,.74f,120900);
        shot("cdu",CduEye789(0),CduAim789(0),36);
        shot("keyboards",CduOrigin789+V(0,.652f,-.349f),CduOrigin789,42);
        station777=new PilotStation777();
        Refresh777();DrawInstruments(142,4876,.2f,1.5f,0,244,142,4876,244,true,.74f,120900);
        Debug.Log("RVTEST 787 CDU "+type+" 288 key rays, dual input, route and MCP interlock");
    }
    internal void CheckConsole(Airliner type)
    {
        if(motion==null||motion.keys.Count<(dreamliner?164:180)||motion.encoders.Count<(dreamliner?15:10))throw new Exception("Missing panel rig");
        int lamps=0,buttons=0;
        var samples=new System.Collections.Generic.List<Vector3>();
        Vector3 Position(Plunger k){
            if(k.part)return k.part.localPosition;
            k.sheet.surface.GetVertices(samples);
            return samples[k.first+k.count-1];
        }
        Vector3 Lens(Plunger k){
            motion.atlas.surface.GetVertices(samples);
            return samples[k.lamp+3];
        }
        foreach(var row in motion.keys){
            int id=row.Key;
            var k=row.Value;
            var home=Position(k);
            if(k.part)buttons++;
            var lamp=k.lamp<0?Vector3.zero:Lens(k);
            var select=switches[id].Center;
            PushConsole(id);
            MoveConsole(id,.3f);
            var delta=Position(k)-home;
            if((delta-k.axis).magnitude>.000012f||delta.magnitude<.0035f)
                throw new Exception("Key travel "+type+" "+id);
            if(switches[id].Center!=select)throw new Exception("Press moved hit box away from cursor");
            if(k.lamp>=0){
                if((Lens(k)-lamp-delta).magnitude>.000012f)throw new Exception("Floating lens "+id);
                lamps++;
            }
            MoveConsole(-1,.019f);
            float stroke=(Position(k)-home).magnitude;
            if(stroke<.001f||stroke>delta.magnitude-.0002f)throw new Exception("No spring motion "+id);
            MoveConsole(-1,.07f);
            if((Position(k)-home).magnitude>.000012f||k.lamp>=0&&(Lens(k)-lamp).magnitude>.000012f)
                throw new Exception("Stuck key "+type+" "+id);
        }
        if(buttons!=4||(!dreamliner&&lamps<20)||motion.keys.Values.Any(k=>k.lamp==-2))throw new Exception("Incomplete lens map");
        int first=motion.keys.Keys.First(),last=motion.keys.Keys.Last();
        PushConsole(first);PushConsole(last);
        if(motion.keys[first].travel!=0||motion.keys[last].travel!=1)throw new Exception("Crossed key event");
        MoveConsole(-1,1);
        foreach(var pair in motion.encoders){
            int id=pair.Key;var knob=pair.Value;
            var before=knob.part.localRotation;
            void Turn(int sign){
                var key=switches[id];
                if(!knob.geared)TurnConsole(id,sign);
                else if(a388)systems388.Rotate(key.channel,sign);
                else if(key.channel>=20)avionics333.Brightness[key.channel-18]+=sign;
                else avionics333.Pilot[key.channel%2].Rotate(key.channel,sign);
                MoveConsole(-1,.4f);
            }
            int step=a333&&switches[id].channel>=20?-1:1;
            Turn(step);
            if(Quaternion.Angle(before,knob.part.localRotation)<10)throw new Exception("Stationary encoder "+id);
            Turn(-step);
            if(Quaternion.Angle(before,knob.part.localRotation)>.12f)throw new Exception("Reversed detent "+id);
        }
        if(a388){
            for(int i=0;i<7;i++){
                var toggle=toggles388[i];
                var angle=toggle.localRotation;
                systems388.Light[i]=true;MoveConsole(-1,.4f);
                if(Quaternion.Angle(angle,toggle.localRotation)<45||throw388[i]<0)
                    throw new Exception("Toggle ON "+i);
                systems388.Light[i]=false;MoveConsole(-1,.4f);
                if(Quaternion.Angle(angle,toggle.localRotation)>.05f)throw new Exception("Toggle OFF "+i);
            }
        }
        var sheets=motion.keys.Values.Where(k=>k.sheet!=null).Select(k=>k.sheet).Distinct().ToList();
        Debug.Log($"RVTEST console {type} {motion.keys.Count} key strokes / {lamps} moving lamps / {motion.encoders.Count} encoders / {sheets.Count} batches / {sheets.Max(g=>g.points.Count)} largest / {sheets.Sum(g=>g.points.Count)} total vertices");
    }
}
