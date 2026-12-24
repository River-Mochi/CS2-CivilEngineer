// <copyright file="RoadAngleTooltipFilterSystem.Cursor.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// Purpose: Keep the slope and length pair readable near the cursor.

namespace CivilEngineer.Systems
{
    using System.Collections.Generic;
    using CS2Shared.RiverMochi;
    using Game.Input;
    using Game.UI.Tooltip;
    using Game.UI.Widgets;
    using Unity.Mathematics;
    using UnityEngine;

    public partial class RoadAngleTooltipFilterSystem
    {
        // Identify the pair before guide placement so only the remaining
        // native rows are reserved as fixed obstacles.
        private static bool TryGetCursorMeasurementPair(TooltipUISystem tooltipUI,
            out FloatTooltip? slope, out FloatTooltip? length)
        {
            slope = null;
            length = null;
            IList<IWidget> children = tooltipUI.mouseGroup.children;
            for (int i = 0; i < children.Count; i++)
            {
                if (children[i] is not FloatTooltip value) continue;
                if (value.icon == "Media/Glyphs/Slope.svg")
                {
                    if (slope != null) return false;
                    slope = value;
                }
                else if (value.icon == "Media/Glyphs/Length.svg")
                {
                    if (length != null) return false;
                    length = value;
                }
            }
            return slope != null && length != null;
        }

