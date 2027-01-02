# Flight readiness

## 0.1.2-alpha.32 - Landing gear bays and 747 wings

- The Unity gear suite passed on all 32 aircraft. A separate underside mesh probe found no exposed wheels, oleos or folding stays on the 22 variants with covered bays. The ten 737 variants retain their open wheel wells.
- The 737 wheel and cover suite passed six cycle checks. The A318, A319neo and A321XLR passed their dedicated geometry checks. Each variant of the 747 passed 540 wing skin joint checks under asymmetric wing flex and high-lift motion.
- The Release build and the input, link, model, guidance, editor model and package checks passed. KSP flight and graphics mod compatibility still require an in-game pass.

Use `tools/Preview.ps1 -GearChecks` for the fleet run. Set `RV_GEAR_BAY_VIEWS=1`, `RV_GEAR_PROBE=1` and `RV_WING_VIEWS=1` for the underside probes and 747 joint checks. Use `-BayChecks` for the 737 covers and `-A318ChecksOnly`, `-Neo19ChecksOnly` and `-XlrChecksOnly` for the Airbus sweeps.

## 0.1.2-alpha.30 - Fleet cockpit and cabin fit (local build)

See [the aircraft-by-aircraft results and reproduction commands](fleet-fit.md). Unity 2019.4.18f1 checked 32 variants. Each exposed control had to be selectable from at least one crew position and physically reachable in the mesh test. All 3,882 starting targets passed, along with 1,633 repeat and newly exposed targets in the second pose. The projection suite checked three aspect ratios and the control grip suite checked 668 rays.

The host populated 6,410 seats with oversized fixtures and verified the fitted bodies against each other and the aircraft profiles. It sampled 27,565,031 cabin vertices with equipment closed and 28,760,231 with equipment open. No mesh crossed the profile by more than 0.5 mm in the sampled poses. The 787-8, -9 and -10 passed 24,960 additional rays along the edges of the 24 closed entry doors. The separate gear suite passed on all 32 types.

These are offline checks. In KSP, verify the live crew models, external visibility in the editors and on the runway, C-key transitions, moving controls, cabin lighting and view occlusion with installed graphics mods. The mesh tests cannot establish that every pair of internal parts stays clear during motion.

Input, link, model, guidance, editor model and package checks passed. The reproducible ZIP contains 68 files. SHA-256 `8b7b4a5839ba1fd4b27b2757833e27181867e16abfcc1d6a1d29d1e5b0dff575`.

## 0.1.2-alpha.29 - Flight camera, persistent cabins and Concorde (local build)

### Camera and model references

