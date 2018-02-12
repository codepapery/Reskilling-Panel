using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;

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

    public class Worker : INotifyPropertyChanged
    {
        private string _Schedule;
        private string _StartSchedule;
        private string _EndSchedule;
        public ObservableRangeCollection<string> Directions { get; set; }
        public ObservableCollection<int> CountAllDirections { get; set; }
        public ObservableCollection<string> Training { get; protected set; }
        private bool _IsOnline;
        public bool IsWorksToday;
        public bool[] InDirections;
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
        public static event EventHandler StaticContentChanged;

        public static ObservableCollection<Item> FilterMask_Online = new ObservableCollection<Item>();
        public static ObservableCollection<Item> FilterMask_009_MRF_Siberia = new ObservableCollection<Item>();
        public static ObservableCollection<Item> FilterMask_09_MRF_Siberia = new ObservableCollection<Item>();
        public static ObservableCollection<Item> FilterMask_009_MRF_Ural = new ObservableCollection<Item>();
        public static ObservableCollection<Item> FilterMask_09_MRF_Ural = new ObservableCollection<Item>();
        public static ObservableCollection<Item> FilterMask_009_MRF_Volga = new ObservableCollection<Item>();
        public static ObservableCollection<Item> FilterMask_09_MRF_Volga = new ObservableCollection<Item>();
        public static ObservableCollection<Item> FilterMask_009_MRF_Centr = new ObservableCollection<Item>();
        public static ObservableCollection<Item> FilterMask_09_MRF_Centr = new ObservableCollection<Item>();
        public static ObservableCollection<Item> FilterMask_009_MRF_SZ = new ObservableCollection<Item>();
        public static ObservableCollection<Item> FilterMask_09_MRF_SZ = new ObservableCollection<Item>();
        public static ObservableCollection<Item> FilterMask_009_MRF_DV = new ObservableCollection<Item>();
        public static ObservableCollection<Item> FilterMask_09_MRF_DV = new ObservableCollection<Item>();
        public static ObservableCollection<Item> FilterMask_TOPAZ = new ObservableCollection<Item>();
        public static ObservableCollection<Item> FilterMask_009_MRF_South = new ObservableCollection<Item>();
        public static ObservableCollection<Item> FilterMask_09_MRF_South = new ObservableCollection<Item>();
        public static ObservableCollection<Item> FilterMask_All009 = new ObservableCollection<Item>();
        public static ObservableCollection<Item> FilterMask_All09 = new ObservableCollection<Item>();
        public static ObservableCollection<Item> FilterMask_StartSchedule = new ObservableCollection<Item>();
        public static ObservableCollection<Item> FilterMask_EndSchedule = new ObservableCollection<Item>();

        public static ObservableCollection<int> CountInDirections { get; set; }

        protected void OnPropertyChanged(string propertyName)
        {
            var propertyChanged = PropertyChanged;
            if (propertyChanged != null)
            {
                if (propertyName == "isSelected")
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

        protected static void OnStaticContentChanged(EventArgs e)
        {
            EventHandler handler = StaticContentChanged;

            if (handler != null)
            {
                handler(null, e);
            }
        }

        public Worker()
        {

        }

        static Worker()
        {
            CountInDirections = new ObservableCollection<int>
            {
                0,0,0,0,0,0,0,0,0,0,0,0,0,0,0
            };
            StaticContentChanged += (sender, e) => { return; };
        }

        public Worker(string FullName, string AgentName, bool isWorksToday)
        {
            this.FullName = FullName;
            this.AgentName = AgentName;
            Schedule = "-1";
            IsOnline = false;
            Directions = new ObservableRangeCollection<string>();
            Training = new ObservableCollection<string>();
            InDirections = new bool[15];
            CountAllDirections = new ObservableCollection<int>()
            {
                0, 0
            };
        }

        public Worker(string AgentName)
        {
            this.AgentName = AgentName;
            FullName = Schedule = StartSchedule = EndSchedule = "NULL";
            IsOnline = false;
            IsWorksToday = false;
            Directions = new ObservableRangeCollection<string>();
            Training = new ObservableCollection<string>();
            InDirections = new bool[15];
            for (int i = 0; i < InDirections.Length; i++)
                Training.Add("не заполнено");
            CountAllDirections = new ObservableCollection<int>()
            {
                0, 0
            };
        }

        private void SetStartAndEndSchedule()
        {
            if (Schedule == "NULL")
                StartSchedule = EndSchedule = "NULL";
            else
            {
                int offset = Schedule.IndexOf('-');
                StartSchedule = Schedule.Substring(0, offset);
                EndSchedule = Schedule.Substring(offset + 1);
            }
        }

        public void AddTraining(string training)
        {
            Training.Add(training);
        }

        public void ToInDirections(string directname)
        {
            string[] direct = { "CCM.009_MRF_Siberia", "CCM.09_MRF_Siberia", "CCM.009_MRF_Ural", "CCM.09_MRF_Ural",
                                "CCM.009_MRF_Volga", "CCM.09_MRF_Volga", "CCM.009_MRF_Centr", "CCM.09_MRF_Centr",
                                "CCM.009_MRF_SZ", "CCM.09_MRF_SZ", "CCM.009_MRF_DV", "CCM.09_MRF_DV",
                                "CCM.TOPAZ", "CCM.009_MRF_South", "CCM.09_MRF_South"};
            for (int i = 0; i < direct.Length; i++)
                if (direct[i] == directname) InDirections[i] = true;
        }

        public void ClearInDirections()
        {
            Array.Clear(InDirections, 0, InDirections.Length);
        }

        public void ToDirections(bool flag_addfilter = false)
        {
            Directions.Clear();
            CountAllDirections[0] = CountAllDirections[1] = 0;
            if (Training.Count == 0)
            {
                for (int i = 0; i < InDirections.Length; i++)
                    Training.Add("не заполнено");
                Directions.AddRange(Training);
                return;
            }
            Directions.AddRange(Training);
            for (int i = 0; i < InDirections.Length; i++)
            {
                if (InDirections[i] == true)
                {
                    Directions[i] = "1";
                    CountInDirections[i]++;
                    if (i == 0 || i == 2 || i == 4 || i == 6 || i == 8 || i == 10 || i == 13) CountAllDirections[0]++;
                    if (i == 1 || i == 3 || i == 5 || i == 7 || i == 9 || i == 11 || i == 14) CountAllDirections[1]++;
                }
                else
                    Directions[i] = Training[i];
            }
            if (flag_addfilter)
            {
                if (IsOnline)
                {
                    if (FilterMask_Online.IndexOf(new Item() { Text = "Online", IsSelected = true }) == -1)
                        FilterMask_Online.Add(new Item() { Text = "Online", IsSelected = true });
                }
                else
                {
                    if (FilterMask_Online.IndexOf(new Item() { Text = "Offline", IsSelected = true }) == -1)
                        FilterMask_Online.Add(new Item() { Text = "Offline", IsSelected = true });
                }
                Item ForFilter = new Item() { Text = Directions[0], IsSelected = true };
                if (FilterMask_009_MRF_Siberia.IndexOf(ForFilter) == -1)
                    FilterMask_009_MRF_Siberia.Add(ForFilter);
                ForFilter = new Item() { Text = Directions[1], IsSelected = true };
                if (FilterMask_09_MRF_Siberia.IndexOf(ForFilter) == -1)
                    FilterMask_09_MRF_Siberia.Add(ForFilter);

                ForFilter = new Item() { Text = Directions[2], IsSelected = true };
                if (FilterMask_009_MRF_Ural.IndexOf(ForFilter) == -1)
                    FilterMask_009_MRF_Ural.Add(ForFilter);
                ForFilter = new Item() { Text = Directions[3], IsSelected = true };
                if (FilterMask_09_MRF_Ural.IndexOf(ForFilter) == -1)
                    FilterMask_09_MRF_Ural.Add(ForFilter);

                ForFilter = new Item() { Text = Directions[4], IsSelected = true };
                if (FilterMask_009_MRF_Volga.IndexOf(ForFilter) == -1)
                    FilterMask_009_MRF_Volga.Add(ForFilter);
                ForFilter = new Item() { Text = Directions[5], IsSelected = true };
                if (FilterMask_09_MRF_Volga.IndexOf(ForFilter) == -1)
                    FilterMask_09_MRF_Volga.Add(ForFilter);

                ForFilter = new Item() { Text = Directions[6], IsSelected = true };
                if (FilterMask_009_MRF_Centr.IndexOf(ForFilter) == -1)
                    FilterMask_009_MRF_Centr.Add(ForFilter);
                ForFilter = new Item() { Text = Directions[7], IsSelected = true };
                if (FilterMask_09_MRF_Centr.IndexOf(ForFilter) == -1)
                    FilterMask_09_MRF_Centr.Add(ForFilter);

                ForFilter = new Item() { Text = Directions[8], IsSelected = true };
                if (FilterMask_009_MRF_SZ.IndexOf(ForFilter) == -1)
                    FilterMask_009_MRF_SZ.Add(ForFilter);
                ForFilter = new Item() { Text = Directions[9], IsSelected = true };
                if (FilterMask_09_MRF_SZ.IndexOf(ForFilter) == -1)
                    FilterMask_09_MRF_SZ.Add(ForFilter);

                ForFilter = new Item() { Text = Directions[10], IsSelected = true };
                if (FilterMask_009_MRF_DV.IndexOf(ForFilter) == -1)
                    FilterMask_009_MRF_DV.Add(ForFilter);
                ForFilter = new Item() { Text = Directions[11], IsSelected = true };
                if (FilterMask_09_MRF_DV.IndexOf(ForFilter) == -1)
                    FilterMask_09_MRF_DV.Add(ForFilter);

                ForFilter = new Item() { Text = Directions[12], IsSelected = true };
                if (FilterMask_TOPAZ.IndexOf(ForFilter) == -1)
                    FilterMask_TOPAZ.Add(ForFilter);

                ForFilter = new Item() { Text = Directions[13], IsSelected = true };
                if (FilterMask_009_MRF_South.IndexOf(ForFilter) == -1)
                    FilterMask_009_MRF_South.Add(ForFilter);
                ForFilter = new Item() { Text = Directions[14], IsSelected = true };
                if (FilterMask_09_MRF_South.IndexOf(ForFilter) == -1)
                    FilterMask_09_MRF_South.Add(ForFilter);

                ForFilter = new Item() { Text = CountAllDirections[0].ToString(), IsSelected = true };
                if (FilterMask_All009.IndexOf(ForFilter) == -1)
                    FilterMask_All009.Add(ForFilter);
                ForFilter = new Item() { Text = CountAllDirections[1].ToString(), IsSelected = true };
                if (FilterMask_All09.IndexOf(ForFilter) == -1)
                    FilterMask_All09.Add(ForFilter);

                ForFilter = new Item() { Text = StartSchedule, IsSelected = true };
                if (FilterMask_StartSchedule.IndexOf(ForFilter) == -1)
                    FilterMask_StartSchedule.Add(ForFilter);
                ForFilter = new Item() { Text = EndSchedule, IsSelected = true };
                if (FilterMask_EndSchedule.IndexOf(ForFilter) == -1)
                    FilterMask_EndSchedule.Add(ForFilter);
            }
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
            CountInDirections = new ObservableCollection<int>
            {
                0,0,0,0,0,0,0,0,0,0,0,0,0,0,0
            };
        }
        
        public static void SortFilterMask()
        {
            FilterMask_StartSchedule = new ObservableCollection<Item>(FilterMask_StartSchedule.OrderBy(x=> x.Text));
            FilterMask_EndSchedule = new ObservableCollection<Item>(FilterMask_EndSchedule.OrderBy(x => x.Text));
            FilterMask_All009 = new ObservableCollection<Item>(FilterMask_All009.OrderBy(x => x.Text));
            FilterMask_All09 = new ObservableCollection<Item>(FilterMask_All09.OrderBy(x => x.Text));
            FilterMask_009_MRF_Siberia = new ObservableCollection<Item>(FilterMask_009_MRF_Siberia.OrderBy(x => x.Text));
            FilterMask_09_MRF_Siberia = new ObservableCollection<Item>(FilterMask_09_MRF_Siberia.OrderBy(x => x.Text));
            FilterMask_009_MRF_Ural = new ObservableCollection<Item>(FilterMask_009_MRF_Ural.OrderBy(x => x.Text));
            FilterMask_09_MRF_Ural = new ObservableCollection<Item>(FilterMask_09_MRF_Ural.OrderBy(x => x.Text));
            FilterMask_009_MRF_Volga = new ObservableCollection<Item>(FilterMask_009_MRF_Volga.OrderBy(x => x.Text));
            FilterMask_09_MRF_Volga = new ObservableCollection<Item>(FilterMask_09_MRF_Volga.OrderBy(x => x.Text));
            FilterMask_009_MRF_Centr = new ObservableCollection<Item>(FilterMask_009_MRF_Centr.OrderBy(x => x.Text));
            FilterMask_09_MRF_Centr = new ObservableCollection<Item>(FilterMask_09_MRF_Centr.OrderBy(x => x.Text));
            FilterMask_009_MRF_SZ = new ObservableCollection<Item>(FilterMask_009_MRF_SZ.OrderBy(x => x.Text));
            FilterMask_09_MRF_SZ = new ObservableCollection<Item>(FilterMask_09_MRF_SZ.OrderBy(x => x.Text));
            FilterMask_009_MRF_DV = new ObservableCollection<Item>(FilterMask_009_MRF_DV.OrderBy(x => x.Text));
            FilterMask_09_MRF_DV = new ObservableCollection<Item>(FilterMask_09_MRF_DV.OrderBy(x => x.Text));
            FilterMask_TOPAZ = new ObservableCollection<Item>(FilterMask_TOPAZ.OrderBy(x => x.Text));
            FilterMask_009_MRF_South = new ObservableCollection<Item>(FilterMask_009_MRF_South.OrderBy(x => x.Text));
            FilterMask_09_MRF_South = new ObservableCollection<Item>(FilterMask_09_MRF_South.OrderBy(x => x.Text));
        }

        public void ChangeContentInDirections(int index)
        {
            for (int i = 0; i < InDirections.Length; i++)
                if (InDirections[i] == true) CountInDirections[i]--;
            if (InDirections[index] == true) InDirections[index] = false;
            else InDirections[index] = true;
            ToDirections();
        }
    }
}
