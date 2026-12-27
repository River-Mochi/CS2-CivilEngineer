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
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kDependency), "Mod necessário" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MissingHCNotice)), "<Instala Hover Colors> para usar CIV.\nUsa o botão abaixo e reinicia o jogo." },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MissingHCNotice)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.IncompatibleHCNotice)), "<Atualiza Hover Colors> para usar CIV.\nUsa o botão abaixo e reinicia o jogo." },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.IncompatibleHCNotice)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenHoverColors)), "Obter Hover Colors" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenHoverColors)), "Abre o mod necessário no Paradox Mods." },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.KeyBindings), "Atalhos" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kRealistic), "Orientação realista" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kSpecialCases), "Inclinações especiais" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kPanel), "Painel" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kKeyBindings), "Atalhos" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.LauncherLocation)), "▪ Localização do botão do painel" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.LauncherLocation)),
                    "Escolha um canto superior + menu universal de mods ou apenas o menu.\n" +
                    "\n" +
                    "**Menu universal de mods** = ícone da Paradox no canto inferior direito.\n" +
                    "O botão do canto muda de posição imediatamente."
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "Superior esquerdo + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "Superior direito + Universal (predefinição)" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Apenas Universal Mod Menu" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)), "▪ Formato das unidades" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)),
                    "**Igual ao jogo (predefinição):** Segue a configuração de unidades do jogo.\n" +
                    "**Métrico:** Metros.\n" +
                    "**Unidades dos EUA:** Jardas para comprimento e distância; pés para altura e raio.\n" +
                    "\n" +
                    "No painel da cidade, <U = 8 m> por célula de zonamento, apenas para comprimento e distância."
                },
                { m_Settings.GetMeasurementSystemLocaleID("Game"), "Igual ao jogo (predefinição)" },
                { m_Settings.GetMeasurementSystemLocaleID("Metric"), "Métrico" },
                { m_Settings.GetMeasurementSystemLocaleID("Imperial"), "Unidades dos EUA" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)), "▪ Inclinações e curvas realistas" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)),
                    "As cores de aviso passam a amarelo ou vermelho para **inclinação e raio mínimo Rmin**.\n" +
                    "- Não altera os limites de construção.\n" +
                    "- Útil com Anarchy quando os avisos do jogo estão desativados.\n" +
                    "- As inclinações especiais abaixo funcionam com qualquer país, exceto Vanilla.\n" +
                    "\n" +
                    "**Vanilla:** O vermelho segue o aviso de inclinação excessiva do jogo.\n" +
                    "**EUA:** Vias locais/distribuidoras, curvas de autoestrada conforme a velocidade; ferrovia convencional <2%>.\n" +
                    "**China:** Vias urbanas, autoestradas modernas; ferrovia mista <0,6%>.\n" +
                    "**Alemanha:** Vias urbanas/rurais, Autobahn; ferrovia principal <1,25%, Rmin 300 m>.\n" +
                    "**Índia:** Vias distritais, estradas nacionais e vias rápidas; bitola larga <cerca de 0,67%>.\n" +
                    "**Japão:** Vias urbanas estreitas, autoestradas; ferrovia convencional <2,5%>.\n" +
                    "\n" +
                    "**Raio de curva Rmin** = raio mínimo para a velocidade nominal predefinida.\n" +
                    "São referências aproximadas, não limites de construção."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MountainRoads)), "Estradas de montanha (EUA)" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MountainRoads)),
                    "**Referências de estradas de montanha (EUA)**\n" +
                    "- <Vias locais/distribuidoras: 9–17%> (até 60 mph).\n" +
                    "- <Autoestradas: 5–6%> (intervalos de 50–60 mph).\n\n" +
                    "▪ Funciona com qualquer perfil de país; inativo no Vanilla.\n" +
                    "\n" +
                    "▪ Apenas cores de aviso; os limites do jogo não mudam."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)), "Elétricos de São Francisco" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)),
                    "**Exemplo de inclinação J-Church:** <9%>.\n" +
                    "Aplica-se a carris de elétrico e ruas com elétrico.\n" +
                    "Escolhe apenas uma opção de São Francisco.\n" +
                    "▪ Funciona com qualquer perfil de país; inativo no Vanilla.\n" +
                    "\n" +
                    "▪ Apenas cores de aviso; os limites do jogo não mudam."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SanFranciscoCableCars)), "Elétricos de cabo de São Francisco" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SanFranciscoCableCars)),
                    "**Exemplo de inclinação Powell-Hyde:** <21%>.\n" +
                    "Usa carris de elétrico e ruas com elétrico para simular elétricos de cabo.\n" +
                    "Escolhe apenas uma opção de São Francisco.\n" +
                    "▪ Funciona com qualquer perfil de país; inativo no Vanilla.\n" +
                    "\n" +
                    "▪ Apenas cores de aviso; os limites do jogo não mudam."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SBahnSubways)), "Metro estilo S-Bahn" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SBahnSubways)),
                    "**Linhas urbanas íngremes de passageiros:** referência de inclinação de <4%>.\n" +
                    "Aplica-se ao metro, não a linhas de mercadorias ou principais.\n" +
                    "▪ Funciona com qualquer perfil de país; inativo no Vanilla.\n" +
                    "\n" +
                    "▪ Apenas cores de aviso; os limites do jogo não mudam."
                },
                { m_Settings.GetEngineeringProfileLocaleID("Adaptive"), "Vanilla" },
                { m_Settings.GetEngineeringProfileLocaleID("USA"), "EUA" },
                { m_Settings.GetEngineeringProfileLocaleID("Germany"), "Alemanha" },
                { m_Settings.GetEngineeringProfileLocaleID("China"), "China" },
                { m_Settings.GetEngineeringProfileLocaleID("Japan"), "Japão" },
                { m_Settings.GetEngineeringProfileLocaleID("India"), "Índia" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)), "▪ Estilo do painel" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)),
                    "Escolha **Preto minimalista** ou **Azul-acinzentado do jogo**.\n" +
                    "A opacidade altera apenas o fundo."
                },
                { m_Settings.GetPanelStyleLocaleID("Black"), "Preto minimalista" },
                { m_Settings.GetPanelStyleLocaleID("BlueGray"), "Azul-acinzentado do jogo (predefinição)" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)), "▪ Opacidade do painel" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)),
                    "Ajusta apenas o **fundo do painel**.\n" +
                    "Texto e ícones continuam opacos."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)), "Registar limites de inclinação" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)),
                    "Regista os limites de inclinação de vias, caminhos e carris carregados em <CivilEngineer.log>.\n" +
                    "\n" +
                    "O relatório explica o limite atual do jogo e o do ativo carregado."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenLog)), "Abrir log" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenLog)),
                    "Abre <CivilEngineer.log> ou a pasta Logs se o ficheiro não existir."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)), "▪ Mostrar custo em CIV Dados" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)),
                    "Mostra o custo de construção do jogo na última linha das **estatísticas CIV**.\n" +
                    "\n" +
                    "<Desativado por predefinição>. Sem etiqueta flutuante adicional."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)), "▪ Mostrar painel automaticamente" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)),
                    "**Ativado (recomendado):** Abre ao traçar vias, caminhos ou carris.\n" +
                    "**Desativado:** Abre com o botão do transferidor ou o atalho do painel.\n" +
                    "\n" +
                    "- As etiquetas inteligentes funcionam mesmo com o painel fechado.\n" +
                    "- Arraste para mover; a posição é guardada automaticamente.\n" +
                    "- X fecha temporariamente. Com a abertura automática ativa, o painel volta na próxima ferramenta de traçado."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)), "Etiquetas inteligentes" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)),
                    "Ativa ou desativa **Etiquetas inteligentes** ao traçar vias, caminhos ou carris.\n" +
                    "- Melhor posicionamento, menos sobreposição.\n" +
                    "- Oculta custos e sugestões do rato; mantém medidas e avisos.\n" +
                    "\n" +
                    "<Sem atalho por predefinição>. Escolha o seu atalho."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "Etiquetas inteligentes" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)), "Olho, mostrar/ocultar etiquetas" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)),
                    "Mostra ou oculta imediatamente as etiquetas de medição ao traçar redes.\n" +
                    "\n" +
                    "<Sem atalho por predefinição>. Escolha o seu atalho."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "Olho, mostrar/ocultar etiquetas" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)), "Retorno suave" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)),
                    "Ativa ou desativa o **Retorno suave** das etiquetas de traçado.\n" +
                    "Requer etiquetas inteligentes.\n" +
                    "\n" +
                    "<Sem atalho por predefinição>. Remova os atalhos desnecessários."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleSmoothGlideActionName), "Retorno suave" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)), "Abrir/fechar painel de engenharia" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "Abrir/fechar painel de engenharia" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)),
                    "Abre ou fecha o painel de engenharia.\n" +
                    "Útil no editor.\n" +
                    "\n" +
                    "Predefinição: <Shift + L>. Remova o atalho se não precisar."
                },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.About), "Sobre" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutLinks), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.NameText)), "Mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.NameText)), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.VersionText)), "Versão" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.VersionText)), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenParadox)), "Mods Paradox de River-Mochi" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenParadox)),
                    "Abre a página **Paradox Mods de River-Mochi**."
                },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kDebug), "Debug" },
            };
        }

        public void Unload() { }
    }
}
