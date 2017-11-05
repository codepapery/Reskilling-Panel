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
            int a = System.Convert.ToInt32(values[0]);
            int b = System.Convert.ToInt32(values[1]);
            return (a < b) ?
                new SolidColorBrush(Colors.OrangeRed)
                : new SolidColorBrush(Colors.LightGreen);
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
