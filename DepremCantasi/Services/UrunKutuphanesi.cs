using System.Globalization;
using System.Text;
using System.Text.Json;

namespace DepremCantasi.Services;

/// <summary>Kütüphanedeki tek bir hazır ürün: adı, kategorisi, eş anlamlıları ve fotoğrafı.</summary>
public class KutuphaneUrunu
{
    public string Ad { get; init; } = "";
    public string Kategori { get; init; } = "";
    public string[] Anahtarlar { get; init; } = Array.Empty<string>();
    public string Foto { get; init; } = "";        // Kutuphane/foto klasöründeki dosya adı
    public string FotoYazari { get; init; } = "";  // Wikimedia Commons'taki yazar
    public string Lisans { get; init; } = "";      // ör. CC BY-SA 4.0
    public string Kaynak { get; init; } = "";      // fotoğrafın Commons sayfası

    public override string ToString() => Ad;
}

/// <summary>
/// Uygulamayla birlikte gelen hazır ürün kütüphanesi (Kutuphane/kutuphane.json + foto klasörü).
/// Kullanıcı bir ürün adı yazınca, ad ya da eş anlamlılarından biri eşleşirse fotoğraf ve kategori
/// buradan gelir; internete gerek kalmaz.
/// </summary>
public class UrunKutuphanesi
{
    private static readonly CultureInfo Turkce = new("tr-TR");

    // Ürün adlarında eşleşmeyi bozan miktar/birim kelimeleri ("Su 1,5 L" → "su").
    private static readonly HashSet<string> BirimKelimeleri = new()
    {
        "l", "lt", "litre", "litrelik", "ml", "cl", "g", "gr", "gram", "gramlık", "kg", "mg",
        "adet", "paket", "pk", "x", "cm", "mm", "li", "lı", "lu", "lü", "lik", "lık"
    };

    private readonly List<KutuphaneUrunu> urunler = new();

    public string Klasor { get; }
    public IReadOnlyList<KutuphaneUrunu> Urunler => urunler;

    public UrunKutuphanesi(string klasor)
    {
        Klasor = klasor;
        string dosya = Path.Combine(klasor, "kutuphane.json");
        if (!File.Exists(dosya))
            return; // kütüphane yoksa uygulama yine çalışır, sadece öneri gelmez

        var ayarlar = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        var okunan = JsonSerializer.Deserialize<List<KutuphaneUrunu>>(File.ReadAllText(dosya), ayarlar);
        if (okunan != null)
            urunler.AddRange(okunan);
    }

    /// <summary>Kütüphane, programın yanındaki Kutuphane klasöründedir (derlerken oraya kopyalanır).</summary>
    public static string VarsayilanKlasor() => Path.Combine(AppContext.BaseDirectory, "Kutuphane");

    public string FotoYolu(KutuphaneUrunu urun) => Path.Combine(Klasor, "foto", Path.GetFileName(urun.Foto));

    /// <summary>
    /// Ürün adını karşılaştırmaya hazırlar: Türkçe küçük harf, harf dışı karakterler boşluk,
    /// miktar ve birimler atılır. Örnek: "Su 1,5 L" → "su", "KONSERVE Ton Balığı!" → "konserve ton balığı".
    /// </summary>
    public static string Normallestir(string? metin)
    {
        if (string.IsNullOrWhiteSpace(metin))
            return "";

        var sb = new StringBuilder();
        foreach (char c in metin.ToLower(Turkce))
            sb.Append(char.IsLetter(c) ? c : ' ');

        var kelimeler = sb.ToString()
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Where(k => !BirimKelimeleri.Contains(k));
        return string.Join(' ', kelimeler);
    }

