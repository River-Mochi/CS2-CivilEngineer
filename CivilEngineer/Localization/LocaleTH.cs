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
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kDependency), "ม็อดที่จำเป็น" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MissingHCNotice)), "<ติดตั้ง Hover Colors> เพื่อใช้ CIV\nใช้ปุ่มด้านล่างแล้วเริ่มเกมใหม่" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MissingHCNotice)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.IncompatibleHCNotice)), "<อัปเดต Hover Colors> เพื่อใช้ CIV\nใช้ปุ่มด้านล่างแล้วเริ่มเกมใหม่" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.IncompatibleHCNotice)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenHoverColors)), "รับ Hover Colors" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenHoverColors)), "เปิดม็อดที่จำเป็นใน Paradox Mods" },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.KeyBindings), "ปุ่มลัด" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kRealistic), "แนวทางสมจริง" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kSpecialCases), "เกณฑ์ความชันพิเศษ" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kPanel), "แผง" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kKeyBindings), "ปุ่มลัด" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.LauncherLocation)), "▪ ตำแหน่งปุ่มแผง" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.LauncherLocation)),
                    "เลือกมุมด้านบนพร้อมเมนูม็อดสากล หรือใช้เฉพาะเมนู\n" +
                    "\n" +
                    "**เมนูม็อดสากล** = ไอคอน Paradox ที่มุมล่างขวา\n" +
                    "ปุ่มที่มุมจะย้ายตำแหน่งทันที"
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "ซ้ายบน + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "ขวาบน + Universal (ค่าเริ่มต้น)" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "เฉพาะ Universal Mod Menu" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)), "▪ รูปแบบหน่วย" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)),
                    "**ตามเกม (ค่าเริ่มต้น):** ใช้หน่วยตามการตั้งค่าของเกม\n" +
                    "**เมตริก:** เมตร\n" +
                    "**หน่วยสหรัฐฯ:** หลาใช้กับความยาวและระยะทาง ฟุตใช้กับความสูงและรัศมี\n" +
                    "\n" +
                    "ในแผงเมือง <U = 8 m> ต่อช่องเขต ใช้เฉพาะความยาวและระยะทาง"
                },
                { m_Settings.GetMeasurementSystemLocaleID("Game"), "ตามเกม (ค่าเริ่มต้น)" },
                { m_Settings.GetMeasurementSystemLocaleID("Metric"), "เมตริก" },
                { m_Settings.GetMeasurementSystemLocaleID("Imperial"), "หน่วยสหรัฐฯ" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)), "▪ ความลาดชันและโค้งสมจริง" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)),
                    "สีเตือนเปลี่ยนเป็นเหลืองหรือแดงสำหรับ **ความชันและรัศมีโค้งต่ำสุด Rmin**\n" +
                    "- ไม่เปลี่ยนขีดจำกัดการก่อสร้าง\n" +
                    "- มีประโยชน์เมื่อใช้ Anarchy และปิดคำเตือนของเกม\n" +
                    "- เกณฑ์ความชันพิเศษด้านล่างใช้ร่วมกับโปรไฟล์ทุกประเทศได้ ยกเว้น วานิลลา\n" +
                    "\n" +
                    "**วานิลลา:** สีแดงอิงตามคำเตือนความชันเกินของเกม\n" +
                    "**สหรัฐฯ:** ถนนท้องถิ่น/ถนนรวมการจราจร โค้งทางด่วนตามความเร็ว รถไฟทั่วไป <2%>\n" +
                    "**จีน:** ถนนในเมือง ทางหลวงสมัยใหม่ รถไฟโดยสารและสินค้า <0.6%>\n" +
                    "**เยอรมนี:** ถนนในเมือง/ชนบท ออโตบาห์น รถไฟสายหลัก <1.25%, Rmin 300 m>\n" +
                    "**อินเดีย:** ถนนระดับเขต ทางหลวง ทางด่วน รถไฟรางกว้าง <ประมาณ 0.67%>\n" +
                    "**ญี่ปุ่น:** ถนนในเมืองแคบ ทางหลวง รถไฟทั่วไป <2.5%>\n" +
                    "\n" +
                    "**รัศมีโค้ง Rmin** = รัศมีโค้งต่ำสุดสำหรับความเร็วพิกัดเริ่มต้น\n" +
                    "เป็นค่าอ้างอิงโดยประมาณ ไม่ใช่ขีดจำกัดการก่อสร้าง"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MountainRoads)), "ถนนภูเขา (สหรัฐฯ)" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MountainRoads)),
                    "**ค่าอ้างอิงถนนภูเขา (สหรัฐฯ)**\n" +
                    "- <ถนนท้องถิ่น/ถนนรวมการจราจร: 9–17%> (ไม่เกิน 60 mph)\n" +
                    "- <ทางหลวง: 5–6%> (ช่วง 50–60 mph)\n\n" +
                    "▪ ใช้ร่วมกับโปรไฟล์ทุกประเทศได้ แต่ไม่มีผลในวานิลลา\n" +
                    "\n" +
                    "▪ เปลี่ยนเพียงสีเตือน ขีดจำกัดของเกมไม่เปลี่ยน"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)), "รถรางซานฟรานซิสโก" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)),
                    "**ตัวอย่างความชันสาย J-Church:** <9%>\n" +
                    "ใช้กับรางรถรางและถนนที่มีรางรถราง\n" +
                    "เลือกตัวเลือกซานฟรานซิสโกได้เพียงหนึ่งแบบ\n" +
                    "▪ ใช้ร่วมกับโปรไฟล์ทุกประเทศได้ แต่ไม่มีผลในวานิลลา\n" +
                    "\n" +
                    "▪ เปลี่ยนเพียงสีเตือน ขีดจำกัดของเกมไม่เปลี่ยน"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SanFranciscoCableCars)), "รถรางลากสายเคเบิลซานฟรานซิสโก" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SanFranciscoCableCars)),
                    "**ตัวอย่างความชันสาย Powell-Hyde:** <21%>\n" +
                    "ใช้รางรถรางและถนนที่มีรางเพื่อจำลองรถรางลากสายเคเบิล\n" +
                    "เลือกตัวเลือกซานฟรานซิสโกได้เพียงหนึ่งแบบ\n" +
                    "▪ ใช้ร่วมกับโปรไฟล์ทุกประเทศได้ แต่ไม่มีผลในวานิลลา\n" +
                    "\n" +
                    "▪ เปลี่ยนเพียงสีเตือน ขีดจำกัดของเกมไม่เปลี่ยน"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SBahnSubways)), "รถไฟใต้ดินแบบ S-Bahn" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SBahnSubways)),
                    "**เส้นทางผู้โดยสารในเมืองที่ลาดชัน:** ความชันอ้างอิง <4%>\n" +
                    "ใช้กับรถไฟใต้ดิน ไม่ใช่รถไฟสินค้าหรือสายหลัก\n" +
                    "▪ ใช้ร่วมกับโปรไฟล์ทุกประเทศได้ แต่ไม่มีผลในวานิลลา\n" +
                    "\n" +
                    "▪ เปลี่ยนเพียงสีเตือน ขีดจำกัดของเกมไม่เปลี่ยน"
                },
                { m_Settings.GetEngineeringProfileLocaleID("Adaptive"), "วานิลลา" },
                { m_Settings.GetEngineeringProfileLocaleID("USA"), "สหรัฐฯ" },
                { m_Settings.GetEngineeringProfileLocaleID("Germany"), "เยอรมนี" },
                { m_Settings.GetEngineeringProfileLocaleID("China"), "จีน" },
                { m_Settings.GetEngineeringProfileLocaleID("Japan"), "ญี่ปุ่น" },
                { m_Settings.GetEngineeringProfileLocaleID("India"), "อินเดีย" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)), "▪ รูปแบบแผง" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)),
                    "เลือก **ดำเรียบ** หรือ **น้ำเงินเทาแบบเกม**\n" +
                    "ความทึบเปลี่ยนเฉพาะพื้นหลัง"
                },
                { m_Settings.GetPanelStyleLocaleID("Black"), "ดำเรียบ" },
                { m_Settings.GetPanelStyleLocaleID("BlueGray"), "น้ำเงินเทาแบบเกม (ค่าเริ่มต้น)" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)), "▪ ความทึบของแผง" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)),
                    "ปรับเฉพาะ **พื้นหลังแผง**\n" +
                    "ข้อความและไอคอนยังคงทึบ"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)), "บันทึกขีดจำกัดความลาดชัน" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)),
                    "บันทึกขีดจำกัดความชันของถนน ทางเดิน และรางที่โหลดไว้ใน <CivilEngineer.log>\n" +
                    "\n" +
                    "รายงานอธิบายขีดจำกัดปัจจุบันของเกมและของแอสเซ็ตที่โหลด"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenLog)), "เปิดล็อก" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenLog)),
                    "เปิด <CivilEngineer.log> หรือโฟลเดอร์ Logs หากไม่มีไฟล์"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)), "▪ แสดงราคาในCIV สถิติ" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)),
                    "แสดงค่าก่อสร้างของเกมในแถวสุดท้ายของ **สถิติ CIV**\n" +
                    "\n" +
                    "<ปิดตามค่าเริ่มต้น> ไม่มีป้ายลอยเพิ่มเติม"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)), "▪ แสดงแผงอัตโนมัติ" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)),
                    "**เปิด (แนะนำ):** เปิดขณะวาดถนน ทางเดิน หรือราง\n" +
                    "**ปิด:** เปิดด้วยปุ่มไม้โปรแทรกเตอร์หรือปุ่มลัดของแผง\n" +
                    "\n" +
                    "- ป้ายอัจฉริยะทำงานแม้ปิดแผง\n" +
                    "- ลากเพื่อย้าย ตำแหน่งจะบันทึกอัตโนมัติ\n" +
                    "- X ปิดชั่วคราว หากเปิดแสดงอัตโนมัติ แผงจะกลับมาเมื่อเข้าเครื่องมือวาดครั้งถัดไป"
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)), "ป้ายอัจฉริยะ" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)),
                    "สลับ **ป้ายอัจฉริยะ** ขณะวาดถนน ทางเดิน หรือราง\n" +
                    "- จัดวางดีขึ้น ลดการซ้อนทับ\n" +
                    "- ซ่อนค่าก่อสร้างและคำแนะนำเมาส์ แต่คงค่าการวัดและคำเตือน\n" +
                    "\n" +
                    "<ยังไม่กำหนดปุ่มลัด> เลือกปุ่มลัดเองได้"
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "ป้ายอัจฉริยะ" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)), "รูปตา แสดง/ซ่อนป้าย" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)),
                    "แสดงหรือซ่อนป้ายการวัดทันทีขณะวาดเครือข่าย\n" +
                    "\n" +
                    "<ยังไม่กำหนดปุ่มลัด> เลือกปุ่มลัดเองได้"
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "รูปตา แสดง/ซ่อนป้าย" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)), "เลื่อนกลับนุ่มนวล" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)),
                    "สลับ **เลื่อนกลับนุ่มนวล** สำหรับป้ายขณะวาด\n" +
                    "ต้องเปิดป้ายอัจฉริยะ\n" +
                    "\n" +
                    "<ยังไม่กำหนดปุ่มลัด> ลบปุ่มลัดที่ไม่ต้องการได้"
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleSmoothGlideActionName), "เลื่อนกลับนุ่มนวล" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)), "เปิด/ปิดแผงวิศวกรรม" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "เปิด/ปิดแผงวิศวกรรม" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)),
                    "เปิดหรือปิดแผงวิศวกรรม\n" +
                    "มีประโยชน์ในตัวแก้ไข\n" +
                    "\n" +
                    "ค่าเริ่มต้น: <Shift + L> ลบปุ่มลัดได้หากไม่ต้องการ"
                },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.About), "เกี่ยวกับ" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutLinks), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.NameText)), "ม็อด" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.NameText)), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.VersionText)), "เวอร์ชัน" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.VersionText)), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenParadox)), "Paradox Mods ของ River-Mochi" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenParadox)),
                    "เปิดหน้า **Paradox Mods ของ River-Mochi**"
                },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kDebug), "Debug" },
            };
        }

        public void Unload() { }
    }
}
