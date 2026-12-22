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

namespace CivilEngineer
{
    using System.Collections.Generic;
    using Colossal;

    public class LocaleTH : IDictionarySource
    {
        private readonly CivilEngineerSettings m_Settings;

        public LocaleTH(CivilEngineerSettings settings)
        {
            m_Settings = settings;
        }

        public IEnumerable<KeyValuePair<string, string>> ReadEntries(
            IList<IDictionaryEntryError> errors,
            Dictionary<string, int> indexCounts)
        {
            return new Dictionary<string, string>
            {
                { m_Settings.GetSettingsLocaleID(), "Civil Engineer (CIV) – เครื่องมือวิศวกรรมโยธา" },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.Actions), "การทำงาน" },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.KeyBindings), "ปุ่มลัด" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kRealistic), "แนวทางสมจริง" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kPanel), "แผง" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kKeyBindings), "ปุ่มลัด" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.LauncherLocation)), "▪ ตำแหน่งปุ่มแผง" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.LauncherLocation)),
                    "เลือกมุมบน + Universal Mod Menu หรือเฉพาะเมนู\n\n**Universal Mod Menu** = ไอคอน Paradox ที่มุมขวาล่าง\nปุ่มที่มุมจะย้ายตำแหน่งทันที"
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "ซ้ายบน + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "ขวาบน + Universal (ค่าเริ่มต้น)" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "เฉพาะ Universal Mod Menu" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)), "▪ รูปแบบหน่วย" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)), "**ตามเกม (ค่าเริ่มต้น)** = ใช้การตั้งค่าของเกม\n\n**เมตริก** = เมตร\n**หน่วยสหรัฐฯ** = หลา สำหรับความยาวและระยะทาง ฟุตสำหรับความสูงและรัศมี\n\nU ในแผง = 8 เมตรต่อช่องโซน ใช้กับความยาวและระยะทางเท่านั้น" },
                { m_Settings.GetMeasurementSystemLocaleID("Game"), "ตามเกม (ค่าเริ่มต้น)" },
                { m_Settings.GetMeasurementSystemLocaleID("Metric"), "เมตริก" },
                { m_Settings.GetMeasurementSystemLocaleID("Imperial"), "หน่วยสหรัฐฯ" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)), "▪ ความลาดชันและโค้งสมจริง" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)), "วานิลลาใช้ข้อจำกัดของเกม เลือกประเทศเพื่อดูค่าอ้างอิงสำหรับถนนและรถไฟทั่วไป ใช้ความเร็วปกติเริ่มต้นเป็นค่าประมาณของความเร็วออกแบบ โดยไม่นับการเปลี่ยนความเร็วภายหลัง คำเตือนของเกมไม่เปลี่ยนแปลง" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MountainRoads)), "ถนนภูเขา (สหรัฐฯ)" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MountainRoads)), "ใช้ค่าความชันถนนภูเขาของสหรัฐฯ และคงเกณฑ์โค้งของประเทศที่เลือก" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)), "รถรางซานฟรานซิสโก" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)), "ใช้ความชันอ้างอิง 9% สำหรับรางรถรางแยก" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SBahnSubways)), "รถไฟใต้ดินแบบ S-Bahn" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SBahnSubways)), "ใช้ความชันอ้างอิง 4% สำหรับรถไฟใต้ดิน" },
                { m_Settings.GetEngineeringProfileLocaleID("Adaptive"), "วานิลลา" },
                { m_Settings.GetEngineeringProfileLocaleID("USA"), "สหรัฐฯ" },
                { m_Settings.GetEngineeringProfileLocaleID("Germany"), "เยอรมนี" },
                { m_Settings.GetEngineeringProfileLocaleID("China"), "จีน" },
                { m_Settings.GetEngineeringProfileLocaleID("Japan"), "ญี่ปุ่น" },
                { m_Settings.GetEngineeringProfileLocaleID("India"), "อินเดีย" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)), "▪ รูปแบบแผง" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)), "เลือกแผงสีดำหรือน้ำเงินเทา ความทึบมีผลเฉพาะพื้นหลัง" },
                { m_Settings.GetPanelStyleLocaleID("Black"), "ดำเรียบ (ค่าเริ่มต้น)" },
                { m_Settings.GetPanelStyleLocaleID("BlueGray"), "น้ำเงินเทาแบบเกม" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)), "▪ ความทึบของแผง" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)), "ปรับเฉพาะพื้นหลัง ตัวอักษรและไอคอนยังคงทึบ" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)), "บันทึกขีดจำกัดความลาดชัน" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)),
                    "บันทึกขีดจำกัดความลาดชันของถนน ทางเดิน และรางที่โหลดลงใน CivilEngineer.log\n\n" +
                    "รายงานอธิบายขีดจำกัดปัจจุบันของเกมและของแอสเซ็ตที่โหลด"
                },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenLog)), "เปิดล็อก" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenLog)), "เปิด CivilEngineer.log หรือโฟลเดอร์ Logs หากไม่มีไฟล์" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)), "▪ แสดงราคาในCIV สถิติ" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)),
                    "แสดงราคาก่อสร้างจากเกมในแถวสุดท้ายของCIV สถิติ\n\n" +
                    "ค่าเริ่มต้นปิด ไม่เพิ่มป้ายลอย"
                },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)), "▪ แสดงแผงอัตโนมัติ" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)), "**เปิด (แนะนำ)** = เปิดขณะวาดถนน ทางเดิน หรือราง\n\n**ปิด** = เปิดด้วยปุ่มไม้โปรแทรกเตอร์หรือปุ่มลัดของแผง\n\nป้ายอัจฉริยะยังทำงานเมื่อปิดแผง\nลากเพื่อย้ายแผง ตำแหน่งจะบันทึกอัตโนมัติ\nX ปิดชั่วคราว หากเปิดแสดงอัตโนมัติ แผงจะเปิดอีกครั้งเมื่อใช้เครื่องมือวาด" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)), "ป้ายอัจฉริยะ" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)), "สลับป้ายอัจฉริยะขณะวาดถนน ทางเดิน หรือราง\n\nจัดตำแหน่งดีขึ้น ลดการซ้อนทับ ซ่อนราคาและคำแนะนำเมาส์ แต่คงค่าการวัดและคำเตือน\n\nค่าเริ่มต้น = L ลบปุ่มลัดได้หากไม่ต้องการ" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "ป้ายอัจฉริยะ" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)), "รูปตา แสดง/ซ่อนป้าย" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)), "ค่าเริ่มต้นไม่กำหนดปุ่มลัด เลือกปุ่มได้ตามต้องการ\nแสดงหรือซ่อนป้ายค่าการวัดทันทีขณะวาดเครือข่าย เช่น ถนนและราง" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "รูปตา แสดง/ซ่อนป้าย" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)), "เลื่อนกลับนุ่มนวล" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)), "เปิด/ปิดการเลื่อนกลับอย่างนุ่มนวลของป้าย ต้องเปิดป้ายอัจฉริยะ\n\nไม่มีปุ่มลัดเริ่มต้น\nลบปุ่มลัดที่ไม่ต้องการได้" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleSmoothGlideActionName), "เลื่อนกลับนุ่มนวล" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)), "เปิด/ปิดแผงวิศวกรรม" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "เปิด/ปิดแผงวิศวกรรม" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)), "เปิดหรือปิดแผงวิศวกรรม\n\nค่าเริ่มต้น = Shift + L ใช้ในตัวแก้ไขได้ ลบปุ่มลัดได้" },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.About), "เกี่ยวกับ" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutLinks), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.NameText)), "ม็อด" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.NameText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.VersionText)), "เวอร์ชัน" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.VersionText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenParadox)), "Paradox Mods ของ River-Mochi" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenParadox)), "**เปิดหน้า Paradox Mods ของผู้สร้าง**" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kDebug), "Debug" },
            };
        }

        public void Unload() { }
    }
}
