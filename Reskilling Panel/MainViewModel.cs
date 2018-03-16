using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Xml.Serialization;

namespace Reskilling_Panel
{
    [Serializable]
    public class SettingsAppView : INotifyPropertyChanged, ICloneable
    {
        private string _ScheduleFileName;
        public string ScheduleFileName
        {
            get { return _ScheduleFileName; }
            set
            {
                _ScheduleFileName = value;
                OnPropertyChanged();
            }
        }
        private string _ScheduleNameContentList;
        public string ScheduleNameContentList
        {
            get { return _ScheduleNameContentList; }
            set
            {
                _ScheduleNameContentList = value;
                OnPropertyChanged();
            }
        }
        private string _StatisticaFileName;
        public string StatisticaFileName
        {
            get { return _StatisticaFileName; }
            set
            {
                _StatisticaFileName = value;
                OnPropertyChanged();
            }
        }
        private string _ST_NameContentList;
        public string ST_NameContentList
        {
            get { return _ST_NameContentList; }
            set
            {
                _ST_NameContentList = value;
                OnPropertyChanged();
            }
        }
        private string _ST_LeaningList;
        public string ST_LeaningList
        {
            get { return _ST_LeaningList; }
            set
            {
                _ST_LeaningList = value;
                OnPropertyChanged();
            }
        }
        private string _AgentSkillFileName;
        public string AgentSkillFileName
        {
            get { return _AgentSkillFileName; }
            set
            {
                _AgentSkillFileName = value;
                OnPropertyChanged();
            }
        }
        private string _AgTeam29FileName;
        public string AgTeam29FileName
        {
            get { return _AgTeam29FileName; }
            set
            {
                _AgTeam29FileName = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<string> RecommendedNumberOfWorkerDay { get; set; }
        public ObservableCollection<string> RecommendedNumberOfWorkerEvening { get; set; }

        public SettingsAppView()
        {
            ScheduleFileName = "График 09.xlsx";
            ScheduleNameContentList = "График$";
            StatisticaFileName = "Статистика дня_.xlsx";
            ST_NameContentList = "Списки$";
            ST_LeaningList = "Обучение$";
            AgentSkillFileName = "AGentSkillRT.xlsx";
            AgTeam29FileName = "agTeam29.xlsx";

            RecommendedNumberOfWorkerDay = new ObservableCollection<string>();
            RecommendedNumberOfWorkerEvening = new ObservableCollection<string>();
        }

        public SettingsAppView(bool firstrun = false)
        {
            ScheduleFileName = "График 09.xlsx";
            ScheduleNameContentList = "График$";
            StatisticaFileName = "Статистика дня_.xlsx";
            ST_NameContentList = "Списки$";
            ST_LeaningList = "Обучение$";
            AgentSkillFileName = "AGentSkillRT.xlsx";
            AgTeam29FileName = "agTeam29.xlsx";

            RecommendedNumberOfWorkerDay = new ObservableCollection<string>
            {
                "10", "-1", "10", "15", "10", "-1", "10", "-1", "10", "-1", "15", "-1", "14", "15"
            };
            RecommendedNumberOfWorkerEvening = new ObservableCollection<string>
            {
                "9", "20", "9", "15", "9", "15", "9", "16", "9", "18", "12", "25", "6", "8"
            };
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public object Clone()
        {
            return this.MemberwiseClone();
        }

        public Dictionary<string, List<string>> ConvertSettingsToDictionary()
        {
            Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>
            {
                [ScheduleFileName] = new List<string>
                {
                    ScheduleNameContentList
                },
                [StatisticaFileName] = new List<string>
                {
                    ST_NameContentList,
                    ST_LeaningList
                },
                [AgentSkillFileName] = new List<string>
                {
                    ""
                },
                [AgTeam29FileName] = new List<string>
                {
                    ""
                }
            };
            return dictionary;
        }
    }

    public class MainViewModel : INotifyPropertyChanged
    {
        private Workers _workers;
        private CollectionViewSource cvsWrk;
        private Stack<int> stackFilter;
        private int IndexToSkip = -1;

        private SettingsAppView _settingsAppView;
        private string _statusOfExecution;
        private string _selectedDate;
        private bool _enableShowWorkersMenuItem;
        private bool _enableUpdateMenuItem;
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
        public string StatusOfExecution
        {
            get { return _statusOfExecution; }
            set
            {
                _statusOfExecution = value;
                OnPropertyChanged();
            }
        }
        public SettingsAppView SettingsAppView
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
        }

        private void ApplyNewFilter()
        {
            cvsWrk.View.Refresh();
            Worker.RefillingContentForFilterComplete(IndexToSkip);
        }

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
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
                        SettingsAppView = (SettingsAppView)settingsWindow.CachedSettings.Clone();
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
