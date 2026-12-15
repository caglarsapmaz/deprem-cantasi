using DepremCantasi.Models;
using DepremCantasi.Services;

namespace DepremCantasi.Tests;

/// <summary>
/// Ürün fotoğraflarının diske yazılması, JSON'da saklanması ve silinmesi.
/// Her test kendi geçici klasörünü kullanır; gerçek verilere dokunulmaz.
/// </summary>
public class FotografTestleri : IDisposable
{
    private readonly string klasor;
    private readonly string dosyaYolu;
    private static readonly byte[] SahteResim = { 0xFF, 0xD8, 0xFF, 0x01, 0x02, 0x03 };

    public FotografTestleri()
    {
        klasor = Path.Combine(Path.GetTempPath(), "DepremCantasiFoto_" + Guid.NewGuid().ToString("N"));
        dosyaYolu = Path.Combine(klasor, "urunler.json");
    }

    public void Dispose()
    {
        if (Directory.Exists(klasor))
            Directory.Delete(klasor, recursive: true);
    }

    private static Urun OrnekUrun(string ad = "El feneri") => new()
    {
        Ad = ad,
        Kategori = "Pil ve aydınlatma",
        Miktar = 1,
        SonKullanmaTarihi = null
    };

    [Fact]
    public void Fotograf_KlasoreYazilir_JsondaAdiSaklanir_YenidenAcilistaBaglanir()
    {
        var depo = new UrunDeposu(dosyaYolu);
        Urun urun = OrnekUrun();

        depo.FotografiYaz(urun, SahteResim, ".jpg", "Kütüphaneden");
        depo.Ekle(urun);

        string beklenenDosya = Path.Combine(klasor, "fotograflar", urun.Id.ToString("N") + ".jpg");
        Assert.Equal(SahteResim, File.ReadAllBytes(beklenenDosya));

        // JSON'a resmin kendisi değil, sadece dosya adı yazılır.
        string json = File.ReadAllText(dosyaYolu);
        Assert.Contains($"\"Fotograf\": \"{urun.Id:N}.jpg\"", json);
        Assert.DoesNotContain("FotografTamYolu", json);

        // Uygulamayı kapatıp açmak gibi: yeni depo aynı dosyadan okur, tam yol yeniden bağlanır.
        Urun okunan = new UrunDeposu(dosyaYolu).Urunler.Single();
        Assert.Equal(beklenenDosya, okunan.FotografTamYolu);
        Assert.Equal("Kütüphaneden", okunan.FotografKaynagi);
    }

    [Fact]
    public void UrunSilinince_FotografDosyasiDaSilinir()
    {
        var depo = new UrunDeposu(dosyaYolu);
        Urun urun = OrnekUrun();
        depo.FotografiYaz(urun, SahteResim, ".png", null);
        depo.Ekle(urun);
        string foto = urun.FotografTamYolu!;
        Assert.True(File.Exists(foto));

        depo.Sil(urun.Id);

        Assert.False(File.Exists(foto));
    }

    [Fact]
    public void FotografDegisip_UzantiFarkliysa_EskiDosyaKalmaz()
    {
        var depo = new UrunDeposu(dosyaYolu);
        Urun urun = OrnekUrun();
        depo.FotografiYaz(urun, SahteResim, ".png", null);
        depo.Ekle(urun);
        string eski = urun.FotografTamYolu!;

        depo.FotografiYaz(urun, SahteResim, ".jpg", "Senin fotoğrafın");
        depo.Guncelle(urun);

        Assert.False(File.Exists(eski));
        Assert.EndsWith(".jpg", urun.FotografTamYolu);
        Assert.Single(Directory.GetFiles(depo.FotografKlasoru));
    }

    [Fact]
    public void FotografKaldirilinca_DosyaSilinir_AlanlarBosalir()
    {
        var depo = new UrunDeposu(dosyaYolu);
        Urun urun = OrnekUrun();
        depo.FotografiYaz(urun, SahteResim, ".jpg", "Kütüphaneden");
        depo.Ekle(urun);

        depo.FotografiYaz(urun, null, null, null);
        depo.Guncelle(urun);

        Assert.Null(urun.Fotograf);
        Assert.Null(urun.FotografKaynagi);
        Assert.Null(urun.FotografTamYolu);
        Assert.Empty(Directory.GetFiles(depo.FotografKlasoru));
    }

    [Fact]
    public void ElleDegistirilmisYol_FotografKlasorununDisinaCikamaz()
    {
        // Biri JSON'a "../../gizli.jpg" yazsa bile yalnızca dosya adı kullanılır.
        Directory.CreateDirectory(klasor);
        File.WriteAllText(dosyaYolu, """
        [{"Id":"6f1c3f2e-1111-4a3b-9c55-1234567890ab","Ad":"Kalem","Kategori":"Diğer","Miktar":1,
          "Fotograf":"../../gizli.jpg"}]
        """);

        Urun okunan = new UrunDeposu(dosyaYolu).Urunler.Single();

        Assert.Equal(Path.Combine(klasor, "fotograflar", "gizli.jpg"), okunan.FotografTamYolu);
    }

    [Fact]
    public void FotografAlaniOlmayanEskiJson_SorunsuzOkunur()
    {
        Directory.CreateDirectory(klasor);
        File.WriteAllText(dosyaYolu, """
        [{"Id":"6f1c3f2e-2222-4a3b-9c55-1234567890ab","Ad":"Su","Kategori":"Su","Miktar":6,
          "SonKullanmaTarihi":"2027-02-01T00:00:00"}]
        """);

        Urun okunan = new UrunDeposu(dosyaYolu).Urunler.Single();

        Assert.Equal("Su", okunan.Ad);
        Assert.Null(okunan.Fotograf);
        Assert.Null(okunan.FotografTamYolu);
    }
}
