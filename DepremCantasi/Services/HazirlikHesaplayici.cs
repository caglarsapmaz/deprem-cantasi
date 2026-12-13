using DepremCantasi.Models;

namespace DepremCantasi.Services;

/// <summary>
/// Çantanın ne kadar hazır olduğunu hesaplar.
/// Kural: AFAD'ın önerdiği 6 temel ihtiyacın her biri için çantada
/// süresi geçmemiş en az bir ürün varsa o ihtiyaç "karşılanmış" sayılır.
/// </summary>
public static class HazirlikHesaplayici
{
    /// <summary>Süresi geçmemiş ürünü olmayan temel kategorileri döndürür.</summary>
    public static List<string> EksikTemelKategoriler(IEnumerable<Urun> urunler, DateTime bugun)
    {
        var karsilanan = urunler
            .Where(u => u.DurumHesapla(bugun) != UrunDurumlari.SuresiGecti)
            .Select(u => u.Kategori)
            .ToHashSet();

        return Kategoriler.Temel.Where(k => !karsilanan.Contains(k)).ToList();
    }

    /// <summary>Karşılanan temel ihtiyaç sayısı (0-6).</summary>
    public static int KarsilananSayi(IEnumerable<Urun> urunler, DateTime bugun)
        => Kategoriler.Temel.Length - EksikTemelKategoriler(urunler, bugun).Count;

    /// <summary>Hazırlık yüzdesi (0-100).</summary>
    public static int Yuzde(IEnumerable<Urun> urunler, DateTime bugun)
        => KarsilananSayi(urunler, bugun) * 100 / Kategoriler.Temel.Length;
}
