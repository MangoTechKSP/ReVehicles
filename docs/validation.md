# Flight readiness

## 0.0.1-alpha.4 - Mechanism review

The forward-and-up nose gear motion and the open-door condition follow the [737 MAX general familiarization material, nose landing gear section](https://fliphtml5.com/cnmzq/cwxd/B737MAX_General_Fam._NT_Mar19/). The actual hinge locations, timing, tire profile and bay depth are estimates. The shell still covers the internal wheel well. Internal clearance and hydraulic linkage travel remain incomplete.

The editor sweep takes 81 samples, checks forward travel during the main swing, and verifies the final oleo position, hidden gear and shut door. The exterior has 350560 triangles across 87 active meshes and 245 submeshes. At distance, two meshes contain 3228 triangles. A full cabin has 825004 triangles. The forward pilot view has 420492. The test reads both transformed tip vertices to catch differences between model displacement and rendered movement. With 1160 kN and -740 kN m, the measured port and starboard rises were 1.318 m and 1.079 m. Both were within 0.01 m of the modeled values. This checks geometry only. Actual aircraft stiffness remains unverified.

KSP launch, in-flight acceptance and optional-mod runtime checks remain pending. This build retains the limitations described below.

## 0.0.1-alpha.3 - Engineering checks

Unity 2019.4.18f1c1 used the Microsoft Basic Render Driver. The authored bounds were 35.880 x 12.296 x 42.120 m. The 12 paint changes reused the same mesh count. A nose strut fixture checked 0.18 m compression, 17 degrees of steering, forward rotation and extension after unload. The images use simulated inputs. They are editor renders.

| View | Active meshes | Triangles | Submeshes |
| --- | ---: | ---: | ---: |
| Exterior | 85 | 343496 | 236 |
| Distance | 2 | 3228 | 12 |
| Exterior restored | 85 | 343496 | 236 |
| Full manifest | 110 | 817940 | 456 |
| Forward pilot view | 100 | 413428 | 336 |

Distance mode enters below 152 projected pixels and returns at 193. Cabin view forces the detailed model. The distant gear uses a position threshold. Control articulation is visible on the detailed model. Both models retain allocated meshes after their first use. These counts do not measure FPS or actual GPU draw calls.

The rigid body receives estimated forces and moments. Each semispan uses the first bending mode with a 7.1 m roll lever arm, 10.05 rad/s natural frequency and 0.33 damping ratio. The engine and control surfaces follow the seven spar sections per side. At a symmetric 706 kN load the target tip displacement is 0.679 m relative to the authored pose. In the editor example, 1160 kN and -740 kN m produced 1.326 and 1.085 m. These are model outputs. The parameters are engineering estimates without 737-9 structural calibration. The rigid fuselage, contacts and collision geometry do not deform. There is no flutter, fatigue or aeroelastic certification claim. See [NASA's flexible-aircraft modeling overview](https://ntrs.nasa.gov/citations/20100023415) for background.

The CPU suite checks 4221 roll and speed-brake combinations, signed differential aileron limits, step response, rebound, unloading and asymmetry at four integration intervals. The revised guidance harness includes surface travel time and roll-spoiler lift loss. The 24 reduced-order guidance trials and 12 disconnect cases passed. Flight testing is still required.

### Optional mods

The [FAR source](https://github.com/dkavolis/Ferram-Aerospace-Research/blob/c27d4be7caf882bb80d1a3478599d7e920e07c07/FerramAerospaceResearch/FARAPI.cs) defines the per-part force modifier. FAR's own patches can add helper modules. ReVehicles declares one controller. On an aircraft with a FARAeroPartModule, RVJet reserves its part-local modifier only when free. It suppresses the duplicate voxel body load for this airframe and retains its own complete aerodynamic model. FAR editor predictions do not include these custom forces. A competing modifier disables the custom aerodynamic loads and blocks engine start. Air-relative flow uses FARAtmosphere.GetWind in world m/s. Ground speed, steering, braking and the parked-door check remain relative to the ground. Test clean unload and quickload, winds from both sides, wheel contact and conflicts with another force provider.

With ReAtmo alone, the read-only 1.5.13 adapter looks up the active environment through FeatureRegistry. It reads the previous flight force for this vessel only, projects its vertical component into the elastic response and never applies that force again. For nonzero replacement-mode loads, the aircraft omits its baseline body-drag term. The remaining split is approximate. Start with ReAtmo stock mode plus wind. Cached accessors depend on internal field names and Mono support. An unsupported schema disables weather telemetry and leaves the aircraft model intact. ReAtmo defers aerodynamic forces to FAR when it detects FAR, so the FAR path skips this observer. No ReAtmo wind function is installed globally.

The standalone adapter harness uses API doubles. It checks provider absence, scoped force ownership, an existing or replaced modifier, vertical wind, invalid wind samples, weather activation, mode and vessel isolation. This does not exercise actual optional-mod DLLs.

The ReCam and ReCivil entry points were checked against local source. Exercise the two shortcuts, captain seat entry/exit and launch-site selector on a separate test host. The custom cabin uses a render texture. Additional atmosphere and cloud passes in this view are unverified. Audio remains absent because the generated test track failed the signal-level check. No KSP session, combined-mod flight, save round-trip or runway acceptance has been performed. M2 remains open.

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
