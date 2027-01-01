# Fleet goals and production order

Build a fleet of single-part aircraft for KSP 1.12.5. Start with passenger aircraft. Each aircraft has one controller, a usable cockpit, a navigable interior and a separate acceptance record. A family designation never counts as a delivered variant. Each named variant needs geometry, mass, propulsion and cabin checks of its own.

## How we decide when a model is ready

1. Pin down a real variant, engine option, cabin configuration and reference date. Collect manufacturer station drawings and photographs from the front, side, rear, deck, vestibules, cabin and wheel wells. Record estimated dimensions.
2. Check length, span, height, landing footprint, ground clearances, door stations and eye points. Inspect the silhouette and details such as intake shape, blade clearance, nacelle termination, exit spacing and the number of wheels. Compare moving and resting states.
3. Inspect pilot sightlines, legible displays, clickable controls, independent doors, seats, service units, galleys and walk paths. Use only native IVA appearances. Preserve a reserved seat when a mesh is unavailable. Verify the tutorial, toolbar, alternate navigation and input release.
4. Sweep every actuator, including high lift, gear, doors and asymmetric elastic wing loads. Test command authority, fuel use, warnings, control recovery and guidance. Check stock, FAR, ReAtmo and the combined installation for duplicated forces. Exercise ReCam and ReCity or ReCivil adapters where available.
5. Compare close, distant, interior and full-manifest performance. Track triangles, material groups, draw cost, memory and frame time separately. Record an independent review. Keep original renders in Pics and label the build used.
6. Tag an engineering preview with its checks, known defects and installation archive. A qualified aircraft needs KSP 1.12.5 loading, taxi, takeoff, manual and automatic flight, approach, landing, reload and teardown on a permitted test machine. Local Unity renders and CPU tests cannot substitute for that evidence.

Use 0.0.1 for the first qualified aircraft and increment the patch for each additional aircraft. Use a minor version for a major capability change. Engineering previews carry an alpha suffix. Keep earlier aircraft in the regression suite as the common systems evolve.

## Passenger queue

Each row is one aircraft. The order prioritizes the first pair, then common derivatives, then additional families. Estimates are planning ranges in engineering person-days for one variant, including research, modeling, tests and review. They assume shared tooling and flight-test access. They are not release dates.

