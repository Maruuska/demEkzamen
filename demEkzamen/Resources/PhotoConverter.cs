using Avalonia.Data.Converters;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demEkzamen.Resources
{
    internal class PhotoConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            string imagePath;

            if (value is string fileName && !string.IsNullOrWhiteSpace(fileName))
            {
                imagePath =  fileName;
            }
            else
            {
                imagePath = "picture.png";
            }
            return new Bitmap(AssetLoader.Open(new Uri("avares://demEkzamen/Assets/"+ imagePath))); // возврат заглушки            
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}