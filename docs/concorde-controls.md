# Concorde flight deck

These instructions describe ReVehicles for KSP 1.12.5. All thresholds are simulation settings. Flight testing in KSP is pending.

![Concorde automatic flight panel](../Pics/Olympus-afcs.png)

## First departure

Open the aircraft tutorial from the toolbar. On the ground, the first page shows four N1 readings, thrust, throttle, brake state, speed and gear load. Its bottom row offers **Throttles**, **One-click cold start** and **Release brakes + 15% power**. The last button becomes available when the aircraft is ready to taxi. These controls need a tutorial window at least 360 × 325 pixels. Smaller displays retain the part menu. A separate readout appears for one minute on first parking and after an engine start attempt. It hides behind the flight panel and tutorial.

Use the game defaults below or the equivalent bindings in your own profile. Move the tutorial by its title bar. Its **Throttles** button takes you straight to the four linked grips. The camera key and cockpit controls outside the window remain available.

1. Stop on the runway with gear down, slides stowed and exterior doors shut. Put the engine icon in the next stage. Press **Space** once. On a stationary launch with the nose selector at UP, the aircraft requests 5°. A manually selected position is preserved. The four starter indications rise for about five seconds. Check that each reaches roughly 21.5% at idle. **Space preserves the pilot's brake and throttle settings.**
2. Check the stock brake indicator and the power lever. For a slow start, tap and release **X** for idle. Let the engines settle and click **Release brakes + 15% power**. You can also right-click the aircraft for **Release brakes and set 15% taxi thrust**. This sets the throttle once. You control it after that. Use **X** to return to idle and hold **B** to brake. At idle, with the brakes off, the aircraft can roll slowly.
3. For the manual route, release the stock brake indicator and hold **Left Shift** to add power. Select **Z** for full power when lined up. Check the 5° nose and four open HP valves. Concorde has no flaps. With the default fuel load in the still-air sea-level simulation, start tapping **S** around 101 m/s surface speed. Ease off as the nose rises. Select **G** after establishing a climb.
4. If the stage was consumed while a door was open, correct the reported problem and use the tutorial or part menu. **One-click cold start** sets the brakes and idle power, then selects the 5° nose. Follow step 2. A stage cannot be fired a second time by the aircraft.

| Observation | What to check |
|---|---|
| No start message and no increase in N1 | Check the selected stage, staging lock, controllability and active vessel. Try the part-menu start. |
| A message reports a fault | Check slides, doors, accessible LiquidFuel, an oxygenated atmosphere and aerodynamic provider conflicts. |
| Only some engines have reached idle | Check the overhead HP valves. The taxi shortcut requires all four engines. |
| Engines running, no roll | Check the brake indicator. Leave Walk mode. Look at net thrust and gear load in the part menu. Press X before requesting taxi power if the previous throttle was high. |
| Taxi command unavailable | The shortcut requires all four engines near idle, a speed at or below 3 m/s, ground support, steering and brake pressure, normal forward power and manual control. Release other input locks. |

![Concorde throttle view from the Unity cockpit check](../Pics/Power-Concorde.png)

## Starting from the pilot seat

1. Place Concorde first in the SPH. Assign its engine icon to the intended stage. Press the camera-mode binding (default **C**) in flight to enter the pilot seat. Hold the right or middle button to look up. Scroll to zoom.
2. Close external doors and stow the slides. Set the parking brake. Activate the assigned stage with the stock staging key (default **Space**) for a group start. For a cold individual start, use the [four HP valve switches](../Pics/Olympus-valves.png) overhead. Opening one starts that engine with the other three isolated. The white and black indicators show valve selection, not a guarantee of combustion. Check the corresponding engine indications.
3. Select **Throttles** on the bottom bar. Drag a numbered blue-grey grip along its track or vertically. The four main levers share KSP's main throttle. Release to hold power. Engine acceleration, cutoff, fuel draw and reheat are evaluated separately. Operating the speed controls on a physical throttle or the stock keyboard bindings ends a manual throttle drag.
4. Select **Yoke** to frame the wheel. Drag left or right for roll, pull down for nose up and push up for nose down. Release to hand steering back to the current stock inputs. The aircraft samples the grip in its own physics update. The next focus selection restores the forward view.

