# 737 NG and MAX main landing gear

For the cockpit selector and the ground lock, see [landing gear controls](flight-controls.md#landing-gear). These images come from the Unity model at the near viewing distance.

![MAX 9 at rest with the left bay open](../Pics/Max9-stance.png)

## Geometry

| Aircraft | Main tyre | Nose tyre | Main track | Pair spacing, main / nose |
|---|---|---|---|---|
| 737-600 and -700 | 43.5 × 16-21 | 27 × 7.75R15 | 5.72 m | 0.86 / 0.41 m |
| 737-800 and -900ER | 44.5 × 16.5R21 | 27 × 7.75R15 | 5.72 m | 0.86 / 0.41 m |
| MAX 8 and MAX 9 | 44.5 × 16.5R21 | 27 × 7.75R15 | 5.72 m | 0.86 / 0.41 m |

The model uses the standard dimensions from Boeing's airport planning diagrams for the [NG](https://www.boeing.com/content/dam/boeing/v2/airports/acaps/737NG_REV_C.pdf#page=200) and [MAX](https://www.boeing.com/content/dam/boeing/v2/airports/acaps/737MAX_RevK.pdf#page=178). Individual airline options can differ. The clevis, line colours and sensor housings use the [MAX rollout close-ups](https://theairchive.net/boeing-737-max-rollout-renton-fal-dec-2015/) as a visual reference. The game builds the meshes procedurally.

![Torque links, hose clamps and axle on the MAX 9](../Pics/Max9-brakes.png)

## Motion

The leg, two door hinges, stays, sliding axle and torque links have separate moving frames. Each cable section rides on its own link and ends at a joint. The main wheels decelerate as retraction starts. The nose pair coasts farther before stopping at the top of the bay. See the [landing gear system overview](https://737encyclopedia.com/systems/landing-gear).

| Midway through retraction | Fully retracted |
|---|---|
| ![Main gear halfway in](../Pics/Max9-gear-50.png) | ![Outboard wheel faces visible under the belly](../Pics/Max9-bays.png) |

The 81° main swing, brake rates, door link lengths, shape of the pressure web and clamp positions are fitted to the simulation. The exposed outboard wheel faces are intentional. The distant model retains simplified geometry. The tyre carcass and wheel-well seals do not deform. The leg responds to runway load using the vehicle's contact model.

Run `tools/Preview.ps1 -BayChecks` for tyre dimensions, panel travel, clearance and spin checks. See [validation](validation.md) for measured limits.
