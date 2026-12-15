using System.Text.Json;

namespace DepremCantasi.Services;

/// <summary>Wikimedia kısa süreliğine çok fazla istek aldığını bildirdi (HTTP 429).</summary>
public class SunucuMesgulException : HttpRequestException
{
    public SunucuMesgulException() : base("Wikimedia şu an yoğun.") { }
}

/// <summary>İnternetten bulunan görsel: dosya içeriği, uzantısı ve nereden geldiği.</summary>
public record BulunanGorsel(byte[] Veri, string Uzanti, string Kaynak);

/// <summary>API cevabından seçilen görsel adresi ve kaynağı (indirmeden önce).</summary>
public record GorselAdayi(string ResimAdresi, string Kaynak);

/// <summary>
/// Kütüphanede olmayan ürünler için internetten görsel bulur.
/// 1) Türkçe Wikipedia'da ürün adını arar, maddenin serbest lisanslı ana görselini alır.
/// 2) Bulamazsa Wikimedia Commons'taki dosyalarda arar (Commons'taki her dosya serbest lisanslıdır).
/// API anahtarı gerekmez. Cevabı yorumlayan metotlar ayrıdır ve internetsiz test edilir.
/// </summary>
public static class GorselBulucu
{
    private const int Genislik = 240; // küçük görsel = daha hızlı indirme

    private static readonly HttpClient Http = YeniIstemci();

    // Aynı ad ikinci kez yazılırsa internete tekrar gidilmez (program açık kaldıkça).
    private static readonly Dictionary<string, BulunanGorsel?> Onbellek = new();

    private static HttpClient YeniIstemci()
    {
        var istemci = new HttpClient { Timeout = TimeSpan.FromSeconds(8) };
        // Wikimedia, kendini tanıtan bir User-Agent ister.
        istemci.DefaultRequestHeaders.UserAgent.ParseAdd("DepremCantasi/1.0 (BPR213 ogrenci projesi)");
        return istemci;
    }

    public static async Task<BulunanGorsel?> BulAsync(string? urunAdi, CancellationToken iptal)
    {
        string arama = UrunKutuphanesi.Normallestir(urunAdi);
        if (arama.Length < 2)
            return null;
        lock (Onbellek)
        {
            if (Onbellek.TryGetValue(arama, out BulunanGorsel? onceki))
                return onceki;
        }

        string wikipedia = "https://tr.wikipedia.org/w/api.php?action=query&format=json&formatversion=2"
            + "&generator=search&gsrlimit=5&prop=pageimages&piprop=thumbnail"
            + $"&pithumbsize={Genislik}&pilicense=free&gsrsearch=" + Uri.EscapeDataString(arama);
        string commons = "https://commons.wikimedia.org/w/api.php?action=query&format=json&formatversion=2"
            + "&generator=search&gsrnamespace=6&gsrlimit=3&prop=imageinfo&iiprop=url"
            + $"&iiurlwidth={Genislik}&gsrsearch=" + Uri.EscapeDataString(arama + " filetype:bitmap");

        // Önce Wikipedia; Commons'a yalnızca gerekirse gidilir (istek sayısı az olsun ki Wikimedia sınırlamasın).
        GorselAdayi? aday = WikipediaAdayiSec(await MetinAlAsync(wikipedia, iptal), arama)
                            ?? CommonsAdayiSec(await MetinAlAsync(commons, iptal), arama);

        BulunanGorsel? sonuc = null;
        if (aday != null)
        {
            byte[] veri = await IstekAtAsync(aday.ResimAdresi, iptal);
            sonuc = new BulunanGorsel(veri, UzantiBul(aday.ResimAdresi), aday.Kaynak);
        }
        lock (Onbellek)
            Onbellek[arama] = sonuc;
        return sonuc;
    }

    private static async Task<string> MetinAlAsync(string adres, CancellationToken iptal) =>
        System.Text.Encoding.UTF8.GetString(await IstekAtAsync(adres, iptal));

