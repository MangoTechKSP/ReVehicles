using UnityEngine;

// Owned by the existing PartModule. Only the active aircraft may play a cue.
public sealed partial class RVJet
{
    [KSPField(isPersistant=true, guiActive=true, guiName="Aural warnings")]
    [UI_Toggle(enabledText="On",disabledText="Off")]
    public bool auralWarnings=true;
    AudioSource warningSpeaker;
    AudioClip stallSample,gearSample;
    WarningSignal.Cue sounding;
    bool audioUnavailable;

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
            Destroy(warningSpeaker);
        }
        if(stallSample)Destroy(stallSample);
        if(gearSample)Destroy(gearSample);
    }
    void UpdateWarnings(bool allowed)
    {
        float gain=Mathf.Clamp01(GameSettings.SHIP_VOLUME)*(walk.Active?.32f:.15f);
        var cue=WarningSignal.Select(alert,airbus,allowed&&!audioUnavailable,
            !auralWarnings||gain<=0,FlightDriver.Pause||Time.timeScale<=0);
        if(cue==WarningSignal.Cue.Silence){SilenceWarnings();return;}
        if(!warningSpeaker){
            warningSpeaker=gameObject.AddComponent<AudioSource>();
            warningSpeaker.playOnAwake=false;
            warningSpeaker.spatialBlend=0;
            warningSpeaker.dopplerLevel=0;
            warningSpeaker.loop=true;
        }
        warningSpeaker.volume=gain;
        if(sounding==cue&&warningSpeaker.isPlaying)return;
        SilenceWarnings();
        bool stall=cue==WarningSignal.Cue.Cricket||cue==WarningSignal.Cue.Shaker;
        var sample=stall?stallSample:gearSample;
        if(!sample){
            var pcm=WarningSignal.Samples(cue);
            sample=AudioClip.Create("ReVehicles "+cue,pcm.Length,1,WarningSignal.Rate,false);
            if(!sample||!sample.SetData(pcm,0)){
                if(sample)Destroy(sample);
                audioUnavailable=true;
                Debug.LogWarning("[ReVehicles] Audio clip unavailable. Visual warnings remain active.");
                return;
            }
            if(stall)stallSample=sample;else gearSample=sample;
        }
        warningSpeaker.clip=sample;
        warningSpeaker.Play();
        sounding=cue;
    }
}
