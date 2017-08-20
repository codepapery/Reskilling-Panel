using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

namespace Reskilling_Panel
{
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
            DispatcherTimer dtimer = new DispatcherTimer();
            dtimer.Tick += new EventHandler(dispatcherTimer_Tick);
            dtimer.Interval = new TimeSpan(0, 1, 0);
            dtimer.Start();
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

                edi.filename = CSettings.sNameList[3];
                if (!edi.Connection())
                {
                    lefttxtblock.Text = edi.ErrorMessage;
                    return;
                }
                if (!edi.ImportTable(CSettings.sNameList[4]))
                {
                    lefttxtblock.Text = edi.ErrorMessage;
                    return;
                }
                DataColumnCollection dcc = edi.tb.Columns;
                int idxColName = dcc.IndexOf("ФИО"), idxColLogins = dcc.IndexOf("Login Name");
                foreach (DataRow row in edi.tb.Rows)
                {
                    int idx = ListWorker.FindIndex(x => x.FullName == row[idxColName].ToString());
                    if (idx != -1)
                        ListWorker[idx].AgentName = row[idxColLogins].ToString();
                }

                edi.filename = CSettings.sNameList[3];
                if (!edi.Connection())
                {
                    lefttxtblock.Text = edi.ErrorMessage;
                    return;
                }
                if (!edi.ImportTable("Обучение$"))
                {
                    lefttxtblock.Text = edi.ErrorMessage;
                    return;
                }
                foreach (DataRow row in edi.tb.Rows)
                {
                    int idx = ListWorker.FindIndex(x => x.FullName == row[1].ToString());
                    if (idx != -1)
                    {
                        for (int i = 3; i < 18; i++)
                            ListWorker[idx].AddTraining(row[i].ToString());
                        ListWorker[idx].ToDirections();
                    }
                }

                edi.filename = "agteam29.xlsx";
                if (!edi.Connection())
                {
                    lefttxtblock.Text = edi.ErrorMessage;
                    return;
                }
                if (!edi.ImportTable("agteam29$"))
                {
                    lefttxtblock.Text = edi.ErrorMessage;
                    return;
                }
                foreach (DataRow row in edi.tb.Rows)
                {
                    int idx = ListWorker.FindIndex(x => x.AgentName == row[2].ToString());
                    if (idx != -1) ListWorker[idx].ToInDirections(row[3].ToString());
                }

                edi.filename = "agentskill.xlsx";
                if (!edi.Connection())
                {
                    lefttxtblock.Text = edi.ErrorMessage;
                    return;
                }
                if (!edi.ImportTable("Agent Skill Group$"))
                {
                    lefttxtblock.Text = edi.ErrorMessage;
                    return;
                }
                foreach (DataRow row in edi.tb.Rows)
                {
                    int idx = ListWorker.FindIndex(x => x.AgentName == row[1].ToString());
                    if (idx != -1)
                    {
                        ListWorker[idx].IsOnline = true;
                        ListWorker[idx].ClearInDirections();
                    }
                }
                foreach (DataRow row in edi.tb.Rows)
                {
                    int idx = ListWorker.FindIndex(x => x.AgentName == row[1].ToString());
                    if (idx != -1) ListWorker[idx].ToInDirections(row[0].ToString());
                }
                foreach (Worker w in ListWorker)
                    w.ToDirections();

                DGWorker.ItemsSource = ListWorker;
                CreateFilters();
            }
        }

        private void DGWorker_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            int index = DGWorker.CurrentCell.Column.DisplayIndex;
            if (index > 1) return;

            Worker SelectedWorker = (Worker)DGWorker.SelectedItem;
            if (SelectedWorker.AgentName != "NULL")
            {
                Clipboard.SetText(SelectedWorker.AgentName);
                lefttxtblock.Text = SelectedWorker.AgentName + " скопирован в буфер обмена.";
            }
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

        private void CreateFilters()
        {
            ObservableCollection<Item> OnlineFilter = new ObservableCollection<Item>()
            {
                new Item(){Text="Online", IsSelected=true},
                new Item(){Text="Offline", IsSelected=true}
            };
            cbOnline.ItemsSource = OnlineFilter;
        }

        private void dispatcherTimer_Tick(object sender, EventArgs e)
        {
            int minutesFile1 = FileOperation.GetLastUpdateFileInMinutes("agteam29.xlsx");
            int minutesFile2 = FileOperation.GetLastUpdateFileInMinutes("agentskill.xlsx");
            righttxtblock.Text = "Файл agteam29.xlsx: " + minutesFile1.ToString() + " минут назад";
            righttxtblock.Text += "\nФайл agentskill.xlsx: " + minutesFile2.ToString() + " минут назад";
        }
    }
}
