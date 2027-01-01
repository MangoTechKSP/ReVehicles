# Flight controls in the cockpit

**KSP 1.12.5 engineering preview.** Use a separate sandbox save. The examples show the aircraft camera running in a Unity test scene with synthetic instruments.

See [737 wheel and pedestal controls](737-wheel.md) for the paired trim switches, flap gate and landing speedbrake. For both 737 MAX variants, see [mode panel and EFIS controls](max-controls.md). For the four-engine cockpit, see [Concorde power controls and instruments](concorde-controls.md).

## Landing gear

See the [737 NG and MAX wheel wells and moving panels](737-gear.md).

From either pilot seat, left-click the wheel grip to toggle or hold the left mouse button, drag up to retract or down to extend and release. Returning the grip near its starting detent before release cancels a drag. **Gear view** centres the selector on displays at least 940 pixels wide. Click **Captain** or **First officer** to restore the normal view. At smaller widths use right- or middle-drag to aim down at the main instrument panel.

| Down and locked | Up |
|---|---|
| ![MAX 9 gear down with three green lights](../Pics/Gear-down-Max9.png) | ![MAX 9 gear up with three dark lights](../Pics/Gear-up-Max9.png) |

The handle moves to the selected detent before the wheels complete their travel. On the MAX 9 the green lamps confirm extension. With weight on the wheels, a pull gives a short movement and springs back. Wait for positive climb, close the exterior doors and keep the slides stowed before retracting. A rejected pull does not queue a future retraction.

The stock **Gear** binding (default **G**), cockpit lever and part menu use the same selection. A repeated explicit UP or DOWN command does not reverse travel. A custom action group toggles the gear. If the input is unavailable, check the pilot seat, active vessel, control authority, game pause, cursor position relative to the tutorial and any input locks. The two images above are Unity previews.

## Start from cold

With the aircraft stationary, gear down, exterior doors closed and slides stowed, right-click it and select **One-click cold start**. The shortcut works from the Flight deck panel and a custom action group. It sets brakes and idle power, stows the speed brake, selects beacon and position lights, restores starting services where modeled and commands group ignition. It preserves damage and fire isolation. No fuel is added. Existing engine spool timing still applies. Concorde selects a five-degree nose and leaves reheat disarmed.

### Takeoff flaps

New aircraft in the SPH start with a takeoff flap position. Loading an existing craft preserves the saved selection, including UP. Check **Flight deck** before rolling. Staging and cold start do not move the lever.