The [SSA seat adjustment](https://github.com/NecrosisO-O/SSA-Airfield-Avionics/blob/32ad37d90d3826f28c07d3f817a2aa5531917072/Source/SSAAvionics/SSAIvaEye.cs) and [display picking](https://github.com/NecrosisO-O/SSA-Airfield-Avionics/blob/32ad37d90d3826f28c07d3f817a2aa5531917072/Source/SSAAvionics/SSASillDisplay.cs#L270-L281) illustrate how a stock internal model ties eye placement and targeting to the active camera. ReVehicles seats and instruments live in the exterior model. The view therefore positions KSP's flight rig and projects input through the same lens.

The Concorde changes draw on the [gear layout](https://www.concordesst.com/02/02gear.html), [engine reheat description](https://www.heritageconcorde.com/concorde-engine-re-heats) and [cruise performance discussion](https://academieairespace.com/wp-content/uploads/2019/06/AAE_D46_UK_WEB.pdf#page=13). Dimensions, animation timing and aerodynamic curves are simulation approximations.

### Offline checks

- Unity 2019.4.18f1, 32 aircraft. The cockpit projection test exercises 3,882 exposed controls within reach at 1920×1080, 1280×960 and 3440×1440. It compares screen markers, rays, press and release from the available crew stations. Each placed cabin retains its meshes at a projected size of one pixel.
- Concorde also has a separate geometry test. Cast from each of the three crew positions until a control is reachable. Require both the correct control ID and a first mesh hit within 3 mm of the target box. All 119 centres passed at each of the neutral and two end positions of the engineer switches. Decorative fittings are excluded.
- Checked 1,283,002 and 1,305,834 cabin vertices with bins shut and open. No mesh extended through the fuselage envelope by more than 0.5 mm between stations 7 and 51. This checks skin clearance. It cannot rule out every contact between interior parts. Sampled the Concorde nose and landing gear through 101 positions each. The separate fleet gear suite passed on all 32 aircraft.
- Tested fitted appearances with synthetic oversized occupants in all 103 Concorde and 471 A380 seats. Runtime appearance still depends on KSP returning a usable crew model.
- Checked 5,289 full-power, clean, trimmed conditions at 135, 156 and 175 tonnes. Two fixed densities cover Mach 0.80–1.07. A third profile falls from 0.48 to 0.14 kg/m³ and covers Mach 0.80–2.02. Minimum axial thrust margin was 33.5 kN at Mach 0.949. These are steady force balances. A climb, fuel burn and the interaction with external aerodynamics require a KSP flight.
- The cockpit uses the existing flight camera in world space. Stock portrait and IVA events remain separate. The Unity host cannot verify third-party visual effects, KSP crew resources or frame times with several fully fitted aircraft.

The Release build, input, link, model, guidance and editor model tests passed. The package check reproduced the 68-file ZIP and verified both clean and upgrade layouts. Local ZIP SHA-256 `a96b9d924df9833328fdc6cceaf503a1d6a7d0feb2f6c8016ba4b56257816112`.

Run `tools/Preview.ps1 -CabinChecks` with `RV_ALL_CABINS=1` and `RV_PREVIEW_SHOTS=check-only` for the fleet checks. In a separate run, set `RV_DECK_FOCUS=Concorde` and `RV_CONCORDE_DETAIL=1` for the mesh probes and close views. Use `-GearChecks` for the fleet gear sweep.

## 0.1.2-alpha.28 - Fleet nose profiles and forward visibility

- Unity 2019.4.18f1 batch render of all 32 forward fuselages on the Microsoft Basic Render Driver. Verified the station coordinate and bilateral symmetry at 301 distances and 15 angular samples per model (144,480 pairs). The images are in [Pics/Forebody](../Pics/Forebody/).
- Repeated the A380, Concorde and both 757 front-quarter renders with cabin geometry hidden. The earlier exposed structures at the 757 forward vestibule and Concorde panels no longer appear in the comparison. The A380 pilot sees the runway threshold and center markings in the test scene. Also rendered the runway on MAX 9, A320neo, 787-9 and Concorde.
- Corrected an extra 737-only overhead assertion in the 787 branch of the test host. Rechecked the camera lifecycle on MAX 9, A330, A380, 777-300ER, 787-9 and Concorde.
- Regenerated all 32 editor meshes. Aircraft length, span and axle station columns match the previous catalogue. Parked heights differ by at most 1 mm. Input, model, guidance, link and editor checks passed. Rebuilt the 68-file install ZIP and checked clean and upgrade layouts. SHA-256 `5586bff7fee76ea240f24e7c8fbcdf520e015e0cfa909408c3de9ee81e23c9d6`.
- Offline measurements and renders only. KSP flight, renderer interaction with other mods, all liveries and every station in every variant were not tested. See the [forebody review](forebody.md) for visual references and the scope of the reconstruction.

## 0.1.2-alpha.27 - 737 flight deck and nose

- Unity 2019.4.18f1 batch rendering on the Microsoft Basic Render Driver. Tested MAX 8, MAX 9 and 737-200 through -900ER across ten models. Each pilot station reached all 77 added roof targets in the dedicated view. The host exercised switch travel, return to rest, independent wipers, APU, left electric pump and air supply. Both MAX variants exposed 151 of 151 registered targets to the existing ray test.
- Independent departure harness, 10 keyboard departures and 20 arrivals. MAX 9 showed 0.000 m initial rise and 1,632 m takeoff roll under the host settings.
- .NET release build passed without warnings. Input, model, guidance and link tests passed, along with 32 editor candidates and 68 packaged files. ZIP SHA-256 `12b3ec88dad28a2345f8680201ecbb6579ff14c3ee585beb967d869b95e53f23`.
- Limitations include live IVA input routing, external camera mods, stock staging callbacks and ship volume in KSP. No KSP runtime was started. Cockpit-only selections and outstanding work are listed in [737 controls](737-controls.md).

## 0.1.2-alpha.26 - 777 boarding

**Offline preview.** Unity 2019.4 checked the real walkthrough and door meshes with simulated keys, pointer input and KSP crew services. The active game's EVA permissions, reboarding, suits, camera tools and audio still need testing in KSP 1.12.5.

- Both 777s passed 101 opening positions, a blocked walk without stairs, a round trip of 392 frames per direction, a landing height check, 24 crew transfer guards and simulated refusal, retry, hand-off and restoration.
- The initial 777-200ER layout placed the central cart counter in the route. The counter now holds two carts. Shorten the first-row footrest housings and move the four screens closer to the seats to clear the route. An interior view exposed window trim extending across the door opening. The trim stops at each jamb. The portal test now includes the active interior view.
- Tested room entry, privacy, pinch prevention, faucet, soap, lid, timed flush, towels, mirror and disposal on both variants. Ran the .NET release build, input, model, guidance, provider, editor and package checks.

## 0.1.2-alpha.25 - Gear and door linkages

**Offline preview.** Unity ran the rendered aircraft and a separate PhysX runway harness with synthetic inputs. Live KSP 1.12.5, installed add-ons, player controls and frame cost on a graphics card remain unverified.

- The gear test measured the centres of mesh pins for each of three legs at 101 travel positions and three suspension states. Across nine variants this covered 8,181 leg positions. The largest measured joint mismatch was about 0.0025 mm. The test checks internal mesh alignment, not real-world dimensions.
- An initial sweep found the lower 787-10 clevis overlapping the truck by 24.8 mm at its distinct stow angle. Its attachment moved 66 mm up the collar. Final sampled clearance above the beam, allowing for the lug radius, was 39.7 mm on the -10, 36.5 mm on the other two 787s, 48.5 mm on both 777s and at least 69 mm on the 757s and 767s. This is a local plane check. It cannot rule out every possible intersection.
- Measured crank and carrier endpoints on 18 moving 777 doors at 80 visible positions each. Both pin pairs followed the rotated leaf. The 777-200ER has eight doors and the 777-300ER has ten.
- The nine aircraft plus the MAX 9 and Concorde completed 11 keyboard departures and 22 arrival tests. The 20 ms departure runs reported 0.000 m initial rise. The MAX 9 used 1,632 m and Concorde 1,750 m in this scenario. Both reported 0.00 m rebound on the 20 ms and 40 ms approaches. These are test conditions, not performance guarantees.
- The .NET release build, input, model, guidance, provider, 32 editor assets and reproducible ZIP checks passed.

## 0.1.2-alpha.24 - 787 boarding and forward lavatory

**Offline preview.** Unity 2019.4 rendered the three 787 variants with the Microsoft Basic Render Driver. Tests used simulated keys, pointer rays and a stand-in for KSP crew services. Live EVA, reboarding, user controls, third-party suits, audio playback and performance remain unverified.

- Each 787 reached the apron from 1L and returned in 355 simulated frames per direction at 20 ms. Removing the steps blocked the next attempt. Each variant passed 24 refusal conditions, a failed transfer, a repeat request, a simulated hand-off and restoration of the previous port.
- The initial 787-9 render exposed a door crank crossing the vanity. A ray through the washbasin traced this to a rod built perpendicular to its animation axis. For each of the 24 doors the corrected links tracked the hinge, elbow and rotating door pin within 0.2 mm at 84 visible positions. The 1L check also sampled clearance along each rod against the forward room.
- The open portal check scanned active mesh vertices in the straight 0.612 m wide test corridor. It sampled 924,058 vertices on the -9, 892,938 on the -8 and 953,342 on the -10. This check covers vertices and the camera route. It does not prove whole-triangle or Kerbal collider clearance.
- On each 787 the forward room passed a walk from the exit, opening, entry, closing, tap, lid, flush and exit. A separate fixture check exercised the threshold guard, soap, towels, waste, mirror and timing. The MAX 9 and Concorde stair walks were rerun.
- The release DLL built against local KSP assemblies. Input, model, guidance, link, editor and package checks passed.

## 0.1.2-alpha.23 - MAX 9 lavatory and fleet seating

**Offline preview.** Unity ran the actual model, view code and fixture hit tests with simulated player input. Gameplay in KSP 1.12.5, custom shaders, actual crew occupancy, spatial audio playback and frame time remain unverified.

- The MAX 9 test went from the left entry to the lavatory and back with D, W and S input. It checked a blocked approach, sight limits, opening from the aisle, walking in, closing from inside, opening from inside and leaving. Separate fixture tests exercised the fold, pinch guard, occupancy, tap timer, pump, single towel, waste flap, cover, flush lockout and reset.
- Unity rendered the mirror from two observer positions and checked deactivation while looking away. The reflection uses a 256 by 416 off-axis view clipped to the compartment, with a 100 ms refresh interval when stationary.
- The Unity seat harness ran **32 aircraft**. At each of **6,345 passenger seats** the occupied stub rejected entry without a sound. The observer then sat, stood and sat again. Both callbacks matched the seat's horizontal coordinates and a point 0.66 m below the eye to within 2 mm. The **65 flight deck positions** each generated one entry callback. Selecting the same pilot view again generated none. The total was **12,755 callbacks**. This is a trigger and coordinate test. The audio mixer was not measured.
- The release build against local KSP assemblies, input, model, audio sample bounds, guidance, provider and editor checks passed. The install tests checked a reproducible archive, clean installation, upgrade and malformed archives.

## 0.1.2-alpha.22 - MAX 9 boarding and shared stair safeguards

**Offline preview.** No game process was started. Live game callbacks, Kerbal spawning, boarding, suit replacements and uneven terrain remain unverified.

- Unity 2019.4 exercised a complete 101-position MAX 9 door sweep, the sill coordinates, ground contact of the visual model, distance culling and restoration, and slide exclusion. The walkthrough host simulated W and S at 20 ms for 266 frames each way on the MAX 9 and 368 each way on Concorde. Both blocked further travel with stairs unavailable.
- On each type the production EVA request ran in an editor namespace with simulated KSP services and an untagged trigger. Real Unity raycasts and overlap checks tested a paved surface, a missing surface and an obstacle. The harness covered 24 rejection conditions, empty crew, refusal, debounce, successful hand-off, landing-edge protection, restoration of the previous airlock and camera recovery.
- The model tests checked the path at 2 cm spacing, both edges and all eight service, door and slide combinations. The camera host checked ten types including all three Dreamliners. The Concorde study checked both washrooms, service drawer and steering.
- The release build against local KSP assemblies, input, model, guidance, provider and editor tests passed. Packaging checked the 68-file GameData/ReVehicles tree, reproducibility, clean and upgrade installs and rejection of malformed archives.

## 0.1.2-alpha.21 - Dreamliner electronic windows

**Offline preview.** The light samples are from the Unity preview scene. They are relative brightness readings, not measured aircraft transmission. KSP was not launched. In-game shader selection, frame time, actual save/load and compatibility with replacement shaders remain open.

- The 787-8, 787-9 and 787-10 studies checked all switch halves, fade speed, the two independent HUD stations, gear geometry, controls, seats, exits and stowage. The geometry check now excludes disabled exhaust effects and measures actual vertices at the vertical limits. In the 787-9 study an inactive wake had extended 123 mm below the tires.
- The editor captured 8 by 8 pixel samples at fixed positions on both sides. Each successive setting had to reduce interior brightness, the darkest had to be below 25% of clear and the exterior had to darken with the cabin hidden. A single clear pane among dark neighbours survived the production serializer round trip.
- Samples and counts appear below. The far model omits the film.

| Aircraft | Windows | Port, clear to dark | Starboard, clear to dark |
| --- | ---: | --- | --- |
| 787-8 | 120 | 0.725 0.568 0.348 0.174 0.064 | 0.728 0.568 0.342 0.166 0.053 |
| 787-9 | 140 | 0.725 0.567 0.346 0.173 0.064 | 0.727 0.565 0.342 0.166 0.053 |
| 787-10 | 164 | 0.725 0.568 0.347 0.173 0.064 | 0.727 0.566 0.342 0.166 0.053 |

The Release build against local KSP 1.12.5 assemblies, input, model, guidance, provider and editor checks and 68-file clean and upgrade installation tests passed.

## 0.1.2-alpha.20 - Concorde cabin and passenger stairs

**Offline preview.** No game process was started. Actual spawning and boarding have not been tested. The mobile stair is traversable by the ReVehicles walkthrough camera. Physical Kerbal walking on the mesh is unsupported. Stock EVA is requested at the bottom.

- The Unity cabin test drove the production camera with simulated W and S input for 368 frames each way at a 20 ms frame interval. It reached the stair foot, returned to the aisle and remained inside without stairs. The same host checked fresh seat callbacks, repeated view selection and returning to flight controls on ten aircraft.
- The studio used the actual room pickers to open and close both doors, raise and lower each lid, run each tap, check occupancy and exercise the galley controls. An earlier preview exposed the wing root in the washroom. The upper surface now ends between the skin and cabin lining.
- The separate boarding host used Unity transforms, a physical pad, obstacles and the production EVA handler. KSP services, players and eligibility were simulated. The editor substituted its Untagged tag for KSP's Airlock tag. Tests covered 23 blocked cases, a declined hand-off, duplicate suppression, an accepted hand-off and previous airlock restoration. These results cannot verify stock tags, Kerbal placement, roster updates, vessel switching, saves, suit selection or the ability to reboard.
- Model checks covered threshold protection, the two occupied rooms, 550 samples along the 1L path, access interlocks, a 24 kHz transient and audio bounds. The Release build used KSP 1.12.5 assemblies. Offline model, input, guidance, integration and package checks passed.

## 0.1.2-alpha.19 - Concorde steering and nose gear

**Offline only.** No KSP process was started. See [game acceptance](flight-acceptance.md) for input, live mod and save checks.

- Unity 2019 ran `tools/Preview.ps1 -TaxiChecks` on 32 airframes. Each ran left and right commands at 20 and 40 ms physics steps. All 128 trials checked support, signed heading, stopping, five seconds of brake hold and a second taxi start. The host uses yaw commands, constant sea-level density, a flat surface and constant mass. It bypasses keyboard dispatch.
- A 10 s sustained yaw input starting near 2.25 m/s produced a heading change of 14.69° with the pedal model alone. With the handwheel enabled, heading changed by about 75° in the same test. The MAX 9 remained near 60° in its own test. These simulation results are specific to each case.
- The model tests check taps, prolonged yaw, reversal, centring, automatic commands, takeoff power, high speed and loss of pressure at 20, 40 and 80 ms. The input host checks signed steering angles, control labels and braking advice below 3 m/s.
- The Concorde studio checked eight steering poses, twenty suspension samples and 101 nose-gear travel positions. The first stowed sweep found a torque-link conflict. The final sweep measured minimum sampled vertex separation of 19.3 mm from individual door triangle bounds, 20.9 mm to the bay ceiling, 66.4 mm laterally and 111.5 mm at the ends. This is a sampled test. It does not prove continuous separation or cover every internal fitting.
- Exterior geometry grew from 418,561 to 436,537 vertices. The additional detail is in the bay, doors and nose leg. No live frame rate was measured. The external dimensions remain 25.586 × 11.401 × 62.105 m in Unity.

## 0.1.2-alpha.18 - Concorde cold start and takeoff checks

**Offline preview.** No KSP process was launched. Game events, loaded craft, resource routing, third-party input locks, live weather and old saves still require [in-game checks](flight-acceptance.md).

- The first test of a deliberately extreme 102.7 t parked state with 19.8 t of aft trim put the effective mass centre 2.62 m aft of its nominal position. The aircraft pitched beyond 5° within 1.64 s, even with the pumps returning fuel. On parked loads the revised distribution retains at least half the nominal static nose share in the simple two-support model. Total LiquidFuel is unchanged. The ground protection uses AUTO and the ordinary 73 kg/s return rate. ModelTests checks 386 fuel quantities for valid, repeatable restoration and verifies that airborne trim remains unchanged.
- Unity `tools/Preview.ps1 -PilotChecks` passed eight full-hull cases at 20 and 40 ms steps. The host models cold engine acceleration, electrical and hydraulic availability, the visor and nose drive, a brake hold, four seconds at 15% power, full throttle with reheat, a pilot reaction delay, easing off at 10° and waiting for 0.6 s of continuous positive climb before requesting gear up. The host then maintains a climb for 30 s. The recovered mass centre begins approximately 0.746 m aft and advances to nominal at the pump rate. The host supplies pilot commands directly. It does not run KSP's scene, toolbar, action groups or stage manager.
- A separate controller host links the production cold-start method, setup and taxi event, stage callback and departure display. It covers recovery after a refused stage without a second stage callback, 17 rejected starts, the two twin-engine fuel selection branches, partial power with four reheats armed but unlit, a missing reheat, trim transfer, disabled controls and a 170-second jump in wall time. Aircraft services external to the handlers are simulated.
- A focused rerun of `-DepartureChecks` passed both the MAX 9 and Concorde, including the three Concorde taxi cases and four touchdown runs. The release build, model, input, guidance, integration and package checks use the local KSP 1.12.5 reference assemblies and test substitutes where required.

| Modeled load | Taxi travel at 20 ms | Distance to 1 m, 20 ms | Distance to 1 m, 40 ms |
|---|---:|---:|---:|
| 102.70 t, restored trim | 2.68 m | 761 m | 757 m |
| 155.70 t, default | 1.76 m | 1,486 m | 1,488 m |
| 174.38 t, full tanks | 1.57 m | 1,811 m | 1,822 m |
| 185.07 t, upper reference | 1.48 m | 2,014 m | 2,012 m |

Distances include the initial taxi segment. The scene uses still sea-level air, a flat strip, a constant aircraft mass and a scripted pilot. These test figures are specific to the simulation.

## 0.1.2-alpha.17 - Concorde takeoff controls and rotation

**Offline preview.** The takeoff cue is a game approximation. It does not predict remaining runway, weather or safe speeds. No live KSP flight, installed mod combination, stock stage dispatch, physical keyboard timing, fonts or save upgrade was tested.

### Reproduction and fix

The original keyboard host sustained a positive pitch command through rotation. A second pilot waits at least 300 ms after detecting the cue and alternates press and release on a roughly 180 ms cadence. With the previous elevon response and cue, 14 of 24 pulsed trials failed the 2,450 m target. The default-fuel aircraft could pass 3,000 m without clearing the surface. The earlier advice to tap the key was unreliable.

The revised low-speed moment schedule retains control authority through rotation. A separate runway law tapers the elevon command before the tail roller reaches the ground. The model continues to integrate the aerodynamic and wheel forces on the physical hull. It never adds a launch impulse or assigns takeoff velocity. The [guide](concorde-controls.md#understanding-the-speed-cue) explains the new weight reference. The 160 t reheat recommendation keeps a margin in the test scene and does not impose a power limit.

### Results

`tools/Preview.ps1 -ConcordeChecks` uses a level strip, still air at 1.225 kg/m³, a constant test mass, full collision hull and 20 or 40 ms steps. It measures distance from the starting point until the aircraft is clear of wheel support, over one metre above design stance and climbing faster than 1 m/s. The script then flies for 30 seconds. It emulates pilot choices, uses a prescribed 5° nose and steps the engine model. It does not click the live UI or simulate fuel routing through KSP.

- The matrix covers 88.27, 102.62, 126.54, 155.70, 160.00, 174.38 and 185.07 t. At both steps, all seven masses fly with reheat and the first five also fly dry, each with both pilot profiles. The four remaining cases use sustained input without reheat at the two heaviest masses. Those cases have very little runway margin. There is no pulsed dry claim above 160 t.
- All 52 cases passed the 2,450 m distance check, the 25 mm hull clearance check and the tail-roller compression check below 1 mm. The measurements below are rounded metres at 20 ms. A late input, a slope, a different density or a headwind can change the results.

| Mass | Pitch cue, m/s EAS | Dry, sustained | Reheat, sustained | Reheat, pulsed |
|---|---:|---:|---:|---:|
| 155.70 t | 94 | 1,750 | 1,454 | 1,707 |
| 174.38 t | 99 | 2,149 | 1,777 | 1,981 |
| 185.07 t | 102 | 2,401 | 1,981 | 2,221 |

- The Unity fleet suites exercised 32 departures, three additional Concorde taxi cases, 64 arrivals and 64 guided flights. InputTests simulates UI calls, engine activation and interlocks. The new tests verify mass capture at the roll, no brake or throttle change on setup, inhibited selections, guidance after a bounce, climb confirmation and handoff after gear selection. The harness substitutes the cold-start dispatch target and camera.

## 0.1.2-alpha.16 - Concorde runway tutorial and 737 main gear

**Offline checks only.** No KSP execution. The host cannot exercise the stock staging stack, part-menu ordering, game fonts, live mods or saved vessels. See [game acceptance](flight-acceptance.md).

- InputTests drives the production Concorde readout, tutorial row, stage callback and taxi handler with simulated stock controls. It tests 360, 400, 480, 514, 515, 559 and 560 pixel window widths at 325 pixels high. Rectangles clear the navigation row. Tests cover fuel, a locked or disabled stage, recovery instructions after a rejected stage, a timed hint, the brakes and high power, a disabled GUI and brake-release interlocks. The cold-start button dispatch and camera are test doubles. Text metrics and real mouse routing still need a game check.
- Unity 2019.4 `-BayChecks` passed on six aircraft. Each case sweeps 81 positions while retracting and checks the reverse path back to full extension. Maximum rod closure error rounded to 0.0000001 m. The wheel pair remained visible. Main and nose wheel rotation stopped at different points. The door check also exercised 19 suspension settings per side. The table gives the lowest sampled clearances in metres. The seal check uses transformed tyre vertices against the inboard half-circle. The panel check uses panel vertices against a conservative tyre cylinder. Neither is a continuous collision test.

| Airframes | Fixed leg cover | Moving inner panel | Inboard seal |
|---|---:|---:|---:|
| 737-600 and -700 | 0.0761 | 0.0567 | 0.0275 |
| 737-800, -900ER, MAX 8 and MAX 9 | 0.0507 | 0.0318 | 0.0141 |

- `-GeometryFleet` found finite geometry on 32 airframes. The MAX 9 model had 934,778 vertices across the inspected meshes. `-GearChecks` passed all 32 airframes. `-CabinChecks` passed the camera, focus, aim, walk, overlay, resize and release cases on ten aircraft, including Concorde and the MAX 9. See [the 737 model](737-gear.md) for the rendered states and visual limitations.
- `-DepartureChecks` passed 32 scripted keyboard departures with hulls, 64 arrivals and three Concorde taxi cases. The first metre took 6.94 s from a cold, unbraked start at idle and 3.04 s after releasing brakes and selecting 15% power from warm idle. MAX 9 and Concorde passed 1 m height at 1,632 and 2,088 m along the simulated runway. These are flat-runway results under the host's default fuel, air and input assumptions. They do not establish in-game performance.

## 0.1.2-alpha.15 - Concorde departure and runway controls

**Offline checks only.** This build targets KSP 1.12.5. The Unity scene runs the aircraft math and wheel contact model in a local, flat runway frame with scripted commands. It cannot exercise stock stage dispatch, resource flow, UI ordering, live mods, actual flight controls or save migration inside KSP. See the [game acceptance checks](flight-acceptance.md).

- Unity 2019.4, `tools/Preview.ps1 -GearChecks` passed all 32 aircraft from both seats, with 340 control projections. Changing from gear view to throttle view matched a direct change from either seat. The new picker agreed with an independent two-pass implementation for 3,072 additional rays. Pointer jumps and a width change refreshed the markers. The hint budget is 12 new visibility rays per repaint. This is a work limit, not a measured frame rate.
- `-RunwayChecks` passed 32 departures plus 96 additional ground cases. `-FlightChecks` passed 64 guided flight cases. `-DepartureChecks` uses attached hulls and discrete pitch commands to test full-power departures, then runs the arrival suite. The pilot model begins commanding Concorde pitch at 101 m/s. This is a simulation test input, not a certified speed.
- Default-fuel Concorde in still sea-level air took 6.94 s from cold starter engagement with brakes off and throttle at idle to travel one metre. From warm idle with a 15% power command, the first metre after brake release took 3.04 s. The powered hold test also checks brake drift. These times are specific to the test scene.
- The .NET input host links the actual staging, contact, gear, throttle and taxi control code against substitute game services. It checks an occupied stage, failed-start recovery, fuel and air guards, a 1,000-step parking hold, collision handoff and a single taxi power command. Model tests exercise Concorde and A380 reverse selection, powered braking, cancellation and full forward recovery. The guidance, compatibility, editor and ZIP checks also pass.
- The compound test passed all 32 full-hull departures and 64 arrivals. The scripted pilot cleared one metre at 1,632 m on MAX 9 and 2,088 m on Concorde. Both kept climbing over the next 30 s. Across the two Concorde landing cases, peak nose travel from full extension changed from 0.541 and 0.519 m to 0.470 and 0.450 m with the revised damper and a 0.475 m mesh limit. The observed remaining margin is small. The automated guard applies to these two conditions only.

## 0.1.2-alpha.14 - Landing gear controls

**Verified offline.** Live KSP 1.12.5 input, third-party overlays and actual runway operation remain [pending](flight-acceptance.md). See the [illustrated guide](flight-controls.md#landing-gear).

- Unity 2019.4 · `tools/Preview.ps1 -GearChecks` passed all 32 models. Each seat targeted the physical grip at five positions in Gear view. Both MAX models also repeated the test in the normal forward view. All 340 projected rays reached the gear control at 1280 × 720 with the cockpit occlusion checks and bottom bar applied. Each step toward DOWN put the centre of the grip lower. The tests use an empty adjacent seat. They check the grip centre and projection, not every point on the rim or every display size.
- The first checks caught a keypad intercept on the 777 and a control-wheel intercept on the 767. Both seats passed after changing the viewpoint. The 757, 767, 777 and A330 now have the same UP/DOWN sense as the MAX. The MAX images show the actual Unity preview, with simulated instruments. A separate `-CabinChecks` run passed all ten tested decks, covering view changes, input handoff, movement, overlay, resize and release.
- `InputTests` ran the production selector and action handlers against simulated KSP services. Checked click and quick release, blocked pulls with spring return, both seat directions, cancelled strokes, mouse conflicts, loss of control, stock indication, custom binding, reversal in transit, a repeated explicit direction and Concorde neutral resume. A separate throttle test covered an input with no intermediate drag frame and a competing hardware command. The full game event loop was not executed.
- The release build had zero warnings or errors. The input, model, guidance and add-on link tests passed, as did editor model checks and clean and upgrade package tests. The 68-file install ZIP has SHA-256 `174cfb654190db5e11143f3ffa72d8eda869a73e892a3bbb86aeaf3a429e7430`.

## 0.1.2-alpha.13 - Default departures

**Offline test.** All 32 aircraft passed `tools/Preview.ps1 -StageChecks` in Unity 2019.4. The first run used flaps up. The 747-8 and all three 787s exceeded our 2,450 m runway target. With the new presets the longest measured run was 2095 m. The smallest sampled clearance under any hull bounding box was 0.215 m. The harness retained the default configured mass and fuel. The aircraft began stationary with the brakes off. After five seconds, it commanded engine start and full power together. It sampled discrete pitch requests every 180 ms and required a sustained climb through gear and flap retraction for 30 seconds. Concorde used the takeoff nose configuration and dry thrust in both runs.

The distance is measured at a one-metre rise with positive climb. These values are specific to the simulated flat runway at fixed sea-level density. The staging callback is checked separately in the input host. The physics test does not run the KSP editor, supply a physical key event or simulate live resource routing. In-game acceptance is [pending](flight-acceptance.md).

The Release build and all four managed suites passed. Model checks include explicit UP selection, migration from older lever settings and restoration of saved detents. Archive tests covered clean and upgrade installs with 68 files. ZIP SHA-256 `f58a429d411c2b5335a6dd5f54e94fec30ce10c8c0f4cd69497059cf18533458`.

| ID | Flaps up (m) | New part (m) | Height after 30 s (m) | Min gap (m) |
|---|---:|---:|---:|---:|
| B732 | 2436 | 1770 | 378.0 | 0.545 |
| B733 | 1873 | 1344 | 478.4 | 0.495 |
| B734 | 1816 | 1324 | 510.9 | 0.495 |
| B735 | 2026 | 1495 | 440.2 | 0.486 |
| B736 | 1811 | 1335 | 436.4 | 0.532 |
| B737 | 1709 | 1254 | 470.9 | 0.549 |
| Max8 | 1951 | 1448 | 475.4 | 0.379 |
| B738 | 1779 | 1273 | 479.9 | 0.357 |
| Max9 | 2264 | 1632 | 490.4 | 0.269 |
| B739 | 2052 | 1481 | 508.0 | 0.574 |
| B744 | 2447 | 1572 | 387.5 | 0.859 |
| B748 | 2823 | 1638 | 358.9 | 0.613 |
| B752 | 1293 | 1165 | 470.6 | 0.847 |
| B753 | 1240 | 1093 | 502.7 | 0.939 |
| B762 | 1431 | 1225 | 429.4 | 0.879 |
| B763 | 1654 | 1281 | 405.3 | 0.872 |
| B772 | 2350 | 1546 | 411.0 | 0.788 |
| B77W | 2245 | 1382 | 440.1 | 0.698 |
| B78X | 2919 | 1640 | 363.6 | 0.281 |
| B788 | 2486 | 1648 | 382.8 | 0.719 |
| B789 | 2564 | 1640 | 373.0 | 0.368 |
| A318 | 1470 | 1239 | 443.7 | 0.631 |
| A319 | 1515 | 1253 | 448.5 | 0.631 |
| A319Neo | 1547 | 1258 | 438.5 | 0.510 |
| A320Ceo | 1330 | 1123 | 506.1 | 0.620 |
| A320Neo | 1686 | 1252 | 424.5 | 0.540 |
| A321Ceo | 1602 | 1089 | 509.4 | 0.594 |
| A321Acf | 1738 | 1137 | 484.2 | 0.435 |
| A321Xlr | 2363 | 1364 | 360.6 | 0.215 |
| A333 | 2333 | 1452 | 375.0 | 0.572 |
| A388 | 1823 | 1811 | 328.3 | 1.258 |
| Concorde | 2095 | 2095 | 523.6 | 0.887 |

## 0.1.2-alpha.12 - Takeoff, guidance and landing

**Offline verification only.** Unity 2019.4 ran independent scripted tests in a flat local frame. No KSP 1.12.5 gameplay was performed. Runway seams and slopes, floating origin changes, KSP vessel startup and resource routing, crash logic, live pilot input and third-party forces still require the [in-game checklist](flight-acceptance.md).

- `tools/Preview.ps1 -HullChecks` passed 32 default-fuel departures. Removed temporary gear bounds after checking height and attached the runtime collision shapes to the rigidbody. Used the shared strut and aircraft forces, engine spool and thrust calculations, a scripted throttle and pitch input, and constant takeoff mass. Started from rest, applied half power against brakes, released brakes, accelerated at full power, rotated, retracted gear and flaps and continued climbing for 30 seconds. The smallest sampled vertical clearance below any hull bounding box was 0.228 m. The earlier unrestricted input had reached the runway on several models. The new input schedule reduces upward elevator demand near the ground pitch envelope. It does not guarantee tail clearance under all inputs or loads.
- `-RunwayChecks` passed the 96 additional stationary cases with the revised suspension. These used a lighter test body with simulated inertia resets and covered empty weight with initial sinking, raised placement and a longer timestep. The largest recorded displacement along the runway was 0.034 m.
- `-FlightChecks` passed 64 independent 145-second guided climbs and turns at 20 and 40 ms with fuel burn and a brief lateral airflow disturbance. The maximum errors observed over the final 10 seconds were 1.65 m in altitude, 0.01 m/s in speed and 0.55 degrees in heading.
- `-LandingChecks` passed 64 touchdowns and stops. Initial descent speeds were 1.30 and 2.25 m/s at 36% and 19% of configured fuel respectively. Braking starts 2.5 seconds after main contact. The largest combined strut force was 2.63 times aircraft weight. Landing trials use wheel rays and a prescribed approach attitude without attached hulls. They exclude structural damage and reverse thrust. Concorde nose compression can still exceed the modeled visual stroke in this test.
- Release build against KSP assemblies, input, aircraft model, guidance and integration suites passed. Editor checks covered 32 root parts and 64 cargo nodes. The package checks covered clean and upgrade installations. The install ZIP has 68 files inside a single GameData/ReVehicles tree. SHA-256 `9d5f82e19e34941e852d5625b3f978ec1524bcaa376953fc57a2144a475ac58e`.

Distance and forward speed are sampled when the body has risen one metre with all wheels clear and climb above 1 m/s. Height is relative to the initial placement 30 seconds later. Landing distance includes the short approach from the initial test position. Numbers are simulated measurements for regression testing and should not be used for flight planning.

| Aircraft ID | Distance (m) | Speed (m/s) | Height (m) | Min gap (m) | Peak wheel load (× weight) | Longest stop (m) |
|---|---:|---:|---:|---:|---:|---:|
| B732 | 1771 | 92.7 | 367.4 | 0.545 | 2.40 | 606.7 |
| B733 | 1362 | 93.1 | 477.5 | 0.495 | 2.30 | 627.2 |
| B734 | 1348 | 95.9 | 519.2 | 0.495 | 2.25 | 650.6 |
| B735 | 1493 | 93.4 | 444.5 | 0.486 | 2.31 | 627.3 |
| B736 | 1329 | 88.0 | 424.8 | 0.532 | 2.57 | 546.6 |
| B737 | 1252 | 89.0 | 459.6 | 0.549 | 2.50 | 558.7 |
| Max8 | 1446 | 95.0 | 473.7 | 0.399 | 2.34 | 653.6 |
| B738 | 1271 | 90.6 | 468.2 | 0.365 | 2.39 | 595.7 |
| Max9 | 1630 | 99.7 | 488.5 | 0.296 | 2.28 | 693.8 |
| B739 | 1477 | 96.5 | 494.7 | 0.574 | 2.39 | 629.3 |
| B744 | 1560 | 92.3 | 376.2 | 0.852 | 1.63 | 627.2 |
| B748 | 1633 | 93.9 | 350.3 | 0.627 | 1.63 | 706.4 |
| B752 | 1161 | 86.0 | 455.0 | 0.847 | 2.59 | 574.8 |
| B753 | 1085 | 87.1 | 486.3 | 0.939 | 2.59 | 608.0 |
| B762 | 1221 | 86.2 | 422.6 | 0.879 | 2.62 | 557.6 |
| B763 | 1270 | 86.6 | 392.8 | 0.872 | 2.63 | 595.6 |
| B772 | 1539 | 90.9 | 396.3 | 0.776 | 1.99 | 608.4 |
| B77W | 1374 | 92.8 | 444.4 | 0.692 | 2.00 | 675.9 |
| B78X | 1635 | 90.1 | 356.3 | 0.272 | 1.67 | 633.7 |
| B788 | 1642 | 89.5 | 371.2 | 0.715 | 2.57 | 592.1 |
| B789 | 1624 | 89.9 | 368.2 | 0.350 | 2.61 | 620.0 |
| A318 | 1229 | 85.4 | 441.3 | 0.631 | 2.55 | 587.6 |
| A319 | 1245 | 85.6 | 434.4 | 0.631 | 2.53 | 594.2 |
| A319Neo | 1248 | 85.8 | 434.1 | 0.510 | 2.44 | 616.4 |
| A320Ceo | 1111 | 86.3 | 496.4 | 0.620 | 2.46 | 610.0 |
| A320Neo | 1250 | 86.8 | 421.5 | 0.540 | 2.35 | 686.4 |
| A321Ceo | 1081 | 86.9 | 501.8 | 0.583 | 2.34 | 681.2 |
| A321Acf | 1131 | 88.3 | 480.7 | 0.427 | 2.29 | 719.8 |
| A321Xlr | 1380 | 89.7 | 369.7 | 0.228 | 2.33 | 781.6 |
| A333 | 1441 | 86.4 | 362.5 | 0.566 | 1.98 | 650.9 |
| A388 | 1811 | 89.2 | 318.6 | 1.258 | 1.50 | 610.2 |
| Concorde | 2076 | 108.4 | 512.3 | 0.868 | 1.41 | 818.2 |

## 0.1.2-alpha.11 - Ground stability and rotation

**Unity 2019.4 offline tests. Actual KSP 1.12.5 flights remain pending.** Run `tools/Preview.ps1 -RunwayChecks` to repeat the isolated PhysX tests. No real flight data is implied.

Each test reads the part's dry mass and fuel, creates one dynamic rigidbody and raycasts the aircraft's gear stations against a flat surface. The test shares the production axle layout, strut load, tyre forces, inertia bounds, lift, drag and pitch response. At unpack and at the staged power command it supplies deliberately undersized inertia and checks recovery. A separate guard checks a one-tonne placeholder, packed state and kinematic state. The input host invokes the actual staging callback and checks all 256 combinations of ground-start conditions.

Each default-fuel departure uses a 20 ms step. The harness holds the brakes during startup, raises the power command to half, releases the brakes and commands full power, then requests pitch-up. All 32 cleared one metre with positive climb. Each aircraft also passed three stationary cases covering empty mass with 18 cm initial sink, a 22 cm placement gap at 40 ms, and 8 cm sink at 80 ms. Peak post-settling vertical speed across all 128 cases was 0.0045 m/s. The largest braked displacement was 0.092 m.

| Model | Braked motion (m) | Distance at clearance (m) | Forward speed (m/s) | Climb (m/s) |
|---|---:|---:|---:|---:|
| B732 | 0.013 | 1423 | 84.7 | 2.05 |
| B733 | 0.014 | 1135 | 86.1 | 2.17 |
| B734 | 0.013 | 1081 | 87.0 | 2.10 |
| B735 | 0.015 | 1217 | 85.5 | 2.16 |
| B736 | 0.023 | 1229 | 84.9 | 2.35 |
| B737 | 0.023 | 1141 | 85.3 | 2.36 |
| Max8 | 0.015 | 1165 | 86.5 | 2.00 |
| B738 | 0.019 | 1129 | 86.1 | 2.13 |
| Max9 | 0.013 | 1196 | 87.0 | 1.82 |
| B739 | 0.016 | 1153 | 86.5 | 1.97 |
| B744 | 0.028 | 1422 | 93.3 | 1.52 |
| B748 | 0.022 | 1496 | 95.1 | 1.21 |
| B752 | 0.026 | 1066 | 86.6 | 2.40 |
| B753 | 0.021 | 1002 | 87.9 | 2.25 |
| B762 | 0.030 | 1122 | 86.8 | 2.28 |
| B763 | 0.024 | 1171 | 87.4 | 2.12 |
| B772 | 0.023 | 1407 | 91.2 | 1.84 |
| B77W | 0.018 | 1273 | 93.4 | 1.60 |
| B78X | 0.014 | 1513 | 90.5 | 1.88 |
| B788 | 0.019 | 1514 | 89.8 | 2.23 |
| B789 | 0.016 | 1499 | 90.3 | 2.05 |
| A318 | 0.022 | 1177 | 85.4 | 2.39 |
| A319 | 0.025 | 1188 | 85.4 | 2.33 |
| A319Neo | 0.025 | 1193 | 85.7 | 2.32 |
| A320Ceo | 0.024 | 1061 | 86.2 | 2.35 |
| A320Neo | 0.027 | 1186 | 86.4 | 2.03 |
| A321Ceo | 0.019 | 1034 | 87.6 | 1.98 |
| A321Acf | 0.020 | 1076 | 87.9 | 1.89 |
| A321Xlr | 0.016 | 1280 | 88.6 | 1.52 |
| A333 | 0.020 | 1332 | 87.5 | 1.65 |
| A388 | 0.022 | 1674 | 91.0 | 1.60 |
| Concorde | 0.065 | 1739 | 110.5 | 1.90 |

The harness prescribes a spool ramp, rated thrust, standard sea-level density and a representative takeoff flap setting. It excludes KSP staging physics, fuel routing, other attached parts, damage, the KSP runway mesh, terrain seams, weather, aerodynamic providers and inter-mod input. The table is for regression comparison only. These speeds are not pilot targets. The test does not qualify sustained flight, landing or engine startup in a live game.

The fleet check covered 3,068 switch projections at three ratios, 624 steering and throttle rays, independently commanded exhaust outlets and exterior pane restoration across 32 models. The camera host exercised ten variants. For the final glazing check we excluded the simulated runway's layer on the external camera and used the seat camera to recover markings. See [MAX 9](../Pics/Camera-Max9.png) and [Concorde at five degrees](../Pics/Camera-Concorde.png). The Concorde centre post and wiper still limit the view.

All three Dreamliners passed 180 stand projections, 99 lighting checks and 288 keyboard rays each. The HUD projection check sampled 126 views per model. The 787-9 mesh had 1,739,051 vertices with the interior built. Real frame times, mod interoperability and the reported KSP hop still need [in-game verification](flight-acceptance.md).

## 0.1.2-alpha.10 - 777 control stands and reversers

The plugin built against the local KSP 1.12.5 assemblies. Unity rendered the [777 guide](777-stand.md) using simulated states. [Game acceptance](flight-acceptance.md), hardware and add-on combinations remain pending.

- Both 777 variants passed 303 of 303 projected switch selections at three aspect ratios. In each variant 80 of 98 additional changing-position picks were clear in the regular seats. The near grip can hide controls across the pedestal. Both pedestal views together covered all 98 plus 28 guard and switch checks. The camera host checked 12 projected controls per seat and the return to the original eye and aim.
- Both sleeves, all 24 blocker hinges per aircraft and the remaining liner overlap passed the sampled poses. Editor inspections found an incomplete duct and disconnected supports. The corrected exhaust has a continuous bypass barrel, outlet vanes and a recessed core. The static and travelling skins overlap at full stroke.
- The 777-200ER reached 1,687,416 vertices. The 777-300ER reached 1,640,460. These mesh counts include the interior. In-game GPU cost and frame rate are unknown.
- Managed tests cover guard order, alternate trim authority, automatic and manual UP restoration, full throttle during reverse, wait for idle and recovery. Pilot demand controls automatic spoiler stow. Forward grip position remains interlocked. The four .NET suites, editor part checks, clean and upgrade installations, repeat packing and malformed archive tests passed.
- Unity projected 2,723 cockpit targets on 32 aircraft, exercised 624 steering and throttle rays, 994 key strokes, 221 light strips, 51 encoders and eight camera lifecycles. Real KSP input, saving, aerodynamic performance and mod interactions remain unverified.

## 0.1.2-alpha.9 - Widebody control panels

See the [illustrated controls](widebody-controls.md) and [outstanding flight tests](flight-acceptance.md). Unity preview results use simulated input and instrument values. KSP was not launched.

| Type | Spring-return buttons | Moving lenses | Encoders | Key mesh groups |
|---|---:|---:|---:|---:|
| A380-841 | 303 | 89 | 15 | 4 |
| A330-300 | 215 | 54 | 12 | 2 |
| 777-200ER | 243 | 39 | 12 | 2 |
| 777-300ER | 243 | 39 | 12 | 2 |

- The editor checked each stroke, hold, partial return and final position against mesh or transform samples. It checked each dial in both directions, 72 moving disconnect picks, the seven A380 light toggle directions, 80 extended keyboard selections and both A330 reverse latches.
- The largest moving key group contained 22,576 vertices. A press changes one group and its light strip when fitted. Outside the active view the controller finishes any pending release. The A380 geometry check rose from 3,108,403 to 3,131,854 vertices. These counts do not establish in-game frame times or GPU memory use.
- The 32 aircraft exposed 2,715 in-range targets for projection at three viewport settings and passed 624 steering and thrust grip ray checks. Eight aircraft passed the simulated camera lifecycle. Both seats on each of the four widebodies contributed a total of 116 additional guidance and lighting target checks.
- Independent review identified four issues. The A380 toggles now point towards OFF when off. The 777 A/T DISC action releases thrust only. Fuel interlocks and walking no longer discard the last commanded power on a normal handoff. Managed tests checked the walking lock, switching craft, losing authority, throttle hardware, outside locks, invalid data and re-engagement. Live hardware, map camera behaviour and real third-party add-ons remain unverified.

## 0.1.2-alpha.8 - 737 control wheels and pedestal

See the [control wheel guide](737-wheel.md) and [pending flight tests](flight-acceptance.md). The results below use Unity 2019.4 and the KSP 1.12.5 assemblies. They do not cover a live KSP flight, physical controller, actual map view or live add-on installation.

- Across the ten 737 variants, all 1,080 moving-control selections passed. Each aircraft received 108 rays over nine poses. The centre flap, brake and gear controls were tested from both seats. Wheel trim and disconnect were tested from their own seats. The trim caps deflected by more than 20 degrees and the disconnect moved more than 4 mm.
- Across 32 types, Unity verified 2,709 eligible centres at three screen ratios and 624 steering and power grip rays. MAX 8 and 9 each exposed 74 controls. The suite repeated the MAX mode panel and Concorde checks. Six aircraft passed camera and input-release checks.
- Managed tests checked opposite drag directions, gate hysteresis, seat and focus cancellation, arming on the ground, delayed idle after touchdown, reverse wheel motion, go-around cancellation, 900ER flaps-up limiting, slide interlocks and invalid speed samples. Flight dynamics, guidance, provider, editor and repeat packaging checks passed.

## 0.1.2-alpha.7 - 737 MAX flight controls

See the [illustrated guide](max-controls.md) and [flight acceptance sheet](flight-acceptance.md). The plugin built against KSP 1.12.5. The simulator, controller hardware, live add-ons and GPU frame times have not been verified.

- Unity 2019.4 checked 2,688 eligible centres across 32 aircraft at three screen ratios and 624 moving grip rays. The new MAX 8 and MAX 9 decks had 72 eligible targets each. For each deck, 33 MCP and EFIS controls moved, 24 lamp vertices followed their buttons and both A/T buttons were picked at idle, midpoint and full thrust.
- Six aircraft passed the camera, resize, focus and cabin movement tests. Both MAX 9 pilot eye points reached all 17 MCP targets from the lower-bar shortcut.
- The managed tests covered crosswind, IAS and Mach conversion, preselection, rate steps and limiting, altitude capture, manual power with automatic guidance, and re-engagement. Pointer tests included a short click, held dial repeat, a long frame, release and cancellation after focus or target changes. The physics trials use a reduced-order aircraft model.
- The provider and editor tests passed. The ZIP contains 68 files under GameData/ReVehicles. New installation, upgrade, repeat packaging and malformed archive checks passed.

## 0.1.2-alpha.6 - Concorde cockpit and power controls

See the [illustrated guide](concorde-controls.md) and [pending flight checks](flight-acceptance.md). These are offline tests against the KSP 1.12.5 assemblies and Unity 2019.4.

- The Unity geometry sweep verified 2,630 exposed control centres across 32 types at three viewport settings. Both pilot seats received travel tests across 108 steering targets and 72 thrust handles, with 624 moving-grip rays. The six camera tests covered the forward, throttle and steering views plus input release and cabin navigation.
- Concorde exposed 117 selectable controls. The test scene exercised 16 HP valve and reheat masks and 132 actuator selections, including both outboard thrust release buttons, four reverse triggers and the three trim axes. Four AFCS channel keys, eleven mode strokes and four rotary selectors passed the movement checks. The wheel handle was selectable in up, neutral and down positions.
- The test scene built twenty engine pointers and sixteen shared-mesh counters. The near model had 1,268,146 vertices in the geometry probe. Frame time requires measurement in the game. The exterior test exercised 20 switch, motion and supply states with a simulated cloud receiver. It checked the active beam transform against the submitted direction.
- Release compilation, input, dynamics, guidance, provider, editor and package tests passed. Additional cases checked automatic throttle handoff, nonfinite samples, same-channel re-engagement, single-valve startup logic, signed wheel contact speed and reverse yaw. No KSP flight, live ReAtmo cloud rendering or GPU timing is claimed.

## 0.1.2-alpha.5 - Cockpit steering and power

Read the [flight controls guide](flight-controls.md) and [acceptance matrix](flight-acceptance.md). The KSP 1.12.5 flight run remains pending.

- A Release build against the local managed assemblies passed. InputTests exercised the compiled hand controller with simulated stock input, active-vessel and camera services. Cases include held steering, release, two-axis isolation, retained throttle, station selection, automatic thrust ten interruptions, pause cancellation and hardware and stock throttle priority. GuidanceTests also verified manual takeover with opposing pilot inputs. ModelTests covered both throttle drag directions, three display heights, mechanical stops, invalid samples and MAX two-engine, single-engine and shutdown conditions.
- The Unity fleet sweep checked 2,609 eligible control centres on 32 aircraft at three viewport settings. Both pilot seats also received travel tests using 108 steering targets and 72 thrust handles. The tests cast 624 moving-grip rays. Each pilot had to retain access to a steering grip at full forward, neutral and full aft and to at least one linked thrust handle at idle, half and full power. Each MAX received 20 additional fuel, brake and reverser picks plus a trim linkage check.
- Six representative cabins passed a separate camera exercise with the production camera source, rendered pixels and simulated game services. The harness selected power, steering and forward views from both seats. Other checks cover focus, resize, zoom, walking, passenger seating, overlays and release.
- Guidance, atmospheric bridge, editor model and package checks passed. Simulated input and simulated provider tests cannot establish flight handling, real frame rates, real audio mix or interoperability in a live mod stack.

## 0.1.2-alpha.4 - Pilot input and Concorde powerplant

The [flight acceptance checklist](flight-acceptance.md) tracks the required live test. The current host permits Unity previews only. The camera, input and rendering results below do not establish compatibility in a running KSP session.

- Unity 2019.4.18f1 on the Microsoft Basic Render Driver selected 2,417 of 2,417 exposed, in-range control centres on 32 aircraft at each of 1920×1080, 1280×960 and 3440×1440. A centre may be selected from either pilot seat or Concorde's engineer seat. Each case tests one viewing orientation at a time. These figures exclude unavailable controls and hidden pages. The same station and projection functions drive the in-game view and markers.
- The first nearest-box pass misselected 11 of 96 points on the 787-9 and 5 of 32 on the MAX 9. Screen-space distance now breaks ties only on nearby intersected volumes. A separate depth bound rejects clicks beyond a blocking surface. The final checks fail on a missed eligible control.
- The A330 replaces the obscured pedestal REV key with paired reverse levers. Each grip follows its own hinge and operates the shared reverse circuit. The studio verified both grips at idle, latch lift, reverse and return. Placement references include the [throttle assembly photograph](https://www.aviation-gadgets.com/photo/airbus-a330-thrust-levers/) and the [A330 training manual](https://cockpitseeker.com/wp-content/uploads/goodies/ac/A330/330FCOM1.pdf#page=1031). Grip dimensions, travel and timing are visual estimates.
- Run `tools/Preview.ps1 -CabinChecks` with `RV_PREVIEW_OUTPUT` set to a local folder. Six airframes passed a Unity test using the production CabinView source in an isolated namespace. It uses real cameras and render targets with simulated keyboard, mouse, vessel, locks and external UI. Native crew, stock camera order and the IMGUI toolbar are outside this test. Checks include nonblank output, focus, drag, zoom, seat changes, standing, axis lock release, ultrawide sizing, overlay handoff and vessel cleanup.
- `tests/InputTests.csproj` compiles the same camera key component and staging override against a simulated host. It checks initial idle state, rebinding, focus, modifier, pause, command ownership, map eligibility through the ownership guard, denied camera entry, foreign locks, cleanup, start guards and repeated activation. The same test switches English and Simplified Chinese on simulated event, action and field lists and checks dynamic aircraft state.
- `tests/ModelTests.csproj` covers all 16 engine command combinations, click cancellation on drag or target/view change, and the nozzle travel schedule.
- `tests/EditorModels.py` checks all 32 staging icons and editor/flight toggle declarations alongside catalogue geometry and attachment nodes.
- For cockpit projection tests set `RV_DECK_STUDY=1` and run `tools/Preview.ps1 -GeometryFleet`. The test cameras aim obliquely at exposed controls in reach of a pilot station. A centre hit is a geometric test. It does not dispatch real KSP mouse events, test every display page or verify that every decorative switch is operational.

Run `tools/Preview.ps1 -StudyConcorde` under Unity 2019.4.18f1. Set `RV_CATALOGUE_MODEL=Concorde` to export the matching editor mesh after the checks. The uniform axis convention puts +Z toward the nose.

The tests check four primary nozzle assemblies, eight secondary buckets, two engine colliders, neutral wing clearance and reverse closure. They also exercise load-dependent wing response, the nose and visor, reheat, cockpit controls, cabin passage, bins, evacuation and breakup. The [powerplant guide](concorde-powerplant.md) describes references and limits. Verify emitter positions by ear, installed icon, payload placement, reverser use, engine contact, frame times and third-party mod interactions in live KSP.

## 0.1.2-alpha.3 - Editor hotfix and Boeing 777 flight decks

The Unity 2019 catalogue export records the [parked bounds](editor-dimensions.csv) of all 32 aircraft in metres. Span, length and height include small visible fittings. The proxy columns describe the raw distant shells before alignment. The exporter maps aircraft coordinates to part coordinates as (x, z minus the centre station, -y). One Unity unit represents one metre. Each catalogue mesh uses one renderer, one material and a launch-time placeholder collider. The controller switches to the detailed model and compound hull at startup.

Run `python tests/EditorModels.py` to check the binary models, palette references, attachment flags, forward and aft node offsets and agreement with the measured geometry. To regenerate, set RV_EXPORT_EDITOR_MODELS=1 and RV_PREVIEW_OUTPUT to a temporary folder, then run tools/Preview.ps1 -GeometryFleet. Copy the generated .mu files and RVPalette.png to GameData/ReVehicles/Models and measurements.csv to docs/editor-dimensions.csv.

Open checks in KSP 1.12.5 include picking the icon in an empty SPH, root placement, opening the loading view, snapping a payload to each pad, restoring the aircraft, saving, reloading and launching with a shifted centre of mass. Check VAB rotation and surface placement too. The nodes are gameplay mounting points. The loading view temporarily hides the aircraft and its collision boxes. No moving freight doors or payload shielding are implied. Keep loads within the fuselage, as overlap is allowed. The gate adapter still requires a single part. Verify clearance, FAR and ReAtmo in a separate test save.


The 777-300ER and 777-200ER were built and rendered separately in Unity 2019.4.18. The studio supplies telemetry and uses the runtime meshes and display code. No local KSP session was started.

| Check | 777-300ER | 777-200ER |
| --- | ---: | ---: |
| Cockpit entries reachable by test rays | 291 | 291 |
| Upper display sight lines from the two pilot seats | 18 | 18 |
| Passenger screens | 212 | 276 |
| Opening bins | 118 | 112 |
| Exit slides | 10 | 8 |

- Tested flight ID entry, isolated scratchpads, an MCP transfer and a VHF entry. Checked the strobe lever between detents. Examined normal power and an isolated right bus. The hit test compares input boxes. The separate sight line test checks opaque triangles at selected points on the PFD, navigation and engine displays.
- Model tests cover the battery, external supply, partial APU startup, loss of fuel, generator transfer, open bus ties, local station availability, feed pump redundancy, crossfeed, anti-ice load, cabin pressure and the lamp test timer.
- The aircraft studies check cabin bounds, wing and gear poses, cabin access, cockpit door travel and slides. The geometry sweep covers 32 aircraft. The 787 shares display and flight director logic with the 777 and was checked separately for HUD regression.
- This is an offline preview. The cockpit textures refresh at 5 Hz during normal use, with immediate redraw requests for control changes. Frame rate, load time, in-game click behaviour and live add-on interoperability still need KSP flight testing.

## 0.1.2-alpha.2 - A330-300 cockpit

Unity 2019.4.18 built the production meshes and displays using injected flight data. The A330 study exercised the following paths.

- Rays from two seated and two central positions found **261** distinct cockpit control entries. This checks the nearest input box, with no guarantee of visibility through intervening mesh triangles. The study also checked the strobe lever travel and relatching of master alerts.
- Input tests covered shared INIT data, independent scratchpads and navigation scale, line-select shortcuts, FCU entry with the autopilot off and on, and a 120.900 MHz radio transfer.
- Cabin checks covered 282 passenger displays, 132 bins, the eight exits and their slides, interior bounds, the closed cockpit door, the latch and the walking passage over 80 hinge samples. The distant mesh has 6,394 vertices.
- Model tests covered redundant pumps, side isolation, crossfeed, fire guard timeout, hydraulic loss, APU start, external power, loss of fuel, cabin pressure, the test timer and restoration of saved switches. The 32 A330 guidance trials use a reduced-order airframe. Interface tests simulate optional providers.
- The A380 study was repeated after sharing the flight entry logic. The fleet geometry pass checked finite geometry on 32 aircraft.

The controls, views, instrument timings and aircraft resource draw still require in-game evaluation. Live KSP, ReAtmo and FAR were not run. No in-game performance figure is claimed.

## 0.1.2-alpha.1 - Fleet finishes and 787 flight deck

The 787 studies exercise the production cockpit meshes and the actual head-up display drawing code in Unity 2019.4.18. The test script supplies a flight state. KSP was not launched.

| Aircraft | Cockpit hit targets | Passenger displays | Opening bins | Window dimmers | Exit slides |
| --- | ---: | ---: | ---: | ---: | ---: |
| 787-8 | 96 | 243 | 108 | 120 | 8 |
| 787-9 | 96 | 257 | 122 | 140 | 8 |
| 787-10 | 96 | 318 | 144 | 164 | 8 |

- For each 787, rays from the two seated positions and a central standing position found each target at least once. The test compares control hitboxes. Exact mouse feel and visibility against intervening objects still need play testing.
- The flight path vector test uses a nonzero lateral and vertical velocity. Additional checks exercise lateral saturation, declutter, the two pilot eye boxes, suppression away from the glass and inhibition between detents. The sweep samples the glass rim at 114 steps against the projection housing clearance envelope. This is a local geometric check.
- The Unity fleet sweep tested finite geometry on 32 airframes. On nine Boeing twinjets each handwheel was checked for independent roll about its moving hub, with the pedals fixed to the deck.
- The 757 and 767 studies intersected mesh triangles from both seats toward the upper edges of the primary and engine displays and the outboard airspeed gauges. The 787 studies also checked both windshield screws and the centre pair on the display strip from each seat. These are finite samples of opaque surfaces.
- The HUD study checked tangent continuity and compared the lower optical outline to 12 estimated positions on a single photograph. It checked projected stroke vertices against the contour from nine eye offsets, including the nominal position. The fit measures the apparent shape and cannot establish real manufacturing tolerances.
- The A330 study checked 282 seats and displays, 132 stowage bins, eight slides, the closed cockpit door and the walking passage. The [gallery](flight-decks.md) uses the same generated cockpit assets as the plugin.
- Release builds target .NET Framework 4.7.2 and the installed KSP assemblies. Model, guidance and link tests exercise flap, spoiler, wing, ground and guidance behaviour. The link test covers ReAtmo replacement and FAR precedence using test interfaces.

The new flight director is a simulation aid. The control law holds ground speed, true heading and geometric altitude. The pressure knob changes the indication. Terrain clearance, pressure offset, warnings and visual approach markings have game-specific approximations. Remaining work includes KSP interaction and performance, full systems integration, further panel and interior detailing and comparison against specific aircraft configurations. See the [HUD guide](787-hud.md).

## 0.1.1-alpha.2 - A380 systems and interiors

The Unity 2019.4.18 editor study exercised the original BA 38A layout and the production mesh and display builders. Screenshots in Pics use the same meshes and materials as the plugin. The scene supplies example flight and electrical states.

| Check | Observation |
| --- | --- |
| Flight deck | 269 selectable controls with the keyboards stowed and 351 with both extended. The test compares switch bounds along a ray from one of three cockpit viewpoints. Physical hand reach and occlusion by decorative mesh remain untested. |
| Passenger controls | 469 passenger display rays, 14 independent reading lamps, 358 tables checked stowed, extended and relatched, 230 moving lockers and 16 open and closed exit targets. |
| Boarding | All 16 individual door bits open and close through the shared command function. The Unity rig deployed all 16 slides. The flight deck door was closed at startup and passed its opening and relatching checks. |
| Movement | 469 aisle departure points, the landing between the two aisles, the flight deck steps and two staircases walked in both directions in the numerical harness. |
| Flight and systems | 32 A380 guidance cases. Additional checks cover manual thrust handover, electrical sources, auxiliary air, pack and pump availability, crossfeed, guarded engine isolation, entry validation, navigation controls and warning suppression on mute, pause and ownership changes. |
| Review | Corrected A330 speed tape selection, alert priority during lamp tests and checklists, silent A380 caution paths, the APU bleed indication with generator off, stopped engine labels and automatic thrust re-engagement. |
| Geometry | The Unity fleet check constructed the exterior and cabin for all 32 types. It found no non-finite vertices or normals after the fixes to fractional powers at curve endpoints. Run `tools/Preview.ps1 -GeometryFleet` to repeat. |
| Visibility | The A380 editor study counted 2,306,852 interior vertices with the entire cabin active. It counted 241,938 with the flight deck isolated, 1,324,488 on the main deck, 1,131,484 on the upper deck and 2,089,299 near the forward stair. These are active mesh counts before frustum culling. |
| Installation | The reproducible archive contains 32 part configurations, one plugin and the license under a single GameData/ReVehicles directory. Clean installation, upgrade extraction and malformed package rejection passed. |

The tests do not exercise KSP 1.12.5 on this machine. A live install still needs to check loaded crew and replacements, switches under the game camera, terrain and wheel interaction, save and load, FAR and ReAtmo together, sound placement, cockpit legibility, CPU time and GPU frame time. The simulation has estimated warning sounds and incomplete flight management and overhead functions.

## 0.1.1-alpha.1 - Airbus A380-841

- Unity measured approximately 72.8 m length, 79.9 m span and 24.2 m height. The rig check counted four engines, 22 tires, six ailerons, 16 spoilers and 16 exit doors.
- ModelTests exercised the dry and ramp oleo loads, low-speed body-gear steering, inboard reverse, flap and speed limits, and static and loaded wing bend. Walkthrough checks covered all 469 seat departures and both stair runs across 32 airframes and 6,345 passenger positions.
- Unity counted 257 main-deck seats, 212 upper-deck seats, 122 bins and 16 slide deployments. It also measured 786,164 close exterior vertices, 9,854 distant vertices and approximately 1.49 million interior vertices generated on demand.
- LinkTests checked optional FAR and ReAtmo behavior. The Unity harness submitted and culled lamp samples through the current ReAtmo receiver for all 32 typed aircraft.
- The 34-file package passed reproducibility, clean and upgrade extraction and ten malformed-archive checks.

KSP 1.12.5 was not launched. In-game flight and gear contact, populated native crew, custom terrain, mod combinations, positional mix and frame time still need a permitted test. The A380’s systems are reduced-order estimates. Full FMS and OIS, individual overhead system functions and further cockpit and cabin refitting remain open. See the [A380-841 aircraft guide](A380-841.md).

## 0.1.0-alpha.2 - Impact fragmentation, smoke and fire

- The Unity Concorde fixture checks that a severe strike produces more collidable fragments than a weak strike at the same point. The severe test produced 28 bodies, including more than four detached skin patches. It checked retained render geometry, aggregate mass, linear momentum, gravity, forward motion and runway contact.
- The skin check applies a secondary strike to a detached sheet. The mesh bends, springs toward rest and retains a local dent.
- The fueled ground-impact fixture emitted dust, grit, embers and two independently positioned flame and smoke pairs. Removing the fuel or oxygen kept the two terrain effects and suppressed the sustained fire. The fixture capped the seven emitters at 570 particles in total.
- Reviewed the local ReAtmo blast receiver. It pairs the unmodified stock explosion and part-death events. With volumetric explosions enabled, ReAtmo can supply the initial fireball while the wreckage provides the localized dust and sustained sources. There is no direct dependency or second blast submission.
- The [NTSB American 383 investigation](https://www.ntsb.gov/investigations/AccidentReports/Reports/AAR1801.pdf#page=32) describes localized tearing and fuel-fed fire after structural damage. It informed the effect separation. Fragment masses, tearing thresholds and ignition strength use gameplay estimates.

The preview uses approximate rigid debris hulls and short-lived particle effects. Unity covered rendering and a fixed-step runway fixture. KSP 1.12.5 flight, live crash dispatch, floating-origin shifts and in-game frame time still need a permitted test.

## 0.1.0-alpha.1 - Concorde, spatial audio and crash physics

- Unity measured 62.1048 m length, 25.5858 m span and 11.4013 m height. At the ground-load pose the delta wing tips flex downward. The fixed-load test drove 1,510 kN through the wing model and measured more than 0.515 m of symmetric rise relative to that pose. Checks verified all 12 elevons, two rudders, eight intake ramps and eight TRA28 buckets.
- The editor checked all 100 table pick targets, 46 overhead bins, six aircraft door controls, six deployed slides and the latched flight deck door. Its flight deck tests exercised live instrument values, 29 engineer controls, 19 AFCS controls and independent lighting. ModelTests covered 5,876 passenger positions, the electrical and hydraulic routing, pressure, AP/AT selection, audio waveforms and collision severity. GuidanceTests checked 16 Concorde cases and 820 earlier cases, including a dry thrust margin at Mach 2.
- LinkTests exercised the ReAtmo and FAR contracts. The Unity harness submitted and culled exterior lamp samples through the current ReAtmo receiver for all 31 types.
- The Unity breakup fixture separated the assembled airframe into collidable nose, hull, tail and wing fragments. It measured the mass and linear-momentum budget, advanced the debris under gravity and verified runway contact without fragments tunnelling through the surface in that fixture.
- The close exterior has 301,035 vertices and the distant airframe 8,750. The 804,035-vertex interior builds on demand. The 33-file archive passed reproducibility, clean and upgrade installation, and ten malformed archive checks.

KSP 1.12.5 was not launched. Live flight, listener balance, crash events, world-origin shifts, mod combinations, save and reload, native crew rendering and frame timing still need a permitted installation. The control and damage models use reduced-order estimates. Full Concorde breaker and failure logic, radio navigation, authentic warning recordings and some cabin and paint details remain open. See the [Concorde aircraft guide](Concorde.md).

## 0.0.30-alpha.1 - Airbus A330-300

- Unity measured 63.6489 m assembled length, 60.3000 m span and 16.8313 m height. Checks covered body containment, the default-closed cockpit door, PW4168A reverser alignment and 0.625 m sleeve travel.
- All 282 seat departures and screens, both aisles, four crossings, 132 overhead compartments and eight slides passed the offline checks. ModelTests covered 5,776 passenger positions across 30 airframes. GuidanceTests completed 820 reduced-order cases, including 32 for the A330.
- LinkTests exercised the optional FAR and ReAtmo contracts. The Unity receiver harness submitted and culled exterior-light samples using the current ReAtmo source for all 30 types.
- The close exterior has 474,089 vertices, the assembled cabin has about 1.07 million, and the distant mesh has 6,394. The 32-file ZIP passed reproducibility, clean and upgrade extraction and ten malformed-archive checks.

KSP 1.12.5 was not launched. Flight, save and reload, frame timing, live provider combinations and native or replacement Kerbal rendering still need an in-game run. Flight coefficients, aileron transitions and trim transfer timing are reduced-order estimates. See the [A330-300 guide](A330-300.md).

## 0.0.29-alpha.1 - Boeing 787-10

- Unity measured 68.3000 m length, 60.1200 m span and 17.0213 m height. The checks covered the 28.88 m wheelbase, the main truck axle spacing, fan count, collisions, high-lift inventory and stowed wheel clearance. Each side showed the expected rise and longitudinal offset at the 22.4-degree semi-levered truck tilt.
- ModelTests exercised 64 semi-levered gear lock cases, tilt and release at four time steps, two aisles, four crossings and all 318 stand points. They verified 5,494 passenger places across 29 variants. The editor checked the seat screens, 144 bins, 164 saved-tint window controls, eight slides and the closed flight deck door on the stretch. Both earlier 787 variants passed the assembly and walkthrough regression checks.
- GuidanceTests exercised 32 787-10 reduced-order cases and 756 earlier cases. LinkTests exercised both FAR and ReAtmo contracts. The Unity ReAtmo receiver harness covered all 29 variants.
- The Unity meshes contain 453,954 exterior vertices, 1,245,537 interior vertices after the full cabin exercises and 6,270 distant vertices. The walkthrough geometry builds on demand, with separate culling for passenger blocks and display surfaces. The 31 install files passed reproducibility, clean and upgrade extraction and ten malformed archives.

KSP 1.12.5 was not launched. Live runway loads and liftoff, flight with the populated cabin, save and reload, frame time and combined-provider behavior remain to be checked in a permitted installation. The semi-levered gear models the contact positions and actuator travel with estimated thresholds and without a hydraulic network. See the [787-10 guide](787-10.md).

## 0.0.28-alpha.1 - Boeing 787-8

- Unity measured 56.7200 m length, 60.1200 m span and 16.9213 m height on the gear. The check verified both fan models, the 22.78 m wheelbase, 1.4605 m main truck axle spacing, the high-lift surfaces and 81 actuator positions.
- Both 787 variants passed tire-to-door and tire-to-roof clearance checks at full retraction. The short cabin passed both aisles, four crossings and all 243 seat departures. The editor exercised all passenger displays, 108 bins, 120 window controls, the closed flight deck door and eight slides.
- ModelTests covered 28 variants and 5,176 passenger places. GuidanceTests covered 32 787-8 cases and 724 prior reduced-order cases. The ReAtmo receiver harness exercised light intake and culling for all 28 variants. The 30-file ZIP passed reproducibility, clean and upgrade extraction and ten invalid archives.
- Unity counted 406,476 exterior vertices, 5,918 distant vertices and 985,381 in the fully exercised interior. Geometry generation is deferred until the walkthrough or an open cabin is visible.

KSP was not launched. Flight, frame time, live mod combinations, save and reload, and populated native or replacement crew still need a permitted 1.12.5 test. The aerodynamic model, the stowed bogie angle, ground contact and some internal furnishing stations use estimates. See the [787-8 guide](787-8.md).

## 0.0.27-alpha.1 - Boeing 787-9

- Unity 2019.4 measured 62.8100 m length, 60.1200 m span and 17.0213 m height. Checks covered the 25.83 m wheelbase, both GEnx intake rotors, collisions, gear travel, ten flap detents, slat travel and wing bend.
- Walkthrough checks covered both aisles, four crossings, 257 seat departures and the normally closed flight deck door. The editor exercised both folding HUDs, every seat screen, all 122 bin handles and 140 independent window controls. Eight slide assemblies were checked against the ground and serviced.
- ModelTests covered 27 types and 4,933 passenger positions. GuidanceTests completed 32 787-9 trials and 692 earlier reduced-order trials. LinkTests checked ReAtmo and FAR provider contracts. The Unity harness also submitted and culled light samples through ReAtmo's current receiver for all 27 types.
- Distant geometry contains 6,078 vertices. Unity counted 419,652 exterior vertices. Cabin geometry is generated on demand, with independent culling for seating, screens and window tint panes. Game frame timing still needs measurement.
- The 29-file ZIP passed reproducibility, clean installation, upgrade and ten invalid-archive checks.

KSP 1.12.5 was not launched. Save and reload in the game, loaded aircraft handling, populated native and replacement crew, and simultaneous ReAtmo, FAR, ReCam and ReCivil operation still need a permitted installation. The aerodynamic curves and flap actuation, optical HUD behavior and some equipment stations are engineering approximations. See the [787-9 aircraft guide](787-9.md).

## 0.0.26-alpha.1 - Boeing 777-200ER

- Unity 2019.4 measured 63.7300 m in length, 60.9300 m in span and 18.4210 m in height. The check covered the 25.88 m wheelbase, fourteen tires, two PW4090 fan models, fourteen slats, fourteen spoilers, eight door leaves and 81 actuator positions.
- The cabin tests exercised both aisles, four door crossings and 276 seat departures. The editor checked every seat screen, 112 opening overhead bins, the flight deck door and eight deployable slides. The fleet now has 4,676 passenger positions.
- GuidanceTests completed 32 777-200ER trials and 660 earlier cases with the reduced-order flight model. LinkTests exercised ReAtmo and FAR contracts with test providers. Unity exercised light sample submission and culling through the actual ReAtmo receiver source for all 26 aircraft.
- Unity counted about 465,000 exterior vertices, 1,006,000 cabin vertices with lockers exercised and 6,186 distant-airframe vertices. The secondary cabin model is created on first use. Seat sections and screens are culled in the flight deck view. The install archive passed reproducibility, clean and upgrade extraction, and ten invalid-layout checks.

KSP 1.12.5 loading, taxi, flight, save and reload, populated crew, simultaneous mod operation and frame timing need a permitted game test. See the [777-200ER aircraft guide](777-200ER.md).

## 0.0.25-alpha.1 - Boeing 777-300ER

- The Unity 2019.4 assembly measured 73.8600 m in length, 64.8000 m in span and 18.5410 m in height. It checked the 31.22 m wheelbase, fourteen tires, two 22-blade fans, fourteen slats, fourteen spoilers and 81 actuator positions.
- The walkthrough checks covered 212 seat departure points, two aisles, five crossings and the latched flight deck door. The editor verified seat screen selection from every passenger seat, privacy-panel travel and latching, 118 bins and ten slides. Each door 3 slide clears the trailing edge on its own side.
- ModelTests covered 25 airframes and 4,400 passenger positions. GuidanceTests completed 32 trials for the 777-300ER and 628 earlier cases in the reduced-order plant. LinkTests exercised ReAtmo and FAR test providers. The Unity ReAtmo receiver test exercised light intake and culling for all 25 variants.
- Unity counted about 500,000 exterior vertices, 919,000 interior vertices in the fully exercised cabin and 6,426 in the distant model. The walkthrough geometry is built on demand, and the flight deck view culls passenger seats, screens and privacy panels. These are mesh inventory figures. Frame time still needs an in-game measurement.
- The ZIP passed reproducibility, clean install, upgrade and ten malformed-archive checks. Its 27 files are all under GameData/ReVehicles.

Engine handling, save and reload, populated native and replacement crew, combined FAR and ReAtmo operation, and frame timing need verification in a permitted KSP 1.12.5 install. See the [777-300ER aircraft guide](777-300ER.md).

## 0.0.24-alpha.1 - Boeing 767-200ER

- Unity 2019.4 measured 48.5100 m fuselage length, 47.5700 m span and 15.8516 m height. The editor verified the 19.69 m wheelbase, original wingtips, CF6-80C2B4F fit and 81 actuator positions.
- The 174-seat cabin passed its two aisle routes, cross-cabin paths and seat departures. The editor confirmed all 174 passenger screens, 70 opening bins, six exterior exits, the flight deck hinge and six independently serviced slides.
- ModelTests covered 24 airframes and 4,188 passenger positions with distinct labels within each cabin. GuidanceTests completed 32 767-200ER trials and 596 earlier trials in the reduced-order plant. LinkTests exercised the ReAtmo and FAR adapter contracts with test providers. The ReAtmo receiver harness accepted, sorted and culled light samples for all 24 variants.
- The preview counted about 365,000 vertices outside, about 652,000 in the fully exercised cabin and 4,490 in the distant model. The walkthrough remains loaded on demand.

KSP was not launched. Physical handling, live aircraft and lighting integration, native and replaced crew in a populated vessel, save and reload, and frame timing still need a permitted 1.12.5 installation. The cabin service fixtures and motion schedules include estimated dimensions.

See the [767-200ER aircraft guide](767-200ER.md).

## 0.0.23-alpha.1 - Boeing 767-300ER

- The Unity 2019.4 assembly measured 54.9400 m long, 50.8809 m across the installed winglets and 15.8516 m tall on its gear. It checked the 22.76 m wheelbase, two 38-blade fans, twelve slats, twelve spoilers, collision hulls and 61 actuator positions.
- The walkthrough suite checked both aisles, five crossings, flight deck door clearance and 216 seat departure points. The Unity scene exercised 216 screen touches, 84 overhead bins, eight individual exits, independent inboard spoiler overrides and six slide meshes, including the two shared off-wing units.
- ModelTests checked the 23 airframes and 4,014 seat labels, plus the 767's ground load, calibrated limits and speedbrake schedule. GuidanceTests ran 32 767-300ER cases and 564 earlier reduced-order guidance cases. LinkTests exercised ReAtmo and FAR interfaces with test providers. The Unity cloud receiver accepted, prioritized and culled aircraft light samples for all 23 variants.
- Asset inventory in Unity was approximately 399,400 exterior vertices, 782,000 cabin vertices with lockers stocked for testing, and 4,810 for the distant airframe. Cabin construction is deferred and its renderers are disabled when the sealed aircraft is viewed from outside. Baggage is generated on first opening. The counts describe mesh inventory and do not measure game frame time.

KSP was not launched locally. Vessel placement, rolling and flight on the actual KSP rigidbody, save and reload, native and replacement crew, daylight and night cloud scattering, and combined FAR, ReAtmo, ReCam and ReCivil runs still need in-game checks. Door and system geometry includes estimated internal stations and some decorative controls. Airport runway and apron starts use the available ReCivil interface. Numbered gates and jet bridges require provider support.

See the [767-300ER aircraft guide](767-300ER.md).

## 0.0.22-alpha.1 - Boeing 757-300

### Offline verification

- Unity 2019.4.18f1 measured 54.430 m length, 41.017 m span and 13.561 m height. The model has separate forward and aft extensions, a measured 22.35 m wheelbase and two PW2043s. The deployed skid clears the nominal runway by approximately 2.79 m and moves upward during retraction. The shape and contact response still require aircraft handling tests.
- Checked 234 seat positions and displays, 56 bin targets, twelve exit leaves and ten slide meshes. Each side's overwing exits share a slide. Restoration from the second hatch produced the correct side's assembly. The test checked ground contact and clearance from the adjacent aft door slide run-out.
- The cabin-door and walking checks covered both faces, occupancy stops, relatching and 234 stand positions. The complete fleet has 3,798 passenger positions. The 757 variants use the specified 31-inch nose tires, 40-inch main tires and 45-inch truck axle spacing.
- GuidanceTests passed 32 757-300 runs and 532 prior trials in the reduced-order plant. LinkTests covered ReAtmo and FAR contracts with test providers. The Unity receiver test exercised sample intake and culling across all 22 aircraft.
- The near exterior has 388,939 vertices in 165 meshes. The interior contains 753,608 vertices. The distant geometry uses 3,658 vertices. The trim around the cockpit follows the nose profile with interior geometry visible. Frame times are pending.
- Package tests passed with 24 entries under a single GameData/ReVehicles directory. The checks cover clean and upgrade extraction, reproducibility and invalid layouts.

### In-game validation pending

KSP was not launched locally. Real-time tests still need to cover ground handling, tail clearance, takeoff and landing, control handoff, save/reload, native or replacement occupants, and simultaneous FAR, ReAtmo, ReCam and airport integration. The receiver harness confirms light submission without measuring the appearance or brightness of rendered clouds. Numbered gates and jet bridges await airport-provider support.

See the [757-300 aircraft guide](757-300.md).

## 0.0.21-alpha.1 - Boeing 757-200

### Offline verification

- Unity 2019.4.18f1 measured 47.320 m length, 41.017 m wingspan and 13.562 m height against references of 47.32 m, 41.07 m and 13.56 m. The landing gear and high-lift test sampled 61 positions. It also checked slats at detents 1, 20 and 25 and confirmed ten flight spoilers and twelve ground spoilers. The two winglets followed separate vertical loads.
- The interior checks exercised 193 unique seat labels and display positions, 50 locker handles, eight moving exterior leaves and eight slides. They tested the closed inner door, its hinge sweep, both sides of the hit area and stops in an occupied passage. The route checks walked both ways and across the eight exit vestibules. The fleet manifest totals 3,564 passenger positions.
- ModelTests ran nine suspension impact combinations on the 757. GuidanceTests exercised 32 757 runs and 500 earlier runs in the reduced-order flight plant. LinkTests covered FAR ownership, ReAtmo force and wind selection, bad samples, teardown and rebinding with test providers.
- The exterior has 349,613 vertices in 150 meshes. The cabin contains 635,202 vertices. The distant exterior and extended gear use 3,498 vertices and switch with hysteresis. The cabin is built on demand and hidden at distance. Only the selected passenger screen receives a live texture. Installed frame times remain to be measured.
- The ReAtmo receiver test accepted samples for all 21 aircraft. It checked budget selection, floating-origin shifts, the 757 ground interlock, owner changes and switch-off.
- The 23-file install archive passes clean installation, upgrade, duplicate detection, path and extraction checks.

### In-game validation pending

KSP was not launched on this machine. Taxi, approach, landing, save/reload, native and replacement crew under motion, GPU profiling and live mod combinations require testing on a permitted setup. The lighting harness tests receipt and selection of samples, with visual cloud scattering and real-world photometry pending. The ReCivil integration offers supported runway and apron starts. It still needs a provider for numbered stands and bridges.

See the [aircraft guide](757-200.md) for sources and assumptions.

## 0.0.20-alpha.1 - Boeing 747-8 Intercontinental

### Offline verification

- Unity 2019.4 measured the rendered exterior at 76.252 m long, 68.411 m wide and 19.380 m high. Boeing's length and wingspan references are 76.25 m and 68.40 m. The mesh has four GEnx installations, two raked tips and five gear groups.
- The 747-8 cabin check found 364 unique labels and reachable display centres, 126 movable overhead compartments and ten slide mounts. It tested relatching and occupancy of the flight-deck passage. ModelTests checked stand points at the seats, two aisles, five crossings and eight stair round trips. The full manifest contains 3,371 passengers across 20 aircraft.
- The gear and flap sweep sampled 65 positions. Under the prescribed asymmetric response, the tip transforms rose 1.997 m and 2.560 m. This verifies mesh movement. The model's stiffness and actuators require flight testing.
- GuidanceTests passed 32 747-8 runs and 468 runs for the previous aircraft. LinkTests covered mod discovery, FAR priority, wind samples and teardown using test providers. The Unity harness accepted ReAtmo cloud-light samples for all 20 variants using local receiver source.
- The exterior has 304 mesh filters and 816,059 vertices. With the cabin visible, the studio counted 347 mesh filters and 1,954,190 vertices. These counts do not establish frame time.
- PackageTests re-extracted 22 entries under a single GameData/ReVehicles directory. It verified both clean and upgrade installs and rejected nested installs.

### In-game validation pending

KSP was not launched on this machine. Flight handling, wheel contact and hull collisions, save and reload, occupant compatibility, textures under movement, live cloud scattering, performance and combined third-party integrations still require testing on a permitted setup. The 747-8 flap and gear caution schedule is inherited pending model-specific verification. The ReCivil airport picker supports runway and apron options. Selection of a numbered stand and bridge motion remain pending.

See the [aircraft guide](747-8I.md) for references and operational assumptions.

## 0.0.19-alpha.2 - Bins and lighting

### Cabin operation

The offline DoorFleet run exercises 532 movable compartments on the 18 single-aisle aircraft and 114 on the 747. It checks handle selection, simultaneous opening, selection from below and relatching. A sample on each single-aisle aircraft reverses mid-travel. MAX buckets pivot with the luggage. Fixed shelf variants retain their own trim, lamps and latches. The opening angles, bags and hinge stations are model estimates. See [Boeing's comparison of shelf and pivot bins](https://services.boeing.com/insights/737-space-bins-increase-overhead-bin-space-save-airlines-money) and the [Airbus single-aisle cabin reference](https://www.airbus.com/en/newsroom/stories/2021-02-a-step-closer-to-a-brand-new-airspace-cabin-experience).

Each moving mesh holds up to 18 fronts. Only groups with changing positions upload vertex and normal data. Hidden contents are created on first use and reused. Compartments have no separate PartModule, physics body or cargo inventory. A shared pair of mipmapped 192-pixel tiles provides colour and normal detail on selected cushions and soft bags. The separate side strip follows the perimeter length. Actual frame time, texture aliasing under motion and clearances with replacement occupants need flight testing.

### Aircraft lighting

Turnoff lamps now follow the 747 nose strut. Taxi and turnoff lights inhibit off the ground on that model. The MAX taxi pair follows the wing roots. The Airbus nose strut carries the turnoff beams. The simulation distinguishes single Boeing and repeated Airbus wing flashes, one tail flash, opposing position lamps and a separate red pulse at the crown and keel. Lamp fittings, absolute intensity and timings remain approximations. Each pair of 747 wing landing lenses shares one beam. The slide system adds a local emergency lamp when an exit deploys.

The initial 737-800 tail fixture exceeded the length tolerance. The revised mounts sit farther forward, and the same envelope checks ran again. Existing tests also cover cockpit door clearance, slides, landing gear and surface movement. Use the close and distant views in flight to inspect switches and lamp continuity.

### ReAtmo receiver check

The optional editor probe builds the local ReAtmo 1.5.20 CloudLightApi.cs unchanged in a separate Unity project. The tested file SHA-256 was 10c8a7557334906380a7a190ce5f362d658bdbc03150fbddc415bc45afae1948. No ReAtmo code ships in the installation ZIP. Supply only trusted provider source.

```powershell
.\tools\Preview.ps1 -CloudLightSource ..\ReAtmo\Source\ReAtmo\Clouds\CloudLightApi.cs
```

The harness creates a real model and Unity camera, supplies test vessel and weather objects and reads the shader globals after executing the receiver command buffer. It checks all 19 types with six input slots, four and two visible slots, gear transitions, white and red pulses, a translation of several kilometres, out-of-range cloud layers, vessel packing, owner changes and switch-off. It does not load the KSP scene or render ReAtmo's cloud shader. Surface brightness, actual cloud scattering and simultaneous FAR operation remain unverified.

The current ReCivil Position API accepts airport and apron choices. A specific gate still needs surveyed stand geometry, collision checks and a provider that accepts the aircraft callbacks. Do not interpret apron selection as a gate reservation.

## 0.0.19-alpha.1 - Boeing 747-400

Engineering preview. The [aircraft guide](747-400.md) lists parameters, sources and approximations. All images in the 747 gallery are offline Unity renders. The flight displays in the studio use sample telemetry.

- Built the .NET Framework 4.7.2 plugin against local KSP 1.12.5 assemblies. ModelTests checks all 3,007 passenger positions. The 747 checks cover 299 stand points, two longitudinal aisles, five crossings and eight stair round trips. The other 18 aircraft retain 1,152 open-door traversals, 36 closed stops, 36 pinch stops, 18 reversals and 2,708 seat departures. JumboPhysics covers gear loads and steering, air limits, engine and device behavior.
- GuidanceTests completed 468 reduced-order trials including 32 for the 747. Worst final errors over the suite were 0.901 m altitude, 0.106 m/s ground speed and 0.024 degrees heading. These results describe the test plant only. LinkTests covers discovery, FAR ownership, ReAtmo wind selection, invalid values and teardown with test providers.
- Unity 2019.4.18f1 verified 19 inner doors from both faces, 80 hinge steps per door and occupied passage recovery. It restored and serviced four slide positions on each narrowbody. The 747 scene checked deployment, contact, removal and restoration for ten exit positions. It found 47 cockpit controls, 299 unique display positions, 28 arm units and 35 rear-facing seats. Six representative lids were exercised among 114 overhead bins.
- The 747 exterior recorded 322 meshes, 751,542 vertices and 797 submeshes. With the interior the scene recorded 365 meshes, 1,454,729 vertices and 958 submeshes. The clean distant proxy has one mesh, 3,248 vertices and nine submeshes. These counts cannot predict GPU cost. Profile memory, frame time and camera transitions with a populated cabin.
- In the studio two strobes and four beam candidates reached a test consumer in one frame. Switching off suppressed all six. An installed ReAtmo build with CloudLightApi.SubmitV1 is required to check visible scattering. Verify floating-origin shifts, camera changes and missing providers in flight.
- Still required on a permitted KSP machine: SPH placement, terrain and wheel contact, gate clearance, power loss, takeoff and landing, autopilot recovery, stock and replacement passenger models, external lighting, saves, scene changes and combined FAR, ReAtmo, ReCivil and ReCam operation. Local policy prohibits starting KSP. No flight qualification is claimed.

## 0.0.18-alpha.1 - A321XLR and flight deck access

This engineering preview adds the A321-253NY as aircraft 18. It also changes the interior entrance on all previous airliners. [Aircraft notes](A321XLR.md) describe the air data, flap limits, cabin, fuel system and assumptions.

### Cabin and controls

- A route test walks through the open doorway in both directions at several heights and step sizes. Results across the 18 variants include 1,152 successful traversals, 36 stops at closed doors, 36 pauses when closing on an occupied passage, 18 reversals, eight low returns up an Airbus ramp and 2,708 passenger seat departures. These are numeric tests of the camera path, not KSP input recordings.
- The shorter 737 flight decks and the 737-900ER have limited clearance behind the modeled seats. Their doors open into the forward vestibule. The MAX 9 and Airbus leaves swing forward. Direction is a modeling choice. A visual check found the aft end of the common console in the opening on the short deck. Its lower housing now ends 261 mm farther forward. The nine affected models pass a separate vertex check across the lower threshold through the standing position. Compare the [737-800 entrance](../Pics/737-800-door-open.png) and [737-400 entrance](../Pics/737-400-door-open.png). The opening guard follows the camera, with no simulation of a human body or real security lock.
- The XLR preview registers 50 controls. Unity checked all 150 seatback tray targets, counted 94 shades, sampled four boarding doors in 404 poses and exercised the two independent pilot tables and dual VHF controls. Exit plugs, emergency exits and lavatory furnishings are fixed. The passenger layout follows 14 suites and 168 economy seats.
- The dedicated cabin textiles, console lighting and welcome graphic share seven texture maps. Unity checked the assigned monitor from all 182 seat viewpoints, including back-face, off-screen and short-range rejection. One shared quad and a 384 by 216 RGBA texture serve the current seat. The page refreshes at most once per second, aside from mode changes. It clears on leaving the seat. Compare [suite 1A](../Pics/A321XLR-suite-info.png), [bulkhead 21C](../Pics/A321XLR-bulkhead-info.png) and [economy 22C](../Pics/A321XLR-coach-info.png). No per-seat light source is needed. The pilot seats retain their three separate surface materials and six mipmapped maps. Screenshots show the [first suite](../Pics/A321XLR-seat-1A.png), [forward entrance](../Pics/A321XLR-entry.png) and [FUEL page](../Pics/A321XLR-fuel.png).

### Geometry and physics

- The Unity model measures 44.51 m long, 35.80 m across and 11.91 m high at the preview stance. The 162 departure and approach samples exercise the XLR-specific flap tracks. The gear and high-lift sweep covers 81 settings. The stay check uses a 635 mm main wheel radius and verifies closure to 0.1 mm. The kinematics use modeled pivots and a fitted stow angle.
- The 436 reduced-order autopilot trials include 24 XLR runs. Maximum final absolute errors across the fleet were 0.901 m altitude, 0.079 m/s groundspeed and 0.024 degrees heading. Tests also covered 18 envelope faults, manual intervention and time stepping. An independent source review found and prompted corrections to main wheel load detection and editor fuel redistribution. Both fixes have regression checks.
- Speed tests include 99 sea-level airspeed comparisons, a subsonic check at a quarter of standard sea-level pressure, missing sound speed, both flap schedules, retraction, Mach, wheel speed and warning audio selection. They do not establish instrument error on real aircraft.

### Draw cost

| A321XLR view | Meshes | Triangles | Submeshes |
| --- | ---: | ---: | ---: |
| Distant | 2 | 4,980 | 11 |
| Exterior | 129 | 575,588 | 391 |
| Forward view | 158 | 765,170 | 506 |
| Complete interior and exterior | 164 | 1,172,326 | 567 |

These are visible geometry counts from Unity 2019.4.18f1c1. They exclude native occupants and do not measure frame time. Detailed interiors are expensive. The flight deck view omits the passenger seats. A distant aircraft uses the reduced external model.

### Build and installation

The plugin compiled against the local KSP reference assemblies with zero warnings and errors. Repeated packaging of the same build passed the archive and clean-install and upgrade tests. The archive contains 18 part definitions, one plugin and the license under GameData/ReVehicles. The repository's 59 new preview images stay outside the install package.

### Remaining evidence

KSP was not launched on this machine. Verify part loading, steering and runway contact, independent interior door input, camera and control lock restoration, upper and lower display readability, time warp, reload, fuel balance and native or substituted crew meshes in KSP 1.12.5. Repeat with ReCam, ReCity, ReAtmo and FAR. Offline bridge tests cannot establish actual add-on interoperability. The mass model, control laws, cockpit systems and sound cues remain approximations.

## 0.0.17-alpha.2 - Flight deck seats and instruments

This preview updates the existing 17 parts. See [flight deck controls and materials](flight-deck.md) and the [render directory](../Pics). Tests ran on Windows with Unity 2019.4.18f1c1 using software rendering and the local KSP reference assemblies. KSP itself was not launched.

### Geometry and interaction

- Each pilot pair uses 10,466 vertices for the three checked textile surfaces and six mipmapped texture chains. Their estimated storage is 5.67 MiB per constructed cabin before driver overhead. This figure excludes geometry, other materials and render targets. The cabin is built on demand. The distant view does not draw the seats.
- Model checks cover the 62 mm eye clearance around the tapered seat backs, head restraints and raised armrests. Camera motion is split into steps no longer than 40 mm. The Airbus entrance ramp follows the camera's 340 mm floor transition. An independent offline check of 81,204 sidewall samples found no sampled point outside the window surround.
- The 737-400 exterior comparison initially changed 16 of 324,000 pixels. Keeping cabin lighting unchanged still produced the same result. Internal splice strips beneath the intersecting skin grids reduced it to three on the same camera and threshold. The comparison allows up to 15 pixels with a summed RGB change greater than 65. It is a view-specific check, not proof of a watertight shell.
- MAX 8 and MAX 9 exercise both radios, channel exchange, transmit selection and state callbacks. Both CDUs have a 6R request target. On the Airbus neo panels, a right click now turns the ECAM transfer selector back through NORM to CAPT. A sightline check identified the trim wheel between a pilot and two opposite-side transmit switches. The adjacent controls are reachable on each side. Real input handling and tower replies remain unverified.

### Offline checks

- The release assembly and all three test executables compiled without warnings. Model tests cover 2,526 passenger positions, actuator limits, touchdown response, 4,221 spoiler combinations, wing response at four time steps and 6,941 polar samples.
- Guidance passed 412 reduced-order trials and 18 envelope faults. Adapter tests cover FAR ownership, invalid samples, rebinding and teardown. Live stock, FAR, ReAtmo, ReCam and city integration still need a permitted installation.
- The reproducible ZIP contains 17 configurations, one plugin and the license under a single GameData/ReVehicles directory. Clean and replacement installs passed. Both validators rejected ten damaged or incorrectly nested archive variants.

### Scope

Native character fit, replacement appearances, save and reload, control locks, actual draw cost and in-game flight have not been tested on this machine. Seat mechanisms and restraints do not move. These previews model selected cockpit functions. Other panel keys remain visual details.

## 0.0.17-alpha.1 - Airbus A319-151N

See the [aircraft notes](A319neo.md) and 82 [Unity views](../Pics). These counts come from Unity 2019.4.18f1c1 on the Microsoft Basic Render Driver, without passengers. They describe geometry and draw groups. In-game frame time and memory consumption have not been measured.

| A319neo view | Meshes | Triangles | Submeshes |
| --- | ---: | ---: | ---: |
| Outside | 113 | 513,172 | 372 |
| Distant | 2 | 5,794 | 15 |
| Interior with exterior | 146 | 944,764 | 506 |
| Forward view | 140 | 645,806 | 472 |

- Vertex bounds measured 33.843 m long, 35.800 m across and 12.000 m high. Both [LEAP nacelles](../Pics/A319neo-cowl.png) cleared the static ground by 510 mm. The two 18-blade fans measured 1.9812 m across. Their tips cleared the faceted liner by 7.0 mm. Sampling the centreline separately from the pylon put the exhaust plug at model z 6.31 m. The original lip rendered black because short derivative cross products could normalize to zero. Normalizing both tangents first fixed the highlight. All 18,758 sampled outer and lip normals passed the unit length check.
- The first two-section sharklet proxy reached above the curved shoulder. Each [sharklet](../Pics/A319neo-sharklet.png) now has four sections with probes normal to the corresponding skin. The 21 convex hulls passed 21 ray tests covering the nose, barrel, keel, nacelles, wings, tips, fin and stabilizers. The 11,016 flap vertex samples left at least 136.7 mm longitudinal clearance to the gear mount.
- Both A319s reached 40 degrees at FULL and retained 1 and 1+F. Measured spar rises under asymmetric load were 1.150 m and 0.948 m. The main door sweep sampled both sides at 322 positions. Minimum clearance from sampled door vertices to the wheel envelopes was 109 mm. Wheel vertices cleared the roof and webs by 25 mm and 106 mm when stowed. These tests exclude brake lines, every auxiliary fitting and deformed contact hulls. Also checked 81 gear poses, 57 suspension and steering poses, 404 entry door poses and two logo lights.
- Verified all 156 seat positions, 138 table targets, 58 moving shades and four clear exit windows. Walk checks covered 3,547 eye positions. Table and shade tests exercised separate left and right controls through normal animation. Seat pitch is a reconstruction of the published layout. The tests do not model knee clearance for real people.
- Both pilots have a [PFD/ND transfer button](../Pics/A319neo-captain-xfr.png). Moving the speaker and map lamp supports outboard by 57 mm cleared the original obstruction. The independent bench checked 12 routing combinations and the transfer stops. The Unity rig registered 49 controls and exercised dual-radio save and restore. The trim wheel can hide two duplicate right-side audio buttons from the captain. The captain's own set remains accessible. Both engines use one spool signal and split the measured fuel flow. Three backup source selectors are cosmetic.
- Offline checks covered 2,526 passenger labels, 21 A319neo landing drops, 412 reduced-order guidance cases across 17 aircraft and 18 envelope faults. At 75.5 t, the simulated climb from 2,200 m toward 2,500 m gained 304.4–305.4 m after 60 seconds with 20 m/s initial crosswinds from either side and four timesteps. The worst final errors across all guidance trials were 0.901 m in altitude, 0.079 m/s in speed and 0.024 degrees in heading.
- The install ZIP contains just GameData/ReVehicles with 17 configurations, one plugin and the unchanged license. Clean extraction and a simulated upgrade both passed. The two validators rejected ten malformed archives, including nested GameData paths.

No local KSP launch. Live part loading, crew replacements, save round trips, steering on terrain and optional integrations still require an in-game test. ReAtmo and FAR checks used offline providers. They do not establish flight performance with installed mods.

## 0.0.16-alpha.1 - Airbus A318-112

The [aircraft notes](A318-112.md) identify the sources, geometry assumptions and hand-flown approach procedure. The 79 [Unity views](../Pics) were rendered with Unity 2019.4.18f1c1 on the Microsoft Basic Render Driver. Active mesh counts exclude passengers and do not predict frame time.

| A318 view | Meshes | Triangles | Submeshes |
| --- | ---: | ---: | ---: |
| Outside | 113 | 488,308 | 372 |
| Distant | 2 | 5,410 | 16 |
| Interior with exterior | 146 | 861,246 | 513 |
| Forward view | 140 | 618,936 | 472 |

- The static model measured 31.453 m long, 34.099 m across and 12.790 m high. Inlet clearance was 0.619 m. The 36-blade fan measured 1.735 m across, with 10.2 mm radial clearance. The 11,016 flap samples left at least 136.7 mm longitudinal clearance to the engine mount. Thirteen PhysX rays probed the set of 15 convex collision hulls.
- The first [gear sequence](../Pics/A318-112-gear-50.png) review exposed an uncut belly. The replacement bay initially put the stowed wheel 2.3 mm into the roof. After correcting the travel, 322 positions across both sides gave a minimum 109 mm between sampled keel door vertices and the wheel envelopes. Stowed wheel vertices cleared the roof by 25 mm and the fore and aft webs by 106 mm. These tests cover the main wheels and keel doors at zero suspension load. They do not prove clearance for every stay, brake line and auxiliary fitting. The shared checks covered 81 gear positions, 57 steering and suspension poses and 404 entry door poses.
- The asymmetric wing load produced 1.101 m and 0.898 m of spar rise. Verified 40 degree landing flaps, 30 and 8 degree steep approach settings, 48 degree ground spoilers, 30 degree rudder travel, asymmetric elevator limits and two logo lights. Independent review found incorrect roll weighting, an early guidance unlock and a door warning delay. The panel display, geometry and roll calculation now share the same limiter. Tests exercise both roll signs, cancellation and door requests before motion.
- The 107 passenger positions include the left-only last row. Checked 3,026 walk samples, 87 folding tables, 54 movable shades and two clear exit panes. The 47 registered cockpit controls include separate VHF channels and STEEP APPR. Each pilot can reach the local radio controls. The trim wheel obscures two duplicate right-side targets from the left seat. Verified the dual-radio save callback and restore path. All twelve paint schemes retained the same mesh count.
- Offline tests covered 2,370 seat labels across sixteen aircraft, 27 A318 drops, four approach timesteps and the optional integration links. Across 380 reduced-order guidance trials the largest final errors were 0.901 m in altitude, 0.079 m/s in speed and 0.024 degrees in heading. Eighteen envelope fault tests passed. These are controller tests without the game physics loop.
- Both install checks rejected ten malformed packages. Clean extraction and an upgrade preserved one GameData root, one ReVehicles child, 16 aircraft configs, one DLL and the unchanged license. A sentinel in a separate stock directory survived the upgrade.

Live KSP loading, flight and ground handling, crew appearance, saved vessels, frame time and optional mods including FAR, ReAtmo and ReCam remain unverified. Use a separate test save.

## 0.0.15-alpha.1 - Boeing 737-200 Advanced

See the [aircraft notes](737-200.md) and 72 Unity views in [Pics](../Pics). The Unity 2019.4.18f1c1 checks used the Microsoft Basic Render Driver. Counts describe active geometry without passengers. Submesh totals do not measure frame time.

| 737-200 view | Meshes | Triangles | Submeshes |
| --- | ---: | ---: | ---: |
| Outside, also restored on exit | 138 | 519,538 | 424 |
| Distant | 2 | 5,432 | 12 |
| Inside with exterior | 164 | 1,054,912 | 538 |
| Forward view | 158 | 668,380 | 506 |

- The initial geometry check caught misplaced reverser side rails and excessive wick overhang. After repositioning, vertex bounds measured 28.350 m across, 11.290 m high and 30.530 m long. Twelve PhysX probes hit twelve neutral contact hulls. Wheelbase was 11.38 m and cowl clearance was 0.545 m.
- The original flap cutout left overlapping lateral travel envelopes. After widening the fixed bay, 273,246 high-lift vertex samples near the installation cleared the nacelle by at least 281 mm. The four target buckets swept 101 positions each. Minimum clearances were 318 mm above the reference ground, 138 mm below the wing and 41/58 mm between the inner/outer flap and bucket sweeps. These are sampled geometry checks with neutral wing load. They exclude runway roughness, strut compression and structural distortion.
- The three flap elements reached 38, 44 and 65 degrees. The rig has 24 flap links. The asymmetric test measured 0.607 and 0.473 m of tip rise. Gear checks covered 57 suspension and steering poses plus 81 retraction positions. Four doors passed 404 poses in total.
- Checked 32 registered controls, twelve paints, 74 tables and 62 shades. Table and shade picks were followed through the normal per-frame animation entry point. An independent review caught an early return of the forward levers. A new test verifies that they stay at idle until spool recovery. Compare [transit](../Pics/737-200-rev-transit.png), [deployment](../Pics/737-200-rev-indication.png) and [recovery](../Pics/737-200-rev-recovery.png).
- Offline tests covered 2,263 seat labels across fifteen variants, 18 landing drops for the -200, 64 reverse interlock combinations and four rollout timesteps. Across 356 reduced-order guidance trials the worst final altitude, speed and heading errors were 0.901 m, 0.079 m/s and 0.024 degrees. Eighteen envelope faults and the optional link tests also passed.
- The install ZIP has one GameData folder and one ReVehicles child with 15 parts, one plugin and the original license. Both validators rejected ten malformed archives. The merge test preserves an unrelated stock file.

No KSP process was started. Live main-wheel contact, reverse force and cancellation on a bounce, gear retraction after takeoff, input ownership, save and reload, crew replacements, ReAtmo, FAR, ReCam, ReCivil and frame times require a permitted game test. The gauges, reverse thrust and flight dynamics are approximations.

## 0.0.14-alpha.2 - 737-600 cabin controls

The 737-600 was missing from the per-frame table and shade update in alpha.1. Direct animation checks missed the omission. The replacement test picks a table and shade, drives 50 frames of 20 ms through Jet.Pose per movement, verifies both endpoints and checks that adjacent controls stay still. Run the test on the short NG and all three Classics. The game-side input path still requires a KSP test.

## 0.0.14-alpha.1 - Boeing 737-600

The [short NG](737-600.md) has 63 Unity reference views. All fourteen aircraft ran in Unity 2019.4.18f1c1. The preview used the Microsoft Basic Render Driver. Counts below describe enabled geometry, before any live crew. They do not measure frame time.

| 737-600 view | Meshes | Triangles | Submeshes |
| --- | ---: | ---: | ---: |
| Exterior before entry and after exit | 117 | 465,444 | 329 |
| Distant | 2 | 3,744 | 13 |
| Empty cabin with exterior | 144 | 981,700 | 447 |
| Forward cockpit with passenger sections culled | 138 | 585,562 | 409 |

The final [window surround](../Pics/737-600-reveal.png) uses 48 segments and only loads with the cabin. Compared with the initial 24-segment treatment, exterior and forward views each shed 26,784 triangles. The visible cabin gains 76,200 triangles. The two-mesh distant silhouette stays unchanged.

- The [profile](../Pics/737-600-profile.png) measured 31.240 by 34.320 by 12.570 m with an 11.23 m wheelbase. Twelve neutral convex hulls passed 12 PhysX rays. The 24-blade fans measured 1.5494 m in diameter, with 8.88 mm minimum radial clearance. Static cowl clearance was 0.535 m.
- The high-lift test sampled 9,720 vertices with a minimum longitudinal gap to the mount of 106.6 mm. The upper skin margin was 32 mm. The asymmetric load fixture raised the tips 1.269 and 1.030 m. The rudder reached both 26 degree limits and the elevators reached both 23 degree limits.
- The first retraction run found a side-stay closure error. Projecting the forward fold direction into the plane perpendicular to the two end pins corrected it. Close-ups also identified a missing hinge offset on the inner door. After the correction, 57 suspension and steering poses and 81 retraction positions passed. The four simulated pushrods held length to within 0.001 mm. Port tyre mesh samples cleared the modeled inboard seal by at least 3.8 mm. The test is discrete and does not certify continuous contact clearance.
- The [flight deck](../Pics/737-600-deck.png) registered 36 interactive controls. Unity checked all 225 selector combinations on the six display units, MFD transfer and VHF standby exchange. The cabin passed individual ray picks and independent motion tests for tables and shades. All four entry doors were swept through 404 poses. Twelve paints kept a stable mesh count.
- CPU fixtures covered 2,161 seat labels across fourteen variants, 18 landing drops on the 737-600 and 332 reduced-order guidance trials across the fleet. Worst final errors were 0.901 m in altitude, 0.079 m/s in ground speed and 0.024 degrees in heading. Eighteen fault cases and adapter contract tests passed.
- The install ZIP has 16 files under GameData/ReVehicles. Both package validators rejected all ten malformed archives, including double GameData and a second copy of GameData inside the mod.

KSP was not started. In-game loading, native and replacement crew, full-manifest performance, flight and landing handling, camera/input ownership and installed FAR, ReAtmo, ReCam and city-mod combinations remain open. The 737-600 gear links use estimated dimensions. Cabin finishes combine airline references and the flight deck does not model independent display computer failures.

## 0.0.13-alpha.1 - Boeing 737-500

The [737-500 selection](737-500.md) has 83 Unity reference views. All thirteen aircraft ran in Unity 2019.4.18f1c1. The three Classics received a second pass after reviewing exterior and flight-deck close-ups.

| 737-500 view | Meshes | Triangles | Submeshes |
| --- | ---: | ---: | ---: |
| Exterior before entry and after exit | 138 | 532,516 | 412 |
| Distant | 2 | 3,720 | 12 |
| Empty interior with exterior | 163 | 955,058 | 522 |
| Forward cockpit with passenger sections culled | 157 | 654,268 | 488 |

The [airframe](../Pics/737-500-profile.png) measured 31.010 by 28.880 by 11.110 m with an 11.07 m wheelbase. Static cowl clearance measured 0.492 m. Twelve convex hulls passed twelve contact rays. The 101-position Krueger sweep checked 259,756 points against a fan housing proxy. Sampled minimum clearance was 123 mm. Pylon margin to the upper wing skin measured 36 mm. Both fans passed the 38-blade test. Suspension and retraction ran through 57 and 81 positions respectively. Wingtip deflections were 0.617 and 0.483 m in the asymmetric fixture.

The first [thrust gate](../Pics/737-500-gate-40.png) prototype varied the link lengths. The crank now follows a circular path. Unity checked four control rods across 101 positions. Maximum change in length was less than 0.001 mm. All four gates followed the middle flap and passed the 25, 30 and 40 position checks. The regular thirty track links and four extra rods use one mesh. The small gates have no separate aerodynamic model.

Close-ups revealed that the main gear bay roof protruded through the shell and that square brackets were visible above thin flap skins. The roof now ends at the side web and the flap brackets use paired ears. All three Classics passed the new roof containment test. The -400 and -500 rear liner now tapers at the APU outlet. The engine rating plate in the -500 cockpit was raised after a visibility check.

The [flight deck](../Pics/737-500-deck.png) registered 43 controls. Editor checks covered two independent map lights, a chart lighting change, the panel test, EIS and EFIS modes, 404 entry door poses, seven cabin lamps, 29 glazed bays per side and individual picks on the 88 tables and 56 moving shades. The four-seat row leaves the two window-side places clear. The CPU tests covered 18 drop cases and 108 passenger positions. All 308 reduced-order guidance cases and 18 fault cases passed. Maximum final errors were 0.901 m in altitude, 0.079 m/s in ground speed and 0.024 degrees in heading.

The Release build targets .NET Framework 4.7.2. Both install validators rejected ten malformed archives. The plugin, thirteen part configurations and license occupy one GameData/ReVehicles directory. Optional-mod tests used doubles. Local KSP execution remains disabled. In-game loading, seating and crew replacements, cockpit input, real-time frame cost, runway contact and live combinations of ReAtmo, FAR, ReCam and city mods remain unverified.

## 0.0.12-alpha.1 - Boeing 737-400

[Reference selection and assumptions](737-400.md) accompany 73 [Unity previews](../Pics/737-400-apron.png). The Unity 2019.4.18f1c1 editor ran the new variant and the eleven earlier aircraft on the Microsoft Basic Render Driver.

| 737-400 view | Meshes | Triangles | Submeshes |
| --- | ---: | ---: | ---: |
| Exterior before entry and after exit | 136 | 538,868 | 399 |
| Distant | 2 | 3,808 | 12 |
| Empty interior with exterior | 161 | 1,104,676 | 506 |
| Forward cockpit with passenger sections culled | 155 | 655,400 | 468 |

The [airframe](../Pics/737-400-profile.png) spans 28.880 m, stands 11.110 m and measures 36.400 m long. The main gear is 14.27 m behind the nose gear. Both 1.524 m fans passed a 38-blade check. Static cowl clearance measured 0.492 m. The mount sits 36 mm below the upper wing skin in the sampled region. A Krueger sweep evaluated 269,232 points against the upper housing proxy with a minimum signed margin of 118 mm. These are separate checks and do not prove full mesh separation at arbitrary loads.

Thirteen convex hulls passed twelve contact rays. At 11.4 degrees with the gear extended, the shoe touches the reference plane with about 203 mm vertical clearance to the closest fuselage hull sample. The [shoe](../Pics/737-400-skid.png) moved through 101 positions, including a [full compression](../Pics/737-400-skid-crushed.png) check and a separate 106 mm permanent offset. The main and nose legs passed 81 retraction positions. Fifty-seven steering and suspension poses held torque link pin error within 0.1 mm. The triple flap reached 38, 44 and 65 degrees with 30 moving links. Under the asymmetric test load the tips rose 0.617 and 0.483 m.

The [deck](../Pics/737-400-deck.png) registered 38 controls. Unity exercised the two N1 reference adjustments, [flow](../Pics/737-400-gauges.png) and [fuel used](../Pics/737-400-fuel-used.png) with synthetic inputs. The exterior comparison changed 14 of 324,000 pixels above threshold. Checks covered 404 door poses, 40 window stations per side, cabin table and shade picks, 120 trays and 76 shades. Nine lights passed the 42 percent dimmer, blackout and 72 percent restoration checks. The livery test exercised twelve schemes.

The Release build targets .NET Framework 4.7.2. CPU tests included 15 landing drops on the 737-400, skid forces, persistent crush and service interlocks. The fleet ran 284 reduced-order guidance cases and 18 fault cases. Maximum final errors were 0.901 m in altitude, 0.079 m/s in ground speed and 0.024 degrees in heading. The optional atmosphere and wind tests used doubles. The install archive has 14 files below a single GameData/ReVehicles directory. Both package validators rejected all ten invalid fixtures.

No local KSP run. In-game loading, cockpit picking under input locks, full manifests, replacement crew models, saved damage after reload, frame time and installed ReAtmo, FAR, ReCam and city-mod combinations still need a sandbox test. The editor counts are geometry inventories and cannot establish in-game performance.

## 0.0.11-alpha.1 - Boeing 737-300

The [Classic reference sheet](737-300.md) identifies the weight option, equipment, approximation choices and sources. The Unity 2019.4.18f1c1 run covered all eleven aircraft. A focused Classic rerun followed a material batching change and close-up camera adjustments. All 62 [737-300 previews](../Pics/737-300-apron.png) use geometry from the project.

### Airframe, engines and high lift

- The measured span, height and overall length were 28.880, 11.110 and 33.400 m. The axle spacing was 12.45 m. The four moving door stations and apertures, 35 cabin window positions on each side and the 12 liveries passed. The 12 rigid hulls passed 12 PhysX rays. Reducing the number of sampling sections on the engine hull kept the convex proxy under the project's 120-vertex limit.
- Each [fan](../Pics/737-300-fan.png) passed all 38 sector tests and measured 1.524 m across. The lowest cowl detail stood 0.492 m above the reference plane. The minimum sampled pylon clearance to the upper wing skin was 36 mm.
- Independent review identified an overlap between the inboard leading-edge panels and both engines during deployment. The revised panels taper towards the nacelle. The rolled lip now follows that taper. A 101-position sweep checked 367,640 mesh vertex samples against the elliptical upper housing sections. The minimum estimated clearance was 32.3 mm. This is a local geometric test and does not cover every combination of elastic loads.
- The inboard [flap](../Pics/737-300-flaps.png) check measured at least 295 mm longitudinal separation from the trunnion envelope over 11,038 vertex samples. The three full-extension angles were 38, 44 and 65 degrees. All 30 [links](../Pics/737-300-tracks.png) moved. The linkage mesh is shared and updated in aircraft coordinates. Review also corrected the port strobe position and duplicate rudder hinges.
- At 710 kN and a differential moment of -412 kN m in the test fixture, port and starboard spar ends moved 0.617 and 0.483 m. The test model predicted 0.619 and 0.484 m. An initial test omitted the aircraft argument and used the MAX 9 response. The corrected fixture passes the aircraft type just as the flight controller does, and checks against an independent span-scaled target. The loaded shape is illustrative. No measured structural flexibility was available.

### Landing gear and interior

The [nose bay](../Pics/737-300-nose-bay.png) and main gear completed 81 retraction positions. Torque links passed 57 compression and steering poses to 0.1 mm. The separate side-stay test checked both pin locations throughout retraction. Main wheel exposure passed five positions per side from [extended](../Pics/737-300-wells-100.png) through [transit](../Pics/737-300-wells-50.png) to [retracted](../Pics/737-300-wells-0.png). A separate numerical envelope check estimated about 6 mm minimum clearance at the well wall. That margin assumes nominal tyres and estimated pivot geometry.

The [cockpit](../Pics/737-300-deck.png) registered 34 targets. Individual EFIS modes and brightness, the fuel-flow fixture and the missing-data presentation were exercised. A single exterior comparison with and without cabin geometry changed 12 of 324,000 pixels above threshold. The pilot panel uses a simplified avionics model. CDU pages do not provide a complete flight management computer.

The [cabin](../Pics/737-300-cabin.png) has 128 passenger positions, 108 [table mechanisms](../Pics/737-300-table.png) and 68 shades. Seated ray picks and independent motion passed. The four doors passed 404 poses. The first test found that fluorescent lenses did not follow the cabin light control. All three intended light materials now respond. Actual camera behaviour, full manifests and crew replacements require KSP.

### Rendering and verification

| Unity view | Meshes | Triangles | Submeshes |
| --- | ---: | ---: | ---: |
| Exterior | 134 | 512,990 | 386 |
| Forward view | 153 | 634,212 | 455 |
| Full interior and exterior | 159 | 1,011,888 | 488 |
| Distant | 2 | 3,768 | 12 |

Sharing the existing paint palette for the track pins removed 30 material groups while retaining the geometry. The linkage update uses one mesh and skips unchanged poses. Counts exclude occupants and do not measure actual runtime frame time or draw calls.

The Release build for .NET Framework 4.7.2 produced no warnings or errors. CPU checks covered 1,799 passenger positions, 15 Classic touchdown cases, four elastic response time steps, 260 reduced-order guidance trials, 18 envelope faults and adapter contracts. Maximum final absolute guidance errors were 0.901 m, 0.079 m/s and 0.024 degrees. The installation ZIP contains 13 files in a single GameData/ReVehicles directory. Extraction into a clean root and a temporary existing GameData tree passed. Both path validators rejected ten faulty packages.

KSP was not started. SPH and flight loading, runway placement, crew and replacement meshes, sound, input, sustained flight, performance and the live mod combinations still need a dedicated test installation. The EFIS, fuel model, terrain contact and aerodynamic response are engineering approximations.

## 0.0.10-alpha.1 - Airbus A321-231

The [configuration sheet](A321-231.md) identifies the V2533-A5 aircraft, cabin and sources. The 59 new [Unity views](../Pics/A321-231-apron.png) were made with the mod's geometry in the 2019.4.18f1c1 editor. All ten aircraft were included in the editor regression run.

### Geometry, motion and contact

- The measured span, height and length were 34.0991, 11.9050 and 44.5130 m. The engine check covered six nacelle sections, 22 fan sectors per side, 7.55 mm radial clearance and 34 mm minimum margin to the top wing skin at the sampled pylon vertices. The lowest casing detail was 0.833 m above the nominal ground plane on both sides.
- The [second](../Pics/A321-231-door2.png) and [third](../Pics/A321-231-door3.png) exit windows initially left rectangular gaps through the outer skin. The final mesh fills the surrounding bay. All 24 projected samples hit painted triangles. Close views were checked again after the repair. The four moving doors passed 404 poses.
- Fifteen convex hulls passed 14 contact rays. The landing footprint, four door stations and 57 strut and steering poses passed. The torque-link closure tolerance was 0.1 mm. The editor swept gear and high lift across 81 positions. The five extended configurations included 123 mm of secondary track travel. The longitudinal mount gap was at least 136.7 mm across 11,016 flap vertex checks.
- Under the asymmetric test loads the spars rose 1.150 and 0.947 m. The corresponding end caps rose 1.236 and 1.018 m. This checks implementation consistency. Actual structural stiffness is uncalibrated. Contacts use the undeformed airframe.

### Interior and controls

The [deck](../Pics/A321-231-deck.png) registered 50 click targets. Editor checks covered EPR fallback, the two ECAM dimmers, ALL page cycling, the takeoff check and 327 mm independent pilot table travel. Review found that the warning could clear before the door interlock. The test now checks all four open commands at zero travel, residual travel of 0.005 on each leaf and the fully closed state. There is no live EPR feed. One exterior view with the interior enabled and disabled produced zero changed pixels above threshold out of 324,000.

The [cabin](../Pics/A321-231-cabin.png) has 185 passenger positions. The [tables](../Pics/A321-231-tray.png) and [shades](../Pics/A321-231-shade.png) use two dynamic meshes for 151 and 98 independently operated items. Selection and motion checks ran without crew. The review covered exit access, narrow rows, seat labels and the forward cabin class designation. Native or replacement crew meshes and mouse input need an in-game check.

| Unity configuration | Meshes | Triangles | Submeshes |
| --- | ---: | ---: | ---: |
| Exterior | 131 | 537,416 | 393 |
| Forward interior view | 160 | 667,522 | 501 |
| Complete cabin and exterior | 166 | 1,183,828 | 540 |
| Distant | 2 | 4,404 | 12 |

The twelve liveries kept a stable mesh count. These are geometry counts before actual game culling. They do not predict frame time, memory pressure or draw calls with a full passenger manifest.

### Build and outstanding checks

The .NET Framework 4.7.2 Release build completed without warnings or errors. CPU tests covered 1,671 passenger positions across ten types, 15 new landing drops, 236 reduced-order guidance trials, 18 envelope fault cases and adapter contracts. The worst final absolute errors were 0.901 m altitude, 0.079 m/s ground speed and 0.024 degrees heading. The installation test merged GameData into a temporary game root, preserved the stock marker and checked all 12 files. Both validators rejected ten malformed packages, including a second GameData directory and a duplicate mod directory.

KSP was not launched. Loading and unloading, saved vessels, crew animation, camera input, ground handling, performance and flights with installed FAR, ReAtmo, ReCam and scenery providers remain unverified. Use an isolated save on a permitted game machine.

## 0.0.9-alpha.1 - Boeing 737-900ER

The [reference sheet](737-900ER.md) covers the 204-seat aircraft, engine rating and geometry assumptions. All 51 [Unity views](../Pics/737-900ER-apron.png) were generated from the mod geometry. The editor has no game crew models.

### Geometry and moving parts

- The Unity bounds were 42.120 m long, 35.790 m across and 12.551 m high. The rounded nose and tail extent is 10 mm over the drawing. Axle separation measured 17.17 m. Both inlet lips were 14.73 m aft of the nose, with 560 mm nominal ground clearance. Each fan has 24 blades. Minimum sampled liner margin was 8.88 mm.
- Seventeen neutral convex hulls passed 16 PhysX ray checks, including both segments of each blended winglet. Articulated gear and skid support use separate probes. Flex does not recook hulls. The four main doors passed 404 sampled poses. The three fixed exit windows per side were present in the run of 50 windows.
- The initial lower shell would have contacted before the retracted shoe. After correcting the shoe height, the nominal limits were 8.63° for the shell, 8.16° for the retracted shoe and 7.46° for the extended shoe. At static strut height even the compressed shoe precedes the shell. The test checked 305 actuator and compression combinations. Compare [retracted](../Pics/737-900ER-skid-retracted.png) and [extended](../Pics/737-900ER-skid-extended.png).
- Nose retraction and bay closure passed 81 positions. Torque-link closure stayed within 0.1 mm across 57 steering and strut poses. The [new outboard covers and strut fairings](../Pics/737-900ER-main-gear.png) passed 38 suspension positions on each of the five 737 variants. The lower panel kept at least 61 mm radial clearance from the nominal tyre envelope.
- At 9,720 flap vertex samples the smallest longitudinal mount separation was 56.6 mm. The pylon check found 32.0 mm margin. Measured port and starboard spar-end rises were 1.318 and 1.079 m under unequal test inputs. Both blended tips followed their end spars.

### Deck, cabin and cost

The [deck](../Pics/737-900ER-deck.png) registered 35 click targets. VHF tuning and exchange, separate visor rotations, both [check page](../Pics/737-900ER-checklist.png) commands and the [standby display and skid indication](../Pics/737-900ER-isfd.png) ran in the editor. The nose comparison with cabin geometry enabled and disabled differed in 11 of 324,000 pixels above threshold. This single view cannot exclude all clipping.

The seating test checked 204 distinct passenger labels. The [180 folding trays](../Pics/737-900ER-table.png) use one dynamic mesh and [92 shades](../Pics/737-900ER-window-closed.png) use another. A seated ray picked a specific tray and a separate ray picked a shade. Neighbouring states stayed fixed. Review found a gap at the latch, visible facets on the headrests and a possible click through the viewer's own seatback. The mounting pin now shares the latch tilt, and the fabric panels share boundary normals. Seatbacks now limit the viewer's own picking ray. The full KSP camera and mouse path still needs a live test.

| Unity state | Meshes | Triangles | Submeshes |
| --- | ---: | ---: | ---: |
| Exterior | 113 | 485,336 | 302 |
| Distant | 2 | 3,028 | 13 |
| Open cabin | 140 | 1,176,204 | 423 |
| Forward cockpit | 134 | 607,194 | 388 |
| After leaving | 113 | 485,336 | 302 |

These counts include enabled renderers before frustum culling. They do not measure frame time. The cabin builds on demand. The forward cockpit hides the seating banks, service areas, shelves, tables and shades, then restores them when looking back. The tray mesh uses 59,220 vertices. It uploads positions and normals during movement. Test the cost of first entry and of moving a table on target hardware.

### Build and regression

The .NET Framework 4.7.2 build passed against the local KSP references with no warnings or errors. The CPU suite covered all nine seat maps, nine new touchdown drops, skid load and alert priority, 212 reduced-order guidance trials, 18 envelope faults and adapter contracts. The worst final guidance errors were 0.901 m, 0.079 m/s and 0.024°. These are results from the test harness. The Unity 2019.4 editor ran the nine aircraft checks and a focused ER view test. The install archive passed clean extraction, payload comparison and ten rejection cases including nested GameData and nested mod directories.

KSP was not launched. Verify actual part loading, SPH placement, runway and tail contacts, flight balance, camera and crew visibility, radio persistence, live ReAtmo/FAR and ReCam/city combinations, save migration and performance in a separate sandbox before regular use. The skid is a reversible engineering approximation. No EVA route or damage model was validated.

## 0.0.8-alpha.1 - Airbus A319-112

The [model references and station table](A319-112.md) specify the early CFM56-5B6 variant and its 124-seat cabin. See [profile](../Pics/A319-112-profile.png), [steps](../Pics/A319-112-stairs.png), [flight deck](../Pics/A319-112-deck.png), [flight controls](../Pics/A319-112-ecamflight.png), [radio](../Pics/A319-112-rmp.png) and [asymmetric row](../Pics/A319-112-row22.png). All 52 views are original Unity previews.

### Mechanical and visual checks

- Measured length, span and height were 33.843, 34.099 and 11.760 m. Wheelbase was 11.04 m. The 36 fan blade roots and 1.735 m diameter passed on both engines. Minimum fan margin was 10.24 mm and the pylon roof stayed 28 mm below the wing skin. The inboard flaps passed 11,016 vertex checks with a 136.7 mm minimum longitudinal margin to the mount.
- Checked 1, 1+F and FULL, 81 gear positions, 57 stay and steering poses, 404 independent door poses and asymmetric end-spar loading. The fifteen neutral contact hulls passed thirteen PhysX raycasts. An early nose ray targeted the upper slope. Moving it to the actual pole at y = -0.963 m verified the forward extent. The fin hull includes the neutral rudder after independent review.
- A review of intermediate stair motion found that long rails could cross and folded treads could intersect the lid. The revised mechanism collapses the sleeves before folding. Over 241 sampled poses, the grip margin to the centre plane was 135.6 mm, the estimated tread margin was 36.6 mm and slot clearance was 76.5 mm. The foot tracked three nose-strut heights. The bridge setting opened 1L without deploying stairs. These checks cover the sampled geometry on level ground. There is no terrain contact solver or EVA support.
- The shade test picked all 60 passenger shades and rejected both fixed escape hatches. It checked midpoint, full travel, reopening and isolation from the opposite side. One dynamic mesh with two materials updates only while moving. A seated camera now tests occupied seats before shade selection. A camera path near the front lavatory was corrected and checked at 1 mm increments.
- The deck has 46 click targets. In independent geometry checks each pilot reached the 21 extended controls. Raised MCDU sightlines clear all 168 sampled key centres. From the left seat the throttle can hide part of the far transmitter key. The near panel offers both transmitters. An in-memory radio round trip exercised tuning, swaps, transmitter selection and matching frequencies. The weather panel has no data source and draws no artificial echoes.
- The maximum measured exterior difference with the flight deck hidden at the nose inspection viewpoint was zero of 324,000 pixels. The stair is stowed for the measurements below. Triangle counts do not predict game frame time.

| Unity view | Visible meshes | Triangles | Submeshes |
| --- | ---: | ---: | ---: |
| Exterior | 112 | 432,050 | 348 |
| Distant | 2 | 3,964 | 12 |
| Empty interior | 144 | 779,964 | 479 |
| Forward view | 141 | 576,784 | 460 |

### Regression and limits

The Release build targets .NET Framework 4.7.2. CPU tests covered 1,282 passenger positions across eight types, 15 A319 landing drops, 188 reduced-order guidance trials, 18 fault categories and optional provider doubles. The worst absolute final errors were 0.901 m altitude, 0.079 m/s ground speed and 0.024 degrees heading. The A319 parasitic drag adjustment and pitch inertia are engineering estimates. Loaded clearance beyond 73.9 t is extrapolated.

Use `tools/Preview.ps1 -A319AndChecks` to capture the A319 and repeat all earlier Unity checks. The ZIP has ten files under GameData/ReVehicles. Both validators reject ten invalid test cases. Run `python tests/ReleaseAsset.py` after uploading to verify the public bytes and extraction into clean and existing game trees.

**Open verification.** KSP was not started on the build host. Game loading, save persistence, native crew replacements, live control handling, ground behaviour, flight, collisions, memory use, frame time, sound and actual ReCam, ReCity or ReCivil, ReAtmo and FAR combinations remain unqualified. The main flights and landings in the CPU tests use simplified models.

## 0.0.7-alpha.1 - Boeing 737-700

The [reference configuration](737-700.md) uses the short Next Generation fuselage, plain tips, CFM56-7B24 engines, separate round standby instruments and a 128-seat mixed-class interior. The [41 Unity views](../Pics/737-700-apron.png) use the procedural aircraft model, an empty cabin and studio lighting. See [exit row](../Pics/737-700-exit-row.png), [gear](../Pics/737-700-gear.png), [profile](../Pics/737-700-profile.png), [deck](../Pics/737-700-deck.png), [standby instruments](../Pics/737-700-standby.png) and [radio](../Pics/737-700-radio.png).

### Measurements and review

- Unity measured a 33.630 m length, 34.320 m span and 12.571 m height. Axle separation is 12.60 m. The inlet is 10.36 m aft of the nose. Each 24-blade fan clears its liner by at least 8.87 mm. The model gives 535 mm nominal ground clearance and 610 to 460 mm across the fitted 150 mm static suspension range.
- All four door centres and opening dimensions passed. The independent door sweep covered 404 poses, nose retraction 81 positions and the folding stays 57 poses. The pressure shell has 35 windows per side including the hatch. The exit itself stays fixed.
- The flap sweep sampled 9,720 vertices. The smallest longitudinal gap to the mount was 256.6 mm. The pylon stayed 32 mm below the upper skin. Under asymmetric test loads the end spars rose 1.318 and 1.079 m against commanded 1.326 and 1.085 m. The corresponding plain tip vertices rose 1.349 and 1.105 m. This checks animation consistency only.
- Independent review found an uncovered outer wing and narrow engine contact boxes. The -700 now has seven convex hulls for the wings, cowls, tailplanes and fin. Nine Unity PhysX raycasts checked coverage, including at 17.10 m lateral offset. These hulls follow the neutral geometry. Flex, flaps and the rudder move visually. The pressure shell still uses coarse boxes.
- Both NG system pages now show differential spoiler deployment under roll input. Separate checks from each pilot position reached all seven new controls. The cockpit registers 30 click targets. The revised lower screen support clears the standby stack. At an intermediate gear lever angle one of 154 upper display sample points was hidden from the right seat. The two chronometers and standby frequency reset when the model is rebuilt. The engine indications share one spool signal.
- A failed lighting check exposed a shared lens and reading-light material. After separating them, three NG cabin materials responded to the lighting control. Twelve paint changes retained the mesh count. No replacement passenger figures are generated.

| Unity view | Visible meshes | Triangles | Submeshes |
| --- | ---: | ---: | ---: |
| Exterior | 109 | 428,736 | 291 |
| Distant | 2 | 2,908 | 12 |
| Empty interior | 133 | 766,154 | 395 |
| Forward view | 130 | 562,702 | 376 |

### Test scope

The Release build targets .NET Framework 4.7.2. Run the three CPU test projects in tests, then `tools/Preview.ps1 -SevenAndChecks`, `python tests/PackageTests.py` and, after upload, `python tests/ReleaseAsset.py`. The Unity command captures the new variant and runs the other six through the geometry, movement and paint checks without overwriting their galleries.

CPU checks covered 1,158 passenger positions, the walk path, seat mapping, 9 landing drops for the -700, 164 reduced-order guidance trials and 18 fault cases. Worst final absolute errors were 0.901 m altitude, 0.079 m/s ground speed and 0.024 degrees heading. The NG wing area is 124.6 square metres. The span adjustment to induced drag, short-body drag decrement of 0.00166 and scaled pitch inertia are estimates. Adapter tests use substitutes for external providers.

The ZIP has nine files under GameData/ReVehicles. Both the build and download validators reject ten malformed layouts or payloads. Installation tests check clean extraction and replacement of a stale DLL beside an existing stock directory.

**Open verification.** KSP was not launched on the build machine. Actual SPH loading, full native crew and appearance replacers, aircraft mass and control authority, collision response, flight, saves, sound, frame time, memory, ReCam, ReCity or ReCivil, ReAtmo and FAR combinations still need an authorized game host. No performance inference is made from software rendering.

## 0.0.6-alpha.1 - Airbus A320-214

### Reference configuration

This is an A320-214 with CFM56-5B4 engines, original wingtip fences and a late-production LCD cockpit with integrated standby instruments. No particular operator or registration is reproduced. The [Airbus airport planning manual](https://www.airbus.com/sites/default/files/2023-05/Airbus-techdata-AC-A320_0523.pdf) is the May 2023 edition. Page numbers below refer to PDF pages.

| Parameter | Model input | Source |
| --- | --- | --- |
| Length, span, main track, wheelbase | 37.57, 34.10, 7.59 and 12.64 m | [Airbus pp. 41–42](https://www.airbus.com/sites/default/files/2023-05/Airbus-techdata-AC-A320_0523.pdf#page=41) |
| Inlet aft of nose and off centreline | 11.19 and 5.75 m | Airbus p. 42 |
| Engine nacelle | 6-degree rake, 2.3 m nominal depth, 4 flush reverser doors | [Airbus p. 128](https://www.airbus.com/sites/default/files/2023-05/Airbus-techdata-AC-A320_0523.pdf#page=128) |
| Empty reference mass, ramp and takeoff limits | 41.244, 78.400 and 78.000 t | Airbus WV015 pp. 35, 49 |
| Standard fuel | 24,209 litres at 0.785 kg/litre, 19.004 t | Airbus p. 38 |
| Low-point clearance | 0.672 m at empty mass, 0.5725 m at maximum ramp mass | [Airbus p. 49](https://www.airbus.com/sites/default/files/2023-05/Airbus-techdata-AC-A320_0523.pdf#page=49), mean of two ramp CGs |
| Takeoff thrust | 2 x 120.10 kN | [EASA E.003 p. 12](https://www.easa.europa.eu/sites/default/files/dfu/TCDS%20EASA%20E.003%20issue%2006.pdf#page=12) |
| Full slats and flaps | 27 and 35 degrees | [UK.TC.A.00010 p. 45](https://www.caa.co.uk/Documents/Download/3934/ca692457-336e-4190-840e-cd26cf498935/4023#page=45) |
| Passenger cabin | 12 first-class and 138 economy, four attendant stations and three closed lavatories | [Airbus p. 65, Fig. 009](https://www.airbus.com/sites/default/files/2023-05/Airbus-techdata-AC-A320_0523.pdf#page=65) |

The two-piece spinner, fastener rows and midspan snubbers follow [CFM56-5B4 maintenance photos](https://achtungskyhawk.com/2021/04/04/photo-file-you-spin-me-right-round-a-peek-at-the-cfm56/). The tip has a swept upper edge, a nearly vertical lower trailing edge and four static wicks. Compare the [British Airways fence](https://commons.wikimedia.org/wiki/File:Wingtip_Fence_Airbus_A320.JPG) and [Air Berlin underside](https://commons.wikimedia.org/wiki/File:A320WingtipFenceAB.png). Profiles between measured stations, surface finishes, panel lines and fixtures are original fits. The reverser panels are fixed.

The centre display stack, ECAM selector and pilot tables were checked against [D-AIUH](https://www.jetphotos.com/photo/8988406), [F-HZFM](https://www.jetphotos.com/photo/11391384), [LZ-FBD](https://www.jetphotos.com/photo/7196276) and [an A320 family pedestal](https://www.jetphotos.com/photo/7890856). See also the [two-class operator layout](https://www.uzairways.com/en/our-fleet) and [cabin photographs](https://liveandletsfly.com/united-airlines-a320-economy-class-review/). Nominal seat pitch is 36 inches forward and 32 inches in economy. Exit rows use 850 mm. The nearest modeled aft seat has about 33 mm to the lavatory using a 360 mm aft seatback envelope.

### Validation and limitations

Unity 2019.4 measured 37.573 x 34.099 x 11.905 m with deployed gear. Both inlets are at the 11.19 m nose station. Nominal ground clearance is 0.619 m. Each 1.73482 m fan has 36 independently sampled blade roots and about 10.24 mm of radial clearance to the polygonal liner. The pylon roof remains at least 28 mm below the upper wing skin. Fence tips are 4.755 and 3.755 m above the modeled ground. These measurements are geometric checks on the model.

The four entries passed 404 sampled positions. Suspension and steering passed 57 poses, with 81 samples of gear and high-lift travel. Inboard flap checks covered 11,016 vertices with at least 136 mm of longitudinal separation to the mount envelope. In the asymmetric test the two end spars rose 1.150 and 0.947 m, with the outboard caps rising 1.236 and 1.018 m. These deflections are engineering estimates. The flap test measured both positions of lever 1 and full travel. This is not a complete swept-solid collision analysis.

| View | Mesh renderers | Triangles | Submeshes |
| --- | ---: | ---: | ---: |
| Distant | 2 | 4,044 | 12 |
| Exterior | 111 | 459,852 | 343 |
| Forward | 136 | 595,370 | 441 |
| Full | 139 | 840,750 | 461 |

All 12 liveries held the mesh count constant. The fixed nose comparison found zero pixels above the change threshold out of 324,000. The cockpit registers 35 interaction regions. Unity measured 327 mm of travel on each sliding table. The test opens the left table, opens both, retracts the left and then retracts the right. Each stop is checked to 0.1 mm. The lower ECAM has five selectable views and the chronometer has three states. A separate review identified four issues. We unified the door labels between the display and menu, added equivalent speed to the navigation display, prevented the camera entering the forward lavatory and gave the white wingtip strobes their own material and paired flashes on the navigation circuit.

The CPU tests cover six aircraft, 1,030 passenger positions, nine A320-214 landing drops, 140 reduced-order guidance trials and 18 fault cases. The worst absolute final errors were 0.901 m altitude, 0.079 m/s ground speed and 0.024 degrees heading. Add-on checks use provider doubles. Packaging checks eight files in GameData/ReVehicles and compares a clean extraction to the build. The wheel contact model, common engine spool, table motion, wing stiffness and mass distribution need flight validation. There are no live KSP, GPU timing, crew appearance or live integration results.

### Aural warnings across the fleet

All aircraft now have a persistent **Aural warnings** switch. A stall takes precedence over a gear warning. Boeing aircraft use a mechanical rattle and a steady gear horn. Airbus aircraft use a pulsed stall cue and a repetitive chime. This is an original, procedural approximation of warning categories, with no manufacturer audio, recorded callouts, GPWS voice or certified warning envelope. See the [737 landing gear description](https://skybrary.aero/sites/default/files/bookshelf/1762.pdf#page=15) and [Airbus stall alert discussion](https://d10x.airbus.com/wp-content/uploads/2026/02/A320-family_Digest-of-available-enhancements_V12.pdf#page=46).

The cues follow the existing STALL and GEAR annunciators. The gear criterion is a descent exceeding 2 m/s with radar height under 150 m, no wheel contact and gear extension below 99 percent. The stall check uses modeled angle of attack and a forward speed over 25 m/s. Cues are inhibited without active command, during pause, on focus loss, with a packed vessel or when muted. The source uses the ship audio setting, with reduced external gain. At most two 24 kHz mono clips are created on demand per controller. Clips and the source are released on teardown.

The PCM checks cover four generated waveforms, loop endpoints, peak, mean, energy, warning selection and inhibition. Actual KSP mixer volume, game pause events, playback and user comfort still require in-game checks.

## 0.0.5-alpha.1 - 737-800W

### Variant and photo references

This release models the 737 Next Generation with blended winglets and CFM56-7B26 engines. [Boeing D6-58325-7 Rev C](https://www.boeing.com/content/dam/boeing/v2/airports/acaps/737NG_REV_C.pdf) gives mass and fuel in 2-4, general dimensions in 2-14, clearances in 2-19 and cabin arrangements in 2-24. The modeled top of the fin and pressure shell are distinct surfaces. The winglet shape follows the [Boeing blended tip description](https://boeing.mediaroom.com/2000-02-18-New-Winglets-Boost-Boeing-Next-Generation-737-Performance). The winglet root follows the deflecting end spar.

| Parameter | 737-800W |
| --- | ---: |
| Target length / width / height | 39.47 / 35.79 / 12.55 m |
| Nose gear / wheelbase / track | 4.09 / 15.60 / 5.72 m |
| Inlet aft of nose / off centerline | 13.36 / 4.83 m |
| Fan diameter | 1.5494 m |
| Empty operating mass / usable fuel | 41.412 / 20.897 t |
| Simulation thrust / reference area | 233.98 kN / 124.6 square metres |
| Pilot / first / economy positions | 2 / 12 / 148 |
| First / economy seat pitch | 36 / 32 in |

[CFM's product sheet](https://www.cfmaeroengines.com/wp-content/uploads/2017/08/FICHES_CFM56_170x260H-v8.pdf#page=4) gives fan diameter. [NTSB DCA16FA217](https://data.ntsb.gov/carol-repgen/api/Aviation/ReportMain/GenerateFinalReport/93897/pdf#page=6) describes the 24 fan blades. The thrust reference is [EASA E.004, section 6](https://www.easa.europa.eu/en/downloads/7795/en#page=14). Compare the rolled lip, outer keel and spinner to the [JAL ramp visit](https://note.com/rabiponkichi/n/neacec768bb4e) and [engine close-up](https://imotorium.com/2016/01/12/cara-mudah-membedakan-airbus-a320-winglet-dengan-boeing-737-ng/). Access panels, the exact contour between stations and running clearances are original approximations.

The 28-row layout follows the mixed-class drawing, with two omitted window seats at row 13. The forward lavatory has been placed behind the left entry for clearance. The three lavatory modules are exterior fixtures only. A pair of 737NG flight deck references informed the instrument spacing and overhead layout, including [GOL's 737-800](https://noticias.r7.com/economia/fotos/gol-recebe-novo-aviao-para-pistas-curtas-e-muda-identidade-visual-apos-14-anos-de-operacao-16072015/) and [cockpit photography](https://www.scanavphoto.no/cockpit/cockpit_01.html). The six main units share a raster atlas. The two VHF 1 controls operate one simulated channel.

### Checks and open issues

Unity 2019.4 measured 39.470 x 35.790 x 12.551 m. The two CFM fan meshes have 24 root stations each and at least 8.87 mm of modeled radial clearance to the polygonal inner liner. The geometric test at the modeled empty and maximum taxi compression offsets gives 0.64 m and 0.48 m of clearance. The force model was checked separately with nine drop cases. This does not constitute a landing or a rotation test.

The outside scene contains 450,316 triangles, full scene 831,060, forward view 579,068 and distant view 2,996. The distant model uses two mesh renderers. Twenty-five interactive regions are registered. Approximate close-up geometric sight lines clear the primary and navigation displays. From the right seat the moving gear handle can obscure the lower outside corner of the central engine display. Thrust levers can cover part of the lower display when viewed directly from the centerline.

Five-aircraft checks include 880 passenger seat labels, legacy configuration selection, 116 reduced-order guidance runs, 18 fault cases and optional provider doubles. The maximum absolute final guidance errors were 0.901 m in altitude, 0.079 m/s in speed and 0.024 degrees in heading. No KSP launch, GPU benchmark, native crew or live add-on verification was performed. Flight loads, fuel burn, cockpit logic and thrust remain engineering approximations. Warning audio is absent.

The four doors were sampled at 404 poses, gear at 81 positions and struts and steering at 57 poses. The 9,720 flap vertex checks returned a minimum longitudinal mount separation of 0.257 m. The smallest pylon penetration margin at the upper wing skin was 32 mm. With asymmetric test loads the two end spars rose 1.318 and 1.079 m. The rotating winglet tips rose 1.383 and 1.135 m. These are model outputs, not measured aircraft deflections. All 12 liveries retained a stable mesh count.

The install archive contains five part definitions, one plugin and the license under GameData/ReVehicles. Extraction into a clean directory checks both parent directories and compares file bytes to the build inputs.

## 0.0.4-alpha.1 - A321-251NX Cabin Flex

### References and model decisions

The [Airbus A321 planning manual, June 2024](https://www.aircraft.airbus.com/sites/g/files/jlcbta126/files/2024-06/AC_A321_0624.pdf) gives airport dimensions in 2-2-0 Fig. 012, a two-class arrangement in 2-4-1 Fig. 012 and ACF door stations in 2-7-0 Fig. 047. All longitudinal distances below are metres aft of the nose. The original loft keeps the flight deck in place. It extends the pressure barrel 6.94 m and moves the wing and main gear 4.26 m aft relative to the A320neo.

| Feature | Model reference |
| --- | --- |
| Length, span, nominal height | 44.51 m, 35.80 m, 11.91 m |
| Nose gear, wheelbase, main track | 5.07 m, 16.90 m, 7.59 m |
| Intake station and lateral offset | 15.40 m, 5.75 m |
| Door 1, two overwing exits, Door 3, Door 4 | 5.04, 18.70, 19.54, 26.82, 36.47 |
| Forward, rear and bulk cargo seams | 8.56, 30.02, 33.22 |
| Passenger fit | 16 at 36 in pitch, 190 at approximately 29 to 30 in pitch |
| Engine rating | Two LEAP-1A32 engines at 143.05 kN each |
| Simulation mass | Estimated 52 t empty plus 18.51 t of LiquidFuel with no auxiliary tanks |

Thrust follows [EASA E.110, page 8](https://www.easa.europa.eu/sites/default/files/dfu/EASA_E110_TCDS_Issue_13_LEAP-1A-1C.pdf#page=8). The slat/flap stops use [UK CAA UK.TC.A.00010, page 102](https://www.caa.co.uk/Documents/Download/3934/ca692457-336e-4190-840e-cd26cf498935/3673#page=102). The modeled positions in degrees are 0/0, 18/0, 18/10, 22/14, 22/21 and 27/34. Secondary element angle, track travel, load coefficients and timing are engineering estimates. The 122.6 square metre reference area is shared with the A320 in the force model. Added zero-lift drag coefficient is 0.0021. Nominal nose load is one ninth of the weight.

The cabin uses the published class totals. The exact short row and monument positions are original layout choices. Row 26 omits its two window seats by Door 3. The six folding attendant seats are visual fittings and do not add passenger capacity. Use the four working entries for boarding. Door 3 and both overwing exit pairs remain fixed.

Photo comparisons include [D-AIEA on approach](https://www.planespotters.net/photo/1445946/d-aiea-lufthansa-airbus-a321-271nx) for Cabin Flex spacing, [a BA A321-251NX underside](https://midi-prints.co.uk/store/p/british-airways-a321-200) for the flap fairings, [the Wizz Air A321neo deck](https://hvg.hu/tudomany/20200713_wizz_air_flotta_frissitese_airbus_a321_neo) and [the SAS A320neo deck](https://www.jetphotos.com/photo/10153093) for shared pedestal controls. The [Airbus eye-position guidance](https://safetyfirst.airbus.com/app/themes/mh_newsdesk/pdf/safety_first_25.pdf#page=10) informs the alignment balls. No reference imagery is bundled.

### A321neo verification

Unity measured 44.513 x 35.800 x 11.905 m, 0.477 m static nacelle clearance, and a minimum sampled 0.137 m longitudinal separation between the main mounting envelope and inboard flap over 11,016 vertex samples. All ten secondary flap sections traveled 0.123 m on their local rails at FULL. CONF 1 held both flap elements at rest with 18 degrees of slat extension. The four entry leaves passed 404 poses, the gear and high-lift sweep passed 81 positions and the stay pins closed within 0.1 mm in 57 steering and suspension poses. The nose test found zero pixels above the difference threshold out of 324,000 at the test angle. Both Airbus decks registered 27 control regions.

| Visible scene | MAX 9 | A320neo | MAX 8 | A321neo |
| --- | ---: | ---: | ---: | ---: |
| Outside triangles | 429,884 | 428,484 | 434,380 | 478,890 |
| Full triangles | 814,988 | 838,322 | 804,608 | 953,300 |
| Forward view triangles | 546,048 | 559,354 | 551,548 | 617,236 |
| Distant triangles | 2,924 | 3,548 | 2,956 | 3,620 |

The A321neo full scene uses 155 mesh renderers and 480 submeshes before native crew. The distance model uses two renderers and 11 submeshes. The cabin is created on demand. The renderer limits nearby native crew to 12 and leaves unavailable models empty. A separate review raised the need to distinguish ground speed and airspeed. The instrument feed now receives the same horizontal speed as guidance. Both Airbus A321 navigation displays and the F/CTL page show the equivalent airspeed used by flap logic.

Release compilation produced no warnings or errors. CPU checks covered 206 passenger locations, aisle and door access, nine A321 landing impacts, the 1 and 1+F transition, 92 reduced-order guidance runs across the four aircraft, 18 fault cases and optional integration doubles. Maximum final errors in these trials were 0.901 m in altitude, 0.079 m/s in ground speed and 0.024 degrees in heading. The release check rejected seven malformed archive variants and extracted only GameData/ReVehicles.

No KSP session or GPU benchmark ran on this host. Validate tail clearance during rotation, contact stability, flight and save behavior, crew appearance, live FAR and weather forces, and camera integration in a separate sandbox. Flight controls, propulsive response and animated flap tracks remain approximations. The shared engine control has no individual engine failure logic. Some cockpit controls are decorative. No warning audio ships in this build.

## 0.0.3-alpha.1 - Standard 737 MAX 8 and revised MAX 9

### Dimensions and choices

Boeing [D6-38A004 Rev K, 2-10](https://www.boeing.com/content/dam/boeing/v2/airports/acaps/737MAX_RevK.pdf#page=26), [2-11](https://www.boeing.com/content/dam/boeing/v2/airports/acaps/737MAX_RevK.pdf#page=27) and [2-26](https://www.boeing.com/content/dam/boeing/v2/airports/acaps/737MAX_RevK.pdf#page=42) supply the airport-planning dimensions. Distances in this table are in metres aft of the nose. The model uses local +Z forward with the nose at 21.06 m.

| Item | Standard 737-8 | 737-9 |
| --- | ---: | ---: |
| Reference overall length | 39.47 | 42.11 |
| Model length | 39.47 | 42.12 |
| Nose gear | 4.09 | 4.09 |
| Wheelbase | 15.60 | 17.17 |
| Main gear track | 5.72 | 5.72 |
| Reference inlet lip | 13.00 | 14.58 |
| Reference span | 35.92 | 35.92 |
| Model span | 35.88 | 35.88 |

The standard -8 has no additional mid-cabin exit. Its door centers are 5.03 m on the forward left, 4.67 m on the forward right and 31.88 m at the rear. Overwing exits are at 16.71 and 17.68 m. The right-side hold accesses are at 8.53 and 27.97 m. Seams and handles are visual fittings. The current -9 retains its earlier symmetric service doors, an approximation to revisit separately. The center of mass is a fixed reference chosen for 1/9 static nose load. It does not simulate a certified loading envelope.

A pair of LEAP-1B27 engines provides a 249.42 kN modeled static takeoff limit. See [EASA E.115, page 7](https://www.easa.europa.eu/en/downloads/20810/en#page=7) and the [737-8 simulator equipment record](https://lisstdis.easa.europa.eu/eqstdis/index.php/fstd/downloadAttachment?fstd_id=1033&fstd_version=3). Empty simulation mass is 48 t plus up to 20 t of LiquidFuel. The 162-seat two-class fit is an original layout informed by the [Batik Air seat plan](https://www.aerolopa.com/od-7m8-1) and [in-service cabin photography](https://economondo.com/flying-malaysias-other-lcc-kathmandu-to-kuala-lumpur-on-a-batik-air-malaysia-737-max/). Paint, textiles and exact row pitches are illustrative.

### Checks completed for 0.0.3-alpha.1

| Unity 2019.4 scene | Exterior triangles | Full interior and exterior | Forward view | Distant | Minimum sampled flap clearance |
| --- | ---: | ---: | ---: | ---: | ---: |
| 737 MAX 8 | 434,380 | 804,608 | 551,548 | 2,956 | 0.257 m |
| 737 MAX 9 | 429,884 | 814,988 | 546,048 | 2,924 | 0.227 m |
| A320neo | 379,968 | 786,554 | 507,586 | 3,548 | 0.137 m |

The flap check samples the longitudinal distance from inboard mesh vertices to the main gear mount through 81 settings. It covers 9,720 samples per MAX and 10,368 for the Airbus. The top of each MAX pylon sits at least 34 mm below the modeled upper skin within rounding. Both MAX airframes measured 0.496 m of static nacelle clearance. Their moving door checks covered 404 poses per aircraft. Each type passed 57 steering and suspension poses with joint closure within 0.1 mm. The 12 paint choices retained stable mesh counts. These checks do not cover every possible intersection or measure game frame time.

Release compilation and CPU tests passed, including seating, support geometry, 6,941 aerodynamic samples, 68 reduced-order guidance runs (36 MAX 9, 16 MAX 8 and 16 A320neo), failure cases and optional link doubles. The installer validates its exact paths and payloads after extraction. Seven intentionally malformed archives were rejected, including a doubled GameData directory.

KSP was not launched. In-game loading, craft migration, taxi, takeoff, landing, native crew appearance, sound, live optional mods and GPU cost remain unqualified. No warning audio ships with this preview.

## 0.0.2-alpha.1 - A320-251N integration

The second aircraft has one RVJet controller on its own part. Flight commands, seat occupancy, ground contacts, lighting and the optional mod bridges share code with the 737. Geometry, airport clearances, gear stations, powerplant, slat schedule, controls and cabin limits are selected per instance. The modeling coordinate system uses a common nose station of +21.06 m. The A320 origin is shifted by 4.7544 m along the aircraft axis so that the nominal static support line matches the center of mass.

### Reference sheet

| Item | Target or assumption | Evidence |
| --- | --- | --- |
| Body and wings | 37.57 m long, 35.80 m span, 3.95 m wide, 4.14 m tall, 12.45 m tailplane span | [Airbus AC, drawing 2-2-0](https://www.airbus.com/sites/default/files/2023-05/Airbus-techdata-AC-A320_0523.pdf#page=46) |
| Ground support | 7.59 m main track, 12.64 m wheelbase, 5.07 m nose-to-front axle, 3.80 m assumed datum above ramp | [Airbus dimensions and clearances](https://www.airbus.com/sites/default/files/2023-05/Airbus-techdata-AC-A320_0523.pdf#page=52) |
| Entry centers | 5.04 and 29.53 m from nose. Overwing exits at 14.43 and 15.28 m | [Airbus doors](https://www.airbus.com/sites/default/files/2023-05/Airbus-techdata-AC-A320_0523.pdf#page=75) |
| Eye reference | 2.41 m from nose, lateral offset 0.53 m, height 4.25 m above modeled ramp | [Airbus viewing angles](https://www.airbus.com/sites/default/files/2023-05/Airbus-techdata-AC-A320_0523.pdf#page=194) |
| LEAP-1A26 | 78-inch fan, two 120.64 kN static ratings. No thrust lapse table | [Safran](https://www.safran-group.com/products-services/leap-1a-new-generation-engine-single-aisle-commercial-jets) and [EASA E.110](https://www.easa.europa.eu/en/downloads/20086/en#page=9) |
| Mass model | 48 t baseline and 19 t LiquidFuel. A test configuration below the 79 t certified maximum | [EASA A.064](https://www.easa.europa.eu/en/downloads/16507/en#page=47) |
| Furnishings | Representative 174-seat cabin. Seat width, armrests and exit rows fitted to the available space | [Airbus cross section](https://www.airbus.com/sites/default/files/2023-05/Airbus-techdata-AC-A320_0523.pdf#page=67) |

External references include [an Azores aircraft](https://www.tourmag.com/J-ai-teste-pour-vous-la-liaison-Sao-Miguel-Acores-Paris-CDG-avec-Azores-Airlines_a127608.html), [a three-quarter nose view](https://www.airporthaber2.com/havacilik-haberleri/cinden-airbusa-buyuk-a320neo-siparisleri.html), [a real A320neo flight deck](https://commons.wikimedia.org/wiki/File:CockpitA320Neo.jpg), [the Air Astana delivery gallery](https://aviationweek.com/gallery-air-astana-takes-first-a320neo) and [CFM engine drawings](https://www.cfmaeroengines.com/wp-content/uploads/2017/09/Brochure_LEAPfiches_2017.pdf#page=18). The exterior, switch markings and interior were created for this project. No reference photo or game character mesh is included.

### Inspection and regression checks

The deck review used [a 737 MAX 9 flight deck](https://www.jetphotos.com/photo/10406254), [Airbus window equipment guidance](https://safetyfirst.airbus.com/use-of-non-certified-equipment-on-cockpit-windows/) and [Safran gear photography](https://www.safran-group.com/sites/default/files/crops/manual_crop_113_55/public/node/2265081/img/original/SAF2024_0461864.jpg?itok=4SvLSGqw). The tiller, side fittings, pedals and some overhead groups are static. The working control list is smaller than the set of modeled controls.

- Built the .NET Framework plugin against local KSP references. Ran ModelTests, GuidanceTests and LinkTests. The CPU cases include 174 A320 and 178 MAX passenger positions, transfers from larger seat maps, walking the forward ramp in both directions, interlocks, loads and actuation. Guidance passed 36 MAX and 16 A320 reduced-order trials plus 18 fault cases. Optional mod checks use test doubles.
- The Unity 2019.4 test scene uses the same geometry code. The A320 measured 37.573 m long and 35.800 m wide, with 0.477 m clearance at each inlet. The exterior nose comparison, with and without the cockpit active, found no changed pixels above the difference threshold at one fixed viewing angle. Both airframes have a 12-scheme paint chart. A stable mesh count was checked during paint selection.
- Independent review caught a moving upper side-stay pin, early loss of the Airbus main wheels, a stale native appearance refresh index and the Airbus seat-capacity mismatch. The side stay now folds between fixed and moving bearings. Both airframes have a cut nose-wheel opening and a lined well. Main-wheel bay internals and hydraulic behavior are still approximations.
- During suspension tests the two moving torque links closed to within 0.1 mm in 57 poses per aircraft. The 81-position retraction sweeps check the side-stay bearings and knee at each step. The A320 test also checks the forward nose doors at both endpoints and samples actual tyre mesh heights just before stow. These are kinematic checks. Full swept-volume collision testing remains open.
- The ZIP was extracted into a clean temporary directory with a single GameData/ReVehicles tree. Synthetic tests rejected a doubled GameData folder, an extra top-level file, missing part configs, an extra outer folder, traversal, mismatched DLL data and a duplicate entry. Download the install ZIP attached to the release. GitHub generates separate source archives.

### Unity mesh inventory

| Aircraft | Exterior | Entire cabin visible | Forward view | Distant |
| --- | ---: | ---: | ---: | ---: |
| 737 MAX 9 | 424,236 / 276 | 809,340 / 373 | 540,400 / 353 | 2,924 / 12 |
| A320neo | 380,696 / 335 | 787,282 / 424 | 508,314 / 407 | 3,548 / 11 |

Entries are triangles / renderer submeshes in the studio, prior to camera culling. They do not predict frame rate. The higher-detail models use a shared palette for static finishes. Displays, dynamic lights, livery, metal and textured cockpit parts retain separate materials. Suspension pin tests used 0.1 mm tolerance. Both Airbus main tyre minima measured -1.450 m in the local frame at 1/80 extension against a -1.600 m test limit. The test checks vertical position only. The full wheel and door swept clearances still need inspection.

### Open acceptance items

This build is an engineering preview. A320neo structures and moving surfaces use engineering fits. The PFD and navigation data share the common instrument atlas. MCDUs support a limited ATC request display. Engine masters, guidance and the flight-control response use common simulation logic. Hydraulic failures, full ECAM logic, individual thrust management, slats-only selection, managed navigation and automatic landing are outside the current implementation. No GPU benchmarks, KSP loading, runway operations, live appearance mods or in-game compatibility runs were performed on this host.

## 0.0.1-alpha.6 - Doors and high lift

The [737 MAX familiarization material](https://fliphtml5.com/cnmzq/cwxd/B737MAX_General_Fam._NT_Mar19/) and [Boeing airport planning drawings](https://www.boeing.com/content/dam/boeing/v2/airports/acaps/737MAX_RevK.pdf#page=46) informed the flap schedule and door layout. The detents are labels. Actuator speed, linkage curves, blade angles and opening clearances are estimates. The leading-edge devices use intermediate slat travel through position 25 and full travel at 30 and 40. Automatic load relief, hydraulic failures, automatic slat extension and pressure sensing remain unmodeled.

CPU tests exercise the 16 door masks, individual commands, service interlocks, legacy saves and all nine flap positions. Unity 2019.4.18f1c1 rendered 25 views. The exterior measured 388496 triangles, the empty interior and exterior 691304, the forward cockpit view 477332 and the distant shell 3132. The editor sweep samples the four leaves at 404 poses and checks that uncommanded leaves stay still. This does not validate every hinge clearance. Repeat in KSP with a moving aircraft, interrupted travel and a saved open door.

## 0.0.1-alpha.5 - Cockpit, interior and atmosphere

The cockpit was compared with the [N27509 flight deck](https://www.jetphotos.com/photo/10406254) and [N37513 cockpit overview](https://www.jetphotos.com/photo/9804124). The [MAX training device](https://flightdecksolutions.com/our-fleet/B737MAX) provided additional context for switch groupings. Cabin references include [Alaska first class](https://news.alaskaair.com/images-videos/first-class-cabin-max-2/), [economy seatbacks](https://www.sanspotter.com/alaska-airlines-737-max-9-economy/) and a [737 galley](https://commons.wikimedia.org/wiki/File:UIA_B737_Galley_(1).jpg). The furnishings, 178-seat layout, abbreviated panel and utility row are original approximations. The galley equipment and exact switches vary by operator.

The [LEAP-1B specifications](https://www.safran-group.com/products-services/leap-1b-new-generation-engine-single-aisle-commercial-jets) set the fan diameter at 69 inches. The inlet and spinner were compared with [GE's United powerplant photographs](https://www.ge.com/news/reports/this-idea-is-fly-the-story-of-the-first-passenger-flight-using-only-sustainable-aviation) and an [inlet inspection photograph](https://aviationweek.com/sites/default/files/styles/crop_freeform/public/2023-08/boeing_737_nacelle_sean_broderickawst.jpg?itok=TICl89Fk). The lower nacelle contour, blade sweep and pylon stations are visual estimates. The fan disc and throat remain circular.

Unity 2019.4.18f1c1 rendered 24 studio views on the Microsoft Basic Render Driver. The two modeled nacelles each measured 0.496 m above the static studio ramp, including the latch rail. This is a mesh measurement at neutral gear compression. The two circular fans measure 1.7526 m across. The test checks the crown, lower shoulder, ground clearance, taxi light interlock, gear sweep, wingtip travel and livery changes. The studio uses a sky and ramp reflection cubemap. KSP supplies its own lighting.

| Visible geometry | Meshes | Triangles | Submeshes |
| --- | ---: | ---: | ---: |
| Exterior | 87 | 382360 | 261 |
| Distant shell | 2 | 3132 | 12 |
| Unoccupied interior and exterior | 109 | 685168 | 411 |
| Forward flight deck | 106 | 471196 | 364 |

These counts do not measure GPU time. Recheck cabin camera cost and memory after repeated entries with a large crew.

The Unity captures have no crew. The game supplies the character meshes. The runtime path checks for a matching live Kerbal, then uses the native Spawn delegate on a separate appearance record if no live model is bound. It samples enabled mesh and skinned renderers, shared materials and property blocks. The optional [TextureReplacer hook](https://github.com/ducakar/TextureReplacer/blob/v4.5.3/TextureReplacer/Personaliser.cs#L76-L79) applies only to isolated appearances. Validate both pilot seats, EVA gaps, transfers, default and expansion suits, missing assets, a replaced head and suit, portrait registration, unloading and repeated entry with a populated manifest in KSP. No stock INTERNAL is bundled. The view has no live facial animation. No model is synthesized when a source is missing.

The on-screen flight limits now distinguish ground speed from air-relative velocity. The guidance harness exercises 36 reduced-order trials and 18 protection scenarios, including crosswinds, vertical wind and manual takeover. These coordinated-turn tests do not predict wheel contact or certify approach speeds.

The [FAR Maxwell 0.17.0.0 release](https://github.com/KSPModStewards/Ferram-Aerospace-Research/releases/tag/v0.17.0.0_Maxwell) was inspected for modifier use on drag, lift and torque. Its wind sampler uses the rigid body position. Older releases with unguarded force ratios are outside the tested interface target. FAR may attach additional helper modules through its own patches. This aircraft retains its own aerodynamic model and masks the duplicate FAR voxel-body load. FAR editor output omits the custom loads.

ReAtmo 1.5.13 only supplies observed load data when the active craft matches. The adapter now checks how many stations were replaced and subtracts at most the observed opposing body load, capped at the baseline parasite drag. Wind-only deltas never receive this credit. With both plugins installed, the optional local wind path requires the original FAR wind dispatcher, active ReAtmo wind and vessel settings, and no parallel ReAtmo force calculation. It follows ReAtmo's own vessel sampling for the current body and time. This path is off by default. Reflection depends on these versions and fails back to the FAR wind API on a schema mismatch. No shared provider is replaced.

Run the four installation combinations on a KSP test host. Check a parked cold start, a headwind, a strong crosswind, a custom FAR provider returning zero, switching vessels and removing the controller. Verify air-source text, controllability and modifier cleanup. Check entrance from ReCam, exit before opening ReCivil, right-click versus drag, parking interlocks, and cockpit lighting at night. These runtime checks are pending. The assembly inspections, adapter doubles and editor scenes do not substitute for KSP qualification.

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
