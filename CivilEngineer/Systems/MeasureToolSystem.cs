// <copyright file="MeasureToolSystem.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

namespace CivilEngineer.Systems
{
    using Colossal.Mathematics;
    using Game.Common;
    using Game.Input;
    using Game.Prefabs;
    using Game.Rendering;
    using Game.Tools;
    using Unity.Collections;
    using Unity.Entities;
    using Unity.Jobs;
    using Unity.Mathematics;
    using UnityEngine;

    // A bounded polyline ruler with explicit surface placement for a closed boundary.
    public partial class MeasureToolSystem : ToolBaseSystem
    {
        private OverlayRenderSystem m_Overlay = null!;
        private CameraUpdateSystem m_Camera = null!;
        internal const int kMaxPoints = 64;
        private const float kSnapDistance = 8f;
        private const float kCloseDistance = 3f;
        private const float kMaxCloseDistance = 12f;
        private const float kCloseScreenPixels = 16f;
        private const float kMarkerSize = 0.65f;
        private FixedList4096Bytes<float3> m_Points;
        private FixedList4096Bytes<Entity> m_PointNodes;
        private FixedList4096Bytes<Entity> m_PointEdges;
        private NativeList<MeasuredSegment> m_Segments;
        private JobHandle m_SegmentReader;
        // Keep the scheduled job small: large fixed lists and the curve chain
        // must not be embedded by value in the job's scheduling arguments.
        private NativeArray<float3> m_DrawPoints;
        private NativeArray<float3> m_DrawNearbyMarkers;
        private NativeArray<MeasuredSegment> m_DrawPreviewSegment;
        private MeasuredSegment m_PreviewSegment;
        private float3 m_Preview;
        private bool m_HasPreview;
        private bool m_Finished;
        private bool m_Closed;
        private bool m_CurvedBoundary;
        private bool m_ClosingPreview;
        private float m_Area = -1f;
        private float m_Horizontal;
        private float m_Direct;

        public override string toolID => "CivilEngineer Measure Tool";
        public override PrefabBase GetPrefab() => null!;
        public override bool TrySetPrefab(PrefabBase prefab) => false;
        internal int State => m_Points.Length == 0 ? 0 : m_Finished ? 2 : 1;
        internal int PointCount => m_Points.Length;
        internal int SegmentCount => math.max(0, m_Points.Length - 1) + (m_HasPreview || m_Closed ? 1 : 0);
        internal bool Closed => m_Closed;
        internal bool HasPreview => m_HasPreview;
        internal float Area => m_Area;
        private bool CanClose => !m_Closed && m_Points.Length >= 3;
        internal bool HasDistance => SegmentCount > 0;
        internal float3 LastPoint => m_Closed ? m_Points[0] : m_HasPreview ? m_Preview : m_Points[m_Points.Length - 1];
        internal float Horizontal => m_Horizontal + (m_HasPreview ? m_PreviewSegment.Horizontal : 0f);
        internal float Direct => m_Direct + (m_HasPreview ? m_PreviewSegment.Length : 0f);
        internal float ElevationChange => HasDistance ? LastPoint.y - m_Points[0].y : 0f;

        internal float3 GetPoint(int index) => m_Points[index];
        internal bool CurvedBoundary => m_Closed && m_CurvedBoundary;

        // For a closed loop, the start/end elevation difference is zero.
        // Report the range of measured vertices, not the intervening terrain.
        internal float ElevationRange
        {
            get
            {
                if (m_Points.Length == 0) return 0f;
                float low = m_Points[0].y;
                float high = low;
                for (int i = 1; i < m_Points.Length; i++)
                {
                    low = math.min(low, m_Points[i].y);
                    high = math.max(high, m_Points[i].y);
                }
                return high - low;
            }
        }

        internal MeasuredSegment GetSegment(int index) => index < m_Segments.Length ? m_Segments[index] : m_PreviewSegment;

        private bool m_ClearPreviousTool;

