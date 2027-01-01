using UnityEngine;

// 1L is the serviced passenger door. The free camera follows the steps.
// Stock FlightEVA alone handles roster changes, suit choice and spawning.
public sealed partial class RVJet
{
    PassengerStair route1L;
    Transform boardingPortC,previousPortC;
    int travellerC;
    float nextDepartureC;
    bool Doorway1L=>route1L!=null&&walk.Active&&walk.Seat<0&&route1L.InDoor(walk.Eye.x,walk.Eye.z);
    bool FlightEgressC=>route1L!=null&&HighLogic.LoadedSceneIsFlight&&vessel&&part&&model&&
        walk.Active&&walk.Seat<0&&!panel&&!tutorialVisible&&!FlightDriver.Pause&&!vessel.packed&&
        !ReVehiclesBridge.OtherUIBusy&&OwnsActiveCommand();
    bool ReadyForStairsC=>!engine&&gear>.99f&&!retract&&!vessel.Splashed&&grounded&&contact&&
        vessel.srfSpeed<.12&&vessel.ActionGroups[KSPActionGroup.Brakes]&&CanOpen()&&!SlidesOut;
    void RemovePortC()
    {
        if(boardingPortC){
            if(part&&part.airlock==boardingPortC)part.airlock=previousPortC;
            boardingPortC.gameObject.SetActive(false);
            Destroy(boardingPortC.gameObject);
        }
        boardingPortC=previousPortC=null;
    }
    void AttachPortC()
    {
        if(boardingPortC)return;
        var hatch=new GameObject("1L mobile stair boarding point");
        hatch.transform.SetParent(model,false);
        hatch.layer=21; // KSP Part Triggers
        hatch.tag="Airlock";
        boardingPortC=hatch.transform;
        boardingPortC.localPosition=new Vector3(-route1L.Foot-.22f,route1L.Ground+.63f,route1L.DoorZ);
        boardingPortC.localRotation=Quaternion.LookRotation(Vector3.right,Vector3.up);
        var trigger=hatch.AddComponent<BoxCollider>();
        trigger.isTrigger=true;
        trigger.size=new Vector3(1.1f,1.34f,.74f);
        previousPortC=part.airlock;
        part.airlock=boardingPortC;
    }
    void PassengerServicesC(Jet jet)
    {
        if(FlightDriver.Pause)return;
        route1L=jet.stair;
        if(route1L==null)return;
        bool walking=walk.Active&&walk.Seat<0;
        var eye=walk.Eye;
        if(jet.concorde){
            jet.cabinC.Tick(Time.deltaTime,walking,eye.x,eye.z);
            if(walk.Active)jet.UpdateRoomPoseC();
        }else if(jet.HasForwardLav)jet.UpdateLav9(Time.deltaTime,walking,eye);
        jet.SetMobileStairsC((entryMask&1)!=0&&ReadyForStairsC,SlidesOut);
        if(route1L.Deployed)AttachPortC();
        else{
            if(boardingPortC)RemovePortC();
            if(walking&&route1L.Outside(eye.x,eye.z))walk.ReturnToAisleC();
        }
    }
    bool GuardDoorC()
    {
        if(!Doorway1L)return false;
        ScreenMessages.PostScreenMessage(RVText.T("Go back inside before closing 1L."),3);
        return true;
    }
    bool StepOffC=>FlightEgressC&&route1L.AtFoot(walk.Eye.x,walk.Eye.z);
    void DrawEgressC()
    {
        if(!FlightEgressC)return;
        var p=walk.Eye;
        if(Mathf.Abs(p.z-route1L.DoorZ)>.54f)return;
        bool previous=GUI.enabled;
        GUI.enabled=previous&&walk.CanPoint&&Application.isFocused;
        if(StepOffC){
            int count=part.protoModuleCrew.Count;
            if(travellerC>=count||travellerC<0)travellerC=0;
            float w=Mathf.Min(Screen.width-10,496),x=(Screen.width-w)*.5f,y=Screen.height-108;
            GUI.Box(new Rect(x,y,w,70),count==0?RVText.T("No crew on board. Walk back up or return to the cabin."):
                part.protoModuleCrew[travellerC].name);
            if(count>0){
                if(GUI.Button(new Rect(x+6,y+32,w*.22f,30),RVText.T("Next crew")))travellerC=(travellerC+1)%count;
                if(GUI.Button(new Rect(x+w*.24f,y+32,w*.33f,30),RVText.T("Go EVA"))){
                    RequestEvaC();
                    GUI.enabled=previous;
                    return;
                }
            }
            if(GUI.Button(new Rect(x+w*.59f,y+32,w*.39f,30),RVText.T("Return to cabin")))walk.ReturnToAisleC();
        }else if(p.x>route1L.StartX-.94f&&p.x<.32f){
            float w=Mathf.Min(470,Screen.width-12);
            string hint=engine?"Shut down, set idle and wait for N1 to stop.":
                !vessel.ActionGroups[KSPActionGroup.Brakes]?"Set brakes for passenger stairs.":
                SlidesOut?"Service the evacuation slides first":!ReadyForStairsC?
                "Wait for full stop and idle power.":!Requested(0)?"Click 1L. Walk left when the stairs arrive.":
                !boardingPortC?"Wait for the door to open.":"Walk out through 1L and down the stairs.";
            float x=(Screen.width-w)*.5f;
            GUI.Box(new Rect(x,Screen.height-71,w,32),RVText.T(hint));
            if(!engine&&vessel.srfSpeed<.12&&!SlidesOut){
                if(!vessel.ActionGroups[KSPActionGroup.Brakes]){
                    GUI.enabled=GUI.enabled&&vessel.IsControllable&&!InputLockManager.IsLocked(ControlTypes.GROUP_BRAKES);
                    if(GUI.Button(new Rect(x,Screen.height-104,w,29),RVText.T("Set parking brake")))
                        vessel.ActionGroups.SetGroup(KSPActionGroup.Brakes,true);
                }else{
                    GUI.enabled=GUI.enabled&&(Requested(0)||CanOpen());
                    if(GUI.Button(new Rect(x,Screen.height-104,w,29),RVText.T(Requested(0)?"Close 1L":"Open 1L")))ToggleEntry(0);
                }
            }
        }
        GUI.enabled=previous;
    }
    bool ServiceBoxC(Vector2 p)
    {
        if(p.y<Screen.height-108||p.y>=Screen.height-32||Mathf.Abs(p.x-Screen.width*.5f)>=248||!FlightEgressC)return false;
        var eye=walk.Eye;
        return route1L.AtFoot(eye.x,eye.z)||Mathf.Abs(eye.z-route1L.DoorZ)<=.54f&&eye.x>route1L.StartX-.94f&&eye.x<.32f;
    }
    void RequestEvaC()
    {
        if(!StepOffC||!Requested(0)||!ReadyForStairsC||!boardingPortC||part.airlock!=boardingPortC||
            !FlightEVA.fetch||travellerC<0||travellerC>=part.protoModuleCrew.Count||
            !Application.isFocused||Time.unscaledTime<nextDepartureC)return;
        nextDepartureC=Time.unscaledTime+1;
        var crew=part.protoModuleCrew[travellerC];
        void Refuse(string message)=>ScreenMessages.PostScreenMessage(RVText.T(message),4);
        var rules=GameVariables.Instance;
        bool unlocked=rules.UnlockedEVA(ScenarioUpgradeableFacilities.GetFacilityLevel(SpaceCenterFacility.AstronautComplex));
        if(crew==null||crew.inactive||crew.type==ProtoCrewMember.KerbalType.Tourist||
            crew.rosterStatus!=ProtoCrewMember.RosterStatus.Assigned||part.NoAutoEVA||
            !rules.EVAIsPossible(unlocked,vessel)||InputLockManager.IsLocked(ControlTypes.EVA_INPUT)){
            Refuse("EVA unavailable. Check crew, facility and controls.");return;
        }
        var up=model.up;
        var outside=boardingPortC.position-model.right*.48f;
        if(!Physics.Raycast(outside+up*.38f,-up,out RaycastHit hit,1.38f,1<<15,QueryTriggerInteraction.Ignore)||
            hit.distance<.70f||Vector3.Dot(hit.normal,up)<.94f||
            Physics.CheckCapsule(hit.point+up*.34f,hit.point+up*1.15f,.29f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)||
            FlightEVA.HatchIsObstructedMore(part,boardingPortC)||FlightEVA.hatchInsideFairing(part)){
            Refuse("No clear ground at the bottom of the stairs.");return;
        }
        var actor=FlightEVA.fetch.spawnEVA(crew,part,boardingPortC,false);
        if(actor)walk.Close(true);
        else if(walk.Active)Refuse("EVA was declined. Crew transfer stays under KSP control.");
    }
}
