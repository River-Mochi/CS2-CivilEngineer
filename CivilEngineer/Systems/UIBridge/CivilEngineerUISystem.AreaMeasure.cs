// <copyright file="CivilEngineerUISystem.AreaMeasure.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

namespace CivilEngineer.UI
{
    using System.Collections.Generic;
    using System.Globalization;
    using CivilEngineer.Systems;
    using Colossal.UI.Binding;
    using Game.Areas;
    using Game.Common;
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
        private ValueBinding<string> m_LastAreaSummary = null!;
        private string m_ConfirmedAreaReading = string.Empty;
        private string m_PendingAreaReading = string.Empty;
        private Entity m_PendingArea;
        private Entity m_PendingAreaOriginal;
        private readonly List<float3> m_PendingAreaNodes = new();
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
            m_LastAreaSummary = AddValueBinding("LastAreaSummary", string.Empty);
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
            bool totals = supported && m_RulerOpen && Mod.Settings?.AreaTotals == true;
            string summary = string.Empty;
            string edgeLabels = string.Empty;
            ConfirmAppliedArea();
            if (areaTool != null && areaTool.actualMode == AreaToolSystem.Mode.Edit && (labels || totals))
            {
                ReadNativeArea(areaTool, prefab, kind, labels, totals, out edgeLabels, out summary, out Entity measuredArea);
                if (measuredArea != Entity.Null) RememberAreaReading(measuredArea, kind, summary);
            }
            UpdateIfChanged(m_LastAreaSummary, m_ConfirmedAreaReading);

            UpdateIfChanged(m_ActiveAreaKind, (int)kind);
            UpdateIfChanged(m_AreaEdgeLabel, edgeLabels);
            UpdateIfChanged(m_AreaSummary, summary);
            UpdateIfChanged(m_AreaEdgeLengths, Mod.Settings?.AreaEdgeLengths == true);
            UpdateIfChanged(m_AreaTotals, Mod.Settings?.AreaTotals ?? true);
            return labels;
        }

        private void ConfirmAppliedArea()
        {
            if (m_PendingArea == Entity.Null) return;
            bool previewExists = EntityManager.Exists(m_PendingArea)
                && !EntityManager.HasComponent<Deleted>(m_PendingArea);
            if (previewExists && EntityManager.HasComponent<Temp>(m_PendingArea)) return;

            // Vanilla promotes a new area in place and copies edited nodes onto the original.
            Entity committed = m_PendingAreaOriginal == Entity.Null ? m_PendingArea : m_PendingAreaOriginal;
            if (EntityManager.Exists(committed) && !EntityManager.HasComponent<Deleted>(committed)
                && !EntityManager.HasComponent<Hidden>(committed) && !EntityManager.HasComponent<Temp>(committed)
                && MatchesPendingBoundary(committed))
                m_ConfirmedAreaReading = m_PendingAreaReading;
            ResetPendingArea();
        }

        private void ResetPendingArea()
        {
            m_PendingArea = Entity.Null;
            m_PendingAreaOriginal = Entity.Null;
            m_PendingAreaReading = string.Empty;
            m_PendingAreaNodes.Clear();
        }

        private void RememberAreaReading(Entity area, AreaToolKind kind, string summary)
        {
            if (!EntityManager.HasComponent<Temp>(area)) return;
            Temp temp = EntityManager.GetComponentData<Temp>(area);
            if ((temp.m_Flags & (TempFlags.Create | TempFlags.Modify)) == 0) return;

            m_PendingAreaNodes.Clear();
            var nodes = EntityManager.GetBuffer<Node>(area, isReadOnly: true);
            for (int i = 0; i < nodes.Length; i++)
                m_PendingAreaNodes.Add(nodes[i].m_Position);

            // Cancel and apply are indistinguishable if the proposed edit leaves every vertex unchanged.
            if (MatchesPendingBoundary(temp.m_Original))
            {
                ResetPendingArea();
                return;
            }

            m_PendingArea = area;
            m_PendingAreaOriginal = temp.m_Original;
            m_PendingAreaReading = ((int)kind).ToString(CultureInfo.InvariantCulture) + "|" + summary;
        }

        private bool MatchesPendingBoundary(Entity area)
        {
            if (area == Entity.Null || !EntityManager.HasBuffer<Node>(area)) return false;
            var nodes = EntityManager.GetBuffer<Node>(area, isReadOnly: true);
            if (nodes.Length != m_PendingAreaNodes.Count) return false;
            for (int i = 0; i < nodes.Length; i++)
                if (!nodes[i].m_Position.Equals(m_PendingAreaNodes[i])) return false;
            return true;
        }

        private void ReadNativeArea(AreaToolSystem tool, Entity prefab, AreaToolKind kind, bool labels, bool totals,
            out string edgeLabels, out string summary, out Entity measuredArea)
        {
            edgeLabels = summary = string.Empty;
            measuredArea = Entity.Null;
            var points = tool.GetControlPoints(out var moveStartPositions, out var dependency);
            dependency.Complete();
            if (!points.IsCreated || points.Length == 0) return;

            Camera? camera = labels ? m_MeasureCamera.activeCamera : null;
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
                if (camera == null || points.Length < 2) return;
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
            float spatial = 0f;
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
                        spatial += math.distance(a, b);
                        low = math.min(low, a.y);
                        high = math.max(high, a.y);
                    }
                }

                if (camera != null && i >= count - MeasureToolSystem.MaxPoints)
                    AppendNativeEdge(camera, i, a, b, hasHeights);
            }
            edgeLabels = m_MeasureLabelText.ToString();
            if (!totals || (!hovering && EntityManager.HasComponent<Error>(area))
                || !EntityManager.HasComponent<Geometry>(area) || !EntityManager.HasBuffer<Triangle>(area)
                || EntityManager.GetBuffer<Triangle>(area, isReadOnly: true).Length == 0) return;
            float squareMeters = EntityManager.GetComponentData<Geometry>(area).m_SurfaceArea;
            if (!math.isfinite(squareMeters) || squareMeters <= 0f) return;
            measuredArea = area;
            summary = string.Concat(hovering ? "0" : "1", "|", Metric(horizontal), "|", Metric(squareMeters),
                "|", hasHeights ? Metric(spatial) : "", "|", hasHeights ? Metric(high - low) : "");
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
