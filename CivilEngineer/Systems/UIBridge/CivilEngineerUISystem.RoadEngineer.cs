// <copyright file="CivilEngineerUISystem.RoadEngineer.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// Purpose: Publish engineering measurements and handle panel settings.

namespace CivilEngineer.UI
{
    using System.Globalization;
    using Colossal.Mathematics;
    using Colossal.UI.Binding;
    using Game.Input;
    using Game.Prefabs;
    using Game.Simulation;
    using Game.Tools;
    using CivilEngineer.Systems;
    using Unity.Collections;
    using Unity.Entities;
    using Unity.Mathematics;

    public partial class CivilEngineerUISystem
    {
        private EntityQuery m_RoadEngineerQuery;
        private EntityQuery m_RoadEngineerSlopeEdgeQuery;
        private EntityQuery m_RoadEngineerTrackLaneQuery;
        private TerrainSystem? m_RoadEngineerTerrain;
        private PrefabSystem? m_RoadEngineerPrefabs;
        private ValueBinding<bool> m_RoadEngineerMatchHC = null!;
        private ValueBinding<bool> m_RoadEngineerActive = null!;
        private ValueBinding<float> m_RoadSelectedSlopeLimit = null!;
        private ValueBinding<string> m_RoadEngineerCourse = null!;
        private ValueBinding<string> m_RoadEngineeringAdvice = null!;
        private ValueBinding<int> m_EngineeringProfile = null!;
        private ValueBinding<float> m_RoadBadgeR = null!;
        private ValueBinding<float> m_RoadBadgeG = null!;
        private ValueBinding<float> m_RoadBadgeB = null!;
        private ValueBinding<float> m_RoadBadgeA = null!;
        private ValueBinding<bool> m_RoadBadgeNativeBackground = null!;
        private ValueBinding<bool> m_RoadBadgeCustomText = null!;
        private ValueBinding<float> m_RoadBadgeTextR = null!;
        private ValueBinding<float> m_RoadBadgeTextG = null!;
        private ValueBinding<float> m_RoadBadgeTextB = null!;
        private ValueBinding<bool> m_RoadEngineerEnabled = null!;
        private ValueBinding<bool> m_RoadEngineerSettingsOpenBinding = null!;
        private ValueBinding<bool> m_RoadEngineerFullView = null!;
        private ValueBinding<bool> m_RoadEngineerSettingsPinnedBinding = null!;
        private bool m_RoadEngineerSettingsOpen;
        private bool m_RoadEngineerSettingsPinned;
        private bool m_RoadEngineerDismissed;
        private bool m_RoadEngineerWasInRoadTool;
        private ValueBinding<int> m_RoadEngineerPanelOpacity = null!;
        private ValueBinding<bool> m_RoadEngineerUnits = null!;
        private ValueBinding<int> m_RoadDistanceDecimals = null!;
        private ValueBinding<int> m_RoadAngleDecimals = null!;
        private ValueBinding<bool> m_RoadPreciseFloatingLabels = null!;
        private ValueBinding<int> m_RoadLabelFontPercent = null!;
        private ValueBinding<bool> m_RoadEngineerPositionSet = null!;
        private ValueBinding<int> m_RoadEngineerOffsetX = null!;
        private ValueBinding<int> m_RoadEngineerOffsetY = null!;
        private float m_RoadEngineerNextRead;
        private ValueBinding<bool> m_RoadSmoothRecovery = null!;
        private ValueBinding<bool> m_RoadLabelBold = null!;
        private ValueBinding<bool> m_RoadQuadrantBearing = null!;
        private ValueBinding<bool> m_RoadLabelsHidden = null!;
        private ValueBinding<bool> m_RoadCustomPresetAvailable = null!;
        private ValueBinding<int> m_RoadPresetFeedback = null!;
        private ValueBinding<bool> m_RoadAutomaticPresetBackupAvailable = null!;

