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

    // A bounded terrain-only polyline ruler. No creation definitions, commands, or save data.
    public partial class MeasureToolSystem : ToolBaseSystem
    {
        private OverlayRenderSystem m_Overlay = null!;
        private const int kMaxPoints = 128;
        private FixedList4096Bytes<float3> m_Points;
        private float3 m_Preview;
        private bool m_HasPreview;
        private bool m_Finished;
        private float m_Horizontal;
        private float m_Direct;

        public override string toolID => "CivilEngineer Measure Tool";
        public override PrefabBase GetPrefab() => null!;
        public override bool TrySetPrefab(PrefabBase prefab) => false;
        internal int State => m_Points.Length == 0 ? 0 : m_Finished ? 2 : 1;
        internal int PointCount => m_Points.Length;
        internal int SegmentCount => math.max(0, m_Points.Length - 1) + (m_HasPreview ? 1 : 0);
        internal bool HasDistance => SegmentCount > 0;
        internal float3 LastPoint => m_HasPreview ? m_Preview : m_Points[m_Points.Length - 1];
        internal float Horizontal => m_Horizontal + (m_HasPreview ? math.distance(m_Points[m_Points.Length - 1].xz, m_Preview.xz) : 0f);
        internal float Direct => m_Direct + (m_HasPreview ? math.distance(m_Points[m_Points.Length - 1], m_Preview) : 0f);
        internal float ElevationChange => HasDistance ? LastPoint.y - m_Points[0].y : 0f;

        internal void GetSegment(int index, out float3 a, out float3 b)
        {
            a = m_Points[index];
            b = index + 1 < m_Points.Length ? m_Points[index + 1] : m_Preview;
        }

        protected override void OnCreate()
        {
            base.OnCreate();
            m_Overlay = World.GetOrCreateSystemManaged<OverlayRenderSystem>();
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
        }

        internal void Clear()
        {
            m_Points.Clear();
            m_HasPreview = false;
            m_Finished = false;
            m_Horizontal = 0f;
            m_Direct = 0f;
        }

        internal void Finish()
        {
            if (m_Points.Length == 0) return;
            m_Finished = true;
            m_HasPreview = false;
        }

        internal void Undo()
        {
            int count = m_Points.Length;
            if (count == 0) return;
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

        private void AddPoint(float3 point)
        {
            if (m_Points.Length >= kMaxPoints) return;
            if (m_Points.Length > 0)
            {
                float3 delta = point - m_Points[m_Points.Length - 1];
                if (math.lengthsq(delta) < 0.0001f) return;
                m_Horizontal += math.length(delta.xz);
                m_Direct += math.length(delta);
            }
            m_Points.Add(point);
            if (m_Points.Length >= kMaxPoints) Finish();
        }

        internal void Exit()
        {
            Clear();
            if (m_ToolSystem.activeTool == this)
                m_ToolSystem.activeTool = m_DefaultToolSystem;
        }

        protected override JobHandle OnUpdate(JobHandle inputDeps)
        {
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
            bool valid = worldInput && (m_ToolRaycastSystem.raycastFlags & (RaycastFlags.ToolDisable | RaycastFlags.UIDisable | RaycastFlags.DebugDisable)) == 0
                && GetRaycastResult(out Entity _, out hit)
                && math.all(math.isfinite(hit.m_HitPosition));
            // Never commit a stale preview or accept UI clicks.
            m_HasPreview = false;
            if (valid)
            {
                float3 point = hit.m_HitPosition;
                if (applyAction.WasPressedThisFrame() && !m_Finished)
                    AddPoint(point);

                if (!m_Finished && m_Points.Length > 0)
                {
                    m_Preview = point;
                    m_HasPreview = math.distancesq(m_Points[m_Points.Length - 1], point) >= 0.0001f;
                }
            }

            if (m_Points.Length == 0) return inputDeps;
            OverlayRenderSystem.Buffer buffer = m_Overlay.GetBuffer(out JobHandle overlayDeps);
            DrawMeasurementJob job = new()
            {
                Buffer = buffer,
                Points = m_Points,
                Preview = m_Preview,
                HasPreview = m_HasPreview,
            };
            JobHandle handle = job.Schedule(JobHandle.CombineDependencies(inputDeps, overlayDeps));
            m_Overlay.AddBufferWriter(handle);
            return handle;
        }

        private struct DrawMeasurementJob : IJob
        {
            public OverlayRenderSystem.Buffer Buffer;
            public FixedList4096Bytes<float3> Points;
            public float3 Preview;
            public bool HasPreview;

            public void Execute()
            {
                Color cyan = new(0.18f, 0.88f, 1f, 1f);
                float3 lift = new(0f, 0.3f, 0f);
                for (int i = 0; i < Points.Length; i++)
                {
                    float3 point = Points[i] + lift;
                    Buffer.DrawCircle(cyan, point, 3f);
                    if (i > 0)
                        Buffer.DrawLine(cyan, new Line3.Segment(Points[i - 1] + lift, point), 0.8f, true);
                }
                if (HasPreview)
                {
                    Buffer.DrawCircle(new Color(1f, 0.83f, 0.25f, 1f), Preview + lift, 3f);
                    Buffer.DrawLine(cyan, new Line3.Segment(Points[Points.Length - 1] + lift, Preview + lift), 0.8f, true);
                }
            }
        }
    }
}
