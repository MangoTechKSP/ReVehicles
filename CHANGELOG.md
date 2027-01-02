# Change log

## 0.1.2-alpha.32 - Landing gear bays and 747 wings

- Refit the 757, 767 and 777 main and nose bays. Match the doors to the belly contours, open paired leaves out of the way of the struts and close the main bays after extension.
- Fit the 787 and A330 wheel wells to their wing roots. Recess the well roofs and clear the stowed nose wheels. Correct A380 gear bay openings and make the body gear retract rearwards.
- Extend shaped main wheel bays across the A320 family, seal the strut fairing edges and pair the 747-8 brace anchors with the stretched airframe. Keep the open outer wheel faces on the 737.
- Form the 747 leading edge around fixed nose skins and deploy the Krueger panels from below. Join the fixed spar skins through wing flex and close the structure behind the spoilers. Shape the A380 spar nose behind the slats.
- Add CKAN metadata for KSP 1.12.5 with ReCam as a required dependency.

## 0.1.2-alpha.31 - Concorde gear and cockpit clipping (local build)

- Fit the Concorde main wheel wells, doors and fairings to the swept wing. The main doors reseat after extension and the linked secondary doors follow the struts.
- Release the gear lever interlock after lift-off even if the stock landed state lingers. Retain the lock while the wheels or aircraft have ground support.
- Keep the cockpit near clip on the stock flight camera when Physics Range Extender updates it. Restore the external setting on exit.

## 0.1.2-alpha.30 - Fleet cockpit and cabin fit (local build)

- Correct the selectable positions of controls across the fleet. Track moving 737 overhead switches and A380 light controls, refit the 757 and 767 overheads, and give the 777 and 767 pilots a clearer line of sight.
- Close gaps around cockpit liners, window surrounds, the 787 plug doors and the A380 rear stairs. Keep the A380 fin root above the stairwell.
- Restore seat pitch ahead of the 757-300 overwing exits. Level the A330 passenger deck and keep outboard seats inside the taper of the A380. Allow for the 747 flight deck crown when fitting crew.
- Refit rear service compartments, supports for personal screens, stairwell trim and table pivots. Test control selection against the rendered meshes, the cabin envelope with equipment open and closed, and occupied seats on all 32 aircraft.

## 0.1.2-alpha.29 - Flight camera, persistent cabins and Concorde (local build)

- Use the existing KSP flight camera for the C-key view. Preserve screen resolution, synchronize scaled-space zoom and restore the external camera on exit.
- Keep the fitted cabin in view through the windows in flight, the SPH and the VAB. Read crew assignments in both scenes and remove the proximity and nearest-seat limits.
- Align control selection with the camera and moving grips. Drag a control column from the hub or either hand grip. The throttle follows the projected lever travel.
- Refit Concorde's main instrument and overhead panels, engineer switches, quadrant, seats, tables, overhead bins, service panels, windows and galleys. Fit the nose collar, visor, wheel wells and sequenced gear doors to the surrounding skin.
- Revise Concorde's inlet recovery, reheat thrust and drag through the transonic range. Add regression tests for acceleration, cabin fit, switch positions, nose travel and gear clearance.

## 0.1.2-alpha.28 - Fleet nose profiles and forward visibility

- Complete the family-by-family forebody pass after the Alpha 27 737 update. Refit the A320 family, 747, 757, 767, 777, 787, A330, A380 and Concorde noses using original geometry.
- Narrow center pillars on the 757, 767, 777, 787 and A330. Extend the A380 windshield to the centerline and raise both pilot views. Fit the forward liner inside the 757, Concorde and A380.
- Regenerate 32 catalogue meshes and add repeatable front, quarter, side and cabin-hidden comparison views.

## 0.1.2-alpha.27 - 737 flight deck and nose

- Move both eyes back 181 mm, widen the normal field of view and center the overhead view ahead of the door. Fit a paneled windshield header, vents, handles and lighting.
- Add 77 selectable overhead controls per 737, animated in one shared mesh. Link the engine selectors, exterior lights, call chime and separate wipers. Show local power, hydraulic, bleed and temperature feedback.
- Rebuild the 737 radome profile, rear window corners, gaskets, center post and wiper assemblies across ten variants.

## 0.1.2-alpha.26 - 777 boarding

- Fit covered 27-step mobile stairs at the left forward passenger door of both 777 variants. Stop the cabin ledge at the door frames. Narrow the central 777-200ER galley by one cart position and move the front footrest shells and screens back to clear the passage.
- Add a working port forward lavatory. Fit a blue splashback, contrasting cabinet, mirror light strips and towel dispenser. Keep the lid, faucet, soap, towels, waste, flush, occupancy and folding door controls.
- Extend the Chinese and English walkthrough notes and offline door clearance tests.

## 0.1.2-alpha.25 - Gear and door linkages

- Fix sideways torque links on the 757, 767, 777 and 787. Use rigid forks and move the pins with the sliding oleo. Allow for the 787-10 truck's stow angle.
- Align retraction rams and the 777-300ER semi-lever actuator. Add pipework, clamps and recessed tread grooves. Detail the 787 wheel hubs, brakes and nose light carrier. Wheel forces and the ground retraction guard are unchanged.
- Keep the 777 crank connected to both carriers as the plug door rises, rotates and slides. Check all eight 777-200ER and ten 777-300ER passenger doors.

## 0.1.2-alpha.24 - 787 boarding and forward lavatory

- Add walkable covered stairs at 1L on the 787-8, 787-9 and 787-10. Fit 24 steps, a translucent canopy and apron controls. Keep the door open while the walker is outside.
- Fit the forward port lavatory with an interactive folding door, mirror and fixtures. Clear the path between the room and the crew seat. Extend the in-game tutorial in English and Chinese.
- Replace sideways 787 door links with two fixed-length arms. Track the pin on the moving door and test all eight doors on each model.

## 0.1.2-alpha.23 - MAX 9 lavatory and fleet seating

- Fit a working forward lavatory between 1L and the flight deck on the 737 MAX 9. Keep the starboard galley and all 178 passenger seats. Add a folding door, a clearance guard, an occupancy sign and instructions in Chinese and English.
- Animate the lid, timed tap, soap pump, towel and waste flap. Add a guarded flush cycle with an original positional vacuum sound. Render the mirror from the observer's reflected position when in use.
- Add a fleet seat test. Every new seating action still triggers its cushion sound without prerequisites. Re-selecting the current pilot camera remains silent.

## 0.1.2-alpha.22 - MAX 9 boarding and shared stair safeguards

- Add a walkable 1L route and 15-step mobile stairs to the 737 MAX 9. Add English and Chinese disembarkation instructions to both supported tutorials.
- Give Concorde and the MAX 9 separate profiles for stair height, threshold and landing position. Protect the full landing from door closure. Block EVA after a close request and return the observer to the cabin if service is lost.
- Add non-slip treads, platform trim, bracing and stabilizers. Hide the mobile stair on the distant model while retaining its service state.

## 0.1.2-alpha.21 - Dreamliner electronic windows

