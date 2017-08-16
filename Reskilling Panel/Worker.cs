using System;
using System.ComponentModel;

namespace Reskilling_Panel
{
    class Worker : INotifyPropertyChanged
    {
        private string mSchedule;
        private bool mIsCopied;
        public string FullName { get; protected set; }
        public string AgentName { get; set; }
        public string Schedule
        {
            get { return mSchedule; }
            set
            {
                mSchedule = value;
                OnPropertyChanged("Schedule");
            }
        }
        public bool IsCopied
        {
            get { return mIsCopied; }
            set
            {
                mIsCopied = value;
                OnPropertyChanged("isCopied");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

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

        public Worker(string FullName, string Position, string Schedule)
        {
            this.FullName = FullName;
            this.Schedule = Schedule;
            AgentName = "NULL";
            IsCopied = false;
            //CalculatingFRV();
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
