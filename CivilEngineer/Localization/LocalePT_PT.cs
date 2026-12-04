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

namespace EngineerToolkit
{
    using System.Collections.Generic;
    using Colossal;

    public class LocalePT_PT : IDictionarySource
    {
        private readonly EngineerToolkitSettings m_Settings;

        public LocalePT_PT(EngineerToolkitSettings settings)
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
                { m_Settings.GetOptionTabLocaleID(EngineerToolkitSettings.Actions), "Ações" },
                { m_Settings.GetOptionTabLocaleID(EngineerToolkitSettings.KeyBindings), "Atalhos" },
                { m_Settings.GetOptionGroupLocaleID(EngineerToolkitSettings.kPanel), "Painel" },
                { m_Settings.GetOptionGroupLocaleID(EngineerToolkitSettings.kKeyBindings), "Atalhos" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.LauncherLocation)), "▪ Localização do botão do painel" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.LauncherLocation)),
                    "Escolhe um canto superior + Universal Mod Menu, ou apenas o menu.\n\n**Universal Mod Menu** = ícone Paradox no canto inferior direito.\nO botão do canto muda de posição imediatamente."
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "Superior esquerdo + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "Superior direito + Universal (predefinição)" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Apenas Universal Mod Menu" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.MeasurementSystem)), "▪ Formato das unidades" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.MeasurementSystem)), "**Igual ao jogo (predefinição)** = segue o jogo.\n\n**Métrico** = metros.\n**Unidades dos EUA** = jardas para comprimentos e distâncias; pés para alturas e raios.\n\nU no painel = 8 m por célula de zonamento, só para comprimentos e distâncias." },
                { m_Settings.GetMeasurementSystemLocaleID("Game"), "Igual ao jogo (predefinição)" },
                { m_Settings.GetMeasurementSystemLocaleID("Metric"), "Métrico" },
                { m_Settings.GetMeasurementSystemLocaleID("Imperial"), "Unidades dos EUA" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.RoadEngineerPanelStyle)), "▪ Estilo do painel" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.RoadEngineerPanelStyle)), "Painel preto ou azul-acinzentado como no jogo. A opacidade afeta apenas o fundo." },
                { m_Settings.GetPanelStyleLocaleID("Black"), "Preto minimalista (predefinição)" },
                { m_Settings.GetPanelStyleLocaleID("BlueGray"), "Azul-acinzentado do jogo" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.RoadEngineerPanelOpacity)), "▪ Opacidade do painel" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.RoadEngineerPanelOpacity)), "Altera só o fundo; texto e ícones continuam opacos." },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.DumpNetworkSlopeLimits)), "Registar limites de inclinação" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.DumpNetworkSlopeLimits)), "Relatório de desenvolvimento: verifica uma vez as vias, caminhos e carris carregados. Guarda os limites em EngineerToolkit.log." },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.RoadEngineerEnabled)), "▪ Mostrar painel automaticamente" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.RoadEngineerEnabled)), "**Ligado (recomendado)** = Abrir ao traçar estradas, caminhos ou carris.\n\n**Desligado** = Abrir com um botão transferidor ou o atalho do painel.\n\nAs etiquetas inteligentes funcionam com o painel fechado.\nArrasta o painel; a posição é guardada automaticamente.\nX fecha temporariamente. Com a abertura automática ativa, reabre na próxima utilização da ferramenta." },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.ToggleRoadAngleTooltipsBinding)), "Etiquetas inteligentes" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.ToggleRoadAngleTooltipsBinding)), "Ativa ou desativa etiquetas inteligentes ao traçar estradas, caminhos ou carris.\n\nMelhor posição, menos sobreposição. Oculta custos e dicas do rato, mantém medidas e avisos.\n\nPredefinição = L. Remova o atalho se não precisar." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "Etiquetas inteligentes" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.ToggleRoadLabelsBinding)), "Mostrar/ocultar etiquetas de traçado (olho)" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.ToggleRoadLabelsBinding)), "Mostra ou oculta medidas ao traçar estradas, caminhos ou carris.\n\nSem atalho predefinido." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "Mostrar/ocultar etiquetas de traçado (olho)" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.ToggleSmoothGlideBinding)), "Retorno suave" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.ToggleSmoothGlideBinding)), "Ativa ou desativa o retorno suave das etiquetas. Requer etiquetas inteligentes.\n\nSem atalho predefinido." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleSmoothGlideActionName), "Retorno suave" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.TogglePanelBinding)), "Abrir/fechar painel de engenharia" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "Abrir/fechar painel de engenharia" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.TogglePanelBinding)), "Abre ou fecha o painel de engenharia.\n\nPredefinição = Shift + L. Também no editor. Remova o atalho se não precisar." },
                { m_Settings.GetOptionTabLocaleID(EngineerToolkitSettings.About), "Sobre" },
                { m_Settings.GetOptionGroupLocaleID(EngineerToolkitSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(EngineerToolkitSettings.kAboutLinks), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.NameText)), "Mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.NameText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.VersionText)), "Versão" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.VersionText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.OpenParadox)), "Mods Paradox de River-Mochi" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.OpenParadox)), "**Abrir a página do autor no Paradox Mods.**" },
                { m_Settings.GetOptionGroupLocaleID(EngineerToolkitSettings.kDebug), "Debug" },
            };
        }

        public void Unload() { }
    }
}
