// <copyright file="LocaleZH_HANT.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// File: Localization/LocaleZH_HANT.cs
// Purpose: Traditional Chinese (zh-HANT) strings for the Options Menu.
// Strings for the in-city cohtml panel live separately in L10n/lang/zh-HANT.json.

namespace CivilEngineer
{
    using System.Collections.Generic;
    using Colossal;

    public class LocaleZH_HANT : IDictionarySource
    {
        private readonly CivilEngineerSettings m_Settings;

        public LocaleZH_HANT(CivilEngineerSettings settings)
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
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kDependency), "必要模組" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MissingHCNotice)), "<安裝 Hover Colors> 後才能使用 CIV。\n點擊下方按鈕，然後重新啟動遊戲。" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MissingHCNotice)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.IncompatibleHCNotice)), "<更新 Hover Colors> 後才能使用 CIV。\n點擊下方按鈕，然後重新啟動遊戲。" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.IncompatibleHCNotice)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenHoverColors)), "取得 Hover Colors" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenHoverColors)), "在 Paradox Mods 開啟必要模組。" },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.KeyBindings), "快捷鍵" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kRealistic), "現實工程指引" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kSpecialCases), "特殊坡度參考" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kPanel), "面板" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kKeyBindings), "快捷鍵" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.LauncherLocation)), "▪ 面板按鈕位置" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.LauncherLocation)),
                    "選擇頂部角落按鈕＋通用模組選單，或僅使用選單。\n" +
                    "\n" +
                    "**通用模組選單** = 右下角的 Paradox 圖示。\n" +
                    "角落按鈕會立即移動。"
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "左上角 + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "右上角 + Universal（預設）" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "僅 Universal Mod Menu" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)), "▪ 單位格式" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)),
                    "**跟隨遊戲（預設）：** 使用遊戲的單位設定。\n" +
                    "**公制：** 公尺。\n" +
                    "**美制：** 長度和距離使用碼，高度和半徑使用英尺。\n" +
                    "\n" +
                    "都市面板中每個分區格 <U = 8 m>，僅用於長度和距離。"
                },
                { m_Settings.GetMeasurementSystemLocaleID("Game"), "跟隨遊戲（預設）" },
                { m_Settings.GetMeasurementSystemLocaleID("Metric"), "公制" },
                { m_Settings.GetMeasurementSystemLocaleID("Imperial"), "美制" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)), "▪ 現實坡度與曲線" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)),
                    "**坡度和最小曲線半徑 Rmin** 的提示顏色會變為黃色或紅色。\n" +
                    "- 不改變建造限制。\n" +
                    "- 使用 Anarchy 關閉原版警告時也很有幫助。\n" +
                    "- 下方的特殊坡度參考可搭配任意國家設定，原版模式除外。\n" +
                    "\n" +
                    "**原版：** 紅色對應遊戲的坡度過大警告。\n" +
                    "**美國：** 地方/集散道路、依速度設計的高速公路曲線；一般鐵路 <2%>。\n" +
                    "**中國：** 都市道路、現代高速公路；客貨混運鐵路 <0.6%>。\n" +
                    "**德國：** 都市/鄉村道路、Autobahn；幹線鐵路 <1.25%，Rmin 300 m>。\n" +
                    "**印度：** 地區道路、幹線公路、快速道路；寬軌鐵路 <約 0.67%>。\n" +
                    "**日本：** 狹窄都市道路、高速公路；一般鐵路 <2.5%>。\n" +
                    "\n" +
                    "**曲線半徑 Rmin** = 預設標稱速度對應的最小曲線半徑。\n" +
                    "以上為近似參考值，並非建造限制。"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MountainRoads)), "山區道路（美國）" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MountainRoads)),
                    "**山區道路參考（美國）**\n" +
                    "- <地方/集散道路：9–17%>（最高 60 mph）。\n" +
                    "- <高速公路：5–6%>（50–60 mph 級距）。\n\n" +
                    "▪ 可搭配任意國家設定；原版模式下不生效。\n" +
                    "\n" +
                    "▪ 僅改變提示顏色，不改變遊戲限制。"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)), "舊金山路面電車" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)),
                    "**J-Church 路線坡度範例：** <9%>。\n" +
                    "適用於路面電車專用軌道及含電車軌道的道路。\n" +
                    "舊金山選項只能啟用一個。\n" +
                    "▪ 可搭配任意國家設定；原版模式下不生效。\n" +
                    "\n" +
                    "▪ 僅改變提示顏色，不改變遊戲限制。"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SanFranciscoCableCars)), "舊金山纜車" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SanFranciscoCableCars)),
                    "**Powell-Hyde 路線坡度範例：** <21%>。\n" +
                    "使用電車軌道及含軌道路模擬地面纜車。\n" +
                    "舊金山選項只能啟用一個。\n" +
                    "▪ 可搭配任意國家設定；原版模式下不生效。\n" +
                    "\n" +
                    "▪ 僅改變提示顏色，不改變遊戲限制。"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SBahnSubways)), "S-Bahn式地下鐵" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SBahnSubways)),
                    "**陡峭都市客運路線：** 坡度參考 <4%>。\n" +
                    "適用於地下鐵，不適用於貨運或幹線鐵路。\n" +
                    "▪ 可搭配任意國家設定；原版模式下不生效。\n" +
                    "\n" +
                    "▪ 僅改變提示顏色，不改變遊戲限制。"
                },
                { m_Settings.GetEngineeringProfileLocaleID("Adaptive"), "原版" },
                { m_Settings.GetEngineeringProfileLocaleID("USA"), "美國" },
                { m_Settings.GetEngineeringProfileLocaleID("Germany"), "德國" },
                { m_Settings.GetEngineeringProfileLocaleID("China"), "中國" },
                { m_Settings.GetEngineeringProfileLocaleID("Japan"), "日本" },
                { m_Settings.GetEngineeringProfileLocaleID("India"), "印度" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)), "▪ 面板樣式" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)),
                    "選擇**極簡黑色**或**原版藍灰色**。\n" +
                    "不透明度僅影響背景。"
                },
                { m_Settings.GetPanelStyleLocaleID("Black"), "極簡黑色" },
                { m_Settings.GetPanelStyleLocaleID("BlueGray"), "原版藍灰色（預設）" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)), "▪ 面板不透明度" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)),
                    "僅調整**面板背景**。\n" +
                    "文字和圖示保持不透明。"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)), "記錄路網坡度上限" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)),
                    "將已載入道路、步道和軌道的坡度限制寫入 <CivilEngineer.log>。\n" +
                    "\n" +
                    "報告說明目前遊戲限制及已載入資產的限制。"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenLog)), "開啟日誌" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenLog)),
                    "開啟 <CivilEngineer.log>，檔案不存在則開啟 Logs 資料夾。"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)), "▪ 在CIV 資料中顯示費用" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)),
                    "在 **CIV 統計**最後一列顯示原版建造費用。\n" +
                    "\n" +
                    "<預設關閉>。不增加浮動標籤。"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)), "▪ 自動顯示面板" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)),
                    "**開啟（推薦）：** 繪製道路、步道或軌道時開啟。\n" +
                    "**關閉：** 使用量角器按鈕或面板快捷鍵開啟。\n" +
                    "\n" +
                    "- 即使關閉面板，智慧標籤仍然有效。\n" +
                    "- 拖曳面板可移動，位置自動儲存。\n" +
                    "- X 暫時關閉。啟用自動顯示時，下次進入繪製工具會重新開啟。"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)), "智慧標籤" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)),
                    "繪製道路、步道或軌道時切換**智慧標籤**。\n" +
                    "- 最佳化位置，減少重疊。\n" +
                    "- 隱藏費用和滑鼠提示，保留測量值和警告。\n" +
                    "\n" +
                    "<預設未綁定>。可自行設定快捷鍵。"
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "智慧標籤" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)), "眼睛，顯示/隱藏標籤" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)),
                    "繪製網路時立即顯示或隱藏測量標籤。\n" +
                    "\n" +
                    "<預設未綁定>。可自行設定快捷鍵。"
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "眼睛，顯示/隱藏標籤" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)), "平滑移回" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)),
                    "切換繪製標籤的**平滑移回**。\n" +
                    "需要啟用智慧標籤。\n" +
                    "\n" +
                    "<預設未綁定>。可清除不需要的快捷鍵。"
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleSmoothGlideActionName), "平滑移回" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)), "開啟/關閉工程面板" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "開啟/關閉工程面板" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)),
                    "開啟或關閉工程面板。\n" +
                    "在編輯器中也很方便。\n" +
                    "\n" +
                    "預設：<Shift + L>。不需要時可清除快捷鍵。"
                },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.About), "關於" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutLinks), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.NameText)), "Mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.NameText)), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.VersionText)), "版本" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.VersionText)), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenParadox)), "River-Mochi 的 Paradox Mods" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenParadox)),
                    "開啟 **River-Mochi 的 Paradox Mods** 頁面。"
                },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kDebug), "Debug" },
            };
        }

        public void Unload() { }
    }
}
