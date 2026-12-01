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
    using CS2Shared.RiverMochi;
    using Game.Rendering;
    using Game.Tools;
    using Unity.Collections;
    using Unity.Mathematics;
    using UnityEngine;

    public partial class RoadAngleTooltipFilterSystem
    {
        private const float kGuideReturnProbeStep = 8f;
        private const float kGuideReturnMinImprovement = 12f;
        private bool m_GuidePartialReturnLogged;
        private bool m_GuideReturnJumpLogged;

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
                if (overlap > bounds.width * bounds.height * 0.15f
                    && GetOverlap(MeasurementRect(anchor, false, scale)) > 0f)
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
                return RecoverLocalGuide(anchor, position, false, scale,
                    ref m_FixedGuideClearUpdates[index], kFixedGuideClearUpdates);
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
            return RecoverLocalGuide(anchor, desired, angle, scale,
                ref m_GuideClearUpdates[index], kGuideReturnClearUpdates);
        }

        // The native anchor can remain crowded even when a much closer
        // position is available. Shorten the existing offset without side flips.
        private bool TryGetGuideReturnTarget(float2 anchor, float2 position, bool angle,
            float scale, out float2 target)
        {
            target = anchor;
            float2 offset = position - anchor;
            float distance = math.length(offset);
            if (distance <= 0.01f || !math.isfinite(distance)) return false;
            if (GetOverlap(MeasurementRect(anchor, angle, scale)) == 0f) return true;

            // Probe from the anchor along the existing ray. Ignore small
            // partial improvements so a moving obstacle cannot cause constant nudges.
            float step = kGuideReturnProbeStep * scale;
            float maxTargetDistance = distance - kGuideReturnMinImprovement * scale;
            for (int i = 1; i <= 12; i++)
            {
                float radius = i * step;
                if (radius > maxTargetDistance) break;
                float2 candidate = ClampToScreen(anchor + offset * (radius / distance), angle, scale);
                if (GetOverlap(MeasurementRect(candidate, angle, scale)) != 0f) continue;
                target = candidate;
                return true;
            }

            return false;
        }

        private float2 RecoverLocalGuide(float2 anchor, float2 position, bool angle, float scale,
            ref byte clearUpdates, int waitUpdates)
        {
            if (!TryGetGuideReturnTarget(anchor, position, angle, scale, out float2 target))
            {
                clearUpdates = 0;
                return position;
            }

            // Both modes choose the same target. Only the return motion differs.
            if (SmoothRecovery && clearUpdates < waitUpdates)
            {
                clearUpdates++;
                return position;
            }

            if (!target.Equals(anchor) && !m_GuidePartialReturnLogged)
            {
                m_GuidePartialReturnLogged = true;
                LogUtils.Info(() => $"{Mod.ModTag} Guide recovery: nearer clear position while anchor crowded ({(angle ? "angle" : "length")}, offset={math.distance(position, anchor) / scale:F1}->{math.distance(target, anchor) / scale:F1} scaled px)");
            }

            if (!SmoothRecovery)
            {
                clearUpdates = 0;
                return target;
            }

            float2 delta = target - position;
            float distance = math.length(delta);
            if (distance <= 0.01f) return target;
            float2 next = ClampToScreen(position + delta / distance * RecoveryStep(distance, scale), angle, scale);
            if (GetOverlap(MeasurementRect(next, angle, scale)) == 0f) return next;

            // A clear destination must not be stranded behind an obstruction.
            // Correct immediately rather than animate through an occupied box.
            clearUpdates = 0;
            if (!m_GuideReturnJumpLogged)
            {
                m_GuideReturnJumpLogged = true;
                LogUtils.Info(() => $"{Mod.ModTag} Guide recovery: clear target, intermediate box blocked; direct correction");
            }
            return target;
        }
    }
}
