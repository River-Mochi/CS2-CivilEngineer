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

namespace EngineerToolkit
{
    using System.Collections.Generic;
    using Colossal;

    public class LocaleIT : IDictionarySource
    {
        private readonly EngineerToolkitSettings m_Settings;

        public LocaleIT(EngineerToolkitSettings settings)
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
                { m_Settings.GetOptionTabLocaleID(EngineerToolkitSettings.Actions), "Azioni" },
                { m_Settings.GetOptionTabLocaleID(EngineerToolkitSettings.KeyBindings), "Tasti rapidi" },
                { m_Settings.GetOptionGroupLocaleID(EngineerToolkitSettings.kPanel), "Pannello" },
                { m_Settings.GetOptionGroupLocaleID(EngineerToolkitSettings.kKeyBindings), "Tasti rapidi" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.LauncherLocation)), "▪ Posizione del pulsante del pannello" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.LauncherLocation)),
                    "Scegli un angolo superiore + Universal Mod Menu, oppure solo il menu.\n\n**Universal Mod Menu** = icona Paradox in basso a destra.\nIl pulsante nell’angolo si sposta subito."
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "In alto a sinistra + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "In alto a destra + Universal (predefinito)" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Solo Universal Mod Menu" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.MeasurementSystem)), "▪ Formato delle unità" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.MeasurementSystem)), "**Come il gioco (predefinito)** = segue il gioco.\n\n**Metrico** = metri.\n**Unità USA** = iarde per lunghezze e distanze; piedi per altezze e raggi.\n\nU nel pannello = 8 m per cella di zonizzazione, solo per lunghezze e distanze." },
                { m_Settings.GetMeasurementSystemLocaleID("Game"), "Come il gioco (predefinito)" },
                { m_Settings.GetMeasurementSystemLocaleID("Metric"), "Metrico" },
                { m_Settings.GetMeasurementSystemLocaleID("Imperial"), "Unità USA" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.RoadEngineerPanelStyle)), "▪ Stile pannello" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.RoadEngineerPanelStyle)), "Pannello nero o blu-grigio come il gioco. L’opacità riguarda solo lo sfondo." },
                { m_Settings.GetPanelStyleLocaleID("Black"), "Nero minimalista (predefinito)" },
                { m_Settings.GetPanelStyleLocaleID("BlueGray"), "Blu-grigio del gioco" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.RoadEngineerPanelOpacity)), "▪ Opacità pannello" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.RoadEngineerPanelOpacity)), "Cambia solo lo sfondo; testo e icone restano opachi." },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.DumpNetworkSlopeLimits)), "Registra limiti di pendenza" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.DumpNetworkSlopeLimits)), "Rapporto di sviluppo: analizza una volta strade, sentieri e binari caricati. Scrive i limiti in EngineerToolkit.log." },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.RoadEngineerEnabled)), "▪ Mostra pannello automaticamente" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.RoadEngineerEnabled)), "**On (consigliato)** = Apri mentre tracci strade, percorsi o binari.\n\n**Off** = Apri con un pulsante goniometro o la scorciatoia del pannello.\n\nLe etichette smart funzionano anche a pannello chiuso.\nTrascina il pannello; la posizione viene salvata automaticamente.\nX lo chiude temporaneamente. Con l’apertura automatica attiva, riappare al prossimo uso dello strumento." },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.ToggleRoadAngleTooltipsBinding)), "Etichette smart" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.ToggleRoadAngleTooltipsBinding)), "Attiva o disattiva le etichette smart quando tracci strade, percorsi o binari.\n\nPosizioni migliori, meno sovrapposizioni. Nasconde costi e aiuti del mouse, mantiene misure e avvisi.\n\nPredefinito = L. Rimuovi il tasto se non serve." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "Etichette smart" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.ToggleRoadLabelsBinding)), "Mostra/nascondi etichette di tracciamento (occhio)" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.ToggleRoadLabelsBinding)), "Mostra o nasconde le misure mentre tracci strade, percorsi o binari.\n\nTasto non assegnato." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "Mostra/nascondi etichette di tracciamento (occhio)" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.ToggleSmoothGlideBinding)), "Ritorno fluido" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.ToggleSmoothGlideBinding)), "Attiva o disattiva il ritorno fluido delle etichette. Richiede etichette smart.\n\nTasto non assegnato." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleSmoothGlideActionName), "Ritorno fluido" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.TogglePanelBinding)), "Apri/chiudi pannello di ingegneria" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "Apri/chiudi pannello di ingegneria" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.TogglePanelBinding)), "Apre o chiude il pannello di ingegneria.\n\nPredefinito = Maiusc + L. Anche nell’editor. Rimuovi il tasto se non serve." },
                { m_Settings.GetOptionTabLocaleID(EngineerToolkitSettings.About), "Info" },
                { m_Settings.GetOptionGroupLocaleID(EngineerToolkitSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(EngineerToolkitSettings.kAboutLinks), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.NameText)), "Mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.NameText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.VersionText)), "Versione" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.VersionText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.OpenParadox)), "Mod Paradox di River-Mochi" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.OpenParadox)), "**Apri la pagina Paradox Mods dell’autore.**" },
                { m_Settings.GetOptionGroupLocaleID(EngineerToolkitSettings.kDebug), "Debug" },
            };
        }

        public void Unload() { }
    }
}