        private void RegisterRoadEngineerBindings()
        {
            m_RoadEngineerTerrain = World.GetOrCreateSystemManaged<TerrainSystem>();
            RegisterClearanceBinding();
            m_RoadEngineerPrefabs = World.GetOrCreateSystemManaged<PrefabSystem>();
            m_RoadEngineerMatchHC = AddValueBinding("RoadEngineerMatchHC", Mod.Settings?.RoadEngineerMatchHC ?? false);
            m_RoadEngineerPanelOpacity = AddValueBinding("RoadEngineerPanelOpacity", Mod.Settings?.RoadEngineerPanelOpacity ?? 80);
            m_RoadEngineerQuery = GetEntityQuery(ComponentType.ReadOnly<CreationDefinition>(),
                ComponentType.ReadOnly<NetCourse>());
            m_RoadEngineerSlopeEdgeQuery = GetEntityQuery(ComponentType.ReadOnly<Temp>(),
                ComponentType.ReadOnly<Game.Net.Edge>(), ComponentType.ReadOnly<Game.Net.EdgeGeometry>(),
                ComponentType.ReadOnly<Game.Net.Curve>(), ComponentType.ReadOnly<PrefabRef>(),
                ComponentType.Exclude<Game.Common.Deleted>());
            m_RoadEngineerTrackLaneQuery = GetEntityQuery(ComponentType.ReadOnly<Temp>(),
                ComponentType.ReadOnly<Game.Common.Owner>(), ComponentType.ReadOnly<Game.Net.Lane>(),
                ComponentType.ReadOnly<Game.Net.TrackLane>(), ComponentType.ReadOnly<Game.Net.Curve>(),
                ComponentType.ReadOnly<PrefabRef>(), ComponentType.Exclude<Game.Common.Deleted>());
            m_RoadEngineerActive = AddValueBinding("RoadEngineerActive", false);
            m_RoadSelectedSlopeLimit = AddValueBinding("RoadSelectedSlopeLimit", -1f);
            m_RoadEngineerCourse = AddValueBinding("RoadEngineerCourse", string.Empty);
            m_RoadEngineeringAdvice = AddValueBinding("RoadEngineeringAdvice", string.Empty);
            m_EngineeringProfile = AddValueBinding("EngineeringProfile", Mod.Settings?.EngineeringProfile ?? 0);
            AddBinding(new TriggerBinding<int>(Mod.ModId, "SetEngineeringProfile", SetEngineeringProfile));
            m_RoadBadgeR = AddValueBinding("RoadBadgeR", Mod.Settings?.RoadBadgeR ?? CivilEngineerSettings.kDefaultRoadBadgeR);
            m_RoadBadgeG = AddValueBinding("RoadBadgeG", Mod.Settings?.RoadBadgeG ?? CivilEngineerSettings.kDefaultRoadBadgeG);
            m_RoadBadgeB = AddValueBinding("RoadBadgeB", Mod.Settings?.RoadBadgeB ?? CivilEngineerSettings.kDefaultRoadBadgeB);
            m_RoadBadgeA = AddValueBinding("RoadBadgeA", Mod.Settings?.RoadBadgeA ?? 1f);
            m_RoadBadgeNativeBackground = AddValueBinding("RoadBadgeNativeBackground", Mod.Settings?.RoadBadgeNativeBackground ?? false);
            m_RoadBadgeCustomText = AddValueBinding("RoadBadgeCustomText", Mod.Settings?.RoadBadgeCustomText ?? true);
            m_RoadBadgeTextR = AddValueBinding("RoadBadgeTextR", Mod.Settings?.RoadBadgeTextR ?? 1f);
            m_RoadBadgeTextG = AddValueBinding("RoadBadgeTextG", Mod.Settings?.RoadBadgeTextG ?? 235f / 255f);
            m_RoadBadgeTextB = AddValueBinding("RoadBadgeTextB", Mod.Settings?.RoadBadgeTextB ?? 128f / 255f);
            m_RoadEngineerEnabled = AddValueBinding("RoadEngineerEnabled", Mod.Settings?.RoadEngineerEnabled ?? true);
            m_RoadEngineerSettingsOpen = Mod.Settings?.RoadEngineerExpandSettings ?? true;
            m_RoadEngineerSettingsOpenBinding = AddValueBinding("RoadEngineerSettingsOpen", m_RoadEngineerSettingsOpen);
            m_RoadEngineerSettingsPinnedBinding = AddValueBinding("RoadEngineerSettingsPinned", false);
            m_RoadEngineerFullView = AddValueBinding("RoadEngineerFullView", Mod.Settings?.RoadEngineerFullView ?? true);
            m_RoadEngineerUnits = AddValueBinding("RoadEngineerUseUnits", Mod.Settings?.RoadEngineerUseUnits ?? false);
            m_RoadDistanceDecimals = AddValueBinding("RoadDistanceDecimals", Mod.Settings?.RoadDistanceDecimals ?? 2);
            m_RoadAngleDecimals = AddValueBinding("RoadAngleDecimals", Mod.Settings?.RoadAngleDecimals ?? 2);
            m_RoadPreciseFloatingLabels = AddValueBinding("RoadPreciseFloatingLabels", Mod.Settings?.RoadPreciseFloatingLabels ?? false);
            m_RoadLabelFontPercent = AddValueBinding("RoadLabelFontPercent", CivilEngineerSettings.NormalizeRoadLabelFontPercent(Mod.Settings?.RoadLabelFontPercent ?? 100));
            m_RoadEngineerPositionSet = AddValueBinding("RoadEngineerPositionSet", Mod.Settings?.RoadEngineerPositionSet ?? false);
            m_RoadEngineerOffsetX = AddValueBinding("RoadEngineerOffsetX", Mod.Settings?.RoadEngineerOffsetX ?? 0);
            m_RoadEngineerOffsetY = AddValueBinding("RoadEngineerOffsetY", Mod.Settings?.RoadEngineerOffsetY ?? 0);
            m_RoadSmoothRecovery = AddValueBinding("RoadSmoothRecovery", RoadAngleTooltipFilterSystem.SmoothRecovery);
            m_RoadLabelBold = AddValueBinding("RoadLabelBold", Mod.Settings?.RoadLabelBold ?? false);
            m_RoadQuadrantBearing = AddValueBinding("RoadQuadrantBearing", Mod.Settings?.RoadQuadrantBearing ?? false);
            m_RoadLabelsHidden = AddValueBinding("RoadLabelsHidden", Mod.Settings?.RoadLabelsHidden ?? false);
            m_RoadCustomPresetAvailable = AddValueBinding("RoadCustomPresetAvailable", !string.IsNullOrEmpty(Mod.Settings?.RoadCustomPreset));
            m_RoadPresetFeedback = AddValueBinding("RoadPresetFeedback", 0);
            m_RoadAutomaticPresetBackupAvailable = AddValueBinding("RoadAutomaticPresetBackupAvailable", !string.IsNullOrEmpty(Mod.Settings?.RoadAutomaticPresetBackup));
            AddBinding(new TriggerBinding<bool>(Mod.ModId, "SetRoadSmoothRecovery", SetRoadSmoothRecovery));
            AddBinding(new TriggerBinding(Mod.ModId, "ToggleRoadLabelBold", ToggleRoadLabelBold));
            AddBinding(new TriggerBinding(Mod.ModId, "ToggleRoadQuadrantBearing", ToggleRoadQuadrantBearing));
            AddBinding(new TriggerBinding(Mod.ModId, "ToggleRoadLabels", ToggleRoadLabels));
            AddBinding(new TriggerBinding<int>(Mod.ModId, "RestoreRoadCustomPreset", RestoreRoadCustomPreset));
            AddBinding(new TriggerBinding<int>(Mod.ModId, "SaveRoadCustomPreset", SaveRoadCustomPreset));
            AddBinding(new TriggerBinding<bool>(Mod.ModId, "SetRoadStyleColorEditing", SetRoadStyleColorEditing));
            AddBinding(new TriggerBinding(Mod.ModId, "RestoreRoadAutomaticPresetBackup", RestoreRoadAutomaticPresetBackup));
            AddBinding(new TriggerBinding<float, float, float>(Mod.ModId, "SetRoadBadgeTextColor", SetRoadBadgeTextColor));
            AddBinding(new TriggerBinding(Mod.ModId, "ResetRoadBadgeTextColor", ResetRoadBadgeTextColor));
            AddBinding(new TriggerBinding(Mod.ModId, "ResetRoadBadgeBackground", ResetRoadBadgeBackground));
            AddBinding(new TriggerBinding<bool>(Mod.ModId, "ResetRoadAppearance", ResetRoadAppearance));
            AddBinding(new TriggerBinding<bool>(Mod.ModId, "SetRoadEngineerSettingsOpen", SetRoadEngineerSettingsPreference));
            AddBinding(new TriggerBinding<bool>(Mod.ModId, "SetRoadEngineerFullView", SetRoadEngineerFullView));
            AddBinding(new TriggerBinding<bool>(Mod.ModId, "SetRoadEngineerEnabled", SetRoadEngineerEnabled));
            AddBinding(new TriggerBinding<int, int>(Mod.ModId, "SetRoadEngineerPosition", SetRoadEngineerPosition));
            AddBinding(new TriggerBinding<float, float, float, float>(Mod.ModId, "SetRoadBadgeColor", SetRoadBadgeColor));
            AddBinding(new TriggerBinding<bool>(Mod.ModId, "SetRoadEngineerUseUnits", SetRoadEngineerUnits));
            AddBinding(new TriggerBinding<bool, int>(Mod.ModId, "SetRoadPrecision", SetRoadPrecision));
            AddBinding(new TriggerBinding<bool>(Mod.ModId, "SetRoadPreciseFloatingLabels", SetRoadPreciseFloatingLabels));
            AddBinding(new TriggerBinding<int>(Mod.ModId, "SetRoadLabelFontPercent", SetRoadLabelFontPercent));
        }

