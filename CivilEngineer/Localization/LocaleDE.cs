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
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kDependency), "Erforderlicher Mod" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MissingHCNotice)), "<Installiere Hover Colors>, um CIV zu nutzen.\nNutze die Schaltfläche unten und starte das Spiel neu." },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MissingHCNotice)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.IncompatibleHCNotice)), "<Aktualisiere Hover Colors>, um CIV zu nutzen.\nNutze die Schaltfläche unten und starte das Spiel neu." },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.IncompatibleHCNotice)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenHoverColors)), "Hover Colors holen" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenHoverColors)), "Öffne den erforderlichen Mod auf Paradox Mods." },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.KeyBindings), "Tastenkürzel" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kRealistic), "Realistische Planungshilfe" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kSpecialCases), "Besondere Steigungswerte" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kPanel), "Panel" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kKeyBindings), "Tastenkürzel" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.LauncherLocation)), "▪ Position der Panel-Schaltfläche" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.LauncherLocation)),
                    "Wähle eine obere Ecke + Universal Mod Menu oder nur das Menü.\n" +
                    "\n" +
                    "**Universal Mod Menu** = Paradox-Symbol unten rechts.\n" +
                    "Die Eckschaltfläche wechselt sofort die Position."
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "Oben links + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "Oben rechts + Universal (Standard)" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Nur Universal Mod Menu" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)), "▪ Einheitenformat" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)),
                    "**Wie im Spiel (Standard):** Folgt der Einheiteneinstellung des Spiels.\n" +
                    "**Metrisch:** Meter.\n" +
                    "**US-Einheiten:** Yards für Länge und Distanz; Fuß für Höhe und Radius.\n" +
                    "\n" +
                    "Im Stadtpanel gilt <U = 8 m> pro Zonenzelle, nur für Länge und Distanz."
                },
                { m_Settings.GetMeasurementSystemLocaleID("Game"), "Wie im Spiel (Standard)" },
                { m_Settings.GetMeasurementSystemLocaleID("Metric"), "Metrisch" },
                { m_Settings.GetMeasurementSystemLocaleID("Imperial"), "US-Einheiten" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)), "▪ Realistische Steigungen + Kurven" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)),
                    "Die Hinweisfarben wechseln bei **Steigung und Kurvenradius Rmin** zu Gelb oder Rot.\n" +
                    "- Ändert keine Baugrenzen.\n" +
                    "- Hilfreich mit Anarchy, wenn Spielwarnungen deaktiviert sind.\n" +
                    "- Die folgenden besonderen Steigungswerte sind mit jedem Länderprofil nutzbar, nicht mit Vanilla.\n" +
                    "\n" +
                    "**Vanilla:** Rot folgt der Spielwarnung bei zu großer Steigung.\n" +
                    "**USA:** Anlieger-/Sammelstraßen, geschwindigkeitsabhängige Autobahnkurven; konventionelle Bahn <2 %>.\n" +
                    "**China:** Stadtstraßen, moderne Schnellstraßen; Bahn mit Mischverkehr <0,6 %>.\n" +
                    "**Deutschland:** Stadt-/Landstraßen, Autobahnen; Hauptbahn <1,25 %, Rmin 300 m>.\n" +
                    "**Indien:** Bezirks-, Fern- und Schnellstraßen; Breitspurbahn <ca. 0,67 %>.\n" +
                    "**Japan:** Schmale Stadtstraßen, Schnellstraßen; konventionelle Bahn <2,5 %>.\n" +
                    "\n" +
                    "**Kurvenradius Rmin** = kleinster Kurvenradius für die Standard-Nenngeschwindigkeit.\n" +
                    "Dies sind ungefähre Richtwerte, keine Baugrenzen."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MountainRoads)), "Gebirgsstraßen (USA)" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MountainRoads)),
                    "**Richtwerte für Gebirgsstraßen (USA)**\n" +
                    "- <Anlieger-/Sammelstraßen: 9–17 %> (bis 60 mph).\n" +
                    "- <Autobahnen: 5–6 %> (Bereich 50–60 mph).\n\n" +
                    "▪ Mit jedem Länderprofil nutzbar; in Vanilla inaktiv.\n" +
                    "\n" +
                    "▪ Nur Hinweisfarben; Spielgrenzen bleiben unverändert."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)), "Straßenbahnen San Francisco" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)),
                    "**Steigungsbeispiel J-Church:** <9 %>.\n" +
                    "Gilt für Straßenbahngleise und Straßen mit Straßenbahn.\n" +
                    "Nur eine San-Francisco-Option auswählen.\n" +
                    "▪ Mit jedem Länderprofil nutzbar; in Vanilla inaktiv.\n" +
                    "\n" +
                    "▪ Nur Hinweisfarben; Spielgrenzen bleiben unverändert."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SanFranciscoCableCars)), "Kabelstraßenbahnen San Francisco" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SanFranciscoCableCars)),
                    "**Steigungsbeispiel Powell-Hyde:** <21 %>.\n" +
                    "Nutzt Straßenbahngleise und Straßen mit Straßenbahn als Ersatz für Kabelstraßenbahnen.\n" +
                    "Nur eine San-Francisco-Option auswählen.\n" +
                    "▪ Mit jedem Länderprofil nutzbar; in Vanilla inaktiv.\n" +
                    "\n" +
                    "▪ Nur Hinweisfarben; Spielgrenzen bleiben unverändert."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SBahnSubways)), "U-Bahn im S-Bahn-Stil" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SBahnSubways)),
                    "**Steile städtische Personenverkehrsstrecken:** <4 %> Steigungsrichtwert.\n" +
                    "Gilt für U-Bahnen, nicht für Güter- oder Hauptbahnen.\n" +
                    "▪ Mit jedem Länderprofil nutzbar; in Vanilla inaktiv.\n" +
                    "\n" +
                    "▪ Nur Hinweisfarben; Spielgrenzen bleiben unverändert."
                },
                { m_Settings.GetEngineeringProfileLocaleID("Adaptive"), "Vanilla" },
                { m_Settings.GetEngineeringProfileLocaleID("USA"), "USA" },
                { m_Settings.GetEngineeringProfileLocaleID("Germany"), "Deutschland" },
                { m_Settings.GetEngineeringProfileLocaleID("China"), "China" },
                { m_Settings.GetEngineeringProfileLocaleID("Japan"), "Japan" },
                { m_Settings.GetEngineeringProfileLocaleID("India"), "Indien" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)), "▪ Panelstil" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)),
                    "Wähle **Minimalistisches Schwarz** oder **Blaugrau wie im Spiel**.\n" +
                    "Die Deckkraft betrifft nur den Hintergrund."
                },
                { m_Settings.GetPanelStyleLocaleID("Black"), "Minimalistisches Schwarz" },
                { m_Settings.GetPanelStyleLocaleID("BlueGray"), "Blaugrau wie im Spiel (Standard)" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)), "▪ Panel-Deckkraft" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)),
                    "Ändert nur den **Panelhintergrund**.\n" +
                    "Text und Symbole bleiben undurchsichtig."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)), "Netz-Steigungsgrenzen protokollieren" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)),
                    "Schreibt Steigungsgrenzen geladener Straßen, Wege und Gleise in <CivilEngineer.log>.\n" +
                    "\n" +
                    "Der Bericht erklärt die aktuelle Spielgrenze und die Grenze des geladenen Assets."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenLog)), "Log öffnen" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenLog)),
                    "Öffnet <CivilEngineer.log> oder, falls die Datei fehlt, den Logs-Ordner."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)), "▪ Kosten in CIV-Statistik anzeigen" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)),
                    "Zeigt die Spiel-Baukosten in der letzten Zeile der **CIV-Statistik**.\n" +
                    "\n" +
                    "<Standardmäßig aus>. Kein zusätzliches schwebendes Label."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)), "▪ Panel automatisch öffnen" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)),
                    "**Ein (empfohlen):** Beim Bau von Straßen, Wegen oder Gleisen öffnen.\n" +
                    "**Aus:** Mit der Winkelmesser-Schaltfläche oder dem Panel-Tastenkürzel öffnen.\n" +
                    "\n" +
                    "- Smarte Labels funktionieren auch bei geschlossenem Panel.\n" +
                    "- Zum Verschieben ziehen; die Position wird automatisch gespeichert.\n" +
                    "- X schließt vorübergehend. Bei aktiver Automatik öffnet das Panel beim nächsten Zeichenwerkzeug erneut."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)), "Smarte Labels" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)),
                    "Schaltet **Smarte Labels** beim Bau von Straßen, Wegen oder Gleisen um.\n" +
                    "- Bessere Platzierung, weniger Überlappungen.\n" +
                    "- Blendet Kosten und Maushinweise aus; Maße und Warnungen bleiben sichtbar.\n" +
                    "\n" +
                    "<Standardmäßig unbelegt>. Wähle ein eigenes Tastenkürzel."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "Smarte Labels" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)), "Auge, Labels ein/aus" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)),
                    "Maßangaben beim Netzbau sofort ein- oder ausblenden.\n" +
                    "\n" +
                    "<Standardmäßig unbelegt>. Wähle ein eigenes Tastenkürzel."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "Auge, Labels ein/aus" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)), "Sanftes Gleiten" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)),
                    "Schaltet **Sanftes Gleiten** für Zeichenlabels um.\n" +
                    "Benötigt smarte Labels.\n" +
                    "\n" +
                    "<Standardmäßig unbelegt>. Nicht benötigte Tastenkürzel löschen."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleSmoothGlideActionName), "Sanftes Gleiten" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)), "Technikpanel öffnen/schließen" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "Technikpanel öffnen/schließen" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)),
                    "Öffnet oder schließt das Technikpanel.\n" +
                    "Hilfreich im Editor.\n" +
                    "\n" +
                    "Standard: <Umschalt + L>. Bei Bedarf die Belegung löschen."
                },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.About), "Info" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutLinks), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.NameText)), "Mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.NameText)), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.VersionText)), "Version" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.VersionText)), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenParadox)), "River-Mochis Paradox Mods" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenParadox)),
                    "Öffnet **River-Mochis Paradox-Mods-Seite**."
                },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kDebug), "Debug" },
            };
        }

        public void Unload() { }
    }
}
