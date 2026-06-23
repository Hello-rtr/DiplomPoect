using Microsoft.EntityFrameworkCore;
using Server_My_Messenger.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Server_My_Messenger
{
    public class MessageService
    {
        public async Task<MessageUserInChat> SendMessageAsync(int chatId, int userId, string messageText, int? fileId = null, int? referredMessageId = null)
        {
            var encryptedText = EncryptionHelper.EncryptString(messageText);
            var message = new Message
            {
                Data = encryptedText,
                FileId = fileId
            };
            _context.Messages.Add(message);
            await _context.SaveChangesAsync();

            var messageInChat = new MessageUserInChat
            {
                IdMessage = message.Id,
                IdChat = chatId,
                IdUser = userId,
                DateAndTime = DateTime.Now,
                IsDeleted = false,
                IsRead = false,
                IsUpdate = false,
                IdMessagesReferred = referredMessageId
            };
            _context.MessageUserInChats.Add(messageInChat);
            await _context.SaveChangesAsync();

            var result = await _context.MessageUserInChats
                .Include(muc => muc.IdMessageNavigation)
                .Include(muc => muc.IdUserNavigation)
                .FirstOrDefaultAsync(muc => muc.IdMessage == message.Id && muc.IdChat == chatId && muc.IdUser == userId)
                ?? messageInChat;

            if (result.IdMessageNavigation != null && !string.IsNullOrEmpty(result.IdMessageNavigation.Data))
                result.IdMessageNavigation.Data = EncryptionHelper.SafeDecryptString(result.IdMessageNavigation.Data);

            return result;
        }

        public async Task<List<MessageUserInChat>> GetChatHistoryAsync(int chatId, int limit = 100)
        {
            var messages = await _context.MessageUserInChats
                .Include(muc => muc.IdMessageNavigation)
                .Include(muc => muc.IdUserNavigation)
                .Include(muc => muc.IdChatNavigation)
                    .ThenInclude(c => c.ChatType)
                .Where(muc => muc.IdChat == chatId)
                .OrderByDescending(muc => muc.DateAndTime)
                .Take(limit)
                .OrderBy(muc => muc.DateAndTime)
                .ToListAsync();

            foreach (var msg in messages)
            {
                if (msg.IdMessageNavigation != null && !string.IsNullOrEmpty(msg.IdMessageNavigation.Data))
                    msg.IdMessageNavigation.Data = EncryptionHelper.SafeDecryptString(msg.IdMessageNavigation.Data);
            }
            return messages;
        }

        public async Task<List<MessageUserInChat>> GetUnreadMessagesAsync(int userId, int chatId, int limit = 20)
        {
            var messages = await _context.MessageUserInChats
                .Where(muc => muc.IdChat == chatId && muc.IdUser != userId && !muc.IsRead)
                .Include(muc => muc.IdMessageNavigation)
                .Include(muc => muc.IdUserNavigation)
                .OrderByDescending(muc => muc.DateAndTime)
                .Take(limit)
                .OrderBy(muc => muc.DateAndTime)
                .ToListAsync();

            foreach (var msg in messages)
            {
                if (msg.IdMessageNavigation != null && !string.IsNullOrEmpty(msg.IdMessageNavigation.Data))
                    msg.IdMessageNavigation.Data = EncryptionHelper.SafeDecryptString(msg.IdMessageNavigation.Data);
            }
            return messages;
        }

        public async Task<MessageUserInChat?> UpdateMessageAsync(int messageId, int chatId, int userId, string newContent)
        {
            var messageEntry = await _context.MessageUserInChats
                .Include(m => m.IdMessageNavigation)
                .Include(m => m.IdUserNavigation)
                .FirstOrDefaultAsync(m => m.IdMessage == messageId && m.IdChat == chatId && m.IdUser == userId);

            if (messageEntry == null) return null;

            if (messageEntry.IdMessageNavigation != null)
            {
                messageEntry.IdMessageNavigation.Data = EncryptionHelper.EncryptString(newContent);
                messageEntry.IsUpdate = true;
                messageEntry.DateAndTime = DateTime.Now;
                await _context.SaveChangesAsync();

                messageEntry.IdMessageNavigation.Data = EncryptionHelper.SafeDecryptString(messageEntry.IdMessageNavigation.Data);
            }
            return messageEntry;
        }

        public async Task<MessageUserInChat?> GetMessageWithDetailsAsync(int messageId, int chatId)
        {
            var msg = await _context.MessageUserInChats
                .Include(m => m.IdMessageNavigation)
                .Include(m => m.IdUserNavigation)
                .FirstOrDefaultAsync(m => m.IdMessage == messageId && m.IdChat == chatId);

            if (msg != null && msg.IdMessageNavigation != null && !string.IsNullOrEmpty(msg.IdMessageNavigation.Data))
                msg.IdMessageNavigation.Data = EncryptionHelper.SafeDecryptString(msg.IdMessageNavigation.Data);

            return msg;
        }

        public async Task<List<MessageUserInChat>> GetMessagesWithDetailsAsync(List<int> messageIds)
        {
            var messages = await _context.MessageUserInChats
                .Include(m => m.IdMessageNavigation)
                .Include(m => m.IdUserNavigation)
                .Include(m => m.IdChatNavigation)
                .Where(m => messageIds.Contains(m.IdMessage))
                .ToListAsync();

            foreach (var msg in messages)
            {
                if (msg.IdMessageNavigation != null && !string.IsNullOrEmpty(msg.IdMessageNavigation.Data))
                    msg.IdMessageNavigation.Data = EncryptionHelper.SafeDecryptString(msg.IdMessageNavigation.Data);
            }
            return messages;
        }

        public async Task<List<MessageUserInChat>> MarkAllMessagesAsReadAsync(int chatId, int readerUserId)
        {
            var messages = await _context.MessageUserInChats
                .Where(muc => muc.IdChat == chatId && muc.IdUser != readerUserId && !muc.IsRead)
                .Include(muc => muc.IdMessageNavigation)
                .Include(muc => muc.IdUserNavigation)
                .Include(muc => muc.IdChatNavigation)
                .ToListAsync();

            foreach (var msg in messages)
            {
                msg.IsRead = true;
                if (msg.IdMessageNavigation != null && !string.IsNullOrEmpty(msg.IdMessageNavigation.Data))
                    msg.IdMessageNavigation.Data = EncryptionHelper.SafeDecryptString(msg.IdMessageNavigation.Data);
            }
            await _context.SaveChangesAsync();
            return messages;
        }

        private readonly LocalMessangerDbContext _context;
        public MessageService(LocalMessangerDbContext context) { _context = context; }

        public async Task<int> GetUnreadCountAsync(int userId, int chatId)
        {
            return await _context.MessageUserInChats
                .Where(muc => muc.IdChat == chatId && muc.IdUser != userId && !muc.IsRead)
                .CountAsync();
        }

        public async Task<MessageUserInChat?> MarkMessageAsReadAsync(int messageId, int readerUserId)
        {
            var entries = await _context.MessageUserInChats
                .Where(muc => muc.IdMessage == messageId)
                .ToListAsync();
            foreach (var entry in entries)
            {
                if (!entry.IsRead)
                {
                    entry.IsRead = true;
                }
            }
            if (entries.Count > 0)
                await _context.SaveChangesAsync();

            return await _context.MessageUserInChats
                .Include(muc => muc.IdMessageNavigation)
                .Include(muc => muc.IdUserNavigation)
                .FirstOrDefaultAsync(muc => muc.IdMessage == messageId);
        }
    }
}