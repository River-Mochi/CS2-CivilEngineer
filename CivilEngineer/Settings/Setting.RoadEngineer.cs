// <copyright file="Setting.RoadEngineer.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

namespace CivilEngineer
{
    using System.Collections.Generic;
    using System.Globalization;
    using System.Text;
    using CS2Shared.RiverMochi;
    using Game.Prefabs;
    using Game.Settings;
    using Unity.Collections;
    using Unity.Entities;
    using Unity.Mathematics;

    public partial class CivilEngineerSettings
    {
        private const string kSlopeReportButtons = "SlopeReportButtons";

        // One read-only loaded-prefab scan per click.
        [SettingsUIButtonGroup(kSlopeReportButtons)]
        [SettingsUIButton]
        [SettingsUISection(About, kDebug)]
        public bool DumpNetworkSlopeLimits
        {
            set
            {
                if (!value) return;
                World? world = World.DefaultGameObjectInjectionWorld;
                if (world == null || !world.IsCreated)
                {
                    LogUtils.Info("[CIV] Slope limits: game world unavailable.");
                    return;
                }
                PrefabSystem? prefabs = world.GetExistingSystemManaged<PrefabSystem>();
                if (prefabs == null)
                {
                    LogUtils.Info("[CIV] Slope limits: prefab system unavailable.");
                    return;
                }
                EntityManager manager = world.EntityManager;
                using EntityQuery query = manager.CreateEntityQuery(
                    ComponentType.ReadOnly<PrefabData>(), ComponentType.ReadOnly<NetGeometryData>());
                using NativeArray<Entity> entities = query.ToEntityArray(Allocator.Temp);
                List<(string Category, string Name, float Active, float Asset)> rows = new();
                for (int i = 0; i < entities.Length; i++)
                {
                    Entity entity = entities[i];
                    if (!prefabs.TryGetPrefab<NetGeometryPrefab>(entity, out NetGeometryPrefab prefab)) continue;
                    string category;
                    if (prefab is RoadPrefab road)
                        category = road.m_HighwayRules ? "Highway" : "Road";
                    else if (prefab is TrackPrefab) category = "Track";
                    else if (prefab is PathwayPrefab) category = "Path";
                    else continue;
                    NetGeometryData geometry = manager.GetComponentData<NetGeometryData>(entity);
                    rows.Add((category, prefab.name, geometry.m_MaxSlopeSteepness * 100f,
                        prefab.m_MaxSlopeSteepness * 100f));
                }

                rows.Sort((a, b) =>
                {
                    int categoryOrder = System.StringComparer.Ordinal.Compare(a.Category, b.Category);
                    return categoryOrder != 0 ? categoryOrder : System.StringComparer.Ordinal.Compare(a.Name, b.Name);
                });

                StringBuilder report = new();
                report.AppendLine("[CIV] Network slope limits — " + rows.Count + " loaded prefabs");
                report.AppendLine("Active = current game geometry limit (may be modified by another mod).");
                report.AppendLine("Asset = limit on the loaded prefab asset; not necessarily the original vanilla value.");
                report.AppendLine("Limits are percentages: 20% = 20 m rise per 100 m horizontal distance.");
                report.AppendLine("The displayed course slope is an average; individual edges and endpoints are checked separately.");
                string previousCategory = string.Empty;
                foreach ((string Category, string Name, float Active, float Asset) row in rows)
                {
                    if (row.Category != previousCategory)
                    {
                        report.AppendLine();
                        report.AppendLine(row.Category.ToUpperInvariant());
                        report.AppendLine("  Active  |   Asset | Network");
                        previousCategory = row.Category;
                    }

                    string active = row.Active.ToString("0.###", CultureInfo.InvariantCulture) + "%";
                    string asset = row.Asset.ToString("0.###", CultureInfo.InvariantCulture) + "%";
                    report.AppendLine("  " + active.PadLeft(6) + " | " + asset.PadLeft(7) + " | " + row.Name);
                }
                report.AppendLine("End network slope report.");
                LogUtils.Info(report.ToString().TrimEnd());
            }
        }

