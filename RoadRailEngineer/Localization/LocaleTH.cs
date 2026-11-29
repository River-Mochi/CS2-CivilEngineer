// <copyright file="LocaleTH.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// File: Localization/LocaleTH.cs
// Purpose: Thai (th-TH) strings for the Options Menu.
// Strings for the in-city cohtml panel live separately in L10n/lang/th-TH.json.

namespace RoadRailEngineer
{
    using System.Collections.Generic;
    using Colossal;

    public class LocaleTH : IDictionarySource
    {
        private readonly RoadRailEngineerSettings m_Settings;

        public LocaleTH(RoadRailEngineerSettings settings)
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
                { m_Settings.GetOptionTabLocaleID(RoadRailEngineerSettings.Actions), "การทำงาน" },
                { m_Settings.GetOptionTabLocaleID(RoadRailEngineerSettings.KeyBindings), "ปุ่มลัด" },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kPanel), "แผง" },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kKeyBindings), "ปุ่มลัด" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.LauncherLocation)), "▪ ตำแหน่งปุ่มแผง" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.LauncherLocation)),
                    "เลือกซ้ายบน ขวาบน หรือ Universal Mod Menu ปุ่มจะย้ายตำแหน่งทันทีเมื่อเปลี่ยนการตั้งค่านี้"
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "ซ้ายบน + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "ขวาบน + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Universal Mod Menu" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerMatchHC)), "แผงวัดถนน - สไตล์เกม" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerMatchHC)), "**ปิด (ค่าเริ่มต้น):** แผงสีดำแบบเรียบง่าย\n**เปิด:** แผงสีเทาอมฟ้าสไตล์เกม" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerPanelOpacity)), "ความทึบของแผงถนน" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerPanelOpacity)), "ปรับเฉพาะพื้นหลัง ตัวอักษรและไอคอนยังคงทึบ" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.DumpNetworkSlopeLimits)), "บันทึกขีดจำกัดความลาดชัน" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.DumpNetworkSlopeLimits)), "รายงานสำหรับการพัฒนา: ตรวจสอบถนน ทางเดิน และรางที่โหลดหนึ่งครั้ง บันทึกขีดจำกัดลงใน RoadRailEngineer.log" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerEnabled)), "เปิดแผงถนนอัตโนมัติ" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerEnabled)), "เปิดเมื่อวาดถนนหรือทางเดิน ปิดแล้วเปิดเองได้จากรูปเฟือง HC" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadAngleTooltipsBinding)), "ตัวกรองข้อความถนน" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadAngleTooltipsBinding)),
                    "ปุ่มลัดเพื่อลดข้อความขณะวาดถนนหรือทางเดินใหม่\n" +
                    "ซ่อนราคา วาง/ย้อนกลับ และโหมดเครื่องมือถนน\n" +
                    "ยังแสดงมุมและระยะทาง ความชันย้ายไปข้างเคอร์เซอร์เพื่อไม่ให้มุมบัง"
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "ตัวกรองข้อความถนน" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadLabelsBinding)), "แสดง/ซ่อนป้ายวัดถนน" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadLabelsBinding)), "สลับการแสดงค่าการวัดและคำแนะนำขณะวาดถนนหรือทางเดิน\nยังแสดงคำเตือนและสถานะ Anarchy ไม่กำหนดปุ่มเริ่มต้น" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "แสดง/ซ่อนป้ายวัดถนน" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.TogglePanelBinding)), "เปิด/ปิดแผงวัด" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "เปิด/ปิดแผงวัด" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.TogglePanelBinding)), "เปิด/ปิดแผงวัด (HC)" },
            };
        }

        public void Unload() { }
    }
}
