using UnityEngine;

public sealed partial class RVJet
{
    AudioSource[,] trentSources;
    AudioClip[] trentSounds;

    void Update388Sound(Jet jet)
    {
        bool audible=HighLogic.LoadedSceneIsFlight&&vessel==FlightGlobals.ActiveVessel&&!FlightDriver.Pause&&
            GameSettings.SHIP_VOLUME>0;
        if(!audible){Stop388Sound();return;}
        if(trentSources==null){
            trentSources=new AudioSource[4,2];trentSounds=new AudioClip[2];
            for(int layer=0;layer<2;layer++){
                float[] pcm=TrentPcm388(layer==0);
                var clip=trentSounds[layer]=AudioClip.Create(layer==0?"Trent 900 inlet":"Trent 900 mixed exhaust",
                    pcm.Length,1,ConcordeAcoustics.Rate,false);
                clip.SetData(pcm,0);
                for(int i=0;i<4;i++){
                    var source=new GameObject(clip.name+" "+(i+1)).AddComponent<AudioSource>();
                    source.transform.SetParent(model,false);
                    source.clip=clip;source.loop=true;source.playOnAwake=false;source.spatialBlend=1;
                    source.minDistance=5.4f;source.maxDistance=490;source.dopplerLevel=.14f;
                    source.rolloffMode=AudioRolloffMode.Logarithmic;
                    trentSources[i,layer]=source;
                }
            }
        }
        for(int i=0;i<4;i++){
            float n=jet.jumboN1[i],reverseDoor=Airbus380.Reverses(i)?reverse.Extension:0;
            for(int layer=0;layer<2;layer++){
                var source=trentSources[i,layer];
                source.transform.position=jet.TrentSoundPosition388(i,layer==0);
                source.pitch=Mathf.Lerp(.47f,1.34f,n)*(1+.012f*(i-1.5f));
                source.volume=Mathf.Clamp01(GameSettings.SHIP_VOLUME)*(walk.Active?.19f:1)*
                    (layer==0?.22f*n*n:.32f*n*n+.12f*reverseDoor*n);
                if(n>.045f&&!source.isPlaying){source.time=(i*6139%42077)/(float)ConcordeAcoustics.Rate;source.Play();}
                else if(n<=.045f&&source.isPlaying)source.Stop();
            }
        }
    }

    void Stop388Sound()
    {
        if(trentSources==null)return;
        foreach(var source in trentSources)if(source&&source.isPlaying)source.Stop();
    }

    void Dispose388Sound()
    {
        Stop388Sound();
        if(trentSources!=null)
            foreach(var source in trentSources)if(source)Destroy(source.gameObject);
        if(trentSounds!=null)
            foreach(var clip in trentSounds)if(clip)Destroy(clip);
        trentSources=null;trentSounds=null;
    }

    static float[] TrentPcm388(bool inlet)
    {
        const int rate=ConcordeAcoustics.Rate;
        var pcm=new float[rate*3];
        uint random=inlet?285763U:415221U;
        float[] noise=new float[pcm.Length];
        for(int i=0;i<noise.Length;i++){
            random=unchecked(random*1664525U+1013904223U);
            noise[i]=(random>>8)*(1/8388608f)-1;
        }
        float bass=0,mid=0;
        for(int i=0;i<2*pcm.Length;i++){
            int k=i%pcm.Length;
            float n=noise[k];
            bass+=.013f*(n-bass);mid+=.108f*(n-mid);
            if(i<pcm.Length)continue;
            float a=k*(Mathf.PI*2/rate);
            float fundamental=Mathf.Sin(a*42),blade=Mathf.Sin(a*(24*42)),overtone=Mathf.Sin(a*2016);
            float core=Mathf.Sin(a*3537),bypass=Mathf.Sin(a*81);
            float value=inlet?.19f*fundamental+.168f*blade+.037f*overtone+.027f*core+.239f*(mid-bass):
                .112f*bypass+.96f*bass+.59f*(mid-bass)+.081f*(n-mid);
            pcm[k]=Mathf.Clamp(value,-.85f,.85f);
        }
        return pcm;
    }
}
