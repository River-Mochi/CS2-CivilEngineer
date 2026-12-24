# Ruler surface fill

## Area Bucket research

The Area Bucket checkout at `3f3f1b5` has two paths. Its native path converts the bucket's ordered points into a `Game.Areas.Node` buffer, repeats the first vertex, and emits a `Game.Tools.CreationDefinition` with the selected area prefab and `Game.Common.Updated`. On click it sets `ToolBaseSystem.applyMode` to `ApplyMode.Apply` to commit the generated preview. Its optional textured-preview path uses a custom definition and preview marker and creates areas from `AreaData.m_Archetype` itself. The public repo and local checkout contained no source reuse license. CIV's implementation uses the game APIs directly. [Area Bucket source](https://github.com/Cmyna/AreaBucket/tree/3f3f1b5)

## Vanilla API and CIV integration

The installed `Game.dll` was checked against the local game decompile. `SceneFlow.log` identifies the install as Cities: Skylines II `1.7.0f1`.

| Native API | How CIV uses it |
| --- | --- |
| `PrefabSystem.TryGetPrefab<SurfacePrefab>(Entity, out SurfacePrefab)`, `PrefabBase.isBuiltin`, `AreaData`, `AreaGeometryData`, `SurfaceData`, `RenderedAreaData` | Check the loaded rendered surface prefabs on click. Default to `Concrete Surface 01`, with `Grass Surface 01` as fallback. The installed localization contains both asset names. |
| `CreationDefinition.m_Prefab`, `Updated`, `Node(float3, float)`, `SurfaceLayerData(SurfaceLayer.Below)` | Submit the ordered outline with the first node repeated. `float.MinValue` asks vanilla to adjust each height to terrain. |
| `GenerateAreasSystem` and `Game.Areas.GeometrySystem` | Generate a temporary area with `TempFlags.Create` and `AreaFlags.Complete`, drop the repeated closure node, and triangulate the surface. |
| `ValidationSystem` and `ValidationSystem.Components` | Run native geometry and placement checks. CIV verifies the matching prefab and XZ node sequence, complete triangulation, positive finite `Geometry.m_SurfaceArea`, and absence of blocking error, cancellation, and override state. |
| `ToolBaseSystem.applyMode`, `ToolOutputSystem`, `ApplyAreasSystem` | Dispatch `ApplyMode.Apply` in a single Ruler tick. Vanilla removes `Temp` and marks the surface `Applied`, `Created` and `Updated`. CIV checks that the result became a permanent area. |

`Fill surface` is immediately left of the Surface area settings dropdown, with the dropdown either open or closed. The active Ruler accepts the click for an eligible closed boundary and locks out repeated clicks while a placement is pending. A successful fill leaves the measurement visible and disables another fill of that closed measurement. A rejected fill leaves the measurement available for retry or editing. Resume the Ruler before filling a paused measurement. The action is available in city gameplay.

The apply pass is global in vanilla. CIV checks the tool output query is empty before submitting, then checks that the matched surface preview is the only target before applying. A tool switch or cancellation discards the matching temporary surface and its definition. The existing tool remains under the player's control, including when the output guard declines a placement.

## Geometry and performance

Straight boundaries use the Ruler's placed vertices in order. For a followed Bézier or chain, CIV subdivides in XZ until each pair of control handles stays within 0.25 m of its chord and projects monotonically along it. The sampler uses the placed anchors at segment joins. It declines boundaries that exceed the subdivision or 256-vertex limits. The surface follows the ground even when the original measurement used elevated points. The Ruler's curved-area readout still displays a dash.

CIV checks the resulting ring for finite vertices, short edges, hairpin retracing, intersections or touching between nonadjacent edges, and positive area. Both windings and concave rings are supported. Vanilla also checks the selected prefab's spacing and placement requirements. The polygon checks run once when the Ruler loop closes. Prefab lookup and the native placement transaction run only on click. The queries target prefab data and temporary tool output. No new jobs or continuously running systems are registered.

## Save and uninstall

Successful placement uses the existing vanilla surface archetype and a built-in prefab reference. The surface's `Node` buffer is serialized by the game, and vanilla rebuilds its `Geometry` on load. CIV adds no serialized component or custom save data. The surface should remain editable with vanilla tools after CIV is removed. Verify that in-game on a test save.

## Gameplay checks

Local checks passed for C# source against the installed game references, TypeScript without emit, and isolated geometry cases for concavity, winding, crossing, touching, retracing, degenerate rings, curve sampling, and the vertex limit. The Release build and gameplay checks are pending.

Use a Release build on a disposable save with Mochi's Hover Colors active.

1. Open the Ruler tab. Verify the button stays beside the Surface area dropdown as it opens and closes. Check that an empty, open, or Done-but-unclosed measurement leaves it disabled.
2. Close a triangle on flat ground. Click Fill surface twice quickly. Verify a single visible surface, retained measurements, and a disabled button after placement. Edit or replace the result with the vanilla Surface tool.
3. Fill an L-shaped polygon in both directions. Inspect the notch and compare the surface border against the measured outline. Repeat on a slope or with elevated Ruler anchors to check that the material conforms to the ground.
4. Close a bow tie, a collapsed or retraced ring, and one with a touching nonadjacent edge. Check that the button stays disabled. Try a locally valid outline across an unowned tile to exercise native rejection and verify the measurement remains available.
5. Follow a curved road or a chain of curved segments, close the outline, and verify the surface follows the sampled curve through the joins. Try a tight or complex boundary and verify that rejection leaves the measurement intact.
6. Pause and resume a closed measurement. Check that another active tool's preview is never applied by Fill surface. Switch tools or undo during placement and check for an abandoned preview. Verify HC highlighting still works.
7. Save and reload with CIV active. Then load the save with CIV disabled and confirm the surface survives and can be edited, replaced, and bulldozed.

## Files and commits

Branch `feat/surface-fill` starts at `0a8a5d3` on the synced 2.0 `main`. The implementation is in the working tree with no new commits.

- `CivilEngineer/Systems/MeasureToolSystem.cs` and `MeasureToolSystem.SurfaceFill.cs` wire the Ruler lifecycle, boundary validation, and native placement.
- `CivilEngineer/Systems/UIBridge/CivilEngineerUISystem.MeasureTool.cs` exposes eligibility, status, and the click.
- `CivilEngineer/UI/src/roadEngineer/RoadEngineerPanel.tsx` and `RoadEngineerPanel.module.scss` place and style the action beside the settings control.
- `CivilEngineer/L10n/lang/en-US.json` supplies the English strings.
- `SurfaceFill.md` records the research and test steps.
