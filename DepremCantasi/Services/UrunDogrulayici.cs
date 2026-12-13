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

    public static List<string> Dogrula(
        string? ad,
        string? kategori,
        string? miktarMetni,
        DateTime? sonKullanmaTarihi,
        bool sktYok,
        out int miktar)
    {
        var hatalar = new List<string>();
        miktar = 0;

        // 1) Zorunlu alanlar
        string temizAd = (ad ?? "").Trim();
        if (temizAd.Length == 0)
            hatalar.Add("Ürün adı zorunludur.");
        else if (temizAd.Length < AdEnKisa || temizAd.Length > AdEnUzun)
            hatalar.Add($"Ürün adı {AdEnKisa}-{AdEnUzun} karakter arasında olmalı.");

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
}
