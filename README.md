# Civil Engineer (CIV)

**Precision tools for roads, rails and paths.**

Better measurements. Fewer overlapping labels. Cleaner road guides.

## Civil Engineer 2.0 — Total Ruler (in development)

**Measure everything — roads, rails, paths, terrain, bridges and areas.**

The new Ruler lets you measure anywhere without building anything.

- **Total Ruler:** up to 36 points for horizontal and 3D distances, elevations, slopes and live angles. Close a loop for area and perimeter; pause, resume, undo or clear.
- **Network snapping and curve following:** measure terrain, bridges and connected roads, rails and paths, including points between nodes.
- **Area tools:** measure border lengths, perimeter and area for surfaces, extractors, districts and park districts.
- **Realistic Slope + Curves:** optional slope and curve-radius guidance for roads and conventional rail, inspired by the USA, Germany, China, Japan and India.
- **Vertical clearance:** estimate the gap between crossing networks while drawing.
- **Rmin and speed limits:** minimum curve radius in drawing labels, speed limits in Stats and current → replacement speed comparisons in Replace mode.
- **Invisible networks:** toggle marker visibility.
- **New CIV and Ruler tabs:** customizable measurement appearance, zoom scaling, improved layout and game UI text scaling. All 15 languages updated.

The short name is now **CIV**. Existing settings are preserved.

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

- Select the **Ruler** tab. Select **CIV** to return.
- Add up to 36 points to measure distances, elevation and slopes.
- Click the first point again to close an area and measure its perimeter. Area is available for simple straight-sided loops.
- **Done** keeps the measurement visible. **Undo** removes the last action. **Clear** starts again.
- Snap to network nodes, or enable Follow the curve to measure along existing road, path and rail centerlines, including points between nodes. Solid lines show confirmed measurements, dashed lines show straight-distance fallback when a network route cannot be followed, and dotted lines show the live preview. Distance units and precision are shared with the CIV tab.
- Measure elevated roads and bridges, or the ground beneath them.
- Show border lengths while drawing or editing surfaces, extractor areas, districts and park districts. Perimeter and area appear on valid completed or hovered boundaries while the corresponding vanilla area tool is active.

Use the Ruler's gear to customize line thickness, line and text colors, text size, background opacity and extra hints. Measurement text grows gently as you zoom out. Ruler appearance is independent of Stats labels.

## Realistic Slope + Curves (v2.0.0)

Choose **Vanilla** (game-based guidance) or one of five countries using the CIV tab or Options > Civil Engineer > Realistic Slope + Curves.

