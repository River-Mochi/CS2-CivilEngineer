// <copyright file="RoadEngineerGuideMeasurements.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

namespace CivilEngineer.Systems
{
    using Colossal.Mathematics;
    using Game.Net;
    using Game.Rendering;
    using Game.Tools;
    using Unity.Collections;
    using Unity.Mathematics;
    using UnityEngine;

    // Recover unrounded measurements only when native identity is verified.
    // No widget mutation, no additional tooltip groups, no tool geometry changes.
    // Source: Game 1.7.0 GuideLinesSystem.DrawControlPoints / DrawAngleIndicator.
    internal static class RoadEngineerGuideMeasurements
    {
        private const float kAnchorTolerance = 0.05f;

        // Ordinary Simple / Complex / Continuous guide lengths. The special
        // generated Continuous branch has no native guide-length entries.
        internal static bool TryReadDistance(NativeList<ControlPoint> points,
            GuideLinesSystem.TooltipInfo entry, out float precise)
        {
            precise = default;
            if (entry.m_Type != GuideLinesSystem.TooltipType.Length
                || points.Length < 3 || points.Length > 4 || !(entry.m_Value > 0f))
            {
                return false;
            }

            int matches = 0;
            for (int i = 1; i < points.Length; i++)
            {
                float3 start = points[i - 1].m_Position;
                float3 end = points[i].m_Position;
                float length = math.distance(start.xz, end.xz);
                if (!math.isfinite(length)
                    || Mathf.RoundToInt(length * 2f) * 0.5f != entry.m_Value
                    || !MatchesAnchor(entry.m_Position, (start + end) * 0.5f))
                {
                    continue;
                }

                precise = length;
                matches++;
            }

            if (matches == 1) return true;
            precise = default;
            return false;
        }

        // Only ordinary PI entries after the native guide-length block.
        // Never identify a start-reference angle or generated Continuous PI by
        // its rounded value alone. Those cases need their own verified matching.
        internal static bool TryReadOrdinaryPi(NativeList<ControlPoint> points,
            NativeList<GuideLinesSystem.TooltipInfo> entries, int index,
            NetToolSystem.Mode mode, float snapDistance, out float precise)
        {
            precise = default;
            if (index < 0 || index >= entries.Length || points.Length < 3
                || points.Length > 4 || !math.isfinite(snapDistance) || snapDistance <= 0f
                || (mode != NetToolSystem.Mode.SimpleCurve
                    && mode != NetToolSystem.Mode.ComplexCurve
                    && mode != NetToolSystem.Mode.Continuous))
            {
                return false;
            }
            if (mode == NetToolSystem.Mode.Continuous
                && math.dot(points[points.Length - 1].m_Direction,
                    points[points.Length - 2].m_Direction) <= -0.01f)
            {
                return false;
            }

            GuideLinesSystem.TooltipInfo entry = entries[index];
            if (entry.m_Type != GuideLinesSystem.TooltipType.Angle
                || !(entry.m_Value > 0f && entry.m_Value < 180f))
            {
                return false;
            }

            int lastLength = -1;
            for (int i = 0; i < entries.Length; i++)
            {
                if (entries[i].m_Type == GuideLinesSystem.TooltipType.Length) lastLength = i;
            }
            if (lastLength < 0 || index <= lastLength) return false;

            // Match the vanilla prefab snap-distance cap and minimum leg size.
            float snap = math.min(snapDistance, 16f);
            float minLength = snap * 0.125f * 7f;
            int matches = 0;
            for (int i = 1; i < points.Length - 1; i++)
            {
                float3 joint = points[i].m_Position;
                float2 incoming = joint.xz - points[i - 1].m_Position.xz;
                float2 outgoing = joint.xz - points[i + 1].m_Position.xz;
                float len1 = math.length(incoming);
                float len2 = math.length(outgoing);
                if (!(len1 > minLength) || !(len2 > minLength)
                    || !math.isfinite(len1) || !math.isfinite(len2)) continue;

                float2 dir1 = incoming / len1;
                float2 dir2 = outgoing / len2;
                float angle = math.degrees(math.acos(math.clamp(math.dot(dir1, dir2), -1f, 1f)));
                if (!math.isfinite(angle) || Mathf.RoundToInt(angle) != entry.m_Value) continue;

                float size = math.min(snap * 4f, math.min(len1, len2)) * 0.5f;
                float3 anchor = joint;
                anchor.xz -= math.normalizesafe(dir1 + dir2) * (size * 1.5f);
                if (!MatchesAnchor(entry.m_Position, anchor)) continue;

                precise = angle;
                matches++;
            }

            if (matches == 1) return true;
            precise = default;
            return false;
        }

        // Native start-angle anchors are placed on the bisector between the
        // first drawn leg and the chosen reference direction. Recover the
        // angle from that bisector only when its radius and rounded value agree.
        // The special rounded 180-degree marker uses a different anchor.
        internal static bool TryReadStartAngle(NativeList<ControlPoint> points,
            GuideLinesSystem.TooltipInfo entry, float snapDistance, out float precise)
        {
            precise = default;
            if (points.Length < 2 || !math.isfinite(snapDistance) || snapDistance <= 0f
                || entry.m_Type != GuideLinesSystem.TooltipType.Angle
                || !(entry.m_Value > 0f && entry.m_Value < 180f)) return false;

            float snap = math.min(snapDistance, 16f);
            float3 start = points[0].m_Position;
            float2 leg = points[1].m_Position.xz - start.xz;
            float length = math.length(leg);
            if (!math.isfinite(length) || length <= snap * 0.125f * 7f) return false;
            float radius = math.min(length, snap * 4f) * 0.75f;
            // Very short world-space anchors cannot reliably recover extra digits.
            if (radius < 2f) return false;
            float3 offset = entry.m_Position - start;
            float offsetLength = math.length(offset.xz);
            if (!math.all(math.isfinite(offset)) || !math.isfinite(offsetLength)
                || math.abs(offset.y) > 0.01f || math.abs(offsetLength - radius) > 0.01f
                || offsetLength <= 0f) return false;

            float2 firstRay = leg / length;
            float2 bisector = offset.xz / offsetLength;
            float cross = firstRay.x * bisector.y - firstRay.y * bisector.x;
            float angle = 2f * math.degrees(math.atan2(math.abs(cross), math.dot(firstRay, bisector)));
            if (!math.isfinite(angle) || !(angle > 0f && angle < 180f)
                || Mathf.RoundToInt(angle) != entry.m_Value) return false;

            precise = angle;
            return true;
        }

