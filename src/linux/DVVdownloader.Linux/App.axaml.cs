using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using DVVdownloader.Localization;
using DVVdownloader.Services;

namespace DVVdownloader;

public partial class App : Application
{
    public override void Initialize()
    {
        // Dil, XAML yüklenmeden önce ayarlanmalı; {l:Loc} metinleri yüklenirken okunur
        Loc.Apply(SettingsService.Instance.CurrentSettings.Language);
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            desktop.MainWindow = new MainWindow();

        base.OnFrameworkInitializationCompleted();
    }
}
