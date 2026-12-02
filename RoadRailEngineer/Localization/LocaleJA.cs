// <copyright file="LocaleJA.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// File: Localization/LocaleJA.cs
// Purpose: Japanese (ja-JP) strings for the Options Menu.
// Strings for the in-city cohtml panel live separately in L10n/lang/ja-JP.json.

namespace RoadRailEngineer
{
    using System.Collections.Generic;
    using Colossal;

    public class LocaleJA : IDictionarySource
    {
        private readonly RoadRailEngineerSettings m_Settings;

        public LocaleJA(RoadRailEngineerSettings settings)
        {
            m_Settings = settings;
        }

        public IEnumerable<KeyValuePair<string, string>> ReadEntries(
            IList<IDictionaryEntryError> errors,
            Dictionary<string, int> indexCounts)
        {
            return new Dictionary<string, string>
            {
                { m_Settings.GetSettingsLocaleID(), Mod.ModName + " (道路・鉄道)" },
                { m_Settings.GetOptionTabLocaleID(RoadRailEngineerSettings.Actions), "操作" },
                { m_Settings.GetOptionTabLocaleID(RoadRailEngineerSettings.KeyBindings), "キー設定" },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kPanel), "パネル" },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kKeyBindings), "キー設定" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.LauncherLocation)), "▪ パネルボタンの位置" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.LauncherLocation)),
                    "左上、右上、または Universal Mod Menu を選びます。変更するとボタンの位置がすぐに切り替わります。"
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "左上 + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "右上 + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Universal Mod Menu" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.MeasurementSystem)), "▪ 単位形式" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.MeasurementSystem)), "**ゲームと同じ** = ゲーム設定に従う。\n\n**メートル法** = メートル。\n**米国式** = 距離はヤード、高さと半径はフィート。\n\nU = 8 m。" },
                { m_Settings.GetMeasurementSystemLocaleID("Game"), "ゲームと同じ（既定）" },
                { m_Settings.GetMeasurementSystemLocaleID("Metric"), "メートル法" },
                { m_Settings.GetMeasurementSystemLocaleID("Imperial"), "米国式" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerPanelStyle)), "▪ パネルスタイル" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerPanelStyle)), "黒またはゲーム風の青灰色。不透明度は背景のみ変更。" },
                { m_Settings.GetPanelStyleLocaleID("Black"), "シンプルな黒（既定）" },
                { m_Settings.GetPanelStyleLocaleID("BlueGray"), "ゲーム風の青灰色" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerPanelOpacity)), "▪ パネルの不透明度" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerPanelOpacity)), "背景のみ変更。文字とアイコンは不透明のまま。" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.DumpNetworkSlopeLimits)), "ネットワーク勾配制限をログ出力" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.DumpNetworkSlopeLimits)), "開発用：読み込まれた道路・歩道・線路の勾配制限を1回調べ、RoadRailEngineer.logに出力します。" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerEnabled)), "▪ パネルを自動表示" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerEnabled)), "**オン（推奨）** = 道路・歩道・線路の作図中に開く。\n\n**オフ** = いずれかの分度器ボタンまたはショートカットで開く。\n\nパネルを閉じてもスマートラベルは動作します。\n\n位置は保存されます。自動表示がオンなら、Xで閉じても次の作図時に再表示されます。" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadAngleTooltipsBinding)), "スマートラベル" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadAngleTooltipsBinding)), "道路・歩道・線路の作図中にスマートラベルを切り替えます。\n\n配置を改善して重なりを減らします。費用とマウス操作ヒントを隠し、計測値と警告は残します。\n\n初期値 = L。不要なら割り当てを解除できます。" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "スマートラベル" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadLabelsBinding)), "道路ラベルの表示切替" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadLabelsBinding)), "道路・歩道・線路の作図中に計測ラベルを表示・非表示にします。\n\n初期設定は未割り当て。" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "道路ラベルの表示切替" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.TogglePanelBinding)), "計測パネルの表示切替" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "計測パネルの表示切替" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.TogglePanelBinding)), "計測パネルを開閉します。\n\n初期値 = Shift + L。エディターでも使用可。不要なら解除できます。" },
                { m_Settings.GetOptionTabLocaleID(RoadRailEngineerSettings.About), "情報" },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kAboutLinks), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.NameText)), "MOD" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.NameText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.VersionText)), "バージョン" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.VersionText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.OpenParadox)), "River-Mochi の Paradox Mods" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.OpenParadox)), "**作者のParadox Modsページを開きます。**" },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kDebug), "Debug" },
            };
        }

        public void Unload() { }
    }
}
