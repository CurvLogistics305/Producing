using ProducingAPI.Core.Domain.DTOs.Entities.Carrier;
using ProducingAPI.Core.Domain.DTOs.Entities.Carrier.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.GlobalSearch;
using ProducingAPI.Core.Domain.DTOs.Responses;

namespace ProducingAPI.Core.Services.Entities.Services.Interfaces.Carriers
{
    public interface ICarrierService
    {
        Task<List<SearchItemDto>> SearchAsync(string query);
        //Task<int> CreateCarrierAsync(CreateCarrierDto carrierDto);
        Task DeleteCarrierAsync(int carrierId);
        Task<List<GetCarrierDto>> GetAllCarriersAsync();
        Task<PaginatedResult<GetCarrierDto>> GetCarriersPaginatedAsync(CarrierQueryParameters parameters);
        Task<GetCarrierDto> GetCarrierByIdAsync(int carrierId);
        Task UpdateCarrierAsync(int carrierId, UpdateCarrierDto carrierDto);
        Task<int> CreateCompleteCarrierAsync(CreateCompleteCarrierDto dto);
    }
}
