using Microsoft.EntityFrameworkCore;
using SmartRent.Data;
using SmartRent.DTOs;
using SmartRent.DTOs.Event;
using SmartRent.Models;
using SmartRent.Services.Interfaces;

namespace SmartRent.Services.Implementations
{
    public class EventService : IEventService
    {
        private readonly AppDbContext _db;
        private readonly IFileUploadService _files;
        private readonly INotificationService _notif;

        public EventService(AppDbContext db, IFileUploadService files, INotificationService notif)
        {
            _db = db;
            _files = files;
            _notif = notif;
        }

        public async Task<ServiceResult<EventResponseDto>> GetByIdAsync(Guid eventId)
        {
            var ev = await _db.Events
                .Include(e => e.Category)
                .Include(e => e.Organizer).ThenInclude(o => o.User)
                .Include(e => e.Reviews)
                .Include(e => e.Attachments)
                .FirstOrDefaultAsync(e => e.EventId == eventId);

            if (ev == null) return ServiceResult<EventResponseDto>.Fail("Event not found.");
            return ServiceResult<EventResponseDto>.Ok(MapToDto(ev));
        }

        public async Task<ServiceResult<PagedResult<EventResponseDto>>> GetPublishedAsync(
            int page, int pageSize, Guid? categoryId, string? search, DateOnly? date = null, string? location = null)
        {
            var query = _db.Events
                .Include(e => e.Category)
                .Include(e => e.Organizer).ThenInclude(o => o.User)
                .Where(e => e.IsPublished && e.Status == EventStatus.Approved)
                .AsQueryable();

            if (categoryId.HasValue) query = query.Where(e => e.CategoryId == categoryId);
            if (!string.IsNullOrEmpty(search))
                query = query.Where(e => e.Title.Contains(search) || e.Location.Contains(search) || (e.VenueName != null && e.VenueName.Contains(search)));
            if (!string.IsNullOrEmpty(location))
                query = query.Where(e => e.Location.Contains(location) || (e.VenueName != null && e.VenueName.Contains(location)));
            if (date.HasValue)
            {
                var start = date.Value.ToDateTime(TimeOnly.MinValue);
                var end   = date.Value.ToDateTime(TimeOnly.MaxValue);
                query = query.Where(e => e.StartDate <= end && e.EndDate >= start);
            }

            var total = await query.CountAsync();
            var items = await query.OrderBy(e => e.StartDate)
                .Skip((page - 1) * pageSize).Take(pageSize)
                .Select(e => MapToDto(e)).ToListAsync();

            return ServiceResult<PagedResult<EventResponseDto>>.Ok(new PagedResult<EventResponseDto>
            {
                Items = items,
                TotalCount = total,
                Page = page,
                PageSize = pageSize
            });
        }

        public async Task<ServiceResult<PagedResult<EventResponseDto>>> GetMyEventsAsync(
            Guid organizerId, int page, int pageSize)
        {
            var query = _db.Events
                .Include(e => e.Category)
                .Include(e => e.Organizer).ThenInclude(o => o.User)
                .Where(e => e.OrganizerId == organizerId)
                .OrderByDescending(e => e.CreatedAt);

            var total = await query.CountAsync();
            var items = await query.Skip((page - 1) * pageSize).Take(pageSize)
                .Select(e => MapToDto(e)).ToListAsync();

            return ServiceResult<PagedResult<EventResponseDto>>.Ok(new PagedResult<EventResponseDto>
            {
                Items = items,
                TotalCount = total,
                Page = page,
                PageSize = pageSize
            });
        }

        public async Task<ServiceResult<EventResponseDto>> CreateAsync(CreateEventDto dto, Guid organizerId)
        {
            var org = await _db.Organizers.FindAsync(organizerId);
            if (org == null)
                return ServiceResult<EventResponseDto>.Fail("Organizer profile not found.");
            if (!org.IsApproved)
                return ServiceResult<EventResponseDto>.Fail("Your organizer account must be approved by an admin before you can create events.");

            var ev = new Event
            {
                OrganizerId = organizerId,
                CategoryId = dto.CategoryId,
                Title = dto.Title,
                Description = dto.Description,
                Location = dto.Location,
                VenueName = dto.VenueName,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                MaxCapacity = dto.MaxCapacity,
                AvailableTickets = dto.MaxCapacity,
                TicketPrice = dto.TicketPrice,
                Status = EventStatus.PendingApproval,
            };
            _db.Events.Add(ev);
            await _db.SaveChangesAsync();

            await _notif.SendNotificationAsync(
                organizerId,
                "Event Submitted",
                $"Your event '{ev.Title}' has been submitted for approval. You will be notified once it's live.",
                NotificationType.Information,
                ev.EventId
            );

            return await GetByIdAsync(ev.EventId);
        }

