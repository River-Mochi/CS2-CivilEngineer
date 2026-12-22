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

namespace CivilEngineer
{
    using System.Collections.Generic;
    using Colossal;

    public class LocaleJA : IDictionarySource
    {
        private readonly CivilEngineerSettings m_Settings;

        public LocaleJA(CivilEngineerSettings settings)
        {
            m_Settings = settings;
        }

        public IEnumerable<KeyValuePair<string, string>> ReadEntries(
            IList<IDictionaryEntryError> errors,
            Dictionary<string, int> indexCounts)
        {
            return new Dictionary<string, string>
            {
                { m_Settings.GetSettingsLocaleID(), "Civil Engineer (CIV) – 土木計測ツール" },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.Actions), "操作" },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.KeyBindings), "キー設定" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kRealistic), "現実の設計基準" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kPanel), "パネル" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kKeyBindings), "キー設定" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.LauncherLocation)), "▪ パネルボタンの位置" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.LauncherLocation)),
                    "上の隅 + Universal Mod Menu、またはメニューのみを選びます。\n\n**Universal Mod Menu** = 右下の Paradox アイコン。\n隅のボタンはすぐに移動します。"
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "左上 + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "右上 + Universal（初期値）" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Universal Mod Menu のみ" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)), "▪ 単位形式" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)), "**ゲームと同じ（初期値）** = ゲーム設定に従う。\n\n**メートル法** = メートル。\n**米国式** = 長さ・距離はヤード、高さ・半径はフィート。\n\nパネルの U = 区画1マス8 m。長さ・距離にのみ適用。" },
                { m_Settings.GetMeasurementSystemLocaleID("Game"), "ゲームと同じ（既定）" },
                { m_Settings.GetMeasurementSystemLocaleID("Metric"), "メートル法" },
                { m_Settings.GetMeasurementSystemLocaleID("Imperial"), "米国式" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)), "▪ 現実的な勾配・曲線" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)), "バニラ：ゲームの参考値のみ。\n中国：都市道路、高速道路、貨客混用鉄道0.6%。\nドイツ：都市・地方道路、アウトバーン、幹線鉄道1.25%・300 m。\nインド：地区道路、幹線道路、高速道路、広軌鉄道約0.67%。\n日本：狭い都市道路、高速道路、在来鉄道2.5%。\n米国：生活道路・集散道路、高速道路、在来鉄道2%。\n初期設定の公称速度を使用します。参考例であり建設制限ではありません。" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MountainRoads)), "山岳道路（米国）" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MountainRoads)), "生活・集散道路（60 mph以下）は9～17%、高速道路（50～60 mph帯）は5～6%。色の目安のみ。ゲームの建設制限は変わりません。" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)), "サンフランシスコの路面電車" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)), "J-Church線の9%を、路面電車の専用軌道と併用軌道の道路に適用します。色の目安のみ。ゲームの建設制限は変わりません。" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SanFranciscoCableCars)), "サンフランシスコのケーブルカー" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SanFranciscoCableCars)), "Powell-Hyde線の21%を、専用・併用の路面電車軌道で再現します。9%設定より優先。色の目安のみ。ゲームの建設制限は変わりません。" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SBahnSubways)), "Sバーン風地下鉄" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SBahnSubways)), "貨物・幹線鉄道ではなく、急勾配の都市旅客路線向けに4%を参考にします。色の目安のみ。ゲームの建設制限は変わりません。" },
                { m_Settings.GetEngineeringProfileLocaleID("Adaptive"), "バニラ" },
                { m_Settings.GetEngineeringProfileLocaleID("USA"), "米国" },
                { m_Settings.GetEngineeringProfileLocaleID("Germany"), "ドイツ" },
                { m_Settings.GetEngineeringProfileLocaleID("China"), "中国" },
                { m_Settings.GetEngineeringProfileLocaleID("Japan"), "日本" },
                { m_Settings.GetEngineeringProfileLocaleID("India"), "インド" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)), "▪ パネルスタイル" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)), "黒またはゲーム風の青灰色。不透明度は背景のみ変更。" },
                { m_Settings.GetPanelStyleLocaleID("Black"), "シンプルな黒（既定）" },
                { m_Settings.GetPanelStyleLocaleID("BlueGray"), "ゲーム風の青灰色" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)), "▪ パネルの不透明度" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)), "背景のみ変更。文字とアイコンは不透明のまま。" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)), "ネットワーク勾配制限をログ出力" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)),
                    "読み込まれた道路・歩道・線路の勾配制限を CivilEngineer.log に出力します。\n\n" +
                    "現在のゲーム内制限と読み込まれたアセットの制限を説明します。"
                },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenLog)), "ログを開く" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenLog)), "CivilEngineer.log を開きます。なければ Logs フォルダーを開きます。" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)), "▪ CIV計測情報に費用を表示" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)),
                    "CIV計測情報の最下段にゲームの建設費を表示します。\n\n" +
                    "初期設定はオフ。浮動ラベルは増えません。"
                },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)), "▪ パネルを自動表示" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)), "**オン（推奨）** = 道路・歩道・線路の作図中に開く。\n\n**オフ** = 分度器ボタンまたはパネルのショートカットで開く。\n\nパネルを閉じてもスマートラベルは動作します。\nドラッグで移動でき、位置は自動保存されます。\nX は一時的に閉じます。自動表示がオンなら次の作図ツール使用時に再表示されます。" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)), "スマートラベル" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)), "道路・歩道・線路の作図中にスマートラベルを切り替えます。\n\n配置を改善して重なりを減らします。費用とマウス操作ヒントを隠し、計測値と警告は残します。\n\n初期値 = L。不要なら割り当てを解除できます。" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "スマートラベル" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)), "目アイコン：ラベルの表示切替" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)), "初期設定は未割り当て。好きなキーを設定できます。\n道路や線路などのネットワーク作図中に計測ラベルを即座に表示・非表示にします。" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "目アイコン：ラベルの表示切替" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)), "スムーズ復帰" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)), "作図ラベルの滑らかな移動を切り替えます。スマートラベルが必要。\n\n初期設定は未割り当て。\n不要なショートカットは解除できます。" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleSmoothGlideActionName), "スムーズ復帰" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)), "計測パネルの表示切替" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "計測パネルの表示切替" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)), "計測パネルを開閉します。\n\n初期値 = Shift + L。エディターでも使用可。不要なら解除できます。" },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.About), "情報" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutLinks), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.NameText)), "MOD" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.NameText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.VersionText)), "バージョン" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.VersionText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenParadox)), "River-Mochi の Paradox Mods" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenParadox)), "**作者のParadox Modsページを開きます。**" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kDebug), "Debug" },
            };
        }

        public void Unload() { }
    }
}
