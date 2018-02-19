using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace Reskilling_Panel
{
    class MultiBindingConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            bool isDaySelected = (bool)values[3];
            double b;
            if(isDaySelected) b = System.Convert.ToDouble(values[1]);
            else b = System.Convert.ToDouble(values[2]);
            double a = System.Convert.ToDouble(values[0]);
            double c = (a / b) * 100;
            if (c <= 75) return new SolidColorBrush(Colors.LightPink);
            else if (c > 75 && c < 100) return new SolidColorBrush(Colors.Yellow);
            else return new SolidColorBrush(Colors.LightGreen);
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    class MultiBindingErrorConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            string direction = values[0].ToString();
            string training = values[1].ToString();
            if(direction == "1" && training != "обучен" && training != "работал")
                return new SolidColorBrush(Colors.Red);
            else return new SolidColorBrush(Colors.Transparent);
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    class MultiBindingDataCellConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            string direction = values[0].ToString();
            string training = values[1].ToString();
            if (direction == "1") return direction;
            else return training;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class ForegroundConverter : IValueConverter
    {
        public object Convert(object value, Type targetType,
            object parameter, CultureInfo culture)
        {
            if (value.ToString().ToLower() == "не подключать" ||
                value.ToString().ToLower() == "не заполнено" ||
                value.ToString().ToLower() == "не обучен")
                return new SolidColorBrush(Colors.Red);
            else if(value.ToString().ToLower() == "обучен" || value.ToString().ToLower() == "работал")
                return new SolidColorBrush(Colors.Green);
            return new SolidColorBrush(Colors.Black);
        }

        public object ConvertBack(object value, Type targetType,
            object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class CountDirectionsByTypeConverter : IValueConverter
    {
        public object Convert(object value, Type targetType,
            object parameter, CultureInfo culture)
        {
            int count = 0;
            IList<string> list = (IList<string>)value;
            string type = parameter.ToString();
            if (list != null)
            {
                switch (type)
                {
                    case "0":
                        for (int i = 0; i < 11; i = i + 2)
                            if (list[i] == "1") count++;
                        if (list[13] == "1") count++;
                        break;
                    case "1":
                        for (int i = 1; i < 12; i = i + 2)
                            if (list[i] == "1") count++;
                        if (list[14] == "1") count++;
                        break;
                }
            }
            Item ForFilter = new Item() { Text = count.ToString(), IsSelected = true };
            if (type == "0")
            {
                if (Worker.FilterMask_All009.IndexOf(ForFilter) == -1)
                    Worker.FilterMask_All009.Add(ForFilter);
            }
            else
            {
                if (Worker.FilterMask_All09.IndexOf(ForFilter) == -1)
                    Worker.FilterMask_All09.Add(ForFilter);
            }
            return count;
        }

        public object ConvertBack(object value, Type targetType,
            object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
