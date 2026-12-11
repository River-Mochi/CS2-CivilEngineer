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
    using CivilEngineer.Systems;
    using Colossal.UI.Binding;
    using Game;
    using Unity.Mathematics;

    public partial class CivilEngineerUISystem
    {
        private MeasureToolSystem m_MeasureTool = null!;
        private ValueBinding<bool> m_MeasureActive = null!;
        private ValueBinding<int> m_MeasureState = null!;
        private ValueBinding<string> m_MeasureDistance = null!;

        private void RegisterMeasureBindings()
        {
            m_MeasureTool = World.GetOrCreateSystemManaged<MeasureToolSystem>();
            m_MeasureActive = AddValueBinding("MeasureActive", false);
            m_MeasureState = AddValueBinding("MeasureState", 0);
            m_MeasureDistance = AddValueBinding("MeasureDistance", string.Empty);
            AddBinding(new TriggerBinding(Mod.ModId, "StartMeasure", StartMeasure));
            AddBinding(new TriggerBinding(Mod.ModId, "ClearMeasure", ClearMeasure));
            AddBinding(new TriggerBinding(Mod.ModId, "ExitMeasure", ExitMeasure));
            AddBinding(new TriggerBinding(Mod.ModId, "ReturnToStats", ReturnToStats));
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
                float3 delta = m_MeasureTool.Delta;
                snapshot = string.Concat(math.length(delta.xz).ToString("F3", CultureInfo.InvariantCulture),
                    "|", math.length(delta).ToString("F3", CultureInfo.InvariantCulture),
                    "|", delta.y.ToString("F3", CultureInfo.InvariantCulture));
            }
            UpdateIfChanged(m_MeasureDistance, snapshot);
        }
    }
}
