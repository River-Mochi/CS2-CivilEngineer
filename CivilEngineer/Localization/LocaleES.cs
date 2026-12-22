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

namespace CivilEngineer
{
    using System.Collections.Generic;
    using Colossal;

    public class LocaleES : IDictionarySource
    {
        private readonly CivilEngineerSettings m_Settings;

        public LocaleES(CivilEngineerSettings settings)
        {
            m_Settings = settings;
        }

        public IEnumerable<KeyValuePair<string, string>> ReadEntries(
            IList<IDictionaryEntryError> errors,
            Dictionary<string, int> indexCounts)
        {
            return new Dictionary<string, string>
            {
                { m_Settings.GetSettingsLocaleID(), "Civil Engineer (CIV) – Ingeniería civil" },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.Actions), "Acciones" },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.KeyBindings), "Atajos" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kRealistic), "Guía realista" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kPanel), "Panel" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kKeyBindings), "Atajos" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.LauncherLocation)), "▪ Ubicación del botón del panel" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.LauncherLocation)),
                    "Elige una esquina superior + Universal Mod Menu, o solo el menú.\n\n**Universal Mod Menu** = icono de Paradox abajo a la derecha.\nEl botón de la esquina cambia de posición al instante."
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "Arriba a la izquierda + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "Arriba a la derecha + Universal (por defecto)" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Solo Universal Mod Menu" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)), "▪ Formato de unidades" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)), "**Como el juego (por defecto)** = sigue el ajuste del juego.\n\n**Métrico** = metros.\n**Unidades de EE. UU.** = yardas para longitud y distancia; pies para alturas y radios.\n\nU en el panel = 8 m por celda de zonificación, solo para longitud y distancia." },
                { m_Settings.GetMeasurementSystemLocaleID("Game"), "Como el juego (predeterminado)" },
                { m_Settings.GetMeasurementSystemLocaleID("Metric"), "Métrico" },
                { m_Settings.GetMeasurementSystemLocaleID("Imperial"), "Unidades de EE. UU." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)), "▪ Pendientes y curvas realistas" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)), "Vanilla: solo referencias del juego.\nChina: vías urbanas, autopistas; ferrocarril mixto, 0,6 %.\nAlemania: vías urbanas/rurales, Autobahn; ferrocarril principal, 1,25 % y 300 m.\nIndia: vías distritales, carreteras y autovías; vía ancha, aprox. 0,67 %.\nJapón: vías urbanas estrechas, autopistas; tren convencional, 2,5 %.\nEE. UU.: vías locales/colectoras, autopistas; tren convencional, 2 %.\nUsa las velocidades nominales predeterminadas. Son ejemplos, no límites de construcción." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MountainRoads)), "Carreteras de montaña (EE. UU.)" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MountainRoads)), "Pendientes de 9–17 % en vías locales/colectoras (hasta 60 mph), 5–6 % en autopistas (50–60 mph). Solo colores; no cambia los límites del juego." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)), "Tranvías de San Francisco" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)), "Pendiente del 9 % de la línea J-Church, para vías de tranvía y calles con tranvía. Solo colores; no cambia los límites del juego." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SanFranciscoCableCars)), "Tranvías de cable de San Francisco" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SanFranciscoCableCars)), "Pendiente del 21 % de Powell-Hyde. Simula el tranvía de cable en vías de tranvía y calles con tranvía; prevalece sobre el 9 %. Solo colores; no cambia los límites del juego." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SBahnSubways)), "Metro estilo S-Bahn" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SBahnSubways)), "Ejemplo del 4 % para rutas urbanas empinadas de pasajeros, no mercancías ni líneas principales. Solo colores; no cambia los límites del juego." },
                { m_Settings.GetEngineeringProfileLocaleID("Adaptive"), "Vanilla" },
                { m_Settings.GetEngineeringProfileLocaleID("USA"), "EE. UU." },
                { m_Settings.GetEngineeringProfileLocaleID("Germany"), "Alemania" },
                { m_Settings.GetEngineeringProfileLocaleID("China"), "China" },
                { m_Settings.GetEngineeringProfileLocaleID("Japan"), "Japón" },
                { m_Settings.GetEngineeringProfileLocaleID("India"), "India" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)), "▪ Estilo del panel" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)), "Panel negro o azul grisáceo como el juego. La opacidad solo afecta al fondo." },
                { m_Settings.GetPanelStyleLocaleID("Black"), "Negro minimalista (predeterminado)" },
                { m_Settings.GetPanelStyleLocaleID("BlueGray"), "Azul grisáceo del juego" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)), "▪ Opacidad del panel" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)), "Solo cambia el fondo; texto e iconos siguen opacos." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)), "Registrar límites de pendiente" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)),
                    "Guarda los límites de pendiente de carreteras, caminos y vías cargados en CivilEngineer.log.\n\n" +
                    "El informe explica el límite actual del juego y el del recurso cargado."
                },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenLog)), "Abrir registro" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenLog)), "Abre CivilEngineer.log o la carpeta Logs si falta el archivo." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)), "▪ Mostrar coste en CIV Datos" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)),
                    "Muestra el coste de construcción del juego en la última fila de CIV Datos.\n\n" +
                    "Desactivado por defecto. Sin etiqueta flotante adicional."
                },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)), "▪ Mostrar panel automáticamente" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)), "**Sí (recomendado)** = Abrir al trazar carreteras, caminos o vías.\n\n**No** = Abrir con un botón de transportador o el atajo del panel.\n\nLas etiquetas inteligentes funcionan con el panel cerrado.\nArrastra el panel; su posición se guarda automáticamente.\nX lo cierra por ahora. Con la apertura automática activa, se abre al volver a la herramienta." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)), "Etiquetas inteligentes" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)), "Activa o desactiva las etiquetas inteligentes al trazar carreteras, caminos o vías.\n\nMejor ubicación y menos solapamientos. Oculta costes y ayudas del ratón, pero conserva medidas y advertencias.\n\nPredeterminado = L. Borra el atajo si no lo necesitas." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "Etiquetas inteligentes" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)), "Ojo, mostrar/ocultar etiquetas" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)), "Sin asignar por defecto. Elige la tecla que prefieras.\nMuestra u oculta al instante las etiquetas de medición al trazar redes (p. ej., carreteras y vías férreas)." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "Ojo, mostrar/ocultar etiquetas" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)), "Retorno suave" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)), "Activa o desactiva el movimiento suave de las etiquetas. Requiere etiquetas inteligentes.\n\nSin atajo predeterminado.\nPuedes borrar los atajos que no necesites." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleSmoothGlideActionName), "Retorno suave" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)), "Abrir/cerrar panel de ingeniería" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "Abrir/cerrar panel de ingeniería" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)), "Abre o cierra el panel de ingeniería.\n\nPredeterminado = Mayús + L. También en el editor. Puedes borrar el atajo." },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.About), "Acerca de" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutLinks), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.NameText)), "Mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.NameText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.VersionText)), "Versión" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.VersionText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenParadox)), "Mods de Paradox de River-Mochi" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenParadox)), "**Abrir la página de Paradox Mods del autor.**" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kDebug), "Debug" },
            };
        }

        public void Unload() { }
    }
}
