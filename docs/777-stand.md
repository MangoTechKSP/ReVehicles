# Boeing 777 control stand

These controls operate the ReVehicles preview. Travel, engine timing, thrust and trim authority are game approximations. Do not use them for flight training.

![The control stand from the captain's seat](../Pics/Pedestal-B77W.png)

## Get a clear view

1. Assign a pilot and activate the engine stage with **Space**. Use **C** to enter the cockpit. Both bindings follow KSP settings.
2. Select **Throttles** on the lower bar. Continue through **Yoke** and **MCP** to **Pedestal**. Either pilot can lean over the controls. **Look ahead** restores the original eye position. A raised handle can hide a far-side switch at normal head height.
3. Drag a large ivory grip with the left mouse button. Both main levers follow one KSP axis. The dark outboard buttons disconnect the automatic throttle. The red buttons on the steering wheel disconnect the autopilot.

| Control | Input | Result |
|---|---|---|
| FLAP | Left-drag across gates, or use left and right clicks | Select UP, 1, 5, 15, 20, 25 or 30. The lever shows the command. The display follows actuator travel. |
| SPEED BRAKE | Drag along the left arc | DOWN, ARM, FLT or UP. The last gate requires main-wheel contact for full lift dump. |
| PARK | Click the small outboard handle | The parking handle follows the brake state. |
| FUEL CONTROL | Click the left or right black switch | The associated fuel control toggles independently. A separate pump or service interlock can still inhibit the engine. |
| ALTN PITCH TRIM | Left for nose up, right for nose down. Hold for repeat. | Both paddles rock and return. Release SAS and AP first. The control changes KSP pitch trim. |
| C STAB R | Left-click once to lift a guard, again to cut out its channel. Right-click once to restore and again to close. | Either remaining channel permits alternate trim. With both isolated, the display reports STABILIZER CUTOUT and the cockpit trim paddles have no authority. |

The guarded switches only affect this aircraft's alternate trim control. They do not intercept stock keyboard trim or implement aircraft hydraulic pressure, automatic failure isolation or an independent flight control computer. The guard and switch share a click target per channel.

![Both covers open and switches in cutout](../Pics/B77W-cutout.png)

## Land and reverse

Arm the speed brake on approach with gear down. Landing at idle deploys the panels. Increasing the commanded power stows panels that deployed automatically. This distinction survives saves made with Alpha 10 or newer. A previous save with an unmarked UP position is treated as a manual selection.

Close the doors, disconnect AP and return the throttle to idle. With both engines running and both main wheel groups rolling forward at 18 m/s or more, click either small reverse lever. The two rise together. Look for amber REV during travel and green REV at full stroke. Click again to stow. Loss of contact, forward throttle or speed falling to 12 m/s also cancels reverse. The main grips stay aft during recovery. A new forward command takes effect after the sleeves return home and the engine state reaches the idle threshold.

| Preview | 777-200ER | 777-300ER |
|---|---|---|
| Pilot seat | [Pedestal](../Pics/Pedestal-B772.png) | [Pedestal](../Pics/Pedestal-B77W.png) |
| Main levers | [Idle](../Pics/B772-stand.png) · [Advanced](../Pics/B772-power.png) | [Idle](../Pics/B77W-stand.png) · [Advanced](../Pics/B77W-power.png) |
| Reverse | [Raised](../Pics/B772-reverse.png) · [Hinge](../Pics/B772-reverse-detail.png) | [Raised](../Pics/B77W-reverse.png) · [Hinge](../Pics/B77W-reverse-detail.png) |
| Nacelle | [PW4090 closed](../Pics/B772-cowl.png) · [Open](../Pics/B772-cascade.png) | [GE90-115B closed](../Pics/B77W-cowl.png) · [Open](../Pics/B77W-cascade.png) |
| Outlet | [Stowed](../Pics/B772-cowl-aft.png) · [Deployed](../Pics/B772-cascade-aft.png) | [Stowed](../Pics/B77W-cowl-aft.png) · [Deployed](../Pics/B77W-cascade-aft.png) |

## Implementation and references

The outer barrel and bypass exit translate together. The front cowl, guide vanes, core, tail cone and strut stay on the flexible engine station. Twelve hinged blockers per nacelle rotate across the annulus. A static inner barrel overlaps the moving liner by at least 38 mm. There is one shared reverse request. The 588 and 683 mm strokes, 1.4 s timing, 42% effectiveness and low-speed taper are simulation parameters. The preview simulates the net force and yaw, without computing flow through the vanes.

The stand uses [a photographed 777 throttle quadrant](https://theaircurrent.com/aviation-safety/united-1722-ntsb-flaps-crew/) and the [777 stabilizer control description](https://crewserver1.piac.com.pk/Documents/Manual/B777/777.FCOM.REV.45.pdf#page=1528). The intake and bypass layout drew on the [Boeing submission on N772UA](https://data.ntsb.gov/Docket/Document/docBLOB?FileExtension=pdf&FileName=NTSB+Submission+UAL+N772UA_Boeing_docket-Rel.pdf&ID=16001237#page=15) and [ANA's 777 feature](https://www.ana.co.jp/group/777_30th/20251031_3.html). The geometry and images in this guide were generated locally in Unity. Check [test coverage](validation.md) and the [pending in-game checklist](flight-acceptance.md) before flying.
