# Airliner production plan

Estimates are engineering person-days per type, including original geometry, cabin and flight deck, rigging, propulsion, materials, simulation tuning, independent review and regression flights. Ranges are planning assumptions. Re-estimate after M3. They assume shared automation and access to an authorized flight-test machine.

| Order | Priority | Aircraft | Days | Main validation task |
|---:|---|---|---:|---|
|1|P0|Boeing 737 MAX 9|90–150|First airframe, LEAP-1B installation and common tooling|
|2|P0|Airbus A320neo|65–110|Fly-by-wire laws, sidesticks and ECAM|
|3|P1|Boeing 737 MAX 8|22–38|Shorter stations and rotation clearance|
|4|P1|Airbus A321neo|30–48|Stretched cabin, exits and high-lift system|
|5|P1|Boeing 737-800|38–58|CFM56 nacelles, NG deck and tips|
|6|P1|Airbus A319neo|24–40|Reduced span loading and cabin layout|
|7|P1|Airbus A320-214|30–50|Classic propulsion and wingtip fences|
|8|P1|Boeing 737-700|24–42|NG short body and trim envelope|
|9|P2|Airbus A220-300|55–90|Geared fans and five-abreast cabin|
|10|P2|Embraer E195-E2|55–90|High aspect ratio wing and deck|
|11|P2|COMAC C919|65–105|Local avionics and LEAP-1C integration|
|12|P2|Embraer E175|45–75|First-generation wing and flight deck|
|13|P2|ATR 72-600|65–105|Propeller governing and high wing|
|14|P2|De Havilland Dash 8-400|55–95|Long gear and six-blade propellers|
|15|P3|Boeing 787-9|85–135|Flexible composite wing and twin aisles|
|16|P3|Airbus A350-900|85–135|Wing twist, cockpit and Trent XWB|
|17|P3|Boeing 777-300ER|80–130|Main bogie steering and GE90|
|18|P3|Airbus A330-300|70–115|Widebody hydraulics and wing fences|
|19|P3|Boeing 767-300ER|65–100|Two-three-two seating and analog controls|
|20|P3|Airbus A340-600|65–115|Four engines and center gear|
|21|P4|Boeing 747-8 Intercontinental|110–175|Upper deck and body gear|
|22|P4|Airbus A380-800|130–210|Two full decks, ground handling and memory|

M2 requires successful loading, control, taxi, takeoff, approach, landing and reload on 1.12.5. M3 adds reference overlays, animation sweeps, cockpit interaction, performance captures and independent review. M4 repeats both gates on the A320neo. M5 admits each remaining aircraft individually in order. Publish a tagged change log with checks and open defects at every gate.
