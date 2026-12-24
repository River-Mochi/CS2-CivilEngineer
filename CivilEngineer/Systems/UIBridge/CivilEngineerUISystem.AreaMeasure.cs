// <copyright file="CivilEngineerUISystem.AreaMeasure.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

namespace CivilEngineer.UI
{
    using System.Globalization;
    using CivilEngineer.Systems;
    using Colossal.UI.Binding;
    using Game.Areas;
    using Game.Common;
    using Game.Input;
    using Game.Prefabs;
    using Game.Tools;
    using Unity.Collections;
    using Unity.Entities;
    using Unity.Mathematics;
    using UnityEngine;

    public partial class CivilEngineerUISystem
    {
        private enum AreaToolKind { None, Surface, Extractor, District, ParkDistrict, Unsupported }

        private EntityQuery m_AreaPreviewQuery;
        private ValueBinding<int> m_ActiveAreaKind = null!;
        private ValueBinding<string> m_AreaEdgeLabel = null!;
        private ValueBinding<string> m_AreaSummary = null!;
        private ValueBinding<bool> m_AreaEdgeLengths = null!;
        private ValueBinding<bool> m_AreaTotals = null!;

        private void RegisterAreaMeasureBindings()
        {
            m_AreaPreviewQuery = GetEntityQuery(new EntityQueryDesc
            {
                All = new[] { ComponentType.ReadOnly<Area>(), ComponentType.ReadOnly<Node>(),
                    ComponentType.ReadOnly<Temp>(), ComponentType.ReadOnly<PrefabRef>() },
                None = new[] { ComponentType.ReadOnly<Deleted>() },
            });
            m_ActiveAreaKind = AddValueBinding("ActiveAreaKind", 0);
            m_AreaEdgeLabel = AddValueBinding("AreaEdgeLabel", string.Empty);
            m_AreaSummary = AddValueBinding("AreaSummary", string.Empty);
            m_AreaEdgeLengths = AddValueBinding("AreaEdgeLengths", Mod.Settings?.AreaEdgeLengths == true);
            m_AreaTotals = AddValueBinding("AreaTotals", Mod.Settings?.AreaTotals ?? true);
        }

        private AreaToolKind GetAreaToolKind(Entity prefab)
        {
            if (prefab == Entity.Null || !EntityManager.HasComponent<AreaGeometryData>(prefab)) return AreaToolKind.Unsupported;
            return EntityManager.GetComponentData<AreaGeometryData>(prefab).m_Type switch
            {
                AreaType.Surface => AreaToolKind.Surface,
                AreaType.Lot when EntityManager.HasComponent<ExtractorAreaData>(prefab) => AreaToolKind.Extractor,
                AreaType.District => AreaToolKind.District,
                AreaType.OverlayDistrict when m_RoadEngineerPrefabs?.TryGetPrefab<LeisureDistrictPrefab>(prefab, out _) == true
                    => AreaToolKind.ParkDistrict,
                _ => AreaToolKind.Unsupported,
            };
        }

        private bool UpdateAreaMeasureBindings()
        {
            var areaTool = m_RoadMeasurementToolSystem?.activeTool as AreaToolSystem;
            Entity prefab = Entity.Null;
            if (areaTool?.prefab != null && m_RoadEngineerPrefabs != null)
                m_RoadEngineerPrefabs.TryGetEntity(areaTool.prefab, out prefab);

            AreaToolKind kind = areaTool == null ? AreaToolKind.None : GetAreaToolKind(prefab);
            bool supported = kind != AreaToolKind.None && kind != AreaToolKind.Unsupported;
            bool labels = supported && Mod.Settings?.AreaEdgeLengths == true;
            bool totals = supported && Mod.Settings?.AreaTotals == true;
            string summary = string.Empty;
            string edgeLabels = string.Empty;
            if (areaTool != null && areaTool.actualMode == AreaToolSystem.Mode.Edit && (labels || totals))
            {
                ReadNativeArea(areaTool, prefab, kind, labels, totals, out edgeLabels, out summary);
            }

            UpdateIfChanged(m_ActiveAreaKind, (int)kind);
            UpdateIfChanged(m_AreaEdgeLabel, edgeLabels);
            UpdateIfChanged(m_AreaSummary, summary);
            UpdateIfChanged(m_AreaEdgeLengths, Mod.Settings?.AreaEdgeLengths == true);
            UpdateIfChanged(m_AreaTotals, Mod.Settings?.AreaTotals ?? true);
            return labels || totals;
        }

