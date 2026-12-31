using UnityEngine;

public sealed partial class RVJet
{
    [KSPField(isPersistant=true)] public float hullDamage,portDamage,starboardDamage,undercarriageDamage;
    [KSPField(guiActive=true,guiName="Airframe damage")] public string damageReadout="Normal";
    struct ImpactSample
    {
        internal float Severity,Speed;
        internal Vector3 Point,Normal;
        internal bool Wheel;
    }
    ImpactSample pendingImpact,lastImpact;
    Bounds impactBounds;
    float lastImpactTime=float.NegativeInfinity;
    bool hasImpactBounds,fragmented;

    void InitialiseDamage()
    {
        float Safe(float n)=>float.IsNaN(n)?0:Mathf.Clamp01(n);
        hullDamage=Safe(hullDamage);portDamage=Safe(portDamage);
        starboardDamage=Safe(starboardDamage);undercarriageDamage=Safe(undercarriageDamage);
        DamageDisplay();
        if(HighLogic.LoadedSceneIsFlight)GameEvents.onPartWillDie.Add(WreckageOnDeath);
    }

    void DamageDisplay()
    {
        damageReadout=hullDamage+portDamage+starboardDamage+undercarriageDamage<.0001f?"Normal":
            $"Hull {hullDamage:P0} / L {portDamage:P0} / R {starboardDamage:P0} / Gear {undercarriageDamage:P0}";
    }

    void QueueContact(Vector3 point,Vector3 normal,Vector3 relative,float equivalentImpulse,bool wheel)
    {
        float normalSpeed=Mathf.Abs(Vector3.Dot(relative,normal));
        if(wheel)normalSpeed=Mathf.Max(0,-Vector3.Dot(relative,normal));
        float tangent=Vector3.ProjectOnPlane(relative,normal).magnitude;
        float severity=ImpactDamage.Impact(normalSpeed,tangent,equivalentImpulse,part.crashTolerance,wheel);
        if(severity<=pendingImpact.Severity)return;
        float speed=Mathf.Max(normalSpeed,equivalentImpulse*.65f)+Mathf.Min(tangent*.29f,normalSpeed*.76f);
        pendingImpact=new ImpactSample{Severity=severity,Speed=speed,Point=point,Normal=normal,Wheel=wheel};
    }

    void OnCollisionEnter(Collision collision)
    {
        if(!HighLogic.LoadedSceneIsFlight||!model||!vessel||vessel.packed||!part.Rigidbody||collision.contactCount==0)return;
        var other=collision.rigidbody;
        var otherPart=other?other.GetComponentInParent<Part>():null;
        if(otherPart&&otherPart.vessel==vessel)return;
        if(!collision.collider||collision.collider.transform.IsChildOf(part.transform))return;
        float kick=collision.impulse.magnitude/Mathf.Max(1,part.Rigidbody.mass);
        for(int i=0;i<collision.contactCount;i++){
            var contact=collision.GetContact(i);
            QueueContact(contact.point,contact.normal,collision.relativeVelocity,kick,false);
        }
    }

    bool ApplyImpact()
    {
        if(pendingImpact.Severity<=0)return false;
        var hit=pendingImpact;pendingImpact=default(ImpactSample);
        lastImpact=hit;lastImpactTime=Time.time;
        if(!hasImpactBounds&&Airframe.Find(model,out var jet))hasImpactBounds=jet.WreckBounds(out impactBounds);
        Vector3 local=model.InverseTransformPoint(hit.Point);
        var region=hasImpactBounds?ImpactDamage.Locate(local.x,local.z,impactBounds.max.z,impactBounds.min.z,impactBounds.extents.x):
            ImpactDamage.Region.CentreShell;
        float damage;
        if(hit.Wheel){
            undercarriageDamage=Mathf.Clamp01(undercarriageDamage+hit.Severity);
            hullDamage=Mathf.Clamp01(hullDamage+.23f*hit.Severity);
            damage=undercarriageDamage;
        }else if(region==ImpactDamage.Region.PortRoot||region==ImpactDamage.Region.PortOuter){
            portDamage+=hit.Severity;damage=portDamage;
            hullDamage=Mathf.Clamp01(hullDamage+.13f*hit.Severity);
        }else if(region==ImpactDamage.Region.StarboardRoot||region==ImpactDamage.Region.StarboardOuter){
            starboardDamage+=hit.Severity;damage=starboardDamage;
            hullDamage=Mathf.Clamp01(hullDamage+.13f*hit.Severity);
        }else{
            hullDamage+=hit.Severity;damage=hullDamage;
        }
        DamageDisplay();
        if(IsConcorde)ConcordeImpactSound(hit.Point,hit.Severity);
        if(!ImpactDamage.Fails(region,damage,hullDamage)&&(!hit.Wheel||hit.Severity<1.03f))return false;
        SpawnWreckage(hit);
        part.explode();
        return true;
    }

    void WreckageOnDeath(Part dying)
    {
        if(dying!=part||fragmented||!HighLogic.LoadedSceneIsFlight||!vessel||vessel.packed||!part.Rigidbody)return;
        var hit=pendingImpact.Severity>0?pendingImpact:
            Time.time-lastImpactTime<2.5f?lastImpact:default(ImpactSample);
        if(hit.Severity==0){
            hit.Point=part.Rigidbody.worldCenterOfMass;
            hit.Normal=vessel.upAxis;
            hit.Speed=Mathf.Min(62,(float)vessel.srfSpeed*.25f+7);
        }
        SpawnWreckage(hit);
    }

