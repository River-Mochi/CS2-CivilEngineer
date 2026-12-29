// <copyright file="MeasureToolSystem.SurfaceBrush.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

namespace CivilEngineer.Systems
{
    using System.Collections.Generic;
    using Colossal.Mathematics;
    using Game.Common;
    using Game.Input;
    using Game.Rendering;
    using Game.Simulation;
    using Game.Tools;
    using Unity.Entities;
    using Unity.Jobs;
    using Unity.Mathematics;
    using UnityEngine;

    public partial class MeasureToolSystem
    {
        // First brush implementation: a bounded, terrain-only swept circle.
        // A single connected outline is submitted through the existing vanilla
        // area validation path. No holes, road filters or overlap policy yet.
        private const float kBrushCell = 2f;
        private const int kBrushMaxCells = 8192;
        private const int kBrushMaxSamples = 256;
        private readonly HashSet<int2> m_BrushCells = new();
        private readonly Dictionary<int2, int2> m_BrushEdges = new();
        private readonly List<int2> m_BrushRing = new();
        private readonly List<float3> m_BrushSamples = new();
        private readonly List<float3> m_BrushOutline = new();
        private bool m_BrushMode;
        private bool m_BrushDrawing;
        private bool m_BrushReady;
        private bool m_BrushInvalid;
        private int m_BrushDiameter = 24;
        private float3 m_BrushLast;

        internal bool BrushMode => m_BrushMode;
        internal string BrushStatus => m_BrushDrawing ? "drawing" : m_BrushInvalid ? "invalid"
            : m_BrushReady ? "ready" : string.Empty;

        internal void StartBrush(int diameter)
        {
            if (!m_BrushMode)
            {
                ResetSurfaceFill();
                m_BrushMode = true;
                m_HasPreview = false;
                m_ClosingPreview = false;
                ResetNodeSearch();
            }
            SetBrushSize(diameter);
        }

        internal void SetBrushSize(int diameter)
        {
            if (!m_BrushDrawing) m_BrushDiameter = math.clamp(diameter, 16, 64);
        }

        internal void ClearBrush()
        {
            if (!m_BrushMode) return;
            ResetSurfaceFill();
            m_BrushCells.Clear();
            m_BrushEdges.Clear();
            m_BrushRing.Clear();
            m_BrushSamples.Clear();
            m_BrushOutline.Clear();
            m_BrushDrawing = m_BrushReady = m_BrushInvalid = false;
        }

        internal void StopBrush()
        {
            if (!m_BrushMode) return;
            ClearBrush();
            m_BrushMode = false;
            // Restore the separately retained Ruler measurement.
            if (m_Closed) PrepareSurfaceFill();
        }

        private JobHandle UpdateBrush(JobHandle inputDeps)
        {
            if (cancelAction.WasPressedThisFrame())
            {
                if (m_BrushCells.Count != 0 || m_BrushInvalid) ClearBrush();
                else Exit();
                return inputDeps;
            }

            UpdateSurfaceFill();
            bool busy = SurfaceFillFeedback == "pending";
            bool valid = InputManager.instance.controlOverWorld && !InputManager.instance.mouseOverUI
                && !InputManager.instance.hasInputFieldFocus
                && (m_ToolRaycastSystem.raycastFlags & (RaycastFlags.ToolDisable | RaycastFlags.UIDisable | RaycastFlags.DebugDisable)) == 0;
            Game.Common.RaycastHit hit = default;
            valid = valid && GetRaycastResult(out Entity _, out hit) && math.all(math.isfinite(hit.m_HitPosition));
            if (!busy && valid && applyAction.WasPressedThisFrame())
            {
                ClearBrush();
                m_BrushDrawing = true;
                m_BrushLast = hit.m_HitPosition;
                StampBrush(m_BrushLast);
            }

            if (m_BrushDrawing)
            {
                // Do not bridge across UI, invalid terrain or sudden camera jumps.
                if (!valid || !applyAction.enabled)
                {
                    m_BrushInvalid = true;
                    FinishBrush();
                }
                else if (!m_BrushInvalid)
                {
                    float distance = math.distance(m_BrushLast.xz, hit.m_HitPosition.xz);
                    if (distance > 64f) m_BrushInvalid = true;
                    else if (distance >= kBrushCell)
                    {
                        int steps = (int)math.ceil(distance / kBrushCell);
                        for (int i = 1; i <= steps && !m_BrushInvalid; i++)
                            StampBrush(math.lerp(m_BrushLast, hit.m_HitPosition, (float)i / steps));
                        m_BrushLast = hit.m_HitPosition;
                    }
                }
                if (applyAction.WasReleasedThisFrame() || m_BrushInvalid) FinishBrush();
            }

            if (!valid && m_BrushSamples.Count == 0) return inputDeps;
            OverlayRenderSystem.Buffer buffer = m_Overlay.GetBuffer(out JobHandle overlayDeps);
            JobHandle.CombineDependencies(inputDeps, overlayDeps).Complete();
            Color line = new Color(0.35f, 0.86f, 0.97f, 0.9f);
            if (m_BrushDrawing)
            {
                // Draw only a bounded series of world-space stroke markers.
                foreach (float3 point in m_BrushSamples)
                    buffer.DrawCircle(Color.clear, new Color(0.35f, 0.86f, 0.97f, 0.12f), 0f,
                        OverlayRenderSystem.StyleFlags.Projected, new float2(0f, 1f), point, m_BrushDiameter);
            }
            else if (m_BrushReady && SurfaceFillFeedback != "filled")
            {
                for (int i = 0; i < m_BrushOutline.Count; i++)
                    buffer.DrawLine(line, line, 0f, OverlayRenderSystem.StyleFlags.Projected,
                        new Line3.Segment(m_BrushOutline[i], m_BrushOutline[(i + 1) % m_BrushOutline.Count]), 0.3f, new float2(1f));
            }
            if (valid && !busy)
                buffer.DrawCircle(line, new Color(0.35f, 0.86f, 0.97f, 0.08f), 0.25f,
                    OverlayRenderSystem.StyleFlags.Projected, new float2(0f, 1f), hit.m_HitPosition, m_BrushDiameter);
            m_Overlay.AddBufferWriter(default);
            return inputDeps;
        }

