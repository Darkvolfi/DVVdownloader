namespace DVVdownloader.Common
{
    /// <summary>
    /// WPF'teki CommandManager'ın Avalonia karşılığı. Ortak RelayCommand/AsyncRelayCommand dosyaları
    /// aynı ad alanında olduğu için bu sınıfı kullanır; komutların "çalışabilir mi" durumu buradan yenilenir.
    /// </summary>
    public static class CommandManager
    {
        public static event EventHandler? RequerySuggested;

        public static void InvalidateRequerySuggested()
        {
            if (Avalonia.Threading.Dispatcher.UIThread.CheckAccess())
                RequerySuggested?.Invoke(null, EventArgs.Empty);
            else
                Avalonia.Threading.Dispatcher.UIThread.Post(() => RequerySuggested?.Invoke(null, EventArgs.Empty));
        }
    }
}
