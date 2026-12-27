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
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kDependency), "Mod requerido" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MissingHCNotice)), "<Instala Hover Colors> para usar CIV.\nUsa el botón de abajo y reinicia el juego." },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MissingHCNotice)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.IncompatibleHCNotice)), "<Actualiza Hover Colors> para usar CIV.\nUsa el botón de abajo y reinicia el juego." },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.IncompatibleHCNotice)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenHoverColors)), "Obtener Hover Colors" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenHoverColors)), "Abre el mod requerido en Paradox Mods." },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.KeyBindings), "Atajos" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kRealistic), "Guía realista" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kSpecialCases), "Pendientes especiales" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kPanel), "Panel" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kKeyBindings), "Atajos" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.LauncherLocation)), "▪ Ubicación del botón del panel" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.LauncherLocation)),
                    "Elige una esquina superior + menú universal de mods, o solo el menú.\n" +
                    "\n" +
                    "**Menú universal de mods** = icono de Paradox abajo a la derecha.\n" +
                    "El botón de la esquina cambia de posición al instante."
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "Arriba a la izquierda + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "Arriba a la derecha + Universal (por defecto)" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Solo Universal Mod Menu" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)), "▪ Formato de unidades" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)),
                    "**Como el juego (predeterminado):** Sigue la configuración de unidades del juego.\n" +
                    "**Métrico:** Metros.\n" +
                    "**Unidades de EE. UU.:** Yardas para longitud y distancia; pies para altura y radio.\n" +
                    "\n" +
                    "En el panel de ciudad, <U = 8 m> por celda de zonificación, solo para longitud y distancia."
                },
                { m_Settings.GetMeasurementSystemLocaleID("Game"), "Como el juego (predeterminado)" },
                { m_Settings.GetMeasurementSystemLocaleID("Metric"), "Métrico" },
                { m_Settings.GetMeasurementSystemLocaleID("Imperial"), "Unidades de EE. UU." },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)), "▪ Pendientes y curvas realistas" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)),
                    "Los colores de aviso pasan a amarillo o rojo para **pendiente y radio mínimo Rmin**.\n" +
                    "- No cambia los límites de construcción.\n" +
                    "- Útil con Anarchy si los avisos del juego están desactivados.\n" +
                    "- Las pendientes especiales de abajo funcionan con cualquier país, no en Vanilla.\n" +
                    "\n" +
                    "**Vanilla:** El rojo sigue el aviso de pendiente excesiva del juego.\n" +
                    "**EE. UU.:** Vías locales/colectoras, curvas de autopista según velocidad; ferrocarril convencional <2%>.\n" +
                    "**China:** Vías urbanas, autopistas modernas; ferrocarril mixto <0,6%>.\n" +
                    "**Alemania:** Vías urbanas/rurales, Autobahn; ferrocarril principal <1,25%, Rmin 300 m>.\n" +
                    "**India:** Vías distritales, carreteras y autovías; vía ancha <aprox. 0,67%>.\n" +
                    "**Japón:** Vías urbanas estrechas, autopistas; tren convencional <2,5%>.\n" +
                    "\n" +
                    "**Radio de curva Rmin** = radio mínimo para la velocidad nominal predeterminada.\n" +
                    "Son referencias aproximadas, no límites de construcción."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MountainRoads)), "Carreteras de montaña (EE. UU.)" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MountainRoads)),
                    "**Referencias de carreteras de montaña (EE. UU.)**\n" +
                    "- <Vías locales/colectoras: 9–17%> (hasta 60 mph).\n" +
                    "- <Autopistas: 5–6%> (intervalos de 50–60 mph).\n\n" +
                    "▪ Funciona con cualquier perfil de país; no en Vanilla.\n" +
                    "\n" +
                    "▪ Solo colores de aviso; los límites del juego no cambian."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)), "Tranvías de San Francisco" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)),
                    "**Ejemplo de pendiente J-Church:** <9%>.\n" +
                    "Se aplica a vías de tranvía y calles con tranvía.\n" +
                    "Elige solo una opción de San Francisco.\n" +
                    "▪ Funciona con cualquier perfil de país; no en Vanilla.\n" +
                    "\n" +
                    "▪ Solo colores de aviso; los límites del juego no cambian."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SanFranciscoCableCars)), "Tranvías de cable de San Francisco" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SanFranciscoCableCars)),
                    "**Ejemplo de pendiente Powell-Hyde:** <21%>.\n" +
                    "Usa vías de tranvía y calles con tranvía para simular los tranvías de cable.\n" +
                    "Elige solo una opción de San Francisco.\n" +
                    "▪ Funciona con cualquier perfil de país; no en Vanilla.\n" +
                    "\n" +
                    "▪ Solo colores de aviso; los límites del juego no cambian."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SBahnSubways)), "Metro estilo S-Bahn" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SBahnSubways)),
                    "**Rutas urbanas empinadas de pasajeros:** referencia de pendiente del <4%>.\n" +
                    "Se aplica al metro, no a mercancías ni a líneas principales.\n" +
                    "▪ Funciona con cualquier perfil de país; no en Vanilla.\n" +
                    "\n" +
                    "▪ Solo colores de aviso; los límites del juego no cambian."
                },
                { m_Settings.GetEngineeringProfileLocaleID("Adaptive"), "Vanilla" },
                { m_Settings.GetEngineeringProfileLocaleID("USA"), "EE. UU." },
                { m_Settings.GetEngineeringProfileLocaleID("Germany"), "Alemania" },
                { m_Settings.GetEngineeringProfileLocaleID("China"), "China" },
                { m_Settings.GetEngineeringProfileLocaleID("Japan"), "Japón" },
                { m_Settings.GetEngineeringProfileLocaleID("India"), "India" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)), "▪ Estilo del panel" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)),
                    "Elige **Negro minimalista** o **Azul grisáceo del juego**.\n" +
                    "La opacidad solo afecta al fondo."
                },
                { m_Settings.GetPanelStyleLocaleID("Black"), "Negro minimalista" },
                { m_Settings.GetPanelStyleLocaleID("BlueGray"), "Azul grisáceo del juego (predeterminado)" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)), "▪ Opacidad del panel" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)),
                    "Ajusta solo el **fondo del panel**.\n" +
                    "El texto y los iconos siguen opacos."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)), "Registrar límites de pendiente" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)),
                    "Escribe los límites de pendiente de vías, caminos y raíles cargados en <CivilEngineer.log>.\n" +
                    "\n" +
                    "El informe explica el límite actual del juego y el del recurso cargado."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenLog)), "Abrir registro" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenLog)),
                    "Abre <CivilEngineer.log>, o la carpeta Logs si falta el archivo."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)), "▪ Mostrar coste en CIV Datos" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)),
                    "Muestra el coste de construcción del juego en la última fila de **Estadísticas CIV**.\n" +
                    "\n" +
                    "<Desactivado por defecto>. Sin etiqueta flotante adicional."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)), "▪ Mostrar panel automáticamente" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)),
                    "**Activado (recomendado):** Abre al dibujar carreteras, caminos o vías.\n" +
                    "**Desactivado:** Abre con el botón del transportador o el atajo del panel.\n" +
                    "\n" +
                    "- Las etiquetas inteligentes funcionan incluso con el panel cerrado.\n" +
                    "- Arrastra para moverlo; la posición se guarda automáticamente.\n" +
                    "- X lo cierra temporalmente. Con la apertura automática, vuelve a abrirse al entrar en una herramienta de dibujo."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)), "Etiquetas inteligentes" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)),
                    "Activa o desactiva **Etiquetas inteligentes** al dibujar carreteras, caminos o vías.\n" +
                    "- Mejor colocación, menos solapamientos.\n" +
                    "- Oculta costes y ayudas del ratón; conserva medidas y avisos.\n" +
                    "\n" +
                    "<Sin asignar por defecto>. Elige tu propio atajo."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "Etiquetas inteligentes" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)), "Ojo, mostrar/ocultar etiquetas" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)),
                    "Muestra u oculta al instante las etiquetas de medida al dibujar redes.\n" +
                    "\n" +
                    "<Sin asignar por defecto>. Elige tu propio atajo."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "Ojo, mostrar/ocultar etiquetas" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)), "Retorno suave" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)),
                    "Activa o desactiva **Retorno suave** de las etiquetas de dibujo.\n" +
                    "Requiere etiquetas inteligentes.\n" +
                    "\n" +
                    "<Sin asignar por defecto>. Borra cualquier atajo que no necesites."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleSmoothGlideActionName), "Retorno suave" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)), "Abrir/cerrar panel de ingeniería" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "Abrir/cerrar panel de ingeniería" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)),
                    "Abre o cierra el panel de ingeniería.\n" +
                    "Útil en el editor.\n" +
                    "\n" +
                    "Predeterminado: <Mayús + L>. Borra el atajo si no lo necesitas."
                },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.About), "Acerca de" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutLinks), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.NameText)), "Mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.NameText)), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.VersionText)), "Versión" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.VersionText)), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenParadox)), "Mods de Paradox de River-Mochi" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenParadox)),
                    "Abre la página de **Paradox Mods de River-Mochi**."
                },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kDebug), "Debug" },
            };
        }

        public void Unload() { }
    }
}
