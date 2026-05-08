using ProducingAPI.Core.Domain.DTOs.Entities.Asset.Vehicles.VIN;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Asset.Vehicles
{
    public interface IVINService
    {
        Task<int> CreateVinAsync(CreateVinDto vinDto);
        Task DeleteVinAsync(int vinId);
        Task<List<GetVinDto>> GetAllVinsAsync();
        Task<GetVinDto> GetVinByIdAsync(int vinId);
        Task UpdateVinAsync(int vinId, UpdateVinDto vinDto);
    }
}
