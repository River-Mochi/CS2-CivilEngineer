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
            AddBinding(new TriggerBinding(Mod.ModId, "CloseMeasureArea", () => { if (m_RoadMeasurementToolSystem?.activeTool == m_MeasureTool) m_MeasureTool.CloseArea(); }));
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
                default: return;
            }
            Mod.Settings.ApplyAndSave();
        }

        private void StartMeasure()
        {
            if (!Handoff.Acquired || Mod.Settings == null || m_RoadMeasurementToolSystem == null
                || m_RoadMeasurementToolSystem.actionMode != GameMode.Game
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
                    "|", m_MeasureTool.ElevationChange.ToString("F3", CultureInfo.InvariantCulture));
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
            }
            UpdateIfChanged(m_MeasureLabels, active ? ReadMeasureLabels() : string.Empty);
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
            for (int i = m_MeasureTool.SegmentCount - 1; i >= 0 && positions.Count < MeasureToolSystem.MaxPoints; i--)
            {
                m_MeasureTool.GetSegment(i, out float3 a, out float3 b);
                float distance = math.distance(a.xz, b.xz);
                if (math.distancesq(a, b) < 0.0001f) continue;
                float slope = distance > 0.01f ? 100f * (b.y - a.y) / distance : float.NaN;
                UnityEngine.Vector3 point = camera.WorldToViewportPoint((UnityEngine.Vector3)((a + b) * 0.5f + new float3(0f, 0.3f, 0f)));
                if (!math.isfinite(point.x) || !math.isfinite(point.y) || !math.isfinite(point.z) || point.z <= 0f || point.x < 0.02f || point.x > 0.98f || point.y < 0.02f || point.y > 0.98f) continue;
                float2 screen = new(point.x, 1f - point.y);
                if (!positions.TryAdd(screen)) continue;
                if (m_MeasureLabelText.Length > 0) m_MeasureLabelText.Append(';');
                m_MeasureLabelText.Append(i).Append('|')
                    .Append(screen.x.ToString("F4", CultureInfo.InvariantCulture)).Append('|')
                    .Append(screen.y.ToString("F4", CultureInfo.InvariantCulture)).Append('|')
                    .Append(distance.ToString("F2", CultureInfo.InvariantCulture)).Append('|')
                    .Append(math.isfinite(slope) ? slope.ToString("F1", CultureInfo.InvariantCulture) : "NaN");
            }
            return m_MeasureLabelText.ToString();
        }

        private struct FixedLabelPositions
        {
            private Unity.Collections.FixedList512Bytes<float2> m_Positions;
            internal int Count => m_Positions.Length;
            internal bool TryAdd(float2 candidate)
            {
                for (int i = 0; i < m_Positions.Length; i++)
                {
                    float2 delta = math.abs(m_Positions[i] - candidate);
                    if (delta.x < 0.055f && delta.y < 0.035f) return false;
                }
                m_Positions.Add(candidate);
                return true;
            }
        }
    }
}
