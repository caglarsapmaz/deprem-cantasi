using DepremCantasi.Models;
using DepremCantasi.Services;

namespace DepremCantasi.Tests;

/// <summary>
/// Hazır ürün kütüphanesinin testleri. Uygulamayla gelen gerçek kütüphane dosyası kullanılır
/// (derleme sırasında test klasörüne de kopyalanır).
/// </summary>
public class KutuphaneTestleri
{
    private static readonly UrunKutuphanesi Kutuphane = new(UrunKutuphanesi.VarsayilanKlasor());

    [Fact]
    public void Kutuphane_YuklenirVeYuzlerceUrunIcerir()
    {
        Assert.True(Kutuphane.Urunler.Count >= 200, $"Kütüphanede {Kutuphane.Urunler.Count} ürün var.");
    }

    [Fact]
    public void HerUrunun_FotografDosyasiVar_VeKategorisiGecerli()
    {
        foreach (KutuphaneUrunu urun in Kutuphane.Urunler)
        {
            Assert.True(File.Exists(Kutuphane.FotoYolu(urun)), $"{urun.Ad}: fotoğraf dosyası yok.");
            Assert.Contains(urun.Kategori, Kategoriler.Hepsi);
        }
    }

    [Fact]
    public void HerFotografin_LisansYazarVeKaynakBilgisiVar()
    {
        foreach (KutuphaneUrunu urun in Kutuphane.Urunler)
        {
            Assert.False(string.IsNullOrWhiteSpace(urun.Lisans), $"{urun.Ad}: lisans yok.");
            Assert.False(string.IsNullOrWhiteSpace(urun.FotoYazari), $"{urun.Ad}: yazar yok.");
            Assert.StartsWith("https://", urun.Kaynak);
        }
    }

    [Fact]
    public void AyniAdVeyaEsAnlamli_IkiFarkliUrunuGostermez()
    {
        // Bir kelime iki ürüne birden ait olursa hangisinin geleceği belirsiz olur.
        var sahibi = new Dictionary<string, string>();
        foreach (KutuphaneUrunu urun in Kutuphane.Urunler)
        {
            foreach (string anahtar in urun.Anahtarlar.Prepend(urun.Ad).Select(UrunKutuphanesi.Normallestir).Distinct())
            {
                if (sahibi.TryGetValue(anahtar, out string? diger))
                    Assert.Fail($"\"{anahtar}\" hem {diger} hem {urun.Ad} ürününde var.");
                sahibi[anahtar] = urun.Ad;
            }
        }
    }

    [Theory]
    [InlineData("Su 1,5 L", "İçme suyu")]                         // miktar ve birim atılır
    [InlineData("EL FENERİ", "El feneri")]                        // Türkçe büyük İ
    [InlineData("Konserve ton balığı", "Ton balığı konservesi")]  // eş anlamlı tam eşleşme
    [InlineData("6'lı paket ıslak mendil", "Islak mendil")]       // cümle içinde geçen en uzun ad
    [InlineData("parol", "Ağrı kesici")]                          // marka adı eş anlamlı olarak
    [InlineData("Kedi maması 2 kg", "Kedi maması")]
    [InlineData("acil durum düdüğü", "Düdük")]
    [InlineData("ağrı kesici ilaç", "Ağrı kesici")]
    [InlineData("piller", "Pil")]                                 // çoğul eki
    [InlineData("ilaçlar", "Ağrı kesici")]
    [InlineData("suyu", "İçme suyu")]                             // kaynaştırma harfi (y)
    [InlineData("acil düdüğü", "Düdük")]                          // k → ğ yumuşaması
    [InlineData("kalem pil", "Pil")]                              // asıl isim sonda
    [InlineData("üçlü priz", "Üçlü priz")]
    [InlineData("telefon şarj aleti", "Şarj aleti")]
    [InlineData("sigara", "Sigara")]
    public void Bul_DogruKutuphaneUrununuVerir(string yazilan, string beklenen)
    {
        Assert.Equal(beklenen, Kutuphane.Bul(yazilan)?.Ad);
    }

    [Theory]
    [InlineData("uzay mekiği")]
    [InlineData("buzdolabı")]
    [InlineData("ton balığı salatası")]  // asıl isim "salata": konserve değil
    [InlineData("balık")]                // "bal" + "ık" bir ek değil
    [InlineData("")]
    [InlineData(null)]
    [InlineData("12 adet")]
    public void Bul_KutuphanedeOlmayanUrundeNullDoner(string? yazilan)
    {
        Assert.Null(Kutuphane.Bul(yazilan));
    }

    [Theory]
    [InlineData("Su 1,5 L", "su")]
    [InlineData("  KONSERVE Ton Balığı! ", "konserve ton balığı")]
    [InlineData("İLAÇ", "ilaç")]
    [InlineData("Pil (AA) x4", "pil aa")]
    [InlineData("500 ml", "")]
    public void Normallestir_KarsilastirmayaHazirlar(string metin, string beklenen)
    {
        Assert.Equal(beklenen, UrunKutuphanesi.Normallestir(metin));
    }

    [Fact]
    public void Oneri_YazilanParcayiAdinVeEsAnlamlilarinIcindeArar()
    {
        KutuphaneUrunu fener = Kutuphane.Urunler.Single(u => u.Ad == "El feneri");
        KutuphaneUrunu agri = Kutuphane.Urunler.Single(u => u.Ad == "Ağrı kesici");

        Assert.True(UrunKutuphanesi.OneriyeUyar("FEN", fener));
        Assert.True(UrunKutuphanesi.OneriyeUyar("parasetamol", agri)); // eş anlamlıdan
        Assert.False(UrunKutuphanesi.OneriyeUyar("battaniye", fener));
    }

    [Fact]
    public void KutuphaneKlasoruYoksa_BosListeyleCalisir()
    {
        var bos = new UrunKutuphanesi(Path.Combine(Path.GetTempPath(), "olmayan_" + Guid.NewGuid()));

        Assert.Empty(bos.Urunler);
        Assert.Null(bos.Bul("su"));
    }
}
