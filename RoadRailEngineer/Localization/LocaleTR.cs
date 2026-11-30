// <copyright file="LocaleTR.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// File: Localization/LocaleTR.cs
// Purpose: Turkish (tr-TR) strings for the Options Menu.
// Strings for the in-city cohtml panel live separately in L10n/lang/tr-TR.json.

namespace RoadRailEngineer
{
    using System.Collections.Generic;
    using Colossal;

    public class LocaleTR : IDictionarySource
    {
        private readonly RoadRailEngineerSettings m_Settings;

        public LocaleTR(RoadRailEngineerSettings settings)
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
                { m_Settings.GetOptionTabLocaleID(RoadRailEngineerSettings.Actions), "Eylemler" },
                { m_Settings.GetOptionTabLocaleID(RoadRailEngineerSettings.KeyBindings), "Kısayollar" },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kPanel), "Panel" },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kKeyBindings), "Kısayollar" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.LauncherLocation)), "▪ Panel düğmesinin konumu" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.LauncherLocation)),
                    "Sol üst, sağ üst veya Universal Mod Menu seç. Bu ayarı değiştirdiğinde düğme hemen yer değiştirir."
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "Sol üst + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "Sağ üst + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Universal Mod Menu" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.MeasurementSystem)), "▪ Birim biçimi" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.MeasurementSystem)), "**Oyunla aynı** = oyun ayarını kullanır.\n\n**Metrik** = metre.\n**ABD birimleri** = mesafe için yarda, yükseklik ve yarıçap için fit.\n\nU = 8 m." },
                { m_Settings.GetMeasurementSystemLocaleID("Game"), "Oyunla aynı (varsayılan)" },
                { m_Settings.GetMeasurementSystemLocaleID("Metric"), "Metrik" },
                { m_Settings.GetMeasurementSystemLocaleID("Imperial"), "ABD birimleri" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerPanelStyle)), "▪ Panel stili" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerPanelStyle)), "Siyah veya oyundaki mavi-gri panel. Opaklık yalnızca arka planı etkiler." },
                { m_Settings.GetPanelStyleLocaleID("Black"), "Minimalist siyah (varsayılan)" },
                { m_Settings.GetPanelStyleLocaleID("BlueGray"), "Oyundaki mavi-gri" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerPanelOpacity)), "▪ Panel opaklığı" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerPanelOpacity)), "Yalnızca arka plan değişir; metin ve simgeler opak kalır." },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.DumpNetworkSlopeLimits)), "Eğim sınırlarını günlüğe yaz" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.DumpNetworkSlopeLimits)), "Geliştirme raporu: yüklü yolları, patikaları ve rayları bir kez tarar. Sınırları RoadRailEngineer.log dosyasına yazar." },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerEnabled)), "▪ Paneli otomatik göster" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerEnabled)), "**Açık (önerilen)** = Yol veya ray çizerken aç.\n\n**Kapalı** = İletki, HC dişlisi veya kısayolla aç.\n\nPanel kapalıyken de filtre çalışır.\n\nPaneli sürükleyin; konumu kaydedilir. X ile kapatın; çizim aracını yeniden açınca panel geri gelir." },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadAngleTooltipsBinding)), "Yol ipucu filtresi" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadAngleTooltipsBinding)),
                    "Yeni yol veya patika çizerken kalabalığı azaltan kısayol.\n" +
                    "Maliyet, Yerleştir/Geri al ve yol modunu gizler.\n" +
                    "Açılar ve uzunluklar görünür kalır. Eğim, açıların arkasında kalmaması için imleç yanındadır."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "Yol ipucu filtresi" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadLabelsBinding)), "Yol etiketlerini göster/gizle" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadLabelsBinding)), "Yol ve patika çizerken ölçüleri ve ipuçlarını açıp kapatır.\nUyarılar ve Anarchy durumu görünür kalır. Varsayılan tuş yok." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "Yol etiketlerini göster/gizle" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.TogglePanelBinding)), "Ölçüm panelini aç/kapat" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "Ölçüm panelini aç/kapat" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.TogglePanelBinding)), "Ölçüm panelini aç/kapat (HC)" },
                { m_Settings.GetOptionTabLocaleID(RoadRailEngineerSettings.About), "Hakkında" },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kAboutLinks), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.NameText)), "Mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.NameText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.VersionText)), "Sürüm" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.VersionText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.OpenParadox)), "River-Mochi'nin Paradox Modları" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.OpenParadox)), "**Yazarın Paradox Mods sayfasını aç.**" },
                { m_Settings.GetOptionGroupLocaleID(RoadRailEngineerSettings.kDebug), "Debug" },
            };
        }

        public void Unload() { }
    }
}