        public async Task<ServiceResult<EventResponseDto>> UpdateAsync(Guid eventId, UpdateEventDto dto, Guid organizerId)
        {
            var ev = await _db.Events.FirstOrDefaultAsync(e => e.EventId == eventId && e.OrganizerId == organizerId);
            if (ev == null) return ServiceResult<EventResponseDto>.Fail("Event not found.");
            // Allow editing approved events — will reset to PendingApproval for re-review

            if (dto.CategoryId.HasValue) ev.CategoryId = dto.CategoryId.Value;
            if (dto.Title != null) ev.Title = dto.Title;
            if (dto.Description != null) ev.Description = dto.Description;
            if (dto.Location != null) ev.Location = dto.Location;
            if (dto.VenueName != null) ev.VenueName = dto.VenueName;
            if (dto.StartDate.HasValue) ev.StartDate = dto.StartDate.Value;
            if (dto.EndDate.HasValue) ev.EndDate = dto.EndDate.Value;
            if (dto.MaxCapacity.HasValue) ev.MaxCapacity = dto.MaxCapacity.Value;
            if (dto.TicketPrice.HasValue) ev.TicketPrice = dto.TicketPrice.Value;
            ev.UpdatedAt = DateTime.UtcNow;

            // If event was approved, reset to PendingApproval so admin re-reviews
            bool wasApproved = ev.Status == EventStatus.Approved;
            if (wasApproved)
            {
                ev.Status = EventStatus.PendingApproval;
                ev.IsPublished = false;
            }

            await _db.SaveChangesAsync();

            var notifMsg = wasApproved
                ? $"Your event '{ev.Title}' has been updated and re-submitted for admin approval."
                : $"Changes to your event '{ev.Title}' have been saved.";

            // Notify organizer
            await _notif.SendNotificationAsync(
                organizerId,
                "Event Updated",
                notifMsg,
                NotificationType.Information,
                ev.EventId
            );

            // Notify all ticket holders about the update
            var ticketHolders = await _db.Tickets
                .Where(t => t.EventId == eventId && t.Status != TicketStatus.Cancelled)
                .Select(t => t.ParticipantId)
                .Distinct()
                .ToListAsync();

            foreach (var participantId in ticketHolders)
            {
                await _notif.SendNotificationAsync(
                    participantId,
                    "Event Updated",
                    $"The event '{ev.Title}' you have a ticket for has been updated by the organizer. Please check for any changes.",
                    NotificationType.EventReminder,
                    ev.EventId
                );
            }

            return await GetByIdAsync(eventId);
        }

        public async Task<ServiceResult> DeleteAsync(Guid eventId, Guid organizerId)
        {
            var ev = await _db.Events.FirstOrDefaultAsync(e => e.EventId == eventId && e.OrganizerId == organizerId);
            if (ev == null) return ServiceResult.Fail("Event not found.");

            _db.Events.Remove(ev);
            await _db.SaveChangesAsync();
            return ServiceResult.Ok("Event deleted.");
        }

        public async Task<ServiceResult<string>> UploadThumbnailAsync(Guid eventId, IFormFile file, Guid organizerId)
        {
            var ev = await _db.Events.FirstOrDefaultAsync(e => e.EventId == eventId && e.OrganizerId == organizerId);
            if (ev == null) return ServiceResult<string>.Fail("Event not found.");

            var url = await _files.UploadAsync(file, "thumbnails");
            ev.ThumbnailUrl = url;
            ev.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            await _notif.SendNotificationAsync(
                organizerId,
                "Thumbnail Uploaded",
                "Your event thumbnail has been updated successfully.",
                NotificationType.Information,
                ev.EventId
            );
            
            return ServiceResult<string>.Ok(url);
        }

