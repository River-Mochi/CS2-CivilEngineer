// <copyright file="CivilEngineerUISystem.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// Purpose: Connect game tools, hotkeys and UI bindings.

namespace CivilEngineer.UI
{
    using System;
    using System.Collections.Generic;
    using Colossal.UI.Binding;
    using CS2Shared.RiverMochi;
    using CivilEngineer.Systems;
    using Game.Input;
    using Game.Tools;
    using Game.UI;

    public partial class CivilEngineerUISystem : UISystemBase
    {
        private ToolSystem? m_RoadMeasurementToolSystem;
        private ValueBinding<bool> m_FilterBinding = null!;
        private ValueBinding<bool> m_StyleBinding = null!;
        private ValueBinding<bool> m_ReadyBinding = null!;
        private ValueBinding<int> m_LauncherLocationBinding = null!;
        private ValueBinding<int> m_MeasurementSystemBinding = null!;
        private RoadAngleTooltipFilterSystem? m_ConstructionCostSource;
        private ValueBinding<bool> m_ShowNetworkCostBinding = null!;
        private ValueBinding<int> m_ConstructionCostBinding = null!;
        private ValueBinding<bool> m_ConstructionCostUnaffordableBinding = null!;
        private Game.Rendering.RenderingSystem? m_MarkerRenderingSystem;
        private ValueBinding<bool> m_InvisibleNetworksBinding = null!;
        private ProxyAction? m_OpenAction;
        private ProxyAction? m_FilterAction;
        private ProxyAction? m_EyeAction;
        private ProxyAction? m_SmoothGlideAction;

        protected override void OnCreate()
        {
            base.OnCreate();
            m_RoadMeasurementToolSystem = World.GetOrCreateSystemManaged<ToolSystem>();
            RegisterRoadEngineerBindings();
            RegisterRoadSpeedBindings();
            RegisterMeasureBindings();
            m_FilterBinding = AddValueBinding("RoadAngleTooltipsHidden", false);
            m_StyleBinding = AddValueBinding("RoadMeasurementStyleActive", false);
            m_ReadyBinding = AddValueBinding("RoadEngineerReady", false);
            m_LauncherLocationBinding = AddValueBinding("LauncherLocation", CivilEngineerSettings.kLauncherTopRight);
            m_MeasurementSystemBinding = AddValueBinding("MeasurementSystem", 0);
            m_ConstructionCostSource = World.GetExistingSystemManaged<RoadAngleTooltipFilterSystem>();
            m_ShowNetworkCostBinding = AddValueBinding("ShowNetworkCost", false);
            m_ConstructionCostBinding = AddValueBinding("NetworkConstructionCost", -1);
            m_ConstructionCostUnaffordableBinding = AddValueBinding("NetworkCostUnaffordable", false);
            m_MarkerRenderingSystem = World.GetOrCreateSystemManaged<Game.Rendering.RenderingSystem>();
            m_InvisibleNetworksBinding = AddValueBinding("InvisibleNetworksVisible", m_MarkerRenderingSystem.markersVisible);
            AddBinding(new TriggerBinding<bool>(Mod.ModId, "SetInvisibleNetworksVisible", SetInvisibleNetworksVisible));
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
            // Read the shared game flag; ASL, ToggleMarkers and vanilla debug
            // controls can change it too. Never force a saved preference over it.
            UpdateIfChanged(m_InvisibleNetworksBinding, m_MarkerRenderingSystem?.markersVisible == true);
            UpdateRoadEngineer();
            UpdateRoadSpeed();
            UpdateMeasureBindings();
            bool showCost = Mod.Settings.ShowNetworkCost;
            bool costActive = showCost && RoadAngleTooltipFilterSystem.IsEligibleTool(m_RoadMeasurementToolSystem);
            UpdateIfChanged(m_ShowNetworkCostBinding, showCost);
            UpdateIfChanged(m_ConstructionCostBinding, costActive ? m_ConstructionCostSource?.CurrentConstructionCost ?? -1 : -1);
            UpdateIfChanged(m_ConstructionCostUnaffordableBinding, costActive && m_ConstructionCostSource?.ConstructionCostUnaffordable == true);
            m_OpenAction = EnsureActionEnabled(m_OpenAction, Mod.kTogglePanelActionName);
            m_FilterAction = EnsureActionEnabled(m_FilterAction, Mod.kToggleRoadAngleTooltipsActionName);
            m_EyeAction = EnsureActionEnabled(m_EyeAction, Mod.kToggleRoadLabelsActionName);
            m_SmoothGlideAction = EnsureActionEnabled(m_SmoothGlideAction, Mod.kToggleSmoothGlideActionName);
            if (m_OpenAction?.WasReleasedThisFrame() == true) TogglePanel();
            if (m_FilterAction?.WasReleasedThisFrame() == true) ToggleRoadAngleTooltips();
            if (m_EyeAction?.WasReleasedThisFrame() == true) ToggleRoadLabels();
            if (m_SmoothGlideAction?.WasReleasedThisFrame() == true) ToggleSmoothGlide();
        }

