// <copyright file="Setting.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

namespace CivilEngineer
{
    using Colossal.IO.AssetDatabase;
    using Game.Input;
    using Game.Modding;
    using Game.Settings;
    using Game.UI;
    using Game.UI.Widgets;

    [FileLocation("ModsSettings/CivilEngineer/CivilEngineer")]
    [SettingsUITabOrder(Actions, KeyBindings, About)]
    [SettingsUIGroupOrder(kDependency, kRealistic, kSpecialCases, kPanel, kKeyBindings, kAboutInfo, kAboutLinks, kDebug)]
    [SettingsUIShowGroupName(kDependency, kRealistic, kSpecialCases, kPanel, kKeyBindings, kDebug)]
    public partial class CivilEngineerSettings : ModSetting
    {
        internal const string kDependency = "kDependency";
        internal const string kHoverColorsUrl = "https://mods.paradoxplaza.com/mods/146044/Windows";

        public bool HideMissingHCNotice => Handoff.Status != Handoff.DependencyStatus.Missing;
        public bool HideIncompatibleHCNotice => Handoff.Status != Handoff.DependencyStatus.Incompatible;
        public bool HideHCLink => Handoff.Status == Handoff.DependencyStatus.Ready;

        [SettingsUIMultilineText]
        [SettingsUIHideByCondition(typeof(CivilEngineerSettings), nameof(HideMissingHCNotice))]
        [SettingsUISection(Actions, kDependency)]
        public string MissingHCNotice => string.Empty;

        [SettingsUIMultilineText]
        [SettingsUIHideByCondition(typeof(CivilEngineerSettings), nameof(HideIncompatibleHCNotice))]
        [SettingsUISection(Actions, kDependency)]
        public string IncompatibleHCNotice => string.Empty;

        [SettingsUIButton]
        [SettingsUISection(Actions, kDependency)]
        [SettingsUIHideByCondition(typeof(CivilEngineerSettings), nameof(HideHCLink))]
        public bool OpenHoverColors
        {
            set
            {
                if (!value) return;
                try { UnityEngine.Application.OpenURL(kHoverColorsUrl); }
                catch (System.Exception ex)
                {
                    CS2Shared.RiverMochi.LogUtils.WarnOnce("open-hover-colors", () => "[CIV] Failed to open Hover Colors page: " + ex.Message, ex);
                }
            }
        }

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
        internal const string kRealistic = "kRealistic";
        internal const string kSpecialCases = "kSpecialCases";
        internal const string kPanel = "kPanel";
        internal const string kKeyBindings = "kKeyBindings";

        internal const int kLauncherTopLeft = 0;
        internal const int kLauncherTopRight = 1;
        internal const int kLauncherUniversalMenu = 2;

        [SettingsUISection(Actions, kPanel)]
        [SettingsUISlider(min = 60, max = 100, step = 5, scalarMultiplier = 1, unit = Unit.kPercentage)]
        public int RoadEngineerPanelOpacity { get; set; } = 80;

        [SettingsUIDropdown(typeof(CivilEngineerSettings), nameof(GetPanelStyleItems))]
        [SettingsUISection(Actions, kPanel)]
        public int RoadEngineerPanelStyle
        {
            get => RoadEngineerMatchHC ? 1 : 0;
            set => RoadEngineerMatchHC = value == 1;
        }

        public DropdownItem<int>[] GetPanelStyleItems()
        {
            return new[]
            {
                new DropdownItem<int> { value = 0, displayName = GetPanelStyleLocaleID("Black") },
                new DropdownItem<int> { value = 1, displayName = GetPanelStyleLocaleID("BlueGray") },
            };
        }

        public string GetPanelStyleLocaleID(string valueName)
            => "Options[" + id + ".PanelStyle." + valueName + "]";

        private int m_LauncherLocation = kLauncherTopRight;

        [SettingsUIDropdown(typeof(CivilEngineerSettings), nameof(GetLauncherLocationItems))]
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
        public bool AreaEdgeLengths { get; set; }

        [SettingsUIHidden]
        public bool AreaTotals { get; set; } = true;

        private int m_MeasurementSystem;
        // 0 = game preference, 1 = metric, 2 = US customary.
        [SettingsUIDropdown(typeof(CivilEngineerSettings), nameof(GetMeasurementSystemItems))]
        [SettingsUISection(Actions, kPanel)]
        public int MeasurementSystem
        {
            get => m_MeasurementSystem;
            set => m_MeasurementSystem = value == 1 || value == 2 ? value : 0;
        }

        public DropdownItem<int>[] GetMeasurementSystemItems()
        {
            return new[]
            {
                new DropdownItem<int> { value = 0, displayName = GetMeasurementSystemLocaleID("Game") },
                new DropdownItem<int> { value = 1, displayName = GetMeasurementSystemLocaleID("Metric") },
                new DropdownItem<int> { value = 2, displayName = GetMeasurementSystemLocaleID("Imperial") },
            };
        }

