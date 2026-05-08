using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Drivers.Invitation;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Drivers
{
    public interface IInvitationService
    {
        Task CreateInvitationAsync(CreateInvitationDto invitationDto);
        Task DeleteInvitationAsync(int invitationId);
        Task<List<GetInvitationDto>> GetAllInvitationsAsync();
        Task<GetInvitationDto> GetInvitationByIdAsync(int invitationId);
        Task UpdateInvitationAsync(int invitationId, UpdateInvitationDto invitationDto);
    }
}
