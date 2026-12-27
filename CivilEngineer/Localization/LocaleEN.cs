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
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kDependency), "Required Mod" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MissingHCNotice)),
                    "<Install Hover Colors> to use CIV.\n" +
                    "Use the button below, then restart the game."
                },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MissingHCNotice)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.IncompatibleHCNotice)),
                    "<Update Hover Colors> to use CIV.\n" +
                    "Use the button below, then restart the game."
                },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.IncompatibleHCNotice)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenHoverColors)), "Get Hover Colors" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenHoverColors)), "Open the required mod on Paradox Mods." },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.KeyBindings), "Key Bindings" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kRealistic), "Realistic Guidance" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kSpecialCases), "Special slope overrides" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kPanel), "Panel" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kKeyBindings), "Key bindings" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.LauncherLocation)), "▪ Panel button location" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.LauncherLocation)),
                    "Choose a top corner + Universal Mod Menu, or the menu only.\n" +
                    "\n" +
                    "**Universal Mod Menu** = Paradox icon at the bottom right.\n" +
                    "The corner button moves immediately."
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "Top left + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "Top right + Universal (default)" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Universal Mod Menu only" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)), "▪ Units Format" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)),
                    "**Same as game (default):** Follow the game's unit setting.\n" +
                    "**Metric:** Metres.\n" +
                    "**US Imperial:** Yards for length and distance; feet for height and radius.\n" +
                    "\n" +
                    "In-city <U = 8 m> per zoning cell, for length and distance only."
                },
                { m_Settings.GetMeasurementSystemLocaleID("Game"), "Same as game (default)" },
                { m_Settings.GetMeasurementSystemLocaleID("Metric"), "Metric" },
                { m_Settings.GetMeasurementSystemLocaleID("Imperial"), "US Imperial" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)), "▪ Realistic Slope + Curves" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)),
                    "Advisory colors turn yellow or red for **slope and curve Rmin**.\n" +
                    "- Does not change construction limits.\n" +
                    "- Useful with Anarchy when vanilla warnings are disabled.\n" +
                    "- Special slope overrides below work with any country, not Vanilla.\n" +
                    "\n" +
                    "**Vanilla:** Red follows the game's excessive-slope warning.\n" +
                    "**USA:** Local/collector roads, speed-based highway curves; conventional rail <2%>.\n" +
                    "**China:** Urban roads, modern highways; mixed-traffic rail <0.6%>.\n" +
                    "**Germany:** Urban/rural roads, Autobahn; main-line rail <1.25%, Rmin 300 m>.\n" +
                    "**India:** District roads, highways, expressways; broad-gauge rail <about 0.67%>.\n" +
                    "**Japan:** Narrow urban roads, highways; conventional rail <2.5%>.\n" +
                    "\n" +
                    "**Curve Rmin** = minimum curve radius for the default nominal speed.\n" +
                    "These are approximate references, not construction limits."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MountainRoads)), "Mountain roads (USA)" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MountainRoads)),
                    "**Mountain road references (USA)**\n" +
                    "- <Local/collector roads: 9–17%> (up to 60 mph).\n" +
                    "- <Highways: 5–6%> (50–60 mph bands).\n\n" +
                    "▪ Works with any country profile; inactive in Vanilla.\n" +
                    "\n" +
                    "▪ Advisory colors only; game limits stay unchanged."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)), "San Francisco trams" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)),
                    "**J-Church slope example:** <9%>.\n" +
                    "Applies to tram tracks and roads with tram lanes.\n" +
                    "Choose only one San Francisco option.\n" +
                    "▪ Works with any country profile; inactive in Vanilla.\n" +
                    "\n" +
                    "▪ Advisory colors only; game limits stay unchanged."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SanFranciscoCableCars)), "San Francisco cable cars" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SanFranciscoCableCars)),
                    "**Powell-Hyde slope example:** <21%>.\n" +
                    "Uses tram tracks and roads with tram lanes as substitutes for cable cars.\n" +
                    "Choose only one San Francisco option.\n" +
                    "▪ Works with any country profile; inactive in Vanilla.\n" +
                    "\n" +
                    "▪ Advisory colors only; game limits stay unchanged."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SBahnSubways)), "S-Bahn-style subways" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SBahnSubways)),
                    "**Steep urban passenger routes:** <4%> slope reference.\n" +
                    "Applies to subways, not freight or main-line tracks.\n" +
                    "▪ Works with any country profile; inactive in Vanilla.\n" +
                    "\n" +
                    "▪ Advisory colors only; game limits stay unchanged."
                },
                { m_Settings.GetEngineeringProfileLocaleID("Adaptive"), "Vanilla" },
                { m_Settings.GetEngineeringProfileLocaleID("USA"), "USA" },
                { m_Settings.GetEngineeringProfileLocaleID("Germany"), "Germany" },
                { m_Settings.GetEngineeringProfileLocaleID("China"), "China" },
                { m_Settings.GetEngineeringProfileLocaleID("Japan"), "Japan" },
                { m_Settings.GetEngineeringProfileLocaleID("India"), "India" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)), "▪ Panel Style" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)),
                    "Choose **Black minimalist** or **Vanilla blue-gray**.\n" +
                    "Opacity changes the background only."
                },
                { m_Settings.GetPanelStyleLocaleID("Black"), "Black minimalist" },
                { m_Settings.GetPanelStyleLocaleID("BlueGray"), "Vanilla blue-gray (Default)" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)), "▪ Panel Opacity" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)),
                    "Adjust the **panel background** only.\n" +
                    "Text and icons stay opaque."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)), "Log network slope limits" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)),
                    "Write loaded road, path and track slope limits to <CivilEngineer.log>.\n" +
                    "\n" +
                    "The report explains the current game limit and loaded asset limit."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenLog)), "Open Log" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenLog)),
                    "Open <CivilEngineer.log>, or the Logs folder if missing."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)), "▪ Show cost in CIV Stats" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)),
                    "Show vanilla construction cost in the last row of **CIV Stats**.\n" +
                    "\n" +
                    "<Off by default>. No extra floating label."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)), "▪ Auto show panel" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)),
                    "**On (recommended):** Open while drawing roads, paths or tracks.\n" +
                    "**Off:** Open with a protractor button or panel shortcut.\n" +
                    "\n" +
                    "- Smart Labels work even with the panel closed.\n" +
                    "- Drag to move; position is saved automatically.\n" +
                    "- X closes temporarily. With Auto show ON, the panel reopens next time you enter a drawing tool."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)), "Smart Labels" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)),
                    "Toggle **Smart Labels** while drawing roads, paths or tracks.\n" +
                    "- Smarter placement, fewer overlaps.\n" +
                    "- Hides cost and mouse hints; keeps measurements and warnings.\n" +
                    "\n" +
                    "<Unbound by default>. Choose your own shortcut."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "Smart Labels" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)), "Eyeball, show/hide labels" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)),
                    "Instantly show or hide measurement labels while drawing networks.\n" +
                    "\n" +
                    "<Unbound by default>. Choose your own shortcut."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "Eyeball, show/hide labels" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)), "Smooth Glide" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)),
                    "Toggle **Smooth Glide** for drawing labels.\n" +
                    "Requires Smart Labels.\n" +
                    "\n" +
                    "<Unbound by default>. Clear any unwanted shortcut."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleSmoothGlideActionName), "Smooth Glide" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)), "Open/close engineering panel" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "Open/close engineering panel" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)),
                    "Open or close the engineering panel.\n" +
                    "Useful in the Editor.\n" +
                    "\n" +
                    "Default: <Shift + L>. Clear the shortcut if unwanted."
                },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.About), "About" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutLinks), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.NameText)), "Mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.NameText)), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.VersionText)), "Version" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.VersionText)), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenParadox)), "River-Mochi's Paradox Mods" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenParadox)),
                    "Open **River-Mochi's Paradox Mods** page."
                },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kDebug), "Debug" },
            };
        }

        public void Unload() { }
    }
}
