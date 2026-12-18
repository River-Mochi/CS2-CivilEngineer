# Civil Engineer (CEN)

**Precision tools for roads, rails and paths.**

Better measurements. Fewer overlapping labels. Cleaner road guides.

## Civil Engineer 2.0 — Total Ruler (in development)

**Measure everything — roads, rails, paths, terrain, bridges and areas.**

The new Ruler lets you measure anywhere without building anything.

- **Ruler:** measure horizontal and 3D distances, elevation changes, individual segment slopes, areas and perimeters with up to 36 points.
- **Realistic Slope + Curves:** optional road and railway guidance inspired by five countries.
- **Vertical Clearance:** estimate the gap between crossing road or rail networks while drawing.
- **Network snapping:** measure along connected roads, rails and paths.
- **Surface measurements:** see border lengths while drawing grass, pavement and other surfaces.
- Improved panel layout and support for game UI text scaling.

Smart Labels, Smooth Glide and Network Stats remain available. The new guidance is advisory; it does not change vanilla construction restrictions.

## Features

- **Network Stats:** length, distance, slope, elevation, height/depth, relief, turn angle, curve radius, speed limit and compass.
- **Replace tool:** compare current and replacement speed limits.
- **Invisible networks:** show or hide vanilla network and object markers.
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

Settings save automatically. Use Save 1 / Load 1 for a favorite appearance, or Undo style to restore the previous look.

## Total Ruler

Measure anywhere without building anything.

- Click the ruler icon in CEN Stats. Use **← Stats** to return.
- Add up to 36 points to measure distances, elevation and slopes.
- Click the first point again to close an area and measure its perimeter. Area is available for simple straight-sided loops.
- **Done** keeps the measurement visible. **Undo** removes the last action. **Clear** starts again.
- Snap to network nodes and follow connected curves. Solid lines show confirmed measurements, dashed lines show straight-distance fallback when a network route cannot be followed, and dotted lines show the live preview.
- Measure elevated roads and bridges, or the ground beneath them.
- Show border lengths while drawing vanilla surfaces, without covering the surface with a measurement fill.

Use the Ruler's gear to customize line thickness, line and text colors, text size, background opacity and extra hints. Measurement text grows gently as you zoom out. Ruler appearance is independent of Stats labels.

## Realistic Slope + Curves (v2.0.0)

Choose **Game Default** (the original CEN guidance) or one of five countries in Options > Civil Engineer > Realistic Slope + Curves.

CEN automatically selects an approximate road, highway or conventional train reference using the selected network and its nominal speed. Select a profile in CEN Stats or Options. Stats and floating labels use its advisory colors; unsupported cases remain neutral. Hover over Stats rows for reference details. This is advisory only: CEN does not change build restrictions, speed limits or the measured geometry.

### Road examples (provisional)

These development reference values are subject to revision before release. A nominal game speed is a proxy for design speed, not proof that a road is safe to travel at that speed. CEN selects the next supported reference band when necessary.

| Country | Ordinary road at 50 km/h: reference speed | Max. slope | Min. curve radius | Highway at 100 km/h: reference speed | Max. slope | Min. curve radius |
| --- | --- | ---: | ---: | --- | ---: | ---: |
| 🇺🇸 USA | 35 mph (56 km/h) | 7% | 116 m | 65 mph (105 km/h) | 3% | 506 m |
| 🇩🇪 Germany | 50 km/h, urban arterial | 8% | 80 m | 100 km/h, motorway-like | 4.5% | 470 m |
| 🇨🇳 China | 60 km/h | 6% | 150 m | 100 km/h | 4% | 400 m |
| 🇯🇵 Japan | 50 km/h | 6% | 100 m | 100 km/h | 3% | 460 m |
| 🇮🇳 India | 50 km/h, district road | 3.3% | 90 m | 100 km/h, highway | 2.5% | 400 m |

For Japan, non-highway roads up to 40 km/h and approximately 8 m wide or narrower use an exceptional urban-road grade reference (11%, 10% and 9% at 20, 30 and 40 km/h respectively). Width and nominal speed are gameplay proxies, not legal road classifications. Curve-radius references are unchanged.

### 🇯🇵 Japan — road reference sources

**Ministry of Land, Infrastructure, Transport and Tourism (MLIT), Road Bureau:** [Road Structure Ordinance, Articles 15 (curve radius) and 20 (grade)](https://www.mlit.go.jp/road/road_e/q4_standard_2.html). See also the [2025 technical standards chart, section 3](https://www.mlit.go.jp/road/toukei_chousa/road_db/pdf/2025/13-2.pdf).

| Design speed (km/h) | CEN standard max. slope | CEN narrow-road max. slope | CEN min. curve radius |
| ---: | ---: | ---: | ---: |
| 20 | 9% | 11% | 15 m |
| 30 | 8% | 10% | 30 m |
| 40 | 7% | 9% | 60 m |
| 50 | 6% | — | 100 m |
| 60 | 5% | — | 150 m |
| 80 | 4% | — | 280 m |
| 100 | 3% | — | 460 m |
| 120 | 2% | — | 710 m |

CEN uses the standard radius values, not the exceptional smaller radii permitted under certain conditions. Article 20 allows exceptional grades up to 3 percentage points above the standard for ordinary Type 1–3 roads, and 2 percentage points for ordinary Type 4 roads, where circumstances justify an exception. CEN applies only the selected low-speed Type 4 values shown above; the ordinance does not define this exception by an 8 m width threshold. See the [original Japanese ordinance](https://laws.e-gov.go.jp/law/345CO0000000320?occasion_date=20241028).

Road references for the other four countries and railway references are still undergoing source verification.

### Conventional railway examples (provisional)

| Country | Reference speed / applicability | Max. or reference slope | Min. or reference radius |
| --- | --- | ---: | ---: |
| 🇺🇸 USA | Historical Northeast Corridor mixed-traffic reference; not speed-specific | 2% | 436 m |
| 🇩🇪 Germany | New main-line track; not speed-specific | 1.25% | 300 m |
| 🇨🇳 China | Mixed traffic at 80 / 120 / 160 / 200 km/h | 0.6% (flat/rolling terrain) | 600 / 1,200 / 2,000 / 3,500 m |
| 🇯🇵 Japan | Ordinary freight-compatible rail; not speed-specific | 2.5% | 160 m |
| 🇮🇳 India | Broad-gauge project reference at 160 km/h | 0.67% (plains ruling grade) | 583 m (constrained curve) |

The USA, Germany and Japan railway examples do not establish maximum permitted speeds; speed-dependent rail design also requires cant, service class and other data not determined by CEN. Trams, subways and unsupported networks retain game-based guidance; high-speed passenger-only rail is not a separately modeled class. CEN compares India's railway grade without curve compensation as an approximation.

- **Neutral:** within the reference with margin, unless native guidance is stricter.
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

## License and credits

Copyright River-Mochi. GPL-3.0-or-later with the Cities: Skylines II Linking Exception. See [LICENSE](LICENSE) and [LICENSE-EXCEPTION](LICENSE-EXCEPTION).

Compass and protractor icon sources: [SVG Repo](https://www.svgrepo.com/).