        // Generated Continuous uses two fitted guide joints, not the ordinary
        // control-point polyline. Reconstruct the same two intersections used
        // by vanilla, then verify each candidate against the emitted tooltip.
        internal static bool TryReadGeneratedJoints(NativeList<ControlPoint> points,
            out float3 first, out float3 second)
        {
            first = second = default;
            if (points.Length < 3 || points.Length > 4) return false;
            ControlPoint start = points[0];
            ControlPoint beforeEnd = points[points.Length - 2];
            ControlPoint end = points[points.Length - 1];
            if (!math.all(math.isfinite(start.m_Position))
                || !math.all(math.isfinite(beforeEnd.m_Position))
                || !math.all(math.isfinite(end.m_Position))
                || !math.all(math.isfinite(beforeEnd.m_Direction))
                || !math.all(math.isfinite(end.m_Direction))
                || math.dot(end.m_Direction, beforeEnd.m_Direction) > -0.01f) return false;

            float3 startTangent = new(beforeEnd.m_Direction.x, 0f, beforeEnd.m_Direction.y);
            float3 endTangent = new(end.m_Direction.x, 0f, end.m_Direction.y);
            float alignment = math.dot(math.normalizesafe(end.m_Position.xz - start.m_Position.xz),
                beforeEnd.m_Direction);
            Bezier4x3 curve;
            if (alignment <= -0.01f)
            {
                curve = NetUtils.FitCurve(start.m_Position, startTangent, endTangent,
                    end.m_Position + endTangent * alignment);
                curve.d = end.m_Position;
            }
            else
            {
                curve = NetUtils.FitCurve(start.m_Position, startTangent, endTangent, end.m_Position);
            }

            Line2 middle = default;
            middle.a = MathUtils.Position(curve, 0.5f).xz;
            middle.b = middle.a + MathUtils.Tangent(curve, 0.5f).xz;
            Line2 startLine = new(start.m_Position.xz, start.m_Position.xz + beforeEnd.m_Direction);
            Line2 endLine = new(end.m_Position.xz, end.m_Position.xz - end.m_Direction);
            first = second = beforeEnd.m_Position;
            if (MathUtils.Intersect(startLine, middle, out float2 t))
                first.xz = MathUtils.Position(startLine, t.x);
            if (MathUtils.Intersect(endLine, middle, out float2 t2))
                second.xz = MathUtils.Position(endLine, t2.x);
            return math.all(math.isfinite(first)) && math.all(math.isfinite(second));
        }

        internal static int CountGeneratedPiMatches(float3 start, float3 first, float3 second,
            float3 end, GuideLinesSystem.TooltipInfo entry, float snapDistance, out float precise)
        {
            precise = default;
            if (!math.isfinite(snapDistance) || snapDistance <= 0f
                || entry.m_Type != GuideLinesSystem.TooltipType.Angle
                || !(entry.m_Value > 0f && entry.m_Value < 180f)) return 0;

            int matches = 0;
            if (TryMatchJoint(start, first, second, entry, snapDistance, out float a))
            {
                precise = a;
                matches++;
            }
            if (TryMatchJoint(first, second, end, entry, snapDistance, out float b))
            {
                precise = b;
                matches++;
            }
            return matches;
        }

        private static bool TryMatchJoint(float3 previous, float3 joint, float3 next,
            GuideLinesSystem.TooltipInfo entry, float snapDistance, out float precise)
        {
            precise = default;
            float snap = math.min(snapDistance, 16f);
            float minLength = snap * 0.125f * 7f;
            float2 incoming = joint.xz - previous.xz;
            float2 outgoing = joint.xz - next.xz;
            float len1 = math.length(incoming);
            float len2 = math.length(outgoing);
            if (!(len1 > minLength) || !(len2 > minLength)
                || !math.isfinite(len1) || !math.isfinite(len2)) return false;
            float2 dir1 = incoming / len1;
            float2 dir2 = outgoing / len2;
            float angle = math.degrees(math.acos(math.clamp(math.dot(dir1, dir2), -1f, 1f)));
            if (!math.isfinite(angle) || Mathf.RoundToInt(angle) != entry.m_Value) return false;
            float size = math.min(snap * 4f, math.min(len1, len2)) * 0.5f;
            float3 anchor = joint;
            anchor.xz -= math.normalizesafe(dir1 + dir2) * (size * 1.5f);
            if (!MatchesAnchor(entry.m_Position, anchor)) return false;
            precise = angle;
            return true;
        }

        private static bool MatchesAnchor(float3 native, float3 predicted)
        {
            return math.all(math.isfinite(native)) && math.all(math.isfinite(predicted))
                && math.distancesq(native, predicted) <= kAnchorTolerance * kAnchorTolerance;
        }
    }
}