- Rebuild the 787-8, 787-9 and 787-10 passenger window reveals and circular dimmers. Each switch has an arc of five indicators. The glass fades to a near-black tint with no mechanical blind.
- Show the selected tint outside the near aircraft even when the passenger interior is hidden. Keep the windshield and both HUD combiners independent.
- Preserve existing per-pane settings. Batch the glass and indicators on a shared texture and stop uploads at rest. Add English and Chinese controls for cabin-wide changes.

## 0.1.2-alpha.20 - Concorde cabin and passenger stairs

- Add working washroom doors, occupancy flags, moving lids, timed taps and an interactive galley drawer on Concorde. Move fixed partitions away from the exits and keep the upper wing root outside the cabin lining.
- Add an interior route through Concorde 1L, a mobile stair, a crew selector and a guarded call to stock EVA. KSP handles the crew roster. Other doors retain their existing functions.
- Play a short whoopee-cushion sound on each new flight-deck or passenger seating action across the fleet. Re-selecting the same camera does not replay it. Sound follows the ship volume.

## 0.1.2-alpha.19 - Concorde steering and nose gear

- Add progressive low-speed tiller control to Concorde. Keep short steering taps in the pedal range. Show nose-wheel angle and braking state in the ground display.
- Build a separate nose-wheel pair, recessed hubs, steering cylinders, braces, hoses, tow fork and articulating torque links. Match the doors to the belly curve. Move the front and rear doors separately.
- Use actual steering angles in Unity taxi tests and check turn direction, brake hold, wheel support and a second start.

## 0.1.2-alpha.18 - Concorde cold start and takeoff checks

- Check delivered throttle and actual reheat before prompting for rotation. Prevent a long pause from expiring the takeoff display. Recheck landing-gear locks before suggesting retraction.
- Share cold-start input checks across the part menu, tutorial and action group. Cancel any captured cockpit lever drag when the cold start succeeds.
- Recover excessive aft trim in a parked Concorde save. Keep the same total LiquidFuel, limit the initial aft allocation and pump the remaining trim forward in AUTO. Show the remaining transfer time. Airborne loads retain their trim selection.

## 0.1.2-alpha.17 - Concorde takeoff controls and rotation

- Restore Concorde pitch response during the takeoff roll. Short repeated pitch inputs previously failed to unload the nose on heavier departures. Ease the elevons earlier near the tail roller limit.
- Add a pilot-selected 5° nose and four-engine reheat setup in the tutorial, part menu and flight panel. The setup leaves throttle and brakes alone. Individual cockpit switches still work.
- Show mass, nose position, armed or active reheats and weight-based rotation advice in English and Chinese. Wait for continuous positive climb before showing the gear cue.

## 0.1.2-alpha.16 - Concorde runway tutorial and 737 main gear

- Show Concorde guidance before ignition and after a refused stage. Keep the ground controls and live readout visible while scrolling the first tutorial page. English and Chinese labels are included.
- Fit open main wheel wells to the 737-600, -700, -800, -900ER, MAX 8 and MAX 9. Update tyre dimensions, the moving panels, trunnion mounts, torque links and hydraulic runs. The outboard faces remain visible on retraction.
- Decelerate the main wheels on retraction and the nose pair near the snubbers. Avoid repeated suspension and trunnion updates on unchanged poses.

## 0.1.2-alpha.15 - Concorde departure and runway controls

- Give Concorde a separate starter curve, idle thrust and four-engine progress display. Add a pilot-operated brake release with 15% taxi power and a bilingual first-departure guide.
- Check available fuel and air before ignition. Explain recovery after a refused stage. Keep stock brake and throttle settings when staging.
- Prevent KSP from anchoring a parked airliner on its own wheel contacts. Retry ground-state handoff after an overlapping collision clears. Preserve actual belly and deck contact.
- Keep captured lever drags alive over the toolbar. Restore the seat before switching from gear view to power controls. Give a physical throttle priority from the first sample.
- Limit cockpit hint work to 12 sight checks per repaint and reuse switch bounds. Keep controls available outside the tutorial window.
- Account for pitch inertia in Concorde nose damping. Match reverse recovery to engine idle. Keep the two outboard A380 engines at idle with reverse selected.

## 0.1.2-alpha.14 - Landing gear controls

- Capture the wheel-shaped grip on press and track it until release. Support a tap, a directional pull, cancellation and interrupted input. Add a dedicated view from either pilot seat and make the MAX grip visible above the bottom bar in the default test view.
- Give the handle limited movement and spring return against the ground lock. Explain blocked retraction and display actual motion in English and Chinese. Keep wheel position and the selected detent independent.
- Use the direction of stock Gear actions. Restore the indicator after rejected commands without redispatching the action. Preserve custom group toggles.
- Correct reversed travel on the 757, 767, 777 and A330. Move the 767 and 777 gear views clear of the wheel and keypad.
- Handle a quick release between frames on the flap, speed brake and throttle controls. Continue yielding to physical throttle input and KSP throttle bindings.

## 0.1.2-alpha.13 - Takeoff flap presets

- Set takeoff flaps on new aircraft. Select 5 on the 737, 10 on the 747, 15 on the 757, 767, 777 and 787, and CONF 2 on Airbus models. The A321XLR uses the departure schedule. Concorde retains its flapless configuration.
- Preserve saved lever settings, including flaps up. Keep lever selection independent of engine staging, shortcuts and in-flight restarts.
- Add keyboard-style departure tests with the full collision shapes, an unbraked start and full power. Check the runway used and 30 seconds of sustained climb. See the [comparison](docs/validation.md) with the previous clean configuration.

## 0.1.2-alpha.12 - Takeoff and landing

- Reduce initial landing loads on short aircraft by phasing in hydraulic damping as each tyre compresses. Add end-of-travel resistance on Concorde. Retain parking friction and reduce braking force at speed.
- Ease aft elevator demand as the aircraft approaches its ground pitch envelope or rotation rate rises. Restore normal response progressively after liftoff. The control law uses aerodynamic moments and leaves the rigidbody free.
- Share collision hulls, aerodynamic forces and pitch moments between the plugin and the offline physics tests. Exercise actual aircraft mass and fuel settings, spool and thrust curves, 787-10 bogie movement, takeoff and retraction, climbing turns, touchdown and stopping. See [validation](docs/validation.md) for coverage and limitations.

## 0.1.2-alpha.11 - Runway stability and cold start

- Hold placement supports through unpack until the body is ready. Use current rigidbody motion with floating-frame correction. Check inertia along the actual model axes. Limit strut rebound and wheel impulses using aircraft mass and the physics step. Allow nose-wheel loading under braking and apply holding friction at low speed.
- Size the pitch moment against the main gear lever arm at low speed. Keep the same trim ratio and taper authority with dynamic pressure. Add a standalone Unity runway test with 32 departure scenarios and 96 ground stability cases.
- Add One-click cold start, start and stop actions, visible engine state, fan speed, signed net thrust and gear load. The ground shortcut sets brakes and idle before requesting ignition. Normal staging remains independent.
- Separate the windscreen draws from the shell. The interior camera omits those faces during its render. Raise the Concorde pilot eye, reduce the initial downward look and keep the five-degree nose available from cold start.
- Add per-engine hot cores and exhaust wakes. Retain Concorde reheat. The effects ship with the single controller and require no extra plugins.
- Add 787 centre stands, ten flap detents, alternate trim, translating GEnx reversers, a pair of keyboard stations, VHF tuning and memory, overhead lights, new focus views and HUD lettering.

