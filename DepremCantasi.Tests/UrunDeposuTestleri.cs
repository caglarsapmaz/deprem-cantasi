using DepremCantasi.Models;
using DepremCantasi.Services;

namespace DepremCantasi.Tests;

/// <summary>
/// JSON ile saklama ve CRUD testleri. Her test kendi geçici klasörünü kullanır,
/// böylece gerçek kayıt dosyasına dokunulmaz.
/// </summary>
public class UrunDeposuTestleri : IDisposable
{
    private readonly string klasor;
    private readonly string dosyaYolu;

    public UrunDeposuTestleri()
    {
        klasor = Path.Combine(Path.GetTempPath(), "DepremCantasiTest_" + Guid.NewGuid().ToString("N"));
        dosyaYolu = Path.Combine(klasor, "urunler.json");
    }

    public void Dispose()
    {
        if (Directory.Exists(klasor))
            Directory.Delete(klasor, recursive: true);
    }

    private static Urun OrnekUrun(string ad, string kategori = "Su", DateTime? skt = null) => new()
    {
        Ad = ad,
        Kategori = kategori,
        Miktar = 2,
        SonKullanmaTarihi = skt ?? new DateTime(2027, 6, 1)
    };

    [Fact]
    public void DosyaYoksa_BosListeyleBaslar()
    {
        var depo = new UrunDeposu(dosyaYolu);

        Assert.Empty(depo.Urunler);
        Assert.False(File.Exists(dosyaYolu)); // Sadece okumak dosya oluşturmaz.
    }

    [Fact]
    public void Ekle_DosyayaYazar_VeYenidenAcilistaYuklenir()
    {
        var depo = new UrunDeposu(dosyaYolu);
        var urun = OrnekUrun("Şişe su 1,5 L");
        urun.Not = "Çantanın ön gözünde";
        depo.Ekle(urun);

        // Uygulamayı kapatıp açmak = aynı dosyadan yeni bir depo oluşturmak.
        var yeniAcilis = new UrunDeposu(dosyaYolu);

        Urun okunan = Assert.Single(yeniAcilis.Urunler);
        Assert.Equal(urun.Id, okunan.Id);
        Assert.Equal("Şişe su 1,5 L", okunan.Ad);
        Assert.Equal("Çantanın ön gözünde", okunan.Not);
        Assert.Equal(new DateTime(2027, 6, 1), okunan.SonKullanmaTarihi);
    }

    [Fact]
    public void JsonDosyasi_TurkceKarakterleriOkunakliYazar()
    {
        var depo = new UrunDeposu(dosyaYolu);
        depo.Ekle(OrnekUrun("İlk yardım çantası", "İlk yardım ve ilaç"));

        string json = File.ReadAllText(dosyaYolu);
        Assert.Contains("İlk yardım çantası", json);
    }

    [Fact]
    public void SktOlmayanUrun_NullOlarakSaklanir()
    {
        var depo = new UrunDeposu(dosyaYolu);
        var fener = OrnekUrun("El feneri", "Pil ve aydınlatma");
        fener.SonKullanmaTarihi = null;
        depo.Ekle(fener);

        var yeniAcilis = new UrunDeposu(dosyaYolu);
        Assert.Null(Assert.Single(yeniAcilis.Urunler).SonKullanmaTarihi);
    }

    [Fact]
    public void Guncelle_DosyayaYazilir()
    {
        var depo = new UrunDeposu(dosyaYolu);
        var urun = OrnekUrun("Konserve");
        depo.Ekle(urun);

        var guncel = OrnekUrun("Konserve fasulye", "Gıda");
        guncel.Id = urun.Id;
        guncel.Miktar = 5;
        depo.Guncelle(guncel);

        Urun okunan = Assert.Single(new UrunDeposu(dosyaYolu).Urunler);
        Assert.Equal("Konserve fasulye", okunan.Ad);
        Assert.Equal("Gıda", okunan.Kategori);
        Assert.Equal(5, okunan.Miktar);
    }

    [Fact]
    public void Sil_DosyayaYazilir()
    {
        var depo = new UrunDeposu(dosyaYolu);
        var urun = OrnekUrun("Düdük");
        depo.Ekle(urun);

        Assert.True(depo.Sil(urun.Id));

        Assert.Empty(new UrunDeposu(dosyaYolu).Urunler);
    }

    /// <summary>
    /// Hocanın 3. sorusu: Filtre açıkken benzer adlı iki kayıttan seçileni silmek.
    /// Filtrelenmiş listede ikinci sıradaki ürün, tüm listede başka sıradadır.
    /// Id ile sildiğimiz için doğru ürün silinir.
    /// </summary>
    [Fact]
    public void FiltreAcikken_SeciliUrunIdIleSilinir_BenzerAdliKayitKalir()
    {
        var depo = new UrunDeposu(dosyaYolu);
        depo.Ekle(OrnekUrun("Bisküvi", "Gıda", new DateTime(2027, 1, 1)));
        depo.Ekle(OrnekUrun("Su 1,5 L", "Su", new DateTime(2027, 2, 1)));
        depo.Ekle(OrnekUrun("Su 0,5 L", "Su", new DateTime(2027, 3, 1)));

        // Ekranda "Su" araması açık: [Su 1,5 L, Su 0,5 L]
        var ekrandakiListe = UrunFiltresi.Uygula(depo.Urunler, "su", null, null, new DateTime(2026, 12, 14));
        Urun secilen = ekrandakiListe[1]; // Kullanıcı "Su 0,5 L"yi seçti (ekranda 2. sıra).
        Assert.Equal("Su 0,5 L", secilen.Ad);

        // Tüm listede 2. sıradaki ürün "Su 1,5 L"dir; sıraya göre silseydik yanlış ürün giderdi.
        Assert.Equal("Su 1,5 L", depo.Urunler[1].Ad);

        depo.Sil(secilen.Id);

        var kalanAdlar = new UrunDeposu(dosyaYolu).Urunler.Select(u => u.Ad).ToList();
        Assert.Contains("Su 1,5 L", kalanAdlar);
        Assert.Contains("Bisküvi", kalanAdlar);
        Assert.DoesNotContain("Su 0,5 L", kalanAdlar);
    }

    [Fact]
    public void BozukJson_YedeklenirVeBosListeyleBaslar()
    {
        Directory.CreateDirectory(klasor);
        File.WriteAllText(dosyaYolu, "{ bu geçerli bir json değil");

        var depo = new UrunDeposu(dosyaYolu);

        Assert.Empty(depo.Urunler);
        Assert.NotNull(depo.BozukDosyaYedegi);
        Assert.True(File.Exists(depo.BozukDosyaYedegi)); // Eski veri kaybolmadı.
    }

    [Fact]
    public void KlasorYoksa_IlkKayittaOlusturulur()
    {
        Assert.False(Directory.Exists(klasor));

        new UrunDeposu(dosyaYolu).Ekle(OrnekUrun("Battaniye", "Giysi ve battaniye"));

        Assert.True(File.Exists(dosyaYolu));
    }
}
