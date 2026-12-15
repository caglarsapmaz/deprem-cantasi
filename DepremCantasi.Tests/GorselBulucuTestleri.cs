using DepremCantasi.Services;

namespace DepremCantasi.Tests;

/// <summary>
/// İnternetten görsel bulmanın, cevabı yorumlayan kısmının testleri.
/// Gerçek internete çıkılmaz; Wikipedia/Commons'un döndürdüğü biçimde örnek JSON kullanılır.
/// </summary>
public class GorselBulucuTestleri
{
    private const string WikipediaCevabi = """
    {"query":{"pages":[
      {"pageid":1,"title":"Fener","index":1},
      {"pageid":2,"title":"İskenderiye Feneri","index":2,
       "thumbnail":{"source":"https://upload.wikimedia.org/a/Lighthouse.png","width":300,"height":255}},
      {"pageid":3,"title":"El feneri","index":3,
       "thumbnail":{"source":"https://upload.wikimedia.org/b/Taschenlampe.jpg?x=1","width":300,"height":201}}
    ]}}
    """;

    [Fact]
    public void Wikipedia_BasligiAynenTutanMaddeyiSecer()
    {
        GorselAdayi? aday = GorselBulucu.WikipediaAdayiSec(WikipediaCevabi, "el feneri");

        Assert.NotNull(aday);
        Assert.Equal("https://upload.wikimedia.org/b/Taschenlampe.jpg?x=1", aday!.ResimAdresi);
        Assert.Equal("Kaynak: Wikipedia (El feneri)", aday.Kaynak);
    }

    [Fact]
    public void Wikipedia_TamEslesmeYoksa_GorseliOlanEnUstSonucuSecer()
    {
        GorselAdayi? aday = GorselBulucu.WikipediaAdayiSec(WikipediaCevabi, "deniz feneri");

        Assert.Equal("Kaynak: Wikipedia (İskenderiye Feneri)", aday?.Kaynak); // "Fener"in görseli yok, atlanır
    }

    [Fact]
    public void Wikipedia_BasligiUyusmayanSonuclariReddeder()
    {
        // "üçlü priz" aranınca gelen alakasız maddelerin fotoğrafı gösterilmez.
        const string json = """
        {"query":{"pages":[
          {"title":"Trinity Koleji, Cambridge","index":1,"thumbnail":{"source":"https://upload.wikimedia.org/T.jpg"}},
          {"title":"Kalsiyum nitrat","index":2,"thumbnail":{"source":"https://upload.wikimedia.org/K.jpg"}}
        ]}}
        """;

        Assert.Null(GorselBulucu.WikipediaAdayiSec(json, "üçlü priz"));
    }

    [Theory]
    [InlineData("İskenderiye Feneri", "deniz feneri", true)]
    [InlineData("Priz", "üçlü priz", true)]
    [InlineData("Piller", "pil", true)]          // ekli hali
    [InlineData("Hızlı şarj", "şarj aleti", false)]
    [InlineData("Trinity Koleji, Cambridge", "üçlü priz", false)]
    public void BaslikUyar_SonKelimeyeBakar(string baslik, string arama, bool beklenen)
    {
        Assert.Equal(beklenen, GorselBulucu.BaslikUyar(baslik, arama));
    }

    [Fact]
    public void Commons_DosyaAdindaUrunGecmiyorsaSecmez()
    {
        const string json = """
        {"query":{"pages":[
          {"title":"File:Sunset over Istanbul.jpg","index":1,"imageinfo":[{"thumburl":"https://upload.wikimedia.org/S.jpg"}]}
        ]}}
        """;

        Assert.Null(GorselBulucu.CommonsAdayiSec(json, "kedi"));
    }

    [Theory]
    [InlineData("""{"batchcomplete":true}""")]                                      // hiç sonuç yok
    [InlineData("""{"query":{"pages":[{"pageid":1,"title":"Fener","index":1}]}}""")] // sonuç var, görsel yok
    public void Wikipedia_GorselYoksaNullDoner(string json)
    {
        Assert.Null(GorselBulucu.WikipediaAdayiSec(json, "fener"));
    }

    [Fact]
    public void Commons_SirasiEnUstteOlanDosyayiSecer()
    {
        const string json = """
        {"query":{"pages":[
          {"title":"File:B.jpg","index":2,"imageinfo":[{"thumburl":"https://upload.wikimedia.org/B.jpg"}]},
          {"title":"File:A kedi.jpg","index":1,"imageinfo":[{"thumburl":"https://upload.wikimedia.org/A.jpg"}]}
        ]}}
        """;

        GorselAdayi? aday = GorselBulucu.CommonsAdayiSec(json, "kedi");

        Assert.Equal("https://upload.wikimedia.org/A.jpg", aday?.ResimAdresi);
        Assert.Equal("Kaynak: Wikimedia Commons (A kedi.jpg)", aday?.Kaynak);
    }

    [Theory]
    [InlineData("https://upload.wikimedia.org/x/Foto.JPG?utm_source=tr", ".jpg")]
    [InlineData("https://upload.wikimedia.org/x/Logo.svg.png", ".png")]
    [InlineData("https://upload.wikimedia.org/x/Resim.webp", ".webp")]
    [InlineData("https://upload.wikimedia.org/x/dosya.tif", ".jpg")] // tanınmayan biçim
    [InlineData("https://upload.wikimedia.org/x/uzantisiz", ".jpg")]
    public void UzantiBul_AdresinSonundakiBicimiVerir(string adres, string beklenen)
    {
        Assert.Equal(beklenen, GorselBulucu.UzantiBul(adres));
    }

    [Theory]
    [InlineData("")]
    [InlineData("x")]
    [InlineData("12 adet")]
    public async Task CokKisaAd_IcinInterneteCikilmaz(string ad)
    {
        // Ad 2 harften kısaysa hiç istek atılmadan null döner.
        Assert.Null(await GorselBulucu.BulAsync(ad, CancellationToken.None));
    }
}
