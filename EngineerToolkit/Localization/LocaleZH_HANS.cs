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

namespace RoadRailEngineer
{
    using System.Collections.Generic;
    using Colossal;

    public class LocaleZH_HANS : IDictionarySource
    {
        private readonly RoadRailEngineerSettings m_Settings;

        public LocaleZH_HANS(RoadRailEngineerSettings settings)
        {
            m_Settings = settings;
        }

        public IEnumerable<KeyValuePair<string, string>> ReadEntries(
            IList<IDictionaryEntryError> errors,
            Dictionary<string, int> indexCounts)
        {
            return new Dictionary<string, string>
            {
                { m_Settings.GetSettingsLocaleID(), Mod.ModName + " (路轨工程)" },
                { m_Settings.GetOptionTabLocaleID(RoadRailEngineerSettings.Actions), "操作" },
                { m_Settings.GetOptionTabLocaleID(RoadRailEngineerSettings.KeyBindings), "快捷键" },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kPanel), "面板" },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kKeyBindings), "快捷键" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.LauncherLocation)), "▪ 面板按钮位置" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.LauncherLocation)),
                    "选择上方角落 + Universal Mod Menu，或仅使用菜单。\n\n**Universal Mod Menu** = 右下角 Paradox 图标。\n角落按钮会立即移动。"
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "左上角 + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "右上角 + Universal（默认）" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "仅 Universal Mod Menu" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.MeasurementSystem)), "▪ 单位格式" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.MeasurementSystem)), "**跟随游戏（默认）** = 使用游戏设置。\n\n**公制** = 米。\n**美制** = 长度和距离用码，高度和半径用英尺。\n\n城内面板 U = 每格分区 8 米，仅用于长度和距离。" },
                { m_Settings.GetMeasurementSystemLocaleID("Game"), "跟随游戏（默认）" },
                { m_Settings.GetMeasurementSystemLocaleID("Metric"), "公制" },
                { m_Settings.GetMeasurementSystemLocaleID("Imperial"), "美制" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerPanelStyle)), "▪ 面板样式" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerPanelStyle)), "选择黑色或原版蓝灰色面板。不透明度仅影响背景。" },
                { m_Settings.GetPanelStyleLocaleID("Black"), "极简黑色（默认）" },
                { m_Settings.GetPanelStyleLocaleID("BlueGray"), "原版蓝灰色" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerPanelOpacity)), "▪ 面板不透明度" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerPanelOpacity)), "仅调整背景，文字和图标保持不透明。" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.DumpNetworkSlopeLimits)), "记录路网坡度上限" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.DumpNetworkSlopeLimits)), "开发报告：扫描一次已加载的道路、小径和轨道预制件。将坡度上限写入 RoadRailEngineer.log。" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerEnabled)), "▪ 自动显示面板" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerEnabled)), "**开启（推荐）** = 绘制道路、小径或轨道时自动打开。\n\n**关闭** = 通过量角器按钮或面板快捷键打开。\n\n面板关闭时智能标签仍然有效。\n拖动面板即可移动，位置会自动保存。\nX 暂时关闭。开启自动显示后，下次使用绘制工具时重新打开。" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadAngleTooltipsBinding)), "智能标签" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadAngleTooltipsBinding)), "绘制道路、小径或轨道时切换智能标签。\n\n优化布局，减少重叠。隐藏费用和鼠标操作提示，保留测量值与警告。\n\n默认 = L。不需要时可取消绑定。" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "智能标签" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadLabelsBinding)), "显示/隐藏绘制标签（眼睛）" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadLabelsBinding)), "绘制道路、小径或轨道时显示或隐藏测量标签。\n\n默认未绑定快捷键。" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "显示/隐藏绘制标签（眼睛）" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.TogglePanelBinding)), "打开/关闭工程面板" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "打开/关闭工程面板" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.TogglePanelBinding)), "打开或关闭工程面板。\n\n默认 = Shift + L。编辑器中也可使用，不需要时可取消绑定。" },
                { m_Settings.GetOptionTabLocaleID(RoadRailEngineerSettings.About), "关于" },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kAboutLinks), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.NameText)), "Mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.NameText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.VersionText)), "版本" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.VersionText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.OpenParadox)), "River-Mochi 的 Paradox Mods" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.OpenParadox)), "**打开作者的 Paradox Mods 页面。**" },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kDebug), "Debug" },
            };
        }

        public void Unload() { }
    }
}