    void SpawnWreckage(ImpactSample hit)
    {
        if(fragmented||!model||!Airframe.Find(model,out var jet))return;
        fragmented=true;
        var wreck=jet.BreakApart(hit.Point,hit.Normal,hit.Speed,part.Rigidbody.mass,part.Rigidbody);
        if(!wreck)return;
        var fuel=part.Resources["LiquidFuel"];
        float fraction=fuel!=null&&fuel.maxAmount>0?(float)(fuel.amount/fuel.maxAmount):0;
        Vector3 up=vessel.upAxis;
        bool surface=hit.Severity>0&&(hit.Wheel||Vector3.Dot(hit.Normal,up)>.35f);
        WreckEffects.Attach(wreck,hit.Point,hit.Normal,up,ambientWind,hit.Speed,fraction,(float)vessel.atmDensity,
            vessel.mainBody.atmosphereContainsOxygen,surface);
        wreck.gameObject.AddComponent<FlightWreckage>().Initialise(wreck,
            vessel.mainBody,hit.Point,hit.Speed,Mathf.Clamp01(GameSettings.SHIP_VOLUME));
    }
}

internal sealed class FlightWreckage : MonoBehaviour
{
    AirframeDebris wreck;
    CelestialBody planet;
    Vector3d referencePlanet;
    Vector3[] referenceBodies;
    Vector3 referenceSound,referencePlume;
    ParticleSystem.Particle[] particles;

    internal void Initialise(AirframeDebris cluster,CelestialBody world,Vector3 impact,float speed,float gain)
    {
        wreck=cluster;planet=world;
        referenceBodies=new Vector3[wreck.bodies.Count];
        foreach(var body in wreck.bodies)body.useGravity=false;
        RememberFrame();
        GameEvents.onFloatingOriginShift.Add(Shift);
        if(gain<=0)return;
        var emitter=new GameObject("Airframe impact sound");
        emitter.transform.SetParent(transform,false);
        emitter.transform.position=impact;
        var source=emitter.AddComponent<AudioSource>();
        source.playOnAwake=false;source.spatialBlend=1;source.minDistance=9;source.maxDistance=570;
        source.rolloffMode=AudioRolloffMode.Logarithmic;source.dopplerLevel=.25f;
        float[] pcm=ConcordeAcoustics.Build(ConcordeAcoustics.Layer.Impact);
        var clip=AudioClip.Create("ReVehicles airframe breakup",pcm.Length,1,ConcordeAcoustics.Rate,false);
        wreck.Retain(clip);clip.SetData(pcm,0);
        source.PlayOneShot(clip,gain*Mathf.Clamp(speed*.017f,.21f,.85f));
        referenceSound=emitter.transform.position;
    }
    void RememberFrame()
    {
        if(!planet||!wreck)return;
        referencePlanet=planet.position;
        for(int i=0;i<wreck.bodies.Count;i++)
            if(wreck.bodies[i])referenceBodies[i]=wreck.bodies[i].position;
        var sound=transform.Find("Airframe impact sound");
        if(sound)referenceSound=sound.position;
        if(wreck.impactAnchor)referencePlume=wreck.impactAnchor.position;
    }
    void FixedUpdate()
    {
        if(!planet||!wreck)return;
        foreach(var debris in wreck.bodies)if(debris)
            debris.AddForce((Vector3)FlightGlobals.getGeeForceAtPosition(debris.position),ForceMode.Acceleration);
        RememberFrame();
    }
    void Shift(Vector3d positionOffset,Vector3d frameOffset)
    {
        if(!wreck||!planet)return;
        // Some game-owned roots are shifted before this callback. Compare to
        // the body movement before adding it, so debris cannot shift twice.
        Vector3 delta=(Vector3)(planet.position-referencePlanet);
        if(delta.sqrMagnitude<16)return;
        bool AlreadyShifted(Vector3 changed)=>(changed-delta).sqrMagnitude<changed.sqrMagnitude;
        for(int i=0;i<wreck.bodies.Count;i++){
            var debris=wreck.bodies[i];
            if(debris&&!AlreadyShifted(debris.position-referenceBodies[i]))debris.position+=delta;
        }
        var sound=transform.Find("Airframe impact sound");
        if(sound&&!AlreadyShifted(sound.position-referenceSound))sound.position+=delta;
        if(wreck.impactAnchor&&!AlreadyShifted(wreck.impactAnchor.position-referencePlume))wreck.impactAnchor.position+=delta;
        foreach(var plume in wreck.effects){
            if(!plume)continue;
            int capacity=plume.main.maxParticles;
            if(particles==null||particles.Length<capacity)particles=new ParticleSystem.Particle[capacity];
            int count=plume.GetParticles(particles);
            for(int i=0;i<count;i++)particles[i].position+=delta;
            if(count!=0)plume.SetParticles(particles,count);
        }
        RememberFrame();
    }
    void OnDestroy()=>GameEvents.onFloatingOriginShift.Remove(Shift);
}
