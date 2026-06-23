using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;

namespace Client_My_Messenger.Converters
{
    public class ChatTypeToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int chatTypeId)
            {
                if (parameter is string param && int.TryParse(param, out int hideType))
                    return chatTypeId == hideType ? Visibility.Collapsed : Visibility.Visible;

                // По умолчанию скрываем для типа 3
                return chatTypeId == 3 ? Visibility.Collapsed : Visibility.Visible;
            }
            return Visibility.Visible;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
