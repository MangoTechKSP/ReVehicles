# Airbus A321XLR · A321-253NY

The reference is the CFM-powered launch configuration operated by Iberia. The cabin follows the 182-seat layout. The five-tank option is a modeling choice. No claim is made about the exact fuel fit of an individual airframe. ReVehicles supplies its own liveries.

## Before departure

Place one **ReVehicles A321XLR** in the SPH. Its single RVJet module operates the aircraft. Assign a pilot and open **Flight deck**. The model has two pilot positions, 14 suites numbered 1A through 7F in pairs and 168 economy seats numbered 21 through 48 in sixes. A missing stock or replacement IVA model leaves the occupied seat visually empty.

Use **Explore cabin** and **Walk**. WASD moves relative to your heading. Q and E change your eye height. Hold Shift to move faster, and drag with the right or middle mouse button to look. The flight deck door starts closed. Click the door from either side, use the view strip or select the flight deck door control in the part menu. Let the leaf clear the aisle. Step out of its path if it pauses. Boarding door controls are separate. Click an available seat to sit and **Stand & walk** to return to the aisle.

Once seated, point at the screen in front of you and click to display altitude above sea level, surface speed and heading. Click again to blank the display, then click once more for the welcome card. Leaving the seat clears the page. The 14 suites have angled monitors. Row 21 uses six screens on the cabin divider. Rows 22 through 48 use the screens on the seatbacks ahead. The data come from KSP, with one refresh per second while the information page is visible.

Check mass before departure. The modeled baseline is 54.5 t, based on a maintenance mass in the airport planning document. It is an estimate for this installation. The default load is 5,440 LiquidFuel units or 27.2 t. With an illustrative 100 kg per occupied position including baggage, the total would be 100.1 t. Full fuel and all seats at that allowance would exceed 101 t. KSP crew mass may differ. Treat the weight limits as reference values and inspect the actual vessel mass.

| Weight variant 100 | Reference mass |
| --- | ---: |
| Ramp | 101.4 t |
| Takeoff | 101.0 t |
| Landing | 79.2 t |
| Zero fuel | 75.6 t |

## Five-tank system

Use **FUEL** on the ECAM control panel to see quantities and modeled transfers. The two engines use the wing supply. The total mass stays in a single KSP LiquidFuel resource. Internal transfers must conserve it. Reload restores auxiliary and centre quantities, with the remainder assigned equally to the wings. External refueling fills wings, then centre, then both additional tanks proportionally.

| Tank | Usable litres |
| --- | ---: |
| Both wings | 15,380 |
| Centre | 8,150 |
| Rear centre tank | 12,961 |
| Forward additional centre tank | 3,121 |
| Total | 39,612 |

At 0.785 kg/L this is 31,095.42 kg or 6,219.084 LiquidFuel units. The powered transfer model starts feeding the wings from the centre tank after 450 kg of space opens. In flight the two auxiliary tanks replenish the centre tank after 500 kg of space opens. Approximate aggregate rates are 8 kg/s and 6 kg/s respectively. The transfer schedule, moment arms, equal wing split and dry CG at 25% MAC are simulation estimates. Actual transfer laws and the flight manual CG envelope have not been established. The displayed CG uses a 4.1935 m reference chord.

## Air data and high lift