        private void SetEngineeringProfile(int profile)
        {
            CivilEngineerSettings? settings = Mod.Settings;
            if (settings == null || profile < 0 || profile > 5 || settings.EngineeringProfile == profile) return;
            settings.EngineeringProfile = profile;
            settings.ApplyAndSave();
            UpdateIfChanged(m_EngineeringProfile, settings.EngineeringProfile);
            UpdateIfChanged(m_RoadEngineeringAdvice, string.Empty);
        }

        private void SetRoadSmoothRecovery(bool enabled)
        {
            CivilEngineerSettings? settings = Mod.Settings;
            if (settings == null || settings.RoadSmoothRecovery == enabled) return;
            settings.RoadSmoothRecovery = enabled;
            settings.ApplyAndSave();
            UpdateIfChanged(m_RoadSmoothRecovery, enabled);
            CS2Shared.RiverMochi.LogUtils.Info($"[CIV] Smooth recovery: {(enabled ? "ON" : "OFF")}");
        }

        private void OpenRoadEngineerSettings()
        {
            // Opening explicitly outside a road session keeps the summary available
            // even after the gear is collapsed. Within a road session, close on tool exit.
            m_RoadEngineerDismissed = false;
            m_RoadEngineerSettingsPinned = true;
            SetRoadEngineerSettingsOpen(true);
        }

        private void SetRoadEngineerSettingsPreference(bool open)
        {
            CivilEngineerSettings? settings = Mod.Settings;
            if (settings != null && settings.RoadEngineerExpandSettings != open)
            {
                settings.RoadEngineerExpandSettings = open;
                settings.ApplyAndSave();
            }
            SetRoadEngineerSettingsOpen(open);
        }

        private void SetRoadEngineerFullView(bool fullView)
        {
            CivilEngineerSettings? settings = Mod.Settings;
            if (settings == null || settings.RoadEngineerFullView == fullView) return;
            settings.RoadEngineerFullView = fullView;
            settings.ApplyAndSave();
            UpdateIfChanged(m_RoadEngineerFullView, fullView);
        }

        private void SetRoadEngineerSettingsOpen(bool open)
        {
            // Internal visibility changes do not overwrite the player's preference.
            m_RoadEngineerSettingsOpen = open;
            UpdateIfChanged(m_RoadEngineerSettingsOpenBinding, open);
            UpdateIfChanged(m_RoadEngineerSettingsPinnedBinding, m_RoadEngineerSettingsPinned);
        }

        private void SetRoadEngineerEnabled(bool enabled)
        {
            CivilEngineerSettings? settings = Mod.Settings;
            if (settings == null || settings.RoadEngineerEnabled == enabled) return;
            settings.RoadEngineerEnabled = enabled;
            settings.ApplyAndSave();
            UpdateIfChanged(m_RoadEngineerEnabled, enabled);
            // A change made from the open panel must not close it.
            m_RoadEngineerSettingsPinned = true;
            m_RoadEngineerDismissed = false;
            UpdateIfChanged(m_RoadEngineerSettingsPinnedBinding, true);
        }

        private void CloseRoadEngineer()
        {
            // Temporary dismissal: reset on leaving the road/path tool.
            // Do not call SetRoadEngineerEnabled or save settings here.
            m_RoadEngineerDismissed = true;
            m_RoadEngineerSettingsPinned = false;
            SetRoadEngineerSettingsOpen(false);
            UpdateIfChanged(m_RoadEngineerActive, false);
            UpdateIfChanged(m_RoadEngineeringAdvice, string.Empty);
            UpdateIfChanged(m_RoadEngineerCourse, string.Empty);
            UpdateIfChanged(m_RoadClearance, string.Empty);
            m_RoadEngineerNextRead = 0f;
        }

        private void ToggleRoadLabelBold()
        {
            CivilEngineerSettings? settings = Mod.Settings;
            if (settings == null) return;
            settings.RoadLabelBold = !settings.RoadLabelBold;
            settings.ApplyAndSave();
            SyncRoadEngineerSettings();
        }

        private void ToggleRoadQuadrantBearing()
        {
            CivilEngineerSettings? settings = Mod.Settings;
            if (settings == null) return;
            settings.RoadQuadrantBearing = !settings.RoadQuadrantBearing;
            settings.ApplyAndSave();
            SyncRoadEngineerSettings();
        }

        private void ToggleRoadLabels()
        {
            CivilEngineerSettings? settings = Mod.Settings;
            if (settings == null) return;
            settings.RoadLabelsHidden = !settings.RoadLabelsHidden;
            settings.ApplyAndSave();
            SyncRoadEngineerSettings();
        }

        private bool m_RoadStyleColorEditing;
        private bool m_RoadStyleColorCaptured;

        private void SetRoadStyleColorEditing(bool editing)
        {
            m_RoadStyleColorEditing = editing;
            m_RoadStyleColorCaptured = false;
        }

        private void CaptureRoadStyleUndo(CivilEngineerSettings settings, bool color = false)
        {
            if (color && m_RoadStyleColorEditing && m_RoadStyleColorCaptured) return;
            settings.RoadAutomaticPresetBackup = settings.CaptureRoadLabelPreset();
            if (color && m_RoadStyleColorEditing) m_RoadStyleColorCaptured = true;
        }

        private void SaveRoadCustomPreset(int requestId)
        {
            CivilEngineerSettings? settings = Mod.Settings;
            if (settings == null || requestId <= 0) return;
            settings.RoadCustomPreset = settings.CaptureRoadLabelPreset();
            settings.ApplyAndSave();
            SyncRoadEngineerSettings();
            // Acknowledge the captured preset, not completion of asynchronous disk I/O.
            UpdateIfChanged(m_RoadPresetFeedback, requestId);
        }

        private void RestoreRoadCustomPreset(int requestId)
        {
            CivilEngineerSettings? settings = Mod.Settings;
            if (settings == null || requestId <= 0 || string.IsNullOrEmpty(settings.RoadCustomPreset)) return;
            string current = settings.CaptureRoadLabelPreset();
            if (current != settings.RoadCustomPreset)
            {
                if (!settings.RestoreRoadLabelPreset(settings.RoadCustomPreset)) return;
                settings.RoadAutomaticPresetBackup = current;
                settings.ApplyAndSave();
                SyncRoadEngineerSettings();
            }
            // Already-matching presets are successful no-ops; do not rewrite settings.
            UpdateIfChanged(m_RoadPresetFeedback, requestId);
        }

