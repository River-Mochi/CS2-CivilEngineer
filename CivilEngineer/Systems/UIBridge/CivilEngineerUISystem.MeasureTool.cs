// <copyright file="CivilEngineerUISystem.MeasureTool.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

namespace CivilEngineer.UI
{
    using System.Globalization;
    using System.Text;
    using CivilEngineer.Systems;
    using Colossal.UI.Binding;
    using Game;
    using Unity.Mathematics;

    public partial class CivilEngineerUISystem
    {
        private MeasureToolSystem m_MeasureTool = null!;
        private Game.Rendering.CameraUpdateSystem m_MeasureCamera = null!;
        private ValueBinding<bool> m_MeasureActive = null!;
        private ValueBinding<int> m_MeasureState = null!;
        private ValueBinding<string> m_MeasureDistance = null!;
        private ValueBinding<string> m_MeasureLabels = null!;
        private ValueBinding<int> m_MeasurePointCount = null!;
        private ValueBinding<bool> m_MeasureClosed = null!;
        private ValueBinding<string> m_MeasureArea = null!;
        private ValueBinding<bool> m_MeasureSurface = null!;
        private ValueBinding<bool> m_MeasureSnapNodes = null!;
        private ValueBinding<bool> m_MeasureSegmentSlopes = null!;
        private ValueBinding<bool> m_MeasureLabelBackground = null!;
        private ValueBinding<bool> m_MeasureLiveAngle = null!;
        private ValueBinding<string> m_MeasureAngle = null!;
        private readonly StringBuilder m_MeasureLabelText = new(1024);

        private void RegisterMeasureBindings()
        {
            m_MeasureTool = World.GetOrCreateSystemManaged<MeasureToolSystem>();
            m_MeasureCamera = World.GetOrCreateSystemManaged<Game.Rendering.CameraUpdateSystem>();
            m_MeasureActive = AddValueBinding("MeasureActive", false);
            m_MeasureState = AddValueBinding("MeasureState", 0);
            m_MeasureDistance = AddValueBinding("MeasureDistance", string.Empty);
            m_MeasureLabels = AddValueBinding("MeasureLabels", string.Empty);
            m_MeasurePointCount = AddValueBinding("MeasurePointCount", 0);
            AddValueBinding("MeasureMaxPoints", MeasureToolSystem.MaxPoints);
            m_MeasureClosed = AddValueBinding("MeasureClosed", false);
            m_MeasureArea = AddValueBinding("MeasureArea", string.Empty);
            m_MeasureSurface = AddValueBinding("MeasureSurface", Mod.Settings?.MeasureSurface ?? true);
            m_MeasureSnapNodes = AddValueBinding("MeasureSnapNodes", Mod.Settings?.MeasureSnapNodes ?? true);
            m_MeasureSegmentSlopes = AddValueBinding("MeasureSegmentSlopes", Mod.Settings?.MeasureSegmentSlopes ?? false);
            m_MeasureLabelBackground = AddValueBinding("MeasureLabelBackground", Mod.Settings?.MeasureLabelBackground ?? false);
            m_MeasureLiveAngle = AddValueBinding("MeasureLiveAngle", Mod.Settings?.MeasureLiveAngle ?? false);
            m_MeasureAngle = AddValueBinding("MeasureAngle", string.Empty);
            AddBinding(new TriggerBinding<int>(Mod.ModId, "ToggleMeasureOption", ToggleMeasureOption));
            AddBinding(new TriggerBinding(Mod.ModId, "FinishMeasure", () => { if (m_RoadMeasurementToolSystem?.activeTool == m_MeasureTool) m_MeasureTool.Finish(); }));
            AddBinding(new TriggerBinding(Mod.ModId, "UndoMeasure", () => { if (m_RoadMeasurementToolSystem?.activeTool == m_MeasureTool) m_MeasureTool.Undo(); }));
            AddBinding(new TriggerBinding(Mod.ModId, "StartMeasure", StartMeasure));
            AddBinding(new TriggerBinding(Mod.ModId, "ClearMeasure", ClearMeasure));
            AddBinding(new TriggerBinding(Mod.ModId, "ExitMeasure", ExitMeasure));
            AddBinding(new TriggerBinding(Mod.ModId, "ReturnToStats", ReturnToStats));
        }

