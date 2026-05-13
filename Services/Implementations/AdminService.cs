using Microsoft.EntityFrameworkCore;
using SmartRent.Data;
using SmartRent.DTOs;
using SmartRent.DTOs.adminDtos;
using SmartRent.DTOs.Event;
using SmartRent.Models;
using SmartRent.Services.Interfaces;

namespace SmartRent.Services.Implementations
{
    public class AdminService : IAdminService
    {
        private readonly AppDbContext _db;
        private readonly INotificationService _notif;

        public AdminService(AppDbContext db, INotificationService notif)
        {
            _db = db;
            _notif = notif;
        }

        public async Task<ServiceResult> ApproveOrganizerAsync(Guid organizerId, Guid adminId)
        {
            var org = await _db.Organizers.Include(o => o.User).FirstOrDefaultAsync(o => o.UserId == organizerId);
            if (org == null) return ServiceResult.Fail("Organizer not found.");
            if (org.IsApproved) return ServiceResult.Fail("Already approved.");

            org.IsApproved = true;
            org.ApprovedAt = DateTime.UtcNow;
            org.ApprovedByAdminId = adminId;
            await _db.SaveChangesAsync();

            await _notif.SendNotificationAsync(
                organizerId, 
                "Account Approved",
                "Your organizer account has been approved. You can now create events.",
                NotificationType.OrganizerApproved, 
                organizerId
            );

            return ServiceResult.Ok("Organizer approved successfully.");
        }

        public async Task<ServiceResult> RejectOrganizerAsync(Guid organizerId, Guid adminId, string reason)
        {
            var org = await _db.Organizers.Include(o => o.User).FirstOrDefaultAsync(o => o.UserId == organizerId);
            if (org == null) return ServiceResult.Fail("Organizer not found.");

            org.IsApproved = false;
            await _db.SaveChangesAsync();

            await _notif.SendNotificationAsync(
                organizerId, 
                "Account Rejected",
                $"Your organizer account application was rejected. Reason: {reason}",
                NotificationType.Information, 
                organizerId
            );

            return ServiceResult.Ok("Organizer rejected.");
        }

        public async Task<ServiceResult> ApproveEventAsync(Guid eventId, Guid adminId)
        {
            var ev = await _db.Events.Include(e => e.Organizer).FirstOrDefaultAsync(e => e.EventId == eventId);
            if (ev == null) return ServiceResult.Fail("Event not found.");
            if (ev.Status != EventStatus.PendingApproval) return ServiceResult.Fail("Event is not pending approval.");

            ev.Status = EventStatus.Approved;
            ev.IsPublished = true;
            ev.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            await _notif.SendNotificationAsync(
                ev.OrganizerId, 
                "Event Approved!",
                $"Your event '{ev.Title}' has been approved and is now live for ticket sales.",
                NotificationType.EventApproved, 
                eventId
            );

            return ServiceResult.Ok("Event approved.");
        }

        public async Task<ServiceResult> RejectEventAsync(Guid eventId, Guid adminId, string reason)
        {
            var ev = await _db.Events.FirstOrDefaultAsync(e => e.EventId == eventId);
            if (ev == null) return ServiceResult.Fail("Event not found.");

            ev.Status = EventStatus.Rejected;
            ev.RejectionReason = reason;
            ev.IsPublished = false;
            ev.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            await _notif.SendNotificationAsync(
                ev.OrganizerId, 
                "Event Rejected",
                $"Your event '{ev.Title}' was rejected. Reason: {reason}",
                NotificationType.EventRejected, 
                eventId
            );

            return ServiceResult.Ok("Event rejected.");
        }

        public async Task<ServiceResult> BlockUserAsync(Guid userId, Guid adminId, string reason)
        {
            var user = await _db.Users.FindAsync(userId);
            if (user == null) return ServiceResult.Fail("User not found.");
            if (user.IsBlocked) return ServiceResult.Fail("User is already blocked.");
            if (user.Role == UserRole.Admin) return ServiceResult.Fail("Cannot block an Admin.");

            user.IsBlocked = true;
            user.BlockedAt = DateTime.UtcNow;
            user.BlockedReason = reason;
            user.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return ServiceResult.Ok("User blocked.");
        }

