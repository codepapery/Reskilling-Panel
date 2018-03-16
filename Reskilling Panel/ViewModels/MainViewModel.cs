using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Threading;
using System.Xml.Serialization;

namespace Reskilling_Panel
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private Workers _workers;
        private CollectionViewSource cvsWrk;
        private Stack<int> stackFilter;
        private int IndexToSkip = -1;

        private SettingsViewModel _settingsAppView;
        private string _statusOfExecution;
        private string _selectedDate;
        private string _lastUpdateForAgTeam29FileName;
        private string _lastUpdateForAgentSkillFileName;
        private bool _enableShowWorkersMenuItem;
        private bool _enableUpdateMenuItem;
        private bool _checkRadioButtonDay;
        private bool _checkRadioButtonEvening;
        private RelayCommand _selectedMenuItemCommand;
        private RelayCommand _checkedFilterElementCommand;
        private RelayCommand _doubleLeftClickCommand;
        private CreateListOfWorkers createListOfWorkers;

        public string SelectedDate
        {
            get { return _selectedDate ?? "01.01.1970"; }
            set
            {
                _selectedDate = value;
                OnPropertyChanged();
            }
        }
        public RelayCommand SelectedMenuItemCommand
        {
            get
            {
                return _selectedMenuItemCommand ??
                  (_selectedMenuItemCommand = new RelayCommand(param => OnSelectedMenuItem(param)));
            }
        }
        public RelayCommand CheckedFilterElementCommand
        {
            get
            {
                return _checkedFilterElementCommand ??
                  (_checkedFilterElementCommand = new RelayCommand(param => OnCheckedFilterElement(param)));
            }
        }
        public RelayCommand DoubleLeftClickCommand
        {
            get
            {
                return _doubleLeftClickCommand ??
                  (_doubleLeftClickCommand = new RelayCommand(param => OnDoubleLeftClick(param)));
            }
        }
        public bool EnableUpdateMenuItem
        {
            get { return _enableUpdateMenuItem; }
            set
            {
                _enableUpdateMenuItem = value;
                OnPropertyChanged();
            }
        }
        public bool EnableShowWorkersMenuItem
        {
            get { return _enableShowWorkersMenuItem; }
            set
            {
                _enableShowWorkersMenuItem = value;
                OnPropertyChanged();
            }
        }
        public bool CheckRadioButtonDay
        {
            get { return _checkRadioButtonDay; }
            set
            {
                _checkRadioButtonDay = value;
                OnPropertyChanged();
            }
        }
        public bool CheckRadioButtonEvening
        {
            get { return _checkRadioButtonEvening; }
            set
            {
                _checkRadioButtonEvening = value;
                OnPropertyChanged();
            }
        }
        public string StatusOfExecution
        {
            get { return _statusOfExecution; }
            set
            {
                _statusOfExecution = value;
                OnPropertyChanged();
            }
        }
        public string LastUpdateForAgTeam29FileName
        {
            get { return _lastUpdateForAgTeam29FileName; }
            set
            {
                _lastUpdateForAgTeam29FileName = value;
                OnPropertyChanged();
            }
        }
        public string LastUpdateForAgentSkillFileName
        {
            get { return _lastUpdateForAgentSkillFileName; }
            set
            {
                _lastUpdateForAgentSkillFileName = value;
                OnPropertyChanged();
            }
        }
        public SettingsViewModel SettingsAppView
        {
            get { return _settingsAppView; }
            set
            {
                _settingsAppView = value;
                OnPropertyChanged();
            }
        }
        public string TodayShortDate
        {
            get { return DateTime.Now.ToShortDateString(); }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public MainViewModel(CollectionViewSource viewSource, Workers workers)
        {
            SettingsAppView = FileOperation.LoadingSetFile();
            stackFilter = new Stack<int>();
            createListOfWorkers = new CreateListOfWorkers();
            createListOfWorkers.ImportDataError += OnImportDataError;
            createListOfWorkers.ImportDataComplete += OnImportDataComplete;
            _workers = workers;
            _workers.CollectionChanged += (sender, e) =>
            {
                IndexToSkip = -1;
                EnableUpdateMenuItem = true;
                stackFilter.Clear();
                Worker.RefillingContentForFilterComplete(-1);
            };
            cvsWrk = viewSource;
            cvsWrk.Filter += OnViewSourceFilter;
            CheckRadioButtonDay = true;
            CheckRadioButtonEvening = false;

            DispatcherTimer dtimer = new DispatcherTimer();
            dtimer.Tick += new EventHandler(OnDispatcherTimer);
            dtimer.Interval = new TimeSpan(0, 0, 10);
            dtimer.Start();
        }

        private void ApplyNewFilter()
        {
            cvsWrk.View.Refresh();
            Worker.RefillingContentForFilterComplete(IndexToSkip);
        }

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            if (propertyName == "CheckRadioButtonEvening")
            {
                if (CheckRadioButtonEvening) CheckRadioButtonDay = false;
            }
            else if (propertyName == "CheckRadioButtonDay")
                if (CheckRadioButtonDay) CheckRadioButtonEvening = false;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void OnDispatcherTimer(object sender, EventArgs e)
        {
            LastUpdateForAgTeam29FileName = FileOperation.GetLastUpdateFileInMinutes(SettingsAppView.AgTeam29FileName);
            LastUpdateForAgentSkillFileName = FileOperation.GetLastUpdateFileInMinutes(SettingsAppView.AgentSkillFileName);
        }

        private void OnViewSourceFilter(object sender, FilterEventArgs e)
        {
            Worker _wkr = (Worker)e.Item;
            int count = -1;
            HashSet<int> filterSet = new HashSet<int>(stackFilter);
            foreach (int i in filterSet)
            {
                if (count == 0) break;
                Filters filter = (Filters)i;
                switch (filter)
                {
                    case Filters.ckOnline:
                        count = Worker.OriginalInputFilter[i].Where(w => w.IsSelected).Count(w => w.Text == (_wkr.IsOnline == true ? "Online" : "Offline"));
                        break;
                    case Filters.ckCentr009:
                        count = Worker.OriginalInputFilter[i].Where(w => w.IsSelected).Count(w => w.Text == _wkr.Directions[DirectionsEnum.Centr009]);
                        break;
                    case Filters.ckCentr09:
                        count = Worker.OriginalInputFilter[i].Where(w => w.IsSelected).Count(w => w.Text == _wkr.Directions[DirectionsEnum.Centr09]);
                        break;
                    case Filters.ckSZ009:
                        count = Worker.OriginalInputFilter[i].Where(w => w.IsSelected).Count(w => w.Text == _wkr.Directions[DirectionsEnum.SZ009]);
                        break;
                    case Filters.ckSZ09:
                        count = Worker.OriginalInputFilter[i].Where(w => w.IsSelected).Count(w => w.Text == _wkr.Directions[DirectionsEnum.SZ09]);
                        break;
                    case Filters.ckSiberia009:
                        count = Worker.OriginalInputFilter[i].Where(w => w.IsSelected).Count(w => w.Text == _wkr.Directions[DirectionsEnum.Siberia009]);
                        break;
                    case Filters.ckSiberia09:
                        count = Worker.OriginalInputFilter[i].Where(w => w.IsSelected).Count(w => w.Text == _wkr.Directions[DirectionsEnum.Siberia09]);
                        break;
                    case Filters.ckUral009:
                        count = Worker.OriginalInputFilter[i].Where(w => w.IsSelected).Count(w => w.Text == _wkr.Directions[DirectionsEnum.Ural009]);
                        break;
                    case Filters.ckUral09:
                        count = Worker.OriginalInputFilter[i].Where(w => w.IsSelected).Count(w => w.Text == _wkr.Directions[DirectionsEnum.Ural09]);
                        break;
                    case Filters.ckVolga009:
                        count = Worker.OriginalInputFilter[i].Where(w => w.IsSelected).Count(w => w.Text == _wkr.Directions[DirectionsEnum.Volga009]);
                        break;
                    case Filters.ckVolga09:
                        count = Worker.OriginalInputFilter[i].Where(w => w.IsSelected).Count(w => w.Text == _wkr.Directions[DirectionsEnum.Volga09]);
                        break;
                    case Filters.ckSouth009:
                        count = Worker.OriginalInputFilter[i].Where(w => w.IsSelected).Count(w => w.Text == _wkr.Directions[DirectionsEnum.South009]);
                        break;
                    case Filters.ckSouth09:
                        count = Worker.OriginalInputFilter[i].Where(w => w.IsSelected).Count(w => w.Text == _wkr.Directions[DirectionsEnum.South09]);
                        break;
                    case Filters.ckDV009:
                        count = Worker.OriginalInputFilter[i].Where(w => w.IsSelected).Count(w => w.Text == _wkr.Directions[DirectionsEnum.DV009]);
                        break;
                    case Filters.ckDV09:
                        count = Worker.OriginalInputFilter[i].Where(w => w.IsSelected).Count(w => w.Text == _wkr.Directions[DirectionsEnum.DV09]);
                        break;
                    case Filters.ckTopaz:
                        count = Worker.OriginalInputFilter[i].Where(w => w.IsSelected).Count(w => w.Text == _wkr.Directions[DirectionsEnum.Topaz]);
                        break;
                    case Filters.ckAll09:
                        count = Worker.OriginalInputFilter[i].Where(w => w.IsSelected).Count(w => w.Text == _wkr.CountAllDirections[1].ToString());
                        break;
                    case Filters.ckAll009:
                        count = Worker.OriginalInputFilter[i].Where(w => w.IsSelected).Count(w => w.Text == _wkr.CountAllDirections[0].ToString());
                        break;
                    case Filters.ckStartSchedule:
                        count = Worker.OriginalInputFilter[i].Where(w => w.IsSelected).Count(w => w.Text == _wkr.StartSchedule);
                        break;
                    case Filters.ckEndSchedule:
                        count = Worker.OriginalInputFilter[i].Where(w => w.IsSelected).Count(w => w.Text == _wkr.EndSchedule);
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

        private void OnCheckedFilterElement(object item)
        {
            if (item is CheckBox cb)
            {
                IndexToSkip = (int)Enum.Parse(typeof(Filters), cb.Name);
                if (cb.IsChecked == false)
                {
                    stackFilter.Push(IndexToSkip);
                    ContentOfFilter contentOfFilter = new ContentOfFilter { Text = cb.Content.ToString() };
                    int idx = Worker.OriginalInputFilter[IndexToSkip].IndexOf(contentOfFilter);
                    if (idx != -1) Worker.OriginalInputFilter[IndexToSkip][idx].IsSelected = false;
                }
                else
                {
                    stackFilter.Pop();
                    ContentOfFilter contentOfFilter = new ContentOfFilter { Text = cb.Content.ToString(), IsSelected = false };
                    int idx = Worker.OriginalInputFilter[IndexToSkip].IndexOf(contentOfFilter);
                    if (idx != -1) Worker.OriginalInputFilter[IndexToSkip][idx].IsSelected = true;
                }
            }
            ApplyNewFilter();
        }

        private void OnDoubleLeftClick(object item)
        {
            if (item is DataGrid dataGrid)
            {
                if (dataGrid.SelectedItem == null) return;
                int index;
                try
                {
                    index = dataGrid.CurrentCell.Column.DisplayIndex;
                }
                catch (NullReferenceException)
                {
                    return;
                }
                Worker SelectedWorker = (Worker)dataGrid.SelectedItem;
                if (SelectedWorker.AgentName != "NULL")
                {
                    Clipboard.SetText(SelectedWorker.AgentName);
                    StatusOfExecution = SelectedWorker.AgentName + " скопирован в буфер обмена.";
                }
                Filters filter = (Filters)index;
                switch (filter)
                {
                    case Filters.ckCentr009:
                        SelectedWorker.ChangeContentInDirections(DirectionsEnum.Centr009);
                        break;
                    case Filters.ckCentr09:
                        SelectedWorker.ChangeContentInDirections(DirectionsEnum.Centr09);
                        break;
                    case Filters.ckSZ009:
                        SelectedWorker.ChangeContentInDirections(DirectionsEnum.SZ009);
                        break;
                    case Filters.ckSZ09:
                        SelectedWorker.ChangeContentInDirections(DirectionsEnum.SZ09);
                        break;
                    case Filters.ckSiberia009:
                        SelectedWorker.ChangeContentInDirections(DirectionsEnum.Siberia009);
                        break;
                    case Filters.ckSiberia09:
                        SelectedWorker.ChangeContentInDirections(DirectionsEnum.Siberia09);
                        break;
                    case Filters.ckUral009:
                        SelectedWorker.ChangeContentInDirections(DirectionsEnum.Ural009);
                        break;
                    case Filters.ckUral09:
                        SelectedWorker.ChangeContentInDirections(DirectionsEnum.Ural09);
                        break;
                    case Filters.ckVolga009:
                        SelectedWorker.ChangeContentInDirections(DirectionsEnum.Volga009);
                        break;
                    case Filters.ckVolga09:
                        SelectedWorker.ChangeContentInDirections(DirectionsEnum.Volga09);
                        break;
                    case Filters.ckSouth009:
                        SelectedWorker.ChangeContentInDirections(DirectionsEnum.South009);
                        break;
                    case Filters.ckSouth09:
                        SelectedWorker.ChangeContentInDirections(DirectionsEnum.South09);
                        break;
                    case Filters.ckDV009:
                        SelectedWorker.ChangeContentInDirections(DirectionsEnum.DV009);
                        break;
                    case Filters.ckDV09:
                        SelectedWorker.ChangeContentInDirections(DirectionsEnum.DV09);
                        break;
                    case Filters.ckTopaz:
                        SelectedWorker.ChangeContentInDirections(DirectionsEnum.Topaz);
                        break;
                }
            }
        }

        private void OnSelectedMenuItem(object item)
        {
            if (item == null) return;
            string headerMenuItem = item.ToString();
            switch (headerMenuItem)
            {
                case "Настройки":
                    SettingsWindow settingsWindow = new SettingsWindow(SettingsAppView);
                    settingsWindow.ShowDialog();
                    if (settingsWindow.DialogResult == true)
                    {
                        SettingsAppView = (SettingsViewModel)settingsWindow.CachedSettings.Clone();
                        StatusOfExecution = FileOperation.SaveSetFile(SettingsAppView);
                    }
                    break;
                case "Извлечь данные":
                    createListOfWorkers.DataImport(SettingsAppView.ConvertSettingsToDictionary());
                    break;
                case "На сегодня":
                    SelectedDate = DateTime.Now.ToShortDateString();
                    _workers.AddNewRange(createListOfWorkers.WorkersWhoAreWorkingToday);
                    break;
                case "На завтра":
                    SelectedDate = DateTime.Now.AddDays(1).ToShortDateString();
                    _workers.AddNewRange(createListOfWorkers.WorkersWhoAreWorkingTomorrow);
                    break;
                case "Обновить данные":
                    createListOfWorkers.DataImport(SettingsAppView.ConvertSettingsToDictionary());
                    if (SelectedDate == DateTime.Now.ToShortDateString())
                        _workers.AddNewRange(createListOfWorkers.WorkersWhoAreWorkingToday);
                    else
                        _workers.AddNewRange(createListOfWorkers.WorkersWhoAreWorkingTomorrow);
                    break;
                case "Применить повторно":
                    ApplyNewFilter();
                    break;
                case "Сбросить":
                    stackFilter.Clear();
                    ApplyNewFilter();
                    break;
                case "Выход":
                    Application.Current.Shutdown();
                    break;
                case "О программе":
                    MessageBox.Show("Панель рескиллинга для 09/009.\nАвтор: Маторыкин С.А.", "О программе");
                    break;
            }
        }

        private void OnImportDataError(object sender, ImportDataEventArgs e)
        {
            StatusOfExecution = e.Message;
            EnableShowWorkersMenuItem = false;
        }

        private void OnImportDataComplete(object sender, ImportDataEventArgs e)
        {
            StatusOfExecution = e.Message;
            EnableShowWorkersMenuItem = true;
        }
    }
}
