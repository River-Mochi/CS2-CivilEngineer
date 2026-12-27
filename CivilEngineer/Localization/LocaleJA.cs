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
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kDependency), "必須Mod" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MissingHCNotice)), "CIVを使うには<Hover Colorsをインストール>してください。\n下のボタンを使い、ゲームを再起動してください。" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MissingHCNotice)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.IncompatibleHCNotice)), "CIVを使うには<Hover Colorsを更新>してください。\n下のボタンを使い、ゲームを再起動してください。" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.IncompatibleHCNotice)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenHoverColors)), "Hover Colorsを入手" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenHoverColors)), "Paradox Modsで必須Modを開きます。" },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.KeyBindings), "キー設定" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kRealistic), "現実の設計基準" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kSpecialCases), "特別な勾配基準" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kPanel), "パネル" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kKeyBindings), "キー設定" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.LauncherLocation)), "▪ パネルボタンの位置" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.LauncherLocation)),
                    "上部の角＋ユニバーサルMODメニュー、またはメニューのみを選択します。\n" +
                    "\n" +
                    "**ユニバーサルMODメニュー** = 右下のParadoxアイコン。\n" +
                    "角のボタンはすぐに移動します。"
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "左上 + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "右上 + Universal（初期値）" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Universal Mod Menu のみ" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)), "▪ 単位形式" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)),
                    "**ゲームと同じ（既定）:** ゲームの単位設定に従います。\n" +
                    "**メートル法:** メートル。\n" +
                    "**米国式:** 長さ・距離はヤード、高さ・半径はフィート。\n" +
                    "\n" +
                    "都市内の<U = 8 m>は区画マス単位で、長さ・距離のみに使用します。"
                },
                { m_Settings.GetMeasurementSystemLocaleID("Game"), "ゲームと同じ（既定）" },
                { m_Settings.GetMeasurementSystemLocaleID("Metric"), "メートル法" },
                { m_Settings.GetMeasurementSystemLocaleID("Imperial"), "米国式" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)), "▪ 現実的な勾配・曲線" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)),
                    "**勾配と最小曲線半径Rmin**の参考値に応じて黄色または赤で表示します。\n" +
                    "- 建設制限は変わりません。\n" +
                    "- Anarchyでゲームの警告を無効にしているときにも便利です。\n" +
                    "- 下の特別な勾配基準はどの国とも併用できます（バニラを除く）。\n" +
                    "\n" +
                    "**バニラ:** 赤はゲームの急勾配警告に従います。\n" +
                    "**米国:** 生活道路・集散道路、速度に応じた高速道路の曲線、在来鉄道<2%>。\n" +
                    "**中国:** 都市道路、近代的な高速道路、貨客混用鉄道<0.6%>。\n" +
                    "**ドイツ:** 都市・地方道路、アウトバーン、幹線鉄道<1.25%、Rmin 300 m>。\n" +
                    "**インド:** 地区道路、幹線道路、高速道路、広軌鉄道<約0.67%>。\n" +
                    "**日本:** 狭い都市道路、高速道路、在来鉄道<2.5%>。\n" +
                    "\n" +
                    "**曲線半径Rmin** = 初期設定の公称速度に対する最小曲線半径。\n" +
                    "概算の参考値であり、建設制限ではありません。"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MountainRoads)), "山岳道路（米国）" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MountainRoads)),
                    "**山岳道路の参考値（米国）**\n" +
                    "- <生活道路・集散道路: 9–17%>（60 mph以下）。\n" +
                    "- <高速道路: 5–6%>（50–60 mph帯）。\n\n" +
                    "▪ どの国の基準とも併用可能。バニラでは無効です。\n" +
                    "\n" +
                    "▪ 色の目安のみ。ゲームの建設制限は変わりません。"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)), "サンフランシスコの路面電車" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)),
                    "**J-Church線の勾配例:** <9%>。\n" +
                    "路面電車の専用軌道と併用軌道の道路に適用します。\n" +
                    "サンフランシスコの設定はどちらか一つを選択します。\n" +
                    "▪ どの国の基準とも併用可能。バニラでは無効です。\n" +
                    "\n" +
                    "▪ 色の目安のみ。ゲームの建設制限は変わりません。"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SanFranciscoCableCars)), "サンフランシスコのケーブルカー" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SanFranciscoCableCars)),
                    "**Powell-Hyde線の勾配例:** <21%>。\n" +
                    "路面電車の専用・併用軌道でケーブルカーを再現します。\n" +
                    "サンフランシスコの設定はどちらか一つを選択します。\n" +
                    "▪ どの国の基準とも併用可能。バニラでは無効です。\n" +
                    "\n" +
                    "▪ 色の目安のみ。ゲームの建設制限は変わりません。"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SBahnSubways)), "Sバーン風地下鉄" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SBahnSubways)),
                    "**急勾配の都市旅客路線:** 勾配参考値<4%>。\n" +
                    "地下鉄向けで、貨物・幹線鉄道には適用しません。\n" +
                    "▪ どの国の基準とも併用可能。バニラでは無効です。\n" +
                    "\n" +
                    "▪ 色の目安のみ。ゲームの建設制限は変わりません。"
                },
                { m_Settings.GetEngineeringProfileLocaleID("Adaptive"), "バニラ" },
                { m_Settings.GetEngineeringProfileLocaleID("USA"), "米国" },
                { m_Settings.GetEngineeringProfileLocaleID("Germany"), "ドイツ" },
                { m_Settings.GetEngineeringProfileLocaleID("China"), "中国" },
                { m_Settings.GetEngineeringProfileLocaleID("Japan"), "日本" },
                { m_Settings.GetEngineeringProfileLocaleID("India"), "インド" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)), "▪ パネルスタイル" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)),
                    "**シンプルな黒**または**ゲーム風の青灰色**を選択します。\n" +
                    "不透明度は背景にのみ適用します。"
                },
                { m_Settings.GetPanelStyleLocaleID("Black"), "シンプルな黒" },
                { m_Settings.GetPanelStyleLocaleID("BlueGray"), "ゲーム風の青灰色（既定）" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)), "▪ パネルの不透明度" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)),
                    "**パネルの背景**だけを調整します。\n" +
                    "文字とアイコンは不透明のままです。"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)), "ネットワーク勾配制限をログ出力" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)),
                    "読み込まれた道路・歩道・軌道の勾配制限を<CivilEngineer.log>に記録します。\n" +
                    "\n" +
                    "現在のゲーム制限と読み込まれたアセットの制限を説明します。"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenLog)), "ログを開く" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenLog)),
                    "<CivilEngineer.log>を開きます。なければLogsフォルダーを開きます。"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)), "▪ CIV計測情報に費用を表示" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)),
                    "**CIV統計**の最終行にゲームの建設費を表示します。\n" +
                    "\n" +
                    "<既定ではオフ>。浮動ラベルは追加しません。"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)), "▪ パネルを自動表示" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)),
                    "**オン（推奨）:** 道路・歩道・軌道の描画中に開きます。\n" +
                    "**オフ:** 分度器ボタンまたはパネルのショートカットで開きます。\n" +
                    "\n" +
                    "- パネルを閉じてもスマートラベルは動作します。\n" +
                    "- ドラッグで移動し、位置は自動保存されます。\n" +
                    "- Xで一時的に閉じます。自動表示がオンなら次の描画ツールで再び開きます。"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)), "スマートラベル" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)),
                    "道路・歩道・軌道の描画中に**スマートラベル**を切り替えます。\n" +
                    "- 配置を改善し、重なりを減らします。\n" +
                    "- 費用とマウスのヒントを非表示にし、測定値と警告は残します。\n" +
                    "\n" +
                    "<既定では未割り当て>。好きなショートカットを設定できます。"
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "スマートラベル" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)), "目アイコン：ラベルの表示切替" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)),
                    "ネットワークの描画中に測定ラベルを即座に表示・非表示にします。\n" +
                    "\n" +
                    "<既定では未割り当て>。好きなショートカットを設定できます。"
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "目アイコン：ラベルの表示切替" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)), "スムーズ復帰" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)),
                    "描画ラベルの**スムーズ復帰**を切り替えます。\n" +
                    "スマートラベルが必要です。\n" +
                    "\n" +
                    "<既定では未割り当て>。不要なショートカットは解除できます。"
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleSmoothGlideActionName), "スムーズ復帰" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)), "計測パネルの表示切替" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "計測パネルの表示切替" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)),
                    "エンジニアリングパネルを開閉します。\n" +
                    "エディターでも便利です。\n" +
                    "\n" +
                    "既定: <Shift + L>。不要ならショートカットを解除してください。"
                },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.About), "情報" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutLinks), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.NameText)), "MOD" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.NameText)), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.VersionText)), "バージョン" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.VersionText)), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenParadox)), "River-Mochi の Paradox Mods" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenParadox)),
                    "**River-MochiのParadox Mods**ページを開きます。"
                },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kDebug), "Debug" },
            };
        }

        public void Unload() { }
    }
}
