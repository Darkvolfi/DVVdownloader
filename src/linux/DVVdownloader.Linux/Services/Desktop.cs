using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;

namespace DVVdownloader.Services
{
    /// <summary>
    /// WPF'teki MessageBox, Clipboard, OpenFolderDialog ve Process.Start(dosya) karşılıkları (Linux masaüstü).
    /// </summary>
    public static class Desktop
    {
        private static Window? MainWindow =>
            (Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)?.MainWindow;

        /// <summary>Dosyayı, klasörü ya da bağlantıyı varsayılan uygulamayla açar (xdg-open).</summary>
        public static void Open(string pathOrUrl)
        {
            var psi = new ProcessStartInfo("xdg-open") { UseShellExecute = false };
            psi.ArgumentList.Add(pathOrUrl);
            Process.Start(psi);
        }

        public static async Task<string?> GetClipboardTextAsync()
        {
            var clipboard = MainWindow?.Clipboard;
            return clipboard == null ? null : await clipboard.GetTextAsync();
        }

        public static async Task<string?> PickFolderAsync(string title, string? startDirectory)
        {
            var window = MainWindow;
            if (window == null) return null;

            IStorageFolder? start = null;
            if (!string.IsNullOrEmpty(startDirectory) && Directory.Exists(startDirectory))
                start = await window.StorageProvider.TryGetFolderFromPathAsync(startDirectory);

            var result = await window.StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
            {
                Title = title,
                AllowMultiple = false,
                SuggestedStartLocation = start
            });
            return result.Count > 0 ? result[0].TryGetLocalPath() : null;
        }

        public static Task<bool> ConfirmAsync(string title, string message) => ShowDialogAsync(title, message, yesNo: true);

        public static Task ShowMessageAsync(string title, string message) => ShowDialogAsync(title, message, yesNo: false);

        /// <summary>Uygulamayı yeniden başlatır. AppImage içinde çalışıyorsa AppImage dosyasının kendisi açılır.</summary>
        public static void Restart()
        {
            string? exe = Environment.GetEnvironmentVariable("APPIMAGE") ?? Environment.ProcessPath;
            if (string.IsNullOrEmpty(exe)) return;
            Process.Start(new ProcessStartInfo(exe) { UseShellExecute = false });
            (Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)?.Shutdown();
        }

        // Avalonia'da hazır mesaj kutusu yok; uygulamanın renklerinde küçük bir pencere kurulur
        private static async Task<bool> ShowDialogAsync(string title, string message, bool yesNo)
        {
            var owner = MainWindow;
            bool result = false;

            var dialog = new Window
            {
                Title = title,
                Width = 420,
                SizeToContent = SizeToContent.Height,
                CanResize = false,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Background = Brush.Parse("#1A1D2E"),
                FlowDirection = Localization.Loc.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight
            };

            Button MakeButton(string text, bool value, bool primary)
            {
                var b = new Button
                {
                    Content = text,
                    MinWidth = 90,
                    HorizontalContentAlignment = HorizontalAlignment.Center,
                    Background = Brush.Parse(primary ? "#7B61FF" : "#24283F"),
                    Foreground = Brushes.White
                };
                b.Click += (_, _) => { result = value; dialog.Close(); };
                return b;
            }

            var buttons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right };
            if (yesNo)
            {
                buttons.Children.Add(MakeButton(Localization.Loc.Get("No"), false, false));
                buttons.Children.Add(MakeButton(Localization.Loc.Get("Yes"), true, true));
            }
            else
            {
                buttons.Children.Add(MakeButton("OK", true, true));
            }

            dialog.Content = new StackPanel
            {
                Margin = new Thickness(20),
                Spacing = 16,
                Children =
                {
                    new TextBlock { Text = message, TextWrapping = TextWrapping.Wrap, Foreground = Brushes.White },
                    buttons
                }
            };

            if (owner != null)
                await dialog.ShowDialog(owner);
            else
                dialog.Show();
            return result;
        }
    }
}