CIV automatically selects an approximate road, highway or conventional train reference using the selected prefab and its default nominal speed (matching ASL's normal speed display, not its optional double-speed display). Live lane speed changes are shown separately in Replace mode and do not change the design reference. Select a profile in CIV Stats or Options. Stats and floating labels use its advisory colors; unsupported cases retain game-based guidance. Red native warnings are never overridden. Hover over Stats rows for reference details. This is advisory only: CIV does not change build restrictions, speed limits or the measured geometry.

**Realism within CS2:** Real-world engineering standards consider road classification, design speed, terrain, banking and vehicle types. CIV approximates these standards using available game prefab information to provide practical slope and curve guidance. The goal is to encourage realistic designs while preserving the freedom to build. These are advisory thresholds, not construction restrictions or legal compliance checks.

### Why these five countries?

The profiles were selected to explore different engineering traditions and terrain, not to rank countries by strictness.

| Country | Engineering inspiration |
| --- | --- |
| 🇨🇳 China | Modern highways, conventional and high-speed rail |
| 🇩🇪 Germany | Autobahn geometry, conventional rail, S-Bahn and urban transit |
| 🇮🇳 India | Mountain and steep-terrain roads, broad-gauge rail |
| 🇯🇵 Japan | Narrow urban roads, exceptional grades, mountainous terrain and rail |
| 🇺🇸 USA | Highway design, speed-dependent curves and terrain classifications |

These are reasons for selecting the countries, not a list of all currently implemented reference cases.

### Special Engineering Cases (planned)

Optional overrides apply only when a country profile is selected. Vanilla disables all realistic guidance, including special cases. Native construction warnings remain independent of the selected guidance.

San Francisco steep tram guidance will apply to standalone tram networks, not individual vehicle models. CS2 does not distinguish historic streetcars and cable cars as separate native track types. Roads with embedded tram tracks retain road guidance, with native track curve warnings when eligible preview lanes are available.

### Road examples (provisional)

**Development audit status:** All numerical reference tables below are provisional until independently checked against the cited editions and applicable design conditions. Source links identify candidate references; they do not establish that every implemented value has been verified.

These development reference values are provisional. MassDOT Chapter 4 and the MLIT English Road Structure Ordinance are candidate sources; numerical correspondence and gameplay classifications remain under review. A nominal game speed is a proxy for design speed, not proof that a road is safe to travel at that speed. CIV selects the next supported reference band when necessary.

| Country | Ordinary road at 50 km/h: reference speed | Max. slope | Min. curve radius | Highway at 100 km/h: reference speed | Max. slope | Min. curve radius |
| --- | --- | ---: | ---: | --- | ---: | ---: |
| 🇺🇸 USA | 35 mph (56 km/h) | 7% | 155 m | 65 mph (105 km/h) | 3% | 506 m |
| 🇩🇪 Germany | 50 km/h, urban arterial | 8% | 80 m | 100 km/h, motorway-like | 4.5% | 470 m |
| 🇨🇳 China | 50 km/h | 5.5% | 200 m | 100 km/h | 4% | 400 m |
| 🇯🇵 Japan | 50 km/h | 6% | 100 m | 100 km/h | 3% | 460 m |
| 🇮🇳 India | 50 km/h, district road | 3.3% | 90 m | 100 km/h, highway | 2.5% | 400 m |

For Japan, non-highway roads up to 40 km/h and approximately 8 m wide or narrower use an exceptional urban-road grade reference (11%, 10% and 9% at 20, 30 and 40 km/h respectively). When preview composition is available, CIV also checks actual width and excludes roads with more than two counted vehicle lanes. Width, lane count and nominal speed are gameplay proxies, not legal road classifications. Curve-radius references are unchanged.

### 🇩🇪 Germany — road reference sources

**FGSV (German Road and Transportation Research Association)**

- [RAA 2008 — Guidelines for the Design of Motorways](https://www.fgsv-verlag.de/pub/media/pdf/202_E_PDF.v.pdf), Tables 12 (curve radii) and 14 (grades); motorway values pending independent confirmation.
- [RASt 2006 — Guidelines for the Design of Urban Roads](https://www.fgsv-verlag.de/pub/media/pdf/200_E_PDF.v.pdf), Table 20 (main roads without frontage access).
- [RAL — Guidelines for the Design of Rural Roads](https://www.fgsv-verlag.de/pub/media/pdf/201_E.v.pdf) (rural reference audit pending).
- [PEGASUS technical report, Table 27](https://edocs.tib.eu/files/e01fb21/1750957779.pdf#page=93), motorway radius calculations based on RAA.

| CIV reference | Speed (km/h) | Max. slope | Min. radius |
| --- | ---: | ---: | ---: |
| Urban arterial | 50 | 8% | 80 m |
| Urban arterial | 70 | 6% | 190 m |
| Motorway | 80 | 6% | 280 m |
| Motorway | 100 | 4.5% | 470 m |
| Motorway | 120 | 4.5% | 720 m |
| Motorway | 130 | 4% | 900 m |

RAA specifies motorway grades by design class (EKA), not simply speed. CIV approximates these classes using nominal speed. The four motorway grade and radius pairs are intended to represent RAA Tables 14 and 12, with 6% crossfall for radii; confirmation is pending. CIV's speed-to-class mapping is a gameplay approximation. All urban and rural bands remain provisional.

### 🇺🇸 USA — road reference sources

**AASHTO (American Association of State Highway and Transportation Officials)** and **FHWA (Federal Highway Administration)**

- [FHWA Highway Design, Chapter 9](https://highways.fhwa.dot.gov/sites/fhwa.dot.gov/files/Chapter_09.pdf), section 9.3.5.1.4, refers to AASHTO Green Book horizontal curve criteria.
- [FHWA Self-Enforcing Roadways, Chapter 3](https://www.fhwa.dot.gov/publications/research/safety/17098/004.cfm), explains the speed, banking and friction relationship.
- [Massachusetts DOT Project Development and Design Guide, Chapter 4](https://www.mass.gov/info-details/pddg-chapter-4-horizontal-and-vertical-alignment), Tables 4-2 and 4-3, provides publicly accessible AASHTO-derived radius examples.

The CIV values below are intended to reference MassDOT Tables 4-2 and 4-3 (radii) and Tables 4-8, 4-12 and 4-13 (level-terrain grades). The local and collector grade cases represent rural or lower-intensity suburban settings; Table 4-11 provides different urban cases. CIV currently uses speed as a simplified proxy for these classes. Ordinary roads use a normal crown through 35 mph and 4% banking thereafter; highways use 6% banking. These are representative US design cases, not nationwide legal limits.

| Speed (mph) | Ordinary grade | Ordinary radius (ft) | Highway grade | Highway radius (ft) |
| ---: | ---: | ---: | ---: | ---: |
| 15 | 9% | 50 | — | 40 |
| 20 | 8% | 110 | — | 85 |
| 25 | 7% | 200 | — | 145 |
| 30 | 7% | 335 | — | 235 |
| 35 | 7% | 510 | — | 340 |
| 40 | 7% | 535 | — | 485 |
| 45 | 7% | 715 | — | 645 |
| 50 | 6% | 930 | 4% | 835 |
| 55 | 6% | 1190 | 4% | 1060 |
| 60 | 5% | 1500 | 3% | 1330 |
| 65 | — | — | 3% | 1660 |
| 70 | — | — | 3% | 2040 |
| 75 | — | — | 3% | 2500 |

CIV rounds nominal speed up to the next supported band and converts feet to meters. Unsupported speeds and unavailable grades receive no realistic threshold. Actual road banking and terrain classification are not measured.

### 🇯🇵 Japan — road reference sources

**Ministry of Land, Infrastructure, Transport and Tourism (MLIT), Road Bureau:** [Road Structure Ordinance, Articles 15 (curve radius) and 20 (grade)](https://www.mlit.go.jp/road/road_e/q4_standard_2.html). See also the [2025 technical standards chart, section 3](https://www.mlit.go.jp/road/toukei_chousa/road_db/pdf/2025/13-2.pdf).

| Design speed (km/h) | CIV standard max. slope | CIV narrow-road max. slope | CIV min. curve radius |
| ---: | ---: | ---: | ---: |
| 20 | 9% | 11% | 15 m |
| 30 | 8% | 10% | 30 m |
| 40 | 7% | 9% | 60 m |
| 50 | 6% | — | 100 m |
| 60 | 5% | — | 150 m |
| 80 | 4% | — | 280 m |
| 100 | 3% | — | 460 m |
| 120 | 2% | — | 710 m |

The CIV radius and standard grade values are intended to reference Articles 15 and 20 of the MLIT English ordinance. The narrow-road values are intended to represent exceptional Type 4 regular motor vehicle road grades at 20, 30 and 40 km/h. CIV uses the standard radius values, not the exceptional smaller radii permitted under certain conditions. Article 20 allows exceptional grades up to 3 percentage points above the standard for ordinary Type 1–3 roads, and 2 percentage points for ordinary Type 4 roads, where circumstances justify an exception. CIV applies only the selected low-speed Type 4 values shown above; the ordinance does not define this exception by an 8 m width threshold. See the [original Japanese ordinance](https://laws.e-gov.go.jp/law/345CO0000000320?occasion_date=20241028).

German urban and rural road values, China and India road values, and railway references other than the German main-line example remain subject to source verification. Japanese, German and USA reference values also require independent confirmation against the cited tables and editions.

### 🇨🇳 China — road reference sources

- [Ministry of Transport — JTG D20-2017 highway geometric design, official English edition](https://xxgk.mot.gov.cn/2020/jigou/glj/202107/t20210706_3611279.html). The existing CIV highway grades are intended to reference Table 8.2.1; confirmation is pending.
- [CJJ 37-2012 (2016 edition) — urban road horizontal alignment](https://gf.cabr-fire.com/m/article-47192.htm), section 6.2.
- [CJJ 37-2012 (2016 edition) — urban road vertical alignment](https://gf.cabr-fire.com/m/article-47228.htm), section 6.3.

Urban roads now use separate speed bands, normal maximum grades and normal banked radii from [CJJ 37-2012, Tables 6.2.2 and 6.3.1](https://zc.chd.edu.cn/_mediafile/zhangchi/2015/08/20/2fnx6pkxvp.pdf). This is a gameplay reference, not a check of actual banking. The highway radius array is intended to represent constrained-design values at 8% maximum superelevation in [JTG D20-2017, Table 7.3.2](https://xxgk.mot.gov.cn/jigou/glj/202107/P020210706517905491391.pdf#page=59). Normal highway design radii are larger; CIV does not measure actual banking. Changes to the urban tables in later editions remain under review.

| Urban speed (km/h) | Max. slope | Min. banked radius (m) |
| ---: | ---: | ---: |
| 20 | 8% | 40 |
| 30 | 7% | 85 |
| 40 | 6% | 150 |
| 50 | 5.5% | 200 |
| 60 | 5% | 300 |
| 80 | 4% | 400 |
| 100 | 3% | 650 |

### 🇮🇳 India — road reference sources (provisional)

Candidate references: IRC:73-2023 (non-urban roads), IRC:86 (urban roads), IRC:SP:99-2013 (expressways), and IRC:SP:90-2023. CIV currently uses a plain-terrain expressway reference of 2.5% and 1,000 m for its upper speed band. District-road, highway and expressway classification uses nominal speed and highway flags rather than legal road classes. Exact table values, applicable editions and terrain assumptions require independent confirmation before release.

### Conventional railway examples (partly provisional)

| Country | Reference speed / applicability | Max. or reference slope | Min. or reference radius |
| --- | --- | ---: | ---: |
| 🇺🇸 USA | Historical Northeast Corridor mixed-traffic reference; not speed-specific | 2% | 436 m |
| 🇩🇪 Germany | New main-line track; EBO §§ 6–7; not speed-specific | 1.25% | 300 m |
| 🇨🇳 China | Mixed traffic at 80 / 120 / 160 / 200 km/h | 0.6% (flat/rolling terrain) | 600 / 1,200 / 2,000 / 3,500 m |
| 🇯🇵 Japan | Ordinary freight-compatible rail; not speed-specific | 2.5% | 160 m |
| 🇮🇳 India | Broad-gauge project reference at 160 km/h | 0.67% (plains ruling grade) | 583 m (constrained curve) |

German main-line reference sources: [EBO § 6 (curve radius)](https://www.gesetze-im-internet.de/ebo/__6.html) and [EBO § 7 (gradient)](https://www.gesetze-im-internet.de/ebo/__7.html). Secondary railway references are 180 m and 4%, but are not specifically S-Bahn standards. Urban rapid transit and tram design fall under separate [BOStrab requirements](https://www.gesetze-im-internet.de/strabbo_1987/BJNR026480987.html); CIV does not yet assign numerical references to those networks.

The USA, Germany and Japan railway examples do not establish maximum permitted speeds; speed-dependent rail design also requires cant, service class and other data not determined by CIV. Trams, subways and unsupported networks retain game-based guidance; high-speed passenger-only rail is not a separately modeled class. Train prefabs above 200 km/h nominal speed fall back to native guidance rather than extrapolating the conventional references. CIV compares India's railway grade without curve compensation as an approximation.

- **Neutral:** within the reference with margin, unless native guidance is stricter.
- **Yellow:** approaching the reference (CIV caution band), or existing native caution.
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

- HC works independently of CIV.
- Both are visual mods, designed for safe removal.
- Remove CIV too if uninstalling HC.

## BETA and save safety

- No custom objects added to your city.
- Designed for safe removal; drawing labels return to vanilla behavior.
- **Please test on a copy of your saved city.**

Feedback welcome on [Discord](https://discord.gg/gwXgvtyhjc). Include steps to reproduce and `CivilEngineer.log` when reporting a problem.

## License and credits

Copyright River-Mochi. GPL-3.0-or-later with the Cities: Skylines II Linking Exception. See [LICENSE](LICENSE) and [LICENSE-EXCEPTION](LICENSE-EXCEPTION).

Compass and protractor icon sources: [SVG Repo](https://www.svgrepo.com/).
