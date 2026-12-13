using DepremCantasi.Services;

namespace DepremCantasi.Tests;

public class DogrulamaTestleri
{
    private static readonly DateTime GecerliTarih = DateTime.Today.AddMonths(6);

    [Fact]
    public void GecerliUrun_HataVermez_VeMiktariCevirir()
    {
        var hatalar = UrunDogrulayici.Dogrula("Su 1,5 L", "Su", " 6 ", GecerliTarih, false, out int miktar);

        Assert.Empty(hatalar);
        Assert.Equal(6, miktar);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void BosAd_Reddedilir(string? ad)
    {
        var hatalar = UrunDogrulayici.Dogrula(ad, "Su", "1", GecerliTarih, false, out _);
        Assert.Contains("Ürün adı zorunludur.", hatalar);
    }

    [Fact]
    public void KategoriSecilmemis_Reddedilir()
    {
        var hatalar = UrunDogrulayici.Dogrula("Su", null, "1", GecerliTarih, false, out _);
        Assert.Contains("Bir kategori seçin.", hatalar);
    }

    [Theory]
    [InlineData("üç")]
    [InlineData("2,5")]
    [InlineData("abc")]
    public void SayiOlmayanMiktar_Reddedilir(string miktarMetni)
    {
        var hatalar = UrunDogrulayici.Dogrula("Su", "Su", miktarMetni, GecerliTarih, false, out _);
        Assert.Contains("Miktar tam sayı olmalı (örnek: 3).", hatalar);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-4")]
    [InlineData("1000")]
    public void AralikDisiMiktar_Reddedilir(string miktarMetni)
    {
        var hatalar = UrunDogrulayici.Dogrula("Su", "Su", miktarMetni, GecerliTarih, false, out _);
        Assert.Contains("Miktar 1 ile 999 arasında olmalı.", hatalar);
    }

    [Fact]
    public void TarihSecilmemis_VeSktYokIsaretsiz_Reddedilir()
    {
        var hatalar = UrunDogrulayici.Dogrula("Su", "Su", "1", null, false, out _);
        Assert.Single(hatalar);
        Assert.StartsWith("Son kullanma tarihini seçin", hatalar[0]);
    }

    [Fact]
    public void SktYokIsaretliyse_TarihIstenmez()
    {
        var hatalar = UrunDogrulayici.Dogrula("El feneri", "Pil ve aydınlatma", "1", null, true, out _);
        Assert.Empty(hatalar);
    }

    [Fact]
    public void YazimHatasiOlanUzakTarih_Reddedilir()
    {
        // 2027 yerine yanlışlıkla 2207 yazılmış.
        var hatalar = UrunDogrulayici.Dogrula("Su", "Su", "1", new DateTime(2207, 1, 1), false, out _);
        Assert.Single(hatalar);
        Assert.StartsWith("Son kullanma tarihi", hatalar[0]);
    }

    [Fact]
    public void BirdenFazlaHata_HepsiBirlikteListelenir()
    {
        var hatalar = UrunDogrulayici.Dogrula("", null, "x", null, false, out _);
        Assert.Equal(4, hatalar.Count);
    }
}
