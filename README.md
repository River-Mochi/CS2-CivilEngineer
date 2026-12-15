# Civil Engineer (CEN)

**Precision tools for roads, rails and paths.**

Better measurements. Fewer overlapping labels. Cleaner road guides.

## Civil Engineer 2.0 — Beyond Smart Labels

A major expansion of Civil Engineer with independent precision measuring and realistic engineering tools.

- **Ruler:** measure horizontal and 3D distances, elevation changes, individual segment slopes, areas and perimeters with up to 36 points.
- **Realistic Slope + Curves:** optional road and railway guidance inspired by five countries.
- **Vertical Clearance:** estimate the gap between crossing road or rail networks while drawing.
- **Network snapping:** reveal nearby road, rail and path nodes; follow connected network curves or measure straight distances.
- Improved panel layout and support for game UI text scaling.

Smart Labels, Smooth Glide and Network Stats remain available. The new guidance is advisory; it does not change vanilla construction restrictions.

## Features

- **Network Stats:** length, straight distance, slope, elevation, height/depth, relief, turn angle, approximate curve radius and compass.
- **Smart Labels:** collision solver, fewer overlaps and less clutter. Keeps construction warnings.
- **Smooth Glide:** labels glide back when space clears. Fewer jumps.
- **Slope and rail curve indicators:** see when approaching or exceeding game limits.
- **Custom labels:** colors, transparency, font size, bold and decimals.
- **Units:** metric, US customary or zoning units (1 U = 8 m for length and distance).
- **Appearance presets:** save and restore your favorite label settings.

## Get started

- **Protractor button** or **Shift + L:** open/close the panel.
- **L:** toggle Smart Labels.
- **Smooth Glide:** assign an optional shortcut in Options (unbound by default).
- **Eye:** show/hide drawing labels.
- **Gear:** show/hide settings.
- Hover over controls for help.
- Drag the panel by its title or bottom grip. Change shortcuts, panel style and opacity in Options.

With Auto show enabled, the panel opens when drawing roads, paths or tracks. The X closes it temporarily.

Your current settings should save automatically. Use Save 1 / Load 1 for a favorite appearance. Restore last recovers the previous appearance after loading a preset.

## Ruler

- Open CEN and click the ruler icon in the Stats header.
- Click to add points. The distances appear along each segment; slopes and label backgrounds are optional.
- To measure an area, place at least three points and click the first point again. A simple straight-sided loop automatically shows horizontal area, perimeter and 3D perimeter. Network-followed loops show perimeter; curved area is not yet supported.
- **Done:** stop adding points and keep an open measurement visible. **Undo:** reopen a closed area or remove the most recent point. **Clear:** start again.
- Ruler settings include surface or terrain-only measurements, node snapping, Follow network, line color and thickness. With Follow network on, click successive directly connected nodes; solid lines follow curves, dashed lines measure direct distances.

The Ruler is read-only: it does not build or change anything in the city.

## Realistic Slope + Curves (v2.0.0)

Choose **Game Default** (the original CEN guidance) or one of five countries in Options > Civil Engineer > Realistic Slope + Curves.

CEN automatically selects an approximate road, highway or conventional train reference using the selected network and its nominal speed. Select a profile in CEN Stats or Options. Stats and floating labels use its advisory colors; unsupported cases remain neutral. Hover over Stats rows for reference details. This is advisory only: CEN does not change build restrictions, speed limits or the measured geometry.

### Road examples

The values below are examples from the reference tables used by CEN. A nominal game speed is a proxy for design speed, not proof that a road is safe to travel at that speed. CEN selects the next supported reference band when necessary.

| Country | Ordinary road at 50 km/h: reference speed | Max. slope | Min. curve radius | Highway at 100 km/h: reference speed | Max. slope | Min. curve radius |
| --- | --- | ---: | ---: | --- | ---: | ---: |
| 🇺🇸 USA | 35 mph (56 km/h) | 7% | 116 m | 65 mph (105 km/h) | 3% | 506 m |
| 🇩🇪 Germany | 50 km/h, urban arterial | 8% | 80 m | 100 km/h, motorway-like | 4.5% | 470 m |
| 🇨🇳 China | 60 km/h | 6% | 150 m | 100 km/h | 4% | 400 m |
| 🇯🇵 Japan | 50 km/h | 6% | 100 m | 100 km/h | 3% | 460 m |
| 🇮🇳 India | 50 km/h, district road | 3.3% | 90 m | 100 km/h, highway | 2.5% | 400 m |

### Conventional railway examples

| Country | Reference speed / applicability | Max. or reference slope | Min. or reference radius |
| --- | --- | ---: | ---: |
| 🇺🇸 USA | Historical Northeast Corridor mixed-traffic reference; not speed-specific | 2% | 436 m |
| 🇩🇪 Germany | New main-line track; not speed-specific | 1.25% | 300 m |
| 🇨🇳 China | Mixed traffic at 80 / 120 / 160 / 200 km/h | 0.6% (flat/rolling terrain) | 600 / 1,200 / 2,000 / 3,500 m |
| 🇯🇵 Japan | Ordinary freight-compatible rail; not speed-specific | 2.5% | 160 m |
| 🇮🇳 India | Broad-gauge project reference at 160 km/h | 0.67% (plains ruling grade) | 583 m (constrained curve) |

The USA, Germany and Japan railway examples do not establish maximum permitted speeds; speed-dependent rail design also requires cant, service class and other data not determined by CEN. Trams, subways and unsupported networks retain game-based guidance; high-speed passenger-only rail is not a separately modeled class. CEN compares India's railway grade without curve compensation as an approximation.

- **Green:** within the reference with margin, unless native guidance is stricter.
- **Yellow:** approaching the reference (CEN caution band), or existing native caution.
- **Red:** outside the reference, or an existing native red warning. A country-based red icon does not necessarily mean the game prohibits construction.


These are simplified gameplay references, not universal country-wide limits or real-world engineering compliance checks. Terrain, banking, curvature, track type and local design requirements affect actual design.

## Tips for crowded labels

- Zoom in a little or rotate the camera.
- Try a smaller label font or fewer decimal places.
- Some overlap is normal in tight curves or when zoomed out.
- Smart Labels also help separate Grid angles. Replace mode is not supported.
- In Parallel Mode, measurements refer to the main drawn network, not the combined length of both copies.

## Required mod

[Mochi's Hover Colors (HC)](https://github.com/River-Mochi/CS2-Mochi-HoverColors) 1.5.0 or compatible newer version.

- HC works independently of CEN.
- Both are visual mods, designed for safe removal.
- Remove CEN too if uninstalling HC.

## BETA and save safety

- No custom objects added to your city.
- Designed for safe removal; drawing labels return to vanilla behavior.
- **Please test on a copy of your saved city.**

Feedback welcome on [Discord](https://discord.gg/gwXgvtyhjc). Include steps to reproduce and `CivilEngineer.log` when reporting a problem.

## Future plans

- Invisible network visibility and drawing support.
- Custom angle snapping.

Remaining planned features.

## License and credits

Copyright River-Mochi. GPL-3.0-or-later with the Cities: Skylines II Linking Exception. See [LICENSE](LICENSE) and [LICENSE-EXCEPTION](LICENSE-EXCEPTION).

Compass and protractor icon sources: [SVG Repo](https://www.svgrepo.com/).
