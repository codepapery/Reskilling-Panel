using System.Windows;

namespace Reskilling_Panel
{
    /// <summary>
    /// Логика взаимодействия для SettingsWindow.xaml
    /// </summary>
    public partial class SettingsWindow : Window
    {
        public MainViewModel CachedViewModel { get; protected set; }

        public SettingsWindow(MainViewModel mainViewModel)
        {
            InitializeComponent();
            CachedViewModel = (MainViewModel)mainViewModel.Clone();
            this.DataContext = CachedViewModel;
        }

        private void Accept_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = true;
        }
    }
}
