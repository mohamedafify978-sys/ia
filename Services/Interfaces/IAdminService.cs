using SmartRent.DTOs;
using SmartRent.DTOs.adminDtos;
using SmartRent.DTOs.Event;

namespace SmartRent.Services.Interfaces
{
    public interface IAdminService
    {
        Task<ServiceResult> ApproveOrganizerAsync(Guid organizerId, Guid adminId);
        Task<ServiceResult> RejectOrganizerAsync(Guid organizerId, Guid adminId, string reason);
        Task<ServiceResult> ApproveEventAsync(Guid eventId, Guid adminId);
        Task<ServiceResult> RejectEventAsync(Guid eventId, Guid adminId, string reason);
        Task<ServiceResult> BlockUserAsync(Guid userId, Guid adminId, string reason);
        Task<ServiceResult> UnblockUserAsync(Guid userId, Guid adminId);
        Task<ServiceResult> DeleteUserAsync(Guid userId, Guid adminId);
       
        Task<ServiceResult<ParticipantDetailsDto>> ViewParticipantDetailsAsync(Guid participantId);
        Task<ServiceResult<PagedResult<UserSummaryDto>>> GetAllUsersAsync(int page, int pageSize);
        Task<ServiceResult<PagedResult<EventResponseDto>>> GetAllEventsAsync(int page, int pageSize);
        Task<ServiceResult<PagedResult<EventResponseDto>>> GetPendingEventsAsync(int page, int pageSize);
        Task<ServiceResult<PagedResult<OrganizerDetailsDto>>> GetPendingOrganizersAsync(int page, int pageSize);
        Task<ServiceResult<OrganizerDetailsDto>> ViewOrganizerDetailsAsync(Guid organizerId);
        Task<ServiceResult<AdminStatsDto>> GetStatsAsync();
       }

    }