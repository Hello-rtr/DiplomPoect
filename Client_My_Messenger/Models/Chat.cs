using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client_My_Messenger.Models
{
    public class Chat
    {
        public string Type => "chat";
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int ChatTypeId { get; set; }
        public DateOnly CreateDate { get; set; }
        public ChatType ChatType { get; set; } = null!;
        public bool? IsJoined { get; set; }
        public int? UnreadCount { get; set; }
        public string? Description { get; set; }

        // Новое свойство: имя другого участника (только для чатов типа 3)
        public string? OtherUserName { get; set; }

        // Отображаемое имя: для чатов типа 3 – имя собеседника, иначе – название чата
        public string DisplayName => ChatTypeId == 3 ? OtherUserName ?? Name : Name;
    }
}
