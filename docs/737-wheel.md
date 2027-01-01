# 737 control wheel and pedestal

These controls cover the ten 737 variants in the engineering preview. The pictures show Unity test poses. In-game flight checks are still pending.

![MAX 9 captain's wheel](../Pics/Yoke-Max9.png)

## Hand flying and trim

Press the camera binding (default **C**) and choose **Throttles**, then **Yoke** on the lower bar. Hold a grip with the left mouse button. Pull down for nose up and move sideways to bank. The wheel rotates on the column and the column moves fore and aft. Release to return control to KSP. To avoid a conflict, enable walking only when you intend to use the movement keys.

The two ridged switches on the outboard horn form one trim control. Turn off SAS and autopilot before trimming. Left-click for nose up and right-click for nose down. Hold either button to repeat. The round pushbutton below the pair disconnects autopilot. The MAX quadrant's outboard thrust buttons release automatic power independently.

![Trim switches and autopilot disconnect](../Pics/Yoke-thumb-Max9.png)
![Wheel and column under input](../Pics/Yoke-bank-Max9.png)

## Flaps, speedbrake and landing gear

Select **Throttles** to look down. Keep the pointer on the aircraft view while dragging. Projected lever travel depends on which seat you use. Move along the gate in the picture.

| Control | Operation |
|---|---|
| Right flap handle | Drag aft to extend or forward to retract. Click the aft or forward edge for one step. The nine selections are UP, 1, 2, 5, 10, 15, 25, 30 and 40. |
| Left speedbrake handle | Drag from DOWN through ARM and FLT to UP. A single click toggles between stowed and deployed. Only main gear contact allows the full ground setting. |
| Landing gear | Click the wheel-shaped handle. The handle follows the requested position. The gear lamps follow the actual gear. Retraction remains inhibited on the ground. |

![MAX 9 with flaps up and speedbrake down](../Pics/Gate-clean-Max9.png)
![MAX 9 with both handles aft](../Pics/Gate-landing-Max9.png)

On the 737-200, use the bottom right line-select key on either CDU for the tower request. Its flap handle is raised and offset slightly to clear the reverse control when viewed from the captain's seat. The offset is an in-game accessibility adjustment.

![737-200 selector clearance](../Pics/Gate-landing-B732.png)

A seat or camera change, opening a menu over the pointer or losing control cancels a drag. The last selected detent stays set. The surfaces take time to reach it.

## Automatic deployment in this model

Arm the speedbrake during approach. With the gear fully down the simulation records an airborne interval. It accepts forward wheel motion and loaded main gear at idle, including a short allowance for retarding power just after touchdown. The nose wheel alone cannot trigger lift dump. Advancing forward power stows an automatically deployed speedbrake. Reverse power is handled separately. The simulation inhibits the full setting on the 737-900ER with flaps up.

The simulation combines flight and ground spoiler travel into a single aerodynamic channel. The flight detent uses 66% travel. Wheel speed comes from signed contact velocity. The timing, contact gates, handle motion and paired trim operation are game approximations. The module does not simulate the individual hydraulic valves or independent electric trim circuits.

The reference material included [control wheel photographs](https://www.oncealoft.com/control-wheels-columns-for-sale) and [flight control excerpts in the NTSB docket](https://data.ntsb.gov/Docket/Document/docBLOB?FileExtension=pdf&FileName=Attachment+8+-+United+737+Flight+Manual+Systems+%5BExcerpts%5D-Rel.pdf&ID=19691280). The printed wheel card is a short reminder for the game. See the [MAX control panel guide](max-controls.md) and the [flight acceptance sheet](flight-acceptance.md).
