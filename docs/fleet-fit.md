# Fleet inspection for 0.1.2-alpha.30

The offline Unity host built all 32 aircraft from the plugin source. Each row uses the last successful run for that variant, including the follow-up runs for the revised screen mounts, 787 door seals and A380 stairwell. The tests use generated meshes and simulated crew assignments. They do not launch KSP.

## Interpreting the counts

- **Controls** counts exposed input targets in the starting configuration. Each one passed the three viewport tests and a separate physical test. The physical test requires the right control ID and a first mesh hit within 3 mm of the target box from at least one available crew position. Reach is 2.45 m. This does not require both pilots to reach the same control.
- **Second pose** repeats physical picking after switching the 737 overhead banks or extending the A380 tables and moving the lighting switches. Its count includes unchanged controls. The dash indicates that this test used one pose. The [Concorde checks](validation.md) also exercise engineer switches separately.
- **Grip rays** checks manual control selection separately from panel inputs.
- **Seats** includes the flight deck. Oversized test meshes fill the editor and flight manifests. The host checks hide and restore at the occupied camera position, overlap between fitted test bodies and clearance from the hull. Actual Kerbal appearances depend on the live roster and model provider.
- **Retained** counts fitted meshes still present when the aircraft projects to one pixel. It measures model retention, not visual legibility at that distance.
- **Closed** and **Open** count generated cabin vertices tested against the local airframe profile before and after opening supported bins and tables. Each variant had zero flagged meshes at a tolerance of 0.5 mm in both samples. The same check covered 153,840 occupant vertices. These tests cannot exclude all intersections inside the cabin or between animation samples.

| Aircraft | Controls | Second pose | Grip rays | Seats | Retained | Closed | Open |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 737 MAX 9 | 153 | 153 | 20 | 180 | 91 | 632,268 | 649,418 |
| 737 MAX 8 | 153 | 153 | 20 | 164 | 78 | 603,947 | 619,347 |
| A320neo | 53 | — | 18 | 176 | 36 | 577,491 | 598,651 |
| A321neo | 53 | — | 18 | 208 | 36 | 653,516 | 680,096 |
| 737-800W | 112 | 112 | 20 | 162 | 34 | 596,543 | 617,703 |
| A320-214 | 39 | — | 18 | 152 | 32 | 522,655 | 542,731 |
| 737-700 | 117 | 117 | 20 | 130 | 35 | 547,545 | 562,969 |
| A319-112 | 50 | — | 18 | 126 | 36 | 487,626 | 505,568 |
| 737-900ERW | 122 | 122 | 20 | 206 | 38 | 842,745 | 867,123 |
| A321-231 | 54 | — | 18 | 187 | 40 | 759,170 | 780,184 |
| 737-300 | 121 | 121 | 20 | 130 | 36 | 655,493 | 673,435 |
| 737-400 | 125 | 125 | 20 | 148 | 36 | 727,972 | 747,732 |
| 737-500 | 130 | 130 | 20 | 110 | 36 | 587,435 | 601,809 |
| 737-600 | 123 | 123 | 20 | 110 | 38 | 650,591 | 664,965 |
| 737-200 Advanced | 120 | 120 | 20 | 104 | 37 | 681,238 | 695,330 |
| A318-112 | 51 | — | 18 | 109 | 37 | 507,046 | 522,854 |
| A319-151N | 53 | — | 18 | 158 | 37 | 575,480 | 594,122 |
| A321-253NY | 54 | — | 18 | 184 | 38 | 644,542 | 672,872 |
| 747-400 | 57 | — | 32 | 301 | 43 | 703,875 | 794,827 |
| 747-8 Intercontinental | 57 | — | 32 | 366 | 43 | 1,138,819 | 1,236,637 |
| 757-200 | 39 | — | 20 | 195 | 26 | 712,681 | 737,681 |
| 757-300 | 39 | — | 20 | 236 | 28 | 825,069 | 852,971 |
| 767-300ER | 39 | — | 20 | 218 | 32 | 860,683 | 914,611 |
| 767-200ER | 39 | — | 20 | 176 | 30 | 732,403 | 777,343 |
| 777-300ER | 305 | — | 20 | 214 | 160 | 1,162,019 | 1,227,375 |
| 777-200ER | 305 | — | 20 | 278 | 90 | 1,238,649 | 1,294,453 |
| 787-9 | 219 | — | 20 | 259 | 108 | 1,324,858 | 1,385,732 |
| 787-8 | 219 | — | 20 | 245 | 106 | 1,241,218 | 1,295,204 |
| 787-10 | 219 | — | 20 | 320 | 111 | 1,515,524 | 1,587,272 |
| A330-300 | 268 | — | 18 | 284 | 64 | 1,258,230 | 1,324,174 |
| Concorde | 119 | — | 32 | 103 | 312 | 1,283,494 | 1,306,326 |
| A380-841 | 275 | 357 | 30 | 471 | 175 | 2,314,206 | 2,428,716 |

## Reproduce in PowerShell

Run the following commands from the repository root with Unity 2019.4.18f1 installed. The fit test adds temporary colliders in the editor host only. Set `RV_PREVIEW_SHOTS` to `pilot,roof,seats,aisle,upper,stair` to save close views where available.

```powershell
$unity = 'D:\Program Files\2019.4.18f1\Editor\Unity.exe'
$env:RV_OFFLINE_PREVIEW = '1'
$env:RV_ALL_CABINS = '1'
$env:RV_PREVIEW_SHOTS = 'check-only'
$env:RV_DECK_FOCUS = ''
$env:RV_PREVIEW_OUTPUT = (New-Item -ItemType Directory -Force .work\views).FullName
$env:RV_FLEET_FIT = '1'
.\tools\Preview.ps1 -Unity $unity -CabinChecks
Copy-Item .work\render.log .work\fleet-fit.log -Force
$env:RV_FLEET_FIT = ''
.\tools\Preview.ps1 -Unity $unity -CabinChecks
Copy-Item .work\render.log .work\cameras.log -Force
.\tools\Preview.ps1 -Unity $unity -GearChecks
Copy-Item .work\render.log .work\gear.log -Force
```
