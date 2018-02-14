using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace Reskilling_Panel
{
    public partial class MainWindow : Window
    {
        private DateTime SelectedDate;
        private int idxRowChanged = -1;
        private int idxColumnChanged = -1;
        private List<Worker> ListWorker;
        private MainViewModel mainViewModel;
        private TextBox TBDirectionsCount = null;
        private Label SaveLabel = null;
        private List<ComboBox> listApplyFilter;
        private Workers _workers;
        private ICollectionView cvWorkers;
        private CollectionViewSource cvsWrk;

        public MainWindow()
        {
            InitializeComponent();
            _workers = (Workers)this.Resources["workers"];
            cvsWrk = (CollectionViewSource)this.Resources["cvsWorkers"];
            cvWorkers = CollectionViewSource.GetDefaultView(DGWorker.ItemsSource);
            menuItemUpdateData.IsEnabled = false;
            listApplyFilter = new List<ComboBox>();
            mainViewModel = new MainViewModel();
            this.DataContext = mainViewModel;
            
            int minutesFile1 = FileOperation.GetLastUpdateFileInMinutes(mainViewModel.settingsAppView.AgTeam29FileName);
            int minutesFile2 = FileOperation.GetLastUpdateFileInMinutes(mainViewModel.settingsAppView.AgentSkillFileName);
            LLastUpdateMinute1.Content = minutesFile1.ToString() + " минут назад";
            LLastUpdateMinute2.Content = minutesFile2.ToString() + " минут назад";

            DispatcherTimer dtimer = new DispatcherTimer();
            dtimer.Tick += new EventHandler(DispatcherTimer_Tick);
            dtimer.Interval = new TimeSpan(0, 0, 10);
            dtimer.Start();
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (((MenuItem)sender).Header.ToString() == "Настройки")
            {
                SettingsWindow wSettings = new SettingsWindow(mainViewModel.settingsAppView);
                wSettings.ShowDialog();
                if (wSettings.DialogResult == true)
                {
                    mainViewModel.settingsAppView = (SettingsAppView)wSettings.CachedSettings.Clone();
                    lefttxtblock.Text = FileOperation.SaveSetFile(mainViewModel.settingsAppView);
                    lefttxtblock.Foreground = new SolidColorBrush(Colors.Black);
                    lefttxtblock.Background = new SolidColorBrush(Colors.White);
                }
            }

            if (((MenuItem)sender).Header.ToString() == "Выход")
                Application.Current.Shutdown();

            if (((MenuItem)sender).Header.ToString() == "О программе")
                MessageBox.Show("Панель рескиллинга для 09/009.\nАвтор: Маторыкин С.А.", "О программе");

            if (((MenuItem)sender).Header.ToString() == "На сегодня")
            {
                lefttxtblock.Text = "";
                lefttxtblock.Foreground = new SolidColorBrush(Colors.Black);
                lefttxtblock.Background = new SolidColorBrush(Colors.White);
                SelectedDate = DateTime.Now;
                LSelectedDate.Content = DateTime.Now.ToShortDateString();
                WorkerForToday();
            }

            if (((MenuItem)sender).Header.ToString() == "На завтра")
            {
                lefttxtblock.Text = "";
                lefttxtblock.Foreground = new SolidColorBrush(Colors.Black);
                lefttxtblock.Background = new SolidColorBrush(Colors.White);
                SelectedDate = DateTime.Now.AddDays(1);
                LSelectedDate.Content = DateTime.Now.AddDays(1).ToShortDateString();
                WorkerForTomorrow();
            }

            if (((MenuItem)sender).Header.ToString() == "Обновить данные")
            {
                lefttxtblock.Text = "";
                lefttxtblock.Foreground = new SolidColorBrush(Colors.Black);
                lefttxtblock.Background = new SolidColorBrush(Colors.White);
                if (SelectedDate.ToShortDateString() == DateTime.Now.ToShortDateString()) WorkerForToday();
                else WorkerForTomorrow();
            }

            if (((MenuItem)sender).Header.ToString() == "Применить повторно")
            {
                if (listApplyFilter.Count != 0)
                {
                    foreach (ComboBox cb in listApplyFilter)
                        ApplyNewFilter(cb);
                }
            }

            if (((MenuItem)sender).Header.ToString() == "Сбросить")
            {
                if (ListWorker == null) return;
                listApplyFilter.Clear();
                Worker.ClearFilterMask();
                foreach (Worker w in ListWorker)
                    w.ToDirections(true);
                Worker.SortFilterMask();
                FillLabelCountDirections();
                CreateFilters();
                mainViewModel.WorkerSource.AddNewRange(ListWorker);
            }
        }

        private void DGWorker_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (DGWorker.SelectedItem == null) return;
            int index;
            try
            {
                index = DGWorker.CurrentCell.Column.DisplayIndex;
            }
            catch (NullReferenceException)
            {
                return;
            }

            Worker SelectedWorker = (Worker)DGWorker.SelectedItem;
            if (SelectedWorker.AgentName != "NULL")
            {
                Clipboard.SetText(SelectedWorker.AgentName);
                lefttxtblock.Text = SelectedWorker.AgentName + " скопирован в буфер обмена.";
            }
            switch (index)
            {
                case 1:
                    SelectedWorker.ChangeContentInDirections(6);
                    FillLabelCountDirections();
                    break;
                case 2:
                    SelectedWorker.ChangeContentInDirections(7);
                    FillLabelCountDirections();
                    break;
                case 3:
                    SelectedWorker.ChangeContentInDirections(8);
                    FillLabelCountDirections();
                    break;
                case 4:
                    SelectedWorker.ChangeContentInDirections(9);
                    FillLabelCountDirections();
                    break;
                case 5:
                    SelectedWorker.ChangeContentInDirections(0);
                    FillLabelCountDirections();
                    break;
                case 6:
                    SelectedWorker.ChangeContentInDirections(1);
                    FillLabelCountDirections();
                    break;
                case 7:
                    SelectedWorker.ChangeContentInDirections(2);
                    FillLabelCountDirections();
                    break;
                case 8:
                    SelectedWorker.ChangeContentInDirections(3);
                    FillLabelCountDirections();
                    break;
                case 9:
                    SelectedWorker.ChangeContentInDirections(4);
                    FillLabelCountDirections();
                    break;
                case 10:
                    SelectedWorker.ChangeContentInDirections(5);
                    FillLabelCountDirections();
                    break;
                case 11:
                    SelectedWorker.ChangeContentInDirections(13);
                    FillLabelCountDirections();
                    break;
                case 12:
                    SelectedWorker.ChangeContentInDirections(14);
                    FillLabelCountDirections();
                    break;
                case 13:
                    SelectedWorker.ChangeContentInDirections(10);
                    FillLabelCountDirections();
                    break;
                case 14:
                    SelectedWorker.ChangeContentInDirections(11);
                    FillLabelCountDirections();
                    break;
                case 15:
                    SelectedWorker.ChangeContentInDirections(12);
                    FillLabelCountDirections();
                    break;
            }
        }

        private void CreateFilters()
        {
            cbOnline.ItemsSource = Worker.FilterMask_Online;
            cbSiberia009.ItemsSource = Worker.FilterMask_009_MRF_Siberia;
            cbSiberia09.ItemsSource = Worker.FilterMask_09_MRF_Siberia;
            cbUral009.ItemsSource = Worker.FilterMask_009_MRF_Ural;
            cbUral09.ItemsSource = Worker.FilterMask_09_MRF_Ural;
            cbVolga009.ItemsSource = Worker.FilterMask_009_MRF_Volga;
            cbVolga09.ItemsSource = Worker.FilterMask_09_MRF_Volga;
            cbCentr009.ItemsSource = Worker.FilterMask_009_MRF_Centr;
            cbCentr09.ItemsSource = Worker.FilterMask_09_MRF_Centr;
            cbSZ009.ItemsSource = Worker.FilterMask_009_MRF_SZ;
            cbSZ09.ItemsSource = Worker.FilterMask_09_MRF_SZ;
            cbDV009.ItemsSource = Worker.FilterMask_009_MRF_DV;
            cbDV09.ItemsSource = Worker.FilterMask_09_MRF_DV;
            cbSouth009.ItemsSource = Worker.FilterMask_009_MRF_South;
            cbSouth09.ItemsSource = Worker.FilterMask_09_MRF_South;
            cbTopaz.ItemsSource = Worker.FilterMask_TOPAZ;
            cbAll009.ItemsSource = Worker.FilterMask_All009;
            cbAll09.ItemsSource = Worker.FilterMask_All09;
            cbStartSchedule.ItemsSource = Worker.FilterMask_StartSchedule;
            cbEndSchedule.ItemsSource = Worker.FilterMask_EndSchedule;
        }

        private void DispatcherTimer_Tick(object sender, EventArgs e)
        {
            int minutesFile1 = FileOperation.GetLastUpdateFileInMinutes(mainViewModel.settingsAppView.AgTeam29FileName);
            int minutesFile2 = FileOperation.GetLastUpdateFileInMinutes(mainViewModel.settingsAppView.AgentSkillFileName);
            LLastUpdateMinute1.Content = minutesFile1.ToString() + " минут назад";
            LLastUpdateMinute2.Content = minutesFile2.ToString() + " минут назад";
        }

        private void CheckBox_Click(object sender, RoutedEventArgs e)
        {
            CheckBox ckb = e.Source as CheckBox;
            if (ckb != null)
                switch (ckb.Name)
                {
                    case "ckOnline":
                        ApplyNewFilter(cbOnline);
                        break;
                    case "ckTopaz":
                        listApplyFilter.Add(cbTopaz);
                        ApplyNewFilter(cbTopaz);
                        break;
                    case "ckSiberia009":
                        listApplyFilter.Add(cbSiberia009);
                        ApplyNewFilter(cbSiberia009);
                        break;
                    case "ckSiberia09":
                        listApplyFilter.Add(cbSiberia09);
                        ApplyNewFilter(cbSiberia09);
                        break;
                    case "ckUral009":
                        listApplyFilter.Add(cbUral009);
                        ApplyNewFilter(cbUral009);
                        break;
                    case "ckUral09":
                        listApplyFilter.Add(cbUral09);
                        ApplyNewFilter(cbUral09);
                        break;
                    case "ckVolga009":
                        listApplyFilter.Add(cbVolga009);
                        ApplyNewFilter(cbVolga009);
                        break;
                    case "ckVolga09":
                        listApplyFilter.Add(cbVolga09);
                        ApplyNewFilter(cbVolga09);
                        break;
                    case "ckCentr009":
                        listApplyFilter.Add(cbCentr009);
                        ApplyNewFilter(cbCentr009);
                        break;
                    case "ckCentr09":
                        listApplyFilter.Add(cbCentr09);
                        ApplyNewFilter(cbCentr09);
                        break;
                    case "ckSZ009":
                        listApplyFilter.Add(cbSZ009);
                        ApplyNewFilter(cbSZ009);
                        break;
                    case "ckSZ09":
                        listApplyFilter.Add(cbSZ09);
                        ApplyNewFilter(cbSZ09);
                        break;
                    case "ckDV009":
                        listApplyFilter.Add(cbDV009);
                        ApplyNewFilter(cbDV009);
                        break;
                    case "ckDV09":
                        listApplyFilter.Add(cbDV09);
                        ApplyNewFilter(cbDV09);
                        break;
                    case "ckSouth009":
                        listApplyFilter.Add(cbSouth009);
                        ApplyNewFilter(cbSouth009);
                        break;
                    case "ckSouth09":
                        listApplyFilter.Add(cbSouth09);
                        ApplyNewFilter(cbSouth09);
                        break;
                    case "ckAll009":
                        listApplyFilter.Add(cbAll009);
                        ApplyNewFilter(cbAll009);
                        break;
                    case "ckAll09":
                        listApplyFilter.Add(cbAll09);
                        ApplyNewFilter(cbAll09);
                        break;
                    case "ckStartSchedule":
                        ApplyNewFilter(cbStartSchedule);
                        break;
                    case "ckEndSchedule":
                        ApplyNewFilter(cbEndSchedule);
                        break;
                }
        }

        private void ApplyNewFilter(ComboBox cbb)
        {
            List<string> selectedItemsCaption = new List<string>();
            List<Worker> wkrTemp = new List<Worker>();
            foreach (Item item in cbb.Items)
                if (item.IsSelected)
                    selectedItemsCaption.Add(item.Text);
            foreach (string s in selectedItemsCaption)
            {
                switch (cbb.Name)
                {
                    case "cbOnline":
                        bool online = false;
                        if (s == "Online") online = true;
                        wkrTemp.AddRange(ListWorker.FindAll(x => x.IsOnline == online));
                        break;
                    case "cbSiberia009":
                        wkrTemp.AddRange(ListWorker.FindAll(x => x.Directions[0] == s));
                        break;
                    case "cbSiberia09":
                        wkrTemp.AddRange(ListWorker.FindAll(x => x.Directions[1] == s));
                        break;
                    case "cbUral009":
                        wkrTemp.AddRange(ListWorker.FindAll(x => x.Directions[2] == s));
                        break;
                    case "cbUral09":
                        wkrTemp.AddRange(ListWorker.FindAll(x => x.Directions[3] == s));
                        break;
                    case "cbVolga009":
                        wkrTemp.AddRange(ListWorker.FindAll(x => x.Directions[4] == s));
                        break;
                    case "cbVolga09":
                        wkrTemp.AddRange(ListWorker.FindAll(x => x.Directions[5] == s));
                        break;
                    case "cbCentr009":
                        wkrTemp.AddRange(ListWorker.FindAll(x => x.Directions[6] == s));
                        break;
                    case "cbCentr09":
                        wkrTemp.AddRange(ListWorker.FindAll(x => x.Directions[7] == s));
                        break;
                    case "cbSZ009":
                        wkrTemp.AddRange(ListWorker.FindAll(x => x.Directions[8] == s));
                        break;
                    case "cbSZ09":
                        wkrTemp.AddRange(ListWorker.FindAll(x => x.Directions[9] == s));
                        break;
                    case "cbDV009":
                        wkrTemp.AddRange(ListWorker.FindAll(x => x.Directions[10] == s));
                        break;
                    case "cbDV09":
                        wkrTemp.AddRange(ListWorker.FindAll(x => x.Directions[11] == s));
                        break;
                    case "cbTopaz":
                        wkrTemp.AddRange(ListWorker.FindAll(x => x.Directions[12] == s));
                        break;
                    case "cbSouth009":
                        wkrTemp.AddRange(ListWorker.FindAll(x => x.Directions[13] == s));
                        break;
                    case "cbSouth09":
                        wkrTemp.AddRange(ListWorker.FindAll(x => x.Directions[14] == s));
                        break;
                    case "cbAll009":
                        wkrTemp.AddRange(ListWorker.FindAll(x => x.CountAllDirections[0] == Convert.ToInt32(s)));
                        break;
                    case "cbAll09":
                        wkrTemp.AddRange(ListWorker.FindAll(x => x.CountAllDirections[1] == Convert.ToInt32(s)));
                        break;
                    case "cbStartSchedule":
                        wkrTemp.AddRange(ListWorker.FindAll(x => x.StartSchedule == s));
                        break;
                    case "cbEndSchedule":
                        wkrTemp.AddRange(ListWorker.FindAll(x => x.EndSchedule == s));
                        break;
                }
            }
            Worker.ClearFilterMask();
            ListWorker = wkrTemp;
            mainViewModel.WorkerSource.AddNewRange(wkrTemp);
            foreach (Worker w in mainViewModel.WorkerSource)
                w.ToDirections(true);
            Worker.SortFilterMask();
            FillLabelCountDirections();
            CreateFilters();
            LSelectedWorkers.Content = mainViewModel.WorkerSource.Count;
        }

        private void CB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ComboBox cmb = e.Source as ComboBox;
            if (cmb != null) cmb.Text = null;
        }

        private void WorkerForTomorrow()
        {
            Dictionary<string, List<string>> dic = mainViewModel.settingsAppView.ConvertStringToDic();
            ExcelDataImport excelDataImport = new ExcelDataImport();

            if (!excelDataImport.ImportDataTables(dic))
            {
                lefttxtblock.Text = excelDataImport.ErrorMessage;
                lefttxtblock.Foreground = new SolidColorBrush(Colors.White);
                lefttxtblock.Background = new SolidColorBrush(Colors.Red);
                return;
            }







            List<Worker> AllWorkers = new List<Worker>();
            //Формируем список: Логин - Направления
            foreach (DataRow row in excelDataImport.dicDataTable[3][0].Rows) // 3 - AgTeam29FileName
            {
                if (!row[2].ToString().StartsWith("09")) continue;
                int idx = AllWorkers.FindIndex(x => x.AgentName == row[2].ToString());
                if (idx != -1) AllWorkers[idx].ToInDirections(row[3].ToString());
                else
                {
                    AllWorkers.Add(new Worker(row[2].ToString()));
                    idx = AllWorkers.Count - 1;
                    AllWorkers[idx].ToInDirections(row[3].ToString());
                }
            }
            //Отмечаем тех кто онлайн и актуализируем подключенные направления
            //foreach (Worker w in AllWorkers)
            //    w.IsOnline = false;
            foreach (DataRow row in excelDataImport.dicDataTable[2][0].Rows) // 2 - AgentSkillFileName
            {
                int idx = AllWorkers.FindIndex(x => x.AgentName == row[1].ToString());
                if (idx != -1)
                {
                    AllWorkers[idx].IsOnline = true;
                    AllWorkers[idx].ClearInDirections();
                }
            }
            foreach (DataRow row in excelDataImport.dicDataTable[2][0].Rows)
            {
                int idx = AllWorkers.FindIndex(x => x.AgentName == row[1].ToString());
                if (idx != -1) AllWorkers[idx].ToInDirections(row[0].ToString());
            }
            //Заполняем данные по обучению
            foreach (DataRow row in excelDataImport.dicDataTable[1][1].Rows)
            {
                string s = row[2].ToString();
                int idx = AllWorkers.FindIndex(x => x.AgentName == row[2].ToString());
                if (idx != -1)
                {
                    for (int i = 3; i < 18; i++)
                        AllWorkers[idx].Training[i - 3] = row[i].ToString();
                    AllWorkers[idx].ToDirections();
                }
            }
            //Заолняем ФИО известных сотрудников
            DataColumnCollection dcc1 = excelDataImport.dicDataTable[1][0].Columns; // 1 - StatisticaFileName
            int idxFullName = dcc1.IndexOf("ФИО"), idxLogins = dcc1.IndexOf("Login Name");
            foreach (DataRow row in excelDataImport.dicDataTable[1][0].Rows)
            {
                int idx = AllWorkers.FindIndex(x => x.AgentName == row[idxLogins].ToString());
                if (idx != -1)
                {
                    if(AllWorkers[idx].FullName != "NULL" && AllWorkers[idx].FullName != row[idxFullName].ToString().TrimEnd('.'))
                    {
                        lefttxtblock.Text = $"Ошибка! {AllWorkers[idx].FullName} и {row[idxFullName].ToString().TrimEnd('.')} зарегистрированы на одном логине: {AllWorkers[idx].AgentName}";
                        lefttxtblock.Foreground = new SolidColorBrush(Colors.White);
                        lefttxtblock.Background = new SolidColorBrush(Colors.Red);
                        return;
                    }
                    else
                        AllWorkers[idx].FullName = row[idxFullName].ToString().TrimEnd('.');
                }
            }
            //Заполняем время смены согласно графику
            foreach (DataRow row in excelDataImport.dicDataTable[0][0].Rows)  // 0 - ScheduleFileName
            {
                int offsetday = 5 + DateTime.Now.AddDays(1).Day;
                string _fullName = row[4].ToString();
                if (_fullName.EndsWith("."))
                {
                    _fullName = _fullName.TrimEnd('.');
                    int idx = AllWorkers.FindIndex(x => x.FullName == _fullName.TrimEnd('.'));
                    if (idx != -1)
                    {
                        string schema = row[offsetday].ToString();
                        if (schema.IndexOf(':') != -1)
                        {
                            int offset = schema.IndexOf('-');
                            string startScheduleNew = schema.Substring(0, offset);
                            TimeSpan startNew = TimeSpan.Parse(startScheduleNew);
                            string endScheduleNew = schema.Substring(offset + 1).TrimEnd(',');
                            TimeSpan endNew = TimeSpan.Parse(endScheduleNew);
                            string startScheduleOld = AllWorkers[idx].StartSchedule;
                            if (startScheduleOld == "NULL") startScheduleOld = "23:59";
                            TimeSpan startOld = TimeSpan.Parse(startScheduleOld);
                            string endScheduleOld = AllWorkers[idx].EndSchedule;
                            if (endScheduleOld == "NULL") endScheduleOld = "0:01";
                            TimeSpan endOld = TimeSpan.Parse(endScheduleOld);
                            if (startNew.TotalSeconds < startOld.TotalSeconds)
                                AllWorkers[idx].StartSchedule = startScheduleNew;
                            if (endNew.TotalSeconds > endOld.TotalSeconds)
                                AllWorkers[idx].EndSchedule = endScheduleNew;
                            continue;
                        }
                    }
                }
                int idxWorker = AllWorkers.FindIndex(x => x.FullName == _fullName);
                if (idxWorker == -1) continue;
                try
                {
                    string schema = row[offsetday].ToString();
                    if (schema.IndexOf(':') != -1)
                    {
                        int offset = schema.IndexOf('-');
                        AllWorkers[idxWorker].StartSchedule = schema.Substring(0, offset);
                        AllWorkers[idxWorker].EndSchedule = schema.Substring(offset + 1).TrimEnd(',');
                        AllWorkers[idxWorker].IsWorksToday = true;
                    }
                }
                catch (IndexOutOfRangeException)
                {
                    lefttxtblock.Text = $"Ошибка! Нет данных за {DateTime.Today.ToShortDateString()}";
                }
            }

            ListWorker = AllWorkers.FindAll(x => x.IsWorksToday == true);
            LSelectedWorkers.Content = ListWorker.Count;
            Worker.ClearFilterMask();
            foreach (Worker w in ListWorker)
                w.ToDirections(true);
            Worker.SortFilterMask();
            FillLabelCountDirections();
            listApplyFilter.Clear();
            mainViewModel.WorkerSource.AddNewRange(ListWorker);
            CreateFilters();
            menuItemUpdateData.IsEnabled = true;
        }

        private void WorkerForToday()
        {
            Dictionary<string, List<string>> dic = mainViewModel.settingsAppView.ConvertStringToDic();
            ExcelDataImport excelDataImport = new ExcelDataImport();

            if (!excelDataImport.ImportDataTables(dic))
            {
                lefttxtblock.Text = excelDataImport.ErrorMessage;
                lefttxtblock.Foreground = new SolidColorBrush(Colors.White);
                lefttxtblock.Background = new SolidColorBrush(Colors.Red);
                return;
            }




            List<Worker> AllWorkers = new List<Worker>();
            //Формируем список: Логин - Направления
            foreach (DataRow row in excelDataImport.dicDataTable[3][0].Rows) // 3 - AgTeam29FileName
            {
                if (!row[2].ToString().StartsWith("09")) continue;
                int idx = AllWorkers.FindIndex(x => x.AgentName == row[2].ToString());
                if (idx != -1) AllWorkers[idx].ToInDirections(row[3].ToString());
                else
                {
                    AllWorkers.Add(new Worker(row[2].ToString()));
                    idx = AllWorkers.Count - 1;
                    AllWorkers[idx].ToInDirections(row[3].ToString());
                }
            }
            //Отмечаем тех кто онлайн и актуализируем подключенные направления
            //foreach (Worker w in AllWorkers)
            //    w.IsOnline = false;
            foreach (DataRow row in excelDataImport.dicDataTable[2][0].Rows) // 2 - AgentSkillFileName
            {
                int idx = AllWorkers.FindIndex(x => x.AgentName == row[1].ToString());
                if (idx != -1)
                {
                    AllWorkers[idx].IsOnline = true;
                    AllWorkers[idx].IsWorksToday = true;
                    AllWorkers[idx].ClearInDirections();
                }
            }
            foreach (DataRow row in excelDataImport.dicDataTable[2][0].Rows)
            {
                int idx = AllWorkers.FindIndex(x => x.AgentName == row[1].ToString());
                if (idx != -1) AllWorkers[idx].ToInDirections(row[0].ToString());
            }
            //Заполняем данные по обучению
            foreach (DataRow row in excelDataImport.dicDataTable[1][1].Rows)
            {
                string s = row[2].ToString();
                int idx = AllWorkers.FindIndex(x => x.AgentName == row[2].ToString());
                if (idx != -1)
                {
                    for (int i = 3; i < 18; i++)
                        AllWorkers[idx].Training[i - 3] = row[i].ToString();
                    AllWorkers[idx].ToDirections();
                }
            }
            //Заолняем ФИО известных сотрудников
            DataColumnCollection dcc1 = excelDataImport.dicDataTable[1][0].Columns; // 1 - StatisticaFileName
            int idxFullName = dcc1.IndexOf("ФИО"), idxLogins = dcc1.IndexOf("Login Name");
            foreach (DataRow row in excelDataImport.dicDataTable[1][0].Rows)
            {
                int idx = AllWorkers.FindIndex(x => x.AgentName == row[idxLogins].ToString());
                if (idx != -1)
                {
                    if (AllWorkers[idx].FullName != "NULL" && AllWorkers[idx].FullName != row[idxFullName].ToString().TrimEnd('.'))
                    {
                        lefttxtblock.Text = $"Ошибка! {AllWorkers[idx].FullName} и {row[idxFullName].ToString().TrimEnd('.')} зарегистрированы на одном логине: {AllWorkers[idx].AgentName}";
                        lefttxtblock.Foreground = new SolidColorBrush(Colors.White);
                        lefttxtblock.Background = new SolidColorBrush(Colors.Red);
                        return;
                    }
                    else
                        AllWorkers[idx].FullName = row[idxFullName].ToString().TrimEnd('.');
                }
            }
            //Заполняем время смены согласно графику
            foreach (DataRow row in excelDataImport.dicDataTable[0][0].Rows)  // 0 - ScheduleFileName
            {
                int offsetday = 5 + DateTime.Now.Day;
                string _fullName = row[4].ToString();
                if (_fullName.EndsWith("."))
                {
                    _fullName = _fullName.TrimEnd('.');
                    int idx = AllWorkers.FindIndex(x => x.FullName == _fullName.TrimEnd('.'));
                    if(idx != -1)
                    {
                        string schema = row[offsetday].ToString();
                        if (schema.IndexOf(':') != -1)
                        {
                            int offset = schema.IndexOf('-');
                            string startScheduleNew = schema.Substring(0, offset);
                            TimeSpan startNew = TimeSpan.Parse(startScheduleNew);
                            string endScheduleNew = schema.Substring(offset + 1).TrimEnd(',');
                            TimeSpan endNew = TimeSpan.Parse(endScheduleNew);
                            string startScheduleOld = AllWorkers[idx].StartSchedule;
                            if (startScheduleOld == "NULL") startScheduleOld = "23:59";
                            TimeSpan startOld = TimeSpan.Parse(startScheduleOld);
                            string endScheduleOld = AllWorkers[idx].EndSchedule;
                            if (endScheduleOld == "NULL") endScheduleOld = "0:01";
                            TimeSpan endOld = TimeSpan.Parse(endScheduleOld);
                            if (startNew.TotalSeconds < startOld.TotalSeconds)
                                AllWorkers[idx].StartSchedule = startScheduleNew;
                            if (endNew.TotalSeconds > endOld.TotalSeconds)
                                AllWorkers[idx].EndSchedule = endScheduleNew;
                            continue;
                        }
                    }
                }
                int idxWorker = AllWorkers.FindIndex(x => x.FullName == _fullName);
                if (idxWorker == -1) continue;
                try
                {
                    string schema = row[offsetday].ToString();
                    if (schema.IndexOf(':') != -1)
                    {
                        int offset = schema.IndexOf('-');
                        AllWorkers[idxWorker].StartSchedule = schema.Substring(0, offset);
                        AllWorkers[idxWorker].EndSchedule = schema.Substring(offset + 1).TrimEnd(',');
                        AllWorkers[idxWorker].IsWorksToday = true;
                    }                    
                }
                catch (IndexOutOfRangeException)
                {
                    lefttxtblock.Text = $"Ошибка! Нет данных за {DateTime.Today.ToShortDateString()}";
                }
            }
            
            _workers.AddNewRange(AllWorkers);
            cvsWrk.Filter += CollectionViewSource_Filter;
            Worker.ClearFilterMask();
            foreach (Worker w in _workers)
                w.ToDirections(true);
            Worker.SortFilterMask();
            FillLabelCountDirections();
            listApplyFilter.Clear();
            mainViewModel.WorkerSource.AddNewRange(_workers);
            CreateFilters();
            menuItemUpdateData.IsEnabled = true;
        }

        private void Label_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            Label label = e.Source as Label;
            if (label != null)
                if (TBDirectionsCount == null)
                {
                    object RowPos = label.GetValue(Grid.RowProperty);
                    object ColPos = label.GetValue(Grid.ColumnProperty);
                    SaveLabel = label;
                    idxRowChanged = (int)RowPos - 1;
                    idxColumnChanged = (int)ColPos;
                    TBDirectionsCount = new TextBox();
                    TBDirectionsCount.Margin = new Thickness(0, 5, 0, 10);
                    TBDirectionsCount.VerticalContentAlignment = VerticalAlignment.Center;
                    TBDirectionsCount.Name = "TBLabel";
                    TBDirectionsCount.KeyUp += TextBox_KeyUp;
                    TBDirectionsCount.PreviewTextInput += TextValidation;
                    Grid4Label.Children.Add(TBDirectionsCount);
                    Grid4Label.RegisterName(TBDirectionsCount.Name, TBDirectionsCount);
                    TBDirectionsCount.SetValue(Grid.RowProperty, RowPos);
                    TBDirectionsCount.SetValue(Grid.ColumnProperty, ColPos);
                    TBDirectionsCount.Focus();
                }
        }

        private void TextBox_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                TextBox txtBox = e.Source as TextBox;
                double dcount;
                int d;
                if (txtBox != null)
                {
                    if (txtBox.Name == "TBLabel")
                    {
                        if (txtBox.Text == "")
                        {
                            if (idxColumnChanged == 2) mainViewModel.settingsAppView.RecommendedNumberOfWorkerDay[idxRowChanged] = "0";
                            if (idxColumnChanged == 3) mainViewModel.settingsAppView.RecommendedNumberOfWorkerEvening[idxRowChanged] = "0";
                        }
                        else
                        {
                            if (idxColumnChanged == 2) mainViewModel.settingsAppView.RecommendedNumberOfWorkerDay[idxRowChanged] = txtBox.Text;
                            if (idxColumnChanged == 3) mainViewModel.settingsAppView.RecommendedNumberOfWorkerEvening[idxRowChanged] = txtBox.Text;
                        }
                        Grid4Label.UnregisterName(TBDirectionsCount.Name);
                        Grid4Label.Children.Remove(TBDirectionsCount);
                        TBDirectionsCount = null;
                        if(SaveLabel.Name == "LSiberia09")
                        {
                            dcount = Convert.ToDouble(LSiberia09.Content) * 0.3;
                            d = Convert.ToInt32(dcount);
                            mainViewModel.settingsAppView.RecommendedNumberOfWorkerDay[1] = d.ToString();//LCentr09
                            mainViewModel.settingsAppView.RecommendedNumberOfWorkerDay[7] = d.ToString();//LUral09.Content = d.ToString();
                            mainViewModel.settingsAppView.RecommendedNumberOfWorkerDay[9] = d.ToString();//LVolga09.Content = d.ToString();
                            dcount = Convert.ToDouble(LSiberia09.Content) * 0.55;
                            d = Convert.ToInt32(dcount);
                            mainViewModel.settingsAppView.RecommendedNumberOfWorkerDay[11] = d.ToString();//LSouth09.Content = d.ToString();
                        }
                        SaveLabel = null;
                        lefttxtblock.Text = FileOperation.SaveSetFile(mainViewModel.settingsAppView);
                        lefttxtblock.Foreground = new SolidColorBrush(Colors.Black);
                        lefttxtblock.Background = new SolidColorBrush(Colors.White);
                    }
                }
            }
        }

        private void TextValidation(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !new Regex("^[0-9]").IsMatch(e.Text);
        }

        private void FillLabelCountDirections()
        {
            /*LC009Centr.Content = Worker.CountInDirections[6].ToString();
            LC09Centr.Content = Worker.CountInDirections[7].ToString();
            LC009SZ.Content = Worker.CountInDirections[8].ToString();
            LC09SZ.Content = Worker.CountInDirections[9].ToString();
            LC009Siberia.Content = Worker.CountInDirections[0].ToString();
            LC09Siberia.Content = Worker.CountInDirections[1].ToString();
            LC009Ural.Content = Worker.CountInDirections[2].ToString();
            LC09Ural.Content = Worker.CountInDirections[3].ToString();
            LC009Volga.Content = Worker.CountInDirections[4].ToString();
            LC09Volga.Content = Worker.CountInDirections[5].ToString();
            LC009South.Content = Worker.CountInDirections[13].ToString();
            LC09South.Content = Worker.CountInDirections[14].ToString();
            LC009DV.Content = Worker.CountInDirections[10].ToString();
            LC09DV.Content = Worker.CountInDirections[11].ToString();*/
        }

        private void RadioButton_Checked(object sender, RoutedEventArgs e)
        {
            RadioButton radioButton = e.Source as RadioButton;
            if (radioButton.Name == "RBDay")
            {
                if (RBEvening != null) RBEvening.IsChecked = false;
            }
            else
                RBDay.IsChecked = false;
        }

        private void CollectionViewSource_Filter(object sender, FilterEventArgs e)
        {
            Worker wkr = e.Item as Worker;
            if (wkr.IsWorksToday)
            {
                for (int i = 0; i < wkr.InDirections.Length; i++)
                {
                    if (wkr.InDirections[i] == true)
                    {
                        mainViewModel.settingsAppView.CurrentNumberOfWorker[i]++;
                    }
                }
                e.Accepted = true;
            }
            else e.Accepted = false;
        }
    }
}
