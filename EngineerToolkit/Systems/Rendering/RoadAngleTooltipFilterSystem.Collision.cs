// <copyright file="RoadAngleTooltipFilterSystem.Collision.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// Purpose: Estimate label bounds and find nearby clear positions.

namespace RoadRailEngineer.Systems
{
    using Game.Settings;
    using Unity.Mathematics;
    using UnityEngine;

    public partial class RoadAngleTooltipFilterSystem
    {
        private static bool IsNearViewport(float2 position, float scale)
        {
            float margin = 90f * scale;
            return math.all(math.isfinite(position))
                && position.x >= -margin && position.x <= Screen.width + margin
                && position.y >= -margin && position.y <= Screen.height + margin;
        }

        // Estimate visible boxes from 1080p in-game measurements, with modest
        // padding. Large conservative boxes sent distances too far from their guides.
        // COHTML does not expose the actual rendered bounds to this C# pass.
        private static float GetRoadLabelFontScale()
        {
            float textScale = Mathf.Clamp(SharedSettings.instance?.userInterface?.textScale ?? 1f, 1f, 1.5f);
            // GetLayoutScale already includes textScale. Account for the extra
            // native XS accessibility growth only in estimated badge bounds.
            float nativeFontCorrection = (textScale + 1.15f * (textScale - 1f)) / textScale;
            return nativeFontCorrection * RoadRailEngineerSettings.NormalizeRoadLabelFontPercent(Mod.Settings?.RoadLabelFontPercent ?? 100) / 100f;
        }

        private static Rect MeasurementRect(float2 center, bool angle, float scale)
        {
            RoadRailEngineerSettings? settings = Mod.Settings;
            int decimals = settings?.RoadPreciseFloatingLabels == true
                ? math.clamp(angle ? settings.RoadAngleDecimals : settings.RoadDistanceDecimals, 0, 2)
                : 0;
            // Reserve room for the added decimal separator and digits. Do not
            // change the native PI anchor or bounded displacement limits.
            float fontScale = GetRoadLabelFontScale();
            // Two 2560x1440 captures at 100% text: PI ~72-74 rem,
            // leg ~80-83 rem, height 24 rem. Keep spare room for longer values.
            float boldAllowance = settings?.RoadLabelBold == true ? 1.12f : 1f;
            float width = ((angle ? 78f : 92f) + (decimals > 0 ? 6f * (decimals + 1) : 0f)) * scale * fontScale * boldAllowance;
            float height = 29f * scale * fontScale;
            return new Rect(center.x - width * 0.5f, center.y - height * 0.5f, width, height);
        }

        private static float2 ClampToScreen(float2 point, bool angle, float scale)
        {
            Rect bounds = MeasurementRect(point, angle, scale);
            float halfWidth = bounds.width * 0.5f + 4f;
            float halfHeight = bounds.height * 0.5f + 4f;
            return new float2(
                Mathf.Clamp(point.x, halfWidth, math.max(halfWidth, Screen.width - halfWidth)),
                Mathf.Clamp(point.y, halfHeight, math.max(halfHeight, Screen.height - halfHeight)));
        }

        private static float OverlapArea(Rect a, Rect b)
        {
            return math.max(0f, math.min(a.xMax, b.xMax) - math.max(a.xMin, b.xMin))
                * math.max(0f, math.min(a.yMax, b.yMax) - math.max(a.yMin, b.yMin));
        }

        private float GetOverlap(Rect bounds)
        {
            float area = 0f;
            for (int i = 0; i < m_OccupiedMeasurements.Count; i++)
            {
                area += OverlapArea(bounds, m_OccupiedMeasurements[i]);
            }
            return area;
        }

