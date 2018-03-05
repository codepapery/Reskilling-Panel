using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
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
        private MainViewModel mainViewModel;
        private TextBox TBDirectionsCount = null;
        private Label SaveLabel = null;
        private Workers _workers;
        private CollectionViewSource cvsWrk;
        private CheckBox checkedContent = null;
        private Stack<int> stackFilter;
        private int IndexToSkip
        {
            get
            {
                if (checkedContent == null) return -1;
                switch (checkedContent.Name)
                {
                    case "ckOnline": return 0;
                    case "ckCentr009": return 7;
                    case "ckCentr09": return 8;
                    case "ckSZ009": return 9;
                    case "ckSZ09": return 10;
                    case "ckSiberia009": return 1;
                    case "ckSiberia09": return 2;
                    case "ckUral009": return 3;
                    case "ckUral09": return 4;
                    case "ckVolga009": return 5;
                    case "ckVolga09": return 6;
                    case "ckSouth009": return 14;
                    case "ckSouth09": return 15;
                    case "ckDV009": return 11;
                    case "ckDV09": return 12;
                    case "ckTopaz": return 13;
                    case "ckAll09": return 16;
                    case "ckAll009": return 17;
                    case "ckStartSchedule": return 18;
                    case "ckEndSchedule": return 19;
                    default: return -1;
                }
            }
        }

        public MainWindow()
        {
            InitializeComponent();
            _workers = (Workers)this.Resources["workers"];
            cvsWrk = (CollectionViewSource)this.Resources["cvsWorkers"];
            cvsWrk.Filter += CvsWrk_Filter;
            stackFilter = new Stack<int>();
            menuItemUpdateData.IsEnabled = false;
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
                ApplyNewFilter();
            }

            if (((MenuItem)sender).Header.ToString() == "Сбросить")
            {
                stackFilter.Clear();
                ApplyNewFilter();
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
                    break;
                case 2:
                    SelectedWorker.ChangeContentInDirections(7);
                    break;
                case 3:
                    SelectedWorker.ChangeContentInDirections(8);
                    break;
                case 4:
                    SelectedWorker.ChangeContentInDirections(9);
                    break;
                case 5:
                    SelectedWorker.ChangeContentInDirections(0);
                    break;
                case 6:
                    SelectedWorker.ChangeContentInDirections(1);
                    break;
                case 7:
                    SelectedWorker.ChangeContentInDirections(2);
                    break;
                case 8:
                    SelectedWorker.ChangeContentInDirections(3);
                    break;
                case 9:
                    SelectedWorker.ChangeContentInDirections(4);
                    break;
                case 10:
                    SelectedWorker.ChangeContentInDirections(5);
                    break;
                case 11:
                    SelectedWorker.ChangeContentInDirections(13);
                    break;
                case 12:
                    SelectedWorker.ChangeContentInDirections(14);
                    break;
                case 13:
                    SelectedWorker.ChangeContentInDirections(10);
                    break;
                case 14:
                    SelectedWorker.ChangeContentInDirections(11);
                    break;
                case 15:
                    SelectedWorker.ChangeContentInDirections(12);
                    break;
            }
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
            if (e.Source is CheckBox cb)
            {
                checkedContent = cb;
                if (cb.IsChecked == false) stackFilter.Push(IndexToSkip);
                else
                {
                    int idx = stackFilter.Pop();
                    if(idx > 0 && idx <= 15)
                    {
                        ICollection<int> keys = Worker.OriginalInputFilter.Keys;
                        ContentOfFilter filterElement = new ContentOfFilter { Text = cb.Content.ToString(), IsSelected = true };
                        for (int i = 0; i < keys.Count; i++)
                        {
                            if (Worker.OriginalInputFilter[i].Contains(filterElement))
                            {
                                int k = i + 1;
                                switch (k)
                                {
                                    case 1:
                                        if (!Worker.FilterMask_009_MRF_Siberia.Contains(filterElement))
                                            Worker.FilterMask_009_MRF_Siberia.Add(filterElement);
                                        break;
                                    case 2:
                                        if (!Worker.FilterMask_09_MRF_Siberia.Contains(filterElement))
                                            Worker.FilterMask_09_MRF_Siberia.Add(filterElement);
                                        break;
                                    case 3:
                                        if (!Worker.FilterMask_009_MRF_Ural.Contains(filterElement))
                                            Worker.FilterMask_009_MRF_Ural.Add(filterElement);
                                        break;
                                    case 4:
                                        if (!Worker.FilterMask_09_MRF_Ural.Contains(filterElement))
                                            Worker.FilterMask_09_MRF_Ural.Add(filterElement);
                                        break;
                                    case 5:
                                        if (!Worker.FilterMask_009_MRF_Volga.Contains(filterElement))
                                            Worker.FilterMask_009_MRF_Volga.Add(filterElement);
                                        break;
                                    case 6:
                                        if (!Worker.FilterMask_09_MRF_Volga.Contains(filterElement))
                                            Worker.FilterMask_09_MRF_Volga.Add(filterElement);
                                        break;
                                    case 7:
                                        if (!Worker.FilterMask_009_MRF_Centr.Contains(filterElement))
                                            Worker.FilterMask_009_MRF_Centr.Add(filterElement);
                                        break;
                                    case 8:
                                        if (!Worker.FilterMask_09_MRF_Centr.Contains(filterElement))
                                            Worker.FilterMask_09_MRF_Centr.Add(filterElement);
                                        break;
                                    case 9:
                                        if (!Worker.FilterMask_009_MRF_SZ.Contains(filterElement))
                                            Worker.FilterMask_009_MRF_SZ.Add(filterElement);
                                        break;
                                    case 10:
                                        if (!Worker.FilterMask_09_MRF_SZ.Contains(filterElement))
                                            Worker.FilterMask_09_MRF_SZ.Add(filterElement);
                                        break;
                                    case 11:
                                        if (!Worker.FilterMask_009_MRF_DV.Contains(filterElement))
                                            Worker.FilterMask_009_MRF_DV.Add(filterElement);
                                        break;
                                    case 12:
                                        if (!Worker.FilterMask_09_MRF_DV.Contains(filterElement))
                                            Worker.FilterMask_09_MRF_DV.Add(filterElement);
                                        break;
                                    case 13:
                                        if (!Worker.FilterMask_TOPAZ.Contains(filterElement))
                                            Worker.FilterMask_TOPAZ.Add(filterElement);
                                        break;
                                    case 14:
                                        if (!Worker.FilterMask_009_MRF_South.Contains(filterElement))
                                            Worker.FilterMask_009_MRF_South.Add(filterElement);
                                        break;
                                    case 15:
                                        if (!Worker.FilterMask_09_MRF_South.Contains(filterElement))
                                            Worker.FilterMask_09_MRF_South.Add(filterElement);
                                        break;
                                }
                            }
                        }
                    }
                }
            }
            ApplyNewFilter();
        }

        private void ApplyNewFilter()
        {
            //var s1 = Stopwatch.StartNew();
            cvsWrk.View.Refresh();
            Worker.RefillingContentForFilterComplete(IndexToSkip);
            //s1.Stop();
            //Debug.WriteLine("Time elapsed: {0}", s1.Elapsed);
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
            Worker.FreezeNumberWorker = false;
            checkedContent = null;
            List<Worker> AllWorkers = new List<Worker>();
            //Формируем список Логин - ФИО + данные по обучению и проверяем его на дубликаты
            Dictionary<string, List<string>> dLoginFullName = new Dictionary<string, List<string>>();
            foreach (DataRow row in excelDataImport.dicDataTable[1][1].Rows)
            {
                string _login = row[2].ToString();
                if (!_login.StartsWith("09")) continue;
                string _fullName = row[1].ToString();
                if (dLoginFullName.ContainsKey(_login))
                {
                    if (dLoginFullName[_login].IndexOf(_fullName) != -1)
                    {
                        Clipboard.SetText(_fullName);
                        lefttxtblock.Text = $"Ошибка! Найдены дубликаты: {_login} и {_fullName} в {mainViewModel.settingsAppView.ST_LeaningList}. {_fullName} скопирован в буфер обмена.";
                        lefttxtblock.Foreground = new SolidColorBrush(Colors.White);
                        lefttxtblock.Background = new SolidColorBrush(Colors.Red);
                        return;
                    }
                    else
                    {
                        dLoginFullName[_login].Add(_fullName);
                        dLoginFullName[_login].Add("Training");
                        for (int i = 3; i < 18; i++)
                            dLoginFullName[_login].Add(row[i].ToString());
                    }
                }
                else
                {
                    dLoginFullName[_login] = new List<string>
                    {
                        _fullName,
                        "Training"
                    };
                    for (int i = 3; i < 18; i++)
                        dLoginFullName[_login].Add(row[i].ToString());
                }
            }
            //Заполняем время смены согласно графику и добавляем тех, кто еще будет работать сегодня
            foreach (DataRow row in excelDataImport.dicDataTable[0][0].Rows)  // 0 - ScheduleFileName
            {
                int offsetday = 5 + DateTime.Now.AddDays(1).Day;
                string _fullName = row[4].ToString().TrimEnd('.');
                string schema = row[offsetday].ToString();
                if (_fullName.ToLower().StartsWith("вакансия")) continue;
                if (schema.IndexOf(':') == -1) continue;
                else
                {
                    int idx = AllWorkers.FindIndex(x => x.FullName == _fullName); //Есть такой сотрудник?
                    //Если нет, то добавляем
                    if (idx == -1)
                    {
                        string _login = dLoginFullName.FirstOrDefault(x => x.Value.Contains(_fullName)).Key;
                        List<string> _workerInfo = new List<string>
                        {
                            _fullName
                        };
                        if (_login == null) _login = "NULL";
                        else _workerInfo = dLoginFullName[_login];
                        AllWorkers.Add(new Worker(_login, _workerInfo));
                        idx = AllWorkers.Count - 1;
                        int offset = schema.IndexOf('-');
                        TimeSpan timeSpan = TimeSpan.Parse(schema.Substring(0, offset));
                        AllWorkers[idx].StartSchedule = timeSpan.ToString(@"hh\:mm");
                        string end = schema.Substring(offset + 1).TrimEnd(',', '.');
                        if (end == "24:00") AllWorkers[idx].EndSchedule = end;
                        else
                        {
                            timeSpan = TimeSpan.Parse(end);
                            AllWorkers[idx].EndSchedule = timeSpan.ToString(@"hh\:mm");
                        }
                    }
                }
            }
            //Отмечаем тех кто онлайн и отмечаем подключенные направления
            foreach (DataRow row in excelDataImport.dicDataTable[2][0].Rows) // 2 - AgentSkillFileName
            {
                if (row[1].ToString() == "EnterpriseName" || row[1].ToString() == "") continue;
                int idx = AllWorkers.FindIndex(x => x.AgentName == row[1].ToString());
                if (idx != -1)
                {
                    AllWorkers[idx].IsOnline = true;
                    AllWorkers[idx].ToInDirections(row[0].ToString());
                }
            }
            //Формируем список: Логин - Направления
            foreach (DataRow row in excelDataImport.dicDataTable[3][0].Rows) // 3 - AgTeam29FileName
            {
                if (!row[2].ToString().StartsWith("09")) continue;
                int idx = AllWorkers.FindIndex(x => x.AgentName == row[2].ToString());
                if (idx != -1)
                {
                    if (AllWorkers[idx].IsOnline) continue;
                    AllWorkers[idx].ToInDirections(row[3].ToString());
                }
            }

            stackFilter.Clear();
            _workers.AddNewRange(AllWorkers);
            Worker.RefillingContentForFilterComplete(-1);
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
            Worker.FreezeNumberWorker = false;
            checkedContent = null;
            List<Worker> AllWorkers = new List<Worker>();

            //Формируем список Логин - ФИО + данные по обучению и проверяем его на дубликаты
            Dictionary<string, List<string>> dLoginFullName = new Dictionary<string, List<string>>();
            foreach (DataRow row in excelDataImport.dicDataTable[1][1].Rows)
            {
                string _login = row[2].ToString();
                if (!_login.StartsWith("09")) continue;
                string _fullName = row[1].ToString();
                if (dLoginFullName.ContainsKey(_login))
                {
                    if (dLoginFullName[_login].IndexOf(_fullName) != -1)
                    {
                        Clipboard.SetText(_fullName);
                        lefttxtblock.Text = $"Ошибка! Найдены дубликаты: {_login} и {_fullName} в {mainViewModel.settingsAppView.ST_LeaningList}. {_fullName} скопирован в буфер обмена.";
                        lefttxtblock.Foreground = new SolidColorBrush(Colors.White);
                        lefttxtblock.Background = new SolidColorBrush(Colors.Red);
                        return;
                    }
                    else
                    {
                        dLoginFullName[_login].Add(_fullName);
                        dLoginFullName[_login].Add("Training");
                        for (int i = 3; i < 18; i++)
                            dLoginFullName[_login].Add(row[i].ToString());
                    }
                }
                else
                {
                    dLoginFullName[_login] = new List<string>
                    {
                        _fullName,
                        "Training"
                    };
                    for (int i = 3; i < 18; i++)
                        dLoginFullName[_login].Add(row[i].ToString());
                }
            }
            //Отмечаем тех кто онлайн и отмечаем подключенные направления
            DataView dataView = excelDataImport.dicDataTable[2][0].DefaultView;
            dataView.Sort = "F1 asc";
            DataTable sortedDT = dataView.ToTable();
            foreach (DataRow row in sortedDT.Rows) // 2 - AgentSkillFileName
            {
                string _login = row[1].ToString();
                if ( _login == "EnterpriseName" || _login == "") continue;
                int idx = AllWorkers.FindIndex(x => x.AgentName == _login);
                if (idx != -1) AllWorkers[idx].ToInDirections(row[0].ToString());
                else
                {
                    List<string> _workerInfo = null;
                    if (dLoginFullName.ContainsKey(_login)) _workerInfo = dLoginFullName[_login];
                    AllWorkers.Add(new Worker(_login, _workerInfo, true));
                    idx = AllWorkers.Count - 1;
                    AllWorkers[idx].ToInDirections(row[0].ToString());
                }
            }
            //Заполняем время смены согласно графику и добавляем тех, кто еще будет работать сегодня
            foreach (DataRow row in excelDataImport.dicDataTable[0][0].Rows)  // 0 - ScheduleFileName
            {
                int offsetday = 5 + DateTime.Now.Day;
                string _fullName = row[4].ToString().TrimEnd('.');
                string schema = row[offsetday].ToString();
                if (_fullName.ToLower().StartsWith("вакансия")) continue;
                if (schema.IndexOf(':') == -1) continue;
                else
                {
                    int idx = AllWorkers.FindIndex(x => x.FullName == _fullName); //Есть такой сотрудник в онлайне?
                    //Если нет, то добавляем
                    if (idx == -1)
                    {
                        string _login = dLoginFullName.FirstOrDefault(x => x.Value.Contains(_fullName)).Key;
                        List<string> _workerInfo = new List<string>
                        {
                            _fullName
                        };
                        if (_login == null) _login = "NULL";
                        else _workerInfo = dLoginFullName[_login];
                        AllWorkers.Add(new Worker(_login, _workerInfo));
                        idx = AllWorkers.Count - 1;
                    }
                    int offset = schema.IndexOf('-');
                    TimeSpan timeSpan = TimeSpan.Parse(schema.Substring(0, offset));
                    AllWorkers[idx].StartSchedule = timeSpan.ToString(@"hh\:mm");
                    string end = schema.Substring(offset + 1).TrimEnd(',', '.');
                    if (end == "24:00") AllWorkers[idx].EndSchedule = end;
                    else
                    {
                        timeSpan = TimeSpan.Parse(end);
                        AllWorkers[idx].EndSchedule = timeSpan.ToString(@"hh\:mm");
                    }
                }
            }
                /*_fullName = row[4].ToString();
                if (_fullName.EndsWith("."))
                {
                    _fullName = _fullName.TrimEnd('.');
                    idx = AllWorkers.FindIndex(x => x.FullName == _fullName);
                    if (idx != -1)
                    {
                        schema = row[offsetday].ToString();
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
                try
                {
                    schema = row[offsetday].ToString();
                    if (schema.IndexOf(':') != -1)
                    {
                       
                    }
                }
                catch (IndexOutOfRangeException)
                {
                    lefttxtblock.Text = $"Ошибка! Нет данных за {DateTime.Today.ToShortDateString()}";
                }*/

            //Добавляем подключенные направления для тех кто работает сегодня, но не онлайн
            dataView = excelDataImport.dicDataTable[3][0].DefaultView;
            dataView.Sort = "F4 asc";
            sortedDT = dataView.ToTable();
            foreach (DataRow row in sortedDT.Rows) // 3 - AgTeam29FileName
            {
                if (!row[2].ToString().StartsWith("09")) continue;
                int idx = AllWorkers.FindIndex(x => x.AgentName == row[2].ToString());
                if (idx != -1)
                {
                    if (AllWorkers[idx].IsOnline) continue;
                    AllWorkers[idx].ToInDirections(row[3].ToString());
                }
            }
            stackFilter.Clear();
            _workers.AddNewRange(AllWorkers);
            Worker.RefillingContentForFilterComplete(-1);
            menuItemUpdateData.IsEnabled = true;
        }

        private void CvsWrk_Filter(object sender, FilterEventArgs e)
        {
            Worker _wkr = (Worker)e.Item;
            int count = -1;
            HashSet<int> filterSet = new HashSet<int>(stackFilter);
            foreach(int i in filterSet)
            {
                if (count == 0) break;
                switch (i)
                {
                    case 0:
                        count = Worker.FilterMask_Online.Where(w => w.IsSelected).Count(w => w.Text == (_wkr.IsOnline == true ? "Online" : "Offline"));
                        break;
                    case 1:
                        count = Worker.FilterMask_009_MRF_Siberia.Where(w => w.IsSelected).Count(w => w.Text == _wkr.Directions[0]);
                        break;
                    case 2:
                        count = Worker.FilterMask_09_MRF_Siberia.Where(w => w.IsSelected).Count(w => w.Text == _wkr.Directions[1]);
                        break;
                    case 3:
                        count = Worker.FilterMask_009_MRF_Ural.Where(w => w.IsSelected).Count(w => w.Text == _wkr.Directions[2]);
                        break;
                    case 4:
                        count = Worker.FilterMask_09_MRF_Ural.Where(w => w.IsSelected).Count(w => w.Text == _wkr.Directions[3]);
                        break;
                    case 5:
                        count = Worker.FilterMask_009_MRF_Volga.Where(w => w.IsSelected).Count(w => w.Text == _wkr.Directions[4]);
                        break;
                    case 6:
                        count = Worker.FilterMask_09_MRF_Volga.Where(w => w.IsSelected).Count(w => w.Text == _wkr.Directions[5]);
                        break;
                    case 7:
                        count = Worker.FilterMask_009_MRF_Centr.Where(w => w.IsSelected).Count(w => w.Text == _wkr.Directions[6]);
                        break;
                    case 8:
                        count = Worker.FilterMask_09_MRF_Centr.Where(w => w.IsSelected).Count(w => w.Text == _wkr.Directions[7]);
                        break;
                    case 9:
                        count = Worker.FilterMask_009_MRF_SZ.Where(w => w.IsSelected).Count(w => w.Text == _wkr.Directions[8]);
                        break;
                    case 10:
                        count = Worker.FilterMask_09_MRF_SZ.Where(w => w.IsSelected).Count(w => w.Text == _wkr.Directions[9]);
                        break;
                    case 11:
                        count = Worker.FilterMask_009_MRF_DV.Where(w => w.IsSelected).Count(w => w.Text == _wkr.Directions[10]);
                        break;
                    case 12:
                        count = Worker.FilterMask_09_MRF_DV.Where(w => w.IsSelected).Count(w => w.Text == _wkr.Directions[11]);
                        break;
                    case 13:
                        count = Worker.FilterMask_TOPAZ.Where(w => w.IsSelected).Count(w => w.Text == _wkr.Directions[12]);
                        break;
                    case 14:
                        count = Worker.FilterMask_009_MRF_South.Where(w => w.IsSelected).Count(w => w.Text == _wkr.Directions[13]);
                        break;
                    case 15:
                        count = Worker.FilterMask_09_MRF_South.Where(w => w.IsSelected).Count(w => w.Text == _wkr.Directions[14]);
                        break;
                    case 16:
                        count = Worker.FilterMask_All09.Where(w => w.IsSelected).Count(w => w.Text == _wkr.CountAllDirections[1].ToString());
                        break;
                    case 17:
                        count = Worker.FilterMask_All009.Where(w => w.IsSelected).Count(w => w.Text == _wkr.CountAllDirections[0].ToString());
                        break;
                    case 18:
                        count = Worker.FilterMask_StartSchedule.Where(w => w.IsSelected).Count(w => w.Text == _wkr.StartSchedule);
                        break;
                    case 19:
                        count = Worker.FilterMask_EndSchedule.Where(w => w.IsSelected).Count(w => w.Text == _wkr.EndSchedule);
                        break;
                }
            }
            if (count == 0)
            {
                e.Accepted = false;
                return;
            }
            _wkr.RefillingContentForFilter(IndexToSkip);
            e.Accepted = true;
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
                    TBDirectionsCount.Margin = new Thickness(5, 5, 5, 5);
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
    }
}
