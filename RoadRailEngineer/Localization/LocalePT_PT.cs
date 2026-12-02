// <copyright file="LocalePT_PT.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// File: Localization/LocalePT_PT.cs
// Purpose: European Portuguese (pt-PT) strings for the Options Menu.
// Strings for the in-city cohtml panel live separately in L10n/lang/pt-PT.json.

namespace RoadRailEngineer
{
    using System.Collections.Generic;
    using Colossal;

    public class LocalePT_PT : IDictionarySource
    {
        private readonly RoadRailEngineerSettings m_Settings;

        public LocalePT_PT(RoadRailEngineerSettings settings)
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
                { m_Settings.GetOptionTabLocaleID(RoadRailEngineerSettings.Actions), "Ações" },
                { m_Settings.GetOptionTabLocaleID(RoadRailEngineerSettings.KeyBindings), "Atalhos" },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kPanel), "Painel" },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kKeyBindings), "Atalhos" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.LauncherLocation)), "▪ Localização do botão do painel" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.LauncherLocation)),
                    "Escolhe um canto superior + Universal Mod Menu, ou apenas o menu.\n\n**Universal Mod Menu** = ícone Paradox no canto inferior direito.\nO botão do canto muda de posição imediatamente."
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "Superior esquerdo + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "Superior direito + Universal (predefinição)" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Apenas Universal Mod Menu" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.MeasurementSystem)), "▪ Formato das unidades" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.MeasurementSystem)), "**Igual ao jogo (predefinição)** = segue o jogo.\n\n**Métrico** = metros.\n**Unidades dos EUA** = jardas para comprimentos e distâncias; pés para alturas e raios.\n\nU no painel = 8 m por célula de zonamento, só para comprimentos e distâncias." },
                { m_Settings.GetMeasurementSystemLocaleID("Game"), "Igual ao jogo (predefinição)" },
                { m_Settings.GetMeasurementSystemLocaleID("Metric"), "Métrico" },
                { m_Settings.GetMeasurementSystemLocaleID("Imperial"), "Unidades dos EUA" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerPanelStyle)), "▪ Estilo do painel" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerPanelStyle)), "Painel preto ou azul-acinzentado como no jogo. A opacidade afeta apenas o fundo." },
                { m_Settings.GetPanelStyleLocaleID("Black"), "Preto minimalista (predefinição)" },
                { m_Settings.GetPanelStyleLocaleID("BlueGray"), "Azul-acinzentado do jogo" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerPanelOpacity)), "▪ Opacidade do painel" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerPanelOpacity)), "Altera só o fundo; texto e ícones continuam opacos." },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.DumpNetworkSlopeLimits)), "Registar limites de inclinação" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.DumpNetworkSlopeLimits)), "Relatório de desenvolvimento: verifica uma vez as vias, caminhos e carris carregados. Guarda os limites em RoadRailEngineer.log." },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerEnabled)), "▪ Mostrar painel automaticamente" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerEnabled)), "**Ligado (recomendado)** = Abrir ao traçar estradas, caminhos ou carris.\n\n**Desligado** = Abrir com um botão transferidor ou o atalho do painel.\n\nAs etiquetas inteligentes funcionam com o painel fechado.\nArrasta o painel; a posição é guardada automaticamente.\nX fecha temporariamente. Com a abertura automática ativa, reabre na próxima utilização da ferramenta." },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadAngleTooltipsBinding)), "Etiquetas inteligentes" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadAngleTooltipsBinding)), "Ativa ou desativa etiquetas inteligentes ao traçar estradas, caminhos ou carris.\n\nMelhor posição, menos sobreposição. Oculta custos e dicas do rato, mantém medidas e avisos.\n\nPredefinição = L. Remova o atalho se não precisar." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "Etiquetas inteligentes" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadLabelsBinding)), "Mostrar/ocultar etiquetas de traçado (olho)" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadLabelsBinding)), "Mostra ou oculta medidas ao traçar estradas, caminhos ou carris.\n\nSem atalho predefinido." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "Mostrar/ocultar etiquetas de traçado (olho)" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.TogglePanelBinding)), "Abrir/fechar painel de engenharia" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "Abrir/fechar painel de engenharia" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.TogglePanelBinding)), "Abre ou fecha o painel de engenharia.\n\nPredefinição = Shift + L. Também no editor. Remova o atalho se não precisar." },
                { m_Settings.GetOptionTabLocaleID(RoadRailEngineerSettings.About), "Sobre" },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kAboutLinks), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.NameText)), "Mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.NameText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.VersionText)), "Versão" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.VersionText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.OpenParadox)), "Mods Paradox de River-Mochi" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.OpenParadox)), "**Abrir a página do autor no Paradox Mods.**" },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kDebug), "Debug" },
            };
        }

        public void Unload() { }
    }
}
