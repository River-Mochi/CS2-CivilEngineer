# Civil Engineer (CIV)

**Precision tools for roads, rails and paths.**

Better measurements. Fewer overlapping labels. Cleaner road guides.

## Civil Engineer 2.0 — Total Ruler (in development)

**Measure everything — roads, rails, paths, terrain, bridges and areas.**

The new Ruler lets you measure anywhere without building anything.

- **Total Ruler:** up to 64 points for horizontal and 3D distances, elevations, slopes and live angles. Close a loop for area and perimeter; pause, resume, undo or clear.
- **Network snapping and curve following:** measure terrain, bridges and connected roads, rails and paths, including points between nodes.
- **Area tools:** measure border lengths, perimeter and area for surfaces, extractors, districts and park districts.
- **Realistic Slope + Curves:** optional slope and curve-radius guidance for roads and conventional rail, inspired by the USA, Germany, China, Japan and India.
- **Vertical clearance:** estimate the gap between crossing networks while drawing.
- **Rmin and speed limits:** minimum curve radius in drawing labels, speed limits in Stats and current → replacement speed comparisons in Replace mode.
- **Show Invisible:** toggle marker visibility.
- **New CIV and Ruler tabs:** customizable measurement appearance, zoom scaling, improved layout and game UI text scaling. All 15 languages updated.

The short name is now **CIV**. Existing settings are preserved.

Smart Labels, Smooth Glide and Network Stats remain available. The new guidance is advisory; it does not change vanilla construction restrictions.

## Features

- **Network Stats:** length, distance, slope, elevation, height/depth, relief, turn angle, curve radius, speed limit and compass.
- **Replace tool:** compare current and replacement speed limits.
- **Show Invisible:** show or hide vanilla network and object markers.
- **Smart Labels:** collision solver, fewer overlaps and less clutter. Keeps construction warnings.
- **Smooth Glide:** labels glide back when space clears. Fewer jumps.
- **Slope and rail curve indicators:** see when approaching or exceeding game limits.
- **Custom labels:** colors, transparency, font size, bold and decimals.
- **Units:** metric, US customary or zoning units (1 U = 8 m for length and distance).
- **Appearance presets:** save and restore your favorite label settings.

## Get started

- **Protractor button** or **Shift + L:** open/close the panel.
- **Smart Labels:** assign an optional shortcut in Options (unbound by default).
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
- Add up to 64 points to measure distances, elevation and slopes.
- Click the first point again to close an area and measure its perimeter. Area is available for simple straight-sided loops.
- **Done** keeps the measurement visible. **Undo** removes the last action. **Clear** starts again.
- Snap to network nodes, or enable Follow curve to measure along existing road, path and rail centerlines, including points between nodes. Solid lines show confirmed measurements, dashed lines show straight-distance fallback when a network route cannot be followed, and dotted lines show the live preview. Distance units and precision are shared with the CIV tab.
- Measure elevated roads and bridges, or the ground beneath them.
- Show border lengths while drawing or editing surfaces, extractor areas, districts and park districts. The panel shows perimeter and area for valid completed or hovered boundaries while the corresponding vanilla area tool is active. The floating area and border length labels can be switched off separately.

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

### Special Engineering Cases

Optional overrides apply only when a country profile is selected. Vanilla disables all realistic guidance, including special cases. Native construction warnings remain independent of the selected guidance.