        protected override void OnCreate()
        {
            base.OnCreate();
            m_Segments = new NativeList<MeasuredSegment>(kMaxPoints, Allocator.Persistent);
            m_DrawPoints = new NativeArray<float3>(kMaxPoints, Allocator.Persistent);
            m_DrawNearbyMarkers = new NativeArray<float3>(kMaxMarkers, Allocator.Persistent);
            m_DrawPreviewSegment = new NativeArray<MeasuredSegment>(1, Allocator.Persistent);
            m_Overlay = World.GetOrCreateSystemManaged<OverlayRenderSystem>();
            m_Camera = World.GetOrCreateSystemManaged<CameraUpdateSystem>();
            InitializeAngleGuides();
            InitializeSurfaceFill();
            m_NetworkSearch = World.GetOrCreateSystemManaged<Game.Net.SearchSystem>();
        }

        protected override void OnDestroy()
        {
            m_SegmentReader.Complete();
            if (m_Segments.IsCreated) m_Segments.Dispose();
            if (m_DrawPoints.IsCreated) m_DrawPoints.Dispose();
            if (m_DrawNearbyMarkers.IsCreated) m_DrawNearbyMarkers.Dispose();
            if (m_DrawPreviewSegment.IsCreated) m_DrawPreviewSegment.Dispose();
            DisposeAngleGuides();
            base.OnDestroy();
        }

        protected override void OnStartRunning()
        {
            base.OnStartRunning();
            applyMode = ApplyMode.None;
            m_ClearPreviousTool = true;
            applyAction.shouldBeEnabled = true;
            cancelAction.shouldBeEnabled = true;
        }

        protected override void OnStopRunning()
        {
            CancelSurfaceFill();
            applyMode = ApplyMode.None;
            // Keep placed measurements when the player switches tools.
            m_HasPreview = false;
            m_ClosingPreview = false;
            ResetNodeSearch();
            base.OnStopRunning();
        }

        protected override void OnGamePreload(Colossal.Serialization.Entities.Purpose purpose, Game.GameMode mode)
        {
            Clear();
            base.OnGamePreload(purpose, mode);
        }

        public override void InitializeRaycast()
        {
            base.InitializeRaycast();
            m_ToolRaycastSystem.typeMask = TypeMask.Terrain;
            if (Mod.Settings?.MeasureSurface == true)
            {
                m_ToolRaycastSystem.typeMask |= TypeMask.Net | TypeMask.StaticObjects;
                m_ToolRaycastSystem.netLayerMask = Game.Net.Layer.All;
            }
        }

        internal void Clear()
        {
            ResetSurfaceFill();
            m_Points.Clear();
            m_PointNodes.Clear();
            m_PointEdges.Clear();
            m_SegmentReader.Complete();
            m_Segments.Clear();
            ResetNodeSearch();
            m_HasPreview = false;
            m_Finished = false;
            m_Closed = false;
            m_CurvedBoundary = false;
            m_ClosingPreview = false;
            m_Area = -1f;
            m_Horizontal = 0f;
            m_Direct = 0f;
        }

        internal void Finish()
        {
            if (m_Points.Length < 2) return;
            m_Finished = true;
            m_HasPreview = false;
        }

        internal void Undo()
        {
            int count = m_Points.Length;
            if (count == 0) return;
            if (m_Closed)
            {
                ResetSurfaceFill();
                RemoveLastSegment();
                m_Closed = false;
                m_CurvedBoundary = false;
                m_Area = -1f;
                // At capacity, the first point can still close the loop again.
                m_Finished = false;
                m_HasPreview = false;
                return;
            }
            if (count > 1) RemoveLastSegment();
            m_Points.RemoveAt(count - 1);
            m_PointNodes.RemoveAt(count - 1);
            m_PointEdges.RemoveAt(count - 1);
            m_Finished = false;
            m_HasPreview = false;
        }

        private void CloseArea(Entity hitEdge)
        {
            if (!CanClose) return;
            // The closing edge is implicit; it does not consume a point slot.
            AppendSegment(CreateSegment(m_Points[0], m_PointNodes[0], m_PointEdges[0], hitEdge));
            m_Closed = true;
            m_CurvedBoundary = false;
            for (int i = 0; i < m_Segments.Length; i++)
            {
                if (!m_Segments[i].HasPlanarBend) continue;
                m_CurvedBoundary = true;
                break;
            }
            // A chord polygon is not the area enclosed by a curved boundary.
            m_Area = CurvedBoundary ? -1f : CalculateArea();
            PrepareSurfaceFill();
            Finish();
        }

