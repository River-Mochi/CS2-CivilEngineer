// <copyright file="EngineerToolkitUISystem.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// Purpose: Connect game tools, hotkeys and UI bindings.

namespace EngineerToolkit.UI
{
    using System;
    using System.Collections.Generic;
    using Colossal.UI.Binding;
    using CS2Shared.RiverMochi;
    using Game.Input;
    using Game.Tools;
    using Game.UI;
    using EngineerToolkit.Systems;

    public partial class EngineerToolkitUISystem : UISystemBase
    {
        private ToolSystem? m_RoadMeasurementToolSystem;
        private ValueBinding<bool> m_FilterBinding = null!;
        private ValueBinding<bool> m_StyleBinding = null!;
        private ValueBinding<bool> m_ReadyBinding = null!;
        private ValueBinding<int> m_LauncherLocationBinding = null!;
        private ValueBinding<int> m_MeasurementSystemBinding = null!;
        private ProxyAction? m_OpenAction;
        private ProxyAction? m_FilterAction;
        private ProxyAction? m_EyeAction;
        private ProxyAction? m_SmoothGlideAction;

        protected override void OnCreate()
        {
            base.OnCreate();
            m_RoadMeasurementToolSystem = World.GetOrCreateSystemManaged<ToolSystem>();
            RegisterRoadEngineerBindings();
            m_FilterBinding = AddValueBinding("RoadAngleTooltipsHidden", false);
            m_StyleBinding = AddValueBinding("RoadMeasurementStyleActive", false);
            m_ReadyBinding = AddValueBinding("RoadEngineerReady", false);
            m_LauncherLocationBinding = AddValueBinding("LauncherLocation", EngineerToolkitSettings.kLauncherTopRight);
            m_MeasurementSystemBinding = AddValueBinding("MeasurementSystem", 0);
            AddBinding(new TriggerBinding(Mod.ModId, "TogglePanel", TogglePanel));
            AddBinding(new TriggerBinding(Mod.ModId, "ToggleRoadAngleTooltips", ToggleRoadAngleTooltips));
            AddBinding(new TriggerBinding<string>(Mod.ModId, "ReportUIStatus",
                status => LogUtils.Info(() => $"{Mod.ModTag} UI: {status}")));
        }

        protected override void OnUpdate()
        {
            // Fail closed when paired HC is absent or its ownership API is unavailable.
            if (Mod.Settings == null || (!Handoff.Acquired
                && !Handoff.TryAcquire(IsClutterEnabled, ToggleRoadAngleTooltips, ToggleEngineeringSettings, IsPanelVisible)))
                return;
            UpdateIfChanged(m_ReadyBinding, true);
            UpdateIfChanged(m_LauncherLocationBinding, Mod.Settings.LauncherLocation);
            UpdateIfChanged(m_MeasurementSystemBinding, Mod.Settings.MeasurementSystem);
            UpdateIfChanged(m_FilterBinding, IsClutterEnabled());
            UpdateIfChanged(m_StyleBinding, RoadAngleTooltipFilterSystem.IsEligibleTool(m_RoadMeasurementToolSystem));
            UpdateRoadEngineer();
            m_OpenAction = EnsureActionEnabled(m_OpenAction, Mod.kTogglePanelActionName);
            m_FilterAction = EnsureActionEnabled(m_FilterAction, Mod.kToggleRoadAngleTooltipsActionName);
            m_EyeAction = EnsureActionEnabled(m_EyeAction, Mod.kToggleRoadLabelsActionName);
            m_SmoothGlideAction = EnsureActionEnabled(m_SmoothGlideAction, Mod.kToggleSmoothGlideActionName);
            if (m_OpenAction?.WasReleasedThisFrame() == true) TogglePanel();
            if (m_FilterAction?.WasReleasedThisFrame() == true) ToggleRoadAngleTooltips();
            if (m_EyeAction?.WasReleasedThisFrame() == true) ToggleRoadLabels();
            if (m_SmoothGlideAction?.WasReleasedThisFrame() == true) ToggleSmoothGlide();
        }

        private void ToggleSmoothGlide()
        {
            EngineerToolkitSettings? settings = Mod.Settings;
            if (settings == null || !Handoff.Acquired) return;
            SetRoadSmoothRecovery(!settings.RoadSmoothRecovery);
        }

        private bool IsPanelVisible() => m_RoadEngineerActive.value || m_RoadEngineerSettingsPinned;

        private void ToggleEngineeringSettings()
        {
            if (!Handoff.Acquired || Mod.Settings == null) return;
            if (IsPanelVisible() && m_RoadEngineerSettingsOpen) CloseRoadEngineer();
            else OpenRoadEngineerSettings();
        }

        private void TogglePanel()
        {
            if (!Handoff.Acquired || Mod.Settings == null) return;
            if (m_RoadEngineerSettingsPinned || m_RoadEngineerActive.value)
            {
                CloseRoadEngineer();
                return;
            }
            m_RoadEngineerDismissed = false;
            m_RoadEngineerSettingsPinned = true;
            SetRoadEngineerSettingsOpen(Mod.Settings.RoadEngineerExpandSettings);
        }

        protected override void OnDestroy()
        {
            Handoff.Release();
            base.OnDestroy();
        }

        private static bool IsClutterEnabled() => Mod.Settings?.RoadAngleTooltipsHidden ?? false;

        private void ToggleRoadAngleTooltips()
        {
            EngineerToolkitSettings? settings = Mod.Settings;
            if (settings == null || !Handoff.Acquired) return;
            settings.RoadAngleTooltipsHidden = !settings.RoadAngleTooltipsHidden;
            settings.ApplyAndSave();
            UpdateIfChanged(m_FilterBinding, settings.RoadAngleTooltipsHidden);
        }

        private ValueBinding<T> AddValueBinding<T>(string name, T initialValue)
        {
            ValueBinding<T> binding = new(Mod.ModId, name, initialValue);
            AddBinding(binding);
            return binding;
        }

        private static void UpdateIfChanged<T>(ValueBinding<T> binding, T value)
        {
            if (!EqualityComparer<T>.Default.Equals(binding.value, value)) binding.Update(value);
        }

        private static bool ApproxEqual(float a, float b) => Math.Abs(a - b) < 0.0005f;
        private static float Clamp01(float value) => Math.Max(0f, Math.Min(1f, value));

        private static ProxyAction? EnsureActionEnabled(ProxyAction? action, string name)
        {
            try
            {
                action ??= Mod.Settings?.GetAction(name);
                if (action != null && !action.shouldBeEnabled) action.shouldBeEnabled = true;
                return action;
            }
            catch (Exception ex)
            {
                LogUtils.WarnOnce("missing-keybind-" + name,
                    () => $"{Mod.ModTag} Keybinding '{name}' unavailable: {ex.Message}", ex);
                return null;
            }
        }
    }
}
