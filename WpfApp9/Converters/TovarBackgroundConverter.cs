using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using WpfApp9.Models;

namespace WpfApp9.Converters
{
    public class TovarBackgroundConverter:IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Tovar tovar)
            {
                if (tovar.CountInWarehouse == 0)
                    return new SolidColorBrush(Colors.LightBlue);

                if (tovar.Discount > 15)
                    return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2e8b57"));
            }
            return SystemColors.WindowBrush;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
