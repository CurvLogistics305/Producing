using ProducingAPI.Core.Domain.DTOs.Entities.Carrier.CarrierService;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Carriers
{
    public interface ICarrierServiceService
    {
        Task<string> CreateCarrierServiceAsync(CreateCarrierServiceDto carrierServiceDto);
        Task DeleteCarrierServiceAsync(string serviceId);
        Task<List<GetCarrierServiceDto>> GetAllCarrierServicesAsync();
        Task<GetCarrierServiceDto> GetCarrierServiceByIdAsync(string serviceId);
        Task UpdateCarrierServiceAsync(string serviceId, UpdateCarrierServiceDto carrierServiceDto);
    }
}
