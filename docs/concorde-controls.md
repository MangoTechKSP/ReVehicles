# Concorde flight deck

These instructions describe ReVehicles for KSP 1.12.5. All thresholds are simulation settings. Flight testing in KSP is pending.

![Concorde automatic flight panel](../Pics/Olympus-afcs.png)

## First departure

**New to Concorde?** Open the tutorial from the aircraft toolbar and stay on its first page. Scroll the instructions without losing the controls. Keys refer to KSP defaults. Use your own bindings if they differ.

1. **Start.** Park on wheels with the exterior doors closed and the escape slides stowed. Click **One-click cold start** for idle power with brakes set. Alternatively, activate the engine stage with **Space**. Staging preserves the existing brake and throttle commands. If a stage was consumed, correct the fault and use the cold-start button.
2. **Prepare.** Tap and release **X**. Check that the four N1 values settle near 21.5% after about five seconds. Click **5° nose + arm four reheats**. Check that the nose reaches 5° and the ground row shows **RH 4/4**. The visor moves before the nose. Arming reheat does not advance the throttle or release the brakes. Use all four reheats for heavy departures. Concorde has no flaps.
3. **Taxi.** Select **Release brakes + 15% power**. Wait several seconds. This sets power once. For manual control, click the stock brake icon to release and hold **Left Shift** to add throttle. Tap **X** for idle and hold **B** to slow down.
4. **Take off.** Line up, release the brakes and select **Z** for full power. In the roll display, compare the current forward equivalent airspeed (EAS) on the left with the target on the right. **RH** now counts engines producing reheat. Hold **S** at the cue. Ease off around 10° of pitch. Wait for a positive climb, then press **G**. Manage reheat individually with the four pale paddles in the throttle view or the RH buttons on the flight panel.

![Runway from the left seat with the visor lowered and nose at 5 degrees](../Pics/Camera-Concorde.png)

The first page needs a window at least 360 × 325 pixels for the entire control row. The part menu and flight panel offer the same operations. Click **Throttles** to jump to the four linked grips. Drag the tutorial by the title bar to uncover the instrument panel.

### Cabin and disembarkation

1. Park on a level runway, shut down the engines, set idle with **X** and wait for the rotors to stop. On the flight panel use **Walk to door 1L**. From the aisle you can also walk to the first left exit behind the cockpit.
2. Set the parking brake. Click the door or the **Open 1L** button. Wait until the door is fully open. If slides are deployed, service them first. The aircraft needs stable wheel support for the passenger stairs.
3. Face outside and hold **W**. The camera follows the stair height. Use the right or middle mouse button to look around. **S** reverses the path without turning. The return button moves the view back to the aisle.
4. At the foot of the stairs select **Next crew** to choose someone aboard and **Go EVA** to ask KSP to transfer that crew member. The stock game controls the crew roster. The route down the stairs uses the cabin camera. The mod creates no stand-in characters. Empty aircraft can be explored without EVA. A game or mod can decline the transfer. Use a separate test save.

![1L mobile stairs](../Pics/Concorde-steps.png)

| Through the open door | From the landing |
|---|---|
| ![Door 1L](../Pics/Concorde-exit.png) | ![View down the stairs](../Pics/Concorde-landing.png) |

Both washrooms are behind the middle exits. Click the panels from the aisle. Step through the centre of the opening, turn and click the edge handle to close. A person in the doorway prevents closure. The indicator changes when the observer is inside. The lid lifts and the tap runs for five seconds or until clicked again. The forward kitchen has a working drawer. Each fresh seating action plays a short comic sound when ship audio is enabled.

| Mid-cabin washroom | Basin and tap |
|---|---|
| ![Open panels](../Pics/Concorde-washroom.png) | ![Basin](../Pics/Concorde-basin.png) |

### Turning on the apron

Use the yaw controls, normally **A** and **D**. Tap for a pedal correction. For a tighter turn, switch off SAS and automatic flight, use 15% power or less, and hold full yaw for half a second. The ground display changes from **NWS** to **Tiller**. Negative angles point left. Release to centre the nose wheels. Use **X** and hold **B** to stop.

