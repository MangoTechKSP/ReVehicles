using System;
using System.Reflection;
using System.Collections.Generic;
using UnityEngine;

// Editor-only isolation of KSP services. The view, aircraft geometry, camera,
// and viewport projection use production code. Only this test captures pixels.
namespace DeckTest
{
    static class Application { internal static bool isFocused=true; }
    static class Screen { internal static int width=1280,height=720; }
    static class Time { internal static int frameCount; internal const float unscaledDeltaTime=.02f; }
    static class GUIUtility { internal static int keyboardControl=>0; }
    static class Object
    {
        internal static void Destroy(UnityEngine.Object o)=>UnityEngine.Object.DestroyImmediate(o);
    }
    static class Input
    {
        internal static Vector2 mousePosition=new Vector2(410,340);
        internal static Vector2 mouseScrollDelta;
        internal static bool pressed,held,moving,back,right;
        internal static bool GetMouseButton(int i)=>i==1&&held;
        internal static bool GetMouseButtonDown(int i)=>i==1&&pressed;
        internal static bool GetKeyDown(KeyCode key)=>false;
        internal static bool GetKey(KeyCode key)=>key==KeyCode.W&&moving||key==KeyCode.S&&back||key==KeyCode.D&&right;
        internal static float GetAxis(string axis)=>axis=="Mouse X"?5:-2;
    }
    sealed class Part {}
    static class FlightDriver { internal static bool Pause=>false; }
    sealed class CameraManager
    {
        internal enum CameraMode { Flight, Map }
        internal static CameraManager Instance=new CameraManager();
        internal CameraMode currentCameraMode=CameraMode.Flight;
        internal float existingFlightFoV;
    }
    sealed class FlightCamera
    {
        internal static FlightCamera fetch=new FlightCamera();
        internal Camera mainCamera;
        internal Transform transform=>mainCamera.transform;
        internal float FieldOfView=>mainCamera.fieldOfView;
        internal bool updateActive=true;
        internal void SetFoV(float fov)=>mainCamera.fieldOfView=fov;
        internal void ActivateUpdate()=>updateActive=true;
        internal void DeactivateUpdate()=>updateActive=false;
        public static implicit operator bool(FlightCamera c)=>c!=null;
    }
    static class ReVehiclesBridge
    {
        internal static bool OtherUIBusy,PositionOpen;
    }
    static class RVText
    {
        internal static bool Chinese;
        internal static void Set(bool chinese)=>Chinese=chinese;
        internal static string T(string label)=>label;
    }
    sealed class RVJet
    {
        internal static readonly RVJet ActiveAircraft=new RVJet();
        internal bool GuideCapturesInput=>false;
        internal bool engine;
        internal float spool=>engine?.18f:0;
        internal void Engines(){engine=!engine;}
        internal void Panel(){}
        internal bool PanelContains(Vector2 p)=>false;
        public static implicit operator bool(RVJet jet)=>jet!=null;
    }
    static class Airframe
    {
        internal static Jet Model;
        internal static bool Find(Transform root,out Jet jet)
        {
            jet=Model;
            return jet!=null&&jet.root==root;
        }
    }
    sealed class NativeCrew
    {
        internal static int occupiedSeat=-1;
        internal bool Occupied(int seat)=>seat==occupiedSeat;
        internal void Prepare(Part p,Transform model,int seat,Airliner type){}
        internal void HideSeat(int seat){}
        internal void Clear(){}
    }
    [Flags] enum ControlTypes
    {
        PITCH=1,YAW=2,ROLL=4,THROTTLE=8,THROTTLE_CUT_MAX=16,WHEEL_STEER=32,WHEEL_THROTTLE=64,
        STAGING=128,CAMERAMODES=256,CAMERACONTROLS=1024,ACTIONS_SHIP=1<<23,ACTIONS_EXTERNAL=1<<24,
        KEYBOARDINPUT=0x1fff
    }
    static class InputLockManager
    {
        static readonly Dictionary<string,ControlTypes> locks=new Dictionary<string,ControlTypes>();
        internal static void SetControlLock(ControlTypes mask,string key)=>locks.Add(key,mask);
        internal static void RemoveControlLock(string key)
        {
            if(!locks.Remove(key))throw new Exception("Bad lock release "+key);
        }
        internal static bool IsLocked(ControlTypes mask)
        {
            foreach(var value in locks.Values)if((value&mask)!=0)return true;
            return false;
        }
        internal static bool IsAllLocked(ControlTypes mask)
        {
            foreach(var value in locks.Values)mask&=~value;
            return mask==0;
        }
        internal static int Count=>locks.Count;
    }

