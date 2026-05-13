using Microsoft.EntityFrameworkCore;
using SmartRent.Data;
using SmartRent.DTOs;
using SmartRent.DTOs.Event;
using SmartRent.Models;
using SmartRent.Services.Interfaces;

namespace SmartRent.Services.Implementations
{
    public class FavoriteService : IFavoriteService
    {
        private readonly AppDbContext _db;
        private readonly INotificationService _notif;
        public FavoriteService(AppDbContext db, INotificationService notif) 
        {
            _db = db;
            _notif = notif;
        }

        public async Task<ServiceResult<Favorite>> AddAsync(Guid eventId, Guid participantId)
        {
            if (await _db.Favorites.AnyAsync(f => f.ParticipantId == participantId && f.EventId == eventId))
                return ServiceResult<Favorite>.Fail("Already in favorites.");

            var ev = await _db.Events.Include(e => e.Organizer).FirstOrDefaultAsync(e => e.EventId == eventId);
            if (ev == null) return ServiceResult<Favorite>.Fail("Event not found.");

            var fav = new Favorite { ParticipantId = participantId, EventId = eventId };
            _db.Favorites.Add(fav);
            await _db.SaveChangesAsync();

            await _notif.SendNotificationAsync(
                participantId,
                "Added to Favorites",
                $"You've saved '{ev.Title}' to your favorites list.",
                NotificationType.Information,
                ev.EventId
            );

            await _notif.SendNotificationAsync(
                ev.OrganizerId,
                "New Fan!",
                $"Someone added your event '{ev.Title}' to their favorites.",
                NotificationType.Information,
                ev.EventId
            );
            return ServiceResult<Favorite>.Ok(fav);
        }

        public async Task<ServiceResult> RemoveAsync(Guid eventId, Guid participantId)
        {
            var fav = await _db.Favorites.FirstOrDefaultAsync(f => f.ParticipantId == participantId && f.EventId == eventId);
            if (fav == null) return ServiceResult.Fail("Not in favorites.");
            _db.Favorites.Remove(fav);
            await _db.SaveChangesAsync();
            return ServiceResult.Ok("Removed from favorites.");
        }

        public async Task<ServiceResult<List<EventResponseDto>>> GetMyFavoritesAsync(Guid participantId)
        {
            var events = await _db.Favorites
                .Include(f => f.Event).ThenInclude(e => e.Category)
                .Include(f => f.Event).ThenInclude(e => e.Organizer)
                .Where(f => f.ParticipantId == participantId)
                .OrderByDescending(f => f.AddedAt)
                .Select(f => new EventResponseDto
                {
                    EventId = f.Event.EventId,
                    Title = f.Event.Title,
                    Location = f.Event.Location,
                    StartDate = f.Event.StartDate,
                    EndDate = f.Event.EndDate,
                    TicketPrice = f.Event.TicketPrice,
                    AvailableTickets = f.Event.AvailableTickets,
                    Status = f.Event.Status.ToString(),
                    ThumbnailUrl = f.Event.ThumbnailUrl,
                    CategoryName = f.Event.Category.Name,
                    OrganizerName = f.Event.Organizer.OrganizationName,
                }).ToListAsync();

            return ServiceResult<List<EventResponseDto>>.Ok(events);
        }
    }
}
