// <copyright file="MeasureToolSystem.SurfaceFill.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

namespace CivilEngineer.Systems
{
    using System;
    using System.Collections.Generic;
    using Colossal.Mathematics;
    using CS2Shared.RiverMochi;
    using Game;
    using Game.Areas;
    using Game.Common;
    using Game.Notifications;
    using Game.Prefabs;
    using Game.SceneFlow;
    using Game.Tools;
    using Unity.Collections;
    using Unity.Entities;
    using Unity.Mathematics;

    public partial class MeasureToolSystem
    {
        private enum SurfaceFillState { Unavailable, Ready, Queued, Validating, Applying, Filled, Failed }

        private const int MaxSurfaceVertices = 256;
        private const float CurveTolerance = 0.25f;
        private readonly List<float2> m_SurfaceVertices = new(kMaxPoints);
        private SurfaceFillState m_SurfaceFillState;
        private EntityQuery m_SurfaceFillPrefabs;
        private EntityQuery m_SurfaceFillPreviews;
        private EntityQuery m_ToolApplyTargets;
        private EntityQuery m_SurfaceValidationTags;
        private Entity m_SurfaceFillPrefab;
        private Entity m_SurfaceDefinition;
        private Entity m_AppliedSurface;
        private bool m_FillWithGrass;

        internal string SurfaceFillFeedback => !m_ToolSystem.actionMode.IsGame() ? "cityOnly" : m_SurfaceFillState switch
        {
            SurfaceFillState.Queued or SurfaceFillState.Validating or SurfaceFillState.Applying => "pending",
            SurfaceFillState.Filled => "filled",
            SurfaceFillState.Failed => "failed",
            _ => string.Empty,
        };
        internal bool CanFillSurface => m_Closed && m_ToolSystem.activeTool == this && m_ToolSystem.actionMode.IsGame()
            && !GameManager.instance.isGameLoading
            && (m_SurfaceFillState == SurfaceFillState.Ready || m_SurfaceFillState == SurfaceFillState.Failed);

        private void InitializeSurfaceFill()
        {
            m_SurfaceFillPrefabs = GetEntityQuery(ComponentType.ReadOnly<PrefabData>(), ComponentType.ReadOnly<AreaData>(),
                ComponentType.ReadOnly<AreaGeometryData>(), ComponentType.ReadOnly<SurfaceData>(),
                ComponentType.ReadOnly<RenderedAreaData>(), ComponentType.Exclude<Deleted>());
            m_SurfaceFillPreviews = GetEntityQuery(ComponentType.ReadOnly<Temp>(), ComponentType.ReadOnly<Area>(),
                ComponentType.ReadOnly<Node>(), ComponentType.ReadOnly<PrefabRef>());
            // ToolOutputSystem dispatches a global apply. Guard every kind of target
            // that ToolApplySystem would consume, including deleted temp entities.
            m_ToolApplyTargets = GetEntityQuery(new EntityQueryDesc
            {
                Any = new[] { ComponentType.ReadOnly<Temp>(), ComponentType.ReadOnly<Warning>(), ComponentType.ReadOnly<Game.Tools.Override>() },
            });
            m_SurfaceValidationTags = GetEntityQuery(new EntityQueryDesc
            {
                Any = new[] { ComponentType.ReadOnly<Error>(), ComponentType.ReadOnly<Warning>(), ComponentType.ReadOnly<Game.Tools.Override>() },
                None = new[] { ComponentType.ReadOnly<Temp>(), ComponentType.ReadOnly<Deleted>() },
            });
        }

        // material: 0 = concrete, 1 = grass.
        internal void RequestSurfaceFill(int material)
        {
            if (!CanFillSurface || (material != 0 && material != 1)) return;
            m_FillWithGrass = material == 1;
            m_SurfaceFillState = SurfaceFillState.Queued;
        }

        private void UpdateSurfaceFill()
        {
            try
            {
                switch (m_SurfaceFillState)
                {
                    case SurfaceFillState.Queued: SubmitSurfaceDefinition(); break;
                    case SurfaceFillState.Validating: ValidateSurfacePreview(); break;
                    case SurfaceFillState.Applying: ConfirmSurfaceApplied(); break;
                }
            }
            catch (Exception ex)
            {
                RejectSurfaceFill("Surface placement failed.", ex);
            }
        }

