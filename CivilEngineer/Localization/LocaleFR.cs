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

namespace CivilEngineer
{
    using System.Collections.Generic;
    using Colossal;

    public class LocaleFR : IDictionarySource
    {
        private readonly CivilEngineerSettings m_Settings;

        public LocaleFR(CivilEngineerSettings settings)
        {
            m_Settings = settings;
        }

        public IEnumerable<KeyValuePair<string, string>> ReadEntries(
            IList<IDictionaryEntryError> errors,
            Dictionary<string, int> indexCounts)
        {
            return new Dictionary<string, string>
            {
                { m_Settings.GetSettingsLocaleID(), "Civil Engineer (CIV) – Génie civil" },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.Actions), "Actions" },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.KeyBindings), "Raccourcis" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kRealistic), "Aide à la conception réaliste" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kPanel), "Panneau" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kKeyBindings), "Raccourcis" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.LauncherLocation)), "▪ Emplacement du bouton du panneau" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.LauncherLocation)),
                    "Choisissez un coin supérieur + Universal Mod Menu, ou le menu seul.\n\n**Universal Mod Menu** = icône Paradox en bas à droite.\nLe bouton du coin se déplace immédiatement."
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "En haut à gauche + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "En haut à droite + Universal (défaut)" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Universal Mod Menu seul" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)), "▪ Format des unités" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)), "**Comme le jeu (défaut)** = suit le réglage du jeu.\n\n**Métrique** = mètres.\n**Unités US** = yards pour les longueurs et distances ; pieds pour les hauteurs et rayons.\n\nU dans le panneau = 8 m par case de zonage, uniquement pour les longueurs et distances." },
                { m_Settings.GetMeasurementSystemLocaleID("Game"), "Comme le jeu (défaut)" },
                { m_Settings.GetMeasurementSystemLocaleID("Metric"), "Métrique" },
                { m_Settings.GetMeasurementSystemLocaleID("Imperial"), "Unités US" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)), "▪ Pentes et courbes réalistes" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)), "Vanilla : références du jeu uniquement.\nChine : voirie urbaine, autoroutes ; rail mixte, 0,6 %.\nAllemagne : routes urbaines/rurales, Autobahn ; rail principal, 1,25 % et 300 m.\nInde : routes de district, grands axes, voies rapides ; voie large, env. 0,67 %.\nJapon : rues étroites, autoroutes ; rail conventionnel, 2,5 %.\nÉtats-Unis : voies locales/collectrices, autoroutes ; rail conventionnel, 2 %.\nUtilise les vitesses nominales par défaut. Exemples, pas limites de construction." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MountainRoads)), "Routes de montagne (États-Unis)" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MountainRoads)), "Pentes de 9–17 % sur les voies locales/collectrices (jusqu’à 60 mph), 5–6 % sur autoroutes (50–60 mph). Couleurs uniquement ; limites du jeu inchangées." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)), "Tramways de San Francisco" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)), "Pente de 9 % de la ligne J-Church pour voies de tram et rues avec tram. Couleurs uniquement ; limites du jeu inchangées." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SanFranciscoCableCars)), "Tramways à câble de San Francisco" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SanFranciscoCableCars)), "Pente de 21 % de Powell-Hyde. Utilise les voies de tram et rues avec tram comme substitut ; prioritaire sur l’option 9 %. Couleurs uniquement ; limites du jeu inchangées." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SBahnSubways)), "Métro de type S-Bahn" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SBahnSubways)), "Exemple de pente à 4 % pour les lignes urbaines voyageurs en forte pente, plutôt que fret ou grandes lignes. Couleurs uniquement ; limites du jeu inchangées." },
                { m_Settings.GetEngineeringProfileLocaleID("Adaptive"), "Vanilla" },
                { m_Settings.GetEngineeringProfileLocaleID("USA"), "États-Unis" },
                { m_Settings.GetEngineeringProfileLocaleID("Germany"), "Allemagne" },
                { m_Settings.GetEngineeringProfileLocaleID("China"), "Chine" },
                { m_Settings.GetEngineeringProfileLocaleID("Japan"), "Japon" },
                { m_Settings.GetEngineeringProfileLocaleID("India"), "Inde" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)), "▪ Style du panneau" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)), "Panneau noir ou bleu-gris comme le jeu. L’opacité ne change que le fond." },
                { m_Settings.GetPanelStyleLocaleID("Black"), "Noir minimaliste (défaut)" },
                { m_Settings.GetPanelStyleLocaleID("BlueGray"), "Bleu-gris du jeu" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)), "▪ Opacité du panneau" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)), "Seul le fond change ; le texte et les icônes restent opaques." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)), "Journaliser les limites de pente" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)),
                    "Écrit les limites de pente des routes, chemins et voies chargés dans CivilEngineer.log.\n\n" +
                    "Le rapport explique la limite actuelle du jeu et celle de l’asset chargé."
                },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenLog)), "Ouvrir le journal" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenLog)), "Ouvre CivilEngineer.log ou le dossier Logs si le fichier manque." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)), "▪ Afficher le coût dans CIV Stats" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)),
                    "Affiche le coût de construction du jeu sur la dernière ligne de CIV Stats.\n\n" +
                    "Désactivé par défaut. Pas d’étiquette flottante supplémentaire."
                },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)), "▪ Afficher automatiquement" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)), "**Oui (recommandé)** = Ouvrir au tracé des routes, chemins ou voies ferrées.\n\n**Non** = Ouvrir avec un bouton rapporteur ou le raccourci du panneau.\n\nLes étiquettes intelligentes fonctionnent même panneau fermé.\nDéplacez le panneau en le faisant glisser ; sa position est enregistrée automatiquement.\nX ferme temporairement. Si l’ouverture automatique est active, le panneau revient au prochain tracé." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)), "Étiquettes intelligentes" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)), "Active ou désactive les étiquettes intelligentes lors du tracé de routes, chemins ou voies ferrées.\n\nMeilleur placement, moins de chevauchements. Masque coûts et aides de souris, conserve mesures et avertissements.\n\nPar défaut = L. Effacez le raccourci si inutile." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "Étiquettes intelligentes" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)), "Œil, afficher/masquer les mesures" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)), "Non attribué par défaut. Choisissez la touche de votre choix.\nAffiche ou masque instantanément les mesures lors du tracé de réseaux (routes, voies ferrées, etc.)." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "Œil, afficher/masquer les mesures" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)), "Retour fluide" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)), "Active ou désactive le retour fluide des étiquettes. Requiert les étiquettes intelligentes.\n\nAucun raccourci par défaut.\nVous pouvez supprimer les raccourcis inutiles." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleSmoothGlideActionName), "Retour fluide" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)), "Ouvrir/fermer le panneau d’ingénierie" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "Ouvrir/fermer le panneau d’ingénierie" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)), "Ouvre ou ferme le panneau d’ingénierie.\n\nPar défaut = Maj + L. Aussi dans l’éditeur. Effaçable si inutile." },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.About), "À propos" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutLinks), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.NameText)), "Mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.NameText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.VersionText)), "Version" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.VersionText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenParadox)), "Mods Paradox de River-Mochi" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenParadox)), "**Ouvrir la page Paradox Mods de l’auteur.**" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kDebug), "Debug" },
            };
        }

        public void Unload() { }
    }
}
