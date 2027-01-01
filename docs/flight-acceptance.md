# Flight acceptance for KSP 1.12.5

**Pending. No in-game sign-off.** Use a clean sandbox with a licensed KSP 1.12.5 installation on a host where game execution is permitted. Use this engineering preview only in a separate test save. Record the exact commit and ZIP checksum with each test result.

## Local checks

The [Unity and managed test results](validation.md) are recorded separately. The camera previews show synthetic lighting, instrument samples and an empty crew manifest. Use the projection tests to reproduce control selection and the camera tests to detect render or lifecycle regressions.

| Station | Initial view | Exterior |
|---|---|---|
| 737 MAX 9 | [Captain](../Pics/Pilot-Max9.png) | [Glazing](../Pics/Glass-Max9.png) |
| 787-9 | [Captain](../Pics/Pilot-B789.png) | [Glazing](../Pics/Glass-B789.png) |
| Concorde | [Captain](../Pics/Pilot-Concorde.png) | [Glazing](../Pics/Glass-Concorde.png) |
| A380 | [Captain](../Pics/Pilot-A388.png) | [Glazing](../Pics/Glass-A388.png) |

The [A330 lever close-up](../Pics/Pilot-A333-reverse.png) shows both reverse latches raised.

### Unity coverage

The table counts exposed, in-range control centres in the sampled configuration. Each centre must select its own control from at least one eligible station at all three viewport settings. Each camera link shows actual pixels from the production camera running inside the Unity test harness with synthetic inputs. Other variants received the projection check only.

| Aircraft | Matched / eligible | Camera test |
|---|---:|---|
| 737-200 | 32 / 32 | — |
| 737-300 | 34 / 34 | — |
| 737-400 | 38 / 38 | — |
| 737-500 | 43 / 43 | — |
| 737-600 | 36 / 36 | — |
| 737-700 | 30 / 30 | — |
| 737-8 | 32 / 32 | — |
| 737-800 | 25 / 25 | — |
| 737-9 | 32 / 32 | [1280×720](../Pics/Camera-Max9.png) |
| 737-900ER | 35 / 35 | — |
| 747-400 | 47 / 47 | — |
| 747-8I | 47 / 47 | — |
| 757-200 | 31 / 31 | — |
| 757-300 | 31 / 31 | — |
| 767-200ER | 31 / 31 | — |
| 767-300ER | 31 / 31 | — |
| 777-200ER | 291 / 291 | — |
| 777-300ER | 291 / 291 | — |
| 787-10 | 96 / 96 | — |
| 787-8 | 96 / 96 | — |
| 787-9 | 96 / 96 | [1280×720](../Pics/Camera-B789.png) |
| A318-112 | 47 / 47 | — |
| A319-112 | 46 / 46 | — |
| A319neo | 49 / 49 | — |
| A320-214 | 35 / 35 | — |
| A320neo | 49 / 49 | [1280×720](../Pics/Camera-A320Neo.png) |
| A321-231 | 50 / 50 | — |
| A321XLR | 50 / 50 | — |
| A321neo | 49 / 49 | — |
| A330-300 | 262 / 262 | [1280×720](../Pics/Camera-A333.png) |
| A380-841 | 269 / 269 | [1280×720](../Pics/Camera-A388.png) |
| Concorde | 86 / 86 | [1280×720](../Pics/Camera-Concorde.png) |

The tested local ZIP contained 68 files. SHA-256 was `21f0b6b9d7d9caf3ed0f28d233e0583605ddfe5650fd15b185b50925fb6b6409`. Repacking produced identical bytes. Clean installation and upgrade checks passed, and both validators rejected 12 malformed archives. This checksum identifies the 0.1.2-alpha.4 install ZIP.

## Required runs

Begin with the 737 MAX 9 and Concorde. Repeat on the 787-9 with the HUD lowered, an A320neo and the A380. Run a basic placement, staging, cockpit entry, control and exit check on every other variant.

| Check | Expected observation | Status |
|---|---|---|
| Clean install and upgrade | One GameData directory. No new loader errors, missing localization tags or fallback stock tank models. | Pending |
| Editor | Place the plane first. Move the engine icon between stages, disable staging, re-enable it, save and reopen the craft. Check both cargo nodes. | Pending |
| Camera | With a pilot aboard, press C to see the captain's seat, then C again to return. Repeat on a remapped key. Check horizon, sky, terrain, HUD and stock instruments at night and in daylight. | Pending |
| Staging | Launch with brakes set and throttle closed. Verify idle engines stay off until the assigned stage. Activate an earlier empty or unrelated stage first. Activate the correct stage and check N1 rise, fuel flow and thrust. Confirm stage lock and a remapped key work. | Pending |
| Interlocks | Open a door and test a blocked start. Try with deployed slides. Verify the displayed reason, clear it, close the doors and retry from the engine panel. | Pending |
| Picking | Use left and right clicks on a dial and observe the resulting value. Try a button, switch, movable lever and overhead light. A drag, cancelled press, overlay or pause must not trigger a control. Compare the marker with the visible control at multiple zoom levels and UI scales. | Pending |
| Walk | Check axes while seated. Stand and move without affecting flight or throttle. Open the initially closed cockpit door, cross both ways, operate a bin and sit. Reseat and verify camera and flight input return. | Pending |
| Lighting and glass | Orbit close to the windshield. Confirm the interior is visible, labels do not bleed through the shell, and no opaque overlay blocks the view out. Cross the distance threshold repeatedly. | Pending |
| Localization | Start in both en-us and zh-cn. Verify catalogue, action menu, captions, hints and tutorial. Switch language during flight and check for missing glyphs. | Pending |
| Recovery | Switch vessel, pause, change scene, enter map and reload in flight. Check for stale locks, incorrect engine state, lost staging or leftover cameras. | Pending |
| Mod integration | Repeat camera changes with ReCam and the ReCivil selector. Test FAR, ReAtmo and the combination. Check native crew and a replacement model. | Pending |

Capture logs, input sequence, screen resolution, UI scale, installed mods, frame time and video of the observed response. Keep the test aircraft on the ground until control input, brakes and engine cutoff are confirmed.