        private void AppendSegment(MeasuredSegment segment)
        {
            m_SegmentReader.Complete();
            m_Segments.Add(segment);
            m_Horizontal += segment.Horizontal;
            m_Direct += segment.Length;
        }

        private void RemoveLastSegment()
        {
            m_SegmentReader.Complete();
            int index = m_Segments.Length - 1;
            MeasuredSegment segment = m_Segments[index];
            m_Horizontal = math.max(0f, m_Horizontal - segment.Horizontal);
            m_Direct = math.max(0f, m_Direct - segment.Length);
            m_Segments.RemoveAt(index);
            // Avoid residual floating-point distance after undoing the final segment.
            if (m_Segments.Length == 0)
            {
                m_Horizontal = 0f;
                m_Direct = 0f;
            }
        }

        private float CalculateArea()
        {
            // Reject self-crossing polygons rather than reporting misleading signed area.
            int count = m_Points.Length;
            for (int i = 0; i < count; i++)
            {
                int next = (i + 1) % count;
                float2 a = m_Points[i].xz;
                float2 b = m_Points[next].xz;
                if (math.distancesq(a, b) < 0.0001f) return -1f;
                for (int j = i + 1; j < count; j++)
                {
                    int end = (j + 1) % count;
                    if (j == next || end == i) continue;
                    if (Intersects(a, b, m_Points[j].xz, m_Points[end].xz)) return -1f;
                }
            }

            // Local origin and double accumulation reduce cancellation on large maps.
            float2 origin = m_Points[0].xz;
            double twiceArea = 0d;
            for (int i = 0; i < count; i++)
            {
                float2 a = m_Points[i].xz - origin;
                float2 b = m_Points[(i + 1) % count].xz - origin;
                twiceArea += (double)a.x * b.y - (double)a.y * b.x;
            }
            float area = (float)(System.Math.Abs(twiceArea) * 0.5d);
            return area > 0.0001f ? area : -1f;
        }

        private static double Cross(float2 a, float2 b, float2 c)
            => ((double)b.x - a.x) * ((double)c.y - a.y) - ((double)b.y - a.y) * ((double)c.x - a.x);

        private static bool Intersects(float2 a, float2 b, float2 c, float2 d)
        {
            if (math.any(math.max(a, b) < math.min(c, d)) || math.any(math.max(c, d) < math.min(a, b))) return false;
            double abC = Cross(a, b, c);
            double abD = Cross(a, b, d);
            double cdA = Cross(c, d, a);
            double cdB = Cross(c, d, b);
            return ((abC <= 0d && abD >= 0d) || (abC >= 0d && abD <= 0d))
                && ((cdA <= 0d && cdB >= 0d) || (cdA >= 0d && cdB <= 0d));
        }

        private float ReadCloseDistance()
        {
            if (!CanClose) return kCloseDistance;
            Camera camera = m_Camera.activeCamera;
            if (camera == null || camera.orthographic || camera.pixelHeight <= 0) return kCloseDistance;
            Transform view = camera.transform;
            float depth = math.dot(m_Points[0] - (float3)view.position, (float3)view.forward);
            float metersPerPixel = 2f * depth * math.tan(math.radians(camera.fieldOfView) * 0.5f) / camera.pixelHeight;
            return math.isfinite(metersPerPixel)
                ? math.clamp(kCloseScreenPixels * metersPerPixel, kCloseDistance, kMaxCloseDistance)
                : kCloseDistance;
        }

        private bool NearStart(float3 point, float closeDistance)
        {
            if (!CanClose) return false;
            // Shrink the closure target for small polygons so the last vertex
            // does not overlap the first point's snap range.
            float lastToStartSq = math.distancesq(m_Points[m_Points.Length - 1], m_Points[0]);
            float closeDistanceSq = math.min(closeDistance * closeDistance, lastToStartSq * 0.25f);
            return lastToStartSq > 0.0001f && math.distancesq(point, m_Points[0]) <= closeDistanceSq;
        }