[Runway test results and limits](docs/validation.md) · [Pending KSP acceptance](docs/flight-acceptance.md)

## 0.1.2-alpha.10 - 777 control stands and reversers

- Rebuild the two 777 stands with shaped main and reverse grips, dark thrust disconnects, individual fuel controls, a rising parking brake handle, alternate pitch trim and two guarded cutouts.
- Add a centred pedestal view for both pilot seats, a seven-position flap track and a four-position speed brake with landing deployment. Update cockpit indications and the English and Simplified Chinese tutorials.
- Fit moving bypass sleeves, fixed cascades, hinged blockers, overlapping inner barrels and recessed turbine outlets to the PW4090 and GE90-115B. Reverse requires both mains, idle levers, manual control and available engines.
- Keep forward levers at idle through reverse recovery. Respond to the pilot's forward command when stowing automatic ground spoilers. Preserve automatic deployment in new 737 and 777 saves.

See the [illustrated 777 controls](docs/777-stand.md) and [editor test results](docs/validation.md). Live KSP testing is pending.

## 0.1.2-alpha.9 - Widebody flight deck controls

- Add spring return, moving legends and annunciators, tactile encoder turns and paired release buttons to the A380, A330 and both 777 variants. Batch keys by mesh and move one group only during travel.
- Rebuild both Airbus sidestick grips with contoured shells, boots and inset thumb buttons. Link all 80 A380 sliding keyboard keys and seven overhead lighting toggles to their physical controls.
- Focus the FCU or MCP from either pilot seat and add a separate A380 lighting view. Expand the English and Simplified Chinese tutorials.
- Preserve the last commanded power at automatic thrust release and fuel interlocks while respecting vessel ownership, input locks and newer commands. Correct the 777 thrust disconnect below ARM.

See the [illustrated guide](docs/widebody-controls.md) and [test scope](docs/validation.md). Game flight checks remain pending.

## 0.1.2-alpha.8 - 737 control wheels and pedestal

- Rework control wheels across the 737 family with paired trim switches, moving disconnect buttons, revised horn contours, dark enamel and checklist clips. Distinguish the yoke disconnect from the button on the mode panel.
- Follow the moving flap, speedbrake and gear grips with the pointer. Drag along the projected gate from either pilot seat. Lever position shows the command while the surfaces and gear follow their own travel.
- Improve clearance between the JT8D reverse handles and the raised flap grip. Route the 737-200 tower request to both CDU 6R keys.
- Add an armed landing speedbrake, flight and ground limits, go-around cancellation and reverse power handling. The 900ER keeps a lower limit with flaps stowed.
- Add English and Chinese tutorial text and an [illustrated control guide](docs/737-wheel.md).

## 0.1.2-alpha.7 - 737 MAX flight controls

- Replace the six broad MCP click areas with 17 individually controlled selectors, switches and buttons. Add eight EFIS controls per pilot, two moving autothrottle disconnects and a seated view of the mode panel.
- Support preselection, individual flight director switches, IAS and Mach changes, two CMD buttons sharing the same guidance law, the vertical speed wheel, altitude capture and a latching disengage bar.
- Use local air data and wind to convert MCP speed targets. Keep automatic power separate from steering guidance, show rate and speed limits, and retain an established MAX hold when the same active vessel enters map view.
- Add repeat on held MAX dials, an 18-degree close view for inspection and English and Chinese help. Read the [operations guide](docs/max-controls.md) for the available controls and omitted systems.

## 0.1.2-alpha.6 - Concorde cockpit and power controls

- Rebuild Concorde's pedestal with a shared throttle shaft, moving reverse triggers, separate reheat paddles, THROT lamp tests, three-axis trim and parking brake. Move the four HP valve switches to the aft overhead. Support individual starts and shutdowns from cold.
- Add movable AP and AT channel keys, pressable mode buttons and rotary selectors. Preserve current thrust on an automatic exit while the pilot has input authority. Clear AFCS channels on vessel change.
- Add independent extension and power for both wing landing lights. Move the projectors with the lamp heads and supply the same poses to the cloud interface. Animate the gear selector and neutral control independently of gear travel.
- Replace block lettering in the cockpit engraving path. Add twenty calibrated engine pointers and one shared dynamic mesh for sixteen drum windows. N2 and EGT are model estimates.
- Separate tyre overspeed from signed wheel speeds for reverse interlocks. Apply the reverser state to asymmetric Concorde and A330 yaw torque. Check the fastest engine on deployment and recovery.
- Expand the English and Chinese tutorial and add an [illustrated Concorde guide](docs/concorde-controls.md). The [KSP flight matrix](docs/flight-acceptance.md) is still pending.

## 0.1.2-alpha.5 - Fly from the cockpit

- Add draggable wheel grips, sidesticks and linked thrust handles to 32 aircraft. Hand back steering on release, preserve the new stock throttle setting and respect the active pilot station and input locks.
- Add a pilot-seat shortcut for the thrust levers, steering grip and forward view. Place the sound of each cockpit click relative to the pilot.
- Pivot 737 and Concorde columns at the base, correct 747 pitch travel, separate wheel roll from pitch and keep the inactive Airbus sidestick neutral.
- Connect the MAX 8 and MAX 9 start levers to separate fan speeds, fuel cutoff, one-engine yaw and instrumentation. Add moving parking brake, pitch trim wheels and an interlocked pair of reverse levers with translating sleeves and visible cascades.
- Raise the 757 fuel and radio keys above the pedestal. Animate the common utility switches.
- See the [control guide](docs/flight-controls.md) and [pending in-game checks](docs/flight-acceptance.md).

## 0.1.2-alpha.4 - Cockpit input, staging and Concorde powerplant

- Use KSP's camera mode binding to enter a full-screen captain view and return to external flight. Preserve separate walk controls and add wheel zoom.
- Register the aircraft controller for KSP staging. Start the engines when the assigned stage activates and protect a running engine from repeated starts.
- Put the A330 paired reverser command on both moving throttle latches. Replace through-wall text on Concorde with a shared depth-tested readout atlas.
- Match a press and release to the same control and camera state. Resolve overlapping pick volumes using the nearest panel and projected control centres. Add optional on-screen control markers.
- Add cockpit glazing with a close-range interior, depth-tested Concorde displays, Chinese and English part catalogue entries and session language switching.
- Treat the package as a sandbox preview. [In-game checks](docs/flight-acceptance.md) are pending.
- Rebuild the production Olympus installation with swept rectangular inlets, shared nacelle shoulders, four recessed primary nozzles and eight moving secondary buckets.
- Keep the rigid exhaust edges forward of the wing trailing edge throughout the bucket travel. Split the elevons around a fixed bridge over each nacelle pair.
- Anchor intake, jet and reheat audio at the revised stations. Align the engine contact boxes, distant shell, catalogue mesh and reheat plumes with the detailed model.
- Use the published low-speed and supersonic secondary nozzle settings. Limit the inboard and outboard elevon travel separately.

