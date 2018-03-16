using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Reskilling_Panel
{
    [Serializable]
    public class SettingsViewModel : INotifyPropertyChanged, ICloneable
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

        public SettingsViewModel()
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

        public SettingsViewModel(bool firstrun = false)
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
}
