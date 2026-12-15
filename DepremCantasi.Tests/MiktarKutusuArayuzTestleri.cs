using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Threading;

namespace DepremCantasi.Tests;

/// <summary>
/// Gerçek ana pencereyi ekransız (headless) açıp Miktar kutusuna klavyeden yazı gönderir.
/// Böylece SayiGirisi kurallarının pencereye doğru bağlandığı da sınanmış olur.
/// </summary>
public class MiktarKutusuArayuzTestleri
{
    // Avalonia tek bir UI iş parçacığında çalışır; tüm testler aynı oturumu paylaşır.
    private static readonly HeadlessUnitTestSession Oturum = HeadlessUnitTestSession.StartNew(typeof(App));

    // Testler gerçek Belgeler klasörüne dokunmasın diye geçici bir dosya yolu.
    // Bu testlerde kayıt yapılmadığı için dosya hiç oluşmaz.
    private static string GeciciDosya() =>
        Path.Combine(Path.GetTempPath(), "DepremCantasiArayuzTesti", Guid.NewGuid() + ".json");

    private static void PencereyleCalistir(Action<Window, TextBox, TextBlock> test)
    {
        Oturum.Dispatch(() =>
        {
            var pencere = new MainWindow(GeciciDosya());
            pencere.Show();
            var miktar = pencere.FindControl<TextBox>("MiktarKutusu")!;
            var bildirim = pencere.FindControl<TextBlock>("BildirimMetni")!;
            miktar.Focus();
            try
            {
                test(pencere, miktar, bildirim);
            }
            finally
            {
                pencere.Close();
            }
        }, CancellationToken.None).GetAwaiter().GetResult();
    }

    [Fact]
    public void KlavyedenHarfYazilinca_KutuyaGirmez_RakamlarGirer()
    {
        PencereyleCalistir((pencere, miktar, _) =>
        {
            foreach (string tus in new[] { "a", "1", "ş", "2", " ", "-", "İ", "3" })
                pencere.KeyTextInput(tus);

            Assert.Equal("123", miktar.Text);
        });
    }

    [Fact]
    public void HarfEngellenince_KullaniciyaUyariGosterilir()
    {
        PencereyleCalistir((pencere, _, bildirim) =>
        {
            pencere.KeyTextInput("x");

            Assert.Contains("yalnızca rakam", bildirim.Text);
        });
    }

    [Fact]
    public void HarfliMetinYapistirilinca_SadeceRakamlarKalir()
    {
        PencereyleCalistir((_, miktar, _) =>
        {
            // Yapıştırma TextInput olayından geçmez; TextChanged kontrolü devreye girer.
            miktar.Text = "12 adet";
            // TextChanged, Avalonia'da sıradaki UI turunda çalışır; bekleyen işleri şimdi çalıştır.
            Dispatcher.UIThread.RunJobs();

            Assert.Equal("12", miktar.Text);
        });
    }

    [Fact]
    public void SadeceHarfYazilirsa_KutuBosKalir()
    {
        PencereyleCalistir((pencere, miktar, _) =>
        {
            foreach (char harf in "üç")
                pencere.KeyTextInput(harf.ToString());

            Assert.True(string.IsNullOrEmpty(miktar.Text));
        });
    }
}
