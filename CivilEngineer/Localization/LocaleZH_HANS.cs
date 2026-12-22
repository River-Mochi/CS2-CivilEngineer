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
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.KeyBindings), "快捷键" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kRealistic), "现实工程指引" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kPanel), "面板" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kKeyBindings), "快捷键" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.LauncherLocation)), "▪ 面板按钮位置" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.LauncherLocation)),
                    "选择上方角落 + Universal Mod Menu，或仅使用菜单。\n\n**Universal Mod Menu** = 右下角 Paradox 图标。\n角落按钮会立即移动。"
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "左上角 + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "右上角 + Universal（默认）" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "仅 Universal Mod Menu" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)), "▪ 单位格式" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)), "**跟随游戏（默认）** = 使用游戏设置。\n\n**公制** = 米。\n**美制** = 长度和距离用码，高度和半径用英尺。\n\n城内面板 U = 每格分区 8 米，仅用于长度和距离。" },
                { m_Settings.GetMeasurementSystemLocaleID("Game"), "跟随游戏（默认）" },
                { m_Settings.GetMeasurementSystemLocaleID("Metric"), "公制" },
                { m_Settings.GetMeasurementSystemLocaleID("Imperial"), "美制" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)), "▪ 现实坡度与曲线" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)), "原版遵循游戏限制。选择国家可查看道路和普通铁路的参考值。以默认标称速度近似设计速度，不受后续限速调整影响。游戏警告保持不变。" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MountainRoads)), "山地道路（美国）" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MountainRoads)), "采用美国山地道路坡度参考，保留所选国家的曲线参考。" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)), "旧金山有轨电车" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)), "独立有轨电车轨道采用9%坡度参考。" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SBahnSubways)), "S-Bahn式地铁" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SBahnSubways)), "地铁采用S-Bahn的4%坡度参考。" },
                { m_Settings.GetEngineeringProfileLocaleID("Adaptive"), "原版" },
                { m_Settings.GetEngineeringProfileLocaleID("USA"), "美国" },
                { m_Settings.GetEngineeringProfileLocaleID("Germany"), "德国" },
                { m_Settings.GetEngineeringProfileLocaleID("China"), "中国" },
                { m_Settings.GetEngineeringProfileLocaleID("Japan"), "日本" },
                { m_Settings.GetEngineeringProfileLocaleID("India"), "印度" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)), "▪ 面板样式" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)), "选择黑色或原版蓝灰色面板。不透明度仅影响背景。" },
                { m_Settings.GetPanelStyleLocaleID("Black"), "极简黑色（默认）" },
                { m_Settings.GetPanelStyleLocaleID("BlueGray"), "原版蓝灰色" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)), "▪ 面板不透明度" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)), "仅调整背景，文字和图标保持不透明。" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)), "记录路网坡度上限" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)),
                    "将已加载的道路、小径和轨道坡度上限写入 CivilEngineer.log。\n\n" +
                    "报告说明当前游戏上限和已加载资产的上限。"
                },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenLog)), "打开日志" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenLog)), "打开 CivilEngineer.log；文件不存在时打开 Logs 文件夹。" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)), "▪ 在CIV 数据中显示费用" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)),
                    "在CIV 数据面板的最后一行显示游戏计算的建造费用。\n\n" +
                    "默认关闭。不增加浮动标签。"
                },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)), "▪ 自动显示面板" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)), "**开启（推荐）** = 绘制道路、小径或轨道时自动打开。\n\n**关闭** = 通过量角器按钮或面板快捷键打开。\n\n面板关闭时智能标签仍然有效。\n拖动面板即可移动，位置会自动保存。\nX 暂时关闭。开启自动显示后，下次使用绘制工具时重新打开。" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)), "智能标签" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)), "绘制道路、小径或轨道时切换智能标签。\n\n优化布局，减少重叠。隐藏费用和鼠标操作提示，保留测量值与警告。\n\n默认 = L。不需要时可取消绑定。" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "智能标签" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)), "眼睛，显示/隐藏标签" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)), "默认未绑定，可自行设置喜欢的快捷键。\n绘制路网（如道路、轨道）时即时显示或隐藏测量标签。" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "眼睛，显示/隐藏标签" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)), "平滑移回" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)), "开启/关闭标签平滑回位。需开启智能标签。\n\n默认未绑定快捷键。\n不需要时可取消绑定。" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleSmoothGlideActionName), "平滑移回" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)), "打开/关闭工程面板" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "打开/关闭工程面板" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)), "打开或关闭工程面板。\n\n默认 = Shift + L。编辑器中也可使用，不需要时可取消绑定。" },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.About), "关于" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutLinks), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.NameText)), "Mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.NameText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.VersionText)), "版本" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.VersionText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenParadox)), "River-Mochi 的 Paradox Mods" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenParadox)), "**打开作者的 Paradox Mods 页面。**" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kDebug), "Debug" },
            };
        }

        public void Unload() { }
    }
}