## 0.1.2-alpha.3 - Editor hotfix and Boeing 777 pilot stations

- Allow all 32 airliners as first parts. Enable stack and surface placement and allow part overlap.
- Ship one correctly scaled catalogue mesh per airliner, using one shared paint palette. Remove the stock fuselage placeholder.
- Add a forward and aft payload node per aircraft and an editor-only **Toggle cargo loading view** in the part menu.

- Raise the glareshield and separate the left and right navigation displays. Add a control panel, pressure and minimums knobs, individual display selectors, cue bars, a standby compass and an upper engine display specific to each powerplant.
- Equip both stations with working CDU entries and radio transfer controls. Move the throttle quadrant aft and add the lower systems display.
- Connect two electrical buses, the auxiliary unit, hydraulic supplies, engine feeds, crossfeed, bleed, cabin altitude, exterior lighting and annunciator testing. Retain one part and one controller per aircraft.
- Fill the gaps between the roof lining and the overhead. Add moving selectors, recessed fasteners, alert acknowledgement and a separate standby display surround.
- Add the percent glyph to the instrument font and correct the display of APU and hydraulic values. See the [777 guide](docs/777-flight-deck.md) for supported functions.

## 0.1.2-alpha.2 - A330-300 pilot stations and overhead

- Build a new FCU with target capture, a climb limit, two AP selectors and independent manual throttle selection.
- Equip both pilots with pressure, display reference, format, scale and stopwatch controls. Add twin MCDUs with a shared flight entry, independent scratchpads and six-digit VHF transfers.
- Model APU startup, auxiliary fuel draw, electrical generation, bleed air, cabin pressure, hydraulic availability, pump redundancy, crossfeed and guarded engine isolation. Show the selected systems on the lower ECAM.
- Separate the reverse control from the moving sidestick and give the pedestal fixed horizontal controls. Keep the display layers on one shared texture.
- Correct the A380 stowage count in the overview. See the [A330 guide](docs/A330-300.md) for the supported functions and remaining simulation limits.

## 0.1.2-alpha.1 - Flight deck finishes and Dreamliner guidance

- Raised the 757 and 767 glareshields clear of the upper displays. Connected target capture keys and shared annunciators to the simulated flight state.
- Give the fleet low-gloss cockpit coatings, fine-grained panels, recessed hardware and fluted knobs. Keep passenger trim, warning colours, seat textiles and the original Concorde palette separate.
- Fit the 787 lower glass rim to the photographed curvature. Share its profile with the projected symbology, widen the partial compass rose and rake the windshield post with its insert, seals and recessed screws.
- Rebuild the 787 combiner and projection for each pilot. Add moving support arms, independent declutter and brightness controls, air data, a drift-sensitive flight path vector, guidance and approach, rollout and recovery cues.
- Add separate 787 EFIS selections, pressure and minimums references, navigation formats and status pages. Separate manual flight director cues from autopilot control authority.
- Separate wheel roll from column pitch and fixed pedal mounts across the 757, 767, 777 and 787. Revise the A330 footwells, windscreen trim, screen spacing and pilot eye height.
- Keep the existing single-part architecture and one top-level GameData directory. See the [HUD guide](docs/787-hud.md) and [validation notes](docs/validation.md) for simulation limits.

## 0.1.1-alpha.2 - A380 flight deck and double-deck cabin

- Rework the flight deck with independent pilot displays, two retractable keyboards, flight entry, radio controls, fifteen system pages, integral lighting, textured crew seats and separate engine masters.
- Couple electrical power, auxiliary generation and bleed, fuel feed, hydraulic pressure, cabin altitude, warnings and thrust control. Keep active alerts visible over checklists and lamp tests.
- Add 108 centre lockers, 358 folding tables, fittings for first-class places and 14 individually switched lamps. Enable the flight information screen at all 469 seats.
- Open and close each of the six upper-deck doors independently. Add fixed close controls at the exit jambs and align the forward stairs with the cabin centreline.
- Split passenger furnishings and table updates into smaller groups. Guard fractional powers at the ends of curved sections on the A380, A330, Concorde, 767, 777, 787, 737-200 and A321XLR. Add a geometry check covering all 32 types.
- Correct flight deck switch registration on the A380 and A330 and retain the A330 airspeed indication when ground speed differs.

## 0.1.1-alpha.1 - Airbus A380-841

- Add the A380-841 with four Trent 970-84 engines, reverse on the two inboard engines and spatial engine sound.
- Model the dual passenger decks, 469 labeled seats, 122 opening bins, front and aft stairs, 16 plug doors and escape slides.
- Add the eight flight display positions with selectable ECAM pages, dual pilot viewpoints, basic autopilot controls and a normally closed deck door.
- Couple elastic wings and independently controlled surfaces to aerodynamic load. Simulate the five gear assemblies, taxi steering and contact response.
- Add a separate distance mesh and build interior geometry on demand. Add a bilingual aircraft guide.

## 0.1.0-alpha.2 - Impact fragmentation, smoke and fire

- Scale tearing, crumpling and debris count with the contact location and impact speed. Give torn panels exposed alloy backs and irregular edges.
- Flex detached skin under airflow and secondary contacts. Strong contacts leave local dents as the elastic motion settles.
- Preserve wreckage mass and linear momentum. Let newly separated, overlapping collision hulls clear one another before enabling contact between them.
- Add ground dust and fine grit. A severe impact with fuel remaining and atmospheric oxygen can ignite up to two moving wreck sections, with wind-drifted smoke and embers.
- Keep active wreckage emitters and already emitted particles aligned with KSP floating-origin shifts. Standard part destruction events remain available to ReAtmo's optional volumetric explosion renderer.

## 0.1.0-alpha.1 - Concorde, spatial audio and crash physics

- Add production Concorde with the separate visor and four-position selector, ground droop and load-dependent rise, six elevons per wing and two rudders.
- Add four Olympus 593 engines with scheduled variable intakes, modeled reheat, TRA28 secondary nozzles, ground reverse and trim fuel transfer.
- Recreate the three flight deck stations with matte charcoal panels, a split glareshield, the four-column Olympus panel, independent cockpit flooding and dimmable warm instrument scales.
- Add the late-service British Airways cabin with 100 folding tables, 46 bins, six operable exits and a normally closed flight deck door.
- Initialize wing deformation with each aircraft's parked-load response.
- Link Concorde's split autopilot and autothrottle controls to heading, pitch, altitude, vertical speed, IAS and Mach modes. Model engineer controls for power, hydraulics, emergency generation and cabin pressure.
- Place the Olympus intake, exhaust and reheat sound layers at the four engines. Position interior warnings, switch clicks, door locks, actuators and impact audio at their sources.
- Accumulate local impact damage and degrade lift, drag and gear support. Generate temporary rigid-body wreckage on destruction with inherited velocity, angular velocity and collision geometry.

## 0.0.30-alpha.1 - Airbus A330-300

- Add the 63.67 m A330-323 WV052 with PW4168A engines, translating reverser sleeves, four-wheel main trucks and eight passenger exits.
- Implement the Airbus slat and flap schedule, elastic wing controls, high-speed outboard aileron response and longitudinal fuel trim.
- Add the 282-seat 3M3 walkthrough with 132 opening bins, interactive seat displays, a default-closed flight deck door and clickable ECAM pages.

