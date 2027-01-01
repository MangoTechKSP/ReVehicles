using UnityEngine;

public sealed partial class RVJet
{
    [KSPField(isPersistant=true,guiName="Concorde sound effects",guiActive=false)]
    [UI_Toggle(enabledText="On",disabledText="Off")] public bool concordeSound=true;
    readonly AudioClip[] concordeClips=new AudioClip[(int)ConcordeAcoustics.Layer.Cushion+1];
    readonly AudioSource[,] olympusSound=new AudioSource[4,3];
    AudioSource concordeAir,concordePump,concordeMechanical,concordeControls;
    AudioLowPassFilter concordeCabinFilter;
    float lastSoundGearC,lastSoundNoseC,lastInnerDoorC;
    readonly float[] lastSoundExitC=new float[6];
    bool soundPrimedC;

    AudioClip ConcordeClip(ConcordeAcoustics.Layer layer)
    {
        int channel=(int)layer;
        if(concordeClips[channel])return concordeClips[channel];
        var data=ConcordeAcoustics.Build(layer);
        var clip=AudioClip.Create("Concorde "+layer,data.Length,1,ConcordeAcoustics.Rate,false);
        clip.SetData(data,0);
        concordeClips[channel]=clip;
        return clip;
    }

    AudioSource ConcordeSpeaker(string name,Vector3 position,float spatial,float range,bool loop)
    {
        var node=new GameObject(name);
        node.transform.SetParent(model,false);
        node.transform.localPosition=position;
        var speaker=node.AddComponent<AudioSource>();
        speaker.playOnAwake=false;speaker.loop=loop;speaker.spatialBlend=spatial;speaker.dopplerLevel=.26f;
        speaker.rolloffMode=AudioRolloffMode.Logarithmic;speaker.minDistance=4; speaker.maxDistance=range;
        speaker.priority=115;speaker.volume=0;
        return speaker;
    }

    void SetConcordeLoop(AudioSource source,ConcordeAcoustics.Layer layer,float volume,float pitch,float dt)
    {
        source.volume=Mathf.MoveTowards(source.volume,volume,dt*1.65f);
        source.pitch=pitch;
        if(!source.isPlaying&&volume>.001f){
            source.clip=ConcordeClip(layer);
            source.Play();
        }else if(source.isPlaying&&source.volume<=.0001f)source.Stop();
    }

    void UpdateConcordeSound(Jet jet)
    {
        if(!concordeSound||FlightDriver.Pause||!Application.isFocused||vessel.packed){
            StopConcordeAudio();
            return;
        }
        double range=FlightGlobals.ActiveVessel?Vector3d.Distance(vessel.GetWorldPos3D(),FlightGlobals.ActiveVessel.GetWorldPos3D()):0;
        if(range>1700){StopConcordeAudio();return;}
        bool inside=walk.Active&&vessel==FlightGlobals.ActiveVessel;
        float gain=Mathf.Clamp01(GameSettings.SHIP_VOLUME);
        if(gain<.001f){StopConcordeAudio();return;}
        float dt=Time.unscaledDeltaTime,wind=Mathf.Clamp01(quadCas/360);
        for(int i=0;i<4;i++){
            float spoolFraction=jet.jumboN1[i];
            if(!olympusSound[i,0]&&spoolFraction>.042f){
                float x=ConcordeSystems.Arm(i)*(i<2?-1:1);
                var inlet=new Vector3(x,ConcordeSystems.Axis593,ConcordeSystems.Z(ConcordeSystems.IntakeStation(x)+.471f));
                var exhaust=new Vector3(x,ConcordeSystems.Axis593,ConcordeSystems.Z(ConcordeSystems.BucketPivot+.72f));
                olympusSound[i,0]=ConcordeSpeaker("Olympus intake "+i,inlet,1,1150,true);
                olympusSound[i,1]=ConcordeSpeaker("Olympus dry jet "+i,exhaust,1,1520,true);
                olympusSound[i,2]=ConcordeSpeaker("Olympus reheat "+i,exhaust,1,1680,true);
            }
            if(!olympusSound[i,0])continue;
            float core=Mathf.Clamp01((spoolFraction-.025f)/.975f);
            float combustion=engine&&(quadCutoff&(1<<i))==0?core:core*.06f;
            float exterior=inside?.15f:1;
            SetConcordeLoop(olympusSound[i,0],ConcordeAcoustics.Layer.Compressor,
                gain*exterior*.15f*core,Mathf.Lerp(.32f,1.03f,spoolFraction)+i*.0032f,dt);
            SetConcordeLoop(olympusSound[i,1],ConcordeAcoustics.Layer.Jet,
                gain*exterior*.220f*(.32f*combustion+.68f*combustion*combustion)*(1+.5f*reverse.Extension),
                Mathf.Lerp(.70f,1.14f,spoolFraction),dt);
            SetConcordeLoop(olympusSound[i,2],ConcordeAcoustics.Layer.Reheat,
                (reheatActiveC&(1<<i))!=0?gain*exterior*.173f*core:0,.94f+i*.009f,dt);
        }
        if(inside&&!concordeAir){
            concordeAir=ConcordeSpeaker("Concorde conditioned air",Vector3.zero,0,18,true);
            concordePump=ConcordeSpeaker("Concorde hydraulic actuators",Vector3.zero,1,40,true);
            concordePump.minDistance=2.2f;
            if(!concordeMechanical)concordeMechanical=ConcordeSpeaker("Concorde cabin mechanisms",Vector3.zero,1,37,false);
            concordeMechanical.minDistance=2.1f;
            concordeCabinFilter=concordeAir.gameObject.AddComponent<AudioLowPassFilter>();
            concordeCabinFilter.cutoffFrequency=1690;
        }
        if(!concordeAir)return;
        if(!soundPrimedC){
            lastSoundGearC=gear;lastSoundNoseC=visorTravelC+noseDegreesC*.08f;
            lastInnerDoorC=jet.passage.Travel;
            System.Array.Copy(jet.concordeDoors,lastSoundExitC,lastSoundExitC.Length);
            soundPrimedC=true;
        }
        float nose=visorTravelC+noseDegreesC*.08f;
        bool gearMoving=Mathf.Abs(lastSoundGearC-gear)>.0005f,noseMoving=Mathf.Abs(lastSoundNoseC-nose)>.0006f;
        var origin=new Vector3(0,-2.6f,gearMoving?ConcordeSystems.MainZ:ConcordeSystems.NoseZ);
        int movingExit=-1,closedExit=-1;
        for(int i=0;i<lastSoundExitC.Length;i++){
            float travel=jet.concordeDoors[i];
            if(Mathf.Abs(lastSoundExitC[i]-travel)>.004f)movingExit=i;
            if(lastSoundExitC[i]>.016f&&travel<=.016f)closedExit=i;
            lastSoundExitC[i]=travel;
        }
        if(!gearMoving&&!noseMoving&&movingExit>=0)origin=jet.EntrySill(movingExit)+Vector3.up*.52f;
        if(gearMoving||noseMoving||movingExit>=0)concordePump.transform.localPosition=origin;
        SetConcordeLoop(concordePump,ConcordeAcoustics.Layer.Hydraulic,inside&&(gearMoving||noseMoving||movingExit>=0)?gain*.23f:0,.97f,dt);
        SetConcordeLoop(concordeAir,ConcordeAcoustics.Layer.Cabin,
            inside?gain*((concordeServices.AirGroups!=0?.036f:0)+.026f*spool+.026f*wind*wind):0,1+.18f*wind,dt);
        if(inside){
            if(lastSoundGearC>.006f&&gear<=.006f||lastSoundGearC<.994f&&gear>=.994f){
                concordeMechanical.transform.localPosition=new Vector3(0,-3.3f,ConcordeSystems.MainZ);
                PlayConcordeOneShot(concordeMechanical,ConcordeAcoustics.Layer.GearLock,gain*.36f);
            }else if(closedExit>=0||lastInnerDoorC>.016f&&jet.passage.Travel<=.016f){
                concordeMechanical.transform.localPosition=closedExit>=0?jet.EntrySill(closedExit)+Vector3.up*.54f:
                    new Vector3(.26f,jet.passage.Mid,jet.passage.Wall);
                PlayConcordeOneShot(concordeMechanical,ConcordeAcoustics.Layer.Latch,gain*.36f);
            }
        }
        lastSoundGearC=gear;lastSoundNoseC=nose;lastInnerDoorC=jet.passage.Travel;
    }

