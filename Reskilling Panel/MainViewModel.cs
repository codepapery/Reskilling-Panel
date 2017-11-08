using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace Reskilling_Panel
{
    [Serializable]
    public class MainViewModel : INotifyPropertyChanged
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
        private int _ColorOfHour;
        public int ColorOfHour
        {
            get { return _ColorOfHour; }
            set
            {
                _ColorOfHour = value;
                NotifyPropertyChanged();
            }
        }

        [XmlIgnore]
        public bool PrevVersionSetFile = false;
        [XmlIgnore]
        public ObservableCollection<string> RecommendedNumberOfWorkerDay { get; set; }
        [XmlIgnore]
        public ObservableCollection<string> RecommendedNumberOfWorkerEvening { get; set; }
        [XmlIgnore]
        public ObservableCollection<string> CurrentNumberOfWorker { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;

        public MainViewModel()
        {
            List<string> ParametrList = new List<string>();
            try
            {
                StreamReader rdSettings = new StreamReader(@"Reskilling.INI", System.Text.Encoding.Default);
                while (!rdSettings.EndOfStream)
                {
                    ParametrList.Add(rdSettings.ReadLine());
                }
                rdSettings.Close();
                ScheduleFileName = ParametrList[0];
                ScheduleNameContentList = ParametrList[1];
                StatisticaFileName = ParametrList[2];
                ST_NameContentList = ParametrList[3];
                ST_LeaningList = ParametrList[4];
                AgentSkillFileName = ParametrList[5];
                AgTeam29FileName = ParametrList[6];
                File.Delete("Reskilling.INI");
                ParametrList = null;
                PrevVersionSetFile = true;
            }
            catch (FileNotFoundException)
            {
                ScheduleFileName = "График 09 Август Рабочий.xlsx";
                ScheduleNameContentList = "График$";
                StatisticaFileName = "Статистика дня_Август.xlsx";
                ST_NameContentList = "Списки$";
                ST_LeaningList = "Обучение$";
                AgentSkillFileName = "agentskill.xlsx";
                AgTeam29FileName = "agteam29.xlsx";
                PrevVersionSetFile = false;
            }
            ColorOfHour = DateTime.Now.Hour;
            RecommendedNumberOfWorkerDay = new ObservableCollection<string>
            {
                "15", "25", "10", "15", "10", "-1", "10", "-1", "10", "-1", "15", "-1", "14", "15"
            };
            RecommendedNumberOfWorkerEvening = new ObservableCollection<string>
            {
                "12", "20", "9", "15", "9", "15", "9", "16", "9", "18", "12", "25", "6", "8"
            };
            CurrentNumberOfWorker = new ObservableCollection<string>
            {
                "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0", "0"
            };
        }

        protected virtual void NotifyPropertyChanged([CallerMemberName] string propertyName = "")
        {
            var handler = PropertyChanged;
            if (handler != null)
                handler(this, new PropertyChangedEventArgs(propertyName));
        }

        public Dictionary<string, List<string>> ConvertStringToDic()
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