        private void RestoreRoadAutomaticPresetBackup()
        {
            CivilEngineerSettings? settings = Mod.Settings;
            if (settings == null) return;
            string current = settings.CaptureRoadLabelPreset();
            if (current == settings.RoadAutomaticPresetBackup || !settings.RestoreRoadLabelPreset(settings.RoadAutomaticPresetBackup)) return;
            settings.RoadAutomaticPresetBackup = current;
            settings.ApplyAndSave();
            SyncRoadEngineerSettings();
        }

        private void ResetRoadAppearance(bool native)
        {
            CivilEngineerSettings? settings = Mod.Settings;
            if (settings == null) return;
            // Preserve a custom appearance before selecting either built-in.
            // Switching built-in to built-in must not overwrite the saved slot.
            string current = settings.CaptureRoadLabelPreset();

            settings.RoadBadgeNativeBackground = native;
            // Native mode leaves background painting to the game's tooltip style.
            // Store a representative dark swatch for the next custom edit.
            settings.RoadBadgeR = native ? 20f / 255f : CivilEngineerSettings.kDefaultRoadBadgeR;
            settings.RoadBadgeG = native ? 27f / 255f : CivilEngineerSettings.kDefaultRoadBadgeG;
            settings.RoadBadgeB = native ? 34f / 255f : CivilEngineerSettings.kDefaultRoadBadgeB;
            settings.RoadBadgeA = 1f;
            settings.RoadBadgeCustomText = !native;
            settings.RoadBadgeTextR = 1f;
            settings.RoadBadgeTextG = native ? 1f : 235f / 255f;
            settings.RoadBadgeTextB = native ? 1f : 128f / 255f;
            settings.RoadEngineerUseUnits = false;
            settings.RoadDistanceDecimals = settings.RoadAngleDecimals = native ? 0 : 2;
            settings.RoadPreciseFloatingLabels = false;
            settings.RoadLabelFontPercent = 100;
            settings.RoadLabelBold = false;
            if (!native) Handoff.SetArcColor(89f / 255f, 1f, 115f / 255f);
            settings.RoadLastBuiltinPreset = settings.CaptureRoadLabelPreset();
            if (current != settings.RoadLastBuiltinPreset) settings.RoadAutomaticPresetBackup = current;
            // Filter, smooth movement, visibility and position are independent choices.
            settings.ApplyAndSave();
            SyncRoadEngineerSettings();
        }

        private void SetRoadBadgeTextColor(float r, float g, float b)
        {
            CivilEngineerSettings? settings = Mod.Settings;
            if (settings == null || !math.isfinite(r) || !math.isfinite(g) || !math.isfinite(b)) return;
            r = Clamp01(r);
            g = Clamp01(g);
            b = Clamp01(b);
            if (settings.RoadBadgeCustomText && ApproxEqual(settings.RoadBadgeTextR, r)
                && ApproxEqual(settings.RoadBadgeTextG, g) && ApproxEqual(settings.RoadBadgeTextB, b)) return;
            CaptureRoadStyleUndo(settings, true);
            settings.RoadBadgeTextR = r;
            settings.RoadBadgeTextG = g;
            settings.RoadBadgeTextB = b;
            settings.RoadBadgeCustomText = true;
            settings.ApplyAndSave();
            SyncRoadEngineerSettings();
        }

        private void ResetRoadBadgeBackground()
        {
            CivilEngineerSettings? settings = Mod.Settings;
            if (settings == null || settings.RoadBadgeNativeBackground) return;
            CaptureRoadStyleUndo(settings);
            settings.RoadBadgeNativeBackground = true;
            settings.RoadBadgeR = 20f / 255f;
            settings.RoadBadgeG = 27f / 255f;
            settings.RoadBadgeB = 34f / 255f;
            settings.RoadBadgeA = 1f;
            settings.ApplyAndSave();
            SyncRoadEngineerSettings();
        }

        private void ResetRoadBadgeTextColor()
        {
            CivilEngineerSettings? settings = Mod.Settings;
            if (settings == null || !settings.RoadBadgeCustomText) return;
            CaptureRoadStyleUndo(settings);
            settings.RoadBadgeCustomText = false;
            settings.ApplyAndSave();
            SyncRoadEngineerSettings();
        }

        private void SetRoadEngineerPosition(int x, int y)
        {
            CivilEngineerSettings? settings = Mod.Settings;
            if (settings == null) return;
            x = System.Math.Max(-16384, System.Math.Min(16384, x));
            y = System.Math.Max(-16384, System.Math.Min(16384, y));
            if (settings.RoadEngineerPositionSet && settings.RoadEngineerOffsetX == x
                && settings.RoadEngineerOffsetY == y) return;
            settings.RoadEngineerPositionSet = true;
            settings.RoadEngineerOffsetX = x;
            settings.RoadEngineerOffsetY = y;
            settings.ApplyAndSave();
            SyncRoadEngineerSettings();
        }

        private void SetRoadBadgeColor(float r, float g, float b, float a)
        {
            CivilEngineerSettings? settings = Mod.Settings;
            if (settings == null || !math.isfinite(r) || !math.isfinite(g) || !math.isfinite(b) || !math.isfinite(a)) return;
            r = Clamp01(r);
            g = Clamp01(g);
            b = Clamp01(b);
            a = Clamp01(a);
            if (!settings.RoadBadgeNativeBackground && ApproxEqual(settings.RoadBadgeR, r) && ApproxEqual(settings.RoadBadgeG, g)
                && ApproxEqual(settings.RoadBadgeB, b) && ApproxEqual(settings.RoadBadgeA, a)) return;
            CaptureRoadStyleUndo(settings, true);
            settings.RoadBadgeNativeBackground = false;
            settings.RoadBadgeR = r;
            settings.RoadBadgeG = g;
            settings.RoadBadgeB = b;
            settings.RoadBadgeA = a;
            settings.ApplyAndSave();
            SyncRoadEngineerSettings();
        }

        private void SetRoadEngineerUnits(bool units)
        {
            CivilEngineerSettings? settings = Mod.Settings;
            if (settings == null || settings.RoadEngineerUseUnits == units) return;
            settings.RoadEngineerUseUnits = units;
            settings.ApplyAndSave();
            SyncRoadEngineerSettings();
        }

        private void SetRoadLabelFontPercent(int percent)
        {
            CivilEngineerSettings? settings = Mod.Settings;
            if (settings == null) return;
            percent = CivilEngineerSettings.NormalizeRoadLabelFontPercent(percent);
            if (settings.RoadLabelFontPercent == percent) return;
            CaptureRoadStyleUndo(settings);
            settings.RoadLabelFontPercent = percent;
            settings.ApplyAndSave();
            SyncRoadEngineerSettings();
        }