Four optional settings live in the Civil Engineer Options menu under Special slope overrides. Enable them alongside any country profile; all start off:
- **Mountain roads (USA):** MassDOT mountain-road grades of 9–17% for local/collector roads up to 60 mph (about 97 km/h); 5–6% for highways in the 50–60 mph bands. Outside supported bands, the original guidance remains.
- **San Francisco trams:** a 9% slope example from the J-Church line, for standalone tram tracks and roads confirmed to carry tram lanes.
- **San Francisco cable cars:** a 21% slope example from Powell-Hyde. CS2 has no separate cable-car network type; enable this only for intentional cable-car-style builds using tram tracks or roads with tram lanes. Both San Francisco values are observed route examples from the [SFMTA archive](https://archives.sfmta.com/cms/rhome/geninfo.htm), not universal rail design limits.
- **S-Bahn-style subways:** a 4% passenger-only S-Bahn grade example ([rail alignment reference](https://www.trackopedia.com/en/encyclopedia/railway-system/alignment)), intended for steep urban passenger routes rather than freight/main-line rail. CS2 subway track is a player-selected proxy.

Special cases change advisory slopes only. Roads retain the selected country's curve reference; standalone tram/subway curve guidance remains native. Choose either San Francisco trams or cable cars, not both. The selected San Francisco option takes precedence over mountain roads when tram lanes are confirmed. Incomplete or mixed road previews retain road guidance. None of these switches changes the game's construction rules.

### Road reference examples

**Reference audit:** The numerical road values were checked against the cited published tables. The speed-to-class mappings, selection of terrain and banking cases, and applicability to CS2 are gameplay approximations, not independently validated road designs. CIV selects the next supported reference band when necessary.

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

- [RAA 2008 — Guidelines for the Design of Motorways](https://www.fgsv-verlag.de/pub/media/pdf/202_E_PDF.v.pdf), Tables 12 (curve radii) and 14 (grades).
- [RASt 2006 — Guidelines for the Design of Urban Roads](https://www.fgsv-verlag.de/pub/media/pdf/200_E_PDF.v.pdf), Tables 19–20 (see also the [2008 corrections](https://fgsv-verlag.de/pub/media/pdf/200.k.pdf#page=15)).
- [RAL — Guidelines for the Design of Rural Roads](https://www.fgsv-verlag.de/pub/media/pdf/201_E.v.pdf) (2012 edition, 2024 English translation), Tables 12 and 14.
- [PEGASUS technical report, Table 27](https://edocs.tib.eu/files/e01fb21/1750957779.pdf#page=93), motorway radius calculations based on RAA.

| CIV reference | Speed (km/h) | Max. slope | Min. radius |
| --- | ---: | ---: | ---: |
| Urban arterial | 50 | 8% | 80 m |
| Urban arterial | 70 | 6% | 190 m |
| Motorway | 80 | 6% | 280 m |
| Motorway | 100 | 4.5% | 470 m |
| Motorway | 120 | 4.5% | 720 m |
| Motorway | 130 | 4% | 900 m |

RAA specifies motorway grades by design class (EKA), not simply speed. CIV approximates these classes using nominal speed. The four motorway pairs match RAA Tables 12 and 14 (6% crossfall for radii). Urban references match RASt Tables 19 and 20; the rural values match the lower recommended radius and maximum grade for RAL EKL 3, 2 and 1. The speed-to-class mapping remains a gameplay approximation; RAL planning speed and RAA design class are not posted speed limits.

### 🇺🇸 USA — road reference sources

**AASHTO (American Association of State Highway and Transportation Officials)** and **FHWA (Federal Highway Administration)**

- [FHWA Highway Design, Chapter 9](https://highways.fhwa.dot.gov/sites/fhwa.dot.gov/files/Chapter_09.pdf), section 9.3.5.1.4, refers to AASHTO Green Book horizontal curve criteria.
- [FHWA Self-Enforcing Roadways, Chapter 3](https://www.fhwa.dot.gov/publications/research/safety/17098/004.cfm), explains the speed, banking and friction relationship.
- [Massachusetts DOT Project Development and Design Guide, Chapter 4](https://www.mass.gov/info-details/pddg-chapter-4-horizontal-and-vertical-alignment), Tables 4-2 and 4-3, provides publicly accessible AASHTO-derived radius examples.

The CIV values below match the selected cases in MassDOT Tables 4-2 and 4-3 (radii) and Tables 4-8, 4-12 and 4-13 (level-terrain grades). The local and collector grade cases represent rural or lower-intensity suburban settings; Table 4-11 provides different urban cases. CIV currently uses speed as a simplified proxy for these classes. Ordinary roads use a normal crown through 35 mph and 4% banking thereafter; highways use 6% banking. These are representative US design cases, not nationwide legal limits.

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

The CIV radius and standard grade values match Articles 15 and 20 of the MLIT English ordinance. The narrow-road values represent exceptional Type 4 regular motor vehicle road grades at 20, 30 and 40 km/h. CIV uses the standard radius values, not the exceptional smaller radii permitted under certain conditions. Article 20 allows exceptional grades up to 3 percentage points above the standard for ordinary Type 1–3 roads, and 2 percentage points for ordinary Type 4 roads, where circumstances justify an exception. CIV applies only the selected low-speed Type 4 values shown above; the ordinance does not define this exception by an 8 m width threshold. See the [original Japanese ordinance](https://laws.e-gov.go.jp/law/345CO0000000320?occasion_date=20241028).

### 🇨🇳 China — road reference sources

- [Ministry of Transport — JTG D20-2017 highway geometric design, official English edition](https://xxgk.mot.gov.cn/2020/jigou/glj/202107/t20210706_3611279.html). CIV highway grades match Table 8.2.1.
- [CJJ 37-2012 (2016 edition) — urban road horizontal alignment](https://gf.cabr-fire.com/m/article-47192.htm), section 6.2.
- [CJJ 37-2012 (2016 edition) — urban road vertical alignment](https://gf.cabr-fire.com/m/article-47228.htm), section 6.3.

Urban roads now use separate speed bands, normal maximum grades and normal banked radii from [CJJ 37-2012, Tables 6.2.2 and 6.3.1](https://zc.chd.edu.cn/_mediafile/zhangchi/2015/08/20/2fnx6pkxvp.pdf). This is a gameplay reference, not a check of actual banking. The highway radius array matches constrained-design values at 8% maximum superelevation in [JTG D20-2017, Table 7.3.2](https://xxgk.mot.gov.cn/jigou/glj/202107/P020210706517905491391.pdf#page=59). Normal highway design radii are larger; CIV does not measure actual banking. Urban normal grades match the 2012 Table 6.3.1; see the 2016 edition links above for current context.

| Urban speed (km/h) | Max. slope | Min. banked radius (m) |
| ---: | ---: | ---: |
| 20 | 8% | 40 |
| 30 | 7% | 85 |
| 40 | 6% | 150 |
| 50 | 5.5% | 200 |
| 60 | 5% | 300 |
| 80 | 4% | 400 |
| 100 | 3% | 650 |

### 🇮🇳 India — road reference sources

[IRC:73-2023 — Geometric Design Standards for Non-Urban Roads](https://law.resource.org/pub/in/bis/irc/irc.gov.in.131.2022.pdf), Tables 3.2, 6.1, 6.2, 7.1 and 7.2. CIV uses plain-terrain district-road and highway examples. Expressways use the newer 2% ruling grade and 1,000 m desirable radius; the older [IRC:SP:99-2013](https://law.resource.org/pub/in/bis/irc/irc.gov.in.sp.099.2013.pdf), Tables 2.5 and 2.9, specified 2.5% for plain terrain. CIV uses speed and highway flags rather than legal road classes. These are non-urban references; no separate IRC urban class is inferred.

### Conventional railway reference examples

| Country | Reference speed / applicability | Max. or reference slope | Min. or reference radius |
| --- | --- | ---: | ---: |
| 🇺🇸 USA | Historical Northeast Corridor mixed-traffic reference; not speed-specific | 2% | 436 m |
| 🇩🇪 Germany | New main-line track; EBO §§ 6–7; not speed-specific | 1.25% | 300 m |
| 🇨🇳 China | Mixed traffic at 80 / 120 / 160 / 200 km/h | 0.6% (normal mixed traffic) | 600 / 1,200 / 2,000 / 3,500 m |
| 🇯🇵 Japan | Ordinary freight-compatible rail; not speed-specific | 2.5% | 160 m |
| 🇮🇳 India | Broad-gauge project reference at 160 km/h | 0.67% (plains ruling grade) | 1,750 m (new line example) |

Rail reference sources: [US FRA historical NEC comparison, Table 2.1](https://railroads.dot.gov/sites/fra.dot.gov/files/fra_net/15202/PB92224252.pdf#page=16); [China NRA 2006 mixed-traffic examples, Article 31/Tables 3–4](https://source.nra.gov.cn/xxgk/gkml/ztjg/gfzd/bmgz/202206/t20220624_327439.shtml); [Japan MLIT ordinary railway model specifications, Articles 14 and 18](https://www.mlit.go.jp/english/2006/h_railway_bureau/Laws_concerning/14.pdf); [Indian Railways Construction Manual §201](https://www.iricen.gov.in/iricen/Works_Manuals/Indian%20Railways%20Construction%20Manual.pdf) and [DPR Annexure VIII](https://rb.indianrailways.gov.in/uploads/directorate/works/pdf/2023/13_12_2023-%20Proforma%20for%20submission%20of%20Detailed%20Project%20Report.pdf). These published examples are not a current speed certification. German main-line reference sources: [EBO § 6 (curve radius)](https://www.gesetze-im-internet.de/ebo/__6.html) and [EBO § 7 (gradient)](https://www.gesetze-im-internet.de/ebo/__7.html). Secondary railway references are 180 m and 4%, but are not specifically S-Bahn standards. Urban rapid transit and tram design fall under separate [BOStrab requirements](https://www.gesetze-im-internet.de/strabbo_1987/BJNR026480987.html); Only the optional slope examples above are assigned to standalone tram and subway networks; confirmed tram-bearing roads can also use the San Francisco grade exceptions.

The USA, Germany and Japan railway examples do not establish maximum permitted speeds; speed-dependent rail design also requires cant, service class and other data not determined by CIV. Without the optional slope overrides, trams, subways and unsupported networks retain game-based guidance; high-speed passenger-only rail is not a separately modeled class. Train prefabs above 200 km/h nominal speed fall back to native guidance rather than extrapolating the conventional references. CIV compares India's railway grade without curve compensation as an approximation.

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

## Save safety

- No custom objects added to your city.
- Designed for safe removal; drawing labels return to vanilla behavior.
- **Please test on a copy of your saved city.**

Feedback welcome on [Discord](https://discord.gg/gwXgvtyhjc). Include steps to reproduce and `CivilEngineer.log` when reporting a problem.

## License and credits

Copyright River-Mochi. GPL-3.0-or-later with the Cities: Skylines II Linking Exception. See [LICENSE](LICENSE) and [LICENSE-EXCEPTION](LICENSE-EXCEPTION).

Compass and archived protractor icon sources: [SVG Repo](https://www.svgrepo.com/).
