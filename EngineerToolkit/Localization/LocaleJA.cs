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

namespace EngineerToolkit
{
    using System.Collections.Generic;
    using Colossal;

    public class LocaleJA : IDictionarySource
    {
        private readonly EngineerToolkitSettings m_Settings;

        public LocaleJA(EngineerToolkitSettings settings)
        {
            m_Settings = settings;
        }

        public IEnumerable<KeyValuePair<string, string>> ReadEntries(
            IList<IDictionaryEntryError> errors,
            Dictionary<string, int> indexCounts)
        {
            return new Dictionary<string, string>
            {
                { m_Settings.GetSettingsLocaleID(), Mod.ModName + " (工学ツール)" },
                { m_Settings.GetOptionTabLocaleID(EngineerToolkitSettings.Actions), "操作" },
                { m_Settings.GetOptionTabLocaleID(EngineerToolkitSettings.KeyBindings), "キー設定" },
                { m_Settings.GetOptionGroupLocaleID(EngineerToolkitSettings.kPanel), "パネル" },
                { m_Settings.GetOptionGroupLocaleID(EngineerToolkitSettings.kKeyBindings), "キー設定" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.LauncherLocation)), "▪ パネルボタンの位置" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.LauncherLocation)),
                    "上の隅 + Universal Mod Menu、またはメニューのみを選びます。\n\n**Universal Mod Menu** = 右下の Paradox アイコン。\n隅のボタンはすぐに移動します。"
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "左上 + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "右上 + Universal（初期値）" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Universal Mod Menu のみ" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.MeasurementSystem)), "▪ 単位形式" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.MeasurementSystem)), "**ゲームと同じ（初期値）** = ゲーム設定に従う。\n\n**メートル法** = メートル。\n**米国式** = 長さ・距離はヤード、高さ・半径はフィート。\n\nパネルの U = 区画1マス8 m。長さ・距離にのみ適用。" },
                { m_Settings.GetMeasurementSystemLocaleID("Game"), "ゲームと同じ（既定）" },
                { m_Settings.GetMeasurementSystemLocaleID("Metric"), "メートル法" },
                { m_Settings.GetMeasurementSystemLocaleID("Imperial"), "米国式" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.RoadEngineerPanelStyle)), "▪ パネルスタイル" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.RoadEngineerPanelStyle)), "黒またはゲーム風の青灰色。不透明度は背景のみ変更。" },
                { m_Settings.GetPanelStyleLocaleID("Black"), "シンプルな黒（既定）" },
                { m_Settings.GetPanelStyleLocaleID("BlueGray"), "ゲーム風の青灰色" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.RoadEngineerPanelOpacity)), "▪ パネルの不透明度" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.RoadEngineerPanelOpacity)), "背景のみ変更。文字とアイコンは不透明のまま。" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.DumpNetworkSlopeLimits)), "ネットワーク勾配制限をログ出力" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.DumpNetworkSlopeLimits)), "開発用：読み込まれた道路・歩道・線路の勾配制限を1回調べ、EngineerToolkit.logに出力します。" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.RoadEngineerEnabled)), "▪ パネルを自動表示" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.RoadEngineerEnabled)), "**オン（推奨）** = 道路・歩道・線路の作図中に開く。\n\n**オフ** = 分度器ボタンまたはパネルのショートカットで開く。\n\nパネルを閉じてもスマートラベルは動作します。\nドラッグで移動でき、位置は自動保存されます。\nX は一時的に閉じます。自動表示がオンなら次の作図ツール使用時に再表示されます。" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.ToggleRoadAngleTooltipsBinding)), "スマートラベル" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.ToggleRoadAngleTooltipsBinding)), "道路・歩道・線路の作図中にスマートラベルを切り替えます。\n\n配置を改善して重なりを減らします。費用とマウス操作ヒントを隠し、計測値と警告は残します。\n\n初期値 = L。不要なら割り当てを解除できます。" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "スマートラベル" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.ToggleRoadLabelsBinding)), "作図ラベルの表示切替（目）" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.ToggleRoadLabelsBinding)), "道路・歩道・線路の作図中に計測ラベルを表示・非表示にします。\n\n初期設定は未割り当て。" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "作図ラベルの表示切替（目）" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.ToggleSmoothGlideBinding)), "スムーズ復帰" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.ToggleSmoothGlideBinding)), "作図ラベルの滑らかな移動を切り替えます。スマートラベルが必要。\n\n初期設定は未割り当て。" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleSmoothGlideActionName), "スムーズ復帰" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.TogglePanelBinding)), "計測パネルの表示切替" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "計測パネルの表示切替" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.TogglePanelBinding)), "計測パネルを開閉します。\n\n初期値 = Shift + L。エディターでも使用可。不要なら解除できます。" },
                { m_Settings.GetOptionTabLocaleID(EngineerToolkitSettings.About), "情報" },
                { m_Settings.GetOptionGroupLocaleID(EngineerToolkitSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(EngineerToolkitSettings.kAboutLinks), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.NameText)), "MOD" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.NameText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.VersionText)), "バージョン" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.VersionText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.OpenParadox)), "River-Mochi の Paradox Mods" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.OpenParadox)), "**作者のParadox Modsページを開きます。**" },
                { m_Settings.GetOptionGroupLocaleID(EngineerToolkitSettings.kDebug), "Debug" },
            };
        }

        public void Unload() { }
    }
}
