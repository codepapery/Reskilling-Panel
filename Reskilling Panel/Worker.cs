using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace Reskilling_Panel
{
    class Worker : INotifyPropertyChanged
    {
        private string _Schedule;
        private List<string> _Directions;
        private List<string> Training;
        private bool _IsOnline;
        public bool[] InDirections;
        public string FullName { get; protected set; }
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
        public List<string> Directions
        {
            get { return _Directions; }
            set
            {
                _Directions = value;
                OnPropertyChanged("Schedule");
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
                    propertyChanged(this, new PropertyChangedEventArgs(propertyName));
                    //CalculatingFRV();
                }
                else
                {
                    propertyChanged(this, new PropertyChangedEventArgs(propertyName));
                }
            }
        }

        public Worker(string FullName, string Schedule)
        {
            this.FullName = FullName;
            this.Schedule = Schedule;
            AgentName = "NULL";
            IsOnline = false;
            Directions = new List<string>();
            Training = new List<string>();
            InDirections = new bool[15];
            //CalculatingFRV();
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
            Directions = Training;
            for (int i = 0; i < InDirections.Length; i++)
                if (InDirections[i] == true)
                    Directions[i] = "1";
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
                if (Directions.Count != 0)
                {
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
                }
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
        }

        /*private void CalculatingFRV()
        {
            if (Schedule != " ")
            {
                try
                {
                    double dStart = 0, dEnd = 0;
                    FRV = 0;
                    if (Schedule.IndexOf('.') != -1)
                    {
                        FRV -= 0.5;
                        Schedule = Schedule.Remove(Schedule.IndexOf('.'));
                    }
                    string[] result = Schedule.Split('/');
                    foreach (string str in result)
                    {
                        int offset = str.IndexOf('-');
                        TimeSpan ts = TimeSpan.Parse(str.Substring(0, offset));
                        dStart += ts.TotalHours;
                        ts = TimeSpan.Parse(str.Substring(offset + 1));
                        dEnd += ts.TotalHours;
                        if (dEnd > 21) dEnd = 21;
                        FRV += dEnd - dStart;
                        dEnd = dStart = 0;
                    }

                    if (FRV >= 4.5 && FRV < 9) FRV -= 0.5;
                    else if (FRV >= 9) FRV -= 1;
                }
                catch (Exception)
                {
                    FRV = -1;
                    isSelected = false;
                }
            }
        }*/
    }
}