        private void StampBrush(float3 center)
        {
            if (m_BrushSamples.Count >= kBrushMaxSamples)
            {
                m_BrushInvalid = true;
                return;
            }

            m_BrushSamples.Add(center);
            float radius = m_BrushDiameter * 0.5f;
            int2 min = (int2)math.floor((center.xz - radius) / kBrushCell);
            int2 max = (int2)math.floor((center.xz + radius) / kBrushCell);
            for (int y = min.y; y <= max.y; y++)
            for (int x = min.x; x <= max.x; x++)
            {
                int2 cell = new int2(x, y);
                if (math.distancesq(((float2)cell + 0.5f) * kBrushCell, center.xz) > radius * radius) continue;
                m_BrushCells.Add(cell);
                if (m_BrushCells.Count > kBrushMaxCells)
                {
                    m_BrushInvalid = true;
                    return;
                }
            }
        }

        private bool AddBrushEdge(int2 a, int2 b)
        {
            // Reject diagonal-only contacts (ambiguous outline).
            if (m_BrushEdges.ContainsKey(a)) return false;
            m_BrushEdges.Add(a, b);
            return true;
        }

        private void FinishBrush()
        {
            m_BrushDrawing = false;
            if (m_BrushInvalid || !BuildBrushRing())
            {
                m_BrushInvalid = true;
                m_SurfaceVertices.Clear();
                return;
            }

            m_BrushReady = true;
            m_SurfaceFillState = SurfaceFillState.Ready;
        }

        private bool BuildBrushRing()
        {
            m_BrushEdges.Clear();
            m_BrushRing.Clear();
            m_SurfaceVertices.Clear();
            m_BrushOutline.Clear();
            int2 east = new int2(1, 0);
            int2 north = new int2(0, 1);
            foreach (int2 cell in m_BrushCells)
            {
                if (!m_BrushCells.Contains(cell - north) && !AddBrushEdge(cell, cell + east)) return false;
                if (!m_BrushCells.Contains(cell + east) && !AddBrushEdge(cell + east, cell + east + north)) return false;
                if (!m_BrushCells.Contains(cell + north) && !AddBrushEdge(cell + east + north, cell + north)) return false;
                if (!m_BrushCells.Contains(cell - east) && !AddBrushEdge(cell + north, cell)) return false;
            }
            if (m_BrushEdges.Count == 0) return false;
            int2 start = default;
            foreach (int2 vertex in m_BrushEdges.Keys) { start = vertex; break; }
            int2 current = start;
            do
            {
                m_BrushRing.Add(current);
                if (!m_BrushEdges.TryGetValue(current, out current) || m_BrushRing.Count > m_BrushEdges.Count) return false;
            }
            while (!current.Equals(start));
            // Vanilla cannot represent holes with this creation definition.
            if (m_BrushRing.Count != m_BrushEdges.Count) return false;

            TerrainSystem terrain = World.GetOrCreateSystemManaged<TerrainSystem>();
            TerrainHeightData heights = terrain.GetHeightData();
            if (!heights.isCreated || heights.heights.Length < heights.resolution.x * heights.resolution.z) return false;
            for (int i = 0; i < m_BrushRing.Count; i++)
            {
                int2 before = m_BrushRing[(i + m_BrushRing.Count - 1) % m_BrushRing.Count];
                int2 vertex = m_BrushRing[i];
                int2 after = m_BrushRing[(i + 1) % m_BrushRing.Count];
                if ((vertex - before).Equals(after - vertex)) continue;
                if (m_SurfaceVertices.Count + 2 > MaxSurfaceVertices) return false;
                float2 point = (float2)vertex * kBrushCell;
                // Bevel grid corners: smoother than a raw staircase, while retaining
                // a minimum 0.8m straight edge between consecutive bevels.
                AddBrushVertex(point + (float2)(before - vertex) * 0.6f, ref heights);
                AddBrushVertex(point + (float2)(after - vertex) * 0.6f, ref heights);
            }
            return TryGetPolygonArea(m_SurfaceVertices, out _)
                && HasSurfaceEdgeLengths(Game.Areas.AreaUtils.GetMinNodeDistance(Game.Areas.AreaType.Surface) * 0.5f);
        }

        private void AddBrushVertex(float2 point, ref TerrainHeightData heights)
        {
            m_SurfaceVertices.Add(point);
            float3 position = new float3(point.x, 0f, point.y);
            position.y = TerrainUtils.SampleHeight(ref heights, position);
            m_BrushOutline.Add(position);
        }
    }
}