        public async Task<ServiceResult> UnblockUserAsync(Guid userId, Guid adminId)
        {
            var user = await _db.Users.FindAsync(userId);
            if (user == null) return ServiceResult.Fail("User not found.");
            if (!user.IsBlocked) return ServiceResult.Fail("User is not blocked.");

            user.IsBlocked = false;
            user.BlockedAt = null;
            user.BlockedReason = null;
            user.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return ServiceResult.Ok("User unblocked.");
        }

        public async Task<ServiceResult> DeleteUserAsync(Guid userId, Guid adminId)
        {
            var user = await _db.Users.FindAsync(userId);
            if (user == null) return ServiceResult.Fail("User not found.");
            if (user.Role == UserRole.Admin) return ServiceResult.Fail("Cannot delete an Admin.");

            _db.Users.Remove(user);
            await _db.SaveChangesAsync();
            return ServiceResult.Ok("User deleted.");
        }

        public async Task<ServiceResult<OrganizerDetailsDto>> ViewOrganizerDetailsAsync(Guid organizerId)
        {
            var org = await _db.Organizers
                .Include(o => o.User)
                .Include(o => o.Events)
                .FirstOrDefaultAsync(o => o.UserId == organizerId);

            if (org == null) return ServiceResult<OrganizerDetailsDto>.Fail("Organizer not found.");

            return ServiceResult<OrganizerDetailsDto>.Ok(new OrganizerDetailsDto
            {
                UserId = org.UserId,
                Email = org.User.Email,
                FullName = $"{org.User.FirstName} {org.User.LastName}",
                OrganizationName = org.OrganizationName,
                Bio = org.Bio,
                WebsiteUrl = org.WebsiteUrl,
                IsApproved = org.IsApproved,
                ApprovedAt = org.ApprovedAt,
                IsBlocked = org.User.IsBlocked,
                BlockedReason = org.User.BlockedReason,
                TotalEvents = org.Events.Count,
                CreatedAt = org.User.CreatedAt,
            });
        }

        public async Task<ServiceResult<ParticipantDetailsDto>> ViewParticipantDetailsAsync(Guid participantId)
        {
            var p = await _db.Participants
                .Include(p => p.User)
                .Include(p => p.Tickets)
                .FirstOrDefaultAsync(p => p.UserId == participantId);

            if (p == null) return ServiceResult<ParticipantDetailsDto>.Fail("Participant not found.");

            return ServiceResult<ParticipantDetailsDto>.Ok(new ParticipantDetailsDto
            {
                UserId = p.UserId,
                Email = p.User.Email,
                FullName = $"{p.User.FirstName} {p.User.LastName}",
                PhoneNumber = p.User.PhoneNumber,
                DateOfBirth = p.DateOfBirth,
                IsBlocked = p.User.IsBlocked,
                BlockedReason = p.User.BlockedReason,
                TotalTickets = p.Tickets.Count,
                CreatedAt = p.User.CreatedAt,
            });
        }

        public async Task<ServiceResult<PagedResult<UserSummaryDto>>> GetAllUsersAsync(int page, int pageSize)
        {
            var query = _db.Users.OrderByDescending(u => u.CreatedAt);
            var total = await query.CountAsync();
            var items = await query.Skip((page - 1) * pageSize).Take(pageSize)
                .Select(u => new UserSummaryDto
                {
                    UserId = u.UserId,
                    Email = u.Email,
                    FullName = $"{u.FirstName} {u.LastName}",
                    Role = u.Role.ToString(),
                    IsActive = u.IsActive,
                    IsBlocked = u.IsBlocked,
                    CreatedAt = u.CreatedAt,
                }).ToListAsync();

            return ServiceResult<PagedResult<UserSummaryDto>>.Ok(new PagedResult<UserSummaryDto>
            {
                Items = items,
                TotalCount = total,
                Page = page,
                PageSize = pageSize
            });
        }

