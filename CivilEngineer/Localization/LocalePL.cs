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

namespace CivilEngineer
{
    using System.Collections.Generic;
    using Colossal;

    public class LocalePL : IDictionarySource
    {
        private readonly CivilEngineerSettings m_Settings;

        public LocalePL(CivilEngineerSettings settings)
        {
            m_Settings = settings;
        }

        public IEnumerable<KeyValuePair<string, string>> ReadEntries(
            IList<IDictionaryEntryError> errors,
            Dictionary<string, int> indexCounts)
        {
            return new Dictionary<string, string>
            {
                { m_Settings.GetSettingsLocaleID(), "Civil Engineer (CIV) – Inżynieria lądowa" },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.Actions), "Akcje" },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.KeyBindings), "Skróty" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kRealistic), "Realistyczne wskazówki" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kPanel), "Panel" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kKeyBindings), "Skróty" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.LauncherLocation)), "▪ Położenie przycisku panelu" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.LauncherLocation)),
                    "Wybierz górny róg + Universal Mod Menu albo samo menu.\n\n**Universal Mod Menu** = ikona Paradox w prawym dolnym rogu.\nPrzycisk w rogu przenosi się natychmiast."
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "Lewy górny róg + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "Prawy górny róg + Universal (domyślnie)" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Tylko Universal Mod Menu" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)), "▪ Format jednostek" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)), "**Jak w grze (domyślnie)** = ustawienie gry.\n\n**Metryczny** = metry.\n**Jednostki USA** = jardy dla długości i odległości; stopy dla wysokości i promieni.\n\nU w panelu = 8 m na pole strefy, tylko dla długości i odległości." },
                { m_Settings.GetMeasurementSystemLocaleID("Game"), "Jak w grze (domyślnie)" },
                { m_Settings.GetMeasurementSystemLocaleID("Metric"), "Metryczny" },
                { m_Settings.GetMeasurementSystemLocaleID("Imperial"), "Jednostki USA" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)), "▪ Realistyczne nachylenia i łuki" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)), "Vanilla korzysta z limitów gry. Wybierz kraj, aby uzyskać wartości odniesienia dla dróg i kolei konwencjonalnej. Domyślna prędkość nominalna przybliża prędkość projektową, bez uwzględniania późniejszych zmian. Ostrzeżenia gry pozostają bez zmian." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MountainRoads)), "Drogi górskie (USA)" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MountainRoads)), "Stosuje nachylenia dróg górskich USA. Zachowuje promienie wybranego kraju." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)), "Tramwaje San Francisco" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)), "Stosuje nachylenie odniesienia 9% dla samodzielnych torów tramwajowych." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SBahnSubways)), "Metro w stylu S-Bahn" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SBahnSubways)), "Stosuje nachylenie odniesienia 4% dla metra." },
                { m_Settings.GetEngineeringProfileLocaleID("Adaptive"), "Vanilla" },
                { m_Settings.GetEngineeringProfileLocaleID("USA"), "USA" },
                { m_Settings.GetEngineeringProfileLocaleID("Germany"), "Niemcy" },
                { m_Settings.GetEngineeringProfileLocaleID("China"), "Chiny" },
                { m_Settings.GetEngineeringProfileLocaleID("Japan"), "Japonia" },
                { m_Settings.GetEngineeringProfileLocaleID("India"), "Indie" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)), "▪ Styl panelu" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)), "Czarny lub niebieskoszary panel. Krycie zmienia tylko tło." },
                { m_Settings.GetPanelStyleLocaleID("Black"), "Minimalistyczny czarny (domyślnie)" },
                { m_Settings.GetPanelStyleLocaleID("BlueGray"), "Niebieskoszary jak w grze" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)), "▪ Krycie panelu" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)), "Zmienia tylko tło; tekst i ikony pozostają nieprzezroczyste." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)), "Zapisz limity nachylenia" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)),
                    "Zapisuje limity nachylenia wczytanych dróg, ścieżek i torów w CivilEngineer.log.\n\n" +
                    "Raport wyjaśnia aktualny limit gry i limit wczytanego zasobu."
                },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenLog)), "Otwórz log" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenLog)), "Otwiera CivilEngineer.log lub folder Logs, jeśli pliku nie ma." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)), "▪ Pokaż koszt w CIV Dane" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)),
                    "Pokazuje koszt budowy z gry w ostatnim wierszu CIV Dane.\n\n" +
                    "Domyślnie wyłączone. Bez dodatkowej pływającej etykiety."
                },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)), "▪ Automatycznie pokazuj panel" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)), "**Wł. (zalecane)** = Otwórz przy rysowaniu dróg, ścieżek lub torów.\n\n**Wył.** = Otwórz przyciskiem kątomierza lub skrótem panelu.\n\nSprytne etykiety działają też przy zamkniętym panelu.\nPrzeciągnij panel; jego pozycja zapisuje się automatycznie.\nX zamyka tymczasowo. Przy włączonej automatyce panel wróci przy kolejnym użyciu narzędzia." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)), "Sprytne etykiety" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)), "Przełącza sprytne etykiety podczas rysowania dróg, ścieżek lub torów.\n\nLepsze położenie, mniej nakładania. Ukrywa koszty i podpowiedzi myszy, zachowuje pomiary i ostrzeżenia.\n\nDomyślnie = L. Usuń skrót, jeśli zbędny." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "Sprytne etykiety" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)), "Oko, pokaż/ukryj etykiety" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)), "Domyślnie brak skrótu. Wybierz dowolny klawisz.\nNatychmiast pokazuje lub ukrywa etykiety pomiarów podczas rysowania sieci (np. dróg i torów)." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "Oko, pokaż/ukryj etykiety" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)), "Płynny powrót" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)), "Włącza lub wyłącza płynny powrót etykiet. Wymaga sprytnych etykiet.\n\nDomyślnie brak skrótu.\nMożesz usunąć niepotrzebne skróty." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleSmoothGlideActionName), "Płynny powrót" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)), "Otwórz/zamknij panel pomiarów" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "Otwórz/zamknij panel pomiarów" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)), "Otwiera lub zamyka panel pomiarów.\n\nDomyślnie = Shift + L. Także w edytorze. Można usunąć skrót." },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.About), "O modzie" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutLinks), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.NameText)), "Mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.NameText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.VersionText)), "Wersja" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.VersionText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenParadox)), "Mody Paradox River-Mochi" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenParadox)), "**Otwórz stronę autora w Paradox Mods.**" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kDebug), "Debug" },
            };
        }

        public void Unload() { }
    }
}
