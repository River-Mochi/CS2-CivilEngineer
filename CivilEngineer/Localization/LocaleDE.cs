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

namespace CivilEngineer
{
    using System.Collections.Generic;
    using Colossal;

    public class LocaleDE : IDictionarySource
    {
        private readonly CivilEngineerSettings m_Settings;

        public LocaleDE(CivilEngineerSettings settings)
        {
            m_Settings = settings;
        }

        public IEnumerable<KeyValuePair<string, string>> ReadEntries(
            IList<IDictionaryEntryError> errors,
            Dictionary<string, int> indexCounts)
        {
            return new Dictionary<string, string>
            {
                { m_Settings.GetSettingsLocaleID(), "Civil Engineer (CIV) – Bauingenieur" },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.Actions), "Aktionen" },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.KeyBindings), "Tastenkürzel" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kRealistic), "Realistische Planungshilfe" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kPanel), "Panel" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kKeyBindings), "Tastenkürzel" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.LauncherLocation)), "▪ Position der Panel-Schaltfläche" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.LauncherLocation)),
                    "Wähle eine obere Ecke + Universal Mod Menu oder nur das Menü.\n\n**Universal Mod Menu** = Paradox-Symbol unten rechts.\nDie Eckschaltfläche wechselt sofort die Position."
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "Oben links + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "Oben rechts + Universal (Standard)" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Nur Universal Mod Menu" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)), "▪ Einheitenformat" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)), "**Wie im Spiel (Standard)** = Spieleinstellung.\n\n**Metrisch** = Meter.\n**US-Einheiten** = Yards für Länge und Distanz; Fuß für Höhen und Radien.\n\nU im Stadtpanel = 8 m pro Zonenzelle, nur für Länge und Distanz." },
                { m_Settings.GetMeasurementSystemLocaleID("Game"), "Wie im Spiel (Standard)" },
                { m_Settings.GetMeasurementSystemLocaleID("Metric"), "Metrisch" },
                { m_Settings.GetMeasurementSystemLocaleID("Imperial"), "US-Einheiten" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)), "▪ Realistische Steigungen + Kurven" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)), "Vanilla: nur Spielrichtwerte.\nChina: Stadtstraßen, Schnellstraßen; Mischverkehrsbahn, 0,6 %.\nDeutschland: Stadt-/Landstraßen, Autobahn; Hauptbahn, 1,25 % und 300 m.\nIndien: Bezirksstraßen, Fern- und Schnellstraßen; Breitspurbahn, ca. 0,67 %.\nJapan: schmale Stadtstraßen, Schnellstraßen; konventionelle Bahn, 2,5 %.\nUSA: Anlieger-/Sammelstraßen, Freeways; konventionelle Bahn, 2 %.\nNutzt das Standardtempo. Beispiele, keine Baugrenzen." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MountainRoads)), "Gebirgsstraßen (USA)" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MountainRoads)), "9–17 % auf örtlichen Straßen (bis 60 mph), 5–6 % auf Freeways (50–60 mph). Nur Anzeigefarben; Spielgrenzen bleiben." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)), "Straßenbahnen San Francisco" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)), "9 % nach dem J-Church-Beispiel, für Gleise und Straßen mit Straßenbahn. Nur Anzeigefarben; Spielgrenzen bleiben." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SanFranciscoCableCars)), "Kabelstraßenbahnen San Francisco" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SanFranciscoCableCars)), "21 % nach dem Powell-Hyde-Beispiel. Nutzt Straßenbahngleise und Straßen mit Straßenbahn als Ersatz; hat Vorrang vor 9 %. Nur Anzeigefarben; Spielgrenzen bleiben." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SBahnSubways)), "U-Bahn im S-Bahn-Stil" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SBahnSubways)), "4 % als Beispiel für steile städtische Personenverkehrsstrecken statt Güter-/Hauptbahn. Nur Anzeigefarben; Spielgrenzen bleiben." },
                { m_Settings.GetEngineeringProfileLocaleID("Adaptive"), "Vanilla" },
                { m_Settings.GetEngineeringProfileLocaleID("USA"), "USA" },
                { m_Settings.GetEngineeringProfileLocaleID("Germany"), "Deutschland" },
                { m_Settings.GetEngineeringProfileLocaleID("China"), "China" },
                { m_Settings.GetEngineeringProfileLocaleID("Japan"), "Japan" },
                { m_Settings.GetEngineeringProfileLocaleID("India"), "Indien" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)), "▪ Panelstil" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)), "Schwarzes oder blaugraues Panel. Die Deckkraft betrifft nur den Hintergrund." },
                { m_Settings.GetPanelStyleLocaleID("Black"), "Minimalistisches Schwarz (Standard)" },
                { m_Settings.GetPanelStyleLocaleID("BlueGray"), "Blaugrau wie im Spiel" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)), "▪ Panel-Deckkraft" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)), "Nur der Hintergrund wird transparenter; Text und Symbole bleiben sichtbar." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)), "Netz-Steigungsgrenzen protokollieren" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)),
                    "Schreibt die Steigungsgrenzen geladener Straßen, Wege und Gleise in CivilEngineer.log.\n\n" +
                    "Der Bericht erklärt die aktuelle Spielgrenze und die Grenze des geladenen Assets."
                },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenLog)), "Log öffnen" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenLog)), "Öffnet CivilEngineer.log oder, falls die Datei fehlt, den Logs-Ordner." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)), "▪ Kosten in CIV-Statistik anzeigen" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)),
                    "Zeigt die Baukosten des Spiels in der letzten Zeile der CIV-Statistik.\n\n" +
                    "Standardmäßig aus. Kein zusätzliches schwebendes Label."
                },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)), "▪ Panel automatisch öffnen" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)), "**Ein (empfohlen)** = Beim Bau von Straßen, Wegen oder Gleisen öffnen.\n\n**Aus** = Mit einer Winkelmesser-Schaltfläche oder dem Panel-Tastenkürzel öffnen.\n\nSmarte Labels funktionieren auch bei geschlossenem Panel.\nZiehe das Panel; die Position wird automatisch gespeichert.\nX schließt es vorübergehend. Bei aktiver Automatik öffnet es sich beim nächsten Werkzeugstart." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)), "Smarte Labels" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)), "Schaltet smarte Labels beim Bau von Straßen, Wegen oder Gleisen um.\n\nBessere Platzierung, weniger Überlappungen. Blendet Kosten und Maushinweise aus; Maße und Warnungen bleiben sichtbar.\n\nStandard = L. Bei Bedarf die Belegung löschen." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "Smarte Labels" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)), "Auge, Labels ein/aus" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)), "Standard = nicht belegt. Wähle eine beliebige Taste.\nMaßangaben beim Netzbau (z. B. Straßen, Gleise) sofort ein- oder ausblenden." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "Auge, Labels ein/aus" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)), "Sanftes Gleiten" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)), "Sanfte Rückkehr der Zeichenlabels ein/aus. Benötigt smarte Labels.\n\nStandardmäßig unbelegt.\nDu kannst auch nicht benötigte Tastenkürzel löschen." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleSmoothGlideActionName), "Sanftes Gleiten" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)), "Technikpanel öffnen/schließen" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "Technikpanel öffnen/schließen" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)), "Technikpanel öffnen oder schließen.\n\nStandard = Umschalt + L. Auch im Editor. Bei Bedarf die Belegung löschen." },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.About), "Info" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutLinks), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.NameText)), "Mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.NameText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.VersionText)), "Version" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.VersionText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenParadox)), "River-Mochis Paradox Mods" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenParadox)), "**Paradox-Mods-Seite des Autors öffnen.**" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kDebug), "Debug" },
            };
        }

        public void Unload() { }
    }
}
