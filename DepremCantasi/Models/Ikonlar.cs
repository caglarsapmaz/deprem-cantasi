using Avalonia.Media;

namespace DepremCantasi.Models;

/// <summary>
/// Arayüzde kullanılan küçük ikonlar (24x24'lük alana çizilmiş SVG yolları).
/// İlk istendiklerinde çözümlenirler (??=); böylece testler çizim motoru olmadan da çalışır.
/// "F0" ile başlayan yollarda iç içe şekiller delik olur (halka, onay işareti gibi).
/// </summary>
public static class Ikonlar
{
    private static Geometry? arama, saat, uyari, onay, takvim, tumu, dosya;

    public static Geometry Arama => arama ??= Geometry.Parse(
        "F0 M3,10 A7,7 0 1,0 17,10 A7,7 0 1,0 3,10 Z M5,10 A5,5 0 1,0 15,10 A5,5 0 1,0 5,10 Z M14.6,16 L16,14.6 L21.4,20 L20,21.4 Z");

    public static Geometry Saat => saat ??= Geometry.Parse(
        "F0 M2,12 A10,10 0 1,0 22,12 A10,10 0 1,0 2,12 Z M4,12 A8,8 0 1,0 20,12 A8,8 0 1,0 4,12 Z M11,6 H13 V11.4 L16.5,14.9 L15.1,16.3 L11,12.2 Z");

    public static Geometry Uyari => uyari ??= Geometry.Parse(
        "F0 M12,2 L23,21 H1 Z M11,9 H13 V15 H11 Z M11,17 H13 V19 H11 Z");

    public static Geometry Onay => onay ??= Geometry.Parse(
        "F0 M2,12 A10,10 0 1,0 22,12 A10,10 0 1,0 2,12 Z M10.5,16.5 L6,12 L7.4,10.6 L10.5,13.7 L16.6,7.6 L18,9 Z");

    public static Geometry Takvim => takvim ??= Geometry.Parse(
        "F0 M4,5 H20 C21.1,5 22,5.9 22,7 V20 C22,21.1 21.1,22 20,22 H4 C2.9,22 2,21.1 2,20 V7 C2,5.9 2.9,5 4,5 Z M4,10 V20 H20 V10 Z M7,2 H9 V7 H7 Z M15,2 H17 V7 H15 Z");

    public static Geometry Tumu => tumu ??= Geometry.Parse(
        "M3,3 H10 V10 H3 Z M14,3 H21 V10 H14 Z M3,14 H10 V21 H3 Z M14,14 H21 V21 H14 Z");

    public static Geometry Dosya => dosya ??= Geometry.Parse(
        "F0 M6,2 H14 L20,8 V20 C20,21.1 19.1,22 18,22 H6 C4.9,22 4,21.1 4,20 V4 C4,2.9 4.9,2 6,2 Z M8,12 H16 V14 H8 Z M8,16 H14 V18 H8 Z");
}
