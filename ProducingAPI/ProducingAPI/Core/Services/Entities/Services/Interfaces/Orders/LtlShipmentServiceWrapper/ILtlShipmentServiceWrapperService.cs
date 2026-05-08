using ProducingAPI.Core.Domain.DTOs.Entities.Orders.LtlShipmentServiceWrapper;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Orders.LtlShipmentServiceWrapper
{
    public interface ILtlShipmentServiceWrapperService
    {
        Task<List<GetLtlShipmentServiceWrapperDto>> GetAllLtlShipmentServiceWrappersAsync();
        Task<GetLtlShipmentServiceWrapperDto> GetLtlShipmentServiceWrapperByIdAsync(int ltlShipmentServiceWrapperId);
        Task<int> CreateLtlShipmentServiceWrapperAsync(CreateLtlShipmentServiceWrapperDto ltlShipmentServiceWrapperDto);
        Task UpdateLtlShipmentServiceWrapperAsync(int ltlShipmentServiceWrapperId, UpdateLtlShipmentServiceWrapperDto ltlShipmentServiceWrapperDto);
        Task DeleteLtlShipmentServiceWrapperAsync(int ltlShipmentServiceWrapperId);
    }
}