        private void SubmitSurfaceDefinition()
        {
            if (!m_ToolApplyTargets.IsEmptyIgnoreFilter)
            {
                RejectSurfaceFill("Another tool has pending output.");
                return;
            }

            m_SurfaceFillPrefab = FindSurfaceFillPrefab();
            if (m_SurfaceFillPrefab == Entity.Null)
            {
                RejectSurfaceFill("The vanilla fill surface prefab is unavailable.");
                return;
            }

            var geometry = EntityManager.GetComponentData<AreaGeometryData>(m_SurfaceFillPrefab);
            if (!HasSurfaceEdgeLengths(AreaUtils.GetMinNodeDistance(geometry)))
            {
                RejectSurfaceFill("The selected surface requires more space between boundary vertices.");
                return;
            }

            m_SurfaceDefinition = EntityManager.CreateEntity();
            EntityManager.AddComponentData(m_SurfaceDefinition, new CreationDefinition { m_Prefab = m_SurfaceFillPrefab });
            EntityManager.AddComponentData(m_SurfaceDefinition, new SurfaceLayerData(SurfaceLayer.Below));
            var nodes = EntityManager.AddBuffer<Node>(m_SurfaceDefinition);
            foreach (float2 point in m_SurfaceVertices)
                nodes.Add(new Node(new float3(point.x, 0f, point.y), float.MinValue));
            nodes.Add(nodes[0]); // GenerateAreasSystem uses the repeated vertex as its closure marker.
            EntityManager.AddComponent<Updated>(m_SurfaceDefinition);
            m_SurfaceFillState = SurfaceFillState.Validating;
        }

        private Entity FindSurfaceFillPrefab()
        {
            // Built-in prefab IDs can carry an asset hash. Resolve the actual loaded
            // entities by name within the rendered surface prefab archetypes.
            using var candidates = m_SurfaceFillPrefabs.ToEntityArray(Allocator.Temp);
            string requested = m_FillWithGrass ? "Grass Surface 01" : "Concrete Surface 01";
            foreach (Entity candidate in candidates)
            {
                if (!m_PrefabSystem.TryGetPrefab<SurfacePrefab>(candidate, out var prefab) || !prefab.isBuiltin
                    || prefab.name != requested) continue;

                AreaGeometryData geometry = EntityManager.GetComponentData<AreaGeometryData>(candidate);
                if (geometry.m_Type != AreaType.Surface
                    || (geometry.m_Flags & (GeometryFlags.OnWaterSurface | GeometryFlags.ClipTerrain | GeometryFlags.PhysicalGeometry)) != 0
                    || (EntityManager.HasBuffer<Game.Prefabs.SubArea>(candidate)
                        && EntityManager.GetBuffer<Game.Prefabs.SubArea>(candidate, isReadOnly: true).Length != 0)) continue;

                return candidate;
            }
            return Entity.Null;
        }

        private void ValidateSurfacePreview()
        {
            // The previous frame's modification phases have generated, triangulated,
            // and validated the preview. Apply only this specific, complete creation.
            Entity preview = FindSurfaceFillPreview();
            if (preview == Entity.Null || !IsIsolatedPreview(preview)
                // ToolApplySystem deletes a Warning-tagged entity.
                || EntityManager.HasComponent<Deleted>(preview) || EntityManager.HasComponent<Warning>(preview)
                || (EntityManager.GetComponentData<Temp>(preview).m_Flags & (TempFlags.Cancel | TempFlags.Delete | TempFlags.Hidden)) != 0
                || (EntityManager.GetComponentData<Area>(preview).m_Flags & AreaFlags.Complete) == 0
                || !EntityManager.HasComponent<Geometry>(preview) || !EntityManager.HasBuffer<Triangle>(preview)
                || EntityManager.GetBuffer<Triangle>(preview, isReadOnly: true).Length != m_SurfaceVertices.Count - 2)
            {
                RejectSurfaceFill("Vanilla did not produce a valid, isolated surface preview.");
                return;
            }

            // Same gate as the vanilla Area tool: errors block, warnings and overrides
            // do not. Error checks suppressed by the game or Anarchy never appear here.
            if (!GetAllowApply())
            {
                RejectSurfaceFill("Vanilla placement validation blocked the surface.");
                return;
            }

            float area = EntityManager.GetComponentData<Geometry>(preview).m_SurfaceArea;
            if (!math.isfinite(area) || area <= 0f)
            {
                RejectSurfaceFill("Vanilla reported an invalid surface area.");
                return;
            }

            RemoveSurfaceDefinition();
            m_AppliedSurface = preview;
            m_SurfaceFillState = SurfaceFillState.Applying;
            applyMode = ApplyMode.Apply;
        }

        // ToolOutputSystem applies every Temp, Warning, and Override entity. Submit
        // required none, so allow only this preview, its warning icons, and the tags
        // validation put on permanent objects under it.
        private bool IsIsolatedPreview(Entity preview)
        {
            using var targets = m_ToolApplyTargets.ToEntityArray(Allocator.Temp);
            foreach (Entity target in targets)
                if (target != preview && EntityManager.HasComponent<Temp>(target) && !IsPreviewIcon(target, preview))
                    return false;
            return true;
        }