        private float2 FindClearPosition(float2 anchor, float2 preferred, bool angle,
            bool movingGuide, float scale, out bool clear, float correctionLimit = 0f, float2? nativeAnchor = null)
        {
            // Prefer the last clear local offset during this preview. Bound all
            // candidates relative to the native anchor, not the previous offset.
            // There is no separate outside/inside placement state to oscillate.
            float maxDistance = (correctionLimit > 0f ? correctionLimit : angle ? 96f : movingGuide ? kMovingGuideMaxOffset : kFixedGuideMaxOffset) * scale;
            float nativeLimit = kFixedGuideMaxOffset * scale;
            float nativeLimitSq = nativeLimit * nativeLimit;
            float maxDistanceSq = maxDistance * maxDistance;
            preferred = ClampToScreen(preferred, angle, scale);
            if (math.distancesq(preferred, anchor) > maxDistanceSq)
            {
                preferred = anchor;
            }
            float2 best = preferred;
            float bestOverlap = GetOverlap(MeasurementRect(best, angle, scale));
            float bestCost = 0f;
            if (bestOverlap == 0f)
            {
                clear = true;
                return best;
            }

            float anchorOverlap = GetOverlap(MeasurementRect(anchor, angle, scale));
            if (anchorOverlap < bestOverlap)
            {
                best = anchor;
                bestOverlap = anchorOverlap;
                bestCost = math.distancesq(anchor, preferred);
            }

            // Try the nearest edges of occupied boxes first, rather than
            // jumping a whole search step past a narrow but usable gap.
            Rect preferredBounds = MeasurementRect(preferred, angle, scale);
            float halfWidth = preferredBounds.width * 0.5f;
            float halfHeight = preferredBounds.height * 0.5f;
            for (int i = 0; i < m_OccupiedMeasurements.Count; i++)
            {
                Rect obstacle = m_OccupiedMeasurements[i];
                for (int side = 0; side < 4; side++)
                {
                    float2 candidate = preferred;
                    switch (side)
                    {
                        case 0: candidate.x = obstacle.xMin - halfWidth - scale; break;
                        case 1: candidate.x = obstacle.xMax + halfWidth + scale; break;
                        case 2: candidate.y = obstacle.yMin - halfHeight - scale; break;
                        default: candidate.y = obstacle.yMax + halfHeight + scale; break;
                    }

                    candidate = ClampToScreen(candidate, angle, scale);
                    if (math.distancesq(candidate, anchor) > maxDistanceSq
                        || (nativeAnchor.HasValue && math.distancesq(candidate, nativeAnchor.Value) > nativeLimitSq)) continue;
                    float overlap = GetOverlap(MeasurementRect(candidate, angle, scale));
                    float cost = math.distancesq(candidate, preferred);
                    if (overlap < bestOverlap || (overlap == bestOverlap && cost < bestCost))
                    {
                        best = candidate;
                        bestOverlap = overlap;
                        bestCost = cost;
                    }
                }
            }

            float step = 12f * scale;
            int maxRings = angle ? 8 : movingGuide ? 5 : 12;
            for (int ring = 1; ring <= maxRings; ring++)
            {
                for (int y = -ring; y <= ring; y++)
                {
                    for (int x = -ring; x <= ring; x++)
                    {
                        if (math.abs(x) != ring && math.abs(y) != ring) continue;
                        float2 candidate = ClampToScreen(preferred + new float2(x, y) * step, angle, scale);
                        if (math.distancesq(candidate, anchor) > maxDistanceSq
                        || (nativeAnchor.HasValue && math.distancesq(candidate, nativeAnchor.Value) > nativeLimitSq)) continue;

                        float overlap = GetOverlap(MeasurementRect(candidate, angle, scale));
                        float cost = math.distancesq(candidate, preferred);
                        if (overlap < bestOverlap || (overlap == bestOverlap && cost < bestCost))
                        {
                            best = candidate;
                            bestOverlap = overlap;
                            bestCost = cost;
                        }
                    }
                }

                if (bestOverlap == 0f)
                {
                    // Next ring can only improve on a diagonal solution.
                    float nextDistance = (ring + 1) * step;
                    if (bestCost <= nextDistance * nextDistance) break;
                }
            }

            clear = bestOverlap == 0f;
            // Never drop a measurement. If a tight curve cannot fit all labels
            // locally, prefer a small overlap to a distant, misleading label.
            return best;
        }
    }
}
