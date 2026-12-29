# Airbus A319-151N

This engineering preview uses the 156-seat passenger arrangement, LEAP-1A24 engines, blended sharklets and the standard-height A319 fin. The [earlier A319-112](A319-112.md) has 124 seats, CFM56-5B6 engines, wingtip fences, one overwing exit per side and an optional airstair. The new version has two overwing exits per side. Its passenger layout comes from Airbus planning data. It does not reproduce the cabin of the flight-test airframe.

## Reference stations

The [Airbus airport planning manual](https://www.airbus.com/sites/g/files/jlcbta136/files/2023-05/Airbus-techdata-AC-A319_0523.pdf) gives distances aft of the nose. Subtract the station from 21.06 m for local model z. The manufacturer's [first flight photographs](https://www.airbus.com/en/newsroom/news/2017-03-and-now-there-are-three-the-a319neo-performs-its-first-flight) informed the winglet roll, installation of the nacelle and tail profile.

| Feature | Reference | Manual pages |
| --- | --- | ---: |
| Overall length, wing span, tailplane span | 33.84 m, 35.80 m, 12.45 m | 42–43 |
| Nose gear station, wheelbase, main track | 5.07 m, 11.04 m, 7.59 m | 42 |
| Inlet station, lateral offset | 9.54 m, 5.75 m | 43 |
| Static clearance range for the LEAP nacelle | 0.46–0.47 m at maximum ramp mass, 0.56 m at 40 t | 49 |
| Entry, overwing and rear door stations | 5.04 m, 12.83 m, 13.68 m and 25.81 m | 70 |
| Nacelle envelope and inlet rake | 2.60 m across, 2.52 m high, 0.18 m difference from top to bottom lip | 125–126 |

The [type certificate](https://www.easa.europa.eu/en/downloads/16507/en#page=139) identifies the -151N powerplant. The [engine certificate](https://www.easa.europa.eu/sites/default/files/dfu/EASA_E110_TCDS_Issue_13_LEAP-1A-1C.pdf#page=8) gives 10,680 daN per engine at takeoff. The reference combined thrust is 213.6 kN. The inlet, 18 swept fan blades, spinner, pylon, cowl joint, core and bypass nozzle use separate profiles. The reverser sleeve is shown stowed. The fan speed is an animation cue.

We model WV055 with ramp, takeoff, landing and zero-fuel limits of 75.9, 75.5, 63.9 and 60.3 tonnes from pages 34–35. The 41.625 t empty reference on page 136 plus 23,740 L at 0.785 kg/L gives 60.2609 t before payload. Fuel is pooled in one resource. The controller does not enforce dispatch limits. The 0.51 m static ground clearance represents an intermediate load. The simulation uses approximate thrust, drag and suspension curves.

## Interior and controls

Page 59 shows 26 rows, two galleys, two lavatories and five attendant positions. We used 30 inches for the first three intervals, 28 inches for ordinary remaining rows and extra space near both exits. The drawing does not assign every pitch. The dark seats, contrasting headrests and lighting draw on [China Southern A319neo cabin photographs](https://www.businessinsider.com/photos-worlds-first-a319neo-passenger-flight-china-southern-airbus-2022-3) and [a high-density A319 trip report](https://economyclassandbeyond.boardingarea.com/2023/01/05/trip-report-birthday-adventures-to-geneva-easyjet-ezs1493-geneva-to-birmingham/). These references show different seating plans. Passengers depend on native game crew models or their installed replacements.

- Move down the aisle to rows 9–11. All four exit panes remain unobstructed. The other 58 shades move individually. The backs of rows 9, 10 and 26 omit working trays to keep the exit paths clear or because there is no row behind them.
- Use either PFD/ND XFR button to swap the primary flight display and navigation display on that pilot's side. The ECAM/ND selector routes the systems display to the captain or first officer. Left and right clicks turn the selector in opposite directions. Return to NORM before leaving the flight deck. The [system page](../Pics/A319neo-ecam-left.png) follows the display switching description in [FCOM DSC-31-30](https://pdfcoffee.com/a320-fcom-dec-2021-pdf-free.html). The layout was informed by [A319](https://www.flickr.com/photos/140911409@N05/43481854271) and [A320neo](https://www.flickr.com/photos/141623095@N04/30556856270) panels.
- Both A319s now use 27 degrees of slat travel and 40 degrees of trailing flap at FULL. See [Airbus flight deck briefing, page 81](https://ads-b.ca/a320/A319-320-321_Flight_Deck_and_Systems_Briefing_for_Pilots.pdf#page=81). Configuration 1 can extend slats alone. Configuration 1+F adds 10 degrees of flap. The A318 steep approach mode is specific to the A318.

See the [validation record](validation.md#0017-alpha1---airbus-a319-151n) for measured results and checks pending in KSP.
