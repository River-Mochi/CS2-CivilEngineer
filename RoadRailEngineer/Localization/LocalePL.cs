// <copyright file="LocalePL.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// File: Localization/LocalePL.cs
// Purpose: Polish (pl-PL) strings for the Options Menu.
// Strings for the in-city cohtml panel live separately in L10n/lang/pl-PL.json.

namespace RoadRailEngineer
{
    using System.Collections.Generic;
    using Colossal;

    public class LocalePL : IDictionarySource
    {
        private readonly RoadRailEngineerSettings m_Settings;

        public LocalePL(RoadRailEngineerSettings settings)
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
                { m_Settings.GetOptionTabLocaleID(RoadRailEngineerSettings.Actions), "Akcje" },
                { m_Settings.GetOptionTabLocaleID(RoadRailEngineerSettings.KeyBindings), "Skróty" },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kPanel), "Panel" },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kKeyBindings), "Skróty" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.LauncherLocation)), "▪ Położenie przycisku panelu" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.LauncherLocation)),
                    "Wybierz lewy górny róg, prawy górny róg lub Universal Mod Menu. Zmiana tego ustawienia natychmiast przenosi przycisk."
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "Lewy górny róg + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "Prawy górny róg + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Universal Mod Menu" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerMatchHC)), "Panel drogowy - styl gry" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerMatchHC)), "**Wył. (domyślnie):** prosty czarny panel.\n**Wł.:** niebieskoszary panel w stylu gry." },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerPanelOpacity)), "Krycie panelu drogowego" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerPanelOpacity)), "Zmienia tylko tło; tekst i ikony pozostają nieprzezroczyste." },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.DumpNetworkSlopeLimits)), "Zapisz limity nachylenia" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.DumpNetworkSlopeLimits)), "Raport deweloperski: jednorazowo sprawdza wczytane drogi, ścieżki i tory. Zapisuje limity w RoadRailEngineer.log." },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerEnabled)), "Automatycznie otwieraj panel drogowy" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerEnabled)), "Otwiera przy budowie dróg lub ścieżek. Wył.: otwórz zębatką HC." },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadAngleTooltipsBinding)), "Filtr wskazówek drogowych" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadAngleTooltipsBinding)),
                    "Skrót ograniczający podpowiedzi podczas rysowania dróg i ścieżek.\n" +
                    "Ukrywa koszt, Umieść/Cofnij oraz tryb drogi.\n" +
                    "Kąty i długości pozostają. Nachylenie pokazuje się przy kursorze, bez zasłaniania."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "Filtr wskazówek drogowych" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadLabelsBinding)), "Pokaż/ukryj etykiety dróg" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadLabelsBinding)), "Przełącza pomiary i podpowiedzi podczas budowy dróg i ścieżek.\nOstrzeżenia i stan Anarchy pozostają widoczne. Domyślnie brak klawisza." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "Pokaż/ukryj etykiety dróg" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.TogglePanelBinding)), "Otwórz/zamknij panel" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "Otwórz/zamknij panel" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.TogglePanelBinding)), "Otwórz/zamknij panel (HC)" },
            };
        }

        public void Unload() { }
    }
}
