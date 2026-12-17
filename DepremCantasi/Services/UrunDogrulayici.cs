using DepremCantasi.Models;

namespace DepremCantasi.Services;

/// <summary>
/// Formdan gelen değerleri kontrol eder. Hata yoksa boş liste döner.
/// Arayüzden bağımsız olduğu için testlerde doğrudan çağrılabilir.
/// </summary>
public static class UrunDogrulayici
{
    public const int AdEnKisa = 2;
    public const int AdEnUzun = 60;
    public const int MiktarEnAz = 1;
    public const int MiktarEnCok = 999;

    // Yazım hatalarını yakalamak için tarih aralığı (ör. 2205 yerine 2025).
    public static readonly DateTime EnErkenTarih = new(2015, 1, 1);
    public static DateTime EnGecTarih => DateTime.Today.AddYears(30);

    /// <summary>
    /// Kütüphanede tanınan ama deprem çantasına konmaması gereken ürünler ve nedenleri.
    /// Anahtar, kütüphanedeki ürün adıdır ("laptop" yazılsa da Dizüstü bilgisayar bulunur).
    /// </summary>
    public static readonly Dictionary<string, string> CantayaUygunDegil = new()
    {
        ["Jeneratör"] = "taşınamayacak kadar büyük ve ağır",
        ["Tekerlekli sandalye"] = "çantaya sığmaz, ihtiyaç varsa çantanın yanında hazır tutulur",
        ["Dizüstü bilgisayar"] = "ağır ve çok yer kaplar, iletişim için telefon ve powerbank yeterli",
        ["Su ısıtıcısı"] = "elektrikle çalışır ve deprem sonrası elektrik kesik olabilir, kamp ocağı daha uygun",
        ["Elektrikli ısıtıcı"] = "elektrikle çalışır ve deprem sonrası elektrik kesik olabilir, termal battaniye daha uygun",
        ["Üçlü priz"] = "elektrik kesikken işe yaramaz",
        ["Duman dedektörü"] = "evde tavana takılır, çantada bir işe yaramaz",
        ["Ekmek"] = "birkaç gün içinde bozulur, yerine galeta ya da kraker koyun",
        ["Ayran"] = "serin yerde saklanmazsa kısa sürede bozulur",
        ["Sigara"] = "temel ihtiyaç değil, gaz kaçağı olan yerde yangın çıkarabilir",
        ["Elektronik sigara"] = "temel ihtiyaç değil ve şarj gerektirir",
    };

    public static List<string> Dogrula(
        string? ad,
        string? kategori,
        string? miktarMetni,
        DateTime? sonKullanmaTarihi,
        bool sktYok,
        out int miktar,
        UrunKutuphanesi? kutuphane = null)
    {
        var hatalar = new List<string>();
        miktar = 0;

        // 1) Zorunlu alanlar
        string temizAd = (ad ?? "").Trim();
        if (temizAd.Length == 0)
            hatalar.Add("Ürün adı zorunludur.");
        else if (temizAd.Length < AdEnKisa || temizAd.Length > AdEnUzun)
            hatalar.Add($"Ürün adı {AdEnKisa}-{AdEnUzun} karakter arasında olmalı.");
        else if (kutuphane != null && kutuphane.Urunler.Count > 0)
            CantayaUygunMu(temizAd, kutuphane, hatalar);

        if (string.IsNullOrWhiteSpace(kategori) || !Kategoriler.Hepsi.Contains(kategori))
            hatalar.Add("Bir kategori seçin.");

        // 2) Hatalı tür ve değer kontrolü
        string temizMiktar = (miktarMetni ?? "").Trim();
        if (temizMiktar.Length == 0)
            hatalar.Add("Miktar zorunludur.");
        else if (!int.TryParse(temizMiktar, out miktar))
            hatalar.Add("Miktar tam sayı olmalı (örnek: 3).");
        else if (miktar < MiktarEnAz || miktar > MiktarEnCok)
            hatalar.Add($"Miktar {MiktarEnAz} ile {MiktarEnCok} arasında olmalı.");

        if (!sktYok)
        {
            if (sonKullanmaTarihi is null)
                hatalar.Add("Son kullanma tarihini seçin ya da \"Son kullanma tarihi yok\" kutusunu işaretleyin.");
            else if (sonKullanmaTarihi.Value.Date < EnErkenTarih || sonKullanmaTarihi.Value.Date > EnGecTarih)
                hatalar.Add($"Son kullanma tarihi {EnErkenTarih:dd.MM.yyyy} ile {EnGecTarih:dd.MM.yyyy} arasında olmalı.");
        }

        return hatalar;
    }

    /// <summary>
    /// Saçma ürünlerin eklenmesini engeller: ad, deprem çantası listesinde (kütüphanede) olmalı
    /// ve çantaya konmayacak ürünlerden biri olmamalı. "Kalem pil", "piller" gibi yazımlar tanınır.
    /// </summary>
    private static void CantayaUygunMu(string ad, UrunKutuphanesi kutuphane, List<string> hatalar)
    {
        KutuphaneUrunu? hazir = kutuphane.Bul(ad);
        if (hazir == null)
            hatalar.Add($"\"{ad}\" deprem çantasına konacak ürünler arasında yok. Su, gıda, ilk yardım, pil, hijyen, belge ya da giysi gibi bir ürün yazın.");
        else if (CantayaUygunDegil.TryGetValue(hazir.Ad, out string? neden))
            hatalar.Add($"{hazir.Ad} deprem çantasına konmaz: {neden}.");
    }
}
