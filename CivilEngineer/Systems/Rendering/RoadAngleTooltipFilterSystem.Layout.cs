// <copyright file="RoadAngleTooltipFilterSystem.Layout.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// Purpose: Coordinate measurement placement and drawing-stage state.

namespace CivilEngineer.Systems
{
    using System.Collections.Generic;
    using CS2Shared.RiverMochi;
    using Game.Input;
    using Game.Prefabs;
    using Game.Rendering;
    using Game.Settings;
    using Game.Tools;
    using Game.UI.Tooltip;
    using Unity.Collections;
    using Unity.Jobs;
    using Unity.Mathematics;
    using UnityEngine;

    public partial class RoadAngleTooltipFilterSystem
    {
        private const int kMaxMeasurements = 32;
        private const int kGuideReturnClearUpdates = 1;
        private const float kMovingGuideMaxOffset = 60f;
        private const int kFixedGuideClearUpdates = 2;
        private const int kFixedGuideBlockedUpdates = 4;

        private const float kFixedGuideCorrectionLimit = 48f;
        private const float kFixedGuideMaxOffset = 72f;
        private const float kPiRadiusScale = 1.1f / 1.5f;
        private const float kSecondPiMaxOffset = 72f;
        private float m_SecondPiOffset;
        private bool m_PiCorrectionLogged;
        private bool m_PiLimitedLogged;
        private bool m_PiUnverifiedLogged;
        private readonly List<Rect> m_OccupiedMeasurements = new(12);
        private readonly List<Rect> m_ProtectedPiBounds = new(2);
        private readonly float2[] m_ProtectedPiPositions = new float2[kMaxMeasurements];
        private readonly byte[] m_FixedGuideClearUpdates = new byte[kMaxMeasurements];
        private readonly byte[] m_FixedGuideBlockedUpdates = new byte[kMaxMeasurements];
        private readonly List<string> m_GuidelinePaths = new(8);
        private readonly float2[] m_LayoutOffsets = new float2[kMaxMeasurements];
        private readonly byte[] m_GuideClearUpdates = new byte[kMaxMeasurements];
        private GuideLinesSystem? m_LayoutGuideLines;
        private PrefabSystem? m_PrecisionPrefabs;
        private uint m_ValidOffsets;
        private uint m_PreviewAngleMask;
        private int m_PreviewFrame = -1;
        private int m_PreviewEntryCount;
        private int m_PreviewPointCount;
        private NetToolSystem.Mode m_PreviewMode;
        private NetPrefab? m_PreviewPrefab;
        private float3 m_PreviewStart;
        private bool m_PreviewGenerated;
        private bool m_LayoutLogged;
        private bool m_LayoutScaleLogged;
        private bool m_LayoutCrowdedLogged;
        private bool m_NativePiLogged;
        private readonly TooltipGroup m_CursorMeasurements = new()
        {
            path = "mochiRoadCursorMeasurements",
            horizontalAlignment = TooltipGroup.Alignment.Start,
            verticalAlignment = TooltipGroup.Alignment.Start,
        };
        private float2 m_CursorMeasurementOffset;

        private void InitializeMeasurementLayout()
        {
            m_LayoutGuideLines = World.GetOrCreateSystemManaged<GuideLinesSystem>();
            m_PrecisionPrefabs = World.GetOrCreateSystemManaged<PrefabSystem>();
        }

        private void ResetMeasurementLayout()
        {
            m_PreviewFrame = -1;
            m_PreviewPrefab = null;
            m_SecondPiOffset = 0f;
            m_ValidOffsets = 0;
            m_CursorMeasurementOffset = default;
        }

