using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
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
                NotifyPropertyChanged();
            }
        }
        private string _ScheduleNameContentList;
        public string ScheduleNameContentList
        {
            get { return _ScheduleNameContentList; }
            set
            {
                _ScheduleNameContentList = value;
                NotifyPropertyChanged();
            }
        }
        private string _StatisticaFileName;
        public string StatisticaFileName
        {
            get { return _StatisticaFileName; }
            set
            {
                _StatisticaFileName = value;
                NotifyPropertyChanged();
            }
        }
        private string _ST_NameContentList;
        public string ST_NameContentList
        {
            get { return _ST_NameContentList; }
            set
            {
                _ST_NameContentList = value;
                NotifyPropertyChanged();
            }
        }
        private string _ST_LeaningList;
        public string ST_LeaningList
        {
            get { return _ST_LeaningList; }
            set
            {
                _ST_LeaningList = value;
                NotifyPropertyChanged();
            }
        }
        private string _AgentSkillFileName;
        public string AgentSkillFileName
        {
            get { return _AgentSkillFileName; }
            set
            {
                _AgentSkillFileName = value;
                NotifyPropertyChanged();
            }
        }
        private string _AgTeam29FileName;
        public string AgTeam29FileName
        {
            get { return _AgTeam29FileName; }
            set
            {
                _AgTeam29FileName = value;
                NotifyPropertyChanged();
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
        protected virtual void NotifyPropertyChanged([CallerMemberName] string propertyName = "")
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
        private SettingsAppView _settingsAppView;
        private string _implementationStatus;
        private bool _enableShowWorkersMenuItem;
        private bool _enableUpdateMenuItem;

        public bool EnableUpdateMenuItem
        {
            get { return _enableUpdateMenuItem; }
            set
            {
                _enableUpdateMenuItem = value;
                NotifyPropertyChanged();
            }
        }
        public bool EnableShowWorkersMenuItem
        {
            get { return _enableShowWorkersMenuItem; }
            set
            {
                _enableShowWorkersMenuItem = value;
                NotifyPropertyChanged();
            }
        }
        public string ImplementationStatus
        {
            get { return _implementationStatus; }
            set
            {
                _implementationStatus = value;
                NotifyPropertyChanged();
            }
        }
        public SettingsAppView SettingsAppView
        {
            get { return _settingsAppView; }
            set
            {
                _settingsAppView = value;
                NotifyPropertyChanged();
            }
        }
        public string TodayShortDate
        {
            get { return DateTime.Now.ToShortDateString(); }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public MainViewModel()
        {
            SettingsAppView = FileOperation.LoadingSetFile();
        }

        protected virtual void NotifyPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public void OnImportDataError(object sender, ImportDataEventArgs e)
        {
            ImplementationStatus = e.Message;
            EnableShowWorkersMenuItem = false;
        }

        public void OnImportDataComplete(object sender, ImportDataEventArgs e)
        {
            ImplementationStatus = e.Message;
            EnableShowWorkersMenuItem = true;
        }
    }
}
