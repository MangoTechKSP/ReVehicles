# Flying the 737 MAX from the glareshield

The MAX 8 and MAX 9 share these controls. The pictures use synthetic flight data from the Unity test scene. Flight verification inside KSP 1.12.5 remains pending.

![The mode panel with channel B engaged](../Pics/MAX-mcp.png)

## Reach the panel

Press the game's camera-mode binding (default **C**) to enter the captain's seat. Select **Throttles**, **Yoke** and then **MCP** on the lower bar. This puts the mode control panel in view without changing seats. **Look ahead** returns to the forward view. You can also drag with the right or middle mouse button to look around. Use the scroll wheel to zoom.

Click a switch once. On a rotary control or the vertical speed wheel, left-click to increase and right-click to decrease. Hold the button still over the same dial to repeat. A drag, a change of view or loss of input authority cancels the hold. Releasing after a hold does not add another step.

## Set up a climb

1. Fly manually until clear of the ground, with both engines running and speed brakes stowed. Guidance also checks speed, attitude and available thrust. The panel permits preselection on the ground.
2. Raise the disengage bar and check **A/T ARM**. Turn the heading selector, set an altitude above the aircraft and select a safe speed for the current configuration. Speed is in knots. **C/O** changes between calibrated airspeed and Mach when air data is available.
3. Select **CMD A** or **CMD B**. The two keys select a channel on the same controller. The menu's **A/P HOLD CURRENT** command captures the current state instead of using the panel preset.
4. Turn the **V/S** wheel to request a climb. It changes by 50 ft/min below 1,000 and by 100 ft/min above. V/S limits the rate toward the selected altitude. It cannot force the aircraft through the target or override the flight envelope. Use **ALT HLD** to capture the present altitude.
5. Press an outboard button on a thrust handle to release automatic power while keeping pitch and roll guidance. Drag either handle to command both engines. Raise **A/T ARM** to resume automatic power. The fuel levers remain independent.
6. Lower **DISENGAGE** or use the outboard yoke disconnect to hand fly. Raise the bar before engaging another channel. The **F/D** switches select guidance bars independently for the two pilots. Manual director cues do not write to the flight controls.

![Flight deck with the disengage bar down](../Pics/MAX-mcp-off.png)
![MCP at the captain's seated eye point](../Pics/Selectors-Max9.png)

## Read the displays

![Left EFIS station](../Pics/MAX-efis.png)

Each pilot can change the pressure reference, radio minimums, flight path vector, metric altitude, display format and range. The indicated barometric correction uses an approximate 27 feet per hPa. The pressure setting affects the readout only. The autopilot uses the vessel's sea-level altitude.

**POS** shows the ground track and a one-minute projection. **DATA** adds altitude. **COURSE** on each side sets the reference line for the corresponding VOR or approach display. **NO NAV** means there is no received navigation signal. The plan view uses true north. Neither an airport database nor a route is synthesized.

## Limits

This is a KSP guidance model. Airspeed commands use air-relative velocity, density, Mach and the local wind vector. The part menu changes the same speed setting. An external ground-speed command uses **GS HOLD** and a separate ground-speed target. A turn of the speed dial returns to airspeed. **SPD LIM** and **V/S LIM** flag envelope restrictions or altitude capture. An established hold survives the map view while the same active vessel still has authority. Flight director guidance, speed and rate limits, minima and mode transitions are approximations. There is no independent dual-computer redundancy. N1 thrust limit, route guidance, level change, approach capture, control-wheel steering, radio navigation receivers, traffic and radar returns are outside this preview. Unavailable keys have no active click target. See the [flight checks](flight-acceptance.md).

The layout references were [MAX cockpit panels](https://www.aviationhunt.com/b737-max-cockpit-panels/), [mode control panel](https://www.aviationhunt.com/b737-mode-control-panel/) and [EFIS controls](https://www.aviationhunt.com/b737-efis-control-panel/). The mod builds its own meshes and display images.
