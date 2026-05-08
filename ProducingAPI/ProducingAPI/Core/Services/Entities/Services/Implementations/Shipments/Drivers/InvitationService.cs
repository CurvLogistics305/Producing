using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Drivers.Invitation;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Drivers;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Drivers;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.Drivers;

namespace ProducingAPI.Core.Services.Entities.Implementations.Shipments.Drivers
{
    public class InvitationService(IInvitationRepository invitationRepository) : IInvitationService
    {
        private readonly IInvitationRepository _invitationRepository = invitationRepository;

        public async Task<GetInvitationDto> GetInvitationByIdAsync(int invitationId)
        {
            var invitation = await _invitationRepository.GetByIdAsync(invitationId);

            return invitation == null
                ? throw new Exception("Invitation not found")
                : new GetInvitationDto
                {
                    InvitationId = invitation.InvitationId,
                    Status = invitation.Status,
                    SentTime = invitation.SentTime
                };
        }

        public async Task<List<GetInvitationDto>> GetAllInvitationsAsync()
        {
            var invitations = await _invitationRepository.GetAllAsync();

            return invitations.Select(i => new GetInvitationDto
            {
                InvitationId = i.InvitationId,
                Status = i.Status,
                SentTime = i.SentTime
            }).ToList();
        }

        public async Task CreateInvitationAsync(CreateInvitationDto invitationDto)
        {
            var invitation = new Invitation
            {
                Status = invitationDto.Status,
                SentTime = invitationDto.SentTime
            };

            await _invitationRepository.AddAsync(invitation);
        }

        public async Task UpdateInvitationAsync(int invitationId, UpdateInvitationDto invitationDto)
        {
            var invitation = await _invitationRepository.GetByIdAsync(invitationId) ??
                throw new Exception("Invitation not found");

            invitation.Status = invitationDto.Status;
            invitation.SentTime = invitationDto.SentTime;

            await _invitationRepository.UpdateAsync(invitation);
        }

        public async Task DeleteInvitationAsync(int invitationId)
        {
            await _invitationRepository.DeleteAsync(invitationId);
        }
    }
}
