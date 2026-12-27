// <copyright file="LocaleIT.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// File: Localization/LocaleIT.cs
// Purpose: Italian (it-IT) strings for the Options Menu.
// Strings for the in-city cohtml panel live separately in L10n/lang/it-IT.json.

namespace CivilEngineer
{
    using System.Collections.Generic;
    using Colossal;

    public class LocaleIT : IDictionarySource
    {
        private readonly CivilEngineerSettings m_Settings;

        public LocaleIT(CivilEngineerSettings settings)
        {
            m_Settings = settings;
        }

        public IEnumerable<KeyValuePair<string, string>> ReadEntries(
            IList<IDictionaryEntryError> errors,
            Dictionary<string, int> indexCounts)
        {
            return new Dictionary<string, string>
            {
                { m_Settings.GetSettingsLocaleID(), "Civil Engineer (CIV) – Ingegneria civile" },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.Actions), "Azioni" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kDependency), "Mod richiesto" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MissingHCNotice)), "<Installa Hover Colors> per usare CIV.\nUsa il pulsante qui sotto, poi riavvia il gioco." },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MissingHCNotice)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.IncompatibleHCNotice)), "<Aggiorna Hover Colors> per usare CIV.\nUsa il pulsante qui sotto, poi riavvia il gioco." },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.IncompatibleHCNotice)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenHoverColors)), "Ottieni Hover Colors" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenHoverColors)), "Apri il mod richiesto su Paradox Mods." },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.KeyBindings), "Tasti rapidi" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kRealistic), "Guida realistica" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kSpecialCases), "Pendenze speciali" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kPanel), "Pannello" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kKeyBindings), "Tasti rapidi" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.LauncherLocation)), "▪ Posizione del pulsante del pannello" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.LauncherLocation)),
                    "Scegli un angolo superiore + menu universale dei mod, oppure solo il menu.\n" +
                    "\n" +
                    "**Menu universale dei mod** = icona Paradox in basso a destra.\n" +
                    "Il pulsante dell'angolo si sposta subito."
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "In alto a sinistra + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "In alto a destra + Universal (predefinito)" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Solo Universal Mod Menu" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)), "▪ Formato delle unità" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)),
                    "**Come il gioco (predefinito):** Segue le unità del gioco.\n" +
                    "**Metrico:** Metri.\n" +
                    "**Unità USA:** Iarde per lunghezza e distanza; piedi per altezza e raggio.\n" +
                    "\n" +
                    "Nel pannello in città, <U = 8 m> per cella di zonizzazione, solo per lunghezza e distanza."
                },
                { m_Settings.GetMeasurementSystemLocaleID("Game"), "Come il gioco (predefinito)" },
                { m_Settings.GetMeasurementSystemLocaleID("Metric"), "Metrico" },
                { m_Settings.GetMeasurementSystemLocaleID("Imperial"), "Unità USA" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)), "▪ Pendenze e curve realistiche" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)),
                    "I colori di avviso diventano gialli o rossi per **pendenza e raggio Rmin**.\n" +
                    "- Non cambia i limiti di costruzione.\n" +
                    "- Utile con Anarchy se gli avvisi del gioco sono disattivati.\n" +
                    "- Le pendenze speciali qui sotto funzionano con ogni profilo nazionale, non con Vanilla.\n" +
                    "\n" +
                    "**Vanilla:** Il rosso segue l'avviso di pendenza eccessiva del gioco.\n" +
                    "**USA:** Strade locali/collettrici, curve autostradali in base alla velocità; ferrovia tradizionale <2%>.\n" +
                    "**Cina:** Strade urbane, autostrade moderne; ferrovia mista <0,6%>.\n" +
                    "**Germania:** Strade urbane/rurali, Autobahn; ferrovia principale <1,25%, Rmin 300 m>.\n" +
                    "**India:** Strade distrettuali, statali e superstrade; scartamento largo <circa 0,67%>.\n" +
                    "**Giappone:** Strade urbane strette, autostrade; ferrovia tradizionale <2,5%>.\n" +
                    "\n" +
                    "**Raggio di curva Rmin** = raggio minimo per la velocità nominale predefinita.\n" +
                    "Sono riferimenti approssimativi, non limiti di costruzione."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MountainRoads)), "Strade di montagna (USA)" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MountainRoads)),
                    "**Riferimenti per strade di montagna (USA)**\n" +
                    "- <Strade locali/collettrici: 9–17%> (fino a 60 mph).\n" +
                    "- <Autostrade: 5–6%> (fasce 50–60 mph).\n\n" +
                    "▪ Funziona con ogni profilo nazionale; inattivo in Vanilla.\n" +
                    "\n" +
                    "▪ Solo colori di avviso; limiti del gioco invariati."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)), "Tram di San Francisco" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)),
                    "**Esempio di pendenza J-Church:** <9%>.\n" +
                    "Si applica ai binari tranviari e alle strade con tram.\n" +
                    "Scegli una sola opzione di San Francisco.\n" +
                    "▪ Funziona con ogni profilo nazionale; inattivo in Vanilla.\n" +
                    "\n" +
                    "▪ Solo colori di avviso; limiti del gioco invariati."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SanFranciscoCableCars)), "Tram a fune di San Francisco" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SanFranciscoCableCars)),
                    "**Esempio di pendenza Powell-Hyde:** <21%>.\n" +
                    "Usa i binari tranviari e le strade con tram per simulare i tram a fune.\n" +
                    "Scegli una sola opzione di San Francisco.\n" +
                    "▪ Funziona con ogni profilo nazionale; inattivo in Vanilla.\n" +
                    "\n" +
                    "▪ Solo colori di avviso; limiti del gioco invariati."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SBahnSubways)), "Metro in stile S-Bahn" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SBahnSubways)),
                    "**Linee urbane passeggeri ripide:** pendenza di riferimento del <4%>.\n" +
                    "Si applica alla metro, non alle linee merci o principali.\n" +
                    "▪ Funziona con ogni profilo nazionale; inattivo in Vanilla.\n" +
                    "\n" +
                    "▪ Solo colori di avviso; limiti del gioco invariati."
                },
                { m_Settings.GetEngineeringProfileLocaleID("Adaptive"), "Vanilla" },
                { m_Settings.GetEngineeringProfileLocaleID("USA"), "USA" },
                { m_Settings.GetEngineeringProfileLocaleID("Germany"), "Germania" },
                { m_Settings.GetEngineeringProfileLocaleID("China"), "Cina" },
                { m_Settings.GetEngineeringProfileLocaleID("Japan"), "Giappone" },
                { m_Settings.GetEngineeringProfileLocaleID("India"), "India" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)), "▪ Stile pannello" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)),
                    "Scegli **Nero minimalista** o **Blu-grigio del gioco**.\n" +
                    "L'opacità cambia solo lo sfondo."
                },
                { m_Settings.GetPanelStyleLocaleID("Black"), "Nero minimalista" },
                { m_Settings.GetPanelStyleLocaleID("BlueGray"), "Blu-grigio del gioco (predefinito)" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)), "▪ Opacità pannello" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)),
                    "Regola solo lo **sfondo del pannello**.\n" +
                    "Testo e icone restano opachi."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)), "Registra limiti di pendenza" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)),
                    "Scrive i limiti di pendenza di strade, sentieri e binari caricati in <CivilEngineer.log>.\n" +
                    "\n" +
                    "Il rapporto spiega il limite attuale del gioco e quello dell'asset caricato."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenLog)), "Apri log" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenLog)),
                    "Apre <CivilEngineer.log> o la cartella Logs se il file manca."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)), "▪ Mostra costo in CIV Dati" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)),
                    "Mostra il costo di costruzione del gioco nell'ultima riga delle **statistiche CIV**.\n" +
                    "\n" +
                    "<Disattivato per impostazione predefinita>. Nessuna etichetta flottante aggiuntiva."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)), "▪ Mostra pannello automaticamente" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)),
                    "**Attivo (consigliato):** Apre durante il tracciamento di strade, sentieri o binari.\n" +
                    "**Disattivo:** Apre con il pulsante goniometro o la scorciatoia del pannello.\n" +
                    "\n" +
                    "- Le etichette smart funzionano anche a pannello chiuso.\n" +
                    "- Trascina per spostare; la posizione viene salvata automaticamente.\n" +
                    "- X chiude temporaneamente. Con l'apertura automatica, il pannello torna al prossimo strumento di tracciamento."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)), "Etichette smart" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)),
                    "Attiva o disattiva le **Etichette smart** durante il tracciamento di strade, sentieri o binari.\n" +
                    "- Posizionamento migliore, meno sovrapposizioni.\n" +
                    "- Nasconde costi e suggerimenti del mouse; mantiene misure e avvisi.\n" +
                    "\n" +
                    "<Non assegnato per impostazione predefinita>. Scegli una scorciatoia."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "Etichette smart" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)), "Occhio, mostra/nascondi etichette" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)),
                    "Mostra o nasconde subito le etichette di misura durante il tracciamento delle reti.\n" +
                    "\n" +
                    "<Non assegnato per impostazione predefinita>. Scegli una scorciatoia."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "Occhio, mostra/nascondi etichette" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)), "Ritorno fluido" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)),
                    "Attiva o disattiva il **Ritorno fluido** delle etichette di tracciamento.\n" +
                    "Richiede le etichette smart.\n" +
                    "\n" +
                    "<Non assegnato per impostazione predefinita>. Rimuovi le scorciatoie inutili."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleSmoothGlideActionName), "Ritorno fluido" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)), "Apri/chiudi pannello di ingegneria" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "Apri/chiudi pannello di ingegneria" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)),
                    "Apre o chiude il pannello di ingegneria.\n" +
                    "Utile nell'editor.\n" +
                    "\n" +
                    "Predefinito: <Maiusc + L>. Rimuovi la scorciatoia se non serve."
                },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.About), "Info" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutLinks), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.NameText)), "Mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.NameText)), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.VersionText)), "Versione" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.VersionText)), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenParadox)), "Mod Paradox di River-Mochi" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenParadox)),
                    "Apre la pagina **Paradox Mods di River-Mochi**."
                },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kDebug), "Debug" },
            };
        }

        public void Unload() { }
    }
}
