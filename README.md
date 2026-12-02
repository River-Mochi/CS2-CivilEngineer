# Engineer Toolkit (ETK)

**Precision tools for roads, rails and paths.**

Better measurements. Fewer overlapping labels. Cleaner road guides.

> v0.6.0 — preparing for Unlisted BETA testing; not publicly released.

## Required mod

- [Mochi's Hover Colors (HC)](https://github.com/River-Mochi/CS2-Mochi-HoverColors) 1.5.0 or compatible newer version.
- HC works independently of ETK. Both are visual mods, designed for safe removal.
- ETK requires HC. Remove ETK too if uninstalling HC.
- ETK and HC share the arc color. HC owns world highlights, guidelines, area overlays and map borders; ETK owns engineering measurements and construction-label placement.

## Features

- **Engineering panel:** total length, straight distance, average grade, elevation, height/depth, relief, turn angle, approximate tightest curve radius and compass.
- **Smart Labels:** label collision solver, smarter placement, fewer overlaps. Hides cost and mouse hints while retaining native construction warnings.
- **Smooth Glide:** optional, ON by default. Labels glide back when space clears. Fewer sudden jumps.
- **Slope indicators:** uphill/downhill icons and colors based on native network slope-limit checks.
- **Rail curvature:** colored indicators based on supported native track curvature checks; still being tested.
- **Precision:** selectable decimals where the underlying geometry supports them. Not all vanilla drawing angles provide extra precision.
- **Units:** game preference, metric or US customary. U = 8 m per zoning cell for length and distance.
- **Custom labels:** background color and opacity, text and arc colors, 100/110/120% font size and bold.
- **Appearance presets:** Save 1 / Load 1, Restore last, Mod default and Game preset.
- **Panel:** drag by title or grip; black or vanilla-like blue-gray style; adjustable opacity.

## Getting started

- **Protractor:** open the panel from the game corner, Universal Mod Menu or HC panel.
- **Shift + L:** open/close the engineering panel.
- **L:** toggle Smart Labels.
- **Eye:** show/hide drawing labels.
- **Gear:** expand/collapse settings.
- **Auto show:** open the panel when drawing supported roads, paths or tracks.
- Change shortcuts and launcher location in Options.

Current preferences should save automatically, including panel position and label appearance. Save 1 stores a separate favorite preset. The X closes the panel temporarily without disabling Auto show.

- Hover over controls for short explanations.
- Mod default and Game preset restore appearance settings; Restore last recovers the prior appearance.
- Report settings that unexpectedly reset after a game restart.

### Tips for crowded labels

- Zoom in a little with the mouse wheel or rotate the camera.
- Try a smaller label font, fewer decimals or turn off Show decimals.
- Labels are wider than they are tall, so moving them up or down often takes less screen space than moving them left or right.
- Camera zoom and drawing orientation affect the available space. Some overlap is normal, especially with tight curves and distant views.

## BETA and save safety

- Visual and measurement mod only; no custom objects added to your city.
- No intended changes to network geometry or simulation.
- Designed for safe removal; native drawing measurements and placement return. HC settings stay active if HC remains installed.
- **Use a copy of your saved city for BETA testing.** Keep the original as a backup.

Road, path and rail tools are supported for testing. Grid mode has limited collision handling. Replace mode is excluded from the engineering layout.

## How Smart Labels works

- Axis-aligned bounding box (AABB) collision detection uses estimated screen-space label bounds.
- Bounded local searches keep labels near their measured geometry. Stable, recognizable positions take priority over guaranteed zero overlap.
- Smooth Glide uses time-scaled, bounded constant-speed offset recovery with a short final snap, without an easing tail.
- Clear-space hysteresis and placement continuity help reduce jitter. Guide recovery can use a nearer clear position even when the preferred anchor is crowded.
- No Harmony patches or dependency on Anarchy are intended. Native construction warnings remain the game's responsibility.

## Development and testing

Build ETK and HC in Release using the installed CS2 SDK. Keep compatible versions of both mods available for integration tests.

```bash
py -3 EngineerToolkit/Scripts/add_gpl_headers.py --check
py -3 EngineerToolkit/Scripts/check_all_locales.py
git diff --check
dotnet build EngineerToolkit/EngineerToolkit.csproj -c Release -t:Rebuild
```

English Options strings live in `EngineerToolkit/Localization/LocaleEN.cs`; English city UI strings live in `EngineerToolkit/L10n/lang/en-US.json`. Keep the other languages aligned with their respective baseline.

- Before Unlisted publication: verify settings persistence after restart (especially font size), rail/path and Editor smoke tests, removal with HC still installed, translated UI widths and publication assets.
- Keep current Smart Labels and Smooth Glide behavior stable unless testing reveals a reproducible defect.
- Keep the Debug slope-limit report during BETA. It scans loaded network prefabs only on request.
### Planned development

- Phase 2: invisible-network drawing compatibility and native marker visibility toggle; realistic grade and curve-radius advisors separate from vanilla validation.
- Phase 3: configurable angle snapping (e.g. 5°), point-to-point measuring tool, and optional Grid layout improvements.
- These are planned features, not part of the current BETA. Preserve the tested curve solver.

## Game compatibility — 1.7.0f1 prerelease

Source review target: CS2 1.7.0f1 (1452.d68f) [6384.36357], not the final public 1.7 release.

- [Game.dll decompile](https://github.com/River-Mochi/decomp-game/commit/1bb4b327e333a9864e60a341af91e34caa4dc85d) — SHA-256 `7E90CBAFECCCA140F70E91FD7F57C5C4BDA5C1A7797187EB01BC05F6593B2760`.
- [Colossal/cohtml decompile](https://github.com/River-Mochi/CS2-researchCO/commit/356da5e3f9979c6a528739bee79923f1d20ae644).
- [Unity verification](https://github.com/River-Mochi/researchUnit/commit/60c0c38d2358dfed09efbd5d59eaefe6186cce92).

Compared with the 1.6.4f1 parent snapshot:

- Native guide and net-course tooltip producers and the ordinary guide-angle drawing methods are unchanged.
- Native slope and edge-lane curvature limit comparisons remain unchanged. ETK's indicators cover ordinary supported previews, not every native validation rule.
- ControlPoint, NetGeometryData and PlaceableNetData have changed layouts; rebuild against the installed game assemblies. New native snap-source curve/transition handling needs an in-game check, especially beside existing curved roads.
- Terrain internals and UI text transformation changed. Verify terrain-relative height, translated panel text, native tooltip styling and launcher/component resolution.
- Settings load/save API implementation in AssetDatabase is unchanged. Verify settings persistence under the new ETK identity.
- No matching declarations for the reported startup shorthand warnings were found in ETK's UI source. Use longhand CSS only in mod-owned code; the existing emitted-CSS check remains enabled. Startup UI.log does not identify the source stylesheet.

Local Release build succeeded on the prerelease environment. Runtime validation and the final public-release comparison remain pending. Do not infer public 1.7 compatibility from this review alone. Publication GameVersion metadata is retained until the public-release target is verified.

## Local settings and log

- Log: `EngineerToolkit.log`.
- Settings: `ModsSettings/EngineerToolkit/EngineerToolkit.coc`.
- The pre-release rename changes the mod identity. Old development settings are not migrated automatically.

## Feedback

- [Discord](https://discord.gg/gwXgvtyhjc): tester feedback.
- Include tool mode, steps to reproduce, relevant mods and `EngineerToolkit.log`.

## License and credits

Copyright River-Mochi; GPL-3.0-or-later with the Cities: Skylines II Linking Exception. See [LICENSE](LICENSE) and [LICENSE-EXCEPTION](LICENSE-EXCEPTION).

Compass placeholder and protractor launcher source: [SVG Repo](https://www.svgrepo.com/). Original attribution retained; specific icon license verification remains a pre-distribution check.
