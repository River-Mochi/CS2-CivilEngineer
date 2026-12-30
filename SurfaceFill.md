# Ruler surface fill

## Area Bucket research

The Area Bucket checkout at `3f3f1b5` has two paths. Its native path converts the bucket's ordered points into a `Game.Areas.Node` buffer, repeats the first vertex, and emits a `Game.Tools.CreationDefinition` with the selected area prefab and `Game.Common.Updated`. On click it sets `ToolBaseSystem.applyMode` to `ApplyMode.Apply` to commit the generated preview. Its optional textured-preview path uses a custom definition and preview marker and creates areas from `AreaData.m_Archetype` itself. The public repo and local checkout contained no source reuse license. CIV's implementation uses the game APIs directly. [Area Bucket source](https://github.com/Cmyna/AreaBucket/tree/3f3f1b5)

## Vanilla API and CIV integration

The installed `Game.dll` was checked against the local game decompile. `SceneFlow.log` identifies the install as Cities: Skylines II `1.7.0f1`.

| Native API | How CIV uses it |
| --- | --- |
| `PrefabSystem.TryGetPrefab<SurfacePrefab>(Entity, out SurfacePrefab)`, `PrefabBase.isBuiltin`, `AreaData`, `AreaGeometryData`, `SurfaceData`, `RenderedAreaData` | Check the loaded rendered surface prefabs on click. Use the player's choice of `Concrete Surface 01` or `Grass Surface 01`, with no substitution. |
| `CreationDefinition.m_Prefab`, `Updated`, `Node(float3, float)`, `SurfaceLayerData(SurfaceLayer.Below)` | Submit the ordered outline with the first node repeated. `float.MinValue` asks vanilla to adjust each height to terrain. |
| `GenerateAreasSystem` and `Game.Areas.GeometrySystem` | Generate a temporary area with `TempFlags.Create` and `AreaFlags.Complete`, drop the repeated closure node, and triangulate the surface. |
| `ValidationSystem` and `ValidationSystem.Components` | Run native geometry and placement checks. CIV verifies the matching prefab and XZ node sequence, complete triangulation, positive finite `Geometry.m_SurfaceArea`, and no cancellation. Placement uses the same `GetAllowApply` gate as the vanilla Area tool: `Error` blocks, `Warning` and `Override` do not. |
| `ToolBaseSystem.applyMode`, `ToolOutputSystem`, `ApplyAreasSystem` | Dispatch `ApplyMode.Apply` in a single Ruler tick. Vanilla removes `Temp` and marks the surface `Applied`, `Created` and `Updated`. CIV checks that the result became a permanent area. |

The Ruler's collapsible `Fill area` section sits below Clear / Done / Undo and does not depend on Ruler settings. It has a Concrete / Grass dropdown and `Apply surface`. A successful fill leaves the measurement visible and disables another fill of that closed measurement. A rejected fill leaves it available for retry or editing. Resume the Ruler before filling a paused measurement. The action is available in city gameplay.

Surfaces may overlap; CIV adds no overlap rule. Trees and props under the outline follow vanilla behavior: validation tags them `Override` (hidden) or `Warning` (removed) and the apply consumes those tags. Checks suppressed by the game or Anarchy create no tags.

The apply pass is global in vanilla. CIV checks that no `Temp`, `Warning` or `Override` entity exists before submitting. Before applying, every `Temp` entity must be the matched preview or one of its warning icons. A rejected or cancelled placement removes the preview, its icons and the validation tags.

## Geometry and performance

Straight boundaries use the Ruler's placed vertices in order. For a followed Bézier or chain, CIV subdivides in XZ until each pair of control handles stays within 0.25 m of its chord and projects monotonically along it. The sampler uses the placed anchors at segment joins. It declines boundaries that exceed the subdivision or 256-vertex limits. The surface follows the ground even when the original measurement used elevated points. The Ruler's curved-area readout still displays a dash.

CIV checks the resulting ring for finite vertices, short edges, hairpin retracing, intersections or touching between nonadjacent edges, and positive area. Both windings and concave rings are supported. Vanilla also checks the selected prefab's spacing and placement requirements. The polygon checks run once when the Ruler loop closes. Prefab lookup and the native placement transaction run only on click. The queries target prefab data and temporary tool output. No new jobs or continuously running systems are registered.

## Save and uninstall

Successful placement uses the existing vanilla surface archetype and a built-in prefab reference. The surface's `Node` buffer is serialized by the game, and vanilla rebuilds its `Geometry` on load. CIV adds no serialized component or custom save data. The surface should remain editable with vanilla tools after CIV is removed. Verify that in-game on a test save.

## Gameplay checks

C# compilation against the installed game references and the TypeScript check pass. The Release build and gameplay checks are pending.

Use a Release build on a disposable save with Mochi's Hover Colors active.

1. Open the Ruler tab with settings closed and open. `Fill area` expands below Clear / Done / Undo without widening the panel. `Apply surface` is disabled for empty, open and Done-but-unclosed measurements.
2. Close a triangle on flat ground. Apply Concrete, clicking twice quickly. Verify one surface, retained measurements and a disabled button. Repeat with Grass.
3. Fill an L-shaped polygon in both directions, on a slope, and over an existing surface.
4. Close a bow tie and a ring with a touching edge: the button stays disabled. Try an unowned tile: rejection keeps the measurement and leaves no preview, icon or highlight.
5. Fill over trees, bushes and props, then over the same with Anarchy on. Compare with the vanilla Surface tool.
6. Follow a curved road, close the outline and verify the surface follows the curve.
7. Switch tools, Undo, Clear and right-click during placement: no abandoned preview, and the next tool removes nothing unexpected. Activate the Ruler by hotkey while hovering an object, then fill.
8. Save and reload with CIV active. Then load the save with CIV disabled and confirm the surface survives and can be edited, replaced, and bulldozed.