        public async Task<ServiceResult<PagedResult<EventResponseDto>>> GetAllEventsAsync(int page, int pageSize)
        {
            var query = _db.Events.Include(e => e.Category).Include(e => e.Organizer).ThenInclude(o => o.User)
                .OrderByDescending(e => e.CreatedAt);
            return await PaginateEventsAsync(query, page, pageSize);
        }

        public async Task<ServiceResult<PagedResult<EventResponseDto>>> GetPendingEventsAsync(int page, int pageSize)
        {
            var query = _db.Events.Include(e => e.Category).Include(e => e.Organizer).ThenInclude(o => o.User)
                .Where(e => e.Status == EventStatus.PendingApproval).OrderBy(e => e.CreatedAt);
            return await PaginateEventsAsync(query, page, pageSize);
        }

        public async Task<ServiceResult<PagedResult<OrganizerDetailsDto>>> GetPendingOrganizersAsync(int page, int pageSize)
        {
            var query = _db.Organizers.Include(o => o.User).Include(o => o.Events)
                .Where(o => !o.IsApproved).OrderBy(o => o.User.CreatedAt);
            var total = await query.CountAsync();
            var items = await query.Skip((page - 1) * pageSize).Take(pageSize)
                .Select(o => new OrganizerDetailsDto
                {
                    UserId = o.UserId,
                    Email = o.User.Email,
                    FullName = $"{o.User.FirstName} {o.User.LastName}",
                    OrganizationName = o.OrganizationName,
                    Bio = o.Bio,
                    IsApproved = o.IsApproved,
                    IsBlocked = o.User.IsBlocked,
                    TotalEvents = o.Events.Count,
                    CreatedAt = o.User.CreatedAt,
                }).ToListAsync();

            return ServiceResult<PagedResult<OrganizerDetailsDto>>.Ok(new PagedResult<OrganizerDetailsDto>
            {
                Items = items,
                TotalCount = total,
                Page = page,
                PageSize = pageSize
            });
        }


        public async Task<ServiceResult<AdminStatsDto>> GetStatsAsync()
        {
            var totalUsers = await _db.Users.CountAsync();
            var activeEvents = await _db.Events.CountAsync(e => e.Status == EventStatus.Approved && e.IsPublished);
            var pendingOrgs = await _db.Organizers.CountAsync(o => !o.IsApproved);
            var pendingEvts = await _db.Events.CountAsync(e => e.Status == EventStatus.PendingApproval);
            var totalRevenue = await _db.Tickets
                .Where(t => t.Status != TicketStatus.Cancelled)
                .SumAsync(t => (decimal?)t.Price) ?? 0;

            return ServiceResult<AdminStatsDto>.Ok(new AdminStatsDto
            {
                TotalUsers = totalUsers,
                ActiveEvents = activeEvents,
                PendingApprovals = pendingOrgs + pendingEvts,
                TotalRevenue = totalRevenue,
            });
        }
        private async Task<ServiceResult<PagedResult<EventResponseDto>>> PaginateEventsAsync(
            IQueryable<Event> query, int page, int pageSize)
        {
            var total = await query.CountAsync();
            var items = await query.Skip((page - 1) * pageSize).Take(pageSize)
                .Select(e => MapEventToDto(e)).ToListAsync();
            return ServiceResult<PagedResult<EventResponseDto>>.Ok(new PagedResult<EventResponseDto>
            {
                Items = items,
                TotalCount = total,
                Page = page,
                PageSize = pageSize
            });
        }

        private static EventResponseDto MapEventToDto(Event e) => new()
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
            CategoryName = e.Category.Name,
            CategoryId = e.CategoryId,
            OrganizerName = e.Organizer.OrganizationName,
            OrganizerId = e.OrganizerId,
        };

    }

}



