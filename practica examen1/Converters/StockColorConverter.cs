using System.Globalization;

namespace practica_examen1.Converters
{
    public class StockColorConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is int stock)
            {
                if (stock == 0)
                    return Colors.Red;
                else if (stock < 10)
                    return Colors.Orange;
                else
                    return Colors.Green;
            }
            return Colors.Black;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
