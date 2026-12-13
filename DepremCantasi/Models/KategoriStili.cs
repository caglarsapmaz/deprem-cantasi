using Avalonia.Media;

namespace DepremCantasi.Models;

/// <summary>
/// Her kategorinin listede görünen ikonu ve renkleri.
/// İkonlar 24x24'lük bir alana çizilmiş basit vektör yollarıdır (SVG path söz dizimi).
/// </summary>
public static class KategoriStili
{
    // (ikon yolu, ikon rengi, ikon zemini)
    private static readonly Dictionary<string, (string Yol, string Renk, string Zemin)> Stiller = new()
    {
        ["Su"] = ("M12,2 C12,2 5,10 5,14.5 C5,18.6 8.1,22 12,22 C15.9,22 19,18.6 19,14.5 C19,10 12,2 12,2 Z",
                  "#0284C7", "#E0F2FE"),
        ["Gıda"] = ("F0 M5,6 C5,4.3 8.1,3 12,3 C15.9,3 19,4.3 19,6 L19,18 C19,19.7 15.9,21 12,21 C8.1,21 5,19.7 5,18 Z M7,10 H17 V14 H7 Z",
                    "#B45309", "#FEF3C7"),
        ["İlk yardım ve ilaç"] = ("M9,3 H15 V9 H21 V15 H15 V21 H9 V15 H3 V9 H9 Z",
                                  "#DC2626", "#FEE2E2"),
        ["Pil ve aydınlatma"] = ("M10,2 H14 V4 H17 C17.6,4 18,4.4 18,5 V21 C18,21.6 17.6,22 17,22 H7 C6.4,22 6,21.6 6,21 V5 C6,4.4 6.4,4 7,4 H10 Z",
                                 "#65A30D", "#ECFCCB"),
        ["Hijyen"] = ("M8,3 A5,5 0 1,1 8,13 A5,5 0 1,1 8,3 Z M17,10 A4,4 0 1,1 17,18 A4,4 0 1,1 17,10 Z M9,16 A3,3 0 1,1 9,22 A3,3 0 1,1 9,16 Z",
                      "#0D9488", "#CCFBF1"),
        ["Belge ve para"] = ("M6,2 H14 L20,8 V20 C20,21.1 19.1,22 18,22 H6 C4.9,22 4,21.1 4,20 V4 C4,2.9 4.9,2 6,2 Z",
                             "#4F46E5", "#E0E7FF"),
        ["Giysi ve battaniye"] = ("M8,3 L3,5.5 L1.5,10.5 L6,11.5 V21 H18 V11.5 L22.5,10.5 L21,5.5 L16,3 C15.4,4.6 13.9,5.6 12,5.6 C10.1,5.6 8.6,4.6 8,3 Z",
                                  "#9333EA", "#F3E8FF"),
        ["Diğer"] = ("M12,2 L21,7 V17 L12,22 L3,17 V7 Z",
                     "#4B5563", "#F3F4F6"),
    };

    // Çanta ikonu (başlıkta ve boş liste ekranında kullanılır).
    // İlk istendiğinde çözümlenir (??=), böylece sınıfın renk bilgileri çizim motoru olmadan da kullanılabilir.
    private static Geometry? cantaIkonu;
    public static Geometry CantaIkonu => cantaIkonu ??= Geometry.Parse(
        "F0 M9,4 C9,2.9 9.9,2 11,2 H13 C14.1,2 15,2.9 15,4 V6 H19 C20.1,6 21,6.9 21,8 V19 C21,20.1 20.1,21 19,21 H5 C3.9,21 3,20.1 3,19 V8 C3,6.9 3.9,6 5,6 H9 Z M11,4 V6 H13 V4 Z M10,11 H14 V13 H10 Z");

    // Her ikon yalnızca bir kez çözümlensin diye önbellek.
    private static readonly Dictionary<string, Geometry> IkonOnbellegi = new();

    public static Geometry Ikon(string kategori)
    {
        string anahtar = Stiller.ContainsKey(kategori) ? kategori : "Diğer";
        if (!IkonOnbellegi.TryGetValue(anahtar, out Geometry? ikon))
        {
            ikon = Geometry.Parse(Stiller[anahtar].Yol);
            IkonOnbellegi[anahtar] = ikon;
        }
        return ikon;
    }

    public static string Renk(string kategori) => Stiller.TryGetValue(kategori, out var s) ? s.Renk : Stiller["Diğer"].Renk;

    public static string Zemin(string kategori) => Stiller.TryGetValue(kategori, out var s) ? s.Zemin : Stiller["Diğer"].Zemin;
}
