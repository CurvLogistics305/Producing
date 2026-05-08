using ProducingAPI.Core.Domain.DTOs.Entities.Carrier.CarrierStatus;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Carriers
{
    public interface ICarrierStatusService
    {
        Task<int> CreateCarrierStatusAsync(CreateCarrierStatusDto carrierStatusDto);
        Task DeleteCarrierStatusAsync(int carrierStatusId);
        Task<List<GetCarrierStatusDto>> GetAllCarrierStatusesAsync();
        Task<GetCarrierStatusDto> GetCarrierStatusByIdAsync(int carrierStatusId);
        Task UpdateCarrierStatusAsync(int carrierStatusId, UpdateCarrierStatusDto carrierStatusDto);
    }
}
