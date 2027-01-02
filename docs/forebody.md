# Nose and flight deck review

[Browse all 32 front-quarter renders](../Pics/Forebody/). Aircraft names match the configuration identifiers. These are Unity 2019.4 batch renders. They use the same lens and view direction, with a different camera distance for each family. They are unsuitable for comparing absolute aircraft size.

| Airframe | Geometry change |
| --- | --- |
| [737 MAX 9](../Pics/Forebody/Max9-nose.png) and nine related 737s | The Alpha 27 bulb, side glazing, seals and wiper pivots now carry through to the regenerated catalogue dimensions. |
| [A320neo](../Pics/Forebody/A320Neo-nose.png), A318, A319 and A321 | Fuller forward sections, revised nose height, finer stitching around the nose and a ring of fasteners. |
| [747-400](../Pics/Forebody/B744-nose.png), 747-8 | Separate crown and keel curves before the upper-deck rise, better normals across the belly and paint boundary. |
| [757-200](../Pics/Forebody/B752-nose.png), 757-300 | Lifted and filled the pinched profile, followed the contours with forward partitions, sills and exit signs. |
| [767-300ER](../Pics/Forebody/B763-nose.png), 767-200ER | Revised lobe radii, continuous lighting across segmented sections and new front glazing spacing. |
| [777-300ER](../Pics/Forebody/B77W-head.png), 777-200ER | Filled the point under the windshield and corrected the pillar width and junction with the forehead. |
| [787-9](../Pics/Forebody/B789-nose.png), 787-8 and -10 | Rounded forward sections, swept dark retainers, reshaped contact between the windscreen and composite shell. |
| [A330-300](../Pics/Forebody/A333-nose.png) | Rounded forebody and center glazing, with an independent keel. |
| [A380](../Pics/Forebody/A388-head.png) | New front panes continue from the side glazing to the center post. The revised eye is 123 mm higher. Check the [runway view](../Pics/Forebody/A388-runway.png). |
| [Concorde](../Pics/Forebody/Concorde-profile.png) | Narrowed the moving forebody, fit the strips to its skin and contained the deck liner. The nose and visor remain separate moving assemblies. |

## Method and limits

The flight meshes are made in code. Short and stretched variants retain their shared forward fuselage where appropriate. For conventional widebodies a square-root profile near the tip is joined to the existing hand-fitted cross-sections. The join preserves the section value and longitudinal gradient. The engine-specific inlets, gear stations and wing stations remain independent. Concorde keeps its slender profile and moving nose pivot. Editor thumbnails use reduced geometry.

The [TUI 757 photo series](https://travelandmixpix.smugmug.com/Air/Thomson-Airways/Boeing-757s-of-Thomson-Airways), [777 close-up](https://www.planespotters.net/photo/688603/a6-dda-etihad-airways-boeing-777-ffx), [Delta A330](https://news.delta.com/media/image/47736), [A380 photographs](https://www.vedomosti.ru/business/galleries/2019/02/14/794110-airbus-prekratit) and [Heritage Concorde visor study](https://www.heritageconcorde.com/nose-and-visor-general) informed the visual checks. No third-party meshes or reference images are distributed. Intermediate profiles, strip angles and fitting locations are visual reconstructions. The renders show the default livery only.

Set `RV_NOSES=1`, an output folder via `RV_PREVIEW_OUTPUT` and a comma-separated list of `nose,head,profile` via `RV_PREVIEW_SHOTS` for `tools/Preview.ps1 -CabinChecks`. Set `RV_NOSE_LINER=1` and add `shell` to compare with the cabin hidden. The host checks 301 stations and 15 angles, including both poles. Use `RV_EXPORT_EDITOR_MODELS=1` with `-GeometryFleet` to regenerate the editor meshes in a separate output directory.
