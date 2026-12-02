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

namespace RoadRailEngineer
{
    using System.Collections.Generic;
    using Colossal;

    public class LocaleVI : IDictionarySource
    {
        private readonly RoadRailEngineerSettings m_Settings;

        public LocaleVI(RoadRailEngineerSettings settings)
        {
            m_Settings = settings;
        }

        public IEnumerable<KeyValuePair<string, string>> ReadEntries(
            IList<IDictionaryEntryError> errors,
            Dictionary<string, int> indexCounts)
        {
            return new Dictionary<string, string>
            {
                { m_Settings.GetSettingsLocaleID(), Mod.ModName },
                { m_Settings.GetOptionTabLocaleID(RoadRailEngineerSettings.Actions), "Thao tác" },
                { m_Settings.GetOptionTabLocaleID(RoadRailEngineerSettings.KeyBindings), "Phím tắt" },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kPanel), "Bảng" },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kKeyBindings), "Phím tắt" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.LauncherLocation)), "▪ Vị trí nút bảng" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.LauncherLocation)),
                    "Chọn góc trên + Universal Mod Menu hoặc chỉ menu.\n\n**Universal Mod Menu** = biểu tượng Paradox ở góc dưới phải.\nNút ở góc chuyển vị trí ngay lập tức."
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "Trên trái + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "Trên phải + Universal (mặc định)" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Chỉ Universal Mod Menu" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.MeasurementSystem)), "▪ Định dạng đơn vị" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.MeasurementSystem)), "**Theo trò chơi (mặc định)** = dùng cài đặt trò chơi.\n\n**Hệ mét** = mét.\n**Đơn vị Mỹ** = yard cho chiều dài và khoảng cách; foot cho độ cao và bán kính.\n\nU trong bảng = 8 m mỗi ô phân vùng, chỉ áp dụng cho chiều dài và khoảng cách." },
                { m_Settings.GetMeasurementSystemLocaleID("Game"), "Theo trò chơi (mặc định)" },
                { m_Settings.GetMeasurementSystemLocaleID("Metric"), "Hệ mét" },
                { m_Settings.GetMeasurementSystemLocaleID("Imperial"), "Đơn vị Mỹ" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerPanelStyle)), "▪ Kiểu bảng" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerPanelStyle)), "Bảng màu đen hoặc xanh xám. Độ mờ chỉ ảnh hưởng đến nền." },
                { m_Settings.GetPanelStyleLocaleID("Black"), "Đen tối giản (mặc định)" },
                { m_Settings.GetPanelStyleLocaleID("BlueGray"), "Xanh xám như trò chơi" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerPanelOpacity)), "▪ Độ đục của bảng" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerPanelOpacity)), "Chỉ đổi nền; chữ và biểu tượng vẫn rõ." },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.DumpNetworkSlopeLimits)), "Ghi giới hạn độ dốc" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.DumpNetworkSlopeLimits)), "Báo cáo phát triển: quét một lần các đường, lối đi và đường ray đã tải. Ghi giới hạn vào RoadRailEngineer.log." },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerEnabled)), "▪ Tự hiện bảng" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerEnabled)), "**Bật (khuyên dùng)** = Mở khi vẽ đường, lối đi hoặc đường ray.\n\n**Tắt** = Mở bằng nút thước đo góc hoặc phím tắt của bảng.\n\nNhãn thông minh vẫn hoạt động khi bảng đóng.\nKéo để di chuyển bảng; vị trí được lưu tự động.\nX đóng tạm thời. Nếu bật tự hiện, bảng mở lại khi dùng công cụ vẽ." },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadAngleTooltipsBinding)), "Nhãn thông minh" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadAngleTooltipsBinding)), "Bật/tắt nhãn thông minh khi vẽ đường, lối đi hoặc đường ray.\n\nSắp xếp tốt hơn, ít chồng nhãn. Ẩn chi phí và gợi ý chuột; giữ số đo và cảnh báo.\n\nMặc định = L. Có thể bỏ phím tắt." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "Nhãn thông minh" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadLabelsBinding)), "Hiện/ẩn nhãn khi vẽ (mắt)" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadLabelsBinding)), "Hiện/ẩn số đo khi vẽ đường, lối đi hoặc đường ray.\n\nMặc định chưa gán phím." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "Hiện/ẩn nhãn khi vẽ (mắt)" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.TogglePanelBinding)), "Mở/đóng bảng kỹ thuật" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "Mở/đóng bảng kỹ thuật" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.TogglePanelBinding)), "Mở hoặc đóng bảng kỹ thuật.\n\nMặc định = Shift + L. Dùng được trong trình chỉnh sửa. Có thể bỏ phím tắt." },
                { m_Settings.GetOptionTabLocaleID(RoadRailEngineerSettings.About), "Giới thiệu" },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kAboutLinks), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.NameText)), "Mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.NameText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.VersionText)), "Phiên bản" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.VersionText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.OpenParadox)), "Paradox Mods của River-Mochi" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.OpenParadox)), "**Mở trang Paradox Mods của tác giả.**" },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kDebug), "Debug" },
            };
        }

        public void Unload() { }
    }
}