        private void ToggleMeasureOption(int option)
        {
            if (Mod.Settings == null || m_RoadMeasurementToolSystem?.activeTool != m_MeasureTool) return;
            switch (option)
            {
                case 0: Mod.Settings.MeasureSurface = !Mod.Settings.MeasureSurface; break;
                case 1: Mod.Settings.MeasureSnapNodes = !Mod.Settings.MeasureSnapNodes; break;
                case 2: Mod.Settings.MeasureSegmentSlopes = !Mod.Settings.MeasureSegmentSlopes; break;
                case 3: Mod.Settings.MeasureLabelBackground = !Mod.Settings.MeasureLabelBackground; break;
                case 4: Mod.Settings.MeasureLiveAngle = !Mod.Settings.MeasureLiveAngle; break;
                default: return;
            }
            Mod.Settings.ApplyAndSave();
        }

        private void StartMeasure()
        {
            if (!Handoff.Acquired || Mod.Settings == null || m_RoadMeasurementToolSystem == null
                || (m_RoadMeasurementToolSystem.actionMode & GameMode.GameOrEditor) == 0
                || m_RoadMeasurementToolSystem.activeTool == m_MeasureTool) return;
            m_MeasureTool.Clear();
            m_RoadMeasurementToolSystem.activeTool = m_MeasureTool;
        }

        private void ClearMeasure()
        {
            if (m_RoadMeasurementToolSystem?.activeTool == m_MeasureTool)
                m_MeasureTool.Clear();
        }

        private void ExitMeasure()
        {
            if (m_RoadMeasurementToolSystem?.activeTool != m_MeasureTool) return;
            m_MeasureTool.Exit();
            CloseRoadEngineer();
        }

        private void ReturnToStats()
        {
            if (m_RoadMeasurementToolSystem?.activeTool != m_MeasureTool) return;
            m_MeasureTool.Exit();
            // Explicit return keeps Stats available even with the default tool active.
            m_RoadEngineerWasInRoadTool = false;
            m_RoadEngineerDismissed = false;
            m_RoadEngineerSettingsPinned = true;
            SetRoadEngineerSettingsOpen(false);
        }

        private void UpdateMeasureBindings()
        {
            bool active = m_RoadMeasurementToolSystem?.activeTool == m_MeasureTool;
            UpdateIfChanged(m_MeasureActive, active);
            UpdateIfChanged(m_MeasureState, active ? m_MeasureTool.State : 0);
            string snapshot = string.Empty;
            if (active && m_MeasureTool.HasDistance)
            {
                snapshot = string.Concat(m_MeasureTool.Horizontal.ToString("F3", CultureInfo.InvariantCulture),
                    "|", m_MeasureTool.Direct.ToString("F3", CultureInfo.InvariantCulture),
                    "|", (m_MeasureTool.Closed ? m_MeasureTool.ElevationRange : m_MeasureTool.ElevationChange).ToString("F3", CultureInfo.InvariantCulture));
            }
            UpdateIfChanged(m_MeasureDistance, snapshot);
            UpdateIfChanged(m_MeasurePointCount, active ? m_MeasureTool.PointCount : 0);
            UpdateIfChanged(m_MeasureClosed, active && m_MeasureTool.Closed);
            UpdateIfChanged(m_MeasureArea, active && m_MeasureTool.Closed && m_MeasureTool.Area >= 0f
                ? m_MeasureTool.Area.ToString("F2", CultureInfo.InvariantCulture) : string.Empty);
            if (active && Mod.Settings != null)
            {
                UpdateIfChanged(m_MeasureSurface, Mod.Settings.MeasureSurface);
                UpdateIfChanged(m_MeasureSnapNodes, Mod.Settings.MeasureSnapNodes);
                UpdateIfChanged(m_MeasureSegmentSlopes, Mod.Settings.MeasureSegmentSlopes);
                UpdateIfChanged(m_MeasureLabelBackground, Mod.Settings.MeasureLabelBackground);
                UpdateIfChanged(m_MeasureLiveAngle, Mod.Settings.MeasureLiveAngle);
            }
            UpdateIfChanged(m_MeasureLabels, active ? ReadMeasureLabels() : string.Empty);
            UpdateIfChanged(m_MeasureAngle, active && Mod.Settings?.MeasureLiveAngle == true ? ReadMeasureAngle() : string.Empty);
        }

