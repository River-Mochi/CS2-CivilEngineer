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

namespace CivilEngineer
{
    using System.Collections.Generic;
    using Colossal;

    public class LocaleTR : IDictionarySource
    {
        private readonly CivilEngineerSettings m_Settings;

        public LocaleTR(CivilEngineerSettings settings)
        {
            m_Settings = settings;
        }

        public IEnumerable<KeyValuePair<string, string>> ReadEntries(
            IList<IDictionaryEntryError> errors,
            Dictionary<string, int> indexCounts)
        {
            return new Dictionary<string, string>
            {
                { m_Settings.GetSettingsLocaleID(), "Civil Engineer (CIV) – İnşaat mühendisliği" },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.Actions), "Eylemler" },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.KeyBindings), "Kısayollar" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kRealistic), "Gerçekçi tasarım rehberi" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kPanel), "Panel" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kKeyBindings), "Kısayollar" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.LauncherLocation)), "▪ Panel düğmesinin konumu" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.LauncherLocation)),
                    "Üst köşe + Universal Mod Menu veya yalnızca menüyü seçin.\n\n**Universal Mod Menu** = sağ alttaki Paradox simgesi.\nKöşe düğmesi hemen yer değiştirir."
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "Sol üst + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "Sağ üst + Universal (varsayılan)" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Yalnızca Universal Mod Menu" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)), "▪ Birim biçimi" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)), "**Oyunla aynı (varsayılan)** = oyun ayarını kullanır.\n\n**Metrik** = metre.\n**ABD birimleri** = uzunluk ve mesafe için yarda; yükseklik ve yarıçap için fit.\n\nPanelde U = bölgeleme hücresi başına 8 m, yalnızca uzunluk ve mesafe için." },
                { m_Settings.GetMeasurementSystemLocaleID("Game"), "Oyunla aynı (varsayılan)" },
                { m_Settings.GetMeasurementSystemLocaleID("Metric"), "Metrik" },
                { m_Settings.GetMeasurementSystemLocaleID("Imperial"), "ABD birimleri" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)), "▪ Gerçekçi eğimler ve kurplar" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)), "Vanilla: yalnızca oyun referansları.\nÇin: şehir yolları, otoyollar; karma trafikli demiryolu, %0,6.\nAlmanya: şehir/kırsal yollar, Autobahn; ana hat, %1,25 ve 300 m.\nHindistan: bölge yolları, karayolları, ekspres yollar; geniş hat, yaklaşık %0,67.\nJaponya: dar şehir yolları, otoyollar; geleneksel demiryolu, %2,5.\nABD: yerel/toplayıcı yollar, otoyollar; geleneksel demiryolu, %2.\nVarsayılan nominal hızları kullanır. Bunlar örnektir, inşaat sınırı değildir." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MountainRoads)), "Dağ yolları (ABD)" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MountainRoads)), "Yerel/toplayıcı yollarda %9–17 (60 mph'ye kadar), otoyollarda %5–6 (50–60 mph aralığı). Yalnızca renkler değişir; oyun sınırları aynı kalır." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)), "San Francisco tramvayları" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)), "J-Church hattının %9 eğim örneği, tramvay rayları ve tramvaylı yollar için. Yalnızca renkler değişir; oyun sınırları aynı kalır." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SanFranciscoCableCars)), "San Francisco kablolu tramvayları" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SanFranciscoCableCars)), "Powell-Hyde hattının %21 eğimi. Tramvay rayları ve tramvaylı yolları temsili olarak kullanır; %9 seçeneğine önceliklidir. Yalnızca renkler değişir; oyun sınırları aynı kalır." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SBahnSubways)), "S-Bahn tarzı metro" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SBahnSubways)), "Yük veya ana hat yerine dik kent içi yolcu hatları için %4 eğim örneği. Yalnızca renkler değişir; oyun sınırları aynı kalır." },
                { m_Settings.GetEngineeringProfileLocaleID("Adaptive"), "Vanilla" },
                { m_Settings.GetEngineeringProfileLocaleID("USA"), "ABD" },
                { m_Settings.GetEngineeringProfileLocaleID("Germany"), "Almanya" },
                { m_Settings.GetEngineeringProfileLocaleID("China"), "Çin" },
                { m_Settings.GetEngineeringProfileLocaleID("Japan"), "Japonya" },
                { m_Settings.GetEngineeringProfileLocaleID("India"), "Hindistan" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)), "▪ Panel stili" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)), "Siyah veya oyundaki mavi-gri panel. Opaklık yalnızca arka planı etkiler." },
                { m_Settings.GetPanelStyleLocaleID("Black"), "Minimalist siyah (varsayılan)" },
                { m_Settings.GetPanelStyleLocaleID("BlueGray"), "Oyundaki mavi-gri" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)), "▪ Panel opaklığı" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)), "Yalnızca arka plan değişir; metin ve simgeler opak kalır." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)), "Eğim sınırlarını günlüğe yaz" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)),
                    "Yüklü yolların, patikaların ve rayların eğim sınırlarını CivilEngineer.log dosyasına yazar.\n\n" +
                    "Rapor güncel oyun sınırını ve yüklü varlık sınırını açıklar."
                },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenLog)), "Günlüğü aç" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenLog)), "CivilEngineer.log dosyasını, yoksa Logs klasörünü açar." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)), "▪ CIV Verilerinde maliyeti göster" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)),
                    "Oyunun inşaat maliyetini CIV Verileri panelinin son satırında gösterir.\n\n" +
                    "Varsayılan kapalı. Ek yüzen etiket yok."
                },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)), "▪ Paneli otomatik göster" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)), "**Açık (önerilen)** = Yol, patika veya ray çizerken aç.\n\n**Kapalı** = İletki düğmesi veya panel kısayoluyla aç.\n\nAkıllı etiketler panel kapalıyken de çalışır.\nPaneli sürükleyin; konumu otomatik kaydedilir.\nX geçici olarak kapatır. Otomatik gösterim açıksa çizim aracı tekrar açıldığında geri gelir." },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)), "Akıllı etiketler" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)), "Yol, patika veya ray çizerken akıllı etiketleri açar/kapatır.\n\nDaha iyi yerleşim, daha az çakışma. Maliyet ve fare ipuçlarını gizler; ölçüler ve uyarılar kalır.\n\nVarsayılan = L. İstemiyorsanız kısayolu silin." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "Akıllı etiketler" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)), "Göz, etiketleri göster/gizle" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)), "Varsayılan olarak atanmamış. İstediğin tuşu seç.\nAğları (ör. yollar, raylar) çizerken ölçüm etiketlerini anında gösterir veya gizler." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "Göz, etiketleri göster/gizle" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)), "Yumuşak dönüş" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)), "Etiketlerin yumuşak dönüşünü açar/kapatır. Akıllı etiketler gerekir.\n\nVarsayılan kısayol yok.\nGereksiz kısayolları silebilirsiniz." },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleSmoothGlideActionName), "Yumuşak dönüş" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)), "Mühendislik panelini aç/kapat" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "Mühendislik panelini aç/kapat" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)), "Mühendislik panelini açar/kapatır.\n\nVarsayılan = Shift + L. Editörde de çalışır. Kısayolu silebilirsiniz." },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.About), "Hakkında" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutLinks), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.NameText)), "Mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.NameText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.VersionText)), "Sürüm" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.VersionText)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenParadox)), "River-Mochi'nin Paradox Modları" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenParadox)), "**Yazarın Paradox Mods sayfasını aç.**" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kDebug), "Debug" },
            };
        }

        public void Unload() { }
    }
}