        [SettingsUIButtonGroup(kSlopeReportButtons)]
        [SettingsUIButton]
        [SettingsUISection(About, kDebug)]
        public bool OpenLog
        {
            set
            {
                if (value) ShellOpen.OpenModLogOrLogsFolder();
            }
        }

        internal const float kDefaultRoadBadgeR = 8f / 255f;
        internal const float kDefaultRoadBadgeG = 41f / 255f;
        internal const float kDefaultRoadBadgeB = 2f / 255f;

        [SettingsUIHidden]
        public float RoadBadgeR { get; set; } = kDefaultRoadBadgeR;
        [SettingsUIHidden]
        public float RoadBadgeG { get; set; } = kDefaultRoadBadgeG;
        [SettingsUIHidden]
        public float RoadBadgeB { get; set; } = kDefaultRoadBadgeB;
        [SettingsUIHidden]
        public float RoadBadgeA { get; set; } = 1f;
        [SettingsUIHidden]
        public bool RoadBadgeNativeBackground { get; set; }
        [SettingsUIHidden]
        public bool RoadBadgeCustomText { get; set; } = true;
        [SettingsUIHidden]
        public float RoadBadgeTextR { get; set; } = 1f;
        [SettingsUIHidden]
        public float RoadBadgeTextG { get; set; } = 235f / 255f;
        [SettingsUIHidden]
        public float RoadBadgeTextB { get; set; } = 128f / 255f;
        [SettingsUIHidden]
        public bool RoadEngineerUseUnits { get; set; }
        [SettingsUIHidden]
        public int RoadDistanceDecimals { get; set; } = 2;
        [SettingsUIHidden]
        public int RoadAngleDecimals { get; set; } = 2;
        [SettingsUIHidden]
        public bool RoadPreciseFloatingLabels { get; set; }
        [SettingsUIHidden]
        public int RoadLabelFontPercent { get; set; } = 100;

        [SettingsUIHidden]
        public bool RoadLabelBold { get; set; }
        [SettingsUIHidden]
        public bool RoadSmoothRecovery { get; set; } = true;
        [SettingsUIHidden]
        public bool RoadEngineerExpandSettings { get; set; } = true;
        [SettingsUIHidden]
        public bool RoadEngineerFullView { get; set; } = true;
        [SettingsUIHidden]
        public bool ShowRoadSpeed { get; set; } = true;
        [SettingsUIHidden]
        public bool ShowRoadDirection { get; set; } = true;
        [SettingsUIHidden]
        public bool ShowReplaceSpeed { get; set; } = true;

        // Ruler preferences are independent of Smart Labels and engineering profiles.
        [SettingsUIHidden]
        public bool RulerSettingsExpanded { get; set; } = true;
        [SettingsUIHidden]
        public bool MeasureSurface { get; set; } = true;
        [SettingsUIHidden]
        public bool MeasureSnapNodes { get; set; } = true;
        [SettingsUIHidden]
        public bool MeasureSegmentSlopes { get; set; }
        [SettingsUIHidden]
        public float MeasureTextR { get; set; } = 1f;
        [SettingsUIHidden]
        public float MeasureTextG { get; set; } = 227f / 255f;
        [SettingsUIHidden]
        public float MeasureTextB { get; set; } = 74f / 255f;
        [SettingsUIHidden]
        public int MeasureTextPercent { get; set; } = 120;
        [SettingsUIHidden]
        public float MeasureBackgroundR { get; set; } = 0.06f;
        [SettingsUIHidden]
        public float MeasureBackgroundG { get; set; } = 0.08f;
        [SettingsUIHidden]
        public float MeasureBackgroundB { get; set; } = 0.10f;
        [SettingsUIHidden]
        public float MeasureBackgroundA { get; set; } = 0f;

        internal void ResetMeasureTextStyle()
        {
            MeasureTextR = 1f;
            MeasureTextG = 227f / 255f;
            MeasureTextB = 74f / 255f;
            MeasureTextPercent = 120;
        }