    static class Check
    {
        static void Require(bool value,string text)
        {
            if(!value)throw new Exception(Airframe.Model.type+" cabin host "+text);
        }
        // Independent two-pass oracle for the batched target picker.
        static int ReferencePick(Jet jet,Ray ray,ref float limit)
        {
            // Several knobs have overlapping pick volumes. Find the first panel
            // surface before using screen distance to break ties on that panel.
            // A deeper panel or an intervening wall can never win on aim alone.
            float front=limit;
            for(int i=0;i<jet.switches.Count;i++){
                var sw=jet.switches[i];
                if(jet.a388&&!jet.Exposed388(sw))continue;
                if(new Bounds(sw.Center,sw.half*2).IntersectRay(ray,out float d)&&d>=0&&d<front)
                    front=d;
            }
            if(front>=limit)return -1;
            int result=-1;
            float score=float.PositiveInfinity,hit=limit;
            for(int i=0;i<jet.switches.Count;i++){
                var sw=jet.switches[i];
                if(jet.a388&&!jet.Exposed388(sw))continue;
                Vector3 center=sw.Center;
                if(!new Bounds(center,sw.half*2).IntersectRay(ray,out float d)
                    ||d<0||d>=limit||d>front+.105f)continue;
                Vector3 v=center-ray.origin;
                float z=Vector3.Dot(v,ray.direction);
                if(z<=0)continue;
                float error=Vector3.Cross(v,ray.direction).sqrMagnitude/(z*z);
                if(error>score||(error==score&&d>=hit))continue;
                score=error;hit=d;result=i;
            }
            limit=hit;
            return result;
        }
        static void CheckHints(CabinView view,Jet jet,Vector2 center,int station)
        {
            var pixels=new Vector2[40];
            int shown=view.Nearby(jet,center,1,pixels);
            Require(shown>0&&view.HintRays<=CabinView.HintBudget,"gear hint budget");
            bool marker=false;
            for(int k=0;k<shown;k++)if((pixels[k]-center).sqrMagnitude<.04f)marker=true;
            Require(marker,"no gear marker at grip");
            var corners=new[]{new Vector2(5,5),new Vector2(Screen.width-6,Screen.height-42),center};
            int total=0;
            foreach(var p in corners){
                shown=view.Nearby(jet,p,1.01f,pixels);
                Require(view.HintRays<=CabinView.HintBudget,"motion budget");
                for(int i=0;i<shown;i++)Require((pixels[i]-p).sqrMagnitude<=180*180,"stale pointer hints");
                total+=shown;
            }
            int oldWidth=Screen.width;
            Screen.width+=80;
            shown=view.Nearby(jet,center+Vector2.right*40,1.02f,pixels);
            marker=false;
            for(int k=0;k<shown;k++)if((pixels[k]-center-Vector2.right*40).sqrMagnitude<.04f)marker=true;
            Require(marker,"resize left stale marker");
            Screen.width=oldWidth;
            var seeded=new System.Random(135+station);
            for(int i=0;i<48;i++){
                var p=center+new Vector2((float)seeded.NextDouble()-.5f,(float)seeded.NextDouble()-.5f)*300;
                var ray=view.LocalRay(p);
                float reach=view.SightLimit(ray),copy=reach;
                Require(FlightDeckPointer.Pick(jet,ray,ref reach)==ReferencePick(jet,ray,ref copy)&&copy==reach,"pick mismatch");
            }
            Debug.Log($"RVTEST hint {jet.type} {station} markers {total} rays 48");
        }
        internal static void Run(Jet jet,Camera external,bool gearOnly=false,bool seatsOnly=false)
        {
            var view=new CabinView();
            int seatSounds=0;
            Vector3 lastSeat=Vector3.zero;
            view.Seated=p=>{lastSeat=p;seatSounds++;};
            var model=jet.root;
            Airframe.Model=jet;
            FlightCamera.fetch.mainCamera=external;
            Screen.width=1280;Screen.height=720;
            Input.mousePosition=new Vector2(410,340);
            var before=external.transform.position;
            var parent=external.transform.parent;
            var savedRotation=external.transform.localRotation;
            float near=external.nearClipPlane,field=external.fieldOfView;
            int layers=external.cullingMask;
            var oldRect=external.pixelRect;
            float oldAspect=external.aspect;
            external.pixelRect=new Rect(0,0,1280,720);
            external.aspect=16f/9;
            var originalTarget=external.targetTexture;
            void Frame(){
                Time.frameCount++;
                view.InputStep(model,true,true);
            }
            void Walk(bool on)=>typeof(CabinView).GetMethod("SetWalking",BindingFlags.Instance|BindingFlags.NonPublic)
                .Invoke(view,new object[]{on});
            try{
                Application.isFocused=false;
                Require(!view.Show(model,0)&&InputLockManager.Count==0,"focus");
                Application.isFocused=true;
                Require(view.Show(model,0)&&view.Seat==0&&!view.CanPoint,"captain entry");
                Require(seatSounds==1&&view.Show(model,0)&&seatSounds==1,"one sound per entry");
                var camera=view.ViewCamera;
                Require(camera==external&&camera.transform.parent==parent&&camera.enabled&&
                    !FlightCamera.fetch.updateActive&&camera.cullingMask==layers&&camera.targetTexture==originalTarget,
                    "stock flight camera ownership");
                Frame();
                Require(view.CanPoint&&InputLockManager.Count==1&&!InputLockManager.IsLocked(ControlTypes.STAGING|ControlTypes.CAMERAMODES),"initial lock");
                if(seatsOnly){
                    int first=jet.concorde?3:2,passengers=JetModel.Capacity(jet.type)-first;
                    for(int i=1;i<first;i++){
                        int beforeEntry=seatSounds;
                        Require(view.Show(model,i)&&view.Show(model,i)&&seatSounds==beforeEntry+1,"one sound entering flight deck "+i);
                    }
                    view.Stand();
                    int initial=seatSounds;
                    for(int i=first;i<JetModel.Capacity(jet.type);i++){
                        Require(JetModel.Seat(jet.type,i,out float x,out float z),"cabin coordinates");
                        NativeCrew.occupiedSeat=i;
                        int calls=seatSounds;
                        Require(!view.Sit(model,i)&&seatSounds==calls,"occupied seat must stay silent");
                        NativeCrew.occupiedSeat=-1;
                        for(int repeat=1;repeat<=2;repeat++){
                            Require(view.Sit(model,i)&&view.Seat==i&&seatSounds==calls+repeat,"seat entry "+i);
                            Require(Mathf.Abs(lastSeat.x-x)<.002f&&Mathf.Abs(lastSeat.z-z)<.002f&&
                                Mathf.Abs(view.Eye.y-lastSeat.y-.66f)<.002f,"cushion position "+i);
                            view.Stand();
                        }
                    }
                    Require(seatSounds-initial==2*passengers,"passenger sound count");
                    Debug.Log($"RVTEST seats {jet.type} places {passengers} callbacks {seatSounds} occupied {passengers}");
                    return;
                }
                if(!gearOnly){view.Follow();CheckImage(camera,jet.type);}
                if(Environment.GetEnvironmentVariable("RV_RUNWAY_VIEW")=="1"){
                    Require(!jet.HasVisibleWindows,"unobstructed cockpit view");
                    Debug.Log("RVTEST runway sight "+jet.type);
                    return;
                }
                var rotation=camera.transform.localRotation;
                var fov=camera.fieldOfView;
                for(int station=0;station<=1;station++){
                    Require(view.Show(model,station),"pilot seat");Frame();
                    if(!gearOnly&&JetModel.Is737(jet.type)){
                        Require(camera.fieldOfView>=86&&view.Eye.z<17.4f,"737 pilot room");
                        if(station==1){view.Follow();CheckImage(camera,jet.type,"Copilot");}
                    }
                    var gear=jet.switches.Find(k=>k.action==Jet.Command.Gear);
                    Require(gear.moving!=null,"gear switch missing");
                    int shots=0;
                    for(int focus=jet.maxPanel?0:1;focus<=1;focus++){
                        if(focus==1){view.FocusGear();Frame();}
                        float lastY=float.PositiveInfinity;
                        for(int n=0;n<=4;n++){
                            float travel=n*.25f;
                            jet.GearSelection=travel;
                            jet.GearUpC=travel<.5f;
                            jet.Pose(0,0,0,0,0,0,travel,0,JetModel.WingResponse.Parked(jet.type),1);
                            Require(gear.Center.y<lastY-.004f,"gear direction at "+travel);
                            lastY=gear.Center.y;
                            var projected=camera.WorldToViewportPoint(model.TransformPoint(gear.Center));
                            var pixel=new Vector2(Screen.width*projected.x,Screen.height*(1-projected.y));
                            Ray gearRay=view.LocalRay(pixel);
                            float reach=view.SightLimit(gearRay);
                            int id=FlightDeckPointer.Pick(jet,gearRay,ref reach);
                            Require(projected.z>0&&view.WorldContains(pixel)&&id>=0&&jet.switches[id].action==Jet.Command.Gear,
                                $"gear ray seat {station} focus {focus} travel {travel} at {pixel} got {id} {(id<0?"miss":jet.switches[id].name)}");
                            if(focus==1&&n==4)CheckHints(view,jet,pixel,station);
                            shots++;
                            if(jet.maxPanel&&focus==1&&station==0&&(n==0||n==4)){
                                jet.PanelState(travel,0,0,0,true,true,false,"NORMAL");
                                jet.DrawInstruments(0,69,0,0,0,90,80,1600,90,false,.18f,118000);
                                view.Follow();CheckImage(camera,jet.type,n==0?"Gear-up":"Gear-down");
                            }
                        }
                    }
                    jet.GearSelection=-1;
                    Debug.Log($"RVTEST gear camera {jet.type} seat {station} rays {shots}");
                    view.FocusControls();Frame();
                    Require(view.Eye==DeckStation.Eye(jet.type,station),"throttle inherited gear viewpoint");
                    var fromGear=camera.transform.localRotation;
                    float fromGearFov=camera.fieldOfView;
                    Require(view.Show(model,station),"restore pilot view");Frame();
                    view.FocusControls();Frame();
                    Require(Quaternion.Angle(camera.transform.localRotation,fromGear)<.05f&&camera.fieldOfView==fromGearFov,
                        "throttle aim depends on preset history");
                    if(gearOnly)continue;
                    Require(view.Show(model,station),"gear reset");Frame();
                    Vector3 seatEye=view.Eye;
                    var forward=camera.transform.localRotation;
                    foreach(var control in new[]{Jet.Command.DragThrottle,Jet.Command.DragColumn}){
                        int last=view.Revision;
                        view.FocusControls();
                        Require(!view.CanPoint&&view.Revision>last&&view.Eye==seatEye,"focus handoff");
                        Frame();
                        bool got=false;
                        foreach(var key in jet.switches){
                            if(key.action!=control||control==Jet.Command.DragColumn&&key.channel!=station)continue;
                            var point=camera.WorldToViewportPoint(model.TransformPoint(key.Center));
                            var pixel=new Vector2(Screen.width*point.x,Screen.height*(1-point.y));
                            if(point.z<=0||!view.WorldContains(pixel))continue;
                            Ray gearRay=view.LocalRay(pixel);
                            float reach=view.SightLimit(gearRay);
                            int id=FlightDeckPointer.Pick(jet,gearRay,ref reach);
                            if(id>=0&&jet.switches[id].action==control)got=true;
                        }
                        Require(got&&view.CanPoint,"handle in focus "+control+" "+station);
                        if(station==0){
                            view.Follow();
                            CheckImage(camera,jet.type,control==Jet.Command.DragColumn?"Column":"Power");
                        }
                    }
                    if(jet.a333||jet.a388||jet.b777||jet.dreamliner)for(int page=3;page<=(jet.a388?4:3);page++){
                        int revision=view.Revision;
                        view.FocusControls();Frame();
                        Require(revision<view.Revision&&view.Eye==seatEye&&view.CanPoint,"widebody focus");
                        int seen=0;
                        for(int i=0;i<jet.switches.Count;i++){
                            var control=jet.switches[i];
                            if(!CabinView.InPanelView(jet,control,page))continue;
                            var q=camera.WorldToViewportPoint(model.TransformPoint(control.Center));
                            var pixel=new Vector2(Screen.width*q.x,Screen.height*(1-q.y));
                            float reach=2.45f;
                            Require(q.z>0&&view.WorldContains(pixel)&&FlightDeckPointer.Pick(jet,view.LocalRay(pixel),ref reach)==i,
                                "widebody target "+jet.type+" "+station+" "+control.name+" "+q);
                            seen++;
                        }
                        Require(seen>=(page==4?6:8),"missing widebody selectors");
                        if(station==0){view.Follow();CheckImage(camera,jet.type,page==4?"Lighting":"Selectors");}
                        Debug.Log("RVTEST wide focus "+jet.type+" "+station+" page "+page+" hits "+seen);
                    }
                    if(jet.maxPanel){
                        int previousMcpRevision=view.Revision,found=0;
                        view.FocusControls();Frame();
                        Require(previousMcpRevision<view.Revision&&view.Eye==seatEye&&view.CanPoint,"MCP focus");
                        for(int i=0;i<jet.switches.Count;i++){
                            var key=jet.switches[i];
                            if(key.action!=Jet.Command.MaxMode||key.channel>=(int)MaxKey.MinL)continue;
                            var q=camera.WorldToViewportPoint(model.TransformPoint(key.Center));
                            var pixel=new Vector2(Screen.width*q.x,Screen.height*(1-q.y));
                            float reach=2.45f;
                            if(q.z>0&&view.WorldContains(pixel)&&FlightDeckPointer.Pick(jet,view.LocalRay(pixel),ref reach)==i)found++;
                        }
                        Require(found==(int)MaxKey.MinL,"MCP coverage "+station+" "+found);
                        if(station==0){view.Follow();CheckImage(camera,jet.type,"Selectors");}
                        Debug.Log("RVTEST MCP focus "+station+" "+found);
                    }
                    if(jet.b777||jet.dreamliner){
                        view.FocusControls();Frame();
                        Require(view.Seat==station&&view.Eye==jet.StandView777(station)&&view.CanPoint,"pedestal position");
                        int found=0;
                        for(int i=0;i<jet.switches.Count;i++){
                            var control=jet.switches[i];
                            var a=control.action;
                            if(a!=Jet.Command.DragThrottle&&a!=Jet.Command.FlapDown&&a!=Jet.Command.Spoilers&&
                               a!=Jet.Command.Brake&&a!=Jet.Command.OriginalReverse&&a!=Jet.Command.YokeTrim&&
                               a!=Jet.Command.Fuel757L&&a!=Jet.Command.Fuel757R&&a!=Jet.Command.Stab777)continue;
                            var q=camera.WorldToViewportPoint(model.TransformPoint(control.Center));
                            var p=new Vector2(q.x*Screen.width,Screen.height*(1-q.y));
                            float limit=2.45f;
                            Require(q.z>0&&view.WorldContains(p)&&FlightDeckPointer.Pick(jet,view.LocalRay(p),ref limit)==i,
                                "pedestal view "+control.name+" "+station+" "+q+" "+view.WorldContains(p));
                            found++;
                        }
                        Require(found==12,"pedestal count");
                        if(station==0){view.Follow();CheckImage(camera,jet.type,"Pedestal");}
                        Debug.Log("RVTEST pedestal focus "+jet.type+" seat "+station+" "+found);
                    }
                    if(jet.dreamliner){
                        view.FocusControls();Frame();
                        int radio=0;
                        for(int i=0;i<jet.switches.Count;i++){
                            var sw=jet.switches[i];
                            if(sw.action!=Jet.Command.Memory789&&sw.action!=Jet.Command.Tune789&&sw.action!=Jet.Command.Send&&
                                sw.action!=Jet.Command.Engine&&sw.action!=Jet.Command.RadioDown&&sw.action!=Jet.Command.RadioUp)continue;
                            var q=camera.WorldToViewportPoint(model.TransformPoint(sw.Center));
                            var pixel=new Vector2(Screen.width*q.x,Screen.height*(1-q.y));
                            float reach=2.45f;
                            Require(q.z>0&&view.WorldContains(pixel)&&FlightDeckPointer.Pick(jet,view.LocalRay(pixel),ref reach)==i,
                                "radio key "+jet.type+" "+station+" "+sw.name);
                            radio++;
                        }
                        Require(radio==9,"787 radio button count");
                        if(station==0){view.Follow();CheckImage(camera,jet.type,"Radios");}
                        Debug.Log("RVTEST radio focus "+jet.type+" seat "+station+" "+radio);
                        view.FocusControls();Frame();
                        int keys=0;
                        for(int i=0;i<jet.switches.Count;i++){
                            var sw=jet.switches[i];
                            if(sw.action!=Jet.Command.Line777&&sw.action!=Jet.Command.Key777||
                                sw.channel/(sw.action==Jet.Command.Line777?12:128)!=station)continue;
                            var q=camera.WorldToViewportPoint(model.TransformPoint(sw.Center));
                            var pixel=new Vector2(Screen.width*q.x,Screen.height*(1-q.y));
                            float reach=2.45f;
                            Require(q.z>0&&view.WorldContains(pixel)&&FlightDeckPointer.Pick(jet,view.LocalRay(pixel),ref reach)==i,
                                "CDU "+jet.type+" "+station+" "+sw.name+" "+q);
                            keys++;
                        }
                        Require(keys==48,"787 CDU count "+keys);
                        if(station==0){view.Follow();CheckImage(camera,jet.type,"Cdu");}
                        Debug.Log("RVTEST CDU focus "+jet.type+" seat "+station+" "+keys);
                        view.FocusControls();Frame();
                        int overhead=0;
                        for(int i=0;i<jet.switches.Count;i++){
                            var sw=jet.switches[i];
                            if(!CabinView.InPanelView(jet,sw,7))continue;
                            var q=camera.WorldToViewportPoint(model.TransformPoint(sw.Center));
                            var pixel=new Vector2(Screen.width*q.x,Screen.height*(1-q.y));
                            float reach=2.45f;
                            Require(sw.moving&&q.z>0&&view.WorldContains(pixel)&&FlightDeckPointer.Pick(jet,view.LocalRay(pixel),ref reach)==i,
                                "787 overhead "+station+" "+sw.name+" "+q);
                            overhead++;
                        }
                        Require(overhead==9,"787 overhead count");
                        if(station==0){view.Follow();CheckImage(camera,jet.type,"Overhead");}
                        Debug.Log("RVTEST overhead focus "+jet.type+" seat "+station+" "+overhead);
                    }
                    if(JetModel.Is737(jet.type)){
                        int sounds=seatSounds;
                        view.FocusControls();Frame();
                        Require(view.CanPoint&&view.Eye!=seatEye,"737 roof view");
                        var roof=jet.roof737;
                        int reached=0;
                        for(int i=0;i<jet.switches.Count;i++){
                            var key=jet.switches[i];if(key.action!=Jet.Command.Roof737)continue;
                            var q=camera.WorldToViewportPoint(model.TransformPoint(key.Center));
                            var pixel=new Vector2(Screen.width*q.x,Screen.height*(1-q.y));
                            float reach=view.SightLimit(view.LocalRay(pixel));
                            int hit=FlightDeckPointer.Pick(jet,view.LocalRay(pixel),ref reach);
                            Require(FlightDeckPointer.OnDeck(jet,view.Eye)&&key.Center.z>jet.passage.Wall+.055f&&
                                q.z>0&&view.WorldContains(pixel)&&hit==i,
                                "roof target "+key.name+" got "+hit+" wanted "+i+" pixel "+pixel);
                            var control=roof.items[key.channel];
                            int initial=control.value;
                            roof.Turn(key.channel,1);
                            Require(initial!=control.value&&jet.PoseRoof737(.04f),"roof movement "+key.name);
                            control.value=initial;control.pulse=0;
                            jet.PoseRoof737(0);
                            reached++;
                        }
                        Require(reached==(int)RoofId.Oxygen&&!jet.PoseRoof737(.1f),"roof idle");
                        if(station==0){
                            roof.Turn((int)RoofId.Apu,1);roof.Turn((int)RoofId.Start,1);
                            for(int j=0;j<200;j++)roof.Step(.1f,0,0,0,false);
                            Require(roof.ApuSpeed==1&&roof.Left&&roof.Right&&!roof.On(RoofId.Start),"APU sequence");
                            roof.Turn((int)RoofId.BleedA,1);roof.Turn((int)RoofId.ElecA,1);
                            for(int j=0;j<40;j++)roof.Step(.1f,0,0,0,false);
                            Require(roof.PressureA==3000&&roof.PressureB==0&&roof.Air>28,"APU services");
                            jet.PoseRoof737(0);view.Follow();CheckImage(camera,jet.type,"Overhead");
                            var arm=jet.root.Find("737 wiper arm -1");
                            var other=jet.root.Find("737 wiper arm 1");
                            roof.Turn((int)RoofId.WipeL,1);jet.Wipers737(.6f);
                            Require(Quaternion.Angle(arm.localRotation,Quaternion.identity)>20&&
                                other.localRotation==Quaternion.identity,"independent windscreen wiper");
                            roof.Turn((int)RoofId.WipeL,-1);jet.Wipers737(.9f);
                            Require(arm.localRotation==Quaternion.identity,"park at sill");
                        }
                        Debug.Log("RVTEST roof "+jet.type+" seat "+station+" hits "+reached);
                        Require(seatSounds==sounds,"no seat sound on panel focus");
                    }
                    view.FocusControls();Frame();
                    Require(view.Eye==seatEye&&Quaternion.Angle(forward,camera.transform.localRotation)<.05f,"look ahead");
                }
                if(gearOnly)return;
                Require(view.Show(model,0),"reset view");Frame();
                Input.held=Input.pressed=true;
                Frame();
                Input.pressed=false;Input.mousePosition+=new Vector2(25,12);
                Frame();
                Require(!view.CanPoint&&Quaternion.Angle(rotation,camera.transform.localRotation)>1,"drag");
                Input.held=false;Input.mouseScrollDelta=Vector2.up;
                Frame();Input.mouseScrollDelta=Vector2.zero;
                Require(view.CanPoint&&camera.fieldOfView<fov,"zoom");
                Require(view.Show(model,1),"right seat");
                Frame();
                Require(view.Eye.x>0&&camera==view.ViewCamera,"right eye and lens reuse");
                Walk(true);
                Require(view.Seat<0&&InputLockManager.IsAllLocked(ControlTypes.PITCH|ControlTypes.THROTTLE),"walk mode");
                Input.moving=true;Frame();Walk(false);
                Require(InputLockManager.IsLocked(ControlTypes.PITCH),"held walk key");
                Input.moving=false;Frame();
                Require(!InputLockManager.IsLocked(ControlTypes.PITCH),"released walk key");
                if(jet.stair!=null){
                    var route=jet.stair;
                    if(jet.concorde)jet.concordeDoors[0]=1;
                    else if(jet.dreamliner)jet.PoseEntry789(0,1);
                    else if(jet.b777)jet.PoseEntry77w(0,1);
                    else jet.SetEntries(1,0,0,0);
                    jet.Pose(0,0,0,0,0,0,1,0,JetModel.WingResponse.Parked(jet.type),0);
                    jet.SetMobileStairsC(true,false);
                    Require(view.WalkToEntryC(model),"walk shortcut");
                    int frames=Mathf.RoundToInt((route.Foot+route.StartX+.51f)/.029f);
                    Input.moving=true;
                    for(int n=0;n<frames;n++)Frame();
                    Require(route.AtFoot(view.Eye.x,view.Eye.z)&&
                        Mathf.Abs(view.Eye.y-route.Ground-1.34f)<.055f,"walk down stairs "+view.Eye);
                    Input.moving=false;Input.back=true;
                    for(int n=0;n<frames;n++)Frame();
                    Input.back=false;
                    Require(Mathf.Abs(view.Eye.x-route.StartX)<.05f&&view.Eye.y>.66f,"walk back inside "+view.Eye);
                    jet.SetMobileStairsC(false,false);
                    Input.moving=true;
                    for(int n=0;n<100;n++)Frame();
                    Input.moving=false;
                    Require(view.Eye.x>=-route.Inside,"no steps means no walk outside");
                    view.ReturnToAisleC();
                    if(jet.HasForwardLav){
                        void Travel(int count){
                            for(int n=0;n<count;n++){
                                Frame();jet.UpdateLav9(.02f,true,view.Eye);
                            }
                        }
                        void Use(int control,Vector3 point){
                            var ray=new Ray(view.Eye,(point-view.Eye).normalized);
                            Require(jet.PickLav9(ray,view.SightLimit(ray),out int channel,out _,out _)&&
                                channel==control&&jet.ToggleLav9(control),"walking ray "+control+" at "+view.Eye+" hit "+channel);
                        }
                        Input.right=true;Travel(jet.b777?33:jet.dreamliner?25:30);Input.right=false;
                        Require(Mathf.Abs(view.Eye.z-jet.LavCentre9.z)<.05f,"approach lavatory from 1L");
                        Input.moving=true;Travel(19);Input.moving=false;
                        Require(view.Eye.x>=jet.LavCentre9.x-.31f&&!jet.lavOpen9,"closed lavatory blocks path");
                        Input.back=true;Travel(9);Input.back=false;
                        var latch=jet.Lav9(.379f,.545f,.28f);
                        Use(0,jet.Lav9(.379f,.545f,-.093f));Travel(43);
                        Input.moving=true;Travel(28);Input.moving=false;
                        Require(jet.lavOccupied9,"walked inside "+view.Eye);
                        Use(0,latch);Travel(43);
                        Require(!jet.lavOpen9,"privacy inside");
                        Use(2,jet.Lav9(.775f,.556f,.204f));
                        Use(1,jet.Lav9(1.315f,0,0));Travel(30);
                        Use(3,jet.Lav9(1.293f,.308f,-.22f));Travel(220);
                        Use(0,jet.Lav9(.379f,.545f,-.093f));Travel(43);
                        Input.back=true;Travel(28);Input.back=false;
                        Require(!jet.lavOccupied9&&Mathf.Abs(view.Eye.x-jet.LavCentre9.x)<.1f,"back to vestibule");
                        Use(0,latch);Travel(43);
                        Debug.Log("RVTEST walking "+jet.type+" lavatory D W S, sight, privacy and fixtures");
                        view.ReturnToAisleC();
                    }
                    Walk(false);
                    if(jet.concorde)jet.concordeDoors[0]=0;
                    else if(jet.dreamliner)jet.PoseEntry789(0,0);
                    else if(jet.b777)jet.PoseEntry77w(0,0);
                    else jet.SetEntries(0,0,0,0);
                    jet.Pose(0,0,0,0,0,0,1,0,JetModel.WingResponse.Parked(jet.type),0);
                    Debug.Log("RVTEST walk 1L "+jet.type+" "+frames+" frames each way and no stairs");
                }
                int beforeSit=seatSounds;
                Require(view.Sit(model,jet.concorde?3:2),"passenger seat");
                Frame();
                Require(view.Seat==(jet.concorde?3:2)&&seatSounds==beforeSit+1,"passenger identity and sound");
                view.Stand();
                Require(view.Seat==-1,"stand");
                ReVehiclesBridge.OtherUIBusy=true;
                Require(!view.CanPoint,"external overlay");
                ReVehiclesBridge.OtherUIBusy=false;
                Require(view.Show(model,0),"return to controls");
                Frame();
                Screen.width=3440;Screen.height=1440;
                camera.pixelRect=new Rect(0,0,3440,1440);camera.aspect=3440f/1440;
                view.Follow();
                Require(camera.targetTexture==originalTarget&&camera.cullingMask==layers,"unchanged output and layers");
                var aim=view.LocalRay(view.ViewRect.center);
                Require(Vector3.Angle(aim.direction,camera.transform.localRotation*Vector3.forward)<.04f,"local aim");
                ReVehiclesBridge.PositionOpen=true;
                Frame();
                ReVehiclesBridge.PositionOpen=false;
                Require(!view.Active&&InputLockManager.Count==0&&camera==external&&external.transform.position==before&&
                    Quaternion.Angle(external.transform.localRotation,savedRotation)<.05f&&FlightCamera.fetch.updateActive&&
                    external.fieldOfView==field&&external.nearClipPlane==near&&jet.HasVisibleWindows,"teardown");
                if(jet.concorde){
                    Require(view.Show(model,0),"entry with a dynamic clip plane");
                    var target=new RenderTexture(80,45,24);
                    float drawnNear=0,far=external.farClipPlane;
                    void Observe(Camera rendering){
                        if(rendering==external)drawnNear=rendering.nearClipPlane;
                    }
                    Camera.onPreRender+=Observe;
                    try{
                        external.targetTexture=target;
                        foreach(float clip in new[]{.21f,.65f,2.8f}){
                            view.Follow();
                            external.nearClipPlane=clip;
                            external.Render();
                            Require(Mathf.Abs(drawnNear-.025f)<.0001f&&external.farClipPlane==far,
                                "late external near clip clamped before the stock camera renders");
                        }
                        view.Close();
                        Require(Mathf.Abs(external.nearClipPlane-2.8f)<.0001f,"restore latest external clip");
                        external.nearClipPlane=.65f;
                        external.Render();
                        Require(Mathf.Abs(drawnNear-.65f)<.0001f,"no cockpit clip override outside");
                    }finally{
                        Camera.onPreRender-=Observe;
                        external.targetTexture=originalTarget;
                        external.nearClipPlane=near;
                        target.Release();
                        UnityEngine.Object.DestroyImmediate(target);
                    }
                }
                Require(view.Show(model,0),"re-entry");
                var anchor=model.localPosition;
                var pose=model.localRotation;
                model.localPosition+=new Vector3(-13,31,62);
                model.localRotation=Quaternion.Euler(13,-33,26);
                view.Follow();
                Require((camera.transform.position-model.TransformPoint(view.Eye)).sqrMagnitude<1e-7f&&
                    Quaternion.Angle(camera.transform.rotation,model.rotation*view.Rotation)<.06f,
                    "world pose after origin shift and bank");
                model.localPosition=anchor;model.localRotation=pose;
                CameraManager.Instance.currentCameraMode=CameraManager.CameraMode.Map;
                view.Follow();
                Require(!view.Active&&CameraManager.Instance.existingFlightFoV==field&&InputLockManager.Count==0,
                    "map handoff");
                CameraManager.Instance.currentCameraMode=CameraManager.CameraMode.Flight;
                Require(!view.Show(model,0),"respect another camera owner");
                FlightCamera.fetch.ActivateUpdate();
                camera.transform.SetPositionAndRotation(before,savedRotation);
                camera.fieldOfView=field;
                Require(view.Show(model,0),"flight restored");
                view.InputStep(model,false,true);
                Require(!view.Active&&InputLockManager.Count==0,"vessel switch");
                Debug.Log("RVTEST camera lifecycle "+jet.type+" pixels, focus, aim, walk, resize, overlay, release");
            }finally{view.Close(true);external.pixelRect=oldRect;external.aspect=oldAspect;Airframe.Model=null;}
        }
        static void CheckImage(Camera cam,Airliner type,string shot="Camera")
        {
            var original=RenderTexture.active;
            var texture=new Texture2D(1280,720,TextureFormat.RGB24,false);
            try{
                var saved=cam.targetTexture;
                var capture=RenderTexture.GetTemporary(1280,720,24);
                try{
                    cam.targetTexture=capture;
                    cam.Render();
                    RenderTexture.active=capture;
                texture.ReadPixels(new Rect(0,0,1280,720),0,0);texture.Apply();
                }finally{cam.targetTexture=saved;RenderTexture.active=original;RenderTexture.ReleaseTemporary(capture);}
                float min=1,max=0;
                for(int y=0;y<720;y+=10)for(int x=0;x<1280;x+=10){
                    float g=texture.GetPixel(x,y).grayscale;
                    min=Mathf.Min(min,g);max=Mathf.Max(max,g);
                }
                Require(max-min>.21f,"blank render");
                string path=Environment.GetEnvironmentVariable("RV_PREVIEW_OUTPUT");
                if(!string.IsNullOrEmpty(path))System.IO.File.WriteAllBytes(System.IO.Path.Combine(path,shot+"-"+type+".png"),texture.EncodeToPNG());
            }finally{RenderTexture.active=original;Object.Destroy(texture);}
        }
    }
}

