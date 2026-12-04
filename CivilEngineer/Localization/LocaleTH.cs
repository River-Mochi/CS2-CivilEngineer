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

namespace EngineerToolkit
{
    using System.Collections.Generic;
    using Colossal;

    public class LocaleTH : IDictionarySource
    {
        private readonly EngineerToolkitSettings m_Settings;

        public LocaleTH(EngineerToolkitSettings settings)
        {
            m_Settings = settings;
        }

        public IEnumerable<KeyValuePair<string, string>> ReadEntries(
            IList<IDictionaryEntryError> errors,
            Dictionary<string, int> indexCounts)
        {
            return new Dictionary<string, string>
            {
                { m_Settings.GetSettingsLocaleID(), Mod.ModName + " (เครื่องมือวิศวกรรม)" },
                { m_Settings.GetOptionTabLocaleID(EngineerToolkitSettings.Actions), "การทำงาน" },
                { m_Settings.GetOptionTabLocaleID(EngineerToolkitSettings.KeyBindings), "ปุ่มลัด" },
                { m_Settings.GetOptionGroupLocaleID(EngineerToolkitSettings.kPanel), "แผง" },
                { m_Settings.GetOptionGroupLocaleID(EngineerToolkitSettings.kKeyBindings), "ปุ่มลัด" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.LauncherLocation)), "▪ ตำแหน่งปุ่มแผง" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.LauncherLocation)),
                    "เลือกมุมบน + Universal Mod Menu หรือเฉพาะเมนู\n\n**Universal Mod Menu** = ไอคอน Paradox ที่มุมขวาล่าง\nปุ่มที่มุมจะย้ายตำแหน่งทันที"
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "ซ้ายบน + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "ขวาบน + Universal (ค่าเริ่มต้น)" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "เฉพาะ Universal Mod Menu" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.MeasurementSystem)), "▪ รูปแบบหน่วย" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.MeasurementSystem)), "**ตามเกม (ค่าเริ่มต้น)** = ใช้การตั้งค่าของเกม\n\n**เมตริก** = เมตร\n**หน่วยสหรัฐฯ** = หลา สำหรับความยาวและระยะทาง ฟุตสำหรับความสูงและรัศมี\n\nU ในแผง = 8 เมตรต่อช่องโซน ใช้กับความยาวและระยะทางเท่านั้น" },
                { m_Settings.GetMeasurementSystemLocaleID("Game"), "ตามเกม (ค่าเริ่มต้น)" },
                { m_Settings.GetMeasurementSystemLocaleID("Metric"), "เมตริก" },
                { m_Settings.GetMeasurementSystemLocaleID("Imperial"), "หน่วยสหรัฐฯ" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.RoadEngineerPanelStyle)), "▪ รูปแบบแผง" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.RoadEngineerPanelStyle)), "เลือกแผงสีดำหรือน้ำเงินเทา ความทึบมีผลเฉพาะพื้นหลัง" },
                { m_Settings.GetPanelStyleLocaleID("Black"), "ดำเรียบ (ค่าเริ่มต้น)" },
                { m_Settings.GetPanelStyleLocaleID("BlueGray"), "น้ำเงินเทาแบบเกม" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.RoadEngineerPanelOpacity)), "▪ ความทึบของแผง" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.RoadEngineerPanelOpacity)), "ปรับเฉพาะพื้นหลัง ตัวอักษรและไอคอนยังคงทึบ" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.DumpNetworkSlopeLimits)), "บันทึกขีดจำกัดความลาดชัน" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.DumpNetworkSlopeLimits)), "รายงานสำหรับการพัฒนา: ตรวจสอบถนน ทางเดิน และรางที่โหลดหนึ่งครั้ง บันทึกขีดจำกัดลงใน EngineerToolkit.log" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.RoadEngineerEnabled)), "▪ แสดงแผงอัตโนมัติ" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.RoadEngineerEnabled)), "**เปิด (แนะนำ)** = เปิดขณะวาดถนน ทางเดิน หรือราง\n\n**ปิด** = เปิดด้วยปุ่มไม้โปรแทรกเตอร์หรือปุ่มลัดของแผง\n\nป้ายอัจฉริยะยังทำงานเมื่อปิดแผง\nลากเพื่อย้ายแผง ตำแหน่งจะบันทึกอัตโนมัติ\nX ปิดชั่วคราว หากเปิดแสดงอัตโนมัติ แผงจะเปิดอีกครั้งเมื่อใช้เครื่องมือวาด" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.ToggleRoadAngleTooltipsBinding)), "ป้ายอัจฉริยะ" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.ToggleRoadAngleTooltipsBinding)), "สลับป้ายอัจฉริยะขณะวาดถนน ทางเดิน หรือราง\n\nจัดตำแหน่งดีขึ้น ลดการซ้อนทับ ซ่อนราคาและคำแนะนำเมาส์ แต่คงค่าการวัดและคำเตือน\n\nค่าเริ่มต้น = L ลบปุ่มลัดได้หากไม่ต้องการ" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "ป้ายอัจฉริยะ" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.ToggleRoadLabelsBinding)), "แสดง/ซ่อนป้ายขณะวาด (รูปตา)" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.ToggleRoadLabelsBinding)), "แสดงหรือซ่อนค่าการวัดขณะวาดถนน ทางเดิน หรือราง\n\nไม่มีปุ่มลัดเริ่มต้น" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "แสดง/ซ่อนป้ายขณะวาด (รูปตา)" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.ToggleSmoothGlideBinding)), "เลื่อนกลับนุ่มนวล" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.ToggleSmoothGlideBinding)), "เปิด/ปิดการเลื่อนกลับอย่างนุ่มนวลของป้าย ต้องเปิดป้ายอัจฉริยะ\n\nไม่มีปุ่มลัดเริ่มต้น" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleSmoothGlideActionName), "เลื่อนกลับนุ่มนวล" },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.TogglePanelBinding)), "เปิด/ปิดแผงวิศวกรรม" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "เปิด/ปิดแผงวิศวกรรม" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.TogglePanelBinding)), "เปิดหรือปิดแผงวิศวกรรม\n\nค่าเริ่มต้น = Shift + L ใช้ในตัวแก้ไขได้ ลบปุ่มลัดได้" },
                { m_Settings.GetOptionTabLocaleID(EngineerToolkitSettings.About), "เกี่ยวกับ" },
                { m_Settings.GetOptionGroupLocaleID(EngineerToolkitSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(EngineerToolkitSettings.kAboutLinks), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.NameText)), "ม็อด" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.NameText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.VersionText)), "เวอร์ชัน" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.VersionText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(EngineerToolkitSettings.OpenParadox)), "Paradox Mods ของ River-Mochi" },
                { m_Settings.GetOptionDescLocaleID(nameof(EngineerToolkitSettings.OpenParadox)), "**เปิดหน้า Paradox Mods ของผู้สร้าง**" },
                { m_Settings.GetOptionGroupLocaleID(EngineerToolkitSettings.kDebug), "Debug" },
            };
        }

        public void Unload() { }
    }
}
