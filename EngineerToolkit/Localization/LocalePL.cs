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

namespace EngineerToolkit
{
    using System.Collections.Generic;
    using Colossal;

    public class LocalePL : IDictionarySource
    {
        private readonly EngineerToolkitSettings m_Settings;

        public LocalePL(EngineerToolkitSettings settings)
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
                { m_Settings.GetOptionTabLocaleID(EngineerToolkitSettings.Actions), "Akcje" },
                { m_Settings.GetOptionTabLocaleID(EngineerToolkitSettings.KeyBindings), "Skróty" },
                { m_Settings.GetOptionGroupLocaleID(EngineerToolkitSettings.kPanel), "Panel" },
                { m_Settings.GetOptionGroupLocaleID(EngineerToolkitSettings.kKeyBindings), "Skróty" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.LauncherLocation)), "▪ Położenie przycisku panelu" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.LauncherLocation)),
                    "Wybierz górny róg + Universal Mod Menu albo samo menu.\n\n**Universal Mod Menu** = ikona Paradox w prawym dolnym rogu.\nPrzycisk w rogu przenosi się natychmiast."
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "Lewy górny róg + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "Prawy górny róg + Universal (domyślnie)" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Tylko Universal Mod Menu" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.MeasurementSystem)), "▪ Format jednostek" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.MeasurementSystem)), "**Jak w grze (domyślnie)** = ustawienie gry.\n\n**Metryczny** = metry.\n**Jednostki USA** = jardy dla długości i odległości; stopy dla wysokości i promieni.\n\nU w panelu = 8 m na pole strefy, tylko dla długości i odległości." },
                { m_Settings.GetMeasurementSystemLocaleID("Game"), "Jak w grze (domyślnie)" },
                { m_Settings.GetMeasurementSystemLocaleID("Metric"), "Metryczny" },
                { m_Settings.GetMeasurementSystemLocaleID("Imperial"), "Jednostki USA" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.RoadEngineerPanelStyle)), "▪ Styl panelu" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.RoadEngineerPanelStyle)), "Czarny lub niebieskoszary panel. Krycie zmienia tylko tło." },
                { m_Settings.GetPanelStyleLocaleID("Black"), "Minimalistyczny czarny (domyślnie)" },
                { m_Settings.GetPanelStyleLocaleID("BlueGray"), "Niebieskoszary jak w grze" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.RoadEngineerPanelOpacity)), "▪ Krycie panelu" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.RoadEngineerPanelOpacity)), "Zmienia tylko tło; tekst i ikony pozostają nieprzezroczyste." },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.DumpNetworkSlopeLimits)), "Zapisz limity nachylenia" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.DumpNetworkSlopeLimits)), "Raport deweloperski: jednorazowo sprawdza wczytane drogi, ścieżki i tory. Zapisuje limity w EngineerToolkit.log." },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.RoadEngineerEnabled)), "▪ Automatycznie pokazuj panel" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.RoadEngineerEnabled)), "**Wł. (zalecane)** = Otwórz przy rysowaniu dróg, ścieżek lub torów.\n\n**Wył.** = Otwórz przyciskiem kątomierza lub skrótem panelu.\n\nSprytne etykiety działają też przy zamkniętym panelu.\nPrzeciągnij panel; jego pozycja zapisuje się automatycznie.\nX zamyka tymczasowo. Przy włączonej automatyce panel wróci przy kolejnym użyciu narzędzia." },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.ToggleRoadAngleTooltipsBinding)), "Sprytne etykiety" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.ToggleRoadAngleTooltipsBinding)), "Przełącza sprytne etykiety podczas rysowania dróg, ścieżek lub torów.\n\nLepsze położenie, mniej nakładania. Ukrywa koszty i podpowiedzi myszy, zachowuje pomiary i ostrzeżenia.\n\nDomyślnie = L. Usuń skrót, jeśli zbędny." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "Sprytne etykiety" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.ToggleRoadLabelsBinding)), "Pokaż/ukryj etykiety rysowania (oko)" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.ToggleRoadLabelsBinding)), "Pokazuje lub ukrywa pomiary podczas rysowania dróg, ścieżek lub torów.\n\nDomyślnie brak skrótu." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "Pokaż/ukryj etykiety rysowania (oko)" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.ToggleSmoothGlideBinding)), "Płynny powrót" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.ToggleSmoothGlideBinding)), "Włącza lub wyłącza płynny powrót etykiet. Wymaga sprytnych etykiet.\n\nDomyślnie brak skrótu." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleSmoothGlideActionName), "Płynny powrót" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.TogglePanelBinding)), "Otwórz/zamknij panel pomiarów" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "Otwórz/zamknij panel pomiarów" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.TogglePanelBinding)), "Otwiera lub zamyka panel pomiarów.\n\nDomyślnie = Shift + L. Także w edytorze. Można usunąć skrót." },
                { m_Settings.GetOptionTabLocaleID(EngineerToolkitSettings.About), "O modzie" },
                { m_Settings.GetOptionGroupLocaleID(EngineerToolkitSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(EngineerToolkitSettings.kAboutLinks), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.NameText)), "Mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.NameText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.VersionText)), "Wersja" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.VersionText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.OpenParadox)), "Mody Paradox River-Mochi" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.OpenParadox)), "**Otwórz stronę autora w Paradox Mods.**" },
                { m_Settings.GetOptionGroupLocaleID(EngineerToolkitSettings.kDebug), "Debug" },
            };
        }

        public void Unload() { }
    }
}
