# Road + Rail Engineer (RRE)

Development repository for the engineering tools extracted from [Hover Colors](https://github.com/River-Mochi/CS2-Mochi-HoverColors).

**Migration candidate — not a public release.** Source baseline: [4c4d9e1](https://github.com/River-Mochi/CS2-Mochi-HoverColors/commit/4c4d9e14639ea79086d5a86916e93a73fbde7e05) on HC's preserved `feat/info-panel-precise` branch.

### 📐 Want more advanced road-building tools?

**Hover Colors + Road + Rail Engineer — Better Together!**

[Hover Colors (HC)](https://github.com/River-Mochi/CS2-Mochi-HoverColors) works on its own. Add Road + Rail Engineer (RRE) for advanced measurements, smarter label positioning, customizable measurement labels, colored slope warnings, compass directions, turn angles and curve radius.

Both mods are designed to work together without competing over road labels.

## Player-facing feature comparison

| Feature | HC only | HC + RRE |
| --- | :---: | :---: |
| Highlight colors, fill and outline thickness | ✅ | ✅ |
| Guideline customization | ✅ | ✅ |
| Map Borders | ✅ | ✅ |
| District and Area overlays | ✅ | ✅ |
| World angle arc colors | ✅ | ✅ |
| Smart Drawing Labels (ON by default) | — | ✅ |
| Advanced collision avoidance and label positioning | — | ✅ |
| Engineering measurement panel | — | ✅ |
| Colored vanilla slope-limit warnings (including with Anarchy enabled) | — | ✅ |
| Uphill and downhill slope icons | — | ✅ |
| Turn angle and approximate curve radius | — | ✅ |
| Compass direction, Azimuth and Bearing | — | ✅ |
| Custom floating label colors and opacity | — | ✅ |
| Label font size and Bold | — | ✅ |
| Additional measurement precision | — | ✅ |
| Hide construction measurements with an eye button or hotkey | — | ✅ |
| Custom label presets | — | ✅ |
| Railway measurements | — | ✅ |
| Native track lane curvature advisory | — | In testing |
| Measurement system override | — | In testing |
| Realistic slope and curve guidance | — | Future release |

### Why is Hover Colors required?

RRE builds on HC's existing guideline and world angle color controls. Both mods share construction-tool controls rather than competing over the same labels. HC can be used independently; RRE requires a compatible version of HC.

HC's engineering protractor and Smart Drawing Labels button appear only when RRE is active. RRE also has a protractor launcher: top right + Universal (default), top left + Universal, or Universal only.

> Development comparison. Roads and railway measurements, launcher locations and Editor road construction passed initial paired testing; new curvature and units changes still need validation.

## Smart Drawing Labels

Advanced axis-aligned bounding box (AABB) collision detection and bounded position search reduce label overlaps. Gradual offset recovery lets displaced labels glide back into position as space becomes available. This is best effort, not a guarantee of zero overlap.

## Ownership

RRE owns measurements, native slope validation colors, turn/radius estimates, floating label appearance and positioning, the eye toggle, presets and engineering settings. HC retains highlights, guides, world arc colors, overlays and map borders. RRE is the only construction tooltip processor. HC does not run a separate Smart Drawing Labels; HC's Arc color and RRE's Arc color share the same live setting.

Use RRE's `main` development branch with HC's `feat/rre-handoff` development branch. RRE claims HC's tooltip ownership through a small runtime bridge; an old or missing HC cannot activate RRE's filter. The HC protractor opens or closes the RRE panel, and HC's separate angle button forwards the Smart Drawing Labels toggle to RRE when it is active. The Smart Drawing Labels shortcut is owned by RRE (L by default); Shift + L toggles the Engineering panel; the eye hotkey is unbound by default. All are configurable.

RRE uses its own assembly, UI binding channel, settings and log. This candidate does not automatically transfer private development settings from HC. Preserve the original settings file if you want to recover your colors.

## Local test

Build both projects with the installed CS2 SDK, Release configuration. Check both logs and verify the HC handoff before testing roads. Paired city and Editor tests passed for the previous HC gear, launcher locations, road/path/rail measurements and both RRE panel styles. Latest tested baselines: HC `7065eb6`, RRE `581f432` (user-reported successful build and tests). New curvature, hotkey and unit changes still need testing. Do not publish or merge HC's handoff branch into its public main until testing passes.

The network prefab slope-limit report is a development diagnostic, available in Release builds during testing. It is not a player-facing feature. Review whether to hide it in public builds.

Train, standalone tram and subway measurements passed initial live testing. The lane-curvature advisory checks the native blocking TightCurve comparison; connection-related node warnings are separate. Realistic design guidance, final localization review, preset backup policy and further curve layout refinements remain follow-up work. No changes to network construction or simulation are intended.

## License and credits

Copyright River-Mochi; GPL-3.0-or-later with the Cities: Skylines II Linking Exception. See LICENSE and LICENSE-EXCEPTION.

Compass placeholder and protractor launcher source: SVG Repo (https://www.svgrepo.com/). Original attribution retained; verify the specific icon licenses before distributing.