Use the speed tape marked **CAS KT**. The XLR estimates calibrated airspeed from wind-relative dynamic pressure and Mach using a [subsonic pitot relation](https://ntrs.nasa.gov/api/citations/19800015804/downloads/19800015804.pdf#page=30). The correction assumes dry air, caps its Mach factor at one and falls back to equivalent airspeed if sound speed is unavailable. Ground speed is a separate readout. The autopilot uses the existing heading and altitude controller.

Select 2 or 3 by advancing the lever at low taxi speed with both main legs supporting the aircraft. The departure setting persists through liftoff until the lever returns to 1 or clean. Selecting a landing setting in flight and then slowing on the runway does not move the flaps back to the departure angles.

| Setting | Slats | Flaps | Modeled maximum CAS in knots |
| --- | ---: | ---: | ---: |
| 1 | 18 | 0 | 260 |
| 1+F | 18 | 10 | 218 |
| 2 approach | 22 | 14 | 206 |
| 2 departure | 22 | 16 | 201 |
| 3 departure | 22 | 23 | 196 |
| 3 approach | 22 | 26 | 191 |
| FULL | 27 | 34 | 180 |

The type data also lists 14 degrees for a CONF 2 departure. The simulation selects the 16-degree option. **FLAP VFE** follows actual flap travel, including during retraction. **GEAR VLO** checks extension against 250 knots and retraction against 220. **GEAR VLE** checks for 280 knots or Mach 0.67 with the gear out. **TYRE SPD** uses the faster loaded main wheel's longitudinal speed relative to the supporting surface, with a 204.2-knot limit. A speed alert sounds a chime unless muted. Stall and landing gear warnings take priority. These indications do not model structural damage.

## What to inspect

- The rear belly extends beneath the rear centre tank. The dorsal SATCOM fairing is positioned from side photographs. The pressure barrel retains the two overwing exits on each side. The third door pair is plugged for this cabin. Inspect [the door panel](../Pics/A321XLR-door3.png) and [the aft fairing](../Pics/A321XLR-rct.png).
- The two 143.05 kN LEAP-1A33X engines have separate 18-blade rotors. Inspect [the inlet](../Pics/A321XLR-fan.png). Rated static takeoff thrust is a calibration point. In-game performance remains approximate.
- The inboard flap has a single slot and an exposed sliding linkage. The outboard assembly keeps its aft element. At detent 1 the slats can extend without trailing flap. On departure the model chooses 16 and 23 degrees for detents 2 and 3. On approach those positions use 14 and 26 degrees. FULL uses 27 degrees of slat and 34 degrees of flap. The 14-degree alternate takeoff selection is not a separate pilot input.
- The main tires are modeled at 1.270 m diameter by 455 mm, with a 927 mm pair spacing. The nose tires have a 762 mm diameter and a 500 mm pair spacing. Main track is 7.590 m and wheelbase is 16.906 m. The oleo stroke, uplock geometry, door linkage and retraction curves are fitted to the model.
- [Business](../Pics/A321XLR-business.png) features a lit headphone recess, power sockets, curved wood trim and shared fabric and leather relief maps. The cabin has individual inward-facing seats. The eye and the native character follow the same 43-degree estimated angle. [Economy](../Pics/A321XLR-economy.png) has three seats either side of the aisle. Rows 21, 28 and 29 have no interactive seatback tables in front of them. The other 150 tray positions are independent. Screens are static welcome graphics. Seat conversion to beds, video playback and armrest tables are outside this preview.

## Reference trail

[Airbus delivery announcement](https://www.airbus.com/sites/g/files/jlcbta136/files/2024-10/en_-_iberia_a321xlr_delivered_from_hamburg.docx_0.pdf) and [Iberia passenger information](https://grupo.iberia.com/news/13112024/iberia-launches-the-new-a321xlr-worldwide) establish the launch operator, engine family and cabin. The [Iberia gallery](https://grupo.iberia.com/imagelibrary?category=a321-xlr&mode=inclsub), [seat layout](https://www.aerolopa.com/ib-32q), [suite photographs](https://onemileatatime.com/iberia-business-class-a321xlr/) and [economy photographs](https://runwaygirlnetwork.com/2024/11/what-to-expect-in-economy-class-on-the-worlds-first-a321xlr/) informed the furnishings. Seat pitch, service locations and several window stations were reconstructed.

[EASA A.064, A321 section](https://www.easa.europa.eu/en/downloads/16507/en#page=99) supplies usable volumes and the NY high-lift schedule. See also the [UK CAA type data](https://www.caa.co.uk/Documents/Download/3934/ca692457-336e-4190-840e-cd26cf498935/4023#page=109), [EASA engine data](https://www.easa.europa.eu/en/downloads/20086/en#page=9), [Airbus airport planning manual](https://www.aircraft.airbus.com/sites/g/files/jlcbta126/files/2025-07/AC_A321_20250715.pdf#page=408), [XLR development presentation](https://www.fzt.haw-hamburg.de/pers/Scholz/dglr/hh/text_2024_01_11_A321XLR.pdf#page=13), [Safran landing gear](https://www.safran-group.com/products-services/airbus-a321xlr-landing-gear-0) and [Airbus fuel-system explanation](https://safetyfirst.airbus.com/avoiding-fuel-spills-on-a320-family-aircraft/).

These notes describe a KSP simulation. They are unsuitable for real aircraft operation.