## On the pedestal

![Moving main levers and separate reheat paddles](../Pics/Olympus-climb.png)

| Control | What to check |
|---|---|
| [Main levers](../Pics/Olympus-idle.png) | A scale on each cheek follows the common shaft. The two ivory buttons on the outside grips release both automatic throttle channels without cancelling the autopilot. The handoff retains the last demand when the pilot owns the controls. Stock input and foreign input locks take priority. |
| [Reheat](../Pics/Olympus-controls.png) | The four cream paddles aft of the small reverse handles arm or disarm reheat by engine. Actual reheat depends on engine speed, demand, Mach and the reverse interlock. The THROT buttons simulate a short lamp test. The contingency detent and failure-monitoring electronics are not simulated. |
| [Reverse](../Pics/Olympus-reverse.png) | Disengage automatic thrust and autopilot. All four engines must be enabled, outside doors shut, gear down and both main sides loaded. Select idle while rolling forward at least 18 m/s and click any small reverse grip. The linked buckets wait for the fastest engine to spool down. Click again to stow. Loss of wheel contact or a speed of 12 m/s or less cancels reverse. |
| Pitch, yaw and roll trim | Disengage autopilot and SAS. Click the three trimmers to increase the respective stock trim. Right-click to decrease it. The striped wheel and index track pitch trim. The separate fuel-transfer controls remain on the engineer station. |
| Parking brake | The T-handle follows the stock brakes action group. |

## Flight and lighting

- The AT 1 and AT 2 keys can both be engaged. AP 1 and AP 2 transfer control between channels. The four piano keys show the selected channels. The [mode buttons](../Pics/Olympus-latch.png) move when clicked and an illuminated strip marks a selected mode. A pressed button can return without lighting when the mode is unavailable. Turn the IAS, heading, altitude and vertical-speed knobs with the two mouse buttons.
- The [engine panel](../Pics/Olympus-engines.png) has twenty pointers. Sixteen counters show N2, N1, fuel flow and EGT. The bottom row shows nozzle area. Fuel flow uses the supplied KSP resource amount. The N2 and exhaust temperature indications are estimates driven by the simulation. They are not a validated Olympus thermodynamic model.
- The [wheel handle](../Pics/Olympus-gear-down.png) commands the gear. Select **N** to [pause movement](../Pics/Olympus-gear-travel.png). Press **N** or the handle again to continue. The amber, red and green indicators use simulated travel, hydraulic availability and the selected command. Use **TEST** to check the lamps. The four down arrows share the current gear extension model.
- Use [EXT L/R and LAND L/R](../Pics/Olympus-lamps.png) for independent deployment and power. The group control in the parts menu operates both sides together. The [beam](../Pics/Olympus-landing.png) follows the wing and lamp pivot. Taxi and turnoff beams also require ground contact and extended gear. The cloud bridge supplies the actual projector transform to a compatible provider.
- Closing the aircraft camera, pausing, changing seat or losing vessel authority cancels held controls. Losing authority clears the two automatic flight systems without writing throttle to the next vessel.

## References and scope

Original meshes, stroke lettering and materials were built against the Heritage Concorde references for the [aft console](https://www.heritageconcorde.com/center-console-aft), [aft overhead](https://www.heritageconcorde.com/overhead-panel-aft), [AFCS](https://www.heritageconcorde.com/concorde-afcs), [engine instruments](https://www.heritageconcorde.com/center-panel), [landing gear](https://www.heritageconcorde.com/landing-gear-operation) and [lighting controls](https://www.heritageconcorde.com/overhead-panel-fwd). Reference photographs are excluded from the package.

The Unity images show synthetic instrument samples and forced test states. The aft pedestal, hydraulic sequencing, radio and engine electronics represent selected functions. Some controls remain decorative. See [pending KSP checks](flight-acceptance.md) before relying on flight behaviour.
