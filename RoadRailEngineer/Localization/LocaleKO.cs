// <copyright file="LocaleKO.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// File: Localization/LocaleKO.cs
// Purpose: Korean (ko-KR) strings for the Options Menu.
// Strings for the in-city cohtml panel live separately in L10n/lang/ko-KR.json.

namespace RoadRailEngineer
{
    using System.Collections.Generic;
    using Colossal;

    public class LocaleKO : IDictionarySource
    {
        private readonly RoadRailEngineerSettings m_Settings;

        public LocaleKO(RoadRailEngineerSettings settings)
        {
            m_Settings = settings;
        }

        public IEnumerable<KeyValuePair<string, string>> ReadEntries(
            IList<IDictionaryEntryError> errors,
            Dictionary<string, int> indexCounts)
        {
            return new Dictionary<string, string>
            {
                { m_Settings.GetSettingsLocaleID(), Mod.ModName + " (도로·철도)" },
                { m_Settings.GetOptionTabLocaleID(RoadRailEngineerSettings.Actions), "동작" },
                { m_Settings.GetOptionTabLocaleID(RoadRailEngineerSettings.KeyBindings), "키 설정" },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kPanel), "패널" },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kKeyBindings), "키 설정" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.LauncherLocation)), "▪ 패널 버튼 위치" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.LauncherLocation)),
                    "왼쪽 위, 오른쪽 위 또는 Universal Mod Menu를 선택합니다. 설정을 변경하면 버튼 위치가 즉시 바뀝니다."
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "왼쪽 위 + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "오른쪽 위 + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Universal Mod Menu" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerMatchHC)), "게임 스타일 청회색 패널" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerMatchHC)), "**끔(기본값)** = 미니멀한 검은색 패널.\n\n**켬** = 게임 스타일 청회색 패널." },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerPanelOpacity)), "패널 불투명도" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerPanelOpacity)), "배경만 변경하며 글자와 아이콘은 불투명하게 유지합니다." },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.DumpNetworkSlopeLimits)), "네트워크 경사 제한 기록" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.DumpNetworkSlopeLimits)), "개발용: 로드된 도로, 길, 선로의 경사 제한을 한 번 조사해 RoadRailEngineer.log에 기록합니다." },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerEnabled)), "패널 자동 표시" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerEnabled)), "**켬(권장)** = 도로나 선로를 그릴 때 열기.\n\n**끔** = 각도기, HC 톱니바퀴 또는 단축키로 열기.\n\n패널을 닫아도 필터는 작동합니다.\n\n패널 위치는 저장됩니다. X로 닫아도 다음에 그리기 도구를 열면 다시 표시됩니다." },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadAngleTooltipsBinding)), "도로 안내 정리" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadAngleTooltipsBinding)),
                    "새 도로나 길을 그릴 때 안내 표시를 줄이는 단축키입니다.\n" +
                    "비용, 배치/취소 및 도로 모드를 숨깁니다.\n" +
                    "각도와 길이는 유지됩니다. 경사는 각도와 겹치지 않게 커서 옆에 표시됩니다."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "도로 안내 정리" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadLabelsBinding)), "도로 라벨 표시/숨기기" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadLabelsBinding)), "도로 및 길을 그릴 때 측정값과 조작 안내를 표시하거나 숨깁니다.\n경고와 Anarchy 상태는 유지됩니다. 기본 단축키 없음." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "도로 라벨 표시/숨기기" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.TogglePanelBinding)), "측정 패널 열기/닫기" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "측정 패널 열기/닫기" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.TogglePanelBinding)), "측정 패널 열기/닫기. (HC gear / hotkey)" },
                { m_Settings.GetOptionTabLocaleID(RoadRailEngineerSettings.About), "정보" },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kAboutLinks), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.NameText)), "모드" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.NameText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.VersionText)), "버전" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.VersionText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.OpenParadox)), "Mochi의 Paradox Mods" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.OpenParadox)), "**제작자의 Paradox Mods 페이지를 엽니다.**" },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kDebug), "Debug" },
            };
        }

        public void Unload() { }
    }
}