        public async Task<ServiceResult<AttachmentResponseDto>> UploadAttachmentAsync(
            Guid eventId, IFormFile file, Guid organizerId)
        {
            var ev = await _db.Events.FirstOrDefaultAsync(e => e.EventId == eventId && e.OrganizerId == organizerId);
            if (ev == null) return ServiceResult<AttachmentResponseDto>.Fail("Event not found.");

            var url = await _files.UploadAsync(file, "attachments");
            var att = new Attachment
            {
                EventId = eventId,
                UploadedByOrganizerId = organizerId,
                FileName = file.FileName,
                FileUrl = url,
                FileType = file.ContentType,
                FileSizeKb = (int)(file.Length / 1024),
            };
            _db.Attachments.Add(att);
            await _db.SaveChangesAsync();

            return ServiceResult<AttachmentResponseDto>.Ok(new AttachmentResponseDto
            {
                AttachmentId = att.AttachmentId,
                FileName = att.FileName,
                FileUrl = att.FileUrl,
                FileType = att.FileType,
                FileSizeKb = att.FileSizeKb,
                UploadedAt = att.UploadedAt,
            });
        }

        public async Task<ServiceResult> DeleteAttachmentAsync(Guid attachmentId, Guid organizerId)
        {
            var att = await _db.Attachments.FirstOrDefaultAsync(
                a => a.AttachmentId == attachmentId && a.UploadedByOrganizerId == organizerId);
            if (att == null) return ServiceResult.Fail("Attachment not found.");

            await _files.DeleteAsync(att.FileUrl);
            _db.Attachments.Remove(att);
            await _db.SaveChangesAsync();
            return ServiceResult.Ok("Attachment deleted.");
        }

        public async Task<ServiceResult<AnalyticsDto>> GetAnalyticsAsync(Guid eventId, Guid organizerId)
        {
            var ev = await _db.Events
                .Include(e => e.Tickets)
                .Include(e => e.Reviews)
                .FirstOrDefaultAsync(e => e.EventId == eventId && e.OrganizerId == organizerId);

            if (ev == null) return ServiceResult<AnalyticsDto>.Fail("Event not found.");

            var soldTickets = ev.Tickets.Where(t => t.Status != TicketStatus.Cancelled).ToList();
            var checkedIn = soldTickets.Count(t => t.Status == TicketStatus.CheckedIn);
            var avgRating = ev.Reviews.Any() ? ev.Reviews.Average(r => r.Rating) : 0;

            return ServiceResult<AnalyticsDto>.Ok(new AnalyticsDto
            {
                EventId = ev.EventId,
                Title = ev.Title,
                TotalTicketsSold = soldTickets.Count,
                TotalRevenue = soldTickets.Sum(t => t.Price),
                AvailableTickets = ev.AvailableTickets,
                AverageRating = Math.Round(avgRating, 2),
                TotalReviews = ev.Reviews.Count,
                CheckInRate = soldTickets.Count > 0 ? Math.Round((double)checkedIn / soldTickets.Count * 100, 2) : 0,
            });
        }

        public async Task<ServiceResult<List<CategoryResponseDto>>> GetCategoriesAsync()
        {
            var cats = await _db.Categories.Where(c => c.IsActive).OrderBy(c => c.Name)
                .Select(c => new CategoryResponseDto
                {
                    CategoryId = c.CategoryId,
                    Name = c.Name,
                    Description = c.Description,
                    IconUrl = c.IconUrl,
                }).ToListAsync();
            return ServiceResult<List<CategoryResponseDto>>.Ok(cats);
        }

        private static EventResponseDto MapToDto(Event e) => new()
        {
            EventId = e.EventId,
            Title = e.Title,
            Description = e.Description,
            Location = e.Location,
            VenueName = e.VenueName,
            StartDate = e.StartDate,
            EndDate = e.EndDate,
            MaxCapacity = e.MaxCapacity,
            AvailableTickets = e.AvailableTickets,
            TicketPrice = e.TicketPrice,
            Status = e.Status.ToString(),
            IsPublished = e.IsPublished,
            ThumbnailUrl = e.ThumbnailUrl,
            RejectionReason = e.RejectionReason,
            CreatedAt = e.CreatedAt,
            CategoryName = e.Category?.Name ?? "",
            CategoryId = e.CategoryId,
            OrganizerName = e.Organizer?.OrganizationName ?? "",
            OrganizerId = e.OrganizerId,
            AverageRating = e.Reviews.Any() ? Math.Round(e.Reviews.Average(r => (double)r.Rating), 2) : 0,
            TotalReviews = e.Reviews?.Count ?? 0,
            Attachments = e.Attachments?.Select(a => new AttachmentResponseDto
            {
                AttachmentId = a.AttachmentId,
                FileName = a.FileName,
                FileUrl = a.FileUrl,
                FileType = a.FileType,
                FileSizeKb = a.FileSizeKb,
                UploadedAt = a.UploadedAt,
            }).ToList() ?? new(),
        };
    }
}