public static partial class Studio
{
    public static void CabinChecks()
    {
        CrewTest.Check.Run();
        TestCabin(false);
    }
    static void CheckLav9(Jet jet)
    {
        float z=jet.LavCentre9.z;
        Vector3 P(float x,float y,float d=0)=>jet.Lav9(x,y,d);
        var aisle=P(.012f,.83f);
        var room=P(.815f,.835f,-.06f);
        void Press(int code,Vector3 from,Vector3 to)
        {
            if(!jet.PickLav9(new Ray(from,(to-from).normalized),1.45f,out int which,out _,out _)||
               which!=code||!jet.ToggleLav9(which))throw new Exception("lavatory press "+code+" got "+which);
        }
        if(jet.FitsLav9(P(.485f,0).x,P(0,.785f).y,z))throw new Exception("closed washroom");
        Shot("lavatory",P(-.08f,.792f,-.908f),P(.54f,.526f,.011f),86);
        Press(0,aisle,P(.39f,.572f,-.131f));
        for(int n=0;n<51;n++){
            jet.UpdateLav9(.02f,true,aisle);
            if(jet.FitsLav9(P(.39f,0).x,P(0,.841f).y,z)!=(jet.lavTravel9>=.98f))
                throw new Exception("pass during fold "+n);
        }
        Shot("washroom",P(-.14f,.76f,-.02f),P(1.2f,.417f,.015f),83);
        for(float x=.32f;x<1.04f;x+=.02f)
            if(!jet.FitsLav9(P(x,0).x,P(0,.84f).y,z))throw new Exception("room path "+x);
        jet.ToggleLav9(0);jet.UpdateLav9(1,true,P(.46f,.841f));
        if(!jet.lavOpen9)throw new Exception("door crush");
        Press(0,room,P(.379f,.485f,.28f));
        jet.UpdateLav9(1,true,room);
        if(!jet.lavOccupied9||jet.lavTravel9!=0)throw new Exception("lavatory privacy");
        var bowl=P(1.294f,.004f,-.012f);
        Shot("toilet",room,P(1.27f,.213f,-.025f),85);
        Press(1,room,bowl);jet.UpdateLav9(1,true,room);
        if(jet.lidTravel9!=1)throw new Exception("lid raised");
        Press(4,room,P(.951f,.533f,.225f));jet.UpdateLav9(.21f,true,room);
        if(jet.soapTime9<=0||jet.ToggleLav9(4))throw new Exception("pump debounce");
        Press(2,room,P(.776f,.544f,.171f));
        jet.UpdateLav9(.3f,true,room);
        var mirrorEye=P(.754f,.903f,-.17f);
        var vanity=P(.801f,.779f,.244f);
        jet.Mirror9(mirrorEye,(vanity-mirrorEye).normalized);
        if(!jet.VanityVisible9)throw new Exception("mirror inactive");
        Shot("mirror",mirrorEye,vanity,82);
        var tapEye=P(.73f,.796f,-.208f);
        jet.Mirror9(tapEye,(P(.801f,.507f,.191f)-tapEye).normalized);
        Shot("basin",tapEye,P(.801f,.507f,.191f),68);
        jet.Mirror9(room,Vector3.back);
        if(jet.VanityVisible9)throw new Exception("mirror active looking away");
        Shot("lid",room,P(1.31f,.256f,-.03f),75);
        if(jet.tapTime9<3)throw new Exception("dry basin");
        Press(3,room,P(1.291f,.308f,-.22f));
        if(jet.ToggleLav9(3)||jet.ToggleLav9(1))throw new Exception("flush interlock");
        jet.UpdateLav9(1,true,room);
        if(jet.lidTravel9!=0||jet.flushTime9<=0)throw new Exception("vacuum phase");
        jet.UpdateLav9(4,true,room);
        if(jet.tapTime9!=0||jet.flushTime9!=0)throw new Exception("lavatory timeouts");
        Press(5,room,P(.748f,.924f,-.257f));jet.UpdateLav9(.26f,true,room);
        if(!jet.hasTowel9||jet.ToggleLav9(5)||jet.ToggleLav9(6))throw new Exception("paper interlock");
        Shot("towels",P(.925f,.867f,.079f),P(.742f,.913f,-.233f),74);
        jet.UpdateLav9(.4f,true,room);
        var crouch=P(.862f,.649f,-.212f);
        Press(6,crouch,P(.812f,.245f,.126f));jet.UpdateLav9(.299f,true,crouch);
        if(jet.hasTowel9||jet.ToggleLav9(6)||jet.wasteTime9<=0)throw new Exception("used towel");
        Shot("waste",crouch,P(.812f,.234f,.137f),58);
        jet.UpdateLav9(1,true,room);
        if(jet.wasteTime9>0||jet.soapTime9>0)throw new Exception("vanity reset");
        Press(0,room,P(.379f,.588f,-.04f));
        jet.UpdateLav9(1,true,room);
        Press(0,aisle,P(.379f,.539f,.29f));jet.UpdateLav9(1,true,aisle);
        if(jet.lavOccupied9||jet.lavTravel9!=0)throw new Exception("washroom reset");
        Debug.Log("RVTEST "+jet.type+" washroom entry, fold, pinch, occupancy, lid, tap, soap, towel, bin, vacuum and exit");
    }
    static void CheckCarrier789(Jet jet)
    {
        var room=new Bounds(jet.Lav9(1,.428f),new Vector3(1.26f,1.77f,.677f));
        for(int i=0;i<8;i++){
            string name=Boeing789.Doors[i];
            var crank=jet.root.Find("787 door crank "+name);
            var link=jet.root.Find("787 door link "+name);
            var door=jet.root.Find("787 translating door "+name);
            Vector3[] Ends(Transform arm){
                var pts=arm.GetComponent<MeshFilter>().sharedMesh.vertices;
                return new[]{pts[0],pts[1]};
            }
            var a=Ends(crank);var b=Ends(link);
            var origin=crank.localPosition;
            var previous=Vector3.zero;
            for(int k=1;k<=100;k++){
                jet.PoseEntry789(i,k*.01f);
                if(k<=16)continue;
                Vector3 Body(Transform arm,Vector3 point)=>jet.root.InverseTransformPoint(arm.TransformPoint(point));
                var elbow=Body(crank,a[1]);
                var pin=Body(door,Jet.Carrier789(Boeing789.Side(i)));
                if(Vector3.Distance(Body(crank,a[0]),origin)>.0002f||
                   Vector3.Distance(elbow,Body(link,b[0]))>.0002f||
                   Vector3.Distance(pin,Body(link,b[1]))>.0002f||
                   k>17&&Vector3.Distance(previous,elbow)>.13f)
                    throw new Exception("disconnected door link "+name+" "+k+" "+elbow);
                if(i==0)for(int n=0;n<=30;n++){
                    if(room.SqrDistance(Vector3.Lerp(origin,elbow,n/30f))<.047f*.047f||
                       room.SqrDistance(Vector3.Lerp(elbow,pin,n/30f))<.047f*.047f)
                        throw new Exception("door enters room "+k+" "+elbow.ToString("F4"));
                }
                previous=elbow;
            }
            if(i!=0)jet.PoseEntry789(i,0);
        }
        Debug.Log("RVTEST 1L "+jet.type+" 8 carriers x 84 samples and forward room");
    }
    static void CheckBoarding(Jet jet)
    {
        var route=jet.stair;
        var port=jet.EntrySill(0);
        Debug.Log("RVTEST boarding "+jet.type+" sill "+port.ToString("F3"));
        if(Mathf.Abs(port.x+route.Edge)>.025f||Mathf.Abs(port.z-route.DoorZ)>.001f||
           Mathf.Abs(port.y-route.Sill)>.012f)throw new Exception(jet.type+" boarding sill "+port.ToString("F3"));
        for(int k=0;k<=100;k++){
            if(jet.dreamliner)jet.PoseEntry789(0,k/100f);
            else if(jet.b777)jet.PoseEntry77w(0,k/100f);
            else jet.SetEntries(k/100f,0,0,0);
            jet.Pose(0,0,0,0,0,0,1,0,JetModel.WingResponse.Parked(jet.type),.02f);
            jet.SetMobileStairsC(true,false);
            if(route.Deployed!=(k==100))throw new Exception("early stair "+k);
        }
        var mesh=jet.root.Find(JetModel.Title(jet.type)+" mobile passenger stairs").GetComponent<MeshFilter>();
        if(Mathf.Abs(mesh.sharedMesh.bounds.min.y-route.Ground)>.005f)throw new Exception("stairs ground "+mesh.sharedMesh.bounds.min.y+" vs "+route.Ground);
        jet.Range(71,false);
        if(mesh.gameObject.activeSelf||!route.Deployed)throw new Exception("far stair visibility");
        jet.Range(211,false);
        if(!mesh.gameObject.activeSelf)throw new Exception("near stair visibility");
        prefix=jet.dreamliner||jet.b777?JetModel.Title(jet.type)+"-":"737-9-";
        float z=route.DoorZ;
        jet.ShowCabin(true);
        if(jet.dreamliner||jet.b777){
            var cover=mesh.transform.Find("Passenger stair canopy");
            if(!cover||!cover.GetComponent<MeshRenderer>().sharedMaterial)throw new Exception("missing canopy");
            if(jet.dreamliner)CheckCarrier789(jet);
            jet.ConfigureView(false);
            var portal=new Bounds(new Vector3(-1.887f,route.Floor+.964f,z),new Vector3(2.55f,1.59f,.612f));
            int checkedVertices=0;
            foreach(var panel in jet.root.GetComponentsInChildren<MeshFilter>()){
                if(!panel.sharedMesh||!panel.sharedMesh.isReadable||panel==mesh)continue;
                var tr=jet.root.worldToLocalMatrix*panel.transform.localToWorldMatrix;
                foreach(var v in panel.sharedMesh.vertices){
                    checkedVertices++;
                    var point=tr.MultiplyPoint3x4(v);
                    if(portal.Contains(point))throw new Exception("1L obstruction "+panel.name+" "+point.ToString("F3"));
                }
            }
            if(checkedVertices<10000)throw new Exception("portal sampling");
            Debug.Log("RVTEST 1L clear "+jet.type+" "+checkedVertices);
            jet.ConfigureView(true);
            Shot("steps",new Vector3(jet.b777?-17.51f:-15.7f,-.45f,z+10.3f),new Vector3(-5.3f,-1.65f,z),45);
            jet.ConfigureView(false);
            Shot("exit",new Vector3(-1.42f,route.Floor+1.337f,z),new Vector3(-5.4f,route.Floor+.835f,z),74);
            Shot("landing",new Vector3(.41f-route.Top,route.Floor+1.4f,z),new Vector3(-7.79f,route.Floor-.93f,z),75);
        }else{
            Shot("steps",new Vector3(-10.8f,-.86f,21.8f),new Vector3(-3.9f,-1.08f,z),44);
            jet.ConfigureView(false);
            Shot("exit",new Vector3(-.66f,.812f,z),new Vector3(-3.8f,.202f,z),73);
            Shot("landing",new Vector3(-2.65f,.85f,z),new Vector3(-6.4f,-1.77f,z),67);
        }
        CheckLav9(jet);
        BoardingTest.RVJet.Check(jet);
        jet.SetMobileStairsC(true,true);
        if(route.Deployed||mesh.gameObject.activeSelf)throw new Exception("stairs and slides");
        if(jet.dreamliner)jet.PoseEntry789(0,0);
        else if(jet.b777)jet.PoseEntry77w(0,0);
        else jet.SetEntries(0,0,0,0);
        jet.Pose(0,0,0,0,0,0,1,0,JetModel.WingResponse.Parked(jet.type),.02f);
    }
    static void InspectGear(Jet jet)
    {
        if(!jet.sevenFiftySeven&&!jet.b767&&!jet.b777&&!jet.dreamliner)return;
        prefix=JetModel.Title(jet.type)+"-";
        var pt=jet.LegReference(true);
        var main=jet.LegReference(false);
        Shot("steering",pt+new Vector3(-1.77f,.66f,2.019f),pt+new Vector3(0,.49f,0),49);
        Shot("scissors",main+new Vector3(-1.16f,1.104f,-1.972f),main+new Vector3(0,.673f,-.207f),37);
        Shot("gearbox",main+new Vector3(-2.789f,.443f,-3.57f),main+new Vector3(0,1.02f,0),43);
        if(jet.b777){
            jet.PoseEntry77w(0,1);
            var door=jet.EntrySill(0);
            Shot("carriage",door+new Vector3(-1.92f,1.489f,-1.81f),door+new Vector3(0,1.041f,.507f),44);
            jet.PoseEntry77w(0,0);
        }
    }
    static void InspectWheelBays(Jet jet)
    {
        prefix=jet.type+"-";
        var main=new Vector3(0,-1.7f,JetModel.MainStation(jet.type));
        var nose=new Vector3(0,-1.7f,JetModel.NoseStation(jet.type)+.8f);
        bool wide=jet.jumbo||jet.a388;
        float scale=wide?1.42f:1;
        foreach(float travel in new[]{0f,.45f,1f}){
            jet.Pose(0,0,0,0,0,0,travel,0,JetModel.WingResponse.Parked(jet.type),0);
            int progress=Mathf.RoundToInt(travel*100);
            Shot("gear-top-"+progress,main+new Vector3(-2.1f,13,6)*scale,main,49);
            Shot("gear-belly-"+progress,main+new Vector3(0,-10,-5.1f)*scale,main,52);
            Shot("gear-side-"+progress,main+new Vector3(-11,-3.1f,4.3f)*scale,main,54);
            Shot("gear-nose-"+progress,nose+new Vector3(-3.1f,-6.6f,4.7f),nose,47);
        }
        if(Environment.GetEnvironmentVariable("RV_GEAR_PROBE")=="1")jet.CheckStowedGearSilhouette();
        if(Environment.GetEnvironmentVariable("RV_WING_VIEWS")=="1")InspectWingJoinery(jet);
        if(jet.jumbo)jet.CheckJumboWingJoints();
    }
    static void InspectWingJoinery(Jet jet)
    {
        var wins=JetModel.WingResponse.Parked(jet.type);
        var root=new Vector3(9.3f,-.3f,JetModel.MainStation(jet.type)+3.82f);
        foreach(float flaps in new[]{0f,.45f,1f}){
            if(flaps>0){wins.left=.65f;wins.right=3.2f;}
            jet.Pose(flaps==1?.21f:0,0,0,flaps,flaps==1?.60f:0,0,1,0,wins,0);
            int setting=Mathf.RoundToInt(flaps*100);
            Shot("wing-root-"+setting,root+new Vector3(2f,13.5f,6.8f),root,61);
            Shot("wing-upper-"+setting,root+new Vector3(14.5f,21.7f,13.6f),root+Vector3.right*5.4f,61);
        }
    }

