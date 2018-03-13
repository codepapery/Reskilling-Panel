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

    public class ColorByTypeMessageConverter : IValueConverter
    {
        public object Convert(object value, Type targetType,
            object parameter, CultureInfo culture)
        {
            string type = parameter.ToString();
            switch (type)
            {
                case "background":
                    if(value == null) return new SolidColorBrush(Colors.White);
                    else
                    {
                        string message = value.ToString();
                        if (message.StartsWith("Ошибка")) return new SolidColorBrush(Colors.Red);
                        else return new SolidColorBrush(Colors.White);
                    }
                case "foreground":
                    if(value == null) return new SolidColorBrush(Colors.Black);
                    else
                    {
                        string message = value.ToString();
                        if (message.StartsWith("Ошибка")) return new SolidColorBrush(Colors.White);
                        else return new SolidColorBrush(Colors.Black);
                    }
                default: throw new NotImplementedException("Converter parameter only background or foreground");
            }
        }

        public object ConvertBack(object value, Type targetType,
            object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
