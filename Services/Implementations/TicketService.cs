using Microsoft.EntityFrameworkCore;
using SmartRent.Data;
using SmartRent.DTOs;
using SmartRent.DTOs.Ticket;
using SmartRent.Models;
using SmartRent.Services.Interfaces;
using SmartRent.DTOs.Common;

namespace SmartRent.Services.Implementations
{
    public class TicketService : ITicketService
    {
        private readonly AppDbContext _db;
        private readonly INotificationService _notif;

        public TicketService(AppDbContext db, INotificationService notif)
        {
            _db = db;
            _notif = notif;
        }

        public async Task<ServiceResult<TicketResponseDto>> PurchaseAsync(PurchaseTicketDto dto, Guid participantId)
        {
            var ev = await _db.Events.FirstOrDefaultAsync(e => e.EventId == dto.EventId);
            if (ev == null) return ServiceResult<TicketResponseDto>.Fail("Event not found.");
            if (ev.Status != EventStatus.Approved) return ServiceResult<TicketResponseDto>.Fail("Event is not available.");
            if (ev.AvailableTickets <= 0) return ServiceResult<TicketResponseDto>.Fail("No tickets available.");

            if (!Enum.TryParse<TicketType>(dto.TicketType, out var ticketType))
                return ServiceResult<TicketResponseDto>.Fail("Invalid ticket type.");

            var qrToken = Guid.NewGuid().ToString("N").ToUpper();

            var ticket = new Ticket
            {
                EventId = dto.EventId,
                ParticipantId = participantId,
                TicketType = ticketType,
                Price = ev.TicketPrice,
                QrCodeData = qrToken,
                Status = TicketStatus.Active,
                PaymentTransactionId = Guid.NewGuid().ToString("N"),
            };

            ev.AvailableTickets--;
            _db.Tickets.Add(ticket);
            await _db.SaveChangesAsync();

            // ── Notifications ─────────────────────────────────────────────────
            await _notif.SendNotificationAsync(
                participantId,
                "Ticket Confirmed!",
                $"You have successfully purchased a ticket for '{ev.Title}'.",
                NotificationType.TicketPurchased,
                ticket.TicketId
            );

            await _notif.SendNotificationAsync(
                ev.OrganizerId,
                "New Ticket Sale!",
                $"A new ticket has been sold for your event '{ev.Title}'.",
                NotificationType.Information,
                ev.EventId
            );

            // ── Real-time ticket count broadcast ──────────────────────────────
            // Sends updated availableTickets to ALL connected clients so any open
            // EventDetails page updates immediately without a refresh.
            await _notif.BroadcastTicketUpdateAsync(ev.EventId, ev.AvailableTickets);

            return ServiceResult<TicketResponseDto>.Ok(MapToDto(ticket, ev));
        }

        public async Task<ServiceResult<List<TicketResponseDto>>> GetMyTicketsAsync(Guid participantId)
        {
            var tickets = await _db.Tickets
                .Include(t => t.Event)
                .Where(t => t.ParticipantId == participantId)
                .OrderByDescending(t => t.PurchasedAt)
                .ToListAsync();

            return ServiceResult<List<TicketResponseDto>>.Ok(
                tickets.Select(t => MapToDto(t, t.Event)).ToList());
        }

        public async Task<ServiceResult<TicketResponseDto>> GetByIdAsync(Guid ticketId, Guid participantId)
        {
            var ticket = await _db.Tickets.Include(t => t.Event)
                .FirstOrDefaultAsync(t => t.TicketId == ticketId && t.ParticipantId == participantId);
            if (ticket == null) return ServiceResult<TicketResponseDto>.Fail("Ticket not found.");
            return ServiceResult<TicketResponseDto>.Ok(MapToDto(ticket, ticket.Event));
        }

        public async Task<ServiceResult> CancelAsync(Guid ticketId, Guid participantId)
        {
            var ticket = await _db.Tickets.Include(t => t.Event)
                .FirstOrDefaultAsync(t => t.TicketId == ticketId && t.ParticipantId == participantId);
            if (ticket == null) return ServiceResult.Fail("Ticket not found.");
            if (ticket.Status != TicketStatus.Active) return ServiceResult.Fail("Ticket cannot be cancelled.");

            ticket.Status = TicketStatus.Cancelled;
            ticket.Event.AvailableTickets++;
            await _db.SaveChangesAsync();

            // ── Notification ──────────────────────────────────────────────────
            await _notif.SendNotificationAsync(
                participantId,
                "Ticket Cancelled",
                $"Your ticket for '{ticket.Event.Title}' has been cancelled and refunded.",
                NotificationType.Information
            );

            // ── Real-time ticket count broadcast ──────────────────────────────
            await _notif.BroadcastTicketUpdateAsync(ticket.Event.EventId, ticket.Event.AvailableTickets);

            return ServiceResult.Ok("Ticket cancelled.");
        }

        public async Task<ServiceResult<TicketResponseDto>> ValidateQrAsync(string qrCode, Guid organizerId)
        {
            var ticket = await _db.Tickets.Include(t => t.Event)
                .FirstOrDefaultAsync(t => t.QrCodeData == qrCode);
            if (ticket == null) return ServiceResult<TicketResponseDto>.Fail("Invalid QR code.");
            if (ticket.Event.OrganizerId != organizerId) return ServiceResult<TicketResponseDto>.Fail("Unauthorized.");
            if (ticket.Status != TicketStatus.Active) return ServiceResult<TicketResponseDto>.Fail($"Ticket is {ticket.Status}.");

            ticket.Status = TicketStatus.CheckedIn;
            ticket.CheckedInAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            await _notif.SendNotificationAsync(
                ticket.ParticipantId,
                "Welcome to the Event!",
                $"You have been successfully checked into '{ticket.Event.Title}'. Enjoy!",
                NotificationType.Information
            );

            return ServiceResult<TicketResponseDto>.Ok(MapToDto(ticket, ticket.Event));
        }

        private static TicketResponseDto MapToDto(Ticket t, Event ev) => new()
        {
            TicketId = t.TicketId,
            EventId = t.EventId,
            EventTitle = ev.Title,
            EventLocation = ev.Location,
            EventStartDate = ev.StartDate,
            TicketType = t.TicketType.ToString(),
            Price = t.Price,
            QrCodeData = t.QrCodeData,
            QrCodeImageUrl = t.QrCodeImageUrl,
            Status = t.Status.ToString(),
            PurchasedAt = t.PurchasedAt,
            CheckedInAt = t.CheckedInAt,
            PaymentTransactionId = t.PaymentTransactionId,
        };
    }
}