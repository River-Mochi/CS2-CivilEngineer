# Road & Rail Engineer (RRE)

Development repository for the engineering tools extracted from [Hover Colors](https://github.com/River-Mochi/CS2-Mochi-HoverColors).

**Migration candidate — not a public release.** Source baseline: [4c4d9e1](https://github.com/River-Mochi/CS2-Mochi-HoverColors/commit/4c4d9e14639ea79086d5a86916e93a73fbde7e05) on HC's preserved `feat/info-panel-precise` branch.

### 📐 Want more advanced road-building tools?

**Hover Colors + Road & Rail Engineer — Better Together!**

[Hover Colors (HC)](https://github.com/River-Mochi/CS2-Mochi-HoverColors) works on its own. Add Road & Rail Engineer (RRE) for advanced measurements, smarter label positioning, customizable measurement labels, colored slope warnings, compass directions, turn angles and curve radius.

Both mods are designed to work together without competing over road labels.

## Player-facing feature comparison

| Feature | HC only | HC + RRE |
| --- | :---: | :---: |
| Highlight colors, fill and outline thickness | ✅ | ✅ |
| Guideline customization | ✅ | ✅ |
| Map Borders | ✅ | ✅ |
| District and Area overlays | ✅ | ✅ |
| World angle arc colors | ✅ | ✅ |
| Clutter filter (ON by default) | — | ✅ |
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
| Railway measurements | — | In testing |
| Realistic slope and curve guidance | — | Future release |

### Why is Hover Colors required?

RRE builds on HC's existing guideline and world angle color controls. Both mods share construction-tool controls rather than competing over the same labels. HC can be used independently; RRE requires a compatible version of HC.

HC's engineering gear and Clutter filter button appear only when RRE is active. RRE also has a protractor launcher: top right + Universal (default), top left + Universal, or Universal only.

> Development comparison: describes the current migration design. Combined in-game compatibility testing is pending.

## Ownership

RRE owns measurements, native slope validation colors, turn/radius estimates, floating label appearance and positioning, the eye toggle, presets and engineering settings. HC retains highlights, guides, world arc colors, overlays and map borders. RRE is the only construction tooltip processor. HC does not run a separate Clutter filter; HC's Arc color and RRE's Arc color share the same live setting.

Use RRE's `main` development branch with HC's `feat/rre-handoff` development branch. RRE claims HC's tooltip ownership through a small runtime bridge; an old or missing HC cannot activate RRE's filter. The existing HC gear opens RRE settings, and HC's clutter button/hotkey forward to RRE when it is active. RRE's additional keybindings are unbound by default.

RRE uses its own assembly, UI binding channel, settings and log. This candidate does not automatically transfer private development settings from HC. Preserve the original settings file if you want to recover your colors.

## Local test

Build both projects with the installed CS2 SDK, Release configuration. Check both logs and verify the HC handoff before testing roads. Initial paired city test passed for the HC gear, Clutter controls and both RRE panel styles. Release builds passed at HC `ec26d47` and RRE `eb8bae5`; newer code and track previews need testing. Do not publish or merge HC's handoff branch into its public main until testing passes.

The network prefab slope-limit report is a development diagnostic, available in Release builds during testing. It is not a player-facing feature. Review whether to hide it in public builds.

Train, tram and subway track eligibility is implemented, pending live validation. Realistic design guidance, final localization review, preset backup policy and further curve layout refinements remain follow-up work. No changes to network construction or simulation are intended.

## License and credits

Copyright River-Mochi; GPL-3.0-or-later with the Cities: Skylines II Linking Exception. See LICENSE and LICENSE-EXCEPTION.

Compass placeholder and protractor launcher source: SVG Repo (https://www.svgrepo.com/). Original attribution retained; verify the specific icon licenses before distributing.
