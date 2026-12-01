// <copyright file="RoadAngleTooltipFilterSystem.Guides.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// Purpose: Place fixed and moving guide distances.

namespace RoadRailEngineer.Systems
{
    using Game.Rendering;
    using Game.Tools;
    using Unity.Collections;
    using Unity.Mathematics;
    using UnityEngine;

    public partial class RoadAngleTooltipFilterSystem
    {
        private float2 AdjustFixedGuide(int index, float2 anchor, float2 position,
            bool stable, float scale)
        {
            if (!stable)
            {
                m_FixedGuideClearUpdates[index] = 0;
                m_FixedGuideBlockedUpdates[index] = 0;
                return position;
            }

            // Include the PI rectangles only during this fixed-leg refinement.
            // The ordinary placement pass still reserves fixed legs first.
            int occupiedCount = m_OccupiedMeasurements.Count;
            m_OccupiedMeasurements.AddRange(m_ProtectedPiBounds);
            try
            {
                Rect bounds = MeasurementRect(position, false, scale);
                float overlap = GetOverlap(bounds);
                if (overlap > bounds.width * bounds.height * 0.15f)
                {
                    m_FixedGuideClearUpdates[index] = 0;
                    if (m_FixedGuideBlockedUpdates[index] < kFixedGuideBlockedUpdates)
                    {
                        m_FixedGuideBlockedUpdates[index]++;
                        return position;
                    }

                    // Try once per sustained obstruction, not every frame.
                    // Accept only a useful local improvement; never push a PI.
                    m_FixedGuideBlockedUpdates[index] = 0;
                    float2 candidate = FindClearPosition(position, position, false, true, scale, out _, kFixedGuideCorrectionLimit, anchor);
                    float limit = kFixedGuideCorrectionLimit * scale;
                    float anchorLimit = kFixedGuideMaxOffset * scale;
                    if (math.distancesq(candidate, position) <= limit * limit
                        && math.distancesq(candidate, anchor) <= anchorLimit * anchorLimit
                        && GetOverlap(MeasurementRect(candidate, false, scale)) <= overlap * 0.25f)
                    {
                        return candidate;
                    }
                    return position;
                }

                m_FixedGuideBlockedUpdates[index] = 0;
                float2 delta = anchor - position;
                float distance = math.length(delta);
                if (overlap > 0f || distance <= 0.01f || !math.isfinite(distance)
                    || GetOverlap(MeasurementRect(anchor, false, scale)) > 0f)
                {
                    m_FixedGuideClearUpdates[index] = 0;
                    return position;
                }

                if (!SmoothRecovery)
                {
                    m_FixedGuideClearUpdates[index] = 0;
                    return anchor;
                }

                if (m_FixedGuideClearUpdates[index] < kFixedGuideClearUpdates)
                {
                    m_FixedGuideClearUpdates[index]++;
                    return position;
                }

                float2 next = ClampToScreen(position + delta / distance
                    * math.min(distance, RecoveryStep(distance, scale)), false, scale);
                if (GetOverlap(MeasurementRect(next, false, scale)) == 0f) return next;
                m_FixedGuideClearUpdates[index] = 0;
                return position;
            }
            finally
            {
                m_OccupiedMeasurements.RemoveRange(occupiedCount,
                    m_OccupiedMeasurements.Count - occupiedCount);
            }
        }

        // Verify native guide-length entries against the actual consecutive
        // control-point midpoints before assigning earlier legs priority.
        // Ordinary Simple/Complex previews have one moving final leg.
        // Keep the previous first-guide priority in other configurations.
        private static uint GetFixedGuideMask(NativeList<ControlPoint> points,
            NativeList<GuideLinesSystem.TooltipInfo> entries, NetToolSystem.Mode mode, int firstLength)
        {
            if (firstLength < 0) return 0;
            uint fallback = 1u << firstLength;
            bool ordinary = (mode == NetToolSystem.Mode.SimpleCurve && points.Length == 3)
                || (mode == NetToolSystem.Mode.ComplexCurve && (points.Length == 3 || points.Length == 4));
            int legCount = points.Length - 1;
            if (!ordinary || firstLength + legCount > entries.Length) return fallback;

            for (int leg = 0; leg < legCount; leg++)
            {
                GuideLinesSystem.TooltipInfo entry = entries[firstLength + leg];
                float3 start = points[leg].m_Position;
                float3 end = points[leg + 1].m_Position;
                float length = math.distance(start.xz, end.xz);
                if (entry.m_Type != GuideLinesSystem.TooltipType.Length
                    || !math.isfinite(length) || !(entry.m_Value > 0f)
                    || Mathf.RoundToInt(length * 2f) * 0.5f != entry.m_Value
                    || !(math.distancesq(entry.m_Position, (start + end) * 0.5f) <= 0.0025f))
                {
                    return fallback;
                }
            }

            // Exclude the final leg (the live mouse-controlled endpoint).
            uint mask = 0;
            for (int leg = 0; leg < legCount - 1; leg++)
            {
                mask |= 1u << (firstLength + leg);
            }
            return mask;
        }

        private float2 RecoverGuideOffset(int index, float2 anchor, float2 desired, bool angle, float scale)
        {
            float2 delta = anchor - desired;
            float distance = math.length(delta);
            if (distance <= 0.01f || !math.isfinite(distance)
                || GetOverlap(MeasurementRect(anchor, angle, scale)) > 0f
                || GetOverlap(MeasurementRect(desired, angle, scale)) > 0f)
            {
                m_GuideClearUpdates[index] = 0;
                return desired;
            }

            if (!SmoothRecovery)
            {
                m_GuideClearUpdates[index] = 0;
                return anchor;
            }

            if (m_GuideClearUpdates[index] < kGuideReturnClearUpdates)
            {
                m_GuideClearUpdates[index]++;
                return desired;
            }

            float2 candidate = ClampToScreen(desired + delta / distance
                * math.min(distance, RecoveryStep(distance, scale)), angle, scale);
            if (GetOverlap(MeasurementRect(candidate, angle, scale)) == 0f)
            {
                return candidate;
            }

            m_GuideClearUpdates[index] = 0;
            return desired;
        }
    }
}