        private void SetRoadPreciseFloatingLabels(bool enabled)
        {
            CivilEngineerSettings? settings = Mod.Settings;
            if (settings == null || settings.RoadPreciseFloatingLabels == enabled
                || !settings.RoadAngleTooltipsHidden) return;
            CaptureRoadStyleUndo(settings);
            settings.RoadPreciseFloatingLabels = enabled;
            settings.ApplyAndSave();
            SyncRoadEngineerSettings();
        }

        private void SetRoadPrecision(bool angle, int decimals)
        {
            CivilEngineerSettings? settings = Mod.Settings;
            if (settings == null) return;
            decimals = math.clamp(decimals, 0, 2);
            if (angle)
            {
                if (settings.RoadAngleDecimals == decimals) return;
                settings.RoadAngleDecimals = decimals;
            }
            else
            {
                if (settings.RoadDistanceDecimals == decimals) return;
                settings.RoadDistanceDecimals = decimals;
            }
            settings.ApplyAndSave();
            SyncRoadEngineerSettings();
        }

        private void SyncRoadEngineerSettings()
        {
            CivilEngineerSettings? settings = Mod.Settings;
            UpdateIfChanged(m_EngineeringProfile, settings?.EngineeringProfile ?? 0);
            UpdateIfChanged(m_RoadSmoothRecovery, settings?.RoadSmoothRecovery ?? true);
            UpdateIfChanged(m_RoadLabelBold, settings?.RoadLabelBold ?? false);
            UpdateIfChanged(m_RoadQuadrantBearing, settings?.RoadQuadrantBearing ?? false);
            UpdateIfChanged(m_RoadLabelsHidden, settings?.RoadLabelsHidden ?? false);
            UpdateIfChanged(m_RoadCustomPresetAvailable, !string.IsNullOrEmpty(settings?.RoadCustomPreset));
            UpdateIfChanged(m_RoadAutomaticPresetBackupAvailable, !string.IsNullOrEmpty(settings?.RoadAutomaticPresetBackup));
            UpdateIfChanged(m_RoadBadgeR, settings?.RoadBadgeR ?? CivilEngineerSettings.kDefaultRoadBadgeR);
            UpdateIfChanged(m_RoadBadgeG, settings?.RoadBadgeG ?? CivilEngineerSettings.kDefaultRoadBadgeG);
            UpdateIfChanged(m_RoadBadgeB, settings?.RoadBadgeB ?? CivilEngineerSettings.kDefaultRoadBadgeB);
            UpdateIfChanged(m_RoadBadgeA, settings?.RoadBadgeA ?? 1f);
            UpdateIfChanged(m_RoadBadgeNativeBackground, settings?.RoadBadgeNativeBackground ?? false);
            UpdateIfChanged(m_RoadBadgeCustomText, settings?.RoadBadgeCustomText ?? true);
            UpdateIfChanged(m_RoadBadgeTextR, settings?.RoadBadgeTextR ?? 1f);
            UpdateIfChanged(m_RoadBadgeTextG, settings?.RoadBadgeTextG ?? 235f / 255f);
            UpdateIfChanged(m_RoadBadgeTextB, settings?.RoadBadgeTextB ?? 128f / 255f);
            UpdateIfChanged(m_RoadEngineerMatchHC, settings?.RoadEngineerMatchHC ?? false);
            UpdateIfChanged(m_RoadEngineerPanelOpacity, math.clamp(settings?.RoadEngineerPanelOpacity ?? 80, 60, 100));
            UpdateIfChanged(m_RoadEngineerEnabled, settings?.RoadEngineerEnabled ?? true);
            UpdateIfChanged(m_RoadEngineerFullView, settings?.RoadEngineerFullView ?? true);
            UpdateIfChanged(m_RoadEngineerUnits, settings?.RoadEngineerUseUnits ?? false);
            UpdateIfChanged(m_RoadDistanceDecimals, math.clamp(settings?.RoadDistanceDecimals ?? 2, 0, 2));
            UpdateIfChanged(m_RoadAngleDecimals, math.clamp(settings?.RoadAngleDecimals ?? 2, 0, 2));
            UpdateIfChanged(m_RoadPreciseFloatingLabels, settings?.RoadPreciseFloatingLabels ?? false);
            UpdateIfChanged(m_RoadLabelFontPercent, CivilEngineerSettings.NormalizeRoadLabelFontPercent(settings?.RoadLabelFontPercent ?? 100));
            UpdateIfChanged(m_RoadEngineerPositionSet, settings?.RoadEngineerPositionSet ?? false);
            UpdateIfChanged(m_RoadEngineerOffsetX, settings?.RoadEngineerOffsetX ?? 0);
            UpdateIfChanged(m_RoadEngineerOffsetY, settings?.RoadEngineerOffsetY ?? 0);
        }

