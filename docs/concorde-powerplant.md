# Concorde engine installation

The four Olympus engines occupy two paired nacelles. Each inlet has a swept lip, two moving ramps, a diffuser and a recessed compressor. The heat shields terminate at four primary nozzles with alternating actuated and follower petals. Each pair of secondary buckets pivots around a transverse axis. The reheat plume is a separate effect and extends aft of the wing.

![Wing and engine alignment](../Pics/Concorde-alignment.png)
![Secondary nozzle detail](../Pics/Concorde-buckets.png)

## What to look for

- With reverse stowed below Mach 0.55 the secondary buckets sit at 21 degrees. They open progressively to the divergent setting by Mach 1.1. The interpolation is a simulation.
- Select reverse on the ground. The two curved lips meet across each exhaust. In this model the reverse stop follows the geometry of those lips.
- Watch the trailing edge. The inboard pair is limited to nine degrees in either direction. The middle and outer pairs have 23.5 degrees of travel. Each nacelle sits under a fixed section of wing.
- Listen at the front and rear of each engine. The emitters use the same engine centres and inlet and exhaust stations as the visual model.

![Ground setting](../Pics/Concorde-exhaust.png)
![Reverse](../Pics/Concorde-reverse.png)

## Evidence and limits

The [Smithsonian photograph of F-BVFA](https://airandspace.si.edu/collection-media/NASM-2005-6287) informed the exhaust rings, cheeks and the curvature of the buckets. The [side and plan views of G-BOAG](https://d2j6dbq0eux0bg.cloudfront.net/images/13985219/892329805.jpg) informed the installation outline. The geometry is original, with estimated station and section dimensions.

The [intake](https://www.heritageconcorde.com/air-in-take-system), [primary and secondary nozzle](https://www.heritageconcorde.com/variable-exhaust-nozzles) and [flight control](https://www.heritageconcorde.com/pfcu) descriptions are from Heritage Concorde. The model approximates intake pressure scheduling. A single moving assembly per engine drives the primary petals to keep draw calls low. Each secondary bucket moves independently of the primary nozzle. Contact uses a compound box approximation. This preview does not model individual hydraulic jacks, compressor flow or certified thrust curves.