| Family | Preset |
|---|---|
| 737 | 5 |
| 747 | 10 |
| 757, 767, 777, 787 | 15 |
| Airbus | CONF 2, with takeoff scheduling on the A321XLR |
| Concorde | No flaps. With the nose selector at UP, a stationary runway start requests 5°. Check the visor and [follow the departure guide](concorde-controls.md#first-departure). |

Check **Fan speed**, **Net thrust** and **Gear load** in the part menu. Select takeoff flaps as appropriate. Release the stock brake indicator and advance thrust. Stay seated to use flight controls. Pull back or press **S** for nose up. On a new, default-fuel MAX 9 at sea level, try flaps 5 and begin rotating at about 81 m/s surface speed. Ease the input as the nose rises. The pitch response softens near the ground envelope and returns progressively after liftoff. This setting belongs to the simulation and varies with mass, wind and aircraft. Retract the gear with **G** after establishing a climb. The default engine stage preserves the brake and throttle commands. The cold start procedure sets both.

## Fly from either pilot seat

1. Place the airliner first in the SPH. Assign the engine icon to a stage. On the runway, close exterior doors, stow slides and use the staging key (default **Space**) when the assigned stage is next.
2. Press the camera mode key (default **C**) to enter the captain's seat. Select the other seat on the lower bar. Right- or middle-drag to look around. Scroll to zoom.
3. Use **Throttles** on the lower bar to look at the pedestal. Left-drag a power handle along its track. You can also drag up to increase thrust and down to decrease it. The initial motion selects the axis. Release to keep the setting. KSP has one primary throttle input, so the power handles move together.
4. Select **Yoke** or **Sidestick** on the same bar. Hold a wheel grip or the stick on your side with the left mouse button. Pull down for nose up, push up for nose down and move sideways to bank. Release to return control to the current flight inputs. Dragging on a pushbutton cancels a click.
5. Select **MCP** on the MAX, 777 or [787](787-controls.md) and **FCU** on the A330 or A380. Continue to [Pedestal](777-stand.md) on either 777. The A380 also has a **Light switches** view. See [widebody controls](widebody-controls.md). Select **Look ahead** or reselect your seat to recover the default view. Press **C** again to return to the external camera.

Most views turn the pilot's head. Pedestal, radio, CDU and Dreamliner lighting views also move the eye. They are available on displays at least 800 pixels wide. At smaller widths use free look. The aircraft camera and control picking have their own lifecycle. Add-ons that require stock IVA portraits or an INTERNAL space still need separate integration.

| Pilot station | Steering | Power |
|---|---|---|
| 737 MAX 9 | [Captain's wheel](../Pics/Column-Max9.png) | [Linked handles](../Pics/Power-Max9.png) |
| A320neo | [Captain's sidestick](../Pics/Column-A320Neo.png) | [Centre pedestal](../Pics/Power-A320Neo.png) |
| Concorde | [Captain's wheel](../Pics/Column-Concorde.png) | [Four handles](../Pics/Power-Concorde.png) |
| 787-9 | [Captain's wheel](../Pics/Column-B789.png) | [Centre pedestal](../Pics/Power-B789.png) |
| 777-200ER | [Wheel](../Pics/Column-B772.png) | [Centre pedestal](../Pics/Power-B772.png) |
| 777-300ER | [Wheel](../Pics/Column-B77W.png) | [Centre pedestal](../Pics/Power-B77W.png) |
| A330-300 | [Captain's sidestick](../Pics/Column-A333.png) | [Centre pedestal](../Pics/Power-A333.png) |
| A380-800 | [Captain's sidestick](../Pics/Column-A388.png) | [Four handles](../Pics/Power-A388.png) |

## Limits and handoff

- Power dragging is inhibited while automatic thrust is controlling the engines. Disengage the active controller first. The stock increase, decrease, cutoff and full-power bindings take priority over a drag. A hardware throttle change can also end a drag. A mouse release never reapplies an old throttle value.
- Pilot grip and stock steering inputs are checked independently against the autopilot override threshold (over 40% travel on either axis). Opposite inputs cannot hide a deliberate override. Pause cancels pending clicks and held grips.
- The grip contributes pitch and roll to the active aircraft's physics tick. The stock throttle state retains the last drag setting. Hardware, keyboard and other controllers can subsequently change it.
- Both Airbus sticks are visible. One pilot input stream is available and the inactive sidestick stays neutral. Boeing and Concorde wheels are linked.
- Changing seats, leaving the camera, losing focus or control authority, opening the tutorial or taking another input lock cancels the drag. Walk mode continues to separate movement from flight controls.
- Panel clicks use an original short mechanical sound. Stereo placement and loudness follow the pilot's view of the switch.

## 737 MAX 8 and MAX 9

[Idle](../Pics/MAX-idle.png) · [Power applied](../Pics/MAX-levers.png) · [One engine cut off](../Pics/MAX-fuel.png) · [Reverse handles](../Pics/MAX-reverse.png) · [Sleeves stowed](../Pics/MAX-stowed.png) · [Cascades exposed](../Pics/MAX-nacelle.png)

- Click either black start lever for the corresponding engine. Starting from a shutdown starts only the selected engine. Cutting both engines stops the pair. The normal start command still starts both from shutdown. The panel also exposes left and right fuel controls.
- The flight model tracks two fan speeds, combines the fuel and heat loads, and adds a yaw moment for unequal thrust. The door and reverse interlocks use the faster engine. A single-engine condition disconnects automatic guidance.
- Click the parking brake pull handle to toggle the KSP brake action group. The handle and telltale follow brake status. Left- and right-click the rim of either trim wheel for positive and negative KSP pitch trim. Disengage SAS and automatic guidance first.
- Click either reverse lift handle after touchdown. The simulation requires both main wheels loaded, at least 18 m/s forward speed, gear down, doors closed, both engines running, manual control and throttle at idle. The sleeves retract on cancelled demand or loss of the interlock. A recovery interval prevents a high reverse fan speed from producing an immediate forward surge.

The curved tracks, handle profiles and trim bands use [a MAX pedestal photograph](https://www.pprune.org/tech-log/615709-737max-stab-trim-architecture-8.html) for visual reference. The [thrust reverser system overview](https://assets.noviams.com/novi-file-uploads/amc/Thrust_Reverser_System_Description_and_Operation.pdf) and [LEAP-1B nacelle reference](https://fr.scribd.com/document/703799731/Cfm-Doc-Leap-1b-Co-Nac-3-v2-0) inform the sleeve and cascade layout. All geometry is original. Travel, interlock speeds, mechanical sounds, the trim scale and reverse effectiveness are game approximations. The paired reverse circuit uses a 1.4 s stroke, 0.425 m sleeve travel and 42% reverse efficiency. The cockpit represents selected functions. Several keycaps and equipment panels remain decorative.