        private void ReadNativeArea(AreaToolSystem tool, Entity prefab, AreaToolKind kind, bool labels, bool totals,
            out string edgeLabels, out string summary)
        {
            edgeLabels = summary = string.Empty;
            var points = tool.GetControlPoints(out var moveStartPositions, out var dependency);
            dependency.Complete();
            if (!points.IsCreated || points.Length == 0) return;

            Camera? camera = (labels || totals) ? m_MeasureCamera.activeCamera ?? Camera.main : null;
            m_MeasureLabelText.Clear();
            AreaToolSystem.State state = tool.state;
            bool creating = state == AreaToolSystem.State.Create;
            bool hovering = state == AreaToolSystem.State.Default;
            bool closing = creating && points.Length >= 4
                && points[points.Length - 1].m_Position.Equals(points[0].m_Position);

            Entity original = Entity.Null;
            var targets = hovering ? points : moveStartPositions;
            if (!creating)
            {
                // A shared border may have several targets. Measure the primary matching area.
                for (int i = 0; i < targets.Length; i++)
                {
                    Entity candidate = targets[i].m_OriginalEntity;
                    if (MatchesNativeArea(candidate, kind) && !EntityManager.HasComponent<Temp>(candidate))
                    {
                        original = candidate;
                        break;
                    }
                }
                if (original == Entity.Null) return;
            }

            bool hasHeights = kind == AreaToolKind.Surface || kind == AreaToolKind.Extractor;
            if (creating && !closing)
            {
                if (!labels || camera == null || points.Length < 2) return;
                // Generated nodes carry the game's adjusted heights. A stale or omitted
                // preview endpoint can still have an XZ label from the live control points.
                Entity generated = hasHeights ? FindNativePreview(kind, prefab, tool.recreate, true) : Entity.Null;
                DynamicBuffer<Node> generatedNodes = generated == Entity.Null
                    ? default : EntityManager.GetBuffer<Node>(generated, isReadOnly: true);
                int first = math.max(0, points.Length - 1 - MeasureToolSystem.MaxPoints);
                for (int i = first; i < points.Length - 1; i++)
                {
                    ControlPoint a = points[i];
                    ControlPoint b = points[i + 1];
                    if (a.Equals(default(ControlPoint)) || b.Equals(default(ControlPoint))) continue;
                    bool useNativeHeights = generatedNodes.IsCreated && i + 1 < generatedNodes.Length
                        && generatedNodes[i].m_Position.xz.Equals(a.m_Position.xz)
                        && generatedNodes[i + 1].m_Position.xz.Equals(b.m_Position.xz);
                    AppendNativeEdge(camera, i, useNativeHeights ? generatedNodes[i].m_Position : a.m_Position,
                        useNativeHeights ? generatedNodes[i + 1].m_Position : b.m_Position, useNativeHeights);
                }
                edgeLabels = m_MeasureLabelText.ToString();
                return;
            }

            Entity area = hovering ? original : FindNativePreview(kind, prefab, creating ? tool.recreate : original, creating);
            if (area == Entity.Null) return;
            if ((EntityManager.GetComponentData<Area>(area).m_Flags & (AreaFlags.Complete | AreaFlags.Slave)) != AreaFlags.Complete)
                return;

            var nodes = EntityManager.GetBuffer<Node>(area, isReadOnly: true);
            int count = nodes.Length;
            if (count > 1 && nodes[count - 1].m_Position.Equals(nodes[0].m_Position)) count--;
            if (count < 3 || (closing && !MatchesClosingPoints(nodes, count, points))) return;

            float horizontal = 0f;
            float low = float.PositiveInfinity;
            float high = float.NegativeInfinity;
            // Native ordinary areas are a single ring of straight edges. Generated slave areas
            // with hole-bridging edges are filtered above. Use vanilla's XZ triangulated area.
            int firstEdge = totals ? 0 : math.max(0, count - MeasureToolSystem.MaxPoints);
            for (int i = firstEdge; i < count; i++)
            {
                float3 a = nodes[i].m_Position;
                float3 b = nodes[(i + 1) % count].m_Position;
                if (!math.all(math.isfinite(a)) || !math.all(math.isfinite(b))) return;
                if (totals)
                {
                    horizontal += math.distance(a.xz, b.xz);
                    if (hasHeights)
                    {
                        low = math.min(low, a.y);
                        high = math.max(high, a.y);
                    }
                }

                if (labels && camera != null && i >= count - MeasureToolSystem.MaxPoints)
                    AppendNativeEdge(camera, i, a, b, hasHeights);
            }
            edgeLabels = m_MeasureLabelText.ToString();
            if (!totals || (!hovering && EntityManager.HasComponent<Error>(area))
                || !EntityManager.HasComponent<Geometry>(area) || !EntityManager.HasBuffer<Triangle>(area)
                || EntityManager.GetBuffer<Triangle>(area, isReadOnly: true).Length == 0) return;
            float squareMeters = EntityManager.GetComponentData<Geometry>(area).m_SurfaceArea;
            if (!math.isfinite(squareMeters) || squareMeters <= 0f) return;
            summary = string.Concat(hovering ? "0" : "1", "|", Metric(horizontal), "|", Metric(squareMeters),
                "||", hasHeights ? Metric(high - low) : "");
            // The ground summary is independent of the panel and border-length switch.
            // Surface editing follows the live cursor, rather than projecting the entire
            // polygon just to find a label position. Keep other native tools unchanged.
            float2 position = default;
            bool positioned = kind == AreaToolKind.Surface
                ? TryGetSurfaceCursorLabelPosition(out position)
                : camera != null && TryGetNativeAreaLabelPosition(camera, nodes, count, out position);
            if (positioned)
            {
                AppendMeasureLabel(-2, position, squareMeters, float.NaN);
                edgeLabels = m_MeasureLabelText.ToString();
            }
        }

