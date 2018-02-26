using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Windows.Data;

namespace Reskilling_Panel
{
    public class ObservableRangeCollection<T> : ObservableCollection<T>
    {
        /// <summary> 
        /// Adds the elements of the specified collection to the end of the ObservableCollection(Of T). 
        /// </summary> 
        public void AddRange(IEnumerable<T> collection)
        {
            if (collection == null) throw new ArgumentNullException("collection");

            foreach (var i in collection) Items.Add(i);
            OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
        }

        public void AddNewRange(IEnumerable<T> collection)
        {
            if (collection == null) throw new ArgumentNullException("collection");
            Items.Clear();
            foreach (var i in collection) Items.Add(i);
            OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
        }

        /// <summary> 
        /// Removes the first occurence of each item in the specified collection from ObservableCollection(Of T). 
        /// </summary> 
        public void RemoveRange(IEnumerable<T> collection)
        {
            if (collection == null) throw new ArgumentNullException("collection");

            foreach (var i in collection) Items.Remove(i);
            OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
        }

        /// <summary> 
        /// Clears the current collection and replaces it with the specified item. 
        /// </summary> 
        public void Replace(T item)
        {
            ReplaceRange(new T[] { item });
        }

        /// <summary> 
        /// Clears the current collection and replaces it with the specified collection. 
        /// </summary> 
        public void ReplaceRange(IEnumerable<T> collection)
        {
            if (collection == null) throw new ArgumentNullException("collection");

            Items.Clear();
            foreach (var i in collection) Items.Add(i);
            OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
        }

        /// <summary> 
        /// Initializes a new instance of the System.Collections.ObjectModel.ObservableCollection(Of T) class. 
        /// </summary> 
        public ObservableRangeCollection()
            : base() { }

        /// <summary> 
        /// Initializes a new instance of the System.Collections.ObjectModel.ObservableCollection(Of T) class that contains elements copied from the specified collection. 
        /// </summary> 
        /// <param name="collection">collection: The collection from which the elements are copied.</param> 
        /// <exception cref="System.ArgumentNullException">The collection parameter cannot be null.</exception> 
        public ObservableRangeCollection(IEnumerable<T> collection)
            : base(collection) { }
    }

    public class Workers : ObservableRangeCollection<Worker>
    {

    }