## 0.0.29-alpha.1 - Boeing 787-10

- Add the stretched Dreamliner with GEnx-1B76 engines, a 28.88 m wheelbase and the 318-seat United 78J cabin.
- Model the semi-levered gear actuator and couple its tilt to the fore and aft wheel contacts during rotation, touchdown and stow.
- Add 164 saved window tints, 144 opening bins and eight deployable slides to the stretch.

## 0.0.28-alpha.1 - Boeing 787-8

- Add the short Boeing 787-8 with GEnx-1B70 engines, 243 passenger places, independent cabin dimming and eight deployable slides.
- Reshape the Dreamliner wheel bay leaves, update the main truck stow position and make the door swing symmetric.
- Add the 78H cabin guide, reference links and Unity previews.

## 0.0.27-alpha.1 - Boeing 787-9

- Add the 787-9 with GEnx-1B74/75 engines, an elastic composite wing, ten flap selector positions and four-wheel main bogies.
- Add a 257-seat cabin with 122 opening bins, clickable passenger screens, 140 individually saved window dimmers and eight independently serviced slides.
- Model five flight display surfaces, two radio panels in the EFB positions and separately folding HUD combiners with moving attitude symbology.

## 0.0.26-alpha.1 - Boeing 777-200ER

- Add the shorter 777-200ER with the 60.93 m wing, two PW4090 engines and 25.88 m wheelbase.
- Add 276 passenger positions in the United Polaris layout, with working seat screens, 112 opening overhead bins, four door pairs and eight deployable slides.
- Give the 777-200ER EPR indications and variant-specific fuel and gear modeling. Improve leading-edge shading and stow the inboard spoilers on the side of an open wing exit on both 777s.

## 0.0.25-alpha.1 - Boeing 777-300ER

- Add the 73.86 m 777-300ER with two GE90-115B engines, raked tips, individual high-lift surfaces and steerable six-wheel main trucks.
- Build the 212-seat four-class cabin with active seat screens, 72 sliding privacy panels, 118 opening bins and ten independently served exit doors. The two wing exits route their slides along the trailing edge.
- Add a separate interactive flight deck with independently gated lights and fuel switches. Keep the twelve paint options, the low-detail exterior mesh and eligible ReAtmo cloud light samples.

## 0.0.24-alpha.1 - Boeing 767-200ER

- Add the 48.51 m 767-200ER with CF6-80C2B4F engines, original flush wingtips and the 19.69 m wheelbase.
- Add the 174-seat BusinessFirst and economy cabin with 70 opening overhead bins, working seat screens and six independent emergency slides.
- Refit the 767 family's inner windshield liner and instrument panel finishes. Retain the twelve paints, openable deck door, wing deformation, per-side hatch override and optional lighting receiver integration.

## 0.0.23-alpha.1 - Boeing 767-300ER

- Add the 54.94 m Boeing 767-300ER with a 50.88 m installed span, two CF6-80C2B6F engines and ten wheels on three articulated gear units.
- Add a dual-aisle 216-seat cabin, four galleys, six lavatories, 84 opening bins, working seat screens and a separate clickable flight deck.
- Add eight individual exits with overhead main doors and six deployable slides. Each wing shares one slide between its two hatches.
- Add type-specific airspeed limits, outboard aileron lockout, winglet speedbrake load relief, high-lift motion, airport dimensions and light placement. Retain twelve selectable paints and distance-based rendering. See the [aircraft guide](docs/767-300ER.md).

## 0.0.22-alpha.1 - Boeing 757-300

- Add the 54.43 m 757-300 with PW2043 engines, 22.35 m wheelbase and a retractable tail skid with modeled ground contact and a service action.
- Build the 234-seat cabin, five lavatories, three galley positions, 56 moving overhead bins and 234 passenger screens. Fit twelve exits and ten slide assemblies, including one shared off-wing slide per side.
- Correct wheel diameters, axle spacing and dual-wheel tracks on both 757 variants using Boeing's footprint drawing.
- Retain single-part flight controls, bendable wings, twelve paints, distance-based rendering and ReAtmo light submission. See the [aircraft guide](docs/757-300.md) for operating details and limitations.

## 0.0.21-alpha.1 - Boeing 757-200

- Add the 757-200 with PW2037 engines, blended winglets, two-axle main trucks, dedicated flight deck, independent fuel switches and two N1 indications.
- Model 193 passenger seats and screens, 50 overhead compartments, eight exterior doors and eight emergency slides. Explore the cabin and select a seat. Use the hinged cockpit door from either side.
- Fit moving slats, Fowler flaps, primary control surfaces and load-dependent wing flex. Supply exterior lamps to the optional ReAtmo receiver.
- Include the 757-specific bilingual guide, 12 paint schemes and distant geometry. See the [aircraft guide](docs/757-200.md) and [verification record](docs/validation.md) for the preview limits.

## 0.0.20-alpha.1 - Boeing 747-8 Intercontinental

- Add the 747-8 passenger airframe with extended main and upper decks, revised door stations, raked tips, double- and single-slotted Fowler flaps and four GEnx-2B67 engines. The 18-blade fans and serrated exhausts use dedicated geometry.
- Explore a four-class, 364-seat cabin with 126 overhead bins, 364 seat screens, a walkable stairway and an operable flight deck door. Ten main-deck exits have deployable slides.
- Reuse the single controller, four-spool engine controls, elastic wings, ground service panel and twelve paint schemes. Apply the variant's axle positions, thrust rating, mass and fuel reference.
- Verify both 747 variants and the earlier fleet in Unity and .NET harnesses. See the test record for coverage and unfinished in-game validation.

## 0.0.19-alpha.2 - Moving bins, fabric and aircraft lighting

- Open overhead bins on all 19 aircraft. Both MAX models have pivoting buckets. The other single-aisle layouts use lifting lids, fixed shelves and articulated supports. Bags appear on demand. The 747 retains distinct nose, main, centre and upper bins.
- Add a shared twill and normal map to selected seat cushions and baggage. Map the side strip by distance around the cushion to preserve yarn scale at the edges.
- Move 747 runway turnoff beams to the nose gear, angle them 65 degrees outboard and require ground contact for taxi and turnoff lights. Reduce airborne gear-up landing intensity. Move MAX taxi lighting to the wing roots and Airbus turnoff lighting to the nose gear.
- Separate the wing and tail strobes from the upper and lower red beacons. Add emergency sill lighting to deployed slides. Verify the optional light feed against ReAtmo 1.5.20 receiver source in Unity.
- See [test results and limitations](docs/validation.md). In-game cloud appearance, real-world photometry, performance and flight qualification remain open. ReCivil currently offers airport and apron selection without numbered gates.

## 0.0.19-alpha.1 - Boeing 747-400 and ground services

