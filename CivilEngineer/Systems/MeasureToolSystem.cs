// <copyright file="MeasureToolSystem.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

namespace CivilEngineer.Systems
{
    using Colossal.Mathematics;
    using Game.Common;
    using Game.Input;
    using Game.Prefabs;
    using Game.Rendering;
    using Game.Tools;
    using Unity.Collections;
    using Unity.Entities;
    using Unity.Jobs;
    using Unity.Mathematics;
    using UnityEngine;

    // A bounded, read-only polyline ruler. No creation definitions, commands, or save data.
    public partial class MeasureToolSystem : ToolBaseSystem
    {
        private OverlayRenderSystem m_Overlay = null!;
        internal const int MaxPoints = 36;
        private const float kSnapDistance = 8f;
        private const float kCloseDistance = 3f;
        private const float kLineWidth = 0.22f;
        private const float kMarkerSize = 0.65f;
        private FixedList512Bytes<float3> m_Points;
        private float3 m_Preview;
        private bool m_HasPreview;
        private bool m_Finished;
        private bool m_Closed;
        private bool m_ClosingPreview;
        private float m_Area = -1f;
        private float m_Horizontal;
        private float m_Direct;

        public override string toolID => "CivilEngineer Measure Tool";
        public override PrefabBase GetPrefab() => null!;
        public override bool TrySetPrefab(PrefabBase prefab) => false;
        internal int State => m_Points.Length == 0 ? 0 : m_Finished ? 2 : 1;
        internal int PointCount => m_Points.Length;
        internal int SegmentCount => math.max(0, m_Points.Length - 1) + (m_HasPreview || m_Closed ? 1 : 0);
        internal bool Closed => m_Closed;
        internal bool HasPreview => m_HasPreview;
        internal float Area => m_Area;
        private bool CanClose => !m_Closed && m_Points.Length >= 3;
        internal bool HasDistance => SegmentCount > 0;
        internal float3 LastPoint => m_Closed ? m_Points[0] : m_HasPreview ? m_Preview : m_Points[m_Points.Length - 1];
        internal float Horizontal => m_Horizontal + (m_HasPreview ? math.distance(m_Points[m_Points.Length - 1].xz, m_Preview.xz) : 0f);
        internal float Direct => m_Direct + (m_HasPreview ? math.distance(m_Points[m_Points.Length - 1], m_Preview) : 0f);
        internal float ElevationChange => HasDistance ? LastPoint.y - m_Points[0].y : 0f;

        internal float3 GetPoint(int index) => m_Points[index];

        // For a closed loop, the start/end elevation difference is zero.
        // Report the range of measured vertices, not the intervening terrain.
        internal float ElevationRange
        {
            get
            {
                if (m_Points.Length == 0) return 0f;
                float low = m_Points[0].y;
                float high = low;
                for (int i = 1; i < m_Points.Length; i++)
                {
                    low = math.min(low, m_Points[i].y);
                    high = math.max(high, m_Points[i].y);
                }
                return high - low;
            }
        }

        internal void GetSegment(int index, out float3 a, out float3 b)
        {
            a = m_Points[index];
            b = index + 1 < m_Points.Length ? m_Points[index + 1] : m_Closed ? m_Points[0] : m_Preview;
        }

        protected override void OnCreate()
        {
            base.OnCreate();
            m_Overlay = World.GetOrCreateSystemManaged<OverlayRenderSystem>();
            InitializeAngleGuides();
        }

        protected override void OnStartRunning()
        {
            base.OnStartRunning();
            applyMode = ApplyMode.None;
            Clear();
            applyAction.shouldBeEnabled = true;
            cancelAction.shouldBeEnabled = true;
        }

        protected override void OnStopRunning()
        {
            Clear();
            base.OnStopRunning();
        }

        public override void InitializeRaycast()
        {
            base.InitializeRaycast();
            m_ToolRaycastSystem.typeMask = TypeMask.Terrain;
            if (Mod.Settings?.MeasureSurface == true)
            {
                m_ToolRaycastSystem.typeMask |= TypeMask.Net | TypeMask.StaticObjects;
                m_ToolRaycastSystem.netLayerMask = Game.Net.Layer.All;
            }
        }

        internal void Clear()
        {
            m_Points.Clear();
            m_HasPreview = false;
            m_Finished = false;
            m_Closed = false;
            m_ClosingPreview = false;
            m_Area = -1f;
            m_Horizontal = 0f;
            m_Direct = 0f;
        }

        internal void Finish()
        {
            if (m_Points.Length < 2) return;
            m_Finished = true;
            m_HasPreview = false;
        }

