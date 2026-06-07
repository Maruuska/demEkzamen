using Avalonia.Data.Converters;
using Avalonia.Media;
using demEkzamen.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demEkzamen.Resources
{
    internal class BackgroundConverter : IValueConverter
    {
        public object? Convert(object? value, System.Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is Product product)
            {
                // Если скидка превышает 15%
                if (product.Sale > 15)
                {
                    return new SolidColorBrush(Color.Parse("#2E8B57"));
                }

                // Если товара нет на складе
                if (product.Count <= 0)
                {
                    return new SolidColorBrush(Colors.LightBlue);
                }
            }

            // Прозрачный фон для остальных
            return Brushes.Transparent;
        }

        public object? ConvertBack(object? value, System.Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
