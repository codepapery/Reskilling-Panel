using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Reskilling_Panel
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private SettingsStruct CSettings;

        public MainWindow()
        {
            InitializeComponent();
            CSettings.Init();
            lefttxtblock.Text = FileOperation.LoadingSettings(CSettings);
            righttxtblock.Text = "Сегодня: " + DateTime.Today.ToShortDateString();
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (((MenuItem)sender).Header.ToString() == "Настройки")
            {
                SettingsWindow wSettings = new SettingsWindow(CSettings);
                wSettings.ShowDialog();
                if (wSettings.DialogResult == true)
                {
                    CSettings = wSettings.InternalSet;
                    lefttxtblock.Text = FileOperation.SaveSettings(CSettings);
                }
            }

            if (((MenuItem)sender).Header.ToString() == "Выход")
                Application.Current.Shutdown();

            if (((MenuItem)sender).Header.ToString() == "О программе")
                MessageBox.Show("Панель рескиллинга для 09/009.\nАвтор: Маторыкин С.А.", "О программе");
        }

        private void DGWorker_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {

        }
    }
}
