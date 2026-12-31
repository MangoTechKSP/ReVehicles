using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("Assembly-CSharp-Editor")]
#endif

public sealed class AirframeDebris : MonoBehaviour
{
    internal readonly List<Rigidbody> bodies=new List<Rigidbody>();
    readonly List<Object> assets=new List<Object>();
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
