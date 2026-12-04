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

namespace EngineerToolkit
{
    using System.Collections.Generic;
    using Colossal;

    public class LocaleZH_HANS : IDictionarySource
    {
        private readonly EngineerToolkitSettings m_Settings;

        public LocaleZH_HANS(EngineerToolkitSettings settings)
        {
            m_Settings = settings;
        }

        public IEnumerable<KeyValuePair<string, string>> ReadEntries(
            IList<IDictionaryEntryError> errors,
            Dictionary<string, int> indexCounts)
        {
            return new Dictionary<string, string>
            {
                { m_Settings.GetSettingsLocaleID(), Mod.ModName + " (工程工具)" },
                { m_Settings.GetOptionTabLocaleID(EngineerToolkitSettings.Actions), "操作" },
                { m_Settings.GetOptionTabLocaleID(EngineerToolkitSettings.KeyBindings), "快捷键" },
                { m_Settings.GetOptionGroupLocaleID(EngineerToolkitSettings.kPanel), "面板" },
                { m_Settings.GetOptionGroupLocaleID(EngineerToolkitSettings.kKeyBindings), "快捷键" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.LauncherLocation)), "▪ 面板按钮位置" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.LauncherLocation)),
                    "选择上方角落 + Universal Mod Menu，或仅使用菜单。\n\n**Universal Mod Menu** = 右下角 Paradox 图标。\n角落按钮会立即移动。"
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "左上角 + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "右上角 + Universal（默认）" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "仅 Universal Mod Menu" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.MeasurementSystem)), "▪ 单位格式" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.MeasurementSystem)), "**跟随游戏（默认）** = 使用游戏设置。\n\n**公制** = 米。\n**美制** = 长度和距离用码，高度和半径用英尺。\n\n城内面板 U = 每格分区 8 米，仅用于长度和距离。" },
                { m_Settings.GetMeasurementSystemLocaleID("Game"), "跟随游戏（默认）" },
                { m_Settings.GetMeasurementSystemLocaleID("Metric"), "公制" },
                { m_Settings.GetMeasurementSystemLocaleID("Imperial"), "美制" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.RoadEngineerPanelStyle)), "▪ 面板样式" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.RoadEngineerPanelStyle)), "选择黑色或原版蓝灰色面板。不透明度仅影响背景。" },
                { m_Settings.GetPanelStyleLocaleID("Black"), "极简黑色（默认）" },
                { m_Settings.GetPanelStyleLocaleID("BlueGray"), "原版蓝灰色" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.RoadEngineerPanelOpacity)), "▪ 面板不透明度" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.RoadEngineerPanelOpacity)), "仅调整背景，文字和图标保持不透明。" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.DumpNetworkSlopeLimits)), "记录路网坡度上限" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.DumpNetworkSlopeLimits)), "开发报告：扫描一次已加载的道路、小径和轨道预制件。将坡度上限写入 EngineerToolkit.log。" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.RoadEngineerEnabled)), "▪ 自动显示面板" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.RoadEngineerEnabled)), "**开启（推荐）** = 绘制道路、小径或轨道时自动打开。\n\n**关闭** = 通过量角器按钮或面板快捷键打开。\n\n面板关闭时智能标签仍然有效。\n拖动面板即可移动，位置会自动保存。\nX 暂时关闭。开启自动显示后，下次使用绘制工具时重新打开。" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.ToggleRoadAngleTooltipsBinding)), "智能标签" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.ToggleRoadAngleTooltipsBinding)), "绘制道路、小径或轨道时切换智能标签。\n\n优化布局，减少重叠。隐藏费用和鼠标操作提示，保留测量值与警告。\n\n默认 = L。不需要时可取消绑定。" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "智能标签" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.ToggleRoadLabelsBinding)), "显示/隐藏绘制标签（眼睛）" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.ToggleRoadLabelsBinding)), "绘制道路、小径或轨道时显示或隐藏测量标签。\n\n默认未绑定快捷键。" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "显示/隐藏绘制标签（眼睛）" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.ToggleSmoothGlideBinding)), "平滑移回" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.ToggleSmoothGlideBinding)), "开启/关闭标签平滑回位。需开启智能标签。\n\n默认未绑定快捷键。" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleSmoothGlideActionName), "平滑移回" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.TogglePanelBinding)), "打开/关闭工程面板" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "打开/关闭工程面板" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.TogglePanelBinding)), "打开或关闭工程面板。\n\n默认 = Shift + L。编辑器中也可使用，不需要时可取消绑定。" },
                { m_Settings.GetOptionTabLocaleID(EngineerToolkitSettings.About), "关于" },
                { m_Settings.GetOptionGroupLocaleID(EngineerToolkitSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(EngineerToolkitSettings.kAboutLinks), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.NameText)), "Mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.NameText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.VersionText)), "版本" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.VersionText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.OpenParadox)), "River-Mochi 的 Paradox Mods" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.OpenParadox)), "**打开作者的 Paradox Mods 页面。**" },
                { m_Settings.GetOptionGroupLocaleID(EngineerToolkitSettings.kDebug), "Debug" },
            };
        }

        public void Unload() { }
    }
}
