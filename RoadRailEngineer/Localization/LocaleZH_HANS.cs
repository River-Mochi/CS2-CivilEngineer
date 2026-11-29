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
                { m_Settings.GetSettingsLocaleID(), Mod.ModName },
                { m_Settings.GetOptionTabLocaleID(RoadRailEngineerSettings.Actions), "操作" },
                { m_Settings.GetOptionTabLocaleID(RoadRailEngineerSettings.KeyBindings), "快捷键" },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kPanel), "面板" },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kKeyBindings), "快捷键" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.LauncherLocation)), "▪ 面板按钮位置" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.LauncherLocation)),
                    "选择左上角、右上角或 Universal Mod Menu。更改此设置后，按钮会立即移动到所选位置。"
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "左上角 + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "右上角 + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Universal Mod Menu" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerMatchHC)), "道路工程面板 - 原版风格" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerMatchHC)), "**关闭（默认）：** 极简黑色面板。\n**开启：** 原版风格蓝灰色面板。" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerPanelOpacity)), "道路工程面板不透明度" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerPanelOpacity)), "仅调整背景，文字和图标保持不透明。" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.DumpNetworkSlopeLimits)), "记录路网坡度上限" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.DumpNetworkSlopeLimits)), "开发报告：扫描一次已加载的道路、小径和轨道预制件。将坡度上限写入 RoadRailEngineer.log。" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerEnabled)), "自动显示道路工程面板" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerEnabled)), "绘制道路或小径时自动打开。关闭后可通过 HC 齿轮手动打开。" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadAngleTooltipsBinding)), "角度提示 开/关" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadAngleTooltipsBinding)),
                    "角度框和放置/撤销框的快捷键。\n" +
                    "绘制新道路或路径时可用。\n" +
                    "费用、长度和坡度仍会显示。"
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "角度和鼠标提示 开/关" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadLabelsBinding)), "显示/隐藏道路测量标签" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadLabelsBinding)), "绘制道路或小径时切换测量标签和操作提示。\n保留警告和 Anarchy 状态。默认未绑定快捷键。" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "显示/隐藏道路测量标签" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.TogglePanelBinding)), "打开/关闭工程面板" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "打开/关闭工程面板" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.TogglePanelBinding)), "打开/关闭工程面板 (HC)" },
            };
        }

        public void Unload() { }
    }
}
