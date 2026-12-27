// <copyright file="LocaleVI.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// File: Localization/LocaleVI.cs
// Purpose: Vietnamese (vi-VN) strings for the Options Menu.
// Strings for the in-city cohtml panel live separately in L10n/lang/vi-VN.json.

namespace CivilEngineer
{
    using System.Collections.Generic;
    using Colossal;

    public class LocaleVI : IDictionarySource
    {
        private readonly CivilEngineerSettings m_Settings;

        public LocaleVI(CivilEngineerSettings settings)
        {
            m_Settings = settings;
        }

        public IEnumerable<KeyValuePair<string, string>> ReadEntries(
            IList<IDictionaryEntryError> errors,
            Dictionary<string, int> indexCounts)
        {
            return new Dictionary<string, string>
            {
                { m_Settings.GetSettingsLocaleID(), "Civil Engineer (CIV) – Kỹ thuật xây dựng" },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.Actions), "Thao tác" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kDependency), "Mod bắt buộc" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MissingHCNotice)), "<Cài đặt Hover Colors> để dùng CIV.\nDùng nút bên dưới rồi khởi động lại trò chơi." },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MissingHCNotice)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.IncompatibleHCNotice)), "<Cập nhật Hover Colors> để dùng CIV.\nDùng nút bên dưới rồi khởi động lại trò chơi." },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.IncompatibleHCNotice)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenHoverColors)), "Tải Hover Colors" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenHoverColors)), "Mở mod bắt buộc trên Paradox Mods." },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.KeyBindings), "Phím tắt" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kRealistic), "Hướng dẫn thực tế" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kSpecialCases), "Độ dốc đặc biệt" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kPanel), "Bảng" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kKeyBindings), "Phím tắt" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.LauncherLocation)), "▪ Vị trí nút bảng" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.LauncherLocation)),
                    "Chọn góc trên + menu mod chung hoặc chỉ dùng menu.\n" +
                    "\n" +
                    "**Menu mod chung** = biểu tượng Paradox ở góc dưới bên phải.\n" +
                    "Nút ở góc sẽ chuyển vị trí ngay lập tức."
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "Trên trái + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "Trên phải + Universal (mặc định)" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Chỉ Universal Mod Menu" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)), "▪ Định dạng đơn vị" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)),
                    "**Theo trò chơi (mặc định):** Dùng thiết lập đơn vị của trò chơi.\n" +
                    "**Hệ mét:** Mét.\n" +
                    "**Đơn vị Mỹ:** Yard cho chiều dài và khoảng cách; feet cho chiều cao và bán kính.\n" +
                    "\n" +
                    "Trong bảng ở thành phố, <U = 8 m> mỗi ô phân vùng, chỉ dùng cho chiều dài và khoảng cách."
                },
                { m_Settings.GetMeasurementSystemLocaleID("Game"), "Theo trò chơi (mặc định)" },
                { m_Settings.GetMeasurementSystemLocaleID("Metric"), "Hệ mét" },
                { m_Settings.GetMeasurementSystemLocaleID("Imperial"), "Đơn vị Mỹ" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)), "▪ Độ dốc và đường cong thực tế" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)),
                    "Màu cảnh báo chuyển sang vàng hoặc đỏ cho **độ dốc và bán kính cong tối thiểu Rmin**.\n" +
                    "- Không thay đổi giới hạn xây dựng.\n" +
                    "- Hữu ích khi dùng Anarchy và tắt cảnh báo mặc định của game.\n" +
                    "- Các độ dốc đặc biệt bên dưới dùng được với mọi hồ sơ quốc gia, trừ Vanilla.\n" +
                    "\n" +
                    "**Vanilla:** Màu đỏ theo cảnh báo độ dốc quá lớn của game.\n" +
                    "**Mỹ:** Đường địa phương/đường gom, đường cong cao tốc theo tốc độ; đường sắt thường <2%>.\n" +
                    "**Trung Quốc:** Đường đô thị, cao tốc hiện đại; đường sắt hỗn hợp <0,6%>.\n" +
                    "**Đức:** Đường đô thị/nông thôn, Autobahn; đường sắt chính tuyến <1,25%, Rmin 300 m>.\n" +
                    "**Ấn Độ:** Đường cấp huyện, quốc lộ, cao tốc; đường sắt khổ rộng <khoảng 0,67%>.\n" +
                    "**Nhật Bản:** Đường đô thị hẹp, cao tốc; đường sắt thường <2,5%>.\n" +
                    "\n" +
                    "**Bán kính cong Rmin** = bán kính cong tối thiểu ở tốc độ danh định mặc định.\n" +
                    "Đây là giá trị tham chiếu gần đúng, không phải giới hạn xây dựng."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MountainRoads)), "Đường miền núi (Mỹ)" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MountainRoads)),
                    "**Tham chiếu đường miền núi (Mỹ)**\n" +
                    "- <Đường địa phương/gom: 9–17%> (đến 60 mph).\n" +
                    "- <Cao tốc: 5–6%> (dải 50–60 mph).\n\n" +
                    "▪ Dùng được với mọi hồ sơ quốc gia; không áp dụng trong Vanilla.\n" +
                    "\n" +
                    "▪ Chỉ đổi màu cảnh báo; giới hạn game giữ nguyên."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)), "Xe điện San Francisco" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)),
                    "**Ví dụ độ dốc tuyến J-Church:** <9%>.\n" +
                    "Áp dụng cho ray xe điện và đường có ray xe điện.\n" +
                    "Chỉ chọn một tùy chọn San Francisco.\n" +
                    "▪ Dùng được với mọi hồ sơ quốc gia; không áp dụng trong Vanilla.\n" +
                    "\n" +
                    "▪ Chỉ đổi màu cảnh báo; giới hạn game giữ nguyên."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SanFranciscoCableCars)), "Xe điện kéo cáp San Francisco" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SanFranciscoCableCars)),
                    "**Ví dụ độ dốc tuyến Powell-Hyde:** <21%>.\n" +
                    "Dùng ray xe điện và đường có ray để mô phỏng xe điện kéo cáp.\n" +
                    "Chỉ chọn một tùy chọn San Francisco.\n" +
                    "▪ Dùng được với mọi hồ sơ quốc gia; không áp dụng trong Vanilla.\n" +
                    "\n" +
                    "▪ Chỉ đổi màu cảnh báo; giới hạn game giữ nguyên."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SBahnSubways)), "Tàu điện ngầm kiểu S-Bahn" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SBahnSubways)),
                    "**Tuyến chở khách đô thị dốc:** độ dốc tham chiếu <4%>.\n" +
                    "Áp dụng cho tàu điện ngầm, không phải đường sắt hàng hóa hay chính tuyến.\n" +
                    "▪ Dùng được với mọi hồ sơ quốc gia; không áp dụng trong Vanilla.\n" +
                    "\n" +
                    "▪ Chỉ đổi màu cảnh báo; giới hạn game giữ nguyên."
                },
                { m_Settings.GetEngineeringProfileLocaleID("Adaptive"), "Vanilla" },
                { m_Settings.GetEngineeringProfileLocaleID("USA"), "Mỹ" },
                { m_Settings.GetEngineeringProfileLocaleID("Germany"), "Đức" },
                { m_Settings.GetEngineeringProfileLocaleID("China"), "Trung Quốc" },
                { m_Settings.GetEngineeringProfileLocaleID("Japan"), "Nhật Bản" },
                { m_Settings.GetEngineeringProfileLocaleID("India"), "Ấn Độ" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)), "▪ Kiểu bảng" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)),
                    "Chọn **Đen tối giản** hoặc **Xanh xám như trò chơi**.\n" +
                    "Độ đục chỉ thay đổi nền."
                },
                { m_Settings.GetPanelStyleLocaleID("Black"), "Đen tối giản" },
                { m_Settings.GetPanelStyleLocaleID("BlueGray"), "Xanh xám như trò chơi (mặc định)" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)), "▪ Độ đục của bảng" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)),
                    "Chỉ chỉnh **nền bảng**.\n" +
                    "Chữ và biểu tượng vẫn đục."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)), "Ghi giới hạn độ dốc" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)),
                    "Ghi giới hạn độ dốc của đường, lối đi và ray đã tải vào <CivilEngineer.log>.\n" +
                    "\n" +
                    "Báo cáo giải thích giới hạn hiện tại của game và của tài nguyên đã tải."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenLog)), "Mở log" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenLog)),
                    "Mở <CivilEngineer.log> hoặc thư mục Logs nếu không có tệp."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)), "▪ Hiện chi phí trong CIV Số liệu" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)),
                    "Hiện chi phí xây dựng của game ở hàng cuối **thống kê CIV**.\n" +
                    "\n" +
                    "<Mặc định tắt>. Không thêm nhãn nổi."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)), "▪ Tự hiện bảng" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)),
                    "**Bật (khuyên dùng):** Mở khi vẽ đường, lối đi hoặc ray.\n" +
                    "**Tắt:** Mở bằng nút thước đo góc hoặc phím tắt bảng.\n" +
                    "\n" +
                    "- Nhãn thông minh vẫn hoạt động khi đóng bảng.\n" +
                    "- Kéo để di chuyển; vị trí được lưu tự động.\n" +
                    "- X đóng tạm thời. Khi bật tự động hiện, bảng mở lại khi vào công cụ vẽ lần sau."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)), "Nhãn thông minh" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)),
                    "Bật/tắt **Nhãn thông minh** khi vẽ đường, lối đi hoặc ray.\n" +
                    "- Bố trí tốt hơn, ít chồng lấn.\n" +
                    "- Ẩn chi phí và gợi ý chuột; giữ số đo và cảnh báo.\n" +
                    "\n" +
                    "<Mặc định chưa gán>. Chọn phím tắt riêng."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "Nhãn thông minh" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)), "Mắt, hiện/ẩn nhãn" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)),
                    "Hiện hoặc ẩn ngay nhãn đo khi vẽ mạng lưới.\n" +
                    "\n" +
                    "<Mặc định chưa gán>. Chọn phím tắt riêng."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "Mắt, hiện/ẩn nhãn" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)), "Trượt về" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)),
                    "Bật/tắt **Trượt về** cho nhãn khi vẽ.\n" +
                    "Cần nhãn thông minh.\n" +
                    "\n" +
                    "<Mặc định chưa gán>. Xóa phím tắt không cần thiết."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleSmoothGlideActionName), "Trượt về" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)), "Mở/đóng bảng kỹ thuật" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "Mở/đóng bảng kỹ thuật" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)),
                    "Mở hoặc đóng bảng kỹ thuật.\n" +
                    "Hữu ích trong trình chỉnh sửa.\n" +
                    "\n" +
                    "Mặc định: <Shift + L>. Xóa phím tắt nếu không cần."
                },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.About), "Giới thiệu" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutLinks), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.NameText)), "Mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.NameText)), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.VersionText)), "Phiên bản" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.VersionText)), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenParadox)), "Paradox Mods của River-Mochi" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenParadox)),
                    "Mở trang **Paradox Mods của River-Mochi**."
                },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kDebug), "Debug" },
            };
        }

        public void Unload() { }
    }
}
