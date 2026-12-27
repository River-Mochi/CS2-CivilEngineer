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
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kDependency), "Gerekli mod" },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MissingHCNotice)), "CIV kullanmak için <Hover Colors yükle>.\nAşağıdaki düğmeyi kullan, ardından oyunu yeniden başlat." },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MissingHCNotice)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.IncompatibleHCNotice)), "CIV kullanmak için <Hover Colors güncelle>.\nAşağıdaki düğmeyi kullan, ardından oyunu yeniden başlat." },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.IncompatibleHCNotice)), string.Empty },
                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenHoverColors)), "Hover Colors edin" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenHoverColors)), "Gerekli modu Paradox Mods üzerinde aç." },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.KeyBindings), "Kısayollar" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kRealistic), "Gerçekçi tasarım rehberi" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kSpecialCases), "Özel eğim kuralları" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kPanel), "Panel" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kKeyBindings), "Kısayollar" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.LauncherLocation)), "▪ Panel düğmesinin konumu" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.LauncherLocation)),
                    "Üst köşe + evrensel mod menüsünü veya yalnızca menüyü seçin.\n" +
                    "\n" +
                    "**Evrensel mod menüsü** = sağ alt köşedeki Paradox simgesi.\n" +
                    "Köşe düğmesi hemen yer değiştirir."
                },
                { m_Settings.GetLauncherLocationLocaleID("TopLeft"), "Sol üst + Universal" },
                { m_Settings.GetLauncherLocationLocaleID("TopRight"), "Sağ üst + Universal (varsayılan)" },
                { m_Settings.GetLauncherLocationLocaleID("UniversalMenu"), "Yalnızca Universal Mod Menu" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)), "▪ Birim biçimi" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MeasurementSystem)),
                    "**Oyunla aynı (varsayılan):** Oyunun birim ayarını kullanır.\n" +
                    "**Metrik:** Metre.\n" +
                    "**ABD birimleri:** Uzunluk ve mesafe için yarda; yükseklik ve yarıçap için fit.\n" +
                    "\n" +
                    "Şehir panelinde <U = 8 m> bölgeleme hücresi başına, yalnızca uzunluk ve mesafe için."
                },
                { m_Settings.GetMeasurementSystemLocaleID("Game"), "Oyunla aynı (varsayılan)" },
                { m_Settings.GetMeasurementSystemLocaleID("Metric"), "Metrik" },
                { m_Settings.GetMeasurementSystemLocaleID("Imperial"), "ABD birimleri" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)), "▪ Gerçekçi eğimler ve kurplar" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.EngineeringProfile)),
                    "**Eğim ve minimum kurp yarıçapı Rmin** için uyarı renkleri sarıya veya kırmızıya döner.\n" +
                    "- İnşaat sınırlarını değiştirmez.\n" +
                    "- Anarchy ile oyun uyarıları kapalıyken kullanışlıdır.\n" +
                    "- Aşağıdaki özel eğim kuralları her ülke profiliyle kullanılabilir; Vanilla hariç.\n" +
                    "\n" +
                    "**Vanilla:** Kırmızı renk oyunun aşırı eğim uyarısını izler.\n" +
                    "**ABD:** Yerel/toplayıcı yollar, hıza bağlı otoyol kurpları; geleneksel demiryolu <%2>.\n" +
                    "**Çin:** Şehir yolları, modern otoyollar; karma trafikli demiryolu <%0,6>.\n" +
                    "**Almanya:** Şehir/kırsal yollar, Autobahn; ana hat <%1,25, Rmin 300 m>.\n" +
                    "**Hindistan:** Bölge yolları, karayolları, ekspres yollar; geniş hat <yaklaşık %0,67>.\n" +
                    "**Japonya:** Dar şehir yolları, otoyollar; geleneksel demiryolu <%2,5>.\n" +
                    "\n" +
                    "**Kurp yarıçapı Rmin** = varsayılan nominal hız için minimum kurp yarıçapı.\n" +
                    "Bunlar yaklaşık referanslardır, inşaat sınırı değildir."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.MountainRoads)), "Dağ yolları (ABD)" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.MountainRoads)),
                    "**Dağ yolu referansları (ABD)**\n" +
                    "- <Yerel/toplayıcı yollar: %9–17> (60 mph'ye kadar).\n" +
                    "- <Otoyollar: %5–6> (50–60 mph aralığı).\n\n" +
                    "▪ Her ülke profiliyle çalışır; Vanilla’da etkisizdir.\n" +
                    "\n" +
                    "▪ Yalnızca uyarı renkleri değişir; oyun sınırları aynı kalır."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)), "San Francisco tramvayları" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SanFranciscoTrams)),
                    "**J-Church eğim örneği:** <%9>.\n" +
                    "Tramvay rayları ve tramvaylı yollar için geçerlidir.\n" +
                    "Yalnızca bir San Francisco seçeneği seçin.\n" +
                    "▪ Her ülke profiliyle çalışır; Vanilla’da etkisizdir.\n" +
                    "\n" +
                    "▪ Yalnızca uyarı renkleri değişir; oyun sınırları aynı kalır."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SanFranciscoCableCars)), "San Francisco kablolu tramvayları" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SanFranciscoCableCars)),
                    "**Powell-Hyde eğim örneği:** <%21>.\n" +
                    "Kablolu tramvayları temsil etmek için tramvay raylarını ve tramvaylı yolları kullanır.\n" +
                    "Yalnızca bir San Francisco seçeneği seçin.\n" +
                    "▪ Her ülke profiliyle çalışır; Vanilla’da etkisizdir.\n" +
                    "\n" +
                    "▪ Yalnızca uyarı renkleri değişir; oyun sınırları aynı kalır."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.SBahnSubways)), "S-Bahn tarzı metro" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.SBahnSubways)),
                    "**Dik kent içi yolcu hatları:** <%4> eğim referansı.\n" +
                    "Metro için geçerlidir; yük veya ana hatlar için değil.\n" +
                    "▪ Her ülke profiliyle çalışır; Vanilla’da etkisizdir.\n" +
                    "\n" +
                    "▪ Yalnızca uyarı renkleri değişir; oyun sınırları aynı kalır."
                },
                { m_Settings.GetEngineeringProfileLocaleID("Adaptive"), "Vanilla" },
                { m_Settings.GetEngineeringProfileLocaleID("USA"), "ABD" },
                { m_Settings.GetEngineeringProfileLocaleID("Germany"), "Almanya" },
                { m_Settings.GetEngineeringProfileLocaleID("China"), "Çin" },
                { m_Settings.GetEngineeringProfileLocaleID("Japan"), "Japonya" },
                { m_Settings.GetEngineeringProfileLocaleID("India"), "Hindistan" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)), "▪ Panel stili" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelStyle)),
                    "**Minimalist siyah** veya **Oyundaki mavi-gri** stilini seçin.\n" +
                    "Opaklık yalnızca arka planı değiştirir."
                },
                { m_Settings.GetPanelStyleLocaleID("Black"), "Minimalist siyah" },
                { m_Settings.GetPanelStyleLocaleID("BlueGray"), "Oyundaki mavi-gri (varsayılan)" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)), "▪ Panel opaklığı" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerPanelOpacity)),
                    "Yalnızca **panel arka planını** ayarlayın.\n" +
                    "Metin ve simgeler opak kalır."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)), "Eğim sınırlarını günlüğe yaz" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.DumpNetworkSlopeLimits)),
                    "Yüklenen yolların, patikaların ve rayların eğim sınırlarını <CivilEngineer.log> dosyasına yazar.\n" +
                    "\n" +
                    "Rapor, mevcut oyun sınırını ve yüklenen varlığın sınırını açıklar."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenLog)), "Günlüğü aç" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenLog)),
                    "<CivilEngineer.log> dosyasını, yoksa Logs klasörünü açar."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)), "▪ CIV Verilerinde maliyeti göster" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ShowNetworkCost)),
                    "Oyunun inşaat maliyetini **CIV istatistiklerinin** son satırında gösterir.\n" +
                    "\n" +
                    "<Varsayılan olarak kapalı>. Ek kayan etiket yok."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)), "▪ Paneli otomatik göster" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.RoadEngineerEnabled)),
                    "**Açık (önerilen):** Yol, patika veya ray çizerken açılır.\n" +
                    "**Kapalı:** İletki düğmesi veya panel kısayoluyla açılır.\n" +
                    "\n" +
                    "- Akıllı etiketler panel kapalıyken de çalışır.\n" +
                    "- Taşımak için sürükleyin; konum otomatik kaydedilir.\n" +
                    "- X geçici olarak kapatır. Otomatik gösterim açıksa sonraki çizim aracında yeniden açılır."
                },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)), "Akıllı etiketler" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadAngleTooltipsBinding)),
                    "Yol, patika veya ray çizerken **Akıllı etiketleri** açar veya kapatır.\n" +
                    "- Daha iyi yerleşim, daha az üst üste binme.\n" +
                    "- Maliyet ve fare ipuçlarını gizler; ölçümleri ve uyarıları korur.\n" +
                    "\n" +
                    "<Varsayılan olarak atanmamış>. Kendi kısayolunuzu seçin."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadAngleTooltipsActionName), "Akıllı etiketler" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)), "Göz, etiketleri göster/gizle" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleRoadLabelsBinding)),
                    "Ağ çizerken ölçüm etiketlerini anında gösterir veya gizler.\n" +
                    "\n" +
                    "<Varsayılan olarak atanmamış>. Kendi kısayolunuzu seçin."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleRoadLabelsActionName), "Göz, etiketleri göster/gizle" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)), "Yumuşak dönüş" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.ToggleSmoothGlideBinding)),
                    "Çizim etiketleri için **Yumuşak dönüşü** açar veya kapatır.\n" +
                    "Akıllı etiketler gereklidir.\n" +
                    "\n" +
                    "<Varsayılan olarak atanmamış>. İstenmeyen kısayolları kaldırın."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleSmoothGlideActionName), "Yumuşak dönüş" },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)), "Mühendislik panelini aç/kapat" },
                { m_Settings.GetBindingKeyLocaleID(Mod.kTogglePanelActionName), "Mühendislik panelini aç/kapat" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.TogglePanelBinding)),
                    "Mühendislik panelini açar veya kapatır.\n" +
                    "Editörde kullanışlıdır.\n" +
                    "\n" +
                    "Varsayılan: <Shift + L>. İstemiyorsanız kısayolu kaldırın."
                },
                { m_Settings.GetOptionTabLocaleID(CivilEngineerSettings.About), "Hakkında" },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kAboutLinks), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.NameText)), "Mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.NameText)), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.VersionText)), "Sürüm" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.VersionText)), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(CivilEngineerSettings.OpenParadox)), "River-Mochi'nin Paradox Modları" },
                { m_Settings.GetOptionDescLocaleID(nameof(CivilEngineerSettings.OpenParadox)),
                    "**River-Mochi'nin Paradox Mods** sayfasını açar."
                },
                { m_Settings.GetOptionGroupLocaleID(CivilEngineerSettings.kDebug), "Debug" },
            };
        }

        public void Unload() { }
    }
}
