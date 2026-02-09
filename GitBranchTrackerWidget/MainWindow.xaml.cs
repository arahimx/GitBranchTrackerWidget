using GitBranchTrackerWidget.ViewModels;
using System;
using System.Windows;

namespace GitBranchTrackerWidget
{
    public partial class MainWindow : Window
    {
        public MainViewModel ViewModel { get; }

        public MainWindow()
        {
            InitializeComponent();

            ViewModel = new MainViewModel();
            DataContext = ViewModel;

            // Initial refresh
            ViewModel.RefreshStatus();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void SettingsButton_Click(object sender, RoutedEventArgs e)
        {
            SettingsPanel.Visibility = SettingsPanel.Visibility == Visibility.Visible
                ? Visibility.Collapsed
                : Visibility.Visible;

            // Adjust window height based on settings visibility
            Height = SettingsPanel.Visibility == Visibility.Visible ? 280 : 180;
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            ViewModel.RefreshStatus();
        }

        protected override void OnClosed(EventArgs e)
        {
            ViewModel.StopMonitoring();
            base.OnClosed(e);
        }
    }
}