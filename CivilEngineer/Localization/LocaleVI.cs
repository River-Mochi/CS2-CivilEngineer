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
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.KeyBindings), "Phím tắt" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kRealistic), "Hướng dẫn thực tế" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kPanel), "Bảng" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kKeyBindings), "Phím tắt" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.LauncherLocation)), "▪ Vị trí nút bảng" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.LauncherLocation)),
                    "Chọn góc trên + Universal Mod Menu hoặc chỉ menu.\n\n**Universal Mod Menu** = biểu tượng Paradox ở góc dưới phải.\nNút ở góc chuyển vị trí ngay lập tức."
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "Trên trái + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "Trên phải + Universal (mặc định)" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Chỉ Universal Mod Menu" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)), "▪ Định dạng đơn vị" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)), "**Theo trò chơi (mặc định)** = dùng cài đặt trò chơi.\n\n**Hệ mét** = mét.\n**Đơn vị Mỹ** = yard cho chiều dài và khoảng cách; foot cho độ cao và bán kính.\n\nU trong bảng = 8 m mỗi ô phân vùng, chỉ áp dụng cho chiều dài và khoảng cách." },
                { m_Settings.GetMeasurementSystemLocaleID("Game"), "Theo trò chơi (mặc định)" },
                { m_Settings.GetMeasurementSystemLocaleID("Metric"), "Hệ mét" },
                { m_Settings.GetMeasurementSystemLocaleID("Imperial"), "Đơn vị Mỹ" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)), "▪ Độ dốc và đường cong thực tế" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)), "Vanilla: chỉ dùng tham chiếu của game.\nTrung Quốc: đường đô thị, cao tốc; đường sắt hỗn hợp, 0,6%.\nĐức: đường đô thị/nông thôn, Autobahn; đường sắt chính tuyến, 1,25% và 300 m.\nẤn Độ: đường cấp huyện, quốc lộ, cao tốc; đường sắt khổ rộng, khoảng 0,67%.\nNhật Bản: đường đô thị hẹp, cao tốc; đường sắt thường, 2,5%.\nMỹ: đường địa phương/gom, cao tốc; đường sắt thường, 2%.\nDùng tốc độ danh định mặc định. Đây là ví dụ, không phải giới hạn xây dựng." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MountainRoads)), "Đường miền núi (Mỹ)" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MountainRoads)), "Dốc 9–17% trên đường địa phương/gom (đến 60 mph), 5–6% trên cao tốc (dải 50–60 mph). Chỉ đổi màu gợi ý; giới hạn game giữ nguyên." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)), "Xe điện San Francisco" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)), "Ví dụ dốc 9% tuyến J-Church cho đường ray xe điện và đường có ray xe điện. Chỉ đổi màu gợi ý; giới hạn game giữ nguyên." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SanFranciscoCableCars)), "Xe điện kéo cáp San Francisco" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SanFranciscoCableCars)), "Ví dụ dốc 21% tuyến Powell-Hyde. Dùng ray xe điện và đường có ray để mô phỏng; ưu tiên hơn tùy chọn 9%. Chỉ đổi màu gợi ý; giới hạn game giữ nguyên." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SBahnSubways)), "Tàu điện ngầm kiểu S-Bahn" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SBahnSubways)), "Ví dụ dốc 4% cho tuyến chở khách đô thị dốc, thay vì đường sắt hàng hóa/chính tuyến. Chỉ đổi màu gợi ý; giới hạn game giữ nguyên." },
                { m_Settings.GetEngineeringProfileLocaleID("Adaptive"), "Vanilla" },
                { m_Settings.GetEngineeringProfileLocaleID("USA"), "Mỹ" },
                { m_Settings.GetEngineeringProfileLocaleID("Germany"), "Đức" },
                { m_Settings.GetEngineeringProfileLocaleID("China"), "Trung Quốc" },
                { m_Settings.GetEngineeringProfileLocaleID("Japan"), "Nhật Bản" },
                { m_Settings.GetEngineeringProfileLocaleID("India"), "Ấn Độ" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)), "▪ Kiểu bảng" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)), "Bảng màu đen hoặc xanh xám. Độ mờ chỉ ảnh hưởng đến nền." },
                { m_Settings.GetPanelStyleLocaleID("Black"), "Đen tối giản (mặc định)" },
                { m_Settings.GetPanelStyleLocaleID("BlueGray"), "Xanh xám như trò chơi" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)), "▪ Độ đục của bảng" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)), "Chỉ đổi nền; chữ và biểu tượng vẫn rõ." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)), "Ghi giới hạn độ dốc" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)),
                    "Ghi giới hạn độ dốc của đường, lối đi và đường ray đã tải vào CivilEngineer.log.\n\n" +
                    "Báo cáo giải thích giới hạn hiện tại trong game và giới hạn tài sản đã tải."
                },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenLog)), "Mở log" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenLog)), "Mở CivilEngineer.log hoặc thư mục Logs nếu thiếu tệp." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)), "▪ Hiện chi phí trong CIV Số liệu" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)),
                    "Hiện chi phí xây dựng của game ở hàng cuối bảng CIV Số liệu.\n\n" +
                    "Mặc định tắt. Không thêm nhãn nổi."
                },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)), "▪ Tự hiện bảng" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)), "**Bật (khuyên dùng)** = Mở khi vẽ đường, lối đi hoặc đường ray.\n\n**Tắt** = Mở bằng nút thước đo góc hoặc phím tắt của bảng.\n\nNhãn thông minh vẫn hoạt động khi bảng đóng.\nKéo để di chuyển bảng; vị trí được lưu tự động.\nX đóng tạm thời. Nếu bật tự hiện, bảng mở lại khi dùng công cụ vẽ." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)), "Nhãn thông minh" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)), "Bật/tắt nhãn thông minh khi vẽ đường, lối đi hoặc đường ray.\n\nSắp xếp tốt hơn, ít chồng nhãn. Ẩn chi phí và gợi ý chuột; giữ số đo và cảnh báo.\n\nMặc định = L. Có thể bỏ phím tắt." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "Nhãn thông minh" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)), "Mắt, hiện/ẩn nhãn" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)), "Mặc định chưa gán phím. Chọn phím tùy thích.\nHiện hoặc ẩn ngay nhãn đo đạc khi vẽ mạng lưới (ví dụ: đường bộ, đường ray)." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "Mắt, hiện/ẩn nhãn" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)), "Trượt về" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)), "Bật/tắt chuyển động mượt khi nhãn trở về. Cần nhãn thông minh.\n\nMặc định chưa gán phím.\nCó thể bỏ phím tắt không cần thiết." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleSmoothGlideActionName), "Trượt về" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)), "Mở/đóng bảng kỹ thuật" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "Mở/đóng bảng kỹ thuật" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)), "Mở hoặc đóng bảng kỹ thuật.\n\nMặc định = Shift + L. Dùng được trong trình chỉnh sửa. Có thể bỏ phím tắt." },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.About), "Giới thiệu" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutLinks), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.NameText)), "Mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.NameText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.VersionText)), "Phiên bản" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.VersionText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenParadox)), "Paradox Mods của River-Mochi" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenParadox)), "**Mở trang Paradox Mods của tác giả.**" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kDebug), "Debug" },
            };
        }

        public void Unload() { }
    }
}