- Add the passenger 747-400 with four independent engine spools, a five-strut undercarriage, body gear steering, a new high-lift schedule, flexible wings and a dedicated flight deck. Choose from 12 liveries.
- Board at 2L, climb to the upper deck, open the cockpit door and explore 299 passenger positions. Click a nearby overhead bin or seat display. The 747 includes a seven-page guide in English and Chinese.
- Select emergency slides separately from normal boarding. The 747 has ten main-deck exit positions including two wing routes. The other 18 models have four slide positions each. Ground service is required to repack them.
- Separate eight exterior light groups, add an optional ReAtmo cloud-light feed and expose aircraft dimensions and door positions for airport integrations. The ReCivil selector supports airport lookup. Numbered gate departures remain pending.
- See [checks and limitations](docs/validation.md). Use a test save. Live KSP and third-party integration tests are outstanding.

## 0.0.18-alpha.1 - Airbus A321XLR and flight deck doors

- Add the A321-253NY as one part with two LEAP-1A33X engines, the extended aft belly, SATCOM fairing, two plugged third exits and a mixed single- and double-slot wing. Fit wider main wheels, new brake hardware and an adapted gear bay.
- Model five fuel tanks against the KSP resource and update longitudinal balance as fuel moves. Add the FUEL page, distinct departure and approach flap schedules, calibrated airspeed, and flap, landing gear and tyre speed alerts.
- Add a 182-seat cabin with 14 inward-facing suites, 168 economy seats, 150 movable seatback tables, window shades, two galleys and four lavatories. Match seat views and native appearances to the angle of each suite. Add a flight information page and sleep mode to 182 passenger displays, with one active texture per aircraft.
- Fit all 18 aircraft with a closed flight deck door. Operate it from either face, the view strip, the aircraft panel or the part menu. The door pauses if the walking camera enters its path. Its operation is independent of exterior boarding doors.
- Adjust the eye height at low entrances, protect the actual doorframe, allow crouched return from the Airbus ramp and keep a clear standing position between the pilots. Add end-to-end walking tests, door motion and picking checks, and bilingual instructions.
- Document estimates, known limitations and deferred KSP validation in the [aircraft notes](docs/A321XLR.md) and [flight readiness record](docs/validation.md).

## 0.0.17-alpha.2 - Flight deck seats and instruments

- Replace the 737 passenger-derived pilot seats and rework the Airbus seats across 17 aircraft. Add contoured cushions, pile and woven covers, piping, straps, latches, rear fittings and family-specific seat mechanisms.
- Close missing sidewall and floor sections. Match the Airbus entrance ramp to the walk camera. Give the camera a clearance margin around the seat and prevent control clicks through headrests.
- Put 737 MAX tuning and transfer controls on the two pedestal radios. Persist the two tuning memories and selected transmitter. Either CDU can request clearance from a connected tower using 6R.
- Fit the A320neo and A321neo with stacked ECAM, independent display transfer, two VHF radios and sliding tables. Show fixed exits separately from moving doors.
- Synchronize A320-251N slats-only and 1+F indications, flap extension, force estimates and guidance. Keep 40 degrees at FULL for this LEAP-1A variant.
- Confirm the Diamond DA62 in the light aircraft plan. Schedule Concorde directly after the current passenger queue with its own period livery and systems checklist.
- Add a focused Unity seat preview, material and UV checks and the A319neo to the default fleet run. Retain the single GameData/ReVehicles installation root.

## 0.0.17-alpha.1 - Airbus A319-151N

- Add a 35.80 m sharklet wing and two LEAP-1A24 engines with raked lips, 18 fan blades per engine, distinct core and bypass flow paths and a separate distant model.
- Fit 156 passenger seats, 138 folding tables, 58 shades, two galleys, two lavatories and five attendant positions. Keep all four overwing exit windows clear.
- Add independent PFD/ND transfer buttons, a three-position ECAM selector, integrated standby display, two radios and engine readouts.
- Give both A319 variants a 40 degree FULL flap setting. Account for their different spans in induced drag estimates. Retain the A319-112 airstair and the A318-only steep approach system.
- Verify the single GameData install layout with seventeen configurations, the plugin and the original license.

## 0.0.16-alpha.1 - Airbus A318-112

- Add the short A318 passenger body, tall fin, swept stabilizers, working logo lights, CFM56-5B9/P engines and shaped main strut covers.
- Cut the A318 wheel bays through the belly and lower wing. Sequence both keel doors with the two retracting legs and check door and tire clearances.
- Fit 107 passenger positions, 87 folding tables, 54 shades, three lavatories, two galleys and 12 paints. Keep the last three seats on the left.
- Add the STEEP APPR pushbutton, integrated standby instrument, heading indicator, ECAM indications and visual height cues. Animate spoilers 3 and 4 at 30 degrees for approach and 8 degrees in the flare. Keep roll authority and check ground deployment.
- Use the same roll and speed brake limits for the A318 flight controls page, physical roll response and moving panels. Guard autopilot engagement during retraction and monitor door commands before the first animation frame.
- Check the single GameData installation with sixteen part configurations, one plugin and the original license.

## 0.0.15-alpha.1 - Boeing 737-200 Advanced

- Add a 30.53 m Original with a 28.35 m wing, swept tail, 12 convex contact proxies, four working entry doors and two JT8D-17s.
- Animate four target buckets with driven links. Interlock ground reverse with main gear loading, throttle, speed, doors, engines and guidance. Include a cockpit control and a part menu action.
- Add analog instruments, independent speed reference bugs, a three-second light test and reverse indications. Leave unsupported engine readings blank or dashed.
- Fit 14 first-class and 88 economy seats, 74 folding tables, 62 shades, seven dimmable cabin lights and 12 paints.
- Check the rail datum, linkage travel and separation of the flap and bucket sweeps. Verify all 17 install files under GameData/ReVehicles.
- Make ZIP packaging reproducible for identical input files and require a single uploaded install asset.

## 0.0.14-alpha.2 - 737-600 cabin controls

- Advance the 737-600 table and shade animations through the normal flight update after a click.
- Test open and close through the same per-frame entry point used in flight on the 737-600 and the three Classics. The previous checks called the animation helpers directly.

## 0.0.14-alpha.1 - Boeing 737-600

- Add the 31.24 m short NG with plain wingtips, two CFM56-7B22 engines, 108 passenger seats, a four-seat exit row, 88 tables and 60 shades.
- Model the swept horizontal tail, dorsal fillet, rudder, elevator hinges, static wicks and twelve convex collision volumes.
- Keep the outer wheels exposed when stowed. Articulate three panels per main leg using trunnion and side-stay linkages.
- Add four display selectors, independent checklist sliders, an integrated standby instrument, a heading card and a fuel flow readout.
- Scale lateral response and wing deflection to the 34.32 m span on both the 737-600 and 737-700.
- Install fourteen aircraft in a single GameData/ReVehicles directory. See the [validation record](docs/validation.md) for remaining in-game checks.

## 0.0.13-alpha.1 - Boeing 737-500

- Add the 31.01 m Classic with 18,500 lbf CFM56-3B1 engines, a shorter wheelbase, plugged window bays and model-specific suspension tuning.
- Open four triangular thrust gates between the trailing flap runs with constant-length pushrods. The gates lift relative to the middle flap from 25 through 40.
- Add independent map lights and chart dimmers, a three-second main-panel light test and an engine rating plate.
- Fit 108 passenger seats, 88 tables, 56 moving shades and two window-side paths beside the short ninth row.
- Correct a wheel-well roof protrusion and exposed flap brackets on all three Classics. Taper the liner beside the 737-400 and 737-500 APU exhausts.
- Install all thirteen aircraft under a single GameData/ReVehicles directory. See the [test record](docs/validation.md) for outstanding KSP checks.

