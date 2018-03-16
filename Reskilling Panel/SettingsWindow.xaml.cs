using System.Windows;

namespace Reskilling_Panel
{
    /// <summary>
    /// Логика взаимодействия для SettingsWindow.xaml
    /// </summary>
    public partial class SettingsWindow : Window
    {
        public SettingsViewModel CachedSettings { get; protected set; }

        public SettingsWindow(SettingsViewModel settingsAppView)
        {
            InitializeComponent();
            CachedSettings = (SettingsViewModel)settingsAppView.Clone();
            this.DataContext = CachedSettings;
        }

        private void Accept_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = true;
        }
    }
}
