using ProducingAPI.Core.Domain.DTOs.Entities.Tasks.Link;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Tasks
{
    public interface ILinkService
    {
        Task<List<GetLinkDto>> GetAllLinksAsync();
        Task<GetLinkDto> GetLinkByIdAsync(int linkId);
        Task<int> CreateLinkAsync(CreateLinkDto linkDto);
        System.Threading.Tasks.Task UpdateLinkAsync(int linkId, UpdateLinkDto linkDto);
        System.Threading.Tasks.Task DeleteLinkAsync(int linkId);
    }
}
