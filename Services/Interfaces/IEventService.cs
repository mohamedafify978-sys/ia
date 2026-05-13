using SmartRent.DTOs;
using SmartRent.DTOs.Event;

namespace SmartRent.Services.Interfaces
{
    public interface IEventService
    {
        Task<ServiceResult<EventResponseDto>> GetByIdAsync(Guid eventId);
        Task<ServiceResult<PagedResult<EventResponseDto>>> GetPublishedAsync(int page, int pageSize, Guid? categoryId, string? search, DateOnly? date = null, string? location = null);
        Task<ServiceResult<PagedResult<EventResponseDto>>> GetMyEventsAsync(Guid organizerId, int page, int pageSize);
        Task<ServiceResult<EventResponseDto>> CreateAsync(CreateEventDto dto, Guid organizerId);
        Task<ServiceResult<EventResponseDto>> UpdateAsync(Guid eventId, UpdateEventDto dto, Guid organizerId);
        Task<ServiceResult> DeleteAsync(Guid eventId, Guid organizerId);
        Task<ServiceResult<string>> UploadThumbnailAsync(Guid eventId, IFormFile file, Guid organizerId);
        Task<ServiceResult<AttachmentResponseDto>> UploadAttachmentAsync(Guid eventId, IFormFile file, Guid organizerId);
        Task<ServiceResult> DeleteAttachmentAsync(Guid attachmentId, Guid organizerId);
        Task<ServiceResult<AnalyticsDto>> GetAnalyticsAsync(Guid eventId, Guid organizerId);
        Task<ServiceResult<List<CategoryResponseDto>>> GetCategoriesAsync();
    }
}