    internal static void DetailC(string name,Vector3 from,Vector3 target,float angle)=>Shot(name,from,target,angle);
    public static void GearChecks()=>TestCabin(true);
    public static void SeatChecks()=>TestCabin(true,true);
    static void TestCabin(bool gearOnly,bool seatsOnly=false)
    {
        UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene);
        var ground=SetupScene();
        ground.transform.position=Vector3.down*7.05f;
        bool runway=Environment.GetEnvironmentVariable("RV_RUNWAY_VIEW")=="1";
        var stripes=new GameObject("Runway markings").transform;
        if(runway){
            void Mark(Vector3 centre,Vector3 dimensions,Color paint){
                var block=GameObject.CreatePrimitive(PrimitiveType.Cube);
                block.transform.SetParent(stripes,false);
                block.transform.localPosition=centre;
                block.transform.localScale=dimensions;
                block.layer=15;
                block.GetComponent<Renderer>().sharedMaterial=new Material(Shader.Find("Standard")){color=paint};
            }
            Mark(new Vector3(0,-.055f,350),new Vector3(48,.12f,900),new Color(.11f,.13f,.15f));
            for(int i=0;i<16;i++)Mark(new Vector3(0,.014f,48+36*i),new Vector3(.85f,.014f,22),Color.white);
            foreach(int side in new[]{-1,1}){
                Mark(new Vector3(22*side,.014f,350),new Vector3(.46f,.013f,900),Color.white);
                for(int i=0;i<5;i++)Mark(new Vector3(side*(3+3.35f*i),.015f,92),new Vector3(1.85f,.014f,28),Color.white);
                Mark(new Vector3(side*13,.015f,228),new Vector3(7,.014f,42),Color.white);
            }
            cam.cullingMask|=1<<15;
        }
        int failures=0,tested=0;
        var subset=Environment.GetEnvironmentVariable("RV_DECK_FOCUS");
        var fleet=gearOnly?(Airliner[])Enum.GetValues(typeof(Airliner)):
            new[]{Airliner.Max9,Airliner.A320Neo,Airliner.Concorde,Airliner.B789,Airliner.B788,Airliner.B78X,Airliner.A333,Airliner.A388,Airliner.B772,Airliner.B77W};
        bool family737=Environment.GetEnvironmentVariable("RV_737_ONLY")=="1";
        bool separate=Environment.GetEnvironmentVariable("RV_NOSE_LINER")=="1";
        bool noses=Environment.GetEnvironmentVariable("RV_NOSES")=="1";
        bool wheelBayViews=gearOnly&&Environment.GetEnvironmentVariable("RV_GEAR_BAY_VIEWS")=="1";
        if(wheelBayViews)ground.SetActive(false);
        if(family737||noses||Environment.GetEnvironmentVariable("RV_ALL_CABINS")=="1")fleet=(Airliner[])Enum.GetValues(typeof(Airliner));
        foreach(var type in fleet){
            if(family737&&!JetModel.Is737(type))continue;
            if(Environment.GetEnvironmentVariable("RV_STAIRS_ONLY")=="1"&&!PassengerStair.Supported(type))continue;
            if(!string.IsNullOrEmpty(subset)&&Array.IndexOf(subset.Split(','),type.ToString())<0)continue;
            if(runway&&type!=Airliner.Max9&&type!=Airliner.A320Neo&&type!=Airliner.Concorde&&type!=Airliner.B789&&type!=Airliner.A388)continue;
            var parent=new GameObject("Cabin host "+type);
            var jet=new Jet(parent.transform,type);
            try{
                if(wheelBayViews){
                    InspectWheelBays(jet);
                    tested++;
                    continue;
                }
                jet.EnsureCabin();
                jet.Pose(0,0,0,0,0,0,1,0,JetModel.WingResponse.Parked(type),.02f);
                if(Environment.GetEnvironmentVariable("RV_FLEET_FIT")=="1"){
                    prefix=type+"-";
                    ground.SetActive(false);
                    jet.InstallCabin();
                    jet.CheckFit();
                    tested++;continue;
                }
                if(jet.concorde&&Environment.GetEnvironmentVariable("RV_CONCORDE_DETAIL")=="1"){
                    prefix="Concorde-";
                    ground.SetActive(false);
                    jet.CheckPanelC();
                    if(Environment.GetEnvironmentVariable("RV_CABIN_CLOSE")=="1"){tested++;continue;}
                    Shot("aisle",new Vector3(0,.63f,14.0f),new Vector3(-.15f,.28f,10.7f),74);
                    Shot("seats",new Vector3(.06f,.52f,13.43f),new Vector3(-.93f,.14f,12.46f),69);
                    Shot("bins",new Vector3(.16f,.79f,1.57f),new Vector3(-.94f,.93f,.40f),76);
                    Shot("galley",new Vector3(-.14f,.57f,18.72f),new Vector3(.45f,.40f,16.24f),75);
                    Shot("window",new Vector3(-2.52f,.5f,12.5f),new Vector3(-1.41f,.48f,12.8f),52);
                    Shot("outside",new Vector3(7,1.35f,16.2f),new Vector3(0,0,16.5f),42);
                    jet.CheckCabinSkinC();
                    for(int j=0;j<jet.JumboBinCount;j++)jet.JumboToggleBin(j);
                    jet.JumboStepBins(2);
                    jet.CheckCabinSkinC();
                    Shot("openbins",new Vector3(.16f,.79f,1.57f),new Vector3(-.94f,.93f,.40f),76);
                    for(int j=0;j<jet.JumboBinCount;j++)jet.JumboToggleBin(j);
                    jet.JumboStepBins(2);
                    jet.NoseC=0;jet.VisorC=.5f;
                    jet.Pose(0,0,0,0,0,0,1,0,JetModel.WingResponse.Parked(type),.02f);
                    var center=new Vector3(0,.44f,ConcordeSystems.Z(7.67f));
                    Shot("visor",center+new Vector3(-2.17f,1.04f,3.45f),center,38);
                    jet.VisorC=0;
                    foreach(float gear in new[]{0f,.5f,1f}){
                        jet.Pose(0,0,0,0,0,0,gear,0,JetModel.WingResponse.Parked(type),.02f);
                        var focus=new Vector3(0,-1.45f,ConcordeSystems.MainZ);
                        Shot("bay-"+(int)(gear*100),focus+new Vector3(-2,-9,3),focus,45);
                        Shot("chine-"+(int)(gear*100),focus+new Vector3(-7,-3,6),focus,42);
                        Shot("planform-"+(int)(gear*100),focus+new Vector3(2.7f,17,5),focus,49);
                    }
                    jet.CheckConcordeBay();
                    foreach(float angle in new[]{0f,5f,12.5f}){
                        jet.NoseC=angle;jet.VisorC=angle>0?1:0;
                        jet.Pose(0,0,0,0,0,0,1,0,JetModel.WingResponse.Parked(type),.02f);
                        var aim=new Vector3(0,.44f,ConcordeSystems.Z(7.67f));
                        Shot("joint-"+(int)(angle*10),aim+new Vector3(-2.17f,1.04f,3.45f),aim,38);
                        Shot("profile-"+(int)(angle*10),aim+new Vector3(-6,.34f,1.71f),aim,39);
                    }
                    tested++;continue;
                }
                if(runway){
                    stripes.position=Vector3.down*RunwayHost.Height(type);
                    if(jet.concorde){
                        jet.NoseC=5;jet.VisorC=1;
                        jet.Pose(0,0,0,0,0,0,1,0,JetModel.WingResponse.Parked(type),.02f);
                    }
                    jet.PanelState(1,0,0,0,true,true,true,"NORMAL");
                    jet.DrawInstruments(0,69,0,0,0,90,80,1600,90,false,.18f,118000);
                }else if(!gearOnly)FleetCockpit(jet,type);
                if(noses){
                    jet.CheckForebody();
                    var z=jet.TipStation;
                    float scale=jet.jumbo?1.98f:jet.a388?2.07f:jet.concorde?1.75f:jet.b777||jet.a333?1.46f:
                        jet.dreamliner?1.35f:jet.b767?1.32f:jet.sevenFiftySeven?1.16f:1;
                    Vector3 focus=new Vector3(0,jet.jumbo?.77f:jet.concorde?-.23f:jet.a388?-.21f:0,z-2.41f*scale);
                    prefix=type+"-";
                    Shot("profile",focus+new Vector3(-17.9f,0,1.087f)*scale,focus,15.8f);
                    Shot("nose",focus+new Vector3(-7.12f,.55f,6.01f)*scale,focus,32.7f);
                    Shot("head",focus+new Vector3(.014f,.41f,9.7f)*scale,focus,32);
                    if(separate){
                        jet.ShowTestCabin(false);
                        Shot("shell",focus+new Vector3(-7.12f,.55f,6.01f)*scale,focus,32.7f);
                        jet.ShowTestCabin(true);
                    }
                    Debug.Log("RVTEST profile "+type+" "+z);
                    tested++;continue;
                }
                if(family737){
                    prefix=type+"-";
                    Shot("nose",new Vector3(-8,.19f,22.8f),new Vector3(0,.07f,18.26f),32);
                    Shot("profile",new Vector3(-18,-.06f,18.6f),new Vector3(0,-.06f,18.6f),15);
                    Shot("windscreen",new Vector3(-2,1.4f,22.8f),new Vector3(0,.71f,18.92f),32);
                }
                if(!gearOnly&&!runway&&jet.stair!=null&&!jet.concorde){
                    ground.transform.position=Vector3.up*(jet.stair.Ground-.012f);
                    CheckBoarding(jet);
                    ground.transform.position=Vector3.down*7.05f;
                }
                if(gearOnly&&!seatsOnly){jet.CheckTorqueGeometry();InspectGear(jet);}
                DeckTest.Check.Run(jet,cam,gearOnly,seatsOnly);
                if(!gearOnly)jet.CheckInstalledCabin();
                tested++;
            }catch(Exception ex){
                if(!gearOnly)throw;
                failures++;
                Debug.LogError((seatsOnly?"RVFAIL seat ":"RVFAIL gear ")+type+" "+ex.Message);
            }finally{jet.Release();UnityEngine.Object.DestroyImmediate(parent);}
        }
        if(gearOnly){
            Debug.Log($"RVTEST {(seatsOnly?"seat":"gear")} checks {tested} passed, {failures} failed");
            if(failures>0||tested==0)throw new Exception(seatsOnly?"Seat sound regressions":"Gear view regressions");
        }
    }
}

