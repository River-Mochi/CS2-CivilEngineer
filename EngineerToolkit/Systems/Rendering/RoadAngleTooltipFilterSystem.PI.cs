// <copyright file="RoadAngleTooltipFilterSystem.PI.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// Purpose: Place verified angle labels and separate crowded PI pairs.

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
        // Same native radial placement as the tested 1.1x implementation.
        private float2 GetProtectedPiPosition(float2 original, GuideLinesSystem.TooltipInfo entry,
            NativeList<ControlPoint> points, int jointIndex, bool completePiSuffix, Camera? camera,
            out float2 radialDirection, out float radialDistance)
        {
            radialDirection = default;
            radialDistance = 0f;
            if (!completePiSuffix || camera == null || jointIndex <= 0 || jointIndex >= points.Length - 1) return original;
            float3 joint = points[jointIndex].m_Position;
            float3 target = math.lerp(joint, entry.m_Position, kPiRadiusScale);
            Vector3 projected = camera.WorldToScreenPoint(target);
            float2 candidate = new(projected.x, Screen.height - projected.y);
            if (!(projected.z > 0f) || !math.all(math.isfinite(candidate))) return original;

            Vector3 projectedJoint = camera.WorldToScreenPoint(joint);
            float2 ray = candidate - new float2(projectedJoint.x, Screen.height - projectedJoint.y);
            float rayLength = math.length(ray);
            if (projectedJoint.z > 0f && math.isfinite(rayLength) && rayLength > 0.01f)
            {
                radialDirection = ray / rayLength;
                radialDistance = rayLength;
            }

            if (!m_NativePiLogged)
            {
                m_NativePiLogged = true;
                LogUtils.Info(() => $"{Mod.ModTag} Road Clutter Phase 2: native PI radial scale 1.1/1.5 active");
            }
            return candidate;
        }

        // Two verified ordinary complex-curve PIs only. Keep PI1 anchored.
        // Prefer the existing outward ray. If it cannot clear PI1, try a
        // shorter inward correction on the SAME ray, never across the joint.
        // Accept useful partial separation instead of requiring 75% relief.
        private float2 AdjustSecondPi(float2 anchor, float2 radial, float radialDistance, Rect first, float scale)
        {
            Rect bounds = MeasurementRect(anchor, true, scale);
            float overlap = OverlapArea(bounds, first);
            float previous = m_SecondPiOffset * scale;
            if (previous == 0f && overlap <= bounds.width * bounds.height * 0.05f)
                return anchor;

            float maxOutward = kSecondPiMaxOffset * scale;
            // Preserve a meaningful gap from the control point and the
            // original arc association. Inward travel is strictly secondary.
            float maxInward = math.max(0f, math.min(24f * scale,
                math.min(radialDistance * 0.30f, radialDistance - 24f * scale)));
            float target = 0f;
            float targetOverlap = overlap;

            float PiOverlap(float offset) => OverlapArea(MeasurementRect(anchor + radial * offset, true, scale), first);
            bool OnScreen(float offset)
            {
                float2 p = anchor + radial * offset;
                return p.Equals(ClampToScreen(p, true, scale));
            }
            void Consider(float offset)
            {
                if (!OnScreen(offset)) return;
                float area = PiOverlap(offset);
                if (area < targetOverlap || (area == targetOverlap && math.abs(offset) < math.abs(target)))
                {
                    target = offset;
                    targetOverlap = area;
                }
            }
            float ExitDistance(float2 direction)
            {
                float halfWidth = bounds.width * 0.5f;
                float halfHeight = bounds.height * 0.5f;
                float exitX = math.abs(direction.x) > 0.0001f
                    ? (direction.x > 0f ? first.xMax + halfWidth + scale - anchor.x
                        : first.xMin - halfWidth - scale - anchor.x) / direction.x
                    : float.PositiveInfinity;
                float exitY = math.abs(direction.y) > 0.0001f
                    ? (direction.y > 0f ? first.yMax + halfHeight + scale - anchor.y
                        : first.yMin - halfHeight - scale - anchor.y) / direction.y
                    : float.PositiveInfinity;
                return math.max(0f, math.min(exitX, exitY));
            }

            if (overlap > 0f)
            {
                // Exact exit first; a small bounded ray search handles a
                // viewport edge or a correction that can only clear part.
                Consider(math.min(ExitDistance(radial), maxOutward));
                for (float offset = 8f * scale; offset <= maxOutward && targetOverlap > 0f; offset += 8f * scale)
                    Consider(offset);

                if (targetOverlap > 0f && maxInward > 0f)
                {
                    Consider(-math.min(ExitDistance(-radial), maxInward));
                    Consider(-maxInward);
                    for (float offset = 8f * scale; offset < maxInward && targetOverlap > 0f; offset += 8f * scale)
                        Consider(-offset);
                }

                // Keep a previously clear displacement rather than flipping
                // to the other end of the ray while the anchor is crowded.
                if (previous >= -maxInward && previous <= maxOutward && OnScreen(previous)
                    && PiOverlap(previous) == 0f
                    && (math.sign(previous) != math.sign(target) || targetOverlap > 0f))
                {
                    target = previous;
                    targetOverlap = 0f;
                }

                if (targetOverlap < overlap && !m_PiCorrectionLogged)
                {
                    m_PiCorrectionLogged = true;
                    LogUtils.Info(() => $"{Mod.ModTag} PI overlap: bounded same-ray correction active");
                }
                if (targetOverlap > 0f && !m_PiLimitedLogged)
                {
                    m_PiLimitedLogged = true;
                    LogUtils.Info(() => $"{Mod.ModTag} PI overlap: residual overlap after bounded ray search");
                }
            }

            float offsetToApply = target;
            // Only recovery toward a clear/less displaced target glides;
            // a new overlap may require an immediate correction.
            if (SmoothRecovery && previous != 0f && (target == 0f || math.sign(previous) == math.sign(target))
                && math.abs(previous) > math.abs(target) && previous >= -maxInward && previous <= maxOutward)
            {
                float delta = target - previous;
                float next = previous + math.sign(delta) * RecoveryStep(math.abs(delta), scale);
                if (OnScreen(next) && PiOverlap(next) <= targetOverlap)
                    offsetToApply = next;
                else if (OnScreen(previous) && PiOverlap(previous) <= targetOverlap)
                    offsetToApply = previous;
            }

            m_SecondPiOffset = offsetToApply / scale;
            return anchor + radial * offsetToApply;
        }
    }
}
