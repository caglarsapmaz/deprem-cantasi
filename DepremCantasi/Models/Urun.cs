using System.Text.Json.Serialization;
using Avalonia.Media;
using Avalonia.Media.Imaging;

namespace DepremCantasi.Models;

/// <summary>
/// Deprem çantasındaki tek bir ürün. JSON dosyasına bu sınıfın alanları yazılır.
/// </summary>
public class Urun
{
    // Her kaydın değişmeyen kimliği. Güncelleme ve silme işlemleri ada ya da
    // listedeki sıraya göre değil, bu Id'ye göre yapılır.
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Ad { get; set; } = "";
    public string Kategori { get; set; } = "";
    public int Miktar { get; set; }

    // Bazı ürünlerin (el feneri, düdük vb.) son kullanma tarihi yoktur: null olabilir.
    public DateTime? SonKullanmaTarihi { get; set; }

    public string Not { get; set; } = "";
    public DateTime EklenmeTarihi { get; set; } = DateTime.Now;

    // Ürünün fotoğrafı: JSON dosyasının yanındaki "fotograflar" klasöründe <Id>.jpg gibi bir dosya.
    // JSON'a resmin kendisi değil, yalnızca dosya adı yazılır. Fotoğraf yoksa null.
    public string? Fotograf { get; set; }

    // Fotoğrafın nereden geldiği: kütüphane, Wikipedia/Commons ya da kullanıcının kendi fotoğrafı.
    public string? FotografKaynagi { get; set; }

    // Fotoğraf dosyasının tam yolu; depo doldurur, JSON'a yazılmaz.
    [JsonIgnore]
    public string? FotografTamYolu { get; set; }

    private Bitmap? resim;
    private bool resimYuklendi;

    /// <summary>
    /// Listede gösterilecek küçük resim. İlk istendiğinde dosyadan okunur ve saklanır.
    /// Dosya yoksa ya da bozuksa null döner; o zaman listede kategori ikonu görünür.
    /// </summary>
    [JsonIgnore]
    public Bitmap? Resim
    {
        get
        {
            if (!resimYuklendi)
            {
                resimYuklendi = true;
                resim = ResimOku(FotografTamYolu, 96);
            }
            return resim;
        }
    }

    [JsonIgnore]
    public bool ResimYok => Resim == null;

    /// <summary>Fotoğraf değişince eski küçük resmin unutulması için çağrılır.</summary>
    public void ResmiYenile()
    {
        resimYuklendi = false;
        resim = null;
    }

    /// <summary>Resim dosyasını verilen genişliğe küçülterek okur; okunamazsa null döner.</summary>
    public static Bitmap? ResimOku(string? yol, int genislik)
    {
        if (string.IsNullOrEmpty(yol) || !File.Exists(yol))
            return null;
        try
        {
            using FileStream akis = File.OpenRead(yol);
            return Bitmap.DecodeToWidth(akis, genislik);
        }
        catch (Exception)
        {
            return null; // bozuk ya da desteklenmeyen dosya: ikonla devam et
        }
    }

    // ---- Aşağıdakiler hesaplanan alanlardır; JSON'a yazılmaz ([JsonIgnore]). ----

    /// <summary>Son kullanma tarihine kaç gün kaldığını verir (geçmişse eksi sayı).</summary>
    public int? KalanGun(DateTime bugun)
    {
        if (SonKullanmaTarihi is null)
            return null;
        return (SonKullanmaTarihi.Value.Date - bugun.Date).Days;
    }

    /// <summary>Ürünün durumunu verilen güne göre hesaplar. Test edilebilsin diye gün dışarıdan verilir.</summary>
    public string DurumHesapla(DateTime bugun)
    {
        int? kalan = KalanGun(bugun);
        if (kalan is null) return UrunDurumlari.SktYok;
        if (kalan < 0) return UrunDurumlari.SuresiGecti;
        if (kalan <= UrunDurumlari.YaklasiyorGunSiniri) return UrunDurumlari.Yaklasiyor;
        return UrunDurumlari.Iyi;
    }

    [JsonIgnore]
    public string Durum => DurumHesapla(DateTime.Today);

    // Tablodaki dar "Durum" sütunu için kısa yazı.
    [JsonIgnore]
    public string DurumKisa => Durum switch
    {
        UrunDurumlari.Yaklasiyor => "Yakında bitiyor",
        UrunDurumlari.SktYok => "Tarih yok",
        _ => Durum
    };

    [JsonIgnore]
    public string SktMetni => SonKullanmaTarihi?.ToString("dd.MM.yyyy") ?? "Tarih yok";

    [JsonIgnore]
    public string KalanMetni
    {
        get
        {
            int? kalan = KalanGun(DateTime.Today);
            if (kalan is null) return "Süresiz";
            if (kalan < 0) return $"{-kalan} gün önce bitti";
            if (kalan == 0) return "Bugün bitiyor";
            return $"{kalan} gün kaldı";
        }
    }

    [JsonIgnore]
    public string AltBilgi => $"{Kategori} · {Miktar} adet";

    // Liste satırındaki durum rozetinin renkleri (arka plan / yazı).
    [JsonIgnore]
    public string DurumArkaPlan => Durum switch
    {
        UrunDurumlari.SuresiGecti => "#FEE2E2",
        UrunDurumlari.Yaklasiyor => "#FEF3C7",
        UrunDurumlari.Iyi => "#DCFCE7",
        _ => "#E5E7EB"
    };

    [JsonIgnore]
    public string DurumYazi => Durum switch
    {
        UrunDurumlari.SuresiGecti => "#B91C1C",
        UrunDurumlari.Yaklasiyor => "#B45309",
        UrunDurumlari.Iyi => "#15803D",
        _ => "#4B5563"
    };

    // Kategori ikonu ve renkleri (KategoriStili.cs'den gelir).
    [JsonIgnore]
    public Geometry Ikon => KategoriStili.Ikon(Kategori);

    [JsonIgnore]
    public string IkonRengi => KategoriStili.Renk(Kategori);

    [JsonIgnore]
    public string IkonZemini => KategoriStili.Zemin(Kategori);

    // Liste ve ekran okuyucular ürünü adıyla göstersin.
    public override string ToString() => Ad;
}

/// <summary>Durum adları tek yerde tutulur; hem liste rozetinde hem durum filtresinde kullanılır.</summary>
public static class UrunDurumlari
{
    public const int YaklasiyorGunSiniri = 30;

    public const string SuresiGecti = "Süresi geçti";
    public const string Yaklasiyor = "30 gün içinde bitiyor";
    public const string Iyi = "Durumu iyi";
    public const string SktYok = "Son kullanma tarihi yok";

    public static readonly string[] Hepsi = { SuresiGecti, Yaklasiyor, Iyi, SktYok };
}

/// <summary>Ürün kategorileri. İlk altısı AFAD'ın önerdiği temel ihtiyaçlardır.</summary>
public static class Kategoriler
{
    public static readonly string[] Hepsi =
    {
        "Su",
        "Gıda",
        "İlk yardım ve ilaç",
        "Pil ve aydınlatma",
        "Hijyen",
        "Belge ve para",
        "Giysi ve battaniye",
        "Diğer"
    };

    // Çantada mutlaka bulunması gereken kategoriler (eksikse ekranda uyarı çıkar).
    public static readonly string[] Temel = Hepsi.Take(6).ToArray();
}
