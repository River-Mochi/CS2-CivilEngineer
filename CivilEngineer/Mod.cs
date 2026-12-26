// <copyright file="Mod.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// File: Mod.cs
// Purpose: Mod entrypoint; registers settings, localization, systems, keybindings, and the dedicated mod log.

namespace CivilEngineer
{
    using System.Reflection;
    using CivilEngineer.Systems;
    using CivilEngineer.UI;
    using Colossal.IO.AssetDatabase;
    using Colossal.Localization;
    using Colossal.Logging;
    using CS2Shared.RiverMochi;
    using Game;
    using Game.Modding;
    using Game.SceneFlow;
    using Unity.Entities;

    public sealed class Mod : IMod
    {
        public const string ModName = "Civil Engineer";
        public const string ModId = "CivilEngineer";
        public const string ModTag = "[CIV]";

        internal const string kTogglePanelActionName = "TogglePanel";
        internal const string kToggleRoadAngleTooltipsActionName = "ToggleRoadAngleTooltips";
        internal const string kToggleRoadLabelsActionName = "ToggleRoadLabels";
        internal const string kToggleSmoothGlideActionName = "ToggleSmoothGlide";

        // AssemblyVersion is fixed for cross-mod compatibility; FileVersion tracks the release.
        public static readonly string ModVersion = GetModVersion();

#if DEBUG
        public const string BuildDisplayName = "Debug";
#else
        public const string BuildDisplayName = "Release";
#endif

        private static bool s_BannerLogged;

        public static readonly ILog s_Log =
            LogManager.GetLogger(ModId).SetShowsErrorsInUI(false);

        public static CivilEngineerSettings? Settings { get; private set; }

        private static string GetModVersion()
        {
            string? fileVersion = Assembly.GetExecutingAssembly()
                .GetCustomAttribute<AssemblyFileVersionAttribute>()?.Version;

            return System.Version.TryParse(fileVersion, out System.Version? version)
                && version != null && version.Build >= 0
                ? version.ToString(3)
                : "Unknown";
        }

        public void OnLoad(UpdateSystem updateSystem)
        {
            ShellOpen.Configure(s_Log, ModId, ModTag);

            if (!s_BannerLogged)
            {
                s_BannerLogged = true;

#if DEBUG
                LogUtils.Info($"{ModName} v{ModVersion} DEBUG loaded");
#else
                LogUtils.Info($"{ModName} v{ModVersion} loaded");
#endif
            }

            CivilEngineerSettings setting = new(this);
            Settings = setting;

            // Register localization before Options UI reads its labels.
            LocalizationManager localizationManager =
                GameManager.instance.localizationManager;

            localizationManager.AddSource("en-US", new LocaleEN(setting));
            localizationManager.AddSource("fr-FR", new LocaleFR(setting));
            localizationManager.AddSource("es-ES", new LocaleES(setting));
            localizationManager.AddSource("de-DE", new LocaleDE(setting));
            localizationManager.AddSource("it-IT", new LocaleIT(setting));
            localizationManager.AddSource("ja-JP", new LocaleJA(setting));
            localizationManager.AddSource("ko-KR", new LocaleKO(setting));
            localizationManager.AddSource("pl-PL", new LocalePL(setting));
            localizationManager.AddSource("pt-BR", new LocalePT_BR(setting));
            localizationManager.AddSource("pt-PT", new LocalePT_PT(setting));
            localizationManager.AddSource("zh-HANS", new LocaleZH_HANS(setting));
            localizationManager.AddSource("zh-HANT", new LocaleZH_HANT(setting));
            localizationManager.AddSource("th-TH", new LocaleTH(setting));
            localizationManager.AddSource("vi-VN", new LocaleVI(setting));
            localizationManager.AddSource("tr-TR", new LocaleTR(setting));

            // Normal CS2 settings startup. If loading fails, do not continue with
            // a partially initialized mod.
            AssetDatabase.global.LoadSettings(
                ModId,
                setting,
                new CivilEngineerSettings(this));

            LogUtils.Info(() => $"{ModTag} Loaded settings: CIV font {setting.RoadLabelFontPercent}%, "
                + $"Ruler line {System.Math.Round(setting.MeasureLineWidth / CivilEngineerSettings.kDefaultMeasureLineWidth * 100f)}%, "
                + $"points {setting.MeasurePointPercent}%, text {setting.MeasureTextPercent}%.");

            setting.RegisterInOptionsUI();
            setting.RegisterKeyBindings();

            World world = World.DefaultGameObjectInjectionWorld;

            // Single late filter: keep angle and length labels; move slope to
            // the cursor while hiding selected input, road-mode and cost hints.
            // Run after other UITooltip producers (including Extended Tooltip).
            updateSystem.UpdateAfter<RoadAngleTooltipFilterSystem>(
                SystemUpdatePhase.UITooltip);

            // Keep the system scheduled even when the button starts OFF. The system's
            // own first conditional handles the setting without toggling ECS Enabled.
            world.GetOrCreateSystemManaged<RoadAngleTooltipFilterSystem>().Enabled = true;

            updateSystem.UpdateAt<MeasureToolSystem>(SystemUpdatePhase.ToolUpdate);
            updateSystem.UpdateAt<MeasureAngleTooltipSystem>(SystemUpdatePhase.UITooltip);

            world.GetOrCreateSystemManaged<CivilEngineerUISystem>();
            updateSystem.UpdateAt<CivilEngineerUISystem>(
                SystemUpdatePhase.UIUpdate);
        }

        public void OnDispose()
        {
            Settings?.FlushPendingAppearanceSave();
            Handoff.Release();
            Settings?.UnregisterInOptionsUI();
            Settings = null;
        }
    }
}
