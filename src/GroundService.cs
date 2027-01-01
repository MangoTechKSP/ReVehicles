using UnityEngine;

public sealed partial class RVJet
{
    // Entry bit assignments match JetModel.EntryNames. Boarding never arms
    // evacuation equipment. A deployed unit requires explicit ground service.
    [KSPField(isPersistant=true)] public int slideMask;
    bool services,lightPage;
    int slideSelection;
    string serviceNote="",airportCode="";
    Vector2 panelScroll;
    bool SlidesOut=>slideMask!=0;
    int WingExitMask=>Is388?(1<<5)|(1<<8)|(1<<11)|(1<<14):Is772?0xa0:Is777?0x120:IsJumbo?0x90:Is757Long?0xf00:Is762?0x30:Is767?0xf0:0;
    bool WingSlides=>(slideMask&WingExitMask)!=0;
    float LeafTravel(int k)
    {
        if(Is388)return entryPosition388[k];
        switch(k){
            case 0:return doorL1;case 1:return doorL2;case 2:return doorR1;case 3:return doorR2;
            case 4:return doorL3;case 5:return doorL4;case 6:return doorL5;
            case 7:return doorR3;
            case 8:return Is757Long?overwing753L1:doorR4;
            case 9:return Is757Long?overwing753L2:doorR5;
            case 10:return overwing753R1;case 11:return overwing753R2;
            default:return 0;
        }
    }
    string SlideBlock()
    {
        if(!vessel||vessel.packed||!contact||!grounded||vessel.srfSpeed>=.1||gear<.999f||retract)
            return "Park on the ground with the landing gear down.";
        if(!vessel.ActionGroups[KSPActionGroup.Brakes])return "Set the parking brake.";
        if(engine||spool>=.02f||(IsTwinBoeing&&(spool757L>=.02f||spool757R>=.02f))||vessel.ctrlState.mainThrottle>=.01f)return "Stop engines and close throttle.";
        if(UseAirstairs&&(slideSelection&1)!=0)return "Stow and deselect the integral stairs first.";
        if((slideSelection&WingExitMask)!=0&&
            (spoiler>.001f||spoilers||Mathf.Abs(surfaceRoll)>.01f))
            return "Retract spoilers and centre the controls for the wing exits.";
        return null;
    }
    void RestoreSlides(Jet jet)
    {
        slideMask&=Is388?65535:jet.concorde?63:jet.jumbo?1023:IsTwinBoeing?ExitMask757:15;
        if(!HighLogic.LoadedSceneIsFlight||gear<.999f||retract)slideMask=0;
        if(!SlidesOut)return;
        for(int i=0;i<entryNames.Length;i++)if(LeafTravel(i)<.985f)slideMask&=~(1<<i);
        if(!SlidesOut)return;
        entryMask|=slideMask;
        open=true;engine=false;retract=false;
        if(aircraft==Airliner.A319&&(slideMask&1)!=0)airstairs=false;
        if(WingSlides){spoilers=false;spoiler=0;}
        jet.EvacRestore(slideMask);
    }
    [KSPEvent(guiActive=true,guiName="Ground services / slides")]
    public void OpenServices(){panel=true;services=true;lightPage=false;panelScroll=Vector2.zero;}
    void ServicePanel()
    {
        GUILayout.Label(RVText.T("DEPARTURE"));
        GUILayout.Label(GateStatus);
        GUILayout.BeginHorizontal();
        airportCode=GUILayout.TextField(airportCode,4,GUILayout.Width(71));
        if(GUILayout.Button(RVText.T("ReCivil airports"))){
            if(OpenDepartureDesk(airportCode,out serviceNote))panel=false;
        }
        GUILayout.EndHorizontal();
        GUILayout.Label(RVText.T("EMERGENCY SLIDES"));
        GUILayout.Label(RVText.T("Open the required exits first. Select only clear exits. Boarding leaves slides stowed."));
        for(int i=0;i<entryNames.Length;i++){
            if(i%5==0)GUILayout.BeginHorizontal();
            int bit=1<<i;
            bool outNow=(slideMask&bit)!=0;
            if(GUILayout.Button(entryNames[i]+(outNow?" OUT":(slideSelection&bit)!=0?" *":""))&&!outNow)
                slideSelection^=bit;
            if(i%5==4||i+1==entryNames.Length)GUILayout.EndHorizontal();
        }
        if(GUILayout.Button(RVText.T("Deploy selected slides"))){
            string block=SlideBlock();
            if(block==null&&slideSelection==0)block="Choose one or more exits.";
            for(int i=0;block==null&&i<entryNames.Length;i++){
                if((slideSelection&(1<<i))!=0&&(!Requested(i)||LeafTravel(i)<.985f))
                    block="Open "+entryNames[i]+" fully before deployment.";
            }
            if(block==null){
                slideMask|=slideSelection;slideSelection=0;
                serviceNote="Exits locked open. Service slides before departure.";
            }else serviceNote=block;
        }
        if(SlidesOut&&GUILayout.Button(RVText.T("Ground crew | remove and repack"))){
            string block=SlideBlock();
            if(block==null&&Airframe.Find(model,out var jet)){
                jet.EvacPose(0,0);slideMask=slideSelection=0;
                serviceNote="Slides repacked. Close doors before engine start.";
            }else serviceNote=block;
        }
        if(!string.IsNullOrEmpty(serviceNote))GUILayout.Label(RVText.T(serviceNote));
    }
}