        private void PrepareMeasurementLayout(NetToolSystem netTool, float3 start, int pointCount,
            int entryCount, uint angleMask, bool generated)
        {
            int frame = UnityEngine.Time.frameCount;
            bool newStage = m_PreviewFrame < 0 || frame - m_PreviewFrame > 3
                || m_PreviewMode != netTool.actualMode || m_PreviewPrefab != netTool.prefab
                || m_PreviewPointCount != pointCount || m_PreviewGenerated != generated
                || math.distancesq(start, m_PreviewStart) > 0.0625f;
            // Guide indices can change during the same drawing stage (for
            // example when an angle appears or disappears). Invalidate indexed
            // offsets, but do not forget the independent slope/length pair.
            if (newStage) m_CursorMeasurementOffset = default;
            if (newStage || m_PreviewEntryCount != entryCount || m_PreviewAngleMask != angleMask)
            {
                m_ValidOffsets = 0;
                m_SecondPiOffset = 0f;
                System.Array.Clear(m_FixedGuideClearUpdates, 0, kMaxMeasurements);
                System.Array.Clear(m_FixedGuideBlockedUpdates, 0, kMaxMeasurements);
                m_PreviewStart = start;
            }

            m_PreviewFrame = frame;
            m_PreviewMode = netTool.actualMode;
            m_PreviewPrefab = netTool.prefab;
            m_PreviewPointCount = pointCount;
            m_PreviewEntryCount = entryCount;
            m_PreviewAngleMask = angleMask;
            m_PreviewGenerated = generated;
        }

        private static float GetLayoutScale()
        {
            // Vanilla UI root rem follows viewport width when Interface Scaling
            // is enabled, otherwise it uses 1px. Font XS uses the native
            // accessibility multiplier plus 1.15 times its change from 100%.
            float textScale = Mathf.Clamp(SharedSettings.instance?.userInterface?.textScale ?? 1f, 1f, 1.5f);
            bool interfaceScaling = SharedSettings.instance?.userInterface?.interfaceScaling ?? true;
            float remScale = interfaceScaling ? Screen.width / 1920f : 1f;
            return Mathf.Clamp(remScale * textScale, 0.65f, 4.5f);
        }

