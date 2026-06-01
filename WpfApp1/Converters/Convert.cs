using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace WpfApp1.Converters
{
    public class ImageConverter : IValueConverter
    {
        public object Convert(object value, Type targettype, object parameter, CultureInfo cultureInfo)
        {
            try
            {
                string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
                string placeholder = Path.Combine(folder, "picture.png");
                if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
                    return new BitmapImage(new Uri(placeholder));
                string fullPath = Path.Combine(folder, value.ToString()!);
                if (File.Exists(fullPath))
                    return new BitmapImage(new Uri(fullPath));
                return new BitmapImage(new Uri(placeholder));
            }
            catch
            {
                return null!;
            }
        }
        public object ConvertBack(object value, Type targettype, object parameter, CultureInfo cultureInfo)
            => throw new NotImplementedException();
    }
    public class SaleBackgroundColor : IValueConverter
    {
        public object Convert(object value, Type targettype, object parameter, CultureInfo cultureInfo)
        {
            if (value is int sale && sale > 15)
                return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#23e0e9e"));
            return new SolidColorBrush(Colors.Transparent);

    }
        public object ConvertBack(object value, Type targertype, object parameter, CultureInfo cultureInfo)
            => throw new NotImplementedException();
    }
}