        internal void Undo()
        {
            int count = m_Points.Length;
            if (count == 0) return;
            if (m_Closed)
            {
                float3 closing = m_Points[0] - m_Points[count - 1];
                m_Horizontal = math.max(0f, m_Horizontal - math.length(closing.xz));
                m_Direct = math.max(0f, m_Direct - math.length(closing));
                m_Closed = false;
                m_Area = -1f;
                m_Finished = count >= MaxPoints;
                m_HasPreview = false;
                return;
            }
            if (count > 1)
            {
                float3 delta = m_Points[count - 1] - m_Points[count - 2];
                m_Horizontal = math.max(0f, m_Horizontal - math.length(delta.xz));
                m_Direct = math.max(0f, m_Direct - math.length(delta));
            }
            m_Points.RemoveAt(count - 1);
            m_Finished = false;
            m_HasPreview = false;
        }

        private void CloseArea()
        {
            if (!CanClose) return;
            float3 closing = m_Points[0] - m_Points[m_Points.Length - 1];
            // The closing edge is implicit; it does not consume a point slot.
            m_Horizontal += math.length(closing.xz);
            m_Direct += math.length(closing);
            m_Closed = true;
            m_Area = CalculateArea();
            Finish();
        }

        private float CalculateArea()
        {
            // Reject self-crossing polygons rather than reporting misleading signed area.
            int count = m_Points.Length;
            for (int i = 0; i < count; i++)
            {
                int next = (i + 1) % count;
                float2 a = m_Points[i].xz;
                float2 b = m_Points[next].xz;
                if (math.distancesq(a, b) < 0.0001f) return -1f;
                for (int j = i + 1; j < count; j++)
                {
                    int end = (j + 1) % count;
                    if (j == next || end == i) continue;
                    if (Intersects(a, b, m_Points[j].xz, m_Points[end].xz)) return -1f;
                }
            }

            // Local origin and double accumulation reduce cancellation on large maps.
            float2 origin = m_Points[0].xz;
            double twiceArea = 0d;
            for (int i = 0; i < count; i++)
            {
                float2 a = m_Points[i].xz - origin;
                float2 b = m_Points[(i + 1) % count].xz - origin;
                twiceArea += (double)a.x * b.y - (double)a.y * b.x;
            }
            float area = (float)(System.Math.Abs(twiceArea) * 0.5d);
            return area > 0.0001f ? area : -1f;
        }

        private static double Cross(float2 a, float2 b, float2 c)
            => ((double)b.x - a.x) * ((double)c.y - a.y) - ((double)b.y - a.y) * ((double)c.x - a.x);

        private static bool Intersects(float2 a, float2 b, float2 c, float2 d)
        {
            if (math.any(math.max(a, b) < math.min(c, d)) || math.any(math.max(c, d) < math.min(a, b))) return false;
            double abC = Cross(a, b, c);
            double abD = Cross(a, b, d);
            double cdA = Cross(c, d, a);
            double cdB = Cross(c, d, b);
            return ((abC <= 0d && abD >= 0d) || (abC >= 0d && abD <= 0d))
                && ((cdA <= 0d && cdB >= 0d) || (cdA >= 0d && cdB <= 0d));
        }

        private float3 SnapPoint(Entity entity, float3 point)
        {
            if (Mod.Settings?.MeasureSurface != true || Mod.Settings?.MeasureSnapNodes != true) return point;
            float3 best = point;
            float bestDistance = kSnapDistance * kSnapDistance;
            // The hit entity (or its immediate owners) is the only search scope.
            for (int i = 0; i < 3 && entity != Entity.Null; i++)
            {
                if (EntityManager.HasComponent<Game.Net.Node>(entity))
                {
                    ConsiderNode(entity, point, ref bestDistance, ref best);
                    break;
                }
                if (EntityManager.HasComponent<Game.Net.Edge>(entity))
                {
                    Game.Net.Edge edge = EntityManager.GetComponentData<Game.Net.Edge>(entity);
                    ConsiderNode(edge.m_Start, point, ref bestDistance, ref best);
                    ConsiderNode(edge.m_End, point, ref bestDistance, ref best);
                    break;
                }
                if (!EntityManager.HasComponent<Owner>(entity)) break;
                entity = EntityManager.GetComponentData<Owner>(entity).m_Owner;
            }
            return best;
        }

        private void ConsiderNode(Entity entity, float3 point, ref float bestDistance, ref float3 best)
        {
            if (entity == Entity.Null || !EntityManager.HasComponent<Game.Net.Node>(entity)) return;
            float3 position = EntityManager.GetComponentData<Game.Net.Node>(entity).m_Position;
            if (!math.all(math.isfinite(position))) return;
            float distance = math.distancesq(position, point);
            if (distance > bestDistance) return;
            bestDistance = distance;
            best = position;
        }

        private bool NearStart(float3 point)
        {
            if (!CanClose) return false;
            // Shrink the closure target for small polygons so the last vertex
            // does not overlap the first point's snap range.
            float lastToStartSq = math.distancesq(m_Points[m_Points.Length - 1], m_Points[0]);
            float closeDistanceSq = math.min(kCloseDistance * kCloseDistance, lastToStartSq * 0.25f);
            return lastToStartSq > 0.0001f && math.distancesq(point, m_Points[0]) <= closeDistanceSq;
        }