        private bool IsPreviewIcon(Entity entity, Entity preview) => preview != Entity.Null
            && EntityManager.HasComponent<Icon>(entity) && EntityManager.HasComponent<Owner>(entity)
            && EntityManager.GetComponentData<Owner>(entity).m_Owner == preview;

        // A rejected preview must not leave tags or icons for another tool to apply.
        private void DiscardValidationResults(Entity preview)
        {
            using (var targets = m_ToolApplyTargets.ToEntityArray(Allocator.Temp))
                foreach (Entity target in targets)
                    if (EntityManager.HasComponent<Temp>(target) && IsPreviewIcon(target, preview))
                        DiscardSurfacePreview(target);

            using var tagged = m_SurfaceValidationTags.ToEntityArray(Allocator.Temp);
            foreach (Entity entity in tagged)
            {
                EntityManager.RemoveComponent<Error>(entity);
                EntityManager.RemoveComponent<Warning>(entity);
                EntityManager.RemoveComponent<Game.Tools.Override>(entity);
                EntityManager.AddComponent<BatchesUpdated>(entity);
            }
        }

        private Entity FindSurfaceFillPreview()
        {
            if (m_SurfaceFillPrefab == Entity.Null || m_SurfaceDefinition == Entity.Null) return Entity.Null;
            using var candidates = m_SurfaceFillPreviews.ToEntityArray(Allocator.Temp);
            Entity match = Entity.Null;
            foreach (Entity candidate in candidates)
            {
                var temp = EntityManager.GetComponentData<Temp>(candidate);
                if (temp.m_Original != Entity.Null || (temp.m_Flags & TempFlags.Create) == 0
                    || EntityManager.GetComponentData<PrefabRef>(candidate).m_Prefab != m_SurfaceFillPrefab) continue;
                var nodes = EntityManager.GetBuffer<Node>(candidate, isReadOnly: true);
                if (nodes.Length != m_SurfaceVertices.Count) continue;
                int i = 0;
                while (i < nodes.Length && nodes[i].m_Position.xz.Equals(m_SurfaceVertices[i])) i++;
                if (i != nodes.Length) continue;
                if (match != Entity.Null) return Entity.Null;
                match = candidate;
            }
            return match;
        }

        private void ConfirmSurfaceApplied()
        {
            Entity surface = m_AppliedSurface;
            m_AppliedSurface = Entity.Null;
            if (EntityManager.Exists(surface) && !EntityManager.HasComponent<Temp>(surface)
                && !EntityManager.HasComponent<Deleted>(surface))
            {
                m_SurfaceFillState = SurfaceFillState.Filled;
                return;
            }

            DiscardValidationResults(surface);
            DiscardSurfacePreview(surface);
            RejectSurfaceFill("The surface was not applied.");
        }

        private void CancelSurfaceFill()
        {
            if (m_SurfaceFillState == SurfaceFillState.Applying) ConfirmSurfaceApplied();
            else if (m_SurfaceFillState == SurfaceFillState.Queued || m_SurfaceFillState == SurfaceFillState.Validating)
                RejectSurfaceFill("Surface placement was canceled.");
        }

        private void ResetSurfaceFill()
        {
            CancelSurfaceFill();
            m_SurfaceVertices.Clear();
            m_SurfaceFillState = SurfaceFillState.Unavailable;
        }

        private void RejectSurfaceFill(string reason, Exception? exception = null)
        {
            Entity preview = FindSurfaceFillPreview();
            // Without a submitted definition, any existing tags belong to someone else.
            if (m_SurfaceDefinition != Entity.Null) DiscardValidationResults(preview);
            DiscardSurfacePreview(preview);
            RemoveSurfaceDefinition();
            m_SurfaceFillState = SurfaceFillState.Failed;
            LogUtils.Warn("[Ruler] " + reason, exception);
        }

        private void DiscardSurfacePreview(Entity preview)
        {
            if (!EntityManager.Exists(preview) || !EntityManager.HasComponent<Temp>(preview)) return;
            EntityManager.AddComponent<Deleted>(preview);
            // A tool switch can run ApplyTool before the deleted preview is cleaned up.
            EntityManager.RemoveComponent<Temp>(preview);
        }

        private void RemoveSurfaceDefinition()
        {
            if (EntityManager.Exists(m_SurfaceDefinition)) EntityManager.DestroyEntity(m_SurfaceDefinition);
            m_SurfaceDefinition = Entity.Null;
            m_SurfaceFillPrefab = Entity.Null;
        }

