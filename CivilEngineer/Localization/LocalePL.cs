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
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kDependency), "Wymagany mod" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MissingHCNotice)), "<Zainstaluj Hover Colors>, aby używać CIV.\nUżyj przycisku poniżej, a następnie uruchom grę ponownie." },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MissingHCNotice)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.IncompatibleHCNotice)), "<Zaktualizuj Hover Colors>, aby używać CIV.\nUżyj przycisku poniżej, a następnie uruchom grę ponownie." },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.IncompatibleHCNotice)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenHoverColors)), "Pobierz Hover Colors" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenHoverColors)), "Otwórz wymagany mod w Paradox Mods." },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.KeyBindings), "Skróty" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kRealistic), "Realistyczne wskazówki" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kSpecialCases), "Specjalne nachylenia" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kPanel), "Panel" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kKeyBindings), "Skróty" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.LauncherLocation)), "▪ Położenie przycisku panelu" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.LauncherLocation)),
                    "Wybierz górny róg + uniwersalne menu modów lub samo menu.\n" +
                    "\n" +
                    "**Uniwersalne menu modów** = ikona Paradox w prawym dolnym rogu.\n" +
                    "Przycisk w rogu natychmiast zmienia położenie."
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "Lewy górny róg + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "Prawy górny róg + Universal (domyślnie)" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Tylko Universal Mod Menu" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)), "▪ Format jednostek" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)),
                    "**Jak w grze (domyślnie):** Zgodnie z ustawieniami jednostek gry.\n" +
                    "**Metryczny:** Metry.\n" +
                    "**Jednostki USA:** Jardy dla długości i odległości; stopy dla wysokości i promienia.\n" +
                    "\n" +
                    "W panelu miasta <U = 8 m> na pole strefy, tylko dla długości i odległości."
                },
                { m_Settings.GetMeasurementSystemLocaleID("Game"), "Jak w grze (domyślnie)" },
                { m_Settings.GetMeasurementSystemLocaleID("Metric"), "Metryczny" },
                { m_Settings.GetMeasurementSystemLocaleID("Imperial"), "Jednostki USA" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)), "▪ Realistyczne nachylenia i łuki" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)),
                    "Kolory ostrzegawcze zmieniają się na żółte lub czerwone dla **nachylenia i promienia Rmin**.\n" +
                    "- Nie zmienia limitów budowy.\n" +
                    "- Przydatne z Anarchy, gdy ostrzeżenia gry są wyłączone.\n" +
                    "- Poniższe specjalne nachylenia działają z każdym profilem kraju, ale nie z Vanilla.\n" +
                    "\n" +
                    "**Vanilla:** Czerwony odpowiada ostrzeżeniu gry o zbyt dużym nachyleniu.\n" +
                    "**USA:** Drogi lokalne/zbiorcze, łuki autostrad zależne od prędkości; kolej konwencjonalna <2%>.\n" +
                    "**Chiny:** Drogi miejskie, nowoczesne autostrady; kolej mieszana <0,6%>.\n" +
                    "**Niemcy:** Drogi miejskie/wiejskie, Autobahn; kolej główna <1,25%, Rmin 300 m>.\n" +
                    "**Indie:** Drogi okręgowe, główne i ekspresowe; kolej szerokotorowa <ok. 0,67%>.\n" +
                    "**Japonia:** Wąskie drogi miejskie, autostrady; kolej konwencjonalna <2,5%>.\n" +
                    "\n" +
                    "**Promień łuku Rmin** = minimalny promień dla domyślnej prędkości nominalnej.\n" +
                    "To przybliżone wartości, nie limity budowy."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MountainRoads)), "Drogi górskie (USA)" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MountainRoads)),
                    "**Wartości dla dróg górskich (USA)**\n" +
                    "- <Drogi lokalne/zbiorcze: 9–17%> (do 60 mph).\n" +
                    "- <Autostrady: 5–6%> (zakres 50–60 mph).\n\n" +
                    "▪ Działa z każdym profilem kraju; nie działa w Vanilla.\n" +
                    "\n" +
                    "▪ Tylko kolory ostrzegawcze; limity gry bez zmian."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)), "Tramwaje w San Francisco" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)),
                    "**Przykład nachylenia J-Church:** <9%>.\n" +
                    "Dotyczy torów tramwajowych i ulic z tramwajami.\n" +
                    "Wybierz tylko jedną opcję San Francisco.\n" +
                    "▪ Działa z każdym profilem kraju; nie działa w Vanilla.\n" +
                    "\n" +
                    "▪ Tylko kolory ostrzegawcze; limity gry bez zmian."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SanFranciscoCableCars)), "Tramwaje linowe w San Francisco" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SanFranciscoCableCars)),
                    "**Przykład nachylenia Powell-Hyde:** <21%>.\n" +
                    "Tory i ulice tramwajowe służą do odwzorowania tramwajów linowych.\n" +
                    "Wybierz tylko jedną opcję San Francisco.\n" +
                    "▪ Działa z każdym profilem kraju; nie działa w Vanilla.\n" +
                    "\n" +
                    "▪ Tylko kolory ostrzegawcze; limity gry bez zmian."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SBahnSubways)), "Metro w stylu S-Bahn" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SBahnSubways)),
                    "**Strome miejskie trasy pasażerskie:** nachylenie odniesienia <4%>.\n" +
                    "Dotyczy metra, nie kolei towarowej ani głównych linii.\n" +
                    "▪ Działa z każdym profilem kraju; nie działa w Vanilla.\n" +
                    "\n" +
                    "▪ Tylko kolory ostrzegawcze; limity gry bez zmian."
                },
                { m_Settings.GetEngineeringProfileLocaleID("Adaptive"), "Vanilla" },
                { m_Settings.GetEngineeringProfileLocaleID("USA"), "USA" },
                { m_Settings.GetEngineeringProfileLocaleID("Germany"), "Niemcy" },
                { m_Settings.GetEngineeringProfileLocaleID("China"), "Chiny" },
                { m_Settings.GetEngineeringProfileLocaleID("Japan"), "Japonia" },
                { m_Settings.GetEngineeringProfileLocaleID("India"), "Indie" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)), "▪ Styl panelu" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)),
                    "Wybierz **Minimalistyczny czarny** lub **Niebieskoszary jak w grze**.\n" +
                    "Krycie zmienia tylko tło."
                },
                { m_Settings.GetPanelStyleLocaleID("Black"), "Minimalistyczny czarny" },
                { m_Settings.GetPanelStyleLocaleID("BlueGray"), "Niebieskoszary jak w grze (domyślnie)" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)), "▪ Krycie panelu" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)),
                    "Zmieniaj tylko **tło panelu**.\n" +
                    "Tekst i ikony pozostają nieprzezroczyste."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)), "Zapisz limity nachylenia" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)),
                    "Zapisuje limity nachylenia wczytanych dróg, ścieżek i torów w <CivilEngineer.log>.\n" +
                    "\n" +
                    "Raport wyjaśnia aktualny limit gry i limit wczytanego zasobu."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenLog)), "Otwórz log" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenLog)),
                    "Otwiera <CivilEngineer.log> lub folder Logs, jeśli brakuje pliku."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)), "▪ Pokaż koszt w CIV Dane" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)),
                    "Pokazuje koszt budowy z gry w ostatnim wierszu **statystyk CIV**.\n" +
                    "\n" +
                    "<Domyślnie wyłączone>. Bez dodatkowej pływającej etykiety."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)), "▪ Automatycznie pokazuj panel" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)),
                    "**Włączone (zalecane):** Otwiera panel podczas rysowania dróg, ścieżek lub torów.\n" +
                    "**Wyłączone:** Otwiera przyciskiem kątomierza lub skrótem panelu.\n" +
                    "\n" +
                    "- Sprytne etykiety działają także przy zamkniętym panelu.\n" +
                    "- Przeciągnij, aby przesunąć; pozycja zapisuje się automatycznie.\n" +
                    "- X zamyka tymczasowo. Przy automatycznym otwieraniu panel wraca przy następnym narzędziu rysowania."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)), "Sprytne etykiety" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)),
                    "Przełącza **Sprytne etykiety** podczas rysowania dróg, ścieżek lub torów.\n" +
                    "- Lepsze rozmieszczenie, mniej nakładania.\n" +
                    "- Ukrywa koszt i podpowiedzi myszy; pozostawia pomiary i ostrzeżenia.\n" +
                    "\n" +
                    "<Domyślnie bez przypisania>. Wybierz własny skrót."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "Sprytne etykiety" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)), "Oko, pokaż/ukryj etykiety" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)),
                    "Natychmiast pokazuje lub ukrywa etykiety pomiarów podczas rysowania sieci.\n" +
                    "\n" +
                    "<Domyślnie bez przypisania>. Wybierz własny skrót."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "Oko, pokaż/ukryj etykiety" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)), "Płynny powrót" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)),
                    "Przełącza **Płynny powrót** etykiet rysowania.\n" +
                    "Wymaga sprytnych etykiet.\n" +
                    "\n" +
                    "<Domyślnie bez przypisania>. Usuń zbędne skróty."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleSmoothGlideActionName), "Płynny powrót" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)), "Otwórz/zamknij panel pomiarów" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "Otwórz/zamknij panel pomiarów" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)),
                    "Otwiera lub zamyka panel inżynieryjny.\n" +
                    "Przydatne w edytorze.\n" +
                    "\n" +
                    "Domyślnie: <Shift + L>. Usuń skrót, jeśli niepotrzebny."
                },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.About), "O modzie" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutLinks), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.NameText)), "Mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.NameText)), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.VersionText)), "Wersja" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.VersionText)), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenParadox)), "Mody Paradox River-Mochi" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenParadox)),
                    "Otwiera stronę **Paradox Mods River-Mochi**."
                },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kDebug), "Debug" },
            };
        }

        public void Unload() { }
    }
}