        private void UpdateRoadEngineer()
        {
            SyncRoadEngineerSettings();
            if (m_RoadMeasurementToolSystem?.activeTool is not NetToolSystem netTool
                || !RoadAngleTooltipFilterSystem.IsSupportedPrefab(netTool.GetPrefab()))
            {
                if (m_RoadEngineerWasInRoadTool)
                {
                    m_RoadEngineerSettingsPinned = false;
                    SetRoadEngineerSettingsOpen(false);
                }
                m_RoadEngineerWasInRoadTool = false;
                m_RoadEngineerDismissed = false;
                UpdateIfChanged(m_RoadEngineerActive, false);
                UpdateIfChanged(m_RoadSelectedSlopeLimit, -1f);
                UpdateIfChanged(m_RoadEngineeringAdvice, string.Empty);
                UpdateIfChanged(m_RoadEngineerCourse, string.Empty);
                UpdateIfChanged(m_RoadClearance, string.Empty);
                m_RoadEngineerNextRead = 0f;
                return;
            }

            bool enteringRoadTool = !m_RoadEngineerWasInRoadTool;
            m_RoadEngineerWasInRoadTool = true;
            bool visible = !m_RoadEngineerDismissed
                && (Mod.Settings?.RoadEngineerEnabled == true || m_RoadEngineerSettingsPinned);
            if (visible && enteringRoadTool && !m_RoadEngineerSettingsPinned)
                SetRoadEngineerSettingsOpen(Mod.Settings?.RoadEngineerExpandSettings ?? true);
            UpdateIfChanged(m_RoadEngineerActive, visible);
            if (!visible && m_RoadEngineerSettingsOpen) SetRoadEngineerSettingsOpen(false);

            // Replace keeps Stats visible, but has no drawing course to measure.
            if (netTool.actualMode == NetToolSystem.Mode.Replace)
            {
                UpdateIfChanged(m_RoadSelectedSlopeLimit, -1f);
                UpdateIfChanged(m_RoadEngineeringAdvice, string.Empty);
                UpdateIfChanged(m_RoadEngineerCourse, string.Empty);
                UpdateIfChanged(m_RoadClearance, string.Empty);
                m_RoadEngineerNextRead = 0f;
                return;
            }

            // The floating slope icon still needs verified course data when the summary is closed.
            if (!visible && Mod.Settings?.RoadLabelsHidden == true)
            {
                UpdateIfChanged(m_RoadEngineeringAdvice, string.Empty);
                UpdateIfChanged(m_RoadEngineerCourse, string.Empty);
                UpdateIfChanged(m_RoadClearance, string.Empty);
                m_RoadEngineerNextRead = 0f;
                return;
            }

            if (InputManager.instance.mouseOverUI) return;
            float now = UnityEngine.Time.unscaledTime;
            if (now < m_RoadEngineerNextRead) return;
            m_RoadEngineerNextRead = now + 0.1f;

            Entity selectedEntity = Entity.Null;
            float slopeLimit = float.NaN;
            if (m_RoadEngineerPrefabs != null && netTool.GetPrefab() is NetGeometryPrefab road
                && m_RoadEngineerPrefabs.TryGetEntity(road, out selectedEntity)
                && m_RoadEngineerPrefabs.TryGetComponentData<NetGeometryData>(road, out NetGeometryData geometry)
                && math.isfinite(geometry.m_MaxSlopeSteepness) && geometry.m_MaxSlopeSteepness > 0f)
            {
                slopeLimit = 100f * geometry.m_MaxSlopeSteepness;
            }
            UpdateIfChanged(m_RoadSelectedSlopeLimit, math.isfinite(slopeLimit) ? slopeLimit : -1f);

            int count = m_RoadEngineerQuery.CalculateEntityCount();
            if (count <= 0 || count > 256)
            {
                UpdateIfChanged(m_RoadEngineeringAdvice, string.Empty);
                UpdateIfChanged(m_RoadEngineerCourse, string.Empty);
                UpdateIfChanged(m_RoadClearance, string.Empty);
                return;
            }

            // The same read-only query and eligibility rules as vanilla.
            // Bound work and never report an unverified multi-chain preview.
            using NativeArray<CreationDefinition> definitions =
                m_RoadEngineerQuery.ToComponentDataArray<CreationDefinition>(Allocator.Temp);
            using NativeArray<NetCourse> courses =
                m_RoadEngineerQuery.ToComponentDataArray<NetCourse>(Allocator.Temp);
            using NativeList<NetCourse> eligible = new(courses.Length, Allocator.Temp);
            for (int i = 0; i < courses.Length; i++)
            {
                if (RoadEngineerCourseMeasurements.IsEligible(definitions[i], courses[i]))
                {
                    eligible.Add(courses[i]);
                    if (definitions[i].m_Prefab != selectedEntity) slopeLimit = float.NaN;
                }
            }

            if (!RoadEngineerCourseMeasurements.TryRead(eligible.AsArray(), out RoadEngineerCourseMeasurements result))
            {
                UpdateIfChanged(m_RoadEngineeringAdvice, string.Empty);
                UpdateIfChanged(m_RoadEngineerCourse, string.Empty);
                UpdateIfChanged(m_RoadClearance, string.Empty);
                return;
            }

            // Transmit raw values, not formatted or already-rounded tooltips.
            int edgeCount = selectedEntity != Entity.Null && (visible || math.isfinite(slopeLimit))
                ? m_RoadEngineerSlopeEdgeQuery.CalculateEntityCount() : 0;
            using NativeArray<Entity> previewEdges = edgeCount > 0 && edgeCount <= 256
                ? m_RoadEngineerSlopeEdgeQuery.ToEntityArray(Allocator.Temp) : default;
            string snapshot = string.Join("|",
                result.TotalLength.ToString("R", CultureInfo.InvariantCulture),
                result.Distance.ToString("R", CultureInfo.InvariantCulture),
                result.Elevation.ToString("R", CultureInfo.InvariantCulture),
                result.Relief.ToString("R", CultureInfo.InvariantCulture),
                result.Slope.ToString("R", CultureInfo.InvariantCulture),
                ReadGroundOffset(result.End).ToString("R", CultureInfo.InvariantCulture),
                result.Bearing.ToString("R", CultureInfo.InvariantCulture),
                result.MaxCourseGrade.ToString("R", CultureInfo.InvariantCulture),
                slopeLimit.ToString("R", CultureInfo.InvariantCulture),
                result.TurnAngle.ToString("R", CultureInfo.InvariantCulture),
                result.MinSampledRadius.ToString("R", CultureInfo.InvariantCulture),
                ReadNativeSlopeStatus(selectedEntity, slopeLimit, previewEdges).ToString(CultureInfo.InvariantCulture),
                ((visible || math.isfinite(result.MinSampledRadius))
                    && (netTool.GetPrefab() is TrackPrefab || netTool.GetPrefab() is RoadPrefab)
                    ? ReadNativeTrackCurveStatus(selectedEntity) : 0).ToString(CultureInfo.InvariantCulture));
            UpdateIfChanged(m_RoadEngineerCourse, snapshot);
            UpdateIfChanged(m_RoadClearance, visible ? ReadRoadClearance(selectedEntity, previewEdges) : string.Empty);
            // The floating slope/Rmin rows use the same advisory values as Stats,
            // including when Stats is dismissed but native labels are visible.
            UpdateIfChanged(m_RoadEngineeringAdvice, math.isfinite(slopeLimit)
                ? ReadEngineeringAdvice(netTool, selectedEntity, result, previewEdges) : string.Empty);
        }