## 0.0.12-alpha.1 - Boeing 737-400

- Add the 36.40 m 737-400 with two CFM56-3B2 engines, glazed eyebrows, twin overwing exits on each side and an upswept rear fuselage.
- Model the fixed skid with a sliding shoe, a persistent crush indicator and a ground inspection action.
- Add a dual-screen engine panel with separate N1 reference controls, timed fuel-used display and a guarded reset.
- Add 146 passenger seats, 120 folding tables, 76 working shades and dimmable indirect lighting.
- Distribute all twelve aircraft in a single GameData/ReVehicles folder. See the [test record](docs/validation.md) for remaining in-game checks.

## 0.0.11-alpha.1 - Boeing 737-300

- Add the 737-300 with a 28.88 m wing, short tail cone, swept stabilizer and CFM56-3B1 engines. Each circular fan has 38 blades with part-span shrouds inside a flattened cowl.
- Add folding leading-edge panels, triple-slotted trailing flaps, 30 animated links and a shorter-wing bending profile.
- Model open main wheel wells, folding braces and the Classic tyre sizes. The outer main wheels stay exposed after retraction.
- Add a dual EFIS flight deck with round engine gauges, independent display brightness and compass modes, and measured fuel-flow input.
- Add 128 passenger seats, 108 folding tables, 68 working shades and two service areas. Keep native crew rendering conditional on a real model being available.
- Package all eleven aircraft under GameData/ReVehicles. See the [test record](docs/validation.md) for outstanding in-game checks.

## 0.0.10-alpha.1 - Airbus A321-231

- Add an A321-200 with IAE V2533-A5 engines, triangular wingtip fences, the original exit arrangement and a 25-degree full flap setting.
- Model the V2500 inlet, 22 swept fan blades per engine, pylon, long fan duct and mixed exhaust.
- Add a 185-seat interior with staggered exit access, 151 working tables, 98 shades and four independent end doors.
- Add an IAE engine display, individual ECAM brightness controls, page cycling and a limited takeoff configuration test. Flag a requested door before it moves and keep the warning until it closes completely.
- Fill the skin around the narrow emergency windows and test both sides of each window on the rendered mesh.
- Ship the ten aircraft in one install ZIP with a single GameData/ReVehicles tree. See [validation](docs/validation.md) for editor tests and outstanding KSP checks.

## 0.0.9-alpha.1 - Boeing 737-900ER

- Add one 737-900ERW part with CFM56-7B27 engines, blended winglets, a revised lower tail profile, two mid exits and a 204-seat cabin.
- Add an articulated two-position skid with a ground probe, load response and independent cockpit caution lamp. Preserve stall and gear warning priority.
- Fit the 737 family with curved strut fairings and outboard wheel covers with two service openings.
- Add independent control-wheel check pages and folding visors, plus a working integrated standby display. Retain VHF standby tuning across saves.
- Model 180 folding tables and 92 shades with two shared dynamic meshes. Add fabric headrest covers, seat-specific tray latches and exit-row spacing.
- Keep the install asset rooted at `GameData/ReVehicles`. The ZIP includes nine aircraft, one plugin and the standard license.

This engineering preview has Unity and host-side test coverage. KSP loading, flight, live crew and mod interoperability remain unverified. See the [test record](docs/validation.md).

## 0.0.8-alpha.1 - Airbus A319-112

- Add the short-body A319 with CFM56-5B6 engines, wingtip fences and a 124-seat cabin. The last row has only 22E and 22F.
- Fit 60 individual window shades to one dynamic mesh. Keep the two escape hatch windows clear and block clicks through occupied seats.
- Add optional visual airstairs to door 1L, with folding flights, telescopic handrails, suspension tracking and a boarding bridge setting.
- Add separate standby instruments, dual VHF active and standby channels, transmitter selection, weather panel controls and five brightness settings. Save the radio state with the aircraft.
- Fit 15 convex contact hulls and check the stepped boarding geometry, suspension, door order, high lift, gear, guidance and the seven previous aircraft.
- Keep one GameData/ReVehicles tree in the install ZIP. Check direct public downloads if the anonymous GitHub metadata quota is exhausted.

## 0.0.7-alpha.1 - Boeing 737-700

- Add the plain-tip 737-700 with CFM56-7B24 engines, a 12.60 m wheelbase, distinct pressure probes and four independently moving passenger and service doors.
- Fit two rows of first class and twenty rows of economy, a single overwing exit per side, fixed shelves, galley equipment and three closed lavatories.
- Add separate standby instruments, two chronometers, ENG and SYS pages and a VHF 1 standby tuner with transfer. Show roll-assist spoiler movement on both NG flight control pages.
- Add neutral convex contact surfaces for the short NG wings, nacelles, stabilizers and fin. Keep the distant representation at two visible meshes.
- Exercise clean extraction and updates to an existing GameData tree. Reject ten invalid ZIP cases before release. The install archive contains only GameData/ReVehicles.

## 0.0.6-alpha.1 - Airbus A320-214

- Add the 34.10 m wing with fences, CFM56-5B4 engines, six-degree inlet rake and matching distant geometry.
- Fit a two-class cabin with 150 passenger positions, an earlier overhead design, galleys and four crew stations.
- Add a stacked ECAM pair, five selectable pages, a chronometer and two sliding pilot tables.
- Model the 1 and 1+F configurations and 35-degree full trailing flap. Use a 240.20 kN combined rated thrust and a mass-dependent suspension fit.
- Add switchable synthesized stall and gear alerts on the active aircraft. Audio follows ship volume and is inhibited on pause, loss of control or focus change.
- Correct door identifiers, exit clearance, equivalent airspeed display and wingtip lighting after independent review.
- Extend the package checks to six aircraft inside GameData/ReVehicles.

## 0.0.5-alpha.1 - Boeing 737-800W

- Add a separate 737-800W with a 35.79 m span, blended winglets, revised vertical fin and CFM56-7B26 nacelles with 24-blade fans and continuous exhaust lips.
- Fit five forward displays, one lower display, standby instruments, a dedicated NG overhead and pedestal COM1 controls.
- Fit 12 first-class and 148 economy seats, a four-seat exit row, fixed overhead shelves, three closed lavatories and revised galley stations.
- Use one aircraft identifier for model selection, flight loads, guidance and crew placement. Read earlier saved configurations through the compatibility path.
- Test all five aircraft together and package them under a single GameData/ReVehicles directory.

## 0.0.4-alpha.1 - Airbus A321-251NX Cabin Flex

- Add the 44.51 m A321neo as an independent part with its own landing footprint, wing and engine locations, tail, double-slotted flaps and LEAP-1A32 rating.
- Fit 16 business and 190 economy seats. Include an aft galley pair, a mid-cabin cross aisle, six attendant stations and four closed lavatory modules. Expand the native crew index map to 208 while keeping the existing limit on visible native appearances.
- Distinguish slats-only 1 from 1+F on the A321. Use the same wind-corrected equivalent airspeed for flap selection and the cockpit readout.
- Refine the A320neo and A321neo center pedestals, window frames, engine controls, radio positions, flight-control displays, forward fuselage shading and inspection panels.
- Keep one install root for all four parts. Include malformed-archive regression checks in the release workflow.

