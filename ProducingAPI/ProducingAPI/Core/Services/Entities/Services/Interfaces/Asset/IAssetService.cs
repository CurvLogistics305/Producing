using ProducingAPI.Core.Domain.DTOs.Entities.Asset;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Asset
{
    public interface IAssetService
    {
        Task<int> CreateAssetAsync(CreateAssetDto assetDto);
        Task DeleteAssetAsync(int assetId);
        Task<List<GetAssetDto>> GetAllAssetsAsync();
        Task<GetAssetDto> GetAssetByIdAsync(int assetId);
        Task UpdateAssetAsync(int assetId, UpdateAssetDto assetDto);
    }
}
