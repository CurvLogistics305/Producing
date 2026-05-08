using ProducingAPI.Core.Domain.DTOs.Entities.Offer.OwnerRequest;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Offers
{
    public interface IOwnerRequestService
    {
        Task<List<GetOwnerRequestDto>> GetAllOwnerRequestsAsync();
        Task<GetOwnerRequestDto> GetOwnerRequestByIdAsync(int ownerRequestId);
        Task<int> CreateOwnerRequestAsync(CreateOwnerRequestDto ownerRequestDto);
        Task UpdateOwnerRequestAsync(int ownerRequestId, UpdateOwnerRequestDto ownerRequestDto);
        Task DeleteOwnerRequestAsync(int ownerRequestId);
    }
}
