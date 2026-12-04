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

namespace EngineerToolkit
{
    using System.Collections.Generic;
    using Colossal;

    public class LocaleFR : IDictionarySource
    {
        private readonly EngineerToolkitSettings m_Settings;

        public LocaleFR(EngineerToolkitSettings settings)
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
                { m_Settings.GetOptionTabLocaleID(EngineerToolkitSettings.Actions), "Actions" },
                { m_Settings.GetOptionTabLocaleID(EngineerToolkitSettings.KeyBindings), "Raccourcis" },
                { m_Settings.GetOptionGroupLocaleID(EngineerToolkitSettings.kPanel), "Panneau" },
                { m_Settings.GetOptionGroupLocaleID(EngineerToolkitSettings.kKeyBindings), "Raccourcis" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.LauncherLocation)), "▪ Emplacement du bouton du panneau" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.LauncherLocation)),
                    "Choisissez un coin supérieur + Universal Mod Menu, ou le menu seul.\n\n**Universal Mod Menu** = icône Paradox en bas à droite.\nLe bouton du coin se déplace immédiatement."
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "En haut à gauche + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "En haut à droite + Universal (défaut)" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Universal Mod Menu seul" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.MeasurementSystem)), "▪ Format des unités" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.MeasurementSystem)), "**Comme le jeu (défaut)** = suit le réglage du jeu.\n\n**Métrique** = mètres.\n**Unités US** = yards pour les longueurs et distances ; pieds pour les hauteurs et rayons.\n\nU dans le panneau = 8 m par case de zonage, uniquement pour les longueurs et distances." },
                { m_Settings.GetMeasurementSystemLocaleID("Game"), "Comme le jeu (défaut)" },
                { m_Settings.GetMeasurementSystemLocaleID("Metric"), "Métrique" },
                { m_Settings.GetMeasurementSystemLocaleID("Imperial"), "Unités US" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.RoadEngineerPanelStyle)), "▪ Style du panneau" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.RoadEngineerPanelStyle)), "Panneau noir ou bleu-gris comme le jeu. L’opacité ne change que le fond." },
                { m_Settings.GetPanelStyleLocaleID("Black"), "Noir minimaliste (défaut)" },
                { m_Settings.GetPanelStyleLocaleID("BlueGray"), "Bleu-gris du jeu" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.RoadEngineerPanelOpacity)), "▪ Opacité du panneau" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.RoadEngineerPanelOpacity)), "Seul le fond change ; le texte et les icônes restent opaques." },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.DumpNetworkSlopeLimits)), "Journaliser les limites de pente" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.DumpNetworkSlopeLimits)), "Rapport de développement : analyse unique des routes, chemins et voies ferrées chargés. Écrit les limites dans EngineerToolkit.log." },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.RoadEngineerEnabled)), "▪ Afficher automatiquement" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.RoadEngineerEnabled)), "**Oui (recommandé)** = Ouvrir au tracé des routes, chemins ou voies ferrées.\n\n**Non** = Ouvrir avec un bouton rapporteur ou le raccourci du panneau.\n\nLes étiquettes intelligentes fonctionnent même panneau fermé.\nDéplacez le panneau en le faisant glisser ; sa position est enregistrée automatiquement.\nX ferme temporairement. Si l’ouverture automatique est active, le panneau revient au prochain tracé." },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.ToggleRoadAngleTooltipsBinding)), "Étiquettes intelligentes" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.ToggleRoadAngleTooltipsBinding)), "Active ou désactive les étiquettes intelligentes lors du tracé de routes, chemins ou voies ferrées.\n\nMeilleur placement, moins de chevauchements. Masque coûts et aides de souris, conserve mesures et avertissements.\n\nPar défaut = L. Effacez le raccourci si inutile." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "Étiquettes intelligentes" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.ToggleRoadLabelsBinding)), "Afficher/masquer les mesures de tracé (œil)" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.ToggleRoadLabelsBinding)), "Affiche ou masque les mesures lors du tracé de routes, chemins ou voies ferrées.\n\nAucun raccourci par défaut." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "Afficher/masquer les mesures de tracé (œil)" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.ToggleSmoothGlideBinding)), "Retour fluide" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.ToggleSmoothGlideBinding)), "Active ou désactive le retour fluide des étiquettes. Requiert les étiquettes intelligentes.\n\nAucun raccourci par défaut." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleSmoothGlideActionName), "Retour fluide" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.TogglePanelBinding)), "Ouvrir/fermer le panneau d’ingénierie" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "Ouvrir/fermer le panneau d’ingénierie" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.TogglePanelBinding)), "Ouvre ou ferme le panneau d’ingénierie.\n\nPar défaut = Maj + L. Aussi dans l’éditeur. Effaçable si inutile." },
                { m_Settings.GetOptionTabLocaleID(EngineerToolkitSettings.About), "À propos" },
                { m_Settings.GetOptionGroupLocaleID(EngineerToolkitSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(EngineerToolkitSettings.kAboutLinks), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.NameText)), "Mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.NameText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.VersionText)), "Version" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.VersionText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.OpenParadox)), "Mods Paradox de River-Mochi" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.OpenParadox)), "**Ouvrir la page Paradox Mods de l’auteur.**" },
                { m_Settings.GetOptionGroupLocaleID(EngineerToolkitSettings.kDebug), "Debug" },
            };
        }

        public void Unload() { }
    }
}
