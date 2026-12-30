using System.Collections.Generic;
using UnityEngine;

namespace ReVehicles
{
    // Optional consumer contract. Bind CopyActiveLights once as Func<Light[],int>
    // and call on the Unity main thread immediately before drawing local clouds.
    // ReVehicles owns the objects. Read transforms in the current floating-origin
    // frame, never cache a world position or mutate/retain a borrowed light.
    public static class CloudLightBridge
    {
        struct Entry
        {
            internal Transform owner;
            internal Light lamp;
        }

        // Only explicitly registered exterior lamps participate: never walk the
        // scene, include the cabin's fill lights or require a stock ModuleLight.
        static readonly List<Entry> sources=new List<Entry>(32);

        internal static void Register(Transform owner,Light lamp)
        {
            if(!owner||!lamp)return;
            var item=new Entry{owner=owner,lamp=lamp};
            for(int i=sources.Count-1;i>=0;i--){
                var old=sources[i];
                if(!old.owner||!old.lamp){sources.RemoveAt(i);continue;}
                if(old.lamp==lamp){sources[i]=item;return;}
            }
            sources.Add(item);
        }

        internal static void Unregister(Transform owner)
        {
            for(int i=sources.Count-1;i>=0;i--){
                var entry=sources[i];
                if(!entry.owner||!entry.lamp||entry.owner==owner)sources.RemoveAt(i);
            }
        }

        /// <summary>
        /// Null requests a buffer size sufficient for every registered aircraft,
        /// including lights currently between flashes. Otherwise return the number
        /// written, never greater than destination.Length. Reuse that array across
        /// frames. A full buffer can be enlarged after another null size query.
        /// Spot angles are full cone degrees, ranges are metres. For points ignore
        /// orientation. Position, forward, colour and intensity are live Unity data.
        /// </summary>
        public static int CopyActiveLights(Light[] destination)
        {
            if(destination==null)return sources.Count;
            int count=0,keep=0;
            // Compact stale Unity objects in one pass, preserving registration
            // order. Normal unloads unregister immediately in Jet.Release().
            for(int i=0;i<sources.Count;i++){
                var entry=sources[i];
                var lamp=entry.lamp;
                if(!entry.owner||!lamp)continue;
                if(keep!=i)sources[keep]=entry;
                keep++;
                if(count>=destination.Length||!lamp.isActiveAndEnabled)continue;
                var type=lamp.type;
                if(type!=LightType.Spot&&type!=LightType.Point)continue;
                if(!(lamp.intensity>0&&lamp.range>0&&lamp.color.maxColorComponent>0))continue;
                destination[count++]=lamp;
            }
            if(keep<sources.Count)sources.RemoveRange(keep,sources.Count-keep);
            // Drop previous borrowed references when a flash ends or a plane
            // unloads. A reused buffer always has a contiguous populated prefix.
            for(int i=count;i<destination.Length&&!ReferenceEquals(destination[i],null);i++)
                destination[i]=null;
            return count;
        }
    }
}
