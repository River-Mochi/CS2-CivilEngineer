// <copyright file="RoadAngleTooltipFilterSystem.Grid.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// Purpose: Separate overlapping native Grid angle labels without changing curves.

namespace EngineerToolkit.Systems
{
    using CS2Shared.RiverMochi;
    using Game.Rendering;
    using Game.Tools;
    using Game.UI.Tooltip;
    using Unity.Collections;
    using Unity.Mathematics;
    using UnityEngine;

    public partial class RoadAngleTooltipFilterSystem
    {
        private bool m_GridLayoutLogged;

        private void ArrangeGridAngles(NetToolSystem netTool, TooltipUISystem tooltipUI,
            NativeList<ControlPoint> points, NativeList<GuideLinesSystem.TooltipInfo> entries)
        {
            uint angleMask = 0;
            for (int i = 0; i < entries.Length; i++)
            {
                if (entries[i].m_Type == GuideLinesSystem.TooltipType.Angle)
                {
                    angleMask |= 1u << i;
                }
            }

            PrepareMeasurementLayout(netTool, points[0].m_Position, points.Length,
                entries.Length, angleMask, false);
            EnsureGuidelinePaths(entries.Length);
            float scale = GetLayoutScale();
            m_OccupiedMeasurements.Clear();

            // Keep the existing Grid distances and mouse measurements in place.
            // Reserve them before considering either end of the first guide leg.
            if (TryGetCursorBounds(tooltipUI, scale, out Rect cursorBounds))
            {
                m_OccupiedMeasurements.Add(cursorBounds);
            }

            for (int i = 0; i < entries.Length; i++)
            {
                if (entries[i].m_Type != GuideLinesSystem.TooltipType.Length) continue;
                TooltipGroup? group = FindMeasurement(tooltipUI, i, false);
                if (group == null || !IsNearViewport(group.position, scale)) continue;
                m_OccupiedMeasurements.Add(MeasurementRect(group.position, false, scale));
            }

            uint seen = 0;
            int moved = 0;
            // Native start references precede the remaining guide angles.
            // Keep a clear native position; displace only crowded angles locally.
            // Do not apply curve PI compression, precision or cursor-pair layout.
            for (int i = 0; i < entries.Length; i++)
            {
                uint bit = 1u << i;
                if ((angleMask & bit) == 0) continue;
                TooltipGroup? group = FindMeasurement(tooltipUI, i, true);
                if (group == null || !IsNearViewport(group.position, scale)) continue;
                float2 original = group.position;
                if (group.children[0] is not FloatTooltip value
                    || value.value != entries[i].m_Value)
                {
                    m_OccupiedMeasurements.Add(MeasurementRect(original, true, scale));
                    continue;
                }

                float2 anchor = ClampToScreen(original, true, scale);
                float2 desired = anchor;
                if ((m_ValidOffsets & bit) != 0)
                {
                    desired = anchor + m_LayoutOffsets[i] * scale;
                    desired = RecoverGuideOffset(i, anchor, desired, true, scale);
                }
                else
                {
                    m_GuideClearUpdates[i] = 0;
                }

                float2 position = FindClearPosition(anchor, desired, true, false, scale, out bool clear);
                if (!clear || !position.Equals(desired)) m_GuideClearUpdates[i] = 0;
                m_LayoutOffsets[i] = (position - anchor) / scale;
                seen |= bit;
                m_OccupiedMeasurements.Add(MeasurementRect(position, true, scale));
                if (!position.Equals(original))
                {
                    group.position = position;
                    moved++;
                }
            }

            m_ValidOffsets = seen;
            if (moved > 0 && !m_GridLayoutLogged)
            {
                m_GridLayoutLogged = true;
                LogUtils.Info(() => $"{Mod.ModTag} Grid angle layout active: adjusted {moved} labels");
            }
        }
    }
}