        private string ReadEngineeringAdvice(NetToolSystem netTool, Entity selectedEntity, RoadEngineerCourseMeasurements result, NativeArray<Entity> previewEdges)
        {
            int profile = Mod.Settings?.EngineeringProfile ?? 0;
            if (profile == 0 || selectedEntity == Entity.Null
                || !TryGetSelectedNetworkEntity(netTool, out Entity networkEntity)) return string.Empty;
            EngineeringReference reference = default;
            bool sfTrams = Mod.Settings?.SanFranciscoTrams == true;
            bool sfCableCars = Mod.Settings?.SanFranciscoCableCars == true;
            if (netTool.GetPrefab() is RoadPrefab && EntityManager.HasComponent<RoadData>(networkEntity))
            {
                RoadData road = EntityManager.GetComponentData<RoadData>(networkEntity);
                float kmh = road.m_SpeedLimit * kNominalKmhPerSpeedUnit;
                bool highway = (road.m_Flags & RoadFlags.UseHighwayRules) != 0;
                bool narrowAccess = false;
                if (profile == 4 && !highway && kmh <= 40.05f
                    && EntityManager.HasComponent<NetGeometryData>(networkEntity))
                {
                    float width = EntityManager.GetComponentData<NetGeometryData>(networkEntity).m_DefaultWidth;
                    // CS2 narrow-road proxy (one zoning cell), not a national width standard.
                    narrowAccess = math.isfinite(width) && width > 0f && width <= 8.05f;
                }
                ReadRoadComposition(selectedEntity, previewEdges, ref narrowAccess, sfTrams || sfCableCars,
                    out bool gravel, out bool tram);
                // No verified gravel-specific reference yet. Keep native guidance.
                if (gravel) return string.Empty;
                reference = EngineeringReference.Road(profile, kmh, highway, narrowAccess);
                if (Mod.Settings?.MountainRoads == true)
                    reference = EngineeringReference.MountainRoad(kmh, highway, reference);
                // Specific tram references override only the road grade, not its curve radius.
                if (tram)
                    reference = EngineeringReference.SanFranciscoTram(reference, sfCableCars);
            }
            else if (netTool.GetPrefab() is TrackPrefab && EntityManager.HasComponent<TrackData>(networkEntity))
            {
                TrackData track = EntityManager.GetComponentData<TrackData>(networkEntity);
                reference = EngineeringReference.Track(profile, track.m_SpeedLimit * kNominalKmhPerSpeedUnit, track.m_TrackType,
                    sfTrams, sfCableCars, Mod.Settings?.SBahnSubways == true);
            }
            if (string.IsNullOrEmpty(reference.Case)) return string.Empty;

            return string.Join("|", reference.Case,
                reference.Grade.ToString("R", CultureInfo.InvariantCulture),
                reference.Radius.ToString("R", CultureInfo.InvariantCulture),
                reference.GradeStatus(result.MaxCourseGrade).ToString(CultureInfo.InvariantCulture),
                reference.RadiusStatus(result.MinSampledRadius).ToString(CultureInfo.InvariantCulture));
        }

        // Refine the narrow-access proxy and confirm embedded tram lanes on essential preview edges.
        // Missing composition data retains the prefab-width fallback but cannot confirm tram tracks.
        private void ReadRoadComposition(Entity selectedPrefab, NativeArray<Entity> edges, ref bool narrowAccess,
            bool checkTram, out bool gravel, out bool tram)
        {
            gravel = false;
            tram = false;
            if (!edges.IsCreated || edges.Length == 0) return;
            bool foundTram = false;
            bool allTram = true;
            const TempFlags kExcluded = TempFlags.Delete | TempFlags.Select | TempFlags.Duplicate | TempFlags.Optional;
            const LaneFlags kExcludedLanes = LaneFlags.Master | LaneFlags.Parking | LaneFlags.BicyclesOnly | LaneFlags.Virtual;
            for (int i = 0; i < edges.Length; i++)
            {
                Entity edge = edges[i];
                Temp temp = EntityManager.GetComponentData<Temp>(edge);
                if ((temp.m_Flags & kExcluded) != 0 || (temp.m_Flags & TempFlags.Essential) == 0
                    || EntityManager.GetComponentData<PrefabRef>(edge).m_Prefab != selectedPrefab
                    || (EntityManager.HasComponent<Game.Common.Owner>(edge)
                        && EntityManager.GetComponentData<Game.Common.Owner>(edge).m_Owner != Entity.Null)) continue;
                if (!EntityManager.HasComponent<Game.Net.Composition>(edge))
                {
                    allTram = false;
                    continue;
                }
                Entity composition = EntityManager.GetComponentData<Game.Net.Composition>(edge).m_Edge;
                if (!EntityManager.HasComponent<NetCompositionData>(composition))
                {
                    allTram = false;
                    continue;
                }
                NetCompositionData data = EntityManager.GetComponentData<NetCompositionData>(composition);
                if ((data.m_Flags.m_General & CompositionFlags.General.Gravel) != 0)
                {
                    gravel = true;
                    return;
                }
                if (narrowAccess && (!math.isfinite(data.m_Width) || data.m_Width <= 0f || data.m_Width > 8.05f))
                    narrowAccess = false;
                bool lookForTram = checkTram && allTram;
                if (!narrowAccess && !lookForTram) continue;
                if (!EntityManager.HasBuffer<NetCompositionLane>(composition))
                {
                    allTram = false;
                    continue;
                }
                DynamicBuffer<NetCompositionLane> lanes = EntityManager.GetBuffer<NetCompositionLane>(composition, true);
                if (lanes.Length > 128)
                {
                    narrowAccess = false;
                    allTram = false;
                    continue;
                }
                int vehicleLanes = 0;
                bool edgeTram = false;
                for (int j = 0; j < lanes.Length; j++)
                {
                    NetCompositionLane lane = lanes[j];
                    if (lookForTram && !edgeTram && (lane.m_Flags & LaneFlags.Track) != 0
                        && (lane.m_Flags & (LaneFlags.Master | LaneFlags.Virtual)) == 0
                        && EntityManager.HasComponent<Game.Prefabs.TrackLaneData>(lane.m_Lane)
                        && EntityManager.GetComponentData<Game.Prefabs.TrackLaneData>(lane.m_Lane).m_TrackTypes == Game.Net.TrackTypes.Tram)
                        edgeTram = true;
                    if (narrowAccess && (lane.m_Flags & LaneFlags.Road) != 0
                        && (lane.m_Flags & kExcludedLanes) == 0
                        && EntityManager.HasComponent<CarLaneData>(lane.m_Lane) && ++vehicleLanes > 2)
                        narrowAccess = false;
                    if (!narrowAccess && (!lookForTram || edgeTram)) break;
                }
                if (narrowAccess && vehicleLanes == 0) narrowAccess = false;
                foundTram |= edgeTram;
                allTram &= edgeTram;
            }
            // A mixed or incomplete course must not inherit the tram exception.
            tram = checkTram && foundTram && allTram;
        }

