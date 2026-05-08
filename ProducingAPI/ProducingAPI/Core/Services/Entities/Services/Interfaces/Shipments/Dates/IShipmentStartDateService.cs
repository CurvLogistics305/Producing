using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Dates.ShipmentStartDate;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Dates
{
    public interface IShipmentStartDateService
    {
        Task<int> CreateShipmentStartDateAsync(CreateShipmentStartDateDto shipmentStartDateDto);
        Task DeleteShipmentStartDateAsync(int shipmentStartDateId);
        Task<List<GetShipmentStartDateDto>> GetAllShipmentStartDatesAsync();
        Task<GetShipmentStartDateDto> GetShipmentStartDateByIdAsync(int shipmentStartDateId);
        Task UpdateShipmentStartDateAsync(int shipmentStartDateId, UpdateShipmentStartDateDto shipmentStartDateDto);
    }
}