        internal void ResetMeasureBackgroundStyle()
        {
            MeasureBackgroundR = 0.06f;
            MeasureBackgroundG = 0.08f;
            MeasureBackgroundB = 0.10f;
            MeasureBackgroundA = 0f;
        }
        [SettingsUIHidden]
        public bool MeasureLiveAngle { get; set; }
        [SettingsUIHidden]
        public bool MeasureExtraHints { get; set; } = true;
        [SettingsUIHidden]
        public bool HideAreaMouseHints { get; set; }
        [SettingsUIHidden]
        public bool MeasureFollowNetwork { get; set; } = true;
        internal const float kDefaultMeasureLineR = 0.18f;
        internal const float kDefaultMeasureLineG = 0.88f;
        internal const float kDefaultMeasureLineB = 1f;
        internal const float kDefaultMeasureLineWidth = 0.22f;
        [SettingsUIHidden]
        public float MeasureLineR { get; set; } = kDefaultMeasureLineR;
        [SettingsUIHidden]
        public float MeasureLineG { get; set; } = kDefaultMeasureLineG;
        [SettingsUIHidden]
        public float MeasureLineB { get; set; } = kDefaultMeasureLineB;
        [SettingsUIHidden]
        public float MeasureLineWidth { get; set; } = kDefaultMeasureLineWidth;

        [SettingsUIHidden]
        public int MeasurePointPercent { get; set; } = 100;

        [SettingsUIHidden]
        public bool MeasureGeometryScaleWithZoom { get; set; } = true;

        // 0 follows MeasurementSystem, 1 uses km/h, and 2 uses mph.
        [SettingsUIHidden]
        public int SpeedDisplayUnits { get; set; }
        [SettingsUIHidden]
        public bool RoadQuadrantBearing { get; set; }
        [SettingsUIHidden]
        public bool RoadLabelsHidden { get; set; }
        [SettingsUIHidden]
        public string RoadCustomPreset { get; set; } = string.Empty;
        [SettingsUIHidden]
        public string RoadLastBuiltinPreset { get; set; } = string.Empty;
        [SettingsUIHidden]
        public string RoadAutomaticPresetBackup { get; set; } = string.Empty;

        internal string CaptureRoadLabelPreset()
        {
            string snapshot = string.Join("|", new[]
            {
                RoadBadgeR.ToString("R", CultureInfo.InvariantCulture),
                RoadBadgeG.ToString("R", CultureInfo.InvariantCulture),
                RoadBadgeB.ToString("R", CultureInfo.InvariantCulture),
                RoadBadgeA.ToString("R", CultureInfo.InvariantCulture),
                RoadBadgeNativeBackground ? "1" : "0",
                RoadBadgeCustomText ? "1" : "0",
                RoadBadgeTextR.ToString("R", CultureInfo.InvariantCulture),
                RoadBadgeTextG.ToString("R", CultureInfo.InvariantCulture),
                RoadBadgeTextB.ToString("R", CultureInfo.InvariantCulture),
                RoadEngineerUseUnits ? "1" : "0",
                RoadDistanceDecimals.ToString(CultureInfo.InvariantCulture),
                RoadAngleDecimals.ToString(CultureInfo.InvariantCulture),
                RoadPreciseFloatingLabels ? "1" : "0",
                RoadLabelFontPercent.ToString(CultureInfo.InvariantCulture),
                RoadLabelBold ? "1" : "0",
            });
            float[]? arc = Handoff.GetArcColor();
            if (arc == null || arc.Length != 3) return snapshot;
            return snapshot + "|" + arc[0].ToString("R", CultureInfo.InvariantCulture)
                + "|" + arc[1].ToString("R", CultureInfo.InvariantCulture)
                + "|" + arc[2].ToString("R", CultureInfo.InvariantCulture);
        }

