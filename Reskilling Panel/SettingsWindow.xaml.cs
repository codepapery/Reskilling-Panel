using System.Windows;

namespace Reskilling_Panel
{
    /// <summary>
    /// Логика взаимодействия для SettingsWindow.xaml
    /// </summary>
    public partial class SettingsWindow : Window
    {
        public SettingsAppView CachedSettings { get; protected set; }

        public SettingsWindow(SettingsAppView settingsAppView)
        {
            InitializeComponent();
            CachedSettings = (SettingsAppView)settingsAppView.Clone();
            this.DataContext = CachedSettings;
        }

        private void Accept_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = true;
        }
    }
}