        private void SetInvisibleNetworksVisible(bool visible)
        {
            if (!Handoff.Acquired || Mod.Settings == null || m_MarkerRenderingSystem == null) return;

            // Explicit player action only. No scan or modification of networks.
            m_MarkerRenderingSystem.markersVisible = visible;
            UpdateIfChanged(m_InvisibleNetworksBinding, m_MarkerRenderingSystem.markersVisible);
        }

        private void ToggleSmoothGlide()
        {
            CivilEngineerSettings? settings = Mod.Settings;
            if (settings == null || !Handoff.Acquired) return;
            SetRoadSmoothRecovery(!settings.RoadSmoothRecovery);
        }

        private bool IsPanelVisible() => m_MeasurePanelRequested || m_RoadEngineerActive.value || m_RoadEngineerSettingsPinned;

        private void ToggleEngineeringSettings()
        {
            if (!Handoff.Acquired || Mod.Settings == null) return;
            if (m_MeasurePanelRequested) ExitMeasure();
            else if (m_RoadMeasurementToolSystem?.activeTool == m_MeasureTool) OpenMeasure();
            else if (IsPanelVisible() && m_RoadEngineerSettingsOpen) CloseRoadEngineer();
            else OpenRoadEngineerSettings();
        }

        private void TogglePanel()
        {
            if (!Handoff.Acquired || Mod.Settings == null) return;
            if (m_MeasurePanelRequested)
            {
                ExitMeasure();
                return;
            }
            if (m_RoadMeasurementToolSystem?.activeTool == m_MeasureTool
                || m_RoadMeasurementToolSystem?.activeTool is AreaToolSystem)
            {
                OpenMeasure();
                return;
            }
            if (m_RoadEngineerSettingsPinned || m_RoadEngineerActive.value)
            {
                CloseRoadEngineer();
                return;
            }
            m_RoadEngineerDismissed = false;
            m_RoadEngineerSettingsPinned = true;
            SetRoadEngineerSettingsOpen(Mod.Settings.RoadEngineerExpandSettings);
        }

        protected override void OnGamePreload(Colossal.Serialization.Entities.Purpose purpose, Game.GameMode mode)
        {
            m_MeasurePanelRequested = false;
            m_PendingArea = Unity.Entities.Entity.Null;
            m_PendingAreaReading = m_ConfirmedAreaReading = string.Empty;
            base.OnGamePreload(purpose, mode);
        }

        protected override void OnDestroy()
        {
            Handoff.Release();
            base.OnDestroy();
        }

        private static bool IsClutterEnabled() => Mod.Settings?.RoadAngleTooltipsHidden ?? false;

        private void ToggleRoadAngleTooltips()
        {
            CivilEngineerSettings? settings = Mod.Settings;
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
