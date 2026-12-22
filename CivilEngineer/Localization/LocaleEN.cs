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

namespace CivilEngineer
{
    using System.Collections.Generic;
    using Colossal;

    public class LocaleEN : IDictionarySource
    {
        private readonly CivilEngineerSettings m_Settings;

        public LocaleEN(CivilEngineerSettings settings)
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
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.Actions), "Actions" },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.KeyBindings), "Key Bindings" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kRealistic), "Realistic Guidance" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kPanel), "Panel" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kKeyBindings), "Key bindings" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.LauncherLocation)), "▪ Panel button location" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.LauncherLocation)),
                    "Choose a top corner + Universal Mod Menu, or the menu only.\n\n**Universal Mod Menu** = Paradox icon at the bottom right.\nThe corner button moves immediately." },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "Top left + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "Top right + Universal (default)" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Universal Mod Menu only" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)), "▪ Units Format" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)), "**Same as game (default)** = Follow the game's unit setting.\n\n**Metric** = metres.\n**US Imperial** = yards for length and distance; feet for height and radius.\n\nIn-city U = 8 m per zoning cell, for length and distance only." },
                { m_Settings.GetMeasurementSystemLocaleID("Game"), "Same as game (default)" },
                { m_Settings.GetMeasurementSystemLocaleID("Metric"), "Metric" },
                { m_Settings.GetMeasurementSystemLocaleID("Imperial"), "US Imperial" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)), "▪ Realistic Slope + Curves" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)),
                    "These advisors change color indicators to yellow or red for\n" +
                    "- **Slope or curve Rmin.**\n"+
                    "- Does not change when the game stops prevents building.\n"+
                    "- Also helps to get an idea of the real limits if Anarchy is on and all vanilla warnings are disabled.\n" +
                    "**Vanilla:** red color aligns with game triggersthat block excessive slope.\n" +
                    "**USA:** local/collector roads, freeways; conventional rail, 2%.\n" +
                    "**China:** urban roads, highways; mixed-traffic rail, 0.6%.\n" +
                    "**Germany:** urban/rural roads, Autobahn; main-line rail, 1.25% and 300 m.\n" +
                    "**India:** district roads, highways, expressways; broad-gauge rail, about 0.67%.\n" +
                    "**Japan:** narrow urban roads, highways; conventional rail, 2.5%.\n" +
                    "Uses default nominal speeds. All reference examples, not construction limits.\n"+
                    "Curve Rmin is the minimum radius for a given speed, based on the default nominal speeds."
                },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MountainRoads)), "Mountain roads (USA)" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MountainRoads)), "Mountain grades of 9–17% on local/collector roads (up to 60 mph), 5–6% on freeways (50–60 mph bands). Colors only; game limits stay." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)), "San Francisco trams" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)), "9% J-Church slope example for tram tracks and roads with tram lanes. Colors only; game limits stay." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SanFranciscoCableCars)), "San Francisco cable cars" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SanFranciscoCableCars)), "21% Powell-Hyde cable-car slope example. Uses tram tracks and roads with tram lanes as a proxy; overrides the 9% tram option. Colors only; game limits stay." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SBahnSubways)), "S-Bahn-style subways" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SBahnSubways)), "4% passenger-only slope example for steep urban subway routes, rather than freight/main-line tracks. Colors only; game limits stay." },
                { m_Settings.GetEngineeringProfileLocaleID("Adaptive"), "Vanilla" },
                { m_Settings.GetEngineeringProfileLocaleID("USA"), "USA" },
                { m_Settings.GetEngineeringProfileLocaleID("Germany"), "Germany" },
                { m_Settings.GetEngineeringProfileLocaleID("China"), "China" },
                { m_Settings.GetEngineeringProfileLocaleID("Japan"), "Japan" },
                { m_Settings.GetEngineeringProfileLocaleID("India"), "India" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)), "▪ Panel Style" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)), "Choose a black or vanilla-like blue-gray panel.\n\nOpacity changes the background only." },
                { m_Settings.GetPanelStyleLocaleID("Black"), "Minimalist black (Default)" },
                { m_Settings.GetPanelStyleLocaleID("BlueGray"), "Vanilla blue-gray" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)), "▪ Panel Opacity" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)), "Adjust only the panel background; text and icons stay opaque." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)), "Log network slope limits" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)),
                    "Write loaded road, path and track slope limits to CivilEngineer.log.\n\n" +
                    "The report explains the current game limit and loaded asset limit."
                },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenLog)), "Open Log" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenLog)), "Opens CivilEngineer.log, or the Logs folder if missing." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)), "▪ Show cost in CIV Stats" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)),
                    "Show vanilla construction cost in the last row of CIV Stats.\n\n" +
                    "Off by default. No extra floating label."
                },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)), "▪ Auto show panel" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)), "**On (recommended)** = Open while drawing roads, paths or tracks.\n\n**Off** = Open with a protractor button or the panel shortcut.\n\nSmart Labels work even with the panel closed.\nDrag to move the panel; its position is saved automatically.\nX closes it for now. With Auto show ON, it reopens next time you enter a drawing tool." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)), "Smart Labels" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)),
                    "Toggle Smart Labels while drawing roads, paths or tracks.\n\nSmarter placement, fewer overlaps.\nHides cost and mouse hints, but keeps measurements and warnings.\n\nDefault = L. Clear the shortcut if unwanted."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "Smart Labels" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)), "Eyeball, show/hide labels" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)), "**Not set = default** so players can set what they like.\nInstantly show or hide measurement labels while drawing networks (e.g., roads, rails)." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "Eyeball, show/hide labels" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)), "Smooth Glide" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)),
                    "Toggle Smooth Glide for drawing labels. Requires Smart Labels.\n\n" +
                    "Unbound by default.\n" +
                    "You can also delete any hotkey you don't want to set."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleSmoothGlideActionName), "Smooth Glide" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)), "Open/close engineering panel" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "Open/close engineering panel" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)), "Open or close the Engineering panel.\n\nDefault = Shift + L. Useful in the Editor.\nClear the shortcut if you prefer not to use it." },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.About), "About" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutLinks), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.NameText)), "Mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.NameText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.VersionText)), "Version" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.VersionText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenParadox)), "River-Mochi's Paradox Mods" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenParadox)), "**Open the author's Paradox Mods page.**" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kDebug), "Debug" },
            };
        }

        public void Unload() { }
    }
}
