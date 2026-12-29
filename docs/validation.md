# Flight readiness

## M0 · Feasibility

The installed Steam build ID is 03190. The existing log identifies Windows x64 1.12.5.3190. The local compilation copy of Assembly-CSharp.dll matches the game file by SHA-256. Metadata inspection confirms that ModuleCommand is a non-sealed PartModule with OnStart and GetControlSourceState. PartModule exposes OnFixedUpdate and OnUpdate. Part exposes Rigidbody, AddForceAtPosition, FindModelTransform and RequestResource. These are API observations, not a flight test.

Use a single command-derived module to keep stock control-source handling. Drive a custom force model at physics rate. Verify stock drag, center of mass, command state, resource consumption, brakes and time warp before accepting it. Check module count after any third-party patches. Evaluate the UI through KSPEvent and a scoped flight window. Retain tower integration behind a versioned interface.

A door requires a parked interlock and explicit clearance through the shell. Controls need mirrored local hinge axes and flap travel along tracks. Use distributed visual bending with attached geometry following its station. Keep collision volumes rigid to avoid per-frame collider recooking and spurious impulses. This cannot reproduce structural failure or aeroelastic feedback by itself. Test neutral recovery, asymmetric loading and ground clearance.

## Test boundaries

KSP must stay closed on this build host. Only Unity may render previews. Editor tests cannot qualify PartLoader, control authority, runway spawning, wheel friction, IVA, saves or flight stability. No hardware GPU is available. Measure physics step time, draw calls, resident memory, close and distant camera cost, shadow and reflection passes on a graphics-capable test system before setting LOD thresholds. Record baseline and aircraft runs with the same scene, camera, resolution and time warp.

## M1 · Infrastructure

Check the public remote, license bytes, contribution text, roadmap and tagged archives. No aircraft is qualified at this stage. Flight acceptance requires a separately permitted environment running KSP 1.12.5.
