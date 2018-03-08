using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;

namespace Reskilling_Panel
{
    public class Workers : ObservableRangeCollection<Worker>
    {

    }

    public class Worker : INotifyPropertyChanged
    {
        private int CountDirectionByMRF = 15;
        private static bool F_Cleared_TMP = false;
        private string _Schedule;
        private string _StartSchedule;
        private string _EndSchedule;
        public ObservableRangeCollection<string> Directions { get; set; }
        public ObservableRangeCollection<int> CountAllDirections { get; set; }
        public ObservableCollection<string> Training { get; protected set; }
        private bool _IsOnline;
        public string FullName { get; set; }
        public string AgentName { get; set; }
        public string Schedule
        {
            get { return _Schedule; }
            set
            {
                _Schedule = value;
                OnPropertyChanged("Schedule");
            }
        }
        public string StartSchedule
        {
            get { return _StartSchedule; }
            set
            {
                _StartSchedule = value;
                OnPropertyChanged("StartSchedule");
            }
        }
        public string EndSchedule
        {
            get { return _EndSchedule; }
            set
            {
                _EndSchedule = value;
                OnPropertyChanged("EndSchedule");
            }
        }
        public bool IsOnline
        {
            get { return _IsOnline; }
            set
            {
                _IsOnline = value;
                OnPropertyChanged("isOnline");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public static Dictionary<int, List<ContentOfFilter>> OriginalInputFilter { get; protected set; } = new Dictionary<int, List<ContentOfFilter>>();
        private static HashSet<ContentOfFilter> tmpFilterMask_Online = new HashSet<ContentOfFilter>();
        public static ObservableRangeCollection<ContentOfFilter> FilterMask_Online { get; set; }

        private static HashSet<ContentOfFilter> tmpFilterMask_009_MRF_Siberia = new HashSet<ContentOfFilter>();
        public static ObservableRangeCollection<ContentOfFilter> FilterMask_009_MRF_Siberia { get; set; }
        private static HashSet<ContentOfFilter> tmpFilterMask_09_MRF_Siberia = new HashSet<ContentOfFilter>();
        public static ObservableRangeCollection<ContentOfFilter> FilterMask_09_MRF_Siberia { get; set; }

        private static HashSet<ContentOfFilter> tmpFilterMask_009_MRF_Ural = new HashSet<ContentOfFilter>();
        public static ObservableRangeCollection<ContentOfFilter> FilterMask_009_MRF_Ural { get; set; }
        private static HashSet<ContentOfFilter> tmpFilterMask_09_MRF_Ural = new HashSet<ContentOfFilter>();
        public static ObservableRangeCollection<ContentOfFilter> FilterMask_09_MRF_Ural { get; set; }

        private static HashSet<ContentOfFilter> tmpFilterMask_009_MRF_Volga = new HashSet<ContentOfFilter>();
        public static ObservableRangeCollection<ContentOfFilter> FilterMask_009_MRF_Volga { get; set; }
        private static HashSet<ContentOfFilter> tmpFilterMask_09_MRF_Volga = new HashSet<ContentOfFilter>();
        public static ObservableRangeCollection<ContentOfFilter> FilterMask_09_MRF_Volga { get; set; }

        private static HashSet<ContentOfFilter> tmpFilterMask_009_MRF_Centr = new HashSet<ContentOfFilter>();
        public static ObservableRangeCollection<ContentOfFilter> FilterMask_009_MRF_Centr { get; set; }
        private static HashSet<ContentOfFilter> tmpFilterMask_09_MRF_Centr = new HashSet<ContentOfFilter>();
        public static ObservableRangeCollection<ContentOfFilter> FilterMask_09_MRF_Centr { get; set; }

        private static HashSet<ContentOfFilter> tmpFilterMask_009_MRF_SZ = new HashSet<ContentOfFilter>();
        public static ObservableRangeCollection<ContentOfFilter> FilterMask_009_MRF_SZ { get; set; }
        private static HashSet<ContentOfFilter> tmpFilterMask_09_MRF_SZ = new HashSet<ContentOfFilter>();
        public static ObservableRangeCollection<ContentOfFilter> FilterMask_09_MRF_SZ { get; set; }

        private static HashSet<ContentOfFilter> tmpFilterMask_009_MRF_DV = new HashSet<ContentOfFilter>();
        public static ObservableRangeCollection<ContentOfFilter> FilterMask_009_MRF_DV { get; set; }
        private static HashSet<ContentOfFilter> tmpFilterMask_09_MRF_DV = new HashSet<ContentOfFilter>();
        public static ObservableRangeCollection<ContentOfFilter> FilterMask_09_MRF_DV { get; set; }

        private static HashSet<ContentOfFilter> tmpFilterMask_TOPAZ = new HashSet<ContentOfFilter>();
        public static ObservableRangeCollection<ContentOfFilter> FilterMask_TOPAZ { get; set; }

        private static HashSet<ContentOfFilter> tmpFilterMask_009_MRF_South = new HashSet<ContentOfFilter>();
        public static ObservableRangeCollection<ContentOfFilter> FilterMask_009_MRF_South { get; set; }
        private static HashSet<ContentOfFilter> tmpFilterMask_09_MRF_South = new HashSet<ContentOfFilter>();
        public static ObservableRangeCollection<ContentOfFilter> FilterMask_09_MRF_South { get; set; }

        private static HashSet<ContentOfFilter> tmpFilterMask_All009 = new HashSet<ContentOfFilter>();
        public static ObservableRangeCollection<ContentOfFilter> FilterMask_All009 { get; set; }
        private static HashSet<ContentOfFilter> tmpFilterMask_All09 = new HashSet<ContentOfFilter>();
        public static ObservableRangeCollection<ContentOfFilter> FilterMask_All09 { get; set; }

        private static HashSet<ContentOfFilter> tmpFilterMask_StartSchedule = new HashSet<ContentOfFilter>();
        public static ObservableRangeCollection<ContentOfFilter> FilterMask_StartSchedule { get; set; }
        private static HashSet<ContentOfFilter> tmpFilterMask_EndSchedule = new HashSet<ContentOfFilter>();
        public static ObservableRangeCollection<ContentOfFilter> FilterMask_EndSchedule { get; set; }

        public static ObservableCollection<int> NumberWorkerPerDirection { get; set; }

        public static bool _freezeNumberWorker;
        public static bool FreezeNumberWorker
        {
            get { return _freezeNumberWorker; }
            set
            {
                _freezeNumberWorker = value;
                RaiseStaticPropertyChanged("FreezeNumberWorker");
            }
        }

        public static event EventHandler<PropertyChangedEventArgs> StaticPropertyChanged;
        public static void RaiseStaticPropertyChanged(string propName)
        {
            EventHandler<PropertyChangedEventArgs> handler = StaticPropertyChanged;
            if (handler != null)
                handler(null, new PropertyChangedEventArgs(propName));

        }

        static Worker()
        {
            FreezeNumberWorker = true;
            FilterMask_Online = new ObservableRangeCollection<ContentOfFilter>();
            FilterMask_All009 = new ObservableRangeCollection<ContentOfFilter>();
            FilterMask_All09 = new ObservableRangeCollection<ContentOfFilter>();
            FilterMask_StartSchedule = new ObservableRangeCollection<ContentOfFilter>();
            FilterMask_EndSchedule = new ObservableRangeCollection<ContentOfFilter>();
            FilterMask_009_MRF_Siberia = new ObservableRangeCollection<ContentOfFilter>();
            FilterMask_09_MRF_Siberia = new ObservableRangeCollection<ContentOfFilter>();
            FilterMask_009_MRF_Ural = new ObservableRangeCollection<ContentOfFilter>();
            FilterMask_09_MRF_Ural = new ObservableRangeCollection<ContentOfFilter>();
            FilterMask_009_MRF_Volga = new ObservableRangeCollection<ContentOfFilter>();
            FilterMask_09_MRF_Volga = new ObservableRangeCollection<ContentOfFilter>();
            FilterMask_009_MRF_Centr = new ObservableRangeCollection<ContentOfFilter>();
            FilterMask_09_MRF_Centr = new ObservableRangeCollection<ContentOfFilter>();
            FilterMask_009_MRF_SZ = new ObservableRangeCollection<ContentOfFilter>();
            FilterMask_09_MRF_SZ = new ObservableRangeCollection<ContentOfFilter>();
            FilterMask_009_MRF_DV = new ObservableRangeCollection<ContentOfFilter>();
            FilterMask_09_MRF_DV = new ObservableRangeCollection<ContentOfFilter>();
            FilterMask_TOPAZ = new ObservableRangeCollection<ContentOfFilter>();
            FilterMask_009_MRF_South = new ObservableRangeCollection<ContentOfFilter>();
            FilterMask_09_MRF_South = new ObservableRangeCollection<ContentOfFilter>();
            NumberWorkerPerDirection = new ObservableCollection<int>();
            for (int i = 0; i < 15; i++)
                NumberWorkerPerDirection.Add(0);
        }

        public Worker(string AgentName, List<string> WorkerInfo = null, bool IsOn = false)
        {
            this.AgentName = AgentName;
            Schedule = StartSchedule = EndSchedule = "NULL";
            IsOnline = IsOn;
            Directions = new ObservableRangeCollection<string>();
            Training = new ObservableCollection<string>();
            for (int i = 0; i < CountDirectionByMRF; i++)
                Training.Add("не заполнено");
            if (WorkerInfo == null)
            {
                FullName = "NULL";
            }
            else
            {
                FullName = WorkerInfo[0].TrimEnd('.');
                int idxTraining = WorkerInfo.IndexOf("Training");
                if (idxTraining != -1)
                    for (int i = idxTraining + 1, k = 0; i <= (CountDirectionByMRF + idxTraining); i++, k++)
                        Training[k] = WorkerInfo[i];
            }
            Directions.AddRange(Training);
            CountAllDirections = new ObservableRangeCollection<int>
            {
                0, 0
            };
        }

        protected void OnPropertyChanged(string propertyName)
        {
            var propertyChanged = PropertyChanged;
            if (propertyChanged != null)
            {
                if (propertyName == "isOnline")
                {
                    propertyChanged(this, new PropertyChangedEventArgs(propertyName));
                }
                else if (propertyName == "Schedule")
                {
                    SetStartAndEndSchedule();
                    propertyChanged(this, new PropertyChangedEventArgs(propertyName));
                }
                else
                {
                    propertyChanged(this, new PropertyChangedEventArgs(propertyName));
                }
            }
        }

        private void SetStartAndEndSchedule()
        {
            if (Schedule == "NULL")
            {
                StartSchedule = EndSchedule = "NULL";
            }
            else
            {
                int offset = Schedule.IndexOf('-');
                StartSchedule = Schedule.Substring(0, offset);
                EndSchedule = Schedule.Substring(offset + 1);
            }
        }

        public void ToInDirections(string directname)
        {
            List<string> direct = new List<string>
            {
                "CCM.009_MRF_Siberia", "CCM.09_MRF_Siberia", "CCM.009_MRF_Ural", "CCM.09_MRF_Ural",
                "CCM.009_MRF_Volga", "CCM.09_MRF_Volga", "CCM.009_MRF_Centr", "CCM.09_MRF_Centr",
                "CCM.009_MRF_SZ", "CCM.09_MRF_SZ", "CCM.009_MRF_DV", "CCM.09_MRF_DV",
                "CCM.TOPAZ", "CCM.009_MRF_South", "CCM.09_MRF_South"
            };
            int i = direct.IndexOf(directname);
            if (i != -1) Directions[i] = "1";
            if (i == DirectionsEnum.Siberia009 || i == DirectionsEnum.Ural009 || 
                i == DirectionsEnum.Volga009 || i == DirectionsEnum.Centr009 || 
                i == DirectionsEnum.SZ009 || i == DirectionsEnum.DV009 || 
                i == DirectionsEnum.South009) CountAllDirections[0]++;
            if (i == DirectionsEnum.Siberia09 || i == DirectionsEnum.Ural09 || 
                i == DirectionsEnum.Volga09 || i == DirectionsEnum.Centr09 || 
                i == DirectionsEnum.SZ09 || i == DirectionsEnum.DV09 || 
                i == DirectionsEnum.South09) CountAllDirections[1]++;
        }

        public void RefillingContentForFilter(int indexToSkip)
        {
            if (!F_Cleared_TMP) ClearTempProperties();
            for(int k = 0; k < 20; k++)
            {
                if (k < 15)
                    if (Directions[k] == "1" && !FreezeNumberWorker) NumberWorkerPerDirection[k]++;
                if (k == indexToSkip) continue;
                ContentOfFilter ForFilter;
                Filters filter = (Filters)k;
                switch (filter)
                {
                    case Filters.ckOnline:
                        string Status = IsOnline == true ? "Online" : "Offline";
                        tmpFilterMask_Online.Add(new ContentOfFilter() { Text = Status });
                        break;
                    case Filters.ckSiberia009:
                        ForFilter = new ContentOfFilter() { Text = Directions[DirectionsEnum.Siberia009] };
                        tmpFilterMask_009_MRF_Siberia.Add(ForFilter);
                        break;
                    case Filters.ckSiberia09:
                        ForFilter = new ContentOfFilter() { Text = Directions[DirectionsEnum.Siberia09] };
                        tmpFilterMask_09_MRF_Siberia.Add(ForFilter);
                        break;
                    case Filters.ckUral009:
                        ForFilter = new ContentOfFilter() { Text = Directions[DirectionsEnum.Ural009] };
                        tmpFilterMask_009_MRF_Ural.Add(ForFilter);
                        break;
                    case Filters.ckUral09:
                        ForFilter = new ContentOfFilter() { Text = Directions[DirectionsEnum.Ural09] };
                        tmpFilterMask_09_MRF_Ural.Add(ForFilter);
                        break;
                    case Filters.ckVolga009:
                        ForFilter = new ContentOfFilter() { Text = Directions[DirectionsEnum.Volga009] };
                        tmpFilterMask_009_MRF_Volga.Add(ForFilter);
                        break;
                    case Filters.ckVolga09:
                        ForFilter = new ContentOfFilter() { Text = Directions[DirectionsEnum.Volga09] };
                        tmpFilterMask_09_MRF_Volga.Add(ForFilter);
                        break;
                    case Filters.ckCentr009:
                        ForFilter = new ContentOfFilter() { Text = Directions[DirectionsEnum.Centr009] };
                        tmpFilterMask_009_MRF_Centr.Add(ForFilter);
                        break;
                    case Filters.ckCentr09:
                        ForFilter = new ContentOfFilter() { Text = Directions[DirectionsEnum.Centr09] };
                        tmpFilterMask_09_MRF_Centr.Add(ForFilter);
                        break;
                    case Filters.ckSZ009:
                        ForFilter = new ContentOfFilter() { Text = Directions[DirectionsEnum.SZ009] };
                        tmpFilterMask_009_MRF_SZ.Add(ForFilter);
                        break;
                    case Filters.ckSZ09:
                        ForFilter = new ContentOfFilter() { Text = Directions[DirectionsEnum.SZ09] };
                        tmpFilterMask_09_MRF_SZ.Add(ForFilter);
                        break;
                    case Filters.ckDV009:
                        ForFilter = new ContentOfFilter() { Text = Directions[DirectionsEnum.DV009] };
                        tmpFilterMask_009_MRF_DV.Add(ForFilter);
                        break;
                    case Filters.ckDV09:
                        ForFilter = new ContentOfFilter() { Text = Directions[DirectionsEnum.DV09] };
                        tmpFilterMask_09_MRF_DV.Add(ForFilter);
                        break;
                    case Filters.ckTopaz:
                        ForFilter = new ContentOfFilter() { Text = Directions[DirectionsEnum.Topaz] };
                        tmpFilterMask_TOPAZ.Add(ForFilter);
                        break;
                    case Filters.ckSouth009:
                        ForFilter = new ContentOfFilter() { Text = Directions[DirectionsEnum.South009] };
                        tmpFilterMask_009_MRF_South.Add(ForFilter);
                        break;
                    case Filters.ckSouth09:
                        ForFilter = new ContentOfFilter() { Text = Directions[DirectionsEnum.South09] };
                        tmpFilterMask_09_MRF_South.Add(ForFilter);
                        break;
                    case Filters.ckAll09:
                        ForFilter = new ContentOfFilter() { Text = CountAllDirections[1].ToString() };
                        tmpFilterMask_All09.Add(ForFilter);
                        break;
                    case Filters.ckAll009:
                        ForFilter = new ContentOfFilter() { Text = CountAllDirections[0].ToString() };
                        tmpFilterMask_All009.Add(ForFilter);
                        break;
                    case Filters.ckStartSchedule:
                        ForFilter = new ContentOfFilter() { Text = StartSchedule };
                        tmpFilterMask_StartSchedule.Add(ForFilter);
                        break;
                    case Filters.ckEndSchedule:
                        ForFilter = new ContentOfFilter() { Text = EndSchedule };
                        tmpFilterMask_EndSchedule.Add(ForFilter);
                        break;
                }
            }
        }

        public static void RefillingContentForFilterComplete(int indexToSkip)
        {
            for (int k = 0; k < 20; k++)
            {
                if (k == indexToSkip) continue;
                Filters filter = (Filters)k;
                switch (filter)
                {
                    case Filters.ckOnline:
                        FilterMask_Online.AddNewRange(tmpFilterMask_Online);
                        break;
                    case Filters.ckSiberia009:
                        FilterMask_009_MRF_Siberia.AddNewRange(tmpFilterMask_009_MRF_Siberia);
                        break;
                    case Filters.ckSiberia09:
                        FilterMask_09_MRF_Siberia.AddNewRange(tmpFilterMask_09_MRF_Siberia);
                        break;
                    case Filters.ckUral009:
                        FilterMask_009_MRF_Ural.AddNewRange(tmpFilterMask_009_MRF_Ural);
                        break;
                    case Filters.ckUral09:
                        FilterMask_09_MRF_Ural.AddNewRange(tmpFilterMask_09_MRF_Ural);
                        break;
                    case Filters.ckVolga009:
                        FilterMask_009_MRF_Volga.AddNewRange(tmpFilterMask_009_MRF_Volga);
                        break;
                    case Filters.ckVolga09:
                        FilterMask_09_MRF_Volga.AddNewRange(tmpFilterMask_09_MRF_Volga);
                        break;
                    case Filters.ckCentr009:
                        FilterMask_009_MRF_Centr.AddNewRange(tmpFilterMask_009_MRF_Centr);
                        break;
                    case Filters.ckCentr09:
                        FilterMask_09_MRF_Centr.AddNewRange(tmpFilterMask_09_MRF_Centr);
                        break;
                    case Filters.ckSZ009:
                        FilterMask_009_MRF_SZ.AddNewRange(tmpFilterMask_009_MRF_SZ);
                        break;
                    case Filters.ckSZ09:
                        FilterMask_09_MRF_SZ.AddNewRange(tmpFilterMask_09_MRF_SZ);
                        break;
                    case Filters.ckDV009:
                        FilterMask_009_MRF_DV.AddNewRange(tmpFilterMask_009_MRF_DV);
                        break;
                    case Filters.ckDV09:
                        FilterMask_09_MRF_DV.AddNewRange(tmpFilterMask_09_MRF_DV);
                        break;
                    case Filters.ckTopaz:
                        FilterMask_TOPAZ.AddNewRange(tmpFilterMask_TOPAZ);
                        break;
                    case Filters.ckSouth009:
                        FilterMask_009_MRF_South.AddNewRange(tmpFilterMask_009_MRF_South);
                        break;
                    case Filters.ckSouth09:
                        FilterMask_09_MRF_South.AddNewRange(tmpFilterMask_09_MRF_South);
                        break;
                    case Filters.ckAll09:
                        FilterMask_All09.AddNewRange(tmpFilterMask_All09);
                        break;
                    case Filters.ckAll009:
                        FilterMask_All009.AddNewRange(tmpFilterMask_All009);
                        break;
                    case Filters.ckStartSchedule:
                        FilterMask_StartSchedule.AddNewRange(tmpFilterMask_StartSchedule);
                        break;
                    case Filters.ckEndSchedule:
                        FilterMask_EndSchedule.AddNewRange(tmpFilterMask_EndSchedule);
                        break;
                }
            }
            if(indexToSkip == -1)
            {
                OriginalInputFilter.Clear();
                int idx = 0;
                OriginalInputFilter[idx++] = new List<ContentOfFilter>(FilterMask_Online);
                OriginalInputFilter[idx++] = new List<ContentOfFilter>(FilterMask_009_MRF_Centr);
                OriginalInputFilter[idx++] = new List<ContentOfFilter>(FilterMask_09_MRF_Centr);
                OriginalInputFilter[idx++] = new List<ContentOfFilter>(FilterMask_009_MRF_SZ);
                OriginalInputFilter[idx++] = new List<ContentOfFilter>(FilterMask_09_MRF_SZ);
                OriginalInputFilter[idx++] = new List<ContentOfFilter>(FilterMask_009_MRF_Siberia);
                OriginalInputFilter[idx++] = new List<ContentOfFilter>(FilterMask_09_MRF_Siberia);
                OriginalInputFilter[idx++] = new List<ContentOfFilter>(FilterMask_009_MRF_Ural);
                OriginalInputFilter[idx++] = new List<ContentOfFilter>(FilterMask_09_MRF_Ural);
                OriginalInputFilter[idx++] = new List<ContentOfFilter>(FilterMask_009_MRF_Volga);
                OriginalInputFilter[idx++] = new List<ContentOfFilter>(FilterMask_09_MRF_Volga);
                OriginalInputFilter[idx++] = new List<ContentOfFilter>(FilterMask_009_MRF_South);
                OriginalInputFilter[idx++] = new List<ContentOfFilter>(FilterMask_09_MRF_South);
                OriginalInputFilter[idx++] = new List<ContentOfFilter>(FilterMask_009_MRF_DV);
                OriginalInputFilter[idx++] = new List<ContentOfFilter>(FilterMask_09_MRF_DV);
                OriginalInputFilter[idx++] = new List<ContentOfFilter>(FilterMask_TOPAZ);
                OriginalInputFilter[idx++] = new List<ContentOfFilter>(FilterMask_All09);
                OriginalInputFilter[idx++] = new List<ContentOfFilter>(FilterMask_All009);
                OriginalInputFilter[idx++] = new List<ContentOfFilter>(FilterMask_StartSchedule);
                OriginalInputFilter[idx++] = new List<ContentOfFilter>(FilterMask_EndSchedule);
            }
            F_Cleared_TMP = false;
        }

        private static void ClearTempProperties()
        {
            tmpFilterMask_Online.Clear();
            tmpFilterMask_009_MRF_Centr.Clear();
            tmpFilterMask_009_MRF_DV.Clear();
            tmpFilterMask_009_MRF_Siberia.Clear();
            tmpFilterMask_009_MRF_South.Clear();
            tmpFilterMask_009_MRF_SZ.Clear();
            tmpFilterMask_009_MRF_Ural.Clear();
            tmpFilterMask_009_MRF_Volga.Clear();
            tmpFilterMask_09_MRF_Centr.Clear();
            tmpFilterMask_09_MRF_DV.Clear();
            tmpFilterMask_09_MRF_Siberia.Clear();
            tmpFilterMask_09_MRF_South.Clear();
            tmpFilterMask_09_MRF_SZ.Clear();
            tmpFilterMask_09_MRF_Ural.Clear();
            tmpFilterMask_09_MRF_Volga.Clear();
            tmpFilterMask_All009.Clear();
            tmpFilterMask_All09.Clear();
            tmpFilterMask_EndSchedule.Clear();
            tmpFilterMask_StartSchedule.Clear();
            tmpFilterMask_TOPAZ.Clear();
            if(!FreezeNumberWorker)
                for (int i = 0; i < 15; i++)
                    NumberWorkerPerDirection[i] = 0;
            F_Cleared_TMP = true;
        }

        public void ChangeContentInDirections(int i)
        {
            if (Directions[i] == "1")
            {
                Directions[i] = Training[i];
                NumberWorkerPerDirection[i]--;
                if (i == 0 || i == 2 || i == 4 || i == 6 || i == 8 || i == 10 || i == 13) CountAllDirections[0]--;
                if (i == 1 || i == 3 || i == 5 || i == 7 || i == 9 || i == 11 || i == 14) CountAllDirections[1]--;
            }
            else
            {
                if (i == 0 || i == 2 || i == 4 || i == 6 || i == 8 || i == 10 || i == 13) CountAllDirections[0]++;
                if (i == 1 || i == 3 || i == 5 || i == 7 || i == 9 || i == 11 || i == 14) CountAllDirections[1]++;
                Directions[i] = "1";
                NumberWorkerPerDirection[i]++;
            }
        }
    }
}
