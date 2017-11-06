using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace Reskilling_Panel
{
    class MultiBindingConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            int hour = DateTime.Now.Hour;
            double b;
            if(hour < 15) b = System.Convert.ToDouble(values[1]);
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

    class DayToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            int hour = DateTime.Now.Hour;
            if (hour < 15) return new SolidColorBrush(Colors.LightGreen);
            else return new SolidColorBrush(Colors.White);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    class EveningToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            int hour = DateTime.Now.Hour;
            if (hour > 15) return new SolidColorBrush(Colors.LightGreen);
            else return new SolidColorBrush(Colors.White);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
