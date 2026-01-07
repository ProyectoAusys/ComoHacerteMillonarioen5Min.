using System;
using System.Globalization;
using Microsoft.Maui.Controls;

namespace PROYECTOBURRITOS.Converters
{
    public class MovimientoColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool esIngreso = (bool)value;

            return esIngreso
                ? Color.FromArgb("#0A7E07") // verde ingreso
                : Color.FromArgb("#7E0707"); // rojo gasto
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return false;
        }
    }
}