    void PlayConcordeOneShot(AudioSource source,ConcordeAcoustics.Layer layer,float gain)
    {
        source.volume=1;
        source.PlayOneShot(ConcordeClip(layer),gain);
    }

    void SeatSound(Vector3 point)=>CabinSound(point,ConcordeAcoustics.Layer.Cushion,.42f);
    void ClickPanel(Vector3 point)=>CabinSound(point,ConcordeAcoustics.Layer.Switch,.24f);
    void CabinSound(Vector3 point,ConcordeAcoustics.Layer effect,float volume)
    {
        float gain=Mathf.Clamp01(GameSettings.SHIP_VOLUME);
        if(gain<=0||IsConcorde&&!concordeSound||!walk.Active||FlightDriver.Pause)return;
        if(!concordeControls)concordeControls=ConcordeSpeaker("Flight deck switches",point,0,15,false);
        // CabinView renders through a secondary camera. The stock listener
        // may be dozens of metres away in chase view. Pan and attenuate this
        // short sound against the pilot eye without creating another listener.
        var local=Quaternion.Inverse(walk.ViewCamera.transform.localRotation)*(point-walk.Eye);
        float distance=Mathf.Max(.2f,local.magnitude);
        concordeControls.transform.localPosition=point;
        concordeControls.panStereo=Mathf.Clamp(local.x/distance,-.88f,.88f);
        PlayConcordeOneShot(concordeControls,effect,gain*volume*Mathf.Min(1,.53f/distance));
    }

    void ConcordeImpactSound(Vector3 point,float impact)
    {
        if(!concordeSound||!model)return;
        if(!concordeMechanical)concordeMechanical=ConcordeSpeaker("Concorde cabin mechanisms",Vector3.zero,1,52,false);
        concordeMechanical.transform.position=point;
        PlayConcordeOneShot(concordeMechanical,ConcordeAcoustics.Layer.Impact,
            Mathf.Clamp01(GameSettings.SHIP_VOLUME)*Mathf.Clamp(impact*.67f,.08f,.55f));
    }

    void StopConcordeAudio()
    {
        foreach(var sound in olympusSound)if(sound&&sound.isPlaying){sound.Stop();sound.volume=0;}
        if(concordeAir)concordeAir.Stop();
        if(concordePump)concordePump.Stop();
        if(concordeMechanical)concordeMechanical.Stop();
        if(concordeControls)concordeControls.Stop();
        soundPrimedC=false;
    }

    void DisposeConcordeAudio()
    {
        StopConcordeAudio();
        foreach(var sound in olympusSound)if(sound)Destroy(sound.gameObject);
        if(concordeAir)Destroy(concordeAir.gameObject);
        if(concordePump)Destroy(concordePump.gameObject);
        if(concordeMechanical)Destroy(concordeMechanical.gameObject);
        if(concordeControls)Destroy(concordeControls.gameObject);
        foreach(var clip in concordeClips)if(clip)Destroy(clip);
    }
}
