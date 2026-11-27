using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using DVVdownloader.Localization;
using DVVdownloader.Services;
using DVVdownloader.ViewModels;

namespace DVVdownloader
{
    public partial class MainWindow : Window
    {
        public MainViewModel ViewModel { get; }

        public MainWindow()
        {
            InitializeComponent();
            // Arapça gibi sağdan sola yazılan dillerde düzen aynalanır
            FlowDirection = Loc.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            ViewModel = new MainViewModel();
            DataContext = ViewModel;
        }

        private void SupportEmail_Click(object? sender, RoutedEventArgs e)
        {
            try
            {
                Desktop.Open("mailto:support@darkvolfi.com");
            }
            catch { }
        }
    }
}