        private void AddPoint(float3 point, Entity node, Entity pointEdge, Entity hitEdge)
        {
            if (m_Points.Length >= kMaxPoints) return;
            if (m_Points.Length > 0)
            {
                if (math.distancesq(point, m_Points[m_Points.Length - 1]) < 0.0001f) return;
                AppendSegment(CreateSegment(point, node, pointEdge, hitEdge));
            }
            m_Points.Add(point);
            m_PointNodes.Add(node);
            m_PointEdges.Add(pointEdge);
            if (m_Points.Length >= kMaxPoints) Finish();
        }

        internal void Exit()
        {
            if (m_ToolSystem.activeTool == this)
                m_ToolSystem.activeTool = m_DefaultToolSystem;
        }

        protected override JobHandle OnUpdate(JobHandle inputDeps)
        {
            m_AngleTooltips.Clear();
            if (m_ToolSystem.activeTool != this) return inputDeps;
            // Like vanilla tools, drop the previous tool's preview once so it cannot linger.
            applyMode = m_ClearPreviousTool ? ApplyMode.Clear : ApplyMode.None;
            m_ClearPreviousTool = false;
            if (cancelAction.WasPressedThisFrame())
            {
                if (m_Points.Length > 0) Undo();
                else Exit();
                return inputDeps;
            }
            UpdateSurfaceFill();

            bool worldInput = InputManager.instance.controlOverWorld
                && !InputManager.instance.mouseOverUI
                && !InputManager.instance.hasInputFieldFocus;
            Game.Common.RaycastHit hit = default;
            Entity entity = Entity.Null;
            bool valid = worldInput && (m_ToolRaycastSystem.raycastFlags & (RaycastFlags.ToolDisable | RaycastFlags.UIDisable | RaycastFlags.DebugDisable)) == 0
                && GetRaycastResult(out entity, out hit)
                && math.all(math.isfinite(hit.m_HitPosition));
            // Never commit a stale preview or accept UI clicks.
            m_HasPreview = false;
            m_ClosingPreview = false;
            m_NearbyMarkers.Clear();
            m_ActiveSnap = Entity.Null;
            if (!CanSnap) ResetNodeSearch();
            // At the point limit, only closure is allowed; the closing edge
            // is implicit and does not use another point slot.
            bool atLimit = m_Points.Length >= kMaxPoints && !m_Closed;
            if (valid && (!m_Finished || atLimit))
            {
                float3 point = SnapPoint(entity, hit.m_HitPosition, out Entity node, out Entity pointEdge, out Entity hitEdge);
                float closeDistance = ReadCloseDistance();
                bool closing = NearStart(hit.m_HitPosition, closeDistance);
                // The network snap must not enlarge the closure target.
                if (!closing && NearStart(point, closeDistance))
                {
                    point = hit.m_HitPosition;
                    node = Entity.Null;
                    pointEdge = Entity.Null;
                    m_ActiveSnap = Entity.Null;
                }
                m_ClosingPreview = closing;
                if (closing)
                {
                    point = m_Points[0];
                    node = m_PointNodes[0];
                    pointEdge = m_PointEdges[0];
                    m_ActiveSnap = Entity.Null;
                }
                if (applyAction.WasPressedThisFrame())
                {
                    if (closing) CloseArea(hitEdge);
                    else if (!m_Finished && !atLimit) AddPoint(point, node, pointEdge, hitEdge);
                }

                if (!m_Closed && m_Points.Length > 0
                    && (m_Points.Length >= kMaxPoints ? closing : !m_Finished))
                {
                    m_Preview = point;
                    m_HasPreview = math.distancesq(m_Points[m_Points.Length - 1], point) >= 0.0001f;
                    if (m_HasPreview) m_PreviewSegment = CreatePreviewSegment(point, node, pointEdge, hitEdge);
                }
            }

            if (m_Points.Length == 0 && m_NearbyMarkers.Length == 0 && m_ActiveSnap == Entity.Null) return inputDeps;
            OverlayRenderSystem.Buffer buffer = m_Overlay.GetBuffer(out JobHandle overlayDeps);
            if (Mod.Settings?.MeasureLiveAngle == true && m_HasPreview && !m_Closed && m_Points.Length >= 2)
            {
                JobHandle.CombineDependencies(inputDeps, overlayDeps).Complete();
                DrawAngleGuides(buffer);
            }
            float lineWidth = Mod.Settings?.MeasureLineWidth ?? CivilEngineerSettings.kDefaultMeasureLineWidth;
            // Finish the previous reader before overwriting the reusable snapshots.
            m_SegmentReader.Complete();
            for (int i = 0; i < m_Points.Length; i++) m_DrawPoints[i] = m_Points[i];
            for (int i = 0; i < m_NearbyMarkers.Length; i++) m_DrawNearbyMarkers[i] = m_NearbyMarkers[i];
            if (m_HasPreview) m_DrawPreviewSegment[0] = m_PreviewSegment;
            DrawMeasurementJob job = new()
            {
                Buffer = buffer,
                Points = m_DrawPoints,
                PointCount = m_Points.Length,
                Segments = m_Segments.AsArray(),
                Preview = m_Preview,
                PreviewSegment = m_DrawPreviewSegment,
                NearbyMarkers = m_DrawNearbyMarkers,
                NearbyMarkerCount = m_NearbyMarkers.Length,
                HasSnapTarget = m_ActiveSnap != Entity.Null,
                SnapTarget = m_ActiveSnapPosition,
                LineColor = new Color(Mod.Settings?.MeasureLineR ?? CivilEngineerSettings.kDefaultMeasureLineR,
                    Mod.Settings?.MeasureLineG ?? CivilEngineerSettings.kDefaultMeasureLineG,
                    Mod.Settings?.MeasureLineB ?? CivilEngineerSettings.kDefaultMeasureLineB, 1f),
                LineWidth = math.clamp(math.select(CivilEngineerSettings.kDefaultMeasureLineWidth, lineWidth, math.isfinite(lineWidth)),
                    CivilEngineerSettings.kDefaultMeasureLineWidth * 0.1f, CivilEngineerSettings.kDefaultMeasureLineWidth * 3f),
                PointScale = math.clamp(Mod.Settings?.MeasurePointPercent ?? 100, 0, 300) / 100f,
                Zoom = ReadOverlayZoom(),
                HasPreview = m_HasPreview,
                ClosingPreview = m_ClosingPreview,
            };
            JobHandle drawDeps = JobHandle.CombineDependencies(inputDeps, overlayDeps, m_SegmentReader);
            JobHandle handle = job.Schedule(drawDeps);
            m_SegmentReader = handle;
            m_Overlay.AddBufferWriter(handle);
            return handle;
        }

