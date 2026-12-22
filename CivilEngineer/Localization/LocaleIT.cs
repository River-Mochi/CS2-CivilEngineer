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
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.KeyBindings), "Tasti rapidi" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kRealistic), "Guida realistica" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kPanel), "Pannello" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kKeyBindings), "Tasti rapidi" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.LauncherLocation)), "▪ Posizione del pulsante del pannello" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.LauncherLocation)),
                    "Scegli un angolo superiore + Universal Mod Menu, oppure solo il menu.\n\n**Universal Mod Menu** = icona Paradox in basso a destra.\nIl pulsante nell’angolo si sposta subito."
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "In alto a sinistra + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "In alto a destra + Universal (predefinito)" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Solo Universal Mod Menu" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)), "▪ Formato delle unità" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)), "**Come il gioco (predefinito)** = segue il gioco.\n\n**Metrico** = metri.\n**Unità USA** = iarde per lunghezze e distanze; piedi per altezze e raggi.\n\nU nel pannello = 8 m per cella di zonizzazione, solo per lunghezze e distanze." },
                { m_Settings.GetMeasurementSystemLocaleID("Game"), "Come il gioco (predefinito)" },
                { m_Settings.GetMeasurementSystemLocaleID("Metric"), "Metrico" },
                { m_Settings.GetMeasurementSystemLocaleID("Imperial"), "Unità USA" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)), "▪ Pendenze e curve realistiche" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)), "Vanilla: solo riferimenti del gioco.\nCina: strade urbane, autostrade; ferrovia mista, 0,6%.\nGermania: strade urbane/rurali, Autobahn; ferrovia principale, 1,25% e 300 m.\nIndia: strade distrettuali, statali e superstrade; scartamento largo, circa 0,67%.\nGiappone: strade urbane strette, autostrade; ferrovia tradizionale, 2,5%.\nUSA: strade locali/collettrici, autostrade; ferrovia tradizionale, 2%.\nUsa le velocità nominali predefinite. Esempi, non limiti di costruzione." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MountainRoads)), "Strade di montagna (USA)" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MountainRoads)), "Pendenze del 9–17% su strade locali/collettrici (fino a 60 mph), 5–6% su autostrade (50–60 mph). Solo colori; limiti del gioco invariati." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)), "Tram di San Francisco" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)), "Pendenza del 9% della J-Church per binari tranviari e strade con tram. Solo colori; limiti del gioco invariati." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SanFranciscoCableCars)), "Tram a fune di San Francisco" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SanFranciscoCableCars)), "Pendenza del 21% della Powell-Hyde. Usa binari tranviari e strade con tram come sostituti; prevale sul 9%. Solo colori; limiti del gioco invariati." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SBahnSubways)), "Metro in stile S-Bahn" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SBahnSubways)), "Esempio del 4% per linee urbane passeggeri ripide, non merci o linee principali. Solo colori; limiti del gioco invariati." },
                { m_Settings.GetEngineeringProfileLocaleID("Adaptive"), "Vanilla" },
                { m_Settings.GetEngineeringProfileLocaleID("USA"), "USA" },
                { m_Settings.GetEngineeringProfileLocaleID("Germany"), "Germania" },
                { m_Settings.GetEngineeringProfileLocaleID("China"), "Cina" },
                { m_Settings.GetEngineeringProfileLocaleID("Japan"), "Giappone" },
                { m_Settings.GetEngineeringProfileLocaleID("India"), "India" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)), "▪ Stile pannello" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)), "Pannello nero o blu-grigio come il gioco. L’opacità riguarda solo lo sfondo." },
                { m_Settings.GetPanelStyleLocaleID("Black"), "Nero minimalista (predefinito)" },
                { m_Settings.GetPanelStyleLocaleID("BlueGray"), "Blu-grigio del gioco" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)), "▪ Opacità pannello" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)), "Cambia solo lo sfondo; testo e icone restano opachi." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)), "Registra limiti di pendenza" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)),
                    "Scrive i limiti di pendenza di strade, percorsi e binari caricati in CivilEngineer.log.\n\n" +
                    "Il rapporto spiega il limite attuale del gioco e quello dell’asset caricato."
                },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenLog)), "Apri log" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenLog)), "Apre CivilEngineer.log o la cartella Logs se il file manca." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)), "▪ Mostra costo in CIV Dati" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)),
                    "Mostra il costo di costruzione del gioco nell’ultima riga di CIV Dati.\n\n" +
                    "Disattivato di default. Nessuna etichetta flottante aggiuntiva."
                },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)), "▪ Mostra pannello automaticamente" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)), "**On (consigliato)** = Apri mentre tracci strade, percorsi o binari.\n\n**Off** = Apri con un pulsante goniometro o la scorciatoia del pannello.\n\nLe etichette smart funzionano anche a pannello chiuso.\nTrascina il pannello; la posizione viene salvata automaticamente.\nX lo chiude temporaneamente. Con l’apertura automatica attiva, riappare al prossimo uso dello strumento." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)), "Etichette smart" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)), "Attiva o disattiva le etichette smart quando tracci strade, percorsi o binari.\n\nPosizioni migliori, meno sovrapposizioni. Nasconde costi e aiuti del mouse, mantiene misure e avvisi.\n\nPredefinito = L. Rimuovi il tasto se non serve." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "Etichette smart" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)), "Occhio, mostra/nascondi etichette" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)), "Non assegnato di default. Scegli il tasto che preferisci.\nMostra o nasconde subito le misure mentre tracci reti (ad es. strade e binari)." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "Occhio, mostra/nascondi etichette" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)), "Ritorno fluido" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)), "Attiva o disattiva il ritorno fluido delle etichette. Richiede etichette smart.\n\nTasto non assegnato.\nPuoi rimuovere le scorciatoie che non usi." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleSmoothGlideActionName), "Ritorno fluido" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)), "Apri/chiudi pannello di ingegneria" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "Apri/chiudi pannello di ingegneria" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)), "Apre o chiude il pannello di ingegneria.\n\nPredefinito = Maiusc + L. Anche nell’editor. Rimuovi il tasto se non serve." },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.About), "Info" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutLinks), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.NameText)), "Mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.NameText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.VersionText)), "Versione" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.VersionText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenParadox)), "Mod Paradox di River-Mochi" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenParadox)), "**Apri la pagina Paradox Mods dell’autore.**" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kDebug), "Debug" },
            };
        }

        public void Unload() { }
    }
}
