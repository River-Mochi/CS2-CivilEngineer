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
                    "Elige una esquina superior + Universal Mod Menu, o solo el menú.\n\n**Universal Mod Menu** = icono de Paradox abajo a la derecha.\nEl botón de la esquina cambia de posición al instante."
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "Arriba a la izquierda + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "Arriba a la derecha + Universal (por defecto)" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Solo Universal Mod Menu" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.MeasurementSystem)), "▪ Formato de unidades" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.MeasurementSystem)), "**Como el juego (por defecto)** = sigue el ajuste del juego.\n\n**Métrico** = metros.\n**Unidades de EE. UU.** = yardas para longitud y distancia; pies para alturas y radios.\n\nU en el panel = 8 m por celda de zonificación, solo para longitud y distancia." },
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
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerEnabled)), "**Sí (recomendado)** = Abrir al trazar carreteras, caminos o vías.\n\n**No** = Abrir con un botón de transportador o el atajo del panel.\n\nLas etiquetas inteligentes funcionan con el panel cerrado.\nArrastra el panel; su posición se guarda automáticamente.\nX lo cierra por ahora. Con la apertura automática activa, se abre al volver a la herramienta." },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadAngleTooltipsBinding)), "Etiquetas inteligentes" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadAngleTooltipsBinding)), "Activa o desactiva las etiquetas inteligentes al trazar carreteras, caminos o vías.\n\nMejor ubicación y menos solapamientos. Oculta costes y ayudas del ratón, pero conserva medidas y advertencias.\n\nPredeterminado = L. Borra el atajo si no lo necesitas." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "Etiquetas inteligentes" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadLabelsBinding)), "Mostrar/ocultar etiquetas de trazado (ojo)" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadLabelsBinding)), "Muestra u oculta las medidas al trazar carreteras, caminos o vías.\n\nSin atajo predeterminado." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "Mostrar/ocultar etiquetas de trazado (ojo)" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.TogglePanelBinding)), "Abrir/cerrar panel de ingeniería" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "Abrir/cerrar panel de ingeniería" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.TogglePanelBinding)), "Abre o cierra el panel de ingeniería.\n\nPredeterminado = Mayús + L. También en el editor. Puedes borrar el atajo." },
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
