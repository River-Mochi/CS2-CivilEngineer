# Road & Rail Engineer (RRE)

Development repository for the engineering tools extracted from [Hover Colors](https://github.com/River-Mochi/CS2-Mochi-HoverColors).

**Migration candidate — not a public release.** Source baseline: [4c4d9e1](https://github.com/River-Mochi/CS2-Mochi-HoverColors/commit/4c4d9e14639ea79086d5a86916e93a73fbde7e05) on HC's preserved `feat/info-panel-precise` branch.

## Ownership

RRE owns measurements, native slope validation colors, turn/radius estimates, floating label appearance and positioning, the eye toggle, presets and engineering settings. HC retains highlights, guides, world arc colors, overlays and map borders. HC also retains its released basic clutter filter when RRE is absent.

Use this branch (`feat/extract-road-engineer`) with HC's `feat/rre-handoff` development branch. RRE claims HC's tooltip ownership through a small runtime bridge; an old or missing HC cannot activate RRE's filter. The existing HC gear opens RRE settings, and HC's clutter button/hotkey forward to RRE when it is active. RRE's additional keybindings are unbound by default.

RRE uses its own assembly, UI binding channel, settings and log. This candidate does not automatically transfer private development settings from HC. Preserve the original settings file if you want to recover your colors.

## Local test

Build both projects with the installed CS2 SDK, Release configuration. Check both logs and verify the HC handoff before testing roads. Do not publish or merge either branch until both builds and the paired game test pass.

Rail network support, optional realistic design guidance, final localization review, preset backup policy, Slope text alignment and further curve layout refinements are follow-up work. No changes to network construction or simulation are intended.

## License and credits

Copyright River-Mochi; GPL-3.0-or-later with the Cities: Skylines II Linking Exception. See LICENSE and LICENSE-EXCEPTION.

Compass placeholder source: SVG Repo (https://www.svgrepo.com/). Original attribution retained; verify the specific icon license before distributing.
