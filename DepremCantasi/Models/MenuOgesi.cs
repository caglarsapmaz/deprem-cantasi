using System.ComponentModel;
using Avalonia.Media;

namespace DepremCantasi.Models;

/// <summary>
/// Soldaki menüde bir satır: "Tüm ürünler" ya da bir kategori ve içindeki ürün sayısı.
/// Sayı değişince menü kendini güncellesin diye INotifyPropertyChanged kullanılır.
/// </summary>
public class MenuOgesi : INotifyPropertyChanged
{
    public MenuOgesi(string baslik, string filtre, Func<Geometry> ikon)
    {
        Baslik = baslik;
        Filtre = filtre;
        ikonFabrikasi = ikon;
    }

    public string Baslik { get; }

    // Listeyi süzerken kullanılan değer: UrunFiltresi.Tumu ya da kategori adı.
    public string Filtre { get; }

    private readonly Func<Geometry> ikonFabrikasi;
    public Geometry Ikon => ikonFabrikasi();

    private int sayi;
    public int Sayi
    {
        get => sayi;
        set
        {
            if (sayi == value)
                return;
            sayi = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Sayi)));
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}
