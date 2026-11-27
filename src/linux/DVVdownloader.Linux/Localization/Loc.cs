using System.Globalization;
using System.Resources;
using Avalonia.Markup.Xaml;

namespace DVVdownloader.Localization
{
    /// <summary>
    /// Arayüz metinleri Windows sürümüyle ortak Resources/Strings*.resx dosyalarından okunur.
    /// Strings.resx İngilizcedir ve sistem dili desteklenmiyorsa otomatik olarak kullanılır.
    /// </summary>
    public static class Loc
    {
        private static readonly ResourceManager s_resources =
            new("DVVdownloader.Resources.Strings", typeof(Loc).Assembly);

        // Dil kodu -> kendi dilindeki adı. Boş kod = sistem dili.
        public static readonly (string Code, string NativeName)[] SupportedLanguages =
        {
            ("en", "English"),
            ("tr", "Türkçe"),
            ("de", "Deutsch"),
            ("es", "Español"),
            ("fr", "Français"),
            ("pt", "Português"),
            ("ru", "Русский"),
            ("ar", "العربية"),
            ("id", "Bahasa Indonesia"),
            ("hi", "हिन्दी"),
            ("ja", "日本語"),
            ("zh-Hans", "简体中文"),
        };

        public static string Get(string key) =>
            s_resources.GetString(key, CultureInfo.CurrentUICulture) ?? key;

        public static string Format(string key, params object[] args) =>
            string.Format(CultureInfo.CurrentCulture, Get(key), args);

        /// <summary>
        /// Uygulama açılırken bir kez çağrılır. Boş kod sistemin dilini kullanır (Linux'ta LANG / LC_ALL).
        /// </summary>
        public static void Apply(string? languageCode)
        {
            CultureInfo ui = string.IsNullOrWhiteSpace(languageCode)
                ? CultureInfo.CurrentUICulture
                : CultureInfo.GetCultureInfo(languageCode);

            CultureInfo.DefaultThreadCurrentUICulture = ui;
            Thread.CurrentThread.CurrentUICulture = ui;

            if (!ui.IsNeutralCulture)
            {
                CultureInfo.DefaultThreadCurrentCulture = ui;
                Thread.CurrentThread.CurrentCulture = ui;
            }
        }

        public static bool IsRightToLeft => CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft;
    }

    /// <summary>XAML kısayolu: Text="{l:Loc AnahtarAdı}"</summary>
    public class LocExtension : MarkupExtension
    {
        public LocExtension() { }
        public LocExtension(string key) { Key = key; }

        public string Key { get; set; } = string.Empty;

        public override object ProvideValue(IServiceProvider serviceProvider) => Loc.Get(Key);
    }
}
