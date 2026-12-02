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
                    "Üst köşe + Universal Mod Menu veya yalnızca menüyü seçin.\n\n**Universal Mod Menu** = sağ alttaki Paradox simgesi.\nKöşe düğmesi hemen yer değiştirir."
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "Sol üst + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "Sağ üst + Universal (varsayılan)" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Yalnızca Universal Mod Menu" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.MeasurementSystem)), "▪ Birim biçimi" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.MeasurementSystem)), "**Oyunla aynı (varsayılan)** = oyun ayarını kullanır.\n\n**Metrik** = metre.\n**ABD birimleri** = uzunluk ve mesafe için yarda; yükseklik ve yarıçap için fit.\n\nPanelde U = bölgeleme hücresi başına 8 m, yalnızca uzunluk ve mesafe için." },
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
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.RoadEngineerEnabled)), "**Açık (önerilen)** = Yol, patika veya ray çizerken aç.\n\n**Kapalı** = İletki düğmesi veya panel kısayoluyla aç.\n\nAkıllı etiketler panel kapalıyken de çalışır.\nPaneli sürükleyin; konumu otomatik kaydedilir.\nX geçici olarak kapatır. Otomatik gösterim açıksa çizim aracı tekrar açıldığında geri gelir." },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadAngleTooltipsBinding)), "Akıllı etiketler" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadAngleTooltipsBinding)), "Yol, patika veya ray çizerken akıllı etiketleri açar/kapatır.\n\nDaha iyi yerleşim, daha az çakışma. Maliyet ve fare ipuçlarını gizler; ölçüler ve uyarılar kalır.\n\nVarsayılan = L. İstemiyorsanız kısayolu silin." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "Akıllı etiketler" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadLabelsBinding)), "Çizim etiketlerini göster/gizle (göz)" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.ToggleRoadLabelsBinding)), "Yol, patika veya ray çizerken ölçüleri gösterir/gizler.\n\nVarsayılan kısayol yok." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "Çizim etiketlerini göster/gizle (göz)" },
                { m_Settings.GetOptionLabelLocaleID(nameof(RoadRailEngineerSettings.TogglePanelBinding)), "Mühendislik panelini aç/kapat" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "Mühendislik panelini aç/kapat" },
                { m_Settings.GetOptionDescLocaleID(nameof(RoadRailEngineerSettings.TogglePanelBinding)), "Mühendislik panelini açar/kapatır.\n\nVarsayılan = Shift + L. Editörde de çalışır. Kısayolu silebilirsiniz." },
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