        public string GetMeasurementSystemLocaleID(string valueName)
            => "Options[" + id + ".MeasurementSystem." + valueName + "]";

        private int m_EngineeringProfile;
        [SettingsUIDropdown(typeof(CivilEngineerSettings), nameof(GetEngineeringProfileItems))]
        [SettingsUISection(Actions, kRealistic)]
        public int EngineeringProfile
        {
            get => m_EngineeringProfile;
            set => m_EngineeringProfile = value >= 1 && value <= 5 ? value : 0;
        }

        // Player-selected special reference cases; Vanilla always ignores them.
        [SettingsUISection(Actions, kSpecialCases)]
        public bool MountainRoads { get; set; }

        private bool m_SanFranciscoTrams;
        private bool m_SanFranciscoCableCars;

        public bool DisableSanFranciscoTrams => SanFranciscoCableCars;
        public bool DisableSanFranciscoCableCars => SanFranciscoTrams;

        [SettingsUISection(Actions, kSpecialCases)]
        [SettingsUIDisableByCondition(typeof(CivilEngineerSettings), nameof(DisableSanFranciscoTrams))]
        public bool SanFranciscoTrams
        {
            get => m_SanFranciscoTrams;
            set
            {
                m_SanFranciscoTrams = value;
                if (value) m_SanFranciscoCableCars = false;
            }
        }

        [SettingsUISection(Actions, kSpecialCases)]
        [SettingsUIDisableByCondition(typeof(CivilEngineerSettings), nameof(DisableSanFranciscoCableCars))]
        public bool SanFranciscoCableCars
        {
            get => m_SanFranciscoCableCars;
            set
            {
                m_SanFranciscoCableCars = value;
                if (value) m_SanFranciscoTrams = false;
            }
        }

        [SettingsUISection(Actions, kSpecialCases)]
        public bool SBahnSubways { get; set; }

        public DropdownItem<int>[] GetEngineeringProfileItems()
        {
            return new[]
            {
                new DropdownItem<int> { value = 0, displayName = GetEngineeringProfileLocaleID("Adaptive") },
                new DropdownItem<int> { value = 3, displayName = GetEngineeringProfileLocaleID("China") },
                new DropdownItem<int> { value = 2, displayName = GetEngineeringProfileLocaleID("Germany") },
                new DropdownItem<int> { value = 5, displayName = GetEngineeringProfileLocaleID("India") },
                new DropdownItem<int> { value = 4, displayName = GetEngineeringProfileLocaleID("Japan") },
                new DropdownItem<int> { value = 1, displayName = GetEngineeringProfileLocaleID("USA") },
            };
        }

        public string GetEngineeringProfileLocaleID(string valueName)
            => "Options[" + id + ".EngineeringProfile." + valueName + "]";

        [SettingsUISection(Actions, kPanel)]
        public bool ShowNetworkCost { get; set; }

        [SettingsUISection(Actions, kPanel)]
        public bool RoadEngineerEnabled { get; set; } = true;

        [SettingsUIHidden]
        public bool RoadAngleTooltipsHidden { get; set; }

        [SettingsUISection(KeyBindings, kKeyBindings)]
        [SettingsUIKeyboardBinding(BindingKeyboard.L, Mod.kTogglePanelActionName, shift: true)]
        public ProxyBinding TogglePanelBinding { get; set; }

        // CIV is the sole owner of the drawing-label shortcut.
        [SettingsUISection(KeyBindings, kKeyBindings)]
        [SettingsUIKeyboardBinding(BindingKeyboard.None, Mod.kToggleRoadAngleTooltipsActionName)]
        public ProxyBinding ToggleRoadAngleTooltipsBinding { get; set; }

        [SettingsUISection(KeyBindings, kKeyBindings)]
        [SettingsUIKeyboardBinding(BindingKeyboard.None, Mod.kToggleSmoothGlideActionName)]
        public ProxyBinding ToggleSmoothGlideBinding { get; set; }

        [SettingsUISection(KeyBindings, kKeyBindings)]
        [SettingsUIKeyboardBinding(BindingKeyboard.None, Mod.kToggleRoadLabelsActionName)]
        public ProxyBinding ToggleRoadLabelsBinding { get; set; }

        public CivilEngineerSettings(IMod mod) : base(mod)
        {
            SetDefaults();
        }

        public override void SetDefaults()
        {
            RoadAngleTooltipsHidden = true;
            LauncherLocation = kLauncherTopRight;
            MeasurementSystem = 0;
            AreaEdgeLengths = false;
            AreaTotals = true;
            EngineeringProfile = 0;
            MountainRoads = false;
            SanFranciscoTrams = false;
            SanFranciscoCableCars = false;
            SBahnSubways = false;
            ShowNetworkCost = false;
            RoadEngineerExpandSettings = true;
            RoadEngineerFullView = true;
            ShowRoadSpeed = true;
            ShowRoadDirection = true;
            ShowReplaceSpeed = true;
            SpeedDisplayUnits = 0;
            ResetRoadEngineerAppearance();
        }
    }
}
