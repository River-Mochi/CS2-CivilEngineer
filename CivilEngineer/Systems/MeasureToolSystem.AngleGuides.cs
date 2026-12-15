// <copyright file="MeasureToolSystem.AngleGuides.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

namespace CivilEngineer.Systems
{
    using System;
    using System.Reflection;
    using Colossal.Mathematics;
    using Game.Areas;
    using Game.Prefabs;
    using Game.Rendering;
    using Unity.Collections;
    using Unity.Entities;
    using Unity.Mathematics;
    using UnityEngine;

    public partial class MeasureToolSystem
    {
        private delegate void DrawNativeAngle(OverlayRenderSystem.Buffer buffer,
            NativeList<GuideLinesSystem.TooltipInfo> tooltips, GuideLineSettingsData settings,
            Line3.Segment first, Line3.Segment second, float2 firstDirection, float2 secondDirection,
            float size, float width, int angle, bool rightSide);

        private DrawNativeAngle? m_DrawNativeAngle;
        private NativeList<GuideLinesSystem.TooltipInfo> m_AngleTooltips;
        private EntityQuery m_GuideSettings;
        private bool m_AngleRightSide;

        private void InitializeAngleGuides()
        {
            m_AngleTooltips = new NativeList<GuideLinesSystem.TooltipInfo>(1, Allocator.Persistent);
            m_GuideSettings = GetEntityQuery(ComponentType.ReadOnly<GuideLineSettingsData>());
            // Cache the game's private drawing entry point once. This executes the
            // same arc, square and tooltip placement code as the vanilla area tool.
            try
            {
                MethodInfo? method = typeof(GuideLinesSystem).GetMethod("DrawAngleIndicator",
                    BindingFlags.NonPublic | BindingFlags.Static);
                if (method == null) throw new MissingMethodException("GuideLinesSystem.DrawAngleIndicator");
                m_DrawNativeAngle = (DrawNativeAngle)Delegate.CreateDelegate(typeof(DrawNativeAngle), method);
            }
            catch (Exception exception)
            {
                Mod.s_Log.Warn("Ruler native angle guides unavailable. " + exception.Message);
            }
        }

        protected override void OnDestroy()
        {
            if (m_AngleTooltips.IsCreated) m_AngleTooltips.Dispose();
            base.OnDestroy();
        }

        internal bool TryGetAngleTooltip(out GuideLinesSystem.TooltipInfo tooltip)
        {
            tooltip = default;
            if (m_ToolSystem.activeTool != this || Mod.Settings?.MeasureLiveAngle != true
                || !m_HasPreview || m_Closed || m_AngleTooltips.Length == 0) return false;
            tooltip = m_AngleTooltips[0];
            return true;
        }

        private void DrawAngleGuides(OverlayRenderSystem.Buffer buffer)
        {
            if (m_DrawNativeAngle == null || m_GuideSettings.IsEmptyIgnoreFilter) return;
            float3 pivot = m_Points[m_Points.Length - 1];
            MeasuredSegment previous = m_Segments[m_Segments.Length - 1];
            float2 back = -previous.EndDirection;
            float2 forward = m_PreviewSegment.StartDirection;
            float backLength = math.length(back);
            float length = math.length(forward);
            if (backLength < 0.01f || length < 0.01f) return;
            back /= backLength;
            forward /= length;
            int angle = Mathf.RoundToInt(math.degrees(math.acos(math.clamp(math.dot(back, forward), -1f, 1f))));
            if (angle == 0) return;
            if (angle < 180) m_AngleRightSide = math.dot(MathUtils.Right(forward), back) > 0f;

            // AreaToolGuideLinesJob.DrawAngles uses these Surface dimensions.
            float snapDistance = AreaUtils.GetMinNodeDistance(AreaType.Surface);
            float width = snapDistance * 0.125f;
            float reach = math.min(m_PreviewSegment.Horizontal, snapDistance * 4f);
            GuideLineSettingsData settings = m_GuideSettings.GetSingleton<GuideLineSettingsData>();
            float3 backEnd = pivot;
            float3 forwardEnd = pivot;
            backEnd.xz += back * reach;
            forwardEnd.xz += forward * reach;
            Line3.Segment reference = new(backEnd, pivot);
            buffer.DrawLine(settings.m_HighPriorityColor, reference, width);
            buffer.DrawLine(settings.m_HighPriorityColor, new Line3.Segment(forwardEnd, pivot), width);

            // Read the existing optional HC bridge. Vanilla colors remain the fallback.
            float[]? arc = Handoff.GetArcColor();
            if (arc != null && arc.Length >= 3)
                settings.m_HighPriorityColor = new Color(arc[0], arc[1], arc[2], settings.m_HighPriorityColor.a);
            m_DrawNativeAngle(buffer, m_AngleTooltips, settings, reference,
                new Line3.Segment(pivot, forwardEnd), -back, -forward,
                reach * 0.5f, width, angle, m_AngleRightSide);
        }
    }
}