        // Match the three slope comparisons in vanilla ValidateEdge for ordinary,
        // essential, unowned temporary edges of the selected network prefab.
        // Read only; do not use or change the game's error suppression flags.
        // 0 unknown, 1 green, 2 yellow, 3 red.
        private int ReadNativeSlopeStatus(Entity selectedPrefab, float slopeLimitPercent, NativeArray<Entity> edges)
        {
            if (selectedPrefab == Entity.Null || !math.isfinite(slopeLimitPercent)
                || slopeLimitPercent <= 0f) return 0;

            if (!edges.IsCreated || edges.Length == 0) return 0;

            if (!EntityManager.HasComponent<NetGeometryData>(selectedPrefab)) return 0;
            float limit = EntityManager.GetComponentData<NetGeometryData>(selectedPrefab).m_MaxSlopeSteepness;
            if (!math.isfinite(limit) || limit <= 0f) return 0;

            bool found = false;
            bool uncertain = false;
            bool yellow = false;
            for (int i = 0; i < edges.Length; i++)
            {
                Entity entity = edges[i];
                Temp temp = EntityManager.GetComponentData<Temp>(entity);
                const TempFlags kExcluded = TempFlags.Delete | TempFlags.Select | TempFlags.Duplicate;
                if ((temp.m_Flags & kExcluded) != 0) continue;
                if (EntityManager.GetComponentData<PrefabRef>(entity).m_Prefab != selectedPrefab) continue;
                if ((temp.m_Flags & TempFlags.Essential) == 0) continue;

                // Owned/optional edges can be subject to lot exemptions or
                // optional cancellation. Do not assert a vanilla rejection.
                if ((temp.m_Flags & TempFlags.Optional) != 0
                    || (EntityManager.HasComponent<Game.Common.Owner>(entity)
                        && EntityManager.GetComponentData<Game.Common.Owner>(entity).m_Owner != Entity.Null))
                {
                    uncertain = true;
                    continue;
                }

                Game.Net.EdgeGeometry edgeGeometry = EntityManager.GetComponentData<Game.Net.EdgeGeometry>(entity);
                Bezier4x3 curve = EntityManager.GetComponentData<Game.Net.Curve>(entity).m_Bezier;
                Bezier4x3 start = MathUtils.Lerp(edgeGeometry.m_Start.m_Left, edgeGeometry.m_Start.m_Right, 0.5f);
                Bezier4x3 end = MathUtils.Lerp(edgeGeometry.m_End.m_Left, edgeGeometry.m_End.m_Right, 0.5f);
                float startGrade = ReadCurveGrade(start);
                float endGrade = ReadCurveGrade(end);
                float edgeGrade = ReadCurveGrade(curve);
                if (!math.isfinite(startGrade) || !math.isfinite(endGrade) || !math.isfinite(edgeGrade))
                {
                    uncertain = true;
                    continue;
                }

                found = true;
                // Same ratio, denominator and tolerances as ValidateEdge.
                if (startGrade >= limit * 2f || endGrade >= limit * 2f
                    || edgeGrade >= limit + 0.0005f) return 3;

                // Retain the 15% advisory for ordinary networks, but warn sooner
                // when a prefab has a lower maximum grade.
                float warning = math.min(0.15f, limit * 0.75f);
                if (math.max(edgeGrade, math.max(startGrade, endGrade)) >= warning) yellow = true;
            }
            return !found || uncertain ? 0 : yellow ? 2 : 1;
        }

        // Match the blocking edge-lane TightCurve comparison in vanilla ValidateLane.
        // Node connection warnings are a separate native test and are not inferred here.
        // 0 unavailable, 1 below advisory threshold, 2 approaching limit, 3 exceeds limit.
        // Actual preview track lanes also cover roads with embedded tram tracks.
        // Do not depend on a TramTrack marker on the owning road edge.
        private int ReadNativeTrackCurveStatus(Entity selectedPrefab)
        {
            if (selectedPrefab == Entity.Null) return 0;
            int count = m_RoadEngineerTrackLaneQuery.CalculateEntityCount();
            if (count <= 0 || count > 512) return 0;

            using NativeArray<Entity> lanes = m_RoadEngineerTrackLaneQuery.ToEntityArray(Allocator.Temp);
            const TempFlags kExcluded = TempFlags.Delete | TempFlags.Select | TempFlags.Duplicate | TempFlags.Optional;
            bool found = false;
            bool uncertain = false;
            bool yellow = false;
            for (int i = 0; i < lanes.Length; i++)
            {
                Entity entity = lanes[i];
                if ((EntityManager.GetComponentData<Temp>(entity).m_Flags & kExcluded) != 0) continue;
                Entity owner = EntityManager.GetComponentData<Game.Common.Owner>(entity).m_Owner;
                if (!EntityManager.HasComponent<Game.Net.Edge>(owner)
                    || !EntityManager.HasComponent<Temp>(owner)
                    || !EntityManager.HasComponent<PrefabRef>(owner)
                    || EntityManager.HasComponent<Game.Common.Deleted>(owner)) continue;
                Temp temp = EntityManager.GetComponentData<Temp>(owner);
                if ((temp.m_Flags & TempFlags.Essential) == 0 || (temp.m_Flags & kExcluded) != 0
                    || EntityManager.GetComponentData<PrefabRef>(owner).m_Prefab != selectedPrefab
                    || (EntityManager.HasComponent<Game.Common.Owner>(owner)
                        && EntityManager.GetComponentData<Game.Common.Owner>(owner).m_Owner != Entity.Null)) continue;

                Entity prefab = EntityManager.GetComponentData<PrefabRef>(entity).m_Prefab;
                if (!EntityManager.HasComponent<TrackLaneData>(prefab))
                {
                    uncertain = true;
                    continue;
                }
                float curviness = EntityManager.GetComponentData<Game.Net.TrackLane>(entity).m_Curviness;
                float limit = EntityManager.GetComponentData<TrackLaneData>(prefab).m_MaxCurviness;
                if (!math.isfinite(curviness) || !math.isfinite(limit) || limit <= 0f)
                {
                    uncertain = true;
                    continue;
                }
                found = true;
                if (curviness > limit) return 3;
                // CIV advisory, not a second vanilla limit.
                if (curviness >= 0.85f * limit) yellow = true;
            }
            return !found || uncertain ? 0 : yellow ? 2 : 1;
        }

        private static float ReadCurveGrade(Bezier4x3 curve)
        {
            float length = MathUtils.Length(curve.xz);
            return math.isfinite(length) && length >= 0f && math.isfinite(curve.a.y) && math.isfinite(curve.d.y)
                ? math.abs(curve.d.y - curve.a.y) / math.max(0.1f, length)
                : float.NaN;
        }

        // Read the cached native terrain height on the main thread. No GPU
        // readback, new job, or terrain update is requested. Skip unavailable
        // data and out-of-range points rather than report a misleading depth.
        private float ReadGroundOffset(float3 endpoint)
        {
            if (m_RoadEngineerTerrain == null) return float.NaN;
            TerrainHeightData heightData = m_RoadEngineerTerrain.GetHeightData();
            int3 resolution = heightData.resolution;
            if (!heightData.isCreated || resolution.y != 65536
                || resolution.x < 2 || resolution.z < 2
                || (long)resolution.x * resolution.z != heightData.heights.Length
                || !math.all(math.isfinite(heightData.scale)) || heightData.scale.y <= 0f)
            {
                return float.NaN;
            }

            float2 sample = TerrainUtils.ToHeightmapSpace(ref heightData, endpoint).xz;
            if (!math.all(math.isfinite(sample))
                || math.any(sample < 0f)
                || math.any(sample >= new float2(resolution.x - 1, resolution.z - 1)))
            {
                return float.NaN;
            }

            float ground = TerrainUtils.SampleHeight(ref heightData, endpoint);
            return math.isfinite(ground) ? endpoint.y - ground : float.NaN;
        }
    }
}
