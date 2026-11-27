using System;
using System.Collections.Concurrent;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Data.Converters;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using DVVdownloader.Models;

namespace DVVdownloader.Converters
{
    public class TabToBooleanConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is int selectedTab && parameter != null)
            {
                if (int.TryParse(parameter.ToString(), out int targetTab))
                {
                    return selectedTab == targetTab;
                }
            }
            return false;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is bool isChecked && isChecked && parameter != null)
            {
                if (int.TryParse(parameter.ToString(), out int targetTab))
                {
                    return targetTab;
                }
            }
            return BindingOperations.DoNothing;
        }
    }

    public class InverseBooleanConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is bool b)
            {
                return !b;
            }
            return false;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is bool b)
            {
                return !b;
            }
            return false;
        }
    }

    public class CountToBooleanConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is int count)
            {
                return count > 0;
            }
            if (value is bool b)
            {
                return b;
            }
            return false;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return BindingOperations.DoNothing;
        }
    }

    public class InverseCountToBooleanConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is int count)
            {
                return count == 0;
            }
            if (value is bool b)
            {
                return !b;
            }
            return true;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return BindingOperations.DoNothing;
        }
    }

    public class StatusToBrushConverter : IValueConverter
    {
        private static IBrush GetBrush(string key)
        {
            if (Application.Current != null && Application.Current.TryFindResource(key, out var resource) && resource is IBrush brush)
            {
                return brush;
            }
            return new SolidColorBrush(Colors.Gray);
        }

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is DownloadStatus status)
            {
                return status switch
                {
                    DownloadStatus.Tamamlandi => GetBrush("BrushSuccess"),
                    DownloadStatus.Hata => GetBrush("BrushError"),
                    DownloadStatus.Indiriliyor or DownloadStatus.Birlestiriliyor => GetBrush("BrushPrimaryAccent"),
                    DownloadStatus.IptalEdildi => GetBrush("BrushWarning"),
                    _ => GetBrush("BrushTextMuted")
                };
            }
            return GetBrush("BrushTextMuted");
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return BindingOperations.DoNothing;
        }
    }

    /// <summary>
    /// Web URL'lerinden (YouTube thumbnail vb.) veya yerel dosyalardan Avalonia Bitmap nesnesi üretir.
    /// </summary>
    public class ImageUrlToBitmapConverter : IValueConverter
    {
        private static readonly HttpClient s_httpClient = new();
        private static readonly ConcurrentDictionary<string, Bitmap> s_cache = new();

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is string url && !string.IsNullOrWhiteSpace(url))
            {
                if (s_cache.TryGetValue(url, out var cached))
                {
                    return cached;
                }

                if (url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                    url.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                {
                    _ = LoadRemoteImageAsync(url);
                    return null;
                }

                if (File.Exists(url))
                {
                    try
                    {
                        var bmp = new Bitmap(url);
                        s_cache[url] = bmp;
                        return bmp;
                    }
                    catch
                    {
                        return null;
                    }
                }
            }

            return null;
        }

        private static async Task LoadRemoteImageAsync(string url)
        {
            try
            {
                var bytes = await s_httpClient.GetByteArrayAsync(url);
                using var ms = new MemoryStream(bytes);
                var bmp = new Bitmap(ms);
                s_cache[url] = bmp;
                DVVdownloader.Common.CommandManager.InvalidateRequerySuggested();
            }
            catch
            {
                // Görsel indirilemezse arayüz sessizce devam eder
            }
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return BindingOperations.DoNothing;
        }
    }
}
