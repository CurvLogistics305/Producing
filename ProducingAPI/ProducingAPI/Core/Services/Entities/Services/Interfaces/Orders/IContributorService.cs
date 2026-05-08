using ProducingAPI.Core.Domain.DTOs.Entities.Orders.Contributor;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Orders
{
    public interface IContributorService
    {
        Task<List<GetContributorDto>> GetAllContributorsAsync();
        Task<GetContributorDto> GetContributorByIdAsync(int contributorId);
        Task<int> CreateContributorAsync(CreateContributorDto contributorDto);
        Task UpdateContributorAsync(int contributorId, UpdateContributorDto contributorDto);
        Task DeleteContributorAsync(int contributorId);
    }
}
