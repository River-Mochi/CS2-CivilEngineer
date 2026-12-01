# Road + Rail Engineer (RRE)

**Build with better measurements and fewer overlapping labels.** A companion mod for [Hover Colors (HC)](https://github.com/River-Mochi/CS2-Mochi-HoverColors).

> In development — not yet publicly released. Requires HC 1.5.0 or a compatible newer version.

## Features

- **Engineering panel:** length, distance, slope, elevation, height/depth, relief, turn angle, approximate curve radius and compass direction.
- **Smart Labels:** smarter placement, fewer overlaps, and less clutter while drawing. Retains native construction warnings.
- **Smooth Glide:** optional, ON by default. Displaced labels glide back into place instead of jumping directly when space becomes available.
- **Slope indicators:** uphill/downhill icons and colors based on native slope-limit checks.
- **Precise measurements:** selectable decimals for supported geometry, metric or US customary formatting, and zoning units (U).
- **Custom labels:** colors, background opacity, font size, bold text, arc color and an appearance preset with automatic backup.
- **Panel controls:** hide/show labels, drag the panel, choose a panel style and opacity, and remember whether settings are expanded.

## Getting started

Open the protractor in the top corner, Universal Mod Menu or HC panel. Expand settings using the gear, or hide settings with the button at the bottom.

- **L:** toggle Smart Labels.
- **Shift + L:** toggle the engineering panel.
- Shortcuts and launcher location are configurable in Options.

**Tips for crowded labels:** Zoom in a little or rotate the camera to give measurements more room. Try a smaller label font, fewer decimal places, or turn off Show decimals. Labels are wider than they are tall, so moving them up or down usually takes less screen space than moving them left or right. Different drawing orientations can therefore produce different overlaps.

HC works independently. RRE requires HC and shares its live angle arc color. HC owns world highlights, guides, area overlays and map borders; RRE owns engineering measurements and construction-label positioning.

## How Smart Labels works

Axis-aligned bounding box (AABB) collision detection and bounded position searches reduce label overlaps. Smooth Glide uses time-scaled, bounded constant-speed offset recovery and a short final snap, without an easing tail. Clear-space hysteresis and placement continuity help stabilize labels. The algorithm favors recognizable, stable positions near the measured geometry over guaranteed zero overlap.

No Harmony patches or changes to network geometry or simulation are intended. Realistic design advisories and angle snapping are planned follow-up work, separate from vanilla validation.

## Development

Use the `main` branches of RRE and HC. Build both projects in Release with the installed CS2 SDK. The current curve-layout refinement and UI changes require paired in-game testing; localization cleanup is pending. Native track-curvature advisories and slope-limit diagnostics remain development features under review.

## License and credits

Copyright River-Mochi; GPL-3.0-or-later with the Cities: Skylines II Linking Exception. See LICENSE and LICENSE-EXCEPTION.

Compass placeholder and protractor launcher source: SVG Repo (https://www.svgrepo.com/). Original attribution retained; verify the specific icon licenses before distributing.
