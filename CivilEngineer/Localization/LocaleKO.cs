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
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kDependency), "필수 모드" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MissingHCNotice)), "CIV를 사용하려면 <Hover Colors 설치>가 필요합니다.\n아래 버튼을 사용한 후 게임을 재시작하세요." },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MissingHCNotice)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.IncompatibleHCNotice)), "CIV를 사용하려면 <Hover Colors 업데이트>가 필요합니다.\n아래 버튼을 사용한 후 게임을 재시작하세요." },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.IncompatibleHCNotice)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenHoverColors)), "Hover Colors 받기" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenHoverColors)), "Paradox Mods에서 필수 모드를 엽니다." },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.KeyBindings), "키 설정" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kRealistic), "현실적인 설계 안내" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kSpecialCases), "특수 경사 기준" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kPanel), "패널" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kKeyBindings), "키 설정" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.LauncherLocation)), "▪ 패널 버튼 위치" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.LauncherLocation)),
                    "상단 모서리 + 범용 모드 메뉴 또는 메뉴만 선택합니다.\n" +
                    "\n" +
                    "**범용 모드 메뉴** = 오른쪽 아래의 Paradox 아이콘.\n" +
                    "모서리 버튼 위치가 즉시 바뀝니다."
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "왼쪽 위 + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "오른쪽 위 + Universal (기본값)" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Universal Mod Menu만" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)), "▪ 단위 형식" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)),
                    "**게임과 동일 (기본):** 게임의 단위 설정을 따릅니다.\n" +
                    "**미터법:** 미터.\n" +
                    "**미국식 단위:** 길이와 거리는 야드, 높이와 반경은 피트.\n" +
                    "\n" +
                    "도시 패널의 <U = 8 m>는 구역 셀 하나의 크기로, 길이와 거리에만 사용됩니다."
                },
                { m_Settings.GetMeasurementSystemLocaleID("Game"), "게임과 동일 (기본)" },
                { m_Settings.GetMeasurementSystemLocaleID("Metric"), "미터법" },
                { m_Settings.GetMeasurementSystemLocaleID("Imperial"), "미국식 단위" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)), "▪ 현실적인 경사와 곡선" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)),
                    "**경사와 최소 곡선 반경 Rmin**에 따라 안내 색상이 노란색 또는 빨간색으로 바뀝니다.\n" +
                    "- 건설 제한은 변경하지 않습니다.\n" +
                    "- Anarchy로 게임 경고를 끈 경우에도 유용합니다.\n" +
                    "- 아래 특수 경사 기준은 모든 국가 프로필과 함께 사용할 수 있습니다(바닐라 제외).\n" +
                    "\n" +
                    "**바닐라:** 빨간색은 게임의 과도한 경사 경고를 따릅니다.\n" +
                    "**미국:** 국지·집산 도로, 속도에 따른 고속도로 곡선; 일반 철도 <2%>.\n" +
                    "**중국:** 도시 도로, 현대식 고속도로; 여객·화물 혼용 철도 <0.6%>.\n" +
                    "**독일:** 도시·지방 도로, 아우토반; 간선 철도 <1.25%, Rmin 300 m>.\n" +
                    "**인도:** 지역 도로, 간선·고속도로; 광궤 철도 <약 0.67%>.\n" +
                    "**일본:** 좁은 도시 도로, 고속도로; 일반 철도 <2.5%>.\n" +
                    "\n" +
                    "**곡선 반경 Rmin** = 기본 명목 속도에 대한 최소 곡선 반경.\n" +
                    "대략적인 참고값이며 건설 제한이 아닙니다."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MountainRoads)), "산악 도로(미국)" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MountainRoads)),
                    "**산악 도로 참고값(미국)**\n" +
                    "- <국지·집산 도로: 9–17%> (60 mph 이하).\n" +
                    "- <고속도로: 5–6%> (50–60 mph 구간).\n\n" +
                    "▪ 모든 국가 프로필과 함께 사용 가능하며 바닐라에서는 적용되지 않습니다.\n" +
                    "\n" +
                    "▪ 안내 색상만 바뀌며 게임 제한은 그대로입니다."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)), "샌프란시스코 트램" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)),
                    "**J-Church 경사 사례:** <9%>.\n" +
                    "트램 선로와 트램이 있는 도로에 적용됩니다.\n" +
                    "샌프란시스코 옵션은 하나만 선택하세요.\n" +
                    "▪ 모든 국가 프로필과 함께 사용 가능하며 바닐라에서는 적용되지 않습니다.\n" +
                    "\n" +
                    "▪ 안내 색상만 바뀌며 게임 제한은 그대로입니다."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SanFranciscoCableCars)), "샌프란시스코 케이블카" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SanFranciscoCableCars)),
                    "**Powell-Hyde 경사 사례:** <21%>.\n" +
                    "트램 선로와 트램이 있는 도로로 케이블카를 표현합니다.\n" +
                    "샌프란시스코 옵션은 하나만 선택하세요.\n" +
                    "▪ 모든 국가 프로필과 함께 사용 가능하며 바닐라에서는 적용되지 않습니다.\n" +
                    "\n" +
                    "▪ 안내 색상만 바뀌며 게임 제한은 그대로입니다."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SBahnSubways)), "S-Bahn 스타일 지하철" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SBahnSubways)),
                    "**가파른 도시 여객 노선:** 경사 참고값 <4%>.\n" +
                    "지하철에 적용하며 화물·간선 철도에는 적용하지 않습니다.\n" +
                    "▪ 모든 국가 프로필과 함께 사용 가능하며 바닐라에서는 적용되지 않습니다.\n" +
                    "\n" +
                    "▪ 안내 색상만 바뀌며 게임 제한은 그대로입니다."
                },
                { m_Settings.GetEngineeringProfileLocaleID("Adaptive"), "바닐라" },
                { m_Settings.GetEngineeringProfileLocaleID("USA"), "미국" },
                { m_Settings.GetEngineeringProfileLocaleID("Germany"), "독일" },
                { m_Settings.GetEngineeringProfileLocaleID("China"), "중국" },
                { m_Settings.GetEngineeringProfileLocaleID("Japan"), "일본" },
                { m_Settings.GetEngineeringProfileLocaleID("India"), "인도" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)), "▪ 패널 스타일" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)),
                    "**미니멀 블랙** 또는 **게임의 청회색**을 선택합니다.\n" +
                    "불투명도는 배경에만 적용됩니다."
                },
                { m_Settings.GetPanelStyleLocaleID("Black"), "미니멀 블랙" },
                { m_Settings.GetPanelStyleLocaleID("BlueGray"), "게임의 청회색 (기본)" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)), "▪ 패널 불투명도" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)),
                    "**패널 배경**만 조정합니다.\n" +
                    "텍스트와 아이콘은 불투명하게 유지됩니다."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)), "네트워크 경사 제한 기록" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)),
                    "불러온 도로, 보행로 및 선로의 경사 제한을 <CivilEngineer.log>에 기록합니다.\n" +
                    "\n" +
                    "보고서는 현재 게임 제한과 불러온 에셋의 제한을 설명합니다."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenLog)), "로그 열기" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenLog)),
                    "<CivilEngineer.log>를 엽니다. 파일이 없으면 Logs 폴더를 엽니다."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)), "▪ CIV 측정 정보에 비용 표시" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)),
                    "**CIV 통계**의 마지막 행에 게임의 건설 비용을 표시합니다.\n" +
                    "\n" +
                    "<기본적으로 꺼짐>. 추가 플로팅 라벨은 없습니다."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)), "▪ 패널 자동 표시" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)),
                    "**켜짐 (권장):** 도로, 보행로 또는 선로를 그릴 때 엽니다.\n" +
                    "**꺼짐:** 각도기 버튼 또는 패널 단축키로 엽니다.\n" +
                    "\n" +
                    "- 패널을 닫아도 스마트 라벨은 작동합니다.\n" +
                    "- 드래그하여 이동하며 위치는 자동 저장됩니다.\n" +
                    "- X로 일시적으로 닫습니다. 자동 표시가 켜져 있으면 다음 그리기 도구에서 다시 열립니다."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)), "스마트 라벨" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)),
                    "도로, 보행로 또는 선로를 그릴 때 **스마트 라벨**을 전환합니다.\n" +
                    "- 더 나은 배치, 겹침 감소.\n" +
                    "- 비용과 마우스 힌트를 숨기고 측정값과 경고는 유지합니다.\n" +
                    "\n" +
                    "<기본적으로 미지정>. 원하는 단축키를 설정하세요."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "스마트 라벨" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)), "눈 아이콘, 라벨 표시/숨기기" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)),
                    "네트워크를 그릴 때 측정 라벨을 즉시 표시하거나 숨깁니다.\n" +
                    "\n" +
                    "<기본적으로 미지정>. 원하는 단축키를 설정하세요."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "눈 아이콘, 라벨 표시/숨기기" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)), "부드러운 복귀" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)),
                    "그리기 라벨의 **부드러운 복귀**를 전환합니다.\n" +
                    "스마트 라벨이 필요합니다.\n" +
                    "\n" +
                    "<기본적으로 미지정>. 불필요한 단축키는 해제하세요."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleSmoothGlideActionName), "부드러운 복귀" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)), "측정 패널 열기/닫기" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "측정 패널 열기/닫기" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)),
                    "엔지니어링 패널을 열거나 닫습니다.\n" +
                    "에디터에서도 유용합니다.\n" +
                    "\n" +
                    "기본: <Shift + L>. 필요 없으면 단축키를 해제하세요."
                },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.About), "정보" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutLinks), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.NameText)), "모드" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.NameText)), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.VersionText)), "버전" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.VersionText)), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenParadox)), "River-Mochi의 Paradox Mods" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenParadox)),
                    "**River-Mochi의 Paradox Mods** 페이지를 엽니다."
                },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kDebug), "Debug" },
            };
        }

        public void Unload() { }
    }
}