        private string ReadMeasureAngle()
        {
            if (m_MeasureTool.PointCount < 2 || !m_MeasureTool.HasPreview || m_MeasureTool.Closed)
                return string.Empty;
            float3 pivot = m_MeasureTool.GetPoint(m_MeasureTool.PointCount - 1);
            float2 previous = m_MeasureTool.GetPoint(m_MeasureTool.PointCount - 2).xz - pivot.xz;
            float2 next = m_MeasureTool.LastPoint.xz - pivot.xz;
            float lengths = math.length(previous) * math.length(next);
            if (lengths < 0.0001f) return string.Empty;
            float angle = math.degrees(math.acos(math.clamp(math.dot(previous, next) / lengths, -1f, 1f)));
            UnityEngine.Camera camera = m_MeasureCamera.activeCamera;
            if (camera == null) camera = UnityEngine.Camera.main;
            if (camera == null) return string.Empty;
            UnityEngine.Vector3 projected = camera.WorldToViewportPoint((UnityEngine.Vector3)(pivot + new float3(0f, 0.3f, 0f)));
            if (!math.isfinite(projected.x) || !math.isfinite(projected.y) || projected.z <= 0f
                || projected.x < 0.04f || projected.x > 0.96f || projected.y < 0.04f || projected.y > 0.96f)
                return string.Empty;
            return string.Concat(projected.x.ToString("F4", CultureInfo.InvariantCulture), "|",
                (1f - projected.y).ToString("F4", CultureInfo.InvariantCulture), "|",
                angle.ToString("F0", CultureInfo.InvariantCulture));
        }
        // Project only the most recent visible segments, with a screen-space
        // separation check to keep densely placed points readable and UI bounded.
        private string ReadMeasureLabels()
        {
            UnityEngine.Camera camera = m_MeasureCamera.activeCamera;
            if (camera == null) camera = UnityEngine.Camera.main;
            if (camera == null || !m_MeasureTool.HasDistance) return string.Empty;
            FixedLabelPositions positions = default;
            m_MeasureLabelText.Clear();
            // The area label gets first choice of space; segment labels yield to it.
            if (m_MeasureTool.Closed && m_MeasureTool.Area >= 0f
                && TryGetAreaLabelPosition(camera, out float2 areaPosition))
            {
                positions.ReserveArea(areaPosition);
                AppendMeasureLabel(-1, areaPosition, m_MeasureTool.Area, float.NaN);
            }
            for (int i = m_MeasureTool.SegmentCount - 1; i >= 0 && positions.Count < MeasureToolSystem.MaxPoints + 1; i--)
            {
                m_MeasureTool.GetSegment(i, out float3 a, out float3 b);
                float distance = math.distance(a.xz, b.xz);
                if (math.distancesq(a, b) < 0.0001f) continue;
                float slope = distance > 0.01f ? 100f * (b.y - a.y) / distance : float.NaN;
                UnityEngine.Vector3 point = camera.WorldToViewportPoint((UnityEngine.Vector3)((a + b) * 0.5f + new float3(0f, 0.3f, 0f)));
                if (!math.isfinite(point.x) || !math.isfinite(point.y) || !math.isfinite(point.z) || point.z <= 0f || point.x < 0.02f || point.x > 0.98f || point.y < 0.02f || point.y > 0.98f) continue;
                float2 screen = new(point.x, 1f - point.y);
                if (!positions.TryAdd(screen)) continue;
                AppendMeasureLabel(i, screen, distance, slope);
            }
            return m_MeasureLabelText.ToString();
        }

