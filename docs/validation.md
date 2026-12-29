# Flight readiness

## M0 · Feasibility

The installed Steam build ID is 03190. The existing log identifies Windows x64 1.12.5.3190. The local compilation copy of Assembly-CSharp.dll matches the game file by SHA-256. Metadata inspection confirms that ModuleCommand is a non-sealed PartModule with OnStart and GetControlSourceState. PartModule exposes OnFixedUpdate and OnUpdate. Part exposes Rigidbody, AddForceAtPosition, FindModelTransform and RequestResource. These are API observations, not a flight test.

Use a single command-derived module to keep stock control-source handling. Drive a custom force model at physics rate. Verify stock drag, center of mass, command state, resource consumption, brakes and time warp before accepting it. Check module count after any third-party patches. Evaluate the UI through KSPEvent and a scoped flight window. Retain tower integration behind a versioned interface.

A door requires a parked interlock and explicit clearance through the shell. Controls need mirrored local hinge axes and flap travel along tracks. Use distributed visual bending with attached geometry following its station. Keep collision volumes rigid to avoid per-frame collider recooking and spurious impulses. This cannot reproduce structural failure or aeroelastic feedback by itself. Test neutral recovery, asymmetric loading and ground clearance.

## Test boundaries

KSP must stay closed on this build host. Only Unity may render previews. Editor tests cannot qualify PartLoader, control authority, runway spawning, wheel friction, IVA, saves or flight stability. No hardware GPU is available. Measure physics step time, draw calls, resident memory, close and distant camera cost, shadow and reflection passes on a graphics-capable test system before setting LOD thresholds. Record baseline and aircraft runs with the same scene, camera, resolution and time warp.

## M1 · Infrastructure

Check the public remote, license bytes, contribution text, roadmap and tagged archives. No aircraft is qualified at this stage. Flight acceptance requires a separately permitted environment running KSP 1.12.5.


## M2 - 737 MAX 9 prototype

### Reference basis

- [Boeing airport planning, 737-9 three-view](https://www.boeing.com/content/dam/boeing/v2/airports/acaps/737MAX_RevK.pdf#page=27) and [product specifications](https://www.boeing.com/commercial/737max). Stations and control travel remain engineering approximations.
- [CFM LEAP data](https://www.cfmaeroengines.com/wp-content/uploads/2017/09/Brochure_LEAPfiches_2017.pdf#page=20) for the 69-inch fan. No certified engine map is implemented.
- [Alaska Airlines 737-9](https://www.alaskaair.com/en-gb/content/travel-info/our-aircraft/737-9-max) for the 178-seat capacity. Four 2+2 rows and 27 3+3 rows are a layout study. Livery and cabin materials are original.

### Historical findings for alpha.1

No KSP process was launched. The runtime model is created in OnStart. PartLoader, initial spawn height, stock command recognition, crew assignment without a stock INTERNAL, controls, physics, resource draw, mesh cleanup after duplication, landing state, camera hotkeys and save/load remain unverified. Ray contacts may not establish stock landed state. Do not use on a production save.

The cockpit displays are static. The aisle view is a separate render target, not a complete stock IVA. The passenger proxy uses manifest count only. Window inserts, gear bays, wheel spin, slats, wing seals, flap tracks, engine effects, acoustic warnings, individual cabin fittings and panel markings need more work. Only the wing has visual bending so far. The body and colliders stay rigid. Flight forces and gear dynamics are estimates and require tuning. The camera adds a second render pass while open. Interior distance culling reduces rendering work but does not unload mesh memory. Performance under in-game lighting, full occupancy, reflections and multiple aircraft has not been measured.

### Local results for alpha.1

- .NET Framework 4.7.2 Release build against the matching KSP references passed with zero warnings and errors. Independent model tests passed door interlocks, 6,941 polar samples, stall, control devices and actuator travel.
- Unity 2019.4.18f1c1 exited successfully on the Microsoft Basic Render Driver. Six 1440 by 900 editor captures are in Pics. The premium scene uses a synthetic ten-person manifest. Aperture and exposure were revised after the first render.
- Rest geometry before adding occupants measured 35.880 m across, 12.296 m tall and 42.120 m long. The static inventory contains 66 mesh renderers, 418,200 triangles and 208 material submeshes. These counts are not measured GPU draw calls or frame times.
- The archive checker requires one PART, one RVJet module, a fresh plugin, unchanged license length and the contribution notice in both documents. It verifies archive CRCs. This does not exercise PartLoader.


## 0.0.1-alpha.2 verification

The revised windscreen, antennae, wipers, windows and panels use original geometry. Photo references include the [Alaska 737-9 nose](https://www.bizjournals.com/seattle/news/2024/01/26/alaska-max-9-resumes.html), [United N27509 cockpit](https://www.jetphotos.com/photo/10406254), [Alaska first class](https://news.alaskaair.com/images-videos/first-class-cabin-max-2/), [Alaska air-to-air views](https://news.alaskaair.com/images-videos/max-737-9-aircraft/) and [economy review](https://www.sanspotter.com/alaska-airlines-737-max-9-economy/). These references are not included in the distribution. Precise loft stations, galley layouts, hardware spacing and panel controls are inferred.

The independent model suite checks seat coordinates, walk bounds, moment signs, damping, fuel heat, wheel balance, suspension drop response, steering, door interlocks, 6,941 polar samples and actuator travel. The guidance suite runs 24 simplified longitudinal and directional trials at steps of 0.01 to 0.08 seconds with three mass and density combinations, plus 12 protection cases. The simplified plant omits KSP contact, aerodynamics from other mods and actual input sampling.

The editor captures use synthetic flight data. A ten-person test manifest is used in the cabin. The inventory test also instantiates a full 180-person manifest, toggles the forward view, removes occupants, hides the interior and checks that the boarding door returns to neutral. These are active mesh counts, not measured frame times. The dynamic display atlas refreshes at most five times per second in the forward cabin. Re-entry reuses generated geometry.

### Review corrections and editor inventory

Review found a 0.49 m gap between the lowest rigid hull and the extended tire bottoms. Three temporary placement colliders now mark the tires during editor or prelaunch placement. They are disabled before suspension takes over. Actual spawn height remains unverified. Loss of focus, control ownership or vessel activity now disconnects the autopilot. Walk reserves both continuous and cut/max throttle bindings, while the guide blocks cockpit clicks. A qualified pilot is recommended when CommNet is on.

The full-manifest editor inventory is 812,752 triangles. The forward view reduces that to 408,240 by hiding seating and passenger groups. Leaving cabin range returns to 338,308 triangles. The unoccupied complete mesh has 522,592 triangles, 80 mesh renderers and 310 material submeshes. The measured dimensions are 35.880 m span, 12.296 m height and 42.120 m length. The preview script checks the initial empty cabin, switch registration, door return and visibility changes. It does not simulate an entire flight.

### Required simulator checks

No KSP process was launched. Check the SPH icon, procedural startup, initial runway clearance, uncrewed and crewed commands, fuel mass, parachute-free landings, wheel compression, autopilot capture and manual takeover, duplicate craft, camera teardown, input locks, ReCam shortcuts and ReCivil terrain contacts in a disposable sandbox. The cockpit camera uses a separate projection. The four doors are linked. The galleys are static. Some flight controls and displays are visual only. Passenger heads are stand-ins. Full IVA, complete aircraft systems, pressure simulation, heat distortion, audio warnings, material weathering, compliant fuselage, high-load wing seams and measured GPU cost remain open. M2 remains unqualified.
