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

namespace CivilEngineer
{
    using System.Collections.Generic;
    using Colossal;

    public class LocaleKO : IDictionarySource
    {
        private readonly CivilEngineerSettings m_Settings;

        public LocaleKO(CivilEngineerSettings settings)
        {
            m_Settings = settings;
        }

        public IEnumerable<KeyValuePair<string, string>> ReadEntries(
            IList<IDictionaryEntryError> errors,
            Dictionary<string, int> indexCounts)
        {
            return new Dictionary<string, string>
            {
                { m_Settings.GetSettingsLocaleID(), "Civil Engineer (CIV) – 토목 측정 도구" },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.Actions), "동작" },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.KeyBindings), "키 설정" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kRealistic), "현실적인 설계 안내" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kPanel), "패널" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kKeyBindings), "키 설정" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.LauncherLocation)), "▪ 패널 버튼 위치" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.LauncherLocation)),
                    "위쪽 모서리 + Universal Mod Menu 또는 메뉴만 선택하세요.\n\n**Universal Mod Menu** = 오른쪽 아래 Paradox 아이콘.\n모서리 버튼은 즉시 이동합니다."
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "왼쪽 위 + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "오른쪽 위 + Universal (기본값)" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Universal Mod Menu만" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)), "▪ 단위 형식" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)), "**게임과 동일 (기본값)** = 게임 설정을 따릅니다.\n\n**미터법** = 미터.\n**미국식 단위** = 길이와 거리는 야드, 높이와 반경은 피트.\n\n패널의 U = 구역 셀당 8 m, 길이와 거리에만 적용." },
                { m_Settings.GetMeasurementSystemLocaleID("Game"), "게임과 동일 (기본)" },
                { m_Settings.GetMeasurementSystemLocaleID("Metric"), "미터법" },
                { m_Settings.GetMeasurementSystemLocaleID("Imperial"), "미국식 단위" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)), "▪ 현실적인 경사와 곡선" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)), "바닐라: 게임 기준만 사용.\n중국: 도시 도로, 고속도로; 여객·화물 혼용 철도 0.6%.\n독일: 도시·지방 도로, 아우토반; 간선 철도 1.25%, 300 m.\n인도: 지역 도로, 간선 및 고속도로; 광궤 철도 약 0.67%.\n일본: 좁은 도시 도로, 고속도로; 일반 철도 2.5%.\n미국: 국지·집산 도로, 고속도로; 일반 철도 2%.\n기본 명목 속도를 사용합니다. 건설 제한이 아닌 참고 사례입니다." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MountainRoads)), "산악 도로(미국)" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MountainRoads)), "국지·집산 도로는 9~17%(60 mph 이하), 고속도로는 5~6%(50~60 mph 구간). 색상 안내만 바뀌며 게임 제한은 그대로입니다." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)), "샌프란시스코 트램" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)), "J-Church 노선의 9% 경사를 트램 선로와 트램이 있는 도로에 적용합니다. 색상 안내만 바뀌며 게임 제한은 그대로입니다." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SanFranciscoCableCars)), "샌프란시스코 케이블카" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SanFranciscoCableCars)), "Powell-Hyde 노선의 21% 경사를 트램 선로와 트램이 있는 도로로 표현합니다. 9% 옵션보다 우선합니다. 색상 안내만 바뀌며 게임 제한은 그대로입니다." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SBahnSubways)), "S-Bahn 스타일 지하철" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SBahnSubways)), "화물·간선 철도가 아닌 가파른 도시 여객 노선을 위한 4% 참고값입니다. 색상 안내만 바뀌며 게임 제한은 그대로입니다." },
                { m_Settings.GetEngineeringProfileLocaleID("Adaptive"), "바닐라" },
                { m_Settings.GetEngineeringProfileLocaleID("USA"), "미국" },
                { m_Settings.GetEngineeringProfileLocaleID("Germany"), "독일" },
                { m_Settings.GetEngineeringProfileLocaleID("China"), "중국" },
                { m_Settings.GetEngineeringProfileLocaleID("Japan"), "일본" },
                { m_Settings.GetEngineeringProfileLocaleID("India"), "인도" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)), "▪ 패널 스타일" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)), "검은색 또는 게임과 같은 청회색 패널. 불투명도는 배경에만 적용됩니다." },
                { m_Settings.GetPanelStyleLocaleID("Black"), "미니멀 블랙 (기본)" },
                { m_Settings.GetPanelStyleLocaleID("BlueGray"), "게임의 청회색" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)), "▪ 패널 불투명도" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)), "배경만 변경하며 글자와 아이콘은 불투명하게 유지합니다." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)), "네트워크 경사 제한 기록" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)),
                    "로드된 도로, 길, 선로의 경사 제한을 CivilEngineer.log에 기록합니다.\n\n" +
                    "보고서는 현재 게임 제한과 로드된 에셋 제한을 설명합니다."
                },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenLog)), "로그 열기" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenLog)), "CivilEngineer.log를 엽니다. 없으면 Logs 폴더를 엽니다." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)), "▪ CIV 측정 정보에 비용 표시" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)),
                    "CIV 측정 정보 마지막 줄에 게임의 건설 비용을 표시합니다.\n\n" +
                    "기본값은 꺼짐. 떠 있는 라벨은 추가되지 않습니다."
                },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)), "▪ 패널 자동 표시" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)), "**켬(권장)** = 도로, 길, 선로를 그릴 때 열기.\n\n**끔** = 각도기 버튼 또는 패널 단축키로 열기.\n\n패널을 닫아도 스마트 라벨은 작동합니다.\n패널을 드래그해 이동할 수 있으며 위치는 자동 저장됩니다.\nX는 임시로 닫습니다. 자동 표시가 켜져 있으면 다음 도구 사용 시 다시 열립니다." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)), "스마트 라벨" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)), "도로, 길, 선로를 그릴 때 스마트 라벨을 전환합니다.\n\n배치를 개선하고 겹침을 줄입니다. 비용과 마우스 안내는 숨기고 측정값과 경고는 유지합니다.\n\n기본값 = L. 필요 없으면 단축키를 해제하세요." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "스마트 라벨" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)), "눈 아이콘, 라벨 표시/숨기기" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)), "기본값은 미설정. 원하는 키를 지정하세요.\n도로, 선로 등의 네트워크를 그릴 때 측정 라벨을 즉시 표시하거나 숨깁니다." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "눈 아이콘, 라벨 표시/숨기기" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)), "부드러운 복귀" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)), "그리기 라벨의 부드러운 복귀를 켜거나 끕니다. 스마트 라벨 필요.\n\n기본 단축키 없음.\n필요 없는 단축키는 해제할 수 있습니다." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleSmoothGlideActionName), "부드러운 복귀" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)), "측정 패널 열기/닫기" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "측정 패널 열기/닫기" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)), "측정 패널을 열거나 닫습니다.\n\n기본값 = Shift + L. 에디터에서도 사용 가능. 필요 없으면 해제하세요." },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.About), "정보" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutLinks), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.NameText)), "모드" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.NameText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.VersionText)), "버전" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.VersionText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenParadox)), "River-Mochi의 Paradox Mods" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenParadox)), "**제작자의 Paradox Mods 페이지를 엽니다.**" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kDebug), "Debug" },
            };
        }

        public void Unload() { }
    }
}
