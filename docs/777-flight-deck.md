# 777 flight deck

The 777-200ER and 777-300ER use the same panel layout in this preview. The shorter model shifts the entire flight deck, hit targets and pilot positions by the forward plug length. The primary engine display uses the simulated PW4090 pressure ratio on the -200ER and GE90-115B fan speed on the -300ER.

[Left seat](../Pics/777-300ER-pilot.png) · [Mode control panel](../Pics/777-300ER-mcp.png) · [Centre pedestal](../Pics/777-300ER-pedestal.png) · [Overhead](../Pics/777-300ER-overhead.png) · [Standby compass](../Pics/777-300ER-compass.png) · [PW4090 instruments](../Pics/777-200ER-mcp.png)

## Flight instruments

Use Explore cabin and Walk to interact with the cockpit. A left or right click turns a rotary in the corresponding direction. Drag the right mouse button to look around. Moving the view cancels the click.

- Select F/D for hand-flown guidance on either pilot's display. The manual guidance channel has no control authority. A/P engages the common director when the flight conditions permit it. Either DISC key or a yoke disconnect cancels it.
- Set GS in knots, HDG in true degrees and ALT in feet. The adjacent HOLD keys capture the current value with the autopilot engaged. V/S LIM sets a vertical rate limit. LVL OFF recaptures the altitude. The A/T ARM key returns the throttle to manual control or enables automatic speed control with A/P engaged.
- Each side has its own display selector, navigation scale, centring, pressure reference, minimums and brightness. Use MAP, PLAN or ROSE. Display pages include state, checklist, radio, identification, engine, fuel flow, exit and target information. WXR and TERR report missing sensor data. The standby compass uses true heading.
- Select RTE on a [control display unit](../Pics/777-200ER-cdu.png). Type a flight ID and two four-letter airport identifiers. Use EXEC or the line key beside the field. CLR deletes a character. The right bottom line key clears the entry. LEGS summarizes the entries. PROG and POS show flight data. MCP transfers explicit target values to active guidance. The two scratchpads are independent.
- Enter a six-digit VHF frequency such as 120900 on the pedestal, then press XFR. Both radios tune the same channel in 25 kHz steps. CALL sends a request through the optional tower interface.

## Overhead and failures

Use ELEC, HYD PAGE, FUEL PAGE or AIR to inspect a system. Press the selected key again to return to the flight control page.

- BAT supplies essential indications. EXT requires ground contact. An APU start requires electrical power and fuel. The APU takes about 46 simulated seconds to reach full speed. APU GEN and APU AIR independently supply the bus ties and the air system.
- For a [right-side power loss](../Pics/777-300ER-isolated.png) in this simulation, turn off GEN R and open TIE R. The right displays, CDU and radio go dark. The opposite station remains available. The standby compass remains visible on a total electrical loss. Restore GEN R or the tie and compare the [electrical page](../Pics/777-300ER-electrical.png).
- Each engine needs one operating main pump on its side or an open crossfeed to an operating pump on the other side. The manual fuel switches still take precedence. Guidance requires both engines, both AC buses and at least one hydraulic supply.
- Pack availability controls the cabin altitude calculation. Selecting anti-ice adds an estimated bleed penalty to available thrust when the associated engine bleed is open. TEST illuminates the indicators for two seconds. WARN and CAUT acknowledge the current alerts. The seat belt switch changes an indication on the upper display.
- The exterior switches share the aircraft lighting state. Ground and gear conditions still apply to turnoff and taxi beams. The switch selections, APU speed and simulated cabin altitude are saved with the part.

## Reference and limits

The [777-200ER cockpit photograph](https://aviationsmilitaires.net/v3/kb/aircraft/show/5033/boeing-777-200er) informed the arrangement of the forward displays and quadrant. A [pilot's photograph of the 777](https://note.com/jetpilot_toru/n/ne01244ca329d) shows the centre pillar, compass, keypad surrounds, overhead lighting controls and panel fixings. The generated materials retain a darker finish across this fleet.

The simulator uses KSP surface velocity and true north. It has no magnetic model, route sequencing, independent automatic landing channels, ice accumulation, weather radar or terrain database. The fuel resource remains a single reservoir. Pressure, generator switching, anti-ice loads and engine instruments are approximations. Batteries have no capacity model. Breaker banks and audio fittings are visual. The photographs are references only. The previews use the generated meshes and simulated data in Unity.
