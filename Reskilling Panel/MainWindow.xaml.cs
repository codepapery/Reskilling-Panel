using System;
using System.Collections.Generic;
using System.Data;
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
        private List<Worker> ListWorker;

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

            if (((MenuItem)sender).Header.ToString() == "На сегодня")
            {
                ExcelDataImport edi = new ExcelDataImport(CSettings.sNameList[0]);
                if (!edi.Connection())
                {
                    lefttxtblock.Text = edi.ErrorMessage;
                    return;
                }
                if (!edi.ImportTable(CSettings.sNameList[1]))
                {
                    lefttxtblock.Text = edi.ErrorMessage;
                    return;
                }

                ListWorker = new List<Worker>();
                foreach (DataRow row in edi.tb.Rows)
                    SearchAndAddWorker(row);
                DGWorker.ItemsSource = ListWorker;
            }
        }

        private void DGWorker_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {

        }

        private void SearchAndAddWorker(DataRow row)
        {
            string name = row[4].ToString();
            name = name.ToLower();
            if (name.StartsWith("вакансия")) return;
            int curday = DateTime.Now.Day;
            int offsetday = 5 + curday;
            try
            {
                string schema = row[offsetday].ToString();
                if (schema.IndexOf(':') != -1)
                    ListWorker.Add(new Worker(row[4].ToString(), row[offsetday].ToString()));
            }
            catch (IndexOutOfRangeException)
            {
                lefttxtblock.Text = $"Ошибка! Нет данных за {DateTime.Today.ToShortDateString()}";
            }
        }
    }
}
