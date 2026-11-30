// <copyright file="LocaleEN.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// File: Localization/LocaleEN.cs
// Purpose: English (en-US) strings for the Options Menu.
// Strings for the in-city cohtml panel live separately in L10n/lang/en-US.json.

namespace RoadRailEngineer
{
    using System.Collections.Generic;
    using Colossal;

    public class LocaleEN : IDictionarySource
    {
        private readonly RoadRailEngineerSettings m_Settings;

        public LocaleEN(RoadRailEngineerSettings settings)
        {
            m_Settings = settings;
        }

        public IEnumerable<KeyValuePair<string, string>> ReadEntries(
            IList<IDictionaryEntryError> errors,
            Dictionary<string, int> indexCounts)
        {
            return new Dictionary<string, string>
            {
                { m_Settings.GetSettingsLocaleID(), Mod.ModName },
                { m_Settings.GetOptionTabLocaleID(RoadRailEngineerSettings.Actions), "Actions" },
                { m_Settings.GetOptionTabLocaleID(RoadRailEngineerSettings.KeyBindings), "Key Bindings" },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kPanel), "Panel" },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kKeyBindings), "Key bindings" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.LauncherLocation)), "▪ Panel button location" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.LauncherLocation)),
                    "Choose the top right or left corner, or Universal Mod Menu only.\n\n**Universal Mod Menu** = Paradox icon at the bottom right.\nThe corner button moves immediately." },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "Top left + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "Top right + Universal (default)" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Universal Mod Menu only" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.MeasurementSystem)), "▪ Units Format" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.MeasurementSystem)), "**Same as game (default)** = Follow the game's unit setting.\n\n**Metric** = Metres.\n**US Imperial** = Yards for distance; feet for height and radius.\n\nThe in-city U button uses 8 m construction units for distance." },
                { m_Settings.GetMeasurementSystemLocaleID("Game"), "Same as game (default)" },
                { m_Settings.GetMeasurementSystemLocaleID("Metric"), "Metric" },
                { m_Settings.GetMeasurementSystemLocaleID("Imperial"), "US Imperial" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerPanelStyle)), "▪ Panel Style" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerPanelStyle)), "Choose a black or vanilla-like blue-gray panel.\n\nOpacity changes the background only." },
                { m_Settings.GetPanelStyleLocaleID("Black"), "Minimalist black (Default)" },
                { m_Settings.GetPanelStyleLocaleID("BlueGray"), "Vanilla blue-gray" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerPanelOpacity)), "▪ Panel Opacity" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerPanelOpacity)), "Adjust only the panel background; text and icons stay opaque." },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.DumpNetworkSlopeLimits)), "Log network slope limits" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.DumpNetworkSlopeLimits)), "Development report: scan loaded road, path and track prefabs once. Write their runtime and asset slope limits to RoadRailEngineer.log." },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerEnabled)), "▪ Auto show panel" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerEnabled)), "**On (recommended)** = Open while drawing roads or tracks.\n\n**Off** = Open with either protractor button or the hotkey.\n\nSmart Drawing Labels work whether the panel is open or closed.\n\nDrag the panel anywhere; its position is saved. Close it anytime with X. It reopens next time you enter a drawing tool." },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadAngleTooltipsBinding)), "Smart Drawing Labels" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadAngleTooltipsBinding)),
                    "Toggle Smart Drawing Labels while drawing roads, paths or tracks.\n\nSmarter positioning, fewer overlaps, smoother movement.\nHides extra hints but keeps measurements.\n\nDefault = L. Clear the shortcut if unwanted."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "Smart Drawing Labels" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadLabelsBinding)), "Eyeball - Toggle road/rail drawing labels On/Off" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadLabelsBinding)), "Show/hide drawing labels on roads, paths or tracks.\n\nUnbound by default." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "Eyeball - Toggle road/rail drawing labels On/Off" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.TogglePanelBinding)), "Toggle main Engineer panel On/Off" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "Toggle main Engineer panel On/Off" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.TogglePanelBinding)), "Open or close the Engineering panel.\n\nDefault = Shift + L. Useful in the Editor.\nClear the shortcut if you prefer not to use it." },
                { m_Settings.GetOptionTabLocaleID(RoadRailEngineerSettings.About), "About" },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kAboutLinks), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.NameText)), "Mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.NameText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.VersionText)), "Version" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.VersionText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.OpenParadox)), "River-Mochi's Paradox Mods" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.OpenParadox)), "**Open the author's Paradox Mods page.**" },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kDebug), "Debug" },
            };
        }

        public void Unload() { }
    }
}
