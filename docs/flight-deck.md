# Flight deck seats and controls

## What to look for

Enter Explore cabin on a parked aircraft. Look down the central passage and turn around with the right or middle mouse button. The back of each seat has head restraint guides, a moulded cover, a pocket and a lumbar adjustment wheel. Each seat also has individual shoulder latches, webbing adjusters, lap belts and a rotary buckle. The restraints depict an empty seat. They do not attach to a Kerbal or animate. A missing native crew model leaves the seat visually empty.

| Family | Cover and support | Views |
| --- | --- | --- |
| Boeing 737 | Grey pile, a recessed seat pan around the column, scissor lift, release bar and curved tracks | [Captain](../Pics/737-9-pilot-seat.png) · [Fleece](../Pics/737-9-pilot-cloth.png) · [Tracks](../Pics/737-9-pilot-base.png) · [Back](../Pics/737-9-pilot-rear.png) |
| Airbus single aisle | Blue moquette, full-width pan, enclosed electric lift and side switches | [Captain](../Pics/A320neo-pilot-seat.png) · [Cloth](../Pics/A320neo-pilot-cloth.png) · [Lift](../Pics/A320neo-pilot-base.png) · [Back](../Pics/A320neo-pilot-rear.png) |

The covers are original procedural surfaces. The pile follows a field of small curved tufts. The Airbus cover has a broken-twill weave. Back, pan and head restraint have individual pattern coordinates, matching relief, edge darkening and local contact shadows. The cord follows the rolled edge. Webbing and leather have separate gloss and normal maps. All tiles have mip chains, trilinear filtering and anisotropic filtering. The seats share three materials. The six RGBA32 texture chains consume approximately 5.67 MiB per constructed interior before driver overhead. They release their CPU pixel storage on upload. No extra seat renderer is active in the distant model.

The [737 seat pan supplier](https://www.generation-global.com/products/pancover-captain-firstofficer-seat), [removed IPECO seats](https://www.oncealoft.com/product-page/737-ipeco-j-rail-cockpit-seats-set-x), [A320 pilot seat photographs](https://fishki.net/1297511-kreslo-pilota-airbus-320.html) and [737 sidewall construction](https://www.sjap.nl/soaked-insulation-blankets-causing-ice-on-sidewalls-737-678900/) informed the materials, rails and fittings. Operators use different seats and replacement covers. Family styling, dimensions and upholstery wear are estimates. The seat base, trim wheels and armrests are fixed in their depicted positions.

## Boeing 737 MAX 8 and MAX 9

Look down at the [two radios](../Pics/737-9-vhf.png) on the aft pedestal. Use the MHz and kHz knobs to adjust the standby channel in 1 MHz and 25 kHz steps. Left-click to increase, right-click to decrease. Exchange active and standby with the double arrow. MIC selects the transmitter, indicated by a green bar. The active channel on the selected radio feeds the tower interface. The flight deck window also offers direct frequency adjustment.

Use the bottom right key beside the [CDU request line](../Pics/737-9-clearance.png) on either side to request clearance. A tower service must be connected for a reply. The two radios share one outbound channel, with independent tuning memories. The layout is a simulation control adaptation.

## Airbus A319neo, A320neo and A321neo

Each pilot can exchange the primary flight and navigation displays using PFD/ND XFR. Set ECAM/ND XFR to CAPT or F/O to put the system page on a navigation display. NORM restores the normal route. The lower ECAM pages include engine, door, wheel, flight controls and status. The radio panels have separate tuning memories. Use the audio selector to choose the transmitting radio. WX NO DATA means that no weather returns are simulated.

At detent 1 the slats can move without the trailing flaps. The model uses equivalent airspeed in place of indicated airspeed. From the clean position in flight, CONF 1 extends the slats to 18 degrees. At low speed, CONF 1+F also extends the flaps to 10 degrees. The model retracts the flaps near 210 kt while keeping the slats deployed. A320-251N FULL is 27/40 per [UK.TC.A.00010 issue 7, page 45, note **](https://www.caa.co.uk/Documents/Download/3934/ca692457-336e-4190-840e-cd26cf498935/4023#page=45). The A321-251NX uses 27/34. These are game controls, with approximate motion timing and force coefficients.
