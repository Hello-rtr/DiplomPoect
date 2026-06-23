using System;
using System.Globalization;
using System.Windows.Data;
using Client_My_Messenger.Models;

namespace Client_My_Messenger.Converters
{
    public class SearchResultDisplayNameConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is SearchResult result)
            {
                if (result.Type == "user" && result.User != null)
                {
                    // Формат: Фамилия Имя Отчество (если есть)
                    string fullName = $"{result.User.Surname} {result.User.Name}";
                    if (!string.IsNullOrEmpty(result.User.SecondSurname))
                        fullName += " " + result.User.SecondSurname;
                    return fullName.Trim();
                }
                else if (result.Type == "chat" && result.Chat != null)
                {
                    // Используем DisplayName из объекта Chat
                    return result.Chat.DisplayName;
                }
                // Fallback
                return result.Name;
            }
            return string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}