    /// <summary>
    /// Yazılan ada en uygun kütüphane ürününü bulur, yoksa null döner.
    /// 1) Ad ya da eş anlamlılardan biri bütün olarak eşleşirse o ürün ("piller" → Pil, ekler tanınır).
    /// 2) Değilse, yazılanın SONUNDA geçen en uzun ad/eş anlamlı. Türkçede asıl isim sondadır:
    ///    "kalem pil" bir pildir ama "pil şarj aleti" bir şarj aletidir, "su ısıtıcısı" su değildir.
    /// </summary>
    public KutuphaneUrunu? Bul(string? ad)
    {
        string[] giris = Normallestir(ad).Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (giris.Length == 0)
            return null;

        KutuphaneUrunu? enIyi = null;
        int enIyiKelime = 0, enIyiUzunluk = 0;

        foreach (KutuphaneUrunu urun in urunler)
        {
            foreach (string aday in urun.Anahtarlar.Prepend(urun.Ad))
            {
                string[] anahtar = Normallestir(aday).Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (anahtar.Length == 0 || anahtar.Length > giris.Length || !SonundaGecer(giris, anahtar))
                    continue;
                if (anahtar.Length == giris.Length && string.Join(' ', anahtar) == string.Join(' ', giris))
                    return urun; // birebir aynı yazılmışsa hemen o ürün

                int uzunluk = anahtar.Sum(k => k.Length);
                if (anahtar.Length > enIyiKelime || (anahtar.Length == enIyiKelime && uzunluk > enIyiUzunluk))
                {
                    enIyi = urun;
                    enIyiKelime = anahtar.Length;
                    enIyiUzunluk = uzunluk;
                }
            }
        }
        return enIyi;
    }

    // Anahtarın kelimeleri, yazılanın son kelimeleriyle (ekleriyle birlikte) aynı mı?
    private static bool SonundaGecer(string[] giris, string[] anahtar)
    {
        int bas = giris.Length - anahtar.Length;
        for (int i = 0; i < anahtar.Length; i++)
            if (!KelimeUyar(giris[bas + i], anahtar[i]))
                return false;
        return true;
    }

    // Kelimenin sonuna gelebilen yaygın Türkçe ekler (çoğul, iyelik, belirtme, -de/-den, -ile).
    private static readonly HashSet<string> Ekler = new()
    {
        "lar", "ler", "ları", "leri", "ı", "i", "u", "ü", "yı", "yi", "yu", "yü",
        "sı", "si", "su", "sü", "nı", "ni", "nu", "nü", "ın", "in", "un", "ün",
        "da", "de", "ta", "te", "dan", "den", "tan", "ten", "ya", "ye", "yla", "yle", "la", "le"
    };

    /// <summary>
    /// Yazılan kelime, kök kelimenin ekli hali mi? "piller"→"pil", "suyu"→"su",
    /// "düdüğü"→"düdük" (k→ğ yumuşaması). "balık"→"bal" gibi ek olmayan devamlar eşleşmez.
    /// </summary>
    public static bool KelimeUyar(string yazilan, string kok)
    {
        if (yazilan == kok)
            return true;

        var bicimler = new List<string> { kok };
        char son = kok[^1];
        char yumusak = son switch { 'k' => 'ğ', 'p' => 'b', 'ç' => 'c', 't' => 'd', _ => son };
        if (yumusak != son)
            bicimler.Add(kok[..^1] + yumusak);

        return bicimler.Any(b => yazilan.Length > b.Length
                                 && yazilan.StartsWith(b, StringComparison.Ordinal)
                                 && Ekler.Contains(yazilan[b.Length..]));
    }

    /// <summary>
    /// Öneri listesi için: yazılan metin, ürün adının ya da eş anlamlılarından birinin
    /// içinde geçiyorsa true (Türkçe büyük/küçük harf duyarsız).
    /// </summary>
    public static bool OneriyeUyar(string? yazilan, KutuphaneUrunu urun)
    {
        string giris = Normallestir(yazilan);
        if (giris.Length == 0)
            return false;
        return urun.Anahtarlar.Prepend(urun.Ad).Any(a => Normallestir(a).Contains(giris));
    }
}
