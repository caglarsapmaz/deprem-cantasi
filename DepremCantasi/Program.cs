using Avalonia;

namespace DepremCantasi;

class Program
{
    // Uygulamanın giriş noktası: Avalonia'yı başlatır ve ana pencereyi açar.
    [STAThread]
    public static void Main(string[] args) => BuildAvaloniaApp()
        .StartWithClassicDesktopLifetime(args);

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();
}
