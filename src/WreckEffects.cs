using UnityEngine;

internal static class WreckEffects
{
    enum Plume { Dust, Grit, Smoke, Flame, Ember }

    internal static void Attach(AirframeDebris wreck,Vector3 point,Vector3 normal,Vector3 up,Vector3 wind,
        float speed,float fuelFraction,float airDensity,bool oxygen,bool groundContact)
    {
        if(airDensity<=.01f||wreck.bodies.Count==0)return;
        var shader=Shader.Find("KSP/Particles/Alpha Blended")??Shader.Find("Legacy Shaders/Particles/Alpha Blended")
            ??Shader.Find("Particles/Standard Unlit");
        if(!shader)return;
        float intensity=Mathf.InverseLerp(11,66,speed);
        float air=Mathf.Clamp01(airDensity/.79f);
        bool fire=oxygen&&fuelFraction>.015f&&speed>=19;
        up=up.sqrMagnitude>.5f?up.normalized:Vector3.up;
        normal=normal.sqrMagnitude>.5f?normal.normalized:up;
        wind=Vector3.ClampMagnitude(wind,19);
        foreach(var body in wreck.bodies){
            var panel=body.GetComponent<WreckSkin>();
            if(!panel)continue;
            panel.AirFactor=air;panel.Wind=wind;
        }
        var puff=MakeMaterial(wreck,shader,false);
        var anchor=new GameObject("Impact plume").transform;
        anchor.SetParent(wreck.transform,false);
        anchor.position=point+normal*.23f;
        wreck.impactAnchor=anchor;
        wreck.plumeRotation=Quaternion.FromToRotation(Vector3.forward,up);
        if(groundContact){
            Make(wreck,anchor,point+normal*.25f,normal,puff,Plume.Dust,intensity,air,wind);
            Make(wreck,anchor,point+normal*.4f,normal,puff,Plume.Grit,intensity,air,wind);
        }
        if(!fire)return;

        var flame=MakeMaterial(wreck,shader,true);
        int fires=intensity>.56f&&fuelFraction>.17f?2:1;
        for(int i=0;i<fires;i++){
            Rigidbody best=null;
            float distance=float.PositiveInfinity;
            foreach(var body in wreck.bodies){
                if(body.mass<.045f||body.transform.Find("Flame"))continue;
                float score=(body.position-point).sqrMagnitude;
                if(body.name.EndsWith(i==0?"Root":"Shell"))score*=.43f;
                else if(body.name.Contains("Torn skin"))score*=4;
                if(score>=distance)continue;
                distance=score;best=body;
            }
            if(!best)break;
            float size=intensity*Mathf.Lerp(.62f,1,Mathf.Sqrt(fuelFraction))*(i==0?1:.64f);
            var collider=best.GetComponent<BoxCollider>();
            Vector3 origin=collider.ClosestPoint(point)+up*.20f;
            Make(wreck,best.transform,origin,up,flame,Plume.Flame,size,air,wind);
            Make(wreck,best.transform,origin+up*.75f,up,puff,Plume.Smoke,size,air,wind);
            if(i==0)Make(wreck,best.transform,origin,up,flame,Plume.Ember,size,air,wind);
        }
    }