        private void ArrangeCurveMeasurements(NetToolSystem netTool, TooltipUISystem tooltipUI)
        {
            NetToolSystem.Mode mode = netTool.actualMode;
            if (m_LayoutGuideLines == null || tooltipUI.groups.Count == 0
                || (mode != NetToolSystem.Mode.Straight
                    && mode != NetToolSystem.Mode.SimpleCurve
                    && mode != NetToolSystem.Mode.ComplexCurve
                    && mode != NetToolSystem.Mode.Continuous
                    && mode != NetToolSystem.Mode.Grid))
            {
                ResetMeasurementLayout();
                return;
            }

            NativeList<GuideLinesSystem.TooltipInfo> entries =
                m_LayoutGuideLines.GetTooltips(out JobHandle dependencies);
            dependencies.Complete();
            if (entries.Length == 0 || entries.Length > kMaxMeasurements)
            {
                ResetMeasurementLayout();
                return;
            }

            NativeList<ControlPoint> points = netTool.GetControlPoints(out JobHandle pointDependencies);
            pointDependencies.Complete();
            if (points.Length < 2 || !math.all(math.isfinite(points[0].m_Position)))
            {
                ResetMeasurementLayout();
                return;
            }

            if (mode == NetToolSystem.Mode.Grid)
            {
                ArrangeGridAngles(netTool, tooltipUI, points, entries);
                return;
            }

            // Native DrawControlPoints emits the start references first, then
            // guide distances, then PI angles. Special Continuous emits up to
            // two start references followed by up to two generated PI angles.
            // Use the ordered PI suffix only when all intermediate joints are represented.
            bool generated = mode == NetToolSystem.Mode.Continuous && points.Length >= 3
                && math.dot(points[points.Length - 1].m_Direction,
                    points[points.Length - 2].m_Direction) <= -0.01f;
            int firstLength = -1;
            uint angleMask = 0;
            bool allAngles = true;
            for (int i = 0; i < entries.Length; i++)
            {
                if (entries[i].m_Type == GuideLinesSystem.TooltipType.Angle)
                {
                    angleMask |= 1u << i;
                }
                else
                {
                    allAngles = false;
                    if (firstLength < 0 && entries[i].m_Type == GuideLinesSystem.TooltipType.Length)
                    {
                        firstLength = i;
                    }
                }
            }

            int startCount = 0;
            if (firstLength > 0 && firstLength <= 2
                && (angleMask & ((1u << firstLength) - 1u)) == (1u << firstLength) - 1u)
            {
                startCount = firstLength;
            }
            else if (allAngles && mode == NetToolSystem.Mode.Straight && points.Length == 2 && entries.Length <= 2)
            {
                startCount = entries.Length;
            }
            else if (allAngles && generated && entries.Length <= 4)
            {
                // At most two PI entries exist, so only this many prefix
                // entries are certainly start references if a PI is absent.
                startCount = math.max(0, entries.Length - 2);
            }

            PrepareMeasurementLayout(netTool, points[0].m_Position, points.Length,
                entries.Length, angleMask, generated);
            EnsureGuidelinePaths(entries.Length);

            float scale = GetLayoutScale();
            if (!m_LayoutScaleLogged)
            {
                m_LayoutScaleLogged = true;
                InterfaceSettings? uiSettings = SharedSettings.instance?.userInterface;
                LogUtils.Info(() => $"{Mod.ModTag} Road Clutter layout: screen={Screen.width}x{Screen.height}, textScale={uiSettings?.textScale ?? 1f:F2}, interfaceScaling={uiSettings?.interfaceScaling}, estimateScale={scale:F2}");
            }

            float2 startScreen = default;
            bool hasStart = false;
            Camera? camera = Camera.main;
            if (startCount > 0 && camera != null)
            {
                Vector3 projected = camera.WorldToScreenPoint(points[0].m_Position);
                startScreen = new float2(projected.x, Screen.height - projected.y);
                hasStart = projected.z > 0f && math.all(math.isfinite(startScreen));
            }

            m_OccupiedMeasurements.Clear();
            bool cursorReserved = TryGetCursorBounds(tooltipUI, scale, out Rect cursorBounds);
            FloatTooltip? cursorSlope = null;
            FloatTooltip? cursorLength = null;
            bool separateCursorPair = cursorReserved
                && TryGetCursorMeasurementPair(tooltipUI, out cursorSlope, out cursorLength);
            // The movable pair is placed last. Do not let its old mouse
            // rectangle displace higher-priority guide labels.
            if (separateCursorPair)
            {
                cursorReserved = TryGetCursorBounds(tooltipUI, scale, out cursorBounds, 2);
            }
            if (cursorReserved)
            {
                m_OccupiedMeasurements.Add(cursorBounds);
            }

            uint fixedGuides = GetFixedGuideMask(points, entries, mode, firstLength);
            // Preserve ordinary PI anchors in Simple, Complex and ordinary
            // Continuous. Generated Continuous retains its previously tested
            // layout; its guide joints are fitted rather than raw control points.
            bool ordinary = (mode == NetToolSystem.Mode.SimpleCurve && points.Length == 3)
                || (mode == NetToolSystem.Mode.ComplexCurve && (points.Length == 3 || points.Length == 4))
                || (mode == NetToolSystem.Mode.Continuous && !generated
                    && points.Length == 3 && firstLength >= 0);
            int lastLength = -1;
            for (int i = 0; i < entries.Length; i++)
            {
                if (entries[i].m_Type == GuideLinesSystem.TooltipType.Length) lastLength = i;
            }
            // Vanilla emits ordinary PI angles in consecutive joint order.
            // If an angle is absent, preserve the native placement rather
            // than assigning the remaining angle to the wrong joint.
            bool completePiSuffix = ordinary && firstLength >= 0
                && entries.Length - lastLength - 1 == points.Length - 2;
            // Read protected PI positions ahead of the fixed-leg pass. This
            // does not change placement priority: fixed legs consider these
            // bounds only for slow recovery or sustained severe obstruction.
            m_ProtectedPiBounds.Clear();
            uint protectedPiMask = 0;
            bool previousPiVerified = false;
            bool secondPiHandled = false;
            if (ordinary)
            {
                for (int i = math.max(lastLength + 1, startCount); i < entries.Length; i++)
                {
                    GuideLinesSystem.TooltipInfo entry = entries[i];
                    if (entry.m_Type != GuideLinesSystem.TooltipType.Angle) continue;
                    TooltipGroup? group = FindMeasurement(tooltipUI, i, true);
                    if (group == null || !IsNearViewport(group.position, scale)) continue;
                    float2 position = GetProtectedPiPosition(group.position, entry, points,
                        i - lastLength, completePiSuffix, camera, out float2 radial, out float radialDistance);
                    bool verified = math.lengthsq(radial) > 0.5f;
                    if (mode == NetToolSystem.Mode.ComplexCurve && points.Length == 4
                        && i == lastLength + 2 && previousPiVerified && verified
                        && m_ProtectedPiBounds.Count == 1)
                    {
                        position = AdjustSecondPi(position, radial, radialDistance, m_ProtectedPiBounds[0], scale);
                        secondPiHandled = true;
                    }
                    if (!secondPiHandled && mode == NetToolSystem.Mode.ComplexCurve
                        && m_ProtectedPiBounds.Count == 1 && !m_PiUnverifiedLogged
                        && OverlapArea(MeasurementRect(position, true, scale), m_ProtectedPiBounds[0]) > 0f)
                    {
                        m_PiUnverifiedLogged = true;
                        LogUtils.Info(() => $"{Mod.ModTag} PI overlap: radial correction skipped (unverified pair; points={points.Length}, suffix={completePiSuffix})");
                    }
                    previousPiVerified = verified;
                    m_ProtectedPiPositions[i] = position;
                    protectedPiMask |= 1u << i;
                    m_ProtectedPiBounds.Add(MeasurementRect(position, true, scale));
                }
            }

            if (!secondPiHandled) m_SecondPiOffset = 0f;

            int moved = 0;
            int crowded = 0;
            uint seen = 0;
            // Fixed leg distances first; reserve PI labels next, before
            // movable starting references and final leg. Use only the native
            // radial direction for PI labels; the second verified PI may
            // receive a bounded correction on the same ray in a complex curve.
            for (int pass = 0; pass < 4; pass++)
            {
                for (int i = 0; i < entries.Length; i++)
                {
                    GuideLinesSystem.TooltipInfo entry = entries[i];
                    bool angle = entry.m_Type == GuideLinesSystem.TooltipType.Angle;
                    bool length = entry.m_Type == GuideLinesSystem.TooltipType.Length;
                    uint bit = 1u << i;
                    bool fixedGuide = (fixedGuides & bit) != 0;
                    bool protectPi = ordinary && angle && i > lastLength && i >= startCount;
                    if ((pass == 0 && !fixedGuide)
                        || (pass == 1 && !protectPi)
                        || (pass == 2 && (!angle || protectPi))
                        || (pass == 3 && (!length || fixedGuide)))
                    {
                        continue;
                    }

                    TooltipGroup? group = FindMeasurement(tooltipUI, i, angle);
                    if (group == null) continue;

                    float2 original = group.position;
                    if (!math.all(math.isfinite(original))) continue;

                    // Never pull a genuinely off-screen measurement into view.
                    if (!IsNearViewport(original, scale)) continue;

                    // Vanilla emits each PI at 1.5 times its indicator size.
                    // Shorten that exact world-space radius to 1.1 before
                    // projection. Only the verified second complex PI may
                    // move along its existing ray. No alternate ray.
                    if (protectPi)
                    {
                        float2 piPosition = (protectedPiMask & bit) != 0
                            ? m_ProtectedPiPositions[i] : original;

                        Rect piBounds = MeasurementRect(piPosition, true, scale);
                        if (GetOverlap(piBounds) > 0f) crowded++;
                        m_OccupiedMeasurements.Add(piBounds);
                        m_GuideClearUpdates[i] = 0;
                        if (!piPosition.Equals(original))
                        {
                            // The position setter marks properties changed.
                            // Do not force a child refresh for a position edit.
                            group.position = piPosition;
                            moved++;
                        }
                        continue;
                    }

                    float2 preferred = original;
                    if (angle && hasStart && i < startCount
                        && group.children[0] is FloatTooltip startAngle && startAngle.value == entry.m_Value)
                    {
                        // Continuous radial compression, not a threshold jump.
                        // Keep the native bearing and avoid the start handle.
                        float2 radial = original - startScreen;
                        float distance = math.length(radial);
                        if (distance > 0.01f)
                        {
                            float shift = math.min(distance * 0.30f, 100f * scale);
                            shift = math.min(shift, math.max(0f, distance - 70f * scale));
                            preferred -= radial / distance * shift;
                        }
                    }

                    float2 anchor = ClampToScreen(preferred, angle, scale);
                    float2 desired = anchor;
                    if ((m_ValidOffsets & bit) != 0)
                    {
                        // Reuse the offset, not the old screen position.
                        // The label continues tracking its live native anchor.
                        desired = anchor + m_LayoutOffsets[i] * scale;
                        if ((length && !fixedGuide) || (angle && i < startCount))
                        {
                            // Return moving distances and verified start references
                            // toward their live anchor. Don't leave a stale offset.
                            desired = RecoverGuideOffset(i, anchor, desired, angle, scale);
                        }
                        else
                        {
                            m_GuideClearUpdates[i] = 0;
                        }
                    }
                    else
                    {
                        m_GuideClearUpdates[i] = 0;
                    }

                    // A moving leg must remain recognizable as a measurement
                    // of its own guide. Prefer a small overlap to a long detour.
                    float2 position = FindClearPosition(anchor, desired, angle, length && !fixedGuide,
                        scale, out bool clear);
                    if (!clear || !position.Equals(desired))
                    {
                        m_GuideClearUpdates[i] = 0;
                    }

                    if (fixedGuide && ordinary)
                    {
                        bool stable = (m_ValidOffsets & bit) != 0 && position.Equals(desired);
                        position = AdjustFixedGuide(i, anchor, position, stable, scale);
                        clear = GetOverlap(MeasurementRect(position, false, scale)) == 0f;
                    }

                    m_LayoutOffsets[i] = (position - anchor) / scale;
                    seen |= bit;
                    if (!clear) crowded++;
                    m_OccupiedMeasurements.Add(MeasurementRect(position, angle, scale));
                    if (!position.Equals(original))
                    {
                        group.position = position;
                        group.SetChildrenChanged();
                        moved++;
                    }
                }
            }
            m_ValidOffsets = seen;
            if (separateCursorPair && cursorSlope != null && cursorLength != null)
            {
                ArrangeCursorMeasurementPair(tooltipUI, scale, cursorSlope, cursorLength);
            }

            // Recover values only AFTER all native identity and placement checks.
            ApplyGuidePrecision(netTool, tooltipUI, points, entries, ordinary, generated, startCount);

            if (moved > 0 && !m_LayoutLogged)
            {
                m_LayoutLogged = true;
                LogUtils.Info(() => $"{Mod.ModTag} Road Clutter Phase 2: native-anchor layout active; adjusted {moved} labels (fixed guide priority, persistent local offsets, shortened native PI radius)");
            }
            if (crowded > 0 && !m_LayoutCrowdedLogged)
            {
                m_LayoutCrowdedLogged = true;
                // A one-time camera-to-preview distance provides useful zoom
                // context without adding continuous log traffic or a UI control.
                // Reuse the camera already read for this layout pass.
                float cameraDistance = float.NaN;
                float fieldOfView = float.NaN;
                if (camera != null)
                {
                    Vector3 cameraPosition = camera.transform.position;
                    float3 endpoint = points[points.Length - 1].m_Position;
                    cameraDistance = math.distance(new float3(cameraPosition.x, cameraPosition.y, cameraPosition.z), endpoint);
                    fieldOfView = camera.fieldOfView;
                }
                LogUtils.Info(() => $"{Mod.ModTag} Road Clutter Phase 2: {crowded} crowded labels after bounded local search ({mode}, screen={Screen.width}x{Screen.height}, cameraDistance={cameraDistance:F1}m, fov={fieldOfView:F1}, labelFont={Mod.Settings?.RoadLabelFontPercent ?? 100}%, bold={Mod.Settings?.RoadLabelBold ?? false})");
            }
        }

