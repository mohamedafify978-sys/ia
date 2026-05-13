using Microsoft.EntityFrameworkCore;
using SmartRent.Data;
using SmartRent.DTOs;
using SmartRent.DTOs.Review;
using SmartRent.Models;
using SmartRent.Services.Interfaces;

namespace SmartRent.Services.Implementations
{
    public class ReviewService : IReviewService
    {
        private readonly AppDbContext _db;
        private readonly INotificationService _notif;
        public ReviewService(AppDbContext db, INotificationService notif)
        {
            _db = db;
            _notif = notif;
        }

        public async Task<ServiceResult<ReviewResponseDto>> CreateAsync(CreateReviewDto dto, Guid participantId)
        {
            if (dto.Rating < 1 || dto.Rating > 5)
                return ServiceResult<ReviewResponseDto>.Fail("Rating must be between 1 and 5.");
                
            // Must have a valid ticket for this event
            var ticket = await _db.Tickets
            .Include(t => t.Event)
            .FirstOrDefaultAsync(t =>
                t.ParticipantId == participantId &&
                t.EventId == dto.EventId &&
                t.Status != TicketStatus.Cancelled);
            if (ticket == null)
                return ServiceResult<ReviewResponseDto>.Fail("You must have a valid ticket to review this event.");

            var exists = await _db.Reviews.AnyAsync(r => r.ParticipantId == participantId && r.EventId == dto.EventId);
            if (exists) return ServiceResult<ReviewResponseDto>.Fail("You already reviewed this event.");

            var review = new Review
            {
                EventId = dto.EventId,
                ParticipantId = participantId,
                TicketId = ticket.TicketId,
                Rating = dto.Rating,
                Comment = dto.Comment,
                IsVerified = true,
            };
            _db.Reviews.Add(review);
            await _db.SaveChangesAsync();

            await _notif.SendNotificationAsync(
                ticket.Event.OrganizerId,
                "New Event Review!",
                $"Someone left a {dto.Rating}-star review for '{ticket.Event.Title}'.",
                NotificationType.NewReview,
                review.EventId
            );

            return await BuildResponseAsync(review);
        }

        public async Task<ServiceResult<ReviewResponseDto>> UpdateAsync(Guid reviewId, UpdateReviewDto dto, Guid participantId)
        {
            var review = await _db.Reviews.FirstOrDefaultAsync(r => r.ReviewId == reviewId && r.ParticipantId == participantId);
            if (review == null) return ServiceResult<ReviewResponseDto>.Fail("Review not found.");

            review.Rating = dto.Rating;
            review.Comment = dto.Comment;
            review.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return await BuildResponseAsync(review);
        }

        public async Task<ServiceResult> DeleteAsync(Guid reviewId, Guid participantId)
        {
            var review = await _db.Reviews.FirstOrDefaultAsync(r => r.ReviewId == reviewId && r.ParticipantId == participantId);
            if (review == null) return ServiceResult.Fail("Review not found.");
            _db.Reviews.Remove(review);
            await _db.SaveChangesAsync();
            return ServiceResult.Ok("Review deleted.");
        }

        public async Task<ServiceResult<List<ReviewResponseDto>>> GetByEventAsync(Guid eventId)
        {
            var reviews = await _db.Reviews
                .Include(r => r.Participant).ThenInclude(p => p.User)
                .Include(r => r.Event)
                .Where(r => r.EventId == eventId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            var dtos = reviews.Select(r => new ReviewResponseDto
            {
                ReviewId = r.ReviewId,
                EventId = r.EventId,
                EventTitle = r.Event.Title,
                ParticipantName = $"{r.Participant.User.FirstName} {r.Participant.User.LastName}",
                Rating = r.Rating,
                Comment = r.Comment,
                IsVerified = r.IsVerified,
                CreatedAt = r.CreatedAt,
            }).ToList();

            return ServiceResult<List<ReviewResponseDto>>.Ok(dtos);
        }

        private async Task<ServiceResult<ReviewResponseDto>> BuildResponseAsync(Review review)
        {
            await _db.Entry(review).Reference(r => r.Event).LoadAsync();
            await _db.Entry(review).Reference(r => r.Participant).LoadAsync();
            await _db.Entry(review.Participant).Reference(p => p.User).LoadAsync();

            return ServiceResult<ReviewResponseDto>.Ok(new ReviewResponseDto
            {
                ReviewId = review.ReviewId,
                EventId = review.EventId,
                EventTitle = review.Event.Title,
                ParticipantName = $"{review.Participant.User.FirstName} {review.Participant.User.LastName}",
                Rating = review.Rating,
                Comment = review.Comment,
                IsVerified = review.IsVerified,
                CreatedAt = review.CreatedAt,
            });
        }
    }

}
