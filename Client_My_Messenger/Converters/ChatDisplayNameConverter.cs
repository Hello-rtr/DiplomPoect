using System;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Data;
using Client_My_Messenger.Models;
using Client_My_Messenger.Pages;

namespace Client_My_Messenger.Converters
{
    public class ChatDisplayNameConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Chat chat)
            {
                // Для чатов типа 3 (пользователь-пользователь) показываем только имя собеседника
                if (chat.ChatTypeId == 3)
                {
                    // Если уже есть OtherUserName – используем его
                    if (!string.IsNullOrEmpty(chat.OtherUserName))
                        return chat.OtherUserName;

                    // Иначе парсим из поля Name (формат "Имя1 Фамилия1@@Имя2 Фамилия2")
                    var parts = chat.Name.Split(new[] { "@@" }, StringSplitOptions.None);
                    if (parts.Length == 2)
                    {
                        var user = AutorizationPage.currentUser;
                        if (user != null)
                        {
                            // Формируем имя текущего пользователя в том же формате, что и в названии чата
                            string currentFullName = $"{user.Name} {user.Surname}".Trim();
                            currentFullName = Regex.Replace(currentFullName, @"\s+", " ");

                            string part0 = Regex.Replace(parts[0].Trim(), @"\s+", " ");
                            string part1 = Regex.Replace(parts[1].Trim(), @"\s+", " ");

                            bool isPart0Current = string.Equals(part0, currentFullName, StringComparison.OrdinalIgnoreCase);
                            bool isPart1Current = string.Equals(part1, currentFullName, StringComparison.OrdinalIgnoreCase);

                            // Возвращаем ту часть, которая НЕ принадлежит текущему пользователю
                            if (isPart0Current && !isPart1Current)
                                return part1;
                            else if (isPart1Current && !isPart0Current)
                                return part0;
                            else
                                return part1; // запасной вариант (если не удалось определить)
                        }
                        // Если пользователь не известен, возвращаем вторую часть
                        return parts[1].Trim();
                    }
                }
                // Для всех остальных чатов возвращаем обычное имя
                return chat.Name;
            }
            return string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}