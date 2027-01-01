# A380, A330 and 777 flight deck controls

These instructions describe the KSP add-on. The thrust levers, guidance, system pages and procedures are simulation controls. They are unsuitable for real flight training.

## From the pilot seat

Use the staging key (default **Space**) to activate the aircraft stage. Enter with the camera key (default **C**). Choose either pilot and use the changing button on the lower bar. On small screens, right- or middle-drag to look around and scroll to zoom. The moving parts use the same flight inputs as the normal cockpit view.

| Aircraft | Power | Steering | Guidance | Additional view |
|---|---|---|---|---|
| A380-841 | [Throttles](../Pics/Power-A388.png) | [Sidestick](../Pics/Column-A388.png) | [FCU](../Pics/Selectors-A388.png) | [Light switches](../Pics/Lighting-A388.png) |
| A330-300 | [Throttles](../Pics/Power-A333.png) | [Sidestick](../Pics/Column-A333.png) | [FCU](../Pics/Selectors-A333.png) | Look ahead |
| 777-200ER | [Throttles](../Pics/Power-B772.png) | [Yoke](../Pics/Column-B772.png) | [MCP](../Pics/Selectors-B772.png) | [Pedestal](../Pics/Pedestal-B772.png) |
| 777-300ER | [Throttles](../Pics/Power-B77W.png) | [Yoke](../Pics/Column-B77W.png) | [MCP](../Pics/Selectors-B77W.png) | [Pedestal](../Pics/Pedestal-B77W.png) |

See [777 control stands and reversers](777-stand.md) for the flap gates, fuel levers and reverse handles. Select **Look ahead** to return to the forward view. Selecting your seat again also resets the angle and zoom.

![Outboard A380 thrust release and numbered grips](../Pics/A388-quadrant.png)

- Left-drag the grip along its track or vertically. Release to hold the new command. All engines use KSP's shared power axis. A380 reverse levers remain on engines 2 and 3 only.
- When automatic thrust is active, press an outboard end button (red on the Airbus aircraft and dark on the 777) to take manual power while keeping guidance. Either button can disconnect but cannot rearm. Use the central A/THR key or the 777 ARM key to reselect automatic thrust. On the 777, **DISC** directly below ARM releases thrust. The outboard **DISC** keys disengage the autopilot.
- Hold your stick or a wheel horn to steer. Pull down for nose up, move right to roll right, then release. A large manual input overrides the hold. Press the red button on the stick or wheel to disengage the autopilot. The two Airbus sticks are independent. The inactive pilot's stick stays neutral.
- When walking, the add-on holds the last automatic thrust command locally until its movement lock clears. Release movement keys and switch to **Flight controls**. A new throttle command, an outside lock or loss of command authority cancels a pending transfer. No transfer is written to a different vessel.

![Captain's sidestick and thumb switch](../Pics/A388-stick.png)

## Press and turn

Press the face of a key. Its legend and any annunciator travel with the cap. Releasing on that same key commits one command. Dragging away cancels. A depressed key confirms finger contact only. The lamp, display or system page shows whether the command took effect.

| View | At rest | Depressed |
|---|---|---|
| A380 | [AP1](../Pics/A388-panel.png) | [AP1 held](../Pics/A388-stroke.png) |
| A330 | [AP1](../Pics/A333-panel.png) | [AP1 held](../Pics/A333-stroke.png) |
| 777-200ER | [A/P](../Pics/B772-panel.png) | [A/P held](../Pics/B772-stroke.png) |
| 777-300ER | [A/P](../Pics/B77W-panel.png) | [A/P held](../Pics/B77W-stroke.png) |

Left-click an encoder to increase, right-click to decrease. Holding repeats after 0.38 seconds. Repeat stops on movement, a different target or a view change. The guide uses an engineering approximation of the flight controls. Engage the flight hold in a stable airborne configuration before changing targets. Speed selects ground speed in knots. Altitude steps are 100 feet, heading steps are one degree and the V/S selector sets a vertical rate limit. This version has no managed route following or automatic landing.

On the A380, select **PULL** below the display to extend a keyboard. The 40 physical keys on each tray become selectable when the tray has extended. Select INIT to enter flight information or FCU on the pedestal to enter a guidance target. Use NEXT to choose a field, CLR to erase one character and ENT to submit. The two sides can edit independently.

![The G key held on the sliding tray](../Pics/A388-typing.png)

Select **Light switches** to see the six exterior lighting toggles. The seventh, cabin lighting, is on the right side of the overhead. Switching from the aircraft panel also moves the levers. Compare [lights off](../Pics/A388-lights.png) and [lights selected](../Pics/A388-switches.png). The light commands in this simulation are binary. Multi-position real aircraft logic is incomplete. The upper ribbed rocker and trigger on the new stick are visual details.

## Visual references and validation

The grip shells, keys, switch guards and actuators are original meshes. The [Qantas cockpit photograph](https://www.idntimes.com/science/discovery/5-fakta-airbus-a380-pesawat-penumpang-full-double-decker-terbesar-01-mcmrt-zr2km8) and [QF32 overhead photograph](https://qf32.files.wordpress.com/2015/08/overhead_panel_2113-564x840.jpg?w=640) informed the visual proportions. Travel distances and selector angles were chosen for visibility at a pilot eye point. Hardware dimensions have yet to be measured. The pictures here are Unity previews with simulated instrument samples. See [local test results](validation.md) and the [open flight checklist](flight-acceptance.md).
