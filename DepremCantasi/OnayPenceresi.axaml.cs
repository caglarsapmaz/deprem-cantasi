using Avalonia.Controls;
using Avalonia.Interactivity;

namespace DepremCantasi;

/// <summary>
/// Silmeden önce açılan "Emin misin?" penceresi.
/// ShowDialog&lt;bool&gt; ile açılır: "Evet, sil" true, "Vazgeç" ya da pencereyi kapatmak false döndürür.
/// </summary>
public partial class OnayPenceresi : Window
{
    // XAML önizleyicisi için parametresiz kurucu gereklidir.
    public OnayPenceresi() : this("", "")
    {
    }

    public OnayPenceresi(string soru, string aciklama)
    {
        InitializeComponent();
        SoruMetni.Text = soru;
        AciklamaMetni.Text = aciklama;
    }

    private void EvetButonu_Click(object? sender, RoutedEventArgs e) => Close(true);

    private void VazgecButonu_Click(object? sender, RoutedEventArgs e) => Close(false);
}
