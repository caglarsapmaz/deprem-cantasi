using System.Text.Encodings.Web;
using System.Text.Json;
using DepremCantasi.Models;

namespace DepremCantasi.Services;

/// <summary>
/// Ürün listesini bellekte tutar ve her değişiklikten sonra JSON dosyasına yazar.
/// Ekle / Güncelle / Sil işlemlerinin tamamı bu sınıftan geçer.
/// </summary>
public class UrunDeposu
{
    private readonly List<Urun> urunler = new();

    private static readonly JsonSerializerOptions JsonAyarlari = new()
    {
        WriteIndented = true,
        // Türkçe karakterler dosyada "ü" gibi değil, "ü" olarak okunaklı yazılsın.
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public string DosyaYolu { get; }

    /// <summary>Dosya bozuksa yedeğin yolu burada tutulur; ekranda uyarı göstermek için.</summary>
    public string? BozukDosyaYedegi { get; private set; }

    public IReadOnlyList<Urun> Urunler => urunler;

    public UrunDeposu(string dosyaYolu)
    {
        DosyaYolu = dosyaYolu;
        Yukle();
    }

    /// <summary>Varsayılan kayıt yeri: Belgeler/DepremCantasi/urunler.json</summary>
    public static string VarsayilanDosyaYolu()
    {
        string belgeler = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        return Path.Combine(belgeler, "DepremCantasi", "urunler.json");
    }

    // ------------------------------------------------------------------ CRUD

    public void Ekle(Urun urun)
    {
        urunler.Add(urun);
        try
        {
            Kaydet();
        }
        catch
        {
            // Dosyaya yazılamadıysa bellekteki eklemeyi de geri al:
            // ekranda görünen liste ile dosya her zaman aynı kalsın.
            urunler.Remove(urun);
            throw;
        }
    }

    public void Guncelle(Urun guncelUrun)
    {
        int sira = urunler.FindIndex(u => u.Id == guncelUrun.Id);
        if (sira < 0)
            throw new InvalidOperationException("Güncellenecek ürün bulunamadı.");

        Urun eskiHali = urunler[sira];
        urunler[sira] = guncelUrun;
        try
        {
            Kaydet();
        }
        catch
        {
            urunler[sira] = eskiHali;
            throw;
        }
    }

    /// <summary>
    /// Ürünü Id'sine göre siler. Listedeki sıraya (index) göre silmeyiz; çünkü filtre
    /// açıkken ekrandaki sıra ile tüm listedeki sıra farklıdır.
    /// </summary>
    public bool Sil(Guid id)
    {
        int sira = urunler.FindIndex(u => u.Id == id);
        if (sira < 0)
            return false;

        Urun silinen = urunler[sira];
        urunler.RemoveAt(sira);
        try
        {
            Kaydet();
        }
        catch
        {
            urunler.Insert(sira, silinen);
            throw;
        }
        return true;
    }

    // ------------------------------------------------------------------ JSON

    private void Yukle()
    {
        urunler.Clear();

        // Dosya yoksa (ilk açılış) boş listeyle başla.
        if (!File.Exists(DosyaYolu))
            return;

        try
        {
            string json = File.ReadAllText(DosyaYolu);
            List<Urun>? okunan = JsonSerializer.Deserialize<List<Urun>>(json, JsonAyarlari);
            if (okunan != null)
                urunler.AddRange(okunan);
        }
        catch (JsonException)
        {
            // Dosya bozuksa üzerine yazıp veriyi tamamen kaybetmemek için
            // önce yedeğini al, sonra boş listeyle devam et.
            string yedek = Path.ChangeExtension(DosyaYolu, $".bozuk-{DateTime.Now:yyyyMMdd-HHmmss}.json");
            File.Move(DosyaYolu, yedek);
            BozukDosyaYedegi = yedek;
        }
    }

    private void Kaydet()
    {
        string? klasor = Path.GetDirectoryName(DosyaYolu);
        if (!string.IsNullOrEmpty(klasor))
            Directory.CreateDirectory(klasor);

        string json = JsonSerializer.Serialize(urunler, JsonAyarlari);

        // Önce geçici dosyaya yaz, sonra asıl dosyanın yerine taşı.
        // Yazma yarıda kesilirse asıl dosya bozulmaz.
        string geciciDosya = DosyaYolu + ".tmp";
        File.WriteAllText(geciciDosya, json);
        File.Move(geciciDosya, DosyaYolu, overwrite: true);
    }
}