// Exercise the rendered pins. Only the Unity editor harness compiles this partial.
internal sealed partial class Jet
{
    internal void CheckInstalledCabin()
    {
        InstallCabin();
        var fitted=cabin.GetComponentsInChildren<MeshRenderer>();
        if(fitted.Length==0)throw new Exception("Empty cabin "+type);
        foreach(float pixels in new[]{300f,151f,71f,1f,211f}){
            Range(pixels,false);
            if(distant||!cabin.gameObject.activeInHierarchy||
                cabin.GetComponentsInChildren<MeshRenderer>().Length!=fitted.Length)
                throw new Exception("Cabin disappeared "+type+" "+pixels);
        }
        Debug.Log("RVTEST fitted "+type+" retained "+fitted.Length+" meshes down to 1 pixel");
    }
    internal void CheckPanelC()
    {
        float z=ConcordeSystems.Pilot,f=ConcordeSystems.Floor(z);
        Vector3 P(float x,float y,float dz)=>V(x,f+y,z+dz);
        PanelState(0,0,0,0,true,true,false,"NORMAL");
        DrawInstruments(142,4876,.2f,1.5f,0,244,142,4876,244,true,.74f,120900);
        ConcordeLighting(1,true);
        CabinGlass(true);
        Studio.DetailC("deck",P(0,1.38f,-.844f),P(0,.964f,.80f),64);
        Studio.DetailC("panel",P(0,1.092f,.027f),P(0,.945f,.892f),62);
        Studio.DetailC("roof",P(.012f,1.047f,-.174f),P(0,1.8f,.12f),76);
        Studio.DetailC("stand",P(-.122f,1.28f,-.383f),P(0,.562f,.02f),62);
        Studio.DetailC("captain",DeckStation.Eye(type,0),P(-.528f,.943f,.90f),54);
        Studio.DetailC("engineer",P(.235f,1.505f,-1.18f),P(.97f,1.35f,-1.24f),76);
        CabinGlass(false);
        var probes=new System.Collections.Generic.List<MeshCollider>();
        foreach(var mf in cabin.GetComponentsInChildren<MeshFilter>()){
            if(mf.GetComponent<Renderer>().bounds.max.z<ConcordeSystems.Bulkhead)continue;
            var mc=mf.gameObject.AddComponent<MeshCollider>();
            mc.sharedMesh=mf.sharedMesh;probes.Add(mc);
        }
        var poses=System.Array.ConvertAll(serviceHandleC,t=>t?t.localRotation:Quaternion.identity);
        int errors=0;
        foreach(int angle in new[]{0,-22,27}){
            foreach(var t in serviceHandleC)if(t)t.localRotation=Quaternion.Euler(0,0,angle);
            Physics.SyncTransforms();
            int mismatch=0;
            foreach(var sw in switches){
                bool aligned=false;
                string nearest="";
                float closest=100;
                for(int i=0;i<3;i++){
                    var from=DeckStation.Eye(type,i);
                    var direction=(sw.Center-from).normalized;
                    var ray=new Ray(from,direction);
                    float limit=2.45f;
                    int id=FlightDeckPointer.Pick(this,ray,ref limit);
                    if(id<0||!switches[id].Equals(sw))continue;
                    if(!Physics.Raycast(ray,out var hit,2.45f))continue;
                    var box=new Bounds(sw.Center,sw.half*2);
                    float err=Mathf.Sqrt(box.SqrDistance(hit.point));
                    if(err<closest){closest=err;nearest=hit.collider.name;}
                    if(err<.003f){aligned=true;break;}
                }
                if(!aligned)Debug.Log("RVTEST occluded "+(++mismatch)+" "+sw.name+" "+sw.Center.ToString("F3")+" "+closest.ToString("F3")+" "+nearest);
            }
            Debug.Log("RVTEST cockpit physical centres "+(switches.Count-mismatch)+"/"+switches.Count+" angle "+angle);
            errors+=mismatch;
        }
        for(int i=0;i<poses.Length;i++)if(serviceHandleC[i])serviceHandleC[i].localRotation=poses[i];
        foreach(var probe in probes)UnityEngine.Object.DestroyImmediate(probe);
        if(errors!=0)throw new System.Exception("Concorde panel alignment failures: "+errors);
    }
    internal void CheckCabinSkinC()
    {
        int total=0,failed=0;
        foreach(var model in cabin.GetComponentsInChildren<MeshFilter>(true)){
            var matrix=root.worldToLocalMatrix*model.transform.localToWorldMatrix;
            float max=0;
            Vector3 worst=Vector3.zero;
            foreach(var v in model.sharedMesh.vertices){
                var p=matrix.MultiplyPoint3x4(v);
                float d=ConcordeSystems.Station(p.z);
                if(d<7||d>51)continue;
                total++;
                float error=Mathf.Max(Mathf.Abs(p.x)-SkinC(1,d,p.y).x,p.y-SectionC(d,4),SectionC(d,3)-p.y);
                if(error>max){max=error;worst=p;}
            }
            if(max>.0005f)Debug.Log("RVTEST outside "+(++failed)+" "+model.name+" "+max+" "+worst.ToString("F4"));
        }
        Debug.Log("RVTEST cabin vertices "+total+" crossing meshes "+failed);
        if(failed!=0)throw new Exception("Concorde cabin penetrates skin");
    }
    internal void CheckJumboWingJoints()
    {
        int count=0;
        float spread=0;
        var flex=new JetModel.WingResponse();
        foreach(float amount in new[]{-.7f,0,1.1f,2.6f,4.4f}){
            flex.left=amount*.73f;
            flex.right=amount;
            for(int stage=0;stage<3;stage++){
                Pose(stage==2?.26f:0,0,0,stage*.5f,stage==2?.83f:0,0,0,0,flex,0);
                var toRoot=root.worldToLocalMatrix;
                foreach(var joint in jumboWingJoints){
                    var a=toRoot*joint.Inboard.localToWorldMatrix;
                    var b=toRoot*joint.Outboard.localToWorldMatrix;
                    var vertices=joint.Skin.vertices;
                    for(int r=0;r<joint.InboardEdge.Length;r++){
                        var p=a.MultiplyPoint3x4(joint.InboardEdge[r]);
                        var q=b.MultiplyPoint3x4(joint.OutboardEdge[r]);
                        if(Vector3.Distance(p,vertices[3*r])>.0001f||Vector3.Distance(q,vertices[3*r+2])>.0001f||
                           Vector3.Distance(vertices[3*r+1],(p+q)*.5f)>.0001f)
                            throw new Exception("Wing skin detached from a spar under flex");
                        float width=Vector3.Distance(p,q);
                        if(width<.044f||width>.24f)throw new Exception("Wing skin joint has an inverted or stretched edge "+width);
                        spread=Mathf.Max(width,spread);
                    }
                    count++;
                }
            }
        }
        Pose(0,0,0,0,0,0,1,0,JetModel.WingResponse.Parked(type),0);
        if(count!=540)throw new Exception("Missing flexible wing joints "+count);
        Debug.Log("RVTEST wing joints "+type+" "+count+" poses, widest "+spread.ToString("F3")+" m");
    }

