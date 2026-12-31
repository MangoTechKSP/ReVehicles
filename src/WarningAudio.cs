using UnityEngine;

// Owned by the existing PartModule. Only the active aircraft may play a cue.
public sealed partial class RVJet
{
    [KSPField(isPersistant=true, guiActive=true, guiName="Aural warnings")]
    [UI_Toggle(enabledText="On",disabledText="Off")]
    public bool auralWarnings=true;
    AudioSource warningSpeaker;
    readonly AudioClip[] warningSamples=new AudioClip[(int)WarningSignal.Cue.ConcordeBuzzer+1];
    WarningSignal.Cue sounding;
    bool audioUnavailable;
    string acknowledgedConcordeAlert,acknowledged388;

    void Acknowledge388()
    {
        if(alert=="STALL"||alert=="OVERSPEED"||alert=="GEAR")return;
        acknowledged388=alert;
        SilenceWarnings();
    }

    void AcknowledgeConcordeWarning(int channel)
    {
        int active=ConcordeAlertIndex(alert);
        if(channel!=active||alert=="STALL"||alert=="OVERSPEED"||alert=="GEAR")return;
        acknowledgedConcordeAlert=alert;
        SilenceWarnings();
    }

    internal static int ConcordeAlertIndex(string value)
    {
        switch(value){
            case "VISOR": return 0;
            case "NOSE": return 1;
            case "GEAR": return 2;
            case "STALL": return 3;
            case "OVERSPEED": return 4;
            case "CABIN ALT": return 5;
            case "HYD PRESS": return 6;
            case "DOOR": return 7;
            case "ELEC": return 8;
            case "ENG SHUTDOWN": return 9;
            case "AIR": return 10;
            case "STRUCTURAL": return 11;
            default: return -1;
        }
    }

    void SilenceWarnings()
    {
        if(warningSpeaker&&sounding!=WarningSignal.Cue.Silence)warningSpeaker.Stop();
        sounding=WarningSignal.Cue.Silence;
    }
    void DisposeWarnings()
    {
        SilenceWarnings();
        if(warningSpeaker){
            warningSpeaker.clip=null;
            if(IsConcorde||Is388)Destroy(warningSpeaker.gameObject);
            else Destroy(warningSpeaker);
        }
        foreach(var sample in warningSamples)if(sample)Destroy(sample);
    }
    void UpdateWarnings(bool allowed)
    {
        if(IsConcorde&&acknowledgedConcordeAlert!=alert)acknowledgedConcordeAlert=null;
        if(Is388&&acknowledged388!=alert)acknowledged388=null;
        float gain=Mathf.Clamp01(GameSettings.SHIP_VOLUME)*(IsConcorde?(walk.Active?.54f:.047f):(walk.Active?.32f:.15f));
        bool muted=!auralWarnings||gain<=0||IsConcorde&&acknowledgedConcordeAlert==alert||Is388&&acknowledged388==alert;
        bool paused=FlightDriver.Pause||Time.timeScale<=0;
        var cue=WarningSignal.Select(alert,airbus,allowed&&!audioUnavailable,muted,paused,IsConcorde);
        if(Is388&&allowed&&!audioUnavailable&&!muted&&!paused&&(alert=="OVERSPEED"||alert=="ENG SHUTDOWN"))
            cue=WarningSignal.Cue.Chime;
        if(cue==WarningSignal.Cue.Silence){SilenceWarnings();return;}
        if(!warningSpeaker){
            if(IsConcorde){
                if(!model)return;
                warningSpeaker=ConcordeSpeaker("Concorde flight deck warning sounder",
                    new Vector3(0,1.24f,ConcordeSystems.Pilot+.51f),1,30,true);
                warningSpeaker.minDistance=1.30f;
            }else if(Is388){
                if(!model)return;
                warningSpeaker=ConcordeSpeaker("A380 instrument panel warning sounder",
                    new Vector3(.154f,1.035f,Airbus380.Z(3.87f)),1.05f,31,true);
                warningSpeaker.minDistance=1.25f;
            }else{
                warningSpeaker=gameObject.AddComponent<AudioSource>();
                warningSpeaker.spatialBlend=0;
            }
            warningSpeaker.playOnAwake=false;
            warningSpeaker.dopplerLevel=0;
            warningSpeaker.loop=true;
        }
        if(IsConcorde){
            warningSpeaker.transform.localPosition=cue==WarningSignal.Cue.Shaker?
                new Vector3(-.655f,.24f,ConcordeSystems.Pilot+.44f):new Vector3(0,1.24f,ConcordeSystems.Pilot+.51f);
        }
        warningSpeaker.volume=gain;
        if(sounding==cue&&warningSpeaker.isPlaying)return;
        SilenceWarnings();
        var sample=warningSamples[(int)cue];
        if(!sample){
            var pcm=WarningSignal.Samples(cue);
            sample=AudioClip.Create("ReVehicles "+cue,pcm.Length,1,WarningSignal.Rate,false);
            if(!sample||!sample.SetData(pcm,0)){
                if(sample)Destroy(sample);
                audioUnavailable=true;
                Debug.LogWarning("[ReVehicles] Audio clip unavailable. Visual warnings remain active.");
                return;
            }
            warningSamples[(int)cue]=sample;
        }
        warningSpeaker.clip=sample;
        warningSpeaker.Play();
        sounding=cue;
    }
}
