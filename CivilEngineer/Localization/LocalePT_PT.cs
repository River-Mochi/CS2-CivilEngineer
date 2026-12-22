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

namespace CivilEngineer
{
    using System.Collections.Generic;
    using Colossal;

    public class LocalePT_PT : IDictionarySource
    {
        private readonly CivilEngineerSettings m_Settings;

        public LocalePT_PT(CivilEngineerSettings settings)
        {
            m_Settings = settings;
        }

        public IEnumerable<KeyValuePair<string, string>> ReadEntries(
            IList<IDictionaryEntryError> errors,
            Dictionary<string, int> indexCounts)
        {
            return new Dictionary<string, string>
            {
                { m_Settings.GetSettingsLocaleID(), "Civil Engineer (CIV) – Engenharia civil" },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.Actions), "Ações" },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.KeyBindings), "Atalhos" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kRealistic), "Orientação realista" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kPanel), "Painel" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kKeyBindings), "Atalhos" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.LauncherLocation)), "▪ Localização do botão do painel" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.LauncherLocation)),
                    "Escolhe um canto superior + Universal Mod Menu, ou apenas o menu.\n\n**Universal Mod Menu** = ícone Paradox no canto inferior direito.\nO botão do canto muda de posição imediatamente."
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "Superior esquerdo + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "Superior direito + Universal (predefinição)" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Apenas Universal Mod Menu" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)), "▪ Formato das unidades" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)), "**Igual ao jogo (predefinição)** = segue o jogo.\n\n**Métrico** = metros.\n**Unidades dos EUA** = jardas para comprimentos e distâncias; pés para alturas e raios.\n\nU no painel = 8 m por célula de zonamento, só para comprimentos e distâncias." },
                { m_Settings.GetMeasurementSystemLocaleID("Game"), "Igual ao jogo (predefinição)" },
                { m_Settings.GetMeasurementSystemLocaleID("Metric"), "Métrico" },
                { m_Settings.GetMeasurementSystemLocaleID("Imperial"), "Unidades dos EUA" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)), "▪ Inclinações e curvas realistas" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)), "Vanilla: apenas referências do jogo.\nChina: vias urbanas, autoestradas; ferrovia mista, 0,6%.\nAlemanha: vias urbanas/rurais, Autobahn; ferrovia principal, 1,25% e 300 m.\nÍndia: estradas distritais, nacionais e vias rápidas; bitola larga, cerca de 0,67%.\nJapão: vias urbanas estreitas, autoestradas; ferrovia convencional, 2,5%.\nEUA: vias locais/distribuidoras, autoestradas; ferrovia convencional, 2%.\nUsa velocidades nominais predefinidas. São exemplos, não limites de construção." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MountainRoads)), "Estradas de montanha (EUA)" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MountainRoads)), "Inclinações de 9–17% nas vias locais/distribuidoras (até 60 mph), 5–6% nas autoestradas (50–60 mph). Só cores; limites do jogo inalterados." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)), "Elétricos de São Francisco" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)), "Inclinação de 9% da linha J-Church para carris de elétrico e ruas com elétrico. Só cores; limites do jogo inalterados." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SanFranciscoCableCars)), "Elétricos de cabo de São Francisco" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SanFranciscoCableCars)), "Inclinação de 21% da linha Powell-Hyde. Usa carris de elétrico e ruas com elétrico como substitutos; prevalece sobre os 9%. Só cores; limites do jogo inalterados." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SBahnSubways)), "Metro estilo S-Bahn" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SBahnSubways)), "Exemplo de 4% para linhas urbanas íngremes de passageiros, não de mercadorias ou linhas principais. Só cores; limites do jogo inalterados." },
                { m_Settings.GetEngineeringProfileLocaleID("Adaptive"), "Vanilla" },
                { m_Settings.GetEngineeringProfileLocaleID("USA"), "EUA" },
                { m_Settings.GetEngineeringProfileLocaleID("Germany"), "Alemanha" },
                { m_Settings.GetEngineeringProfileLocaleID("China"), "China" },
                { m_Settings.GetEngineeringProfileLocaleID("Japan"), "Japão" },
                { m_Settings.GetEngineeringProfileLocaleID("India"), "Índia" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)), "▪ Estilo do painel" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)), "Painel preto ou azul-acinzentado como no jogo. A opacidade afeta apenas o fundo." },
                { m_Settings.GetPanelStyleLocaleID("Black"), "Preto minimalista (predefinição)" },
                { m_Settings.GetPanelStyleLocaleID("BlueGray"), "Azul-acinzentado do jogo" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)), "▪ Opacidade do painel" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)), "Altera só o fundo; texto e ícones continuam opacos." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)), "Registar limites de inclinação" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)),
                    "Guarda os limites de inclinação de estradas, caminhos e carris carregados em CivilEngineer.log.\n\n" +
                    "O relatório explica o limite atual do jogo e o do asset carregado."
                },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenLog)), "Abrir log" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenLog)), "Abre CivilEngineer.log ou a pasta Logs se o ficheiro não existir." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)), "▪ Mostrar custo em CIV Dados" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)),
                    "Mostra o custo de construção do jogo na última linha de CIV Dados.\n\n" +
                    "Desligado por predefinição. Sem etiqueta flutuante extra."
                },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)), "▪ Mostrar painel automaticamente" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)), "**Ligado (recomendado)** = Abrir ao traçar estradas, caminhos ou carris.\n\n**Desligado** = Abrir com um botão transferidor ou o atalho do painel.\n\nAs etiquetas inteligentes funcionam com o painel fechado.\nArrasta o painel; a posição é guardada automaticamente.\nX fecha temporariamente. Com a abertura automática ativa, reabre na próxima utilização da ferramenta." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)), "Etiquetas inteligentes" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)), "Ativa ou desativa etiquetas inteligentes ao traçar estradas, caminhos ou carris.\n\nMelhor posição, menos sobreposição. Oculta custos e dicas do rato, mantém medidas e avisos.\n\nPredefinição = L. Remova o atalho se não precisar." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "Etiquetas inteligentes" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)), "Olho, mostrar/ocultar etiquetas" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)), "Sem atalho predefinido. Escolhe a tecla que preferires.\nMostra ou oculta de imediato as etiquetas de medidas ao traçar redes (ex.: estradas e carris)." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "Olho, mostrar/ocultar etiquetas" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)), "Retorno suave" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)), "Ativa ou desativa o retorno suave das etiquetas. Requer etiquetas inteligentes.\n\nSem atalho predefinido.\nPodes remover atalhos desnecessários." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleSmoothGlideActionName), "Retorno suave" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)), "Abrir/fechar painel de engenharia" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "Abrir/fechar painel de engenharia" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)), "Abre ou fecha o painel de engenharia.\n\nPredefinição = Shift + L. Também no editor. Remova o atalho se não precisar." },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.About), "Sobre" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutLinks), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.NameText)), "Mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.NameText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.VersionText)), "Versão" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.VersionText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenParadox)), "Mods Paradox de River-Mochi" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenParadox)), "**Abrir a página do autor no Paradox Mods.**" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kDebug), "Debug" },
            };
        }

        public void Unload() { }
    }
}
