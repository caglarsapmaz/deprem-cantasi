using DepremCantasi.Models;
using DepremCantasi.Services;

namespace DepremCantasi.Tests;

public class FiltreTestleri
{
    // Testlerin her gün aynı sonucu vermesi için "bugün" sabit.
    private static readonly DateTime Bugun = new(2026, 12, 14);

    private static readonly List<Urun> Urunler = new()
    {
        new Urun { Ad = "Ağrı kesici ilaç", Kategori = "İlk yardım ve ilaç", Miktar = 1, SonKullanmaTarihi = Bugun.AddDays(-3) },  // süresi geçti
        new Urun { Ad = "Konserve ton balığı", Kategori = "Gıda", Miktar = 4, SonKullanmaTarihi = Bugun.AddDays(10) },            // yaklaşıyor
        new Urun { Ad = "Su 1,5 L", Kategori = "Su", Miktar = 6, SonKullanmaTarihi = Bugun.AddDays(200) },                       // iyi
        new Urun { Ad = "El feneri", Kategori = "Pil ve aydınlatma", Miktar = 1, SonKullanmaTarihi = null },                      // tarih yok
    };

    [Fact]
    public void AdaGoreArama_BuyukKucukHarfeDuyarsizdir()
    {
        var sonuc = UrunFiltresi.Uygula(Urunler, "KONSERVE", null, null, Bugun);
        Assert.Equal("Konserve ton balığı", Assert.Single(sonuc).Ad);
    }

    [Fact]
    public void TurkceIHarfi_DogruEslesir()
    {
        // "İLAÇ" araması "ilaç" kelimesini bulmalı (Türkçe İ/i dönüşümü).
        var sonuc = UrunFiltresi.Uygula(Urunler, "İLAÇ", null, null, Bugun);
        Assert.Equal("Ağrı kesici ilaç", Assert.Single(sonuc).Ad);
    }

    [Fact]
    public void KategoriFiltresi_SadeceOKategoriyiGosterir()
    {
        var sonuc = UrunFiltresi.Uygula(Urunler, null, "Gıda", null, Bugun);
        Assert.All(sonuc, u => Assert.Equal("Gıda", u.Kategori));
        Assert.Single(sonuc);
    }

    [Theory]
    [InlineData(UrunDurumlari.SuresiGecti, "Ağrı kesici ilaç")]
    [InlineData(UrunDurumlari.Yaklasiyor, "Konserve ton balığı")]
    [InlineData(UrunDurumlari.Iyi, "Su 1,5 L")]
    [InlineData(UrunDurumlari.SktYok, "El feneri")]
    public void DurumFiltresi_DogruUrunuGosterir(string durum, string beklenenAd)
    {
        var sonuc = UrunFiltresi.Uygula(Urunler, null, null, durum, Bugun);
        Assert.Equal(beklenenAd, Assert.Single(sonuc).Ad);
    }

    [Fact]
    public void FiltrelerTemizlenince_TumKayitlarGorunur()
    {
        var sonuc = UrunFiltresi.Uygula(Urunler, "", UrunFiltresi.Tumu, UrunFiltresi.Tumu, Bugun);
        Assert.Equal(Urunler.Count, sonuc.Count);
    }

    [Fact]
    public void AramaVeFiltre_BirlikteUygulanir()
    {
        var sonuc = UrunFiltresi.Uygula(Urunler, "su", "Gıda", null, Bugun);
        Assert.Empty(sonuc); // "Su" araması Gıda kategorisinde ürün bulamaz.
    }

    [Fact]
    public void Liste_SktEnYakinOlandanSiralanir_TarihsizlerSonda()
    {
        var sonuc = UrunFiltresi.Uygula(Urunler, null, null, null, Bugun);
        Assert.Equal("Ağrı kesici ilaç", sonuc.First().Ad);
        Assert.Equal("El feneri", sonuc.Last().Ad);
    }

    [Fact]
    public void Durum_30GunSiniriDahil()
    {
        var urun = new Urun { SonKullanmaTarihi = Bugun.AddDays(30) };
        Assert.Equal(UrunDurumlari.Yaklasiyor, urun.DurumHesapla(Bugun));

        urun.SonKullanmaTarihi = Bugun.AddDays(31);
        Assert.Equal(UrunDurumlari.Iyi, urun.DurumHesapla(Bugun));

        urun.SonKullanmaTarihi = Bugun; // Bugün son gün: henüz geçmedi.
        Assert.Equal(UrunDurumlari.Yaklasiyor, urun.DurumHesapla(Bugun));
    }
}
