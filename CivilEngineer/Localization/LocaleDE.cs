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

namespace EngineerToolkit
{
    using System.Collections.Generic;
    using Colossal;

    public class LocaleDE : IDictionarySource
    {
        private readonly EngineerToolkitSettings m_Settings;

        public LocaleDE(EngineerToolkitSettings settings)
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
                { m_Settings.GetOptionTabLocaleID(EngineerToolkitSettings.Actions), "Aktionen" },
                { m_Settings.GetOptionTabLocaleID(EngineerToolkitSettings.KeyBindings), "Tastenkürzel" },
                { m_Settings.GetOptionGroupLocaleID(EngineerToolkitSettings.kPanel), "Panel" },
                { m_Settings.GetOptionGroupLocaleID(EngineerToolkitSettings.kKeyBindings), "Tastenkürzel" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.LauncherLocation)), "▪ Position der Panel-Schaltfläche" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.LauncherLocation)),
                    "Wähle eine obere Ecke + Universal Mod Menu oder nur das Menü.\n\n**Universal Mod Menu** = Paradox-Symbol unten rechts.\nDie Eckschaltfläche wechselt sofort die Position."
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "Oben links + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "Oben rechts + Universal (Standard)" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Nur Universal Mod Menu" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.MeasurementSystem)), "▪ Einheitenformat" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.MeasurementSystem)), "**Wie im Spiel (Standard)** = Spieleinstellung.\n\n**Metrisch** = Meter.\n**US-Einheiten** = Yards für Länge und Distanz; Fuß für Höhen und Radien.\n\nU im Stadtpanel = 8 m pro Zonenzelle, nur für Länge und Distanz." },
                { m_Settings.GetMeasurementSystemLocaleID("Game"), "Wie im Spiel (Standard)" },
                { m_Settings.GetMeasurementSystemLocaleID("Metric"), "Metrisch" },
                { m_Settings.GetMeasurementSystemLocaleID("Imperial"), "US-Einheiten" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.RoadEngineerPanelStyle)), "▪ Panelstil" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.RoadEngineerPanelStyle)), "Schwarzes oder blaugraues Panel. Die Deckkraft betrifft nur den Hintergrund." },
                { m_Settings.GetPanelStyleLocaleID("Black"), "Minimalistisches Schwarz (Standard)" },
                { m_Settings.GetPanelStyleLocaleID("BlueGray"), "Blaugrau wie im Spiel" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.RoadEngineerPanelOpacity)), "▪ Panel-Deckkraft" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.RoadEngineerPanelOpacity)), "Nur der Hintergrund wird transparenter; Text und Symbole bleiben sichtbar." },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.DumpNetworkSlopeLimits)), "Netz-Steigungsgrenzen protokollieren" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.DumpNetworkSlopeLimits)), "Entwicklungsbericht: Geladene Straßen-, Wege- und Gleis-Prefabs einmal prüfen. Laufzeit- und Asset-Grenzen in EngineerToolkit.log schreiben." },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.RoadEngineerEnabled)), "▪ Panel automatisch öffnen" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.RoadEngineerEnabled)), "**Ein (empfohlen)** = Beim Bau von Straßen, Wegen oder Gleisen öffnen.\n\n**Aus** = Mit einer Winkelmesser-Schaltfläche oder dem Panel-Tastenkürzel öffnen.\n\nSmarte Labels funktionieren auch bei geschlossenem Panel.\nZiehe das Panel; die Position wird automatisch gespeichert.\nX schließt es vorübergehend. Bei aktiver Automatik öffnet es sich beim nächsten Werkzeugstart." },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.ToggleRoadAngleTooltipsBinding)), "Smarte Labels" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.ToggleRoadAngleTooltipsBinding)), "Schaltet smarte Labels beim Bau von Straßen, Wegen oder Gleisen um.\n\nBessere Platzierung, weniger Überlappungen. Blendet Kosten und Maushinweise aus; Maße und Warnungen bleiben sichtbar.\n\nStandard = L. Bei Bedarf die Belegung löschen." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "Smarte Labels" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.ToggleRoadLabelsBinding)), "Zeichenlabels ein/aus (Auge)" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.ToggleRoadLabelsBinding)), "Maße beim Bau von Straßen, Wegen oder Gleisen ein-/ausblenden.\n\nStandardmäßig unbelegt." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "Zeichenlabels ein/aus (Auge)" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.ToggleSmoothGlideBinding)), "Sanftes Gleiten" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.ToggleSmoothGlideBinding)), "Sanfte Rückkehr der Zeichenlabels ein/aus. Benötigt smarte Labels.\n\nStandardmäßig unbelegt." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleSmoothGlideActionName), "Sanftes Gleiten" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.TogglePanelBinding)), "Technikpanel öffnen/schließen" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "Technikpanel öffnen/schließen" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.TogglePanelBinding)), "Technikpanel öffnen oder schließen.\n\nStandard = Umschalt + L. Auch im Editor. Bei Bedarf die Belegung löschen." },
                { m_Settings.GetOptionTabLocaleID(EngineerToolkitSettings.About), "Info" },
                { m_Settings.GetOptionGroupLocaleID(EngineerToolkitSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(EngineerToolkitSettings.kAboutLinks), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.NameText)), "Mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.NameText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.VersionText)), "Version" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.VersionText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.OpenParadox)), "River-Mochis Paradox Mods" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.OpenParadox)), "**Paradox-Mods-Seite des Autors öffnen.**" },
                { m_Settings.GetOptionGroupLocaleID(EngineerToolkitSettings.kDebug), "Debug" },
            };
        }

        public void Unload() { }
    }
}
