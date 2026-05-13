using SmartRent.DTOs;
using SmartRent.DTOs.Event;
using SmartRent.Models;

namespace SmartRent.Services.Interfaces
{
    public interface IFavoriteService
    {
        Task<ServiceResult<Favorite>> AddAsync(Guid eventId, Guid participantId);
        Task<ServiceResult> RemoveAsync(Guid eventId, Guid participantId);
        Task<ServiceResult<List<EventResponseDto>>> GetMyFavoritesAsync(Guid participantId);
    }
}