        private OverlayZoom ReadOverlayZoom()
        {
            if (Mod.Settings?.MeasureGeometryScaleWithZoom != true) return default;
            Camera camera = m_Camera.activeCamera;
            if (camera == null || camera.orthographic) return default;
            Transform view = camera.transform;
            float3 position = (float3)view.position;
            float3 forward = (float3)view.forward;
            float projection = 2f * math.tan(math.radians(camera.fieldOfView) * 0.5f) / 1080f;
            if (!math.all(math.isfinite(position)) || !math.all(math.isfinite(forward))
                || !math.isfinite(projection) || projection <= 0f) return default;
            return new OverlayZoom { Position = position, Forward = forward, WorldPerPixelAtUnitDepth = projection };
        }

        private struct OverlayZoom
        {
            public float3 Position;
            public float3 Forward;
            public float WorldPerPixelAtUnitDepth;

            public readonly float Scale(float3 anchor, float baseline, float referencePixels)
            {
                if (WorldPerPixelAtUnitDepth <= 0f) return 1f;
                float depth = math.dot(Forward, anchor - Position);
                if (!math.isfinite(depth) || depth <= 80f) return 1f;
                float blend = math.smoothstep(80f, 260f, depth);
                float factor = referencePixels * WorldPerPixelAtUnitDepth * depth / baseline;
                return math.lerp(1f, math.clamp(factor, 1f, 12f), blend);
            }

