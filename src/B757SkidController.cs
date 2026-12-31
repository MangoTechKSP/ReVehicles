using UnityEngine;

public sealed partial class RVJet
{
    [KSPField(isPersistant=true)] public float crush753;
    [KSPField(guiActive=false,guiName="Tail skid")] public string skid753Status="Serviceable";

    [KSPEvent(guiActive=false,guiName="Inspect and service tail skid")]
    public void ServiceSkid753()
    {
        if(!Is757Long||!vessel||vessel.packed||!grounded||!CanOpen()||engine||
            !vessel.ActionGroups[KSPActionGroup.Brakes]||gear<.999f||retract){
            ScreenMessages.PostScreenMessage("Park on wheels, set brakes and shut down before servicing the tail skid.",3);
            return;
        }
        crush753=0;
        skidAlert753=0;
        skid753Status="Serviceable";
    }
    float skidAlert753;

    void SkidContact753(Jet jet,Rigidbody body,Vector3 velocity,Vector3 up,float dt)
    {
        if(jet==null)return;
        if(skidAlert753<=dt)skid753Status=crush753>0?"Inspect skid":"Serviceable";
        skidAlert753=Mathf.Max(0,skidAlert753-dt);
        jet.SkidCompression753=FourStrike.Rest(crush753)*Jet.SkidStroke753;
        if(gear<.88f)return;

        const float stroke=.36f;
        float scale=Mathf.Abs(model.lossyScale.y);
        float shoe=Boeing757.Ground+Boeing757Long.SkidGroundClearance;
        var origin=model.TransformPoint(0,shoe+stroke,Boeing757Long.Z(Boeing757Long.SkidStation));
        int count=Physics.RaycastNonAlloc(origin,-up,hits,stroke*scale,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
        int closest=-1;
        float distance=stroke*scale;
        for(int i=0;i<count;i++){
            var candidate=hits[i];
            if(candidate.rigidbody==body||candidate.distance>=distance||Vector3.Dot(candidate.normal,up)<.37f||
                !IsWheelSurface(candidate.collider,candidate.rigidbody))continue;
            closest=i;distance=candidate.distance;
        }
        if(closest<0)return;
        var hit=hits[closest];
        var supporting=hit.rigidbody;
        Vector3 local=supporting?body.GetPointVelocity(hit.point)-supporting.GetPointVelocity(hit.point):
            velocity+Vector3.Cross(body.angularVelocity,hit.point-body.worldCenterOfMass);
        float depth=(stroke-distance/scale)*FourStrike.Travel/Jet.SkidStroke753;
        float force=FourStrike.Force(depth,Vector3.Dot(local,hit.normal),ref crush753,out float compression);
        jet.SkidCompression753=compression*Jet.SkidStroke753;
        if(force<=0)return;
        skidAlert753=3;
        skid753Status="Contact";
        Vector3 friction=-.17f*Vector3.ClampMagnitude(Vector3.ProjectOnPlane(local,hit.normal),1);
        var load=1.45f*force*(hit.normal+friction);
        body.AddForceAtPosition(load,hit.point);
        if(supporting&&!supporting.isKinematic)supporting.AddForceAtPosition(-load,hit.point);
    }
}
