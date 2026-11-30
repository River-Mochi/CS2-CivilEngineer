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

namespace RoadRailEngineer
{
    using System.Collections.Generic;
    using Colossal;

    public class LocaleIT : IDictionarySource
    {
        private readonly RoadRailEngineerSettings m_Settings;

        public LocaleIT(RoadRailEngineerSettings settings)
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
                { m_Settings.GetOptionTabLocaleID(RoadRailEngineerSettings.Actions), "Azioni" },
                { m_Settings.GetOptionTabLocaleID(RoadRailEngineerSettings.KeyBindings), "Tasti rapidi" },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kPanel), "Pannello" },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kKeyBindings), "Tasti rapidi" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.LauncherLocation)), "▪ Posizione del pulsante del pannello" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.LauncherLocation)),
                    "Scegli in alto a sinistra, in alto a destra o Universal Mod Menu. Il pulsante cambia posizione appena modifichi questa impostazione."
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "In alto a sinistra + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "In alto a destra + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Universal Mod Menu" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.MeasurementSystem)), "▪ Formato delle unità" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.MeasurementSystem)), "**Come il gioco** = segue il gioco.\n\n**Metrico** = metri.\n**Unità USA** = iarde per distanze, piedi per altezze e raggi.\n\nU = 8 m." },
                { m_Settings.GetMeasurementSystemLocaleID("Game"), "Come il gioco (predefinito)" },
                { m_Settings.GetMeasurementSystemLocaleID("Metric"), "Metrico" },
                { m_Settings.GetMeasurementSystemLocaleID("Imperial"), "Unità USA" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerPanelStyle)), "▪ Stile pannello" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerPanelStyle)), "Pannello nero o blu-grigio come il gioco. L’opacità riguarda solo lo sfondo." },
                { m_Settings.GetPanelStyleLocaleID("Black"), "Nero minimalista (predefinito)" },
                { m_Settings.GetPanelStyleLocaleID("BlueGray"), "Blu-grigio del gioco" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerPanelOpacity)), "▪ Opacità pannello" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerPanelOpacity)), "Cambia solo lo sfondo; testo e icone restano opachi." },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.DumpNetworkSlopeLimits)), "Registra limiti di pendenza" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.DumpNetworkSlopeLimits)), "Rapporto di sviluppo: analizza una volta strade, sentieri e binari caricati. Scrive i limiti in RoadRailEngineer.log." },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerEnabled)), "▪ Mostra pannello automaticamente" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerEnabled)), "**On (consigliato)** = Apri durante il tracciamento di strade o binari.\n\n**Off** = Apri con goniometro, ingranaggio HC o tasto.\n\nIl filtro funziona anche a pannello chiuso.\n\nSposta il pannello: la posizione viene salvata. Chiudilo con X; si riapre al prossimo uso dello strumento." },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadAngleTooltipsBinding)), "Filtro avvisi stradali" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadAngleTooltipsBinding)),
                    "Scorciatoia per ridurre gli avvisi quando tracci strade o percorsi.\n" +
                    "Nasconde costo, Piazza/Annulla e modalità.\n" +
                    "Angoli e lunghezze restano visibili. La pendenza appare vicino al cursore, senza sovrapporsi."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "Filtro avvisi stradali" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadLabelsBinding)), "Mostra/nascondi misure stradali" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadLabelsBinding)), "Mostra o nasconde misure e suggerimenti di costruzione.\nAvvisi e stato Anarchy restano visibili. Tasto non assegnato." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "Mostra/nascondi misure stradali" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.TogglePanelBinding)), "Apri/chiudi pannello" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "Apri/chiudi pannello" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.TogglePanelBinding)), "Apri/chiudi pannello. (HC gear / hotkey)" },
                { m_Settings.GetOptionTabLocaleID(RoadRailEngineerSettings.About), "Info" },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kAboutLinks), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.NameText)), "Mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.NameText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.VersionText)), "Versione" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.VersionText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.OpenParadox)), "Mod Paradox di River-Mochi" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.OpenParadox)), "**Apri la pagina Paradox Mods dell’autore.**" },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kDebug), "Debug" },
            };
        }

        public void Unload() { }
    }
}