The [Heritage Concorde steering notes](https://www.heritageconcorde.com/nose-landing-gear-steering) give the 10° pedal and 60° handwheel limits. ReVehicles combines the two on the KSP yaw axis. Full handwheel authority is available up to 3 m/s. It fades out by 8 m/s or 25% throttle. The hold time, rates and blending are game settings. The [Musée Delta gear study](https://museedelta.wixsite.com/musee-delta/single-post/the-landing-gear-ata-32-part-1) informed the braces, steering jack and articulated links. The museum photographs include pre-production aircraft. Small fittings are approximations.

| Pedal limit at rest | Full low-speed steering |
|---|---|
| ![Nose-wheel angle at ten degrees](../Pics/Concorde-steer-10.png) | ![Nose-wheel angle at sixty degrees](../Pics/Concorde-steer-60.png) |

![Nose leg folding forward into the open bay](../Pics/Concorde-stow-50.png)

### Parked trim and old saves

If the display shows a trim countdown, leave the brakes on and wait for AUTO to return fuel forward. On the ground the system cancels manual aft transfer. Loading a parked aircraft with excessive aft trim redistributes the fuel so that the calculated static nose load stays at or above half its nominal value. The total LiquidFuel stays the same. The remaining transfer runs at a modeled 73 kg/s. Airborne loads keep their trim settings.

[Heritage Concorde's fuel system notes](https://www.heritageconcorde.com/concorde-refueling) describe tank distribution and loading limits. The mod approximates the effect on balance with one LiquidFuel supply and a simulated aft allocation.

### Missing rotation prompt

Check that delivered power reaches at least 98%. Above 160 t, arm all four reheats. If any reheat is armed, the roll display waits for all four to light. The ground display indicates the switch positions. The takeoff display counts actual reheat. Check the visor and nose position as well as the speed target. Pausing stops the two-minute takeoff timer.

### Understanding the speed cue

The simulation scales its reference with the square root of takeoff mass, sampled at the start of the roll. It uses [BEA section 6.6, page 23](https://bea.aero/fileadmin/documents/docspa/2000/f-sc000725pa/pdf/f-sc000725pa.pdf#page=23) for the reference case at 185.07 tonnes. The manual calculation in that example gives a rotation speed of 199 kt. ReVehicles treats this as a sea-level approximation for the model. It uses the forward airspeed component, including enabled weather wind, scaled for density. The stock surface-speed display can differ. [Mike Bannister's description](https://boomsupersonic.com/flyby/step-aboard-concorde-with-brooklands-museum-and-captain-mike-bannister) informed the heavy-weight reheat guidance.

| Simulation load | Mass | Begin rotation near |
|---|---:|---:|
| Half fuel | 126.54 t | 85 m/s EAS |
| Default fuel | 155.70 t | 94 m/s EAS |
| Full tanks | 174.38 t | 99 m/s EAS |
| Upper modeled mass | 185.07 t | 102 m/s EAS |

The reference is a game aid. It cannot determine remaining runway, slope, a safe stopping point, live weather or the effects of other mods. See the [measured results and limitations](validation.md).

| Observation | What to check |
|---|---|
| No start message and no increase in N1 | Check the selected stage, staging lock, controllability and active vessel. Try the part-menu start. |
| A message reports a fault | Check slides, doors, accessible LiquidFuel, an oxygenated atmosphere and aerodynamic provider conflicts. |
| Only some engines have reached idle | Check the overhead HP valves. The taxi shortcut requires all four engines. |
| Engines running, no roll | Check the brake indicator. Leave Walk mode. Look at net thrust and gear load in the part menu. Tap and release X if the previous throttle was high. Check for reverse selection and hydraulic pressure. |
| Cannot arm all four reheats | Select idle, let all engines settle, check the HP valves, steering, electrical and hydraulic power. Stop and select the setup before the takeoff roll. |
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
