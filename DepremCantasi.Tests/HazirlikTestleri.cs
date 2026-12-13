using DepremCantasi.Models;
using DepremCantasi.Services;

namespace DepremCantasi.Tests;

public class HazirlikTestleri
{
    private static readonly DateTime Bugun = new(2026, 12, 14);

    private static Urun U(string kategori, int? kalanGun) => new()
    {
        Ad = kategori + " ürünü",
        Kategori = kategori,
        Miktar = 1,
        SonKullanmaTarihi = kalanGun is null ? null : Bugun.AddDays(kalanGun.Value)
    };

    [Fact]
    public void BosCanta_YuzdeSifir_HepsiEksik()
    {
        var bos = new List<Urun>();
        Assert.Equal(0, HazirlikHesaplayici.Yuzde(bos, Bugun));
        Assert.Equal(6, HazirlikHesaplayici.EksikTemelKategoriler(bos, Bugun).Count);
    }

    [Fact]
    public void SuresiGecenUrun_IhtiyaciKarsilamaz()
    {
        // İlaç var ama süresi geçmiş: "İlk yardım ve ilaç" hâlâ eksik sayılır.
        var urunler = new List<Urun> { U("Su", 100), U("İlk yardım ve ilaç", -1) };

        var eksikler = HazirlikHesaplayici.EksikTemelKategoriler(urunler, Bugun);

        Assert.DoesNotContain("Su", eksikler);
        Assert.Contains("İlk yardım ve ilaç", eksikler);
        Assert.Equal(1, HazirlikHesaplayici.KarsilananSayi(urunler, Bugun));
    }

    [Fact]
    public void YaklasanVeTarihsizUrunler_Sayilir()
    {
        // 30 gün içinde bitecek ürün hâlâ kullanılabilir; tarihi olmayan ürün de sayılır.
        var urunler = new List<Urun> { U("Gıda", 5), U("Pil ve aydınlatma", null) };
        Assert.Equal(2, HazirlikHesaplayici.KarsilananSayi(urunler, Bugun));
    }

    [Fact]
    public void AltiTemelIhtiyacinUcu_YuzdeElli()
    {
        var urunler = new List<Urun> { U("Su", 100), U("Gıda", 100), U("Hijyen", null) };
        Assert.Equal(50, HazirlikHesaplayici.Yuzde(urunler, Bugun));
    }

    [Fact]
    public void TemelOlmayanKategori_SkoruEtkilemez()
    {
        var urunler = new List<Urun> { U("Giysi ve battaniye", null), U("Diğer", null) };
        Assert.Equal(0, HazirlikHesaplayici.Yuzde(urunler, Bugun));
    }

    [Fact]
    public void HepsiKarsilaninca_YuzdeYuz()
    {
        var urunler = Kategoriler.Temel.Select(k => U(k, 200)).ToList();
        Assert.Equal(100, HazirlikHesaplayici.Yuzde(urunler, Bugun));
        Assert.Empty(HazirlikHesaplayici.EksikTemelKategoriler(urunler, Bugun));
    }

    [Fact]
    public void HerKategorininKendiRengiVar_BilinmeyenDigerSayilir()
    {
        // İkonun kendisi (Geometry) Avalonia'nın çizim motoru olmadan oluşturulamaz;
        // bu yüzden burada kategori-renk eşlemesini test ediyoruz.
        var renkler = Kategoriler.Hepsi.Select(KategoriStili.Renk).ToList();
        Assert.Equal(renkler.Count, renkler.Distinct().Count()); // Her kategori farklı renkte.

        Assert.Equal(KategoriStili.Renk("Diğer"), KategoriStili.Renk("olmayan kategori"));
        Assert.Equal(KategoriStili.Zemin("Diğer"), KategoriStili.Zemin("olmayan kategori"));
    }
}