        internal bool RestoreRoadLabelPreset(string snapshot)
        {
            if (string.IsNullOrEmpty(snapshot)) return false;
            string[] parts = snapshot.Split('|');
            // Legacy 15-field snapshots remain valid and leave the current arc unchanged.
            if (parts.Length != 15 && parts.Length != 18) return false;
            float[] values = new float[parts.Length];
            for (int i = 0; i < values.Length; i++)
            {
                if (!float.TryParse(parts[i], NumberStyles.Float, CultureInfo.InvariantCulture, out values[i])
                    || !math.isfinite(values[i])) return false;
            }
            RoadBadgeR = math.saturate(values[0]);
            RoadBadgeG = math.saturate(values[1]);
            RoadBadgeB = math.saturate(values[2]);
            RoadBadgeA = math.saturate(values[3]);
            RoadBadgeNativeBackground = values[4] == 1f;
            RoadBadgeCustomText = values[5] == 1f;
            RoadBadgeTextR = math.saturate(values[6]);
            RoadBadgeTextG = math.saturate(values[7]);
            RoadBadgeTextB = math.saturate(values[8]);
            RoadEngineerUseUnits = values[9] == 1f;
            RoadDistanceDecimals = (int)math.clamp(values[10], 0f, 2f);
            RoadAngleDecimals = (int)math.clamp(values[11], 0f, 2f);
            RoadPreciseFloatingLabels = values[12] == 1f;
            RoadLabelFontPercent = NormalizeRoadLabelFontPercent((int)math.clamp(values[13], 100f, 120f));
            RoadLabelBold = values[14] == 1f;
            if (values.Length == 18) Handoff.SetArcColor(math.saturate(values[15]), math.saturate(values[16]), math.saturate(values[17]));
            return true;
        }

        internal static int NormalizeRoadLabelFontPercent(int value)
        {
            return value >= 120 ? 120 : value >= 110 ? 110 : 100;
        }

        // Retain the saved bool for existing .coc files; the Options dropdown wraps it.
        [SettingsUIHidden]
        public bool RoadEngineerMatchHC { get; set; }

        [SettingsUIHidden]
        public bool RoadEngineerPositionSet { get; set; }

        [SettingsUIHidden]
        public int RoadEngineerOffsetX { get; set; }

        [SettingsUIHidden]
        public int RoadEngineerOffsetY { get; set; }

        internal void ResetMeasureLineStyle()
        {
            MeasureLineR = kDefaultMeasureLineR;
            MeasureLineG = kDefaultMeasureLineG;
            MeasureLineB = kDefaultMeasureLineB;
            MeasureLineWidth = kDefaultMeasureLineWidth;
            MeasurePointPercent = 100;
            MeasureGeometryScaleWithZoom = true;
        }

        internal void ResetRoadEngineerAppearance()
        {
            RoadBadgeR = kDefaultRoadBadgeR;
            RoadBadgeG = kDefaultRoadBadgeG;
            RoadBadgeB = kDefaultRoadBadgeB;
            RoadBadgeA = 1f;
            RoadBadgeNativeBackground = false;
            RoadBadgeCustomText = true;
            RoadBadgeTextR = 1f;
            RoadBadgeTextG = 235f / 255f;
            RoadBadgeTextB = 128f / 255f;
            RoadEngineerUseUnits = false;
            RoadDistanceDecimals = RoadAngleDecimals = 2;
            RoadPreciseFloatingLabels = false;
            RoadLabelFontPercent = 100;
            RoadLabelBold = false;
            RoadSmoothRecovery = true;
            RoadQuadrantBearing = false;
            RoadLabelsHidden = false;
            RoadCustomPreset = string.Empty;
            RoadLastBuiltinPreset = string.Empty;
            RoadAutomaticPresetBackup = string.Empty;
            RoadEngineerEnabled = true;
            RoadEngineerMatchHC = true;
            RoadEngineerPanelOpacity = 80;
            RulerSettingsExpanded = true;
            MeasureSurface = true;
            MeasureSnapNodes = true;
            MeasureSegmentSlopes = false;
            ResetMeasureTextStyle();
            ResetMeasureBackgroundStyle();
            MeasureLiveAngle = false;
            MeasureExtraHints = true;
            HideAreaMouseHints = false;
            MeasureFollowNetwork = true;
            ResetMeasureLineStyle();
            RoadEngineerPositionSet = false;
            RoadEngineerOffsetX = 0;
            RoadEngineerOffsetY = 0;
        }
    }
}