        private void AddPoint(float3 point)
        {
            if (m_Points.Length >= MaxPoints) return;
            if (m_Points.Length > 0)
            {
                float3 delta = point - m_Points[m_Points.Length - 1];
                if (math.lengthsq(delta) < 0.0001f) return;
                m_Horizontal += math.length(delta.xz);
                m_Direct += math.length(delta);
            }
            m_Points.Add(point);
            if (m_Points.Length >= MaxPoints) Finish();
        }

        internal void Exit()
        {
            Clear();
            if (m_ToolSystem.activeTool == this)
                m_ToolSystem.activeTool = m_DefaultToolSystem;
        }

        protected override JobHandle OnUpdate(JobHandle inputDeps)
        {
            m_AngleTooltips.Clear();
            if (m_ToolSystem.activeTool != this) return inputDeps;
            if (cancelAction.WasPressedThisFrame())
            {
                if (m_Points.Length > 0) Undo();
                else Exit();
                return inputDeps;
            }

            bool worldInput = InputManager.instance.controlOverWorld
                && !InputManager.instance.mouseOverUI
                && !InputManager.instance.hasInputFieldFocus;
            Game.Common.RaycastHit hit = default;
            Entity entity = Entity.Null;
            bool valid = worldInput && (m_ToolRaycastSystem.raycastFlags & (RaycastFlags.ToolDisable | RaycastFlags.UIDisable | RaycastFlags.DebugDisable)) == 0
                && GetRaycastResult(out entity, out hit)
                && math.all(math.isfinite(hit.m_HitPosition));
            // Never commit a stale preview or accept UI clicks.
            m_HasPreview = false;
            m_ClosingPreview = false;
            // At the point limit, only closure is allowed; the closing edge
            // is implicit and does not use another point slot.
            bool atLimit = m_Points.Length >= MaxPoints && !m_Closed;
            if (valid && (!m_Finished || atLimit))
            {
                float3 point = SnapPoint(entity, hit.m_HitPosition);
                bool closing = NearStart(hit.m_HitPosition) || NearStart(point);
                m_ClosingPreview = closing;
                if (closing) point = m_Points[0];
                if (applyAction.WasPressedThisFrame())
                {
                    if (closing) CloseArea();
                    else if (!m_Finished) AddPoint(point);
                }

                if ((!m_Finished || (atLimit && closing && !m_Closed)) && m_Points.Length > 0)
                {
                    m_Preview = point;
                    m_HasPreview = math.distancesq(m_Points[m_Points.Length - 1], point) >= 0.0001f;
                }
            }

            if (m_Points.Length == 0) return inputDeps;
            OverlayRenderSystem.Buffer buffer = m_Overlay.GetBuffer(out JobHandle overlayDeps);
            if (Mod.Settings?.MeasureLiveAngle == true && m_HasPreview && !m_Closed && m_Points.Length >= 2)
            {
                JobHandle.CombineDependencies(inputDeps, overlayDeps).Complete();
                DrawAngleGuides(buffer);
            }
            DrawMeasurementJob job = new()
            {
                Buffer = buffer,
                Points = m_Points,
                Preview = m_Preview,
                HasPreview = m_HasPreview,
                Closed = m_Closed,
                ClosingPreview = m_ClosingPreview,
            };
            JobHandle handle = job.Schedule(JobHandle.CombineDependencies(inputDeps, overlayDeps));
            m_Overlay.AddBufferWriter(handle);
            return handle;
        }

        private struct DrawMeasurementJob : IJob
        {
            public OverlayRenderSystem.Buffer Buffer;
            public FixedList512Bytes<float3> Points;
            public float3 Preview;
            public bool HasPreview;
            public bool Closed;
            public bool ClosingPreview;

            public void Execute()
            {
                Color cyan = new(0.18f, 0.88f, 1f, 1f);
                float3 lift = new(0f, 0.3f, 0f);
                for (int i = 0; i < Points.Length; i++)
                {
                    float3 point = Points[i] + lift;
                    DrawMarker(i == 0 && ClosingPreview ? new Color(1f, 0.83f, 0.25f, 1f) : cyan, point);
                    if (i > 0)
                        Buffer.DrawDashedLine(cyan, new Line3.Segment(Points[i - 1] + lift, point), kLineWidth, 1.5f, 0.75f);
                }
                if (Closed)
                    Buffer.DrawDashedLine(cyan, new Line3.Segment(Points[Points.Length - 1] + lift, Points[0] + lift), kLineWidth, 1.5f, 0.75f);
                if (HasPreview)
                {
                    DrawMarker(new Color(1f, 0.83f, 0.25f, 1f), Preview + lift);
                    Buffer.DrawDashedLine(cyan, new Line3.Segment(Points[Points.Length - 1] + lift, Preview + lift), kLineWidth, 1.5f, 0.75f);
                }
            }

            private void DrawMarker(Color color, float3 point)
            {
                Buffer.DrawCircle(color, point, kMarkerSize);
            }
        }
    }
}
