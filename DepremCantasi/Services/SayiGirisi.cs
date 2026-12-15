namespace DepremCantasi.Services;

/// <summary>
/// Sayı alanlarına (Miktar) yalnızca rakam girilmesini sağlayan kurallar.
/// Arayüzden ayrı tutuldu; böylece pencere açmadan birim testiyle denenebiliyor.
/// </summary>
public static class SayiGirisi
{
    /// <summary>
    /// Yalnızca 0-9 arası rakamlar kabul edilir. char.IsDigit kullanılmadı,
    /// çünkü o Arapça "٣" gibi başka rakamlara da true döner ve int.TryParse onları okuyamaz.
    /// </summary>
    public static bool RakamMi(char karakter) => karakter >= '0' && karakter <= '9';

    /// <summary>
    /// Klavyeden gelen metin (genelde tek harf) eklenebilir mi?
    /// Boş metin sorun değildir; içinde tek bir rakam dışı karakter varsa reddedilir.
    /// </summary>
    public static bool GirisKabulEdilir(string? eklenecekMetin)
    {
        if (string.IsNullOrEmpty(eklenecekMetin))
            return true;
        foreach (char karakter in eklenecekMetin)
        {
            if (!RakamMi(karakter))
                return false;
        }
        return true;
    }

    /// <summary>
    /// Yapıştırma gibi yollarla gelen metinden rakam olmayan her şeyi atar.
    /// Örnek: "12 adet" → "12", "abc" → "".
    /// </summary>
    public static string SadeceRakamlar(string? metin)
    {
        if (string.IsNullOrEmpty(metin))
            return "";
        return new string(metin.Where(RakamMi).ToArray());
    }
}
