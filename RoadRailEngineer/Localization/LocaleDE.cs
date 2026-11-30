// <copyright file="LocaleDE.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// File: Localization/LocaleDE.cs
// Purpose: German (de-DE) strings for the Options Menu.
// Strings for the in-city cohtml panel live separately in L10n/lang/de-DE.json.

namespace RoadRailEngineer
{
    using System.Collections.Generic;
    using Colossal;

    public class LocaleDE : IDictionarySource
    {
        private readonly RoadRailEngineerSettings m_Settings;

        public LocaleDE(RoadRailEngineerSettings settings)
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
                { m_Settings.GetOptionTabLocaleID(RoadRailEngineerSettings.Actions), "Aktionen" },
                { m_Settings.GetOptionTabLocaleID(RoadRailEngineerSettings.KeyBindings), "Tastenkürzel" },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kPanel), "Panel" },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kKeyBindings), "Tastenkürzel" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.LauncherLocation)), "▪ Position der Panel-Schaltfläche" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.LauncherLocation)),
                    "Wähle oben links, oben rechts oder das Universal Mod Menu. Die Schaltfläche wechselt beim Ändern dieser Einstellung sofort den Ort."
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "Oben links + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "Oben rechts + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Universal Mod Menu" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.MeasurementSystem)), "▪ Einheitenformat" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.MeasurementSystem)), "**Wie im Spiel (Standard)** = Spieleinstellung.\n\n**Metrisch** = Meter.\n**US-Einheiten** = Yards für Längen, Fuß für Höhen und Radien.\n\nU = 8 m." },
                { m_Settings.GetMeasurementSystemLocaleID("Game"), "Wie im Spiel (Standard)" },
                { m_Settings.GetMeasurementSystemLocaleID("Metric"), "Metrisch" },
                { m_Settings.GetMeasurementSystemLocaleID("Imperial"), "US-Einheiten" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerPanelStyle)), "▪ Panelstil" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerPanelStyle)), "Schwarzes oder blaugraues Panel. Die Deckkraft betrifft nur den Hintergrund." },
                { m_Settings.GetPanelStyleLocaleID("Black"), "Minimalistisches Schwarz (Standard)" },
                { m_Settings.GetPanelStyleLocaleID("BlueGray"), "Blaugrau wie im Spiel" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerPanelOpacity)), "▪ Panel-Deckkraft" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerPanelOpacity)), "Nur der Hintergrund wird transparenter; Text und Symbole bleiben sichtbar." },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.DumpNetworkSlopeLimits)), "Netz-Steigungsgrenzen protokollieren" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.DumpNetworkSlopeLimits)), "Entwicklungsbericht: Geladene Straßen-, Wege- und Gleis-Prefabs einmal prüfen. Laufzeit- und Asset-Grenzen in RoadRailEngineer.log schreiben." },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerEnabled)), "▪ Panel automatisch öffnen" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerEnabled)), "**Ein (empfohlen)** = Beim Straßen- oder Gleisbau öffnen.\n\n**Aus** = Über Winkelmesser, HC-Zahnrad oder Hotkey öffnen.\n\nDer Filter funktioniert auch bei geschlossenem Panel.\n\nPanel frei verschieben; die Position wird gespeichert. Mit X schließen; beim nächsten Werkzeugstart öffnet es sich wieder." },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadAngleTooltipsBinding)), "Straßenhinweise filtern" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadAngleTooltipsBinding)),
                    "Hotkey für weniger Hinweise beim Bau neuer Straßen oder Wege.\n" +
                    "Blendet Kosten, Platzieren/Rückgängig und Straßenmodus aus.\n" +
                    "Winkel und Längen bleiben sichtbar. Die Steigung steht am Mauszeiger, ohne Überlappung."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "Straßenhinweise filtern" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadLabelsBinding)), "Straßen-Labels ein/aus" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadLabelsBinding)), "Baumaße und Hinweise beim Straßen- oder Wegebau ein-/ausblenden.\nWarnungen und Anarchy-Status bleiben sichtbar. Standardmäßig unbelegt." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "Straßen-Labels ein/aus" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.TogglePanelBinding)), "Technikfenster öffnen/schließen" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "Technikfenster öffnen/schließen" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.TogglePanelBinding)), "Technikfenster öffnen/schließen. (HC gear / hotkey)" },
                { m_Settings.GetOptionTabLocaleID(RoadRailEngineerSettings.About), "Info" },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kAboutLinks), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.NameText)), "Mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.NameText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.VersionText)), "Version" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.VersionText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.OpenParadox)), "River-Mochis Paradox Mods" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.OpenParadox)), "**Paradox-Mods-Seite des Autors öffnen.**" },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kDebug), "Debug" },
            };
        }

        public void Unload() { }
    }
}
