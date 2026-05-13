using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using SmartRent.Services.Interfaces;
using SmartRent.Data.Interface;
using SmartRent.Data;
using SmartRent.Models;
using SmartRent.DTOs.Common;
using SmartRent.Hubs;
using SmartRent.DTOs;

namespace SmartRent.Services.Implementations
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _repository;
        private readonly IHubContext<NotificationHub> _hubContext;
        private readonly AppDbContext _db;

        public NotificationService(
            INotificationRepository repository,
            IHubContext<NotificationHub> hubContext,
            AppDbContext db)
        {
            _repository = repository;
            _hubContext = hubContext;
            _db = db;
        }

        public async Task SendNotificationAsync(Guid userId, string title, string message, NotificationType type, Guid? relatedId = null)
        {
            var notification = new Notification
            {
                NotificationId = Guid.NewGuid(),
                UserId = userId,
                Title = title,
                Message = message,
                Type = type,
                RelatedEntityId = relatedId,
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(notification);

            // Push to the specific user via SignalR
            await _hubContext.Clients.User(userId.ToString())
                .SendAsync("ReceiveNotification", new
                {
                    id = notification.NotificationId,
                    title = notification.Title,
                    message = notification.Message,
                    type = notification.Type.ToString(),
                    relatedId = notification.RelatedEntityId,
                    createdAt = notification.CreatedAt
                });
        }

        // ── Real-time ticket count broadcast ──────────────────────────────────
        // Sends "TicketUpdated" to ALL connected clients (authenticated or not
        // depending on your Hub's [Authorize] policy — see note below).
        // The frontend listens to this event and updates availableTickets in-place.
        //
        // NOTE: NotificationHub is [Authorize], so only authenticated clients
        // are connected. That's fine — participants are always logged in to buy.
        // If you ever need unauthenticated users to see live counts, move the
        // broadcast to a separate anonymous hub or use Clients.All on a public hub.
        public async Task BroadcastTicketUpdateAsync(Guid eventId, int availableTickets)
        {
            await _hubContext.Clients.All
                .SendAsync("TicketUpdated", new
                {
                    eventId = eventId,
                    availableTickets = availableTickets
                });
        }

        public async Task NotifyParticipantsOfUpdateAsync(Guid eventId, string eventTitle)
        {
            // Placeholder — implement if you need to push event-edit alerts
            await Task.CompletedTask;
        }

        public async Task<IEnumerable<NotificationResponseDto>> GetUserNotificationsAsync(Guid userId)
        {
            var notifications = await _db.Notifications
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .Take(50)
                .ToListAsync();

            return notifications.Select(n => new NotificationResponseDto
            {
                Id = n.NotificationId,
                Title = n.Title,
                Message = n.Message,
                Type = n.Type.ToString(),
                IsRead = n.IsRead,
                RelatedId = n.RelatedEntityId,
                CreatedAt = n.CreatedAt
            });
        }

        public async Task<ServiceResult<int>> GetUnreadCountAsync(Guid userId)
        {
            var count = await _db.Notifications.CountAsync(n => n.UserId == userId && !n.IsRead);
            return ServiceResult<int>.Ok(count);
        }

        public async Task MarkAsReadAsync(Guid notificationId) =>
            await _repository.MarkAsReadAsync(notificationId);

        public async Task MarkAllAsReadAsync(Guid userId)
        {
            await _db.Notifications
                .Where(n => n.UserId == userId && !n.IsRead)
                .ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true));
        }
    }
}