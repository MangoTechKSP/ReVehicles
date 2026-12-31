using UnityEngine;

// Runtime bending for thin detached panels. A box still carries the rigid
// body's inertia and contact, while the visible sheet flexes around that body.
public sealed class WreckSkin : MonoBehaviour
{
    struct Dent
    {
        internal Vector3 Point;
        internal float Radius,Depth;
    }

    readonly Dent[] dents=new Dent[3];
    int dentCount,nextDent;
    Mesh mesh;
    Rigidbody body;
    Vector3[] rest,vertices,normals,posedNormals;
    float[] span;
    Vector3 axis,normal;
    float length,bend,bendSpeed,elapsed;
    bool dirty;
    internal float BendMagnitude=>Mathf.Abs(bend);
    internal float AirFactor;
    internal Vector3 Wind;

    internal void Bind(Mesh sheet,Rigidbody rubble)
    {
        mesh=sheet;body=rubble;
        rest=mesh.vertices;normals=mesh.normals;
        vertices=new Vector3[rest.Length];posedNormals=new Vector3[normals.Length];
        span=new float[rest.Length];
        Vector3 limits=mesh.bounds.extents;
        normal=normals[0].normalized;
        if(normal.sqrMagnitude<.5f)normal=Vector3.up;
        axis=limits.z>=limits.x?Vector3.forward:Vector3.right;
        axis=Vector3.ProjectOnPlane(axis,normal).normalized;
        if(axis.sqrMagnitude<.5f)axis=Vector3.Cross(normal,Vector3.up).normalized;
        if(axis.sqrMagnitude<.5f)axis=Vector3.right;
        length=Mathf.Max(.15f,Vector3.Dot(new Vector3(Mathf.Abs(axis.x),Mathf.Abs(axis.y),Mathf.Abs(axis.z)),limits));
        for(int i=0;i<rest.Length;i++)span[i]=Mathf.Clamp(Vector3.Dot(rest[i],axis)/length,-1,1);
        mesh.MarkDynamic();
    }

    void OnCollisionEnter(Collision hit)
    {
        if(!body||hit.contactCount==0)return;
        var contact=hit.GetContact(0);
        float impulse=hit.impulse.magnitude/Mathf.Max(.002f,body.mass);
        MarkContact(transform.InverseTransformPoint(contact.point),transform.InverseTransformDirection(contact.normal),impulse);
    }

    internal void MarkContact(Vector3 point,Vector3 direction,float speed)
    {
        if(speed<1.3f||!mesh)return;
        float sign=Vector3.Dot(direction,normal)<0?-1:1;
        float strain=Mathf.Clamp01((speed-1.3f)/23);
        float radius=Mathf.Clamp(length*(.23f+strain*.71f),.09f,1.10f);
        bendSpeed+=sign*Mathf.Lerp(.19f,1.62f,strain);
        if(speed>=6.4f){
            Vector3 nearest=rest[0];
            float distance=float.PositiveInfinity;
            foreach(var vertex in rest){
                float candidate=(vertex-point).sqrMagnitude;
                if(candidate>=distance)continue;
                nearest=vertex;distance=candidate;
            }
            int index=dentCount<dents.Length?dentCount++:nextDent++%dents.Length;
            dents[index]=new Dent{Point=nearest,Radius=radius,Depth=sign*radius*(.13f+.48f*strain)};
            dirty=true;
        }
    }

    void FixedUpdate()=>Step(Time.fixedDeltaTime);

    internal void Step(float dt)
    {
        if(!body||!mesh||dt<=0)return;
        elapsed+=dt;
        if(elapsed+.0001f<.035f)return;
        dt=Mathf.Min(elapsed,.05f);elapsed=0;
        Vector3 face=transform.TransformDirection(normal);
        float pressure=Vector3.Dot(body.velocity-Wind,face);
        float goal=AirFactor*Mathf.Clamp(pressure*Mathf.Abs(pressure)*.00054f,-.32f,.32f)*
            Mathf.Clamp(length,.32f,1.8f)+.012f*Mathf.Clamp(Vector3.Dot(body.angularVelocity,face),-5,5);
        float previous=bend;
        bendSpeed+=(44*(goal-bend)-7.5f*bendSpeed)*dt;
        bend=Mathf.Clamp(bend+bendSpeed*dt,-length*.48f,length*.48f);
        if(!dirty&&Mathf.Abs(bend-previous)<.0008f&&Mathf.Abs(bendSpeed)<.004f)return;
        dirty=false;
        for(int i=0;i<rest.Length;i++){
            float u=span[i],edge=u*Mathf.Abs(u);
            float distance=bend*edge;
            float slope=2*bend*Mathf.Abs(u)/length;
            Vector3 tilt=axis*slope;
            for(int j=0;j<dentCount;j++){
                var dent=dents[j];
                Vector3 offset=rest[i]-dent.Point;
                float within=1-offset.sqrMagnitude/(dent.Radius*dent.Radius);
                if(within<=0)continue;
                distance+=dent.Depth*within*within;
                tilt-=4*dent.Depth*within*Vector3.ProjectOnPlane(offset,normal)/(dent.Radius*dent.Radius);
            }
            vertices[i]=rest[i]+normal*distance;
            float flip=Vector3.Dot(normals[i],normal)<0?-1:1;
            posedNormals[i]=(normals[i]-flip*tilt).normalized;
        }
        mesh.vertices=vertices;mesh.normals=posedNormals;mesh.RecalculateBounds();
    }
}
