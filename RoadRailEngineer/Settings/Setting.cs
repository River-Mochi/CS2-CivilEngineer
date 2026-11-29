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
    [SettingsUITabOrder(Actions, KeyBindings)]
    [SettingsUIGroupOrder(kPanel, kKeyBindings)]
    [SettingsUIShowGroupName(kPanel, kKeyBindings)]
    public partial class RoadRailEngineerSettings : ModSetting
    {
        public const string Actions = "Actions";
        public const string KeyBindings = "KeyBindings";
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
