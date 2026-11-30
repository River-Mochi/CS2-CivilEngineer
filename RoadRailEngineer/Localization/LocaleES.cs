// <copyright file="LocaleES.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// File: Localization/LocaleES.cs
// Purpose: Spanish (es-ES) strings for the Options Menu.
// Strings for the in-city cohtml panel live separately in L10n/lang/es-ES.json.

namespace RoadRailEngineer
{
    using System.Collections.Generic;
    using Colossal;

    public class LocaleES : IDictionarySource
    {
        private readonly RoadRailEngineerSettings m_Settings;

        public LocaleES(RoadRailEngineerSettings settings)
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
                { m_Settings.GetOptionTabLocaleID(RoadRailEngineerSettings.Actions), "Acciones" },
                { m_Settings.GetOptionTabLocaleID(RoadRailEngineerSettings.KeyBindings), "Atajos" },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kPanel), "Panel" },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kKeyBindings), "Atajos" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.LauncherLocation)), "▪ Ubicación del botón del panel" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.LauncherLocation)),
                    "Elige arriba a la izquierda, arriba a la derecha o el Universal Mod Menu. El botón cambia de ubicación al cambiar esta opción."
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "Arriba a la izquierda + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "Arriba a la derecha + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Universal Mod Menu" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.MeasurementSystem)), "▪ Formato de unidades" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.MeasurementSystem)), "**Como el juego** = sigue el ajuste del juego.\n\n**Métrico** = metros.\n**Unidades de EE. UU.** = yardas para distancias, pies para alturas y radios.\n\nU = 8 m." },
                { m_Settings.GetMeasurementSystemLocaleID("Game"), "Como el juego (predeterminado)" },
                { m_Settings.GetMeasurementSystemLocaleID("Metric"), "Métrico" },
                { m_Settings.GetMeasurementSystemLocaleID("Imperial"), "Unidades de EE. UU." },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerPanelStyle)), "▪ Estilo del panel" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerPanelStyle)), "Panel negro o azul grisáceo como el juego. La opacidad solo afecta al fondo." },
                { m_Settings.GetPanelStyleLocaleID("Black"), "Negro minimalista (predeterminado)" },
                { m_Settings.GetPanelStyleLocaleID("BlueGray"), "Azul grisáceo del juego" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerPanelOpacity)), "▪ Opacidad del panel" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerPanelOpacity)), "Solo cambia el fondo; texto e iconos siguen opacos." },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.DumpNetworkSlopeLimits)), "Registrar límites de pendiente" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.DumpNetworkSlopeLimits)), "Informe de desarrollo: revisa una vez las vías, caminos y vías férreas cargadas. Guarda sus límites en RoadRailEngineer.log." },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerEnabled)), "▪ Mostrar panel automáticamente" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerEnabled)), "**Sí (recomendado)** = Abrir al dibujar vías o carreteras.\n\n**No** = Abrir con el transportador, engranaje HC o tecla.\n\nEl filtro funciona incluso con el panel cerrado.\n\nArrastra el panel: su posición se guarda. Ciérralo con X; se abrirá al volver a la herramienta." },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadAngleTooltipsBinding)), "Filtro de avisos viales" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadAngleTooltipsBinding)),
                    "Atajo para reducir avisos al trazar carreteras o caminos.\n" +
                    "Oculta Coste, Colocar/Deshacer y modo de trazado.\n" +
                    "Ángulos y longitudes siguen visibles. La pendiente aparece junto al cursor sin taparse."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "Filtro de avisos viales" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadLabelsBinding)), "Mostrar/ocultar etiquetas viales" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadLabelsBinding)), "Muestra u oculta medidas y avisos de construcción al dibujar vías.\nLas alertas y el estado de Anarchy siguen visibles. Sin tecla predeterminada." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "Mostrar/ocultar etiquetas viales" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.TogglePanelBinding)), "Abrir/cerrar panel de ingeniería" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "Abrir/cerrar panel de ingeniería" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.TogglePanelBinding)), "Abrir/cerrar panel de ingeniería. (HC gear / hotkey)" },
                { m_Settings.GetOptionTabLocaleID(RoadRailEngineerSettings.About), "Acerca de" },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kAboutLinks), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.NameText)), "Mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.NameText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.VersionText)), "Versión" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.VersionText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.OpenParadox)), "Mods de Paradox de River-Mochi" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.OpenParadox)), "**Abrir la página de Paradox Mods del autor.**" },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kDebug), "Debug" },
            };
        }

        public void Unload() { }
    }
}
