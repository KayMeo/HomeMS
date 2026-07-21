using Microsoft.EntityFrameworkCore;
using HomeMS.Application.Interfaces;
using HomeMS.Domain.Entities;

namespace HomeMS.Application.Services
{
    public interface IChatService
    {
        Task<ChatMessage> SendMessageAsync(Guid senderId, Guid receiverId, string text);
        Task<List<ChatMessage>> GetChatHistoryAsync(Guid userA, Guid userB);
        Task<List<User>> GetContactListAsync(Guid userId);
    }

    public class ChatService : IChatService
    {
        private readonly IAppDbContext _context;

        public ChatService(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<ChatMessage> SendMessageAsync(Guid senderId, Guid receiverId, string text)
        {
            var msg = new ChatMessage
            {
                Id = Guid.NewGuid(),
                SenderId = senderId,
                ReceiverId = receiverId,
                MessageText = text,
                Timestamp = DateTime.UtcNow
            };

            _context.ChatMessages.Add(msg);
            await _context.SaveChangesAsync();
            return msg;
        }

        public async Task<List<ChatMessage>> GetChatHistoryAsync(Guid userA, Guid userB)
        {
            return await _context.ChatMessages
                .Where(cm => (cm.SenderId == userA && cm.ReceiverId == userB) ||
                             (cm.SenderId == userB && cm.ReceiverId == userA))
                .Include(cm => cm.Sender)
                .OrderBy(cm => cm.Timestamp) 
                .ToListAsync();
        }

        public async Task<List<User>> GetContactListAsync(Guid userId)
        {
            var tenantIds = await _context.Leases
                .Where(l => l.Property.OwnerId == userId)
                .Select(l => l.TenantId)
                .ToListAsync();

            var landlordIds = await _context.Leases
                .Where(l => l.TenantId == userId)
                .Select(l => l.Property.OwnerId)
                .ToListAsync();

            var contactIds = tenantIds.Concat(landlordIds).Distinct().ToList();

            return await _context.Users
                .Where(u => contactIds.Contains(u.Id))
                .ToListAsync();
        }
    }
}