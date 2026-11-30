// <copyright file="LocaleFR.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// File: Localization/LocaleFR.cs
// Purpose: French (fr-FR) strings for the Options Menu.
// Strings for the in-city cohtml panel live separately in L10n/lang/fr-FR.json.

namespace RoadRailEngineer
{
    using System.Collections.Generic;
    using Colossal;

    public class LocaleFR : IDictionarySource
    {
        private readonly RoadRailEngineerSettings m_Settings;

        public LocaleFR(RoadRailEngineerSettings settings)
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
                { m_Settings.GetOptionTabLocaleID(RoadRailEngineerSettings.Actions), "Actions" },
                { m_Settings.GetOptionTabLocaleID(RoadRailEngineerSettings.KeyBindings), "Raccourcis" },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kPanel), "Panneau" },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kKeyBindings), "Raccourcis" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.LauncherLocation)), "▪ Emplacement du bouton du panneau" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.LauncherLocation)),
                    "Choisissez en haut à gauche, en haut à droite ou dans l’Universal Mod Menu. Le bouton change de place dès que vous modifiez ce réglage."
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "En haut à gauche + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "En haut à droite + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Universal Mod Menu" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.MeasurementSystem)), "▪ Format des unités" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.MeasurementSystem)), "**Comme le jeu (défaut)** = suit le jeu.\n\n**Métrique** = mètres.\n**Unités US** = yards pour les distances, pieds pour les hauteurs et rayons.\n\nU = 8 m." },
                { m_Settings.GetMeasurementSystemLocaleID("Game"), "Comme le jeu (défaut)" },
                { m_Settings.GetMeasurementSystemLocaleID("Metric"), "Métrique" },
                { m_Settings.GetMeasurementSystemLocaleID("Imperial"), "Unités US" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerPanelStyle)), "▪ Style du panneau" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerPanelStyle)), "Panneau noir ou bleu-gris comme le jeu. L’opacité ne change que le fond." },
                { m_Settings.GetPanelStyleLocaleID("Black"), "Noir minimaliste (défaut)" },
                { m_Settings.GetPanelStyleLocaleID("BlueGray"), "Bleu-gris du jeu" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerPanelOpacity)), "▪ Opacité du panneau" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerPanelOpacity)), "Seul le fond change ; le texte et les icônes restent opaques." },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.DumpNetworkSlopeLimits)), "Journaliser les limites de pente" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.DumpNetworkSlopeLimits)), "Rapport de développement : analyse unique des routes, chemins et voies ferrées chargés. Écrit les limites dans RoadRailEngineer.log." },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerEnabled)), "▪ Afficher automatiquement" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerEnabled)), "**Oui (recommandé)** = Ouvrir au tracé des routes ou rails.\n\n**Non** = Ouvrir via le rapporteur, l'engrenage HC ou le raccourci.\n\nLe filtre fonctionne même si le panneau est fermé.\n\nDéplacez le panneau : sa position est mémorisée. Fermez-le avec X ; il se rouvre au prochain tracé." },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadAngleTooltipsBinding)), "Filtre des infos routières" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadAngleTooltipsBinding)),
                    "Raccourci pour alléger l'affichage lors du tracé de routes ou chemins.\n" +
                    "Masque coût, Placer/Annuler et mode de tracé.\n" +
                    "Angles et distances restent visibles. La pente apparaît près du curseur, sans chevauchement."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "Filtre des infos routières" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadLabelsBinding)), "Afficher/masquer les mesures" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadLabelsBinding)), "Affiche ou masque les mesures et aides de construction.\nLes alertes et le statut Anarchy restent visibles. Aucun raccourci par défaut." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "Afficher/masquer les mesures" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.TogglePanelBinding)), "Ouvrir/fermer le panneau" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "Ouvrir/fermer le panneau" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.TogglePanelBinding)), "Ouvrir/fermer le panneau. (HC gear / hotkey)" },
                { m_Settings.GetOptionTabLocaleID(RoadRailEngineerSettings.About), "À propos" },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kAboutLinks), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.NameText)), "Mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.NameText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.VersionText)), "Version" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.VersionText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.OpenParadox)), "Mods Paradox de River-Mochi" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.OpenParadox)), "**Ouvrir la page Paradox Mods de l’auteur.**" },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kDebug), "Debug" },
            };
        }

        public void Unload() { }
    }
}
