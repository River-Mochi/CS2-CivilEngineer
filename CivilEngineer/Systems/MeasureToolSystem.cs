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
    using Unity.Entities;
    using Unity.Jobs;
    using Unity.Mathematics;
    using UnityEngine;

    // A terrain-only ruler. No creation definitions, commands, or save data.
    public partial class MeasureToolSystem : ToolBaseSystem
    {
        private OverlayRenderSystem m_Overlay = null!;
        private float3 m_PointA;
        private float3 m_PointB;
        private int m_State;
        private bool m_HasPreview;

        public override string toolID => "CivilEngineer Measure Tool";
        public override PrefabBase GetPrefab() => null!;
        public override bool TrySetPrefab(PrefabBase prefab) => false;
        internal int State => m_State;
        internal bool HasDistance => m_State == 2 || (m_State == 1 && m_HasPreview);
        internal float3 Delta => m_PointB - m_PointA;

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
            m_State = 0;
            m_HasPreview = false;
            m_PointA = default;
            m_PointB = default;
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
                Exit();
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
                if (applyAction.WasPressedThisFrame())
                {
                    if (m_State == 1)
                    {
                        m_PointB = point;
                        m_State = 2;
                    }
                    else
                    {
                        m_PointA = point;
                        m_State = 1;
                    }
                }

                if (m_State == 1)
                {
                    m_PointB = point;
                    m_HasPreview = true;
                }
            }

            if (m_State == 0) return inputDeps;
            OverlayRenderSystem.Buffer buffer = m_Overlay.GetBuffer(out JobHandle overlayDeps);
            DrawMeasurementJob job = new()
            {
                Buffer = buffer,
                PointA = m_PointA + new float3(0f, 0.3f, 0f),
                PointB = m_PointB + new float3(0f, 0.3f, 0f),
                HasB = HasDistance,
            };
            JobHandle handle = job.Schedule(JobHandle.CombineDependencies(inputDeps, overlayDeps));
            m_Overlay.AddBufferWriter(handle);
            return handle;
        }

        private struct DrawMeasurementJob : IJob
        {
            public OverlayRenderSystem.Buffer Buffer;
            public float3 PointA;
            public float3 PointB;
            public bool HasB;

            public void Execute()
            {
                Color cyan = new(0.18f, 0.88f, 1f, 1f);
                Buffer.DrawCircle(cyan, PointA, 3f);
                if (!HasB) return;
                Buffer.DrawCircle(new Color(1f, 0.83f, 0.25f, 1f), PointB, 3f);
                if (math.distancesq(PointA.xz, PointB.xz) > 0.0001f)
                    Buffer.DrawLine(cyan, new Line3.Segment(PointA, PointB), 0.8f, true);
            }
        }
    }
}
