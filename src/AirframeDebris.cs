using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("Assembly-CSharp-Editor")]
#endif

public sealed class AirframeDebris : MonoBehaviour
{
    internal readonly List<Rigidbody> bodies=new List<Rigidbody>();
    internal readonly List<ParticleSystem> effects=new List<ParticleSystem>();
    internal Transform impactAnchor;
    internal Quaternion plumeRotation;
    readonly List<Object> assets=new List<Object>();
    readonly List<(Collider A,Collider B)> overlapping=new List<(Collider,Collider)>();

    internal void SuppressOverlap(Collider a,Collider b)
    {
        if(!a.bounds.Intersects(b.bounds))return;
        Physics.IgnoreCollision(a,b,true);
        overlapping.Add((a,b));
    }

    internal void ReleaseSeparatedContacts()
    {
        for(int i=overlapping.Count-1;i>=0;i--){
            var pair=overlapping[i];
            if(pair.A&&pair.B){
                if(pair.A.bounds.Intersects(pair.B.bounds))continue;
                Physics.IgnoreCollision(pair.A,pair.B,false);
            }
            overlapping.RemoveAt(i);
        }
    }

    internal void KeepPlumesUpright()
    {
        foreach(var emitter in effects)
            if(emitter&&emitter.transform.parent!=impactAnchor)emitter.transform.rotation=plumeRotation;
    }

    void LateUpdate()=>KeepPlumesUpright();
    void FixedUpdate()=>ReleaseSeparatedContacts();
    internal void Retain(Object item)=>assets.Add(item);
    void OnDestroy()
    {
        foreach(var asset in assets){
            if(!asset)continue;
            if(Application.isPlaying)Destroy(asset);
            else DestroyImmediate(asset);
        }
    }

    internal void Configure(float lifetime)
    {
        if(Application.isPlaying)Destroy(gameObject,lifetime);
    }
}