            public readonly float RingScale(float3 anchor, float diameter)
            {
                if (WorldPerPixelAtUnitDepth <= 0f) return 1f;
                float depth = math.dot(Forward, anchor - Position);
                if (!math.isfinite(depth) || depth <= 0f) return 1f;
                // Target a readable 18 px diameter at reference resolution.
                // Cap growth so rings do not cover large areas at far zoom.
                return math.clamp(18f * WorldPerPixelAtUnitDepth * depth / diameter, 1f, 8f);
            }
        }

        private struct DrawMeasurementJob : IJob
        {
            public OverlayRenderSystem.Buffer Buffer;
            [ReadOnly] public NativeArray<float3> Points;
            public int PointCount;
            [ReadOnly] public NativeArray<MeasuredSegment> Segments;
            [ReadOnly] public NativeArray<float3> NearbyMarkers;
            public int NearbyMarkerCount;
            [ReadOnly] public NativeArray<MeasuredSegment> PreviewSegment;
            public float3 Preview;
            public float3 SnapTarget;
            public Color LineColor;
            public float LineWidth;
            public float PointScale;
            public OverlayZoom Zoom;
            public bool HasSnapTarget;
            public bool HasPreview;
            public bool ClosingPreview;

            private int m_RemainingExtraSolidLines;

            public void Execute()
            {
                // Keep pathological measurements bounded even across many followed edges.
                m_RemainingExtraSolidLines = 1024;
                Color gold = new(1f, 0.83f, 0.25f, 1f);
                float3 lift = new(0f, 0.3f, 0f);
                for (int i = 0; PointScale > 0f && i < NearbyMarkerCount; i++)
                {
                    float3 node = NearbyMarkers[i];
                    if (HasSnapTarget && math.distancesq(node, SnapTarget) < 0.0001f) continue;
                    if (PointCount > 0 && ClosingPreview && math.distancesq(node, Points[0]) < 0.0001f) continue;
                    DrawNodeRing(node + lift, LineColor);
                }
                for (int i = 0; i < Segments.Length; i++)
                    DrawSegment(Segments[i], lift, false);

                for (int i = 0; PointScale > 0f && i < PointCount; i++)
                    DrawPoint(i == 0 && ClosingPreview ? gold : LineColor, Points[i] + lift);

                if (HasPreview)
                    DrawSegment(PreviewSegment[0], lift, true);

                // A gold ring confirms an actual network snap; a gold dot
                // is a free point (or the polygon closure target).
                if (PointScale <= 0f) return;
                if (HasSnapTarget)
                    DrawNodeRing(SnapTarget + lift, gold);
                else if (HasPreview)
                    DrawPoint(gold, Preview + lift);
            }

            private void DrawPoint(Color color, float3 position)
            {
                Buffer.DrawCircle(color, position, kMarkerSize * PointScale * Zoom.Scale(position, kMarkerSize, 5f));
            }

            private float WidthAt(float3 position) =>
                LineWidth * Zoom.Scale(position, CivilEngineerSettings.kDefaultMeasureLineWidth, 3f);

            private void DrawNodeRing(float3 position, Color color)
            {
                // A dark rim gives the ring contrast without covering the point.
                Color clear = new(0f, 0f, 0f, 0f);
                const float diameter = 1.6f;
                float scale = PointScale * Zoom.RingScale(position, diameter);
                Buffer.DrawCircle(new Color(0.02f, 0.12f, 0.16f, 0.85f), clear, 0.32f * scale,
                    (OverlayRenderSystem.StyleFlags)0, default, position, diameter * scale);
                Buffer.DrawCircle(color, clear, 0.25f * scale,
                    (OverlayRenderSystem.StyleFlags)0, default, position + new float3(0f, 0.03f, 0f), 1.4f * scale);
            }

            // Bound overlay primitives even for very long measurements.
            private void DrawPattern(Bezier4x3 curve, bool dotted, int maxSections = 48)
            {
                float length = MathUtils.Length(curve);
                if (!math.isfinite(length) || length <= 0.01f) return;
                int count = (int)math.clamp(math.ceil(length / (dotted ? 3f : 6f)), 1f, (float)maxSections);
                float fraction = dotted ? 0.22f : 0.62f;
                for (int i = 0; i < count; i++)
                {
                    float3 a = MathUtils.Position(curve, (float)i / count);
                    float3 b = MathUtils.Position(curve, (i + fraction) / count);
                    Buffer.DrawLine(LineColor, new Line3.Segment(a, b), WidthAt((a + b) * 0.5f), cameraFacing: true);
                }
            }

