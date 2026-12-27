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
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kDependency), "Mod requis" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MissingHCNotice)), "<Installe Hover Colors> pour utiliser CIV.\nUtilise le bouton ci-dessous, puis redémarre le jeu." },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MissingHCNotice)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.IncompatibleHCNotice)), "<Mets à jour Hover Colors> pour utiliser CIV.\nUtilise le bouton ci-dessous, puis redémarre le jeu." },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.IncompatibleHCNotice)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenHoverColors)), "Obtenir Hover Colors" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenHoverColors)), "Ouvre le mod requis sur Paradox Mods." },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.KeyBindings), "Raccourcis" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kRealistic), "Aide à la conception réaliste" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kSpecialCases), "Pentes spéciales" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kPanel), "Panneau" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kKeyBindings), "Raccourcis" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.LauncherLocation)), "▪ Emplacement du bouton du panneau" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.LauncherLocation)),
                    "Choisis un coin supérieur + menu universel des mods, ou le menu seul.\n" +
                    "\n" +
                    "**Menu universel des mods** = icône Paradox en bas à droite.\n" +
                    "Le bouton du coin change immédiatement de position."
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "En haut à gauche + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "En haut à droite + Universal (défaut)" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Universal Mod Menu seul" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)), "▪ Format des unités" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)),
                    "**Comme le jeu (défaut) :** Suit le réglage des unités du jeu.\n" +
                    "**Métrique :** Mètres.\n" +
                    "**Unités US :** Yards pour longueur et distance ; pieds pour hauteur et rayon.\n" +
                    "\n" +
                    "En ville, <U = 8 m> par case de zonage, uniquement pour longueur et distance."
                },
                { m_Settings.GetMeasurementSystemLocaleID("Game"), "Comme le jeu (défaut)" },
                { m_Settings.GetMeasurementSystemLocaleID("Metric"), "Métrique" },
                { m_Settings.GetMeasurementSystemLocaleID("Imperial"), "Unités US" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)), "▪ Pentes et courbes réalistes" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)),
                    "Les couleurs d'avertissement passent au jaune ou au rouge pour la **pente et le rayon Rmin**.\n" +
                    "- Ne modifie pas les limites de construction.\n" +
                    "- Utile avec Anarchy si les avertissements du jeu sont désactivés.\n" +
                    "- Les pentes spéciales ci-dessous fonctionnent avec tout profil de pays, sauf Vanilla.\n" +
                    "\n" +
                    "**Vanilla :** Le rouge suit l'avertissement de pente excessive du jeu.\n" +
                    "**États-Unis :** Voies locales/collectrices, courbes autoroutières selon la vitesse ; rail conventionnel <2 %>.\n" +
                    "**Chine :** Voirie urbaine, autoroutes modernes ; rail mixte <0,6 %>.\n" +
                    "**Allemagne :** Routes urbaines/rurales, Autobahn ; lignes principales <1,25 %, Rmin 300 m>.\n" +
                    "**Inde :** Routes de district, grands axes, voies rapides ; voie large <env. 0,67 %>.\n" +
                    "**Japon :** Rues étroites, autoroutes ; rail conventionnel <2,5 %>.\n" +
                    "\n" +
                    "**Rayon de courbe Rmin** = rayon minimal pour la vitesse nominale par défaut.\n" +
                    "Ce sont des références approximatives, pas des limites de construction."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MountainRoads)), "Routes de montagne (États-Unis)" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MountainRoads)),
                    "**Références des routes de montagne (États-Unis)**\n" +
                    "- <Voies locales/collectrices : 9–17 %> (jusqu'à 60 mph).\n" +
                    "- <Autoroutes : 5–6 %> (plages de 50–60 mph).\n\n" +
                    "▪ Compatible avec tout profil de pays ; inactif en Vanilla.\n" +
                    "\n" +
                    "▪ Couleurs d'avertissement uniquement ; limites du jeu inchangées."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)), "Tramways de San Francisco" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)),
                    "**Exemple de pente J-Church :** <9 %>.\n" +
                    "S'applique aux voies de tram et aux rues avec tram.\n" +
                    "Choisissez une seule option de San Francisco.\n" +
                    "▪ Compatible avec tout profil de pays ; inactif en Vanilla.\n" +
                    "\n" +
                    "▪ Couleurs d'avertissement uniquement ; limites du jeu inchangées."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SanFranciscoCableCars)), "Tramways à câble de San Francisco" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SanFranciscoCableCars)),
                    "**Exemple de pente Powell-Hyde :** <21 %>.\n" +
                    "Utilise les voies de tram et les rues avec tram pour simuler les tramways à câble.\n" +
                    "Choisissez une seule option de San Francisco.\n" +
                    "▪ Compatible avec tout profil de pays ; inactif en Vanilla.\n" +
                    "\n" +
                    "▪ Couleurs d'avertissement uniquement ; limites du jeu inchangées."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SBahnSubways)), "Métro de type S-Bahn" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SBahnSubways)),
                    "**Lignes urbaines voyageurs en forte pente :** référence de pente de <4 %>.\n" +
                    "S'applique au métro, pas au fret ni aux grandes lignes.\n" +
                    "▪ Compatible avec tout profil de pays ; inactif en Vanilla.\n" +
                    "\n" +
                    "▪ Couleurs d'avertissement uniquement ; limites du jeu inchangées."
                },
                { m_Settings.GetEngineeringProfileLocaleID("Adaptive"), "Vanilla" },
                { m_Settings.GetEngineeringProfileLocaleID("USA"), "États-Unis" },
                { m_Settings.GetEngineeringProfileLocaleID("Germany"), "Allemagne" },
                { m_Settings.GetEngineeringProfileLocaleID("China"), "Chine" },
                { m_Settings.GetEngineeringProfileLocaleID("Japan"), "Japon" },
                { m_Settings.GetEngineeringProfileLocaleID("India"), "Inde" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)), "▪ Style du panneau" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)),
                    "Choisis **Noir minimaliste** ou **Bleu-gris du jeu**.\n" +
                    "L'opacité ne concerne que le fond."
                },
                { m_Settings.GetPanelStyleLocaleID("Black"), "Noir minimaliste" },
                { m_Settings.GetPanelStyleLocaleID("BlueGray"), "Bleu-gris du jeu (défaut)" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)), "▪ Opacité du panneau" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)),
                    "Ajuste uniquement le **fond du panneau**.\n" +
                    "Le texte et les icônes restent opaques."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)), "Journaliser les limites de pente" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)),
                    "Écrit les limites de pente des routes, chemins et voies chargés dans <CivilEngineer.log>.\n" +
                    "\n" +
                    "Le rapport explique la limite actuelle du jeu et celle de l'asset chargé."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenLog)), "Ouvrir le journal" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenLog)),
                    "Ouvre <CivilEngineer.log>, ou le dossier Logs si le fichier manque."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)), "▪ Afficher le coût dans CIV Stats" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)),
                    "Affiche le coût de construction du jeu sur la dernière ligne des **statistiques CIV**.\n" +
                    "\n" +
                    "<Désactivé par défaut>. Pas d'étiquette flottante supplémentaire."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)), "▪ Afficher automatiquement" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)),
                    "**Activé (recommandé) :** Ouvre le panneau lors du tracé de routes, chemins ou voies.\n" +
                    "**Désactivé :** Ouvre avec le bouton rapporteur ou le raccourci du panneau.\n" +
                    "\n" +
                    "- Les étiquettes intelligentes fonctionnent même panneau fermé.\n" +
                    "- Fais glisser pour déplacer ; la position est enregistrée automatiquement.\n" +
                    "- X ferme temporairement. Si l'ouverture auto est activée, le panneau revient au prochain outil de tracé."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)), "Étiquettes intelligentes" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)),
                    "Active ou désactive les **Étiquettes intelligentes** lors du tracé de routes, chemins ou voies.\n" +
                    "- Meilleur placement, moins de chevauchements.\n" +
                    "- Masque les coûts et aides souris ; conserve mesures et avertissements.\n" +
                    "\n" +
                    "<Non attribué par défaut>. Choisis ton raccourci."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "Étiquettes intelligentes" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)), "Œil, afficher/masquer les mesures" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)),
                    "Affiche ou masque immédiatement les mesures lors du tracé de réseaux.\n" +
                    "\n" +
                    "<Non attribué par défaut>. Choisis ton raccourci."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "Œil, afficher/masquer les mesures" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)), "Retour fluide" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)),
                    "Active ou désactive le **Retour fluide** des étiquettes de tracé.\n" +
                    "Nécessite les étiquettes intelligentes.\n" +
                    "\n" +
                    "<Non attribué par défaut>. Supprime les raccourcis inutiles."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleSmoothGlideActionName), "Retour fluide" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)), "Ouvrir/fermer le panneau d’ingénierie" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "Ouvrir/fermer le panneau d’ingénierie" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)),
                    "Ouvre ou ferme le panneau d'ingénierie.\n" +
                    "Utile dans l'éditeur.\n" +
                    "\n" +
                    "Défaut : <Maj + L>. Supprime le raccourci si inutile."
                },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.About), "À propos" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutLinks), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.NameText)), "Mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.NameText)), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.VersionText)), "Version" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.VersionText)), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenParadox)), "Mods Paradox de River-Mochi" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenParadox)),
                    "Ouvre la page **Paradox Mods de River-Mochi**."
                },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kDebug), "Debug" },
            };
        }

        public void Unload() { }
    }
}
