using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.LastEtaDetail;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Shipments
{
    public interface ILastEtaDetailService
    {
        Task<int> CreateLastEtaDetailAsync(CreateLastEtaDetailDto lastEtaDetailDto);
        Task DeleteLastEtaDetailAsync(int lastEtaDetailId);
        Task<List<GetLastEtaDetailDto>> GetAllLastEtaDetailsAsync();
        Task<GetLastEtaDetailDto> GetLastEtaDetailByIdAsync(int lastEtaDetailId);
        Task UpdateLastEtaDetailAsync(int lastEtaDetailId, UpdateLastEtaDetailDto lastEtaDetailDto);
    }
}
