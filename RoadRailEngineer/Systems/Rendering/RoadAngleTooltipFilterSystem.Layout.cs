// <copyright file="RoadAngleTooltipFilterSystem.Layout.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// Stable native-anchor layout of existing road measurements.
// Layout never changes geometry. A separate post-layout precision pass may
// recover verified native guide values for the Road Engineer display.

namespace RoadRailEngineer.Systems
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
        internal static bool SmoothRecovery => Mod.Settings?.RoadSmoothRecovery ?? true;

        // Smooth Glide is a responsive placement tool, not an animation.
        // Constant velocity, bounded per-update travel, and a small final
        // snap: no exponential tail or acceleration near the destination.
        private const float kGlideSpeed = 420f;
        private const float kGlideMaxStep = 12f;
        private const float kGlideSnapDistance = 6f;
        private const float kCursorClearance = 4f;
        private const float kCursorGlideSpeed = 540f;
        private const float kCursorGlideMaxStep = 18f;
        private const float kCursorSnapDistance = 12f;
        private bool m_CursorRecoveryBlockedLogged;

        private static float RecoveryStep(float distance, float scale)
        {
            if (distance <= 0f) return 0f;
            if (distance <= kGlideSnapDistance * scale) return distance;
            float dt = math.clamp(UnityEngine.Time.unscaledDeltaTime, 0f, 0.05f);
            float step = math.min(kGlideMaxStep, kGlideSpeed * dt) * scale;
            return math.min(distance, step);
        }

        private const int kMaxMeasurements = 32;
        private const int kGuideReturnClearUpdates = 1;
        private const float kMovingGuideMaxOffset = 60f;
        private const int kFixedGuideClearUpdates = 2;
        private const int kFixedGuideBlockedUpdates = 4;

        private const float kFixedGuideCorrectionLimit = 48f;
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
                    && mode != NetToolSystem.Mode.Continuous))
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
                        if (length && !fixedGuide)
                        {
                            // Only a displaced, non-fixed distance may ease back
                            // toward its own guide. Wait for sustained clear space
                            // and never jump straight back after a brief opening.
                            desired = EaseGuideOffset(i, anchor, desired, scale);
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
            if (cursorReserved) ArrangeCursorMeasurementPair(tooltipUI, scale);

            // Recover values only AFTER all native identity and placement checks.
            ApplyGuidePrecision(netTool, tooltipUI, points, entries, ordinary);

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
            NativeList<ControlPoint> points, NativeList<GuideLinesSystem.TooltipInfo> entries, bool ordinary)
        {
            RoadRailEngineerSettings? settings = Mod.Settings;
            if (!ordinary || settings?.RoadPreciseFloatingLabels != true
                || (settings.RoadDistanceDecimals <= 0 && settings.RoadAngleDecimals <= 0)) return;

            float snap = 1f;
            if (settings.RoadAngleDecimals > 0 && m_PrecisionPrefabs != null
                && netTool.GetPrefab() is PrefabBase prefab
                && m_PrecisionPrefabs.TryGetComponentData<PlaceableNetData>(prefab, out PlaceableNetData placeable))
            {
                snap = placeable.m_SnapDistance;
            }

            for (int i = 0; i < entries.Length; i++)
            {
                GuideLinesSystem.TooltipInfo entry = entries[i];
                bool angle = entry.m_Type == GuideLinesSystem.TooltipType.Angle;
                if (!angle && entry.m_Type != GuideLinesSystem.TooltipType.Length) continue;
                if (angle ? settings.RoadAngleDecimals <= 0 : settings.RoadDistanceDecimals <= 0) continue;
                TooltipGroup? group = FindMeasurement(tooltipUI, i, angle);
                if (group == null || group.children[0] is not FloatTooltip tooltip
                    || tooltip.value != entry.m_Value || tooltip.unit != (angle ? "angle" : "length")) continue;

                float precise;
                bool matched = angle
                    ? RoadEngineerGuideMeasurements.TryReadOrdinaryPi(points, entries, i,
                        netTool.actualMode, snap, out precise)
                    : RoadEngineerGuideMeasurements.TryReadDistance(points, entry, out precise);
                if (matched && math.isfinite(precise) && tooltip.value != precise)
                {
                    // Native GuideLineTooltipSystem rewrites both value and unit
                    // each update, so OFF/0 restores the original automatically.
                    tooltip.value = precise;
                    group.SetChildrenChanged();
                }
            }
        }

        private static bool IsNearViewport(float2 position, float scale)
        {
            float margin = 90f * scale;
            return math.all(math.isfinite(position))
                && position.x >= -margin && position.x <= Screen.width + margin
                && position.y >= -margin && position.y <= Screen.height + margin;
        }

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
                    float anchorLimit = 144f * scale;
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

        private float2 EaseGuideOffset(int index, float2 anchor, float2 desired, float scale)
        {
            float2 delta = anchor - desired;
            float distance = math.length(delta);
            if (distance <= 0.01f || !math.isfinite(distance)
                || GetOverlap(MeasurementRect(anchor, false, scale)) > 0f
                || GetOverlap(MeasurementRect(desired, false, scale)) > 0f)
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
                * math.min(distance, RecoveryStep(distance, scale)), false, scale);
            if (GetOverlap(MeasurementRect(candidate, false, scale)) == 0f)
            {
                return candidate;
            }

            m_GuideClearUpdates[index] = 0;
            return desired;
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

        // The game's mouseGroup position is overwritten after UITooltip. Move
        // only the identified length/slope widgets into our own reusable group;
        // warnings, cost and other mod status remain at the native mouse anchor.
        private void ArrangeCursorMeasurementPair(TooltipUISystem tooltipUI, float scale)
        {
            FloatTooltip? slope = null;
            FloatTooltip? length = null;
            var children = tooltipUI.mouseGroup.children;
            for (int i = 0; i < children.Count; i++)
            {
                if (children[i] is not FloatTooltip value) continue;
                if (value.icon == "Media/Glyphs/Slope.svg")
                {
                    if (slope != null) return;
                    slope = value;
                }
                else if (value.icon == "Media/Glyphs/Length.svg")
                {
                    if (length != null) return;
                    length = value;
                }
            }
            if (slope == null || length == null) return;

            // The first reserved rectangle was the old complete mouse group.
            // Replace it with a rectangle for the remaining native tooltips.
            m_OccupiedMeasurements.RemoveAt(0);
            children.Remove(slope);
            children.Remove(length);
            if (TryGetCursorBounds(tooltipUI, scale, out Rect remaining))
                m_OccupiedMeasurements.Add(remaining);

            Vector3 mouse = InputManager.instance.mousePosition;
            float font = GetRoadLabelFontScale();
            // Course lengths and slopes need no more width than a precise
            // length badge, with a little spare room for the sign and unit.
            float width = 116f * scale * font * (Mod.Settings?.RoadLabelBold == true ? 1.12f : 1f);
            float height = (64f * font + 12f) * scale;
            float2 anchor = new(mouse.x, Screen.height - mouse.y + 16f);
            // Leave a small separation from native warning rows.
            if (children.Count > 0) anchor.y += (children.Count * 32f * font + 12f) * scale;
            float2 minimum = new(4f, 4f);
            float2 maximum = math.max(minimum, new float2(Screen.width - width - 4f, Screen.height - height - 4f));
            anchor = math.clamp(anchor, minimum, maximum);
            float2 desired = math.clamp(anchor + m_CursorMeasurementOffset * scale, minimum, maximum);
            Rect Bounds(float2 point) => new Rect(point.x, point.y, width, height);
            float padding = kCursorClearance * scale;
            Rect PaddedBounds(float2 point) => new Rect(point.x - padding, point.y - padding,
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

        private static bool TryGetCursorBounds(TooltipUISystem tooltipUI, float scale, out Rect bounds)
        {
            bounds = default;
            if (tooltipUI.mouseGroup.children.Count == 0 || !InputManager.instance.mouseOnScreen)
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
                (tooltipUI.mouseGroup.children.Count * 32f * fontScale + 16f) * scale);
            return true;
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
            float maxDistance = (correctionLimit > 0f ? correctionLimit : angle ? 96f : movingGuide ? kMovingGuideMaxOffset : 144f) * scale;
            float nativeLimitSq = 144f * scale * (144f * scale);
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
