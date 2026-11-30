// Copyright (C) 2026 River-Mochi.
// GPL-3.0-or-later with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION.
namespace RoadRailEngineer
{
    using Colossal.IO.AssetDatabase;
    using Game.Input;
    using Game.Modding;
    using Game.Settings;
    using Game.UI.Widgets;

    [FileLocation("ModsSettings/RoadRailEngineer/RoadRailEngineer")]
    [SettingsUITabOrder(Actions, KeyBindings, About)]
    [SettingsUIGroupOrder(kPanel, kKeyBindings, kAboutInfo, kAboutLinks, kDebug)]
    [SettingsUIShowGroupName(kPanel, kKeyBindings, kDebug)]
    public partial class RoadRailEngineerSettings : ModSetting
    {
        public const string Actions = "Actions";
        public const string KeyBindings = "KeyBindings";
        public const string About = "About";
        internal const string kAboutInfo = "kAboutInfo";
        internal const string kAboutLinks = "kAboutLinks";
        internal const string kDebug = "kDebug";

        [SettingsUISection(About, kAboutInfo)]
        public string NameText => Mod.ModName;

        [SettingsUISection(About, kAboutInfo)]
        public string VersionText => Mod.ModVersion + " " + Mod.BuildDisplayName;

        [SettingsUIButton]
        [SettingsUISection(About, kAboutLinks)]
        public bool OpenParadox
        {
            set
            {
                if (!value) return;
                try
                {
                    UnityEngine.Application.OpenURL("https://mods.paradoxplaza.com/authors/River-mochi/cities_skylines_2?games=cities_skylines_2&orderBy=desc&sortBy=best&time=alltime");
                }
                catch (System.Exception ex)
                {
                    CS2Shared.RiverMochi.LogUtils.WarnOnce("open-paradox", () => "Failed to open Paradox Mods: " + ex.Message, ex);
                }
            }
        }
        internal const string kPanel = "kPanel";
        internal const string kKeyBindings = "kKeyBindings";

        internal const int kLauncherTopLeft = 0;
        internal const int kLauncherTopRight = 1;
        internal const int kLauncherUniversalMenu = 2;

        private int m_LauncherLocation = kLauncherTopRight;

        [SettingsUIDropdown(typeof(RoadRailEngineerSettings), nameof(GetLauncherLocationItems))]
        [SettingsUISection(Actions, kPanel)]
        public int LauncherLocation
        {
            get => m_LauncherLocation;
            set => m_LauncherLocation = value == kLauncherTopLeft || value == kLauncherUniversalMenu
                ? value : kLauncherTopRight;
        }

        public DropdownItem<int>[] GetLauncherLocationItems()
        {
            return new[]
            {
                new DropdownItem<int> { value = kLauncherTopRight, displayName = GetLauncherLocationLocaleID("TopRight") },
                new DropdownItem<int> { value = kLauncherTopLeft, displayName = GetLauncherLocationLocaleID("TopLeft") },
                new DropdownItem<int> { value = kLauncherUniversalMenu, displayName = GetLauncherLocationLocaleID("UniversalMenu") },
            };
        }

        public string GetLauncherLocationLocaleID(string valueName)
        {
            return "Options[" + id + ".LauncherLocation." + valueName + "]";
        }

        [SettingsUIHidden]
        public bool RoadAngleTooltipsHidden { get; set; }

        [SettingsUISection(KeyBindings, kKeyBindings)]
        [SettingsUIKeyboardBinding(BindingKeyboard.None, Mod.kTogglePanelActionName)]
        public ProxyBinding TogglePanelBinding { get; set; }

        // HC's existing L shortcut is forwarded while RRE owns the filter.
        [SettingsUISection(KeyBindings, kKeyBindings)]
        [SettingsUIKeyboardBinding(BindingKeyboard.None, Mod.kToggleRoadAngleTooltipsActionName)]
        public ProxyBinding ToggleRoadAngleTooltipsBinding { get; set; }

        [SettingsUISection(KeyBindings, kKeyBindings)]
        [SettingsUIKeyboardBinding(BindingKeyboard.None, Mod.kToggleRoadLabelsActionName)]
        public ProxyBinding ToggleRoadLabelsBinding { get; set; }

        public RoadRailEngineerSettings(IMod mod) : base(mod)
        {
            SetDefaults();
        }

        public override void SetDefaults()
        {
            RoadAngleTooltipsHidden = true;
            LauncherLocation = kLauncherTopRight;
            ResetRoadEngineerAppearance();
        }
    }
}