            // The native absolute overlay fits a plane to the Bezier control points.
            // On a road with vertical curvature that plane can become a visible wall.
            // Match FitQuad's normal calculation and keep the native fast path for
            // ordinary curves. Do not project to terrain: bridges need their true Y.
            private static bool NeedsSolidCurveFallback(Bezier4x3 curve)
            {
                float3 chord = curve.d - curve.a;
                float chordLength = math.length(chord);
                if (chordLength <= 0.1f) return false;

                float3 direction = chord / chordLength;
                float3 first = math.cross(direction, curve.b - curve.a);
                float3 last = math.cross(direction, curve.d - curve.c);
                if (first.y < 0f) first = -first;
                if (last.y < 0f) last = -last;
                float3 normal = first + last;
                normal = math.lerp(new float3(0f, 1f, 0f), normal,
                    math.saturate(math.length(normal) / chordLength * 10f));

                // A plane normal more than 30 degrees from up is too tilted
                // for a thin road-centerline overlay.
                return math.lengthsq(normal.xz) > normal.y * normal.y / 3f;
            }

            private void DrawSolidCurve(Bezier4x3 curve)
            {
                if (!NeedsSolidCurveFallback(curve))
                {
                    Buffer.DrawCurve(LineColor, curve, WidthAt(MathUtils.Position(curve, 0.5f)));
                    return;
                }

                // Sample the original 3D curve; only rendering is approximated.
                // Bound the chord interpolation error using the cubic's second
                // derivative, with a hard cap on primitives per affected curve.
                const float kChordTolerance = 0.075f;
                const int kMaxSections = 32;
                float3 first = curve.b - curve.a;
                float3 middle = curve.c - curve.b;
                float3 last = curve.d - curve.c;
                float curvature = math.max(math.length(middle - first), math.length(last - middle));
                int count = (int)math.clamp(math.ceil(math.sqrt(curvature * 0.75f / kChordTolerance)),
                    2f, (float)kMaxSections);
                // Always retain at least a midpoint; limit extra detail across this job.
                count = math.min(count, 2 + m_RemainingExtraSolidLines);
                m_RemainingExtraSolidLines -= count - 2;
                float3 a = curve.a;
                for (int i = 1; i <= count; i++)
                {
                    float3 b = i == count ? curve.d : MathUtils.Position(curve, (float)i / count);
                    Buffer.DrawLine(LineColor, new Line3.Segment(a, b),
                        WidthAt((a + b) * 0.5f), cameraFacing: true);
                    a = b;
                }
            }

            private void DrawSegment(MeasuredSegment segment, float3 lift, bool preview)
            {
                if (segment.Chain.Length > 0)
                {
                    for (int i = 0; i < segment.Chain.Length; i++)
                    {
                        Bezier4x3 part = segment.Chain[i];
                        part.a += lift;
                        part.b += lift;
                        part.c += lift;
                        part.d += lift;
                        if (preview) DrawPattern(part, true, math.max(1, 48 / segment.Chain.Length));
                        else DrawSolidCurve(part);
                    }
                }
                else if (segment.Curved)
                {
                    Bezier4x3 curve = segment.Curve;
                    curve.a += lift;
                    curve.b += lift;
                    curve.c += lift;
                    curve.d += lift;
                    if (preview) DrawPattern(curve, true);
                    else DrawSolidCurve(curve);
                }
                else
                {
                    Line3.Segment line = new(segment.Curve.a + lift, segment.Curve.d + lift);
                    if (preview || segment.IsFallback)
                    {
                        Bezier4x3 curve = segment.Curve;
                        curve.a += lift;
                        curve.b += lift;
                        curve.c += lift;
                        curve.d += lift;
                        DrawPattern(curve, preview);
                    }
                    else Buffer.DrawLine(LineColor, line, WidthAt((line.a + line.b) * 0.5f), cameraFacing: true);
                }
            }
        }
    }
}