    static Material MakeMaterial(AirframeDebris wreck,Shader shader,bool flame)
    {
        const int side=64;
        var texture=new Texture2D(side,side,TextureFormat.RGBA32,false){name=flame?"Flame and ember mask":"Smoke and dust mask",
            wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Bilinear};
        var pixels=new Color[side*side];
        for(int row=0;row<side;row++)
            for(int col=0;col<side;col++){
                float x=2f*col/(side-1)-1,y=2f*row/(side-1)-1;
                float detail=Mathf.PerlinNoise(col*.092f+2.7f,row*.092f+14.1f);
                float broad=Mathf.PerlinNoise(col*.041f+11.9f,row*.045f+9.3f);
                float radius=Mathf.Sqrt(x*x*(flame?1.63f:1)+y*y);
                float edge=Mathf.Clamp01((1-radius+(.62f*broad+.38f*detail-.53f)*.43f)*1.58f);
                float opacity=edge*edge*(.56f+.46f*broad+.25f*detail);
                float tone=flame?Mathf.Clamp01(.62f+.46f*edge):.79f+.20f*detail;
                pixels[row*side+col]=new Color(tone,tone,tone,opacity);
            }
        texture.SetPixels(pixels);texture.Apply(false,true);
        var material=new Material(shader){mainTexture=texture,renderQueue=3000};
        if(material.HasProperty("_TintColor"))material.SetColor("_TintColor",new Color(.5f,.5f,.5f,.5f));
        if(material.HasProperty("_Mode")){
            material.SetFloat("_Mode",2);
            material.SetInt("_SrcBlend",(int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            material.SetInt("_DstBlend",(int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            material.SetInt("_ZWrite",0);
            material.EnableKeyword("_ALPHABLEND_ON");
        }
        wreck.Retain(texture);wreck.Retain(material);
        return material;
    }

    static void Make(AirframeDebris wreck,Transform parent,Vector3 position,Vector3 direction,Material material,
        Plume kind,float intensity,float air,Vector3 wind)
    {
        var go=new GameObject(kind.ToString());
        go.SetActive(false);
        go.transform.SetParent(parent,false);go.transform.position=position;
        go.transform.rotation=Quaternion.FromToRotation(Vector3.forward,direction);
        var system=go.AddComponent<ParticleSystem>();
        system.useAutoRandomSeed=false;system.randomSeed=5319U+287U*(uint)wreck.effects.Count;
        bool dust=kind==Plume.Dust,grit=kind==Plume.Grit,smoke=kind==Plume.Smoke,ember=kind==Plume.Ember;
        bool buoyant=smoke||kind==Plume.Flame;
        var main=system.main;
        main.playOnAwake=false;main.loop=false;
        main.duration=smoke?Mathf.Lerp(6,13,intensity):buoyant?Mathf.Lerp(4.5f,10,intensity):(ember?4:2);
        main.maxParticles=smoke?112:dust?70:grit?56:ember?30:95;
        main.simulationSpace=ParticleSystemSimulationSpace.World;
        main.scalingMode=ParticleSystemScalingMode.Shape;
        main.startLifetime=smoke?Range(3.1f,7.4f):dust?Range(1.55f,3.3f):grit?Range(.37f,1.2f):
            ember?Range(.28f,1.25f):Range(.48f,1.16f);
        float scale=Mathf.Lerp(.66f,1.38f,intensity);
        main.startSize=dust?Range(.85f*scale,2.65f*scale):smoke?Range(1.42f*scale,3.48f*scale):
            grit?Range(.035f,.177f):ember?Range(.03f,.11f):Range(.49f*scale,1.91f*scale);
        float lift=(.5f+.5f*air)*scale;
        main.startSpeed=dust?Range(2,7.6f*scale):grit?Range(3,16*scale):
            smoke?Range(2.5f*lift,5.9f*lift):ember?Range(1.8f,8*scale):Range(1.8f*lift,4.4f*lift);
        main.startDelay=smoke?.12f:0;
        main.startRotation=Range(-Mathf.PI,Mathf.PI);
        main.startColor=dust?new Color(.58f,.51f,.45f):grit?new Color(.27f,.24f,.21f):
            smoke?new Color(.225f,.213f,.213f):Color.white;
        var emission=system.emission;
        emission.rateOverTime=dust||grit?0:smoke?Mathf.Lerp(12,26,intensity):
            ember?Mathf.Lerp(4,13,intensity):Mathf.Lerp(22,47,intensity);
        int burst=dust?Mathf.RoundToInt(Mathf.Lerp(16,56,intensity)):grit?Mathf.RoundToInt(Mathf.Lerp(14,49,intensity)):
            ember?19:smoke?14:17;
        emission.SetBursts(new[]{new ParticleSystem.Burst(0,(short)burst)});
        var shape=system.shape;
        shape.enabled=true;shape.shapeType=ParticleSystemShapeType.Cone;
        shape.angle=dust?67:grit?76:smoke?28:ember?50:25;
        shape.radius=dust?1.47f*scale:grit?.69f:scale*.54f;
        var velocity=system.velocityOverLifetime;
        velocity.enabled=true;velocity.space=ParticleSystemSimulationSpace.World;
        Vector3 drift=wind*(smoke?.38f:dust?.21f:.11f);
        velocity.x=drift.x;velocity.y=drift.y;velocity.z=drift.z;
        if(!grit&&!ember){
            var noise=system.noise;noise.enabled=true;
            noise.strength=smoke?1.09f:dust?.71f:.57f;
            noise.frequency=smoke?.21f:.49f;noise.scrollSpeed=.61f;
            noise.quality=ParticleSystemNoiseQuality.Low;
        }
        var fade=system.colorOverLifetime;fade.enabled=true;
        var gradient=new Gradient();
        bool warm=kind==Plume.Flame||ember;
        gradient.SetKeys(warm?new[]{new GradientColorKey(new Color(1,.83f,.30f),0),
            new GradientColorKey(new Color(1,.43f,.052f),.39f),new GradientColorKey(new Color(.84f,.14f,.015f),1)}:
            new[]{new GradientColorKey(Color.white,0),new GradientColorKey(new Color(.91f,.90f,.89f),1)},
            new[]{new GradientAlphaKey(buoyant?.37f:.71f,0),
                new GradientAlphaKey(smoke?.54f:dust?.48f:.91f,.14f),
                new GradientAlphaKey(smoke?.43f:dust?.26f:.43f,.56f),new GradientAlphaKey(0,1)});
        fade.color=gradient;
        var resize=system.sizeOverLifetime;
        resize.enabled=true;
        resize.size=new ParticleSystem.MinMaxCurve(1,new AnimationCurve(new Keyframe(0,.71f),
            new Keyframe(.34f,buoyant||dust?1.16f:.94f),new Keyframe(1,smoke?2.73f:dust?2.56f:ember||grit?.40f:1.25f)));
        var render=system.GetComponent<ParticleSystemRenderer>();
        render.sharedMaterial=material;render.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        render.receiveShadows=false;render.maxParticleSize=.27f;
        render.renderMode=ParticleSystemRenderMode.Billboard;
        wreck.effects.Add(system);
        go.SetActive(true);
        if(Application.isPlaying)system.Play();
    }

    static ParticleSystem.MinMaxCurve Range(float min,float max)=>new ParticleSystem.MinMaxCurve(min,max);
}