    /// <summary>
    /// İsteği atar. Wikimedia "çok fazla istek" (429) derse 1,5 sn bekleyip bir kez daha dener;
    /// yine olmazsa SunucuMesgulException fırlatır ki ekranda doğru mesaj gösterilsin.
    /// </summary>
    private static async Task<byte[]> IstekAtAsync(string adres, CancellationToken iptal)
    {
        for (int deneme = 1; ; deneme++)
        {
            using HttpResponseMessage cevap = await Http.GetAsync(adres, iptal);
            if (cevap.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
            {
                if (deneme == 2)
                    throw new SunucuMesgulException();
                await Task.Delay(1500, iptal);
                continue;
            }
            cevap.EnsureSuccessStatusCode();
            return await cevap.Content.ReadAsByteArrayAsync(iptal);
        }
    }

    /// <summary>
    /// Wikipedia arama cevabından görseli seçer. Başlığı aranan kelimeyle aynı olan madde önce gelir;
    /// yoksa arama sırasında (index) en üstteki, görseli olan madde seçilir.
    /// </summary>
    public static GorselAdayi? WikipediaAdayiSec(string json, string arama)
    {
        using JsonDocument belge = JsonDocument.Parse(json);
        if (!belge.RootElement.TryGetProperty("query", out JsonElement sorgu)
            || !sorgu.TryGetProperty("pages", out JsonElement sayfalar))
            return null;

        var adaylar = new List<(int Sira, string Baslik, string Adres)>();
        foreach (JsonElement sayfa in sayfalar.EnumerateArray())
        {
            if (!sayfa.TryGetProperty("thumbnail", out JsonElement kucuk)
                || !kucuk.TryGetProperty("source", out JsonElement adres))
                continue;
            int sira = sayfa.TryGetProperty("index", out JsonElement i) ? i.GetInt32() : int.MaxValue;
            adaylar.Add((sira, sayfa.GetProperty("title").GetString() ?? "", adres.GetString() ?? ""));
        }
        if (adaylar.Count == 0)
            return null;

        // Yanlış fotoğraf göstermektense hiç göstermemek iyidir: başlığı yazılan adla
        // uyuşmayan maddeler ("üçlü priz" aramasında "Trinity Koleji" gibi) elenir.
        var secilen = adaylar.FirstOrDefault(a => UrunKutuphanesi.Normallestir(a.Baslik) == arama);
        if (secilen.Adres == null)
            secilen = adaylar.Where(a => BaslikUyar(a.Baslik, arama)).OrderBy(a => a.Sira).FirstOrDefault();
        if (secilen.Adres == null)
            return null;
        return new GorselAdayi(secilen.Adres, $"Kaynak: Wikipedia ({secilen.Baslik})");
    }

    /// <summary>
    /// Başlık, yazılan ürünle uyuşuyor mu? Türkçede asıl isim sondadır; yazılanın son kelimesi
    /// (ekleriyle) başlığın son kelimesiyle aynı olmalı: "deniz feneri" ↔ "İskenderiye Feneri" uyar,
    /// "şarj aleti" ↔ "Hızlı şarj" uymaz.
    /// </summary>
    public static bool BaslikUyar(string baslik, string arama)
    {
        string[] b = UrunKutuphanesi.Normallestir(baslik).Split(' ', StringSplitOptions.RemoveEmptyEntries);
        string[] a = arama.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (b.Length == 0 || a.Length == 0)
            return false;
        string bSon = b[^1], aSon = a[^1];
        return UrunKutuphanesi.KelimeUyar(aSon, bSon) || UrunKutuphanesi.KelimeUyar(bSon, aSon);
    }

    /// <summary>
    /// Commons dosya araması cevabından görsel seçer. Dosya adında yazılan ürünün son kelimesi
    /// geçmiyorsa alakasız sayılır ve seçilmez.
    /// </summary>
    public static GorselAdayi? CommonsAdayiSec(string json, string arama)
    {
        using JsonDocument belge = JsonDocument.Parse(json);
        if (!belge.RootElement.TryGetProperty("query", out JsonElement sorgu)
            || !sorgu.TryGetProperty("pages", out JsonElement sayfalar))
            return null;

        string sonKelime = arama.Split(' ', StringSplitOptions.RemoveEmptyEntries).LastOrDefault() ?? "";
        return sayfalar.EnumerateArray()
            .Where(s => s.TryGetProperty("imageinfo", out JsonElement b) && b.GetArrayLength() > 0
                        && b[0].TryGetProperty("thumburl", out _))
            .Where(s => UrunKutuphanesi.Normallestir(s.GetProperty("title").GetString())
                        .Split(' ').Any(k => k.Length > 0 && (UrunKutuphanesi.KelimeUyar(k, sonKelime) || UrunKutuphanesi.KelimeUyar(sonKelime, k))))
            .OrderBy(s => s.TryGetProperty("index", out JsonElement i) ? i.GetInt32() : int.MaxValue)
            .Select(s => new GorselAdayi(
                s.GetProperty("imageinfo")[0].GetProperty("thumburl").GetString() ?? "",
                $"Kaynak: Wikimedia Commons ({(s.GetProperty("title").GetString() ?? "").Replace("File:", "")})"))
            .FirstOrDefault();
    }

    /// <summary>Adresin sonundaki uzantıyı verir; tanınmayan biçimlerde ".jpg" döner.</summary>
    public static string UzantiBul(string adres)
    {
        string yol = Uri.TryCreate(adres, UriKind.Absolute, out Uri? uri) ? uri.AbsolutePath : adres;
        string uzanti = Path.GetExtension(yol).ToLowerInvariant();
        return uzanti is ".jpg" or ".jpeg" or ".png" or ".webp" or ".gif" or ".bmp" ? uzanti : ".jpg";
    }
}
