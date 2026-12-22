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
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.KeyBindings), "快捷鍵" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kRealistic), "現實工程指引" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kPanel), "面板" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kKeyBindings), "快捷鍵" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.LauncherLocation)), "▪ 面板按鈕位置" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.LauncherLocation)),
                    "選擇上方角落 + Universal Mod Menu，或僅使用選單。\n\n**Universal Mod Menu** = 右下角 Paradox 圖示。\n角落按鈕會立即移動。"
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "左上角 + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "右上角 + Universal（預設）" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "僅 Universal Mod Menu" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)), "▪ 單位格式" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)), "**跟隨遊戲（預設）** = 使用遊戲設定。\n\n**公制** = 公尺。\n**美制** = 長度和距離用碼，高度和半徑用英尺。\n\n城內面板 U = 每格分區 8 公尺，僅用於長度和距離。" },
                { m_Settings.GetMeasurementSystemLocaleID("Game"), "跟隨遊戲（預設）" },
                { m_Settings.GetMeasurementSystemLocaleID("Metric"), "公制" },
                { m_Settings.GetMeasurementSystemLocaleID("Imperial"), "美制" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)), "▪ 現實坡度與曲線" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)), "原版：僅用遊戲參考值。\n中國：都市道路、高速公路；客貨混運鐵路0.6%。\n德國：都市/鄉村道路、Autobahn；幹線鐵路1.25%、300 m。\n印度：地區道路、幹線公路、快速道路；寬軌鐵路約0.67%。\n日本：狹窄都市道路、高速公路；一般鐵路2.5%。\n美國：地方/集散道路、高速公路；一般鐵路2%。\n使用預設標稱速度。以上為參考範例，不是建造限制。" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MountainRoads)), "山區道路（美國）" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MountainRoads)), "地方/集散道路坡度9–17%（最高60 mph），高速公路5–6%（50–60 mph級距）。僅改變提示顏色，不改變遊戲限制。" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)), "舊金山路面電車" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)), "J-Church路線9%坡度範例，適用於電車專用軌道及含電車軌道的道路。僅改變提示顏色，不改變遊戲限制。" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SanFranciscoCableCars)), "舊金山纜車" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SanFranciscoCableCars)), "Powell-Hyde路線21%坡度範例，以電車軌道及含軌道路模擬纜車，優先於9%選項。僅改變提示顏色，不改變遊戲限制。" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SBahnSubways)), "S-Bahn式地下鐵" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SBahnSubways)), "4%坡度範例，適合陡峭都市客運路線，而非貨運或幹線鐵路。僅改變提示顏色，不改變遊戲限制。" },
                { m_Settings.GetEngineeringProfileLocaleID("Adaptive"), "原版" },
                { m_Settings.GetEngineeringProfileLocaleID("USA"), "美國" },
                { m_Settings.GetEngineeringProfileLocaleID("Germany"), "德國" },
                { m_Settings.GetEngineeringProfileLocaleID("China"), "中國" },
                { m_Settings.GetEngineeringProfileLocaleID("Japan"), "日本" },
                { m_Settings.GetEngineeringProfileLocaleID("India"), "印度" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)), "▪ 面板樣式" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)), "選擇黑色或原版藍灰色面板。不透明度僅影響背景。" },
                { m_Settings.GetPanelStyleLocaleID("Black"), "極簡黑色（預設）" },
                { m_Settings.GetPanelStyleLocaleID("BlueGray"), "原版藍灰色" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)), "▪ 面板不透明度" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)), "僅調整背景，文字和圖示保持不透明。" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)), "記錄路網坡度上限" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)),
                    "將已載入的道路、小徑及軌道坡度上限寫入 CivilEngineer.log。\n\n" +
                    "報告說明目前遊戲上限及已載入資產的上限。"
                },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenLog)), "開啟日誌" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenLog)), "開啟 CivilEngineer.log；檔案不存在時開啟 Logs 資料夾。" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)), "▪ 在CIV 資料中顯示費用" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)),
                    "在CIV 資料面板的最後一行顯示遊戲計算的建造費用。\n\n" +
                    "預設關閉。不增加浮動標籤。"
                },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)), "▪ 自動顯示面板" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)), "**開啟（推薦）** = 繪製道路、小徑或軌道時自動開啟。\n\n**關閉** = 透過量角器按鈕或面板快捷鍵開啟。\n\n面板關閉時智慧標籤仍然有效。\n拖曳面板即可移動，位置會自動儲存。\nX 暫時關閉。開啟自動顯示後，下次使用繪製工具時重新開啟。" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)), "智慧標籤" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)), "繪製道路、小徑或軌道時切換智慧標籤。\n\n改善配置，減少重疊。隱藏費用及滑鼠操作提示，保留測量值與警告。\n\n預設 = L。不需要時可取消綁定。" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "智慧標籤" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)), "眼睛，顯示/隱藏標籤" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)), "預設未綁定，可自行設定喜歡的快捷鍵。\n繪製路網（如道路、軌道）時即時顯示或隱藏測量標籤。" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "眼睛，顯示/隱藏標籤" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)), "平滑移回" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)), "開啟/關閉標籤平滑回位。需開啟智慧標籤。\n\n預設未綁定快捷鍵。\n不需要時可取消綁定。" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleSmoothGlideActionName), "平滑移回" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)), "開啟/關閉工程面板" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "開啟/關閉工程面板" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)), "開啟或關閉工程面板。\n\n預設 = Shift + L。編輯器中也可使用，不需要時可取消綁定。" },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.About), "關於" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutLinks), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.NameText)), "Mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.NameText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.VersionText)), "版本" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.VersionText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenParadox)), "River-Mochi 的 Paradox Mods" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenParadox)), "**開啟作者的 Paradox Mods 頁面。**" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kDebug), "Debug" },
            };
        }

        public void Unload() { }
    }
}
