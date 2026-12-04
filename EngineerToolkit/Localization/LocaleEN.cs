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

namespace EngineerToolkit
{
    using System.Collections.Generic;
    using Colossal;

    public class LocaleEN : IDictionarySource
    {
        private readonly EngineerToolkitSettings m_Settings;

        public LocaleEN(EngineerToolkitSettings settings)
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
                { m_Settings.GetOptionTabLocaleID(EngineerToolkitSettings.Actions), "Actions" },
                { m_Settings.GetOptionTabLocaleID(EngineerToolkitSettings.KeyBindings), "Key Bindings" },
                { m_Settings.GetOptionGroupLocaleID(EngineerToolkitSettings.kPanel), "Panel" },
                { m_Settings.GetOptionGroupLocaleID(EngineerToolkitSettings.kKeyBindings), "Key bindings" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.LauncherLocation)), "▪ Panel button location" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.LauncherLocation)),
                    "Choose a top corner + Universal Mod Menu, or the menu only.\n\n**Universal Mod Menu** = Paradox icon at the bottom right.\nThe corner button moves immediately." },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "Top left + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "Top right + Universal (default)" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Universal Mod Menu only" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.MeasurementSystem)), "▪ Units Format" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.MeasurementSystem)), "**Same as game (default)** = Follow the game's unit setting.\n\n**Metric** = metres.\n**US Imperial** = yards for length and distance; feet for height and radius.\n\nIn-city U = 8 m per zoning cell, for length and distance only." },
                { m_Settings.GetMeasurementSystemLocaleID("Game"), "Same as game (default)" },
                { m_Settings.GetMeasurementSystemLocaleID("Metric"), "Metric" },
                { m_Settings.GetMeasurementSystemLocaleID("Imperial"), "US Imperial" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.RoadEngineerPanelStyle)), "▪ Panel Style" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.RoadEngineerPanelStyle)), "Choose a black or vanilla-like blue-gray panel.\n\nOpacity changes the background only." },
                { m_Settings.GetPanelStyleLocaleID("Black"), "Minimalist black (Default)" },
                { m_Settings.GetPanelStyleLocaleID("BlueGray"), "Vanilla blue-gray" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.RoadEngineerPanelOpacity)), "▪ Panel Opacity" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.RoadEngineerPanelOpacity)), "Adjust only the panel background; text and icons stay opaque." },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.DumpNetworkSlopeLimits)), "Log network slope limits" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.DumpNetworkSlopeLimits)), "Development report: scan loaded road, path and track prefabs once. Write their runtime and asset slope limits to EngineerToolkit.log." },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.RoadEngineerEnabled)), "▪ Auto show panel" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.RoadEngineerEnabled)), "**On (recommended)** = Open while drawing roads, paths or tracks.\n\n**Off** = Open with a protractor button or the panel shortcut.\n\nSmart Labels work even with the panel closed.\nDrag to move the panel; its position is saved automatically.\nX closes it for now. With Auto show ON, it reopens next time you enter a drawing tool." },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.ToggleRoadAngleTooltipsBinding)), "Smart Labels" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.ToggleRoadAngleTooltipsBinding)),
                    "Toggle Smart Labels while drawing roads, paths or tracks.\n\nSmarter placement, fewer overlaps.\nHides cost and mouse hints, but keeps measurements and warnings.\n\nDefault = L. Clear the shortcut if unwanted."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "Smart Labels" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.ToggleRoadLabelsBinding)), "Show/hide drawing labels (eye)" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.ToggleRoadLabelsBinding)), "Show/hide drawing labels on roads, paths or tracks.\n\nUnbound by default." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "Show/hide drawing labels (eye)" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.ToggleSmoothGlideBinding)), "Smooth Glide" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.ToggleSmoothGlideBinding)), "Toggle Smooth Glide for drawing labels. Requires Smart Labels.\n\nUnbound by default." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleSmoothGlideActionName), "Smooth Glide" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.TogglePanelBinding)), "Open/close engineering panel" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "Open/close engineering panel" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.TogglePanelBinding)), "Open or close the Engineering panel.\n\nDefault = Shift + L. Useful in the Editor.\nClear the shortcut if you prefer not to use it." },
                { m_Settings.GetOptionTabLocaleID(EngineerToolkitSettings.About), "About" },
                { m_Settings.GetOptionGroupLocaleID(EngineerToolkitSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(EngineerToolkitSettings.kAboutLinks), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.NameText)), "Mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.NameText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.VersionText)), "Version" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.VersionText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.OpenParadox)), "River-Mochi's Paradox Mods" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.OpenParadox)), "**Open the author's Paradox Mods page.**" },
                { m_Settings.GetOptionGroupLocaleID(EngineerToolkitSettings.kDebug), "Debug" },
            };
        }

        public void Unload() { }
    }
}
