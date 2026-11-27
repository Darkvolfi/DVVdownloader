using Avalonia;
using Avalonia.Media;

namespace DVVdownloader;

internal static class Program
{
    [STAThread]
    public static void Main(string[] args) =>
        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);

    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            // Arayüzdeki simgeler emoji; sistemde renkli emoji yazı tipi yoksa gömülü Noto Emoji kullanılır
            .With(new FontManagerOptions
            {
                FontFallbacks = new[]
                {
                    new FontFallback { FontFamily = new FontFamily("Noto Color Emoji") },
                    new FontFallback { FontFamily = new FontFamily("avares://DVVdownloader/Assets/Fonts#Noto Emoji") }
                }
            })
            .LogToTrace();
}