        private void AppendMeasureLabel(int id, float2 screen, float value, float slope)
        {
            if (m_MeasureLabelText.Length > 0) m_MeasureLabelText.Append(';');
            m_MeasureLabelText.Append(id).Append('|')
                .Append(screen.x.ToString("F4", CultureInfo.InvariantCulture)).Append('|')
                .Append(screen.y.ToString("F4", CultureInfo.InvariantCulture)).Append('|')
                .Append(value.ToString("F2", CultureInfo.InvariantCulture)).Append('|')
                .Append(math.isfinite(slope) ? slope.ToString("F1", CultureInfo.InvariantCulture) : "NaN");
        }

        // Compute the visual centroid of the projected polygon, rather than
        // the mean of its points. Concave shapes may have an exterior centroid.
        private bool TryGetAreaLabelPosition(UnityEngine.Camera camera, out float2 screen)
        {
            screen = default;
            Unity.Collections.FixedList512Bytes<float2> polygon = default;
            float2 low = new(float.PositiveInfinity);
            float2 high = new(float.NegativeInfinity);
            for (int i = 0; i < m_MeasureTool.PointCount; i++)
            {
                UnityEngine.Vector3 point = camera.WorldToViewportPoint((UnityEngine.Vector3)m_MeasureTool.GetPoint(i));
                if (!math.isfinite(point.x) || !math.isfinite(point.y) || !math.isfinite(point.z) || point.z <= 0f)
                    return false;
                float2 vertex = new(point.x, 1f - point.y);
                polygon.Add(vertex);
                low = math.min(low, vertex);
                high = math.max(high, vertex);
            }
            if (polygon.Length < 3 || high.x < 0f || low.x > 1f || high.y < 0f || low.y > 1f)
                return false;

            double twiceArea = 0d;
            double xSum = 0d;
            double ySum = 0d;
            for (int i = 0; i < polygon.Length; i++)
            {
                float2 a = polygon[i];
                float2 b = polygon[(i + 1) % polygon.Length];
                double cross = (double)a.x * b.y - (double)b.x * a.y;
                twiceArea += cross;
                xSum += (a.x + b.x) * cross;
                ySum += (a.y + b.y) * cross;
            }
            if (System.Math.Abs(twiceArea) > 0.00000001d)
            {
                float2 centroid = new((float)(xSum / (3d * twiceArea)), (float)(ySum / (3d * twiceArea)));
                if (math.all(math.isfinite(centroid))
                    && centroid.x >= 0.09f && centroid.x <= 0.91f
                    && centroid.y >= 0.05f && centroid.y <= 0.95f
                    && IsInsideProjectedPolygon(polygon, centroid))
                {
                    screen = centroid;
                    return true;
                }
            }

            // When a centered label would be misleading or clipped, place it
            // above the polygon, or below it if there is no room above.
            float x = math.clamp((low.x + high.x) * 0.5f, 0.09f, 0.91f);
            float y = low.y - 0.035f;
            if (y < 0.05f) y = high.y + 0.035f;
            if (y < 0.05f || y > 0.95f) return false;
            screen = new float2(x, y);
            return true;
        }

        private static bool IsInsideProjectedPolygon(Unity.Collections.FixedList512Bytes<float2> polygon, float2 point)
        {
            bool inside = false;
            for (int i = 0; i < polygon.Length; i++)
            {
                float2 a = polygon[i];
                float2 b = polygon[(i + 1) % polygon.Length];
                if ((a.y > point.y) != (b.y > point.y)
                    && point.x < a.x + (b.x - a.x) * (point.y - a.y) / (b.y - a.y))
                    inside = !inside;
            }
            return inside;
        }

        private struct FixedLabelPositions
        {
            private Unity.Collections.FixedList512Bytes<float2> m_Positions;
            private bool m_HasArea;
            internal int Count => m_Positions.Length;
            internal void ReserveArea(float2 candidate)
            {
                m_HasArea = true;
                m_Positions.Add(candidate);
            }
            internal bool TryAdd(float2 candidate)
            {
                for (int i = 0; i < m_Positions.Length; i++)
                {
                    float2 delta = math.abs(m_Positions[i] - candidate);
                    if (m_HasArea && i == 0)
                    {
                        if (delta.x < 0.11f && delta.y < 0.055f) return false;
                    }
                    else if (delta.x < 0.055f && delta.y < 0.035f) return false;
                }
                m_Positions.Add(candidate);
                return true;
            }
        }
    }
}
