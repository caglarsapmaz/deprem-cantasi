using DepremCantasi.Services;

namespace DepremCantasi.Tests;

/// <summary>
/// Deprem çantasına saçma ya da uygunsuz ürün eklenemediğini kontrol eder.
/// Gerçek kütüphane dosyası kullanılır.
/// </summary>
public class CantaUygunluguTestleri
{
    private static readonly UrunKutuphanesi Kutuphane = new(UrunKutuphanesi.VarsayilanKlasor());
    private static readonly DateTime GecerliTarih = DateTime.Today.AddMonths(6);

    private static List<string> Dogrula(string ad) =>
        UrunDogrulayici.Dogrula(ad, "Diğer", "1", GecerliTarih, false, out _, Kutuphane);

    [Theory]
    [InlineData("Su 1,5 L")]
    [InlineData("El feneri")]
    [InlineData("kalem piller")]
    [InlineData("İlk yardım çantası")]
    [InlineData("parol")]
    public void CantayaUygunUrun_Kabul(string ad)
    {
        Assert.Empty(Dogrula(ad));
    }

    [Theory]
    [InlineData("Buzdolabı")]
    [InlineData("Televizyon")]
    [InlineData("asdfgh")]
    [InlineData("Playstation")]
    public void ListedeOlmayanUrun_Reddedilir(string ad)
    {
        var hatalar = Dogrula(ad);
        Assert.Single(hatalar);
        Assert.Contains("ürünler arasında yok", hatalar[0]);
    }

    [Theory]
    [InlineData("Jeneratör")]
    [InlineData("laptop")]
    [InlineData("Elektrikli su ısıtıcısı")]
    [InlineData("vape")]
    [InlineData("Ekmek")]
    public void CantayaKonmayacakUrun_NedeniyleReddedilir(string ad)
    {
        var hatalar = Dogrula(ad);
        Assert.Single(hatalar);
        Assert.Contains("deprem çantasına konmaz", hatalar[0]);
    }

    [Fact]
    public void UygunsuzListesindekiHerAd_KutuphanedeVar()
    {
        foreach (string ad in UrunDogrulayici.CantayaUygunDegil.Keys)
            Assert.Contains(Kutuphane.Urunler, u => u.Ad == ad);
    }

    [Fact]
    public void KutuphaneVerilmezse_AdKisitlamasiYapilmaz()
    {
        Assert.Empty(UrunDogrulayici.Dogrula("Televizyon", "Diğer", "1", GecerliTarih, false, out _));
    }
}