    internal void CheckStowedGearSilhouette()
    {
        Pose(0,0,0,0,0,0,0,0,JetModel.WingResponse.Parked(type),0);
        var temporary=new System.Collections.Generic.List<MeshCollider>();
        var visible=new System.Collections.Generic.Dictionary<string,int>();
        var locations=new System.Collections.Generic.Dictionary<string,Bounds>();
        float main=JetModel.MainStation(type),nose=JetModel.NoseStation(type);
        try{
            foreach(var filter in root.GetComponentsInChildren<MeshFilter>()){
                var r=filter.GetComponent<MeshRenderer>();
                if(!r||!r.enabled||!filter.sharedMesh||filter.sharedMesh.vertexCount<3)continue;
                var b=r.bounds;
                if(b.max.x<-(a388?8:6)||b.min.x>(a388?8:6))continue;
                if((b.max.z<main-8||b.min.z>main+7)&&(b.max.z<nose-2||b.min.z>nose+6))continue;
                var c=filter.gameObject.AddComponent<MeshCollider>();
                c.sharedMesh=filter.sharedMesh;
                temporary.Add(c);
            }
            Physics.SyncTransforms();
            void Scan(float left,float right,float back,float front,float step){
                for(float x=left;x<right;x+=step)
                for(float z=back;z<front;z+=step){
                    var ray=new Ray(root.TransformPoint(V(x,-9,z)),root.up);
                    if(!Physics.Raycast(ray,out var hit,11)||!hit.collider.transform.IsChildOf(root))continue;
                    string name=hit.collider.name;
                    string lower=name.ToLowerInvariant();
                    if(lower.Contains("door")&&!lower.Contains("jack")&&!lower.Contains("actuator"))continue;
                    if(!lower.Contains("wheel")&&!lower.Contains("axle")&&!lower.Contains("tyre")&&!lower.Contains("tire")&&
                        !lower.Contains(" ram ")&&!lower.Contains("jack")&&!lower.Contains("brace")&&!lower.Contains("bogie")&&
                        !lower.Contains("stay")&&!lower.Contains("torque")&&!lower.Contains("oleo"))continue;
                    if(lower.Contains("well")||lower.Contains("bay"))continue;
                    visible.TryGetValue(name,out int count);
                    visible[name]=count+1;
                    var p=root.InverseTransformPoint(hit.point);
                    if(locations.TryGetValue(name,out var area)){area.Encapsulate(p);locations[name]=area;}
                    else locations[name]=new Bounds(p,Vector3.zero);
                }
            }
            Scan(-7.6f,7.6f,main-8,main+6,.134f);
            Scan(-1.8f,1.8f,nose-2,nose+6,.087f);
            foreach(var found in visible)Debug.Log("RVTEST stowed exposure "+type+" "+found.Key+" = "+found.Value+
                " "+locations[found.Key].min.ToString("F3")+" to "+locations[found.Key].max.ToString("F3"));
            if(visible.Count!=0&&!JetModel.Is737(type))throw new Exception("Covered gear visible from below in the retracted state");
            Debug.Log("RVTEST stowed undercarriage "+type+" "+visible.Count+" exposed assemblies");
        }finally{
            foreach(var collider in temporary)UnityEngine.Object.DestroyImmediate(collider);
        }
    }

