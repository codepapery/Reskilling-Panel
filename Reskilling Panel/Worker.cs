using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;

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
                ContentOfFilter ForFilter = new ContentOfFilter() { Text = value, IsSelected = true };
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
                if (value)
                {
                    if (FilterMask_Online.IndexOf(new ContentOfFilter() { Text = "Online", IsSelected = true }) == -1)
                        FilterMask_Online.Add(new ContentOfFilter() { Text = "Online", IsSelected = true });
                }
                else
                {
                    if (FilterMask_Online.IndexOf(new ContentOfFilter() { Text = "Offline", IsSelected = true }) == -1)
                        FilterMask_Online.Add(new ContentOfFilter() { Text = "Offline", IsSelected = true });
                }
                OnPropertyChanged("isOnline");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public static ObservableCollection<ContentOfFilter> FilterMask_Online { get; set; }
        public static ObservableCollection<ContentOfFilter> FilterMask_009_MRF_Siberia { get; set; }
        public static ObservableCollection<ContentOfFilter> FilterMask_09_MRF_Siberia { get; set; }
        public static ObservableCollection<ContentOfFilter> FilterMask_009_MRF_Ural { get; set; }
        public static ObservableCollection<ContentOfFilter> FilterMask_09_MRF_Ural { get; set; }
        public static ObservableCollection<ContentOfFilter> FilterMask_009_MRF_Volga { get; set; }
        public static ObservableCollection<ContentOfFilter> FilterMask_09_MRF_Volga { get; set; }
        public static ObservableCollection<ContentOfFilter> FilterMask_009_MRF_Centr { get; set; }
        public static ObservableCollection<ContentOfFilter> FilterMask_09_MRF_Centr { get; set; }
        public static ObservableCollection<ContentOfFilter> FilterMask_009_MRF_SZ { get; set; }
        public static ObservableCollection<ContentOfFilter> FilterMask_09_MRF_SZ { get; set; }
        public static ObservableCollection<ContentOfFilter> FilterMask_009_MRF_DV { get; set; }
        public static ObservableCollection<ContentOfFilter> FilterMask_09_MRF_DV { get; set; }
        public static ObservableCollection<ContentOfFilter> FilterMask_TOPAZ { get; set; }
        public static ObservableCollection<ContentOfFilter> FilterMask_009_MRF_South { get; set; }
        public static ObservableCollection<ContentOfFilter> FilterMask_09_MRF_South { get; set; }
        public static ObservableCollection<ContentOfFilter> FilterMask_All009 { get; set; }
        public static ObservableCollection<ContentOfFilter> FilterMask_All09 { get; set; }
        public static ObservableCollection<ContentOfFilter> FilterMask_StartSchedule { get; set; }
        public static ObservableCollection<ContentOfFilter> FilterMask_EndSchedule { get; set; }
        public static ObservableCollection<int> NumberWorkerPerDirection { get; set; }

        static Worker()
        {
            FilterMask_Online = new ObservableCollection<ContentOfFilter>();
            FilterMask_All009 = new ObservableCollection<ContentOfFilter>();
            FilterMask_All09 = new ObservableCollection<ContentOfFilter>();
            FilterMask_StartSchedule = new ObservableCollection<ContentOfFilter>();
            FilterMask_EndSchedule = new ObservableCollection<ContentOfFilter>();
            FilterMask_009_MRF_Siberia = new ObservableCollection<ContentOfFilter>();
            FilterMask_09_MRF_Siberia = new ObservableCollection<ContentOfFilter>();
            FilterMask_009_MRF_Ural = new ObservableCollection<ContentOfFilter>();
            FilterMask_09_MRF_Ural = new ObservableCollection<ContentOfFilter>();
            FilterMask_009_MRF_Volga = new ObservableCollection<ContentOfFilter>();
            FilterMask_09_MRF_Volga = new ObservableCollection<ContentOfFilter>();
            FilterMask_009_MRF_Centr = new ObservableCollection<ContentOfFilter>();
            FilterMask_09_MRF_Centr = new ObservableCollection<ContentOfFilter>();
            FilterMask_009_MRF_SZ = new ObservableCollection<ContentOfFilter>();
            FilterMask_09_MRF_SZ = new ObservableCollection<ContentOfFilter>();
            FilterMask_009_MRF_DV = new ObservableCollection<ContentOfFilter>();
            FilterMask_09_MRF_DV = new ObservableCollection<ContentOfFilter>();
            FilterMask_TOPAZ = new ObservableCollection<ContentOfFilter>();
            FilterMask_009_MRF_South = new ObservableCollection<ContentOfFilter>();
            FilterMask_09_MRF_South = new ObservableCollection<ContentOfFilter>();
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
            {
                Directions.Add("0");
                Training.Add("не заполнено");
            }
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
                            if(Directions[0] == "1")
                            {
                                ForFilter = new ContentOfFilter() { Text = Directions[0], IsSelected = true };
                                if (FilterMask_009_MRF_Siberia.IndexOf(ForFilter) == -1)
                                    FilterMask_009_MRF_Siberia.Add(ForFilter);
                            }
                            else
                            {
                                ForFilter = new ContentOfFilter() { Text = Training[0], IsSelected = true };
                                if (FilterMask_009_MRF_Siberia.IndexOf(ForFilter) == -1)
                                    FilterMask_009_MRF_Siberia.Add(ForFilter);
                            }
                            break;
                        case 1:
                            if (Directions[1] == "1")
                            {
                                ForFilter = new ContentOfFilter() { Text = Directions[1], IsSelected = true };
                                if (FilterMask_09_MRF_Siberia.IndexOf(ForFilter) == -1)
                                    FilterMask_09_MRF_Siberia.Add(ForFilter);
                            }
                            else
                            {
                                ForFilter = new ContentOfFilter() { Text = Training[1], IsSelected = true };
                                if (FilterMask_09_MRF_Siberia.IndexOf(ForFilter) == -1)
                                    FilterMask_09_MRF_Siberia.Add(ForFilter);
                            }
                            break;
                        case 2:
                            if (Directions[k] == "1")
                            {
                                ForFilter = new ContentOfFilter() { Text = Directions[k], IsSelected = true };
                                if (FilterMask_009_MRF_Ural.IndexOf(ForFilter) == -1)
                                    FilterMask_009_MRF_Ural.Add(ForFilter);
                            }
                            else
                            {
                                ForFilter = new ContentOfFilter() { Text = Training[k], IsSelected = true };
                                if (FilterMask_009_MRF_Ural.IndexOf(ForFilter) == -1)
                                    FilterMask_009_MRF_Ural.Add(ForFilter);
                            }
                            break;
                        case 3:
                            if (Directions[k] == "1")
                            {
                                ForFilter = new ContentOfFilter() { Text = Directions[k], IsSelected = true };
                                if (FilterMask_09_MRF_Ural.IndexOf(ForFilter) == -1)
                                    FilterMask_09_MRF_Ural.Add(ForFilter);
                            }
                            else
                            {
                                ForFilter = new ContentOfFilter() { Text = Training[k], IsSelected = true };
                                if (FilterMask_09_MRF_Ural.IndexOf(ForFilter) == -1)
                                    FilterMask_09_MRF_Ural.Add(ForFilter);
                            }
                            break;
                        case 4:
                            if (Directions[k] == "1")
                            {
                                ForFilter = new ContentOfFilter() { Text = Directions[k], IsSelected = true };
                                if (FilterMask_009_MRF_Volga.IndexOf(ForFilter) == -1)
                                    FilterMask_009_MRF_Volga.Add(ForFilter);
                            }
                            else
                            {
                                ForFilter = new ContentOfFilter() { Text = Training[k], IsSelected = true };
                                if (FilterMask_009_MRF_Volga.IndexOf(ForFilter) == -1)
                                    FilterMask_009_MRF_Volga.Add(ForFilter);
                            }
                            break;
                        case 5:
                            if (Directions[k] == "1")
                            {
                                ForFilter = new ContentOfFilter() { Text = Directions[k], IsSelected = true };
                                if (FilterMask_09_MRF_Volga.IndexOf(ForFilter) == -1)
                                    FilterMask_09_MRF_Volga.Add(ForFilter);
                            }
                            else
                            {
                                ForFilter = new ContentOfFilter() { Text = Training[k], IsSelected = true };
                                if (FilterMask_09_MRF_Volga.IndexOf(ForFilter) == -1)
                                    FilterMask_09_MRF_Volga.Add(ForFilter);
                            }
                            break;
                        case 6:
                            if (Directions[k] == "1")
                            {
                                ForFilter = new ContentOfFilter() { Text = Directions[k], IsSelected = true };
                                if (FilterMask_009_MRF_Centr.IndexOf(ForFilter) == -1)
                                    FilterMask_009_MRF_Centr.Add(ForFilter);
                            }
                            else
                            {
                                ForFilter = new ContentOfFilter() { Text = Training[k], IsSelected = true };
                                if (FilterMask_009_MRF_Centr.IndexOf(ForFilter) == -1)
                                    FilterMask_009_MRF_Centr.Add(ForFilter);
                            }
                            break;
                        case 7:
                            if (Directions[k] == "1")
                            {
                                ForFilter = new ContentOfFilter() { Text = Directions[k], IsSelected = true };
                                if (FilterMask_09_MRF_Centr.IndexOf(ForFilter) == -1)
                                    FilterMask_09_MRF_Centr.Add(ForFilter);
                            }
                            else
                            {
                                ForFilter = new ContentOfFilter() { Text = Training[k], IsSelected = true };
                                if (FilterMask_09_MRF_Centr.IndexOf(ForFilter) == -1)
                                    FilterMask_09_MRF_Centr.Add(ForFilter);
                            }
                            break;
                        case 8:
                            if (Directions[k] == "1")
                            {
                                ForFilter = new ContentOfFilter() { Text = Directions[k], IsSelected = true };
                                if (FilterMask_009_MRF_SZ.IndexOf(ForFilter) == -1)
                                    FilterMask_009_MRF_SZ.Add(ForFilter);
                            }
                            else
                            {
                                ForFilter = new ContentOfFilter() { Text = Training[k], IsSelected = true };
                                if (FilterMask_009_MRF_SZ.IndexOf(ForFilter) == -1)
                                    FilterMask_009_MRF_SZ.Add(ForFilter);
                            }
                            break;
                        case 9:
                            if (Directions[k] == "1")
                            {
                                ForFilter = new ContentOfFilter() { Text = Directions[k], IsSelected = true };
                                if (FilterMask_09_MRF_SZ.IndexOf(ForFilter) == -1)
                                    FilterMask_09_MRF_SZ.Add(ForFilter);
                            }
                            else
                            {
                                ForFilter = new ContentOfFilter() { Text = Training[k], IsSelected = true };
                                if (FilterMask_09_MRF_SZ.IndexOf(ForFilter) == -1)
                                    FilterMask_09_MRF_SZ.Add(ForFilter);
                            }
                            break;
                        case 10:
                            if (Directions[k] == "1")
                            {
                                ForFilter = new ContentOfFilter() { Text = Directions[k], IsSelected = true };
                                if (FilterMask_009_MRF_DV.IndexOf(ForFilter) == -1)
                                    FilterMask_009_MRF_DV.Add(ForFilter);
                            }
                            else
                            {
                                ForFilter = new ContentOfFilter() { Text = Training[k], IsSelected = true };
                                if (FilterMask_009_MRF_DV.IndexOf(ForFilter) == -1)
                                    FilterMask_009_MRF_DV.Add(ForFilter);
                            }
                            break;
                        case 11:
                            if (Directions[k] == "1")
                            {
                                ForFilter = new ContentOfFilter() { Text = Directions[k], IsSelected = true };
                                if (FilterMask_09_MRF_DV.IndexOf(ForFilter) == -1)
                                    FilterMask_09_MRF_DV.Add(ForFilter);
                            }
                            else
                            {
                                ForFilter = new ContentOfFilter() { Text = Training[k], IsSelected = true };
                                if (FilterMask_09_MRF_DV.IndexOf(ForFilter) == -1)
                                    FilterMask_09_MRF_DV.Add(ForFilter);
                            }
                            break;
                        case 12:
                            if (Directions[k] == "1")
                            {
                                ForFilter = new ContentOfFilter() { Text = Directions[k], IsSelected = true };
                                if (FilterMask_TOPAZ.IndexOf(ForFilter) == -1)
                                    FilterMask_TOPAZ.Add(ForFilter);
                            }
                            else
                            {
                                ForFilter = new ContentOfFilter() { Text = Training[k], IsSelected = true };
                                if (FilterMask_TOPAZ.IndexOf(ForFilter) == -1)
                                    FilterMask_TOPAZ.Add(ForFilter);
                            }
                            break;
                        case 13:
                            if (Directions[k] == "1")
                            {
                                ForFilter = new ContentOfFilter() { Text = Directions[k], IsSelected = true };
                                if (FilterMask_009_MRF_South.IndexOf(ForFilter) == -1)
                                    FilterMask_009_MRF_South.Add(ForFilter);
                            }
                            else
                            {
                                ForFilter = new ContentOfFilter() { Text = Training[k], IsSelected = true };
                                if (FilterMask_009_MRF_South.IndexOf(ForFilter) == -1)
                                    FilterMask_009_MRF_South.Add(ForFilter);
                            }
                            break;
                        case 14:
                            if (Directions[k] == "1")
                            {
                                ForFilter = new ContentOfFilter() { Text = Directions[k], IsSelected = true };
                                if (FilterMask_09_MRF_South.IndexOf(ForFilter) == -1)
                                    FilterMask_09_MRF_South.Add(ForFilter);
                            }
                            else
                            {
                                ForFilter = new ContentOfFilter() { Text = Training[k], IsSelected = true };
                                if (FilterMask_09_MRF_South.IndexOf(ForFilter) == -1)
                                    FilterMask_09_MRF_South.Add(ForFilter);
                            }
                            break;
                    }
                }
                ForFilter = new ContentOfFilter() { Text = CountAllDirections[0].ToString(), IsSelected = true };
                if (FilterMask_All009.IndexOf(ForFilter) == -1)
                    FilterMask_All009.Add(ForFilter);
                ForFilter = new ContentOfFilter() { Text = CountAllDirections[1].ToString(), IsSelected = true };
                if (FilterMask_All09.IndexOf(ForFilter) == -1)
                    FilterMask_All09.Add(ForFilter);
            }
            if (i == 0 || i == 2 || i == 4 || i == 6 || i == 8 || i == 10 || i == 13) CountAllDirections[0]++;
            if (i == 1 || i == 3 || i == 5 || i == 7 || i == 9 || i == 11 || i == 14) CountAllDirections[1]++;
        }

        public void ToDirections(bool flag_addfilter = false)
        {

        }

        public static void ClearFilterMask()
        {
            FilterMask_009_MRF_Centr.Clear();
            FilterMask_009_MRF_DV.Clear();
            FilterMask_009_MRF_Siberia.Clear();
            FilterMask_009_MRF_South.Clear();
            FilterMask_009_MRF_SZ.Clear();
            FilterMask_009_MRF_Ural.Clear();
            FilterMask_009_MRF_Volga.Clear();
            FilterMask_09_MRF_Centr.Clear();
            FilterMask_09_MRF_DV.Clear();
            FilterMask_09_MRF_Siberia.Clear();
            FilterMask_09_MRF_South.Clear();
            FilterMask_09_MRF_SZ.Clear();
            FilterMask_09_MRF_Ural.Clear();
            FilterMask_09_MRF_Volga.Clear();
            FilterMask_TOPAZ.Clear();
            FilterMask_Online.Clear();
            FilterMask_All009.Clear();
            FilterMask_All09.Clear();
            FilterMask_StartSchedule.Clear();
            FilterMask_EndSchedule.Clear();
        }

        public void ChangeContentInDirections(int i)
        {
            if (Directions[i] == "1")
            {
                Directions[i] = "0";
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
