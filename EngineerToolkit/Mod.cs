// <copyright file="Mod.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// File: Mod.cs
// Purpose: Mod entrypoint; registers settings, localization, systems, keybindings, and the dedicated mod log.

namespace EngineerToolkit
{
    using System.Reflection;
    using Colossal.IO.AssetDatabase;
    using Colossal.Localization;
    using Colossal.Logging;
    using CS2Shared.RiverMochi;
    using Game;
    using Game.Modding;
    using Game.SceneFlow;
    using EngineerToolkit.Systems;
    using EngineerToolkit.UI;
    using Unity.Entities;

    public sealed class Mod : IMod
    {
        public const string ModName = "Engineer Toolkit";
        public const string ModId = "EngineerToolkit";
        public const string ModTag = "[ETK]";

        internal const string kTogglePanelActionName = "TogglePanel";
        internal const string kToggleRoadAngleTooltipsActionName = "ToggleRoadAngleTooltips";
        internal const string kToggleRoadLabelsActionName = "ToggleRoadLabels";
        internal const string kToggleSmoothGlideActionName = "ToggleSmoothGlide";

        public static readonly string ModVersion =
            Assembly.GetExecutingAssembly().GetName().Version?.ToString(3) ?? "1.0.0";

#if DEBUG
        public const string BuildDisplayName = "Debug";
#else
        public const string BuildDisplayName = "Release";
#endif

        private static bool s_BannerLogged;

        public static readonly ILog s_Log =
            LogManager.GetLogger(ModId).SetShowsErrorsInUI(false);

        public static EngineerToolkitSettings? Settings { get; private set; }

        public void OnLoad(UpdateSystem updateSystem)
        {
            LogUtils.Configure(ModId, s_Log);

            if (!s_BannerLogged)
            {
                s_BannerLogged = true;

#if DEBUG
                LogUtils.Info($"{ModName} v{ModVersion} DEBUG loaded");
#else
                LogUtils.Info($"{ModName} v{ModVersion} loaded");
#endif
            }

            EngineerToolkitSettings setting = new(this);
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
                new EngineerToolkitSettings(this));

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

            world.GetOrCreateSystemManaged<EngineerToolkitUISystem>();
            updateSystem.UpdateAt<EngineerToolkitUISystem>(
                SystemUpdatePhase.UIUpdate);
        }

        public void OnDispose()
        {
            Handoff.Release();
            Settings?.UnregisterInOptionsUI();
            Settings = null;
        }
    }
}
