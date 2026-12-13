using System.Globalization;
using DepremCantasi.Models;

namespace DepremCantasi.Services;

/// <summary>
/// Arama metni, kategori ve durum filtresini birlikte uygular.
/// Asıl listeyi değiştirmez; ekranda gösterilecek yeni bir liste döndürür.
/// </summary>
public static class UrunFiltresi
{
    public const string Tumu = "Tümü";

    // Türkçe kültürü: "İLAÇ" araması "ilaç" kaydını bulsun (I/ı ve İ/i farkı).
    private static readonly CompareInfo TurkceKarsilastirma = new CultureInfo("tr-TR").CompareInfo;

    public static List<Urun> Uygula(
        IEnumerable<Urun> urunler,
        string? aramaMetni,
        string? kategori,
        string? durum,
        DateTime bugun)
    {
        string arama = (aramaMetni ?? "").Trim();

        return urunler
            .Where(u => arama.Length == 0
                        || TurkceKarsilastirma.IndexOf(u.Ad, arama, CompareOptions.IgnoreCase) >= 0)
            .Where(u => string.IsNullOrEmpty(kategori) || kategori == Tumu || u.Kategori == kategori)
            .Where(u => string.IsNullOrEmpty(durum) || durum == Tumu || u.DurumHesapla(bugun) == durum)
            // Önce son kullanma tarihi en yakın olanlar; tarihi olmayanlar en sonda.
            .OrderBy(u => u.SonKullanmaTarihi ?? DateTime.MaxValue)
            .ThenBy(u => u.Ad, StringComparer.Create(new CultureInfo("tr-TR"), true))
            .ToList();
    }
}