        private void PrepareSurfaceFill()
        {
            m_SurfaceVertices.Clear();
            // Fill validation is deliberately separate from the published Ruler area calculation.
            if (!TryBuildSurfaceRing() || !TryGetPolygonArea(m_SurfaceVertices, out _)) return;
            // AreaInitializeSystem uses this as snap distance. Native validation uses half.
            if (HasSurfaceEdgeLengths(AreaUtils.GetMinNodeDistance(AreaType.Surface) * 0.5f))
                m_SurfaceFillState = SurfaceFillState.Ready;
        }

        private bool TryBuildSurfaceRing()
        {
            m_SurfaceVertices.Add(m_Points[0].xz);
            for (int i = 0; i < m_Segments.Length; i++)
            {
                MeasuredSegment segment = m_Segments[i];
                float2 end = m_Points[(i + 1) % m_Points.Length].xz;
                if (!segment.HasPlanarBend)
                {
                    if (m_SurfaceVertices.Count > MaxSurfaceVertices) return false;
                    m_SurfaceVertices.Add(end);
                    continue;
                }

                int count = math.max(1, segment.Chain.Length);
                for (int j = 0; j < count; j++)
                {
                    Bezier4x2 curve = (segment.Chain.Length == 0 ? segment.Curve : segment.Chain[j]).xz;
                    float2 start = m_SurfaceVertices[m_SurfaceVertices.Count - 1];
                    float2 startOffset = start - curve.a;
                    float2 endOffset = j == count - 1 ? end - curve.d : float2.zero;
                    if (math.lengthsq(startOffset) > kCurveEndpointTolerance * kCurveEndpointTolerance
                        || math.lengthsq(endOffset) > kCurveEndpointTolerance * kCurveEndpointTolerance) return false;
                    // Use the same measured anchor on both sides of a join.
                    float2 curveEnd = j == count - 1 ? end : curve.d;
                    if (!AppendSurfaceCurve(m_SurfaceVertices, start, curve.b + startOffset,
                        curve.c + endOffset, curveEnd, 0)) return false;
                }
            }

            m_SurfaceVertices.RemoveAt(m_SurfaceVertices.Count - 1);
            return true;
        }

        private static bool AppendSurfaceCurve(List<float2> vertices, float2 a, float2 b, float2 c, float2 d, int depth)
        {
            if (vertices.Count > MaxSurfaceVertices || !math.all(math.isfinite(b))
                || !math.all(math.isfinite(c)) || !math.all(math.isfinite(d))) return false;

            float2 chord = d - a;
            float lengthSq = math.lengthsq(chord);
            float first = math.dot(b - a, chord);
            float second = math.dot(c - a, chord);
            if (lengthSq > 0f && first >= 0f && first <= second && second <= lengthSq
                && math.lengthsq(b - a - chord * (first / lengthSq)) <= CurveTolerance * CurveTolerance
                && math.lengthsq(c - a - chord * (second / lengthSq)) <= CurveTolerance * CurveTolerance)
            {
                vertices.Add(d);
                return true;
            }

            if (depth >= 12) return false;
            float2 ab = (a + b) * 0.5f;
            float2 bc = (b + c) * 0.5f;
            float2 cd = (c + d) * 0.5f;
            float2 abc = (ab + bc) * 0.5f;
            float2 bcd = (bc + cd) * 0.5f;
            float2 middle = (abc + bcd) * 0.5f;
            return AppendSurfaceCurve(vertices, a, ab, abc, middle, depth + 1)
                && AppendSurfaceCurve(vertices, middle, bcd, cd, d, depth + 1);
        }

        private bool HasSurfaceEdgeLengths(float minimum)
        {
            for (int i = 0; i < m_SurfaceVertices.Count; i++)
                if (math.distancesq(m_SurfaceVertices[i], m_SurfaceVertices[(i + 1) % m_SurfaceVertices.Count]) < minimum * minimum)
                    return false;
            return true;
        }

        private static bool TryGetPolygonArea(List<float2> vertices, out float area)
        {
            area = -1f;
            int count = vertices.Count;
            if (count < 3) return false;
            double twiceArea = 0d;
            for (int i = 0; i < count; i++)
            {
                int next = (i + 1) % count;
                float2 before = vertices[(i + count - 1) % count];
                float2 a = vertices[i];
                float2 b = vertices[next];
                if (!math.all(math.isfinite(a)) || math.distancesq(a, b) < 0.0001f
                    || (Cross(before, a, b) == 0d && math.dot(before - a, b - a) > 0f)) return false;

                for (int j = i + 1; j < count; j++)
                {
                    int end = (j + 1) % count;
                    if (j != next && end != i && Intersects(a, b, vertices[j], vertices[end])) return false;
                }

                twiceArea += Cross(vertices[0], a, b);
            }
            area = (float)(Math.Abs(twiceArea) * 0.5d);
            return math.isfinite(area) && area > 0.0001f;
        }
    }
}