        private void ApplyGuidePrecision(NetToolSystem netTool, TooltipUISystem tooltipUI,
            NativeList<ControlPoint> points, NativeList<GuideLinesSystem.TooltipInfo> entries,
            bool ordinary, bool generated, int startCount)
        {
            CivilEngineerSettings? settings = Mod.Settings;
            if ((!ordinary && !generated && startCount == 0) || settings?.RoadPreciseFloatingLabels != true
                || (settings.RoadDistanceDecimals <= 0 && settings.RoadAngleDecimals <= 0)) return;

            float snap = 1f;
            if (settings.RoadAngleDecimals > 0 && m_PrecisionPrefabs != null
                && netTool.GetPrefab() is PrefabBase prefab
                && m_PrecisionPrefabs.TryGetComponentData<PlaceableNetData>(prefab, out PlaceableNetData placeable))
            {
                snap = placeable.m_SnapDistance;
            }

            float3 first = default;
            float3 second = default;
            bool generatedKnown = generated && settings.RoadAngleDecimals > 0
                && RoadEngineerGuideMeasurements.TryReadGeneratedJoints(points, out first, out second);

            for (int i = 0; i < entries.Length; i++)
            {
                GuideLinesSystem.TooltipInfo entry = entries[i];
                bool angle = entry.m_Type == GuideLinesSystem.TooltipType.Angle;
                if (!angle && entry.m_Type != GuideLinesSystem.TooltipType.Length) continue;
                if (angle ? settings.RoadAngleDecimals <= 0 : settings.RoadDistanceDecimals <= 0) continue;
                TooltipGroup? group = FindMeasurement(tooltipUI, i, angle);
                if (group == null || group.children[0] is not FloatTooltip tooltip
                    || tooltip.value != entry.m_Value || tooltip.unit != (angle ? "angle" : "length")) continue;

                float precise = default;
                bool matched;
                if (!angle)
                {
                    matched = ordinary && RoadEngineerGuideMeasurements.TryReadDistance(points, entry, out precise);
                }
                else if (i < startCount)
                {
                    matched = RoadEngineerGuideMeasurements.TryReadStartAngle(points, entry, snap, out precise);
                }
                else if (generatedKnown)
                {
                    // A short generated angle list may contain start references
                    // too. Require exactly one matching geometric candidate.
                    int matches = RoadEngineerGuideMeasurements.CountGeneratedPiMatches(
                        points[0].m_Position, first, second, points[points.Length - 1].m_Position,
                        entry, snap, out precise);
                    if (i < 2 && RoadEngineerGuideMeasurements.TryReadStartAngle(points, entry, snap, out float startAngle))
                    {
                        precise = startAngle;
                        matches++;
                    }
                    matched = matches == 1;
                }
                else
                {
                    matched = ordinary && RoadEngineerGuideMeasurements.TryReadOrdinaryPi(points,
                        entries, i, netTool.actualMode, snap, out precise);
                }
                if (matched && math.isfinite(precise))
                {
                    // Use an existing native numeric unit as an explicit marker
                    // for a recovered value, including exact whole numbers.
                    // The CEN UI formats it as an angle or distance by its icon.
                    // Native GuideLineTooltipSystem restores the normal unit and
                    // rounded value each update; no permanent widget changes.
                    tooltip.value = precise;
                    tooltip.unit = "floatThreeFractions";
                    group.SetChildrenChanged();
                }
            }
        }

        private void EnsureGuidelinePaths(int count)
        {
            while (m_GuidelinePaths.Count < count)
            {
                m_GuidelinePaths.Add($"guideLineTooltip{m_GuidelinePaths.Count}");
            }
        }

        private TooltipGroup? FindMeasurement(TooltipUISystem tooltipUI, int index, bool angle)
        {
            string icon = angle ? "Media/Glyphs/Angle.svg" : "Media/Glyphs/Length.svg";
            for (int i = 0; i < tooltipUI.groups.Count; i++)
            {
                TooltipGroup group = tooltipUI.groups[i];
                if (group.path == m_GuidelinePaths[index]
                    && group.horizontalAlignment == TooltipGroup.Alignment.Center
                    && group.verticalAlignment == TooltipGroup.Alignment.Center
                    && group.children.Count == 1
                    && group.children[0] is FloatTooltip value
                    && value.icon == icon
                    && (!angle || value.unit == "angle"))
                {
                    return group;
                }
            }

            return null;
        }
    }
}
