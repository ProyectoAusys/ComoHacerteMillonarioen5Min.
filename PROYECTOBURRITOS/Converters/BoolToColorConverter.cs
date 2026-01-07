using System.Globalization;
using Microsoft.Maui.Controls;

namespace PROYECTOBURRITOS.Converters
{
    public class BoolToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool cumple)
            {
                return cumple ? Colors.Green : Colors.Red;
            }

            return Colors.Red;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
