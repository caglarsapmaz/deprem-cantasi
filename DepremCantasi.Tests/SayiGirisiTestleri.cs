using DepremCantasi.Services;

namespace DepremCantasi.Tests;

/// <summary>
/// Miktar alanına harf yazılamamasını sağlayan kuralların testleri.
/// </summary>
public class SayiGirisiTestleri
{
    [Theory]
    [InlineData("0")]
    [InlineData("7")]
    [InlineData("123")]
    public void Rakamlar_KabulEdilir(string giris)
    {
        Assert.True(SayiGirisi.GirisKabulEdilir(giris));
    }

    [Theory]
    [InlineData("a")]
    [InlineData("ş")]     // Türkçe harf
    [InlineData("İ")]
    [InlineData(" ")]     // boşluk
    [InlineData("-")]     // eksi işareti: negatif miktar yazılamasın
    [InlineData(",")]     // ondalık: miktar tam sayı
    [InlineData(".")]
    [InlineData("٣")]     // Arapça 3: char.IsDigit true der ama TryParse okuyamaz
    [InlineData("1a")]    // içinde tek harf bile varsa reddedilir
    public void RakamOlmayanKarakter_Reddedilir(string giris)
    {
        Assert.False(SayiGirisi.GirisKabulEdilir(giris));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void BosGiris_Engellenmez(string? giris)
    {
        Assert.True(SayiGirisi.GirisKabulEdilir(giris));
    }

    [Theory]
    [InlineData("12 adet", "12")]
    [InlineData("üç", "")]
    [InlineData("1a2b3", "123")]
    [InlineData("-5", "5")]
    [InlineData("1.000", "1000")]
    [InlineData("42", "42")]
    [InlineData(null, "")]
    public void Yapistirilan_MetindenSadeceRakamlarKalir(string? metin, string beklenen)
    {
        Assert.Equal(beklenen, SayiGirisi.SadeceRakamlar(metin));
    }

    [Fact]
    public void TemizlenenMetin_DogrulayicidanGecer()
    {
        // "6 şişe" yapıştırılınca kutuda "6" kalır ve kayıt sorunsuz yapılır.
        string temiz = SayiGirisi.SadeceRakamlar("6 şişe");

        var hatalar = UrunDogrulayici.Dogrula("Su 1,5 L", "Su", temiz,
            DateTime.Today.AddMonths(6), false, out int miktar);

        Assert.Empty(hatalar);
        Assert.Equal(6, miktar);
    }
}