        // The game's mouseGroup position is overwritten after UITooltip.
        // Move only the identified measurements; keep native warning rows.
        private void ArrangeCursorMeasurementPair(TooltipUISystem tooltipUI, float scale,
            FloatTooltip slope, FloatTooltip length)
        {
            IList<IWidget> children = tooltipUI.mouseGroup.children;
            children.Remove(slope);
            children.Remove(length);

            Vector3 mouse = InputManager.instance.mousePosition;
            float font = GetRoadLabelFontScale();
            // Course lengths and slopes need no more width than a precise
            // length badge, with a little spare room for the sign and unit.
            // The UI adds Rmin on curved courses. Reserve one additional row
            // in the curve modes without running another geometry query here.
            bool mayHaveRadius = m_ToolSystem?.activeTool is Game.Tools.NetToolSystem netTool
                && netTool.actualMode != Game.Tools.NetToolSystem.Mode.Straight;
            float width = (mayHaveRadius ? 142f : 116f) * scale * font * (Mod.Settings?.RoadLabelBold == true ? 1.12f : 1f);
            float height = ((mayHaveRadius ? 96f : 64f) * font + 12f) * scale;
            float2 anchor = new(mouse.x, Screen.height - mouse.y + 16f);
            // Leave a small separation from native warning rows.
            if (children.Count > 0) anchor.y += (children.Count * 32f * font + 12f) * scale;
            float2 minimum = new(4f, 4f);
            float2 maximum = math.max(minimum, new float2(Screen.width - width - 4f, Screen.height - height - 4f));
            anchor = math.clamp(anchor, minimum, maximum);
            float2 desired = math.clamp(anchor + m_CursorMeasurementOffset * scale, minimum, maximum);
            Rect Bounds(float2 point) => new(point.x, point.y, width, height);
            float padding = kCursorClearance * scale;
            Rect PaddedBounds(float2 point) => new(point.x - padding, point.y - padding,
                width + 2f * padding, height + 2f * padding);
            float2 best = desired;
            float bestOverlap = GetOverlap(Bounds(best));
            bool anchorClear = GetOverlap(Bounds(anchor)) == 0f;
            if (bestOverlap == 0f)
            {
                if (!SmoothRecovery)
                {
                    // OFF returns directly when clear, but retains a usable
                    // displaced position while the anchor is obstructed.
                    if (anchorClear) best = anchor;
                }
                else
                {
                    // Begin recovery on the first safe update, even while
                    // drawing. A small clearance margin avoids repeatedly
                    // gliding into a gap that is about to close.
                    float2 delta = anchor - desired;
                    float distance = math.length(delta);
                    if (distance > 0.01f)
                    {
                        // The cursor pair needs a quicker return than fixed guide labels.
                        // Tiny clear moves finish immediately; no acceleration or easing.
                        float dt = math.clamp(UnityEngine.Time.unscaledDeltaTime, 0f, 0.05f);
                        float step = distance <= kCursorSnapDistance * scale
                            ? distance
                            : math.min(distance, math.min(kCursorGlideMaxStep, kCursorGlideSpeed * dt) * scale);
                        float currentMarginOverlap = GetOverlap(PaddedBounds(desired));
                        // When the preferred box is clear, don't let extra padding
                        // prevent progress. Actual estimated label boxes still cannot overlap.
                        bool CanRecover(float2 point) => GetOverlap(Bounds(point)) == 0f
                            && (anchorClear || GetOverlap(PaddedBounds(point)) <= currentMarginOverlap);
                        float2 next = desired + delta * math.min(1f, step / distance);
                        if (CanRecover(next)) best = next;
                        else
                        {
                            float2 xStep = desired + new float2(math.sign(delta.x) * math.min(math.abs(delta.x), step), 0f);
                            float2 yStep = desired + new float2(0f, math.sign(delta.y) * math.min(math.abs(delta.y), step));
                            if (CanRecover(xStep)) best = xStep;
                            if (math.distancesq(yStep, anchor) < math.distancesq(best, anchor)
                                && CanRecover(yStep)) best = yStep;
                            if (best.Equals(desired) && anchorClear && distance > 24f * scale && !m_CursorRecoveryBlockedLogged)
                            {
                                m_CursorRecoveryBlockedLogged = true;
                                LogUtils.Info(() => $"{Mod.ModTag} Cursor recovery: clear anchor but intermediate boxes blocked; offset={distance / scale:F1} scaled px, dt={dt:F3}s");
                            }
                        }
                    }
                }
            }
            else if (anchorClear)
            {
                // A new overlap with a free native anchor needs no detour.
                best = anchor;
            }
            else
            {
                // Prefer nearby clear space, with a modest continuity bias.
                // Don't let a stale offset pull the pair far from the cursor.
                float2 oldOffset = desired - anchor;
                float Score(float2 point)
                {
                    float2 offset = point - anchor;
                    float cost = 0.5f * math.distancesq(point, desired) + math.distancesq(point, anchor);
                    float side = 12f * scale;
                    float switchPenalty = 24f * scale;
                    if (math.abs(oldOffset.x) > side && math.abs(offset.x) > side
                        && math.sign(oldOffset.x) != math.sign(offset.x)) cost += switchPenalty * switchPenalty;
                    if (math.abs(oldOffset.y) > side && math.abs(offset.y) > side
                        && math.sign(oldOffset.y) != math.sign(offset.y)) cost += switchPenalty * switchPenalty;
                    return cost + 2f * GetOverlap(PaddedBounds(point));
                }
                float bestCost = Score(best);
                void Consider(float2 point)
                {
                    float2 candidate = math.clamp(point, minimum, maximum);
                    if (math.distancesq(candidate, anchor) > 168f * scale * (168f * scale)) return;
                    float overlap = GetOverlap(Bounds(candidate));
                    if (overlap > bestOverlap) return;
                    float cost = Score(candidate);
                    if (overlap < bestOverlap || cost < bestCost)
                    {
                        best = candidate;
                        bestOverlap = overlap;
                        bestCost = cost;
                    }
                }
                Consider(anchor);
                // Test exact obstacle edges on both the old and preferred
                // rows/columns before falling back to the bounded grid.
                float gap = padding + scale;
                for (int i = 0; i < m_OccupiedMeasurements.Count; i++)
                {
                    Rect obstacle = m_OccupiedMeasurements[i];
                    float left = obstacle.xMin - width - gap;
                    float right = obstacle.xMax + gap;
                    float top = obstacle.yMin - height - gap;
                    float bottom = obstacle.yMax + gap;
                    Consider(new float2(left, desired.y));
                    Consider(new float2(right, desired.y));
                    Consider(new float2(desired.x, top));
                    Consider(new float2(desired.x, bottom));
                    Consider(new float2(left, anchor.y));
                    Consider(new float2(right, anchor.y));
                    Consider(new float2(anchor.x, top));
                    Consider(new float2(anchor.x, bottom));
                }
                for (int y = -6; y <= 6; y++)
                {
                    for (int x = -6; x <= 6; x++)
                    {
                        Consider(anchor + new float2(x, y) * 24f * scale);
                    }
                }
            }

            m_CursorMeasurementOffset = (best - anchor) / scale;
            m_CursorMeasurements.position = best;
            m_CursorMeasurements.children.Clear();
            m_CursorMeasurements.children.Add(slope);
            m_CursorMeasurements.children.Add(length);
            tooltipUI.groups.Add(m_CursorMeasurements);
        }

        private static bool TryGetCursorBounds(TooltipUISystem tooltipUI, float scale, out Rect bounds,
            int excludedRows = 0)
        {
            bounds = default;
            int rowCount = tooltipUI.mouseGroup.children.Count - excludedRows;
            if (rowCount <= 0 || !InputManager.instance.mouseOnScreen)
            {
                return false;
            }

            Vector3 mouse = InputManager.instance.mousePosition;
            float2 cursor = new(mouse.x, Screen.height - mouse.y + 16f);
            if (!math.all(math.isfinite(cursor)))
            {
                return false;
            }

            float fontScale = GetRoadLabelFontScale();
            bounds = new Rect(cursor.x - 8f * scale, cursor.y - 8f * scale,
                132f * scale * fontScale * (Mod.Settings?.RoadLabelBold == true ? 1.12f : 1f),
                (rowCount * 32f * fontScale + 16f) * scale);
            return true;
        }
    }
}