    public class Worker : INotifyPropertyChanged
    {
        private int CountDirectionByMRF = 15;
        private static bool F_Cleared_TMP = true;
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
                ContentOfFilter ForFilter = new ContentOfFilter() { Text = value, IsSelected = true };
                if (FilterMask_StartSchedule.IndexOf(ForFilter) == -1)
                    FilterMask_StartSchedule.Add(ForFilter);
                OnPropertyChanged("StartSchedule");
            }
        }
        public string EndSchedule
        {
            get { return _EndSchedule; }
            set
            {
                _EndSchedule = value;
                ContentOfFilter ForFilter = new ContentOfFilter() { Text = value };
                if (FilterMask_EndSchedule.IndexOf(ForFilter) == -1)
                    FilterMask_EndSchedule.Add(ForFilter);
                OnPropertyChanged("EndSchedule");
            }
        }
        public bool IsOnline
        {
            get { return _IsOnline; }
            set
            {
                _IsOnline = value;
                string Status = value == true ? "Online" : "Offline";
                if (FilterMask_Online.IndexOf(new ContentOfFilter() { Text = Status }) == -1)
                    FilterMask_Online.Add(new ContentOfFilter() { Text = Status });
                OnPropertyChanged("isOnline");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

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

        static Worker()
        {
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
                FullName = WorkerInfo[0];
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
            if (directname == "CCM.FL_SUP_TOP8_MCNTT" || directname == string.Empty || i == -1 || directname == "CCM.TOPAZ")
            {
                ContentOfFilter ForFilter;
                for(int k = 0; k < CountDirectionByMRF; k++)
                {
                    if(Directions[k] == "1") NumberWorkerPerDirection[k]++;
                    switch (k)
                    {
                        case 0:
                            ForFilter = new ContentOfFilter() { Text = Directions[k]};
                            if (FilterMask_009_MRF_Siberia.IndexOf(ForFilter) == -1)
                                FilterMask_009_MRF_Siberia.Add(ForFilter);
                            break;
                        case 1:
                            ForFilter = new ContentOfFilter() { Text = Directions[k]};
                            if (FilterMask_09_MRF_Siberia.IndexOf(ForFilter) == -1)
                                FilterMask_09_MRF_Siberia.Add(ForFilter);
                            break;
                        case 2:
                            ForFilter = new ContentOfFilter() { Text = Directions[k]};
                            if (FilterMask_009_MRF_Ural.IndexOf(ForFilter) == -1)
                                FilterMask_009_MRF_Ural.Add(ForFilter);
                            break;
                        case 3:
                            ForFilter = new ContentOfFilter() { Text = Directions[k]};
                            if (FilterMask_09_MRF_Ural.IndexOf(ForFilter) == -1)
                                FilterMask_09_MRF_Ural.Add(ForFilter);
                            break;
                        case 4:
                            ForFilter = new ContentOfFilter() { Text = Directions[k]};
                            if (FilterMask_009_MRF_Volga.IndexOf(ForFilter) == -1)
                                FilterMask_009_MRF_Volga.Add(ForFilter);
                            break;
                        case 5:
                            ForFilter = new ContentOfFilter() { Text = Directions[k]};
                            if (FilterMask_09_MRF_Volga.IndexOf(ForFilter) == -1)
                                FilterMask_09_MRF_Volga.Add(ForFilter);
                            break;
                        case 6:
                            ForFilter = new ContentOfFilter() { Text = Directions[k]};
                            if (FilterMask_009_MRF_Centr.IndexOf(ForFilter) == -1)
                                FilterMask_009_MRF_Centr.Add(ForFilter);
                            break;
                        case 7:
                            ForFilter = new ContentOfFilter() { Text = Directions[k]};
                            if (FilterMask_09_MRF_Centr.IndexOf(ForFilter) == -1)
                                FilterMask_09_MRF_Centr.Add(ForFilter);
                            break;
                        case 8:
                            ForFilter = new ContentOfFilter() { Text = Directions[k]};
                            if (FilterMask_009_MRF_SZ.IndexOf(ForFilter) == -1)
                                FilterMask_009_MRF_SZ.Add(ForFilter);
                            break;
                        case 9:
                            ForFilter = new ContentOfFilter() { Text = Directions[k]};
                            if (FilterMask_09_MRF_SZ.IndexOf(ForFilter) == -1)
                                FilterMask_09_MRF_SZ.Add(ForFilter);
                            break;
                        case 10:
                            ForFilter = new ContentOfFilter() { Text = Directions[k]};
                            if (FilterMask_009_MRF_DV.IndexOf(ForFilter) == -1)
                                FilterMask_009_MRF_DV.Add(ForFilter);
                            break;
                        case 11:
                            ForFilter = new ContentOfFilter() { Text = Directions[k]};
                            if (FilterMask_09_MRF_DV.IndexOf(ForFilter) == -1)
                                FilterMask_09_MRF_DV.Add(ForFilter);
                            break;
                        case 12:
                            ForFilter = new ContentOfFilter() { Text = Directions[k]};
                            if (FilterMask_TOPAZ.IndexOf(ForFilter) == -1)
                                FilterMask_TOPAZ.Add(ForFilter);
                            break;
                        case 13:
                            ForFilter = new ContentOfFilter() { Text = Directions[k]};
                            if (FilterMask_009_MRF_South.IndexOf(ForFilter) == -1)
                                FilterMask_009_MRF_South.Add(ForFilter);
                            break;
                        case 14:
                            ForFilter = new ContentOfFilter() { Text = Directions[k]};
                            if (FilterMask_09_MRF_South.IndexOf(ForFilter) == -1)
                                FilterMask_09_MRF_South.Add(ForFilter);
                            break;
                    }
                }
                ForFilter = new ContentOfFilter() { Text = CountAllDirections[0].ToString()};
                if (FilterMask_All009.IndexOf(ForFilter) == -1)
                    FilterMask_All009.Add(ForFilter);
                ForFilter = new ContentOfFilter() { Text = CountAllDirections[1].ToString()};
                if (FilterMask_All09.IndexOf(ForFilter) == -1)
                    FilterMask_All09.Add(ForFilter);
            }
            if (i == 0 || i == 2 || i == 4 || i == 6 || i == 8 || i == 10 || i == 13) CountAllDirections[0]++;
            if (i == 1 || i == 3 || i == 5 || i == 7 || i == 9 || i == 11 || i == 14) CountAllDirections[1]++;
        }

        public void RefillingContentForFilter(int indexToSkip)
        {
            if (!F_Cleared_TMP) ClearTempProperties();
            for(int k = 0; k < 20; k++)
            {
                if (k == indexToSkip) continue;
                ContentOfFilter ForFilter;
                switch (k)
                {
                    case 0:
                        string Status = IsOnline == true ? "Online" : "Offline";
                        tmpFilterMask_Online.Add(new ContentOfFilter() { Text = Status });
                        break;
                    case 1:
                        ForFilter = new ContentOfFilter() { Text = Directions[0] };
                        tmpFilterMask_009_MRF_Siberia.Add(ForFilter);
                        break;
                    case 2:
                        ForFilter = new ContentOfFilter() { Text = Directions[1] };
                        tmpFilterMask_09_MRF_Siberia.Add(ForFilter);
                        break;
                    case 3:
                        ForFilter = new ContentOfFilter() { Text = Directions[2] };
                        tmpFilterMask_009_MRF_Ural.Add(ForFilter);
                        break;
                    case 4:
                        ForFilter = new ContentOfFilter() { Text = Directions[3] };
                        tmpFilterMask_09_MRF_Ural.Add(ForFilter);
                        break;
                    case 5:
                        ForFilter = new ContentOfFilter() { Text = Directions[4] };
                        tmpFilterMask_009_MRF_Volga.Add(ForFilter);
                        break;
                    case 6:
                        ForFilter = new ContentOfFilter() { Text = Directions[5] };
                        tmpFilterMask_09_MRF_Volga.Add(ForFilter);
                        break;
                    case 7:
                        ForFilter = new ContentOfFilter() { Text = Directions[6] };
                        tmpFilterMask_009_MRF_Centr.Add(ForFilter);
                        break;
                    case 8:
                        ForFilter = new ContentOfFilter() { Text = Directions[7] };
                        tmpFilterMask_09_MRF_Centr.Add(ForFilter);
                        break;
                    case 9:
                        ForFilter = new ContentOfFilter() { Text = Directions[8] };
                        tmpFilterMask_009_MRF_SZ.Add(ForFilter);
                        break;
                    case 10:
                        ForFilter = new ContentOfFilter() { Text = Directions[9] };
                        tmpFilterMask_09_MRF_SZ.Add(ForFilter);
                        break;
                    case 11:
                        ForFilter = new ContentOfFilter() { Text = Directions[10] };
                        tmpFilterMask_009_MRF_DV.Add(ForFilter);
                        break;
                    case 12:
                        ForFilter = new ContentOfFilter() { Text = Directions[11] };
                        tmpFilterMask_09_MRF_DV.Add(ForFilter);
                        break;
                    case 13:
                        ForFilter = new ContentOfFilter() { Text = Directions[12] };
                        tmpFilterMask_TOPAZ.Add(ForFilter);
                        break;
                    case 14:
                        ForFilter = new ContentOfFilter() { Text = Directions[13] };
                        tmpFilterMask_009_MRF_South.Add(ForFilter);
                        break;
                    case 15:
                        ForFilter = new ContentOfFilter() { Text = Directions[14] };
                        tmpFilterMask_09_MRF_South.Add(ForFilter);
                        break;
                    case 16:
                        ForFilter = new ContentOfFilter() { Text = CountAllDirections[1].ToString() };
                        tmpFilterMask_All09.Add(ForFilter);
                        break;
                    case 17:
                        ForFilter = new ContentOfFilter() { Text = CountAllDirections[0].ToString() };
                        tmpFilterMask_All009.Add(ForFilter);
                        break;
                    case 18:
                        ForFilter = new ContentOfFilter() { Text = StartSchedule };
                        tmpFilterMask_StartSchedule.Add(ForFilter);
                        break;
                    case 19:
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
                switch (k)
                {
                    case 0:
                        FilterMask_Online.AddNewRange(tmpFilterMask_Online);
                        break;
                    case 1:
                        FilterMask_009_MRF_Siberia.AddNewRange(tmpFilterMask_009_MRF_Siberia);
                        break;
                    case 2:
                        FilterMask_09_MRF_Siberia.AddNewRange(tmpFilterMask_09_MRF_Siberia);
                        break;
                    case 3:
                        FilterMask_009_MRF_Ural.AddNewRange(tmpFilterMask_009_MRF_Ural);
                        break;
                    case 4:
                        FilterMask_09_MRF_Ural.AddNewRange(tmpFilterMask_09_MRF_Ural);
                        break;
                    case 5:
                        FilterMask_009_MRF_Volga.AddNewRange(tmpFilterMask_009_MRF_Volga);
                        break;
                    case 6:
                        FilterMask_09_MRF_Volga.AddNewRange(tmpFilterMask_09_MRF_Volga);
                        break;
                    case 7:
                        FilterMask_009_MRF_Centr.AddNewRange(tmpFilterMask_009_MRF_Centr);
                        break;
                    case 8:
                        FilterMask_09_MRF_Centr.AddNewRange(tmpFilterMask_09_MRF_Centr);
                        break;
                    case 9:
                        FilterMask_009_MRF_SZ.AddNewRange(tmpFilterMask_009_MRF_SZ);
                        break;
                    case 10:
                        FilterMask_09_MRF_SZ.AddNewRange(tmpFilterMask_09_MRF_SZ);
                        break;
                    case 11:
                        FilterMask_009_MRF_DV.AddNewRange(tmpFilterMask_009_MRF_DV);
                        break;
                    case 12:
                        FilterMask_09_MRF_DV.AddNewRange(tmpFilterMask_09_MRF_DV);
                        break;
                    case 13:
                        FilterMask_TOPAZ.AddNewRange(tmpFilterMask_TOPAZ);
                        break;
                    case 14:
                        FilterMask_009_MRF_South.AddNewRange(tmpFilterMask_009_MRF_South);
                        break;
                    case 15:
                        FilterMask_09_MRF_South.AddNewRange(tmpFilterMask_09_MRF_South);
                        break;
                    case 16:
                        FilterMask_All09.AddNewRange(tmpFilterMask_All09);
                        break;
                    case 17:
                        FilterMask_All009.AddNewRange(tmpFilterMask_All009);
                        break;
                    case 18:
                        FilterMask_StartSchedule.AddNewRange(tmpFilterMask_StartSchedule);
                        break;
                    case 19:
                        FilterMask_EndSchedule.AddNewRange(tmpFilterMask_EndSchedule);
                        break;
                }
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

            F_Cleared_TMP = true;
        }

        public static void ClearFilterMask()
        {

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