    internal void CheckConcordeBay()
    {
        foreach(var part in root.GetComponentsInChildren<MeshFilter>()){
            if(!part.name.StartsWith("Concorde main bay fairing ",StringComparison.Ordinal))continue;
            var matrix=root.worldToLocalMatrix*part.transform.localToWorldMatrix;
            foreach(var vertex in part.sharedMesh.vertices){
                var point=matrix.MultiplyPoint3x4(vertex);
                if(ConcordeSystems.Station(point.z)<WingLeadC(Mathf.Abs(point.x))-.002f)
                    throw new Exception("Bay fairing ahead of wing leading edge "+point.ToString("F4"));
            }
        }
        var limits=new System.Collections.Generic.Dictionary<MeshFilter,Vector3[]>();
        MeshFilter[] GearMeshes(ConcordeGear leg)=>System.Array.FindAll(
            leg.Strut.GetComponentsInChildren<MeshFilter>(),m=>leg.Side==0||!m.transform.IsChildOf(leg.Doors[1])&&
                System.Array.IndexOf(leg.SecondaryLinks,m.transform)<0);
        foreach(var leg in legsC){
            foreach(var mf in GearMeshes(leg))limits.Add(mf,mf.sharedMesh.vertices);
            foreach(var door in leg.Doors){
                var mf=door.GetComponent<MeshFilter>();limits.Add(mf,mf.sharedMesh.vertices);
            }
        }
        for(int k=0;k<=100;k++){
            float travel=k*.01f;
            NoseC=.125f*k;
            noseC.localRotation=Quaternion.Euler(NoseC,0,0);
            FitCollarC();
            for(int i=0;i<2*RingC;i++){
                float v=i<=RingC?i/(float)RingC:(2*RingC-i)/(float)RingC;
                int side=i<=RingC?1:-1;
                var edge=root.InverseTransformPoint(noseC.TransformPoint(NoseRingC(side,NoseLipC,v)-collarPivotC));
                if(Vector3.Distance(collarPointsC[i],edge)>.00002f||
                    Vector3.Distance(collarPointsC[CollarStepsC*2*RingC+i],NoseRingC(side,NoseJointC,v))>.00002f)
                    throw new Exception("Broken nose joint "+NoseC);
                for(int j=i;j<CollarStepsC*2*RingC;j+=2*RingC)
                    if(collarPointsC[j].z<=collarPointsC[j+2*RingC].z)throw new Exception("Nose folds back "+NoseC);
            }
            GearPoseC(travel,.02f);
            foreach(var leg in legsC){
                if(leg.Side==0){
                    if(k==0){
                        foreach(var mf in GearMeshes(leg)){
                            var transform=root.worldToLocalMatrix*mf.transform.localToWorldMatrix;
                            foreach(var v in limits[mf]){
                                var p=transform.MultiplyPoint3x4(v);
                                float d=ConcordeSystems.Station(p.z);
                                if(Mathf.Abs(p.x)>BayHalfC||p.y<BellyC(d,Mathf.Abs(p.x))+.019f||
                                   p.y>-.66f||d<BayFrontC||d>BayAftC)
                                    throw new Exception("Nose gear exceeds bay "+mf.name+" "+p.ToString("F4"));
                            }
                        }
                    }
                    continue;
                }
                if(k==0||k==100){
                    if(Quaternion.Angle(leg.Doors[0].localRotation,Quaternion.identity)>.05f)
                        throw new Exception("Main door not seated");
                    if(k==0){
                        var rotation=Quaternion.Inverse(root.rotation)*leg.Doors[1].rotation;
                        var position=root.InverseTransformPoint(leg.Doors[1].position);
                        if(Quaternion.Angle(rotation,Quaternion.identity)>.05f||
                            Vector3.Distance(position,leg.SecondarySeat)>.0001f)
                            throw new Exception("Secondary door not seated");
                    }
                }
                foreach(var door in leg.Doors){
                    var matrix=root.worldToLocalMatrix*door.localToWorldMatrix;
                    foreach(var p in limits[door.GetComponent<MeshFilter>()]){
                        var point=matrix.MultiplyPoint3x4(p);
                        if(point.x*leg.Side<.001f)throw new Exception("Door crossed centreline "+k);
                        if(door==leg.Doors[1]&&point.x*leg.Side>OuterC+.015f)
                            throw new Exception("Secondary door extended outside the wing shoulder "+k);
                    }
                }
                var inside=leg.Doors[0].worldToLocalMatrix*root.localToWorldMatrix;
                var outside=leg.Doors[1].worldToLocalMatrix*root.localToWorldMatrix;
                foreach(var mf in GearMeshes(leg)){
                    var matrix=root.worldToLocalMatrix*mf.transform.localToWorldMatrix;
                    foreach(var v in limits[mf]){
                        var q=matrix.MultiplyPoint3x4(v);
                        float x=q.x*leg.Side;
                        for(int door=0;door<2;door++){
                            var seat=door==0?leg.Doors[0].localPosition:leg.SecondarySeat;
                            var local=(door==0?inside:outside).MultiplyPoint3x4(q)+seat;
                            float lateral=leg.Side*local.x,station=ConcordeSystems.Station(local.z);
                            if(station<BayFrontAtC(lateral)||station>MainRearC)continue;
                            if(lateral<(door==0?KeelC:BreakC)||lateral>(door==0?BreakC:OuterC))continue;
                            float separation=local.y-BaySkinC(lateral);
                            if(separation>-.002f&&separation<.035f)
                                throw new Exception("Main door contact "+door+" "+mf.name+" "+k+" "+q.ToString("F4"));
                        }
                        float d=ConcordeSystems.Station(q.z);
                        if(q.y>BaySkinC(x)&&d<BayFrontAtC(x)-.002f)
                            throw new Exception("Gear crossed front jamb "+k+" "+mf.name+" "+q.ToString("F4")+" by "+(BayFrontAtC(x)-d).ToString("F4"));
                        if(x<KeelC||q.y>BayRoofC||Mathf.Abs(q.z-ConcordeSystems.MainZ)>1.60f||
                           (x>OuterC&&q.y>BaySkinC(OuterC))||k==0&&q.y<BaySkinC(x)+.046f)
                            throw new Exception("Gear exceeds bay "+k+" "+mf.name+" "+q.ToString("F4"));
                    }
                }
            }
        }
        NoseC=0;
        FitCollarC();
        for(int k=0;k<=100;k++){
            VisorC=k*.01f;SlideVisorC();
            if(!visorC.gameObject.activeSelf)continue;
            for(int j=0;j<exposedC.Length;j+=5){
                var point=collarPivotC+exposedC[j];
                float d=ConcordeSystems.Station(point.z);
                if(d<6.159f||d>8.341f||
                    (point.y<SectionC(d,4)&&Mathf.Abs(point.x)<SkinC(1,d,point.y).x))
                    throw new Exception("Visor inside shell "+k);
            }
        }
        Debug.Log("RVTEST nose and visor 101 stations both seams, folding and slot");
        Debug.Log("RVTEST Concorde main gear 101 stations, stowed wheel bounds, doors seated");
    }
    internal void ShowTestCabin(bool show)=>cabin.gameObject.SetActive(show);
    internal void CheckForebody()
    {
        int samples=0;
        for(int i=0;i<=300;i++){
            float d=i*.01f;
            for(int j=-7;j<=7;j++){
                float t=j*Mathf.PI/14;
                Vector3 Point(int side){
                    if(JetModel.Is737(type))return Skin(side,21.06f-d,t);
                    if(concorde)return SkinC(side,d,Mathf.Lerp(SectionC(d,2),SectionC(d,j>=0?4:3),Mathf.Abs(Mathf.Sin(t))));
                    if(neo&&!a333&&!a388)return AirbusForwardSkin(side,21.06f-d,t);
                    return DomePoint(side,d,t);
                }
                Vector3 p=Point(1),q=Point(-1);
                q.x=-q.x;
                if(!(p.sqrMagnitude>0&&p.x>=-.00001f&&Mathf.Abs(p.z-TipStation+d)<.0002f&&
                    (p-q).sqrMagnitude<1e-8f))
                    throw new System.Exception("forebody "+type+" at "+d+" "+p+" vs "+q);
                samples++;
            }
        }
        Debug.Log("RVTEST nose symmetry "+type+" "+samples);
    }
    internal float TipStation=>jumbo?JumboZ(0):a388?Airbus380.Z(0):concorde?ConcordeSystems.Z(0):
        b777?Z777(0):b767?Z763(0):sevenFiftySeven?Z757(0):dreamliner?Boeing789.Z(0):a333?Airbus333.Z(0):21.06f;
    internal Vector3 LegReference(bool front){
        if(dreamliner){
            foreach(var g in legs789)if(g.Side==(front?0:-1))return g.Wheel;
        }else if(b777){
            foreach(var g in trucks77w)if(g.Side==(front?0:-1))return g.Wheel;
        }else{
            foreach(var g in legs757)if(g.Side==(front?0:-1))return g.WheelCenter;
        }
        throw new Exception("unsupported view");
    }
    internal void CheckTorqueGeometry()
    {
        if(!sevenFiftySeven&&!b767&&!b777&&!dreamliner)return;
        var ends=new System.Collections.Generic.Dictionary<Transform,Vector3[]>();
        Vector3 End(Transform part,int n,bool fork=false){
            if(!ends.TryGetValue(part,out var v)){
                var points=part.GetComponent<MeshFilter>().sharedMesh.vertices;
                // Fork pin rods have 16 sides, two centres and four vertices per side.
                v=fork?new[]{(points[0]+points[1])*.5f,(points[66]+points[67])*.5f}:new[]{points[0],points[1]};
                ends.Add(part,v);
            }
            return part.localPosition+part.localRotation*Vector3.Scale(part.localScale,v[n]);
        }
        int count=0;
        float max=0;
        void Same(Vector3 p,Vector3 q,string name){
            float gap=(p-q).magnitude;
            if(!(gap<.0002f))throw new Exception(name+" gap "+gap+" "+p+" "+q);
            max=Mathf.Max(max,gap);
        }
        void Pair(Transform top,Transform bottom,Vector3 a,Vector3 b,float length){
            var elbow=End(top,1,true);
            Same(End(top,0,true),a,top.name);
            Same(elbow,End(bottom,0,true),bottom.name);
            Same(End(bottom,1,true),b,bottom.name);
            if(Mathf.Abs((a-elbow).magnitude-length)>.0002f||Mathf.Abs((b-elbow).magnitude-length)>.0002f||
                elbow.z>=Mathf.Min(a.z,b.z))throw new Exception("inverted or stretched fork "+top.name);
            count++;
        }
        float minSpace=1;
        void BeamTop(Transform lower,Transform truck,float roof,float radius){
            var pin=lower.parent.TransformPoint(End(lower,1,true));
            float gap=truck.InverseTransformPoint(pin).y-roof-radius;
            if(!(gap>.004f))throw new Exception("hidden lower pin "+truck.name+" "+gap);
            minSpace=Mathf.Min(minSpace,gap);
        }
        void Ram(Transform[] pair,Vector3 a,Vector3 b){
            Same(End(pair[0],0),a,pair[0].name);
            Same(End(pair[1],0),b,pair[1].name);
            Same(End(pair[1],1),a,pair[1].name);
            var v=End(pair[0],1)-a;
            if(v.magnitude<.001f||v.magnitude>(a-b).magnitude||
                Vector3.Dot(v.normalized,(b-a).normalized)<.99999f)throw new Exception(pair[0].name+" ram alignment");
        }
        for(int load=-1;load<=1;load++)for(int i=0;i<=100;i++){
            float travel=i*.01f;
            if(dreamliner){
                foreach(var g in legs789)g.Compression[0]=g.Compression[1]=load<0?-.13f:load*.269f;
                PoseGear789(travel,0);
                foreach(var g in legs789){
                    var a=g.Wheel-g.Pivot+V(0,.929f,-.297f);
                    var b=g.Barrel.localPosition+V(0,type==Airliner.B78X&&g.Side!=0?.46f:.394f,-.248f);
                    Pair(g.Upper,g.Lower,a,b,Fork789);
                    if(g.Side!=0)BeamTop(g.Lower,g.Truck,.3015f,.056f);
                    if(g.SemiLever!=null)Ram(g.SemiLever,g.Wheel-g.Pivot+V(g.Side*.066f,1.074f,.088f),
                        g.Barrel.localPosition+g.Truck.localRotation*V(g.Side*.061f,.145f,.574f));
                }
            }else if(b777){
                foreach(var g in trucks77w)g.Compression[0]=g.Compression[1]=g.Compression[2]=load<0?-.17f:load*.26f;
                PoseGear77w(travel,0);
                foreach(var g in trucks77w){
                    Pair(g.UpperLink,g.LowerLink,g.Wheel-g.Pivot+V(0,.974f,-.353f),
                        g.Oleo.localPosition+V(0,.427f,-.276f),Fork777);
                    if(g.Side!=0)BeamTop(g.LowerLink,g.Bogie,.3095f,.069f);
                    if(g.Lever){
                        Same(End(g.Lever,0),g.LeverLug-g.Pivot,"777 barrel");
                        Same(End(g.Lever,1),End(g.Rod,0),"777 piston");
                        Same(End(g.Rod,1),g.Oleo.localPosition+g.Bogie.localRotation*V(0,.365f,1.06f),"777 truck");
                    }
                }
            }else{
                foreach(var g in legs757)g.Stroke=load<0?-.16f:load*.20f;
                PoseGear757(travel,0);
                foreach(var g in legs757){
                    Pair(g.Links[0],g.Links[1],g.WheelCenter+V(0,.786f,-.228f)-g.Trunnion,
                        g.Slide.localPosition+V(0,.333f,-.209f),Fork757);
                    if(g.Side!=0)BeamTop(g.Links[1],g.Truck,.1825f,.049f);
                    Ram(g.Actuator,g.RamAnchor,g.Trunnion+g.Arm.localRotation*(g.ActuatorLug-g.Trunnion));
                }
            }
        }
        if(count!=909)throw new Exception("missing legs");
        if(dreamliner){
            foreach(var g in legs789)g.Compression[0]=g.Compression[1]=0;
            PoseGear789(1,0);
        }else if(b777){
            foreach(var g in trucks77w)g.Compression[0]=g.Compression[1]=g.Compression[2]=0;
            PoseGear77w(1,0);
            int tested=0;
            for(int i=0;i<10;i++){
                if(!entry77w[i])continue;
                Vector3 prev=Vector3.zero;
                for(int k=21;k<=100;k++){
                    PoseEntry77w(i,k*.01f);
                    var crank=link77w[i];
                    var elbow=End(crank,1);
                    Same(doorPivot77w[i],End(crank,0),"777 door root");
                    var pin=entry77w[i].localPosition+entry77w[i].localRotation*DoorPin77w(ExitSide777(i));
                    foreach(int side in new[]{-1,1}){
                        var link=side<0?doorLower77w[i]:doorUpper77w[i];
                        var rise=side*Vector3.up*.092f;
                        Same(End(link,0),elbow+rise,"777 door carrier");
                        Same(End(link,1),pin+rise,"777 door pin");
                    }
                    if(k>21&&Vector3.Distance(prev,elbow)>.124f)throw new Exception("777 elbow flip "+i+" "+k);
                    prev=elbow;tested++;
                }
                PoseEntry77w(i,0);
            }
            if(tested<640)throw new Exception("777 doors");
            Debug.Log("RVTEST door geometry "+type+" "+tested);
        }else{
            foreach(var g in legs757)g.Stroke=0;
            PoseGear757(1,0);
        }
        Debug.Log("RVTEST torque "+type+" "+count+" maxGap_mm "+(max*1000).ToString("F4")+" minTrunnionClear_mm "+(minSpace*1000).ToString("F2"));
    }
}