| Order | Priority | Aircraft | Days | Distinguishing work |
| ---: | --- | --- | ---: | --- |
| 1 | P0 | 737 MAX 9 | 90-150 | LEAP-1B lower nacelle, long body, deck and base systems |
| 2 | P0 | A320neo (A320-251N) | 65-110 | LEAP-1A, sidesticks, FCU, six display units and door stations |
| 3 | P1 | 737 MAX 8 | 22-38 | Shorter barrel, exits, rotation and tail clearance |
| 4 | P1 | A321neo (A321-251NX ACF) | 30-48 | Long fuselage, exit layout, wing and high lift |
| 5 | P1 | 737-800W | 38-58 | CFM56-7B intake, NG deck, wingtip options |
| 6 | P1 | A320-214 | 30-50 | CFM56-5B4, LCD deck, fences and 150 seats. [Engineering preview](validation.md#006-alpha1---airbus-a320-214) |
| 7 | P1 | [737-700](737-700.md) | 24-42 | Plain tips, CFM56-7B24, 128 passengers and one overwing exit per side. [Engineering preview](validation.md#007-alpha1---boeing-737-700) |
| 8 | P1 | [A319-112](A319-112.md) | 24-42 | CFM56-5B6, 124 seats, dual radios and integral stairs. [Engineering preview](validation.md#008-alpha1---airbus-a319-112) |
| 9 | P1 | [737-900ERW](737-900ER.md) | 25-46 | 204 seats, mid exits, CFM56-7B27 and two-position skid. [Engineering preview](validation.md#009-alpha1---boeing-737-900er) |
| 10 | P1 | [A321-231](A321-231.md) | 30-52 | 185 seats, V2533-A5, wingtip fences and four door positions per side. [Engineering preview](validation.md#0010-alpha1---airbus-a321-231) |
| 11 | P1 | [737-300](737-300.md) | 45-70 | Classic EFIS, CFM56-3B1, open main wells and triple slots. [Engineering preview](validation.md#0011-alpha1---boeing-737-300) |
| 12 | P1 | [737-400](737-400.md) | 25-45 | EIS, paired exits, fixed skid with a crush cartridge. [Engineering preview](validation.md#0012-alpha1---boeing-737-400) |
| 13 | P1 | [737-500](737-500.md) | 22-38 | Short Classic, four-seat exit row, thrust gates and pilot lighting. [Engineering preview](validation.md#0013-alpha1---boeing-737-500) |
| 14 | P1 | [737-600](737-600.md) | 20-38 | Three-piece main doors, display source selection and short NG wing loading. [Engineering preview](validation.md#0014-alpha1---boeing-737-600) |
| 15 | P1 | [737-200 Advanced](737-200.md) | 50-84 | JT8D-17s, linked target reversers, analog deck and asymmetric 102-seat cabin. [Engineering preview](validation.md#0015-alpha1---boeing-737-200-advanced) |
| 16 | P1 | [A318-112](A318-112.md) | 28-46 | 107 passengers, CFM56-5B9/P, taller fin and steep approach. [Engineering preview](validation.md#0016-alpha1---airbus-a318-112) |
| 17 | P1 | [A319neo](A319neo.md) | 24-40 | LEAP-1A24, 156 seats, dual overwing exits, transfer switches and loaded climb tests. [Engineering preview](validation.md#0017-alpha1---airbus-a319-151n) |
| 18 | P1 | [A321XLR](A321XLR.md) | 35-60 | A321-253NY with five tanks, mixed high lift, larger wheels and a 182-seat cabin. [Engineering preview](validation.md#0018-alpha1---a321xlr-and-flight-deck-access) |
| 19 | P2 | [747-400](747-400.md) | 110-175 | Four RB211 engines, 299 seats on two decks and body gear steering. [Engineering preview](validation.md#0019-alpha1---boeing-747-400) |
| 20 | P2 | [747-8 Intercontinental](747-8I.md) | 85-145 | Longer upper deck, GEnx nacelles, raked tips and a 364-seat cabin. [Engineering preview](validation.md#0020-alpha1---boeing-747-8-intercontinental) |
| 21 | P2 | [757-200](757-200.md) | 70-110 | PW2037, blended winglets, 193-seat cabin, independent fuel switches and eight exits. [Engineering preview](validation.md#0021-alpha1---boeing-757-200) |
| 22 | P2 | [757-300](757-300.md) | 28-48 | PW2043, 234 seats, retracting tail skid and paired wing exits. [Engineering preview](validation.md#0022-alpha1---boeing-757-300) |
| 23 | P2 | [767-300ER](767-300ER.md) | 65-100 | CF6 twin, 216 seats, overhead plug doors and off-wing slides. [Engineering preview](validation.md#0023-alpha1---boeing-767-300er) |
| 24 | P2 | [767-200ER](767-200ER.md) | 26-46 | Factory wingtips, CF6-80C2B4F, 174 seats and single overwing exit per side. [Engineering preview](validation.md#0024-alpha1---boeing-767-200er) |
| 25 | P2 | [777-300ER](777-300ER.md) | 80-130 | GE90-115B, six-wheel trucks, 212 seats in four cabins and ten exits. [Engineering preview](validation.md#0025-alpha1---boeing-777-300er) |
| 26 | P2 | [777-200ER](777-200ER.md) | 46-78 | PW4090, 60.93 m wing, eight doors and 276 Polaris-layout seats. [Engineering preview](validation.md#0026-alpha1---boeing-777-200er) |
| 27 | P2 | [787-9](787-9.md) | 85-135 | GEnx chevrons, composite wing response, five-level window tints, dual HUDs and 257 seats. [Engineering preview](validation.md#0027-alpha1---boeing-787-9) |
| 28 | P2 | [787-8](787-8.md) | 35-58 | Short body, 78H cabin, 22.78 m wheelbase and GEnx-1B70. [Engineering preview](validation.md#0028-alpha1---boeing-787-8) |
| 29 | P2 | [787-10](787-10.md) | 35-60 | 68.30 m stretch, semi-levered main gear, GEnx-1B76 and 78J cabin. [Engineering preview](validation.md#0029-alpha1---boeing-787-10) |
| 30 | P2 | [A330-300](A330-300.md) | 70-115 | Preview. Widebody control surfaces, PW4168A engines, gear and 3M3 cabin |
| 31 | P2 | A330-200 | 32-55 | Shorter aft barrel and vertical stabilizer |
| 32 | P2 | A330-900 | 45-80 | Trent 7000, wingtip and Airspace cabin |
| 33 | P2 | A340-300 | 75-120 | Four engines and center gear |
| 34 | P2 | A340-600 | 75-125 | Stretched fuselage, larger wing and four-wheel center bogie |
| 35 | P2 | [A380-841](A380-841.md) | 130-210 | Engineering preview. Four Trent 970-84s, five landing gear assemblies, dual keyboard stations and the 469-seat 38A cabin with independent deck visibility |
| 36 | P2 | A350-900 | 85-135 | Wing twist, deck and Trent XWB |
| 37 | P3 | 707-320B | 80-130 | Early jet wing, vents, JT3D and flight engineer station |
| 38 | P3 | 727-200 Advanced | 85-140 | S-duct, T-tail, aft stairs and triple-slotted flaps |
| 39 | P3 | A300-600R | 75-120 | Early Airbus widebody, center panel and cargo floor |
| 40 | P3 | A310-300 | 60-100 | Revised wing, tip fences, short cabin and trim tank |
| 41 | P3 | COMAC C919 | 65-105 | LEAP-1C installation, windows and avionics |
| 42 | P3 | COMAC C909 (ARJ21-700) | 60-100 | Rear-mounted CF34s and five-abreast seating |
| 43 | P4 | Embraer ERJ 145 | 55-90 | Rear turbofans, narrow aisle and T-tail |
| 44 | P4 | Embraer ERJ 135 | 24-40 | Short barrel and proportion changes |
| 45 | P4 | Embraer ERJ 140 | 22-38 | Intermediate barrel and cabin |
| 46 | P4 | Embraer E170 | 50-85 | Underwing engines and four-abreast cabin |
| 47 | P4 | Embraer E175 | 38-65 | Longer cabin and wingtip configuration |
| 48 | P4 | Embraer E190 | 48-78 | Larger wing, CF34-10 and landing gear |
| 49 | P4 | Embraer E195 | 28-48 | Fuselage stretch, balance and exits |
| 50 | P4 | Embraer E190-E2 | 55-90 | Geared fans, new controls and wing |
| 51 | P4 | Embraer E195-E2 | 35-58 | Higher aspect ratio and extended cabin |
| 52 | P4 | Airbus A220-300 | 55-90 | Geared turbofans and five-abreast cabin |
| 53 | P4 | ATR 72-600 | 65-105 | Propeller governing, high wing and rear boarding |
| 54 | P4 | De Havilland Canada Dash 8-400 | 55-95 | Tall landing gear and six-blade propellers |
| 55 | P4 | [Concorde](Concorde.md) | 170-260 | Preview. Four period-inspired liveries, moving nose and visor, variable intakes, reheat, fuel trim, engineer station and two passenger cabins |

## Later branches

| Priority | Branch | Candidate variants | Engineering target | Days per type |
| --- | --- | --- | --- | ---: |
| P5 | Narrowbody freight | 737-800BCF, 737-400SF, A320P2F, A321P2F | Main-deck cargo doors, reinforced floors, barriers, rollers, containers and moving load distribution | 35-70 |
| P5 | Large freighters | 747-400F, 747-8F, 767-300F, 777F, A330-200F | Nose or side loading as applicable, kneeling or level floors, cargo crew deck and ground support | 55-110 |
| P5 | Special-service derivatives | C-40A, P-8A, E-7A, A319CJ transport, A320-family government transport | Variant-specific exterior fairings, antennas, cabins, crew stations and flight behavior | 45-95 |
| P6 | Trainers and touring aircraft | Cessna 152, 172S, 182T, Piper PA-28, Cirrus SR22 | Piston engine, mixture, propeller, fixed gear, small cockpit and direct controls | 30-65 |
| P6 | Light piston twins | Diamond DA62 | Twin piston engines, independent propellers, retractable gear, passenger cabin and baggage compartments | 40-80 |
| P6 | Business and private aircraft | Beechcraft King Air C90, 350, 360, Pilatus PC-12, Citation CJ3+, Gulfstream G650ER, Falcon 7X, BBJ and ACJ | Pressurized cabins, turboprops, business jets, stairs, furnishings and baggage bays | 45-105 |
| P7 | Historic heavy transport | Antonov An-225 Mriya | Six engines, twin fins, nose loading, kneeling gear and an accessible cargo hold | 150-240 |

## Long-term requests after the passenger program

Finish the passenger queue first. Keep the previously requested freighters, special missions, general aviation and large transports in the plan. After those commitments, study the F-22 and J-20 as flight and handling simulations, followed by a Lamborghini road car (variant to be selected) and the Yangwang U9 Xtreme. These are planning entries only. A car needs its own suspension, tire contact, steering, drivetrain and interior validation.

Following the first two fighter aircraft, evaluate further fighters against the same visual, handling and performance checks. Extend the road lineup to other well-documented sports cars and production vehicles after the two initial examples.

The maritime program follows those commitments. Begin with the Gerald R. Ford class and Fujian, then passenger liners, cruise ships and merchant cargo vessels. Each ship needs hull lines, displacement and flotation, trim, propulsion and steering, deck and bridge access, sea-state behavior, distant views and measured performance. Document ship-specific features separately and distinguish reconstructed details from measured ones.

## Release record

For every aircraft, report the selected source configuration, measurements, reference links, controls, defects, test environment and screenshots in the versioned validation record. Keep projected variants out of the part catalog until their own implementation exists.
