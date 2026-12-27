// <copyright file="LocaleZH_HANS.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// File: Localization/LocaleZH_HANS.cs
// Purpose: Simplified Chinese (zh-HANS) strings for the Options Menu.
// Strings for the in-city cohtml panel live separately in L10n/lang/zh-HANS.json.

namespace CivilEngineer
{
    using System.Collections.Generic;
    using Colossal;

    public class LocaleZH_HANS : IDictionarySource
    {
        private readonly CivilEngineerSettings m_Settings;

        public LocaleZH_HANS(CivilEngineerSettings settings)
        {
            m_Settings = settings;
        }

        public IEnumerable<KeyValuePair<string, string>> ReadEntries(
            IList<IDictionaryEntryError> errors,
            Dictionary<string, int> indexCounts)
        {
            return new Dictionary<string, string>
            {
                { m_Settings.GetSettingsLocaleID(), "Civil Engineer (CIV) – 土木工程工具" },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.Actions), "操作" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kDependency), "必需模组" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MissingHCNotice)), "<安装 Hover Colors> 后才能使用 CIV。\n点击下方按钮，然后重启游戏。" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MissingHCNotice)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.IncompatibleHCNotice)), "<更新 Hover Colors> 后才能使用 CIV。\n点击下方按钮，然后重启游戏。" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.IncompatibleHCNotice)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenHoverColors)), "获取 Hover Colors" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenHoverColors)), "在 Paradox Mods 打开必需模组。" },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.KeyBindings), "快捷键" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kRealistic), "现实工程指引" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kSpecialCases), "特殊坡度参考" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kPanel), "面板" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kKeyBindings), "快捷键" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.LauncherLocation)), "▪ 面板按钮位置" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.LauncherLocation)),
                    "选择顶部角落按钮＋通用模组菜单，或仅使用菜单。\n" +
                    "\n" +
                    "**通用模组菜单** = 右下角的 Paradox 图标。\n" +
                    "角落按钮立即移动。"
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "左上角 + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "右上角 + Universal（默认）" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "仅 Universal Mod Menu" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)), "▪ 单位格式" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)),
                    "**跟随游戏（默认）：** 使用游戏的单位设置。\n" +
                    "**公制：** 米。\n" +
                    "**美制：** 长度和距离用码，高度和半径用英尺。\n" +
                    "\n" +
                    "城市面板中每个分区格 <U = 8 m>，仅用于长度和距离。"
                },
                { m_Settings.GetMeasurementSystemLocaleID("Game"), "跟随游戏（默认）" },
                { m_Settings.GetMeasurementSystemLocaleID("Metric"), "公制" },
                { m_Settings.GetMeasurementSystemLocaleID("Imperial"), "美制" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)), "▪ 现实坡度与曲线" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)),
                    "**坡度和最小曲线半径 Rmin** 的提示颜色会变为黄色或红色。\n" +
                    "- 不改变建造限制。\n" +
                    "- 使用 Anarchy 关闭原版警告时也有帮助。\n" +
                    "- 下方的特殊坡度参考可搭配任意国家配置，原版模式除外。\n" +
                    "\n" +
                    "**原版：** 红色对应游戏的坡度过大警告。\n" +
                    "**美国：** 地方/集散道路、按速度设计的高速公路曲线；普通铁路 <2%>。\n" +
                    "**中国：** 城市道路、现代高速公路；客货混运铁路 <0.6%>。\n" +
                    "**德国：** 城市/乡村道路、Autobahn；干线铁路 <1.25%，Rmin 300 m>。\n" +
                    "**印度：** 地区道路、干线公路、快速路；宽轨铁路 <约 0.67%>。\n" +
                    "**日本：** 狭窄城市道路、高速公路；普通铁路 <2.5%>。\n" +
                    "\n" +
                    "**曲线半径 Rmin** = 默认标称速度对应的最小曲线半径。\n" +
                    "以上为近似参考值，并非建造限制。"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MountainRoads)), "山地道路（美国）" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MountainRoads)),
                    "**山地道路参考（美国）**\n" +
                    "- <地方/集散道路：9–17%>（最高 60 mph）。\n" +
                    "- <高速公路：5–6%>（50–60 mph 档）。\n\n" +
                    "▪ 可搭配任意国家配置；原版模式下不生效。\n" +
                    "\n" +
                    "▪ 仅改变提示颜色，不改变游戏限制。"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)), "旧金山有轨电车" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)),
                    "**J-Church 线路坡度示例：** <9%>。\n" +
                    "适用于有轨电车专用轨道及含电车轨道的道路。\n" +
                    "旧金山选项只能启用一个。\n" +
                    "▪ 可搭配任意国家配置；原版模式下不生效。\n" +
                    "\n" +
                    "▪ 仅改变提示颜色，不改变游戏限制。"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SanFranciscoCableCars)), "旧金山缆车" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SanFranciscoCableCars)),
                    "**Powell-Hyde 线路坡度示例：** <21%>。\n" +
                    "使用电车轨道及含轨道路模拟地面缆车。\n" +
                    "旧金山选项只能启用一个。\n" +
                    "▪ 可搭配任意国家配置；原版模式下不生效。\n" +
                    "\n" +
                    "▪ 仅改变提示颜色，不改变游戏限制。"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SBahnSubways)), "S-Bahn式地铁" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SBahnSubways)),
                    "**陡峭城市客运线路：** 坡度参考 <4%>。\n" +
                    "适用于地铁，不适用于货运或干线铁路。\n" +
                    "▪ 可搭配任意国家配置；原版模式下不生效。\n" +
                    "\n" +
                    "▪ 仅改变提示颜色，不改变游戏限制。"
                },
                { m_Settings.GetEngineeringProfileLocaleID("Adaptive"), "原版" },
                { m_Settings.GetEngineeringProfileLocaleID("USA"), "美国" },
                { m_Settings.GetEngineeringProfileLocaleID("Germany"), "德国" },
                { m_Settings.GetEngineeringProfileLocaleID("China"), "中国" },
                { m_Settings.GetEngineeringProfileLocaleID("Japan"), "日本" },
                { m_Settings.GetEngineeringProfileLocaleID("India"), "印度" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)), "▪ 面板样式" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)),
                    "选择**极简黑色**或**原版蓝灰色**。\n" +
                    "不透明度仅影响背景。"
                },
                { m_Settings.GetPanelStyleLocaleID("Black"), "极简黑色" },
                { m_Settings.GetPanelStyleLocaleID("BlueGray"), "原版蓝灰色（默认）" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)), "▪ 面板不透明度" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)),
                    "仅调整**面板背景**。\n" +
                    "文字和图标保持不透明。"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)), "记录路网坡度上限" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)),
                    "将已加载道路、步道和轨道的坡度限制写入 <CivilEngineer.log>。\n" +
                    "\n" +
                    "报告说明当前游戏限制及已加载资产的限制。"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenLog)), "打开日志" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenLog)),
                    "打开 <CivilEngineer.log>，文件不存在则打开 Logs 文件夹。"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)), "▪ 在CIV 数据中显示费用" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)),
                    "在 **CIV 统计**最后一行显示原版建造费用。\n" +
                    "\n" +
                    "<默认关闭>。不增加浮动标签。"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)), "▪ 自动显示面板" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)),
                    "**开启（推荐）：** 绘制道路、步道或轨道时打开。\n" +
                    "**关闭：** 使用量角器按钮或面板快捷键打开。\n" +
                    "\n" +
                    "- 即使关闭面板，智能标签仍然有效。\n" +
                    "- 拖动面板可移动，位置自动保存。\n" +
                    "- X 暂时关闭。开启自动显示时，下次进入绘制工具会重新打开。"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)), "智能标签" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)),
                    "绘制道路、步道或轨道时切换**智能标签**。\n" +
                    "- 优化位置，减少重叠。\n" +
                    "- 隐藏费用和鼠标提示，保留测量值和警告。\n" +
                    "\n" +
                    "<默认未绑定>。可自行设置快捷键。"
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "智能标签" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)), "眼睛，显示/隐藏标签" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)),
                    "绘制网络时立即显示或隐藏测量标签。\n" +
                    "\n" +
                    "<默认未绑定>。可自行设置快捷键。"
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "眼睛，显示/隐藏标签" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)), "平滑移回" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)),
                    "切换绘制标签的**平滑移回**。\n" +
                    "需要开启智能标签。\n" +
                    "\n" +
                    "<默认未绑定>。可清除不需要的快捷键。"
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleSmoothGlideActionName), "平滑移回" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)), "打开/关闭工程面板" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "打开/关闭工程面板" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)),
                    "打开或关闭工程面板。\n" +
                    "在编辑器中也很方便。\n" +
                    "\n" +
                    "默认：<Shift + L>。不需要时可清除快捷键。"
                },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.About), "关于" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutLinks), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.NameText)), "Mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.NameText)), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.VersionText)), "版本" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.VersionText)), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenParadox)), "River-Mochi 的 Paradox Mods" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenParadox)),
                    "打开 **River-Mochi 的 Paradox Mods** 页面。"
                },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kDebug), "Debug" },
            };
        }

        public void Unload() { }
    }
}