        private static bool TryGetSurfaceCursorLabelPosition(out float2 screen)
        {
            screen = default;
            if (!InputManager.instance.mouseOnScreen || Screen.width <= 0 || Screen.height <= 0) return false;
            Vector3 mouse = InputManager.instance.mousePosition;
            float2 cursor = new(mouse.x / Screen.width, 1f - mouse.y / Screen.height);
            if (!math.all(math.isfinite(cursor)) || math.any(cursor < 0f) || math.any(cursor > 1f)) return false;

            // Use the overlay's normalized top-left coordinates. Keep the readout
            // below the pointer, or above it near the bottom edge of the screen.
            float offset = 0.028f;
            float y = cursor.y + offset;
            if (y > 0.96f) y = cursor.y - offset;
            screen = new float2(math.clamp(cursor.x, 0.10f, 0.90f), math.clamp(y, 0.04f, 0.96f));
            return true;
        }

        private static bool TryGetNativeAreaLabelPosition(Camera camera, DynamicBuffer<Node> nodes, int count, out float2 screen)
        {
            screen = default;
            FixedList4096Bytes<float2> polygon = default;
            float2 low = new(float.PositiveInfinity);
            float2 high = new(float.NegativeInfinity);
            // Keep projection work bounded on very detailed area boundaries.
            int stride = math.max(1, (count + polygon.Capacity - 1) / polygon.Capacity);
            for (int i = 0; i < count; i += stride)
            {
                Vector3 point = camera.WorldToViewportPoint((Vector3)nodes[i].m_Position);
                if (!math.all(math.isfinite(new float3(point.x, point.y, point.z))) || point.z <= 0f) return false;
                float2 vertex = new(point.x, 1f - point.y);
                polygon.Add(vertex);
                low = math.min(low, vertex);
                high = math.max(high, vertex);
            }
            return TryGetProjectedAreaLabelPosition(polygon, low, high, out screen);
        }

        private bool MatchesNativeArea(Entity area, AreaToolKind kind) => area != Entity.Null
            && EntityManager.HasComponent<Area>(area) && EntityManager.HasBuffer<Node>(area)
            && !EntityManager.HasComponent<Deleted>(area) && EntityManager.HasComponent<PrefabRef>(area)
            && GetAreaToolKind(EntityManager.GetComponentData<PrefabRef>(area).m_Prefab) == kind;

        private Entity FindNativePreview(AreaToolKind kind, Entity prefab, Entity original, bool creating)
        {
            using var candidates = m_AreaPreviewQuery.ToEntityArray(Allocator.Temp);
            Entity match = Entity.Null;
            foreach (Entity candidate in candidates)
            {
                Temp temp = EntityManager.GetComponentData<Temp>(candidate);
                TempFlags expected = creating && original == Entity.Null ? TempFlags.Create : TempFlags.Modify;
                if (temp.m_Original != original || (temp.m_Flags & expected) == 0
                    || (temp.m_Flags & (TempFlags.Delete | TempFlags.Hidden | TempFlags.Cancel)) != 0
                    || !MatchesNativeArea(candidate, kind)) continue;
                if (creating && EntityManager.GetComponentData<PrefabRef>(candidate).m_Prefab != prefab) continue;
                if (match != Entity.Null) return Entity.Null;
                match = candidate;
            }
            return match;
        }

        private static bool MatchesClosingPoints(DynamicBuffer<Node> nodes, int count, NativeList<ControlPoint> points)
        {
            // Native generation strips the repeated closing point and may adjust its heights.
            if (count != points.Length - 1) return false;
            for (int i = 0; i < count; i++)
                if (!nodes[i].m_Position.xz.Equals(points[i].m_Position.xz)) return false;
            return true;
        }

        private void AppendNativeEdge(Camera camera, int id, float3 a, float3 b, bool hasHeights)
        {
            float horizontal = math.distance(a.xz, b.xz);
            if (!math.isfinite(horizontal) || horizontal < 0.01f) return;
            float spatial = hasHeights ? math.distance(a, b) : float.NaN;
            Vector3 viewport = camera.WorldToViewportPoint((Vector3)((a + b) * 0.5f + new float3(0f, 1.5f, 0f)));
            if (!math.all(math.isfinite(new float3(viewport.x, viewport.y, viewport.z))) || viewport.z <= 0f
                || viewport.x < 0.02f || viewport.x > 0.98f || viewport.y < 0.02f || viewport.y > 0.98f) return;

            AppendMeasureLabel(id, new float2(viewport.x, 1f - viewport.y), horizontal,
                hasHeights ? (b.y - a.y) / horizontal * 100f : float.NaN);
            if (math.isfinite(spatial)) m_MeasureLabelText.Append('|').Append(Metric(spatial));
        }

        private static string Metric(float value) => value.ToString("F3", CultureInfo.InvariantCulture);
    }
}