## 0.0.3-alpha.1 - Standard Boeing 737 MAX 8

- Add a separate standard 737-8 with LEAP-1B27 engines, the shorter pressure barrel, staggered forward doors, two pairs of overwing exits and right-side cargo seams.
- Add 12 first-class and 150 economy seats, warm indirect lighting, curtains, a dedicated bin layout, forward and aft service areas, and a variant-aware bilingual guide.
- Move the 737-9 wing, nacelles and gear to revised stations and adjust its mass reference. Recheck previous craft in a separate save before use.
- Align near and far geometry, contact forces, placement bounds, cabin selection and native crew mapping to the selected airframe.
- Correct the wheel well hinge axis, curved access-panel outlines, cabin lighting palette exclusions and window surround normals.
- Preserve a single GameData/ReVehicles installation tree across all three aircraft.

## 0.0.2-alpha.1 - A320neo engineering preview

- Ship a single installation tree under GameData/ReVehicles. Check extracted paths, bytes and archive integrity before publishing.
- Combine opaque static paints into a point-sampled palette. Retain independent light, livery, display and metal materials.
- Cut the forward wheel wells into both fuselages, add side stays pinned to the wing and test the retraction paths.
- Add articulated torque links, oleo collars, hydraulic lines, tyre grooves, rim hardware and separate A320 forward bay leaves.
- Round the flight deck panel edges, add an enamel finish and improve side consoles, seat hardware, the sidesticks and the control wheels.
- Follow the Airbus cockpit ramp when walking and remap imported seats outside the aircraft capacity. Guard native appearance cleanup and refresh during crew transfers.
- Add an A320-251N as a second separate single-part aircraft. Use its own tapered nose, six windshield panes, tail, sharklets, LEAP-1A fans and engine installation.
- Introduce an Airbus cockpit with sidesticks, a six-display atlas layout, FCU controls, two MCDU faces and a dedicated bilingual tutorial.
- Add a 174-seat cabin with an independent seating map, overwing exits, forward and rear galleys and four selectable main doors.
- Select per-airframe gear stations, thrust, reference area, high-lift schedule, collision bounds, camera travel and distance geometry. Reuse the same native crew path and optional plugin adapters.

## 0.0.1-alpha.6 - Independent doors and high-lift controls

- Expand the fleet plan to 54 passenger aircraft with freight, special-service and private aviation branches.
- Operate each of the four entry doors from the cabin and flight panel. Retain group commands, engine interlocks and migration from linked-door saves.
- Add rotating latches, hold-open controls, door identifiers, grab rails, vents and exit signs.
- Match the 737 selector to its nine labeled positions. Separate commanded and actual indications, Fowler travel and the two stages of outboard slat extension.

## 0.0.1-alpha.5 - Flight deck, cabin and atmospheric coupling

- Replace the overhead switch grid with labeled groups and an interactive utility row. Add independent landing, taxi, beacon and navigation lights, moving switches, throttle scales, CDU keys, gear indications and paired yoke disconnect controls.
- Rebuild the seat shells, table hardware, literature pockets, bin profiles, row numbers, reading and ventilation units and both galleys.
- Remove handmade crew models. Read native IVA appearances, preserve sparse seat assignments and leave an unavailable appearance empty. Add a TextureReplacer adapter.
- Reshape both LEAP-1B nacelles around a circular 69-inch fan. Model swept blade edges, a continuous spinner mark, pylon fairings, inlet liners, core plugs and chevron bypass nozzles.
- Support right-drag view control, defer selector actions until release and improve input ownership across the tutorial, ReCam and the ReCivil selector.
- Use air-relative limits for guidance while holding horizontal ground speed. Include vertical airflow, takeover protection and additional wind trials.
- Observe actual ReAtmo replacement status, limit drag credit to measured opposing force and isolate each FAR modifier. Offer local ReAtmo wind only when the FAR wind dispatcher is still at its default.

## 0.0.1-alpha.4 - Forward nose-gear retraction

- Correct the nose gear direction. Retract forward and up, with two independent fuselage-mounted doors that stay open when the gear is down.
- Stow the retracted assemblies, profile the tire tread and widen the paint comparison view.
- Exercise 81 positions during retraction and measure mesh displacement against the load model at both wingtips.

## 0.0.1-alpha.3 - Wing response and aircraft paint

- Add 12 original liveries with independent fuselage, stripe, fin, nacelle, wingtip and wordmark colors. Save the selection with each aircraft.
- Drive damped spanwise bending separately for the two wings. Link the visual controls and the aircraft moments through rate-limited actuators, differential ailerons, leading-edge travel and spoiler mixing.
- Drive tire rotation, strut travel and nose steering from runway contact. Correct paired spoiler motion and add wheel hub detail.
- Add a projected-size exterior model, transition hysteresis and cabin override. Include 15 Unity views and a paint comparison.
- Add the public cabin command for ReCam and optional ReAtmo and FAR load adapters. Document limitations of third-party integration and the reduced-order flight tests.

## 0.0.1-alpha.2 - 737 MAX 9 cockpit and cabin

- Replace the nose and windshield, recess 84 passenger windows and add pressure probes, wipers, a radome seam and nose-gear fittings.
- Build the four main displays, standby instrument, control wheels, overhead controls, thrust quadrant and paired control display units. Use live simulation data in the cockpit camera.
- Add an onboard autopilot with manual takeover, capture limits and disconnect protection. Add the stock launcher, optional ReCam shortcuts, optional ReCivil airport selector and a seven-page bilingual tutorial.
- Add a dedicated walk mode with separate flight inputs, both pilot views, passenger seat selection, boarding-door hotspots, two galleys and a revised cabin ceiling and seating.
- Create the interior on demand. Gate display refresh and hide seating sections behind the forward cockpit camera.
- Correct control moment signs, ground contact handling and thermal load. This is a test build. No KSP flight, performance or integration qualification has been performed.

## 0.0.1-alpha.1 - 737 MAX 9 engineering preview

- Add the first procedural airframe, two engines, landing gear, moving surfaces, visual wing flex, boarding doors, flight deck and 178 passenger seats.
- Integrate the command-derived controller, fuel and heat model, suspension, flight controls, scoped camera and tower adapter.
- Include Unity editor captures and a reproducible build. KSP was not started. M2 remains open.
- Reserve 0.0.1 for the first qualified aircraft. Increment the patch number for each subsequent aircraft and the minor number for major advances.

## milestone-m1 · M1 — Fleet plan and contribution policy

- Establish the AGPL-3.0-only repository and contribution policy.
- Prioritize 22 aircraft with individual estimates and review gates.
- No playable aircraft included.

## milestone-m0 · M0 — Feasibility record

- Inspect KSP 1.12.5.3190 API metadata and document the single-controller design.
- Record the limits of rigid collisions, visual flex and editor-only verification.
- No game launch or flight validation performed.
